using System;

namespace Client.Reseau
{
    /// <summary>
    /// Api reponse sans data
    /// </summary>
    public class ApiReponse
    {
        /// <summary>
        /// 0 = Succès, autre = Erreur
        /// </summary>
        public int Success { get; set; }

        /// <summary>
        /// Message de succès ou d'erreur
        /// </summary>
        public string? Message { get; set; }
    }

    /// <summary>
    /// Api reponse générique avec data
    /// </summary>
    /// <typeparam name="T">Type des donnée</typeparam>
    public class ApiReponse<T> : ApiReponse
    {
        public T? Data { get; set; }
    }
}
