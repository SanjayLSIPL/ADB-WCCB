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

public partial class AO_LstLabClarified : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindLabClarifiedDetails();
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

    protected void gvLabClarified_RowDataBound(object sender,  GridViewRowEventArgs e )
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblConsId = (Label)e.Row.FindControl("lblConsignID");
            GridView gvProducts = (GridView)e.Row.FindControl("gvProducts");

            DataTable dt = new DataTable();
            DataTable dtDetail = (DataTable)Session["Details"];
            DataRow[] foundrows = dtDetail.Select(" ConsigmentID = '" + lblConsId.Text + "' ");

            DataColumn dcImporter = new DataColumn("ComapnyName");
            dt.Columns.Add(dcImporter);
            DataColumn dcInspector = new DataColumn("InspOfficerName");
            dt.Columns.Add(dcInspector);
            DataColumn dcSample = new DataColumn("SampleID");
            dt.Columns.Add(dcSample);
            DataColumn dcLab = new DataColumn("LabName");
            dt.Columns.Add(dcLab);
            DataColumn dcAORmk = new DataColumn("RmrkByAO");
            dt.Columns.Add(dcAORmk);
            DataColumn dcLabRmk = new DataColumn("RmrkByLab");
            dt.Columns.Add(dcLabRmk);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["ComapnyName"].ToString(), foundrows[i]["InspOfficerName"].ToString(), foundrows[i]["SampleID"].ToString(),
                foundrows[i]["LabName"].ToString(), foundrows[i]["RmrkByAO"].ToString(), foundrows[i]["RmrkByLab"].ToString());

            }
            gvProducts.DataSource = dt;
            gvProducts.DataBind();

        }


    }

    protected void gvLabClarified_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvLabClarified.PageIndex = e.NewPageIndex;
        BindLabClarifiedDetails();

    }
    private void BindLabClarifiedDetails()
    {
        /// <summary>
        /// Purpose                     : To bind the List of Application sent for clarification to Lab
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object 
        /// Modification History        : Comments Added by Saroj on 28-02-2013
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "1";
            myProp.AOID = Session["AOID"].ToString();
            client.Open();
            ds = client.GetLabClarifiedDetails(myProp);
            client.Close();
            Session["Details"] = ds.Tables[1];
            //Session["SubDetails"] = ds.Tables[2];
            gvLabClarified.DataSource = ds.Tables[0];
            gvLabClarified.DataBind();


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

    //protected void lnkView_Click(object sender, EventArgs e)
    //{
    //    LinkButton lnkView = (LinkButton)sender;
    //    HiddenField hdnAppId = (HiddenField)lnkView.FindControl("hdnAppID");
    //    Session["CID_A"] = hdnAppId.Value;
    //    Response.Redirect("AppView.aspx", false);

    //}
}
