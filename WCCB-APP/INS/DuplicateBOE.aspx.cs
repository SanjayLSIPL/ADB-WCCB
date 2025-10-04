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

public partial class AO_DuplicateBOE : System.Web.UI.Page
{
    string BOE;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        BOE = Session["BOEDUP"].ToString();

        if (!IsPostBack)
        {
            GetListOfApplicationForDuplicateBOE();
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

    void GetListOfApplicationForDuplicateBOE()
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetApplicationForDuplicateBOE(BOE);
            client.Close();
            // Row to Display Warning for Duplicate BOE.
            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["Details"] = ds.Tables[1];
                grd_DuplicateBOE.DataSource = ds.Tables[0];
                 grd_DuplicateBOE.DataBind();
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
    protected void grd_DuplicateBOE_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
         
         
            LinkButton linkAck = (LinkButton)e.Row.FindControl("linkAcknowledge");

            GridView gvDetails = (GridView)e.Row.FindControl("gridDetails");
            Label lblConsignId = (Label)e.Row.FindControl("lblConsignID");         
            DataTable Details = (DataTable)Session["Details"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = Details.Select("CID = '" + lblConsignId.Text+"'");

            DataColumn dcBOE = new DataColumn("BOE");
            dt.Columns.Add(dcBOE);

            DataColumn dcImpName = new DataColumn("IMP");
            dt.Columns.Add(dcImpName);

            DataColumn dcPrd = new DataColumn("PRD1");
            dt.Columns.Add(dcPrd);

            DataColumn dcHSCode = new DataColumn("HS");
            dt.Columns.Add(dcHSCode);

            DataColumn dcPort = new DataColumn("PORT");
            dt.Columns.Add(dcPort);

            DataColumn dcStatus = new DataColumn("STATUS");
            dt.Columns.Add(dcStatus);

            DataColumn BOEDt = new DataColumn("BOEDt");
            dt.Columns.Add(BOEDt);

            DataColumn NOCStatus = new DataColumn("NOCStatus");
            dt.Columns.Add(NOCStatus);     



            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["BOE"].ToString(), foundrows[i]["IMP"].ToString(), foundrows[i]["PRD1"].ToString(),
                foundrows[i]["HS"].ToString(), foundrows[i]["PORT"].ToString(), foundrows[i]["STATUS"].ToString(), foundrows[i]["BOEDt"].ToString(), foundrows[i]["NOCStatus"].ToString());
            }

            gvDetails.DataSource = dt;
            gvDetails.DataBind();

        }
    }
}
