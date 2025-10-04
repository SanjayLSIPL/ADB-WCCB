using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using FSSAI_AdminRole;
using FSSAI_ImportLogin;

public partial class Admin_List_LabPaymentApproval : System.Web.UI.Page
{
    DataTable dtPayment = new DataTable();
    DataSet ds;
    string ErrMsg = "";
    int TotalSample = 0;
    double TotalServiceTax = 0;
    double TotalPayment = 0;

    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!Page.IsPostBack)
        {
            BindApplication();
        }
    }

    private void BindApplication()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            ds = client.BindAppsForPaymentofLab();
            client.Close();

            dtPayment = ds.Tables[1];
            Session["dtPayment"] = dtPayment;
            grd_SampleForPayments.DataSource = ds;
            grd_SampleForPayments.DataBind();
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

    protected void grd_SampleForPayments_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Process")
        {
            GridViewRow GVR = (GridViewRow)((Control)e.CommandSource).Parent.Parent;
            Label lblAppId = (Label)GVR.FindControl("lbl_ConID");
            Label lblSample = (Label)GVR.FindControl("lblSample");

            Response.Redirect("AppsPaymentApprovalforLab.aspx?AppID=" + lblAppId.Text.ToString() + "&Sample=" + lblSample.Text + "");
        }
    }


    protected void grd_SampleForPayments_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataTable dt = new DataTable();
            if (Session["dtPayment"].ToString() != null)
            {
                dt = (DataTable)Session["dtPayment"];
            }

            string lblAppNum = e.Row.Cells[0].Text.ToString();
            int lblSample = int.Parse(e.Row.Cells[3].Text.ToString());
            TotalSample = int.Parse(lblSample.ToString());

            if (dt.Rows.Count > 0)
            {
                TotalPayment = double.Parse(dt.Rows[0][0].ToString()) * TotalSample;
                TotalServiceTax = TotalPayment * double.Parse(dt.Rows[0][1].ToString()) / 100;
            }
            else
            {
                TotalPayment = double.Parse(dt.Rows[0][0].ToString()) * TotalSample;
                TotalServiceTax = TotalPayment * double.Parse(dt.Rows[0][1].ToString()) / 100;
            }

            TotalPayment = TotalPayment + TotalServiceTax;
            e.Row.Cells[3].Text = TotalPayment.ToString();
        }
    }

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton lnkProcess = (LinkButton)sender;
        GridViewRow Temp = (GridViewRow)lnkProcess.NamingContainer;
        HiddenField HdnContainer = (HiddenField)Temp.FindControl("HdnContainer");
        HiddenField HdnSample = (HiddenField)Temp.FindControl("HdnSample");

        Response.Redirect("AppsPaymentApprovalforLab.aspx?AppID=" + HdnContainer.Value + "&Sample=" + HdnSample.Value + "");
    }
    protected void lnkProcess_Click1(object sender, EventArgs e)
    {
        LinkButton lnkProcess = (LinkButton)sender;
        GridViewRow Temp = (GridViewRow)lnkProcess.NamingContainer;
        HiddenField HdnContainer = (HiddenField)Temp.FindControl("HdnContainer");
        HiddenField HdnSample = (HiddenField)Temp.FindControl("HdnSample");

        Response.Redirect("AppsPaymentApprovalforLab.aspx?AppID=" + HdnContainer.Value + "&Sample=" + HdnSample.Value + "");

    }
}
