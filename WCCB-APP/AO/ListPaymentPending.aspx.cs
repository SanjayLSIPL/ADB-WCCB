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
using FSSAI_Officer;

public partial class AO_MIS_ListPaymentPending : System.Web.UI.Page
{
    static int dir;
    string consignmentID = "", SourceC = "", FromDate = "", Todate = "", BOES = "", IECODES = "", BOEFrmDate = "", BOEToDate = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        //Session["AOID"] = "AO000008";
        if (!IsPostBack)
        {
            GetSCRTZListOfApplication();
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
    void GetSCRTZListOfApplication()
    {
        /// <summary>
        /// Purpose                     : To List Of pending payment Application(s) detail.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindWaitPaymentAppS(Session["AOID"].ToString());
            client.Close();
            Sflag = true;
            Session["PRDDetails"] = ds.Tables[1];
            grd_AllScrutnized.DataSource = ds.Tables[0];
            grd_AllScrutnized.DataBind();

            drpSrchSourceCountry.DataSource = ds.Tables[2];
            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataTextField = "Country_Name";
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected void grd_AllScrutnized_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView Products = (GridView)e.Row.FindControl("grd_Products");
            HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");

            string expression = "ConsignmentID = '" + hdnCID.Value + "'";
            DataRow[] foundrows;
            DataTable dtDet = (DataTable)Session["PRDDetails"];
            foundrows = dtDet.Select(expression);
            DataTable dt = new DataTable();

            DataColumn IMP = new DataColumn("IMP");
            dt.Columns.Add(IMP);

            DataColumn BOE = new DataColumn("BOE");
            dt.Columns.Add(BOE);

            DataColumn BOED = new DataColumn("BOED");
            dt.Columns.Add(BOED);

            DataColumn PRD = new DataColumn("PRD");
            dt.Columns.Add(PRD);

            DataColumn HS = new DataColumn("HS");
            dt.Columns.Add(HS);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(), foundrows[i]["HS"].ToString());
            }

            Products.DataSource = dt;
            Products.DataBind();
        }
    }
    protected void grd_AllScrutnized_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllScrutnized.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            GetSCRTZListOfApplication();
        }
        else
        {
            Search();
        }
    }
    protected void lnk_View_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnCID = (HiddenField)row.FindControl("hdnAppIDL");
        Session["CID_A"] = hdnCID.Value.ToString();
        Response.Redirect("AppView.aspx");
    }

    protected void lnk_deadApp_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To make the inactive Of pending payment Application(s) .
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        LinkButton lnk = (LinkButton)sender;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        HiddenField hdnApp = (HiddenField)lnk.FindControl("hdnAppIDL");
        string Chk = "2";
        string App_status = "D";
        string Appinactive_status = "3";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["AOID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            GetSCRTZListOfApplication();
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


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }

    void Search()
    {
        /// <summary>
        /// Purpose                     : To search the  Application(s) which payment is pending .
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty MyProp = new FSSAIProperty();

        if (txtSrchAppID.Text == "" || txtSrchAppID.Text.Trim() == "ICA2012110000XXXX")
        {
            consignmentID = "";
        }
        else
        {
            consignmentID = txtSrchAppID.Text.Trim();
        }

        if (txtSrchFDate.Text == "" || txtSrchFDate.Text.Trim() == "DD/MM/DDDD")
        {
            FromDate = "";
        }
        else
        {
            FromDate = txtSrchFDate.Text;
        }

        if (txtSrchTDate.Text == "" || txtSrchTDate.Text.Trim() == "DD/MM/DDDD")
        {
            Todate = "";
        }

        else
        {
            Todate = txtSrchTDate.Text;
        }
        if (drpSrchSourceCountry.SelectedValue.ToString() == "0")
        {
            SourceC = "";
        }
        else
        {
            SourceC = drpSrchSourceCountry.SelectedValue.ToString();
        }

        if (txtBOES.Text == "6788XXX" || txtBOES.Text == "")
        {
            BOES = "";
        }
        else
        {
            BOES = txtBOES.Text.Trim();
        }

        if (txtIECODS.Text == "0306001XXX" || txtIECODS.Text == "")
        {
            IECODES = "";
        }
        else
        {
            IECODES = txtIECODS.Text.Trim();
        }

        if (txtBOEFrmDate.Text == "DD/MM/DDDD" || txtBOEFrmDate.Text=="")
        {
            BOEFrmDate = "";
        }
        else
        {
            BOEFrmDate = txtBOEFrmDate.Text;
        }

        if (txtBOEToDate.Text == "DD/MM/DDDD" || txtBOEToDate.Text=="")
        {
            BOEToDate = "";
        }
        else
        {
            BOEToDate = txtBOEToDate.Text;
        }

        MyProp.AOID = Session["AOID"].ToString();
        MyProp.ConsignmentID = consignmentID;
        MyProp.Country = SourceC;
        MyProp.BOE = BOES;
        MyProp.IECode = IECODES;
        MyProp.BOEFromDate = BOEFrmDate;
        MyProp.BOEToDate = BOEToDate;
        MyProp.AppliedFDate = FromDate;
        MyProp.AppliedTDate = Todate;
        // Added by Nandan Rai date(06/02/2016) for search PADS from PADS or NON-PADS
        MyProp.PADR = Ddl_PADR.SelectedValue;
        // End Nandan Rai

        try
        {
            client.Open();
            DataSet ds = client.BindWaitPaymentAppSSearch(MyProp);
            client.Close();
            Session["PRDDetails"] = ds.Tables[1];
            grd_AllScrutnized.DataSource = ds.Tables[0];
            grd_AllScrutnized.DataBind();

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
        GetSCRTZListOfApplication();
        ResetSearch();
    }
    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     : This function used to Reset all search control .
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        txtBOEFrmDate.Text = "";
        txtBOES.Text = "";
        txtBOEToDate.Text = "";
        txtIECODS.Text = "";
        txtSrchAppID.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        // Added By nandan rai date(06/01/2016) 
        Ddl_PADR.SelectedIndex = 0;
        // End Nandan Rai
    }
    protected void grd_AllScrutnized_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            GetSCRTZListOfApplication();
        }
        else
        {
            Search();
        }
        DataTable ds = (DataTable)grd_AllScrutnized.DataSource;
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

            grd_AllScrutnized.DataSource = dvSortedView;
            grd_AllScrutnized.DataBind();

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
}
