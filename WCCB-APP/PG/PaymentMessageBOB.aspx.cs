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
using CHA;
using OPUS.SFA;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using ReTest;
using System.Text;

public partial class FBO_PaymentMessage : System.Web.UI.Page
{
    string ID = "", FBOID = "", Amount = "";
    DataSet ds = new DataSet();
    string ErrMsg = "";
    string Insert = "";
    int Status = 0;
    string IMP_email = "";

    CHAClient client = new CHAClient();
    CommonFunctions CF = new CommonFunctions();
    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    FSSAI_OfficerClient Off_Client = new FSSAI_OfficerClient();
    FSSAIProperty Prop = new FSSAIProperty();

    CompositeDataTypes myprop = new CompositeDataTypes();

    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //insert_paymentVerification_Log_Details();//Added by jitendra as on 14/04/2014

        if (Session["USERID"] == null)
        {
            Response.Redirect("~/error.htm");
        }
        else
        {
            Amount =Session["NetAmount"]==null?"": Session["NetAmount"].ToString();
            //FBOID = Session["FBOID"].ToString();
            //ID = Session["REFID"].ToString().Trim();

            if (!IsPostBack)
            {
                display();
                //if (Session["ReTest"] == null || Session["ReTest"] == "")
                //InsertDetails();
                //else if (Session["ReTest"].ToString() == "Y")
                //InsertRetestDetails();

            }
        }

    }


    public void display()
    {
        #region commented code
        //PGResponse oPgResp = new PGResponse();
        //EncryptionUtil lEncUtil = new EncryptionUtil();
        //string respcd = null;
        //string respmsg = null;
        //string astrResponseData = null;
        //string strMerchantId, astrFileName = null;
        //string strDigest = null;
        //string astrsfaDigest = null;

        //strMerchantId = "00001657";
        //astrFileName = "d://key//00001656.key";

        //if (Request.ServerVariables["REQUEST_METHOD"] == "POST")
        //{

        //    astrResponseData = Request.Form["DATA"];
        //    strDigest = Request.Form["EncryptedData"];
        //    astrsfaDigest = lEncUtil.getHMAC(astrResponseData, astrFileName, strMerchantId);

        //    if (strDigest.Equals(astrsfaDigest))
        //    {
        //        oPgResp.getResponse(astrResponseData);
        //        respcd = oPgResp.RespCode;
        //        respmsg = oPgResp.RespMessage;
        //    }
        //}
        //Session["ResponseCode"] = oPgResp.RespCode;
        //Session["ResponseMessage"] = oPgResp.RespMessage;
        //Session["MerchantTxnId"] = oPgResp.TxnId;
        //Session["EpgTxnId"] = oPgResp.EPGTxnId;
        #endregion

       // String key = "465869452badbc483ea96605dedfa7c3a4b06c09";
        try
        {
        String key = Session["Seckey"].ToString();
        String data = "";
        String txnId = Request["TxId"];
        String txnStatus = Request["TxStatus"];
        String amount = Request["amount"];
        String pgTxnId = Request["pgTxnNo"];
        String issuerRefNo = Request["issuerRefNo"];
        String authIdCode = Request["authIdCode"];
        String firstName = Request["firstName"];
        String lastName = Request["lastName"];
        String pgRespCode = Request["pgRespCode"];
        String zipCode = Request["addressZip"];
        String reqSignature = Request["signature"];
        String originalAmount = Request["originalAmount"];
        String adjustedAmount = Request["adjustedAmount"];

        String signature = "";
        bool flag = true;
        if (txnId != null)
        {
            data += txnId;
        }
        if (txnStatus != null)
        {
            data += txnStatus;
        }
        if (amount != null)
        {
            data += amount;
        }
        if (pgTxnId != null)
        {
            data += pgTxnId;
        }
        if (issuerRefNo != null)
        {
            data += issuerRefNo;
        }
        if (authIdCode != null)
        {
            data += authIdCode;
        }
        if (firstName != null)
        {
            data += firstName;
        }
        if (lastName != null)
        {
            data += lastName;
        }
        if (pgRespCode != null)
        {
            data += pgRespCode;
        }
        if (zipCode != null)
        {
            data += zipCode;
        }
        signature = CitrusPay.MerchantKit.Infrastructure.CitrusPaySignatureRequestor.GenerateHMAC(data, key);

        if (reqSignature != null && !signature.Equals(reqSignature))
        {
            flag = false;
        }
        if (flag)
        {

            Session["TxId"] = Request["TxId"] == null ? "" : Request["TxId"];
            Session["TxRefNo"] = Request["TxRefNo"] == null ? "" : Request["TxRefNo"];
            Session["pgTxnNo"] = Request["pgTxnNo"] == null ? "" : Request["pgTxnNo"];
            Session["TxStatus"] = Request["TxStatus"] == null ? "" : Request["TxStatus"];
            Session["amount"] = Request["amount"] == null ? "" : Request["amount"];
            Session["originalAmount"] = Request["originalAmount"] == null ? "" : Request["originalAmount"];
            Session["adjustedAmount"] = Request["adjustedAmount"] == null ? "" : Request["adjustedAmount"];

            Session["pgRespCode"] = Request["pgRespCode"] == null ? "" : Request["pgRespCode"];
    

            Session["pgRespCode"] = Request["pgRespCode"]==null?"":Request["pgRespCode"];

        }
        else
        {
            //Request Signature Error

        }
        
        //BindReceipt();
        if (Session["ReTest"] == null || Session["ReTest"] == "")
            {
                AddVIFeeStatus();
                InsertDetails();
                
            }
           
        else if (Session["ReTest"].ToString() == "Y")
            InsertRetestDetails();

        else AddVIFeeStatus();


        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn =Session["USERTYPE"]==null?"": Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }

        finally
        {
           // CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    void AddVIFeeStatus()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       
        DataSet ds = new DataSet();
        try
        {
            string consignID = Session["CID_A"] == null ? "" : Session["CID_A"].ToString().Replace("'", "''");
            client.Open();           
            ds = client.AddVIFee(consignID);
            client.Close();
            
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

    private void InsertDetails()
    {

        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes myprop = new CompositeDataTypes();
        try
        {

            //if (Session["pgRespCode"].ToString().Trim() == "0")
            //{
            //try
            //{
            myprop.ConsignmentID = Session["CID_A"] == null ? "" : Session["CID_A"].ToString().Replace("'", "''");
            myprop.PGNo = Session["pgTxnNo"] == null ? "" : Session["pgTxnNo"].ToString().Trim().Replace("'", "''");
            myprop.NetAmount = Session["originalAmount"] == null ? "" : Session["originalAmount"].ToString().Replace("'", "''");
            myprop.ServiceTaxAmt = "0";
            myprop.Sample = Session["Sample"] == null ? "" : Session["Sample"].ToString().Replace("'", "''");
            //myprop.Payment = Session["NetAmount"].ToString().Replace("'", "''");
            //************Added By Jitendra as on 06.12.2014********************//
            if (!string.IsNullOrEmpty(Convert.ToString(Session["originalAmount"])))
                myprop.Payment = Session["originalAmount"] == null ? "" : Session["originalAmount"].ToString().Replace("'", "''");
            else
                myprop.Payment = Session["Amount"] == null ? "" : Session["Amount"].ToString().Replace("'", "''");
            //**************************End**************************************//
            //myprop.CHA_LicenceNo = Session["USERNAME"].ToString().Replace("'", "''");
            myprop.UserType = Session["USERTYPE"] == null ? "" : Session["USERTYPE"].ToString().Replace("'", "''");
            myprop.DDIssuedate = DateTime.Today.ToString("dd/MM/yyyy");
            myprop.DDIssueBank = "Online";
            myprop.DDBranchName = "BOB";
            //myprop.TotalPaymentDeducted = Session["adjustedAmount"].ToString();
            myprop.CreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            myprop.UserID = Session["USERID"] == null ? "" : Session["USERID"].ToString();
            //Prop.UserType = Session["USERTYPE"] == null ? "" : Session["USERTYPE"].ToString();
            //Prop.ConsignmentID = Session["AppID_Tr"] == null ? "" : Session["AppID_Tr"].ToString();
            //Prop.TxnRefID = Request["pgTxnNo"] == null ? "" : Request["pgTxnNo"];//change txn no
            myprop.TxnNo = Session["TxId"] == null ? "" : Session["TxId"].ToString();
            myprop.TxnResponseCode = Session["pgRespCode"] == null ? "" : Session["pgRespCode"].ToString();
            myprop.TxnStatus = Session["TxStatus"] == null ? "" : Session["TxStatus"].ToString();
            myprop.AdjustedAmount = Session["adjustedAmount"] == null ? "" : Session["adjustedAmount"].ToString();
            //Prop.CreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            myprop.VerifyStatus = string.Empty;


            client.Open();
            Status = client.InsertPayment(myprop);
            client.Close();
            if (Session["pgRespCode"].ToString() == "0")
            {
                SendMail(Session["CID_A"].ToString(), Session["USERTYPE"].ToString());
                Response.Redirect("~/CHA/Paid_ReceiptPG.aspx");
            }
            else
            {
                BindReceipt();
            }


        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"] == null ? "" : Session["USERTYPE"].ToString();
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



    private void BindReceipt()
    {
        try
        {
            lblRefidID.Text = Session["TxRefNo"] == null ? "" : Session["TxRefNo"].ToString();
            lblApptID.Text = Session["CID_A"] == null ? "" : Session["CID_A"].ToString();
            //if (Session["pgRespCode"].ToString().Trim() == "1")
            //{
            //    lblTxnStatus.Text = "Transaction rejected by the card issuer bank";
            //}
            //else if (Session["pgRespCode"].ToString().Trim() == "2")
            //{
            //    lblTxnStatus.Text = "Transaction unsucessful.";
            //}
            //else if (Session["pgRespCode"].ToString().Trim() == "3")
            //{
            //    lblTxnStatus.Text = "Transaction cancel by user";
            //}
            //else if (Session["pgRespCode"].ToString().Trim() == "0")
            //{
            //    lblTxnStatus.Text = "Payment SUCCESSFULL";
            //}
            //else
            //{
            //    lblTxnStatus.Text = Session["ResponseCode"].ToString();
            //}
            lblTxnStatus.Text = Session["TxStatus"].ToString();
            lblTxnNumber.Text = Session["TxId"].ToString();
            //TransLog();
            //lblAmount.Text = Session["TotalAmount"].ToString();
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"] == null ? "" : Session["USERTYPE"].ToString();
            LGN.Open();

            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }

        finally
        {

            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }

    protected void lnk_Home_Click(object sender, EventArgs e)
    {
        //Response.Redirect("../UserLogin/Summary.aspx");
        if (Session["ReTest"] != "")
        {
            if (Session["ReTest"] != "Y")
            {
                if (Session["USERTYPE"] == "CHA")
                {
                    Response.Redirect("../CHA/List_Payment.aspx");
                }
                else if (Session["USERTYPE"] == "IMP")
                {
                    Response.Redirect("../Importer/List_Payment.aspx");
                }
                else
                {
                    Response.Redirect("../AOLogin.aspx");
                }
            }
            if (Session["ReTest"] == "Y")
            {
                if (Session["USERTYPE"] == "CHA")
                {
                    Response.Redirect("~/CHA/List_Retest_Payment.aspx");
                }
                else if (Session["USERTYPE"] == "IMP")
                {
                    Response.Redirect("~/Importer/List_Retest_Payment.aspx");
                }
                else
                {
                    Response.Redirect("~/AOLogin.aspx");
                }

            }
        }
    }

    private void InsertRetestDetails()
    {
        //ReTestClient retestclient = new ReTestClient();
        ReTestClient ReTest_client = new ReTestClient();
        ReTestProperties myprop = new ReTestProperties();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        //ReTestProperties a = new ReTestProperties();

        try
        {

            //if (Session["pgRespCode"].ToString().Trim() == "0")
            // {
            myprop.ConsignmentID = Session["CID_A"] == null ? "" : Session["CID_A"].ToString().Replace("'", "''");
            myprop.PGNo = Session["pgTxnNo"] == null ? "" : Session["pgTxnNo"].ToString().Trim().Replace("'", "''");
            myprop.NetAmount = Session["originalAmount"] == null ? "" : Session["originalAmount"].ToString().Replace("'", "''");
            myprop.ServiceTaxAmt = "0";
            myprop.Sample = Session["Sample"] == null ? "" : Session["Sample"].ToString().Replace("'", "''");
            //************Added By Jitendra as on 06.12.2014********************//
            if (!string.IsNullOrEmpty(Convert.ToString(Session["originalAmount"])))
                myprop.Payment = Session["originalAmount"] == null ? "" : Session["originalAmount"].ToString().Replace("'", "''");
            else
                myprop.Payment = Session["Amount"] == null ? "" : Session["Amount"].ToString().Replace("'", "''");
            //********************End*******************************************//
            myprop.CHA_LicenceNo = Session["USERNAME"] == null ? "" : Session["USERNAME"].ToString().Replace("'", "''");
            myprop.UserType = Session["USERTYPE"] == null ? "" : Session["USERTYPE"].ToString().Replace("'", "''");
            myprop.DDIssuedate = DateTime.Today.ToString("dd/MM/yyyy");
            myprop.DDIssueBank = "Online";
            myprop.DDBranchName = "BOB";
            myprop.HSCode = Session["HSCODE"] == null ? "" : Session["HSCODE"].ToString();
            myprop.ItemCode = Session["Item"] == null ? "" : Session["Item"].ToString();
            myprop.DocsUpload = string.Empty;
            myprop.PaymentType = "Online";
            //myprop.TotalPaymentDeducted = Session["adjustedAmount"].ToString();
            myprop.CreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            myprop.UserID = Session["USERID"] == null ? "" : Session["USERID"].ToString();
            //Prop.UserType = Session["USERTYPE"] == null ? "" : Session["USERTYPE"].ToString();
            //Prop.ConsignmentID = Session["AppID_Tr"] == null ? "" : Session["AppID_Tr"].ToString();
            //Prop.TxnRefID = Request["pgTxnNo"] == null ? "" : Request["pgTxnNo"];//change txn no
            myprop.TxnNo = Session["TxId"] == null ? "" : Session["TxId"].ToString();
            myprop.TxnResponseCode = Session["pgRespCode"] == null ? "" : Session["pgRespCode"].ToString();
            myprop.TxnStatus = Session["TxStatus"] == null ? "" : Session["TxStatus"].ToString();
            myprop.AdjustedAmount = Session["adjustedAmount"] == null ? "" : Session["adjustedAmount"].ToString();
            //Prop.CreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            myprop.VerifyStatus = string.Empty;

            ReTest_client.Open();
            Status = ReTest_client.InsertPayment_Retest(myprop);
            ReTest_client.Close();

            // string AppID =Session["CID_A"]==null?"": Session["CID_A"].ToString().Replace("'", "''");
            // ClientScript.RegisterClientScriptBlock(Page.GetType(), "InvalidArgs", "alert('Payment Submited Successfully!')", true);
            if (Session["pgRespCode"].ToString() == "0")
            {
                Response.Redirect("~/CHA/Paid_ReceiptPG.aspx");
            }
            else
                BindReceipt();


            //}
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"] == null ? "" : Session["USERTYPE"].ToString();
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
    //*****************Added By Jitendra as on 14.04.2015****************//
    string bind_IMPEmailID(string consignID)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        string Emails = "";
        DataSet ds = new DataSet();
        try
        {

            client.Open();
            ds = client.BindImporterMailID(consignID);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    if (Emails == "")
                        Emails = row["IMP_EMAIL"].ToString();
                    else if (Emails != "")
                    {
                        Emails += "," + row["IMP_EMAIL"].ToString();
                    }

                }

            }
            return Emails;
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return Emails = "";
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }
    void SendMail(string consignID,string UserType)
    {
        if (UserType == "CHA")
        {
            IMP_email = bind_IMPEmailID(consignID);
            IMP_email = Session["CHAEmail"].ToString() + "," + IMP_email;
        }
        if (UserType == "IMP")
        {
            IMP_email = Session["IMPEmail"].ToString();
        }
        string Subject = "NOC Application - WCCB Import Clearance System";
        StringBuilder str = new StringBuilder();
        StringBuilder MailMsg = new StringBuilder();
        MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
        MailMsg.AppendFormat("Dear " + Session["FULLNAME"].ToString());
        MailMsg.AppendFormat("<br/><br/>Your payment for NOC Application No. " + consignID + " has been received on " + DateTime.Today.ToString("dd/MM/yyyy") + ".<br/> Please check your FICS account for more details.");

        MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ");
        MailMsg.AppendFormat("<br/>-----------------------");
        MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
        MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
        MailMsg.AppendFormat("</font>");

        SendMail objMail = new SendMail();
        if (IMP_email != null && IMP_email.ToString() != "")
        {
            objMail.Mail(IMP_email, Subject, MailMsg.ToString());
        }
    }
    //*********************************End**************************************//
}
