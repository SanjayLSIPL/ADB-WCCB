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
using FSSAI_Officer;
using System.Text;
using FSSAI_ImportLogin;
using System.IO;
using CHA;

public partial class AO_Process_RejRecommAfterScr : System.Web.UI.Page
{
    string App_ID, HSCode, BOE, Item;
    string IMP_email = "";
    int a;
    string Msg;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
       

        if (Session["App_ID"] == null || Session["HS"] == null || Session["BOE"] == null || Session["Item"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            if (!IsPostBack)
            {
                hdnAppID.Value = Session["App_ID"].ToString();
                hdnHSCODE.Value = Session["HS"].ToString();
                hdnBOE.Value = Session["BOE"].ToString();
                hdnItem.Value = Session["Item"].ToString();
                hdnItemSrNo.Value = Session["hdnSr_Num"].ToString();
                hdnStatus.Value= Session["Status"].ToString(); //Added by mansi on 20.07.2018
                BindNOCForm();
                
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
            if (!string.IsNullOrEmpty(Convert.ToString(Session["CreatedBy"])))
                btnAccept.Visible = false;
            else
                btnAccept.Visible = false;
        }

    }
    /// <summary>
    /// Purpose                     : Function to bind the NOC details.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>
    void BindNOCForm()
    {
        Session.Remove("ImpEmail");
        Session.Remove("ImpMobile");
        Session.Remove("CHAEmail");
        Session.Remove("CHAMobile");
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindNOCForm(hdnAppID.Value, hdnHSCODE.Value, hdnBOE.Value, hdnItem.Value, hdnItemSrNo.Value);
            client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lbl_AppDT.Text = ds.Tables[0].Rows[0]["AppDt"].ToString();
                lbl_AppNo.Text = ds.Tables[0].Rows[0]["AppID"].ToString();
                lbl_BOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
                lbl_BOEDate.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
                lbl_ChaName.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
                lbl_IECode.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
                ViewState["ItemDesc"] = ds.Tables[0].Rows[0]["ItemDesc"].ToString();

                // ViewState["IECode"] added by vishwa in case of Bulk Import without BOE

                ViewState["IECode"] = ds.Tables[0].Rows[0]["IEC"].ToString();
                lbl_ImporterName.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();
                Session["ImpEmail"] = ds.Tables[0].Rows[0]["Email"].ToString();
                Session["ImpMobile"] = ds.Tables[0].Rows[0]["ImpMob"].ToString();
                Session["CHAEmail"] = ds.Tables[0].Rows[0]["CHAEmail"].ToString();
                Session["CHAMobile"] = ds.Tables[0].Rows[0]["CHAMob"].ToString();
                lbl_VesselName.Text = ds.Tables[0].Rows[0]["ContNo"].ToString();
                lblImpType.Text = ds.Tables[0].Rows[0]["ImpType"].ToString();
                hdnCustom.Value = ds.Tables[0].Rows[0]["CustomFlag"].ToString();//Added by Asad for BE from Custom (AO_PROC_24 2)
                //*************Added by jitendra as on 06.08.2015***************//
                lblHSCode.Text = hdnHSCODE.Value;
                lblDesc.Text = ds.Tables[0].Rows[0]["PRD"].ToString();
                //***********************end*************************************//
                if (Convert.ToString(ds.Tables[0].Rows[0]["IsKachaBOE"]) == "Y")
                {
                    lblIsKacha.Text = "Kacha Bill Of Entry";
              
                }

                if (Convert.ToString(ds.Tables[0].Rows[0]["IsWithoutBOE"]) == "Y")
                {
                    ViewState["IsWithoutBOE"] = "Y";
                    lblIsKacha.Text = "Without Bill Of Entry";
                }
                if (ds.Tables[16].Rows.Count > 0)
                {
                    grd_Clarification.DataSource = ds.Tables[16];
                    grd_Clarification.DataBind();
                }
                else
                {
                    grd_Clarification.DataBind();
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }
   protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("RejRecommAfterScr.aspx");
    }
    /// <summary>
    /// Purpose                     : Approve button click event to Reject the NOC
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2015
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by jitendra on 26-05-2015
    /// </summary>
    protected void btn_Reject_Click(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        try
        {
           
            client.Open();
            client.InsertNOCLOG(Context.Request.ServerVariables["REMOTE_ADDR"].ToString(), Session["AOID"].ToString(), "Reject", lbl_AppNo.Text, hdnBOE.Value, hdnItem.Value, "REJ", txt_Remarks.Text);
            client.Close();
            if (txt_Remarks.Text != "")
            {
                GetListOfProductsForScrutiny();
                //if (string.IsNullOrEmpty(Convert.ToString(Session["CreatedBy"])))
                //{
                //    SendScrMsg();
                //}
                ProcessNOC("REJ");

                Session.Remove("ImpEmail");
                Session.Remove("ImpMobile");
                Session.Remove("CHAEmail");
                Session.Remove("CHAMobile");
                Session["RejRecooSrc"] = "Y";
                //Response.Redirect("NotInScope_NCC_Certificate.aspx");
                this.Context.Items["App_ID"] = hdnAppID.Value;
                this.Context.Items["HS"] = hdnHSCODE.Value;
                this.Context.Items["BOE"] = hdnBOE.Value;
                this.Context.Items["Item"] = hdnItem.Value;
                this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;

                // Added by mansi on 20.07.2018
                if (hdnStatus.Value == "Reject")
                {
                    Server.Transfer("NCC_Certificate.aspx", true);
                }
                else
                Server.Transfer("NotInScope_NCC_Certificate.aspx", true);
                // Ended by mansi  on 20.07.2018
            }
            else
            {
                lblErrlblMessage.Visible = true;
                lblErrlblMessage.Text = "Remarks is mandatory for Non Confirmance Certificate.";
            }
        }
        catch (Exception)
        {

        }
    }

   protected void imgBtnClose_Click(object sender, EventArgs e)
    {
       
        Response.Redirect("NOC.aspx");

    }

    /// <summary>
    /// Purpose                     : Function to used to issue noc.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    void ProcessNOC(string Status)
    {
        int returnValue = 0;

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            string sts;
            if (Status == "APP")
            {
                sts = "APPROVED";
            }
            else
            {
                sts = "REJECTED";
            }

            client.Open();
                 returnValue = client.IssueNOC(lbl_AppNo.Text, hdnHSCODE.Value, hdnBOE.Value, null, Status, txt_Remarks.Text, Session["AOID"].ToString(), hdnItem.Value);
              client.Close();

            if (returnValue == 1)
            {
                //For SW RLO Message
                if (hdnCustom.Value == "Y")
                {
                    GetDetails();
                }
                string MailMsg;
                string MobileMsg = "NOC FOR CONSIGNMENT ID <b>" + lbl_AppNo.Text + "</b> FOR PRODUCT <b>" + Session["HS"].ToString() + " " + "[" + ViewState["ItemDesc"].ToString() + "]" + "</b> WITH BILL OF ENTRY ID <b>" + Session["BOE"].ToString() + " HAS BEEN " + sts + " . FOR MORE DETAILS PLEASE LOGIN ON FICS.";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";

                MailMsg = MailMsg + "<tr><td colspan=\"2\" align =\"center\" style=\"border-style: solid; font-weight: bold; border-width: 1px; border-color: #000000\"> NOC STATUS " + sts + " FOR FOLLOWING DETAILS. </td></tr>";

                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CONSIGNMENT ID </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + lbl_AppNo.Text + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> PRODUCT </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["HS"].ToString() + " " + "[" + ViewState["ItemDesc"].ToString() + "]" + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> BILL OF ENTRY </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["BOE"].ToString() + " </td></tr>";


                MailMsg = MailMsg + "</table>";

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                MailMsg = MailMsg + "</font>";


                //string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);
                //**************Added by jitendra as on 18.08.2014*******************//
                System.Threading.Thread t = new System.Threading.Thread(delegate()
               {
                   string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);
               });
                t.IsBackground = true;
                t.Start();
                //*************END********************//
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



    

    protected void GV_Result_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("lnk_Report");

            //Added by vishwa to invisible approve button

            Label lblLabResult = (Label)e.Row.FindControl("lblTestResult");
            ViewState["LabResult"] = lblLabResult.Text;

            if (hdnDocFile.Value != "")
            {
                //by vaseem on 24-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hdnDocFile.Value;
                string myDocURLview = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
                //End

                if (File.Exists(myDocURL))
                {

                    hypDoc.NavigateUrl = myDocURLview;
                }
                else
                {
                    hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }

        }
    }

    protected void gridlabClarify_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            // HiddenField hdnDocFileClar = (HiddenField)e.Row.FindControl("hdnDocFileClar");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("hypViewRpt");

            if (hypDoc.NavigateUrl != "")
            {
                //by vaseem on 24-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hypDoc.NavigateUrl;
                string myDocURLview = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hypDoc.NavigateUrl;
                //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
                //End

                if (File.Exists(myDocURL))
                {

                    hypDoc.NavigateUrl = myDocURLview;
                }
                else
                {
                    hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }

        }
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
            DSUserDetails = client.BindUserDetailsForMailMsg(Session["App_ID"].ToString());
            client.Close();
            string MailSubject = "NOC Application - WCCB Import Clearance System";
            //********************Added By Jitendra as on 13.04.2015**************************//
            IMP_email = bind_IMPEmailID(Session["App_ID"].ToString());
            IMP_email = DSUserDetails.Tables[0].Rows[0]["Email"].ToString() + "," + IMP_email;
            int j = mail.Mail(IMP_email, MailSubject, Msg);
            //int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
            //**********************************End********************************************//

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

    protected void LinkViewParam_Click(object sender, EventArgs e)
    {
        LinkButton lnkViewParam = (LinkButton)sender;
        Label SampId = (Label)lnkViewParam.FindControl("lblSampId");
        LinkButton linkParam = (LinkButton)lnkViewParam.FindControl("LinkViewParam");
        Session["SampIDforViewParam"] = SampId.Text;
        Response.Redirect("ParameterList.aspx", false);
        //string strJavascript = "<script type='text/javascript'>window.open('ParameterList.aspx','_blank');</script>";
        //Response.Write(strJavascript);        
        //ScriptManager.RegisterStartupScript(linkParam, typeof(LinkButton), "viewparam", "<script type='text/javascript'>window.open('ParameterList.aspx','_blank');</script>", true);
        //strJavascript += txtName.Text + "&Email=" + txtEmail.Text + "','_blank');</script>";
        // Response.Redirect("ParameterList.aspx");
    }


    //******************Added by jitendra as on 13.04.2015******************************//
    string bind_IMPEmailID(string consignID)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        string Emails = "", IEcode = "";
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
                    if (row["IECODE"].ToString() == lbl_IECode.Text.Trim())
                    {
                        Emails = row["IMP_EMAIL"].ToString();
                        break;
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
    void GetDetails()
    {
        //App_ID = "ICA20121000005592";// Session["App_ID"].ToString();
        //HS = "08081000";//Session["HS"].ToString();
        //BOE = "0567567";//Session["BOE"].ToString();
        //Item = "1";//Session["Item"].ToString();

        int i = 0;

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
             
            ds = client.GetNOCStatusForCustomTables(lbl_AppNo.Text, lbl_BOE.Text, lbl_BOEDate.Text, "", hdnItem.Value, Session["AOID"].ToString());

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                StringBuilder str = new StringBuilder();
                dt = ds.Tables[0];
                //string UniqueId = "Error";
                foreach (DataRow dr in dt.Rows)
                {
                    string header = "";
                    if (dr["header"].ToString().Trim() != "")
                    {
                        header = dr["header"].ToString().Trim();
                        string cfs = header.Substring(8, 6);
                        header = header.Substring(0, 8) + "FSSAI" + header.Substring(14, 4) + cfs + header.Substring(23, 12) + "SWCHI02" + header.Substring(42, header.Length - 42);
                    }
                    string[] FileName1 = dr["FileName"].ToString().Split('.');
                    str.Append(header);
                    str.Append("\n");
                    str.Append("<BE_RELORDER>");
                    str.Append("\n");
                    str.Append("F" + (char)29);
                    str.Append(dr["UniqueId"].ToString() + (char)29);
                    str.Append(FileName1[0].ToString() + (char)29);
                    str.Append("FSSAI" + (char)29);
                    str.Append(dr["CHA_Code"].ToString() + (char)29);
                    str.Append(dr["BOE_NO"].ToString() + (char)29);
                    str.Append(dr["BOE_Date"].ToString() + (char)29);
                    str.Append(dr["INVOICE_SR_NO"].ToString() + (char)29);
                    str.Append(dr["ITEM_NO"].ToString() + (char)29);
                    str.Append(dr["PERMIT_NO"].ToString() + (char)29);
                    str.Append(dr["PERMIT_DATE"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_TYPE"].ToString() + (char)29);
                    str.Append(dr["NO_OF_DAYS"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_NO"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_DATE"].ToString() + (char)29);
                    str.Append(dr["NATURE_OF_NON_COMPLIANCE"].ToString() + (char)29);
                    str.Append(dr["RO_OFFICE_CODE_OR_NAME"].ToString());
                    // str.Append(dr["ErrorCode"].ToString());

                    str.Append("\n");
                    str.Append("<END_BE_RELORDER>");
                    str.Append("\n");
                    str.Append(dr["Footer"].ToString());
                    str.Append("\n");

                    //UniqueId = dr["UniqueId"].ToString();

                }

                string AckFileName = "FSSAISWCHI02" + ds.Tables[0].Rows[0]["CHA_CODE"].ToString() + ds.Tables[0].Rows[0]["BOE_DATE"].ToString() + ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString() + ".rlo";

               // File.WriteAllText("D:\\FSSAI-Applications\\FICS_SingleWindow\\OUTBOUND\\Out_Tmp\\" + AckFileName, str.ToString());

                string RLO_Path = ConfigurationManager.AppSettings["FSSAI_RLO_Path"].ToString();
                File.WriteAllText(RLO_Path + AckFileName, str.ToString());

            }
            //}
            client.Close();
        }

        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] != null)
            {
                ssn = Session["USERTYPE"].ToString();
            }
            else
            {
                ssn = "TMO";
            }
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


    protected void btnAccept_Click(object sender, EventArgs e)
    {
      
        UpdateScrutiny();
        if (a == 1)
        {
            GetListOfProductsForScrutiny();
            SendScrMsg();
            Response.Redirect("RejRecommAfterScr.aspx", false);
        }
    }
    void UpdateScrutiny()
    {
      
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
      try
      {
          if (txt_Remarks.Text == "" || txt_Remarks.Text == null)
          {
              ER.Visible = true;
              lbl_ER.Text = "Please enter the  remarks for Accept this item";
          }
          else
          {
              client.Open();
              a = client.UpdateScrItemStatus(
                  Session["AOID"].ToString(),
                  Session["App_ID"].ToString(),
                  Session["ClrAccepted"].ToString(),
                  "Y",
                  Session["Item"].ToString(),
                  "N",
                  Session["HS"].ToString(),
                  "Accept",
                  txt_Remarks.Text.Trim(),
                  "1",
                  Session["CTG"].ToString(),
                  Session["RadSampleReq"].ToString(),
                  Session["NoofRadSamples"].ToString()
                  );
              client.Close();
          }


        }
        catch (Exception Ex)
        {
            lblErrlblMessage.Visible = true;
            lblErrlblMessage.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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

    void GetListOfProductsForScrutiny()
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
           
            client.Open();
            DataSet ds = client.BindAppScrutiny(Session["App_ID"].ToString());//GetProductsForScrutiny(Session["CID_A"].ToString());
            client.Close();
            Session["AppDetails"] = ds.Tables[3];
            ViewState["ScrutinyAppType"] = ds.Tables[0].Rows[0]["AppType"].ToString();
           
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
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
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
            //********************Added By Jitendra as on 13.04.2015**************************//
            IMP_email = bind_IMPEmailID(Session["CID_A"].ToString());
            IMP_email = DSUserDetails.Tables[0].Rows[0]["Email"].ToString() + "," + IMP_email;

            //string aa = mail.SendMailMsgForApplicationScrutiny(DSUserDetails.Tables[0].Rows[0]["CNAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["APPID"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
            string aa = mail.SendMailMsgForApplicationScrutiny(DSUserDetails.Tables[0].Rows[0]["CNAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["APPID"].ToString(), IMP_email, DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
            //********************End**********************************************************//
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
    public void SendScrMsg()
    {
        if (!string.IsNullOrEmpty(Convert.ToString(Session["AppDetails"])))
       {
            //ViewState["NotInScope"] = "N";
            Msg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
            DataTable dtDetails = (DataTable)Session["AppDetails"];
            foreach (DataRow dr in dtDetails.Rows)
            {
                //if (dr["Status"].ToString() == "Not In Scope")
                   // ViewState["NotInScope"] = "Y";
                Msg = Msg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\">Product : " + dr["PRD1"].ToString() + " </td> <td style=\"border-style: solid solid solid none; border-width: 1px; border-color: #000000\"> Number of Sample(s) : " + dr["NoofSample"].ToString() + " </td> <td style=\"border-style: solid solid solid none; border-width: 1px; border-color: #000000\"> Status : " + dr["Status"].ToString() + " </td> </tr>";
            }
            Msg = Msg + "</table>";
            //if (ViewState["NotInScope"] == "N")
             BindUserDetailsForMailMsg(Msg);
       }
        
 
 
    }

}