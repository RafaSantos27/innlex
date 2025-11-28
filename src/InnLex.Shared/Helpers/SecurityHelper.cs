using System.Security.Cryptography;
using System.Text;

namespace InnLex.Shared.Helpers
{
    public static class SecurityHelper
    {
        private const string Key = "asjd29hndwqdwq490fhq37hf9eunfoanf9nf942nf2";

        public static string Crypt(string content, string key = Key)
        {
            var obj = TripleDES.Create();

            var hasher = MD5.Create();

            byte[] byteHash, byteBuff;

            string strTempKey = key;

            byteHash = hasher.ComputeHash(ASCIIEncoding.ASCII.GetBytes(strTempKey));

            obj.Key = byteHash;

            obj.Mode = CipherMode.ECB;
            byteBuff = Encoding.ASCII.GetBytes(content);

            return Convert.ToBase64String(obj.CreateEncryptor().TransformFinalBlock(byteBuff, 0, byteBuff.Length));
        }

        public static string Decrypt(string content, string key = Key)
        {
            var obj = TripleDES.Create();

            var hasher = MD5.Create();

            byte[] byteHash, byteBuff;

            string strTempKey = key;

            byteHash = hasher.ComputeHash(Encoding.ASCII.GetBytes(strTempKey));

            obj.Key = byteHash;

            obj.Mode = CipherMode.ECB;

            byteBuff = Convert.FromBase64String(content);

            return Encoding.ASCII.GetString(obj.CreateDecryptor().TransformFinalBlock(byteBuff, 0, byteBuff.Length));
        }
    }
}
