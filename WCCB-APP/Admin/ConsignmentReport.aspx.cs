using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.IO;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.WebControls;
using IMPORTER;
using CHA;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Net;
using FSSAI_AdminRole;
using FSSAI_Officer;
using AdminReport;
using FSSAI_ImportLogin;


public partial class Admin_ConsignmentReport : System.Web.UI.Page
{
    private int m_GetCurrentPageNumber = 0;
    string PortID = "609"; // By Default Datadisplay for Delhi Port.

    private int GetCurrentPageNumber
    {
        get
        {
            if (ViewState["CurrentPage"] != null)
                return Convert.ToInt32(ViewState["CurrentPage"]);
            else
            {
                return m_GetCurrentPageNumber;
            }
        }
        set
        {
            ViewState["CurrentPage"] = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            Paging();
        }

        if (radAppSubmit.SelectedValue == "5")
        {
            tabDate.Style.Add("display", "block");
        }
    }
    protected void Paging()
    {

        if (ViewState["Search"] == null || ViewState["Search"].ToString() == "Y")
        {


            DataTable Dt = GetData();
            PagedDataSource objds = new PagedDataSource();
            DataView dv = new DataView(Dt);

            int count = Dt.Rows.Count;
            objds.CurrentPageIndex = GetCurrentPageNumber;
            objds.AllowPaging = true;
            objds.DataSource = Dt.DefaultView;
            objds.PageSize = 5;

            if (objds.PageSize > 0)
            {
                objds.PageSize = 5;
                dtl_ConsignmntDetails.Visible = true;

                dtl_ConsignmntDetails.DataSource = objds;
                dtl_ConsignmntDetails.DataBind();
            }
            ChckAllD();
        }
        else if (ViewState["Search"].ToString() == "N")
        {
            DataTable Dt = (DataTable)Session["SearchDS"];
            PagedDataSource objds = new PagedDataSource();
            DataView dv = new DataView(Dt);

            int count = Dt.Rows.Count;
            objds.CurrentPageIndex = GetCurrentPageNumber;
            objds.AllowPaging = true;
            objds.DataSource = Dt.DefaultView;
            objds.PageSize = 5;

            if (objds.PageSize > 0)
            {
                objds.PageSize = 5;
                dtl_ConsignmntDetails.Visible = true;

                dtl_ConsignmntDetails.DataSource = objds;
                dtl_ConsignmntDetails.DataBind();
            }
            ChckAllD();
        }

    }

    protected DataTable GetData()
    {

        ViewState["Search"] = "Y";

        AdminReportClient client = new AdminReportClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataTable Dt = new DataTable();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.GetConsignmentReport(PortID);
            client.Close();


            Session["SubMainDS"] = ds.Tables[1];
            Session["DataforExcel"] = ds.Tables[2];
            Session["ConsPayment"] = ds.Tables[4];
            Dt = ds.Tables[0];
            BindPort(ds.Tables[3]);
            
            drp_Port.SelectedValue = PortID;
            return Dt;

            //PagedDataSource PgDSObj = new PagedDataSource();
            //PgDSObj.AllowPaging = true;
            //PgDSObj.PageSize = 5;

            //PgDSObj.DataSource = ds.Tables[0].DefaultView;
            //PgDSObj.CurrentPageIndex = CurrentPage;

            //lnkNext.Enabled = !PgDSObj.IsLastPage;
            //lnkPrevious.Enabled = !PgDSObj.IsFirstPage;

            //dtl_ConsignmntDetails.DataSource = PgDSObj;//ds.Tables[0];
            //dtl_ConsignmntDetails.DataBind();


        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return Dt = null;
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }

