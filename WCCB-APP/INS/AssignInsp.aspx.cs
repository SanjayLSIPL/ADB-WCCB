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
using FSSAI_ImportLogin;
using System.Globalization;
using FSSAI_Officer;
using CHA;

public partial class AO_AssignInsp : System.Web.UI.Page
{
    DateTime fromTm;
    DateTime toTm;
    string MassageST;

    DateTime AppointmentFrmDate;
    DateTime AppointmentToDate;
    string IMP_email="";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Convert.ToString(Request["values"])))
        {

            Sucessmsg();
        }
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
            URLRandomNumber randomnumber = new URLRandomNumber();
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();

           // InspectorBind();
            BindPort();
            if (!string.IsNullOrEmpty(Convert.ToString(Request["values"])))
            {

                Sucessmsg();
            }
        }
    }
    void BindPort()
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        if (Session["PortList"] != null)
        {
            DataTable DTlist = (DataTable)Session["PortList"];
            ddlPortName.DataSource = DTlist;
            ddlPortName.DataTextField = DTlist.Columns["port_name"].ToString();
            ddlPortName.DataValueField = DTlist.Columns["port_id"].ToString();
            ddlPortName.DataBind();
            ddlPortName.Items.Insert(0, new ListItem("-Select-"));
            drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));

        }
        FSSAIProperty myProp = new FSSAIProperty();
        myProp.QType = "5";
        myProp.ConsignmentID = Session["CID_A"].ToString();
        myProp.CfsLocation = Session["cfsLoc"].ToString();
        Client.Open();
        DataSet ds = Client.GetSamplingDate(myProp);
        Client.Close();

        if (ds.Tables[0].Rows.Count > 0)
        {
            lblPrfSampDt.Text = ds.Tables[0].Rows[0]["PrfDtTime"].ToString();
        }
    }
    void InspectorBind()
    {
        /// <summary>
        /// Purpose                     : Bind List Of Inspection Officers.
        /// Created by                  : FICS Development Team
        /// Created on                  : Sep 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
        /// Modification History        : Comments Added by Mukesh on 24-09-2012
        /// </summary>
        //FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        //CommonFunctions CF = new CommonFunctions();
        //FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        //try
        //{
        //    //if (Session["InsList"] != null)
        //    //{
        //    //    DataTable DTlist = (DataTable)Session["InsList"];
        //    //    drp_Inspectors.DataSource = DTlist;
        //    //    drp_Inspectors.DataTextField = DTlist.Columns["INS"].ToString();
        //    //    drp_Inspectors.DataValueField = DTlist.Columns["INID"].ToString();
        //    //    drp_Inspectors.DataBind();
        //    //    drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));
        //    //}
        //    FSSAIProperty myProp = new FSSAIProperty();
        //    myProp.QType = "5";
        //    myProp.ConsignmentID = Session["CID_A"].ToString();
        //    myProp.CfsLocation = Session["cfsLoc"].ToString();
        //    Client.Open();
        //    DataSet ds = Client.GetSamplingDate(myProp);
        //    Client.Close();

        //    if (ds.Tables[0].Rows.Count > 0)
        //    {
        //        lblPrfSampDt.Text = ds.Tables[0].Rows[0]["PrfDtTime"].ToString();
        //    }

            //grdCFSSample.DataSource = ds.Tables[1];
           // grdCFSSample.DataBind();

        //}
        //catch (Exception Ex)
        //{
        //    string PageName = System.IO.Path.GetFileName(Request.Path);
        //    string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
        //    string ssn = Session["USERTYPE"].ToString();
        //    LGN.Open();
        //    int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
        //    LGN.Close();

        //}
        //finally
        //{
        //    CF.WCFProxyHandlingContracts(ref LGN);
        //}

    }
    bool ValidateForm()
    {
        /// <summary>
        /// Purpose                     : Various validations on the page.
        /// Created by                  : Mukesh kumar
        /// Created on                  : Sep 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
        /// Modification History        : Comments Added by Mukesh on 24-09-2012
        /// </summary>
        bool flag = true;
        ER.Visible = false;
        lbl_ER.Text = "";
        SC_DIV.Visible = false;
        lbl_Success.Text = "";

        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";

        DateTimeFormatInfo format1 = new DateTimeFormatInfo();
        format1.ShortDatePattern = "dd-MM-yyyy";

        string AppDate = txt_AppntDT.Text.ToString();
        string CurDate = DateTime.Today.ToString("dd/MM/yyyy");

        if (drp_Inspectors.SelectedIndex == 0)
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "PLEASE SELECT INSPECTOR NAME FROM THE LIST";
        }
        string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + ":00 " + drpAPfrom.SelectedValue;
        fromTm = Convert.ToDateTime(FromTime);

        string ToTime = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + ":00 " + drpAPto.SelectedValue;
        toTm = Convert.ToDateTime(ToTime);

        if (txt_AppntDT.Text != "")
        {
            DateTime AppointDate = DateTime.Parse(AppDate, format);
            DateTime CurrentDate = DateTime.Parse(CurDate, format);


            string AppDatefrmTime = AppDate + " " + FromTime;
          string AppDateToTime = AppDate + " " + ToTime;

           AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
           AppointmentToDate = DateTime.Parse(AppDateToTime, format1);


            if (AppointDate == CurrentDate)
            {
                if (fromTm.TimeOfDay > toTm.TimeOfDay)
                {
                    flag = false;
                    ER.Visible = true;
                    lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
                }
                else if (fromTm.TimeOfDay == toTm.TimeOfDay)
                {
                    flag = false;
                    ER.Visible = true;
                    lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                }
                else if ((fromTm.TimeOfDay < DateTime.Now.TimeOfDay) || toTm.TimeOfDay < DateTime.Now.TimeOfDay)
                {
                    flag = false;
                    ER.Visible = true;
                    lbl_ER.Text = "APPOINTMENT 'FROM TIME' AND 'TO TIME' CAN NOT BE EARLIER THAN CURRENT TIME";
                }

            }
            else if (AppointDate > CurrentDate)
            {
                if (fromTm.TimeOfDay > toTm.TimeOfDay)
                {
                    flag = false;
                    ER.Visible = true;
                    lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
                }
                else if (fromTm.TimeOfDay == toTm.TimeOfDay)
                {
                    flag = false;
                    ER.Visible = true;
                    lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                }
            }
            else if (AppointDate < CurrentDate)
            {
                flag = false;
                ER.Visible = true;
                lbl_ER.Text = "APPOINTMENT DATE CAN NOT BE EARLIER THAN CURRENT DATE";
            }
        }
        else
        {
            ER.Visible = true;
            lbl_ER.Text = "SELECT APPOINTMENT DATE";
        }
        return flag;
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : Save & Execute selection in the database, Selected values are updated in various tables.
        /// Created by                  : Mukesh Kumar
        /// Created on                  : Sep 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
        /// Modification History        : Comments Added by Mukesh on 24-09-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        SendMail mail = new SendMail();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (ValidateForm())
            {
                string CID = Session["CID_A"].ToString();
                string cfsLocation = Session["cfsLoc"].ToString();
                client.Open();
                int k = 0;
                //k = client.UpdateAppForAppointInspOfficer(CID, drp_Inspectors.SelectedValue.ToString(), txt_AppntDT.Text, fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), txt_Remarks.Text);
                 k = client.InsertSingleInspAppointmntDtls(CID, cfsLocation, drp_Inspectors.SelectedValue.ToString(), txt_AppntDT.Text, fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), txt_Remarks.Text, Session["InspOfficerID"].ToString(), AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"), ddlPortName.SelectedValue.ToString());
                Session["InsName"] = drp_Inspectors.SelectedItem.Text;
                client.Close();
                if (k == 100)
                {
                    ER.Visible = true;
                    lbl_ER.Text = "ERROR OCCURRED : LAST ACTION WAS NOT COMPLETED, PLEASE TRY AGAIN LATER.";
                }
                else
                {
                    string Msg = "ApplicationID " + CID.ToString() + " has been assigned. ";
                    SC_DIV.Visible = true;
                    lbl_Success.Text = "Inspection Officer " + Session["InsName"].ToString().ToUpper() + " has been appointed Successfully for Application ID " + CID + "! Once CHA/Importer has acknowledged the same, this application will be displayed to the Inspection Officer.";
                    //lbl_Success.Text = CID + " APPLICATION HAS BEEN ASSIGNED TO INSPECTING OFFICER : " + Session["InsName"].ToString().ToUpper() + " FOR INSPECTION.";
                    //BindUserDetailsForMailMsgToInspector(Msg, drp_Inspectors.SelectedValue.ToString());
                    Session.Remove("InsName");
                    btn_Submit.Enabled = false;
                    btn_Cancel.Text = "Go Back";


                    //SEND MAIL SMS PART NOT DONE AS OF NOW.
                    string MailMsg;

                    string MobileMsg = "An Inspection Officer has been appointed for Consignment Id " + CID + " for CFS location " + cfsLocation + " with Date " + txt_AppntDT.Text + " & From  " + fromTm.TimeOfDay.ToString() + " Time To " + toTm.TimeOfDay.ToString() + ".<br/> You need to acknowledge the appointment immediately to initiate the inspection process.<br>Login to WCCB Import Clearance System and go to Menu Option: Appointment(s) & Inspection(s)->Acknowledge Appointments";
                    string MsgInspector =MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                    MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                    MailMsg = MailMsg + "</table>";
                    MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                    MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                    MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ";
                    MailMsg = MailMsg + "<br/>-----------------------";
                    MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                    MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                    MailMsg = MailMsg + "</font>";

                   

                     BindUserDetailsForMailMsg(MailMsg, MobileMsg);


                    // Added by vishwa Sending Mail And SMS to Inspector

                    string InspectorMsg = "<table align=center width=70% cellpadding=1 cellspacing=1  border=thin border-color=#000000>";
                    InspectorMsg = "<tr><td>ApplicationID : " + CID + "</td></tr>";
                    InspectorMsg = InspectorMsg + "</table>";
                    BindUserDetailsForMailMsgToInspector(InspectorMsg, drp_Inspectors.SelectedValue.ToString());

                    Session["SucessMsg"] = lbl_Success.Text;
                    Response.Redirect("AssignInsp.aspx?values=" + 1);

                    // Ends
                }
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ER.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED : LAST ACTION WAS NOT COMPLETED, PLEASE TRY AGAIN LATER." + Ex.Message;
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    void BindUserDetailsForMailMsgToInspector(string Msg, string InsID)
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

        try
        {
            client.Open();
            DSUserDetails = client.GetUserDetailsForINSMailMsg(InsID);
            client.Close();
            string aa = mail.SendMailMsgForApplicationINS(DSUserDetails.Tables[0].Rows[0]["NAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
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
            DSUserDetails.Dispose();
            DSUserDetails = null;

        }
    }


    void BindUserDetailsForMailMsg(string Msg, string MobileMsg)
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
        

        try
        {
            client.Open();
            DSUserDetails = client.BindUserDetailsForMailMsg(Session["CID_A"].ToString() + ",");
            client.Close();
            string MailSubject = "NOC Application - WCCB Import Clearance System";
            //********************Added By Jitendra as on 13.04.2015**************************//
            IMP_email = bind_IMPEmailID(Session["CID_A"].ToString());
            IMP_email = DSUserDetails.Tables[0].Rows[0]["Email"].ToString() + "," + IMP_email;
            //**********************************End********************************************//
            if (!string.IsNullOrEmpty(DSUserDetails.Tables[0].Rows[0]["Email"].ToString()))
            {
                //int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
                int j = mail.Mail(IMP_email, MailSubject, Msg);
            }

            if (!string.IsNullOrEmpty(DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString()))
            {
                int k = mail.SendSMS(DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), MobileMsg);
            }

           
        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY WCCB SUPPORT TEAM ABOUT THIS ERROR" + Ex.Message;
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
    //******************Added by jitendra as on 13.04.2015******************************//
    string bind_IMPEmailID(string consignID)
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : JITENDRA KUMAR
        /// Created on                  : Apr 2014
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by jitendra on Apr 2014
        /// </summary>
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


    void fackbtn()
    {

        ScriptManager.RegisterStartupScript(this, Page.GetType(), "h", "FakeBtnEvn();", true);
        //Response.Redirect("~/error.htm");
    }
    //***********Added By Jitendra as on 05.05.2015***************//
    void Sucessmsg()
    {
       
        SC_DIV.Visible = true;
        lbl_Success.Text = Session["SucessMsg"].ToString();
        btn_Submit.Enabled = false;
       
    }
    //******************End*************************************//

    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("ListAssignInsp.aspx");
    }

    protected void ddlPortName_SelectedIndexChanged(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        client.Open();
        DataSet ds = client.BindPortName(ddlPortName.SelectedValue.ToString());
        client.Close();
        if (ds.Tables.Count > 0) 
        {
           // Session["InsList"] = ds.Tables[0];
            drp_Inspectors.DataSource = ds.Tables[0];
            drp_Inspectors.DataTextField = "INS";
            drp_Inspectors.DataValueField = "INID";
            drp_Inspectors.DataBind();
            drp_Inspectors.Items.Insert(0, new ListItem("Select", "0"));

        }

    }
}
