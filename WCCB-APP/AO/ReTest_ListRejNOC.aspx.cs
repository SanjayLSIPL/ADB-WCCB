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
using System.Globalization;
using ReTest;
using FSSAI_ImportLogin;

public partial class AO_ReTest_ListRejNOC : System.Web.UI.Page
{
    string AOID;
    DataSet ds;
    string ConsignmentID = "", BOE = "", Applicant = "", Importer = "";

    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            AOID = Session["AOID"].ToString();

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
    private void BindAppForApprovalofDraftPayment()
    {

        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        ds = new DataSet();

        try
        {
            client.Open();
            ds = client.Bind_Rejected_NOC(AOID, ConsignmentID, BOE, Applicant, Importer);
            client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                GV_Payment.DataSource = ds.Tables[0];
                GV_Payment.DataBind();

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
            CF.WCFProxyHandlingContracts(ref  client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }
    protected void lnk_ViewRP_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;

        HiddenField hdnBOE = (HiddenField)lnk.FindControl("hdnBOE");
        HiddenField hdnHS = (HiddenField)lnk.FindControl("hdnHS");
        HiddenField hdnAppID = (HiddenField)lnk.FindControl("hdnAppID");
        HiddenField hdnItem = (HiddenField)lnk.FindControl("hdnItem");

        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["App_ID"] = hdnAppID.Value;
        Session["Item"] = hdnItem.Value;


        Response.Redirect("ReTest_LabReport.aspx");
    }
    protected void lnkAction_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;

        HiddenField hdnBOE = (HiddenField)lnk.FindControl("hdnBOE");
        HiddenField hdnHS = (HiddenField)lnk.FindControl("hdnHS");
        HiddenField hdnAppID = (HiddenField)lnk.FindControl("hdnAppID");
        HiddenField hdnItem = (HiddenField)lnk.FindControl("hdnItem");
        HiddenField hdnNocDt = (HiddenField)lnk.FindControl("hdnNocDt");
        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["App_ID"] = hdnAppID.Value;
        Session["Item"] = hdnItem.Value;

        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";
        string CheckDt = "14/04/2013";
        DateTime NocCheckDt = DateTime.Parse(CheckDt, format);
        DateTime NocDate = DateTime.Parse(hdnNocDt.Value.ToString(), format);
        if (NocDate < NocCheckDt)
        {
            Response.Redirect("ReTest_Rej_CertificateOld.aspx", false);
        }
        else
        {
            Response.Redirect("Retest_NCC_Certificate.aspx", false);
        }

      
    }
    protected void GV_Payment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Payment.PageIndex = e.NewPageIndex;
        BindAppForApprovalofDraftPayment();

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();


        if (txtAppsearchID.Text == "RT20111100000XXX")
        {
            ConsignmentID = "";
        }
        else
        {
            ConsignmentID = txtAppsearchID.Text.Trim();
        }
        if (txtBOE.Text == "1234567")
        {
            BOE = "";
        }
        else
        {
            BOE = txtBOE.Text.Trim();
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
            ds = client.Bind_Rejected_NOC(AOID, ConsignmentID, BOE, Applicant, Importer);
            client.Close();

            //if (ds.Tables[0].Rows.Count > 0)
            //{
            GV_Payment.DataSource = ds.Tables[0];
            GV_Payment.DataBind();

            //}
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
            CF.WCFProxyHandlingContracts(ref  client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindAppForApprovalofDraftPayment();
    }
    protected void GV_Payment_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    Label lblTR = (Label)e.Row.FindControl("lblTR");
        //    if (lblTR.Text.Trim() == "Fail")
        //    {
        //        e.Row.Visible = true;
        //        count++;
        //    }
        //    else
        //    {
        //        e.Row.Visible = false;
        //    }
        //}

    }
    //void HideGrid()
    //{
    //    if (countG == count)
    //    {
    //        GV_Payment.HeaderRow.Visible = false;
    //        //GV_Payment.EmptyDataText = "";
    //    }
    //}
}
