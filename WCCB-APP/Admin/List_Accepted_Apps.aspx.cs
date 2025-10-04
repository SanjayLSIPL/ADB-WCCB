using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using FSSAI_AdminRole;
using FSSAI_ImportLogin;

public partial class Admin_List_Accepted_Apps : System.Web.UI.Page
{
    AddNew prop = new AddNew();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindYearMonthPort();
            BindAcceptedApps();
        }
    }

    void BindAcceptedApps()
    {
        DataSet ds = new DataSet();
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            if (Session["Year"] == null && Session["Month"] == null && Session["Port"] == null)
            {
                prop.Year = DDL_Year.SelectedValue.Trim();
                prop.Months = DDL_Month.SelectedValue.Trim();
                prop.Port = DDL_Port.SelectedValue.Trim();
            }
            else
            {
                DDL_Year.SelectedValue = Session["Year"].ToString();
                DDL_Month.SelectedValue = Session["Month"].ToString();
                DDL_Port.SelectedValue = Session["Port"].ToString();
                prop.Year = DDL_Year.SelectedValue.Trim();
                prop.Months = DDL_Month.SelectedValue.Trim();
                prop.Port = DDL_Port.SelectedValue.Trim();
                Session.Remove("Year");
                Session.Remove("Month");
                Session.Remove("Port");
            }
            ds = client.ListAcceptApps(prop);
            client.Close();

            Session["dtDetails"] = ds.Tables[1];
            GV_AcceptApps.DataSource = ds.Tables[0];
            GV_AcceptApps.DataBind();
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
    protected void GV_AcceptApps_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdn_CID = (HiddenField)e.Row.FindControl("hdn_CID");

            GridView GV_Products = (GridView)e.Row.FindControl("GV_Products");

            DataTable dtDetails = (DataTable)Session["dtDetails"];

            DataTable dt = new DataTable();

            DataRow[] foundrows = dtDetails.Select(" CID = '" + hdn_CID.Value + "' ");

            DataColumn dcAppID = new DataColumn("CID");
            dt.Columns.Add(dcAppID);
            

            DataColumn dcBOE = new DataColumn("BOE");
            dt.Columns.Add(dcBOE);

            DataColumn dcBOED = new DataColumn("BOED");
            dt.Columns.Add(dcBOED);

            DataColumn dcPrd = new DataColumn("Prd");
            dt.Columns.Add(dcPrd);

            DataColumn dcHS = new DataColumn("HS");
            dt.Columns.Add(dcHS);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["CID"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["Prd"].ToString());
            }

            GV_Products.DataSource = dt;
            GV_Products.DataBind();
        }
    }

    private void BindYearMonthPort()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindYear();
            client.Close();

            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DDL_Year.DataSource = ds.Tables[0];
                    DDL_Year.DataTextField = "YEARS";
                    DDL_Year.DataValueField = "YEARS";
                    DDL_Year.DataBind();
                }
                if (ds.Tables[1].Rows.Count > 0)
                {
                    DDL_Month.DataSource = ds.Tables[1];
                    DDL_Month.DataTextField = "Months";
                    DDL_Month.DataValueField = "MonthID";
                    DDL_Month.DataBind();
                    DDL_Month.Items.Insert(0, new ListItem("-ALL-", "0"));
                    DDL_Month.SelectedValue = System.DateTime.Now.Month.ToString();
                }
                if (ds.Tables[2].Rows.Count > 0)
                {
                    DDL_Port.DataSource = ds.Tables[2];
                    DDL_Port.DataTextField = "port_name";
                    DDL_Port.DataValueField = "port_id";
                    DDL_Port.DataBind();
                    DDL_Port.Items.Insert(0, new ListItem("-ALL-", "0"));
                }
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


    protected void btn_Search_Click(object sender, EventArgs e)
    {
        BindAcceptedApps();
    }
    protected void GV_AcceptApps_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_AcceptApps.PageIndex = e.NewPageIndex;
        BindAcceptedApps();
    }
}
