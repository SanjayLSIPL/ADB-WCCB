using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Net.NetworkInformation;
using System.Web.Mail;
using System.Net;
using System.Net.Mail;
using System.IO;
using System.Collections;
using System.Text;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Xml.Linq;
using System.Threading;
using System.Globalization;
using System.Resources;
using System.Reflection;
using System.Data.SqlClient;
using FSSAI_ImportLogin;
using context = System.Web.HttpContext;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Security.Cryptography;
using UziSecureSmtpClient;



/// <summary>
/// Summary description for SendMail
/// </summary>
public class SendMail
{
    private SecureSmtpClient Connection;
    public SendMail()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    EMitraEncryption EMEncry = new EMitraEncryption();
    public int Mail(string ToEmailID, string subject, string message)
    {
        int i = 1;
       
        string FromAddress = "fics@fssai.gov.in";
        string UserPassword = "Fics@@123";
        string toAddress = ToEmailID;
        string messages = message;
        string Subject = subject;
        try
        {
            /*
       Connection = new SecureSmtpClient(ConnectMethod.Secure, "mail.gov.in", FromAddress, UserPassword);
       Connection.PortNo = 465;
       Connection.Timeout = 8;
       SecureSmtpMessage Message = new SecureSmtpMessage();
       Message.Subject = Subject;
       Message.From = new MailAddress(FromAddress);
       Message.To.Add(new MailAddress(toAddress));
       SecureSmtpMultipart Mixed = new SecureSmtpMultipart(MultipartType.Mixed);
       Message.RootPart = Mixed;

       // create alternative boundary
       SecureSmtpMultipart Alternative = new SecureSmtpMultipart(MultipartType.Alternative);
       Mixed.AddPart(Alternative);



       // create related boundary
       SecureSmtpMultipart Related = new SecureSmtpMultipart(MultipartType.Related);
       Alternative.AddPart(Related);


       // Add plain text mail body contents.
       SecureSmtpContent PlainTextContent = new SecureSmtpContent(ContentType.Html, messages);
       Alternative.AddPart(PlainTextContent);



       Connection.SendMail(Message);
       EmailLog(ToEmailID, subject, message, "Y", "Success");
       */
            EmailLog(ToEmailID, subject, message, "N", "");
            return i;        

        }
        catch (Exception ex)
        {
            EmailLog(ToEmailID, subject, message, "N", "Following Error(s) Occurred : " + ex.Message.ToString());
            return i = 1;

        }
    }
    public int SendSMS(string Mobileno, string textmessage)
    {
        int i = 0;
       
        string username = "";
        string password = "";
        string senderid = "";
        string secureKey = "";
        Stream dataStream;
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; //forcing .Net framework to use TLSv1.2
        HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://msdgweb.mgov.gov.in/esms/sendsmsrequest");
        request.ProtocolVersion = HttpVersion.Version10;
        request.KeepAlive = false;
        request.ServicePoint.ConnectionLimit = 1;
        ((HttpWebRequest)request).UserAgent = "Mozilla/4.0 (compatible; MSIE 5.0; Windows 98; DigExt)";
        request.Method = "POST";
        try
        {
			 /*
            ServicePointManager.CertificatePolicy = new MyPolicy();
            string encryptedPassword = encryptedPasswod(password);
            string NewsecureKey = hashGenerator(username.Trim(), senderid.Trim(), textmessage.Trim(), secureKey.Trim());
            string smsservicetype = "singlemsg"; //For single message.
            string query = "username=" + HttpUtility.UrlEncode(username.Trim()) +
                            "&password=" + HttpUtility.UrlEncode(encryptedPassword) +
                            "&smsservicetype=" + HttpUtility.UrlEncode(smsservicetype) +
                            "&content=" + HttpUtility.UrlEncode(textmessage.Trim()) +
                            "&mobileno=" + HttpUtility.UrlEncode(Mobileno) +
                            "&senderid=" + HttpUtility.UrlEncode(senderid.Trim()) +
                            "&key=" + HttpUtility.UrlEncode(NewsecureKey.Trim());
            byte[] byteArray = Encoding.ASCII.GetBytes(query);
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = byteArray.Length;
            dataStream = request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();
            WebResponse response = request.GetResponse();
            string Status = ((HttpWebResponse)response).StatusDescription;
            dataStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(dataStream);
            string responseFromServer = reader.ReadToEnd();
            reader.Close();
            dataStream.Close();
            response.Close();

            SMSLog(Mobileno, textmessage, "Y", "Success");

            if (Status.ToString() != null && Status.ToString() == "OK")
            {
                smscount("Y");
            }
            else
            {
                smscount("N");
            }
           */
            return i = 1;
        }
        catch (Exception ex)
        {
            SMSLog(Mobileno, textmessage, "N", "Following Error(s) Occurred : " + ex.Message.ToString());
            smscount("EX");
            SendExceptionToText(ex, Mobileno, textmessage);
            return i = 0;
        }
        
        
    }

