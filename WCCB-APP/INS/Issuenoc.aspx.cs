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
using System.Web.Services;
using System.Collections.Generic;

public partial class AO_Issuenoc : System.Web.UI.Page
{
    static int dir;
    string AoID;
    string consignmentID = "", AppliedBy = "", InspectedBy = "", SourceC = "", FromDate = "", Todate = "",SampleID="";
    static bool Sflag;

    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["InspOfficerID"] == null)
        {
            Response.Redirect("~/error.htm");
        }
        else
        {
            AoID = Session["InspOfficerID"].ToString();

            if (!IsPostBack)
            {
                bindApplication();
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
    }
    void bindApplication()
    {
        /// <summary>
        /// Purpose                     : To bind the List of application for issue NOC.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindListNOC(AoID);
            Session["Details"] = ds.Tables[1];
            Session["SubDetails"] = ds.Tables[2];
            client.Close();
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();
            Sflag = true;
            drpSrchSourceCountry.DataSource = ds.Tables[3];
            drpSrchSourceCountry.DataTextField = "Country_Name";
            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));

            drp_Inspectors.DataSource = ds.Tables[4];
            drp_Inspectors.DataTextField = "INS";
            drp_Inspectors.DataValueField = "INID";
            drp_Inspectors.DataBind();
            drp_Inspectors.Items.Insert(0, new ListItem("-Select-", "0"));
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
            
            DataTable dt = new DataTable();
            DataTable dtDetail = (DataTable)Session["Details"];
            DataRow[] foundrows = dtDetail.Select(" App_ID = '" + hdnAppID.Value + "' ");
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
          
            DataColumn Imp = new DataColumn("IMP");
            dt.Columns.Add(Imp);

            DataColumn ITMDES = new DataColumn("ITMDES");
            dt.Columns.Add(ITMDES);

            DataColumn CFSLoc = new DataColumn("CFS");
            dt.Columns.Add(CFSLoc);

            DataColumn INVOICE_SR_NOLoc = new DataColumn("INVOICE_SR_NO");
            dt.Columns.Add(INVOICE_SR_NOLoc);

            DataColumn Lab = new DataColumn("LabName");
            dt.Columns.Add(Lab);

            // Sr_Num added by vishwa case of Bulk Import BOE

            DataColumn Sr_Num = new DataColumn("Sr_Num");
            dt.Columns.Add(Sr_Num);

            DataColumn SampleID = new DataColumn("SampleID");
            dt.Columns.Add(SampleID);
            DataColumn REJFLAG = new DataColumn("REJFLAG");
            dt.Columns.Add(REJFLAG);
            DataColumn RecallFlag = new DataColumn("RECALLFLAG");
            dt.Columns.Add(RecallFlag);

            DataColumn INSPNAME = new DataColumn("INSPNAME");
            dt.Columns.Add(INSPNAME);

            DataColumn NoofSample = new DataColumn("NoofSample");
            dt.Columns.Add(NoofSample);

            DataColumn TestResult = new DataColumn("TestResult");
            dt.Columns.Add(TestResult);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(),
                foundrows[i]["InsOff"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["st"].ToString(), foundrows[i]["InspOff"].ToString(),
                foundrows[i]["HS"].ToString(), foundrows[i]["Item"].ToString(), foundrows[i]["IMP"].ToString(), foundrows[i]["ITMDES"].ToString(),
                foundrows[i]["CFS"].ToString(), foundrows[i]["INVOICE_SR_NO"].ToString(), foundrows[i]["LabName"].ToString(), foundrows[i]["Sr_Num"].ToString(), foundrows[i]["SampleID"].ToString(),
                foundrows[i]["REJFLAG"].ToString(), foundrows[i]["RECALLFLAG"].ToString(), foundrows[i]["INSPNAME"].ToString(), foundrows[i]["NoofSample"].ToString(), foundrows[i]["TestResult"].ToString());
            }
           
            gvProducts.DataSource = dt;
            gvProducts.DataBind();
            #region===================== Merge Column===============================//

            foreach (DataRow dr in dt.Rows)
            {
                if (Convert.ToInt32(dr["NoofSample"].ToString()) > 1)
                {
                    for (int rowIndex = gvProducts.Rows.Count - 2; rowIndex >= 0; rowIndex--)
                    {
                        GridViewRow row = gvProducts.Rows[rowIndex];
                        GridViewRow previousRow = gvProducts.Rows[rowIndex + 1];

                        HiddenField row1 = (HiddenField)gvProducts.Rows[rowIndex].FindControl("hdnItem");
                        HiddenField previousRow1 = (HiddenField)gvProducts.Rows[rowIndex + 1].FindControl("hdnItem");
                        if (row1.Value == previousRow1.Value)
                        {
                            row.Cells[7].RowSpan = previousRow.Cells[7].RowSpan < 2 ? 2 :
                                                    previousRow.Cells[7].RowSpan + 1;
                            previousRow.Cells[7].Visible = false;
                        }
                       
                    }
                }
            }
            #endregion

        }
    }
    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            LinkButton lnkNoc = (LinkButton)e.Row.FindControl("lnk_deadApp");
            lnkNoc.Attributes.Add("OnClientClick", "javascript: return validate(" + hdnAppID.Value + ")");
             HyperLink lnkHy = (HyperLink)e.Row.FindControl("Hy");

             //*******Added By Jitendra as on 10.03.2015**********************//
             Label lblSampleID = (Label)e.Row.FindControl("lblSampleID");

             HiddenField hdnRejFlag = (HiddenField)e.Row.FindControl("hdnRejFlag");
             HiddenField hdnRecallFlag = (HiddenField)e.Row.FindControl("hdnRecallFlag");
        
             HyperLink HyTO = (HyperLink)e.Row.FindControl("HyTO");
             HyperLink HyAO = (HyperLink)e.Row.FindControl("HyAO");
             Label lblbrk = (Label)e.Row.FindControl("lblbrk");
             HiddenField hdnNoSam = (HiddenField)e.Row.FindControl("hdnNoSample");
             HiddenField hdnTestRSLT = (HiddenField)e.Row.FindControl("hdnTestRSLT");
             if (!string.IsNullOrEmpty(Convert.ToString(hdnRejFlag.Value)) && !string.IsNullOrEmpty(Convert.ToString(hdnRecallFlag.Value)))
             {

                 if (hdnRejFlag.Value == "Y")
                 {
                     HyTO.Visible = true;
                     HyAO.Visible = false;
                     lnkHy.Visible = false;
                     lblbrk.Visible = false;
                 }
                 else if (hdnRecallFlag.Value == "Y")
                 {
                     HyTO.Visible = false;
                     HyAO.Visible = true;
                     lnkHy.Visible = false;
                     lblbrk.Visible = false;
                 }
                 else if (Convert.ToInt32(hdnNoSam.Value) == 1 && hdnTestRSLT.Value=="PASS")
                 {

                     HyTO.Visible = false;
                     HyAO.Visible = false;
                     lnkHy.Visible = false;
                     lblbrk.Visible = false;
                 }
                 else
                 {

                     HyTO.Visible = false;
                     HyAO.Visible = false;
                     lnkHy.Visible = false;
                     lblbrk.Visible = false;
                 }
             }
             
             
             //***************************End**********************************//

        }
    }
    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvApplication.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            bindApplication();
        }
        else
        {
            Search();
        }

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
        HiddenField INVOICE_SR_NO= (HiddenField)row.FindControl("hdnINVOICE_SR_NO");

        //--Code Added by vishwa For Bulk Import Without BOE

        HiddenField hdnSr_Num = (HiddenField)row.FindControl("hdnSr_Num");
        Session["hdnSr_Num"] = hdnSr_Num.Value;

        //------------------------------------------------------
    
        Session["CFS_NOC"] = hdnCFS.Value;
        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["App_ID"] = hdnAppID.Value;
        Session["Item"] = hdnItem.Value;
        Session["INVOICE_SR_NO"] = INVOICE_SR_NO.Value;
        Session["RejRecomm"] = "N";
       
        Response.Redirect("NOC.aspx");

    }
    protected void lnk_deadApp_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To make the inactive to the application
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
        string Appinactive_status = "31";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["InspOfficerID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            bindApplication();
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
        /// Purpose                     : To search the application(s) which noc is pending.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty MyProp = new FSSAIProperty();
        DataSet ds = new DataSet();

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

        if (TxtBOE.Text == "Bill of Entry" || TxtBOE.Text == "")
        {
            MyProp.BOE = "";
        }

        else
        {
            MyProp.BOE = TxtBOE.Text.Trim();
        }
        if (txtSampleID.Text == "" || txtSampleID.Text == "Sample ID")
        {
            SampleID = "";
        }
        else
        {
            SampleID = txtSampleID.Text.Trim();
        }

        MyProp.AOID = AoID;
        MyProp.ConsignmentID = consignmentID;
        MyProp.AppliedBy = AppliedBy;
        MyProp.Inspector = InspectedBy;
        MyProp.Country = SourceC;
        MyProp.AppliedFDate = FromDate;
        MyProp.AppliedTDate = Todate;
        MyProp.SampleID = SampleID;
        try
        {
            client.Open();
            ds = client.SearchBindListNOC(MyProp);
            Session["Details"] = ds.Tables[1];
            Session["SubDetails"] = ds.Tables[2];
            Sflag = false;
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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        bindApplication();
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
        TxtBOE.Text = "";

    }
    protected void gvApplication_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            bindApplication();
        }
        else
        {
            Search();
        }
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
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To insert the TO assignment detail of the application(s)
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        SendMail mail = new SendMail();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            int i = client.SampleAssignTO("14", hdnSample.Value, drp_Inspectors.SelectedValue, txtRemark.Text, Session["InspOfficerID"].ToString());
            client.Close();

            if (i == 1)
            {
                SC_DIV.Visible = true;
                lbl_Success.Text = hdnSample.Value + " has been Assigned to " + drp_Inspectors.SelectedItem.Text; ;
                bindApplication();
            }
            else
            { SC_DIV.Visible = false; }
           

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
   
    [WebMethod]
   
    public static UserDetails[] ShowLogDtails(string SampleId)
    {
        /// <summary>
        /// Purpose                     : To show the TO assignment log detail of the application(s)
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        List<UserDetails> details = new List<UserDetails>();
        details.Clear();
            client.Open();
            ds = client.ShowLogDtails(SampleId);
            client.Close();
            if (ds.Tables.Count > 0)
            {
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
              
                foreach (DataRow dtrow in dt.Rows)
                {
                    UserDetails user = new UserDetails();
                    user.sampleid = dtrow["SampleID"].ToString();
                    user.Name = dtrow["NAME"].ToString();
                    user.AssgnDt = dtrow["ASSIGMENT_DT"].ToString();
                    user.RejDt = dtrow["REJ_DATE"].ToString();
                    user.RejRMK = dtrow["REJRMK"].ToString();
                    user.RecallDt = dtrow["RECALL_DATE"].ToString();
                    user.RecallRMK = dtrow["Recall_RMK"].ToString();
                  
                    details.Add(user);
                }


               
            }

            return details.ToArray();
     
    }
    public class UserDetails
{
    public string sampleid { get; set; }
    public string Name { get; set; }
    public string AssgnDt { get; set; }
    public string RejDt { get; set; }
    public string RecallDt { get; set; }
    public string RecallRMK { get; set; }
    public string RejRMK { get; set; }
}

}