    protected void dtl_Consignment_DataBound(object sender, DataListItemEventArgs e)
    {
        //AdminReportClient client = new AdminReportClient();
        //CommonFunctions CF = new CommonFunctions();
        //FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

            Label lblAppNo = (Label)e.Item.FindControl("lblAppNo");
            GridView gv_ConsDetails = (GridView)e.Item.FindControl("gv_ConsDetails");

            GridView GV_VIDetails = (GridView)e.Item.FindControl("GV_VIDetails");
            GridView GV_LabDetails = (GridView)e.Item.FindControl("GV_LabDetails");
            GridView GV_NocDetails = (GridView)e.Item.FindControl("GV_NocDetails");

            GridView GV_Payment = (GridView)e.Item.FindControl("GV_Payment");
            GridView GV_PaymentM = (GridView)e.Item.FindControl("GV_PaymentM");

            string expression = "ApplicationID = '" + lblAppNo.Text + "'";


            DataRow[] foundrows;
            DataTable dtDet = (DataTable)Session["SubMainDS"];
            foundrows = dtDet.Select(expression);
            DataTable dt = new DataTable();

            DataColumn IMPORTER = new DataColumn("IMPORTER");
            dt.Columns.Add(IMPORTER);

            DataColumn BOE = new DataColumn("BOE");
            dt.Columns.Add(BOE);

            DataColumn BOEDate = new DataColumn("BOEDate");
            dt.Columns.Add(BOEDate);

            DataColumn ConsignmentDescription = new DataColumn("ConsignmentDescription");
            dt.Columns.Add(ConsignmentDescription);

            DataColumn TotalQty = new DataColumn("TotalQty");
            dt.Columns.Add(TotalQty);

            DataColumn InvoiceValue = new DataColumn("InvoiceValue");
            dt.Columns.Add(InvoiceValue);

            //VI-Details
            DataColumn InspOfficerName = new DataColumn("InspOfficerName");
            dt.Columns.Add(InspOfficerName);


            DataColumn SampleID = new DataColumn("SampleID");
            dt.Columns.Add(SampleID);


            DataColumn sampledrownOn = new DataColumn("sampledrownOn");
            dt.Columns.Add(sampledrownOn);

            DataColumn InspectionDate = new DataColumn("InspectionDate");
            dt.Columns.Add(InspectionDate);
            //
            //LAB Details
            DataColumn LabName = new DataColumn("LabName");
            dt.Columns.Add(LabName);


            DataColumn LabSubmissionDate = new DataColumn("LabSubmissionDate");
            dt.Columns.Add(LabSubmissionDate);


            DataColumn LabReportDate = new DataColumn("LabReportDate");
            dt.Columns.Add(LabReportDate);
            //
            //NOC Details

            DataColumn NOCIssuedOn = new DataColumn("NOCIssuedOn");
            dt.Columns.Add(NOCIssuedOn);


            DataColumn NOCStatus = new DataColumn("NOCStatus");
            dt.Columns.Add(NOCStatus);


            DataColumn NOCRemarks = new DataColumn("NOCRemarks");
            dt.Columns.Add(NOCRemarks);

	    DataColumn NOCNo = new DataColumn("NOCNo");
            dt.Columns.Add(NOCNo);

            //

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["IMPORTER"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOEDate"].ToString(), foundrows[i]["ConsignmentDescription"].ToString(), foundrows[i]["TotalQty"].ToString(), foundrows[i]["InvoiceValue"].ToString(),
                   foundrows[i]["InspOfficerName"].ToString(), foundrows[i]["SampleID"].ToString(), foundrows[i]["sampledrownOn"].ToString(), foundrows[i]["InspectionDate"].ToString(),
                   foundrows[i]["LabName"].ToString(), foundrows[i]["LabSubmissionDate"].ToString(), foundrows[i]["LabReportDate"].ToString(),
                   foundrows[i]["NOCIssuedOn"].ToString(), foundrows[i]["NOCStatus"].ToString(), foundrows[i]["NOCRemarks"].ToString(), foundrows[i]["NOCNo"].ToString()
                    );
            }

            gv_ConsDetails.DataSource = dt;
            gv_ConsDetails.DataBind();

            GV_VIDetails.DataSource = dt;
            GV_VIDetails.DataBind();

            GV_LabDetails.DataSource = dt;
            GV_LabDetails.DataBind();

            GV_NocDetails.DataSource = dt;
            GV_NocDetails.DataBind();


            //string expression = "ApplicationID = '" + lblAppNo.Text + "'";

            DataRow[] foundrowsPay;
            DataTable dtPay = (DataTable)Session["ConsPayment"];
            foundrowsPay = dtPay.Select(expression);

            DataTable dt1 = new DataTable();

            //Payment Details
            DataColumn NetAmount = new DataColumn("NetAmount");
            dt1.Columns.Add(NetAmount);


            DataColumn PGNumber = new DataColumn("PGNumber");
            dt1.Columns.Add(PGNumber);


            DataColumn DDIssueBankBrnch = new DataColumn("DDIssueBankBrnch");
            dt1.Columns.Add(DDIssueBankBrnch);


            DataColumn DDIssueDate = new DataColumn("DDIssueDate");
            dt1.Columns.Add(DDIssueDate);


