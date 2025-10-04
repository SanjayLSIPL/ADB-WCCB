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
using System.Globalization;
using CHA;
using FSSAI_ImportLogin;
using IMPORTER;
using FSSAI_Officer;
using FSSAI_Support;
using System.Web.Services;//Added by jitendra as on 22-Feb-2014

public partial class AO_Module_Clarification : System.Web.UI.Page
{
    string CID;
    string App_ID;
    string AOID;
    string AppType;
    string trnstCntry = "";
    string commonDocId = null;
    string IMP_email = "";//*************Added by jitendra as on 01.02.2016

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
        //Session["LicenseNo"] = "0508007585";
       
        //Session["CID_A"] = "ICA20151000041113";
        CID = Session["CID_A"].ToString();
        //hdnCID.Value = Session["CID_A"].ToString();
        AOID = Session["AOID"].ToString();
        Page.MaintainScrollPositionOnPostBack = true;
       
        trAppApproved.Visible = false;
        trHistory.Visible = false;
        if (!Page.IsPostBack)
        {
            tblMain.Visible = true;
            bindApplication();
            ConsignmentDocs();
           if (!string.IsNullOrEmpty(Convert.ToString(Request["Flag"])))
            {
                lbl_Success.Text = "Application Scrutinized successfully";
                SC_DIV.Visible = true;
                Btn_GoBack.Visible = true;
                btnSubmitApplication.Visible = false;
                txtRemark.Enabled = false;
                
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
    
    

    void bindApplication()
    {
        /// <summary>
        /// Purpose                     :This function is used for Bind PADS application for Clarifation.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2016
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Jitendra on 15-01-2016.
        /// Modification History        : Comments Added by Jitendra on 15-01-2016
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.Bind_PADRBOE_Details(CID);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbl_ConID.Text = ds.Tables[0].Rows[0]["CID"].ToString();
                lblIGM_NO.Text = ds.Tables[0].Rows[0]["IGM"].ToString();
                lblPreSamplindDate.Text = ds.Tables[0].Rows[0]["PreffSampDate"].ToString();
                lblSamDateTime.Text = ds.Tables[0].Rows[0]["PreffSampTime"].ToString();
                lblAWB.Text = ds.Tables[0].Rows[0]["AWB_NO"].ToString();
                lblBOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
                lblBOEDt.Text= ds.Tables[0].Rows[0]["BOE_DT"].ToString();
                lblIGMDt.Text = ds.Tables[0].Rows[0]["IGM_DT"].ToString();
                hdnKachaBoE.Value = ds.Tables[0].Rows[0]["IsKachaBOE"].ToString();
                if (ds.Tables[1].Rows.Count > 0)
                {
                    gvNotings.DataSource = ds.Tables[1];
                    gvNotings.DataBind();
                    trHistory.Visible = true;
                }
               
            }

            //BindDetails(ds.Tables[1]);
            ////BindDocumnets(ds.Tables[2]);
            //BindProductForSampleUpdate(ds.Tables[3]);
            //BindClarification(ds.Tables[4]);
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

    
  
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListClarified_PADR.aspx");
    }
    protected void Btn_GoBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListClarified_PADR.aspx");
    }
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
       

    }
   
   protected void BtnGo_Click(object sender, EventArgs e)
    {
        Response.Redirect("HSCode_Approval.aspx");
    }


   protected void btnSubmitApplication_Click(object sender, EventArgs e)
   {
       /// <summary>
       /// Purpose                     : FINAL SUBMISSION OF DATA AFTER VALIDATIONS
       /// Created by                  : JITENDRA KUMAR
       /// Created on                  : JAN 2016
       /// Modification History        : DISPOSAL OF CLIENTS. TRY CATCH ADDED ETC
       /// Modification History        : Comments Added by jitendra on Jan 2016
       /// </summary>
       FSSAI_OfficerClient client = new FSSAI_OfficerClient();
       FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       CommonFunctions CF = new CommonFunctions();

       try
       {
           if (validateControl() == true)
           {
               updateApplication();
           }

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
   protected void updateApplication()
   {
       /// <summary>
       /// Purpose                     : FINAL SUBMISSION OF DATA AFTER VALIDATIONS
       /// Created by                  : JITENDRA KUMAR
       /// Created on                  : JAN 2016
       /// Modification History        : DISPOSAL OF CLIENTS. TRY CATCH ADDED ETC
       /// Modification History        : Comments Added by jitendra on Jan 2016
       /// </summary>
       FSSAI_OfficerClient client = new FSSAI_OfficerClient();
       FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       CommonFunctions CF = new CommonFunctions();
       DataSet DSUserDetails = new DataSet();
       SendMail mail = new SendMail();
       string MailMsg;
       MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
       try
       {
           string Status = ""; string ClrRequired = "";
           if (drp_ScrStatus.SelectedValue == "1")
           {
               Status = "Accept";
               ClrRequired = "N";
           }
           if (drp_ScrStatus.SelectedValue == "2")
           {
               Status = "Reject";
               ClrRequired = "N";
           }
           if (drp_ScrStatus.SelectedValue == "3")
           {
               Status = "ReSubmit";
               ClrRequired = "Y";
           }
           FSSAIProperty objProp = new FSSAIProperty();
           objProp.UserID = Session["AOID"].ToString();
           objProp.ApplicationID = Session["CID_A"].ToString();
           objProp.ScrutinyStatus = Status;
           objProp.Remark = txtRemark.Text.Trim();
           objProp.PADR_ClrRequired = ClrRequired;
           client.Open();
           int a = client.PADR_ForwardAmendedApplication(objProp);
         
           if (a == 1)
           {
               //**************Added By Jitendra as on 01.02.2016************************************//
              
               DSUserDetails = client.BindUserDetailsForMailMsg(Session["CID_A"].ToString());
               

               string MobileMsg = "BoE Detail(s) For NOC Application No. <b>" + Session["CID_A"].ToString() + " </b> has been scrutinized successfully. For more details please login on FICS.";
               string MobileMsg1 = "Dear " + DSUserDetails.Tables[0].Rows[0]["CNAME"].ToString() + "<br/> <br/>BoE Detail(s) For NOC Application No. <b>" + Session["CID_A"].ToString() + " </b> has been scrutinized successfully. Following is the scrutiny status. <br/>";
               MailMsg = MailMsg + "<tr><td colspan =\"3\">" + MobileMsg1 + "</td></tr>";
    
                   string Sts;
                   if (drp_ScrStatus.SelectedItem.Text.Trim() == "Accept")
                   {
                       Sts = "Accepted";
                       MailMsg = MailMsg + "<tr> <td style=\"border-width: 1px; border-color: #000000\"><b> Status :</b> " + Sts + " </td> </tr>";
                   }
                   else if (drp_ScrStatus.SelectedValue == "3")
                   {

                          Sts = "Sent for clarification";
                        MailMsg = MailMsg + "<tr> <td style=\"border-width: 1px; border-color: #000000\"><b> Status : </b>" + Sts + " </td> </tr>";

                   }
                   else
                   {
                       Sts = "Rejected";
                       MailMsg = MailMsg + "<tr> <td style=\"border-width: 1px; border-color: #000000\"><b> Status : </b>" + Sts + " </td> </tr>";

                   }
               

               MailMsg = MailMsg + "</table>";
               MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
               MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
               MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
               MailMsg = MailMsg + "<br/>-----------------------";
               MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
               MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
               MailMsg = MailMsg + "</font>";


               string snt = "";
               snt = BindUserDetailsForMailMsg(MailMsg, MobileMsg);
              //***********************************************************************************//
               ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Application Scrutinized successfully !!');window.location ='ListClarified_PADR.aspx';", true);
           }
           client.Close();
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
   void ConsignmentDocs()
   {

       FSSAI_OfficerClient client = new FSSAI_OfficerClient();
       FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       CommonFunctions CF = new CommonFunctions();
       try
       {
           string CID = Session["CID_A"].ToString();
           client.Open();
           DataSet ds = client.GetConsignmentDocs(CID);
           client.Close();
           grd_Docs.DataSource = ds.Tables[1];
           grd_Docs.DataBind();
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
   protected void grd_Docs_RowDataBound(object sender, GridViewRowEventArgs e)
   {
       if (e.Row.RowType == DataControlRowType.DataRow)
       {
           Label lbl_URL = (Label)e.Row.FindControl("lbl_URL");
           if (lbl_URL.Text == "Y")
           {
               lbl_URL.Text = "Common Document";
           }
           else if (lbl_URL.Text == "")
           {
               lbl_URL.Text = "Mandatory Document";
           }
           else
           {
               lbl_URL.Text = "Consignment Specific Document";
           }

           HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdn_DocName");
           HyperLink hypDoc = (HyperLink)e.Row.FindControl("lnk_DOCURL");



           if (hdnDocFile.Value != "")
           {

               //by vaseem on 23-12-2013
               string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
               //string myDocURL = "../writereaddata/" +  hdnDocFile.Value;
               //End

               if (myDocURL != "")
               {

                   hypDoc.NavigateUrl = myDocURL;
               }
               else
               {
                   hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

               }
               //hypDoc.NavigateUrl = myDocURL;

           }
           e.Row.Cells[1].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
       }
   }

   string BindUserDetailsForMailMsg(string Msg, string MobileMsg)
   {
       /// <summary>
       /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
       /// Created by                  : jitendra  KUMAR
       /// Created on                  : feb 2016
       /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By jitendra on 02-01-2016.
       /// Modification History        : Comments Added by jitendra on feb 2016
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
           DSUserDetails = client.BindUserDetailsForMailMsg(Session["CID_A"].ToString());
           client.Close();
           string MailSubject = "NOC Application - FSSAI Food Import Clearance System";
           
           IMP_email = bind_IMPEmailID(Session["CID_A"].ToString());
           IMP_email = DSUserDetails.Tables[0].Rows[0]["Email"].ToString() + "," + IMP_email;
           int j = mail.Mail(IMP_email, MailSubject, Msg);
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
           //string aa = mail.SendMailMsgForApplicationScrutiny(DSUserDetails.Tables[0].Rows[0]["CNAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["APPID"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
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

           return Rtn = "Exception";

       }
       finally
       {
           CF.WCFProxyHandlingContracts(ref client);
           CF.WCFProxyHandlingContracts(ref LGN);
           DSUserDetails.Dispose();
           DSUserDetails = null;

       }
       return Rtn;
   }
   //******************Added by jitendra as on 01.02.2016******************************//
   string bind_IMPEmailID(string consignID)
   {
       CHAClient client = new CHAClient();
       CommonFunctions CF = new CommonFunctions();
       FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       DataSet ds = new DataSet();
       string Emails = "";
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
   //******************Added by jitendra as on 03.03.2016******************************//
   bool validateControl()
   {
       bool flag = false;
       if (drp_ScrStatus.SelectedValue == "0")
       {
           Div1.Visible = true;
           Div_remark.Visible = false;
       }
       else if (txtRemark.Text == "" && drp_ScrStatus.SelectedValue != "1")
       {
           Div_remark.Visible = true;
           Div1.Visible = false;
       }
    
       else
       {
           Div_remark.Visible = false;
           Div1.Visible = false;
           flag=true;
       }
       return flag;
   }
    //******************End******************************//
}
