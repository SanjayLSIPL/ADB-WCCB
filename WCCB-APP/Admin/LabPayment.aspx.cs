using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using FSSAI_AdminRole;
using FSSAI_ImportLogin;


public partial class Admin_LabPayment : System.Web.UI.Page
{
    DataSet ds;
    string ErrMsg = "", APPID = "", Clarification = "", Sample = "", Payment = "";
    DataTable dtPaid = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        APPID = Request.QueryString["AppID"].ToString();
        Sample = Request.QueryString["Sample"].ToString();
        if (!Page.IsPostBack)
        {
            BindApplication();
            BindTable();
        }
    }

    private void BindTable()
    {
        if (Session["dtPaid"] != null)
        {
            Session.Remove("dtPaid");
        }

        dtPaid = new DataTable("dtPaid");

        DataColumn AppID = new DataColumn("AppID", typeof(string));
        dtPaid.Columns.Add(AppID);

        DataColumn SampleID = new DataColumn("SampleID", typeof(string));
        dtPaid.Columns.Add(SampleID);

        DataColumn Clarification = new DataColumn("Clarification", typeof(string));
        dtPaid.Columns.Add(Clarification);

        DataColumn PaymentFlag = new DataColumn("PaymentFlag", typeof(string));
        dtPaid.Columns.Add(PaymentFlag);

        DataColumn Status = new DataColumn("Status", typeof(string));
        dtPaid.Columns.Add(Status);

        DataColumn Remarks = new DataColumn("Remarks", typeof(string));
        dtPaid.Columns.Add(Remarks);

        dtPaid.Rows.Add("", "", "", "", "", "");
        Session["dtPaid"] = dtPaid;
    }

    private void BindApplication()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

            client.Open();
            ds = client.BindAppsDetailsForPaymentofLab(APPID.ToString());
            client.Close();

            grd_SampleForPayments.DataSource = ds.Tables[0];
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
        }

    }

    protected void Btn_Proceed_Click(object sender, EventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            //if (Validate())
            //{
            BindTable();
            DataTable dtPayment = (DataTable)Session["dtPaid"];
            if (dtPayment.Rows[0]["AppID"].ToString().Length == 0)
            {
                dtPayment.Rows.RemoveAt(0);
            }

            foreach (GridViewRow DR in grd_SampleForPayments.Rows)
            {
                string Consignment = DR.Cells[0].Text.ToString();
                string SampleID = DR.Cells[2].Text.ToString();
                //Label lblConsign = (Label)DR.FindControl("lbl_ConID");
                //Label lblSample = (Label)DR.FindControl("lbl_SampleID");

                if (txtRemarks.Text.Length == 0)
                {
                    dtPayment.Rows.Add(Consignment.ToString(), SampleID.ToString(), "N", "Y", "Paid", "Paid");
                }
                else
                {
                    dtPayment.Rows.Add(Consignment.ToString(), SampleID.ToString(), "N", "Y", "Paid", txtRemarks.Text.Replace("'", "''"));
                }
            }

            DataSet dsPayment = new DataSet();
            dsPayment.Tables.Add(dtPayment.Copy());
            string XmlStatus = dsPayment.GetXml();

            AddNew objFSSAI = new AddNew();
            objFSSAI.XMLPayment = XmlStatus.ToString();
            objFSSAI.Flag = Clarification.ToString();
            objFSSAI.Sample = Sample.ToString();
            objFSSAI.ApplicationID = dtPayment.Rows[0]["AppID"].ToString();
            objFSSAI.USERTYPE = Session["USERID"].ToString();

            objFSSAI.AmountPaid = txtAmount.Text.Replace("'", "''");
            objFSSAI.DDNo = txtDDNumber.Text.Replace("'", "''");
            objFSSAI.DDDate = txtDDDate.Text.Replace("'", "''");
            objFSSAI.Bank = txtIssueBank.Text.Replace("'", "''");
            objFSSAI.Branch = txtBranch.Text.Replace("'", "''");


            client.Open();
            string status = client.UpdateLabPayment(objFSSAI);
            client.Close();

            if (int.Parse(status) == 1)
            {
                lblAppErr.Visible = false;
                Response.Redirect("LabApprovedPaymentMessage.aspx");
            }
            else
            {
                lblAppErr.Visible = true;
                lblAppErr.Text = "Error Occured, Please Try Again.";
            }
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    bool Validate()
    {
        bool Flag = true;

        foreach (GridViewRow DR in grd_SampleForPayments.Rows)
        {
            DropDownList ddlAction = (DropDownList)DR.FindControl("ddlAction");
            TextBox txtRemarks = (TextBox)DR.FindControl("txtRemark");
            Label lblErr = (Label)DR.FindControl("lblErr");
            Label lblErrText = (Label)DR.FindControl("lblErrText");

            if (ddlAction.SelectedValue.Trim() == "0")
            {
                lblErr.Visible = true;
                Flag = false;
            }
            else
            {
                lblErr.Visible = false;
                Flag = true;
            }

            if (((ddlAction.SelectedValue.Trim() == "2") || (ddlAction.SelectedValue.Trim() == "0")) && (txtRemarks.Text.Length == 0))
            {
                lblErrText.Visible = true;
                Flag = false;
            }
            else
            {
                lblErrText.Visible = false;
                Flag = true;
            }
        }

        return Flag;
    }

    protected void ddlAction_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddlAction = (DropDownList)sender;
        GridViewRow row = (GridViewRow)ddlAction.NamingContainer;
        Label lblErr = (Label)row.FindControl("lblErr");
        Label lblErrText = (Label)row.FindControl("lblErrText");
        TextBox txtRemark = (TextBox)row.FindControl("txtRemark");

        if (ddlAction.SelectedIndex != 0)
        {
            lblErr.Visible = false;
            if (ddlAction.SelectedValue.Trim() == "2" || ddlAction.SelectedValue.Trim() == "0")
            {
                if (txtRemark.Text.Length > 0)
                {
                    lblErrText.Visible = false;
                }
                else
                {
                    lblErrText.Visible = true;
                }
            }
            else
            {
                lblErrText.Visible = false;
            }
        }
        else
        {
            lblErr.Visible = true;
        }

    }

    protected void txtRemark_TextChanged(object sender, EventArgs e)
    {
        TextBox txtRemarks = (TextBox)sender;
        GridViewRow row = (GridViewRow)txtRemarks.NamingContainer;
        Label lblErrText = (Label)row.FindControl("lblErrText");
        DropDownList ddlAction = (DropDownList)row.FindControl("ddlAction");

        if (ddlAction.SelectedValue.Trim() == "0" || ddlAction.SelectedValue.Trim() == "2")
        {
            if (txtRemarks.Text.Length > 0)
            {
                lblErrText.Visible = false;
            }
            else
            {
                lblErrText.Visible = true;
            }
        }
        else
        {
            lblErrText.Visible = false;
        }
    }

    protected void BtnHome_Click(object sender, EventArgs e)
    {
        Response.Redirect("ListofPaymentApprovalForLab.aspx");
    }

    protected void lblAppID_Click(object sender, EventArgs e)
    {
        //LinkButton lnkView = (LinkButton)sender;
        //GridViewRow GVR = (GridViewRow)lnkView.NamingContainer;

        //Session["ConsignmentID"] = lnkView.Text.ToString().Replace("'", "''");

        //Response.Redirect("~/CHA_Module/AppView.aspx");
    }

    protected void grd_SampleForPayments_DataBound(object sender, EventArgs e)
    {
        GridView grd_SampleForPayments = (GridView)sender;

        #region Merge Cell
        for (int rowIndex = grd_SampleForPayments.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow gvRow = grd_SampleForPayments.Rows[rowIndex];
            GridViewRow gvPreviousRow = grd_SampleForPayments.Rows[rowIndex + 1];

            Label lblPrd = (Label)gvRow.FindControl("lbl_ConID");
            Label lblPrdPrev = (Label)gvPreviousRow.FindControl("lbl_ConID");

            Label lnkPrd = (Label)gvRow.FindControl("lblAppID");
            Label lnkPrdPrev = (Label)gvPreviousRow.FindControl("lblAppID");


            if (lblPrd.Text == lblPrdPrev.Text)
            {
                if (gvPreviousRow.Cells[0].RowSpan < 2)
                {
                    gvRow.Cells[0].RowSpan = 2;
                }
                else
                {
                    gvRow.Cells[0].RowSpan = gvPreviousRow.Cells[0].RowSpan + 1;
                }
                gvPreviousRow.Cells[0].Visible = false;
            }

            if (lnkPrd.Text == lnkPrdPrev.Text)
            {
                if (gvPreviousRow.Cells[1].RowSpan < 2)
                {
                    gvRow.Cells[1].RowSpan = 2;
                }
                else
                {
                    gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan + 1;
                }
                gvPreviousRow.Cells[1].Visible = false;
            }


        }
        #endregion
    }
}
