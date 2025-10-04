using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

/// <summary>
/// Summary description for BlockCSRF
/// </summary>
public class BlockCSRF
{
    public BlockCSRF()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public bool CheckInputPage(string requestID, string sessionvalue)
    {
        //if (requestID.ToString() == sessionvalue.ToString())
        //{
        //    return true;
        //}
        //else
        //{ return false; }

        return true;
    }

    #region Email through Software
    public void SendEmailThroughSoftware(string ToEmailID, string subject, string Message)
    {
        string FromEmailID = ConnectToWebConfig.FromEmailID.ToString();
        string FromEmailPassword =ConnectToWebConfig.FromEmailPassword.ToString();
        string FromEmailHost =ConnectToWebConfig.FromEmailPort.ToString();
        int FromEmailPort =int.Parse(ConnectToWebConfig.FromEmailPort.ToString());
        bool IsSSLEnabled = bool.Parse(ConnectToWebConfig.IsSSLEnabled);


        //Create Mail Message Object with content that you want to send with mail.
        System.Net.Mail.MailMessage MyMailMessage = new System.Net.Mail.MailMessage();

        MyMailMessage.To.Add(ToEmailID);
        MyMailMessage.From = new System.Net.Mail.MailAddress(FromEmailID);
        MyMailMessage.Subject = subject;
        MyMailMessage.Body = Message;
        MyMailMessage.IsBodyHtml = false;

        //Proper Authentication Details need to be passed when sending email from gmail
        System.Net.NetworkCredential mailAuthentication = new System.Net.NetworkCredential();
        mailAuthentication.UserName = FromEmailID;
        mailAuthentication.Password = FromEmailPassword;

        //Smtp Mail server Settings.
        System.Net.Mail.SmtpClient mailClient = new System.Net.Mail.SmtpClient();
        mailClient.Host = FromEmailHost;
        mailClient.Port = FromEmailPort;


        //Enable SSL
       // mailClient.EnableSsl = IsSSLEnabled;
        mailClient.EnableSsl = false;

        mailClient.UseDefaultCredentials = false;

        mailClient.Credentials = mailAuthentication;

        mailClient.Send(MyMailMessage);

    }
    #endregion

}
