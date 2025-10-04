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

public partial class AO_ReTest_ListPendingNOC : System.Web.UI.Page
{
    string ConsignmentID = "", SampleID = "", Applicant = "", Importer = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindSampleforIssue_ofNOC();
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
    private void BindSampleforIssue_ofNOC()
    {
        /// <summary>
        /// Purpose                     : To bind the List Of Application(s) For Which noc has to be generated.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>

        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindSample_forIssue_ofNOC(Session["AOID"].ToString(), ConsignmentID, SampleID, Applicant, Importer);
            client.Close();

            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();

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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected void lnk_ProcessNOC_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow Grow = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnBOE = (HiddenField)Grow.FindControl("hdnBOE");
        HiddenField hdnHS = (HiddenField)Grow.FindControl("hdnHS");
        HiddenField hdnAppID = (HiddenField)Grow.FindControl("hdnAppID");
        HiddenField hdnItem = (HiddenField)Grow.FindControl("hdnItem");
        HiddenField hdnSampleID = (HiddenField)Grow.FindControl("hdnSampleID");        

        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["App_ID"] = hdnAppID.Value;
        Session["Item"] = hdnItem.Value;
        Session["SampleID"] = hdnSampleID.Value;

        Response.Redirect("Retest_NOCEntry.aspx");

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To search the List Of Application(s) For Which noc has to be generated.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        ReTestClient client = new ReTestClient();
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
        if (txtSampleID.Text == "RT20111100000xxx")
        {
            SampleID = "";
        }
        else
        {
            SampleID = txtSampleID.Text.Trim();
        }
        if (txtAppliedBy.Text == "For Ex.XYZ PVT LTD.")
        {
            Applicant = "";
        }
        else
        {
            Applicant = txtAppliedBy.Text.Trim();
        }
        if (txtImpoterName.Text == "For Ex.XYZ PVT LTD.")
        {
            Importer = "";
        }
        else
        {
            Importer = txtImpoterName.Text.Trim();
        }

        try
        {
            client.Open();
            DataSet ds = client.BindSample_forIssue_ofNOC(Session["AOID"].ToString(), ConsignmentID, SampleID, Applicant, Importer);
            client.Close();

            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();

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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindSampleforIssue_ofNOC();
    }
}
