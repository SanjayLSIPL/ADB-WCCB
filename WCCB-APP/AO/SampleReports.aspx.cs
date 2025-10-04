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
using CHA;

public partial class AO_SampleReports : System.Web.UI.Page
{
    string portID,AOID;
    DataSet ds = new DataSet();
    FSSAIProperty objProp = new FSSAIProperty();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        portID = Session["PortID"].ToString();
        AOID=Session["AOID"].ToString();
        if (!IsPostBack)
        {
            BindReportData();
            BindSourceCountry();
            tblGV.Visible = false;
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

    void BindSourceCountry()
    {
        /// <summary>
        /// Purpose                     : FUNCTION TO RETRIEVE THE COUNTRY LIST FOR THE BINDING THE COUNTRY NAMES IN THE DROP DOWN LIST.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
         /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

            client.Open();
            ds = client.BindSourceCountry();
            client.Close();
            DataTable dt = ds.Tables[0];
            DataRow dr = dt.NewRow();
            dr[0] = "0";
            dr[1] = "0";
            dr[2] = "0";
            dr[3] = "-All-";
            dt.Rows.InsertAt(dr, 0);
            ddlSourceCountry.DataSource = dt;
            ddlSourceCountry.DataTextField = "Country_Name";
            ddlSourceCountry.DataValueField = "Country_Code";
            ddlSourceCountry.DataBind();
            ddlSourceCountry.SelectedValue = "0";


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

    public void BindReportData()
    {
        /// <summary>
        /// Purpose                     : To bind the List Of Application(s)  Which sample report is prepared  by Lab.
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
            objProp.AOID = AOID;
            DataSet ds = client.BindReportData(portID,objProp);
            client.Close();
            GVReport.DataSource = ds;
            GVReport.DataBind();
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
    protected void GVReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVReport.PageIndex = e.NewPageIndex;
        BindReportData();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To search the List Of Application(s)  Which sample report is prepared  by Lab.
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
            objProp.AOID = AOID;
            objProp.Importer = txtImporter.Text;
            objProp.IECode = txtIECode.Text;
            if (ddlSourceCountry.SelectedValue == "0")
            {
                objProp.Country = "";
            }
            else
            {
                objProp.Country = ddlSourceCountry.SelectedValue;
            }

            DataSet ds = client.SearchReportData(portID, objProp);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                tblGV.Visible = true;
                tblMsg.Visible = false;
                GVReport.DataSource = ds;
                GVReport.DataBind();
            }
            else
            {
                tblGV.Visible = false;
                tblMsg.Visible = true;
                lblMsg.Text = "No Record is Available!!!";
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
    protected void btnAll_Click(object sender, EventArgs e)
    {
        txtImporter.Text = "";
        txtIECode.Text = "";
        ddlSourceCountry.SelectedValue = "0";
        tblMsg.Visible = false;
        tblGV.Visible = true;
        BindReportData();
    }
}
