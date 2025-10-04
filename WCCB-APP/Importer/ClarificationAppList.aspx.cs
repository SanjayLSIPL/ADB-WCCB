using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CHA;
using FSSAI_ImportLogin;
using FSSAI_Officer;


public partial class Importer_ClarificationAppList : System.Web.UI.Page
{
    string IECODE;
    static bool Sflag;

    protected void Page_Load(object sender, EventArgs e)
     {
         if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
         {
             Response.Redirect("~/error.htm");
         }
        if (Session["IECODE"] != null)
        {
            IECODE = Session["IECODE"].ToString();
        }
        if (!IsPostBack)
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
            URLRandomNumber randomnumber = new URLRandomNumber();
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            bindApplication();
        }
    }

    /// <summary>
    /// Purpose : Bind application for Clarifation.
    /// Created by : FICS Development Team.
    /// Created on : Feb 2011
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    void bindApplication()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindApplicationListForClarifation(IECODE);
            client.Close();

            Session["dtGrid"] = ds.Tables[1];
            gvApplications.DataSource = ds.Tables[0];
            gvApplications.DataBind();
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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
    /// <summary>
    /// Purpose :               : To Bind the grid with added dtattable column.
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 27-08-2012.
    /// </summary>

    //protected void gvApplications_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    CHAClient client = new CHAClient();
    //    CommonFunctions CF = new CommonFunctions();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    try
    //    {
    //        if (e.Row.RowType == DataControlRowType.DataRow)
    //        {
    //            GridView gvAppDetails = (GridView)e.Row.FindControl("gvAppDetails");
    //            string lblAppID = ((HiddenField)e.Row.FindControl("hdn_CID")).Value;
    //            Session["CID_A"] = lblAppID.ToString();

    //            DataTable dtGrid = (DataTable)Session["dtGrid"];
    //            string expression = "ConsignmentID = '" + lblAppID.ToString() + "'";
    //            DataRow[] foundrows;
    //            foundrows = dtGrid.Select(expression);
    //            DataTable dt = new DataTable();

    //            DataColumn Importer = new DataColumn("Importer");
    //            dt.Columns.Add(Importer);

    //            DataColumn BOE = new DataColumn("BOE");
    //            dt.Columns.Add(BOE);

    //            DataColumn HS = new DataColumn("HS");
    //            dt.Columns.Add(HS);

    //            DataColumn Prd = new DataColumn("Prd");
    //            dt.Columns.Add(Prd);

    //            for (int i = 0; i < foundrows.Length; i++)
    //            {
    //                dt.Rows.Add(foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["Prd"].ToString());
    //            }

    //            gvAppDetails.DataSource = dt;
    //            gvAppDetails.DataBind();
    //        }
    //    }

    //    catch (Exception Ex)
    //    {
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string ssn = Session["USERTYPE"].ToString();
    //        string MassageST = Ex.Message + " On " + Ex.StackTrace;
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
    //        LGN.Close();
    //    }
    //    finally
    //    {
    //        CF.WCFProxyHandlingContracts(ref client);
    //        CF.WCFProxyHandlingContracts(ref LGN);
    //    }
    //}

    /// <summary>
    /// Purpose :               : To process for clarification..
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 27-08-2012.
    /// </summary>

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow Row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdn = (HiddenField)Row.FindControl("hdn_CID");
            HiddenField ItemCode = (HiddenField)Row.FindControl("hdnItemCode");
            HiddenField INVOICE_SR_NO = (HiddenField)Row.FindControl("hdnINVOICE_SR_NO");
            Label Labl_PADR = (Label)Row.FindControl("Labl_PADR"); //-Added By Nandan Rai date 29/01/2016 for show PADR or NON PADR
            Label lbl_App_Type = (Label)Row.FindControl("lbl_App_Type");
            //-Added By Nandan Rai date 21/01/2016 for show PADR or NON PADR
            Session["IMPPADR"] = Labl_PADR.Text;
            // End Nandan Rai
            Session["CID_A"] = hdn.Value;
            Session["ItemCode"] = ItemCode.Value;
            Session["INVOICE_SR_NO"] = INVOICE_SR_NO.Value;
            Response.Redirect("Clarification.aspx");
           
            
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void lnk_AppView_Click(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow Row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdn = (HiddenField)Row.FindControl("hdn_CID");
            Session["CID_A"] = hdn.Value;
            Response.Redirect("../CHA/AppView.aspx");
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void gvApplications_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvApplications.PageIndex = e.NewPageIndex;
        bindApplication();
    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("ClarificationAppList.aspx");

    }
    protected void lnkViewDetails_Click(object sender, EventArgs e)
    {
        MPE1.Show();
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdn_CID");
        BindClarificationAppListDetails(hdnAppID.Value);
    }

    void BindClarificationAppListDetails(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindClarificationAppListDetails(Session["IECODE"].ToString(), ConignmentID);
            client.Close();
            Sflag = true;
            gridPrdDtls.DataSource = ds.Tables[0];
            gridPrdDtls.DataBind();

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
}
