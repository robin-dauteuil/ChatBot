namespace Serveur.Data
{
    /// <summary>
    /// Classe pour formater les numéros de téléphone
    /// </summary>
    public class TelephoneFormateur
    {
        /// <summary>
        /// Formate un numéro de téléphone en supprimant les espaces et en remplaçant le préfixe +33 par 0
        /// </summary>
        /// <param name="numTel">numero à formatter</param>
        /// <returns>numero formatter</returns>
        public static async Task<string> FormatNumTel(string numTel)
        {
            string numTelSansEspace = "";
            numTelSansEspace = numTel.Trim();
            numTelSansEspace = numTelSansEspace.Replace(" ", "");
            if (numTelSansEspace.StartsWith("+33"))
                numTelSansEspace = numTelSansEspace.Replace("+33", "0");

            bool isNumTelFormate = numTelSansEspace.Length == 10 && numTelSansEspace.All(char.IsDigit);
            if (!isNumTelFormate)
            {
                numTelSansEspace = "";
            }
            return numTelSansEspace;
        }
    }
}
