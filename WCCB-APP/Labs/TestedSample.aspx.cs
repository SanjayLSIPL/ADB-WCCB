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
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        LblRptGenerateDt.Text = System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss");
        if (!IsPostBack)
        {
            BindDetails();
            DispSearchDetails();
        }
        
    }
    private void BindDetails()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the  Payment Report for which Sample(s) have been tested by Laboratory.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet Ds = new DataSet();
        try
        {
            ReportProp MyProp = new ReportProp();
            MyProp.QType = "4";
            MyProp.Port = "All";
            MyProp.LabID = Session["LabID"].ToString();
            Client.Open();
            Ds = Client.GetTestDetails(MyProp);
            Client.Close();
            if (Ds.Tables[0].Rows.Count > 0)
            {
                drpLabs.DataSource = Ds.Tables[0];
                drpLabs.DataTextField = "LabName";
                drpLabs.DataValueField = "LabID";
                drpLabs.DataBind();
                drpLabs.Items.Insert(0, "All");
                drpLabs.SelectedValue = Session["LabID"].ToString();
            }
            if (Ds.Tables[1].Rows.Count > 0)
            {
                Session["SampDetails"] = Ds.Tables[1];
            }

            if (Ds.Tables[2].Rows.Count > 0)
            {
                Session["ListDetails"] = Ds.Tables[2];
                GVDetails.DataSource = Ds.Tables[2];
                GVDetails.DataBind();
            }


            if (Ds.Tables[3].Rows.Count > 0)
            {
                //DatalistDetials.DataSource = Ds.Tables[3];
                //DatalistDetials.DataBind();
               
                Session["LabDetails"] = Ds.Tables[3];
            }

            if (Ds.Tables[4].Rows.Count > 0)
            {
                drpPort.DataSource = Ds.Tables[4];
                drpPort.DataTextField = "port_name";
                drpPort.DataValueField = "port_id";
                drpPort.DataBind();
                drpPort.Items.Insert(0, "Select");

            }

            else 
            {
                drpPort.DataSource = Ds.Tables[5];
                drpPort.DataTextField = "port_name";
                drpPort.DataValueField = "port_id";
                drpPort.DataBind();
                drpPort.Items.Insert(0, "Select");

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
           // Label lblConsignId = (Label)e.Row.FindControl("lblConsId");
            HiddenField hdnConsId = (HiddenField)e.Row.FindControl("hdnConsId");
            Label LblAmount = (Label)e.Row.FindControl("lblAmt");
            HiddenField hdnSampleNo = (HiddenField)e.Row.FindControl("hdnSampleNo");
            TotAmount += Convert.ToDecimal(LblAmount.Text);
            TotSample += Convert.ToDecimal(hdnSampleNo.Value);
            DataTable DtSampDetails = null;
          
            if (Session["SampDetails"] != null)
            {
                DtSampDetails = (DataTable)Session["SampDetails"];
            }

            DataTable dt = new DataTable();
            DataRow[] foundrows = DtSampDetails.Select(" ConsignmentID = '" + hdnConsId.Value + "' ");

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
            lblAmt.Text = TotAmount.ToString();
            lblTotSample.Text = TotSample.ToString();
            TotAmount = 0;
            TotSample = 0;          
        }

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This function is used to search the  Payment Report for which Sample(s) have been tested by Laboratory.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet Ds = null;
        try
        {
            ReportProp myProp = new ReportProp();
            myProp.QType = "2";
            myProp.Port = "All";
            myProp.LabID = drpLabs.SelectedValue;
            myProp.PmtType = radPmtList.SelectedValue;
            myProp.FromDate = txtFromDt.Text;
            myProp.ToDate = txtToDt.Text;           
            myProp.Port = drpPort.SelectedValue;
            Client.Open();
            Ds = Client.GetTestDetails(myProp);
            Client.Close();

            Session["ListDetails"] = Ds.Tables[0];
            GVDetails.DataSource = Ds.Tables[0];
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
        radPmtList.SelectedIndex = 0;
        txtFromDt.Text = "";
        txtToDt.Text = "";
       DispSearchDetails();
    }
    
    private void DispSearchDetails()
    {
        
        lblPmt.Text = radPmtList.SelectedItem.Text;
        if (txtFromDt.Text == "" && txtToDt.Text == "")
        {
            lblDate.Text = "Last one month from current Date";
        }

        else
        {
            lblDate.Text = txtFromDt.Text + " To " + txtToDt.Text;
        }
        if (drpPort.SelectedItem.Text == "Select")
        {
            LblPort.Text = "All Port";
        }
        else
        {
            LblPort.Text = drpPort.SelectedItem.Text;
        }

    }
    protected void linkExportExcel_Click(object sender, EventArgs e)
    {

        GVDetails.Visible = true;
        Response.Clear();
        Response.ClearHeaders();
        string attachment = "attachment; filename=Sampledetails.xls";
        Response.Charset = "UTF-8";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        GVDetails.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
        GVDetails.Visible = false;
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }

}
