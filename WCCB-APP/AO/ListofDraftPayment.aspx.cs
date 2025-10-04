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

public partial class AO_ListofDraftPayment : System.Web.UI.Page
{
    static int dir;
    string AOID, ConsignmentID = "", SourceC = "", DDAmount = "", DDIssuedBank = "", DraftNo = "", DDIssueFrmDate = "", DDIssueToDate = "", BOE = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["AOID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            AOID = Session["AOID"].ToString();

            if (!IsPostBack)
            {
                BindAppForApprovalofDraftPayment();
                dir = 1;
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
    }

    /// <summary>
    /// Purpose                     : The function use to bind the list of application waiting for payment approve. 
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    private void BindAppForApprovalofDraftPayment()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindApplicationForDraftPayment(AOID, ConsignmentID, SourceC, DDAmount, DDIssuedBank, DraftNo, DDIssueFrmDate, DDIssueToDate, BOE);
            client.Close();
            if (ds.Tables.Count > 0)
            {
                Session["dsGrid"] = ds.Tables[1];
                GV_Payment.DataSource = ds.Tables[0];
                GV_Payment.DataBind();

                drpSrchSourceCountry.DataSource = ds.Tables[2];
                drpSrchSourceCountry.DataTextField = "Country_Name";
                drpSrchSourceCountry.DataValueField = "Country_Code";
                drpSrchSourceCountry.DataBind();
                drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }

    /// <summary>
    /// Purpose                     : GV_Payment_RowDataBound event use to bind the nested grid for application details.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    protected void GV_Payment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            GridView gvSampleDetails = (GridView)e.Row.FindControl("gvSampleDetails");

            DataTable dtRow = (DataTable)Session["dsGrid"];

            DataRow[] foundrow;
            foundrow = dtRow.Select("ConsignmentID = '" + hdnAppID.Value.ToString() + "'");

            DataTable dt = new DataTable();

            DataColumn Importer = new DataColumn("Importer");
            dt.Columns.Add(Importer);

            DataColumn BillofEntry = new DataColumn("BillofEntry");
            dt.Columns.Add(BillofEntry);

            DataColumn Prd = new DataColumn("Prd");
            dt.Columns.Add(Prd);

            DataColumn DESC = new DataColumn("DESC");
            dt.Columns.Add(DESC);

            DataColumn HS = new DataColumn("HS");
            dt.Columns.Add(HS);

            DataColumn Importer1 = new DataColumn("Importer1");
            dt.Columns.Add(Importer1);

            for (int i = 0; i < foundrow.Length; i++)
            {
                dt.Rows.Add(foundrow[i]["Importer"].ToString(), foundrow[i]["BillofEntry"].ToString(), foundrow[i]["Prd"].ToString(), foundrow[i]["DESC"].ToString(), foundrow[i]["HS"].ToString(), foundrow[i]["Importer1"].ToString());
            }

            gvSampleDetails.DataSource = dt;
            gvSampleDetails.DataBind();
        }
    }

    /// <summary>
    /// Purpose                     : lnkProcess event to Approved the payment.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton lnkProcess = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkProcess.FindControl("hdnAppID1");
        Session["ConsignmentID"] = hdnAppID.Value;
        Response.Redirect("DraftPaymentProcess.aspx");
    }

    protected void lnk_deadApp_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        HiddenField hdnApp = (HiddenField)lnk.FindControl("hdnAppID1");
        string Chk = "2";
        string App_status = "D";
        string Appinactive_status = "";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["AOID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            BindAppForApprovalofDraftPayment();
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        if (txtSrchAppID.Text == "ICA2012110000XXXX")
        {
            ConsignmentID = "";
        }
        else
        {
            ConsignmentID = txtSrchAppID.Text;
        }
        if (drpSrchSourceCountry.SelectedValue.ToString() == "0")
        {
            SourceC = "";
        }
        else
        {
            SourceC = drpSrchSourceCountry.SelectedValue.ToString();
        }
        if (txtDDAmount.Text == "12345")
        {
            DDAmount = "";
        }
        else
        {
            DDAmount = txtDDAmount.Text;
        }
        if (txtDDIssueBank.Text == "For Ex.State Of India")
        {
            DDIssuedBank = "";
        }
        else
        {
            DDIssuedBank = txtDDIssueBank.Text;
        }

        if (txtDDissueFrmDate.Text == "")
        {
            DDIssueFrmDate = "";
        }
        else
        {
            DDIssueFrmDate = txtDDissueFrmDate.Text;

        }
        if (txtDDissueToDate.Text == "")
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
            DraftNo = txtDraftNo.Text;
        }
        if (txtBOES.Text == "6788XXX")
        {
            BOE = "";
        }
        else
        {
            BOE = txtBOES.Text;
        }
        try
        {
            client.Open();
            ds = client.BindApplicationForDraftPayment(AOID, ConsignmentID.Trim(), SourceC, DDAmount, DDIssuedBank, DraftNo, DDIssueFrmDate, DDIssueToDate, BOE);
            client.Close();
            if (ds.Tables.Count > 0)
            {
                Session["dsGrid"] = ds.Tables[1];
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindAppForApprovalofDraftPayment();
        ResetSearch();
    }
    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     : This functuon used to reset all search control.
        /// Created by                  : FICS Development Team
        /// Created on                  : jan 2014
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        txtBOES.Text = "";
        txtDDAmount.Text = "";
        txtDDIssueBank.Text = "";
        txtDDissueFrmDate.Text = "";
        txtDDissueToDate.Text = "";
        txtDraftNo.Text = "";
        txtSrchAppID.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
    }
    protected void GV_Payment_Sorting(object sender, GridViewSortEventArgs e)
    {
        BindAppForApprovalofDraftPayment();

        DataTable ds = (DataTable)GV_Payment.DataSource;
        DataTable dtSortTable = ds;

        if (dtSortTable != null)
        {
            if (dir == 1)
            {
                e.SortDirection = SortDirection.Ascending;
            }
            else
            {
                e.SortDirection = SortDirection.Descending;
            }

            DataView dvSortedView = new DataView(dtSortTable);
            dvSortedView.Sort = e.SortExpression + " " + getSortDirectionString(e.SortDirection);

            GV_Payment.DataSource = dvSortedView;
            GV_Payment.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }
    private string getSortDirectionString(SortDirection sortDireciton)
    {
        string newSortDirection = String.Empty;
        if (sortDireciton == SortDirection.Ascending)
        {
            newSortDirection = "ASC";
            dir = 2;
        }
        else
        {
            newSortDirection = "DESC";
            dir = 1;
        }
        return newSortDirection;
    }
    protected void GV_Payment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Payment.PageIndex = e.NewPageIndex;
        BindAppForApprovalofDraftPayment();
    }
}
