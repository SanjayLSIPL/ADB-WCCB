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

public partial class AO_ViApptStatus : System.Web.UI.Page
{
    static int dir;
    DateTime fromTm;
    DateTime toTm;
    string MassageST;
    string ConID = "", SCountry = "", AppliedBy = "", CFSLocation = "";
    //string consignmentID, SourceC, FromDate, Todate, BOES, IECODES, BOEFdate, BOEToDate = string.Empty;
    static bool Sflag;
    string IMP_email = "";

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
        /// Purpose                     : BIND NEW APPOINTMENT REQUEST APPLICATIONS FOR ASSIGNMENT OF INSPECTION OFFICER.
        /// Created by                  : SAROJ
        /// Created on                  : DEC 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by SAROJ on 14-12-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "1";
            myProp.AOID = Session["AOID"].ToString();
            client.Open();
            //DataSet ds = client.BindAppListForAppointinInspOfficer(Session["AOID"].ToString(), consignmentID, SourceC, FromDate, Todate);
            DataSet ds = client.GetAppointmentRequests(myProp);
            client.Close();
            grd_AssignInsp.DataSource = ds.Tables[0];
            grd_AssignInsp.DataBind();
            //drp_Inspectors.DataSource = ds.Tables[1];
            //Session["InsList"] = ds.Tables[1];
            //drp_Inspectors.DataTextField = ds.Tables[1].Columns["INS"].ToString();
            //drp_Inspectors.DataValueField = ds.Tables[1].Columns["INID"].ToString();
            //drp_Inspectors.DataBind();
            //drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));

