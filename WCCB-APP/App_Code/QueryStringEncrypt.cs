using System;
using System.Data;
using System.Configuration;

using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

using System.IO;
using System.Text;
using System.Security.Cryptography;

/// <summary>
/// Summary description for QueryStringEncrypt
/// </summary>
public class QueryStringEncrypt
{
    public string KEY = "K6u8#m2a"; 

    /*public string EncryptQueryString(string stringToEncrypt) { byte[] key = { };
        byte[] IV = { 0x01, 0x12, 0x23, 0x34, 0x45, 0x56, 0x67, 0x78 };
        try { key = Encoding.UTF8.GetBytes(KEY);
            using (DESCryptoServiceProvider oDESCrypto = new DESCryptoServiceProvider()) 
            {
                byte[] inputByteArray = Encoding.UTF8.GetBytes(stringToEncrypt);
                MemoryStream MyMemoryStream = new MemoryStream();
                CryptoStream MyCryptoStream = new CryptoStream(MyMemoryStream,oDESCrypto.CreateEncryptor(key, IV), CryptoStreamMode.Write);
                MyCryptoStream.Write(inputByteArray, 0, inputByteArray.Length);
                MyCryptoStream.FlushFinalBlock(); return Convert.ToBase64String(MyMemoryStream.ToArray());
            } 
        } 
        catch (Exception ex) { throw ex; }
    }*/

    public string EncryptQueryString(string str)
    {
        byte[] bytes = System.Text.Encoding.ASCII.GetBytes(str);
        string abc = Convert.ToBase64String(bytes);
        return abc;
    }

    #region to Decript string
    public string DecryptQueryString(string str)
    {
        byte[] bytes = Convert.FromBase64String(str);
        string str1 = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
        return str1;
    }
    #endregion

    public string GenerateCode()
    {
        Random rand = new Random((int)DateTime.Now.Ticks);
        int numIterations = 0;
        numIterations = rand.Next(10000000, 99999999);
        return numIterations.ToString();
    }

	public string GetRandomString()
    {
        string path = Path.GetRandomFileName();
        path = path.Replace(".", ""); // Remove period.
        return path;
    }

   /* public string DecryptQueryString(string stringToDecrypt) 
    {
        byte[] key = { }; 
        byte[] IV = { 0x01, 0x12, 0x23, 0x34, 0x45, 0x56, 0x67, 0x78 }; 
        stringToDecrypt = stringToDecrypt.Replace(" ", "+");
        byte[] inputByteArray = new byte[stringToDecrypt.Length];
        try { key = Encoding.UTF8.GetBytes(KEY); 
            DESCryptoServiceProvider des = new DESCryptoServiceProvider();
            inputByteArray = Convert.FromBase64String(stringToDecrypt); 
            MemoryStream ms = new MemoryStream(); 
            CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(key, IV), CryptoStreamMode.Write);
            cs.Write(inputByteArray, 0, inputByteArray.Length); cs.FlushFinalBlock(); 
            Encoding encoding = Encoding.UTF8; return encoding.GetString(ms.ToArray()); 
        } 
        catch (Exception ex) 
        { 
            throw ex;
        }
    }*/
}