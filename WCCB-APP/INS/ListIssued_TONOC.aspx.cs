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
using System.Globalization;
using FSSAI_ImportLogin;
using InspectionOfficer;


public partial class AO_ListIssued_TONOC : System.Web.UI.Page
{
    static int dir;
    string InspOfficerID;
    string consignmentID = "", SourceC = "", FromDate = "", Todate = "";
    static bool Sflag;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        InspOfficerID = Session["InspOfficerID"].ToString();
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
            dir = 1;
        }
        
    }

    void bindApplication()
    {
        /// <summary>
        /// Purpose                     : To get List of Application(s) which NOC is generated.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindApprovedNOC(InspOfficerID);
            Session["Details"] = ds.Tables[1];
            Session["SubDetails"] = ds.Tables[2];
            client.Close();
            Sflag = true;
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();
            LBL_TTL_NOC_ISSUED.Text = ds.Tables[1].Rows.Count.ToString();

            drpSrchSourceCountry.DataSource = ds.Tables[3];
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
    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvApplication.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            bindApplication();
        }
        else
        {
            Search();
        }

    }
    protected void gvApplication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
                GridView gvProducts = (GridView)e.Row.FindControl("gvDetails");
                DataTable dt = new DataTable();
                DataTable dtDetail = (DataTable)Session["Details"];
                DataRow[] foundrows = dtDetail.Select(" App_ID = '" + hdnAppID.Value + "' ");
                DataColumn dcAppID = new DataColumn("App_ID");
                dt.Columns.Add(dcAppID);

                DataColumn dcImporter = new DataColumn("Importer");
                dt.Columns.Add(dcImporter);

                DataColumn dcBOE = new DataColumn("BOE");
                dt.Columns.Add(dcBOE);

                DataColumn dcInsOff = new DataColumn("InsOff");
                dt.Columns.Add(dcInsOff);

                DataColumn dcPrd = new DataColumn("Prd");
                dt.Columns.Add(dcPrd);

                DataColumn dcStatus = new DataColumn("st");
                dt.Columns.Add(dcStatus);

                DataColumn dcinsOff = new DataColumn("InspOff");
                dt.Columns.Add(dcinsOff);

                DataColumn dcHS = new DataColumn("HS");
                dt.Columns.Add(dcHS);

                DataColumn Item = new DataColumn("Item");
                dt.Columns.Add(Item);

                DataColumn Sampling = new DataColumn("Sampling");
                dt.Columns.Add(Sampling);

                DataColumn NocDate = new DataColumn("NOCDate");
                dt.Columns.Add(NocDate);
                
                 // Sr_Num added by vishwa case of Bulk Import BOE

                DataColumn Sr_Num = new DataColumn("Sr_Num");
                dt.Columns.Add(Sr_Num);

                DataColumn PNOCProces = new DataColumn("PNOCProces");
                dt.Columns.Add(PNOCProces);
                //  Added By Nandan Rai date(03/05/2016)
                DataColumn FIPS_RCMDN = new DataColumn("FIPS_RCMDN");
                dt.Columns.Add(FIPS_RCMDN);
                //  End Nandan Rai


                // added by mansi for VI report 
                DataColumn VIrpt = new DataColumn("Doc");
                dt.Columns.Add(VIrpt);

                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(),
                   foundrows[i]["InsOff"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["st"].ToString(), foundrows[i]["InspOff"].ToString(),
                   foundrows[i]["HS"].ToString(), foundrows[i]["Item"].ToString(), foundrows[i]["Sampling"].ToString(),foundrows[i]["NOCDate"].ToString(),foundrows[i]["Sr_Num"].ToString(),
                   foundrows[i]["PNOCProces"].ToString(), foundrows[i]["FIPS_RCMDN"].ToString()
                                                             , foundrows[i]["Doc"].ToString()); // Added by mansi for VI report 
            }

            gvProducts.DataSource = dt;
                gvProducts.DataBind();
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
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C704')", true);

        }
    }

    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdnItem");
                Label lblSam = (Label)e.Row.FindControl("lblSam");
                HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
                HiddenField hdnHS = (HiddenField)e.Row.FindControl("hdnHS");
                GridView gvSample = (GridView)e.Row.FindControl("gvSample");
                //************Added by Jitendra as on 15.09.2012****************************//
                HiddenField hdnPNOCProces = (HiddenField)e.Row.FindControl("hdnPNOCProces");
                LinkButton lnkPNOC = (LinkButton)e.Row.FindControl("lnkPNOC");
                Label lblBrk = (Label)e.Row.FindControl("lblBrk");
                //*************************************************************************//
                DataTable dt = new DataTable();
                DataTable dtSubDet = (DataTable)Session["SubDetails"];
                DataRow[] foundrows = dtSubDet.Select(" App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "' AND Item='" + hdnItem.Value + "'");

                DataColumn dcSamID = new DataColumn("SamID");
                dt.Columns.Add(dcSamID);

                DataColumn dcLAB = new DataColumn("LAB");
                dt.Columns.Add(dcLAB);

                DataColumn dcS_ID = new DataColumn("S_ID");
                dt.Columns.Add(dcS_ID);

                DataColumn dcRes = new DataColumn("Res");
                dt.Columns.Add(dcRes);

                DataColumn Appid = new DataColumn("App_ID");
                dt.Columns.Add(Appid);

                DataColumn HSCode = new DataColumn("HS");
                dt.Columns.Add(HSCode);

                DataColumn Item = new DataColumn("Item");
                dt.Columns.Add(Item);

              

                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["SamID"].ToString(), foundrows[i]["LAB"].ToString(), foundrows[i]["S_ID"].ToString(),
                    foundrows[i]["Res"].ToString(), foundrows[i]["App_ID"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["Item"].ToString()
                    );
                }

                gvSample.DataSource = dt;
                gvSample.DataBind();


                if (dt.Rows.Count == 0)
                {
                    lblSam.Visible = true;
                }
                //************Added by Jitendra as on 15.09.2012****************************//
                if (hdnPNOCProces.Value == "Y")
                {
                    lnkPNOC.Visible = true;
                    lblBrk.Visible = true;
                                
                }
                else
                {
                    lnkPNOC.Visible = false;
                    lblBrk.Visible = false;
                }
                //*************************************************************************//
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
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C704')", true);

        }
    }
    protected void lnkReport_Click(object sender, EventArgs e)
    {
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnkReport = (LinkButton)sender;

            HiddenField hdnAppID = (HiddenField)lnkReport.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)lnkReport.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)lnkReport.FindControl("hdnItem");

            DataTable d1 = (DataTable)Session["Details"];
            DataRow[] foundrows = d1.Select(" App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "' AND Item='" + hdnItem.Value + "'");


            Session["BOE"] = foundrows[0].ItemArray[1].ToString();
            Session["HS"] = foundrows[0].ItemArray[8].ToString();
            Session["App_ID"] = foundrows[0].ItemArray[9].ToString();
            Session["Item"] = foundrows[0].ItemArray[2].ToString();

             //--Code Added by vishwa For Bulk Import Without BOE

            HiddenField hdnSr_Num = (HiddenField)lnkReport.FindControl("hdnSr_Num");
            Session["hdnSr_Num"] = hdnSr_Num.Value;


            Response.Redirect("ViewLabDetals.aspx");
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
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C704')", true);
        }

    }

    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnkNOC = (LinkButton)sender;

            HiddenField hdnBOE = (HiddenField)lnkNOC.FindControl("hdnBOE");
            HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)lnkNOC.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)lnkNOC.FindControl("hdnItem");
            HiddenField hdnNocDt = (HiddenField)lnkNOC.FindControl("hdnNocDt");
            // Added By Nandan Rai date(03/05/2016) for FIPS
            HiddenField HdnFIPSRCMDN = (HiddenField)lnkNOC.FindControl("HdnFIPSRCMDN");
            // End Nandan Rai
            //DataTable d2 = (DataTable)Session["Details"];
            //DataRow[] foundrows = d2.Select(" App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "' AND Item='" + hdnItem.Value + "'");

            this.Context.Items["App_ID"] = hdnAppID.Value;
            this.Context.Items["HS"] = hdnHS.Value;
            this.Context.Items["BOE"] = hdnBOE.Value;
            this.Context.Items["Item"] = hdnItem.Value;

            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            string CheckDt = "14/04/2013";
            DateTime NocCheckDt = DateTime.Parse(CheckDt, format);
            DateTime NocDate = DateTime.Parse(hdnNocDt.Value.ToString(), format);
            if (HdnFIPSRCMDN.Value.ToString().Trim() == "N")
            {
                Response.Redirect("ListNOC_FIPS_Certificate.aspx", false);
            }
            else if (NocDate < NocCheckDt)
            {
                Response.Redirect("NOC_CertificateOld.aspx", false);
            }
            else
            {
                // Response.Redirect("NOC_Certificate.aspx", false);
                Server.Transfer("NOC_Certificate.aspx", true);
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
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C704')", true);
        }

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CompositeDataTypes1 MyProp = new CompositeDataTypes1();
        DataSet ds = new DataSet();
        if (txtSrchAppID.Text == "" || txtSrchAppID.Text == "ICA2012110000XXXX")
        {
            consignmentID = "";
        }
        else
        {
            consignmentID = txtSrchAppID.Text.Trim();
        }

        if (txtSrchFDate.Text == "" || txtSrchFDate.Text == "DD/MM/YYYY")
        {
            FromDate = "";
        }
        else
        {
            FromDate = txtSrchFDate.Text;
        }

        if (txtSrchTDate.Text == "" || txtSrchTDate.Text == "DD/MM/YYYY")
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

        if (TxtBOE.Text == "Bill of Entry" || TxtBOE.Text == "")
        {
            MyProp.BillofEntry = "";
        }

        else
        {
            MyProp.BillofEntry = TxtBOE.Text.Trim();
        }

        MyProp.InspOfficerID = InspOfficerID;
        MyProp.ConsignmentID = consignmentID;
        MyProp.Country = SourceC;
        MyProp.AppliedFDate = FromDate;
        MyProp.AppliedTDate = Todate;

        try
        {
            client.Open();
            ds = client.SearchBindApprovedNOC(MyProp);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["Details"] = ds.Tables[1];
                Session["SubDetails"] = ds.Tables[2];
                client.Close();
                Sflag = false;
                gvApplication.DataSource = ds.Tables[0];
                gvApplication.DataBind();
                tdNOC.Visible = true;
            }
            else
            {
                gvApplication.DataBind();
                tdNOC.Visible = false;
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
            ds.Dispose();
            ds = null;
        }

    }

    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        bindApplication();
        ResetSearch();
    }

    void ResetSearch()
    {
        txtSrchAppID.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        TxtBOE.Text = "";
    }
    protected void gvApplication_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            bindApplication();
        }
        else
        {
            Search();
        }
        DataTable ds = (DataTable)gvApplication.DataSource;
        DataTable dtSortTable = ds;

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
    #region Added by jitendra as on 14.09.2015**********************************//

    protected void lnkPNOC_Click(object sender, EventArgs e)
    {
        LinkButton lnkNOC = (LinkButton)sender;

        HiddenField hdnBOE = (HiddenField)lnkNOC.FindControl("hdnBOE");
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
        HiddenField hdnHS = (HiddenField)lnkNOC.FindControl("hdnHS");
        HiddenField hdnItem = (HiddenField)lnkNOC.FindControl("hdnItem");
        HiddenField hdnNocDt = (HiddenField)lnkNOC.FindControl("hdnNocDt");

        this.Context.Items["App_ID"] = hdnAppID.Value;
        this.Context.Items["HS"] = hdnHS.Value;
        this.Context.Items["BOE"] = hdnBOE.Value;
        this.Context.Items["Item"] = hdnItem.Value;
        Server.Transfer("PNOC_Certificate.aspx", true);

    }
    #endregion
}
