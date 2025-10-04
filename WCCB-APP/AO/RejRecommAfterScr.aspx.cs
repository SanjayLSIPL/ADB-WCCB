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

public partial class IssueNCCOfScrRejected : System.Web.UI.Page
{
    static int dir;
    string consignmentID = "", SourceC = "", FromDate = "", Todate = "", BOES = "", IECODES = "", BOEFrmDate = "", BOEToDate = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetRejectedListOfApplication();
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
    void GetRejectedListOfApplication()
    {
        /// <summary>
        /// Purpose                     : To list of Application(s) which is rejected in scrutiny. 
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug,2012.
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on Aug,2012.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindRejectedAppForProcess(Session["AOID"].ToString());
            client.Close();
            Sflag = true;
            Session["PRDDetails"] = ds.Tables[4];
            grd_AllScrRejected.DataSource = ds.Tables[3];
            grd_AllScrRejected.DataBind();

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
    protected void grd_AllScrRejected_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView Products = (GridView)e.Row.FindControl("grd_Products");
            HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");
          
            string expression = "App_ID = '" + hdnCID.Value + "'";
            DataRow[] foundrows;
            DataTable dtDet = (DataTable)Session["PRDDetails"];
            foundrows = dtDet.Select(expression);
            DataTable dt = new DataTable();

            DataColumn dcAppID = new DataColumn("App_ID");
            dt.Columns.Add(dcAppID);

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

            DataColumn Item = new DataColumn("Item");
            dt.Columns.Add(Item);

            DataColumn Sr_Num = new DataColumn("Sr_Num");
            dt.Columns.Add(Sr_Num);

            DataColumn CFS = new DataColumn("CFS");
            dt.Columns.Add(CFS);

            DataColumn NORSAM = new DataColumn("NORSAM");
            dt.Columns.Add(NORSAM);

            DataColumn NOSAM = new DataColumn("NOSAM");
            dt.Columns.Add(NOSAM);

            DataColumn CTG = new DataColumn("CTG");
            dt.Columns.Add(CTG);

            DataColumn RSAMReq = new DataColumn("RSAMReq");
            dt.Columns.Add(RSAMReq);

            DataColumn Is_SAMREQ = new DataColumn("Is_SAMREQ");
            dt.Columns.Add(Is_SAMREQ);

            DataColumn Clr_Accepted = new DataColumn("Clr_Accepted");
            dt.Columns.Add(Clr_Accepted);

            DataColumn CreatedBy = new DataColumn("CreatedBy");
            dt.Columns.Add(CreatedBy);

            //Added by mansi on 20.07.2018
            DataColumn Status = new DataColumn("Status");
            dt.Columns.Add(Status);

            // Ended by mansi on 20.07.2018


            for (int i = 0; i < foundrows.Length; i++)
            {
                //dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(),
                //foundrows[i]["HS"].ToString(), foundrows[i]["Item"].ToString(), foundrows[i]["Sr_Num"].ToString(), foundrows[i]["CFS"].ToString(), foundrows[i]["NORSAM"].ToString(),
                //foundrows[i]["NOSAM"].ToString(), foundrows[i]["CTG"].ToString(), foundrows[i]["RSAMReq"].ToString(), foundrows[i]["Is_SAMREQ"].ToString(), foundrows[i]["Clr_Accepted"].ToString(),
                //foundrows[i]["CreatedBy"].ToString());

                dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(),
    foundrows[i]["HS"].ToString(), foundrows[i]["Item"].ToString(), foundrows[i]["Sr_Num"].ToString(), foundrows[i]["CFS"].ToString(), foundrows[i]["NORSAM"].ToString(),
    foundrows[i]["NOSAM"].ToString(), foundrows[i]["CTG"].ToString(), foundrows[i]["RSAMReq"].ToString(), foundrows[i]["Is_SAMREQ"].ToString(), foundrows[i]["Clr_Accepted"].ToString(),
    foundrows[i]["CreatedBy"].ToString(), foundrows[i]["Status"].ToString());  // changed by mansi on 20.07.2018

            }


