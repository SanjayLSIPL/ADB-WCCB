using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.IO;
using System.Globalization;
using CHA;
using System.Web.Services;
using FSSAI_ImportLogin;
using FSSAI_Officer;


public partial class AO_ViewCHASupDoc : System.Web.UI.Page
{
   
    DateTime fromTm;
    DateTime toTm;
    DateTime AppointmentFrmDate;
    DateTime AppointmentToDate;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindDetails();
            //if (!string.IsNullOrEmpty(Request["Flag"]))
            //{
            //    SC_DIV.Visible = true;
            //    lbl_Success.Text = "New Appointment Assigned Successfully";
            //    btn_Submit.Enabled = false;
            //    fld.Visible = false;
            //}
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
    void BindDetails()
    {
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DS = new DataSet();

        try
        {

            Client.Open();
            DS = Client.GetSupportingDocs(Session["VIConsID"].ToString(), Session["VICfsLoc"].ToString());
            Client.Close();

            if (DS.Tables[0].Rows.Count > 0)
            {
                GVDoclist.DataSource = DS.Tables[0];
                GVDoclist.DataBind();
            }
            else
            {
                GVDoclist.DataSource = null;
                GVDoclist.DataBind();

            }
            drp_Inspectors.DataSource = DS.Tables[1];
            drp_Inspectors.DataTextField = "INS";
            drp_Inspectors.DataValueField = "INID";
            drp_Inspectors.DataBind();
            drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));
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
            DS.Dispose();
            DS = null;
        }

    }


    protected void GVDoclist_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnDocumentPath = (HiddenField)e.Row.FindControl("hdnDocumentPath");
            HyperLink lnkFile = (HyperLink)e.Row.FindControl("lnkFile");

            if (hdnDocumentPath.Value != "")
            {

                lnkFile.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocumentPath.Value;

            }
        }
    }


    protected void btn_Submit_Click(object sender, EventArgs e)
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";
        ViewState["AppDate"] = "";
        try
        {
            if (txt_AppntDT.Text == "")
            {
                ER.Visible = true;
                lbl_ER.Text = "Appointment Date Required";
                return;
            }

            if (txt_Remarks.Text == "")
            {
                ER.Visible = true;
                lbl_ER.Text = "Enter Remark";
                return;

            }
            else
            {
                string AppDate1 = txt_AppntDT.Text;
                string CurDate1 = DateTime.Today.ToString("dd/MM/yyyy");
                string FromTimenew = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + " " + drpAPfrom.SelectedValue;
                fromTm = Convert.ToDateTime(FromTimenew);

                string ToTimenew = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + " " + drpAPto.SelectedValue;
                toTm = Convert.ToDateTime(ToTimenew);


                DateTime AppointDate = DateTime.Parse(AppDate1, format);
                DateTime CurrentDate = DateTime.Parse(CurDate1, format);

                if (fromTm.TimeOfDay == toTm.TimeOfDay)
                {
                  
                    ER.Visible = true;
                    lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                    return;
                }

                if (fromTm.TimeOfDay > toTm.TimeOfDay)
                {
                    ER.Visible = true;
                    lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
                    return;
                }
                if (AppointDate == CurrentDate)
                {



                    if (fromTm.TimeOfDay > toTm.TimeOfDay)
                    {
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
                        return;
                    }
                    if (fromTm.TimeOfDay == toTm.TimeOfDay)
                    {
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                        return;
                    }
                    else if ((fromTm.TimeOfDay < DateTime.Now.TimeOfDay) || toTm.TimeOfDay < DateTime.Now.TimeOfDay)
                    {
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' AND 'TO TIME' CAN NOT BE EARLIER THAN CURRENT TIME";
                        return;
                    }

                }
            }




            string todayDt = DateTime.Today.ToString("dd/MM/yyyy");
            DateTime CurrentDate1 = DateTime.Parse(todayDt, format);
            DateTime discNewDt = DateTime.Parse(txt_AppntDT.Text.Trim(), format);
            //DateTime discFixDt = DateTime.Today;

            if (discNewDt < CurrentDate1)
            {
                ER.Visible = true;
                lbl_ER.Text = "Appointment Date Cannot Before than Todays Date";
                return;
            }
            else if (drp_Inspectors.SelectedItem.Text == "-Select-")
            {
                ER.Visible = true;
                lbl_ER.Text = "Inspector Name Required";
                return;

            }

            int rtnVal = 0;
            string FromTime1 = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + ":00 " + drpAPfrom.SelectedValue;
            string ToTime1 = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + ":00 " + drpAPto.SelectedValue;
            string AppDate = txt_AppntDT.Text.ToString();

            DateTimeFormatInfo format1 = new DateTimeFormatInfo();
            format1.ShortDatePattern = "dd-MM-yyyy";

            string AppDatefrmTime = AppDate + " " + FromTime1;
            string AppDateToTime = AppDate + " " + ToTime1;

            AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
            AppointmentToDate = DateTime.Parse(AppDateToTime, format1);

            FSSAIProperty myProp = new FSSAIProperty();
            myProp.Inspector = drp_Inspectors.Text;
            myProp.ConsignmentID = Session["VIConsID"].ToString();
            myProp.UpdatedBy = Session["AOID"].ToString();
            myProp.AOID = Session["AOID"].ToString();
            myProp.FromTime = FromTime1;
            myProp.ToTime = ToTime1;
            myProp.AppointmentTime = FromTime1 + ToTime1;
            myProp.AppointmentDt = txt_AppntDT.Text.Trim();
            myProp.Remarks = txt_Remarks.Text.Trim();
            myProp.CfsLocation = Session["VICfsLoc"].ToString();
            myProp.QType = "2";
          
           client.Open();
           rtnVal = client.AssignAppntRqstByInsp(myProp, AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"));
           client.Close();
            if (rtnVal == 1)
             {

                    SC_DIV.Visible = true;
                    lbl_Success.Text = "New Appointment Assigned Successfully" + " To" + " " + drp_Inspectors.SelectedItem.Text + " ConsignmentID " + Session["VIConsID"].ToString() +" CFS " + Session["VICfsLoc"].ToString() ;
                    btn_Submit.Enabled = false;
                    rdlActionList.Enabled = false;
                    string MailMsg;
                    string MobileMsg = "An Inspection Officer has been appointed for Consignment Id " + Session["VIConsID"].ToString() + " for CFS Location " + Session["VICfsLoc"].ToString() + " With Date " + txt_AppntDT.Text.Trim() + " and Time From " + FromTime1 + " To " + ToTime1 + ". Please login on FICS for confirmation.";
                    MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                    MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                    MailMsg = MailMsg + "</table>";
                    MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                    MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                    MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                    MailMsg = MailMsg + "<br/>-----------------------";
                    MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                    MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                    MailMsg = MailMsg + "</font>";
                    BindUserDetailsForMailMsg(MailMsg, MobileMsg);

                    string InspectorMsg = "<table align=center width=70% cellpadding=1 cellspacing=1  border=thin border-color=#000000>";
                    InspectorMsg = "<tr><td>ApplicationID : " + Session["VIConsID"].ToString() + "</td></tr>";
                    InspectorMsg = InspectorMsg + "</table>";
                    BindUserDetailsForMailMsgToInsp(InspectorMsg, drp_Inspectors.Text);

                    txt_Remarks.Text = "";
                    txt_AppntDT.Text = "";
                    drpHHFrom.ClearSelection();
                    drpMMfrom.ClearSelection();
                    drpAPfrom.ClearSelection();
                    drpHHto.ClearSelection();
                    drpMMto.ClearSelection();
                    drpAPto.ClearSelection();

                    

                }



            BindDetails();

            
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

    void BindUserDetailsForMailMsg(string Msg, string MobileMsg)
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();


        try
        {
            client.Open();
            DSUserDetails = client.BindUserDetailsForMailMsg(Session["VIConsID"].ToString() + ",");
            client.Close();
            string MailSubject = "NOC Application - FSSAI Food Import Clearance System";
            if (!string.IsNullOrEmpty(DSUserDetails.Tables[0].Rows[0]["Email"].ToString()))
            {
                int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
            }

            if (!string.IsNullOrEmpty(DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString()))
            {
                int k = mail.SendSMS(DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), MobileMsg);
            }



        }
        catch (Exception Ex)
        {
            //ER.Visible = true;
            //lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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
            DSUserDetails.Dispose();
            DSUserDetails = null;

        }
    }

    void BindUserDetailsForMailMsgToInsp(string Msg, string InsID)
    {
      
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();

        try
        {
            client.Open();
            DSUserDetails = client.GetUserDetailsForINSMailMsg(InsID);
            client.Close();
            string aa = mail.SendMailMsgForApplicationINS(DSUserDetails.Tables[0].Rows[0]["NAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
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
            DSUserDetails.Dispose();
            DSUserDetails = null;

        }
    }

    protected void Btnback_Click(object sender, EventArgs e)
    {
        Response.Redirect("LimitAssApplication.aspx");
    }

    protected void btn_Clarification_Click(object sender, EventArgs e)
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        int rtnVal = 0;

        try
        {

          
            if (txtClrRemark.Text == "")
            {
                ER.Visible = true;
                lbl_ER.Text = "Remark Required";
                return;
            }

           client.Open();
           rtnVal = client.ClrForLimitAss(Session["VIConsID"].ToString(), Session["VICfsLoc"].ToString(), txtClrRemark.Text);
            client.Close();
            if (rtnVal == 1)
            {

                SC_DIV.Visible = true;
                lbl_Success.Text = "Application has been sent for clarification Successfully";
                btnClr.Enabled = false;
                rdlActionList.Enabled = false;
                string MailMsg;
                //string MobileMsg = "An Inspection Officer has been appointed for Consignment Id " + Session["VIConsID"].ToString() + " for CFS Location " + Session["VICfsLoc"].ToString() + " With Date " + txt_AppntDT.Text.Trim() + " and Time From " + FromTime1 + " To " + ToTime1 + ". Please login on FICS for confirmation.";
                ////MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                //MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                //MailMsg = MailMsg + "</table>";
                //MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                //MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                //MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                //MailMsg = MailMsg + "<br/>-----------------------";
                //MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                //MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                //MailMsg = MailMsg + "</font>";
                //BindUserDetailsForMailMsg(MailMsg, MobileMsg);

                string InspectorMsg = "<table align=center width=70% cellpadding=1 cellspacing=1  border=thin border-color=#000000>";
                InspectorMsg = "<tr><td>ApplicationID : " + Session["VIConsID"].ToString() + "</td></tr>";
                InspectorMsg = InspectorMsg + "</table>";
                //BindUserDetailsForMailMsgToInsp(InspectorMsg, drp_Inspectors.Text);

                txtClrRemark.Text = "";
               

            }



            BindDetails();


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
    protected void rdlActionList_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdlActionList.SelectedValue == "1")
        {
            TrAssDate.Visible = true;
            TrApptime.Visible = true;
            TrAssRemark.Visible = true;
            TrClrs.Visible = false;
            btn_Submit.Visible = true;
            btnClr.Visible = false;
        }
        else
        {
            TrAssDate.Visible = false;
            TrApptime.Visible = false;
            TrAssRemark.Visible = false;
            TrClrs.Visible = true;
            btn_Submit.Visible = false;
            btnClr.Visible = true;
        }
    }
}