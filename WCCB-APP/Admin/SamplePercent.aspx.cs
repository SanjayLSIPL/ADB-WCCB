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
using FSSAI_ImportLogin;
using System.Globalization;
public partial class Admin_SamplePercent : System.Web.UI.Page
{
    DataSet DS = new DataSet();
    int c1, c2, c3 = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            GetsMPLSummary();
        }
    }
    void GetsMPLSummary()
    {
        ER.Visible = false;
        lbl_ER.Text = "";
        AdminReportClient client = new AdminReportClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            string from, To = string.Empty;
            if (txt_StartDT.Text != "" && txt_ToDT.Text != "")
            {
                DateTime dt1 = new DateTime();
                DateTime dt2 = new DateTime();
                DateTimeFormatInfo format = new DateTimeFormatInfo();
                format.ShortDatePattern = "dd/MM/yyyy";
                dt1 = Convert.ToDateTime(txt_StartDT.Text, format);
                dt2 = Convert.ToDateTime(txt_ToDT.Text.Trim(), format);
                
                from = dt1.ToString();
                To = dt2.ToString();
                client.Open();
                DS = client.GetSamplingPercentageReport(from, To);
                client.Close();
                lbl_Report.Text = "Showing Report For Period From " + txt_StartDT.Text + " To " + txt_ToDT.Text;

            }
            else
            {
                from = null;
                To = null;
                client.Open();
                DS = client.GetSamplingPercentageReport(from, To);
                client.Close();
                lbl_Report.Text = "Showing Report For Period From 01/06/2011 Till Today";
            }
            
            grd_SmplSummary.DataSource = DS.Tables[0];
            grd_SmplSummary.DataBind();
            

        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "Error Occurred While Loading The Page, Please Try Again Later";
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
            DS.Dispose();
            DS = null;
        }
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        ER.Visible = false;
        lbl_ER.Text = "";
        if (txt_StartDT.Text == "" || txt_ToDT.Text == "")
        {
            ER.Visible = true;
            lbl_ER.Text = "Please enter From Date and To Date in order to generate report";
        }
        else
        {
            DateTime dt1 = new DateTime();
            DateTime dt2 = new DateTime();
            DateTime dt3 = new DateTime();

            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            dt1 = Convert.ToDateTime(txt_StartDT.Text, format);
            dt2 = Convert.ToDateTime(txt_ToDT.Text.Trim(), format);
            dt3 = Convert.ToDateTime(DateTime.Today.ToShortDateString());
            if (dt1 > dt2)
            {
                ER.Visible = true;
                lbl_ER.Text = "From date can NOT be greater To Date";
            }
            else if (dt1 > dt3)
            {
                ER.Visible = true;
                lbl_ER.Text = "From date can NOT be greater then today";
            }
            else if (dt2 > dt3)
            {
                ER.Visible = true;
                lbl_ER.Text = "To date can NOT be greater then today";
            }
            else
            { GetsMPLSummary(); }
        
        }
        
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        txt_StartDT.Text = "";
        txt_ToDT.Text = "";
        GetsMPLSummary();
    }
    protected void grd_SmplSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            c1 = c1 + int.Parse(e.Row.Cells[2].Text);
            c2 = c2 + int.Parse(e.Row.Cells[3].Text);
            c3 = c3 + int.Parse(e.Row.Cells[4].Text);     
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[1].Text = "Total";
            e.Row.Cells[2].Text = c1.ToString();
            e.Row.Cells[3].Text = c2.ToString();
            e.Row.Cells[4].Text = c3.ToString();
            e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Center;
            e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Center;
            e.Row.Cells[4].HorizontalAlign = HorizontalAlign.Center;
            
            e.Row.Cells[1].Font.Size = 10;
            e.Row.Cells[2].Font.Size = 10;
            e.Row.Cells[3].Font.Size = 10;
            e.Row.Cells[4].Font.Size = 10;
        }
    }
}
