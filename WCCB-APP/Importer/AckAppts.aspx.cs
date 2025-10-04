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
using System.Globalization;
using IMPORTER;
using FSSAI_ImportLogin;

public partial class Importer_AckAppts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        imgBtnClose.Style.Add("cursor", "pointer");
        if (!IsPostBack)
        {
            BindAcknowledgeAppointments();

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

    private void BindAcknowledgeAppointments()
    {
        /// <summary>
        /// Purpose                     : This function is used to get the Acknowledge Appointments viewed by Importer.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        IMPORTERClient client = new IMPORTERClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DS = new DataSet();

        try
        {
            ImporterDataTypes myProp = new ImporterDataTypes();
            myProp.QType = "5";
            myProp.IECODE = Session["IECode"].ToString();
            client.Open();
            DS = client.GetAcknowledgeAppointments(myProp);
            client.Close();
            if (DS.Tables[0].Rows.Count > 0)
            {
                gridAcknowledgeAppointmnt.DataSource = DS.Tables[0];
                gridAcknowledgeAppointmnt.DataBind();

            }
            else
            {
                gridAcknowledgeAppointmnt.DataSource = null;
                gridAcknowledgeAppointmnt.DataBind();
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
            DS.Dispose();
            DS = null;

        }

    }

    protected void linkAcknowledge_Click(object sender, EventArgs e)
    {
        LinkButton linkAcknowledge = (LinkButton)sender;
        Label lblConsignId = (Label)linkAcknowledge.FindControl("lblConsignId");
        // Label lblAppointDt = (Label)linkAcknowledge.FindControl("lblAppointmntDt");
        HiddenField hdnDate = (HiddenField)linkAcknowledge.FindControl("hdnAppointDt");
        HiddenField hdnCfsLoc = (HiddenField)linkAcknowledge.FindControl("hdnCfsLoc");
        string checktodayDt = DateTime.Today.ToString("dd/MM/yyyy");
        string checkAppntDt = hdnDate.Value.ToString();
        string nextDayFlag = null;
        if (checktodayDt == checkAppntDt)
        {
            string currentTime = DateTime.Now.ToString("HHmm");
            string appntTime = "1100";
            if (int.Parse(currentTime) > int.Parse(appntTime))
            {
                nextDayFlag = "Y";
            }

        }
        UpdateAckAppointments(lblConsignId.Text, hdnDate.Value, hdnCfsLoc.Value,nextDayFlag);
      }

    protected void linkNewAppntmnt_Click(object sender, EventArgs e)
    {
        divMsg.Visible = false;
        LinkButton linkAppointment = (LinkButton)sender;
        Label lblConsignmentId = (Label)linkAppointment.FindControl("lblConsignId");
        Label lblCFSLocation = (Label)linkAppointment.FindControl("lblCFSLocation");
        ViewState["CFSLocation"] = lblCFSLocation.Text;
        hdnConsignmentId.Value = lblConsignmentId.Text;
        BindGrid();
        MPE1.Show();

    }

    private void UpdateAckAppointments(string consignmentId, string appointmntDt, string cfsLoc, string nFlag)
    {
        /// <summary>
        /// Purpose                     : This function is used to update the Acknowledge Appointments by Importer which is given by AO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>

        IMPORTERClient client = new IMPORTERClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        int rtnVal = 0;
        try
        {
            ImporterDataTypes myProp = new ImporterDataTypes();
            myProp.QType = "5";
            myProp.CreatedBy = Session["IECode"].ToString();
            myProp.ConsignmentID = consignmentId;
            myProp.AppointmentDt = appointmntDt;
            myProp.CFSLocation = cfsLoc;
            myProp.NextDay = nFlag;
            client.Open();
            rtnVal = client.UpdateAckAppointments(myProp);
            client.Close();
            if (rtnVal == 1)
            {

                BindAcknowledgeAppointments();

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

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        txtAppntmntDt.Text = "";
        txtReason.Text = "";
        drpAppointTime.SelectedIndex = 0;
        MPE1.Hide();

    }

    private void BindGrid()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind appointment details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        IMPORTERClient client = new IMPORTERClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            
            ImporterDataTypes myProp = new ImporterDataTypes();
            myProp.QType = "1";
            myProp.IECODE = Session["IECode"].ToString();
            myProp.ConsignmentID = hdnConsignmentId.Value;
            myProp.CFSLocation = ViewState["CFSLocation"].ToString();
            client.Open();
            //dt = Client.GetAcknowledgeAppointments(myProp);
            ds = client.GetAppointmentDtls(myProp);
            client.Close();
            gridAppointment.DataSource = ds.Tables[0];
            gridAppointment.DataBind();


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
            ds.Dispose();
            ds = null;




        }




    }

    protected void gridAcknowledgeAppointmnt_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            string todayDt = DateTime.Today.ToString("dd/MM/yyyy");
            HiddenField hdnDate = (HiddenField)e.Row.FindControl("hdnAppointDt");
            LinkButton linkAck = (LinkButton)e.Row.FindControl("linkAcknowledge");
            string previousDt = hdnDate.Value.ToString();
            DateTime CurrentDate = DateTime.Parse(todayDt, format);
            DateTime prevAppointDt = DateTime.Parse(previousDt, format);
            linkAck.Attributes.Add("onclick", "return GetAlert()");
            if (CurrentDate > prevAppointDt)
            {
               // linkAck.Enabled = false;
                linkAck.Attributes.Remove("onclick");//Added by jitendra s on 01.12.2014
                linkAck.Attributes.Add("onclick", "return PassedDateTimeAlert()");//Added by jitendra s on 03.02.2015
            }
            else
            {

                string appointDt = previousDt;
                if (todayDt == appointDt)
                {
                    string currentTime = DateTime.Now.ToString("HHmm");
                    string appntTime = "1100";
                    if (int.Parse(currentTime) > int.Parse(appntTime))
                    {
                        linkAck.Attributes.Remove("onclick");
                        linkAck.Attributes.Add("onclick", "return DateTimeAlert()");
                    }
                }

            }
          


        }

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        divMsg.Visible = false;
        if (txtAppntmntDt.Text == "")
        {
            divMsg.Style.Add("background-Color", "#FFCCFF");
            divMsg.InnerHtml = "Appointment Date Required";
            MPE1.Show();
            divMsg.Visible = true;
            return;
        }

        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";
        string todayDt = DateTime.Today.ToString("dd/MM/yyyy");
        DateTime CurrentDate = DateTime.Parse(todayDt, format);
        DateTime newDate = DateTime.Parse(txtAppntmntDt.Text.Trim(), format);

        if (newDate < CurrentDate)
        {
            divMsg.Style.Add("background-Color", "#FFCCFF");
            divMsg.InnerHtml = "New Appointment Date Cannot before than Today's Date";
            MPE1.Show();
            divMsg.Visible = true;
            return;
        }
        IMPORTERClient Client = new IMPORTERClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        int rtnVal = 0;

        try
        {
            ImporterDataTypes myProp = new ImporterDataTypes();
            myProp.QType = "2";
            myProp.CreatedBy = Session["IECODE"].ToString();
            myProp.ConsignmentID = hdnConsignmentId.Value;
            myProp.AppointmentDt = txtAppntmntDt.Text.Trim();
            myProp.UpdatedBy = Session["IECODE"].ToString();
            myProp.UserRemark = txtReason.Text.Trim();
            myProp.AppointmntTime = drpAppointTime.SelectedValue;
            myProp.IECODE = Session["IECode"].ToString();
            myProp.CFSLocation = ViewState["CFSLocation"].ToString();
            Client.Open();
            rtnVal = Client.UpdateNewAppointment(myProp);
            Client.Close();
            if (rtnVal == 1)
            {
                BindAcknowledgeAppointments();
                divMsg.Style.Add("Background-Color", "#C1FFC1");
                divMsg.InnerHtml = "New Appointment Request Sent Successfully";
                divMsg.Visible = true;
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

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        txtAppntmntDt.Text = "";
        txtReason.Text = "";
        drpAppointTime.SelectedIndex = 0;
    }

    protected void linkAppntHistory_Click(object sender, EventArgs e)
    {
        LinkButton linkAppointment = (LinkButton)sender;
        Label lblConsignmentId = (Label)linkAppointment.FindControl("lblConsignId");
        Label lblCFSLoc = (Label)linkAppointment.FindControl("lblCFSLocation");
        Session["CFSLocAcknldge"] = lblCFSLoc.Text;
        Session["ConId"] = lblConsignmentId.Text;
        Session["CID_A"] = lblConsignmentId.Text;
        Session["ViewHistType"] = "ACK";
        Response.Redirect("AppntmntHistory.aspx", false);
    }

    protected void gridAcknowledgeAppointmnt_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gridAcknowledgeAppointmnt.PageIndex = e.NewPageIndex;
        BindAcknowledgeAppointments();
    }
}
