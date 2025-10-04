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

public partial class Admin_Payment_Report : System.Web.UI.Page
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

                BindDetails();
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
    private void BindDetails()
    {
        /// <summary>
        /// Purpose : To bind application payment details
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet Ds = null;
        try
        {
            ReportProp MyProp = new ReportProp();
            MyProp.QType = "5";
            MyProp.Port = Session["PortID"].ToString();
            //MyProp.LabID = "All";
            Client.Open();
            Ds = Client.GetTestDetails(MyProp);
            Client.Close();


            GVDetails.DataSource = Ds.Tables[0]; 
            GVDetails.DataBind();

            foreach (GridViewRow dr in GVDetails.Rows)
            {
                Label lblamt = (Label)dr.FindControl("lblAmt");
                TotAmount += Convert.ToDecimal(lblamt.Text);

                Label lblSmpl = (Label)dr.FindControl("lblSmpl");
                TotSample += Convert.ToDecimal(lblSmpl.Text); 
            }
            Label lbltotamt = (Label)GVDetails.FooterRow.FindControl("LblTotalAmount");
            Label LblTotalSMPL = (Label)GVDetails.FooterRow.FindControl("LblTotalSMPL");
            lbltotamt.Text = TotAmount.ToString() + " [INR]";
            LblTotalSMPL.Text = TotSample.ToString() + " [Samples]";
            TotSample = 0;

     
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
    
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose : To search the application payment details
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet Ds = null;
        try
        {
            ReportProp myProp = new ReportProp();
            myProp.QType = "6";
            myProp.Port = Session["PortID"].ToString();
            //myProp.LabID = drpLabs.SelectedValue;
            myProp.PmtType = radPmtList.SelectedValue;
            myProp.FromDate = txtFromDt.Text;
            myProp.ToDate = txtToDt.Text;
            Client.Open();
            Ds = Client.GetTestDetails(myProp);
            Client.Close();

            GVDetails.DataSource = Ds.Tables[0];
            GVDetails.DataBind();

            foreach (GridViewRow dr in GVDetails.Rows)
            {
                Label lblamt = (Label)dr.FindControl("lblAmt");
                TotAmount += Convert.ToDecimal(lblamt.Text);

                Label lblSmpl = (Label)dr.FindControl("lblSmpl");
                TotSample += Convert.ToDecimal(lblSmpl.Text);
            }
            Label lbltotamt = (Label)GVDetails.FooterRow.FindControl("LblTotalAmount");
            Label LblTotalSMPL = (Label)GVDetails.FooterRow.FindControl("LblTotalSMPL");
            lbltotamt.Text = TotAmount.ToString() + " [INR]";
            LblTotalSMPL.Text = TotSample.ToString() + " [Samples]";
            TotSample = 0;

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
            lblDate.Text = "Last two months from current Date";
        }

        else
        {
            lblDate.Text = " From " + txtFromDt.Text + " To " + txtToDt.Text;
        }

    }
   
    protected void linkExportExcel_Click(object sender, EventArgs e)
    {

        GVDetails.Visible = true;
        Response.Clear();
        Response.ClearHeaders();
        string attachment = "attachment; filename=PaymentDetails.xls";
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
        //DatalistDetials.Visible = false;
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }
}
