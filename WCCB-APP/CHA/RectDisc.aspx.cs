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
using CHA;
using FSSAI_ImportLogin;

public partial class CHA_RectDisc : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            
            BindRectDiscrepancy();        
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

    private void BindRectDiscrepancy()
    {
        /// <summary>
        /// Purpose                     : This function is used to get the rectifiable Discrepancy raised by the inspector officers in visual inspection.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>

        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CompositeDataTypes myProp = new CompositeDataTypes();
        myProp.QType = "1";
        myProp.CHA_LicenceNo = Session["LicenseNo"].ToString();

        try
        {

            Client.Open();
            DataSet ds = Client.GetRectDiscrepancy(myProp); 
            Client.Close();
            Session["ImpDtlRectDisc"] = ds.Tables[1];
            gridRectDisc.DataSource = ds.Tables[0];
            gridRectDisc.DataBind();

        
        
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

    protected void linkProcess_Click(object sender, EventArgs e)
    {
        LinkButton linkProcess = (LinkButton)sender;
        //Label lblConsignId = (Label)linkProcess.FindControl("lbl_CID");
        HiddenField hdnConsId = (HiddenField)linkProcess.FindControl("hdnConsId");
        HiddenField hdnItemCd = (HiddenField)linkProcess.FindControl("hdnItemCode");
        Label lblCFSLoc = (Label)linkProcess.FindControl("lblCFSLoc");
        Session["CID_A"] = hdnConsId.Value;
        Session["CFSLocDisc"] = lblCFSLoc.Text;
        Session["DiscItemCd"] = hdnItemCd.Value;
        Response.Redirect("RectDiscDetails.aspx");
    
    }
    protected void gridRectDisc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {           

            GridView gvImpoter = (GridView)e.Row.FindControl("gridImp");
            Label lblConsignId = (Label)e.Row.FindControl("lbl_CID");
            //Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
            DataTable ImpDtls = (DataTable)Session["ImpDtlRectDisc"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = ImpDtls.Select("ConsignmentID = '" + lblConsignId.Text + "'");
            //AND CFSLocation='" + lblCFSLoc.Text + "'
            DataColumn dcImpName = new DataColumn("ComapnyName");
            dt.Columns.Add(dcImpName);

            DataColumn dcPrdDesc = new DataColumn("PrdDesc");
            dt.Columns.Add(dcPrdDesc);

            DataColumn dcInsp = new DataColumn("InspOfficerName");
            dt.Columns.Add(dcInsp);

            DataColumn dcCfsLoc = new DataColumn("CFSLocation");
            dt.Columns.Add(dcCfsLoc);

            DataColumn dcRectDisc = new DataColumn("RectDisc");
            dt.Columns.Add(dcRectDisc);

            DataColumn dcItemCode = new DataColumn("ItemCode");
            dt.Columns.Add(dcItemCode);

            DataColumn dcConsignId = new DataColumn("ConsignmentID");
            dt.Columns.Add(dcConsignId);
            
            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["ComapnyName"].ToString(), foundrows[i]["PrdDesc"].ToString(),
                foundrows[i]["InspOfficerName"].ToString(), foundrows[i]["CFSLocation"].ToString(),
                foundrows[i]["RectDisc"].ToString(),foundrows[i]["ItemCode"].ToString(),
                foundrows[i]["ConsignmentID"].ToString()
                );
            }

            gvImpoter.DataSource = dt;
            gvImpoter.DataBind();

        }

    }
}
