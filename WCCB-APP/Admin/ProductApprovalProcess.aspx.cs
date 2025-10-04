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
using System.Text.RegularExpressions;
using System.IO;
using System.Collections.Generic;
using System.Text;
using FSSAI_ImportLogin;
using AdminReport;

public partial class Admin_ProductApprovalProcess : System.Web.UI.Page
{
    string UpdatedBy = "";
    int Flag;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {

            GetData();
        }
    }
    void GetData()
    {
        AdminReportClient client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        string Doc1, Doc2, Doc3, Doc4, Doc5;
        try
        {
            client.Open();
            ds = client.GetProductdetailsForApprval(Session["SrNo"].ToString(), Session["HSCode"].ToString());
            client.Close();

            lblHSCode.Text = ds.Tables[0].Rows[0]["HS"].ToString();
            lbldesc.Text = ds.Tables[0].Rows[0]["PRD"].ToString();
            lblRequestedBy.Text = ds.Tables[0].Rows[0]["AppliedBy"].ToString();
            lblRequestedDate.Text = ds.Tables[0].Rows[0]["AppliedDT"].ToString();
            lblEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            lblMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();

            lbllndlineNo.Text = ds.Tables[0].Rows[0]["Landline"].ToString();
            lblRmrks.Text = ds.Tables[0].Rows[0]["Rmks"].ToString();

            Doc1 = ds.Tables[0].Rows[0]["Doc1"].ToString();
            Doc2 = ds.Tables[0].Rows[0]["Doc2"].ToString();
            Doc3 = ds.Tables[0].Rows[0]["Doc3"].ToString();
            Doc4 = ds.Tables[0].Rows[0]["Doc4"].ToString();
            Doc5 = ds.Tables[0].Rows[0]["Doc5"].ToString();
            hdnRequester.Value = ds.Tables[0].Rows[0]["AppliedByID"].ToString();
            if (Doc1 != "")
            {
                hylnkDoc1.Visible = true;
                hylnkDoc1.NavigateUrl = "../writereaddata/AppDocs/" + Doc1;
            }
            if (Doc2 != "")
            {
                hylnkDoc2.Visible = true;
                hylnkDoc2.NavigateUrl = "../writereaddata/AppDocs/" + Doc2;
            }
            if (Doc3 != "")
            {
                hylnkDoc3.Visible = true;
                hylnkDoc3.NavigateUrl = "../writereaddata/AppDocs/" + Doc3;
            }
            if (Doc4 != "")
            {
                hylnkDoc4.Visible = true;
                hylnkDoc4.NavigateUrl = "../writereaddata/AppDocs/" + Doc4;
            }
            if (Doc5 != "")
            {
                hylnkDoc5.Visible = true;
                hylnkDoc5.NavigateUrl = "../writereaddata/AppDocs/" + Doc5;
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

    protected void btnAprov_Click(object sender, System.EventArgs e)
    {
        try
        {

            UpdatedBy = Session["USERID"].ToString();

            //ApproveProduct(lblHSCode.Text, lbldesc.Text, lblRmrks.Text, hdnRequester.Value.ToString(), Session["SrNo"].ToString(), UpdatedBy);
            ApproveProduct(lblHSCode.Text, lbldesc.Text, txtRemark.Text.Replace("'", ""), hdnRequester.Value.ToString(), Session["SrNo"].ToString(), UpdatedBy);
            Flag = 1;
            //Mail();
            //Response.Redirect("../Fssai_Admin/MessageAdm.aspx?param=1");
        }
        catch (Exception)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : Product NOT inserted, Please try again later.')", true);
        }
    }
    protected void btnRejeted_Click(object sender, System.EventArgs e)
    {
        try
        {
            UpdatedBy = Session["USERID"].ToString();
            RejectProduct(Session["SrNo"].ToString(), txtRemark.Text.Replace("'", ""), UpdatedBy);
            Flag = 2;
            //Mail();
            //Response.Redirect("../Fssai_Admin/MessageAdm.aspx?param=2");
        }
        catch (Exception)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : Product NOT inserted, Please try again later.')", true);

        }
    }
    protected void btnCancel_Click(object sender, System.EventArgs e)
    {
        Response.Redirect("../Admin/NewProductApprovalList.aspx", false);
    }

    void ApproveProduct(string HScode, string Descr, string Remarks, string ReqBy, string srno, string UpdatedBy)
    {
        AdminReportClient client = new AdminReportClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            string Insert = client.InsertProduct(HScode, Descr, Remarks, ReqBy, srno, UpdatedBy);
            client.Close();

            TB_Msg.Visible = true;
            ER_DIV.Visible = false;
            SC_DIV.Visible = true;

            lbl_Success.Text = "Product HSCode " + HScode + " Approved Successfully.";
            btnAprov.Enabled = false;
            btnRejeted.Enabled = false;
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
    void RejectProduct(string srno, string Remarks, string UpdatedBy)
    {
        AdminReportClient client = new AdminReportClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            string Insert = client.RejectProduct(srno, Remarks, UpdatedBy);
            client.Close();

            TB_Msg.Visible = true;
            ER_DIV.Visible = false;
            SC_DIV.Visible = true;

            lbl_Success.Text = "Product Rejected Successfully.";
            btnAprov.Enabled = false;
            btnRejeted.Enabled = false;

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

    //void Mail()
    //{
    //    string Subject = "Product Approval Request Processed - FSSAI Food Import Clearance System";
    //    StringBuilder str = new StringBuilder();
    //    StringBuilder MailMsg = new StringBuilder();
    //    string result = string.Empty;
    //    MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
    //    MailMsg.AppendFormat("Dear " + lbl_RequestedBy.Text);
    //    MailMsg.AppendFormat("<br/>Your request for the approval of product with HS code " + lbl_HS.Text + " and description " + lbl_Description.Text + ".");
    //    if (Flag == 1)
    //    {
    //        result = "APPROVED.";
    //    }
    //    else if (Flag == 2)
    //    {
    //        result = "REJECTED.";
    //    }
    //    MailMsg.AppendFormat("<br/>Has been " + result);
    //    MailMsg.AppendFormat("Approval committee remarks are : " + txt_Remarks.Text);
    //    MailMsg.AppendFormat("<br/> <br/> Thanks & Regards <br/> Food Import Clearance System ");
    //    MailMsg.AppendFormat("<br/>-----------------------");
    //    MailMsg.AppendFormat("<br/><br/><br/>Disclaimer");
    //    MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
    //    MailMsg.AppendFormat("</font>");
    //    SendMail objMail = new SendMail();
    //    try
    //    {
    //        string email = lbl_EmailAdd.Text;
    //        string mobile = lbl_Mobile.Text;
    //        string msg = "Dear Concern, Your product approval request for HS code " + lbl_HS.Text + " has been processed,an email has been sent to you regarding this on email id" + lbl_EmailAdd.Text;
    //        objMail.Mail(email, Subject, MailMsg.ToString());
    //        objMail.SendSMS(mobile, msg);
    //    }
    //    catch (Exception)
    //    {


    //    }
    //}
}
