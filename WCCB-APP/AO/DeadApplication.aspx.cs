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


public partial class AO_DeadApplication : System.Web.UI.Page
{
    string AOID;
    string ConsignmentID = "", SourceC = "", BOE = "", ImporterName = "", AppliedFromDate = "", AppliedToDate = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        AOID = Session["AOID"].ToString();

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
            BindGrid();
        }
        
    }

    void BindGrid()
    {
        /// <summary>
        /// Purpose                     : To bind the List of application for dead Application.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.GetdeadApplication(AOID);
            client.Close();
            Session["Details1"] = ds.Tables[1];
            grd_AllNew.DataSource = ds.Tables[0];
            grd_AllNew.DataBind();
            Sflag = true;
            drpSrchSourceCountry.DataSource = ds.Tables[2];
            drpSrchSourceCountry.DataTextField = "Country_Name";
            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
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

    protected void lnkView_Click(object sender, EventArgs e)
    {
        LinkButton lnkView = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkView.FindControl("hdnAppID");
        Session["CID_A"] = hdnAppID.Value;
        Response.Redirect("AppView.aspx");
    }
    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Process the application 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        LinkButton lnkProcess = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkProcess.FindControl("hdnAppID");
        string Return = "0";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        string Chk = "1";
        string App_status = "A";
        string Appinactive_status = "68";
        try
        {
            client.Open();
            Return = client.MakeActive_DeadApps(hdnAppID.Value, Session["AOID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            BindGrid();
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }

    }

    protected void grd_AllNew_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : To 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>

        grd_AllNew.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindGrid();
        }
        else
        {
            Search();
        }
    }

    protected void grd_AllNew_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView Products = (GridView)e.Row.FindControl("grd_Products");
            HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");

            string expression = "CID = '" + hdnCID.Value + "'";
            DataRow[] foundrows;
            DataTable dtDet = (DataTable)Session["Details1"];
            foundrows = dtDet.Select(expression);
            DataTable dt = new DataTable();

            DataColumn IMP = new DataColumn("IMP");
            dt.Columns.Add(IMP);

            DataColumn BOE = new DataColumn("BOE");
            dt.Columns.Add(BOE);

            DataColumn BOED = new DataColumn("BOED");
            dt.Columns.Add(BOED);

            DataColumn PRD = new DataColumn("PRD");
            dt.Columns.Add(PRD);

            DataColumn HS = new DataColumn("HS");
            dt.Columns.Add(HS);


            //DataColumn ITM = new DataColumn("ITM");
            //dt.Columns.Add(ITM);

            //DataColumn CNTR = new DataColumn("CNTR");
            //dt.Columns.Add(CNTR);


            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(), foundrows[i]["HS"].ToString());
            }

            Products.DataSource = dt;
            Products.DataBind();
        }

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }

    void Search()
    {
        /// <summary>
        /// Purpose                     : To bind the List of application for dead Application (After Search).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DS = new DataSet();
        FSSAIProperty MyProp = new FSSAIProperty();

        if (txtConsignmentID.Text == "" || txtConsignmentID.Text == "ICA20110600XXXXXX")
        {
            ConsignmentID = "";
        }
        else
        {
            ConsignmentID = txtConsignmentID.Text.Trim();
        }

        if (drpSrchSourceCountry.SelectedIndex.ToString() == "0")
        {
            SourceC = "";
        }
        else
        {
            SourceC = drpSrchSourceCountry.SelectedValue.ToString();
        }
        if (txtBOE.Text == "" || txtBOE.Text == "1234XXX")
        {
            BOE = "";
        }
        else
        {
            BOE = txtBOE.Text;
        }
        if (txtImporterName.Text == "" || txtImporterName.Text == "Importer's Company Name")
        {
            ImporterName = "";
        }
        else
        {
            ImporterName = txtImporterName.Text.Trim();
        }
        if (txtAppliedFromDate.Text == "" || txtAppliedFromDate.Text == "DD/MM/YYYY")
        {
            AppliedFromDate = "";
        }
        else
        {
            AppliedFromDate = txtAppliedFromDate.Text;
        }
        if (txtAppliedToDate.Text == "" || txtAppliedToDate.Text == "DD/MM/YYYY")
        {
            AppliedToDate = "";
        }
        else
        {
            AppliedToDate = txtAppliedToDate.Text;
        }

        MyProp.ConsignmentID = ConsignmentID;
        MyProp.Country = SourceC;
        MyProp.BOE = BOE;
        MyProp.Importer = ImporterName;
        MyProp.AppliedFDate = AppliedFromDate;
        MyProp.AppliedTDate = AppliedToDate;
        MyProp.AOID = AOID;


        client.Open();
        DS = client.GetdeadApplicationSearch(MyProp);
        client.Close();
        Sflag = false;
        Session["Details1"] = DS.Tables[1];
        grd_AllNew.DataSource = DS.Tables[0];
        grd_AllNew.DataBind();


    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindGrid();
        ResetSearch();
    }
    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     : This Application used to Reset All search  control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        txtAppliedFromDate.Text = "";
        txtAppliedToDate.Text = "";
        txtBOE.Text = "";
        txtConsignmentID.Text = "";
        txtImporterName.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
    }
}
