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


public partial class AO_SampleSubmittedtoLab : System.Web.UI.Page
{
    static int dir;
    string ConID = "", SCountry = "", AppliedBy = "", InspName = "";
    static bool Sflag;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            BindSampleSubmittedToLab();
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
    private void BindSampleSubmittedToLab()
    {
        /// <summary>
        /// Purpose                     : To get List of  Application(s) which sample is submitted to lab by AO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            Sflag = true;
            client.Open();
            ds = client.BindSampleListSubmittedToLab(Session["AOID"].ToString());
            client.Close();
            Session["dsDetails"] = ds.Tables[1];
            GV_Sample.DataSource = ds.Tables[0];
            GV_Sample.DataBind();

            drpSrchSourceCountry.DataSource = ds.Tables[2];
            drpSrchSourceCountry.DataTextField = "CNAME";
            drpSrchSourceCountry.DataValueField = "CCODE";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
            //**************Added by Jitendra as on 05.06.2015****************//
            drpSrchLabName.DataSource = ds.Tables[3];
            drpSrchLabName.DataTextField = "LNM";
            drpSrchLabName.DataValueField = "LID";
            drpSrchLabName.DataBind();
            drpSrchLabName.Items.Insert(0, new ListItem("Select", "0"));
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
    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton lnkAction = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnkAction.NamingContainer;
        HiddenField hdnApp = (HiddenField)row.FindControl("hdnApp");
        Session["CID_A"] = hdnApp.Value;
        //************Added By Jitendra as on 06.06.2015*********************// 
        //Response.Redirect("AppView.aspx");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "window.open('AppView.aspx');", true);
    }
    protected void GV_Sample_DataBound1(object sender, EventArgs e)
    {
        GridView gvProducts = (GridView)sender;


        #region Merge Rows
        for (int rowIndex = gvProducts.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow gvRow = gvProducts.Rows[rowIndex];
            GridViewRow gvPreviousRow = gvProducts.Rows[rowIndex + 1];

            Label lblCID = (Label)gvRow.FindControl("lblAppID");
            Label lblCIDPrev = (Label)gvPreviousRow.FindControl("lblAppID");

            if (lblCID.Text == lblCIDPrev.Text)
            {
                gvPreviousRow.Visible = false;
            }

        }
        
        #endregion
    }
    protected void GV_Sample_DataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView GV_SampleDetails = (GridView)e.Row.FindControl("GV_SampleDetails");

            HiddenField hdnApp = (HiddenField)e.Row.FindControl("hdnApp");
            HiddenField hdn_HS = (HiddenField)e.Row.FindControl("hdn_HS");
            HiddenField hdn_Sam = (HiddenField)e.Row.FindControl("hdn_Sam");
            DataTable dt = new DataTable();
            DataTable dtDet = (DataTable)Session["dsDetails"];
            DataRow[] foundrows = dtDet.Select("CID = '" + hdnApp.Value + "'");

            DataColumn SAM = new DataColumn("SAM");
            dt.Columns.Add(SAM);

            DataColumn LAB = new DataColumn("LAB");
            dt.Columns.Add(LAB);

            DataColumn DT = new DataColumn("DT");
            dt.Columns.Add(DT);

            DataColumn BOE = new DataColumn("BillofEntry");
            dt.Columns.Add(BOE);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["SAM"].ToString(), foundrows[i]["LAB"].ToString(), foundrows[i]["DT"].ToString(),
                foundrows[i]["BillofEntry"].ToString());
            }
            GV_SampleDetails.DataSource = dt;
            GV_SampleDetails.DataBind();


        }
    }
    protected void GV_Sample_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Sample.PageIndex = e.NewPageIndex;
        if (Sflag == false)
        {
            Search();
        }
        else
        {
            BindSampleSubmittedToLab();
            GV_Sample.PageSize = 50;
        }
    }
    protected void GV_Sample_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            BindSampleSubmittedToLab();
        }
        else
        {
            Search();
        }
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
        /// Purpose                     : To search the List of  Application(s) which sample is submitted to lab by AO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        FSSAIProperty MyProp = new FSSAIProperty();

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
        if (txtInspName.Text == "CFS Location" || txtInspName.Text == "")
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
        if (drpSrchLabName.SelectedIndex.ToString() == "0")
        {
            MyProp.LabName = "";
        }
        else
        {
            MyProp.LabName = drpSrchLabName.SelectedValue.ToString();
        }
        if (txtSrchFDate.Text == "" || txtSrchFDate.Text == "DD/MM/DDDD")
        {
            MyProp.SubmissionFrmDt = "";
        }
        else
        {
            MyProp.SubmissionFrmDt = txtSrchFDate.Text;
        }

        if (txtSrchTDate.Text == "" || txtSrchTDate.Text == "DD/MM/DDDD")
        {
            MyProp.SubmissionTDt = "";
        }

        else
        {
            MyProp.SubmissionTDt = txtSrchTDate.Text;
        }

        MyProp.AOID = Session["AOID"].ToString();
        MyProp.ConsignmentID = ConID.Trim();
        MyProp.Country = SCountry;
        MyProp.AppliedBy = AppliedBy.Trim();
        MyProp.Inspector = InspName.Trim();


        try
        {
            Sflag = false;
            client.Open();
            ds = client.BindSampleListSubmittedToLabSearch(MyProp);
            client.Close();
            Session["dsDetails"] = ds.Tables[1];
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
        BindSampleSubmittedToLab();
        Reset();
    }
    void Reset()
    {
        txtConsignmentID.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        txtAppliedBy.Text = "";
        txtInspName.Text = "";
        TxtBOE.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        drpSrchLabName.SelectedValue = "0";
    }

}
