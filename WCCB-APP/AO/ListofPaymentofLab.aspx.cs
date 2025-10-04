using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using FSSAI_Officer;
using FSSAI_ImportLogin;

public partial class AO_ListofPaymentofLab : System.Web.UI.Page
{
    static int dir;
    string InvoiceNo = "", LabName = "";
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            if (Session["AOID"] == null)
            {
                Response.Redirect("~/Default.aspx");
            }
            else
            {
                if (!Page.IsPostBack)
                {
                    BindApplication();
                    dir = 1;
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
    
    }
    /// <summary>
    /// Purpose                     : To Get the list of the application for lab payment.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    private void BindApplication()
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindAppsForPaymentofLab(Session["AOID"].ToString(), InvoiceNo, LabName);
            client.Close();
            gvApplication.DataSource = ds;
            gvApplication.DataBind();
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
    protected void lnkAction_Click(object sender, EventArgs e)
    {
        // To be discussed.........
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        if (txtInvoiceNo.Text == "LTP2011060000XXXXXX")
        {
            InvoiceNo = "";
        }
        else
        {
            InvoiceNo = txtInvoiceNo.Text;
        }

        if (txtLabName.Text == "XYZ Test,Delhi")
        {
            LabName = "";
        }
        else
        {
            LabName = txtLabName.Text;
        }

        try
        {
            client.Open();
            ds = client.BindAppsForPaymentofLab(Session["AOID"].ToString(), InvoiceNo, LabName);
            client.Close();
            gvApplication.DataSource = ds;
            gvApplication.DataBind();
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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindApplication();
        ResetSearch();
    }
    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     : This function used to Reset all search control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        txtInvoiceNo.Text = "";
        txtLabName.Text = "";
    }
    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvApplication.PageIndex = e.NewPageIndex;
        BindApplication();
    }
    protected void gvApplication_Sorting(object sender, GridViewSortEventArgs e)
    {
        BindApplication();
        //DataTable ds = (DataTable)gvApplication.DataSource;
        DataSet ds = (DataSet)gvApplication.DataSource;
        DataTable dtSortTable = ds.Tables[0];

        if (dtSortTable != null)
        {
            if (dir == 1)
            {
                e.SortDirection = SortDirection.Ascending;
            }
            else
            {
                e.SortDirection = SortDirection.Descending;
            }

            DataView dvSortedView = new DataView(dtSortTable);
            dvSortedView.Sort = e.SortExpression + " " + getSortDirectionString(e.SortDirection);

            gvApplication.DataSource = dvSortedView;
            gvApplication.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }
    private string getSortDirectionString(SortDirection sortDireciton)
    {
        string newSortDirection = String.Empty;
        if (sortDireciton == SortDirection.Ascending)
        {
            newSortDirection = "ASC";
            dir = 2;
        }
        else
        {
            newSortDirection = "DESC";
            dir = 1;
        }
        return newSortDirection;
    }
}

