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


public partial class Admin_List_Failed_Samples : System.Web.UI.Page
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
            BindFailedSamples();
        }
    }

    void BindFailedSamples()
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
            ds = client.ListFailedSamples(prop);
            client.Close();

            GV_FailedSamples.DataSource = ds.Tables[0];
            GV_FailedSamples.DataBind();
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
        BindFailedSamples();
    }
    protected void GV_FailedSamples_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_FailedSamples.PageIndex = e.NewPageIndex;
        BindFailedSamples();
    }
}
