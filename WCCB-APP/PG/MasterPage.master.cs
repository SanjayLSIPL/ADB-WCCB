using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FSSAI_ImportLogin;

public partial class MasterPage : System.Web.UI.MasterPage
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((Request.UserAgent.IndexOf("AppleWebKit") > 0) || (Request.UserAgent.IndexOf("Unknown") > 0) || (Request.UserAgent.IndexOf("Chrome") > 0))
            {
                Request.Browser.Adapters.Clear();
            }
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

        Session["AppStatus"] = ConfigurationManager.AppSettings["AppStatus"].ToString();
        string Ast = ConfigurationManager.AppSettings["AppStatus"].ToString();
        if (Ast == "0")
        {
            Response.Redirect("../Maintenance.html");
        }
        else if (Ast == "1")
        {


            if (Session["USERID"] != null)
            {
                FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
                CommonFunctions CF = new CommonFunctions();
                try
                {

                    client.Open();
                    DataSet ds = client.GetLastLogin(Session["USERID"].ToString());
                    dlt.DataSource = ds;
                    dlt.DataBind();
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
                    CF.WCFProxyHandlingContracts(client);
                }


                div_Login.Visible = true;

                if (!IsPostBack)
                {
                    if ((Request.UserAgent.IndexOf("AppleWebKit") > 0) || (Request.UserAgent.IndexOf("Unknown") > 0) || (Request.UserAgent.IndexOf("Chrome") > 0))
                    {
                        Request.Browser.Adapters.Clear();
                    }

                    ENCClass objcls = new ENCClass();

                    string FullName = Session["FULLNAME"].ToString();
                    try
                    {
                        FullName = Session["FULLNAME"].ToString().Substring(0, Session["FULLNAME"].ToString().IndexOf('['));
                    }
                    catch
                    {
                        FullName = Session["FULLNAME"].ToString();
                    }
                    FullName = FullName.Replace('.', ' ');
                    string Login = objcls.endecrypt_Cs(true, Session["USERID"].ToString());
                    string UName = objcls.endecrypt_Cs(true, FullName);
                    string Desig = objcls.endecrypt_Cs(true, Session["USERTYPE"].ToString());
                    string mob = objcls.endecrypt_Cs(true, "Mob No");
                    string mod = objcls.endecrypt_Cs(true, Session["USERTYPE"].ToString());
                    string HELPDESK = objcls.endecrypt_Cs(true, "ICS");
                    string Email = objcls.endecrypt_Cs(true, "Email");

                    lnk.Attributes.Add("href", "javascript:void(0);");
                    lnk.Attributes.Add("onclick", "javascript:OpenWindowBig('http://fics.fssai.gov.in/HelpDesk/NewIssue.aspx?Login=" + Login + "&UName=" + UName + "&Desig=" + Desig + "&mob=" + mob + "&mod=" + mod + "&Email=" + Email + "&HELPDESK=" + HELPDESK + "')");
                }

                if (Session["FULLNAME"].ToString().Length > 0)
                {
                    lblLoggedinas.Visible = true;
                    lblLoggedinas.Text = Session["FULLNAME"].ToString();

                }
                else
                {
                    lblLoggedinas.Visible = true;
                    lblLoggedinas.Text = Session["FULLNAME"].ToString();
                }

                //if (Session["USERTYPE"] == "CHA")
                //{
                //    menuCHA.Visible = true;

                //}
                //if (Session["USERTYPE"] == "FAO")
                //{
                //    AoMenu.Visible = true;
                //}
                //if (Session["USERTYPE"] == "LAB")
                //{
                //    menuLab.Visible = true;
                //}
                //if (Session["USERTYPE"] == "INS")
                //{
                //    menuIns.Visible = true;
                //}
                //if (Session["USERTYPE"] == "IMP")
                //{
                //    menuImp.Visible = true;
                //}
                //if (Session["USERTYPE"] == "ADM")
                //{
                //    menuAdm.Visible = true;
                //}

                //AfterLoginLink.Visible = true;
            }
            else
            {
                // AfterLoginLink.Visible = false;
            }


        }
    }
}
