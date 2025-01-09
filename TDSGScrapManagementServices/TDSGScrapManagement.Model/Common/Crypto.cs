using System.Security.Cryptography;
using System.Text;

namespace TDSGScrapManagement.Model.Common
{
    public static class Crypto
    {
        public static string AESDecrypt(string cipherText)
        {
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                    Encoding.UTF8.GetBytes("~wdDf:i<@Xw0Jf|"),
                    Encoding.UTF8.GetBytes("C9zp/)hxvLI2"),
                    1000,
                    HashAlgorithmName.SHA256,
                    16);
            byte[] iv = Encoding.UTF8.GetBytes("09a2b3c8d5e6f741");

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                aesAlg.IV = iv;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(cipherText)))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }
    }
}
