using FSSAI_ImportLogin;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
public partial class SiteInner : System.Web.UI.MasterPage
{

    //CSRF 28/01/2019 MANOJ

    private const string AntiXsrfTokenKey = "__AntiXsrfToken";
    private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";
    private string _antiXsrfTokenValue;


    protected void Page_Init(object sender, EventArgs e)
    {
        var requestCookie = Request.Cookies[AntiXsrfTokenKey];
        Guid requestCookieGuidValue;
        if (requestCookie != null && Guid.TryParse(requestCookie.Value, out requestCookieGuidValue))
        {
            _antiXsrfTokenValue = requestCookie.Value;
            Page.ViewStateUserKey = _antiXsrfTokenValue;
        }
        else
        {
            _antiXsrfTokenValue = Session.SessionID; // Guid.NewGuid().ToString("N");
            Page.ViewStateUserKey = _antiXsrfTokenValue;
            var responseCookie = new HttpCookie(AntiXsrfTokenKey) { HttpOnly = true, Value = _antiXsrfTokenValue };
            if (FormsAuthentication.RequireSSL && Request.IsSecureConnection)
                responseCookie.Secure = true;

            responseCookie.Path = "Application"; // added for path in cookie
            Response.Cookies.Set(responseCookie);

        }
        Page.PreLoad += master_Page_PreLoad;
    }

