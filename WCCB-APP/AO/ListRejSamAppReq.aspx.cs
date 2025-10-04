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
public partial class AO_ListRejSamAppReq : System.Web.UI.Page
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
        /// Purpose                     : To Get the List of Appointments not visited by the Inspector.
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
            myProp.QType = "2";
            myProp.AOID = Session["AOID"].ToString();
            Client.Open();
            DataSet ds = Client.GetNotVisitedAppointents(myProp);
            Client.Close();
            Session["AppntDtls"] = ds.Tables[4];
            gridNotVisitedAppnt.DataSource = ds.Tables[3];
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
        /// Purpose                     : To Get the List of Active Inspector.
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
        GridView gv = (GridView)linkNewApp.FindControl("gridProduct");
        HiddenField hdnAppDate = linkNewApp.FindControl("hdnAppDate") as HiddenField;
        HiddenField hdnAppointmentType = linkNewApp.FindControl("hdnAppointmentType") as HiddenField;
        ViewState["AppointmentType"] = hdnAppointmentType.Value;
        ViewState["hdnAppDate"] = hdnAppDate.Value;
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
        /// Purpose                     : To assign the Inspector for visual inspection.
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

            FSSAIProperty myProp = new FSSAIProperty();
            myProp.Inspector = drpInspector.Text;
            myProp.ConsignmentID = hdnConsignmentId.Value;
            myProp.UpdatedBy = Session["AOID"].ToString();
            myProp.AOID = Session["AOID"].ToString();
            myProp.FromTime = FromTime;
            myProp.ToTime = ToTime;
            myProp.AppointmentTime = FromTime + ToTime;
            myProp.AppointmentDt = ViewState["hdnAppDate"].ToString();
            myProp.Remarks = txtRequestRemark.Text.Trim();
            myProp.CfsLocation = hdnCFSLoc.Value;
            myProp.QType = "8";
            myProp.AppRemark = ViewState["AppointmentType"].ToString();
          
           

            string AppDate = txtReqestAppntDt.Text.ToString();

            DateTimeFormatInfo format1 = new DateTimeFormatInfo();
            format1.ShortDatePattern = "dd-MM-yyyy";

            string AppDatefrmTime = AppDate + " " + FromTime1;
            string AppDateToTime = AppDate + " " + ToTime1;

            AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
            AppointmentToDate = DateTime.Parse(AppDateToTime, format1);

            string[] splitItmecodes = ViewState["Itemcodes"].ToString().Split(',');

            client.Open();
            for (int i = 0; i < splitItmecodes.Length; i++)
            {
                if (!string.IsNullOrEmpty(splitItmecodes[i]))
                {
                    myProp.ItemCodeStr = splitItmecodes[i].ToString();
                    rtnVal = client.AssignAppntRqstByInsp(myProp, AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"));
                }
            }
           
            client.Close();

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
                BindNotVisitedAppointments();
                MPE1.Show();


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
            GridView gvProduct = (GridView)e.Row.FindControl("gridProduct");
           
            Label lblConsignId = (Label)e.Row.FindControl("lbl_CID");
            Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
            HiddenField lblInspector = (HiddenField)e.Row.FindControl("lblInspector");
            HiddenField hdnAppDate = (HiddenField)e.Row.FindControl("hdnAppDate");



            DataTable AppntDetails = (DataTable)Session["AppntDtls"];
            DataTable Dtproduct = (DataTable)ViewState["Product"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = AppntDetails.Select(" ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "' AND AppointmentDateTime='" + hdnAppDate.Value + "' AND InspectionOfficer='" + lblInspector.Value + "'  ");

            DataTable newdt = new DataTable();
            DataRow[] dtfoundrows = Dtproduct.Select(" ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "'  AND InspectionOfficer='" + lblInspector.Value + "'  AND AppointmentDateTime='" + hdnAppDate.Value + "' ");

            DataColumn Product = new DataColumn("Product");
            newdt.Columns.Add(Product);

            DataColumn Itemcode = new DataColumn("Itemcode");
            newdt.Columns.Add(Itemcode);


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
        /// Purpose                     : This function used to sending the mail to CHA.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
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
                    string MobileMsg = "Inspection Officer has been Re-appointed for Consignment Id " + ds.Tables[0].Rows[i]["APPID"].ToString() + "</br><b> Product :</b> " + ViewState["Products"].ToString() + "for CFS Location " + ds.Tables[0].Rows[i]["CFSLoc"].ToString() + " With Date " + txtReqestAppntDt.Text + "  and Time From  " + fromtime + " To " + totime + " </br> . Please login on FICS for confirmation.";
                    MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                    MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\">" + MobileMsg + " </td></tr>";

                    MailMsg = MailMsg + "<tr><td><font color=#666666 face=Cambria>";
                    MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                    MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                    MailMsg = MailMsg + "<br/>-----------------------";
                    MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                    MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                    MailMsg = MailMsg + "</font></td></tr>";

                    MailMsg = MailMsg + "</table>";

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
        /// Purpose                     : To get the deatail of Inspector for sending mail.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saroj on Dec 2012.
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
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();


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