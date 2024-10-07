using MySqlConnector;

namespace Serveur.Data
{
    public abstract class BDDConnector
    {
        private string server = "localhost";
        string database = "chatbotRCS";
        string user = "user";
        string password = "login";
        string port = "3306";
        string sslM = "none";


        public MySqlConnection CreateConn()
        {
            string connString = string.Format("server={0};port={1};user id={2}; password={3}; database={4}; SslMode={5}", server, port, user, password, database, sslM);
            return new MySqlConnection(connString);
        }
    }
}
