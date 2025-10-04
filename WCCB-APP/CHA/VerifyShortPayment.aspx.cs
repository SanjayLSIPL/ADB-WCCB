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
using System.Data.SqlClient;
using CHA;
using FSSAI_ImportLogin;
using ShortPayment;

public partial class BOBPGNET_VerifyPayment : System.Web.UI.Page
{
    int Status = 0;
    string Seckey, AccessKey;
    protected void Page_Load(object sender, EventArgs e)
    {
 
        if (!IsPostBack)
        {
            dvMsg.Visible = false;
            dvReceipt.Visible = true;
            lblReceipt.Visible = true;
           if (!string.IsNullOrEmpty(Convert.ToString(Session["SP_mTxnId"])))
            {
                CheckPaymentStatus();
            }
            else 
            {
                Response.Redirect("~/error.htm");
            }
           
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
    void CheckPaymentStatus()
    {
        /// <summary>
        /// Purpose                     : This function is used to get the payment details which is coming from Citrus.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jun 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        ShortPaymentClient client = new ShortPaymentClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            DataSet ds = new DataSet();
            client.Open();
            ds = client.BindPGDetailsForShortPayment(Session["SP_Location"].ToString());
            client.Close();
            //***********Added By jitendra as on 26/04/2014***********************//
            if(ds.Tables[0].Rows.Count>0)
            {
                //if (string.IsNullOrEmpty(Convert.ToString(Session["Seckey"])))
               // {
                    Seckey = ds.Tables[0].Rows[0]["SecretKey"].ToString();
                    AccessKey=ds.Tables[0].Rows[0]["AccessKey"].ToString();
               // }
            }

                   if (!string.IsNullOrEmpty(Convert.ToString(Seckey)))
                   {
                       //Session["Seckey"] = ds1.Tables[0].Rows[0]["SecretKey"].ToString();
                       string key = Seckey.ToString(); //"465869452badbc483ea96605dedfa7c3a4b06c09";
                       CitrusPay.MerchantKit.Infrastructure.CitruspayConstants.merchantKey = key;
                       string merchantId = AccessKey.ToString();
                       string merchantTxnId = Session["SP_mTxnId"] == null ? "" : Session["SP_mTxnId"].ToString();
                       System.Collections.Generic.IDictionary<string, object> enquiryData = new System.Collections.Generic.Dictionary<string, object>();
                       enquiryData.Add("merchantAccessKey", merchantId);
                       enquiryData.Add("transactionId", merchantTxnId);
                       enquiryData.Add("bankName", "BOB");

                       CitrusPay.MerchantKit.Services.CitrusPayEnquiryService enquiryService =
                                                            new CitrusPay.MerchantKit.Services.CitrusPayEnquiryService();
                       CitrusPay.MerchantKit.Entities.EnquiryCollection enquiryResult =
                                                            enquiryService.Create(enquiryData);

                       System.Diagnostics.Debug.WriteLine("PGSearchResponse received from payment gateway:"
                                                                                           + enquiryResult.RespMsg);
                       System.Collections.Generic.List<CitrusPay.MerchantKit.Entities.Enquiry> enqList = enquiryResult.Enquiry;
                       if (enqList != null && enqList.Count != 0)
                       {
                           foreach (CitrusPay.MerchantKit.Entities.Enquiry enquiry in enqList)
                           {

                               ViewState["TxRefNo"] = enquiry.PgTxnId;
                               ViewState["RespMsg"] = enquiry.RespMsg;
                               ViewState["AdjustedAmount"] = enquiry.Amount;
                               ViewState["RespCode"] = enquiry.RespCode;
                               //ViewState["RespMsg"] = enquiry.RespMsg;
                               ViewState["DDIssuedate"] = enquiry.TxnDateTime;
                               if (enquiry.RespCode == "0")
                               {
                                   ViewState["RespMsg"] = "Success";
                               }

                             
                               InsertDetails();
                                  

                           }
                       }
                       else
                       {
                          if (enquiryResult.RespCode == "200")
                           {
                               ViewState["RespMsg"] = enquiryResult.RespMsg;
                               ViewState["RespCode"] = enquiryResult.RespCode;
                               InsertDetails();
                               //DeleteMerchantLogDetails();
                               //Response.Redirect("");
                               dvMsg.Visible = true;
                               dvReceipt.Visible = false;
                               lblReceipt.Visible = false;
                               lblMsg.Text = "Transaction was not successful. Please make the payment.";
                           }
                           else
                           {                                         
                            dvMsg.Visible = true;
                            lblMsg.Text = "Verification service is not responding at this moment. Please try after sometime. In case of repeated failures please contact us on fics@fssai.gov.in with mail subject " + '"' + "Verification Failure" + '"' + ":" + enquiryResult.RespCode + ", " + enquiryResult.RespMsg;
                            dvReceipt.Visible = false;
                            lnk_Pay.Visible = false;
                            lblReceipt.Visible = false;
                           }
                       }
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
            //CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
     
    }

    private void InsertDetails()
    {
        /// <summary>
        /// Purpose                     : This function is used to insert the payment details after coming from Citrus.
        /// Created by                  : FICS Development Team
        /// Created on                  : DEC 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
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
            myprop.PGNo = ViewState["TxRefNo"] == null ? "" : ViewState["TxRefNo"].ToString().Trim().Replace("'", "''");
            myprop.NetAmount = ViewState["AdjustedAmount"] == null ? "" : ViewState["AdjustedAmount"].ToString().Replace("'", "''");

            // myprop.Sample = Session["Sample"] == null ? "" : Session["Sample"].ToString().Replace("'", "''");
            //myprop.Payment = Session["NetAmount"].ToString().Replace("'", "''");
            //************Added By Jitendra as on 06.12.2014********************//
            //if (!string.IsNullOrEmpty(Convert.ToString(Session["originalAmount"])))
            //    myprop.Payment = Session["originalAmount"] == null ? "" : Session["originalAmount"].ToString().Replace("'", "''");
            //else
            //    myprop.Payment = Session["Amount"] == null ? "" : Session["Amount"].ToString().Replace("'", "''");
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
            myprop.TxnNo = Session["SP_mTxnId"] == null ? "" : Session["SP_mTxnId"].ToString();
            myprop.TxnResponseCode = ViewState["RespCode"] == null ? "" : ViewState["RespCode"].ToString();
            //myprop.TxnResponseCode = "0";
            myprop.TxnStatus = ViewState["RespMsg"] == null ? "" : ViewState["RespMsg"].ToString();
            //myprop.TxnStatus = "SUCCESS";
            myprop.AdjustedAmount = ViewState["AdjustedAmount"] == null ? "" : ViewState["AdjustedAmount"].ToString();
            //Prop.CreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            //myprop.VerifyStatus = string.Empty;


            client.Open();
            Status = client.InsertPayment_SP(myprop);
            client.Close();
            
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
    protected void lnk_Pay_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CHA/PaymentGateway.aspx?ConsignmentID=" + Session["CID_A"].ToString() + "&Payment=" + Session["Pay"].ToString() + "&Amount=" + Session["Amount"].ToString() + "&ServiceTax=" + Session["Tax"].ToString() + "&TotalSample=" + Session["Sample"].ToString() + "");
    }

    private void BindReceipt()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the failure payment details.
        /// Created by                  : FICS Development Team
        /// Created on                  : DEC 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            lblRefidID.Text = ViewState["TxRefNo"] == null ? "" : ViewState["TxRefNo"].ToString();
            lblTxnStatus.Text = ViewState["RespMsg"] == null ? "" : ViewState["RespMsg"].ToString();
            lblTxnNumber.Text = Session["SP_mTxnId"] == null ? "" : Session["SP_mTxnId"].ToString();
     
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
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }

    void DeleteMerchantLogDetails()
    {
        /// <summary>
        /// Purpose                     : This function is used to delete the Merchant Log Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : DEC 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// Use: Not Used.
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes myprop = new CompositeDataTypes();
        try
        {
            myprop.ConsignmentID = Session["CID_A"].ToString();
            client.Open();
            int i = client.DeleteMerchantLogDetails(myprop);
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

    protected void lnk_Home_Click(object sender, EventArgs e)
    {
        
                if (Session["USERTYPE"] == "CHA")
                {
                    Response.Redirect("../CHA/CHAHOME.aspx");
                }
                else if (Session["USERTYPE"] == "IMP")
                {
                    Response.Redirect("../Importer/Imp_Home.aspx");
                }
                else
                {
                    Response.Redirect("../AOLogin.aspx");
                }
            
        
    }

    
   
}