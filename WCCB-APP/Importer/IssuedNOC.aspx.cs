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
using IMPORTER;
using FSSAI_ImportLogin;
using System.IO;
using FSSAI_Officer;

public partial class Importer_IssuedNOC : System.Web.UI.Page
{
    DataSet ds;
    string IECODE;
    string ConID = "", HSCode = "", SCountry = "", BOE = "";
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
            BindApplications_NOC_Issued();
        }
    }
    void BindApplications_NOC_Issued()
    {
        //Session["USERTYPE"] = "G";
        //Session["LicenseNo"] = "AYEPS9004QCH001";

        IMPORTERClient client = new IMPORTERClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Sflag = true;
            client.Open();
            ds = client.BindApplications_NOC_Issued(IECODE);
            client.Close();

            Session["dtDetails"] = ds.Tables[1];
            Session["dtSample"] = ds.Tables[2];

            Session["dtPNOCdetails"] = ds.Tables[2];              ////////// added by mansi

            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();

            drpSrchSourceCountry.DataSource = ds.Tables[3];
            drpSrchSourceCountry.DataTextField = "CNAME";
            drpSrchSourceCountry.DataValueField = "CCODE";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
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
        gvApplication.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindApplications_NOC_Issued();
        }
        else
        {
            Search();
        }
    }
    protected void gvApplication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    GridView gvProducts = (GridView)e.Row.FindControl("gvProducts");
        //    HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");

        //    DataTable dtDetails = (DataTable)Session["dtDetails"];
        //    DataTable dt = new DataTable();
        //    DataRow[] foundrows = dtDetails.Select(" App_ID = '" + hdnAppID.Value + "' ");
        //    DataColumn dcAppID = new DataColumn("App_ID");
        //    dt.Columns.Add(dcAppID);

        //    //DataColumn dcImporter = new DataColumn("Importer");
        //    //dt.Columns.Add(dcImporter);

        //    DataColumn dcBOE = new DataColumn("BOE");
        //    dt.Columns.Add(dcBOE);

        //    DataColumn dcInsOff = new DataColumn("InsOff");
        //    dt.Columns.Add(dcInsOff);

        //    DataColumn dcPrd = new DataColumn("Prd");
        //    dt.Columns.Add(dcPrd);

        //    DataColumn dcStatus = new DataColumn("st");
        //    dt.Columns.Add(dcStatus);

        //    DataColumn dcinsOff = new DataColumn("InspOff");
        //    dt.Columns.Add(dcinsOff);

        //    DataColumn dcHS = new DataColumn("HS");
        //    dt.Columns.Add(dcHS);

        //    DataColumn dcIT = new DataColumn("IT");
        //    dt.Columns.Add(dcIT);

        //    // added by mansi for VI report 
        //    DataColumn VIrpt = new DataColumn("Doc");
        //    dt.Columns.Add(VIrpt);

        //    for (int i = 0; i < foundrows.Length; i++)
        //    {
        //        dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["InsOff"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["st"].ToString(), foundrows[i]["InspOff"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["IT"].ToString()
        //                                                   , foundrows[i]["Doc"].ToString()); // Added by mansi for VI report 
        //}

        //gvProducts.DataSource = dt;
        //    gvProducts.DataBind();
        //}
    }
    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvSample = (GridView)e.Row.FindControl("gvSample");
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)e.Row.FindControl("hdnHS");
            HiddenField hdnItem1 = (HiddenField)e.Row.FindControl("hdnItem1"); // Added by mansi on 05.10.2018

            LinkButton lnkPNOC = (LinkButton)e.Row.FindControl("lnkPNOC"); // Added by mansi

            DataTable dtSample = (DataTable)Session["dtSample"];

            DataTable dt = new DataTable();

            //  DataRow[] foundrows = dtSample.Select("App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "'"); // commented by mansi on 05.10.2018
             DataRow[] foundrows = dtSample.Select("App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "' AND IT = '" + hdnItem1.Value + "'");   // Changed by mansi on 05.10.2018
            //DataRow[] foundrows = dtSample.Select("App_ID = '" + hdnAppID.Value + "'  AND IT = '" + hdnItem1.Value + "'"); // Changed by mansi on 05.10.2018

            DataColumn dcSamID = new DataColumn("SamID");
            dt.Columns.Add(dcSamID);

            DataColumn dcLAB = new DataColumn("LAB");
            dt.Columns.Add(dcLAB);

            DataColumn dcS_ID = new DataColumn("S_ID");
            dt.Columns.Add(dcS_ID);

            DataColumn dcRes = new DataColumn("Res");
            dt.Columns.Add(dcRes);

            DataColumn dcIT = new DataColumn("IT");
            dt.Columns.Add(dcIT);

            //Added by mansi
            DataColumn dcReport = new DataColumn("Report");
            dt.Columns.Add(dcReport);
            // Ended by mansi



            for (int i = 0; i < foundrows.Length; i++)
            {
                // dt.Rows.Add(foundrows[i]["SamID"].ToString(), foundrows[i]["LAB"].ToString(), foundrows[i]["S_ID"].ToString(), foundrows[i]["Res"].ToString(), foundrows[i]["IT"].ToString());
                dt.Rows.Add(foundrows[i]["SamID"].ToString(), foundrows[i]["LAB"].ToString(), foundrows[i]["S_ID"].ToString(), foundrows[i]["Res"].ToString(), foundrows[i]["IT"].ToString(), foundrows[i]["Report"].ToString());  // changed by mansi

            }

            
            gvSample.DataSource = dt;
            gvSample.DataBind();

            ////////// added by mansi

            DataTable dtPNOCdetails = (DataTable)Session["dtPNOCdetails"];
            DataTable dtPNOC = new DataTable();
           // DataRow[] foundPNOCrows = dtPNOCdetails.Select(" AppID = '" + hdnAppID.Value + "' ");
             DataRow[] foundPNOCrows = dtPNOCdetails.Select(" AppID = '" + hdnAppID.Value + "' AND HScode = '" + hdnHS.Value + "' AND ITemcode = '" + hdnItem1.Value + "'"); // Changed by mansi on 05.10.2018

            if (foundPNOCrows.Length == 0)
            {
                lnkPNOC.Visible = false;
            }
            // ended by mansi

            //***Added by mansi for VI Report ********/

            HiddenField hdnDoc = (HiddenField)e.Row.FindControl("hdnDoc");
            HyperLink lnkDoc = (HyperLink)e.Row.FindControl("lnkDoc");
            if (!string.IsNullOrEmpty(hdnDoc.Value))
            {
                lnkDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDoc.Value;
            }
            else
            {
                lnkDoc.Text = "N/A";
            }
            // ***************/

        }

    }

    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnBOE = (HiddenField)lnkNOC.FindControl("hdnBOE");
        HiddenField hdnHS = (HiddenField)lnkNOC.FindControl("hdnHS");
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
        HiddenField hdnItem1 = (HiddenField)lnkNOC.FindControl("hdnItem1");

        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["CID_A"] = hdnAppID.Value;
        Session["Item"] = hdnItem1.Value;
        Response.Redirect("NOC.aspx");


    }

    protected void lnkPNOC_Click(object sender, EventArgs e)
    {
        //LinkButton lnkNOC = (LinkButton)sender;
        //HiddenField hdnBOE = (HiddenField)lnkNOC.FindControl("hdnBOE");
        //HiddenField hdnHS = (HiddenField)lnkNOC.FindControl("hdnHS");
        //HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
        ////HiddenField hdnItem = (HiddenField)lnkNOC.FindControl("hdnItem");
        //HiddenField hdnItem1 = (HiddenField)lnkNOC.FindControl("hdnItem1");

        ////Session["BOE"] = hdnBOE.Value;
        ////Session["HS"] = hdnHS.Value;
        ////Session["CID_A"] = hdnAppID.Value;
        ////Session["Item"] = hdnItem1.Value;

        //this.Context.Items["App_ID"] = hdnAppID.Value;
        //this.Context.Items["HS"] = hdnHS.Value;
        //this.Context.Items["BOE"] = hdnBOE.Value;
        //this.Context.Items["Item"] = hdnItem1.Value;

        //// Response.Redirect("../CHA/NOC.aspx");
        ////Response.Redirect("../CHA/PNOC_Certificate.aspx");
        //Server.Transfer("PNOC_Certificate.aspx", true);

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {
        IMPORTERClient client = new IMPORTERClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        ImporterDataTypes MyProp = new ImporterDataTypes();

        if (txtConsignmentID.Text == "" || txtConsignmentID.Text == "ICA20110600XXXXXX")
        {
            ConID = "";
        }
        else
        {
            ConID = txtConsignmentID.Text;
        }
        if (txtHsCode.Text == "" || txtHsCode.Text == "08081XXX")
        {
            HSCode = "";
        }
        else
        {
            HSCode = txtHsCode.Text;
        }
        if (drpSrchSourceCountry.SelectedIndex.ToString() == "0")
        {
            SCountry = "";
        }
        else
        {
            SCountry = drpSrchSourceCountry.SelectedValue.ToString();
        }
        if (txtBillofEntry.Text == "" || txtBillofEntry.Text == "669XXXX")
        {
            BOE = "";
        }
        else
        {
            BOE = txtBillofEntry.Text;
        }

        MyProp.SourceCountry = SCountry.Trim();
        MyProp.HSCode = HSCode.Trim();
        MyProp.BillofEntry = BOE.Trim();
        MyProp.ConsignmentID = ConID.Trim();
        MyProp.IECODE = IECODE.Trim();

        try
        {
            Sflag = false;
            client.Open();
            ds = client.BindApplications_NOC_IssuedSearch(MyProp);
            client.Close();

            Session["dtDetails"] = ds.Tables[1];
            Session["dtSample"] = ds.Tables[2];
            Session["dtPNOCdetails"] = ds.Tables[3];              ////////// added by mansi
            gvApplication.DataSource = ds.Tables[0];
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
        BindApplications_NOC_Issued();
        Reset();
    }
    void Reset()
    {
        txtHsCode.Text = "";
        txtConsignmentID.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        txtBillofEntry.Text = "";
    }

    // Added by mansi
    protected void gvSample_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnReportfile = (HiddenField)e.Row.FindControl("hdnReportfile");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("lnk_Report");

            if (hdnReportfile.Value != "")
            {
                string myDocURL = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hdnReportfile.Value;
                string myDocURLview = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnReportfile.Value;
                //string myDocURL = "../writereaddata/" + hdnDocFile.Value;

                if (File.Exists(myDocURL))
                {
                    hypDoc.NavigateUrl = myDocURLview;
                }
                else
                {
                  //  hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }

        }
    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("IssuedNOC.aspx");

    }
    protected void lnkViewDetails_Click(object sender, EventArgs e)
    {
        MPE1.Show();
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
        BindApplicationIssuedNocDetails(hdnAppID.Value);
    }

    void BindApplicationIssuedNocDetails(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindApplicationIssuedNocDetails(Session["IECODE"].ToString(), ConignmentID);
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
