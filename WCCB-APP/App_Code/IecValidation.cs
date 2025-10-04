using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Net;
using System.IO;
using System.Text.RegularExpressions;
using System.Security.Cryptography.X509Certificates;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Collections.Generic;
using System.Net.Security;
using Newtonsoft.Json;
using System.Web.Script.Serialization;
using System.Security.Cryptography;
/// <summary>
/// Summary description for IecValidation
/// </summary>
/// 

public class IecValidation
{
    public int RecNo;
    string strResult = "";
    public IecValidation()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public int SetRec
    {
        get { return RecNo; }
        set { RecNo = value; }
    }
    
    public string StartValidating(string iecCode,string name)
    {
        
        IECODEInfo resHTML = RequestValidation(iecCode, name);
        IECODEInfo strHTMLForParsing = resHTML;
        string strAlottmentDate = "";
        //if (resHTML.ToUpper() != "SERVER NOT AVAILABLE")
        //{
        //    string restext = getResponseData(resHTML);
        //     restext = restext.Replace("\n", "");
        //    restext = restext.Replace("****", ":");
        //    string[] arrData = restext.Split(':');
        //    for (int i = 0; i < arrData.Length; i++)
        //    {
        //        if (arrData[i].ToString().IndexOf("IEC Allotment Date") > -1)
        //        {
        //            strAlottmentDate = arrData[i + 1].ToString();
        //            strAlottmentDate = strAlottmentDate.Replace("*", "").Replace(".", "/");
        //            break;
        //        }
        //    }
        //    if (strAlottmentDate == "")
        //    {
        //        strAlottmentDate = "Invalid";
        //        RecNo = 0;
        //    }
        //    else
        //    {
        //        //Go for Filtering date
        //        FilterAndSave(strHTMLForParsing);
        //    }
        //}
        //else
        //    strAlottmentDate = resHTML;
        return strAlottmentDate;
    }
    public string RequestValidation(string iecCode, string name)
    {
        string strURL = "";
        string strPostData = "";
        string strResult = "";
        HttpWebRequest wbrq;
        HttpWebResponse wbrs;
        StreamWriter sw;
        StreamReader sr;

        try
        {
            // Set the URL to post to
            strURL = "http://dgft.delhi.nic.in:8100/dgft/IecPrint";
            //strURL = "http://164.100.9.176:8100/dgft/IecPrint";
            //strURL = "http://10.248.174.8:8100/dgft/IecPrint";
            // Post some values to the page
            strPostData = string.Format("iec={0}&name={1}", iecCode, HttpUtility.UrlEncode(name));

            // Create the web request
            wbrq = (HttpWebRequest)WebRequest.Create(strURL);
            wbrq.Method = "POST";
            // We don't always need to set the Referer but in this case
            // the page we are posting to will only issue a response if we do

            wbrq.ContentLength = strPostData.Length;
            wbrq.ContentType = "application/x-www-form-urlencoded";

            // Post the data
            sw = new StreamWriter(wbrq.GetRequestStream());
            sw.Write(strPostData);
            sw.Close();

            // Read the returned data
            wbrs = (HttpWebResponse)wbrq.GetResponse();
            sr = new StreamReader(wbrs.GetResponseStream());
            strResult = sr.ReadToEnd().Trim();
            sr.Close();
        }
        catch (Exception ex)
        {
            strResult = "SERVER NOT AVAILABLE";
        }
        return strResult;

    }
    public IECODEInfo RequestValidationIMP(string iecCode, string name)
    {
        DataTable dt = new DataTable();
        IECODEInfo info = new IECODEInfo();
        IECODEInfo result = new IECODEInfo();
        string actualData = "";
        //string strResult = "";
        DataTable dt_EX_Details = new DataTable();
        info.iec = iecCode;//IECode
        try
        {
            ServicePointManager.ServerCertificateValidationCallback += ValidateRemoteCertificate;
            // ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; //If you don’t have .NET 4.5 then use
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // If you have .NET 4.5 is then use



            using (WebClient webClient = new WebClient())
            {
                webClient.BaseAddress = "https://api.dgft.gov.in/";
                var url = "getIECDetails/APIs-getIECDetails-1O1BWNJQOQSIJ";
                webClient.Headers.Add("user-agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705;)");
                webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
                webClient.Headers.Add("x-api-key", "Rx7dC1fyUJajRTRstUY9o1ypauL6TtOr4BFwqxNi");

                string data = JsonConvert.SerializeObject(info);
                var response = webClient.UploadString(url, data);
                //Decryption
                var serializer = new JavaScriptSerializer();
                dynamic data1 = serializer.DeserializeObject(response);
                string decryptedData = AesBase64Wrapper.DecodeAndDecrypt(data1["data"].ToString());
                //Raw Data from Decryption i.e., base 64 decode
                actualData = Encoding.UTF8.GetString(Convert.FromBase64String(decryptedData));
                result = JsonConvert.DeserializeObject<IECODEInfo>(actualData);
                //from Design
            }
        }
     catch (Exception ex)
     {
            result = "SERVER NOT AVAILABLE";
            
        }
       return result;
    
        
    }
     private static byte[] generateIVandSalt()
    {
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            byte[] nonce = new byte[16];
            rng.GetBytes(nonce);
            return nonce;
        }
    }
    protected class AesBase64Wrapper
    {
        private static byte[] IV = generateIVandSalt();
        private static string PASSWORD = "W56Zf2OhWAEdupAWeVCbENcsL2PLv1QCHclJkkt5Ptm2AQf6bMGI5KV2xrs6M9SehCVTde";
        private static byte[] SALT = generateIVandSalt();

        public static string DecodeAndDecrypt(string encrypted)
        {
            using (var csp = new AesCryptoServiceProvider())
            {

                byte[] output = Convert.FromBase64String(encrypted);
                var d = GetCryptoTransform(csp, false, output);
                byte[] todecrypt = new byte[output.Length - 32];
                Array.Copy(output, 32, todecrypt, 0, output.Length - 32);
                byte[] decryptedOutput = d.TransformFinalBlock(todecrypt, 0, todecrypt.Length);
                string decypted = Encoding.UTF8.GetString(decryptedOutput);
                //string decypted = Convert.ToBase64String(decryptedOutput);
                return decypted;
            }
        }

        private static ICryptoTransform GetCryptoTransform(AesCryptoServiceProvider csp, bool encrypting, byte[] encrypted)
        {
            if (encrypting)
            {
                csp.Mode = CipherMode.CBC;
                csp.Padding = PaddingMode.PKCS7;
                var spec = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(PASSWORD), SALT, 65536);
                byte[] key = spec.GetBytes(32);


                csp.IV = IV;
                csp.Key = key;
            }
            else
            {
                csp.Mode = CipherMode.CBC;
                csp.Padding = PaddingMode.PKCS7;
                byte[] salt = new byte[16];
                Array.Copy(encrypted, 0, salt, 0, 16);
                var spec = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(PASSWORD), salt, 65536);
                byte[] key = spec.GetBytes(32);

                byte[] IV = new byte[16];
                Array.Copy(encrypted, 16, IV, 0, 16);
                csp.IV = IV;
                csp.Key = key;
            }
            if (encrypting)
            {
                return csp.CreateEncryptor();
            }
            return csp.CreateDecryptor();
        }
    }
    protected class AesBase64Wrapper1
    {
        private static byte[] IV = generateIVandSalt();

        private static byte[] generateIVandSalt()
        {
            throw new NotImplementedException();
        }

        private static string PASSWORD = "W56Zf2OhWAEdupAWeVCbENcsL2PLv1QCHclJkkt5Ptm2AQf6bMGI5KV2xrs6M9SehCVTde";
        private static byte[] SALT = generateIVandSalt();

        public static string DecodeAndDecrypt(string encrypted)
        {
            using (var csp = new AesCryptoServiceProvider())
            {

                byte[] output = Convert.FromBase64String(encrypted);
                var d = GetCryptoTransform(csp, false, output);
                byte[] todecrypt = new byte[output.Length - 32];
                Array.Copy(output, 32, todecrypt, 0, output.Length - 32);
                byte[] decryptedOutput = d.TransformFinalBlock(todecrypt, 0, todecrypt.Length);
                string decypted = Encoding.UTF8.GetString(decryptedOutput);
                //string decypted = Convert.ToBase64String(decryptedOutput);
                return decypted;
            }
        }

        private static ICryptoTransform GetCryptoTransform(AesCryptoServiceProvider csp, bool encrypting, byte[] encrypted)
        {
            if (encrypting)
            {
                csp.Mode = CipherMode.CBC;
                csp.Padding = PaddingMode.PKCS7;
                var spec = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(PASSWORD), SALT, 65536);
                byte[] key = spec.GetBytes(32);


                csp.IV = IV;
                csp.Key = key;
            }
            else
            {
                csp.Mode = CipherMode.CBC;
                csp.Padding = PaddingMode.PKCS7;
                byte[] salt = new byte[16];
                Array.Copy(encrypted, 0, salt, 0, 16);
                var spec = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(PASSWORD), salt, 65536);
                byte[] key = spec.GetBytes(32);

                byte[] IV = new byte[16];
                Array.Copy(encrypted, 16, IV, 0, 16);
                csp.IV = IV;
                csp.Key = key;
            }
            if (encrypting)
            {
                return csp.CreateEncryptor();
            }
            return csp.CreateDecryptor();
        }
    }
    private string getResponseData(string strHTML)
    {
        string strOutput="Invalid";

        try
        {
            int searchIndex = strHTML.IndexOf("Importer Exporter Code");
            int readUpToIndex = strHTML.IndexOf("File Number");
            int charToRead = (readUpToIndex - searchIndex);
            if (searchIndex < 0 || readUpToIndex < 0)
            {
                strOutput = "Invalid";
            }
            else
            {
                strHTML = strHTML.Substring(searchIndex, charToRead);
                Regex objregex = new Regex("<(.|\n)+?>");

                strOutput = strHTML.Replace("</td><td>", "*");
                strOutput = objregex.Replace(strHTML, "*");
            }
        }
        catch (Exception ex)
            {

            }
        
        return strOutput;
    }

    public void FilterAndSave(string strResHTML)
    {
        string strHtmlRemove = RemoveHTML(strResHTML);
        if (strHtmlRemove == "Invalid")
            RecNo = 0;
        else
        {
            //Extract data from string
            Regex r = new Regex(@"\s+");
            strHtmlRemove = r.Replace(strHtmlRemove, @" ");
            SaveDetailToDB(strHtmlRemove);


        }
    }
    public void SaveDetailToDB(string strResult)
    {
        List<string> strDataList = new List<string>();


        try
        {
            int startIndex = 0;
            int endIndex = 0;
            int charToRead = 0;
            string strData = "";

           
            //Get IEC Code
            startIndex = strResult.IndexOf("IEC");
            endIndex = strResult.IndexOf("IEC Allotment Date");
            charToRead = endIndex - startIndex;
            
            if (startIndex < 0 || endIndex < 0)
            {
                strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "IEC :".Length), (charToRead - "IEC :".Length));
                strDataList.Add(strData);
                strData = "";
            }

            //IEC Allotment Date

            startIndex = strResult.IndexOf("IEC Allotment Date");
            endIndex = strResult.IndexOf("File Number");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "IEC Allotment Date :".Length), (charToRead - "IEC Allotment Date :".Length));
                strData = strData.Replace('.', '/');
                strDataList.Add(strData);
                strData = "";
            }

            //File Number

            startIndex = strResult.IndexOf("File Number");
            endIndex = strResult.IndexOf("File Date");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "File Number :".Length), (charToRead - "File Number :".Length));
                strDataList.Add(strData);
                strData = "";
            }


            //File Date

            startIndex = strResult.IndexOf("File Date");
            endIndex = strResult.LastIndexOf("IEC :");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "File Date :".Length), (charToRead - "File Date :".Length));
                strData = strData.Replace('.', '/');
                strDataList.Add(strData);
                strData = "";
            }


            //Party Name and pin
            startIndex = strResult.IndexOf("Party Name and Address");
            endIndex = strResult.LastIndexOf("Phone No");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                strDataList.Add(null);
                strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "Party Name and Address :".Length), (charToRead - "Party Name and Address :".Length));
                endIndex = strData.IndexOf(',');
                string address=strData.Substring(0,strData.IndexOf(','));
                strDataList.Add(address);

                startIndex = strData.IndexOf("PIN");
                if (startIndex > 0)
                {
                    string pin = strData.Substring(startIndex + "PIN-".Length, 6);
                    strDataList.Add(pin);
                }
                else
                    strDataList.Add(null);
               
           
            }

            strData = "";



            // Phone No

            startIndex = strResult.IndexOf("Phone No");
            endIndex = strResult.IndexOf("e_mail");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "Phone No :".Length), (charToRead - "Phone No :".Length));
                strData = strData.Replace("-", "");
                strDataList.Add(strData);
                strData = "";
            }

            // Email

            startIndex = strResult.IndexOf("e_mail");
            endIndex = strResult.IndexOf("Exporter Type");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "e_mail :".Length), (charToRead - "e_mail :".Length));
                strDataList.Add(strData);
                strData = "";
            }


            // Exporter Type

            startIndex = strResult.IndexOf("Exporter Type");
            endIndex = strResult.IndexOf("Date of Establishment");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "Exporter Type :".Length), (charToRead - "Exporter Type :".Length));
                strData = strData.Substring(2, (strData.Length -2));
                strDataList.Add(strData);
                strData = "";
            }


           // Date of establishment

            startIndex = strResult.IndexOf("Date of Establishment");
            endIndex = strResult.LastIndexOf("BIN");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "Date of Establishment :".Length), (charToRead - "Date of Establishment :".Length));
                strData = strData.Replace('.', '/');
                strDataList.Add(strData);
                strData = "";
            }



            // Nature of concern
            startIndex = strResult.IndexOf("Nature Of Concern");
            endIndex = strResult.IndexOf("Banker Detail");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "Nature Of Concern :".Length), (charToRead - "Nature Of Concern :".Length));
                strData = strData.Substring(2, (strData.Length - 2));
                strDataList.Add(strData);
                strData = "";
            }




            //Banker Name
            startIndex = strResult.IndexOf("Banker Detail");
            endIndex = strResult.Length;
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                strDataList.Add(null);
               
            }
            else
            {
                strData = strResult.Substring((startIndex + "Banker Detail :".Length), (charToRead - "Banker Detail :".Length));
                endIndex = strData.IndexOf(',');
                string bankername = strData.Substring(0, strData.IndexOf(','));
                strDataList.Add(bankername);

               


            }

            strData = "";

            //cleBL.generals objgeneral = new cleBL.generals();

            //RecNo = objgeneral.SaveDataFetchedFromDGFT(strDataList);



        }
        catch (Exception ex)
        {

        }
    }
    private string RemoveHTML(string strHTML)
    {
        string strOutput = "Invalid";

        try
        {
            int searchIndex = strHTML.IndexOf("Importer Exporter Code");
            int readUpToIndex = strHTML.IndexOf("Directors");
            int charToRead = (readUpToIndex - searchIndex);
            if (searchIndex < 0 || readUpToIndex < 0)
            {
                 strOutput = "Invalid";
            }
            else
            {
                strHTML = strHTML.Substring(searchIndex, charToRead);
                Regex objregex = new Regex("<(.|\n)+?>");

                strOutput = strHTML.Replace("</td><td>", " ");
                strOutput = objregex.Replace(strHTML, " ");
            }
        }
        catch (Exception ex)
        {

        }

        return strOutput;
    }
    public string RequestValidationDgft(string iecCode, string name)
    {
        DataTable dt = new DataTable();
        IECODEInfo info = new IECODEInfo();
        IECODEInfo result = new IECODEInfo();
        string strResult = "";
        DataTable dt_EX_Details = new DataTable();
        info.iec = iecCode;//IECode
        try
        {
            ServicePointManager.ServerCertificateValidationCallback += ValidateRemoteCertificate;
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; //If you don’t have .NET 4.5 then use
           // ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // If you have .NET 4.5 is then use



            using (WebClient webClient = new WebClient())
            {
                webClient.BaseAddress = "https://api.dgft.gov.in/";
                var url = "getIECDetails/APIs-getIECDetails-1O1BWNJQOQSIJ";
                webClient.Headers.Add("user-agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705;)");
                webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
                webClient.Headers.Add("x-api-key", "Rx7dC1fyUJajRTRstUY9o1ypauL6TtOr4BFwqxNi");

                string data = JsonConvert.SerializeObject(info);
                var response = webClient.UploadString(url, data);
                //Decryption
                var serializer = new JavaScriptSerializer();
                dynamic data1 = serializer.DeserializeObject(response);
                string decryptedData = AesBase64Wrapper.DecodeAndDecrypt(data1["data"].ToString());
                //Raw Data from Decryption i.e., base 64 decode
                string actualData = Encoding.UTF8.GetString(Convert.FromBase64String(decryptedData));
                result = JsonConvert.DeserializeObject<IECODEInfo>(actualData);
                //from Design
            }

            }
        catch (Exception ex)
        {
            strResult = "SERVER NOT AVAILABLE";
        }
        return strResult;

    }

    public class IECODEInfo
    {
        public string iec { get; set; }
        public string exporterType { get; set; }
        public string city { get; set; }
        public string cin { get; set; }
        public string iecIssueDate { get; set; }
        public string gstin { get; set; }
        public string iecModificationDate { get; set; }
        public string pin { get; set; }
        public string entityName { get; set; }
        public string iecStatus { get; set; }
        public string state { get; set; }
        public string add2 { get; set; }
        public string pan { get; set; }
        public string add1 { get; set; }
        public string errorDesc { get; set; }

        public static implicit operator IECODEInfo(string v)
        {
            throw new NotImplementedException();
        }
    }
    private static bool ValidateRemoteCertificate(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors error)
    {
        // If the certificate is a valid, signed certificate, return true.
        if (error == System.Net.Security.SslPolicyErrors.None)
        {
            return true;
        }

        Console.WriteLine("X509Certificate [{0}] Policy Error: '{1}'",
            cert.Subject,
            error.ToString());

        return false;
    }
}
