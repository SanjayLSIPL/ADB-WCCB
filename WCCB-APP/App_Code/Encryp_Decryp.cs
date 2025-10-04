using System;
using System.Security.Cryptography;
using System.Text;


/// <summary>
/// Summary description for Encryp_Decryp
/// </summary>
public class Encryp_Decryp
{
    private static readonly string ALGORITHM = "AES";
    private static readonly string TRANSFORMATION = "AES/ECB/PKCS5Padding";

    public Encryp_Decryp()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public static void Main(string[] args)
    {
        /*try
        {
            string key = "PQMS@ICEGATE-135790";
            string plaintext = "Aman@123";
            string encryptedText = Encrypt(plaintext, key);

            Console.WriteLine("Encrypted Text: " + encryptedText);

            string decryptedText = Decrypt(encryptedText, key);
            Console.WriteLine("Decrypted Text: " + decryptedText);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.ToString());
        }*/
    }

    public static string Encrypt(string input, string key)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = GenerateKey(key);
            aesAlg.Mode = CipherMode.ECB;
            aesAlg.Padding = PaddingMode.PKCS7;

            ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            byte[] encryptedBytes = encryptor.TransformFinalBlock(Encoding.UTF8.GetBytes(input), 0, input.Length);
            return Convert.ToBase64String(encryptedBytes);
        }
    }

    public static string Decrypt(string input, string key)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = GenerateKey(key);
            aesAlg.Mode = CipherMode.ECB;
            aesAlg.Padding = PaddingMode.PKCS7;

            ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

            byte[] encryptedBytes = Convert.FromBase64String(input);
            byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
            return Encoding.UTF8.GetString(decryptedBytes);
        }
    }

    private static byte[] GenerateKey(string key)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] hashedBytes = sha.ComputeHash(keyBytes);
            byte[] keyBytes16 = new byte[16];
            Array.Copy(hashedBytes, keyBytes16, 16);
            return keyBytes16;
        }
    }


}