            drpSrchSourceCountry.DataSource = ds.Tables[3];
            drpSrchSourceCountry.DataTextField = "Country_Name";
            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));

            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    Row_Process.Visible = true;
            //}
            //else
            //{
            //    Row_Process.Visible = false;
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

        if (Sflag == true)
        {
            BindApplications();
        }
        else
        {
            search();
        }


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
    //protected void btn_Submit_Click(object sender, EventArgs e)
    //{
    //    /// <summary>
    //    /// Purpose                     : APPLICATION PROCESS : ASSIGNMENT OF INSPECTION OFFICER
    //    /// Created by                  : MUKESH KUMAR
    //    /// Created on                  : SEP 2012
    //    /// Modification History        : 
    //    /// Modification History        : Comments Added by MUKESH on 25-09-2012
    //    /// </summary>
    //    FSSAI_OfficerClient client = new FSSAI_OfficerClient();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    CommonFunctions CF = new CommonFunctions();
    //    try
    //    {
    //        if (ValidateForm())
    //        {
    //            int count = 0;
    //            bool flag = false;
    //            //ER.Visible = false;
    //            //lbl_ER.Text = "";
    //            foreach (GridViewRow Grow in grd_AssignInsp.Rows)
    //            {
    //                CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
    //                if (chk.Checked == true)
    //                {
    //                    flag = true;
    //                    count++;
    //                }
    //            }
    //            string Msg = "<table align=center width=70% cellpadding=1 cellspacing=1  border=thin border-color=#000000>";

    //            if (flag == true)
    //            {
    //                string[] AppID = new string[count];
    //                string[] cfsLoc = new string[count];
    //                int index = 0;
    //                int cfsIndex = 0;
    //                foreach (GridViewRow Grow in grd_AssignInsp.Rows)
    //                {
    //                    CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
    //                    if (chk.Checked == true)
    //                    {
    //                        HiddenField hdnCID = (HiddenField)Grow.FindControl("hdnCHK");
    //                        HiddenField hdnCFS = (HiddenField)Grow.FindControl("hdnCFSLoc");
    //                        AppID[index++] = hdnCID.Value.ToString();
    //                        cfsLoc[cfsIndex++] = hdnCFS.Value.ToString();


    //                    }
    //                }
    //                for (int j = 0; j < AppID.Length; j++)
    //                {

    //                    Msg = Msg + "<tr><td>ApplicationID : " + AppID[j] + "</td></tr>";

    //                }
    //                Msg = Msg + "</table>";

    //                //FSSAIProperty fssaiObj = new FSSAIProperty();

    //                client.Open();
    //                //int k = client.UpdateBulkAppForAppointInspOfficer(AppID, drp_Inspectors.SelectedValue.ToString(), txt_AppntDT.Text, fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), txt_Remarks.Text);
    //                int k = client.UpdateMultiInspectionApointmntDtls(AppID, drp_Inspectors.SelectedValue.ToString(), txt_AppntDT.Text.Trim(), fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), txt_Remarks.Text, Session["AOID"].ToString());
    //                Session["InsName"] = drp_Inspectors.SelectedItem.Text;
    //                client.Close();
    //                if (k == 100)
    //                {
    //                   // ER.Visible = true;
    //                    lbl_ER.Text = "ERROR OCCURRED : LAST ACTION WAS NOT COMPLETED, PLEASE TRY AGAIN LATER.";
    //                }
    //                else
    //                {
    //                    BindUserDetailsForMailMsg(Msg, drp_Inspectors.SelectedValue.ToString());
    //                    BindApplications();
    //                    SC_DIV.Visible = true;
    //                    lbl_Success.Text = count.ToString() + " APPLICATIONS HAS BEEN ASSIGNED TO INSPECTING OFFICER : " + Session["InsName"].ToString().ToUpper();
    //                    Session.Remove("InsName");

    //                }
    //            }

    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string ssn = Session["USERTYPE"].ToString();
    //        LGN.Open();
    //        MassageST = Ex.Message + " On " + Ex.StackTrace;
    //        int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
    //        LGN.Close();
    //        ER.Visible = true;
    //        lbl_ER.Text = "ERROR OCCURRED : LAST ACTION WAS NOT COMPLETED, PLEASE TRY AGAIN LATER.";
    //    }
    //    finally
    //    {
    //        CF.WCFProxyHandlingContracts(ref client);
    //        CF.WCFProxyHandlingContracts(ref LGN);
    //    }



    //}
    bool ValidateForm()
    {
        //    /// <summary>
        //    /// Purpose                     : VARIOUS VALIDATIONS ON THE PAGE
        //    /// Created by                  : MUKESH KUMAR
        //    /// Created on                  : SEP 2012
        //    /// Modification History        : 
        //    /// Modification History        : Comments Added by MUKESH on 25-09-2012
        //    /// </summary>
        //    bool flag1 = false;
        //    bool flag = true;
        //    foreach (GridViewRow Grow in grd_AssignInsp.Rows)
        //    {
        //        CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
        //        if (chk.Checked == true)
        //        {
        //            flag1 = true;
        //        }
        //    }
        //    if (flag1 == true)
        //    {
        //        DateTimeFormatInfo format = new DateTimeFormatInfo();
        //        format.ShortDatePattern = "dd/MM/yyyy";

        //        string AppDate = txt_AppntDT.Text.ToString();
        //        string CurDate = DateTime.Today.ToString("dd/MM/yyyy");

        //        if (drp_Inspectors.SelectedIndex == 0)
        //        {
        //            flag = false;
        //            ER.Visible = true;
        //            lbl_ER.Text = "PLEASE SELECT INSPECTOR NAME FROM THE LIST";
        //        }
        //        string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + " " + drpAPfrom.SelectedValue;
        //        fromTm = Convert.ToDateTime(FromTime);

        //        string ToTime = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + " " + drpAPto.SelectedValue;
        //        toTm = Convert.ToDateTime(ToTime);

        //        if (txt_AppntDT.Text != "")
        //        {
        //            DateTime AppointDate = DateTime.Parse(AppDate, format);
        //            DateTime CurrentDate = DateTime.Parse(CurDate, format);
        //            if (AppointDate == CurrentDate)
        //            {
        //                if (fromTm.TimeOfDay > toTm.TimeOfDay)
        //                {
        //                    flag = false;
        //                    ER.Visible = true;
        //                    lbl_ER.Text = "APPONTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
        //                }
        //                else if (fromTm.TimeOfDay == toTm.TimeOfDay)
        //                {
        //                    flag = false;
        //                    ER.Visible = true;
        //                    lbl_ER.Text = "APPONTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
        //                }
        //                else if ((fromTm.TimeOfDay < DateTime.Now.TimeOfDay) || toTm.TimeOfDay < DateTime.Now.TimeOfDay)
        //                {
        //                    flag = false;
        //                    ER.Visible = true;
        //                    lbl_ER.Text = "APPONTMENT 'FROM TIME' AND 'TO TIME' CAN NOT BE EARLIER THAN CURRENT TIME";
        //                }

        //            }
        //            else if (AppointDate > CurrentDate)
        //            {
        //                if (fromTm.TimeOfDay > toTm.TimeOfDay)
        //                {
        //                    flag = false;
        //                    ER.Visible = true;
        //                    lbl_ER.Text = "APPONTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
        //                }
        //                else if (fromTm.TimeOfDay == toTm.TimeOfDay)
        //                {
        //                    flag = false;
        //                    ER.Visible = true;
        //                    lbl_ER.Text = "APPONTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
        //                }
        //            }
        //            else if (AppointDate < CurrentDate)
        //            {
        //                flag = false;
        //                ER.Visible = true;
        //                lbl_ER.Text = "APPONTMENT DATE CAN NOT BE EARLIER THAN CURRENT DATE";
        //            }
        //        }
        //        else
        //        {
        //            ER.Visible = true;
        //            lbl_ER.Text = "SELECT APPOINTMENT DATE";
        //        }

        //    }
        //    else
        //    {
        //        flag = false;
        //        ER.Visible = true;
        //        lbl_ER.Text = "SELECT ATLEAST ONE APPLICATION TO PROCESS";
        //    }
        //    return flag;
        return false;
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        txtRequestRemark.Text = "";
        txtReqestAppntDt.Text = "";
        //Response.Redirect("MyHome.aspx");
    }
    //void BindUserDetailsForMailMsg(string Msg, string InsID)
    //{
    //    /// <summary>
    //    /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
    //    /// Created by                  : MUKESH KUMAR
    //    /// Created on                  : OCT 2012
    //    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
    //    /// Modification History        : Comments Added by Bhanu on OCT 2012
    //    /// </summary>
    //    FSSAI_OfficerClient client = new FSSAI_OfficerClient();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    CommonFunctions CF = new CommonFunctions();
    //    DataSet DSUserDetails = new DataSet();
    //    SendMail mail = new SendMail();

    //    try
    //    {
    //        client.Open();
    //        DSUserDetails = client.GetUserDetailsForINSMailMsg(InsID);
    //        client.Close();
    //        string aa = mail.SendMailMsgForApplicationINS(DSUserDetails.Tables[0].Rows[0]["NAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
    //    }
    //    catch (Exception Ex)
    //    {
    //        ER.Visible = true;
    //        lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string ssn = Session["USERTYPE"].ToString();
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
    //        LGN.Close();


    //    }
    //    finally
    //    {
    //        CF.WCFProxyHandlingContracts(ref client);
    //        CF.WCFProxyHandlingContracts(ref LGN);
    //        DSUserDetails.Dispose();
    //        DSUserDetails = null;

    //    }
    //}
    protected void lnk_deadApp_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        HiddenField hdnApp = (HiddenField)lnk.FindControl("hdnAppIDL");
        string Chk = "2";
        string App_status = "D";
        string Appinactive_status = "66";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["AOID"].ToString(), Chk, App_status, Appinactive_status);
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
    protected void lnkApprove_Click(object sender, EventArgs e)
    {
        btnAssign.Enabled = true;
        tabColHeading.InnerText = "Approve New Appointment Date and time  for Visual Inspection Requested by User";
        btnAssign.Text = "APPROVE";
        txtReqestAppntDt.Enabled = false;
        divAppntMsg.Visible = false;
        btnAssign.Visible = true;
        LinkButton linkAppointment = (LinkButton)sender;
        HiddenField hdnConsignmntId = (HiddenField)linkAppointment.FindControl("hdnCHK");
        HiddenField hdnCfs = (HiddenField)linkAppointment.FindControl("hdnCFSLoc");
        Session["ConsignmentID"] = hdnConsignmntId.Value;//Line Added by Manjur
        ViewState["CfsLoc"] = hdnCfs.Value;
        string qType = "2";
        BindAppointmentDetails(hdnConsignmntId.Value, qType, hdnCfs.Value);
        MPE1.Show();

    }
    protected void lnkNewAppDt_Click(object sender, EventArgs e)
    {

        txtReqestAppntDt.Enabled = true;
        txtReqestAppntDt.Text = "";
        divAppntMsg.Visible = false;
        btnAssign.Visible = true;
        btnAssign.Enabled = true;
        tabColHeading.InnerText = "Assign New Appointment Date and time  for Visual Inspection";
        btnAssign.Text = "ASSIGN";
        LinkButton linkAppointment = (LinkButton)sender;
        HiddenField hdnConsignmntId = (HiddenField)linkAppointment.FindControl("hdnCHK");
        Label lblCFSNewAppnt = (Label)linkAppointment.FindControl("lblCFSNewAppnt");
        Session["ConsignmentID"] = hdnConsignmntId.Value;//Line Added by Manjur
        ViewState["CfsLoc"] = lblCFSNewAppnt.Text;
        string qType = "2";
        BindAppointmentDetails(hdnConsignmntId.Value, qType, lblCFSNewAppnt.Text);
        gridAppointmentDtls.Visible = false;
        gridNewAppointment.Visible = true;
        MPE1.Show();



    }
    protected void linkViewAppntment_Click(object sender, EventArgs e)
    {

        tabColHeading.InnerText = "Appointment Details";
        LinkButton linkAppointment = (LinkButton)sender;
        //Label lblConsignmentId = (Label)linkAppointment.FindControl("lbl_CID");
        HiddenField hdnConsignmntId = (HiddenField)linkAppointment.FindControl("hdnCHK");
        HiddenField hdnCFSLoc = (HiddenField)linkAppointment.FindControl("hdnCFSLoc");
        Session["ConsignmentID"] = hdnConsignmntId.Value;//Line Added by Manjur
        string qType = "4";
        BindAppointmentDetails(hdnConsignmntId.Value, qType, hdnCFSLoc.Value);
        MPE1.Show();
        // Session["ConId"] = hdnConsignmntId.Value;

    }
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        txtRequestRemark.Text = "";
        txtReqestAppntDt.Text = "";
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
            string newAppDate = hdnNewAppDt.Value.ToString();
            string CurDate = DateTime.Today.ToString("dd/MM/yyyy");
            DateTime newAppointDate = DateTime.Parse(newAppDate, format);
            DateTime CurrentDate = DateTime.Parse(CurDate, format);


            if (hdnAcknowledged.Value == "Y")
            {

                lblAppointmntStatus.Text = "Acknowledged";
                linkApprove.Visible = false;
                linkView.Visible = true;
                linkNewAppointment.Visible = false;


            }
            if (hdnNewRequest.Value == "Y")
            {


                lblAppointmntStatus.Text = "New Appointment Requested";
                linkApprove.Visible = true;
                linkView.Visible = true;
                linkNewAppointment.Visible = true;
                if (CurrentDate > newAppointDate)
                {

                    linkApprove.Visible = false;

                }


            }
            //else if(hdnNewRequest.Value==""||hdnNewRequest.Value=="N")
            //{

            //    lblAppointmntStatus.Text = "Pending";
            //    linkApprove.Visible = false;
            //    linkView.Visible = true;
            //    linkNewAppointment.Visible = false;

            //}

        }
    }
    private void BindAppointmentDetails(string consignmntId, string qType, string CFSLocation)
    {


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
                        txtReqestAppntDt.Text = ds.Tables[0].Rows[0]["showAppntDt"].ToString();

                    }

                    else
                    {

                        txtReqestAppntDt.Text = "";
                    }

                    hdnAppointmntDt.Value = ds.Tables[0].Rows[0]["showAppntDt"].ToString();
                    hdnConsignmentId.Value = ds.Tables[0].Rows[0]["ConsignmentID"].ToString();
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        drpInspector.DataSource = ds.Tables[1];
                        drpInspector.DataTextField = "INS";
                        drpInspector.DataValueField = "INID";
                        drpInspector.DataBind();
                        drpInspector.Items.Insert(0, new ListItem("-Select-"));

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
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }
    //protected void txtReqestAppntDt_Textchanged(Object sender, EventArgs e)
    //{
    //    if (txtReqestAppntDt.Text != hdnAppointmntDt.Value)
    //    {

    //        btnAssign.Text = "ASSIGN";
    //        tabColHeading.InnerText = "Assign New Appointment Date and time  for Visual Inspection";
    //        MPE1.Show();

    //    }
    //    else
    //    {
    //        btnAssign.Text = "APPROVE";
    //        tabColHeading.InnerText = "Approve Appointment Date and time  for Visual Inspection";
    //        MPE1.Show();


    //    }
    //    //textbox1.text = txtsubject.Text.Length.totring();

    //}
    protected void btnAssign_Click(object sender, EventArgs e)
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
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
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            string todayDt = DateTime.Today.ToString("dd/MM/yyyy");

            DateTimeFormatInfo format1 = new DateTimeFormatInfo();
            format1.ShortDatePattern = "dd-MM-yyyy";


            DateTime CurrentDate = DateTime.Parse(todayDt, format);
            DateTime discNewDt = DateTime.Parse(txtReqestAppntDt.Text.Trim(), format);
            //DateTime discFixDt = DateTime.Today;
        //****************Changed By Jitendra as on 16.06.2015*****************************************//
            if (txtReqestAppntDt.Text != "")
            {
                string FrmTime = drpRqstHHFrom.SelectedValue + ":" + drpRqstMinFrom.SelectedValue + " " + drpRqstAMFrom.SelectedValue;
                fromTm = Convert.ToDateTime(FrmTime);

                string TO_Time = drpRqstHHTo.SelectedValue + ":" + drpRqstMinTo.SelectedValue + " " + drpRqstAMTo.SelectedValue;
                toTm = Convert.ToDateTime(TO_Time);
                if (discNewDt == CurrentDate)
                {
                    if (fromTm.TimeOfDay > toTm.TimeOfDay)
                    {
                        divAppntMsg.Visible = true;
                        divAppntMsg.InnerHtml = "APPOINTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
                        divAppntMsg.Style.Add("background-Color", "#FFCCFF");
                        divAppntMsg.Style.Add("border", "1px solid #FF3399");
                        MPE1.Show();
                        return;
                       
                    }
                    else if (fromTm.TimeOfDay == toTm.TimeOfDay)
                    {
                        divAppntMsg.Visible = true;
                        divAppntMsg.InnerHtml = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                        divAppntMsg.Style.Add("background-Color", "#FFCCFF");
                        divAppntMsg.Style.Add("border", "1px solid #FF3399");
                        MPE1.Show();
                        return;
                      
                    }
                    else if ((fromTm.TimeOfDay < DateTime.Now.TimeOfDay) || toTm.TimeOfDay < DateTime.Now.TimeOfDay)
                    {
                        divAppntMsg.Visible = true;
                        divAppntMsg.InnerHtml = "APPOINTMENT 'FROM TIME' AND 'TO TIME' CAN NOT BE EARLIER THAN CURRENT TIME";
                        divAppntMsg.Style.Add("background-Color", "#FFCCFF");
                        divAppntMsg.Style.Add("border", "1px solid #FF3399");
                        MPE1.Show();
                        return;
                        
                    }

                    //divAppntMsg.Visible = true;
                    //divAppntMsg.InnerHtml = "Appointment Date Cannot Before than Todays Date";
                    //divAppntMsg.Style.Add("background-Color", "#FFCCFF");
                    //divAppntMsg.Style.Add("border", "1px solid #FF3399");
                    //MPE1.Show();
                    //return;
                }
                else if (discNewDt > CurrentDate)
                {
                    if (fromTm.TimeOfDay > toTm.TimeOfDay)
                    {
                        divAppntMsg.Visible = true;
                        divAppntMsg.InnerHtml = "APPOINTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
                        divAppntMsg.Style.Add("background-Color", "#FFCCFF");
                        divAppntMsg.Style.Add("border", "1px solid #FF3399");
                        MPE1.Show();
                        return;

                    }
                    else if (fromTm.TimeOfDay == toTm.TimeOfDay)
                    {
                        divAppntMsg.Visible = true;
                        divAppntMsg.InnerHtml = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                        divAppntMsg.Style.Add("background-Color", "#FFCCFF");
                        divAppntMsg.Style.Add("border", "1px solid #FF3399");
                        MPE1.Show();
                        return;

                    }
                }
                else if (discNewDt < CurrentDate)
                {
                    divAppntMsg.Visible = true;
                    divAppntMsg.InnerHtml = "APPOINTMENT DATE CAN NOT BE EARLIER THAN CURRENT DATE";
                    divAppntMsg.Style.Add("background-Color", "#FFCCFF");
                    divAppntMsg.Style.Add("border", "1px solid #FF3399");
                    MPE1.Show();
                    return;
                }
 
            }
                //************************End********************************************//
         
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
            //*******************Modified by jitendra as on 06.05.2015*************************************//
            string FromTime = drpRqstHHFrom.SelectedValue + ":" + drpRqstMinFrom.SelectedValue + ":00 ";
            string ToTime = drpRqstHHTo.SelectedValue + ":" + drpRqstMinTo.SelectedValue + ":00 ";
            //*******************************End************************************************************//
            string FromTime1 = drpRqstHHFrom.SelectedValue + ":" + drpRqstMinFrom.SelectedValue + ":00 " + drpRqstAMFrom.SelectedValue;
            string ToTime1 = drpRqstHHTo.SelectedValue + ":" + drpRqstMinTo.SelectedValue + ":00 " + drpRqstAMTo.SelectedValue;

            FSSAIProperty myProp = new FSSAIProperty();
            myProp.Inspector = drpInspector.Text;
            myProp.ConsignmentID = hdnConsignmentId.Value;
            myProp.UpdatedBy = Session["AOID"].ToString();
            myProp.AOID = Session["AOID"].ToString();
            myProp.FromTime = FromTime;
            myProp.ToTime = ToTime;
            myProp.AppointmentTime = FromTime + ToTime;
            myProp.AppointmentDt = txtReqestAppntDt.Text.Trim();
            myProp.Remarks = txtRequestRemark.Text.Trim();
            myProp.CfsLocation = ViewState["CfsLoc"].ToString();



            string AppDate = txtReqestAppntDt.Text.Trim().ToString();

            string AppDatefrmTime = AppDate + " " + FromTime1;
            string AppDateToTime = AppDate + " " + ToTime1;

            AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
            AppointmentToDate = DateTime.Parse(AppDateToTime, format1);


            if (btnAssign.Text == "ASSIGN")
            {
                myProp.QType = "1";
                client.Open();
                rtnVal = client.AssignAppointmentDtls(myProp, AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"));
                client.Close();
                if (rtnVal == 1)
                {
                   //divAssignMsg.Visible = true;
                    divAppntMsg.Visible = true;
                    divAppntMsg.InnerHtml = "New Appointment Assigned Successfully" + " To" + " " + drpInspector.SelectedItem.Text;
                    divAppntMsg.Style.Add("background-Color", "#C1FFC1");
                    divAppntMsg.Style.Add("border", "1px solid #006600");
                    divAppntMsg.Style.Add("color", "#006400");
                    btnAssign.Enabled = false;
                    txtRequestRemark.Text = "";
                    MPE1.Show();


                    string MailMsg;
                    string MobileMsg = "An Inspection Officer has been Re-appointed for Consignment Id " + hdnConsignmentId.Value + " for CFS Location  " + ViewState["CfsLoc"].ToString() + " With Date " + txtReqestAppntDt.Text.Trim() + " and Time From " + FromTime + " To " + ToTime + " . Please login on FICS for confirmation.";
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
                    InspectorMsg = "<tr><td>ApplicationID : " + hdnConsignmentId.Value + "</td></tr>";
                    InspectorMsg = InspectorMsg + "</table>";
                    BindUserDetailsForMailMsgToInspector(InspectorMsg, drpInspector.SelectedValue.ToString());
                }
            }
            else if (btnAssign.Text == "APPROVE")
            {
                myProp.QType = "3";
                client.Open();
                rtnVal = client.UpdateAppointmentDtls(myProp, AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"));
                client.Close();
                if (rtnVal == 1)
                {
                   divAppntMsg.Visible = true;
                    divAppntMsg.InnerHtml = "Appointment Details updated Successfully";
                    divAppntMsg.Style.Add("background-Color", "#C1FFC1");
                    divAppntMsg.Style.Add("border", "1px solid #006600");
                    divAppntMsg.Style.Add("color", "#006400");
                    btnAssign.Enabled = false;
                    txtRequestRemark.Text = "";
                    MPE1.Show();


                    string MailMsg;
                    string MobileMsg = "Inspection Officer has been Re-appointed  at requested Date and  Time for  Consignment Id " + hdnConsignmentId.Value + "for CFS Location " + ViewState["CfsLoc"].ToString() + "  With Date " + txtReqestAppntDt.Text.Trim() + " and Time From " + FromTime + " To " + ToTime + " . Please login on FICS for confirmation.";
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
                    InspectorMsg = "<tr><td>ApplicationID : " + hdnConsignmentId.Value + "</td></tr>";
                    InspectorMsg = InspectorMsg + "</table>";
                    BindUserDetailsForMailMsgToInspector(InspectorMsg, drpInspector.SelectedValue.ToString());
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
            Label1.Visible = true;
            Label2.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        search();
    }
    public void search()
    {
        if (txtConsignmentID.Text == "ICA20110600XXXXXX" || txtConsignmentID.Text == "")
        {
            ConID = "";
        }
        else
        {
            ConID = txtConsignmentID.Text;
        }
        if (drpSrchSourceCountry.SelectedIndex.ToString() == "0")
        {
            SCountry = "";
        }
        else
        {
            SCountry = drpSrchSourceCountry.SelectedValue.ToString();
        }
        if (txtAppliedBy.Text == "Company Name" || txtAppliedBy.Text == "")
        {
            AppliedBy = "";
        }
        else
        {
            AppliedBy = txtAppliedBy.Text;
        }
        if (txtCFS.Text == "CFS Location" || txtCFS.Text == "")
        {
            CFSLocation = "";
        }
        else
        {
            CFSLocation = txtCFS.Text;
        }

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty myProp = new FSSAIProperty();

        myProp.AppliedBy = AppliedBy;
        myProp.CfsLocation = CFSLocation;
        myProp.Country = SCountry;
        myProp.AOID = Session["AOID"].ToString();
        myProp.ConsignmentID = ConID;
        Sflag = false;
        try
        {
            client.Open();
            DataSet ds = client.GetAppointmentRequestSearch(myProp);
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
        Sflag = true;
        Reset();
    }
    void Reset()
    {
        txtConsignmentID.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        txtAppliedBy.Text = "";
        txtCFS.Text = "";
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

            DSUserDetails = client.BindUserDetailsForMailMsg(hdnConsignmentId.Value);
            client.Close();
            string MailSubject = "NOC Application - FSSAI Food Import Clearance System";
            //********************Added By Jitendra as on 13.04.2015**************************//
            IMP_email = bind_IMPEmailID(hdnConsignmentId.Value);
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
}

