
using Microsoft.Extensions.DependencyInjection;
using Serveur.ChatBotProj;
using Serveur.Data;
using Serveur.Data.ConnexionBDD;
using Serveur.Data.ProspectsDAOs;
using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using Serveur.Services;

namespace Serveur
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);


            // Enregistrer les d�pendances n�cessaires
            builder.Services.AddTransient<IBDDConnector, BDDConnectorSQLite>(); // Nouveau BDDConnector par requ�te
            builder.Services.AddTransient<IScenarioDAO, ScenarioDAO>();         // ScenarioDAO
            builder.Services.AddSingleton<ScenarioManager>(provider =>
            {
                var scenarioDAO = provider.GetRequiredService<IScenarioDAO>();
                return ScenarioManager.Initialize(scenarioDAO); // Initialiser ScenarioManager avec ScenarioDAO
            });


            builder.Services.AddTransient<IConversationDAO, ConversationDAO>(); 
            builder.Services.AddSingleton<ConversationManager>(provider =>
            {
                var conversationDAO = provider.GetRequiredService<IConversationDAO>();
                return ConversationManager.Initialize(conversationDAO); // Initialiser ScenarioManager avec ScenarioDAO
            });


            builder.Services.AddTransient<IProspectDAOServeur, ProspectDAO>();          // DAO pour g�rer les prospects
            builder.Services.AddTransient<ISourceDAO, SourceDAO>();                    // DAO pour g�rer les sources
            builder.Services.AddTransient<IImpoterProspectDAO, ImporterProspectDAO>(); // DAO pour importer les prospects
            builder.Services.AddTransient<IListeNoireDAO, ListeNoireDAO>();            // DAO pour g�rer la liste noire
            builder.Services.AddTransient<ISupprimerProspectDAO, SupprimerProspectDAO>();


            builder.Services.AddScoped<ProspectManager>();


            // Enregistrer les services n�cessaires
            builder.Services.AddTransient<IBDDConnector, BDDConnectorSQLite>();
            builder.Services.AddTransient<ICampagneDAO, CampagneDAO>();
            builder.Services.AddTransient<IConversationDAO, ConversationDAO>();
            builder.Services.AddTransient<IScenarioDAO, ScenarioDAO>();
            builder.Services.AddTransient<ProspectManager>();

            // Ajouter une fabrique pour initialiser ChatBotManager
            builder.Services.AddSingleton(provider =>
            {
                // R�solution des d�pendances n�cessaires
                var campagneDAO = provider.GetRequiredService<ICampagneDAO>();
                var conversationDAO = provider.GetRequiredService<IConversationDAO>();
                var scenarioDAO = provider.GetRequiredService<IScenarioDAO>();
                var prospectManager = provider.GetRequiredService<ProspectManager>();

                // Initialisation du ChatBotManager
                ChatBotManager.Initialize(campagneDAO, conversationDAO, scenarioDAO, prospectManager);

                // Retourner l'instance unique
                return ChatBotManager.Instance;
            });




            // Add services to the container.

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new ConvertisseurDictionnaireReponseQuestion());
                });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors(options => options.AllowAnyHeader().AllowAnyHeader().AllowAnyOrigin());
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
