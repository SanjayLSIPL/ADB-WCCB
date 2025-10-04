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
using System.Globalization;
using System.IO;
using FSSAI_ImportLogin;

public partial class AO_SampleLabReport : System.Web.UI.Page
{
    int i = 0;
    int Slno = 1;
    string ErrMsg = "";
    DataSet dsFilter = new DataSet();
    DataSet dsGrid = new DataSet();
    FSSAIProperty Prop = new FSSAIProperty();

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

            if (Session["USERTYPE"] == null)
            {
                Response.Redirect("~/AOLogin.aspx");
            }
            else
            {
                if (!Page.IsPostBack)
                {
                    BindFilter();
                    ddlMonth.SelectedValue = System.DateTime.Now.Month.ToString();
                    ddlYear.SelectedValue = System.DateTime.Now.Year.ToString();
                    GV_LabReport.Visible = false;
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

    void BindFilter()
    {
        /// <summary>
        /// Purpose : FUNCTION WHERE ALL OTHER FUNCTIONS ARE BEING CALLED TO BIND THE DATA IN THE LISTS
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page   : SampleLabReport.aspx
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            dsFilter = client.BindFilters();
            client.Close();

            BindYear(dsFilter.Tables[0]);
            BindMonths(dsFilter.Tables[1]);
            BindLab(dsFilter.Tables[2]);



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

    private void BindLab(DataTable dt)
    {
        /// <summary>
        /// Purpose : FUNCTION TO BIND THE LAB LIST IN DROP DOWN LIST
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page   : SampleLabReport.aspx
        /// </summary>
        ddlLab.DataSource = dt;
        ddlLab.DataTextField = "LabName";
        ddlLab.DataValueField = "LabID";
        ddlLab.DataBind();
        ddlLab.Items.Insert(0, new ListItem("-ALL-", "0"));
    }

    private void BindMonths(DataTable dt)
    {
        /// <summary>
        /// Purpose : FUNCTION TO BIND THE MONTHS IN DROP DOWN LIST
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page   : SampleLabReport.aspx
        /// </summary>
        ddlMonth.DataSource = dt;
        ddlMonth.DataTextField = "Months";
        ddlMonth.DataValueField = "MonthID";
        ddlMonth.DataBind();
        ddlMonth.Items.Insert(0, new ListItem("-ALL-", "0"));


    }

    private void BindYear(DataTable dt)
    {
        /// <summary>
        /// Purpose : FUNCTION TO BIND THE YEARS LIST IN DROP DOWN
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page   : SampleLabReport.aspx
        /// </summary>
        ddlYear.DataSource = dt;
        ddlYear.DataTextField = "Year";
        ddlYear.DataValueField = "Year";
        ddlYear.DataBind();
        ddlYear.Items.Insert(0, new ListItem("-ALL-", "0"));
    }


    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose : SEARCH BUTTON CLICK FOR SEARCHING THE DETAILS AS PER USER INPUTS
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page   : SampleLabReport.aspx
        /// </summary>
        BindReport();
        if (GV_LabReport.Rows.Count > 1)
        {
            btn_Excel.Visible = true;
        }
    }

    void BindReport()
    {
        /// <summary>
        /// Purpose : FUNCTION TO GENERATE THE SAMPLE TRACKER FOR THE INPUTS PROVIDED BY THE USER
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page   :
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            Prop.Year = ddlYear.SelectedValue.Trim();
            Prop.Months = ddlMonth.SelectedValue.Trim();
            Prop.LabID = ddlLab.SelectedValue.Trim();
            Prop.SampleStatus = new string[1];
            Prop.SampleStatus[0] = rdoAppRej.SelectedValue;
            Prop.AOID = Session["AOID"].ToString();
            dsGrid = client.BindReportLabSample(Prop);
            client.Close();
            GV_LabReport.DataSource = dsGrid.Tables[0];
            GV_LabReport.DataBind();
            GV_LabReport.Visible = true;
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


    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose : GRIDVIEW NEXT PAGE REDIRECTION
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page   : SampleLabReport.aspx
        /// </summary>
        GV_LabReport.PageIndex = e.NewPageIndex;
        BindReport();

    }


    protected void lnkReportLab1_Click(object sender, EventArgs e)
    {
        try
        {
            //string attachment2 = "attachment; filename=LabReport.xls";
            //Response.ClearContent();
            //Response.AddHeader("content-disposition", attachment2);
            //Response.ContentType = "application/ms-excel";
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter htw = new HtmlTextWriter(sw);

            //GV_LabReport.RenderControl(htw);
            //Response.Write(sw.ToString());

            //Response.End();
            //ExportToExcel();
        }
        catch (Exception Ex)
        {
            string ErrMsg = Ex.Message.ToString();
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }
    protected void btn_Excel_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose : FUNCTION TO EXPORT GRID DATA TO EXCEL SHEET
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page   : SampleLabReport.aspx
        /// </summary>
        try
        {
            GV_LabReport.AllowPaging = false;
            Response.Clear();
            Response.ClearHeaders();
            string attachment = "attachment; filename=TrackerReport.xls";
            Response.Charset = "UTF-8";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            BindReport();
            GV_LabReport.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
            GV_LabReport.AllowPaging = true;
        }
        catch (Exception Ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error occurred while exporting to excel, Please try again later.')", true);

        }

    }
}
