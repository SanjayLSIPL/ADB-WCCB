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
using FSSAI_ImportLogin;
using System.Globalization;

public partial class AO_ListAckAfter11AM : System.Web.UI.Page
{
    static int dir;
    DateTime fromTm;
    DateTime toTm;
    string MassageST;
    string ConID = "", SCountry = "", AppliedBy = "", CFSLocation = "";
    //string consignmentID, SourceC, FromDate, Todate, BOES, IECODES, BOEFdate, BOEToDate = string.Empty;
    static bool Sflag;
    DateTime AppointmentFrmDate;
    DateTime AppointmentToDate;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        imgBtnClose.Style.Add("cursor", "pointer");
        if (!IsPostBack)
        {
            BindApplications();
            dir = 1;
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
    void BindApplications()
    {
        /// <summary>
        /// Purpose                     : To List Of appointment request application(s) detail.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
       
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "8";
            myProp.AOID = Session["AOID"].ToString();
            client.Open();
            //DataSet ds = client.BindAppListForAppointinInspOfficer(Session["AOID"].ToString(), consignmentID, SourceC, FromDate, Todate);
            DataSet ds = client.GetAppointmentRequests(myProp);
            client.Close();
            grd_AssignInsp.DataSource = ds.Tables[0];
            grd_AssignInsp.DataBind();
            

            

            drpInspector.DataSource = ds.Tables[1];
            drpInspector.DataTextField = "INS";
            drpInspector.DataValueField = "INID";
            drpInspector.DataBind();
            drpInspector.Items.Insert(0, new ListItem("-Select-"));

            
             drp_Inspectors.DataSource = ds.Tables[1];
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }
    protected void grd_AssignInsp_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
      
       grd_AssignInsp.PageIndex = e.NewPageIndex;
       BindApplications();
    }

    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        txtRequestRemark.Text = "";
        txtReqestAppntDt.Text = "";
        txtRequestRemark.Text = "";
        txtReqestAppntDt.Text = "";
        drpRqstHHFrom.ClearSelection();
        drpRqstMinFrom.ClearSelection();
        drpRqstAMFrom.ClearSelection();
        drpRqstHHTo.ClearSelection();
        drpRqstMinTo.ClearSelection();
        drpRqstAMTo.ClearSelection();
        drpInspector.ClearSelection();
        
    }
   
    
    protected void lnkApprove_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To insert the appiontment detail(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        btnAssign.Enabled = true;
        tabColHeading.InnerText = "Approve New Appointment Date and time  for Visual Inspection ";
        btnAssign.Text = "APPROVE";
        divAppntMsg.Visible = false;
        btnAssign.Visible = true;
        LinkButton linkAppointment = (LinkButton)sender;
        HiddenField hdnConsignmntId = (HiddenField)linkAppointment.FindControl("hdnCHK");
        HiddenField hdnCfs = (HiddenField)linkAppointment.FindControl("hdnCFSLoc");
        HiddenField hdnAppntDt = (HiddenField)linkAppointment.FindControl("hdnAppntDt");
        ViewState["DT"] = hdnAppntDt.Value;
        ViewState["ConsId"] = hdnConsignmntId.Value;
        ViewState["CfsLoc"] = hdnCfs.Value;
        string qType = "9";
        BindAppointmentDetails(hdnConsignmntId.Value, qType, hdnCfs.Value);
        MPE1.Show();

    }
 
    protected void linkViewAppntment_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To get the appiontment detail(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        tabColHeading.InnerText = "Appointment Details";
        LinkButton linkAppointment = (LinkButton)sender;
        //Label lblConsignmentId = (Label)linkAppointment.FindControl("lbl_CID");
        HiddenField hdnConsignmntId = (HiddenField)linkAppointment.FindControl("hdnCHK");
        HiddenField hdnCFSLoc = (HiddenField)linkAppointment.FindControl("hdnCFSLoc");
        string qType = "4";
        BindAppointmentDetails(hdnConsignmntId.Value, qType, hdnCFSLoc.Value);
        MPE1.Show();
       

    }
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        txtRequestRemark.Text = "";
        txtReqestAppntDt.Text = "";
        drpRqstHHFrom.ClearSelection();
        drpRqstMinFrom.ClearSelection();
        drpRqstAMFrom.ClearSelection();
        drpRqstHHTo.ClearSelection();
        drpRqstMinTo.ClearSelection();
        drpRqstAMTo.ClearSelection();
        drpInspector.ClearSelection();
    }
    protected void grd_AssignInsp_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnAcknowledged = (HiddenField)e.Row.FindControl("hdnAcknowledge");
            HiddenField hdnNewRequest = (HiddenField)e.Row.FindControl("hdnRequest");
            Label lblAppointmntStatus = (Label)e.Row.FindControl("lblAppointmntSts");
            LinkButton linkApprove = (LinkButton)e.Row.FindControl("lnkApprove");
            LinkButton linkView = (LinkButton)e.Row.FindControl("linkViewAppntment");
            LinkButton linkNewAppointment = (LinkButton)e.Row.FindControl("lnkNewAppDt");
            HiddenField hdnNewAppDt = (HiddenField)e.Row.FindControl("hdnNewAppDt");
            HiddenField hdnAppntDt = (HiddenField)e.Row.FindControl("hdnAppntDt");
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            string newAppDate = hdnAppntDt.Value.ToString();
            string CurDate = DateTime.Today.ToString("dd/MM/yyyy");
            DateTime newAppointDate = DateTime.Parse(newAppDate, format);
            DateTime CurrentDate = DateTime.Parse(CurDate, format);
            

            //if (hdnAcknowledged.Value == "Y")
            //{

            //    lblAppointmntStatus.Text = "Acknowledged";
            //    linkApprove.Visible = false;
            //    linkView.Visible = true;
            //    linkNewAppointment.Visible = false;


            //}
            if (hdnNewRequest.Value == ""|| hdnNewRequest.Value==null)
            {


                lblAppointmntStatus.Text = "Acknowledged After 11AM";
                linkApprove.Visible = true;
                linkView.Visible = true;
                
                //if (CurrentDate > newAppointDate)
                //{

                //    linkApprove.Visible = false;

                //}


            }
           

        }
    }
    private void BindAppointmentDetails(string consignmntId, string qType, string CFSLocation)
    {

        /// <summary>
        /// Purpose                     : To get the appiontment request detail(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.ConsignmentID = consignmntId;
            myProp.QType = qType;
            myProp.AOID = Session["AOID"].ToString();
            myProp.CfsLocation = CFSLocation;
            client.Open();
            //DataSet ds = client.BindAppListForAppointinInspOfficer(Session["AOID"].ToString(), consignmentID, SourceC, FromDate, Todate);
            DataSet ds = client.GetAppointmentRequests(myProp);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {

                if (myProp.QType == "4")
                {

                    gridAppointmentDtls.DataSource = ds.Tables[0];
                    gridAppointmentDtls.DataBind();
                    gridAppointmentDtls.Visible = true;
                    gridNewAppointment.Visible = false;
                    tabAppointment.Visible = false;
                    tabAppointmentDetails.Visible = true;

                }
                else
                {
                    gridAppointmentDtls.Visible = false;
                    gridNewAppointment.Visible = true;
                    tabAppointment.Visible = true;
                    tabAppointmentDetails.Visible = false;
                    gridNewAppointment.DataSource = ds.Tables[0];
                    gridNewAppointment.DataBind();
                    if (btnAssign.Text == "APPROVE")
                    {
                        txtReqestAppntDt.Text = ds.Tables[0].Rows[0]["AppointmentDt"].ToString();

                    }

                    else
                    
                    {

                        txtReqestAppntDt.Text = "";
                    }

                    //hdnAppointmntDt.Value = ds.Tables[0].Rows[0]["showAppntDt"].ToString();
                    hdnConsignmentId.Value = ds.Tables[0].Rows[0]["ConsignmentID"].ToString();
                    //if (ds.Tables[1].Rows.Count > 0)
                    //{
                    //    drpInspector.DataSource = ds.Tables[1];
                    //    drpInspector.DataTextField = "INS";
                    //    drpInspector.DataValueField = "INID";
                    //    drpInspector.DataBind();
                    //    drpInspector.Items.Insert(0, new ListItem("-Select-"));

                    //}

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
        }


    }
   
    protected void btnAssign_Click(object sender, EventArgs e)

    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";
        ViewState["AppDate"] = "";
        try
        {

            if (txtRequestRemark.Text == "")
            {
                divAppntMsg.Visible = true;
                divAppntMsg.InnerHtml = "Enter Remark";
                divAppntMsg.Style.Add("background-Color", "#FFCCFF");
                divAppntMsg.Style.Add("border", "1px solid #FF3399");
                divAppntMsg.Style.Add("color", "#CC0066");
                MPE1.Show();
                return;

            }

            if (txtReqestAppntDt.Text == "")
            {
                divAppntMsg.Visible = true;
                divAppntMsg.InnerHtml = "Appointment Date Required";
                divAppntMsg.Style.Add("background-Color", "#FFCCFF");
                divAppntMsg.Style.Add("border", "1px solid #FF3399");
                divAppntMsg.Style.Add("color", "#CC0066");
                MPE1.Show();
                return;

            }

            else
            {
                string AppDate1 = txtReqestAppntDt.Text;
                string CurDate1 = DateTime.Today.ToString("dd/MM/yyyy");
                string Ackdate = ViewState["DT"].ToString();


                string FromTimenew = drpRqstHHFrom.SelectedValue + ":" + drpRqstMinFrom.SelectedValue + " " + drpRqstAMFrom.SelectedValue;
                fromTm = Convert.ToDateTime(FromTimenew);

                string ToTimenew = drpRqstHHTo.SelectedValue + ":" + drpRqstMinTo.SelectedValue + " " + drpRqstAMTo.SelectedValue;
                toTm = Convert.ToDateTime(ToTimenew);


                DateTime AppointDate = DateTime.Parse(AppDate1, format);
                DateTime CurrentDate = DateTime.Parse(CurDate1, format);
                DateTime AckUserdate = DateTime.Parse(Ackdate, format);

                if (AckUserdate == AppointDate)
                {

                    ViewState["AppDate"] = "Y";
                }

                if (fromTm.TimeOfDay == toTm.TimeOfDay)
                {
                    divAppntMsg.InnerHtml = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                    divAppntMsg.Style.Add("background-color", "#CC66CC");
                    divAppntMsg.Visible = true;
                    MPE1.Show();
                    return;
                }
                if (AppointDate == CurrentDate)
                {

                    

                    if (fromTm.TimeOfDay > toTm.TimeOfDay)
                    {
                        divAppntMsg.InnerHtml = "APPOINTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
                        divAppntMsg.Style.Add("background-color", "#CC66CC");
                        divAppntMsg.Visible = true;
                        MPE1.Show();
                        return;
                    }
                     if (fromTm.TimeOfDay == toTm.TimeOfDay)
                    {
                        divAppntMsg.InnerHtml = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                        divAppntMsg.Style.Add("background-color", "#CC66CC");
                        divAppntMsg.Visible = true;
                        MPE1.Show();
                        return;
                    }
                    else if ((fromTm.TimeOfDay < DateTime.Now.TimeOfDay) || toTm.TimeOfDay < DateTime.Now.TimeOfDay)
                    {
                        divAppntMsg.InnerHtml = "APPOINTMENT 'FROM TIME' AND 'TO TIME' CAN NOT BE EARLIER THAN CURRENT TIME";
                        
                        divAppntMsg.Style.Add("background-color", "#CC66CC");
                        divAppntMsg.Visible = true;
                        MPE1.Show();
                        return;
                    }

                }
            }


           
            
            string todayDt = DateTime.Today.ToString("dd/MM/yyyy");
            DateTime CurrentDate1 = DateTime.Parse(todayDt, format);
            DateTime discNewDt = DateTime.Parse(txtReqestAppntDt.Text.Trim(), format);
            //DateTime discFixDt = DateTime.Today;

            if (discNewDt < CurrentDate1)
            {
                divAppntMsg.Visible = true;
                divAppntMsg.InnerHtml = "Appointment Date Cannot Before than Todays Date";
                divAppntMsg.Style.Add("background-Color", "#FFCCFF");
                divAppntMsg.Style.Add("border", "1px solid #FF3399");
                MPE1.Show();
                return;
            }
            else if (drpInspector.SelectedItem.Text == "-Select-")
            {

                divAppntMsg.Visible = true;
                divAppntMsg.InnerHtml = "Inspector Name Required";
                divAppntMsg.Style.Add("background-Color", "#FFCCFF");
                divAppntMsg.Style.Add("border", "1px solid #FF3399");
                MPE1.Show();
                return;

            }

            int rtnVal = 0;
            //string FromTime = drpRqstHHFrom.SelectedValue + ":" + drpRqstMinFrom.SelectedValue + ":" + drpRqstAMFrom.SelectedValue;
            //string ToTime = drpRqstHHTo.SelectedValue + ":" + drpRqstMinTo.SelectedValue + ":" + drpRqstAMTo.SelectedValue;


            //

            string FromTime1 = drpRqstHHFrom.SelectedValue + ":" + drpRqstMinFrom.SelectedValue + ":00 " + drpRqstAMFrom.SelectedValue;
            string ToTime1 = drpRqstHHTo.SelectedValue + ":" + drpRqstMinTo.SelectedValue + ":00 " + drpRqstAMTo.SelectedValue;
            string AppDate = txtReqestAppntDt.Text.ToString();

            DateTimeFormatInfo format1 = new DateTimeFormatInfo();
            format1.ShortDatePattern = "dd-MM-yyyy";

            string AppDatefrmTime = AppDate + " " + FromTime1;
            string AppDateToTime = AppDate + " " + ToTime1;

            AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
            AppointmentToDate = DateTime.Parse(AppDateToTime, format1);

            //
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.Inspector = drpInspector.Text;
            myProp.ConsignmentID = ViewState["ConsId"].ToString();
            myProp.UpdatedBy = Session["AOID"].ToString();
            myProp.AOID = Session["AOID"].ToString();
            myProp.FromTime = FromTime1;
            myProp.ToTime = ToTime1;
            myProp.AppointmentTime = FromTime1 + ToTime1;
            myProp.AppointmentDt = txtReqestAppntDt.Text.Trim();
            myProp.Remarks = txtRequestRemark.Text.Trim();
            myProp.CfsLocation = ViewState["CfsLoc"].ToString();
            if (btnAssign.Text == "APPROVE")
            {
                myProp.QType = "9";
                client.Open();
               rtnVal = client.AssignAppointmentDtls(myProp, AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"));
                client.Close();
                if (rtnVal == 1)
                {
                    //divAssignMsg.Visible = true;
                    divAppntMsg.Visible = true;
                    divAppntMsg.InnerHtml = "New Appointment Assigned Successfully" + " To" + " " + drpInspector.SelectedItem.Text + " ConsignmentID " + ViewState["ConsId"].ToString() + " CFS " + ViewState["CfsLoc"].ToString();
                    divAppntMsg.Style.Add("background-Color", "#C1FFC1");
                    divAppntMsg.Style.Add("border", "1px solid #006600");
                    divAppntMsg.Style.Add("color", "#006400");
                    btnAssign.Enabled = false;
                    

                    MPE1.Show();

                    string text = "";
                    if (ViewState["AppDate"] == "Y")
                    {
                        text = "";
                    }
                    else
                    {
                        text = "</br> Please login on FICS for confirmation";
                    }
                    string MailMsg;
                    string MobileMsg = "An Inspection Officer has been appointed for Consignment Id " + ViewState["ConsId"].ToString() + " for CFS Location " + ViewState["CfsLoc"].ToString() + " With Date " + txtReqestAppntDt.Text.Trim() + " and Time From " + FromTime1 + " To " + ToTime1 + "" + text;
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
                     InspectorMsg = "<tr><td>ApplicationID : " + ViewState["ConsId"].ToString() + "</td></tr>";
                    InspectorMsg = InspectorMsg + "</table>";
                    BindUserDetailsForMailMsgToInsp(InspectorMsg, drpInspector.Text);

                    txtRequestRemark.Text = "";
                    txtReqestAppntDt.Text = "";
                    drpRqstHHFrom.ClearSelection();
                    drpRqstMinFrom.ClearSelection();
                    drpRqstAMFrom.ClearSelection();
                    drpRqstHHTo.ClearSelection();
                    drpRqstMinTo.ClearSelection();
                    drpRqstAMTo.ClearSelection();

                }
            }
           

            BindApplications();

            //MPE1.Show();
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
    protected void btnCancelDtls_Click(object sender, EventArgs e)
    {
    }
    protected void grd_AssignInsp_Sorting(object sender, GridViewSortEventArgs e)
    {
        BindApplications();
        DataTable ds = (DataTable)grd_AssignInsp.DataSource;
        DataTable dtSortTable = ds;

        if (dtSortTable != null)
        {
            if (dir == 1)
            {
                e.SortDirection = SortDirection.Ascending;
            }
            else
            {
                e.SortDirection = SortDirection.Descending;
            }

            DataView dvSortedView = new DataView(dtSortTable);
            dvSortedView.Sort = e.SortExpression + " " + getSortDirectionString(e.SortDirection);

            grd_AssignInsp.DataSource = dvSortedView;
            grd_AssignInsp.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }
    private string getSortDirectionString(SortDirection sortDireciton)
    {
        string newSortDirection = String.Empty;
        if (sortDireciton == SortDirection.Ascending)
        {
            newSortDirection = "ASC";
            dir = 2;
        }
        else
        {
            newSortDirection = "DESC";
            dir = 1;
        }
        return newSortDirection;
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
            DSUserDetails = client.BindUserDetailsForMailMsg(ViewState["ConsId"].ToString() + ",");
            client.Close();
            string MailSubject = "NOC Application - WCCB Import Clearance System";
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

   bool ValidateForm()
   {
       /// <summary>
       /// Purpose                     : VARIOUS VALIDATIONS ON THE PAGE
       /// Created by                  : MUKESH KUMAR
       /// Created on                  : SEP 2012
       /// Modification History        : 
       /// Modification History        : Comments Added by MUKESH on 25-09-2012
       /// </summary>
       bool flag1 = false;
       bool flag = true;
       foreach (GridViewRow Grow in grd_AssignInsp.Rows)
       {
           CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
           if (chk.Checked == true)
           {
               flag1 = true;
           }
       }
       if (flag1 == true)
       {
           DateTimeFormatInfo format = new DateTimeFormatInfo();
           format.ShortDatePattern = "dd/MM/yyyy";

           string AppDate = txt_AppntDT.Text.ToString();
           string CurDate = DateTime.Today.ToString("dd/MM/yyyy");

           if (drp_Inspectors.SelectedIndex == 0)
           {
               flag = false;
               ER.Visible = true;
               lbl_ER.Text = "PLEASE SELECT INSPECTOR NAME FROM THE LIST";
           }
           string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + " " + drpAPfrom.SelectedValue;
           fromTm = Convert.ToDateTime(FromTime);

           string ToTime = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + " " + drpAPto.SelectedValue;
           toTm = Convert.ToDateTime(ToTime);

           if (txt_AppntDT.Text != "")
           {
               DateTime AppointDate = DateTime.Parse(AppDate, format);
               DateTime CurrentDate = DateTime.Parse(CurDate, format);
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
               flag = false;
               ER.Visible = true;
               lbl_ER.Text = "SELECT APPOINTMENT DATE";

           }

       }
       else
       {
           flag = false;
           ER.Visible = true;
           lbl_ER.Text = "SELECT ATLEAST ONE APPLICATION TO PROCESS";
       }
       return flag;
   }


   protected void btn_Submit_Click(object sender, EventArgs e)
   {
       /// <summary>
       /// Purpose                     : APPLICATION PROCESS : ASSIGNMENT OF INSPECTION OFFICER
       /// Created by                  : MUKESH KUMAR
       /// Created on                  : SEP 2012
       /// Modification History        : 
       /// Modification History        : Comments Added by MUKESH on 25-09-2012
       /// </summary>
       if (txt_AppntDT.Text == "")
       {
           ER.Visible = true;
           lbl_ER.Text = "Appointment Date Required";
           return;
       }

       if (txt_Remarks.Text == "")
       {
           ER.Visible = true;
           lbl_ER.Text = "Please Enter Remark";
           return;
       }

       if (drp_Inspectors.SelectedItem.Text == "-Select-")
       {
           ER.Visible = true;
           lbl_ER.Text = "Select Inspector";
           return;
       }

       SC_DIV.Visible = false;
       ER.Visible = false;
       FSSAI_OfficerClient client = new FSSAI_OfficerClient();
       FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       CommonFunctions CF = new CommonFunctions();
       try
       {
           if (ValidateForm())
           {
               int count = 0;
               bool flag = false;
               ER.Visible = false;
               lbl_ER.Text = "";
               foreach (GridViewRow Grow in grd_AssignInsp.Rows)
               {
                   CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
                   if (chk.Checked == true)
                   {
                       flag = true;
                       count++;
                   }
               }
               string Msg = "<table align=center width=70% cellpadding=1 cellspacing=1  border=thin border-color=#000000>";

               if (flag == true)
               {
                   string[] AppID = new string[count];

                   string AppicationIds = "";
                   string AppointmentDates = "";


                   string[] cfsLoc = new string[count];
                   int index = 0;
                   int cfsIndex = 0;
                   foreach (GridViewRow Grow in grd_AssignInsp.Rows)
                   {
                       CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
                       if (chk.Checked == true)
                       {
                           HiddenField hdnCID = (HiddenField)Grow.FindControl("hdnCHKnew");
                           HiddenField hdnCFS = (HiddenField)Grow.FindControl("hdnCFSLocNew");
                           HiddenField hdnAppntDt = (HiddenField)Grow.FindControl("hdnAppntDt");
                           AppID[index++] = hdnCID.Value.ToString();
                           AppicationIds = AppicationIds + hdnCID.Value.ToString() + ",";
                           AppointmentDates = AppointmentDates + hdnAppntDt.Value.ToString() + ",";
                           ViewState["ConsIds"] = AppicationIds;
                           cfsLoc[cfsIndex++] = hdnCFS.Value.ToString();


                       }
                   }
                   for (int j = 0; j < AppID.Length; j++)
                   {

                       Msg = Msg + "<tr><td>ApplicationID : " + AppID[j] + "</td></tr>";

                   }
                   Msg = Msg + "</table>";

                  

                   string FromTime1 = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + ":00 " + drpAPfrom.SelectedValue;
                   string ToTime1 = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + ":00 " + drpAPto.SelectedValue;

                   string AppDate = txt_AppntDT.Text.ToString();

                   DateTimeFormatInfo format1 = new DateTimeFormatInfo();
                   format1.ShortDatePattern = "dd-MM-yyyy";

                   string AppDatefrmTime = AppDate + " " + FromTime1;
                   string AppDateToTime = AppDate + " " + ToTime1;

                   AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
                   AppointmentToDate = DateTime.Parse(AppDateToTime, format1);

                   client.Open();
                   int k = 0;
                    for (int i = 0; i < AppID.Length; i++)
                   {

                       FSSAIProperty myProp = new FSSAIProperty();
                       myProp.Inspector = drp_Inspectors.SelectedValue.ToString();
                       myProp.ConsignmentID = AppID[i].ToString();
                       myProp.UpdatedBy = Session["AOID"].ToString();
                       myProp.AOID = Session["AOID"].ToString();
                       myProp.FromTime = FromTime1;
                       myProp.ToTime = ToTime1;
                       myProp.AppointmentTime = FromTime1 + ToTime1;
                       myProp.AppointmentDt = txt_AppntDT.Text.ToString();
                       myProp.Remarks = txt_Remarks.Text.Trim();
                       myProp.CfsLocation = cfsLoc[i].ToString();
                       myProp.QType = "9";
                      k = client.AssignAppointmentDtls(myProp, AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"));

                   }

                    client.Close();
         
                  
                  
                   //int k = client.InsertInspectionApointmntDtls(AppID, cfsLoc, drp_Inspectors.SelectedValue.ToString(), txt_AppntDT.Text, fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), txt_Remarks.Text, Session["AOID"].ToString(), AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"));
                  
                   
                   if (k == 100)
                   {
                       ER.Visible = true;
                       lbl_ER.Text = "ERROR OCCURRED : LAST ACTION WAS NOT COMPLETED, PLEASE TRY AGAIN LATER.";
                   }
                   else
                   {
                       BindUserDetailsForMailMsgToInsp(Msg, drp_Inspectors.SelectedValue.ToString());

                       //Added by vishwa sending Mail Confirmation to CHA

                       SendMailToCHA(AppicationIds, txt_AppntDT.Text.Trim(), fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), drp_Inspectors.SelectedValue.ToString(), AppointmentDates);

                       // Ends

                       BindApplications();
                       SC_DIV.Visible = true;
                       lbl_Success.Text = count.ToString() + " APPLICATIONS HAS BEEN ASSIGNED TO INSPECTING OFFICER ";
                       
                       txt_Remarks.Text = "";
                       drp_Inspectors.ClearSelection();
                       txt_AppntDT.Text = "";
                       drpHHFrom.ClearSelection();
                       drpMMfrom.ClearSelection();
                       drpAPfrom.ClearSelection();
                       drpHHto.ClearSelection();
                       drpMMto.ClearSelection();
                       drpAPto.ClearSelection();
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
           MassageST = Ex.Message + " On " + Ex.StackTrace;
           int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
           LGN.Close();
           ER.Visible = true;
           lbl_ER.Text = "ERROR OCCURRED : LAST ACTION WAS NOT COMPLETED, PLEASE TRY AGAIN LATER.";
       }
       finally
       {
           CF.WCFProxyHandlingContracts(ref client);
           CF.WCFProxyHandlingContracts(ref LGN);
       }



   }

   void SendMailToCHA(string ConsignmentIds, string date, string fromtime, string totime, string inspector, string AppointmentDates)
   {
       FSSAI_OfficerClient client = new FSSAI_OfficerClient();
       FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       SendMail mail = new SendMail();

       try
       {
           DataSet ds = new DataSet();
           client.Open();
           ds = client.BindUserDetailsForMailMsg(ConsignmentIds);
           client.Close();
           string[] Appts = AppointmentDates.Split(',');
           if (ds.Tables[0].Rows.Count > 0)
           {
               for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
               {

                   string text = "";
                   DateTimeFormatInfo format = new DateTimeFormatInfo();
                   format.ShortDatePattern = "dd-MM-yyyy";
                   DateTime AppointDate = DateTime.Parse(Appts[i].ToString(), format);
                   DateTime CurrentDate = DateTime.Parse(date, format);
                   if (AppointDate == CurrentDate)
                   {
                       text = "";
                   }
                   else
                   {
                       text = " </br> Please login on FICS for confirmation";
                   }
                   string MailMsg;
                   string MobileMsg = "An Inspection Officer has been appointed for Consignment Id " + ds.Tables[0].Rows[i]["APPID"].ToString() + " for CFS location " + ds.Tables[0].Rows[i]["CFSLoc"].ToString() + " with Date " + date + " & Time From " + fromtime + " to " + totime + "." + text;
                   // string MobileMsg = "INSPECTION OFFICER HAS BEEN ASSIGNED FOR APPLICATION ID " + ds.Tables[0].Rows[i]["APPID"].ToString() + " CFS LOCATION " + ds.Tables[0].Rows[i]["CFSLoc"].ToString() + " WITH DATE " + date + " AND TIME FROM " + fromtime + "TO " + totime + ". PLEASE LOGIN ON FICS FOR CONFIRMATION. PLEASE LOGIN ON FICS FOR MORE DETAILS.";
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



                   string MailSubject = "NOC Application - WCCB Import Clearance System";

                   if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Email"].ToString())))
                   {
                       int j = mail.Mail(ds.Tables[0].Rows[i]["Email"].ToString(), MailSubject, MailMsg);
                   }

                   if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Mobile"].ToString())))
                   {
                       int k = mail.SendSMS(ds.Tables[0].Rows[i]["Mobile"].ToString(), MobileMsg);
                   }



               }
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


       }


   }


   protected void btnSearch_Click(object sender, EventArgs e)
   {
     
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "12";
            myProp.AOID = txtSrchAppID.Text.Trim();
            client.Open();
            DataSet ds = client.GetAppointmentRequests(myProp);
            client.Close();
            grd_AssignInsp.DataSource = ds.Tables[0];
            grd_AssignInsp.DataBind();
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

   protected void btnViewAll_Click(object sender, EventArgs e)
   {
       BindApplications();
       ResetSearch();
   }

   void ResetSearch()
   {
       txtSrchAppID.Text = "";
   }

   
}