            Products.DataSource = dt;
            Products.DataBind();
        }
    }
    protected void grd_AllScrRejected_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllScrRejected.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            GetRejectedListOfApplication();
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

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : To search the list of Application(s) which is rejected in scrutiny. 
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug,2012.
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on Aug,2012.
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

        if (txtSrchFDate.Text == "" || txtSrchFDate.Text.Trim() == "DD/MM/YYYY")
        {
            FromDate = "";
        }
        else
        {
            FromDate = txtSrchFDate.Text;
        }

        if (txtSrchTDate.Text == "" || txtSrchTDate.Text.Trim() == "DD/MM/YYYY")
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

        if (txtBOES.Text == "6788XXX")
        {
            BOES = "";
        }
        else
        {
            BOES = txtBOES.Text.Trim();
        }

        if (txtIECODS.Text == "0306001XXX")
        {
            IECODES = "";
        }
        else
        {
            IECODES = txtIECODS.Text.Trim();
        }

        if (txtBOEFrmDate.Text == "" || txtBOEFrmDate.Text == "DD/MM/YYYY")
        {
            BOEFrmDate = "";
        }
        else
        {
            BOEFrmDate = txtBOEFrmDate.Text;
        }


        if (txtBOEToDate.Text == "" || txtBOEToDate.Text == "DD/MM/YYYY")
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

        try
        {
            client.Open();
            DataSet ds = client.BindRejectedAppForProcessSearch(MyProp);
            client.Close();
            Sflag = false;
            Session["PRDDetails"] = ds.Tables[3];
            grd_AllScrRejected.DataSource = ds.Tables[2];
            grd_AllScrRejected.DataBind();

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
        GetRejectedListOfApplication();
        if (Sflag == true)
        {
            ResetSearch();
        }
        else
        {
            Search();
        }
    }
    void ResetSearch()
    {
        txtBOEFrmDate.Text = "";
        txtBOES.Text = "";
        txtBOEToDate.Text = "";
        txtIECODS.Text = "";
        txtSrchAppID.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";

    }
    protected void grd_AllScrRejected_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            GetRejectedListOfApplication();
        }
        else
        {
            Search();
        }

        DataTable ds = (DataTable)grd_AllScrRejected.DataSource;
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

            grd_AllScrRejected.DataSource = dvSortedView;
            grd_AllScrRejected.DataBind();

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
    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        LinkButton lnkNOC = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnkNOC.NamingContainer;
        HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
        HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
        HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
        HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
        HiddenField hdnCFS = (HiddenField)row.FindControl("hdnCFS");
        HiddenField hdnSr_Num = (HiddenField)row.FindControl("hdnSr_Num");

        HiddenField hdnIsSampleReq = (HiddenField)row.FindControl("hdnIsSampleReq");
        HiddenField hdnNoRadSam = (HiddenField)row.FindControl("hdnNoRadSam");
        HiddenField hdnNoSam = (HiddenField)row.FindControl("hdnNoSam");
        HiddenField hdn_CTG = (HiddenField)row.FindControl("hdn_CTG");
        HiddenField hdnNoRadSamReq = (HiddenField)row.FindControl("hdnNoRadSamReq");
        HiddenField hdnClr_Accepted = (HiddenField)row.FindControl("hdnClr_Accepted");
        HiddenField hdnCreatedBy = (HiddenField)row.FindControl("hdnCreatedBy");
        HiddenField hdnStatus = (HiddenField)row.FindControl("hdnStatus"); // Added by mansi on 20.07.2018



        Session["hdnSr_Num"] = hdnSr_Num.Value;
        Session["CFS_NOC"] = hdnCFS.Value;
        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["App_ID"] = hdnAppID.Value;
        Session["Item"] = hdnItem.Value;
        Session["CID_A"] = hdnAppID.Value;

        Session["NoofRadSamples"] = hdnNoRadSam.Value;
        Session["NoofSample"] = hdnNoSam.Value;
        Session["CTG"] = hdn_CTG.Value;
        Session["RadSampleReq"] = hdnNoRadSamReq.Value;
        Session["IsSampleReq"] = hdnIsSampleReq.Value;
        Session["ClrAccepted"] = hdnClr_Accepted.Value;
        Session["CreatedBy"] = hdnCreatedBy.Value;
        Session["Status"] = hdnStatus.Value;  // Added by mansi on 20.07.2018

        Response.Redirect("Process_RejRecommAfterScr.aspx");
    }
}