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
using IMPORTER;

public partial class Importer_LstRejNOC : System.Web.UI.Page
{
    static bool Sflag;
    string consignmentID = "", SourceC = "", FromDate = "", Todate = "", BOES = "", IECODES = "", BOEFrmDate = "", BOEToDate = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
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
            BindRejectedListOfApplication();
        }
    }
    void BindRejectedListOfApplication()
    {
        /// <summary>
        /// Purpose                     :  This function is used to get the Applications rejected by AO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        IMPORTERClient Client = new IMPORTERClient(); 
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            ImporterDataTypes myProp = new ImporterDataTypes();
            myProp.QType = "1";
            myProp.CreatedBy = Session["IECODE"].ToString();
            Client.Open();
            //DataSet ds = client.BindRejectedAppForProcess(Session["AOID"].ToString(), consignmentID, SourceC, BOES, IECODES, BOEFrmDate, BOEToDate, FromDate, Todate);
            DataSet ds = Client.GetRejectedApp(myProp);
            Client.Close();
            Session["PRDDetails"] = ds.Tables[1];
            grd_AllScrRejected.DataSource = ds.Tables[0];
            grd_AllScrRejected.DataBind();


            drpSrchSourceCountry.DataSource = ds.Tables[2];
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected void grd_AllScrRejected_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    GridView Products = (GridView)e.Row.FindControl("grd_Products");
        //    HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");

        //    string expression = "ConsignmentID = '" + hdnCID.Value + "'";
        //    DataRow[] foundrows;
        //    DataTable dtDet = (DataTable)Session["PRDDetails"];
        //    foundrows = dtDet.Select(expression);
        //    DataTable dt = new DataTable();

        //    DataColumn IMP = new DataColumn("IMP");
        //    dt.Columns.Add(IMP);

        //    DataColumn BOE = new DataColumn("BOE");
        //    dt.Columns.Add(BOE);

        //    DataColumn BOED = new DataColumn("BOED");
        //    dt.Columns.Add(BOED);

        //    DataColumn PRD = new DataColumn("PRD");
        //    dt.Columns.Add(PRD);

        //    DataColumn HS = new DataColumn("HS");
        //    dt.Columns.Add(HS);

        //    for (int i = 0; i < foundrows.Length; i++)
        //    {
        //        dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(), foundrows[i]["HS"].ToString());
        //    }


        //    Products.DataSource = dt;
        //    Products.DataBind();
        //}
    }
    protected void grd_AllScrRejected_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllScrRejected.PageIndex = e.NewPageIndex;
        BindRejectedListOfApplication();
    }
    protected void lnk_View_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnCID = (HiddenField)row.FindControl("hdnAppIDL");
        Session["CID_A"] = hdnCID.Value.ToString();
        Response.Redirect("AppDetails.aspx");

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        //FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        IMPORTERClient Client = new IMPORTERClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        if (txtSrchAppID.Text == "" || txtSrchAppID.Text.Trim() == "ICA2012110000XXXX")
        {
            consignmentID = "";
        }
        else
        {
            consignmentID = txtSrchAppID.Text;
        }

        if (txtSrchFDate.Text == "" || txtSrchFDate.Text.Trim() == "DD/MM/YYYY")
        {
            FromDate = "";
        }
        else
        {
            FromDate = txtSrchFDate.Text;
        }

        if (txtSrchTDate.Text == "" || txtSrchTDate.Text.Trim() == "DD/MM/YYYY")
        {
            Todate = "";
        }

        else
        {
            Todate = txtSrchTDate.Text;
        }
        if (drpSrchSourceCountry.SelectedValue.ToString() == "0")
        {
            SourceC = "";
        }
        else
        {
            SourceC = drpSrchSourceCountry.SelectedValue.ToString();
        }

        if (txtBOES.Text == "6788XXX")
        {
            BOES = "";
        }
        else
        {
            BOES = txtBOES.Text;
        }

        if (txtIECODS.Text == "0306001XXX")
        {
            IECODES = "";
        }
        else
        {
            IECODES = txtIECODS.Text;
        }


        try
        {
            Client.Open();
            //DataSet ds = client.BindRejectedAppForProcess(Session["AOID"].ToString(), consignmentID, SourceC, BOES, IECODES, BOEFrmDate, BOEToDate, FromDate, Todate);
            DataSet ds = null;
            Client.Close();
            Session["PRDDetails"] = ds.Tables[1];
            grd_AllScrRejected.DataSource = ds.Tables[0];
            grd_AllScrRejected.DataBind();

          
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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindRejectedListOfApplication();
        ResetSearch();
    }
    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     : This function is used to reset the controls on the page.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        txtBOEFrmDate.Text = "";
        txtBOES.Text = "";
        txtBOEToDate.Text = "";
        txtIECODS.Text = "";
        txtSrchAppID.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";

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
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppIDL");
        BindScrutinyRejectedAppDetails(hdnAppID.Value);
    }

    void BindScrutinyRejectedAppDetails(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindScrutinyRejectedAppDetails(Session["IECODE"].ToString(), ConignmentID);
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
