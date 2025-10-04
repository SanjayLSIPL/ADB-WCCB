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

public partial class AO_AppReqInsWithDisc : System.Web.UI.Page
{
    string ConID = "", SCountry = "", CFSLocation = "", Inspname = "", SrchFDate = "", SrchTDate = "";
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
            BindNotVisitedAppointments();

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
            Sflag = true;
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "8";
            myProp.AOID = Session["AOID"].ToString();
            Client.Open();
            DataSet ds = Client.GetNotVisitedAppointents(myProp);
            Client.Close();
            Session["AppntDtls"] = ds.Tables[2];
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
        /// Purpose                     : Get the List of Inspector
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
        hdnConsignmentId.Value = lblConsignId.Text;
        lblConsingforAssign.Text = hdnConsignmentId.Value;
        hdnCFSLoc.Value = lblCFS.Text;
        btnAssign.Enabled = true;
        divAppntMsg.Visible = false;
        BindInspector();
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

            string FromTime1 = drpRqstHHFrom.SelectedValue + ":" + drpRqstMinFrom.SelectedValue + " " + drpRqstAMFrom.SelectedValue;
            string ToTime1 = drpRqstHHTo.SelectedValue + ":" + drpRqstMinTo.SelectedValue + " " + drpRqstAMTo.SelectedValue;

            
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
            myProp.CfsLocation = hdnCFSLoc.Value;
            myProp.QType = "2";

            string AppDate = txtReqestAppntDt.Text.ToString();

            DateTimeFormatInfo format1 = new DateTimeFormatInfo();
            format1.ShortDatePattern = "dd-MM-yyyy";

            string AppDatefrmTime = AppDate + " " + FromTime1;
            string AppDateToTime = AppDate + " " + ToTime1;

            AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
            AppointmentToDate = DateTime.Parse(AppDateToTime, format1);

            client.Open();
            rtnVal = client.AssignAppntRqstByInsp(myProp, AppointmentFrmDate.ToString("dd-MM-yyyy HH:mm:ss"), AppointmentToDate.ToString("dd-MM-yyyy HH:mm:ss"));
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
        /*if (e.Row.RowType == DataControlRowType.DataRow)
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
                if (hdnInRmk.Value == "Other.")
                {
                    lblRmk.Text = "Other" + '[' + hdnInspRmkText.Value + ']';

                }
                else
                {
                    lblRmk.Text = hdnInRmk.Value;
                }

            }
        }*/
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : TO SEARCH THE RESULT ON THE BASIS OF VARIOUS PARAMETERS
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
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
            myProp.AOID = Session["AOID"].ToString();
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
        /// <summary>
        /// Purpose                     : TO RESET ALL THE CONTOLS
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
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
}
