namespace Serveur.Data
{
    public class TelephoneFormateur
    {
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
