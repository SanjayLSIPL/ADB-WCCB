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
using FSSAI_ImportLogin;
using System.Globalization;
using FSSAI_Officer;

public partial class AO_ListAppsWaitingSmpl : System.Web.UI.Page
{
    static int dir;
    DateTime fromTm;
    DateTime toTm;
    //string MassageST;
    string ConID = "", SCountry = "", AppliedBy = "", CFSLocation = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            GetListWaitingForSampling();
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

    void GetListWaitingForSampling()
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS FOR RE-ASSIGNMENT OF INSPECTION OFFICER.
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
            DataSet ds = client.BindAppListForAppointedInspOfficer(Session["AOID"].ToString());
            client.Close();
            grd_ListAppsWaitSmplg.DataSource = ds.Tables[0];

            grd_ListAppsWaitSmplg.DataBind();
            //drp_Inspectors.DataSource = ds.Tables[1];
            //Session["InsList"] = ds.Tables[1];
            //drp_Inspectors.DataTextField = ds.Tables[1].Columns["INS"].ToString();
            //drp_Inspectors.DataValueField = ds.Tables[1].Columns["INID"].ToString();
            //drp_Inspectors.DataBind();
            //drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));

            drpSrchSourceCountry.DataSource = ds.Tables[3];
            drpSrchSourceCountry.DataTextField = "CNAME";
            drpSrchSourceCountry.DataValueField = "CCODE";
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
    //protected void btn_Submit_Click(object sender, EventArgs e)
    //{
    //    /// <summary>
    //    /// Purpose                     : APPLICATION PROCESS : REASSIGNMENT OF INSPECTION OFFICER
    //    /// Created by                  : MUKESH KUMAR
    //    /// Created on                  : SEP 2012
    //    /// Modification History        : 
    //    /// Modification History        : Comments Added by MUKESH on 25-09-2012
    //    /// </summary>
    //    FSSAI_OfficerClient client = new FSSAI_OfficerClient();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    CommonFunctions CF = new CommonFunctions();
    //    if (ValidateForm())
    //    {
    //        int count = 0;
    //        bool flag = false;
    //        ER.Visible = false;
    //        lbl_ER.Text = "";
    //        foreach (GridViewRow Grow in grd_ListAppsWaitSmplg.Rows)
    //        {
    //            CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
    //            if (chk.Checked == true)
    //            {
    //                flag = true;
    //                count++;
    //            }
    //        }
    //        if (flag == true)
    //        {
    //            string[] AppID = new string[count];
    //            int index = 0;
    //            foreach (GridViewRow Grow in grd_ListAppsWaitSmplg.Rows)
    //            {
    //                CheckBox chk = (CheckBox)Grow.FindControl("chk_Select");
    //                if (chk.Checked == true)
    //                {
    //                    HiddenField hdnCID = (HiddenField)Grow.FindControl("hdnCHK");
    //                    AppID[index++] = hdnCID.Value.ToString();
    //                }
    //            }

    //            client.Open();
    //            int k = client.UpdateBulkAppForAppointInspOfficer(AppID, drp_Inspectors.SelectedValue.ToString(), txt_AppntDT.Text, fromTm.TimeOfDay.ToString(), toTm.TimeOfDay.ToString(), txt_Remarks.Text);
    //            Session["InsName"] = drp_Inspectors.SelectedItem.Text;
    //            client.Close();
    //            if (k == 100)
    //            {
    //                ER.Visible = true;
    //                lbl_ER.Text = "ERROR OCCURRED : LAST ACTION WAS NOT COMPLETED, PLEASE TRY AGAIN LATER.";
    //            }
    //            else
    //            {
    //                GetListWaitingForSampling();
    //                SC_DIV.Visible = true;
    //                lbl_Success.Text = count.ToString() + " APPLICATIONS HAS BEEN RE-ASSIGNED TO INSPECTING OFFICER : " + Session["InsName"].ToString().ToUpper();
    //                Session.Remove("InsName");

    //            }
    //        }

    //    }
    //}
    //bool ValidateForm()
    //{
    //    /// <summary>
    //    /// Purpose                     : VARIOUS VALIDATIONS
    //    /// Created by                  : MUKESH KUMAR
    //    /// Created on                  : SEP 2012
    //    /// Modification History        : 
    //    /// Modification History        : Comments Added by MUKESH on 25-09-2012
    //    /// </summary>
    //    bool flag1 = false;
    //    bool flag = true;
    //    foreach (GridViewRow Grow in grd_ListAppsWaitSmplg.Rows)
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
        string Appinactive_status = "65";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["AOID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            GetListWaitingForSampling();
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


    protected void lnk_ViewApp_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : REDIRECTION TO DETAILED APPLICATION VIEW PAGE
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnCID = (HiddenField)row.FindControl("hdnAppIDL");
        Session["CID_A"] = hdnCID.Value.ToString();
        Response.Redirect("AppView.aspx");
    }
    protected void grd_ListAppsWaitSmplg_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : REDIRECTION TO NEXT PAGE OF THE LIST
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        grd_ListAppsWaitSmplg.PageIndex = e.NewPageIndex;

        if (Sflag == true)
        {
            GetListWaitingForSampling();
        }
        else
        {
            search();
        }
        
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("MyHome.aspx");
    }
    protected void grd_ListAppsWaitSmplg_Sorting(object sender, GridViewSortEventArgs e)
    {
       
        if (Sflag == true)
        {
            GetListWaitingForSampling();
        }
        else
        {
            search();
        }

        DataTable ds = (DataTable)grd_ListAppsWaitSmplg.DataSource;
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

            grd_ListAppsWaitSmplg.DataSource = dvSortedView;
            grd_ListAppsWaitSmplg.DataBind();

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
        /// <summary>
        /// Purpose                     : TO SEARCH THE PREDIRECTION TO DETAILED APPLICATION VIEW PAGE
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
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
            DataSet ds = client.BindAppListForAppointedInspOfficerSearch(myProp);
            client.Close();
            grd_ListAppsWaitSmplg.DataSource = ds.Tables[0];
            grd_ListAppsWaitSmplg.DataBind();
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
        GetListWaitingForSampling();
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
}


