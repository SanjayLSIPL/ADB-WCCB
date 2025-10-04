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
using System.Globalization;
public partial class AO_SampleNotFitLOG : System.Web.UI.Page
{
    DataSet ds;
    static bool Sflag;
    string ConID = "", HSCode = "", AppliedBy = "", InspName = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!Page.IsPostBack)
        {
            BindSampleForSumissionToLab();
           
            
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
    
    void BindSampleForSumissionToLab()
    {
        /// <summary>
        /// Purpose                     : To bind the List Of Application(s)  Which sample not fit by Lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            Sflag = true;
            client.Open();
            ds = client.BindSampleNotFitForAnalysis(Session["AOID"].ToString());
            client.Close();

            Session["dtData"] = ds.Tables[4];
            GV_Sample.DataSource = ds.Tables[3];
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
    protected void GV_Sample_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView GV_SampleDetails = (GridView)e.Row.FindControl("GV_SampleDetails");
            HiddenField hdninspectorid = (HiddenField)e.Row.FindControl("hdninspectorid");

            HiddenField hdnApp = (HiddenField)e.Row.FindControl("hdnAppID");
            HiddenField HdnCFSLocation = (HiddenField)e.Row.FindControl("HdnCFSLocation");
            //HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdnItem");

            DataTable dtData = (DataTable)Session["dtData"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = dtData.Select(" AppID = '" + hdnApp.Value + "' AND CFSLocation = '" + HdnCFSLocation.Value + "' ");
            DataColumn SPrd = new DataColumn("Prd");
            dt.Columns.Add(SPrd);

            DataColumn dcSamID = new DataColumn("SamID");
            dt.Columns.Add(dcSamID);

            DataColumn dcImporter = new DataColumn("Importer");
            dt.Columns.Add(dcImporter);

            DataColumn dcContainer = new DataColumn("Container");
            dt.Columns.Add(dcContainer);

            DataColumn conid = new DataColumn("AppID");
            dt.Columns.Add(conid);

            DataColumn ItemCode = new DataColumn("ItemCode");
            dt.Columns.Add(ItemCode);

            DataColumn CFSLocation = new DataColumn("CFSLocation");
            dt.Columns.Add(CFSLocation);




            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["Prd"].ToString(), foundrows[i]["SamID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["Container"].ToString(),
                  foundrows[i]["AppID"].ToString(), foundrows[i]["ItemCode"].ToString(), foundrows[i]["CFSLocation"].ToString());
            }

            GV_SampleDetails.DataSource = dt;
            GV_SampleDetails.DataBind();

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
   

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : To Search the List Of Application(s)  Which sample not fit by Lab.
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
            ds = client.BindSampleNotFitForAnalysisSearch(MyProp);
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
}