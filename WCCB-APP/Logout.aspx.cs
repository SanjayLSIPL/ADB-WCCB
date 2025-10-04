using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Collections.Generic;
using FSSAI_ImportLogin;

public partial class Logout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LogSuccess"] != null)
        {
            FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
            CommonFunctions CF = new CommonFunctions();
            try
            {
                client.Open();
                int a = client.IPtrackUp(Session["USERID"].ToString(), Session["IP"].ToString(), Session["Time"].ToString());
                client.Close();

            }
            catch (Exception Ex)
            {
                string PageName = System.IO.Path.GetFileName(Request.Path);
                string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
                string ssn = Session["USERTYPE"].ToString();
                client.Open();
                int a = client.ErrorLog(PageName, Method_name, Ex.Message, ssn);
                client.Close();

            }

            finally
            {
                CF.WCFProxyHandlingContracts(ref client);
            }


        }
        if (Session["USERTYPE"] == null)
            Response.Redirect("Home.aspx");
        //if (Session["USERTYPE"] == null)
        //    Response.Redirect("Home.aspx");

        if (!IsPostBack)
        {
            //BlockCSRF obj = new BlockCSRF();
            //bool ValidFlag = obj.CheckInputPage(Request.QueryString["RequestID"].ToString(), Session["AdminRandomNumber"].ToString());

            //if (!ValidFlag)
            //{
            //    Session.Abandon();
            //    Response.Redirect("../csrfattack.htm");
            //}
            URLRandomNumber randomnumber = new URLRandomNumber();
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
        }

        string AppUser = Session["USERTYPE"].ToString();
        Session.Abandon();
        Session.RemoveAll();
        Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
        Response.Cookies.Clear();

        HttpCookie httpCookie;

        int iCookieCount = HttpContext.Current.Request.Cookies.Count;

        for (int i = 0; i < iCookieCount; i++)
        {

            httpCookie = new HttpCookie(HttpContext.Current.Request.Cookies[i].Name);
            httpCookie.Expires = DateTime.Now.AddDays(-1);
            httpCookie.Path = HttpContext.Current.Request.Cookies[i].Path;
            httpCookie.Domain = HttpContext.Current.Request.Cookies[i].Domain;
            httpCookie.Values.Clear();
            HttpContext.Current.Response.Cookies.Add(httpCookie);

        }

        ClearApplicationCache();

        Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.Redirect("Home.aspx");

    }

    public void ClearApplicationCache()
    {

        List<string> keys = new List<string>();

        // retrieve application Cache enumerator

        IDictionaryEnumerator enumerator = Cache.GetEnumerator();

        // copy all keys that currently exist in Cache

        while (enumerator.MoveNext())
        {

            keys.Add(enumerator.Key.ToString());

        }

        // delete every key from cache

        for (int i = 0; i < keys.Count; i++)
        {

            Cache.Remove(keys[i]);

        }

    }
    //protected void Page_Load(object sender, EventArgs e)
    //{
    //    Session.Abandon();
    //    Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
    //    Response.Cookies.Clear();

    //    HttpCookie httpCookie;

    //    int iCookieCount = HttpContext.Current.Request.Cookies.Count;

    //    for (int i = 0; i < iCookieCount; i++)
    //    {

    //        httpCookie = new HttpCookie(HttpContext.Current.Request.Cookies[i].Name);
    //        httpCookie.Expires = DateTime.Now.AddDays(-1);
    //        httpCookie.Path = HttpContext.Current.Request.Cookies[i].Path;
    //        httpCookie.Domain = HttpContext.Current.Request.Cookies[i].Domain;
    //        httpCookie.Values.Clear();
    //        HttpContext.Current.Response.Cookies.Add(httpCookie);

    //    }

    //    ClearApplicationCache();

    //    Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
    //    Response.Cache.SetCacheability(HttpCacheability.NoCache);
    //    Response.Cache.SetNoStore();
    //}
    //public void ClearApplicationCache()
    //{

    //    List<string> keys = new List<string>();

    //    // retrieve application Cache enumerator

    //    IDictionaryEnumerator enumerator = Cache.GetEnumerator();

    //    // copy all keys that currently exist in Cache

    //    while (enumerator.MoveNext())
    //    {

    //        keys.Add(enumerator.Key.ToString());

    //    }

    //    // delete every key from cache

    //    for (int i = 0; i < keys.Count; i++)
    //    {

    //        Cache.Remove(keys[i]);

    //    }

    //}

}
