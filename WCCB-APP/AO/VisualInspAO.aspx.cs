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

public partial class AO_VisualInspAO : System.Web.UI.Page
{
    DataSet ds;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindSampleForVisualInspection();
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

    void BindSampleForVisualInspection()
    {
        /// <summary>
        /// Purpose                     : To List Of Application(s) For Which visual Inspection is not updated.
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
            ds = client.BindAppforUpdateVisualInsp(Session["AOID"].ToString(),"");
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
    protected void GV_Sample_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView GV_SampleDetails = (GridView)e.Row.FindControl("GV_SampleDetails");
            HiddenField hdnApp = (HiddenField)e.Row.FindControl("hdnAppID");
            DataTable dtData = (DataTable)Session["dtData"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = dtData.Select("CID = '" + hdnApp.Value +  "'");
            DataColumn SAM = new DataColumn("SAM");
            dt.Columns.Add(SAM);

            DataColumn PRD = new DataColumn("PRD");
            dt.Columns.Add(PRD);

            DataColumn CNTR = new DataColumn("CNTR");
            dt.Columns.Add(CNTR);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["SAM"].ToString(), foundrows[i]["PRD"].ToString(), foundrows[i]["CNTR"].ToString());
            }

            GV_SampleDetails.DataSource = dt;
            GV_SampleDetails.DataBind();

        }
    }
    protected void GV_Sample_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : REDIRECTION TO NEXT PAGE OF THE LIST
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        GV_Sample.PageIndex = e.NewPageIndex;
        BindSampleForVisualInspection();
    }
    protected void lnkAction_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnApp = (HiddenField)row.FindControl("hdnAppID");
        Session["CID_P"] = hdnApp.Value.ToString();
        Response.Redirect("../AO/PrintSampleID.aspx?Sender=G");
    }
    protected void lnk_UpdateVI_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow Grow = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnAppID = (HiddenField)Grow.FindControl("hdnAppID");
        Session["CID_A"] = hdnAppID.Value.ToString();
        Response.Redirect("UpdateVI.aspx");

    }



}
