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
using AdminReport;
using CHA;
using System.IO;
using FSSAI_ImportLogin;

public partial class AO_NOCApplicationReportForAO : System.Web.UI.Page
{
    DataSet ds;
    string ErrMsg = "";
    string AppID = "", CHA = "", fromdate = "", Todate = "";
    string AOID = "";

    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            AOID = Session["AOID"].ToString();
            txtFromDate.Focus();
            if (!Page.IsPostBack)
            {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
            URLRandomNumber randomnumber = new URLRandomNumber();
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            BindSourceCountry();
            }
    }

    void bindApplication()
    {
        /// <summary>
        /// Purpose                     : FUNCTION TO RETRIEVE THE SEARCH RESULTS AS PER USER INPUTS.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        AdminReportClient client = new AdminReportClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        ReportProp Prop = new ReportProp();

        lblErrMessage.Visible = false;
        lblErrMessage.Text = "";
        try
        {
            client.Open();
            Prop.AOID = AOID.ToString();
            Prop.FromDate = txtFromDate.Text.ToString();
            Prop.ToDate = txtToDate.Text.ToString();
            Prop.Country = ddlSourceCountry.SelectedValue;
            Prop.NOCIssuefrmDate = txtNOCIssueFromDate.Text;
            Prop.NOCIssueToDate = txtNOCIssueToDate.Text;

            if (rdoAppRej.SelectedValue.Trim() == "0")
            {
                ds = client.BindApprovedNOC(1, Prop);
            }
            else
            {
                ds = client.BindApprovedNOC(2, Prop);
            }
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lnkReport.Visible = true;
            }
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();

            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();

            GridView1.Visible = false;


        }
        catch (Exception Ex)
        {
            lblErrMessage.Visible = true;
            lblErrMessage.Text = "A technical error has occurred, Please try again later";
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
        }

        finally
        {
            ds.Dispose();
            ds = null;
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    void BindSourceCountry()
    {
        /// <summary>
        /// Purpose                     : FUNCTION TO RETRIEVE THE COUNTRY LIST FOR THE BINDING THE COUNTRY NAMES IN THE DROP DOWN LIST.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            ds = client.BindSourceCountry();
            client.Close();
            DataTable dt = ds.Tables[0];
            DataRow dr = dt.NewRow();
            dr[0] = "0";
            dr[1] = "0";
            dr[2] = "0";
            dr[3] = "-All-";
            dt.Rows.InsertAt(dr, 0);
            ddlSourceCountry.DataSource = dt;
            ddlSourceCountry.DataTextField = "Country_Name";
            ddlSourceCountry.DataValueField = "Country_Code";
            ddlSourceCountry.DataBind();
            ddlSourceCountry.SelectedValue = "0";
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

    protected void gvApplication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            Label lblAck = (Label)e.Row.FindControl("lblAck");
            Image imgUPAckAO = (Image)e.Row.FindControl("imgUPAckAO");
            HiddenField hdnAck = (HiddenField)e.Row.FindControl("hdnAck");
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            Image imgUPProductDetails = (Image)e.Row.FindControl("imgUPProductDetails");

            GridView gvProducts = (GridView)e.Row.FindControl("gvProducts");

            DataTable dt = new DataTable();

            DataRow[] foundrows = ds.Tables[1].Select(" App_ID = '" + hdnAppID.Value + "' ");
            DataColumn dcAppID = new DataColumn("App_ID");
            dt.Columns.Add(dcAppID);

            DataColumn dcImporter = new DataColumn("Importer");
            dt.Columns.Add(dcImporter);

            DataColumn dcBOE = new DataColumn("BOE");
            dt.Columns.Add(dcBOE);

            DataColumn dcInsOff = new DataColumn("InsOff");
            dt.Columns.Add(dcInsOff);

            DataColumn dcPrd = new DataColumn("Prd");
            dt.Columns.Add(dcPrd);

            DataColumn dcStatus = new DataColumn("st");
            dt.Columns.Add(dcStatus);

            DataColumn dcinsOff = new DataColumn("InspOff");
            dt.Columns.Add(dcinsOff);

            DataColumn dcHS = new DataColumn("HS");
            dt.Columns.Add(dcHS);


            DataColumn dcNOCDate = new DataColumn("NOCDate");
            dt.Columns.Add(dcNOCDate);

            DataColumn NOCNo = new DataColumn("NOCNo");
            dt.Columns.Add(NOCNo);
            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["InsOff"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["st"].ToString(), foundrows[i]["InspOff"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["NOCDate"].ToString(), foundrows[i]["NOCNo"].ToString());
            }

            gvProducts.DataSource = dt;
            gvProducts.DataBind();

        }
    }


    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnPayment = (HiddenField)e.Row.FindControl("hdnPayment");
            HiddenField hdnAppoint = (HiddenField)e.Row.FindControl("hdnAppoint");

            GridView gvSample = (GridView)e.Row.FindControl("gvSample");

            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)e.Row.FindControl("hdnHS");

            DataTable dt = new DataTable();

            DataRow[] foundrows = ds.Tables[2].Select(" App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "'");

            DataColumn dcSamID = new DataColumn("SamID");
            dt.Columns.Add(dcSamID);

            DataColumn dcLAB = new DataColumn("LAB");
            dt.Columns.Add(dcLAB);

            DataColumn dcS_ID = new DataColumn("S_ID");
            dt.Columns.Add(dcS_ID);

            DataColumn dcRes = new DataColumn("Res");
            dt.Columns.Add(dcRes);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["SamID"].ToString(), foundrows[i]["LAB"].ToString(), foundrows[i]["S_ID"].ToString(), foundrows[i]["Res"].ToString());
            }

            gvSample.DataSource = dt;
            gvSample.DataBind();




        }
    }

    protected void gvProducts_DataBound(object sender, EventArgs e)
    {
        GridView gvProducts = (GridView)sender;

        #region Merge Cell
        for (int rowIndex = gvProducts.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow gvRow = gvProducts.Rows[rowIndex];
            GridViewRow gvPreviousRow = gvProducts.Rows[rowIndex + 1];

            Label lblPrd = (Label)gvRow.FindControl("lblProduct");
            Label lblPrdPrev = (Label)gvPreviousRow.FindControl("lblProduct");
            if (lblPrd.Text == lblPrdPrev.Text)
            {
                if (gvPreviousRow.Cells[4].RowSpan < 2)
                {
                    gvRow.Cells[4].RowSpan = 2;
                }
                else
                {
                    gvRow.Cells[4].RowSpan = gvPreviousRow.Cells[4].RowSpan + 1;
                }
                gvPreviousRow.Cells[4].Visible = false;
            }

        }
        #endregion
    }

    protected void gvSample_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
        }
    }

    protected void Btn_Go_Click(object sender, EventArgs e)
    {
        bindApplication();
    }
    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvApplication.PageIndex = e.NewPageIndex;
        bindApplication();

    }

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : REDIRECTION TO APPLICATION FULL VIEW PAGE.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        LinkButton lnkAction = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnkAction.NamingContainer;
        HiddenField hdnApp = (HiddenField)row.FindControl("hdnApp");
        Session["CID_A"] = hdnApp.Value;
        Response.Redirect("AppView.aspx");
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }
    protected void lnkReport_Click1(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : FUNCTION TO EXPORT THE GRIDVIEW RESULTS TO EXCEL SHEET.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        try
        {
            GridView1.Visible = true;
            Response.Clear();
            Response.ClearHeaders();
            string attachment = "attachment; filename=NOCReport.xls";
            Response.Charset = "UTF-8";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GridView1.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();

            GridView1.Visible = false;
           
        }
        catch (Exception Ex)
        {
            string ErrMsg = Ex.Message.ToString();
        }
    }
    


  

}
