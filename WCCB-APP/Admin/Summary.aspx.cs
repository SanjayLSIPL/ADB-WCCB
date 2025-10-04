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
using IMPORTER;
using FSSAI_ImportLogin;

public partial class Admin_Summary : System.Web.UI.Page
{
    DataSet ds;
    string a = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            GetSummary();
            DropDown();
        }

    }

    void GetSummary()
    {
        ER.Visible = false;
        lbl_ER.Text = "";
        AdminReportClient client = new AdminReportClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            client.Open();
            ds = client.GetSummary(a);
            client.Close();

            grd_Summary.DataSource = ds.Tables[1];
            grd_Summary.DataBind();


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
            //ds.Dispose();
            //ds = null;
        }
    }
    void DropDown()
    {
        drp_PortName.DataSource = ds.Tables[2];
        drp_PortName.DataValueField = "PORT";
        drp_PortName.DataTextField ="PName";
        drp_PortName.DataBind();
        drp_PortName.Items.Insert(0, new ListItem("-ALL-", "0"));
    
    }
    protected void grd_Summary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Text = ds.Tables[0].Rows[0]["C1"].ToString();
            e.Row.Cells[1].Text = ds.Tables[0].Rows[0]["C2"].ToString();
            e.Row.Cells[2].Text = ds.Tables[0].Rows[0]["C3"].ToString();
            e.Row.Cells[3].Text = ds.Tables[0].Rows[0]["C4"].ToString();
            e.Row.Cells[4].Text = ds.Tables[0].Rows[0]["C5"].ToString();
            e.Row.Cells[5].Text = ds.Tables[0].Rows[0]["C6"].ToString();
            e.Row.Cells[6].Text = "Cumulative";
            e.Row.Cells[7].Text = "Average/Month";
       }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            double a = double.Parse(e.Row.Cells[2].Text.ToString()) + double.Parse(e.Row.Cells[3].Text.ToString()) + double.Parse(e.Row.Cells[4].Text.ToString()) + double.Parse(e.Row.Cells[5].Text.ToString());
            double b = (double.Parse(a.ToString()) / 24.00);
            e.Row.Cells[6].Text = a.ToString();
            e.Row.Cells[7].Text = Math.Round(b,2).ToString();
            
        
        }
    }
    protected void drp_PortName_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drp_PortName.SelectedItem.Value != "0")
        {
            a = drp_PortName.SelectedItem.Value.ToString().Trim();
            lbl_Port.Text = "Displaying report for port : " + drp_PortName.SelectedItem.Text;
            
        }
        else
        {
            a = string.Empty;
            lbl_Port.Text = "Displaying report for All Ports";
        }
        GetSummary();
    }
}
