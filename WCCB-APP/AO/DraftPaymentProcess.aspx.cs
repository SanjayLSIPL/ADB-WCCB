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
using System.IO;
using FSSAI_Officer;
using FSSAI_ImportLogin;
using System.Threading;

public partial class AO_DraftPaymentProcess : System.Web.UI.Page
{
    string AppID = "";
    string ErrMsg = "";
    int StatusRej = 0, StatusClair = 0;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["AOID"] == null)
        {
            Response.Redirect("~/Default.aspx");
        }
        if (!IsPostBack)
        {
            BindAppForApprovalofDraftPayment(Session["ConsignmentID"].ToString());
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
    /// Purpose                     : To Get the list of application for rejected NOC.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    private void BindAppForApprovalofDraftPayment(string AppID)
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindApplicationForDraftPaymentDetails(AppID);
            client.Close();

            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblApp.Text = ds.Tables[0].Rows[0][0].ToString();
                    lblSample.Text = ds.Tables[0].Rows[0][1].ToString();
                    lblGross.Text = "Rs." + ds.Tables[0].Rows[0][2].ToString();
                    lblService.Text = "Rs." + ds.Tables[0].Rows[0][3].ToString();
                    lblNetAmount.Text = "Rs." + ds.Tables[0].Rows[0][4].ToString();
                    lblDDNo.Text = ds.Tables[0].Rows[0][5].ToString();
                    lblIssueDate.Text = ds.Tables[0].Rows[0][6].ToString();
                    lblBank.Text = ds.Tables[0].Rows[0][7].ToString();
                    lblBranch.Text = ds.Tables[0].Rows[0][8].ToString();

                    if (ds.Tables[0].Rows[0]["DDName"].ToString() != "" && ds.Tables[1].Rows.Count <= 1)
                    {
                        tr_DDScan.Visible = true;
                        //hypDDViews.NavigateUrl = ds.Tables[0].Rows[0]["DDName"].ToString();
                        //by vaseem on 26-12-2013
                        //string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[0]["DDName"].ToString();
			string myDocURL=ds.Tables[0].Rows[0]["DDName"].ToString();

                       
                        if (myDocURL != "")
                        {

                            hypDDViews.NavigateUrl = myDocURL;

                        }
                        else
                        {
                            hypDDViews.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                        }

                    }
                    else
                    {
                        tr_DDScan.Visible = false;
                    }
                  

                }
                else
                {
                    lblApp.Text = "";
                    lblSample.Text = "";
                    lblGross.Text = "";
                    lblService.Text = "";
                    lblNetAmount.Text = "";
                    lblDDNo.Text = "";
                    lblIssueDate.Text = "";
                    lblBank.Text = "";
                    lblBranch.Text = "";
                }
                if (ds.Tables[1].Rows.Count > 1)
                {
                    GV_Payment.DataSource = ds.Tables[1];
                    GV_Payment.DataBind();
                    tr_DDN.Visible = false;
                    tr_IB.Visible = false;
                }
                else
                {
                    GV_Payment.Visible = false;
                    tr_IB.Visible = true;
                    tr_DDN.Visible = true;
                }
            }
            else
            {
                lblApp.Text = "";
                lblSample.Text = "";
                lblGross.Text = "";
                lblService.Text = "";
                lblNetAmount.Text = "";
                lblDDNo.Text = "";
                lblIssueDate.Text = "";
                lblBank.Text = "";
                lblBranch.Text = "";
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

    /// <summary>
    /// Purpose                     : Event Used to approv the payment.
    /// WCF function used           : Function ApprovedDraftPayment used to update the AO status for aproval.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    protected void BtnApprove_Click(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        ER.Visible = false;
        lbl_ER.Text = "";
        SC_DIV.Visible = false;
        lbl_Success.Text = "";
        string StatusApp = "";
        try
        {
            client.Open();
            StatusApp = client.ApprovedDraftPayment(lblApp.Text.ToString(), Session["AOID"].ToString(), lblDDNo.Text.ToString(), txtRemark.Text.ToString());
            client.Close();

            if (StatusApp == "1")
            {
                SC_DIV.Visible = true;
                lbl_Success.Text = "Payment Approved Successfully!!!";




                string MailMsg;
                string MobileMsg = "PAYMENT FOR NOC APPLICATION NUMBER " + Session["ConsignmentID"].ToString() + " HAS BEEN IN APPROVED FOR MORE DETAILS PLEASE LOGIN ON FICS.";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                MailMsg = MailMsg + "</table>";


                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=ics.WCCB.gov.in>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                MailMsg = MailMsg + "</font>";

                string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);

                BtnApprove.Enabled = false;
                Btn_Clairify.Enabled = false;
                BtnReject.Enabled = false;
                BtnCancel.Text = "Go Back";
            }
            else
            {
                ER.Visible = true;
                lbl_ER.Text = "Error Occurred : Payment Approval NOT Saved Correctly!!!";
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
        }

    }
    /// <summary>
    /// Purpose                     : Event Used to Clairify the payment.
    /// WCF function used           : Function ClarifyDraftPayment used to update the AO status for Clairify.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    protected void Btn_Clairify_Click(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        ER.Visible = false;
        lbl_ER.Text = "";
        SC_DIV.Visible = false;
        lbl_Success.Text = "";
        try
        {
            client.Open();
            StatusClair = int.Parse(client.ClarifyDraftPayment(lblApp.Text.ToString(), Session["AOID"].ToString(), lblDDNo.Text.ToString(), txtRemark.Text.ToString()));
            client.Close();

            if (StatusClair == 1)
            {
                SC_DIV.Visible = true;
                lbl_Success.Text = "Payment Approval Request Sent For Clarification !!!";
                //BindUserDetailsForMailMsg("Your NOC Application for payment approval request is not processed and sent back for clarification.");
                BtnApprove.Enabled = false;
                Btn_Clairify.Enabled = false;
                BtnReject.Enabled = false;
                BtnCancel.Text = "Go Back";
            }
            else
            {
                ER.Visible = true;
                lbl_ER.Text = "Error Occurred : Payment Approval NOT Sent For Clarification!!!";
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
        }
    }

    /// <summary>
    /// Purpose                     : Event Used to Reject the payment.
    /// WCF function used           : Function RejectDraftPayment used to update the AO status for Reject.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>
    protected void BtnReject_Click(object sender, EventArgs e)
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        ER.Visible = false;
        lbl_ER.Text = "";
        SC_DIV.Visible = false;
        lbl_Success.Text = "";
        try
        {
            client.Open();
            StatusRej = int.Parse(client.RejectDraftPayment(lblApp.Text.ToString(), Session["AOID"].ToString(), lblDDNo.Text.ToString(), txtRemark.Text.ToString()));
            client.Close();

            if (StatusRej == 1)
            {
                SC_DIV.Visible = true;
                lbl_Success.Text = "Payment Approval Request Rejected !!!";

                BtnApprove.Enabled = false;
                Btn_Clairify.Enabled = false;
                BtnReject.Enabled = false;
                BtnCancel.Text = "Go Back";

                string MailMsg;
                string MobileMsg = "PAYMENT FOR NOC APPLICATION NUMBER " + Session["ConsignmentID"].ToString() + " HAS BEEN IN REJECTED FOR MORE DETAILS PLEASE LOGIN ON FICS.";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                MailMsg = MailMsg + "</table>";

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                MailMsg = MailMsg + "</font>";

                string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);

            }
            else
            {
                ER.Visible = true;
                lbl_ER.Text = "Error Occurred : Payment Rejection NOT Saved Correctly!!!";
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
        }


    }
    protected void BtnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("ListofDraftPayment.aspx");
    }


    string BindUserDetailsForMailMsg(string Msg, string MobileMsg)
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by Bhanu on OCT 2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();
        string Rtn = "";

        try
        {
            client.Open();
            DSUserDetails = client.BindUserDetailsForMailMsg(Session["ConsignmentID"].ToString());
            client.Close();
            string MailSubject = "NOC Application - WCCB Import Clearance System";
            int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
            int k = mail.SendSMS(DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), MobileMsg);

            if (j == 1 && k == 1)
            {
                Rtn = "Mail and Msg sent successfully.";
            }

            if (j == 1 && k == 0)
            {
                Rtn = "Msg not sent and Mail sent successfully.";
            }

            if (j == 0 && k == 1)
            {
                Rtn = "Mail not sent and Msg sent successfully.";
            }

            if (j == 0 && k == 0)
            {
                Rtn = "Mail and Msg are not sent.";
            }
            return Rtn;

        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY WCCB SUPPORT TEAM ABOUT THIS ERROR";
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return Rtn;

        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            DSUserDetails.Dispose();
            DSUserDetails = null;

        }
    }


    protected void GV_Payment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HyperLink hypDDView = (HyperLink)e.Row.FindControl("hypDDView");
            if (hypDDView.NavigateUrl == "")
            {
                //hypDDView.Visible = false;
                hypDDView.Text = "Not Available";
                
            }
        }
    }
}
