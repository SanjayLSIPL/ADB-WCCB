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
using FSSAI_Officer;
using ReTest;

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
            // lnk_Pay.Visible = true;
            lblReceipt.Visible = true;
            //  CheckPaymentStatus();

            //CheckPaymentTimeSatus();
            if (!string.IsNullOrEmpty(Convert.ToString(Session["CID_A"])))
            {
                //************Added By Jitendra as on 04.12.2015*****************************************//
                InsertPaymentVeriFication_Log(Session["USERTYPE"].ToString(), Session["USERID"].ToString(), Session["CID_A"].ToString(), Session["TxnRefID"].ToString());
                //*************************end**********************************************************//
                CheckPaymentTimeSatus();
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
        /// Created on                  : DEC 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CompositeDataTypes myprop = new CompositeDataTypes();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       
        try
        { 
            if(!string.IsNullOrEmpty(Convert.ToString(Session["CID_A"])))
              {
                  tblmain.Visible = true;
                  dverror.Visible = false;
                   DataSet ds = new DataSet();
                   client.Open();
                   ds = client.BindPGDetailsForConsignment(Session["CID_A"].ToString());
                   client.Close();
                   if (ds.Tables[0].Rows.Count > 0)
                   {
                           Seckey = ds.Tables[0].Rows[0]["SecretKey"].ToString();
                           AccessKey=ds.Tables[0].Rows[0]["AccessKey"].ToString();
                    }
                   if (ds.Tables[1].Rows.Count > 0)
                   {
                         Seckey = ds.Tables[1].Rows[0]["SecretKey"].ToString();
                         AccessKey = ds.Tables[1].Rows[0]["AccessKey"].ToString();
                       
                   }

                   if (!string.IsNullOrEmpty(Convert.ToString(Seckey)))
                   {
					   
					   System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls12;
                       //Session["Seckey"] = ds1.Tables[0].Rows[0]["SecretKey"].ToString();
                       string key = Seckey.ToString(); //"465869452badbc483ea96605dedfa7c3a4b06c09";
                       CitrusPay.MerchantKit.Infrastructure.CitruspayConstants.merchantKey = key;
                       string merchantId = AccessKey.ToString();
                       string merchantTxnId = Session["TxnRefID"] == null ? "" : Session["TxnRefID"].ToString();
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
                               //if (enquiry.RespCode == "0")
                               // {

                               if (Convert.ToInt32(ViewState["VerifyDate"].ToString()) == 0 && Convert.ToInt32(ViewState["VerifyCount"].ToString()) == 0)
                               {
                                
                                   if (Session["ReTest"] == null || Session["ReTest"] == "")
                                       InsertDetails();
                                   else if (Session["ReTest"].ToString() == "Y")
                                       InsertRetestDetails();
                               }
                              else if ((ViewState["RespCode"].ToString() == "4" && Convert.ToInt32(ViewState["VerifyDate"].ToString()) <= 10))
                               {
                                   dvMsg.Visible = true;
                                   dvReceipt.Visible = false;
                                   lblMsg.Text = "We have not yet received your transaction update. Please wait for 10-15 minutes before trying again.";
                                  
                                  
                               }
                               else
                               {
                                   if (Session["ReTest"] == null || Session["ReTest"] == "")
                                       InsertDetails();
                                   else if (Session["ReTest"].ToString() == "Y")
                                       InsertRetestDetails();
                               }

                                  

                           }
                       }
                       else
                       {
                          ViewState["RespMsg"] = enquiryResult.RespMsg;
                          ViewState["RespCode"] = enquiryResult.RespCode;
                          if (enquiryResult.RespCode == "200")
                           {
                               //ViewState["RespMsg"] = enquiryResult.RespMsg;
                               //ViewState["RespCode"] = enquiryResult.RespCode;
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
                            //lblMsg.Text = "Verification service is not responding at this moment. Please try after sometime. In case of repeated failures please contact us on fics@fssai.gov.in with mail subject " + '"' + "Verification Failure" + '"' + ":" + enquiryResult.RespCode + ", " + enquiryResult.RespMsg;

                            lblMsg.Text = "Verification service is not responding at this moment. Please try after sometime. In case of repeated failures please contact us on fics@fssai.gov.in with mail subject " + '"' + "Verification Failure'"+"'.";

                            dvReceipt.Visible = false;
                            lnk_Pay.Visible = false;
                            lblReceipt.Visible = false;
                           }
                       }
                       Update_PaymentVeriFication_Log(Session["CID_A"].ToString(), Session["TxnRefID"].ToString(), ViewState["RespMsg"].ToString(), ViewState["RespCode"].ToString());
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
            tblmain.Visible = false;
            dverror.Visible = true;
            lblerror.Text = "Verification service is not responding at this moment. Please try after sometime. In case of repeated failures please contact us on fics@fssai.gov.in.";

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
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
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes myprop = new CompositeDataTypes();
        try
        {

            // if (Session["pgRespCode"].ToString().Trim() == "0")
            // {
            myprop.ConsignmentID = Session["CID_A"] == null ? "" : Session["CID_A"].ToString().Replace("'", "''");
            myprop.PGNo = ViewState["TxRefNo"] == null ? "" : ViewState["TxRefNo"].ToString().Trim().Replace("'", "''");
            myprop.NetAmount = Session["Amount"] == null ? "" : Session["Amount"].ToString().Replace("'", "''");
            myprop.ServiceTaxAmt = "0";
            myprop.Sample = Session["Sample"] == null ? "" : Session["Sample"].ToString().Replace("'", "''");
            //myprop.Payment = Session["NetAmount"].ToString().Replace("'", "''");
            myprop.Payment = Session["Amount"] == null ? "" : Session["Amount"].ToString().Replace("'", "''");
            //myprop.CHA_LicenceNo = Session["USERNAME"].ToString().Replace("'", "''");
            myprop.UserType = Session["USERTYPE"] == null ? "" : Session["USERTYPE"].ToString().Replace("'", "''");
            //myprop.DDIssuedate = ViewState["DDIssuedate"] == null ? "" : Convert.ToDateTime(ViewState["DDIssuedate"]).ToString("dd/MM/yyyy");
            myprop.DDIssuedate = string.Empty;
            myprop.DDIssueBank = "Online";
            myprop.DDBranchName = "BOB";
            // myprop.TotalPaymentDeducted = string.Empty;
            myprop.CreatedOn = ViewState["DDIssuedate"] == null ? "" : ViewState["DDIssuedate"].ToString();
            //***********This bolck is use to save Online TXN log Details***************************
            myprop.UserID = Session["USERID"] == null ? "" : Session["USERID"].ToString();
            myprop.TxnNo = Session["TxnRefID"] == null ? "" : Session["TxnRefID"].ToString();
            myprop.TxnResponseCode = ViewState["RespCode"] == null ? "" : ViewState["RespCode"].ToString();
            myprop.TxnStatus = ViewState["RespMsg"] == null ? "" : ViewState["RespMsg"].ToString();
            myprop.AdjustedAmount = ViewState["AdjustedAmount"] == null ? "" : ViewState["AdjustedAmount"].ToString();
            myprop.VerifyStatus = "Verified";

            //**************************************************************************************//
            client.Open();
            Status = client.InsertPayment(myprop);
            client.Close();
            //if (Status == -1)
            //{
            //    ClientScript.RegisterClientScriptBlock(Page.GetType(), "InvalidArgs", "alert('Your Payment have been Already submitted!')", true);
            //}
            //else if (Status == 0)
            //{
            //    ClientScript.RegisterClientScriptBlock(Page.GetType(), "InvalidArgs", "alert('Error Occured, Please Try Again!')", true);
            //}
            //else
            //{
            //string AppID = Session["CID_A"]==null?"": Session["CID_A"].ToString().Replace("'", "''");
            if (ViewState["RespCode"].ToString() == "0")
            {
                dvMsg.Visible = false;
                // ClientScript.RegisterClientScriptBlock(Page.GetType(), "InvalidArgs", "alert('Payment Updated Successfully!')", true);
                Response.Redirect("~/CHA/Paid_ReceiptPG.aspx");
            }
            else if (ViewState["RespCode"].ToString() == "4" && Convert.ToInt32(ViewState["VerifyDate"].ToString()) <= 10)
            {
                dvMsg.Visible = true;
                dvReceipt.Visible = false;
                lblMsg.Text = "We have not yet received your transaction update.Please wait for 10-15 minutes before trying again.";
            }
            else
            {
                BindReceipt();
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
            lblApptID.Text = Session["CID_A"] == null ? "" : Session["CID_A"].ToString();
            lblTxnStatus.Text = ViewState["RespMsg"] == null ? "" : ViewState["RespMsg"].ToString();
            lblTxnNumber.Text = Session["TxnRefID"] == null ? "" : Session["TxnRefID"].ToString();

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
        /// <summary>
        /// Purpose                     : This function is used to insert the payment details after coming from Citrus  for the Retest application(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : DEC 2015
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        ReTestClient ReTest_client = new ReTestClient();
        ReTestProperties myprop = new ReTestProperties();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        //ReTestProperties a = new ReTestProperties();

        try
        {

            // if (Session["pgRespCode"].ToString().Trim() == "0")
            // {
            myprop.ConsignmentID = Session["CID_A"] == null ? "" : Session["CID_A"].ToString().Replace("'", "''");
            myprop.PGNo = ViewState["TxRefNo"] == null ? "" : ViewState["TxRefNo"].ToString().Trim().Replace("'", "''");
            myprop.NetAmount = Session["Amount"] == null ? "" : Session["Amount"].ToString().Replace("'", "''");
            myprop.ServiceTaxAmt = "0";
            myprop.Sample = Session["Sample"].ToString().Replace("'", "''");
            myprop.Payment = Session["Amount"] == null ? "" : Session["Amount"].ToString().Replace("'", "''");
            myprop.CHA_LicenceNo = Session["USERNAME"] == null ? "" : Session["USERNAME"].ToString().Replace("'", "''");
            myprop.UserType = Session["USERTYPE"] == null ? "" : Session["USERTYPE"].ToString().Replace("'", "''");
            myprop.DDIssuedate = Convert.ToDateTime(ViewState["DDIssuedate"]).ToString("dd/MM/yyyy");
            myprop.DDIssueBank = "Online";
            myprop.DDBranchName = "BOB";
            myprop.HSCode = Session["HSCODE"].ToString();
            myprop.ItemCode = Session["Item"].ToString();
            myprop.DocsUpload = string.Empty;
            myprop.PaymentType = "Online";

            //***********This bolck is use to save Online TXN log Details***************************
            myprop.UserID = Session["USERID"] == null ? "" : Session["USERID"].ToString();
            myprop.TxnNo = Session["TxnRefID"] == null ? "" : Session["TxnRefID"].ToString();
            myprop.TxnResponseCode = ViewState["RespCode"] == null ? "" : ViewState["RespCode"].ToString();
            myprop.TxnStatus = ViewState["RespMsg"] == null ? "" : ViewState["RespMsg"].ToString();
            myprop.AdjustedAmount = ViewState["AdjustedAmount"] == null ? "" : ViewState["AdjustedAmount"].ToString();
            myprop.VerifyStatus = "Verified";

            //**************************************************************************************//
            //myprop.TotalPaymentDeducted = Session["adjustedAmount"].ToString();
            myprop.CreatedOn = Convert.ToDateTime(ViewState["DDIssuedate"]).ToString("yyyy-MM-dd HH:mm:ss");
            ReTest_client.Open();
            Status = ReTest_client.InsertPayment_Retest(myprop);
            ReTest_client.Close();

            // ClientScript.RegisterClientScriptBlock(Page.GetType(), "InvalidArgs", "alert('Payment Submited Successfully!')", true);
            if (ViewState["RespCode"].ToString() == "0")
            {
                dvMsg.Visible = false;
                // ClientScript.RegisterClientScriptBlock(Page.GetType(), "InvalidArgs", "alert('Payment Updated Successfully!')", true);
                Response.Redirect("~/CHA/Paid_ReceiptPG.aspx");
            }
            else if (ViewState["RespCode"].ToString() == "4" && Convert.ToInt32(ViewState["VerifyDate"].ToString()) <= 10)
            {
                dvMsg.Visible = true;
                dvReceipt.Visible = false;
                lblMsg.Text = "We have not yet received your transaction update.Please wait for 10-15 minutes before trying again.";
            }
            else
            {
                dvMsg.Visible = false;
                BindReceipt();
            }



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
    #region//******CheckPaymentTimeSatus******ADDED BY JITENDRA AS ON 20.12.2014**************************//

    void CheckPaymentTimeSatus()
    {
        /// <summary>
        /// Purpose                     : This function is used to check the verification count in case of forwarded transaction to enable/disable payment link
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2014
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            tblmain.Visible = true;
            dverror.Visible = false;
            Client.Open();
            DataSet ds = Client.CheckPaymentTimeStatus(Session["CID_A"].ToString(), Session["Item"] == null ? "" : Session["Item"].ToString(), Session["ReTest"] == null ? "" : Session["ReTest"].ToString());
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewState["VerifyDate"] = ds.Tables[0].Rows[0]["VerifyDate"].ToString();
                ViewState["VerifyCount"] = ds.Tables[0].Rows[0]["verifysec"].ToString();
                if (Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString()) <= 5)
                {
                    dvMsg.Visible = true;
                    dvReceipt.Visible = false;
                    lblMsg.Text = " Verification option shall be enabled in few minutes. Kindly re-try after sometime.";
                }

                else
                {
                    CheckPaymentStatus();
                    //dvMsg.Visible = false;

                }
            }
            else
            {
                ViewState["VerifyDate"] = "0";
                ViewState["VerifyCount"] = "0";
                CheckPaymentStatus();
                //dvMsg.Visible = false;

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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    #endregion//END
    #region//******************ADDED BY JITENDRA AS ON 04.01.2016**************************//
    void InsertPaymentVeriFication_Log(string UserType, string Userid, string ConID, string TxnNO)
    {
        /// <summary>
        /// Purpose                     : This function is used to insert the Payment VeriFication Log details at the time of payment verification.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2016
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CompositeDataTypes myprop = new CompositeDataTypes();
        try
        {
            myprop.ConsignmentID = ConID;
            myprop.UserType = UserType;
            myprop.UserID = Userid;
            myprop.TxnNo = TxnNO;
            Client.Open();
            int i = Client.InsertPaymentVeriFication_Log(myprop);
            Client.Close();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    #endregion//ENDa

    #region//******************ADDED BY JITENDRA AS ON 04.01.2016**************************//
    void Update_PaymentVeriFication_Log(string ConID, string TxnNO, string RespMsg, string RespCode)
    {
        /// <summary>
        /// Purpose                     : This function is used to update the Payment VeriFication Log details at the time of payment verification.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2016
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CompositeDataTypes myprop = new CompositeDataTypes();
        try
        {
            //myprop.ConsignmentID = ConID;
            //myprop.TxnNo = TxnNO;
            Client.Open();
            int i = Client.Update_PaymentVeriFication_Log(ConID,TxnNO, RespMsg, RespCode);
            Client.Close();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    #endregion//ENDa
}