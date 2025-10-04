using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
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
using System.ComponentModel;
using System.Drawing;
using System.Xml.Linq;
using System.Threading;
using System.Globalization;
using System.Resources;
using System.Reflection;
using System.Data.SqlClient;


// NOTE: If you change the class name "Email" here, you must also update the reference to "Email" in Web.config.
public class Email : IEmail
{
	public void DoWork()
	{
	}
    public bool Mail(string ToEmailID, string subject, string message)
    {
        try
        {
            string pGmailEmail = ConfigurationManager.AppSettings["pMailEmail"].ToString();
            string pGmailPassword = ConfigurationManager.AppSettings["pMailPassword"].ToString();
            System.Net.Mail.MailMessage myMail = new System.Net.Mail.MailMessage();
            MailAddress fromGmailEmail = new MailAddress(pGmailEmail);
            myMail.From = fromGmailEmail;
            myMail.To.Add(ToEmailID);
            myMail.Subject = subject;
            myMail.IsBodyHtml = true;
            myMail.Body = message;
            myMail.Priority = System.Net.Mail.MailPriority.High;
            SmtpClient mSmtpClient = new SmtpClient();
            string host = ConfigurationManager.AppSettings["pMailServer"].ToString();
            IPHostEntry he = Dns.GetHostEntry(host);
            IPAddress[] ip_addrs = he.AddressList;
            if (ip_addrs.Length > 0)
            {
                mSmtpClient.Host = ip_addrs[0].ToString();
            }
            else
            {
                mSmtpClient.Host = host;
            }
            mSmtpClient.Port = 587;
            mSmtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            mSmtpClient.Credentials = new NetworkCredential(pGmailEmail, pGmailPassword);
            mSmtpClient.Send(myMail);
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }


    public bool MailWCF(string subject, string message)
    {
        try
        {
            string pGmailEmail = ConfigurationManager.AppSettings["SupportEmailID"].ToString();
            string pGmailPassword = ConfigurationManager.AppSettings["MailServerPassword"].ToString();
            System.Net.Mail.MailMessage myMail = new System.Net.Mail.MailMessage();
            MailAddress fromGmailEmail = new MailAddress(pGmailEmail);
            myMail.From = fromGmailEmail;
            myMail.To.Add(ConfigurationManager.AppSettings["TxRx_ExceptionEmail"].ToString());
            myMail.Subject = subject;
            myMail.IsBodyHtml = true;
            myMail.Body = message;
            myMail.Priority = System.Net.Mail.MailPriority.High;
            SmtpClient mSmtpClient = new SmtpClient();
            string host = ConfigurationManager.AppSettings["SMTPServerIP"].ToString();
            IPHostEntry he = Dns.GetHostEntry(host);
            IPAddress[] ip_addrs = he.AddressList;
            if (ip_addrs.Length > 0)
            {
                mSmtpClient.Host = ip_addrs[0].ToString();
            }
            else
            {
                mSmtpClient.Host = host;
            }
            mSmtpClient.Port = 25;
            mSmtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            mSmtpClient.Credentials = new NetworkCredential(pGmailEmail, pGmailPassword);
            mSmtpClient.Send(myMail);
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    public bool SendSMS(string Mobileno, string textmessage)
    {
         HttpWebRequest request;
        Stream dataStream;
        request = (HttpWebRequest)WebRequest.Create("http://msdgweb.mgov.gov.in/esms/sendsmsrequest");
        request.ProtocolVersion = HttpVersion.Version10;       
        ((HttpWebRequest)request).UserAgent = "Mozilla/4.0 (compatible; MSIE 5.0; Windows 98; DigExt)";
        request.Method = "POST";
        try
        {
            string msg = textmessage.ToString();
            string smsto = Mobileno.ToString();
            String query = "username=" + HttpUtility.UrlEncode("fssai", Encoding.UTF8)
                + "&password=" + HttpUtility.UrlEncode("welcome@123", Encoding.UTF8)
               + "&smsservicetype=" + HttpUtility.UrlEncode("singlemsg", Encoding.UTF8)
                + "&content=" + HttpUtility.UrlEncode(msg, Encoding.UTF8) + "&mobileno="
                + HttpUtility.UrlEncode(smsto, Encoding.UTF8) + "&senderid="
                + HttpUtility.UrlEncode("eFSSAI", Encoding.UTF8);
            byte[] byteArray = Encoding.ASCII.GetBytes(query);
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = byteArray.Length;

            dataStream = request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();
            WebResponse response = request.GetResponse();
            String Status = ((HttpWebResponse)response).StatusDescription;
            dataStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(dataStream);
            string responseFromServer = reader.ReadToEnd();
            reader.Close();
            dataStream.Close();
            response.Close();
            return true;
        }
        catch
        {
            return false;
        }
    }
    public bool SendSMSWCF(string textmessage)
    {
        HttpWebRequest request;
        Stream dataStream;
        request = (HttpWebRequest)WebRequest.Create("http://msdgweb.mgov.gov.in/esms/sendsmsrequest");
        request.ProtocolVersion = HttpVersion.Version10;
        ((HttpWebRequest)request).UserAgent = "Mozilla/4.0 (compatible; MSIE 5.0; Windows 98; DigExt)";
        request.Method = "POST";
        try
        {
            string msg = textmessage.ToString();
            string smsto = ConfigurationManager.AppSettings["TxRx_ExceptionMobile"].ToString();
            String query = "username=" + HttpUtility.UrlEncode("fssai", Encoding.UTF8)
                + "&password=" + HttpUtility.UrlEncode("welcome@123", Encoding.UTF8)
               + "&smsservicetype=" + HttpUtility.UrlEncode("singlemsg", Encoding.UTF8)
                + "&content=" + HttpUtility.UrlEncode(msg, Encoding.UTF8) + "&mobileno="
                + HttpUtility.UrlEncode(smsto, Encoding.UTF8) + "&senderid="
                + HttpUtility.UrlEncode("eFSSAI", Encoding.UTF8);
            byte[] byteArray = Encoding.ASCII.GetBytes(query);
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = byteArray.Length;

            dataStream = request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();
            WebResponse response = request.GetResponse();
            String Status = ((HttpWebResponse)response).StatusDescription;
            dataStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(dataStream);
            string responseFromServer = reader.ReadToEnd();
            reader.Close();
            dataStream.Close();
            response.Close();
            return true;
        }
        catch(Exception ex)
        {
            return false;
        }
    }
}
