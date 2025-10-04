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

public partial class Admin_SmplYrReport : System.Web.UI.Page
{
    DataSet DS = new DataSet();
    int a, b, c, d = 0;
    double i, f = 0;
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
            client.Open();
            DS = client.GetSaMPLEReport();
            client.Close();
            grd_SmplSummary.DataSource = DS.Tables[1];
            grd_SmplSummary.DataBind();
            lbl_Start.Text = DS.Tables[0].Rows[0]["start"].ToString();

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
    protected void grd_SmplSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //e.Row.Cells[0].Text = DS.Tables[0].Rows[0]["C1"].ToString();
            e.Row.Cells[1].Text = DS.Tables[0].Rows[0]["Port"].ToString();
            e.Row.Cells[2].Text = DS.Tables[0].Rows[0]["C1"].ToString();
            e.Row.Cells[3].Text = DS.Tables[0].Rows[0]["C2"].ToString();
            e.Row.Cells[4].Text = DS.Tables[0].Rows[0]["C3"].ToString();
            e.Row.Cells[5].Text = DS.Tables[0].Rows[0]["C4"].ToString();
            e.Row.Cells[6].Text = DS.Tables[0].Rows[0]["C5"].ToString();
            e.Row.Cells[7].Text = DS.Tables[0].Rows[0]["C6"].ToString();
         }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            a = a + int.Parse(e.Row.Cells[2].Text);
            b = b + int.Parse(e.Row.Cells[3].Text);
            c = c + int.Parse(e.Row.Cells[4].Text);
            d = d + int.Parse(e.Row.Cells[5].Text);
            i = i + double.Parse(e.Row.Cells[6].Text);
            f = f + double.Parse(e.Row.Cells[7].Text);
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        { 
           e.Row.Cells[1].Text = "Total";
           e.Row.Cells[2].Text = a.ToString();
           e.Row.Cells[3].Text = b.ToString();
           e.Row.Cells[4].Text = c.ToString();
           e.Row.Cells[5].Text = d.ToString();
           e.Row.Cells[6].Text = i.ToString();
           e.Row.Cells[7].Text = f.ToString();

           e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Left;
           e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Center;
           e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Center;
           e.Row.Cells[4].HorizontalAlign = HorizontalAlign.Center;
           e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;
           e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Right;
           e.Row.Cells[7].HorizontalAlign = HorizontalAlign.Right;
           e.Row.Cells[1].Font.Size = 10;
           e.Row.Cells[2].Font.Size = 10;
           e.Row.Cells[3].Font.Size = 10;
           e.Row.Cells[4].Font.Size = 10;
           e.Row.Cells[5].Font.Size = 10;
           e.Row.Cells[6].Font.Size = 10;
           e.Row.Cells[7].Font.Size = 10;
            
        }

    }
}