            DataColumn MNetAmount = new DataColumn("MNetAmount");
            dt1.Columns.Add(MNetAmount);

            DataColumn MPGNumber = new DataColumn("MPGNumber");
            dt1.Columns.Add(MPGNumber);

            DataColumn MDDIssueBankBrnch = new DataColumn("MDDIssueBankBrnch");
            dt1.Columns.Add(MDDIssueBankBrnch);

            DataColumn MDDIssueDate = new DataColumn("MDDIssueDate");
            dt1.Columns.Add(MDDIssueDate);

            DataColumn PYMT = new DataColumn("PYMT");
            dt1.Columns.Add(PYMT);

            DataColumn AllDDComma = new DataColumn("AllDDComma");
            dt1.Columns.Add(AllDDComma);


            //DataTable dt2 = new DataTable();// for duplicate payment records

            //DataColumn NetAmount = new DataColumn("NetAmount");
            //dt2.Columns.Add(NetAmount);


            //DataColumn PGNumber = new DataColumn("PGNumber");
            //dt2.Columns.Add(PGNumber);


            //DataColumn DDIssueBankBrnch = new DataColumn("DDIssueBankBrnch");
            //dt2.Columns.Add(DDIssueBankBrnch);


            //DataColumn DDIssueDate = new DataColumn("DDIssueDate");
            //dt2.Columns.Add(DDIssueDate);


            //DataColumn MNetAmount = new DataColumn("MNetAmount");
            //dt2.Columns.Add(MNetAmount);

            //DataColumn MPGNumber = new DataColumn("MPGNumber");
            //dt2.Columns.Add(MPGNumber);

            //DataColumn MDDIssueBankBrnch = new DataColumn("MDDIssueBankBrnch");
            //dt2.Columns.Add(MDDIssueBankBrnch);

            //DataColumn MDDIssueDate = new DataColumn("MDDIssueDate");
            //dt2.Columns.Add(MDDIssueDate);

            //DataColumn PYMT = new DataColumn("PYMT");
            //dt2.Columns.Add(PYMT);

            //DataColumn AllDDComma = new DataColumn("AllDDComma");
            //dt2.Columns.Add(AllDDComma);

            for (int i = 0; i < foundrowsPay.Length; i++)
            {
                dt1.Rows.Add(foundrowsPay[i]["NetAmount"].ToString(), foundrowsPay[i]["PGNumber"].ToString(), foundrowsPay[i]["DDIssueBankBrnch"].ToString(), foundrowsPay[i]["DDIssueDate"].ToString(),
                    foundrowsPay[i]["MNetAmount"].ToString(), foundrowsPay[i]["MPGNumber"].ToString(), foundrowsPay[i]["MDDIssueBankBrnch"].ToString(), foundrowsPay[i]["MDDIssueDate"].ToString()
                    , foundrowsPay[i]["PYMT"].ToString(), foundrowsPay[i]["AllDDComma"].ToString());

            }

            if (dt1.Rows[0]["PYMT"].ToString() == "ColumnName,PGNumber")
            {
                GV_PaymentM.Visible = false;
                //string [] ColumnName="";
                //DataTable dtUniqRecords = dt1.DefaultView.ToTable(dt1, true, ColumnName);

                GV_Payment.DataSource = dt1;
                GV_Payment.DataBind();
            }
            else
            {
                GV_Payment.Visible = true;
                DataTable dtUniqRecords = dt1.DefaultView.ToTable(true, "PGNumber");
                GV_Payment.DataSource = dt1;
                GV_Payment.DataBind();
            }


