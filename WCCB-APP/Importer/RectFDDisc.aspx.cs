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
using IMPORTER;

public partial class Importer_RectFDDisc : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindUpdatedDisc();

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
    private void BindUpdatedDisc()
    {
        /// <summary>
        /// Purpose                     : This Function is used to get the application details which Discrepancy is fixed.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        IMPORTERClient Client = new IMPORTERClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        ImporterDataTypes myProp = new ImporterDataTypes();
        myProp.QType = "5";
        myProp.IECODE = Session["IECODE"].ToString();
        //myProp.ConsignmentID = Session["CID_A"].ToString();

        try
        {
            Client.Open();
            DataSet ds = Client.GetRectDiscrepancy(myProp);
            Client.Close();
            Session["ImpDtlRectDisc2"] = ds.Tables[1];
            gridRectifiedDiscDtls.DataSource = ds.Tables[0];
            gridRectifiedDiscDtls.DataBind();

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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            
        }


    }
    protected void gridRectifiedDiscDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            GridView gvImpoter = (GridView)e.Row.FindControl("gridImp");
            Label lblConsignId = (Label)e.Row.FindControl("lbl_CID");
            //Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
            DataTable ImpDtls = (DataTable)Session["ImpDtlRectDisc2"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = ImpDtls.Select("ConsigmentID = '" + lblConsignId.Text + "'");
            //AND CFSLocation='" + lblCFSLoc.Text + "'
            DataColumn dcImpName = new DataColumn("ComapnyName");
            dt.Columns.Add(dcImpName);

            DataColumn dcPrdDesc = new DataColumn("PrdDesc");
            dt.Columns.Add(dcPrdDesc);

            DataColumn dcInsp = new DataColumn("InspOfficerName");
            dt.Columns.Add(dcInsp);

            DataColumn dcCfsLoc = new DataColumn("CFSLocation");
            dt.Columns.Add(dcCfsLoc);

            DataColumn dcRectDisc = new DataColumn("RemDisc");
            dt.Columns.Add(dcRectDisc);

            DataColumn dcRmk = new DataColumn("DiscFxRmk");
            dt.Columns.Add(dcRmk);

            DataColumn dcStatus = new DataColumn("STATUS");
            dt.Columns.Add(dcStatus);

            DataColumn dcFixedDt = new DataColumn("DiscFxDt");
            dt.Columns.Add(dcFixedDt);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["ComapnyName"].ToString(), foundrows[i]["PrdDesc"].ToString(),
                foundrows[i]["InspOfficerName"].ToString(), foundrows[i]["CFSLocation"].ToString(),
                foundrows[i]["RemDisc"].ToString(), foundrows[i]["DiscFxRmk"].ToString(),
                foundrows[i]["STATUS"].ToString(), foundrows[i]["DiscFxDt"].ToString()
                );
            }

            gvImpoter.DataSource = dt;
            gvImpoter.DataBind();

        }
    }
}
