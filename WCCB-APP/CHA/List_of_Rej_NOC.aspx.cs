using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CHA;
using FSSAI_ImportLogin;
using System.Configuration;

public partial class CHA_List_of_Rej_NOC : System.Web.UI.Page
{
    string LicenseNo;
    string ConID = "", HSCode = "", IECODE = "", BOE = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        LicenseNo = Session["LicenseNo"].ToString();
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
            BindApplications_NOC_Rejected();
        }
        
    }

    /// <summary>
    /// Purpose : Bind Application for list of rejectd NOC.
    /// Created by : FICS Development Team.
    /// Created on : Feb 2011
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    void BindApplications_NOC_Rejected()
    {
        DataSet ds = new DataSet();
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Sflag = true;
            client.Open();
            ds = client.BindApplications_NOC_Rejected(LicenseNo);
            client.Close();

            Session["dtDetails"] = ds.Tables[1];
            Session["dtSample"] = ds.Tables[2];
            Session["VIRejected"] = ds.Tables[3];
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
           // int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            int a = LGN.ErrorLog(PageName, Method_name, MassageST + "," + LicenseNo.ToString(), ssn);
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
    /// Purpose :               : To Bind the grid.
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 27-08-2012.
    /// </summary>

    protected void gvApplication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");

                GridView gvProducts = (GridView)e.Row.FindControl("gvProducts");

                DataTable dtDetails = (DataTable)Session["dtDetails"];

                DataTable dt = new DataTable();

                DataRow[] foundrows = dtDetails.Select(" CID = '" + hdnAppID.Value + "' ");
                DataColumn dcAppID = new DataColumn("CID");
                dt.Columns.Add(dcAppID);

                DataColumn dcImporter = new DataColumn("Importer");
                dt.Columns.Add(dcImporter);

                DataColumn dcBOE = new DataColumn("BOE");
                dt.Columns.Add(dcBOE);

                DataColumn dcInsOff = new DataColumn("InsOff");
                dt.Columns.Add(dcInsOff);

                DataColumn dcSamID = new DataColumn("SamID");
                dt.Columns.Add(dcSamID);

                DataColumn dcRes = new DataColumn("Res");
                dt.Columns.Add(dcRes);

                DataColumn dcPrd = new DataColumn("Prd");
                dt.Columns.Add(dcPrd);

                DataColumn dcStatus = new DataColumn("st");
                dt.Columns.Add(dcStatus);

                DataColumn dcinsOff = new DataColumn("InspOff");
                dt.Columns.Add(dcinsOff);

                DataColumn dcHS = new DataColumn("HS");
                dt.Columns.Add(dcHS);

                DataColumn dcDays = new DataColumn("Days");
                dt.Columns.Add(dcDays);

                DataColumn dcFlag = new DataColumn("Flag");
                dt.Columns.Add(dcFlag);

                DataColumn dcITEM = new DataColumn("ITEM");
                dt.Columns.Add(dcITEM);

                DataColumn dcCFS = new DataColumn("CFS");
                dt.Columns.Add(dcCFS);

                // added by mansi for VI report 
                DataColumn VIrpt = new DataColumn("Doc");
                dt.Columns.Add(VIrpt);

                //Added by mansi
                DataColumn dcReport = new DataColumn("Report");
                dt.Columns.Add(dcReport);
                // Ended by mansi


                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["CID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["InsOff"].ToString(), foundrows[i]["SamID"].ToString(), foundrows[i]["Res"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["st"].ToString(), foundrows[i]["InspOff"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["Days"].ToString(), foundrows[i]["Flag"].ToString(), foundrows[i]["ITEM"].ToString(), foundrows[i]["CFS"].ToString()
                                            , foundrows[i]["Doc"].ToString() // Added by mansi for VI report 
                                            , foundrows[i]["Report"].ToString()); // Added by mansi for VI report 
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
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    /// <summary>
    /// Purpose :               : To bind the product nested gridview.
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 01-08-2012.
    /// </summary>

    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
                HiddenField hdnCFS = (HiddenField)e.Row.FindControl("hdnCFS");
                HiddenField hdnHS = (HiddenField)e.Row.FindControl("hdnHS");
                HiddenField hdn_RetestFlag = (HiddenField)e.Row.FindControl("hdn_RetestFlag");

                HiddenField hdnNOCDays = (HiddenField)e.Row.FindControl("hdnNOCDays");
                LinkButton lnk_ApplyForReTest = (LinkButton)e.Row.FindControl("lnk_ApplyForReTest");
                
                HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdnItem");


                //In next line change the value 100 to 30. 
                DataTable DT = (DataTable)Session["VIRejected"];


                DataRow[] rows = DT.Select("APPID='" + hdnAppID.Value + "' and ITEMCODE='"+hdnItem.Value+"'");
                if (rows.Length > 0 && rows[0]["CFS"].ToString() == hdnCFS.Value)
                {
                    if (hdnNOCDays.Value != "" && int.Parse(hdnNOCDays.Value) <= 30)
                    {
                        lnk_ApplyForReTest.Text = "No Sample Available for Re-Test";
                        lnk_ApplyForReTest.Visible = true;
                        lnk_ApplyForReTest.Enabled = false;
                    }
                    else
                    {
                        lnk_ApplyForReTest.Text = "Prescribed duration for apply Re-Test exceeded";
                        lnk_ApplyForReTest.Enabled = false;
                    }
                }
                else
                {
                    if (hdnNOCDays.Value != "" && int.Parse(hdnNOCDays.Value) <= 30)
                    {
                        lnk_ApplyForReTest.Text = "Apply for Re-Test";
                        lnk_ApplyForReTest.Visible = true;
                        lnk_ApplyForReTest.Enabled = true;
                    }
                    else
                    {
                        lnk_ApplyForReTest.Text = "Prescribed duration for apply Re-Test exceeded";
                        lnk_ApplyForReTest.Enabled = false;
                    }
                    if (hdn_RetestFlag.Value == "Y")
                    {
                        lnk_ApplyForReTest.Visible = true;
                        lnk_ApplyForReTest.Enabled = false;
                        lnk_ApplyForReTest.Text = "Applied For ReTesting";

                    }
                }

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

                //***Added by mansi for lab Report ********/

                HiddenField hdnlabstatus = (HiddenField)e.Row.FindControl("hdnlabstatus");
                HiddenField hdnReportfile = (HiddenField)e.Row.FindControl("hdnReportfile");
                HyperLink lnk_Report = (HyperLink)e.Row.FindControl("lnk_Report");


                if (!string.IsNullOrEmpty(hdnReportfile.Value))
                {
                    if (hdnlabstatus.Value.Trim().Equals("FAILED") || hdnlabstatus.Value.Trim().Equals("Failed"))
                    {
                        lnk_Report.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnReportfile.Value;
                    }
                    else
                    {
                        lnk_Report.Text = "N/A (Lab Report)";
                    }
                }
                else
                {
                    lnk_Report.Text = "";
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
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }

    /// <summary>
    /// Purpose :               : Link to show the Rejected NOC details.
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 03-08-2012.
    /// </summary>

    protected void lnkNOC_Click(object sender, EventArgs e)
    {

        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnkNOC = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnkNOC.NamingContainer;

            HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
            HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
            HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
            HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");

            //Session["BOE"] = hdnBOE.Value;
            //Session["HS"] = hdnHS.Value;
            //Session["CID_A"] = hdnAppID.Value;
            //Session["AppID"] = hdnAppID.Value;
            //Session["Item"] = hdnItem.Value;


            this.Context.Items["BOE"] = hdnBOE.Value;
            this.Context.Items["HS"] = hdnHS.Value;
            //this.Context.Items["CID_A"] = hdnAppID.Value;
            this.Context.Items["App_ID"] = hdnAppID.Value;
            this.Context.Items["Item"] = hdnItem.Value;

            Server.Transfer("NCC_Certificate.aspx");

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

    /// <summary>
    /// Purpose :               : lnk Apply For ReTest.
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 03-09-2012.
    /// </summary>

    protected void lnkApplyForReTest_Click(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnkNOC = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnkNOC.NamingContainer;

            HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
            HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
            HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
            HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
            HiddenField hdnSampleID = (HiddenField)row.FindControl("hdnSampleID");


            Session["BOE"] = hdnBOE.Value;
            Session["HS"] = hdnHS.Value;
            Session["CID_A"] = hdnAppID.Value;
            Session["AppID"] = hdnAppID.Value;
            Session["ITEM"] = hdnItem.Value;
            Session["SampleID"] = hdnSampleID.Value;
            Response.Redirect("Apply_for_Retest.aspx");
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
    /// <summary>
    /// Purpose :               : Click to view the full details of the Application.
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 03-09-2012.
    /// </summary>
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
            //Response.Redirect("AppView.aspx");
            //************Added By Jitendra as on 26.06.2015 
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "window.open('AppView.aspx');", true);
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
    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvApplication.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindApplications_NOC_Rejected();
        }
        else
        {
            Search();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {
        /// <summary>
        /// Purpose : Bind Application for list of rejectd NOC(after search).
        /// Created by : FICS Development Team.
        /// Created on : Feb 2011
        /// 27/08/2012 : Comments Added By Bhanu
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        CompositeDataTypes MyProp = new CompositeDataTypes();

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
        if (txtIECODE.Text == "" || txtIECODE.Text == "0391139XXX")
        {
            IECODE = "";
        }
        else
        {
            IECODE = txtIECODE.Text;
        }
        if (txtBillofEntry.Text == "" || txtBillofEntry.Text == "669XXXX")
        {
            BOE = "";
        }
        else
        {
            BOE = txtBillofEntry.Text;
        }

        MyProp.IECODE = IECODE;
        MyProp.HSCode = HSCode;
        MyProp.BillofEntry = BOE;
        MyProp.ConsignmentID = ConID;
        MyProp.CHA_LicenceNo = Session["LicenseNo"].ToString();

        try
        {
            Sflag = false;
            client.Open();
            ds = client.BindApplications_NOC_RejectedSearch(MyProp);
            client.Close();
            Session["dtDetails"] = ds.Tables[1];
            Session["dtSample"] = ds.Tables[2];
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
        BindApplications_NOC_Rejected();
        Reset();
    }
    void Reset()
    {
        /// <summary>
        /// Purpose : This function is used to reset the controls.
        /// Created by : FICS Development Team.
        /// Created on : Feb 2011
        /// 27/08/2012 : Comments Added By Bhanu
        /// </summary>
        txtHsCode.Text = "";
        txtConsignmentID.Text = "";
        txtIECODE.Text = "";
        txtBillofEntry.Text = "";
    }

    // Added by mansi


    // Ended by mansi
}
