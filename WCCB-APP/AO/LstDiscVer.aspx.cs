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


public partial class AO_LstDiscVer : System.Web.UI.Page
{
    static int dir;
    string AoID;
    string consignmentID = "", AppliedBy = "", InspectedBy = "", SourceC = "", FromDate = "", Todate = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        AoID = Session["AOID"].ToString();
        if (!IsPostBack)
        {

            BindDiscApp();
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

    private void BindDiscApp()
    {

        /// <summary>
        /// Purpose                     : To bind the List of  application which has discreapancy.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Saroj on 30-12-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {

            client.Open();
            //ds = client.BindListNOC(AoID, consignmentID, AppliedBy, InspectedBy, SourceC, FromDate, Todate);
            ds = client.GetDiscApp(AoID);
            Session["Details"] = ds.Tables[1];
            Session["SubDetails"] = ds.Tables[2];
            client.Close();
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();

            //drpSrchSourceCountry.DataSource = ds.Tables[3];
            //drpSrchSourceCountry.DataTextField = "Country_Name";
            //drpSrchSourceCountry.DataValueField = "Country_Code";
            //drpSrchSourceCountry.DataBind();
            //drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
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
    protected void gvApplication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            GridView gvProducts = (GridView)e.Row.FindControl("gvProducts");
            HiddenField hdnVerified = (HiddenField)e.Row.FindControl("hdnVerify");
            HiddenField hdnDisc = (HiddenField)e.Row.FindControl("hdnDisc");
            Label lblVStatus = (Label)e.Row.FindControl("lblVerifySts");

            HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdnItemCode");

            DataTable dt = new DataTable();
            DataTable dtDetail = (DataTable)Session["Details"];
            DataRow[] foundrows = dtDetail.Select(" App_ID = '" + hdnAppID.Value + "' and Item= '" + hdnItem.Value + "' ");
            DataColumn dcAppID = new DataColumn("App_ID");
            dt.Columns.Add(dcAppID);

            DataColumn dcImporter = new DataColumn("Importer");
            dt.Columns.Add(dcImporter);


            DataColumn dcBOE = new DataColumn("BOE");
            dt.Columns.Add(dcBOE);

            DataColumn dcInsOff = new DataColumn("InsOff");
            dt.Columns.Add(dcInsOff);

            DataColumn dcPrd = new DataColumn("Prd");
            dt.Columns.Add(dcPrd);

            DataColumn dcStatus = new DataColumn("st");
            dt.Columns.Add(dcStatus);

            DataColumn dcinsOff = new DataColumn("InspOff");
            dt.Columns.Add(dcinsOff);

            DataColumn dcHS = new DataColumn("HS");
            dt.Columns.Add(dcHS);

            DataColumn Item = new DataColumn("Item");
            dt.Columns.Add(Item);

            //DataColumn Sampling = new DataColumn("Sampling");
            //dt.Columns.Add(Sampling);

            DataColumn Imp = new DataColumn("IMP");
            dt.Columns.Add(Imp);

            DataColumn ITMDES = new DataColumn("ITMDES");
            dt.Columns.Add(ITMDES);
            //******* Added By Jitendra as on 08.12.2015*********************//
            DataColumn Sr_Num = new DataColumn("Sr_Num");
            dt.Columns.Add(Sr_Num);
            //***************End*****************************************//
            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["InsOff"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["st"].ToString(), foundrows[i]["InspOff"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["Item"].ToString(), foundrows[i]["IMP"].ToString(),
                    foundrows[i]["ITMDES"].ToString(), foundrows[i]["Sr_Num"].ToString());
            }
            if (hdnVerified.Value == "" && hdnDisc.Value == "")
            {

                lblVStatus.Text = "Not Verified";

            }

            else if (hdnVerified.Value == "Y" && hdnDisc.Value == "Y")
            {

                lblVStatus.Text = "Verified";

            }

            else if (hdnVerified.Value == "Y" && hdnDisc.Value == "N")
            {

                lblVStatus.Text = "Verified";



            }


            gvProducts.DataSource = dt;
            gvProducts.DataBind();

        }
    }
    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            LinkButton lnkNoc = (LinkButton)e.Row.FindControl("lnk_deadApp");
            lnkNoc.Attributes.Add("OnClientClick", "javascript: return validate(" + hdnAppID.Value + ")");

        }
    }

    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvApplication.PageIndex = e.NewPageIndex;
        BindDiscApp();
    }
    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        LinkButton lnkNOC = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnkNOC.NamingContainer;
        HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
        HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
        HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
        HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");

        //--Code Added by jitendra as on 08122015 For Bulk Import Without BOE

        HiddenField hdnSr_Num = (HiddenField)row.FindControl("hdnSr_Num");
        Session["hdnSr_Num"] = hdnSr_Num.Value;
        Session["RejRecomm"] = "N";
       
        //------------------------------------------------------
        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["App_ID"] = hdnAppID.Value;
        Session["Item"] = hdnItem.Value;
        Response.Redirect("NOC.aspx");

    }
    protected void lnk_deadApp_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        HiddenField hdnApp = (HiddenField)lnk.FindControl("hdnAppID");
        string Chk = "2";
        string App_status = "D";
        string Appinactive_status = "";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["AOID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            BindDiscApp();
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

    #region Search
    /*
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }

    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindDiscApp();
        ResetSearch();
    }
    void ResetSearch()
    {
        txtApplicantName.Text = "";
        txtInspectedBy.Text = "";
        txtSrchAppID.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";

    }

    void Search()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty MyProp = new FSSAIProperty();
        DataSet ds = new DataSet();
        AoID = Session["AOID"].ToString();
        if (txtSrchAppID.Text == "" || txtSrchAppID.Text == "ICA2012110000XXXX")
        {
            consignmentID = "";
        }
        else
        {
            consignmentID = txtSrchAppID.Text.Trim();
        }

        if (txtSrchFDate.Text == "" || txtSrchFDate.Text == "DD/MM/DDDD")
        {
            FromDate = "";
        }
        else
        {
            FromDate = txtSrchFDate.Text;
        }

        if (txtSrchTDate.Text == "" || txtSrchTDate.Text == "DD/MM/DDDD")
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

        if (txtApplicantName.Text == "Company Name of Applicant")
        {
            AppliedBy = "";
        }
        else
        {
            AppliedBy = txtApplicantName.Text.Trim();
        }

        if (txtInspectedBy.Text == "Inspection Officer Name")
        {
            InspectedBy = "";
        }
        else
        {
            InspectedBy = txtInspectedBy.Text.Trim();
        }
        MyProp.ConsignmentID = consignmentID;
        MyProp.Country = SourceC;
        MyProp.AppliedFDate = FromDate;
        MyProp.AppliedTDate = Todate;
        MyProp.AppliedBy = AppliedBy;
        MyProp.Inspector = InspectedBy;
        MyProp.AOID = AoID;

        try
        {
            client.Open();
            ds = client.GetDiscAppSearch(MyProp);
            Session["Details"] = ds.Tables[1];
            Session["SubDetails"] = ds.Tables[2];
            client.Close();
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();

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
    */
    #endregion

    protected void gvApplication_Sorting(object sender, GridViewSortEventArgs e)
    {
        BindDiscApp();
        DataTable ds = (DataTable)gvApplication.DataSource;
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

            gvApplication.DataSource = dvSortedView;
            gvApplication.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }
    private string getSortDirectionString(SortDirection sortDireciton)
    {
        /// <summary>
        /// Purpose                     : This function used to shorting of data.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Saroj on 30-12-2012
        /// </summary>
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
