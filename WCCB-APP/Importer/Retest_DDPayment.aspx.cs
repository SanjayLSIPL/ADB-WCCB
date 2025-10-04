using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using System.Data.Sql;
using CHA;
using ReTest;
using FSSAI_ImportLogin;
using System.Configuration;

public partial class CHA_Retest_DDPayment : System.Web.UI.Page
{
    private Random random = new Random();
    string CID_A = "", amount = "", ErrMsg = "", amountWithoutTax = "", ServiceTax = "", Sample = "", ItemCode = "";
    int Status = 0;
    URLRandomNumber randomnumber = new URLRandomNumber();

    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        CID_A = Session["CID_A"].ToString();
        amountWithoutTax = Session["Amount"].ToString();
        ServiceTax = Session["Tax"].ToString();
        amount = Session["Pay"].ToString();
        Sample = Session["Sample"].ToString();
        ItemCode = Session["Item"].ToString();

        if (!Page.IsPostBack)
        {
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            this.Session["CaptchaImageText"] = GenerateRandomCode();
            //lblApp.Text = CID_A.ToString();
            lblNetAmount.Text = amount.ToString();
            lblSample.Text = Sample.ToString();
            lblGross.Text = amountWithoutTax.ToString();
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

    /// <summary>
    /// Purpose : TThis function is used to bind the Retest application fro DD payment.
    /// Created by : FICS Development Team.
    /// Created on : Feb 2011
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    private void BindDetails()
    {
        DataSet ds = new DataSet();
        //CHAClient client = new CHAClient();
        ReTestClient client = new ReTestClient();

        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        string Itemcode = Session["Item"].ToString();
        string CID_A = Session["CID_A"].ToString();

        try
        {
            client.Open();
            ds = client.BindPaymentDetails(CID_A, Itemcode);

            client.Close();

            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    //lblApp.Text = ds.Tables[0].Rows[0][0].ToString();
                    lblSample.Text = ds.Tables[0].Rows[0][4].ToString();
                    lblGross.Text = ds.Tables[0].Rows[0][2].ToString();
                    //lblService.Text = ds.Tables[0].Rows[0][3].ToString();
                    lblNetAmount.Text = ds.Tables[0].Rows[0][5].ToString();
                    txtDDNumber.Text = ds.Tables[0].Rows[0][1].ToString();
                    txtDDDate.Text = ds.Tables[0].Rows[0][6].ToString();
                    txtIssueBank.Text = ds.Tables[0].Rows[0][7].ToString();
                    txtBranch.Text = ds.Tables[0].Rows[0][8].ToString();
                    lblpaymntRjctrmrk.Text = ds.Tables[0].Rows[0]["ClrRMk"].ToString();
                    TR_RmrksRjctd.Visible = true;
                    Tr_Remark.Visible = true;
                    BtnUpdate.Visible = true;
                    BtnSubmit.Visible = false;

                    hylviewDD.Visible = true;
                    hylviewDD.NavigateUrl = ds.Tables[0].Rows[0]["DDName"].ToString();
                    lnk_DeleteFile.Visible = true;
                    btnDDUpload.Visible = false;
                    inpFileDDscaCopy.Visible = false;

                    ViewState["myDDURL"] = ds.Tables[0].Rows[0]["DDName"].ToString();

                }
                else
                {
                    lblNetAmount.Text = amount.ToString();
                    lblSample.Text = Sample.ToString();
                    lblGross.Text = amountWithoutTax.ToString();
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
                //lblApp.Text = CID_A.ToString();
                lblNetAmount.Text = amount.ToString();
                lblSample.Text = Sample.ToString();
                lblGross.Text = amountWithoutTax.ToString();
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
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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
            Response.Redirect("~/CHA/List_Retest_Payment.aspx");
        }
        else if (Session["USERTYPE"] == "IMP")
        {
            Response.Redirect("~/Importers/ImporterPayment_List.aspx");
        }
        else
        {
            Response.Redirect("~/AOLogin.aspx");
        }
    }

    /// <summary>
    /// Purpose :               : To generate the random number code.
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 03-08-2012.
    /// </summary>

    private string GenerateRandomCode()
    {
        string s = "";
        for (int i = 0; i < 6; i++)
            s = String.Concat(s, this.random.Next(10).ToString());
        return s;
    }

    /// <summary>
    /// Purpose : To insert the payment details.
    /// Created by : FICS Development Team.
    /// Created on : Feb 2011
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        //ReTestClient retestclient = new ReTestClient();
        ReTestClient ReTest_client = new ReTestClient();
        ReTestProperties myprop = new ReTestProperties();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        //ReTestProperties a = new ReTestProperties();

        try
        {
            if (inpFileDDscaCopy.Visible == false && btnDDUpload.Visible == false)
            {

                myprop.ConsignmentID = Session["CID_A"].ToString().Replace("'", "''");
                myprop.PGNo = txtDDNumber.Text.ToString().Trim().Replace("'", "''");
                myprop.NetAmount = lblGross.Text.ToString().Replace("'", "''");
                myprop.ServiceTaxAmt = lblService.Text.ToString().Replace("'", "''");
                myprop.Sample = lblSample.Text.ToString().Replace("'", "''");
                myprop.Payment = lblNetAmount.Text.ToString().Replace("'", "''");
                myprop.CHA_LicenceNo = Session["USERNAME"].ToString().Replace("'", "''");
                myprop.UserType = Session["USERTYPE"].ToString().Replace("'", "''");
                myprop.DDIssuedate = txtDDDate.Text.ToString().Trim().Replace("'", "''");
                myprop.DDIssueBank = txtIssueBank.Text.ToString().Trim().Replace("'", "''");
                myprop.DDBranchName = txtBranch.Text.ToString().Trim().Replace("'", "''");
                myprop.HSCode = Session["HSCODE"].ToString();
                myprop.ItemCode = Session["Item"].ToString();
                myprop.DocsUpload = ViewState["myDDURL"].ToString();
                myprop.PaymentType = Session["PaymentType"].ToString();//Added by jitendra as on 02/04/2014
                ReTest_client.Open();
                Status = ReTest_client.Insert_PaymentViaDD_details(myprop);
                ReTest_client.Close();
                if (Status == -1)
                {
                    lbl_ER.Text = "Your Payment have been Already submitted";
                    ER.Visible = true;

                }
                else if (Status == 0)
                {
                    lbl_ER.Text = "Error Occured, Please Try Again";
                    ER.Visible = true;
                }
                else
                {
                    string CID_A = Session["CID_A"].ToString();
                    lbl_Success.Text = "Payment Submited Successfully";
                    SC_DIV.Visible = true;
                    BtnSubmit.Enabled = false;
                    BtnCancel.Text = "Go Back";
                    //Response.Redirect("~/Importers/PaymentMessage.aspx?CID_A=" + CID_A.ToString().Trim() + "");
                }
            }
            else
            {
                lbl_ER.Text = "Please upload DD Scan copy.";
                ER.Visible = true;
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref ReTest_client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }


    protected void BtnUpdate_Click(object sender, EventArgs e)
    {

        /// <summary>
        /// Purpose : This function is used to update the exsting payment details.
        /// Created by : FICS Development Team.
        /// Created on : Feb 2011
        /// 27/08/2012 : Comments Added By Bhanu
        /// </summary>
        ReTestClient ReTest_client = new ReTestClient();
        ReTestProperties myprop = new ReTestProperties();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            if (inpFileDDscaCopy.Visible == false && btnDDUpload.Visible == false)
            {

                myprop.ConsignmentID = Session["CID_A"].ToString().Replace("'", "''");
                myprop.PGNo = txtDDNumber.Text.ToString().Trim().Replace("'", "''");
                myprop.NetAmount = lblGross.Text.ToString().Replace("'", "''");
                myprop.ServiceTaxAmt = lblService.Text.ToString().Replace("'", "''");
                myprop.Sample = lblSample.Text.ToString().Replace("'", "''");
                myprop.Payment = lblNetAmount.Text.ToString().Replace("'", "''");
                myprop.CHA_LicenceNo = Session["USERNAME"].ToString().Replace("'", "''");
                myprop.UserType = Session["USERTYPE"].ToString().Replace("'", "''");
                myprop.DDIssuedate = txtDDDate.Text.ToString().Trim().Replace("'", "''");
                myprop.DDIssueBank = txtIssueBank.Text.ToString().Trim().Replace("'", "''");
                myprop.DDBranchName = txtBranch.Text.ToString().Trim().Replace("'", "''");
                myprop.HSCode = Session["HSCODE"].ToString();
                myprop.ItemCode = Session["Item"].ToString();
                myprop.DocsUpload = ViewState["myDDURL"].ToString();
                ReTest_client.Open();
                Status = ReTest_client.Update_PaymentViaDD_details(myprop);
                ReTest_client.Close();

                if (Status == -1)
                {
                    lbl_ER.Text = "Your Payment have been Already submitted";
                    ER.Visible = true;
                }
                else if (Status == 0)
                {
                    lbl_ER.Text = "Error Occured, Please Try Again";
                    ER.Visible = true;
                }
                else
                {
                    //string CID_A = Request.QueryString["ConsignmentID"].ToString();
                    lbl_Success.Text = "Payment Updated Successfully.";
                    SC_DIV.Visible = true;

                }
            }
            else
            {
                lbl_ER.Text = "Please upload DD Scan copy.";
                ER.Visible = true;
            }
        }
        catch (Exception Ex)
        {
            //ErrMsg = Ex.Message.ToString();
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref ReTest_client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    protected void btnDDUpload_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        client.Open();
        string doc_ID = client.Get_DocumentID();
        client.Close();


        string path = Server.MapPath("../writereaddata");
        string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
        string ext = Path.GetExtension(Path.GetFileName(inpFileDDscaCopy.PostedFile.FileName));
        string fileName = "DDCopy_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
        clsFileUpload.CHA_Doc_Save(inpFileDDscaCopy, fileName);
        //inpFileDDscaCopy.PostedFile.SaveAs(path + "\\" + fileName);
        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
        ViewState["myDDURL"] = myDocURL;

        if (ViewState["myDDURL"].ToString() != "")
        {
            hylviewDD.Visible = true;
            hylviewDD.NavigateUrl = ViewState["myDDURL"].ToString();
            lnk_DeleteFile.Visible = true;
            btnDDUpload.Visible = false;
            inpFileDDscaCopy.Visible = false;

            lbl_ER.Text = "";
            ER.Visible = false;

        }
    }
    protected void lnk_DeleteFile_Click(object sender, EventArgs e)
    {

        hylviewDD.Visible = false;
        hylviewDD.NavigateUrl = "";
        ViewState["myDDURL"] = "";
        lnk_DeleteFile.Visible = false;
        btnDDUpload.Visible = true;
        inpFileDDscaCopy.Visible = true;
        lbl_ER.Text = "";
        ER.Visible = false;
    }
}
