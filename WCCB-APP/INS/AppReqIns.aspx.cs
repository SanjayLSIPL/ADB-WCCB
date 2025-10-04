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

public partial class AO_AppReqIns : System.Web.UI.Page
{
    DateTime fromTm;
    DateTime toTm;
    string ConID = "", SCountry = "", CFSLocation = "", Inspname = "", SrchFDate = "", SrchTDate = "";
    static bool Sflag;

    DateTime AppointmentFrmDate;
    DateTime AppointmentToDate;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        
        imgBtnClose.Style.Add("cursor", "pointer");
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

            if (Session["InspOfficerID"] != null && Session["InspOfficerID"].ToString() != "")
            {
            BindNotVisitedAppointments();
                BindPort();
           // BindInspector();
            }
            else
            {
                Response.Redirect("../error.htm");
            }

        }   

    }
    private void BindNotVisitedAppointments()
    {
        /// <summary>
        /// Purpose                     : Get the List of Appointments not visited by the Inspector
        /// Created by                  : SAROJ
        /// Created on                  : DEC 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by SAROJ on 26-12-2012
        /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (Session["InspOfficerID"] != null && Session["InspOfficerID"] != "")// created by nandan rai (21/08/2015) add only if condition  if (Session["AOID"] != null && Session["AOID"] != "")
            {
                Sflag = true;
                FSSAIProperty myProp = new FSSAIProperty();
                myProp.QType = "2";
                myProp.AOID = Session["InspOfficerID"].ToString();
                Client.Open();
                DataSet ds = Client.GetNotVisitedAppointents(myProp);
                Client.Close();
                if (ds.Tables.Count > 0) // created by nandan rai (21/08/2015) add only if condition  if (ds.Tables.Count > 0) 
                {
                    //if(ds.Tables.Count==3)//condition added by Manjur 26/11/2014
                    //{
                    if (ds.Tables.Count > 1) // created by nandan rai (21/08/2015) add only if condition  if (ds.Tables.Count > 1)
                    {
                        Session["AppntDtls"] = ds.Tables[2];
                    }// end nandan rai
                    //}
                    //if (ds.Tables.Count>2)//line added by manjur
                    //{
                    //Session["AppntDtls"] = ds.Tables[2];
                    //}
                    gridNotVisitedAppnt.DataSource = ds.Tables[0];
                    gridNotVisitedAppnt.DataBind();
                    //if (ds.Tables[0].Rows.Count > 0)
                    //{
                    //    hdnCFSLoc.Value = ds.Tables[0].Rows[0]["CFSLocation"].ToString();
                    //}

                    drpSrchSourceCountry.DataSource = ds.Tables[1];
                    drpSrchSourceCountry.DataTextField = "CNAME";
                    drpSrchSourceCountry.DataValueField = "CCODE";
                    drpSrchSourceCountry.DataBind();
                    drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
                }// end nandan rai
            }// end nandan rai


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
        }

    }
    private void BindInspector()
    {

       
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "3";
            myProp.AOID = Session["InspOfficerID"].ToString();
            myProp.PortID = ddlPortName.SelectedValue.ToString();
            Client.Open();
            DataSet ds = Client.GetInspector(myProp);
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {

                //drpInspector.DataSource = ds.Tables[0];
                //drpInspector.DataTextField = "INS";
                //drpInspector.DataValueField = "INID";
                //drpInspector.DataBind();
                //drpInspector.Items.Insert(0, new ListItem("-Select-"));

                drp_Inspectors.DataSource = ds.Tables[0];
                drp_Inspectors.DataTextField = "INS";
                drp_Inspectors.DataValueField = "INID";
                drp_Inspectors.DataBind();
                drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));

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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }

    private void Bind_Inspector()
    {


        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "3";
            myProp.AOID = Session["InspOfficerID"].ToString();
            myProp.PortID = ddl_PortName.SelectedValue.ToString();
            Client.Open();
            DataSet ds = Client.GetInspector(myProp);
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {

                drpInspector.DataSource = ds.Tables[0];
                drpInspector.DataTextField = "INS";
                drpInspector.DataValueField = "INID";
                drpInspector.DataBind();
                drpInspector.Items.Insert(0, new ListItem("-Select-"));

                //drp_Inspectors.DataSource = ds.Tables[0];
                //drp_Inspectors.DataTextField = "INS";
                //drp_Inspectors.DataValueField = "INID";
                //drp_Inspectors.DataBind();
                //drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));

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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }

    private void BindPort()
    {

        
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "3";
            myProp.AOID = Session["InspOfficerID"].ToString();
            Client.Open();
            DataSet ds = Client.GetInspector(myProp);
            Client.Close();
            if (ds.Tables[1].Rows.Count > 0)
            {

                ddlPortName.DataSource = ds.Tables[1];
                ddlPortName.DataTextField = "port_name";
                ddlPortName.DataValueField = "port_id";
                ddlPortName.DataBind();
                ddlPortName.Items.Insert(0, new ListItem("-Select-"));

                ddl_PortName.DataSource = ds.Tables[1];
                ddl_PortName.DataTextField = "port_name";
                ddl_PortName.DataValueField = "port_id";
                ddl_PortName.DataBind();
                ddl_PortName.Items.Insert(0, new ListItem("-Select-"));

                //drpInspector.Items.Insert(0, new ListItem("-Select-"));
                //drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));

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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }
    protected void lnkNewAppDt_Click(object sender, EventArgs e)
    {
        LinkButton linkNewApp = (LinkButton)sender;
        Label lblConsignId = (Label)linkNewApp.FindControl("lbl_CID");
        Label lblCFS = (Label)linkNewApp.FindControl("lblCFSLoc");
        // Created by nandan rai(27/08/2015)
        Label LblApprovalReq = (Label)linkNewApp.FindControl("LblApprovalReq");
        // end nandan rai
        hdnConsignmentId.Value = lblConsignId.Text;
        lblConsingforAssign.Text = hdnConsignmentId.Value;
        Session["ConsignmentID"] = hdnConsignmentId.Value;//Added by Manjur

        hdnCFSLoc.Value = lblCFS.Text;
        ViewState["CfsLoc"] = hdnCFSLoc.Value;
        btnAssign.Enabled = true;
        divAppntMsg.Visible = false;
        BindPort();
        //BindInspector();
        // created by nandan rai(27/08/2015)
        string checkflag = "";
        checkflag = LblApprovalReq.Text;
        if (checkflag == "Y")
        {
            Lblcheckflag.Text = "Sorry..you can not process Application ID " + lblConsignId.Text + ". Re-appointment has already been done for this application. For further re-appointment kindly contact FSSAI HQ.";
            Lblcheckflag.Visible = true;
            btnAssign.Visible = false;
        }
        else
        {
            Lblcheckflag.Visible = false;
            btnAssign.Visible = true;

        }
        // end nandan rai and add else condition
        MPE1.Show();
    }
    protected void linkViewAppntment_Click(object sender, EventArgs e)
    {
        MPE1.Show();
    }
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {

        txtReqestAppntDt.Text = "";
        txtRequestRemark.Text = "";

    }
    protected void btnAssign_Click(object sender, EventArgs e)
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            if (ddl_PortName.SelectedItem.Text == "-Select-" || ddl_PortName.SelectedItem.Text == "")
            {

                divAppntMsg.Visible = true;
                divAppntMsg.InnerHtml = "Port Name Required";
                divAppntMsg.Style.Add("background-color", "#CC66CC");
                MPE1.Show();
                return;
            }

            if (drpInspector.SelectedItem.Text == "-Select-")
            {

                divAppntMsg.Visible = true;
                divAppntMsg.InnerHtml = "Inspector Name Required";
                divAppntMsg.Style.Add("background-color", "#CC66CC");
                MPE1.Show();
                return;
            }

            if (txtReqestAppntDt.Text == "")
            {
                divAppntMsg.InnerHtml = "Appointment Date Required";
                divAppntMsg.Style.Add("background-color", "#CC66CC");
                divAppntMsg.Visible = true;
                MPE1.Show();
                return;
            }

            else
            {

                DateTimeFormatInfo format = new DateTimeFormatInfo();
                format.ShortDatePattern = "dd/MM/yyyy";

                string AppDate1 = txtReqestAppntDt.Text.ToString();
                string CurDate1 = DateTime.Today.ToString("dd/MM/yyyy");


                string FromTimenew = drpRqstHHFrom.SelectedValue + ":" + drpRqstMinFrom.SelectedValue + " " + drpRqstAMFrom.SelectedValue;
                fromTm = Convert.ToDateTime(FromTimenew);

                string ToTimenew = drpRqstHHTo.SelectedValue + ":" + drpRqstMinTo.SelectedValue + " " + drpRqstAMTo.SelectedValue;
                toTm = Convert.ToDateTime(ToTimenew);


                DateTime AppointDate = DateTime.Parse(AppDate1, format);
                DateTime CurrentDate = DateTime.Parse(CurDate1, format);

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
                    else if (fromTm.TimeOfDay == toTm.TimeOfDay)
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

            if (txtRequestRemark.Text == "")
            {
                divAppntMsg.InnerHtml = "Please Enter Remark";
                divAppntMsg.Style.Add("background-color", "#CC66CC");
                divAppntMsg.Visible = true;
                MPE1.Show();
                return;

            }

            int rtnVal = 0;
            string FromTime = drpRqstHHFrom.SelectedValue + ":" + drpRqstMinFrom.SelectedValue + ":" + drpRqstAMFrom.SelectedValue;
            string ToTime = drpRqstHHTo.SelectedValue + ":" + drpRqstMinTo.SelectedValue + ":" + drpRqstAMTo.SelectedValue;

            string FromTime1 = drpRqstHHFrom.SelectedValue + ":" + drpRqstMinFrom.SelectedValue + ":00 " + drpRqstAMFrom.SelectedValue;
            string ToTime1 = drpRqstHHTo.SelectedValue + ":" + drpRqstMinTo.SelectedValue + ":00 " + drpRqstAMTo.SelectedValue;

            FSSAIProperty myProp = new FSSAIProperty();
            myProp.Inspector = drpInspector.Text;
            myProp.ConsignmentID = hdnConsignmentId.Value;
            myProp.UpdatedBy = Session["InspOfficerID"].ToString();
            myProp.AOID = Session["InspOfficerID"].ToString();
            myProp.FromTime = FromTime;
            myProp.ToTime = ToTime;
            myProp.AppointmentTime = FromTime + ToTime;
            myProp.AppointmentDt = txtReqestAppntDt.Text.Trim();
            myProp.Remarks = txtRequestRemark.Text.Trim();
            myProp.CfsLocation = hdnCFSLoc.Value;
            myProp.PortID = ddl_PortName.SelectedValue.ToString();
            myProp.QType = "2";

            string AppDate = txtReqestAppntDt.Text.ToString();

            DateTimeFormatInfo format1 = new DateTimeFormatInfo();
            format1.ShortDatePattern = "dd-MM-yyyy";

            string AppDatefrmTime = AppDate + " " + FromTime1;
            string AppDateToTime = AppDate + " " + ToTime1;

            AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
            AppointmentToDate = DateTime.Parse(AppDateToTime, format1);

            client.Open();
            rtnVal = client.AssignAppntRqstByInsp(myProp, AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"));
            client.Close();
            if (rtnVal == 1)
            {
                txtReqestAppntDt.Text = "";
                txtRequestRemark.Text = "";
                divAppntMsg.Visible = true;
                divAppntMsg.InnerHtml = "Appointment rescheduled for acknowledgement successfully";

                divAppntMsg.Style.Add("background-color", "#66FF66");
                btnAssign.Enabled = false;
                BindNotVisitedAppointments();
                MPE1.Show();
                

                /// Mail and Message to CHA/Imporetr and Inspector 


                string MailMsg;
                string MobileMsg = "Inspection Officer has been Re-appointed for Consignment Id " + hdnConsignmentId.Value + " for CFS Location " + ViewState["CfsLoc"].ToString() + " With Date " + AppDate + " and Time From  " + FromTime1 + " To " + ToTime1 + ". Please login on FICS for confirmation.";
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
                BindUserDetailsForMailMsgToInspector(InspectorMsg, drpInspector.SelectedValue.ToString());//Send mail to INSP


               //End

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
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        txtReqestAppntDt.Text = "";
        txtRequestRemark.Text = "";

    }
    protected void gridNotVisitedAppnt_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            GridView gvAppointment = (GridView)e.Row.FindControl("gridAppntDetails");
            //HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnConsId");
            Label lblConsignId = (Label)e.Row.FindControl("lbl_CID");
            Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");

            DataTable AppntDetails = (DataTable)Session["AppntDtls"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = AppntDetails.Select(" ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "' ");

            DataColumn dcAppntDate = new DataColumn("AppointMentDate");
            dt.Columns.Add(dcAppntDate);

            DataColumn dcCfsLoc = new DataColumn("CFSLocation");
            dt.Columns.Add(dcCfsLoc);

            DataColumn dcInspOfficer = new DataColumn("InspOfficerName");
            dt.Columns.Add(dcInspOfficer);

            DataColumn dcRemark = new DataColumn("Remark");
            dt.Columns.Add(dcRemark);

            DataColumn dcCfsFlag = new DataColumn("CfsFlag");
            dt.Columns.Add(dcCfsFlag);

            DataColumn dcRsnforNotVisit = new DataColumn("ReasonForNotVisit");
            dt.Columns.Add(dcRsnforNotVisit);

            DataColumn dtVIRmk = new DataColumn("ViRemak");
            dt.Columns.Add(dtVIRmk);

            DataColumn dtInspFlag = new DataColumn("InspFlag");
            dt.Columns.Add(dtInspFlag);




            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["AppointMentDate"].ToString(), foundrows[i]["CFSLocation"].ToString(), foundrows[i]["InspOfficerName"].ToString(),
                foundrows[i]["Remark"].ToString(), foundrows[i]["CfsFlag"].ToString(), foundrows[i]["ReasonForNotVisit"].ToString(),
                foundrows[i]["ViRemak"].ToString(), foundrows[i]["InspFlag"].ToString());
            }

            gvAppointment.DataSource = dt;
            gvAppointment.DataBind();

        }
    }
    protected void gridAppntDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnVIRmk = (HiddenField)e.Row.FindControl("hdnVIRmk");
            HiddenField hdnCfsFlag = (HiddenField)e.Row.FindControl("hdnCfsFlag");
            HiddenField hdnInRmk = (HiddenField)e.Row.FindControl("hdnInRmk");
            HiddenField hdnInspFlag = (HiddenField)e.Row.FindControl("hdnInspFlag");
            HiddenField hdnInspRmkText = (HiddenField)e.Row.FindControl("hdnInRmkText");

            Label lblRmk = (Label)e.Row.FindControl("lblRmk");
            if (hdnCfsFlag.Value == "Y")
            {
                lblRmk.Text = hdnVIRmk.Value;
            }
            else if (hdnInspFlag.Value == "Y")
            {
                if (hdnInRmk.Value == "Other")
                {
                    lblRmk.Text = "Other" + '[' + hdnInspRmkText.Value + ']';

                }
                else
                {
                    lblRmk.Text = hdnInRmk.Value;
                }

            }
        }
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : Get the List of Appointments not visited by the Inspector(After Search)
        /// Created by                  : SAROJ
        /// Created on                  : DEC 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by SAROJ on 26-12-2012
        /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty myProp = new FSSAIProperty();
        try
        {
            Sflag = false;
            if (txtSrchAppID.Text == "")
            {
                ConID = "";
            }
            else
            {
                ConID = txtSrchAppID.Text.Trim();
            }
            if (drpSrchSourceCountry.SelectedValue.ToString() == "0")
            {
                SCountry = "";
            }
            else
            {
                SCountry = drpSrchSourceCountry.SelectedValue.ToString();
            }
            if (txtCFS.Text == "")
            {
                CFSLocation = "";
            }
            else
            {
                CFSLocation = txtCFS.Text.Trim();

            }
            if (txtInspectedBy.Text == "")
            {
                Inspname = "";
            }
            else
            {
                Inspname = txtInspectedBy.Text.Trim();
            }
            if (txtSrchFDate.Text == "")
            {
                SrchFDate = "";
            }
            else
            {
                SrchFDate = txtSrchFDate.Text;
            }
            if (txtSrchTDate.Text == "")
            {
                SrchTDate = "";
            }
            else
            {
                SrchTDate = txtSrchTDate.Text;
            }
            myProp.ConsignmentID = ConID;
            myProp.AOID = Session["InspOfficerID"].ToString();
            myProp.CfsLocation = CFSLocation;
            myProp.Country = SCountry;
            myProp.Inspector = Inspname;
            myProp.AppliedFDate = SrchFDate;
            myProp.AppliedTDate = SrchTDate;
            DataSet ds = Client.GetNotVisitedAppointentSearch(myProp);

            gridNotVisitedAppnt.DataSource = ds.Tables[0];
            gridNotVisitedAppnt.DataBind();

            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    hdnCFSLoc.Value = ds.Tables[0].Rows[0]["CFSLocation"].ToString();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    void Reset()
    {
        txtSrchAppID.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        txtCFS.Text = "";
        txtInspectedBy.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";

    }
    protected void gridNotVisitedAppnt_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gridNotVisitedAppnt.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindNotVisitedAppointments();
        }
        else
        {
            Search();
        }
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindNotVisitedAppointments();
        Reset();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    protected void lnk_View_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnCID = (HiddenField)row.FindControl("hdnAppIDL");
        Session["CID_A"] = hdnCID.Value.ToString();
        Response.Redirect("AppView.aspx");

    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            if (ValidateForm())
            {
                SC_DIV.Visible = false;
                ER.Visible = false;
                FSSAI_OfficerClient client = new FSSAI_OfficerClient();
                FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
                CommonFunctions CF = new CommonFunctions();

                int count = 0;
                bool flag = false;
                ER.Visible = false;
                lbl_ER.Text = "";
                foreach (GridViewRow Grow in gridNotVisitedAppnt.Rows)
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
                    string AppicationIds = "";
                    string[] AppID = new string[count];
                    string[] cfsLoc = new string[count];
                    int index = 0;
                    int cfsIndex = 0;
                    foreach (GridViewRow Grow in gridNotVisitedAppnt.Rows)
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
                    //-----Added By Asad (26-02-2014)----------------------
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
                    //int k = client.UpdateBulkAppForAppointInspOfficer(AppID, drp_Inspectors.SelectedValue.ToString(), txt_AppntDT.Text, fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), txt_Remarks.Text);
                    int k = client.InsertInspDtls(AppID, cfsLoc, drp_Inspectors.SelectedValue.ToString(), txt_AppntDT.Text, fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), txt_Remarks.Text, Session["InspOfficerID"].ToString(), AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"),ddlPortName.SelectedValue.ToString());
                    Session["InsName"] = drp_Inspectors.SelectedItem.Text;
                    client.Close();
                    if (k == 100)
                    {
                        ER.Visible = true;
                        lbl_ER.Text = "ERROR OCCURRED : LAST ACTION WAS NOT COMPLETED, PLEASE TRY AGAIN LATER.";
                    }
                    else
                    {

                       // BindUserDetailsForMailMsg(Msg, drp_Inspectors.SelectedValue.ToString());


                        //Added by vishwa sending Mail Confirmation to CHA

                        SendMailToCHA(AppicationIds, txt_AppntDT.Text.Trim(), fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), drp_Inspectors.SelectedValue.ToString());

                        // Ends
                        BindUserDetailsForMailMsgToInspector(Msg, drp_Inspectors.SelectedValue.ToString());
                        //BindApplications();
                        BindNotVisitedAppointments();
                        SC_DIV.Visible = true;
                        lbl_Success.Text = count.ToString() + " APPLICATIONS HAS BEEN ASSIGNED TO INSPECTING OFFICER : " + Session["InsName"].ToString().ToUpper();
                        Session.Remove("InsName");
                        txt_Remarks.Text = "";
                    }
                }
            }

        }

    }


    #region----------- Methods Sending Mail and Message ------------------


    void SendMailToCHA(string ConsignmentIds, string date, string fromtime, string totime, string inspector)
    {
        /// <summary>
        /// Purpose                     : To sending mail to cha
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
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
                    string MobileMsg = "Inspection Officer has been Re-appointed for Consignment Id " + ds.Tables[0].Rows[i]["APPID"].ToString() + " for CFS Location " + ds.Tables[0].Rows[i]["CFSLoc"].ToString() +  " With Date " + date + "  and Time From " + fromtime + " To " + totime + " . Please login on FICS for confirmation.";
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




    void BindUserDetailsForMailMsgToInspector(string Msg, string InsID)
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





    void  BindUserDetailsForMailMsg(string Msg, string MobileMsg)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();
        string Rtn = "";

        try
        {
            client.Open();
            DSUserDetails = client.BindUserDetailsForMailMsg(Session["ConsignmentID"].ToString() + ",");
            client.Close();
            string MailSubject = "NOC Application - WCCB Import Clearance System";

            if(!string.IsNullOrEmpty(DSUserDetails.Tables[0].Rows[0]["Email"].ToString()))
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




    #endregion -----------Ends---------------------------------------------


    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("MyHome.aspx");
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
        foreach (GridViewRow Grow in gridNotVisitedAppnt.Rows)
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

    protected void ddlPortName_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindInspector();
    }
    protected void ddl_PortName_SelectedIndexChanged(object sender, EventArgs e)
    {
        MPE1.Show();
        Bind_Inspector();
    }
}
