using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CHA;
using System.Data;
using FSSAI_ImportLogin;

public partial class CHA_PaymentDD : System.Web.UI.Page
{
    private Random random = new Random();
    string Appid = "", amount = "", ErrMsg = "", amountWithoutTax = "", ServiceTax = "", Sample = "";
    int Status = 0;
    URLRandomNumber randomnumber = new URLRandomNumber();
    CHAClient client = new CHAClient();
    CompositeDataTypes myprop = new CompositeDataTypes();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        Appid = Session["CID_A"].ToString();

        amountWithoutTax = Session["Amount"].ToString();
        ServiceTax = Session["Tax"].ToString();
        amount = Session["Pay"].ToString();
        Sample = Session["Sample"].ToString();
        if (!Page.IsPostBack)
        {
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            this.Session["CaptchaImageText"] = GenerateRandomCode();

            lblNetAmount.Text = amount.ToString() + ".00[INR]";
            lblSample.Text = Sample.ToString();
            lblGross.Text = amountWithoutTax.ToString() + ".00[INR]";

            BindDetails();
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
        /// Purpose                     : This Function is used to bind the application for draft payment.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindPaymentOfDraft(Appid);
            client.Close();

            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {

                    lblSample.Text = ds.Tables[0].Rows[0][4].ToString();
                    lblGross.Text = ds.Tables[0].Rows[0][2].ToString();

                    lblNetAmount.Text = ds.Tables[0].Rows[0][5].ToString();
                    txtDDNumber.Text = ds.Tables[0].Rows[0][1].ToString();
                    txtDDDate.Text = ds.Tables[0].Rows[0][6].ToString();
                    txtIssueBank.Text = ds.Tables[0].Rows[0][7].ToString();
                    txtBranch.Text = ds.Tables[0].Rows[0][8].ToString();
                    Tr_Remark.Visible = true;
                    txtRemark.Text = ds.Tables[0].Rows[0][9].ToString();
                    BtnUpdate.Visible = true;
                    BtnSubmit.Visible = false;
                }
                else
                {

                    lblNetAmount.Text = amount.ToString();
                    lblSample.Text = Sample.ToString();
                    lblGross.Text = amountWithoutTax.ToString() + ".00";

                    txtDDNumber.Text = "";
                    txtDDDate.Text = "";
                    txtIssueBank.Text = "";
                    txtBranch.Text = "";
                    Tr_Remark.Visible = false;
                    BtnUpdate.Visible = false;
                    BtnSubmit.Visible = true;
                }
            }
            else
            {

                lblNetAmount.Text = amount.ToString();
                lblSample.Text = Sample.ToString();
                lblGross.Text = amountWithoutTax.ToString() + ".00";

                txtDDNumber.Text = "";
                txtDDDate.Text = "";
                txtIssueBank.Text = "";
                txtBranch.Text = "";
                BtnUpdate.Visible = false;
                BtnSubmit.Visible = true;
                Tr_Remark.Visible = false;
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }

    protected void BtnCancel_Click(object sender, EventArgs e)
    {
        if (Session["USERTYPE"] == "CHA")
        {
            Response.Redirect("~/CHA/List_Payment.aspx");
        }
        else if (Session["USERTYPE"] == "IMP")
        {
            Response.Redirect("~/Importer/List_Payment.aspx");
        }
        else
        {
            Response.Redirect("~/Default.aspx");
        }
    }

    private string GenerateRandomCode()
    {
        string s = "";
        for (int i = 0; i < 6; i++)
            s = String.Concat(s, this.random.Next(10).ToString());
        return s;
    }


    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            int lenth = lblGross.Text.Length;
            myprop.ConsignmentID = Session["CID_A"].ToString();
            myprop.PGNo = txtDDNumber.Text.ToString().Trim().Replace("'", "");

            myprop.NetAmount = lblGross.Text.ToString().Replace("'", "");
            myprop.ServiceTaxAmt = lblService.Text.ToString().Replace("'", "");
            myprop.Sample = lblSample.Text.ToString().Replace("'", "");
            myprop.Payment = lblNetAmount.Text.ToString().Replace("'", "");
            myprop.CHA_LicenceNo = Session["USERNAME"].ToString().Replace("'", "");
            myprop.UserType = Session["USERTYPE"].ToString().Replace("'", "");
            myprop.DDIssuedate = txtDDDate.Text.ToString().Trim().Replace("'", "");
            myprop.DDIssueBank = txtIssueBank.Text.ToString().Trim().Replace("'", "");
            myprop.DDBranchName = txtBranch.Text.ToString().Trim().Replace("'", "");

            if (txtDDNumber.Text.ToString() == "000000")
            {
                lbl_ER.Text = "Please enter valid DD Number!";
                ER.Visible = true;

            }
            else
            {
                Status = client.Insert_PaymentViaDD_details(myprop);
            }

            if (Status == -1)
            {
                lbl_ER.Text = "Your Payment have been Already submitted!";
                ER.Visible = true;
            }
            else if (Status == 0)
            {
                lbl_ER.Text = "Error Occured, Please Try Again!";
                ER.Visible = true;
            }
            else
            {
                string AppID = Session["CID_A"].ToString();
                lbl_Success.Text = "Payment Submited Successfully!";
                SC_DIV.Visible = true;
                Btn_GoBack.Visible = true;
                BtnSubmit.Visible = false;
                Response.Redirect("~/CHA/PaymentMessage.aspx?AppID=" + AppID.ToString().Trim() + "");
            }
        }
        catch (Exception Ex)
        {
            ErrMsg = Ex.Message.ToString();
        }
    }


    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            int lenth = lblGross.Text.Length;
            myprop.ConsignmentID = Session["CID_A"].ToString();
            myprop.PGNo = txtDDNumber.Text.ToString().Trim().Replace("'", "");

            myprop.NetAmount = lblGross.Text.ToString().Substring(0, lenth - 5).Replace("'", "");
            myprop.ServiceTaxAmt = "0";
            myprop.Sample = lblSample.Text.ToString().Replace("'", "''");

            myprop.Payment = lblNetAmount.Text.ToString().Replace("'", "");
            myprop.CHA_LicenceNo = Session["USERNAME"].ToString();
            myprop.UserType = Session["USERTYPE"].ToString();
            myprop.DDIssuedate = txtDDDate.Text.ToString().Trim().Replace("'", "");
            myprop.DDIssueBank = txtIssueBank.Text.ToString().Trim().Replace("'", "");
            myprop.DDBranchName = txtBranch.Text.ToString().Trim().Replace("'", "");

            if (txtDDNumber.Text.ToString() == "000000")
            {
                lbl_ER.Text = "Please enter valid DD Number!";
                ER.Visible = true;
            }
            else
            {
                Status = client.Update_PaymentViaDD_details(myprop);
            }


            if (Status == -1)
            {

                lbl_ER.Text = "Your Payment have been Already submitted!";
                ER.Visible = true;

            }
            else if (Status == 0)
            {
                lbl_ER.Text = "Error Occured, Please Try Again!";
                ER.Visible = true;
            }
            else
            {
                string AppID = Session["CID_A"].ToString();
                lbl_Success.Text = "Payment Submited Successfully!";
                SC_DIV.Visible = true;
                Btn_GoBack.Visible = true;
                BtnSubmit.Visible = false;
                Response.Redirect("~/CHA/PaymentMessage.aspx?AppID=" + AppID.ToString().Trim() + "");
            }
        }
        catch (Exception Ex)
        {
            ErrMsg = Ex.Message.ToString();
        }
    }
    
}
