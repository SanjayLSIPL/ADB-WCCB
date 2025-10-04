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
using ReTest;
using FSSAI_ImportLogin;

public partial class AO_ListRetest : System.Web.UI.Page
{
    string ConsignmentID = "", ImporterName = "", HsCode = "", BOE = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindSampleSentForPayment();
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
    void BindSampleSentForPayment()
    {
        /// <summary>
        /// Purpose                     : To List Of Retest Application(s) For Which payment is pending.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        ReTestClient Client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            DataSet ds = Client.BindNewReTestCase(Session["AOID"].ToString(), ConsignmentID, ImporterName, HsCode, BOE);
            Client.Close();
            grd_Retest.DataSource = ds;
            grd_Retest.DataBind();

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
    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow Grow = (GridViewRow)lnk.NamingContainer;
        HiddenField hdn_CID = (HiddenField)Grow.FindControl("hdnAppID");
        HiddenField hdn_HS = (HiddenField)Grow.FindControl("hdnHS");
        HiddenField hdn_ITEM = (HiddenField)Grow.FindControl("hdnItem");
        HiddenField hdn_BOE = (HiddenField)Grow.FindControl("hdnBOE");

        Session["BOE_RET"] = hdn_BOE.Value.ToString();
        Session["HS_RET"] = hdn_HS.Value.ToString();
        Session["CID_A"] = hdn_CID.Value.ToString();
        Session["ITEM__RET"] = hdn_ITEM.Value.ToString();

        Response.Redirect("../AO/ReTestApproval.aspx");
    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Search the List Of Retest Application(s) For Which payment is pending.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        ReTestClient Client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        if (txtAppsearchID.Text == "AAACL1251FCHXXX")
        {
            ConsignmentID = "";
        }
        else
        {
            ConsignmentID = txtAppsearchID.Text.Trim();
        }
        if (txtBOE.Text == "5710XXX")
        {
            BOE = "";
        }
        else
        {
            BOE = txtBOE.Text.Trim();
        }
        if (txtImporterName.Text == "Company Name")
        {
            ImporterName = "";
        }
        else
        {
            ImporterName = txtImporterName.Text.Trim();
        }
        if (txtHSCode.Text == "09070XXX")
        {
            HsCode = "";
        }
        else
        {
            HsCode = txtHSCode.Text.Trim();
        }

        try
        {
            Client.Open();
            DataSet ds = Client.BindNewReTestCase(Session["AOID"].ToString(), ConsignmentID, ImporterName, HsCode.Trim(), BOE);
            Client.Close();
            grd_Retest.DataSource = ds;
            grd_Retest.DataBind();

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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindSampleSentForPayment();
        ResetSearch();
    }
    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     : This function used to Reset all search control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        txtAppsearchID.Text = "";
        txtBOE.Text = "";
        txtHSCode.Text = "";
        txtImporterName.Text = "";

    }
}
