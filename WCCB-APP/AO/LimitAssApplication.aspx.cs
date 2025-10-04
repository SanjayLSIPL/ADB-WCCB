using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using FSSAI_Officer;
using FSSAI_ImportLogin;
using System.Globalization;

public partial class AO_LimitAssApplication : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindApplications();
        }
        else
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
        }
    }


    private void BindApplications()
    {
        /// <summary>
        /// Purpose                     : To get the details of visual insp not done.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            DataSet ds = Client.GetViNotDoneApp(Session["AOID"].ToString());
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                GvVinotdone.DataSource = ds.Tables[0];
                GvVinotdone.DataBind();
            }
            else
            {
                GvVinotdone.DataSource = null;
                GvVinotdone.DataBind();
            }
            
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    protected void ProcessClick(object sender, EventArgs e)
    {
        LinkButton linkAcknowledge = (LinkButton)sender;
        Label lblConsignId = (Label)linkAcknowledge.FindControl("lblConsignId");
        Label CfsLoc = (Label)linkAcknowledge.FindControl("CfsLoc");
        HiddenField hdnFlag = (HiddenField)linkAcknowledge.FindControl("hdnFlag");
        Session["VIConsID"] = lblConsignId.Text;
        Session["VICfsLoc"] = CfsLoc.Text;
        if (hdnFlag.Value == "Y")
        {
            string message = "CHA/Importer has not submitted Supporting Document";

            ScriptManager.RegisterStartupScript(linkAcknowledge, this.GetType(), "Popup", "alert('" + message + "');", true);
        }
        else if (hdnFlag.Value == "N/A")
        {
            Response.Redirect("ViewCHASupDocClr.aspx");
        }

        else { Response.Redirect("ViewCHASupDoc.aspx"); }
       
    }
}