            ChckAllD();
        }
    }

    protected void lnkPrevious_Click(object sender, EventArgs e)
    {

        if (GetCurrentPageNumber != 0)
        {
            GetCurrentPageNumber -= 1;
        }
        else
            GetCurrentPageNumber = 0;
        //ChckAllD();
        Paging();
    }
    protected void lnkNext_Click(object sender, EventArgs e)
    {
        GetCurrentPageNumber += 1;
        //ChckAllD();
        Paging();
    }

    //protected void BindData()
    //{
    //    DataTable Dt = GetData();
    //    dtl_ConsignmntDetails.DataSource = Dt;
    //    dtl_ConsignmntDetails.DataBind();
    //}
    protected void chklist_SelectedIndexChanged(object sender, EventArgs e)
    {
        ChckAllD();
    }
    void ChckAllD()
    {
        foreach (ListItem lst in chklist.Items)
        {
            string chkSelected = lst.Selected.ToString();
            if (chkSelected == "False")
            {
                string chkValue = lst.Value.ToString();

                if (chkValue == "0")
                {

                    foreach (DataListItem item in dtl_ConsignmntDetails.Items)
                    {

                        System.Web.UI.HtmlControls.HtmlTable tb1 = (System.Web.UI.HtmlControls.HtmlTable)item.FindControl("TB_CnmntDtls");

                        if (tb1 != null)
                        {
                            tb1.Visible = false;

                        }
                    }
                }
                if (chkValue == "1")
                {

                    foreach (DataListItem item in dtl_ConsignmntDetails.Items)
                    {

                        System.Web.UI.HtmlControls.HtmlTable tb1 = (System.Web.UI.HtmlControls.HtmlTable)item.FindControl("TB_Payment");

                        if (tb1 != null)
                        {
                            tb1.Visible = false;

                        }
                    }
                }
                if (chkValue == "2")
                {

                    foreach (DataListItem item in dtl_ConsignmntDetails.Items)
                    {

                        System.Web.UI.HtmlControls.HtmlTable tb1 = (System.Web.UI.HtmlControls.HtmlTable)item.FindControl("TB_VID");

                        if (tb1 != null)
                        {
                            tb1.Visible = false;

                        }
                    }
                }
                if (chkValue == "3")
                {

                    foreach (DataListItem item in dtl_ConsignmntDetails.Items)
                    {

                        System.Web.UI.HtmlControls.HtmlTable tb1 = (System.Web.UI.HtmlControls.HtmlTable)item.FindControl("TB_LabD");

                        if (tb1 != null)
                        {
                            tb1.Visible = false;

                        }
                    }
                }

                if (chkValue == "4")
                {

                    foreach (DataListItem item in dtl_ConsignmntDetails.Items)
                    {

                        System.Web.UI.HtmlControls.HtmlTable tb1 = (System.Web.UI.HtmlControls.HtmlTable)item.FindControl("TB_NOCD");

                        if (tb1 != null)
                        {
                            tb1.Visible = false;

                        }
                    }
                }

            }

            else
            {
                string chkValue = lst.Value.ToString();

                if (chkValue == "0")
                {

                    foreach (DataListItem item in dtl_ConsignmntDetails.Items)
                    {

                        System.Web.UI.HtmlControls.HtmlTable tb1 = (System.Web.UI.HtmlControls.HtmlTable)item.FindControl("TB_CnmntDtls");

                        if (tb1 != null)
                        {
                            tb1.Visible = true;

                        }
                    }
                }
                if (chkValue == "1")
                {

                    foreach (DataListItem item in dtl_ConsignmntDetails.Items)
                    {

                        System.Web.UI.HtmlControls.HtmlTable tb1 = (System.Web.UI.HtmlControls.HtmlTable)item.FindControl("TB_Payment");

                        if (tb1 != null)
                        {
                            tb1.Visible = true;

                        }
                    }
                }
                if (chkValue == "2")
                {

                    foreach (DataListItem item in dtl_ConsignmntDetails.Items)
                    {

                        System.Web.UI.HtmlControls.HtmlTable tb1 = (System.Web.UI.HtmlControls.HtmlTable)item.FindControl("TB_VID");

                        if (tb1 != null)
                        {
                            tb1.Visible = true;

                        }
                    }
                }
                if (chkValue == "3")
                {

                    foreach (DataListItem item in dtl_ConsignmntDetails.Items)
                    {

                        System.Web.UI.HtmlControls.HtmlTable tb1 = (System.Web.UI.HtmlControls.HtmlTable)item.FindControl("TB_LabD");

                        if (tb1 != null)
                        {
                            tb1.Visible = true;

                        }
                    }
                }

                if (chkValue == "4")
                {

                    foreach (DataListItem item in dtl_ConsignmntDetails.Items)
                    {

                        System.Web.UI.HtmlControls.HtmlTable tb1 = (System.Web.UI.HtmlControls.HtmlTable)item.FindControl("TB_NOCD");

                        if (tb1 != null)
                        {
                            tb1.Visible = true;

                        }
                    }
                }

            }

        }
    }


    protected void lnkbtn_ExportExl_Click(object sender, EventArgs e)
    {
        try
        {

            Response.Clear();
            Response.ClearHeaders();
            string attachment = "attachment; filename=ConsignmentsReport.xls";
            Response.Charset = "UTF-8";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            DataTable dt = (DataTable)Session["DataforExcel"];
            dt.Columns.Remove("NOCDate");
            GridView GridView1 = new GridView();
            GridView1.DataSource = dt;
            GridView1.DataBind();

            GridView1.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();

        }
        catch (Exception Ex)
        {
            string ErrMsg = Ex.Message.ToString();
        }
    }


    protected void btn_Search_Click(object sender, EventArgs e)
    {
try
{
        Search();
}
catch(Exception ex)
{
	Response.Write(ex.Message);
}

    }
    void Search()
    {
        AdminReportClient client = new AdminReportClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        ReportProp MyProp = new ReportProp();

        string consignmentid = "", BOE = "", HSCode = "", IECode = "";

        if (drp_Search.SelectedValue.ToString() == "CID")
        {
            consignmentid = txt_Search.Text;
        }
        else if (drp_Search.SelectedValue.ToString() == "IEC")
        {
            IECode = txt_Search.Text;
        }
        else if (drp_Search.SelectedValue.ToString() == "HSC")
        {
            HSCode = txt_Search.Text;
        }
        else if (drp_Search.SelectedValue.ToString() == "BOE")
        {
            BOE = txt_Search.Text;
        }
	else if (drp_Search.SelectedValue.ToString() == "SAM")
        {
            MyProp.Food_Category = txt_Search.Text;
        }

        MyProp.ConsignmentID = consignmentid;
        MyProp.BillOfEntry = BOE;
        MyProp.Hscode = HSCode;
        MyProp.IECode = IECode;

        MyProp.NOCIssuefrmDate = "";
        MyProp.NOCIssueToDate = "";
        if (radAppSubmit.SelectedValue == "1")
        {
            MyProp.ApplicationCreateFrmDate = DateTime.Today.AddDays(-15).ToString("dd/MM/yyyy");
            MyProp.ApplicationCreateToDate = DateTime.Today.ToString("dd/MM/yyyy");
        }
        else if (radAppSubmit.SelectedValue == "2")
        {
            MyProp.ApplicationCreateFrmDate = DateTime.Today.AddMonths(-1).ToString("dd/MM/yyyy");
            MyProp.ApplicationCreateToDate = DateTime.Today.ToString("dd/MM/yyyy");
        }
        else if (radAppSubmit.SelectedValue == "3")
        {
            MyProp.ApplicationCreateFrmDate = DateTime.Today.AddMonths(-3).ToString("dd/MM/yyyy");
            MyProp.ApplicationCreateToDate = DateTime.Today.ToString("dd/MM/yyyy");
        }
        else if (radAppSubmit.SelectedValue == "4")
        {
            MyProp.ApplicationCreateFrmDate = DateTime.Today.AddMonths(-6).ToString("dd/MM/yyyy");
            MyProp.ApplicationCreateToDate = DateTime.Today.ToString("dd/MM/yyyy");
        }
        else
        {
            MyProp.ApplicationCreateFrmDate = txtAppfileFromDate.Text;
            MyProp.ApplicationCreateToDate = txtAppfileToDate.Text;
        }


        if (drp_Port.SelectedValue.ToString() == "0")
        {
            PortID = "609";
            drp_Port.SelectedValue = PortID;


        }
        else
        {
            PortID = drp_Port.SelectedValue.ToString();
        }
        MyProp.Port = PortID;
        ViewState["Search"] = "N";
        client.Open();
        DataSet ds = client.SearchConsignmentsDetails(MyProp);
        Session["SearchDS"] = ds.Tables[0];
        Session["SubMainDS"] = ds.Tables[1];
        Session["ConsPayment"] = ds.Tables[2];
        client.Close();
	lblCnt.Text = "Total Consignments : " + ds.Tables[0].Rows.Count.ToString();
        Paging();

    }

    void BindPort(DataTable Dt)
    {
        if (Dt.Rows.Count > 0)
        {
            drp_Port.DataSource = Dt;
            drp_Port.DataTextField = "port_name";
            drp_Port.DataValueField = "port_id";
            drp_Port.DataBind();
            drp_Port.Items.Insert(0, new ListItem("-Select-", "0"));
        }
    }

    protected void ReportHTMT_Click(object sender, EventArgs e)
    {
        LinkButton ReportHTMT = (LinkButton)sender;
        HiddenField hdnSID = (HiddenField)ReportHTMT.FindControl("hdnSID");

        Session["SID"] = hdnSID.Value;
        Response.Redirect("LabTestedReport.aspx", false);
    }

}
