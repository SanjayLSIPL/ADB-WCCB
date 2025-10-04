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
using System.Text;
using FSSAI_ImportLogin;
using ReTest;
public partial class AO_ReTest_ApprovePayment : System.Web.UI.Page
{
    string AOID, ConsignmentID = "", SourceC = "", DDAmount = "", DDIssuedBank = "", DraftNo = "", DDIssueFrmDate = "", DDIssueToDate = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            Payments();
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
    void Payments()
    {
        /// <summary>
        /// Purpose                     : Function to bind the COMMODITY details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Mukesh on 18-10-2012
        /// </summary>
        ER.Visible = false;
        lbl_ER.Text = "";
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindReTestCase_forPaymentApproval(Session["AOID"].ToString(), ConsignmentID, SourceC, DDAmount, DDIssuedBank, DraftNo, DDIssueFrmDate, DDIssueToDate);
            client.Close();
            GV_Payment.DataSource = ds;
            GV_Payment.DataBind();

            drpSrchSourceCountry.DataSource = ds.Tables[1];
            drpSrchSourceCountry.DataTextField = "Country_Name";
            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));

        }

        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "Error Occurred While Loading The Page";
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
            ds.Dispose();
            ds = null;
        }
    }
    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow Grow = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnCID = (HiddenField)Grow.FindControl("hdnAppID1");
        HiddenField hdnItemCode = (HiddenField)Grow.FindControl("hdnItemCode");
        Session["CID_A"] = hdnCID.Value.ToString();
        Session["ItemCode_R"] = hdnItemCode.Value;
        Response.Redirect("Retest_DraftPaymentProcess.aspx");
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : Function to search the COMMODITY details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Mukesh on 18-10-2012
        /// </summary>
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        if (txtSrchAppID.Text == "ICA2012110000XXXX")
        {
            ConsignmentID = "";
        }
        else
        {
            ConsignmentID = txtSrchAppID.Text.Trim();
        }
        if (drpSrchSourceCountry.SelectedValue.ToString() == "0")
        {
            SourceC = "";
        }
        else
        {
            SourceC = drpSrchSourceCountry.SelectedValue.ToString();
        }
        if (txtDDAmount.Text == "12345...")
        {
            DDAmount = "";
        }
        else
        {
            DDAmount = txtDDAmount.Text.Trim();
        }
        if (txtDDIssueBank.Text == "For Ex.State Bank of India.")
        {
            DDIssuedBank = "";
        }
        else
        {
            DDIssuedBank = txtDDIssueBank.Text;
        }

        if (txtDDissueFrmDate.Text == "DD/MM/YYYY")
        {
            DDIssueFrmDate = "";
        }
        else
        {
            DDIssueFrmDate = txtDDissueFrmDate.Text;

        }
        if (txtDDissueToDate.Text == "DD/MM/YYYY")
        {
            DDIssueToDate = "";
        }
        else
        {
            DDIssueToDate = txtDDissueToDate.Text;
        }
        if (txtDraftNo.Text == "123456")
        {
            DraftNo = "";
        }
        else
        {
            DraftNo = txtDraftNo.Text.Trim();
        }

        try
        {
            client.Open();
            ds = client.BindReTestCase_forPaymentApproval(Session["AOID"].ToString(), ConsignmentID, SourceC, DDAmount, DDIssuedBank, DraftNo, DDIssueFrmDate, DDIssueToDate);
            client.Close();
            GV_Payment.DataSource = ds;
            GV_Payment.DataBind();
        }

        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "Error Occurred While Loading The Page";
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
            ds.Dispose();
            ds = null;
        }
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        Payments();
    }
}
