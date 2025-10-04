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

public partial class AO_RejectSamAppReq : System.Web.UI.Page
{
    DateTime fromTm;
    DateTime toTm;

    static bool Sflag;

    DateTime AppointmentFrmDate;
    DateTime AppointmentToDate;
    string Itemcodes = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        imgBtnClose.Style.Add("cursor", "pointer");
        if (!IsPostBack)
        {
            BindNotVisitedAppointments();
            BindInspector();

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
    private void BindNotVisitedAppointments()
    {
        /// <summary>
        /// Purpose                     : To get the appointment request details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saroj on Dec 2012.
       /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Sflag = true;
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "1";
            myProp.AOID = Session["AOID"].ToString();
            Client.Open();
            DataSet ds = Client.GetAppointmentRequests(myProp);
            Client.Close();
            Session["AppntDtls"] = ds.Tables[6];
            gridNotVisitedAppnt.DataSource = ds.Tables[4];
            ViewState["Product"] = ds.Tables[5];
            gridNotVisitedAppnt.DataBind();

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
        /// <summary>
        /// Purpose                     : To get the inspector Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saroj on Dec 2012.
        /// </summary>

        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "3";
            myProp.AOID = Session["AOID"].ToString();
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
        GridView gv = (GridView)linkNewApp.FindControl("gridProduct");//
        HiddenField hdnAppointmentType = linkNewApp.FindControl("hdnAppointmentType") as HiddenField;
        ViewState["AppointmentType"] = hdnAppointmentType.Value;
        ViewState["Itemcodes"] = "";
        ViewState["Products"] = "";
        foreach (GridViewRow row in gv.Rows)
        {
            HiddenField hdnItemcode = row.FindControl("hdnItemcode") as HiddenField;
            Label lblProduct = (Label)row.FindControl("lblProduct");
            ViewState["Itemcodes"] = ViewState["Itemcodes"].ToString() + hdnItemcode.Value + ",";
            ViewState["Products"] = ViewState["Products"].ToString() + lblProduct.Text + ",";
        }


        hdnConsignmentId.Value = lblConsignId.Text;
        lblConsingforAssign.Text = hdnConsignmentId.Value;
        hdnCFSLoc.Value = lblCFS.Text;
        btnAssign.Enabled = true;
        btnAssign.Text = "Assign";
        txtReqestAppntDt.Enabled = true;
        divAppntMsg.Visible = false;
        BindInspector();
        MPE1.Show();
    }


    protected void lnkApprove_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Approved the appointment request by AO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saroj on Dec 2012.
        /// </summary>

        LinkButton linkNewApp = (LinkButton)sender;
        Label lblConsignId = (Label)linkNewApp.FindControl("lbl_CID");
        Label lblCFS = (Label)linkNewApp.FindControl("lblCFSLoc");
        GridView gv = (GridView)linkNewApp.FindControl("gridProduct");
        GridView grid = (GridView)linkNewApp.FindControl("gridAppointmentDtls");
        HiddenField hdnAppointmentType = linkNewApp.FindControl("hdnAppointmentType") as HiddenField;
        ViewState["AppointmentType"] = hdnAppointmentType.Value;
        ViewState["Itemcodes"] = "";
        ViewState["Products"] = "";
        foreach (GridViewRow row in gv.Rows)
        {
            HiddenField hdnItemcode = row.FindControl("hdnItemcode") as HiddenField;
            Label lblProduct = (Label)row.FindControl("lblProduct");
            ViewState["Itemcodes"] = ViewState["Itemcodes"].ToString() + hdnItemcode.Value + ",";
            ViewState["Products"] = ViewState["Products"].ToString() + lblProduct.Text + ",";
        }
        foreach (GridViewRow row in grid.Rows)
        {
            Label lblAppointmntDt = row.FindControl("lblAppointmntDt") as Label;
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            string newAppDate = lblAppointmntDt.Text.ToString();
            string CurDate = DateTime.Today.ToString("dd/MM/yyyy");
            DateTime newAppointDate = DateTime.Parse(newAppDate, format);
            txtReqestAppntDt.Text = lblAppointmntDt.Text;
            DateTime todayDate = DateTime.Parse(CurDate, format);
            if (todayDate > newAppointDate)
            {
                string message = "Appointment date expired";
                ClientScript.RegisterStartupScript(this.GetType(), "Popup", "alert('" + message + "');", true);
                return;

            }
            txtReqestAppntDt.Enabled = false;

          
        }

       
        hdnConsignmentId.Value = lblConsignId.Text;
        lblConsingforAssign.Text = hdnConsignmentId.Value;
        hdnCFSLoc.Value = lblCFS.Text;
        btnAssign.Enabled = true;
        btnAssign.Text = "Approve";
        divAppntMsg.Visible = false;
        BindInspector();
        MPE1.Show();
    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {

        txtReqestAppntDt.Text = "";
        txtRequestRemark.Text = "";

    }
    protected void btnAssign_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To assign new inspector for the visual inspection.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saroj on Dec 2012.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {

            if (drpInspector.SelectedItem.Text == "-Select-")
            {

                divAppntMsg.Visible = true;
                divAppntMsg.InnerHtml = "Inspector Name Required";
                divAppntMsg.Style.Add("background-color", "#CC66CC");
                MPE1.Show();
                return;


            }

            else if (txtReqestAppntDt.Text == "")
            {
                divAppntMsg.InnerHtml = "Appointment Date Required";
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

            string AppDate = txtReqestAppntDt.Text.ToString();

            DateTimeFormatInfo format1 = new DateTimeFormatInfo();
            format1.ShortDatePattern = "dd-MM-yyyy";

            string AppDatefrmTime = AppDate + " " + FromTime1;
            string AppDateToTime = AppDate + " " + ToTime1;

            AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
            AppointmentToDate = DateTime.Parse(AppDateToTime, format1);

            string[] splitItmecodes = ViewState["Itemcodes"].ToString().Split(',');

            if (btnAssign.Text == "Approve")
            {
                client.Open();
                for (int i = 0; i < splitItmecodes.Length; i++)
                {
                    if (!string.IsNullOrEmpty(splitItmecodes[i]))
                    {
                        rtnVal = client.ApproveUserAppointMent(hdnConsignmentId.Value, splitItmecodes[i].ToString(), hdnCFSLoc.Value, drpInspector.Text, AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"), txtRequestRemark.Text, Session["AOID"].ToString(), ViewState["AppointmentType"].ToString());
                    }
                }

                client.Close();
            }

            if (btnAssign.Text == "Assign")
            {
                client.Open();
                for (int i = 0; i < splitItmecodes.Length; i++)
                {
                    if (!string.IsNullOrEmpty(splitItmecodes[i]))
                    {
                        rtnVal = client.ReAssignInspector(hdnConsignmentId.Value, splitItmecodes[i].ToString(), hdnCFSLoc.Value, drpInspector.Text, AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"), txtRequestRemark.Text, ViewState["AppointmentType"].ToString(), Session["AOID"].ToString());
                    }
                }

                client.Close();
            }

            if (rtnVal == 1)
            {
                ViewState["INS"] = drpInspector.SelectedValue;
                ViewState["Date"] = txtReqestAppntDt.Text;

                txtReqestAppntDt.Text = "";
                txtRequestRemark.Text = "";
                divAppntMsg.Visible = true;
                divAppntMsg.InnerHtml = "Appointment rescheduled for acknowledgement successfully";

                divAppntMsg.Style.Add("background-color", "#66FF66");
                btnAssign.Enabled = false;
                BindNotVisitedAppointments();
                MPE1.Show();

                string Msg = "<table align=center width=70% cellpadding=1 cellspacing=1  border=thin border-color=#000000>";


                Msg = Msg + "<tr><td>ApplicationID : " + hdnConsignmentId.Value + "," + " Product : " + ViewState["Products"] + " CFS Location : " + hdnCFSLoc.Value + "</td></tr>";


                Msg = Msg + "</table>";

                // Added by Vishwa //
                System.Threading.Thread t = new System.Threading.Thread(delegate()
                {
                    SendMailToCHA(hdnConsignmentId.Value + ",", ViewState["Date"].ToString(), FromTime1, ToTime1, ViewState["INS"].ToString());
                    BindUserDetailsForMailMsgToInspector(Msg, ViewState["INS"].ToString());

                });
                t.IsBackground = true;
                t.Start();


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
            GridView gvAppointment = (GridView)e.Row.FindControl("gridAppointmentDtls");
            GridView gvProduct = (GridView)e.Row.FindControl("gridProduct");
            Label lblConsignId = (Label)e.Row.FindControl("lbl_CID");
            Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
            HiddenField lblInspector = (HiddenField)e.Row.FindControl("hdnInspOfficerID");
            HiddenField hdndate = (HiddenField)e.Row.FindControl("hdndate");
            DataTable AppntDetails = (DataTable)Session["AppntDtls"];
            DataTable Dtproduct = (DataTable)ViewState["Product"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = AppntDetails.Select(" ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "' AND AppointmentDateTime='" + hdndate.Value + "' ");
            DataTable newdt = new DataTable();
            DataRow[] dtfoundrows = Dtproduct.Select(" ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "'  AND InspectionOfficer='" + lblInspector.Value + "' AND AppointmentDateTime='" + hdndate.Value + "'  ");
            DataColumn Product = new DataColumn("Product");
            newdt.Columns.Add(Product);
            DataColumn Itemcode = new DataColumn("Itemcode");
            newdt.Columns.Add(Itemcode);
            DataColumn dcAppntDate = new DataColumn("INSDATE");
            dt.Columns.Add(dcAppntDate);
            DataColumn URemak = new DataColumn("URemak");
            dt.Columns.Add(URemak);
            DataColumn Inspector = new DataColumn("Inspector");
            dt.Columns.Add(Inspector);
             for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["INSDATE"].ToString(), foundrows[i]["URemak"].ToString(),
                foundrows[i]["Inspector"].ToString());
            }

            gvAppointment.DataSource = dt;
            gvAppointment.DataBind();


            for (int i = 0; i < dtfoundrows.Length; i++)
            {
                newdt.Rows.Add(dtfoundrows[i]["Product"].ToString(), dtfoundrows[i]["Itemcode"].ToString());
            }

            gvProduct.DataSource = newdt;
            gvProduct.DataBind();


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


    protected void gridNotVisitedAppnt_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gridNotVisitedAppnt.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindNotVisitedAppointments();
        }
        else
        {

        }
    }

    void SendMailToCHA(string ConsignmentIds, string date, string fromtime, string totime, string inspector)
    {
        /// <summary>
        /// Purpose                     : To bind the user details for sending the mail to the CHA.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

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
                    string Appr = "";
                    if (btnAssign.Text == "Approve")
                    {
                        Appr = "Requested";
                    }
                    string MailMsg;
                    string MobileMsg = "Inspection Officer has been Re-appointed for Consignment Id " + ds.Tables[0].Rows[i]["APPID"].ToString() + "</br><b>Product :</b> " + ViewState["Products"].ToString() + " for CFS Location " + ds.Tables[0].Rows[i]["CFSLoc"].ToString() + " with " + Appr + " Date " + date + " and Time From " + fromtime + "  To " + totime + " </br> . Please login on FICS for confirmation.";
                    MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                    MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\">" + MobileMsg + " </td></tr>";
                    MailMsg = MailMsg + "</table>";
                    MailMsg = MailMsg + "<tr><td><font color=#666666 face=Cambria>";
                    MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                    MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                    MailMsg = MailMsg + "<br/>-----------------------";
                    MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                    MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                    MailMsg = MailMsg + "</font></td></tr>";

                    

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
        /// <summary>
        /// Purpose                     : To bind the user details for sending the mail to the Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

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
 
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            DSUserDetails.Dispose();
            DSUserDetails = null;

        }
    }
    
}