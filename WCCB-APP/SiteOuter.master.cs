using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;

public partial class SiteOuter : System.Web.UI.MasterPage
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

            responseCookie.Path = Request.ApplicationPath; // added for path in cookie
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
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "MyScript", "alert('Session                                         //Expired!!');location.href=('../Default.aspx')", true);
                  Response.Redirect("~/error.htm");
                    return;
                }
            }
            //*****************End****************//

            #region in Page Load


            string QryString = "";
            string SessionID = "";

            if (Session["ReqID"] != null)
                SessionID = Session["ReqID"].ToString();
            if (Request.QueryString["ReqID"] != null)
                QryString = Request.QueryString["ReqID"].ToString();

            string pageurl = this.Page.ToString().Substring(4, this.Page.ToString().Substring(4).Length - 5) + ".aspx";


            if (SessionID != "" && QryString != "")
            {
                if (QryString != SessionID)
                {
                    Response.Redirect("~/error.htm");
                }
            }

            GenerateReqID();

            #endregion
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
            if (!this.Request.QueryString.AllKeys.Contains("ReqID") && !this.IsPostBack)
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
   
}
