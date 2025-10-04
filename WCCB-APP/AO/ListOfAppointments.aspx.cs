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


public partial class AO_ListOfAppointments : System.Web.UI.Page
{
    DateTime fromTm;
    DateTime toTm;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindApplication();
            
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
    private void BindApplication()
    {

        /// <summary>
        /// Purpose                     : This code block  is  Retrieving the Appointment Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : jan 2014
        /// Modification History        : Comments Added by Vishwa on 10-01-2014
        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {

            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "10";
            myProp.AOID = Session["AOID"].ToString();
            client.Open();
            DataSet ds = client.GetAppointmentRequests(myProp);
            client.Close();
            
            //Session["sampDtls"] = ds.Tables[1];
            grd_ListOfAppoitments.DataSource = ds.Tables[0];
            grd_ListOfAppoitments.DataBind();

            drpInspector.DataSource = ds.Tables[1];
            drpInspector.DataTextField = "INS";
            drpInspector.DataValueField = "INID";
            drpInspector.DataBind();
            drpInspector.Items.Insert(0, new ListItem("-Select-"));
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

    protected void grd_ListOfAppoitments_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblSampleID = e.Row.FindControl("lblSampleID") as Label;
            if (lblSampleID.Text == "Y")
            {
                lblSampleID.Text = "SampleID generated";
                lblSampleID.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                lblSampleID.Text = "SampleID Not generated"; 
            }
            //GridView gridSampDtl = (GridView)e.Row.FindControl("gridSampDtls");
            //Label lblConsID = (Label)e.Row.FindControl("lblConsignID");
            //Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
            //DataTable sampDetails = (DataTable)Session["sampDtls"];
            //DataTable dtSample = new DataTable();
            //DataRow[] foundrows = sampDetails.Select("ConsignmentID = '" + lblConsID.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "' ");

            //DataColumn dcPrd = new DataColumn("Description");
            //dtSample.Columns.Add(dcPrd);
            //DataColumn dcRadSample = new DataColumn("NoofRadSamples");
            //dtSample.Columns.Add(dcRadSample);
            //DataColumn dcSample = new DataColumn("NoofSample");
            //dtSample.Columns.Add(dcSample);
            //DataColumn dcContId = new DataColumn("ContainerTobeGrounded");
            //dtSample.Columns.Add(dcContId);
            //DataColumn dcBOE = new DataColumn("BillofEntry");
            //dtSample.Columns.Add(dcBOE);
            //for (int i = 0; i < foundrows.Length; i++)
            //{
            //    dtSample.Rows.Add(foundrows[i]["Description"].ToString(), foundrows[i]["NoofRadSamples"].ToString(), foundrows[i]["NoofSample"].ToString(),
            //    foundrows[i]["ContainerTobeGrounded"].ToString(), foundrows[i]["BillofEntry"].ToString());
            //}

            //gridSampDtl.DataSource = dtSample;
            //gridSampDtl.DataBind();

         }
    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        txtRequestRemark.Text = "";
        txtReqestAppntDt.Text = "";
    }

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        divAppntMsg.Visible = false;
        btnAssign.Enabled = true;
        LinkButton linkAppointment = (LinkButton)sender;
        Label hdnConsignmntId = (Label)linkAppointment.FindControl("lblConsignID");
        Label hdnCfs = (Label)linkAppointment.FindControl("lblCFSLoc");
        ViewState["ConsId"] = hdnConsignmntId.Text;
        ViewState["CfsLoc"] = hdnCfs.Text;
        HiddenField hdnDate = (HiddenField)linkAppointment.FindControl("date");
        txtReqestAppntDt.Text = hdnDate.Value;
        Label lblInspector = (Label)linkAppointment.FindControl("lblInspector");
        drpInspector.ClearSelection();
        drpInspector.Items.FindByText(lblInspector.Text).Selected = true;
        //string qType = "9";
        //BindAppointmentDetails(hdnConsignmntId.Value, qType, hdnCfs.Value);
        MPE1.Show();

    }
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
            DateTime CurrentDate = DateTime.Parse(todayDt, format);
            DateTime discNewDt = DateTime.Parse(txtReqestAppntDt.Text.Trim(), format);
            //DateTime discFixDt = DateTime.Today;

            if (discNewDt < CurrentDate)
            {
                divAppntMsg.Visible = true;
                divAppntMsg.InnerHtml = "Appointment Date Can not be Before than Todays Date";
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
            string FromTime = drpRqstHHFrom.SelectedValue + ":" + drpRqstMinFrom.SelectedValue + " :00   " + drpRqstAMFrom.SelectedValue;
            fromTm = Convert.ToDateTime(FromTime);

            string ToTime = drpRqstHHTo.SelectedValue + ":" + drpRqstMinTo.SelectedValue + ":00  " + drpRqstAMTo.SelectedValue;
            toTm = Convert.ToDateTime(ToTime);
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.Inspector = drpInspector.Text;
            myProp.ConsignmentID = ViewState["ConsId"].ToString();
            myProp.UpdatedBy = Session["AOID"].ToString();
            myProp.AOID = Session["AOID"].ToString();
            myProp.FromTime = fromTm.TimeOfDay.ToString();
            myProp.ToTime = toTm.TimeOfDay.ToString();
            myProp.AppointmentTime = FromTime + ToTime;
            myProp.AppointmentDt = txtReqestAppntDt.Text.Trim();
            myProp.Remarks = txtRequestRemark.Text.Trim();
            myProp.CfsLocation = ViewState["CfsLoc"].ToString();
            DateTimeFormatInfo format1 = new DateTimeFormatInfo();
            format1.ShortDatePattern = "dd-MM-yyyy";

            string AppDatefrmTime = txtReqestAppntDt.Text.Trim() + " " + FromTime;
            string AppDateToTime = txtReqestAppntDt.Text.Trim() + " " + ToTime;

            DateTime AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
            DateTime AppointmentToDate = DateTime.Parse(AppDateToTime, format1);



           
            if (btnAssign.Text == "Assign")
            {
                myProp.QType = "10";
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


                    //string MailMsg;
                    //string MobileMsg = "RE ASSIGN INSPECTOR APPOINTED FOR " + ViewState["ConsId"].ToString() + " FOR CFS LOCATION " + ViewState["CfsLoc"].ToString() + " WITH DATE " + discNewDt + " AND TIME FROM " + FromTime + "TO " + ToTime + " PLEASE LOGIN ON FICS FOR CONFIRMATION.";
                    //MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                    //MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"><b>Product :</b> " + MobileMsg + " </td></tr>";

                    //MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                    //MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                    //MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                    //MailMsg = MailMsg + "<br/>-----------------------";
                    //MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                    //MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                    //MailMsg = MailMsg + "</font>";

                    //MailMsg = MailMsg + "</table>";

                    //string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);
                }
            }


            BindApplication();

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

    string BindUserDetailsForMailMsg(string Msg, string MobileMsg)
    {
        /// <summary>
        /// Purpose                     : To get the user details for sending mail.
        /// Created by                  : FICS Development Team
        /// Created on                  : Sep 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Sep 2012.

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
            DSUserDetails = client.BindUserDetailsForMailMsg(ViewState["ConsId"].ToString());
            client.Close();
            string MailSubject = "NOC Application - WCCB Import Clearance System";
            int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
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

            return Rtn = "ERROR";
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