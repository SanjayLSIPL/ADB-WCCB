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

public partial class AO_InspectorAppointed : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            Session["PortID"] = "609";
            Session["USERTYPE"] = "G";

            if (Session["USERTYPE"] == null)
            {
                Response.Redirect("~/Default.aspx");
            }

            if (!IsPostBack)
            {
                ApplicationForAppointedInspOff();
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

    private void ApplicationForAppointedInspOff()
    {
        /// <summary>
        /// Purpose                     : To List Of Application(s) For Which inspector appointed.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindAppListForAppointedInspOfficer(Session["AOID"].ToString());

            client.Close();
            Session["dsDetails"] = ds.Tables[1];
            GV_Payment.DataSource = ds.Tables[0];
            GV_Payment.DataBind();

            drpInspOfficer.DataSource = ds.Tables[2];
            drpInspOfficer.DataTextField = "InsOfficer";
            drpInspOfficer.DataValueField = "ID";
            drpInspOfficer.DataBind();
            drpInspOfficer.Items.Insert(0, new ListItem("-Select-", "0"));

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
            ds.Dispose();
            ds = null;
        }

    }
    protected void GV_Payment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView Products = (GridView)e.Row.FindControl("gvSampleDetails");
            HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");
            string expression = "ConsignmentID = '" + hdnCID.Value + "'";
            DataRow[] foundrows;
            DataTable dtDet = (DataTable)Session["dsDetails"];
            foundrows = dtDet.Select(expression);
            DataTable dt = new DataTable();

            DataColumn Prd = new DataColumn("Prd");
            dt.Columns.Add(Prd);

            DataColumn NoofSample = new DataColumn("NoofSample");
            dt.Columns.Add(NoofSample);

            DataColumn Amount = new DataColumn("Amount");
            dt.Columns.Add(Amount);

            DataColumn CFS = new DataColumn("CFS");
            dt.Columns.Add(CFS);

            DataColumn INS = new DataColumn("INS");
            dt.Columns.Add(INS);

            DataColumn APNTDATE = new DataColumn("APNTDATE");
            dt.Columns.Add(APNTDATE);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["Prd"].ToString(), foundrows[i]["NoofSample"].ToString(), foundrows[i]["Amount"].ToString(), foundrows[i]["CFS"].ToString(), foundrows[i]["INS"].ToString(), foundrows[i]["APNTDATE"].ToString());
            }
            Products.DataSource = dt;
            Products.DataBind();
        }
    }
    protected void lnkAction_Click(object sender, EventArgs e)
    {
        LinkButton lnkAction = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnkAction.NamingContainer;
        HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
        Session["AppID"] = hdnAppID.Value;
        Response.Redirect("InspectorAppointedView.aspx");
    }

    protected void lnk_APPID_Process_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
        Session["ConsignmentID"] = hdnAppID.Value;
        Response.Redirect("AppView.aspx");
    }

    protected void btn_Find_Click(object sender, EventArgs e)
    {
        ApplicationForAppointedInspOff();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To insert the  inspector appointment details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {

            if (ValidateForm())
            {
                int count = 0;
                for (int i = 0; i < GV_Payment.Rows.Count; i++)
                {

                    //Obout.Grid.GridDataControlFieldCell cell = GV_Payment.RowsInViewState[i].Cells[0] as Obout.Grid.GridDataControlFieldCell;
                    //GridView grd = (GridView)Page.FindControl("GV_Payment");
                    CheckBox chk = (CheckBox)GV_Payment.Rows[i].FindControl("ChkID") as CheckBox;
                    //CheckBox chk = GV_Payment.FindControl("ChkID") as CheckBox;
                    if (chk.Checked == true)
                    {
                        count++;
                    }
                }
                string[] AppID = new string[count];
                int index = 0;
                for (int i = 0; i < GV_Payment.Rows.Count; i++)
                {
                    CheckBox chk = (CheckBox)GV_Payment.Rows[i].FindControl("ChkID") as CheckBox;
                    //GridView grd = (GridView)this.FindControl("GV_Payment");
                    //Obout.Grid.GridDataControlFieldCell cell = GV_Payment.RowsInViewState[i].Cells[0] as Obout.Grid.GridDataControlFieldCell;
                    //CheckBox chk = GV_Payment.FindControl("ChkID") as CheckBox;

                    if (chk.Checked == true)
                    {
                        AppID[index++] = chk.ToolTip;
                    }
                }

                client.Open();

                string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + " " + drpAPfrom.SelectedValue;
                DateTime fromTm = Convert.ToDateTime(FromTime);

                string ToTime = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + " " + drpAPto.SelectedValue;
                DateTime toTm = Convert.ToDateTime(ToTime);

                int j = client.UpdateBulkAppForAppointInspOfficer(AppID, drpInspOfficer.SelectedValue, txtAppDate.Text, fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), txtRemarks.Text);
                client.Close();

                if (j != 0)
                {
                    //tblMain.Visible = false;
                    tblMsg.Visible = true;
                    ApplicationForAppointedInspOff();
                }

                //if (dtAssign.Rows.Count > 0)
                //{
                //    FSSAI_OfficerClient client = new FSSAI_OfficerClient();
                //    FSSAIProperty prop = new FSSAIProperty();
                //    prop.XMLAssign = xmlbranch.ToString();
                //    string Status = client.UpdateAppForAppointInspOfficerGrid(prop);

                //    if (int.Parse(Status) == 1)
                //    {
                //        tblMain.Visible = false;
                //        tblMsg.Visible = true;
                //    }
                //    else
                //    {
                //        tblMain.Visible = true;
                //        tblMsg.Visible = false;
                //    }
                //}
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

    protected void GV_Payment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Payment.PageIndex = e.NewPageIndex;
        ApplicationForAppointedInspOff();
    }

    bool ValidateForm()
    {
        /// <summary>
        /// Purpose                     : To validate the all page controls.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        bool flag = true;
        lblMsg.Text = "";
        if (drpInspOfficer.SelectedValue == "0")
        {
            flag = false;
            lblInsErr.Visible = true;
            lblInsErr.ToolTip = "Select Inspection Officer.";
        }
        else
        {
            lblInsErr.Visible = false;
        }

        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";

        string AppDate = txtAppDate.Text.ToString();
        string CurDate = DateTime.Today.ToString("dd/MM/yyyy");

        string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + " " + drpAPfrom.SelectedValue;
        DateTime fromTm = Convert.ToDateTime(FromTime);

        string ToTime = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + " " + drpAPto.SelectedValue;
        DateTime toTm = Convert.ToDateTime(ToTime);


        DateTime AppointDate = DateTime.Parse(AppDate, format);
        DateTime CurrentDate = DateTime.Parse(CurDate, format);

        if (AppointDate < CurrentDate)
        {
            flag = false;
            lblMsg.Text = "Appointment date cannot be earlier than today.";
        }
        else if (AppointDate == CurrentDate)
        {
            if (fromTm.TimeOfDay < DateTime.Now.TimeOfDay)
            {
                flag = false;
                lblMsg.Text = "Appointment time cannot be earlier than current time.";
            }
        }
        bool check = false;
        for (int i = 0; i < GV_Payment.Rows.Count; i++)
        {
            GridViewRow row = (GridViewRow)GV_Payment.Rows[i];
            CheckBox chk = row.FindControl("ChkID") as CheckBox;

            if (chk.Checked == true)
            {
                check = true;
                break;
            }
        }

        if (!check)
        {
            flag = false;
            lblMsg.Text = "Select atleast one application for processing.";
        }

        return flag;
    }
}
