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
using ShortPayment;

public partial class FBO_PaymentMessage : System.Web.UI.Page
{
    string ID = "", FBOID = "", Amount = "";
    DataSet ds = new DataSet();
    string ErrMsg = "";
    string Insert = "";
    int Status = 0;
    string IMP_email = "";

    ShortPaymentClient client = new ShortPaymentClient();
    CommonFunctions CF = new CommonFunctions();
    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    FSSAI_OfficerClient Off_Client = new FSSAI_OfficerClient();
    FSSAIProperty Prop = new FSSAIProperty();

    CompositeDataTypes_SP myprop = new CompositeDataTypes_SP();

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
        //if (Session["ReTest"] == null || Session["ReTest"] == "")
            InsertDetails();
        //else if (Session["ReTest"].ToString() == "Y")
        //    InsertRetestDetails();
             
            
        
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

    private void InsertDetails()
    {

        ShortPaymentClient client = new ShortPaymentClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes_SP myprop = new CompositeDataTypes_SP();
        try
        {

            //if (Session["pgRespCode"].ToString().Trim() == "0")
            //{
            //try
            //{
            //myprop.ConsignmentID = Session["CID_A"] == null ? "" : Session["CID_A"].ToString().Replace("'", "''");
            myprop.PGNo = Session["pgTxnNo"] == null ? "" : Session["pgTxnNo"].ToString().Trim().Replace("'", "''");
            myprop.NetAmount = Session["originalAmount"] == null ? "" : Session["originalAmount"].ToString().Replace("'", "''");
           
           // myprop.Sample = Session["Sample"] == null ? "" : Session["Sample"].ToString().Replace("'", "''");
            //myprop.Payment = Session["NetAmount"].ToString().Replace("'", "''");
            //************Added By Jitendra as on 06.12.2014********************//
            if (!string.IsNullOrEmpty(Convert.ToString(Session["originalAmount"])))
                myprop.Payment = Session["originalAmount"] == null ? "" : Session["originalAmount"].ToString().Replace("'", "''");
            else
                myprop.Payment = Session["Amount"] == null ? "" : Session["Amount"].ToString().Replace("'", "''");
            //**************************End**************************************//
            //myprop.CHA_LicenceNo = Session["USERNAME"].ToString().Replace("'", "''");
            myprop.UserType = Session["USERTYPE"] == null ? "" : Session["USERTYPE"].ToString().Replace("'", "''");
            //myprop.DDIssuedate = DateTime.Today.ToString("dd/MM/yyyy");
            //myprop.DDIssueBank = "Online";
            //myprop.DDBranchName = "BOB";
            //myprop.TotalPaymentDeducted = Session["adjustedAmount"].ToString();
            //myprop.CreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            myprop.UserID = Session["USERID"] == null ? "" : Session["USERID"].ToString();
            //Prop.UserType = Session["USERTYPE"] == null ? "" : Session["USERTYPE"].ToString();
            //Prop.ConsignmentID = Session["AppID_Tr"] == null ? "" : Session["AppID_Tr"].ToString();
            myprop.TxnNo = Session["TxId"] == null ? "" : Session["TxId"].ToString();
            myprop.TxnResponseCode = Session["pgRespCode"] == null ? "" : Session["pgRespCode"].ToString();
            //myprop.TxnResponseCode = "0";
            myprop.TxnStatus = Session["TxStatus"] == null ? "" : Session["TxStatus"].ToString();
            //myprop.TxnStatus = "SUCCESS";
            myprop.AdjustedAmount = Session["adjustedAmount"] == null ? "" : Session["adjustedAmount"].ToString();
            //Prop.CreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            //myprop.VerifyStatus = string.Empty;


            client.Open();
            Status = client.InsertPayment_SP(myprop);
            client.Close();
            if (Session["pgRespCode"].ToString() == "0")
            {
                //SendMail();
               // Response.Redirect("~/CHA/Paid_ReceiptPG.aspx");
            }
            //else
            //{
                BindReceipt();
            //}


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
           // CF.WCFProxyHandlingContracts(ref client);
            //CF.WCFProxyHandlingContracts(ref LGN);
        }


    }



    private void BindReceipt()
    {
        try
        {
            lblRefidID.Text = Session["TxRefNo"] == null ? "" : Session["TxRefNo"].ToString();
           // lblApptID.Text = Session["CID_A"] == null ? "" : Session["CID_A"].ToString();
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
       
                if (Session["USERTYPE"] == "CHA")
                {
                    Response.Redirect("../CHA/CHAHOME.aspx");
                }
                else if (Session["USERTYPE"] == "IMP")
                {
                    Response.Redirect("../Importer/IMP_Home.aspx");
                }
                else
                {
                    Response.Redirect("../AOLogin.aspx");
                }
            
        }
    

    
    //*****************Added By Jitendra as on 14.04.2015****************//
    
    void SendMail(string consignID,string UserType)
    {
        if (Session["USERTYPE"].ToString() == "CHA")
        {
            //IMP_email = bind_IMPEmailID(consignID);
            IMP_email = Session["CHAEmail"].ToString() + "," + IMP_email;
        }
        if (Session["USERTYPE"].ToString() == "IMP")
        {
            IMP_email = Session["IMPEmail"].ToString();
        }
        string Subject = "Short Payment - FSSAI Food Import Clearance System";
        StringBuilder str = new StringBuilder();
        StringBuilder MailMsg = new StringBuilder();
        MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
        MailMsg.AppendFormat("Dear " + Session["FULLNAME"].ToString());
        MailMsg.AppendFormat("<br/><br/>Payment of Rs. " + Session["originalAmount"].ToString() + " has been received on "+DateTime.Today.ToString("dd/MM/yyyy") +" as short payment charges for Lab Analysis");

        MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ");
        MailMsg.AppendFormat("<br/>-----------------------");
        MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
        MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
        MailMsg.AppendFormat("</font>");

        SendMail objMail = new SendMail();
        if (IMP_email != null && IMP_email.ToString() != "")
        {
            objMail.Mail("syedasadhasan@gmail.com", Subject, MailMsg.ToString());
        }
    }
    //*********************************End**************************************//
}
