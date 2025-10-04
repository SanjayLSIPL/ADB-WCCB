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
using FSSAI_ImportLogin;
using ReTest;

public partial class AO_Retest_SampleFarwardtoLab : System.Web.UI.Page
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
                BindAppForApprovalofDraftPayment();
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
    void BindAppForApprovalofDraftPayment()
    {
        /// <summary>
        /// Purpose                     : Function to bind the retest samples to be forwarded to lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Mukesh on 18-10-2012
        /// </summary>
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindSample_forForwarding_toLab(Session["AOID"].ToString(), ConsignmentID, SampleID, Applicant, Importer);
            client.Close();

            grd_RetestFWDLab.DataSource = ds.Tables[0];
            grd_RetestFWDLab.DataBind();

            Session["LAB"] = ds.Tables[1];
            Session["TESTS"] = ds.Tables[2];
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
    protected void lnk_Process_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : Redirection to Process Page : Forward Sample to Lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Oct 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Mukesh on 18-10-2012
        /// </summary>
        LinkButton lnk = (LinkButton)sender;
        GridViewRow Grow = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnBOE = (HiddenField)Grow.FindControl("hdn_BOE");
        HiddenField hdnHS = (HiddenField)Grow.FindControl("hdn_HS");
        HiddenField hdnAppID = (HiddenField)Grow.FindControl("hdn_CID");
        HiddenField hdnSam = (HiddenField)Grow.FindControl("hdn_Sam");

        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["CID_A"] = hdnAppID.Value;
        Session["SAM"] = hdnSam.Value;
        Response.Redirect("Retest_SampleFarwardtoLabProcess.aspx");


    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        if (txtAppsearchID.Text == "AAACL1251FCHXXX")
        {
            ConsignmentID = "";
        }
        else
        {
            ConsignmentID = txtAppsearchID.Text;
        }
        if (txtSampleID.Text == "RT20111100000XXX")
        {
            SampleID = "";
        }
        else
        {
            SampleID = txtSampleID.Text;
        }
        if (txtAppliedBy.Text == "For Ex.XYZ PVT LTD.")
        {
            Applicant = "";
        }
        else
        {
            Applicant = txtAppliedBy.Text;
        }
        if (txtImpoterName.Text == "For Ex.XYZ PVT LTD.")
        {
            Importer = "";
        }
        else
        {
            Importer = txtImpoterName.Text;
        }
        try
        {
            client.Open();
            ds = client.BindSample_forForwarding_toLab(Session["AOID"].ToString(), ConsignmentID.Trim (), SampleID, Applicant, Importer);
            client.Close();

            grd_RetestFWDLab.DataSource = ds.Tables[0];
            grd_RetestFWDLab.DataBind();

            Session["LAB"] = ds.Tables[1];
            Session["TESTS"] = ds.Tables[2];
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
        BindAppForApprovalofDraftPayment();
    }

   protected void grd_RetestFWDLab_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_RetestFWDLab.PageIndex = e.NewPageIndex;
        BindAppForApprovalofDraftPayment();
    }

}
