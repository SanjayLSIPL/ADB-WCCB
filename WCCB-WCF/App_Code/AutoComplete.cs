using System;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using DALClassLibraryLogicsoft;
using System.Data;

/// <summary>
/// Summary description for AutoComplete
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class AutoComplete : System.Web.Services.WebService
{
    CommonFunction cf = new CommonFunction();
    MyConnectionString objcon = new MyConnectionString();

    public AutoComplete()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld()
    {
        return "Hello World";
    }

    [WebMethod]
    public string[] GetCompletionListIECODE(string prefixText, int count)
    {
        string myconnection = objcon.Constring;
        string sql = "Auto_Complete";
        string[,] param = { { "@Qtype", "1" }, { "@IECODE", prefixText } };
        DataTable dt = cf.Execute_DTSPQuery(myconnection, 0, sql, param);
        string[] items = new string[dt.Rows.Count];
        string[] value = new string[dt.Rows.Count];
        string[,] NewItem = new string[dt.Rows.Count, dt.Rows.Count];

        int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            items.SetValue(dr["ComapnyName"].ToString(), i);
            value.SetValue(dr["IECODE"].ToString(), i);
            i++;
        }
        return value;
    }


    [WebMethod]
    public string[] GetCompletionListHSCODE(string prefixText, int count)
    {
        string myconnection = objcon.Constring;
        string sql = "Auto_Complete";
        string[,] param = { { "@Qtype", "2" }, { "@HSCODE", prefixText } };
        DataTable dt = cf.Execute_DTSPQuery(myconnection, 0, sql, param);
        string[] items = new string[dt.Rows.Count];
        string[] value = new string[dt.Rows.Count];
        string[,] NewItem = new string[dt.Rows.Count, dt.Rows.Count];

        int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            items.SetValue(dr["DESC"].ToString(), i);
            value.SetValue(dr["HSCODE"].ToString(), i);
            i++;
        }
        return value;
    }

    [WebMethod]
    public string[] GetCHARepresentative(string prefixText, int count, string contextKey)
    {
        string myconnection = objcon.Constring;
        string sql = "Auto_Complete";
        string[,] param = { { "@Qtype", "3" }, { "@CHARep", prefixText }, { "@CHALic", contextKey } };
        DataTable dt = cf.Execute_DTSPQuery(myconnection, 0, sql, param);
        string[] items = new string[dt.Rows.Count];
        string[] value = new string[dt.Rows.Count];
        string[,] NewItem = new string[dt.Rows.Count, dt.Rows.Count];

        int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            items.SetValue(dr["Name"].ToString(), i);
            value.SetValue(dr["Name"].ToString(), i);
            i++;
        }
        return value;
    }
}