    protected void master_Page_PreLoad(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //Set Anti-XSRF token
            ViewState[AntiXsrfTokenKey] = Session.SessionID;// Page.ViewStateUserKey;

            //If a user name is assigned, set the user name
            ViewState[AntiXsrfUserNameKey] =
            Context.User.Identity.Name ?? String.Empty;

        }
        else
        {
            //Validate the Anti-XSRF token
            if ((string)ViewState[AntiXsrfTokenKey] != _antiXsrfTokenValue
            || (string)ViewState[AntiXsrfUserNameKey] !=
            (Context.User.Identity.Name ?? String.Empty))
            {
                throw new InvalidOperationException("Validation of Anti-XSRF token failed.");
            }
        }
    }
    //CSRF 28/01/2019 MANOJ

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERTYPE"] == null || Session["USERTYPE"].ToString() == "")
        {
            Response.Redirect("../Home.aspx");
        }
        else
        {

            if (!IsPostBack)
            {
                //CSRF 28/01/2019 MANOJ
                if ((HttpContext.Current.Request.UrlReferrer == null || HttpContext.Current.Request.Url.Host != HttpContext.Current.Request.UrlReferrer.Host))
                {
                    HttpContext.Current.Response.Redirect("~/error.aspx", false);
                }


                //*****************Added By Jitendra as on 19.09.2014****************//
                if (Session["USERID"] != null && Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null)
                {
                    if (!Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
                    {
                        Session.RemoveAll();
                        Session.Clear();
                        Session.Abandon();
                        HandleSessionFixation();
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "MyScript", "alert('Session                                           //Expired!!');location.href=('../Default.aspx')", true);
                        Response.Redirect("~/error.htm");
                        return;
                    }
                }
                //*****************End****************//

                #region Request ID in Page Load


                string QryString = "";
                string SessionID = "";

                if (Session["ReqID"] != null)
                    SessionID = Session["ReqID"].ToString();
                if (Request.QueryString["ReqID"] != null)
                    QryString = Request.QueryString["ReqID"].ToString();

                string pageurl = this.Page.ToString().Substring(4,
        this.Page.ToString().Substring(4).Length - 5) + ".aspx";


                if (SessionID != "" && QryString != "")
                {
                    if (QryString != SessionID)
                    {
                        Response.Redirect("~/error.htm");
                    }
                }

                GenerateReqID();

                #endregion

                if ((Request.UserAgent.IndexOf("AppleWebKit") > 0) || (Request.UserAgent.IndexOf("Unknown") > 0) || (Request.UserAgent.IndexOf("Chrome") > 0))
                {
                    Request.Browser.Adapters.Clear();
                }

                ENCClass objcls = new ENCClass();


                string FullName = Session["FULLNAME"].ToString();
                string PortID1 = "";
                string PortId = "";

                try
                {
                    FullName = Session["FULLNAME"].ToString().Substring(0, Session["FULLNAME"].ToString().IndexOf('['));
                }
                catch
                {
                    FullName = Session["FULLNAME"].ToString();
                }


                if (Session["PortID"] != null && Session["PortID"].ToString() != "")
                {
                    PortID1 = Session["PortID"].ToString();

                }


                FullName = FullName.Replace('.', ' ');
                //string Login = objcls.endecrypt_Cs(true, Session["USERID"].ToString());
                //string UName = objcls.endecrypt_Cs(true, FullName);
                //string Desig = objcls.endecrypt_Cs(true, Session["USERTYPE"].ToString());
                //string mob = objcls.endecrypt_Cs(true, "Mob No");
                //string mod = objcls.endecrypt_Cs(true, Session["USERTYPE"].ToString());
                //string HELPDESK = objcls.endecrypt_Cs(true, "ICS");
                //string Email = objcls.endecrypt_Cs(true, "Email");


                string Login = Session["USERID"].ToString().Trim();//objcls.Encryption(Session["USERID"].ToString().Trim());
                string UName = FullName.Trim();//objcls.Encryption(FullName.Trim());

                string mod = Session["USERTYPE"].ToString().Trim();// objcls.Encryption(Session["USERTYPE"].ToString().Trim());
                //if (PortID1 != "")
                //{
                //    PortId = objcls.Encryption(PortID1);
                //}
                //else
                //{
                //    PortId = PortID1;
                //}

                int count = 0;//GethelpDeskCount();
              //  lblCountPending.Text = "(" + count.ToString() + ")";

                string HELPDESK = "FICS";//objcls.Encryption("ICS");

                //if (FullName != "Administrator")
                //{
                //    HyperlnkHlpDsk.HRef = "http://fics.fssai.gov.in/HelpDesk/NewIssue.aspx?Login=" + Login.Trim() + "&UName=" + UName.Trim() + "&mod=" + mod.Trim() + "&HELPDESK=" + HELPDESK.Trim() + "&PortID=" + PortID1.Trim();
                //}
                //else
                //{
                //    HyperlnkHlpDsk.HRef = "http://fics.fssai.gov.in/HelpDesk/ForApproval.aspx?Login=" + Login.Trim() + "&UName=" + UName.Trim() + "&Desig=" + "&mod=" + mod.Trim() + "&HELPDESK=" + HELPDESK.Trim();
                //}

                //            SELECT COUNT(*) FROM HELPDESK_FICS_2014..HelpDesk_Details WHERE ActionRequiredBy ='Authorized officer' AND LoginID ='anilmehta'
                //SELECT COUNT(*) FROM HELPDESK_FICS_2014..HelpDesk_Details WHERE ActionRequiredBy ='Operator' AND LoginID ='AAAFP0495QCH002'


            }

            //if (Session["FULLNAME"].ToString().Length > 0)
            //{
            //    lblLoggedinas.Visible = true;
            //    lblLoggedinas.Text = Session["FULLNAME"].ToString();

            //}
            //else
            //{
            //    lblLoggedinas.Visible = true;
            //    lblLoggedinas.Text = Session["FULLNAME"].ToString();
            //}
        }

        try
        {
            string User = Session["USERTYPE"].ToString();
            lbl_LoggedIn.Text = Session["FULLNAME"].ToString();
            FSSAI_ImportLoginClient Menuclient = new FSSAI_ImportLoginClient();
            CommonFunctions CF = new CommonFunctions();

            DataSet ds = new DataSet();
            ds = Menuclient.GetUserMenu(Session["USERTYPE"].ToString());
            Menuclient.Close();

            Session["Menu"] = ds;
            //HyperlnkHlpDsk

            if (User == "FAO")
            {
                hypForum.Visible = true;
            }
            else
            {
                hypForum.Visible = false;
            }


            string path = HttpContext.Current.Request.Url.AbsolutePath;
            string[] PageUrl = path.Split('/');
            int aaa = PageUrl.Length;
            string b = PageUrl[aaa - 1];
            string expression = "MenuURL = '" + b + "'";
            string exp1 = "ApplicationFormName = '" + b + "'";
            string PgName = string.Empty;
            DataRow[] rows;
            try
            {

                rows = ds.Tables[0].Select(expression);
                PgName = rows[0]["HD"].ToString();
                Session["PageHeader"] = PgName; //PgName;
                lbl_PageHeader.Text = Session["PageHeader"].ToString();



            }
            catch (Exception)
            {
                try
                {
                    rows = ds.Tables[0].Select(exp1);
                    PgName = rows[0]["HD"].ToString();
                    Session["PageHeader"] = PgName; //PgName;
                }
                catch (Exception)
                {
                    Session["PageHeader"] = "";
                }
                lbl_PageHeader.Text = Session["PageHeader"].ToString();

            }


        }
        catch (Exception)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('FATAL ERROR HAS OCURRED, PLEASE TRY AGAIN. IF THE PROBLEM PERSISTS INFORM FICS SUPPORT TEAM!')", true);
        }

    }

    #region RequestID onInit and Generation
    /// <summary>
    /// Developed For : Override OnInit Code For Request ID
    /// Developed By  : Kusum
    /// Developed On  : 5th June 2013
    /// </summary>

    protected override void OnInit(EventArgs e)
    {
        Uri myReferrer = Request.UrlReferrer;
        string Referrer = "";
        string pageName = "";
        if (myReferrer != null)
        {
            Referrer = myReferrer.ToString();
        }

        pageName = this.Page.ToString().Substring(4,
this.Page.ToString().Substring(4).Length - 5) + ".aspx";

        if (pageName.ToLower() == "userlogin_login.aspx" || Referrer != "")
        {
            if (Session["ReqID"] == null)
            {
                GenerateReqID();
            }
            base.OnInit(e);
            if (!this.Request.QueryString.AllKeys.Contains("ReqID") &&
!this.IsPostBack)
            {
                string url = this.Request.Url.ToString();

                this.Response.Redirect(string.Format("{0}{1}ReqID={2}", url,
                url.EndsWith(".aspx") ? "?" : "&", Session["ReqID"].ToString()));
            }
        }

    }


    /// <summary>
    /// Developed For : Request ID Generation Method
    /// Developed By  : Kusum
    /// Developed On  : 5th June 2013
    /// </summary>

    void GenerateReqID()
    {
        Random rand = new Random((int)DateTime.Now.Ticks);
        int numIterations = 0;
        numIterations = rand.Next(10000000, 99999999);
        Session["ReqID"] = numIterations.ToString();
    }

    #endregion

    public int GethelpDeskCount()
    {
        int count = 0;
        DataSet ds = new DataSet();
        string PORTNAME = "";
        try
        {
            if (Session["PortID"] != null)
            {
                PORTNAME = Session["PortID"].ToString();
            }

            FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
            CommonFunctions CF = new CommonFunctions();

            client.Open();
            ds = client.GethelpDeskCount(Session["USERTYPE"].ToString(), Session["USERID"].ToString(), PORTNAME);
            client.Close();

            count = Convert.ToInt32(ds.Tables[0].Rows[0]["Num"].ToString());
            return count;
        }
        catch
        {
            return count;
        }
        finally
        {
            ds.Dispose();
        }


    }

    #region HandleSessionFixation
    //*****************Added By Jitendra as on 19.09.2014****************//
    protected void HandleSessionFixation()
    {
        for (int i = 0; i < Request.Cookies.Count; i++)
        {
            HttpCookie myCookie = default(HttpCookie);
            myCookie = Request.Cookies[i];
            myCookie.Value = string.Empty;
            myCookie.Expires = DateTime.Now.AddDays(-1);
            Response.Cookies.Set(myCookie);
        }
    }
    //**********************************************************************//
    #endregion

    //created by nandan rai(28/07/2015)

    protected void LnkLogout_Click(object sender, EventArgs e)
    {
        Session.Abandon();
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetExpires(DateTime.Now.AddSeconds(-1));
        Response.Cache.SetNoStore();
        FormsAuthentication.SignOut();
        Session.RemoveAll();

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
        Response.Redirect("~/Logout.aspx", true);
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
}
