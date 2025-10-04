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
using System.IO;
using AdminReport;
using FSSAI_ImportLogin;

public partial class Admin_TestedSample : System.Web.UI.Page
{
    decimal TotAmount = 0;
    decimal TotSample = 0;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        LblRptGenerateDt.Text = System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss");
        if (!IsPostBack)
        {
            panelhideshow.Visible = false;
            //this.ClientScript.RegisterStartupScript(this.GetType(), "hide", "<script>document.getElementById('tabSearchDetails').style.display = 'none'</script>");
            BindNecessaryDetails();//Add by Manjur
            //BindDetails();
            DispSearchDetails();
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
    //Create by Manjur on 03-04-2014
    //Purpose :- Bind port Name and lab on load
    public void BindNecessaryDetails()
    {

        /// <summary>
        /// Purpose                     : To Bind port Name and lab on load from the test details
        /// Created by                  : FICS Development Team
        /// Created on                  : Apr 2014
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Manjur on 03-04-2014.

        /// </summary>
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet Ds = new DataSet();
        try
        {
            ReportProp MyProp = new ReportProp();
            MyProp.QType = "1";
            MyProp.Port = Session["PortID"].ToString();
            MyProp.LabID = "All";
            Ds = new DataSet();
            Client.Open();
            Ds = Client.GetTestDetails(MyProp);
            Client.Close();
            if (Ds.Tables[0].Rows.Count > 0)
            {
                drpRegion.DataSource = Ds.Tables[0];
                drpRegion.DataTextField = "port_name";
                drpRegion.DataValueField = "PortID";
                drpRegion.DataBind();
                drpRegion.Items.Insert(0, "All");
                drpRegion.SelectedValue = Session["PortID"].ToString().Trim();
            }
            if (Ds.Tables[1].Rows.Count > 0)
            {
                drpLabs.DataSource = Ds.Tables[1];
                drpLabs.DataTextField = "LabName";
                drpLabs.DataValueField = "LabID";
                drpLabs.DataBind();
                drpLabs.Items.Insert(0, "All");
            }
            //if (Ds.Tables[2].Rows.Count > 0)
            //{
            //    Session["SampDetails"] = Ds.Tables[2];
            //}

            //if (Ds.Tables[3].Rows.Count > 0)
            //{
            //    Session["ListDetails"] = Ds.Tables[3];
            //}

            //if (Ds.Tables[1].Rows.Count > 0)
            //{
            //    //DatalistDetials.DataSource = Ds.Tables[1];
            //    //DatalistDetials.DataBind();
            //    Session["LabDetails"] = Ds.Tables[1];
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
            Ds.Dispose();
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
       
    }
    private void BindDetails()
    {

        /// <summary>
        /// Purpose                     : To Bind tested sample(s) detail.
        /// Created by                  : FICS Development Team
        /// Created on                  : Apr 2014
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Manjur on 03-04-2014.
       /// </summary>
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet Ds = new DataSet();
        try
        {
            ReportProp MyProp = new ReportProp();
            MyProp.QType = "9";
            MyProp.Port = Session["PortID"].ToString();
            MyProp.LabID = "All";
            Ds = new DataSet();
            Client.Open();
            //Ds = BindNecessaryDetails();
            Ds = Client.GetTestDetails(MyProp);
            Client.Close();
            drpRegion.SelectedValue = Session["PortID"].ToString();
            //if (Ds.Tables[0].Rows.Count > 0)
            //{
            //    drpRegion.DataSource = Ds.Tables[0];
            //    drpRegion.DataTextField = "port_name";
            //    drpRegion.DataValueField = "PortID";
            //    drpRegion.DataBind();
            //    drpRegion.Items.Insert(0, "All");
            //    drpRegion.SelectedValue = Session["PortID"].ToString();
            //}
            //if (Ds.Tables[1].Rows.Count > 0)
            //{
            //    drpLabs.DataSource = Ds.Tables[1];
            //    drpLabs.DataTextField = "LabName";
            //    drpLabs.DataValueField = "LabID";
            //    drpLabs.DataBind();
            //    drpLabs.Items.Insert(0, "All");
            //}
            if (Ds.Tables[0].Rows.Count > 0)
            {
                Session["SampDetails"] = Ds.Tables[0];
            }

            if (Ds.Tables[1].Rows.Count > 0)
            {
                Session["ListDetails"] = Ds.Tables[1];
            }

            if (Ds.Tables[2].Rows.Count > 0)
            {
                DatalistDetials.DataSource = Ds.Tables[2];
                DatalistDetials.DataBind();
                Session["LabDetails"] = Ds.Tables[2];
                panelhideshow.Visible = true;
            }
            else
            {
                panelhideshow.Visible = false;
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
            Ds.Dispose();
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected void GVDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            GridView gvSample = (GridView)e.Row.FindControl("gridSampDtl");
            Label lblConsignId = (Label)e.Row.FindControl("lblConsId");
            Label LblAmount = (Label)e.Row.FindControl("lblAmt");
            HiddenField hdnSampleNo = (HiddenField)e.Row.FindControl("hdnSampleNo");
            TotAmount += Convert.ToDecimal(LblAmount.Text);
            TotSample += Convert.ToDecimal(hdnSampleNo.Value);
            DataTable DtSampDetails = null;
            //decimal rowTotal = Convert.ToDecimal
            //(DataBinder.Eval(e.Row.DataItem, "Amount"));
            //grdTotal = grdTotal + rowTotal;
            if (Session["SampDetails"] != null)
            {
                DtSampDetails = (DataTable)Session["SampDetails"];
            }

            DataTable dt = new DataTable();
            DataRow[] foundrows = DtSampDetails.Select(" ConsignmentID = '" + lblConsignId.Text + "' ");

           

            DataColumn dcSampleId = new DataColumn("SampleID");
            dt.Columns.Add(dcSampleId);

            DataColumn dcProdcut = new DataColumn("ProductDesc");
            dt.Columns.Add(dcProdcut);

            DataColumn dcSampRctDt = new DataColumn("RctptDt");
            dt.Columns.Add(dcSampRctDt);

            DataColumn dcResult = new DataColumn("TestResult");
            dt.Columns.Add(dcResult);

            DataColumn dcBOE = new DataColumn("BillofEntry");
            dt.Columns.Add(dcBOE);


            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["SampleID"].ToString(), foundrows[i]["ProductDesc"].ToString(),
                foundrows[i]["RctptDt"].ToString(), foundrows[i]["TestResult"].ToString(),
                foundrows[i]["BillofEntry"].ToString());
               
            }
            gvSample.DataSource = dt;
            gvSample.DataBind();

        }

        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label lblAmt = (Label)e.Row.FindControl("LblTotalAmount");
            Label lblTotSample = (Label)e.Row.FindControl("LblTotalSample");
            //lbl.Text = grdTotal.ToString("c");
            lblAmt.Text = TotAmount.ToString();
            lblTotSample.Text = TotSample.ToString();
            TotAmount = 0;
            TotSample = 0;
            //lblAmt.Text = grdTotal.ToString("c"); 
        }

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To search the tested sample(s) detail.
        /// Created by                  : FICS Development Team
        /// Created on                  : Apr 2014
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Manjur on 03-04-2014.
        /// </summary>
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet Ds = new DataSet();
        try
        {
            ReportProp myProp = new ReportProp();
            myProp.QType = "2";
            myProp.Port = drpRegion.SelectedValue;
            myProp.LabID = drpLabs.SelectedValue;
            myProp.PmtType = radPmtList.SelectedValue;

            myProp.FromDate = txtFromDt.Text.Trim();
            myProp.ToDate = txtToDt.Text.Trim();
            myProp.BillOfEntry = TxtBOE.Text.Trim();
            Client.Open();
            Ds = Client.GetTestDetails(myProp);
            Client.Close();

            if (Ds.Tables[2].Rows.Count > 0)
            {
                Session["SampDetails"] = Ds.Tables[2];
            }
            Session["ListDetails"] = Ds.Tables[0];
            if (Ds.Tables[0].Rows.Count > 0)
            {
                //DatalistDetials.DataSource = Ds.Tables[0];
                DatalistDetials.DataSource = Ds.Tables[1];
                DatalistDetials.DataBind();
                //DivPrintDetails
                panelhideshow.Visible = true;
                //this.ClientScript.RegisterStartupScript(this.GetType(), "show", "<script>document.getElementById('tabSearchDetails').style.display = 'block'</script>");
                
            }
            else
            {
                panelhideshow.Visible = false;
                //this.ClientScript.RegisterStartupScript(this.GetType(), "hide", "<script>document.getElementById('tabSearchDetails').style.display = 'none'</script>");
                DatalistDetials.DataSource = null;
                DatalistDetials.DataBind();
                
            }
           
            
            DispSearchDetails();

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
            Ds.Dispose();
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void btnShowAll_Click(object sender, EventArgs e)
    {
        BindDetails();
        drpLabs.SelectedItem.Selected = true;
        drpRegion.SelectedItem.Selected = true;
        radPmtList.SelectedIndex = 0;
        txtFromDt.Text = "";
        txtToDt.Text = "";
        TxtBOE.Text = "";
        DispSearchDetails();
    }
    protected void DatalistDetials_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Label lblAmnt = (Label)e.Item.FindControl("lblTotAmt");
            Label lblSample = (Label)e.Item.FindControl("lblTotSample");
            HiddenField hdnLabId = (HiddenField)e.Item.FindControl("hdnLabId");
            GridView GvDetails = (GridView)e.Item.FindControl("GVDetails");
            Label lblLabName = (Label)e.Item.FindControl("labNm");
            DataTable dtListDetail = null;
            if (Session["ListDetails"] != null)
            {
                dtListDetail = (DataTable)Session["ListDetails"];
            }

            DataTable dt = new DataTable();
            DataRow[] foundrows = dtListDetail.Select(" LabID = '" + hdnLabId.Value + "' ");
            if (foundrows.Length == 0)
            {
                GvDetails.Visible = false;
                lblLabName.Visible = false;
               
            }
            DataColumn dcConsignId = new DataColumn("ConsignmentID");
            dt.Columns.Add(dcConsignId);
            DataColumn dcApplicant = new DataColumn("ComapnyName");
            dt.Columns.Add(dcApplicant);
            DataColumn dcDDNo = new DataColumn("DDOrTranId");
            dt.Columns.Add(dcDDNo);
            DataColumn dcPmtDt = new DataColumn("PaymentDt");
            dt.Columns.Add(dcPmtDt);
            DataColumn dcPmetType = new DataColumn("PaymentType");
            dt.Columns.Add(dcPmetType);
            //DataColumn dcSampleId = new DataColumn("SampleId");
            //dt.Columns.Add(dcSampleId);
            DataColumn dcAmount = new DataColumn("NetAmount");
            dt.Columns.Add(dcAmount);
            DataColumn dcSampleNo = new DataColumn("Sample");
            dt.Columns.Add(dcSampleNo);

            DataColumn dcBank = new DataColumn("Bank");
            dt.Columns.Add(dcBank);
            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["ConsignmentID"].ToString(), foundrows[i]["ComapnyName"].ToString()
                , foundrows[i]["DDOrTranId"].ToString(), foundrows[i]["PaymentDt"].ToString()
                , foundrows[i]["PaymentType"].ToString()
                , foundrows[i]["NetAmount"].ToString(), foundrows[i]["Sample"].ToString(), foundrows[i]["Bank"].ToString());

              //  , foundrows[i]["SampleId"].ToString()
            }
            this.ClientScript.RegisterStartupScript(this.GetType(), "hide", "<script>document.getElementById('DivPrintDetails').style.display = 'block'</script>");
            GvDetails.DataSource = dt;
            GvDetails.DataBind();
        }
    }
    private void DispSearchDetails()
    {
        if (drpRegion.SelectedValue == "All")
        {
            lblPort.Text = "All";
        }
        else
        {
            lblPort.Text = drpRegion.SelectedItem.Text + " Port";
        }
        if (drpLabs.SelectedValue == "All")
        {
            lblLabs.Text = "All";
        }
        else
        {
            lblLabs.Text = drpLabs.SelectedItem.Text + " Lab";

        }
        lblPmt.Text = radPmtList.SelectedItem.Text;
        if (txtFromDt.Text == "" && txtToDt.Text == "")
        {
            lblDate.Text = "Last one month from current Date";
        }

        else
        {
            lblDate.Text = txtFromDt.Text + " To " + txtToDt.Text;
        }

        if (TxtBOE.Text == "")
        {
            LblBOE.Text = "N/A";
        }
        else
        {
            LblBOE.Text = TxtBOE.Text;
        }

    }
    protected void drpRegion_SelectedIndexChanged(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Bind the region .
        /// Created by                  : FICS Development Team
        /// Created on                  : Apr 2014
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Manjur on 03-04-2014.
        /// </summary>
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet Ds = null;
        try
        {
            ReportProp myProp = new ReportProp();
            myProp.QType = "3";
            myProp.Port = drpRegion.SelectedItem.Value;
            Client.Open();
            Ds = Client.GetTestDetails(myProp);
            Client.Close();
            drpLabs.DataSource = Ds.Tables[0];
            drpLabs.DataTextField = "LabName";
            drpLabs.DataValueField = "LabID";
            drpLabs.DataBind();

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
            Ds.Dispose();
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    protected void linkExportExcel_Click(object sender, EventArgs e)
    {
        // DataListItem item = (DataListItem) DatalistDetials.Items[1] ;
        // HiddenField hdnLab = (HiddenField)item.FindControl("hdnLabId");


        //hdnLab.Visible = false;
        DatalistDetials.Visible = true;
        Response.Clear();
        Response.ClearHeaders();
        string attachment = "attachment; filename=Sampledetails.xls";
        Response.Charset = "UTF-8";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        DatalistDetials.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
        DatalistDetials.Visible = false;
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }
}
