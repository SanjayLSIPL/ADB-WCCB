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
using InspectionOfficer;
using FSSAI_ImportLogin;

public partial class AO_SampleAckByLab : System.Web.UI.Page
{
    bool flag = false;
    //static bool Sflag;
    static int dir;
    string ConID = "", HSCode = "", AppliedBy = "", InspName = "";
    static bool Sflag;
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
        if (!Page.IsPostBack)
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
            BindSampleForSumissionToLab();
            dir = 1;
        }
    }

    /// <summary>
    /// Purpose                     : To Get the list of application for which lab has acknowlodged the samples.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    void BindSampleForSumissionToLab()
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindSampleAcknowledgeByLab(Session["AOID"].ToString());
            client.Close();
            Sflag = true;
            Session["dtData"] = ds.Tables[1];
            GV_Sample.DataSource = ds.Tables[0];
            GV_Sample.DataBind();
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

    protected void lnk_deadApp_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To make the Application(s) inactive For Which sample has to be acknowledged by lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        LinkButton lnk = (LinkButton)sender;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        HiddenField hdnApp = (HiddenField)lnk.FindControl("hdnAppID");
        string Chk = "2";
        string App_status = "D";
        string Appinactive_status = "69";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["AOID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            BindSampleForSumissionToLab();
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

    protected void GV_Sample_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Sample.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindSampleForSumissionToLab();
        }
        else
        {
            Search();
        }
    }
    protected void lnk_APPID_Process_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnk.FindControl("hdnAppID");
        Session["ConsignmentID"] = hdnAppID.Value;
        Response.Redirect("AppView.aspx");
    }


    protected void GV_Sample_Sorting(object sender, GridViewSortEventArgs e)
    {
        BindSampleForSumissionToLab();
        DataTable ds = (DataTable)GV_Sample.DataSource;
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

            GV_Sample.DataSource = dvSortedView;
            GV_Sample.DataBind();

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
        Search();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : To search the List Of Application(s)  Which sample has to be acknowledged by lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty MyProp = new FSSAIProperty();
        DataSet ds = new DataSet();

        if (txtConsignmentID.Text == "ICA20110600XXXXXX" || txtConsignmentID.Text == "")
        {
            ConID = "";
        }
        else
        {
            ConID = txtConsignmentID.Text;
        }
        if (txtHSCode.Text == "" || txtHSCode.Text == "010511XX")
        {
            HSCode = "";
        }
        else
        {
            HSCode = txtHSCode.Text;
        }
        if (txtAppliedBy.Text == "Company Name" || txtAppliedBy.Text == "")
        {
            AppliedBy = "";
        }
        else
        {
            AppliedBy = txtAppliedBy.Text;
        }
        if (txtInspName.Text == "Inspector Name" || txtInspName.Text == "")
        {
            InspName = "";
        }
        else
        {
            InspName = txtInspName.Text;
        }
        if (TxtBOE.Text == "Bill of Entry" || TxtBOE.Text == "")
        {
            MyProp.BOE = "";
        }

        else
        {
            MyProp.BOE = TxtBOE.Text.Trim();
        }

        MyProp.ConsignmentID = ConID.Trim();
        MyProp.HSCodePrdct = HSCode.Trim();
        MyProp.Inspector = InspName.Trim();
        MyProp.AppliedBy = AppliedBy.Trim();
        MyProp.AOID = Session["AOID"].ToString();

        try
        {
            Sflag = false;
            client.Open();
            ds = client.BindSampleAcknowledgeByLabSearch(MyProp);
            client.Close();
            Session["dtData"] = ds.Tables[1];
            GV_Sample.DataSource = ds.Tables[0];
            GV_Sample.DataBind();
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
        BindSampleForSumissionToLab();
        Reset();
    }
    void Reset()
    {
        txtConsignmentID.Text = "";
        txtHSCode.Text = "";
        txtAppliedBy.Text = "";
        txtInspName.Text = "";
        TxtBOE.Text = "";
    }
    protected void lnkAction_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
        Session["CID_A"] = hdnAppID.Value;
        Response.Redirect("AppView.aspx");
    }

}
