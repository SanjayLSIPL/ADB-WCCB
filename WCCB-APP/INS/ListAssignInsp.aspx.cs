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
using CHA;

public partial class AO_ListAssignInsp : System.Web.UI.Page
{
    static int dir;
    DateTime fromTm;
    DateTime toTm;
    string MassageST;
    DateTime AppointmentFrmDate;
    DateTime AppointmentToDate;
    string IMP_email = "";

    string consignmentID = "", SourceC = "", FromDate = "", Todate = "", BOES = "", IECODES = "", BOEFdate = "", BOEToDate = "";
    protected void Page_Load(object sender, EventArgs e)
    {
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
            BindApplications();
            dir = 1;
            if (!string.IsNullOrEmpty(Convert.ToString(Request["values"])))
            {

                Sucessmsg();
            }
        }

    }
    void BindApplications()
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS FOR ASSIGNMENT OF INSPECTION OFFICER.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindAppListForAppointinInspOfficer(Session["InspOfficerID"].ToString());
            client.Close();
            if (ds.Tables.Count > 0) // created by nandan rai(05/08/2015) add only if condition  if (ds.Tables.Count>0)
            {
                grd_AssignInsp.DataSource = ds.Tables[0];
                grd_AssignInsp.DataBind();
                // drp_Inspectors.DataSource = ds.Tables[1];
                  Session["PortList"] = ds.Tables[1];

                ddlPortName.DataSource = ds.Tables[1];
                ddlPortName.DataTextField = "port_name";
                ddlPortName.DataValueField = "port_id";
                ddlPortName.DataBind();
                ddlPortName.Items.Insert(0, new ListItem("Select", "0"));

                //drp_Inspectors.DataTextField = ds.Tables[1].Columns["INS"].ToString();
                //drp_Inspectors.DataValueField = ds.Tables[1].Columns["INID"].ToString();
                //drp_Inspectors.DataBind();
                drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));

                drpSrchSourceCountry.DataSource = ds.Tables[3];
                drpSrchSourceCountry.DataTextField = "Country_Name";
                drpSrchSourceCountry.DataValueField = "Country_Code";
                drpSrchSourceCountry.DataBind();
                drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Row_Process.Visible = true;
                }
                else
                {
                    Row_Process.Visible = false;
                }
            }// end nandan 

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
        /// <summary>
        /// Purpose                     : REDIRECTION TO NEXT PAGE OF THE LIST
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        grd_AssignInsp.PageIndex = e.NewPageIndex;
        BindApplications();
    }
    protected void lnk_Process_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : REDIRECTION TO INDIVIDUAL APPLICATION ASSIGNMENT TO INSPECTION OFFICER
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnCID = (HiddenField)row.FindControl("hdnAppIDL");
        HiddenField hdnCfs = (HiddenField)row.FindControl("hdnCFSLoc");
        Session["CID_A"] = hdnCID.Value.ToString();
        Session["cfsLoc"] = hdnCfs.Value;

        Response.Redirect("AssignInsp.aspx");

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

        }

        if (txt_Remarks.Text == "")
        {
            ER.Visible = true;
            lbl_ER.Text = "Please Enter Remark";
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

                    string[] cfsLoc = new string[count];
                    int index = 0;
                    int cfsIndex = 0;
                    foreach (GridViewRow Grow in grd_AssignInsp.Rows)
                    {
                        CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
                        if (chk.Checked == true)
                        {
                            HiddenField hdnCID = (HiddenField)Grow.FindControl("hdnCHK");
                            HiddenField hdnCFS = (HiddenField)Grow.FindControl("hdnCFSLoc");
                            AppID[index++] = hdnCID.Value.ToString();
                            AppicationIds = AppicationIds + hdnCID.Value.ToString() + ",";
                            cfsLoc[cfsIndex++] = hdnCFS.Value.ToString();


                        }
                    }
                    for (int j = 0; j < AppID.Length; j++)
                    {

                        Msg = Msg + "<tr><td>ApplicationID : " + AppID[j] + "</td></tr>";

                    }
                    Msg = Msg + "</table>";

                    //FSSAIProperty fssaiObj = new FSSAIProperty();


                    //string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + " " + drpAPfrom.SelectedValue;
                    //fromTm = Convert.ToDateTime(FromTime);

                    //string ToTime = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + " " + drpAPto.SelectedValue;
                    //toTm = Convert.ToDateTime(ToTime);

                    // string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + ":" + drpAPfrom.SelectedValue;
                    // string ToTime = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + ":" + drpAPto.SelectedValue;

                    string FromTime1 = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + ":00 " + drpAPfrom.SelectedValue;
                    string ToTime1 = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + ":00 " + drpAPto.SelectedValue;

                    string AppDate = txt_AppntDT.Text.ToString();

                    DateTimeFormatInfo format1 = new DateTimeFormatInfo();
                    format1.ShortDatePattern = "dd-MM-yyyy";

                    string AppDatefrmTime = AppDate + " " + FromTime1;
                    string AppDateToTime = AppDate + " " + ToTime1;

                    AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
                    AppointmentToDate = DateTime.Parse(AppDateToTime, format1);

                    //client.Open();
                    //rtnVal = client.AssignAppntRqstByInsp(myProp, AppointmentFrmDate.ToString("dd-MM-yyyy HH:mm:ss"), AppointmentToDate.ToString("dd-MM-yyyy HH:mm:ss"));
                    client.Open();
                    //int k = client.UpdateBulkAppForAppointInspOfficer(AppID, drp_Inspectors.SelectedValue.ToString(), txt_AppntDT.Text, fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), txt_Remarks.Text);
                    int k = client.InsertInspectionApointmntDtls(AppID, cfsLoc, drp_Inspectors.SelectedValue.ToString(), txt_AppntDT.Text, fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), txt_Remarks.Text, Session["InspOfficerID"].ToString(), AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"),ddlPortName.SelectedValue.ToString());
                    Session["InsName"] = drp_Inspectors.SelectedItem.Text;
                    client.Close();
                    if (k == 100)
                    {
                        ER.Visible = true;
                        lbl_ER.Text = "ERROR OCCURRED : LAST ACTION WAS NOT COMPLETED, PLEASE TRY AGAIN LATER.";
                    }
                    else
                    {
                        BindUserDetailsForMailMsg(Msg, drp_Inspectors.SelectedValue.ToString());

                        //Added by vishwa sending Mail Confirmation to CHA

                        SendMailToCHA(AppicationIds, txt_AppntDT.Text.Trim(), fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), drp_Inspectors.SelectedValue.ToString());

                        // Ends

                        BindApplications();
                        SC_DIV.Visible = true;
                        lbl_Success.Text = count.ToString() + " APPLICATIONS HAS BEEN ASSIGNED TO INSPECTING OFFICER : " + Session["InsName"].ToString().ToUpper();
                        Session.Remove("InsName");
                        txt_Remarks.Text = "";
                        //***********Added By Jitendra as on 05.05.2015***************//
                        Session["SucessMsg"] = lbl_Success.Text;
                        Response.Redirect("ListAssignInsp.aspx?values=" + 1);
                        //**************End*******************************************//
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
            if (ddlPortName.SelectedIndex == 0)
            {
                flag = false;
                ER.Visible = true;
                lbl_ER.Text = "PLEASE SELECT PORT NAME FROM THE LIST";
            }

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
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("MyHome.aspx");
    }

    void BindUserDetailsForMailMsg(string Msg, string InsID)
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
            lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY WCCB Import Clearance System SUPPORT TEAM ABOUT THIS ERROR";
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

    protected void lnk_deadApp_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        HiddenField hdnApp = (HiddenField)lnk.FindControl("hdnAppIDL");
        string Chk = "2";
        string App_status = "D";
        string Appinactive_status = "64";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["InspOfficerID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            BindApplications();
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS FOR ASSIGNMENT OF INSPECTION OFFICER (After search).
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by Bhanu on OCT 2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        if (txtSrchAppID.Text == "" || txtSrchAppID.Text == "ICA2012110000XXXX")
        {
            consignmentID = "";
        }
        else
        {
            consignmentID = txtSrchAppID.Text;
        }

        if (txtSrchFDate.Text == "" || txtSrchFDate.Text == "DD/MM/YYYY")
        {
            FromDate = "";
        }
        else
        {
            FromDate = txtSrchFDate.Text;
        }

        if (txtSrchTDate.Text == "" || txtSrchTDate.Text == "DD/MM/YYYY")
        {
            Todate = "";
        }

        else
        {
            Todate = txtSrchTDate.Text;
        }
        if (drpSrchSourceCountry.SelectedValue.ToString() == "0")
        {
            SourceC = "";
        }
        else
        {
            SourceC = drpSrchSourceCountry.SelectedValue.ToString();
        }

        if (txtBOES.Text == "6788XXX")
        {
            BOES = "";
        }
        else
        {
            BOES = txtBOES.Text;
        }

        if (txtIECODS.Text == "0306001XXX")
        {
            IECODES = "";
        }
        else
        {
            IECODES = txtIECODS.Text;
        }
        if (txtBOEFrmDate.Text == "DD/MM/YYYY")
        {
            BOEFdate = "";
        }
        else
        {
            BOEFdate = txtBOEFrmDate.Text;
        }
        if (txtBOEToDate.Text == "DD/MM/YYYY")
        {
            BOEToDate = "";
        }
        else
        {
            BOEToDate = txtBOEToDate.Text;
        }

        try
        {
            client.Open();
            DataSet ds = client.SearchApplistForAppointinInspOfficer(Session["InspOfficerID"].ToString(), consignmentID, SourceC, BOES, IECODES, BOEFdate, BOEToDate, FromDate, Todate);
            client.Close();
            grd_AssignInsp.DataSource = ds.Tables[0];
            grd_AssignInsp.DataBind();
            drp_Inspectors.DataSource = ds.Tables[1];
            Session["InsList"] = ds.Tables[1];
            drp_Inspectors.DataTextField = ds.Tables[1].Columns["INS"].ToString();
            drp_Inspectors.DataValueField = ds.Tables[1].Columns["INID"].ToString();
            drp_Inspectors.DataBind();
            drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));

            if (ds.Tables[0].Rows.Count > 0)
            {
                Row_Process.Visible = true;
            }
            else
            {
                Row_Process.Visible = false;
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

    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindApplications();
        ResetSearch();
    }

    void ResetSearch()
    {
        txtSrchAppID.Text = "";
        txtBOEFrmDate.Text = "";
        txtBOEToDate.Text = "";
        txtBOES.Text = "";
        txtIECODS.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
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

    // Method added by vishwa Sending Mail  to CHA

    void SendMailToCHA(string ConsignmentIds, string date, string fromtime, string totime, string inspector)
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
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string MailMsg;
                    string MobileMsg = "An Inspection Officer has been appointed for Consignment Id " + ds.Tables[0].Rows[i]["APPID"].ToString() + " for CFS location " + ds.Tables[0].Rows[i]["CFSLoc"].ToString() + " with Date " + date + " & Time From " + fromtime + " to " + totime + ".<br/> "
                        //+"You need to acknowledge the appointment immediately to initiate the inspection process.<br>Login to WCCB and go to Menu Option: Appointment(s) & Payment(s)->Acknowledge Appointments"
                        ;
                    // string MobileMsg = "INSPECTION OFFICER HAS BEEN ASSIGNED FOR APPLICATION ID " + ds.Tables[0].Rows[i]["APPID"].ToString() + " CFS LOCATION " + ds.Tables[0].Rows[i]["CFSLoc"].ToString() + " WITH DATE " + date + " AND TIME FROM " + fromtime + "TO " + totime + ". PLEASE LOGIN ON FICS FOR CONFIRMATION. PLEASE LOGIN ON FICS FOR MORE DETAILS.";
                    MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                    MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                    MailMsg = MailMsg + "</table>";
                    MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                    MailMsg = MailMsg + "<br/><a href=http://indialog-pga.commerce.gov.in/wccb/Home.aspx>Click here to login</a>";
                    MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> WCCB Support Team ";
                    MailMsg = MailMsg + "<br/>-----------------------";
                    MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                    MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                    MailMsg = MailMsg + "</font>";



                    string MailSubject = "NOC Application - WCCB Import Clearance System";
                    //********************Added By Jitendra as on 13.04.2015**************************//
                    IMP_email = bind_IMPEmailID(ds.Tables[0].Rows[i]["APPID"].ToString());
                    IMP_email = ds.Tables[0].Rows[i]["Email"].ToString() + "," + IMP_email;
                    //**********************************End********************************************//
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Email"].ToString())))
                    {
                        //int j = mail.Mail(ds.Tables[0].Rows[i]["Email"].ToString(), MailSubject, MailMsg);
                        int j = mail.Mail(IMP_email, MailSubject, MailMsg);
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
    //******************Added by jitendra as on 13.04.2015******************************//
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
    //***********Added By Jitendra as on 05.05.2015***************//
    void Sucessmsg()
    {

        SC_DIV.Visible = true;
        lbl_Success.Text = Session["SucessMsg"].ToString();
        // btn_Submit.Enabled = false;
    }
    //*****************End**************************************//


    protected void ddlPortName_SelectedIndexChanged(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        client.Open();
        DataSet ds = client.BindPortName(ddlPortName.SelectedValue.ToString());
        client.Close();
        if (ds.Tables.Count > 0) // created by nandan rai(05/08/2015) add only if condition  if (ds.Tables.Count>0)
        {
            Session["InsList"] = ds.Tables[0];
            drp_Inspectors.DataSource = ds.Tables[0];
            drp_Inspectors.DataTextField = "INS";
            drp_Inspectors.DataValueField = "INID";
            drp_Inspectors.DataBind();
            drp_Inspectors.Items.Insert(0, new ListItem("Select", "0"));

        }

    }

}
