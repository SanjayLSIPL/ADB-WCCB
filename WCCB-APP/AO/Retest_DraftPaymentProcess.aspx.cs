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
using ReTest;
using FSSAI_Officer;
using FSSAI_ImportLogin;

public partial class AO_Retest_DraftPaymentProcess : System.Web.UI.Page
{
    DataSet ds;
    string AppID = "";
    string ErrMsg = "";
    int StatusApp = 0, StatusRej = 0, StatusClair = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindAppForApprovalofDraftPayment();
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
    private void BindAppForApprovalofDraftPayment()
    {
        /// <summary>
        /// Purpose : Functions TO FETCH THE LIST OF PAYMENTS AGAINST RETEST APPLICATIONS. 
        /// Created by : FICS Development Team
        /// Created on : July, 2011
        /// Modification History : Comments Added By Mukesh on Oct 2012.
        /// </summary>
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            AppID = Session["CID_A"].ToString();
            Session["ItemCode_R"].ToString();
            client.Open();
            ds = client.BindApplicationForDraftPaymentDetails(AppID.ToString(), Session["ItemCode_R"].ToString());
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

                    hylDDScanCopy.NavigateUrl = ds.Tables[0].Rows[0]["DDName"].ToString();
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
        }



    }
    protected void BtnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ReTest_ApprovePayment.aspx");
    }

    protected void BtnReject_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose : PROCESS TO REJECT THE DD PAYMENT REQUEST. 
        /// Created by : FICS Development Team
        /// Created on : Oct, 2012
        /// Modification History : Comments Added By Mukesh on Oct 2012.
        /// </summary>
        ER.Visible = false;
        lbl_ER.Text = "";
        SC_DIV.Visible = false;
        lbl_Success.Text = "";
        if (txtRemark.Text.Length <= 0)
        {
            ER.Visible = true;
            lbl_ER.Text = "Please enter Reasons/Remarks For Rejection!!!";
        }
        else
        {
            ReTestClient client = new ReTestClient();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            CommonFunctions CF = new CommonFunctions();


            try
            {
                client.Open();
                StatusRej = int.Parse(client.RejectDraftPayment(lblApp.Text.ToString(), Session["AOID"].ToString(), lblDDNo.Text.ToString(), txtRemark.Text.ToString(), Session["ItemCode_R"].ToString() ));
                client.Close();

                if (StatusRej == 1)
                {
                    SC_DIV.Visible = true;
                    lbl_Success.Text = "Payment Approval Request Rejected !!!";
                    BindUserDetailsForMailMsg("Your NOC Application for payment approval request has been Rejected.");
                    BtnApprove.Enabled = false;
                    Btn_Clairify.Enabled = false;
                    BtnReject.Enabled = false;
                    BtnCancel.Text = "Go Back";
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
    }

    protected void BtnApprove_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose : PROCESS TO APPROVE THE DD PAYMENT REQUEST. 
        /// Created by : FICS Development Team
        /// Created on : Oct, 2012
        /// Modification History : Comments Added By Mukesh on Oct 2012.
        /// </summary>
        ER.Visible = false;
        lbl_ER.Text = "";
        SC_DIV.Visible = false;
        lbl_Success.Text = "";
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            StatusApp = int.Parse(client.ApprovedDraftPayment(lblApp.Text.ToString(), Session["AOID"].ToString(), lblDDNo.Text.ToString(), txtRemark.Text.ToString(), Session["ItemCode_R"].ToString()));
            client.Close();

            if (StatusApp == 1)
            {
                SC_DIV.Visible = true;
                lbl_Success.Text = "Payment Approved Successfully!!!";
                BindUserDetailsForMailMsg("Your NOC Application for payment approval request has been approved.");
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


    protected void Btn_Clairify_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose : PROCESS TO SEND THE DD PAYMENT REQUEST FOR CLARIFICATION. 
        /// Created by : FICS Development Team
        /// Created on : Oct, 2012
        /// Modification History : Comments Added By Mukesh on Oct 2012.
        /// </summary>
        ER.Visible = false;
        lbl_ER.Text = "";
        SC_DIV.Visible = false;
        lbl_Success.Text = "";
        ReTestClient client = new ReTestClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            StatusClair = int.Parse(client.ClarifyDraftPayment(lblApp.Text.ToString(), Session["AOID"].ToString(), lblDDNo.Text.ToString(), txtRemark.Text.ToString(), Session["ItemCode_R"].ToString()));
            client.Close();

            if (StatusClair == 1)
            {
                SC_DIV.Visible = true;
                lbl_Success.Text = "Payment Approval Request Sent For Clarification !!!";
                BindUserDetailsForMailMsg("Your NOC Application for payment approval request is not processed and sent back for clarification.");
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

    void BindUserDetailsForMailMsg(string Msg)
    {
        /// <summary>
        /// Purpose                     : TO SENT MAIL AND MESSAGE TO THE USER.
        /// Created by                  : BHANU PRATAP
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By BHANU on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();

        try
        {
            client.Open();
            DSUserDetails = client.BindUserDetailsForMailMsg(Session["CID_A"].ToString());
            client.Close();
            string aa = mail.SendMailMsgForApplicationScrutiny(DSUserDetails.Tables[0].Rows[0]["CNAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["APPID"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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
}
