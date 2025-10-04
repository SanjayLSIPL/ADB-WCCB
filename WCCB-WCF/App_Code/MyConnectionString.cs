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
/// Summary description for MyConnectionString
/// </summary>
public class MyConnectionString
{
    EMitraEncryption EMEncry = new EMitraEncryption();
    public string Constring = ConfigurationManager.AppSettings["MyConnectionString"].ToString();
    //public string Constring1 = ConfigurationManager.AppSettings["MyConnectionString"].ToString();
    //public string Constring = "";
    public MyConnectionString()
     {
        //
        // TODO: Add constructor logic here
        //
        //Constring = EMEncry.Decrypt(Constring1);
    }
}
