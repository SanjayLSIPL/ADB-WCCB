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
using CHA;
using FSSAI_ImportLogin;

public partial class CHA_AckAppts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
      
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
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
        /// Purpose                     : This function is used to get the Acknowledge Appointments viewed by CHA.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DS = new DataSet();

        try
        {
            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.QType = "4";
            myProp.CHA_LicenceNo = Session["LicenseNo"].ToString();
            Client.Open();
            DS = Client.GetAcknowledgeAppointments(myProp);
            Client.Close();
            Session["ImpDtlforCHA"] = DS.Tables[1];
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

            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            DS.Dispose();
            DS = null;
        }

    }

    protected void linkAcknowledge_Click(object sender, EventArgs e)
    {
        LinkButton linkAcknowledge = (LinkButton)sender;
        Label lblConsignId = (Label)linkAcknowledge.FindControl("lblConsignId");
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
        LinkButton linkAppointment = (LinkButton)sender;
        Label lblConsignmentId = (Label)linkAppointment.FindControl("lblConsignId");
        HiddenField hdnCfsLoc = (HiddenField)linkAppointment.FindControl("hdnCfsLoc");
        ViewState["CfsLocNewAppnt"] = hdnCfsLoc.Value;
        hdnConsignmentId.Value = lblConsignmentId.Text;
        BindGrid();
        MPE1.Show();
        btnSubmit.Enabled = true;
    }

    private void UpdateAckAppointments(string consignmentId, string appointmntDt, string cfsLoc,string nFlag)
    {
        /// <summary>
        /// Purpose                     : This function is used to update the Acknowledge Appointments by CHA which is given by AO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        int rtnVal = 0;

        try
        {
            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.QType = "5";
            myProp.CreatedBy = Session["LicenseNo"].ToString();
            myProp.ConsignmentID = consignmentId;
            myProp.AppointmentDt = appointmntDt;
            myProp.CFSLocation = cfsLoc;
            myProp.NextDay = nFlag; 
            Client.Open();
            rtnVal = Client.UpdateAckAppointments(myProp);
            Client.Close();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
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

        divVal.Visible = false;
        divMsg.Visible = false;
        divDateMsg.Visible = false;
        txtAppntmntDt.Text = "";
        txtReason.Text = "";
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.QType = "1";
            myProp.CHA_LicenceNo = Session["LicenseNo"].ToString();
            myProp.ConsignmentID = hdnConsignmentId.Value;
            myProp.CFSLocation = ViewState["CfsLocNewAppnt"].ToString();
            Client.Open();
            //dt = Client.GetAcknowledgeAppointments(myProp);
            ds = Client.GetAppointmentDtls(myProp);
            Client.Close();
            gridAppointment.DataSource = ds.Tables[0];
            gridAppointment.DataBind();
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
                //linkAck.Enabled = false;
                linkAck.Attributes.Remove("onclick");//Added by jitendra s on 03.02.2015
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

            GridView gvImpoter = (GridView)e.Row.FindControl("gridImp");
            Label lblConsignId = (Label)e.Row.FindControl("lblConsignId");
            Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
            DataTable ImpDtls = (DataTable)Session["ImpDtlforCHA"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = ImpDtls.Select("ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "'  ");

            DataColumn dcImpName = new DataColumn("ComapnyName");
            dt.Columns.Add(dcImpName);

            DataColumn dcIECode = new DataColumn("IECODE");
            dt.Columns.Add(dcIECode);               



            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["ComapnyName"].ToString(),foundrows[i]["IECODE"].ToString());
            }

            gvImpoter.DataSource = dt;
            gvImpoter.DataBind();

        }

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This button event is used to update the New Appointment by CHA.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        divMsg.Visible = false;
        divDateMsg.Visible = false;
        divVal.Visible = false;

        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        int rtnVal = 0;

        try
        {
            if (txtAppntmntDt.Text == "")
            {
                divDateMsg.Visible = true;
                MPE1.Show();
                return;
            }

            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            string todayDt = DateTime.Today.ToString("dd/MM/yyyy");

            DateTime CurrentDate = DateTime.Parse(todayDt, format);
            DateTime futureAppointDt = DateTime.Parse(txtAppntmntDt.Text.Trim(), format);
            if (futureAppointDt < CurrentDate)
            {

                divVal.Visible = true;
                MPE1.Show();
                return;

            }

            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.QType = "2";
            myProp.CreatedBy = Session["LicenseNo"].ToString();
            myProp.ConsignmentID = hdnConsignmentId.Value;
            myProp.AppointmentDt = txtAppntmntDt.Text.Trim();
            myProp.UpdatedBy = Session["LicenseNo"].ToString();
            myProp.UserRemark = txtReason.Text.Trim();
            myProp.AppointmntTime = drpAppointTime.SelectedValue;
            myProp.CHA_LicenceNo = Session["LicenseNo"].ToString();
            myProp.CFSLocation = ViewState["CfsLocNewAppnt"].ToString();
            Client.Open();
            rtnVal = Client.UpdateNewAppointment(myProp);
            Client.Close();
            if (rtnVal == 1)
            {
                txtAppntmntDt.Text = "";
                txtReason.Text = "";
                BindAcknowledgeAppointments();
                divMsg.Visible = true;
                MPE1.Show();
                btnSubmit.Enabled = false;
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

    protected void linkAppntHistory_Click(object sender, EventArgs e)
    {
        LinkButton linkAppointment = (LinkButton)sender;
        Label lblConsignmentId = (Label)linkAppointment.FindControl("lblConsignId");
        Label lblCFSLoc = (Label)linkAppointment.FindControl("lblCFSLoc");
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
