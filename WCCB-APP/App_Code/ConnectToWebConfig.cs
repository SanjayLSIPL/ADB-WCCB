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
/// Summary description for ConnectToWebConfig
/// </summary>
public class ConnectToWebConfig
{

    public static string myDGFTURL = ConfigurationManager.AppSettings["DGFTURL"].ToString();
    public static string VIEW_MENU = ConfigurationManager.AppSettings["VIEW_MENU"].ToString();
    
    
    public static string ServiceUserName = ConfigurationManager.AppSettings["SUID"].ToString();
    public static string ServicePassword = ConfigurationManager.AppSettings["SPWD"].ToString();
    public static string OnlineRCMCAmount = ConfigurationManager.AppSettings["OnlineRCMCAmount"].ToString();
    public static string Responseurl = ConfigurationManager.AppSettings["Responseurl"].ToString();
    public static string ResponseurlRCAC = ConfigurationManager.AppSettings["ResponseurlRCAC"].ToString();
    public static string PrDiffMonth = ConfigurationManager.AppSettings["PrDiffMonth"].ToString();


    public static string FromEmailID = ConfigurationManager.AppSettings["FromEmailID"].ToString();
    public static string FromEmailPassword = ConfigurationManager.AppSettings["FromEmailPassword"].ToString();
    public static string FromEmailHost = ConfigurationManager.AppSettings["FromEmailHost"].ToString();
    public static string FromEmailPort = ConfigurationManager.AppSettings["FromEmailPort"].ToString();
    public static string IsSSLEnabled = ConfigurationManager.AppSettings["IsSSLEnabled"].ToString();  
    

	public ConnectToWebConfig()
	{
		//
		// TODO: Add constructor logic here
		//
	}
}
