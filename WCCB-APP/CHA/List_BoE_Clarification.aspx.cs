using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CHA;
using FSSAI_ImportLogin;

public partial class CHA_List_BoE_Clarification : System.Web.UI.Page
{
    string LicenseNo;

    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["LicenseNo"] != null)
        {
            LicenseNo = Session["LicenseNo"].ToString();
        }
        if (!IsPostBack)
        {
            bindApplication();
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

    /// <summary>
    /// Purpose : Bind application for BoE Clarifation.
    /// Created by : FICS Development Team.
    /// Created on : Jan 2016
    /// 19/01/2016 : Comments Added By jitendra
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
            ds = client.BindApplicationListForClarifation(LicenseNo);
            client.Close();

            Session["dtGrid"] = ds.Tables[3];
            gvApplications.DataSource = ds.Tables[2];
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
    /// Created on              : Jan, 2016
    /// Modification History    : Comments Added By jitendra on 19-01-2016.
    /// </summary>

    protected void gvApplications_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                GridView gvAppDetails = (GridView)e.Row.FindControl("gvAppDetails");
                string lblAppID = ((HiddenField)e.Row.FindControl("hdn_CID")).Value;
                Session["CID_A"] = lblAppID.ToString();

                DataTable dtGrid = (DataTable)Session["dtGrid"];
                string expression = "ConsignmentID = '" + lblAppID.ToString() + "'";
                DataRow[] foundrows;
                foundrows = dtGrid.Select(expression);
                DataTable dt = new DataTable();

                DataColumn Importer = new DataColumn("Importer");
                dt.Columns.Add(Importer);

                DataColumn BOE = new DataColumn("BOE");
                dt.Columns.Add(BOE);

                DataColumn HS = new DataColumn("HS");
                dt.Columns.Add(HS);

                DataColumn Prd = new DataColumn("Prd");
                dt.Columns.Add(Prd);

                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["Prd"].ToString());
                }

                gvAppDetails.DataSource = dt;
                gvAppDetails.DataBind();
            }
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
        }
    }

    /// <summary>
    /// Purpose :               : To process for BoE clarification..
    /// Created by              : FICS Development Team
    /// Created on              : Jan, 2016
    /// Modification History    : Comments Added By jitendra on 19-01-2016.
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
            HiddenField AppType = (HiddenField)Row.FindControl("AppType");
            HiddenField HdnPort = (HiddenField)Row.FindControl("HdnPort");
            Session["CID_A"] = hdn.Value;
            Session["AppType"] = AppType.Value;
            Session["Port"] = HdnPort.Value;
            Response.Redirect("UpdateBOE_PADR.aspx");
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
            Response.Redirect("ViewApp.aspx");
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
}
