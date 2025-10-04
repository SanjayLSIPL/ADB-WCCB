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

public partial class Admin_PrdCatRep : System.Web.UI.Page
{
    DataSet DS = new DataSet();
    double a, b, c, d, f = 0;
    string Port, From, To = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {

            GetProductCatReport(null, null, null);
            lbl_Results.Text = "Displaying Report For All Ports From Jun 01, 2011 Till Today";
            DropDown();
        }
    }
    void GetProductCatReport(string Port, string From, string To)
    {
        ER.Visible = false;
        lbl_ER.Text = "";
        AdminReportClient client = new AdminReportClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            DS = client.GetProductCatReport(Port, From, To);
            client.Close();
            grd_ProductWiseRep.DataSource = DS.Tables[0];
            grd_ProductWiseRep.DataBind();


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
            //DS.Dispose();
            //DS = null;
        }

    }
    void DropDown()
    {
        drp_Port.DataSource = DS.Tables[1];

        drp_Port.DataTextField = "Port";
        drp_Port.DataValueField = "ID";
        drp_Port.DataBind();
        drp_Port.Items.Insert(0, new ListItem("-ALL-", "0"));
    }
    protected void btn_Generate_Click(object sender, EventArgs e)
    {
        if (txt_FromDt.Text == "" || txt_ToDT.Text == "")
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
            dt1 = Convert.ToDateTime(txt_FromDt.Text, format);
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
            {
                if (drp_Port.SelectedIndex != 0)
                {
                    GetProductCatReport(drp_Port.SelectedValue.ToString(), dt1.ToString(), dt2.ToString());

                    lbl_Results.Text = "Displaying Report For Port : " + drp_Port.SelectedItem.Text + " From Date " + txt_FromDt.Text + " To Date " + txt_ToDT.Text;
                }
                else
                {
                    GetProductCatReport(null, dt1.ToString(), dt2.ToString());
                    lbl_Results.Text = "Displaying Report For Port : " + drp_Port.SelectedItem.Text + " From Date " + txt_FromDt.Text + " To Date " + txt_ToDT.Text;
                }
            }
        }

    }
    protected void grd_ProductWiseRep_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            a = a + double.Parse(e.Row.Cells[2].Text);
            b = b + double.Parse(e.Row.Cells[3].Text);
            c = c + double.Parse(e.Row.Cells[4].Text);
            d = d + double.Parse(e.Row.Cells[5].Text);
            f = f + double.Parse(e.Row.Cells[6].Text);
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[1].Text = "Total";
            e.Row.Cells[2].Text = a.ToString();
            e.Row.Cells[3].Text = b.ToString();
            e.Row.Cells[4].Text = c.ToString();
            e.Row.Cells[5].Text = d.ToString();
            e.Row.Cells[6].Text = f.ToString();

            e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Center;
            e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Center;
            e.Row.Cells[4].HorizontalAlign = HorizontalAlign.Center;
            e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Center; 
            e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Center;

            e.Row.Cells[1].Font.Size = 10;
            e.Row.Cells[2].Font.Size = 10;
            e.Row.Cells[3].Font.Size = 10;
            e.Row.Cells[4].Font.Size = 10;
            e.Row.Cells[5].Font.Size = 10;
            e.Row.Cells[6].Font.Size = 10;
        }
    }
}
