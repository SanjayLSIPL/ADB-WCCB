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

public partial class AO_Recall_NOC : System.Web.UI.Page
{
    static int dir;
    string AOID;
    string consignmentID = "", AppliedBy = "", InspectedBy = "", SourceC = "", FromDate = "", Todate = "",SampleID="";
    static bool Sflag;

    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["AOID"]  == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            AOID = Session["AOID"].ToString();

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
        /// Purpose                     : To get the all  application(s) which is pending to be recalled.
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
            ds = client.BindListRecallNOC(AOID);
            if (ds.Tables.Count > 0)
            {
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

            DataColumn Lab = new DataColumn("LabName");
            dt.Columns.Add(Lab);

            // Sr_Num added by vishwa case of Bulk Import BOE

            DataColumn Sr_Num = new DataColumn("Sr_Num");
            dt.Columns.Add(Sr_Num);

            DataColumn SampleID = new DataColumn("SampleID");
            dt.Columns.Add(SampleID);

            DataColumn ASSIGNID = new DataColumn("ASSIGNID");
            dt.Columns.Add(ASSIGNID);

            DataColumn InspOfficerID = new DataColumn("InspOfficerID");
            dt.Columns.Add(InspOfficerID);

            DataColumn TONAME = new DataColumn("TONAME");
            dt.Columns.Add(TONAME);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(),
                foundrows[i]["InsOff"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["st"].ToString(), foundrows[i]["InspOff"].ToString(),
                foundrows[i]["HS"].ToString(), foundrows[i]["Item"].ToString(), foundrows[i]["IMP"].ToString(), foundrows[i]["ITMDES"].ToString(),
                foundrows[i]["CFS"].ToString(), foundrows[i]["LabName"].ToString(), foundrows[i]["Sr_Num"].ToString(),
                 foundrows[i]["SampleID"].ToString(), foundrows[i]["ASSIGNID"].ToString(), foundrows[i]["InspOfficerID"].ToString(), foundrows[i]["TONAME"].ToString());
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
        if (Sflag == true)
        {
            bindApplication();
        }
        else
        {
            Search();
        }

    }
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To insert the all  application(s) for recall by the AO.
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
            if (CheckSampleStatus(hdnSample.Value) == true)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('The sample cannot be recalled as TO has already processed the sample.')", true);
                bindApplication();
              
            }
            else
            {
                client.Open();
                int i = client.UpdateRecallStatus(hdnSample.Value, txtRemark.Text.Trim());
                client.Close();

                if (i == 1)
                {
                    SC_DIV.Visible = true;
                    lbl_Success.Text = hdnSample.Value + " has been Recalled Successfully.";
                    bindApplication();
                }
                else
                { SC_DIV.Visible = false; }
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
   
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }

    void Search()
    {
        /// <summary>
        /// Purpose                     : To search the all  application(s) which is pending for recalled.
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
        if (txtSampleID.Text.Trim() == "Sample ID" || txtSampleID.Text == "")
        {
            SampleID = "";
        }

        else
        {
            SampleID = txtSampleID.Text.Trim();
        }

        MyProp.AOID = AOID;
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
            ds = client.SearchBindRecallListNOC(MyProp);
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
            //CF.WCFProxyHandlingContracts(ref client);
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
    protected bool CheckSampleStatus(string Sampleid)
    {
        /// <summary>
        /// Purpose                     : To search the all  application(s) which is pending for recalled.
        /// Created by                  : FICS Development Team
        /// Created on                  : May 2015
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By jitendra on May 2015.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        bool boolFlag = client.CheckSampleStatus(Sampleid);
        client.Close();
        return boolFlag;

    }
}