    protected string encryptedPasswod(string password)
    {
        byte[] encPwd = Encoding.UTF8.GetBytes(password);
        HashAlgorithm sha1 = HashAlgorithm.Create("SHA1");
        byte[] pp = sha1.ComputeHash(encPwd);
        StringBuilder sb = new StringBuilder();
        foreach (byte b in pp)
        {
            sb.Append(b.ToString("x2"));
        }
        return sb.ToString();
    }


    protected string hashGenerator(string Username, string sender_id, string message, string secure_key)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(Username).Append(sender_id).Append(message).Append(secure_key);
        byte[] genkey = Encoding.UTF8.GetBytes(sb.ToString());
        HashAlgorithm sha1 = HashAlgorithm.Create("SHA512");
        byte[] sec_key = sha1.ComputeHash(genkey);
        StringBuilder sb1 = new StringBuilder();
        for (int i = 0; i < sec_key.Length; i++)
        {
            sb1.Append(sec_key[i].ToString("x2"));
        }
        return sb1.ToString();
    }

    void EmailLog(string Email, string Subject, string Message, string status, string Error)
    {
        try
        {
            FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
            client.Open();
            int Result = client.EmailLog(Email, Subject, Message, status, Error);
            client.Close();
        }
        catch (Exception ex)
        {

            string str = ex.Message.ToString();
        }

    }
    void SMSLog(string Mobile, string Message, string Status, string Error)
    {
        try
        {
            FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
            client.Open();
            int Result = client.SMSLog(Mobile, Message, Status, Error);
            client.Close();
        }
        catch (Exception)
        {


        }

    }

    //----------------------------NOC APPLICATION MAILS AT VARIOUS STAGES-------------------------//

    public string SendMailMsgForApplicationScrutiny(string CompanyName, string APPID, string Email, string mobile, string Msg)
    {
        string Rtrn = "";
        string Subject = "NOC Application - FSSAI Food Import Clearance System";
        string path = HttpContext.Current.Server.MapPath("~/Images/InnerFics.gif");
        StringBuilder str = new StringBuilder();
        StringBuilder MailMsg = new StringBuilder();

        //string palinBody = "Plain text content, viewable by those clients that don't support html";
        //AlternateView plainView = AlternateView.CreateAlternateViewFromString(palinBody, null, "text/plain");
        //AlternateView view = null;
        //LinkedResource resource = null;


        MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
        MailMsg.AppendFormat("<br/><img src=~/Images/InnerFics.gif alt=Some text missing/>");
        if (CompanyName != "")
        {
            MailMsg.AppendFormat("<br/>Dear " + CompanyName);
        }
        else
        {
            MailMsg.AppendFormat("<br/>Dear " + CompanyName);
        }
        MailMsg.AppendFormat("<br/> Your NOc Application No. <b>" + APPID + " </b> has been scrutinized.Following is the scrutiny status. <br/>");
        MailMsg.AppendFormat("<br/>" + Msg.ToString()  + ". <br/> ");
        MailMsg.AppendFormat("<br/><a href=ics.fssai.gov.in>Click here to login</a>");
        MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ");
        MailMsg.AppendFormat("<br/>-----------------------");
        MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
        MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
        MailMsg.AppendFormat("</font>");

        //if (Email != "")
        //{
        Mail(Email, Subject, MailMsg.ToString());
        Rtrn = "Mail Sent";
        // }
        if (mobile != "")
        {

            string msg = "SCRUTINY FOR NOC APPLICATION NUMBER " + APPID + " HAS BEEN UPDATED SUCCESSFULLY. FOR MORE DETAILS PLEASE LOGIN ON FICS.";
            SendSMS(mobile, msg);
            if (Rtrn != "")
            {
                Rtrn = "Mail and SMS Sent";
            }
            else
            {
                Rtrn = "SMS Sent";
            }

        }
        return Rtrn;
    }

    public string SendMailMsgForApplicationINS(string INSName, string Email, string Mobile, string Msg)
    {

        string Rtrn = "";
        string Subject = "NOC Application - FSSAI Food Import Clearance System";
        StringBuilder str = new StringBuilder();
        StringBuilder MailMsg = new StringBuilder();
        MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
        //MailMsg.AppendFormat("<br/><img src=~/Images/InnerFics.gif alt=Some text missing/>");
        MailMsg.AppendFormat("<br/>Dear " + INSName);
        MailMsg.AppendFormat("The following ApplicationID has been assigned.");
        MailMsg.AppendFormat("<br/>" + Msg.ToString() + "Please login on FICS" + ". <br/> ");
        MailMsg.AppendFormat("<br/><a href=ics.fssai.gov.in>Click here to login</a>");
        MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ");
        MailMsg.AppendFormat("<br/>-----------------------");
        MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
        MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
        MailMsg.AppendFormat("</font>");

        if (Email != "")
        {
            Mail(Email, Subject, MailMsg.ToString());
            Rtrn = "Mail Sent";
        }
        if (Mobile != "")
        {
            string msg = "Dear " + INSName + " Application has been assigned to you for visual inspection. Please login on FICS";
            SendSMS(Mobile, msg);
            if (Rtrn != "")
            {
                Rtrn = "Mail and SMS Sent";
            }
            else
            {
                Rtrn = "SMS Sent";
            }
        }
        return Rtrn;
    }

    // Bhanu :03-04-2013 03:56

    public string SendMailMsgGeneral(string ToEmailID, string Subject, string MailMessage, string Mobileno, string MobileMessage)
    {
        string Rtn = "";
        int j = 0, k = 0;
        if (ToEmailID != "")
        {
            int i = Mail(ToEmailID, Subject, MailMessage);
            if (i == 1)
            {
                j = 1;

            }
            else
            {
                j = 1;
                ;
            }

        }
        if (Mobileno != "")
        {
            int i = SendSMS(Mobileno, MobileMessage);
            if (i == 1)
            {
                k = 1;
            }
            else
            {
                k = 0;
            }
        }
        if (j == 1 && k == 1)
        {
            Rtn = "Mail and Msg sent successfully.";
        }

        if (j == 1 && k == 0)
        {
            Rtn = "Msg not sent and Mail sent successfully.";
        }

        if (j == 0 && k == 1)
        {
            Rtn = "Mail not sent and Msg sent successfully.";
        }

        if (j == 0 && k == 0)
        {
            Rtn = "Mail and Msg are not sent.";
        }

        return Rtn;
    }

    //END SMS COUNT

    /////new function added by satyabir on 13/01/2016 save exception log in .txt file according to date

    public static void SendExceptionToText(Exception ex, string MobileNo, string Message)
    {
        String ErrorlineNo, Errormsg, extype, exurl, ErrorLocation;
        var line = Environment.NewLine;// + Environment.NewLine;

        ErrorlineNo = ex.StackTrace.Substring(ex.StackTrace.Length - 7, 7);
        Errormsg = ex.GetType().Name.ToString();
        extype = ex.GetType().ToString();
        exurl = context.Current.Request.Url.ToString();
        ErrorLocation = ex.Message.ToString();

        try
        {
            string FullPath = ConfigurationManager.AppSettings["Uploded_Exception_Log"].ToString();
            string filepath = FullPath;

            if (!Directory.Exists(filepath))
            {
                Directory.CreateDirectory(filepath);
            }
            filepath = filepath + DateTime.Today.ToString("dd-MM-yy") + ".txt";   //Text File Name
            if (!File.Exists(filepath))
            {
                File.Create(filepath).Dispose();
            }
            using (StreamWriter sw = File.AppendText(filepath))
            {
                // string error = "Log Written Date:" + " " + DateTime.Now.ToString() + line + "Error Line No :" + " " + ErrorlineNo + line + "Error Message:" + " " + Errormsg + line + "Exception Type:" + " " + extype + line + "Error Location :" + " " + ErrorLocation + line + "Error Page Url:" + " " + exurl + line + "Mobile No :" + " " + MobileNo + line + "Message :" + " " + Message + line + "Method Name :" + " " + Method_Name + line;

                string error = "Mobile No :" + " " + MobileNo + line + "Message :" + " " + Message;

                sw.WriteLine("-----------Exception Details on " + " " + DateTime.Now.ToString() + "-----------------");
                sw.WriteLine(error);
                //sw.WriteLine("--------------------------------*End*------------------------------------------");
                sw.WriteLine(line);
                sw.Flush();
                sw.Close();
            }
        }
        catch (Exception e)
        {
            e.ToString();
        }
    }
    ///// end by satyabir save exception log in .txt file according to date



    //SMS COUNT ADDED BY SATYABIR ON 16/12/2015
    public void smscount(string SMSFlag)
    {
        try
        {
            FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
            client.Open();
            int Result = client.SMSCount(SMSFlag);
            client.Close();
        }
        catch (Exception)
        {


        }
    }
    //END SMS COUNT
    


    //-------------- this function is to check any mis match in SSL certificate

    public bool AcceptAllCertifications(object sender, X509Certificate certification, X509Chain chain, SslPolicyErrors sslPolicyErrors)
    {
        if (((sslPolicyErrors & SslPolicyErrors.RemoteCertificateChainErrors) == SslPolicyErrors.RemoteCertificateChainErrors))
        {
            return false;
        }
        else if (((sslPolicyErrors & SslPolicyErrors.RemoteCertificateNameMismatch) == SslPolicyErrors.RemoteCertificateNameMismatch))
        {
            Zone z = default(Zone);
            z = Zone.CreateFromUrl(((HttpWebRequest)sender).RequestUri.ToString());
            if ((z.SecurityZone == System.Security.SecurityZone.Intranet | z.SecurityZone == System.Security.SecurityZone.MyComputer))
            {
                return true;
            }
            return true;
        }
        else
        {
            return true;
        }
        //return true;
    }

}

class MyPolicy : ICertificatePolicy

{

    public bool CheckValidationResult(ServicePoint srvPoint, X509Certificate certificate, WebRequest request, int certificateProblem)

    {

        return true;

    }

}
