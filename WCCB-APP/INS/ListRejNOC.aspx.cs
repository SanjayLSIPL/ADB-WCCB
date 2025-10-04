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
using FSSAI_Officer;
using FSSAI_ImportLogin;


public partial class AO_ListRejNOC : System.Web.UI.Page
{
    static int dir;
    string consignmentID = "", SourceC = "", FromDate = "", Todate = "", SourcePort="";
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
        if (!Page.IsPostBack)
        {
            bindApplication();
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
    void bindApplication()
    {
        /// <summary>
        /// Purpose                     : To Get the list of application for rejected NOC.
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
            ds = client.BindRejectedNOC(Session["InspOfficerID"].ToString());
            Session["Details"] = ds.Tables[1];
            Session["SubDetails"] = ds.Tables[2];
            Session["RejDetails"] = ds.Tables[4];
            client.Close();
            Sflag = true;
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();

            drpSrchSourceCountry.DataSource = ds.Tables[3];
            drpSrchSourceCountry.DataTextField = "Country_Name";
            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataBind();

            drpPort.DataSource = ds.Tables[8];
            drpPort.DataTextField = "port_name";
            drpPort.DataValueField = "port_id";
            drpPort.DataBind();

            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
            drpPort.Items.Insert(0, new ListItem("Select", "0"));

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
        /// <summary>
        /// Purpose                     : gvApplication gridview RowDataBound event to Bind the grid.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by FICS Team.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
                FSSAIProperty myProp = new FSSAIProperty();
               
                GridView gvDetails = (GridView)e.Row.FindControl("gvDetails");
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

                DataColumn NCCSts = new DataColumn("NCCFW");
                dt.Columns.Add(NCCSts);

                DataColumn NCCDt = new DataColumn("NCCDt");
                dt.Columns.Add(NCCDt);


                 // Sr_Num added by vishwa case of Bulk Import BOE

                DataColumn Sr_Num = new DataColumn("Sr_Num");
                dt.Columns.Add(Sr_Num);

                DataColumn PNOCProces = new DataColumn("PNOCProces");
                dt.Columns.Add(PNOCProces);


                // added by mansi for VI report 
                DataColumn VIrpt = new DataColumn("Doc");
                dt.Columns.Add(VIrpt);


                // ended by mansi

                for (int i = 0; i < foundrows.Length; i++)
                {
                    // added by mansi for VI report 

                    DataTable dtRej = new DataTable();
                    DataTable dtSubDet = (DataTable)Session["RejDetails"];
                    DataRow[] foundrowsDoc = dtSubDet.Select(" App_ID = '" + hdnAppID.Value + "' AND HS = '" + foundrows[i]["HS"].ToString() + "' AND Boe='" + foundrows[i]["BOE"].ToString() + "' AND Item='" + foundrows[i]["Item"].ToString() + "'");
                    // ended by mansi

                    // Chnaged by mansi for VI report 
                    if (foundrowsDoc.Length > 0)
                    {
                        dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(),
                        foundrows[i]["InsOff"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["st"].ToString(),
                        foundrows[i]["InspOff"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["Item"].ToString(),
                        foundrows[i]["Sampling"].ToString(), foundrows[i]["NCCFW"].ToString(), foundrows[i]["NCCDt"].ToString(), foundrows[i]["Sr_Num"].ToString(),
                        foundrows[i]["PNOCProces"].ToString(),
                        foundrowsDoc[0]["Doc"].ToString());
                    }
                    else
                    {
                        dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(),
                        foundrows[i]["InsOff"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["st"].ToString(),
                        foundrows[i]["InspOff"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["Item"].ToString(),
                        foundrows[i]["Sampling"].ToString(), foundrows[i]["NCCFW"].ToString(), foundrows[i]["NCCDt"].ToString(), foundrows[i]["Sr_Num"].ToString(),
                        foundrows[i]["PNOCProces"].ToString(),
                        null);
                    }
                    // Added by mansi
                }

                gvDetails.DataSource = dt;
                gvDetails.DataBind();
               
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
    protected void gvDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : gvProducts gridview RowDataBound event to Bind the grid at the spacefic condition.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
           


            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                               

                HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnNCCStatus");
                HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdnItem");
                Label lblSam = (Label)e.Row.FindControl("lblSam");
                HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
                HiddenField hdnHS = (HiddenField)e.Row.FindControl("hdnHS");
                HiddenField hdnBoe = (HiddenField)e.Row.FindControl("hdnBOE");
                //************Added by Jitendra as on 15.09.2012****************************//
                HiddenField hdnPNOCProces = (HiddenField)e.Row.FindControl("hdnPNOCProces");
                LinkButton lnkPNOC = (LinkButton)e.Row.FindControl("lnkPNOC");
                Label lblBrk = (Label)e.Row.FindControl("lblBrk");
                //*************************************************************************//

                if (hdnStatus.Value == "LAB")
                {
                    GridView gvSample = (GridView)e.Row.FindControl("gvSample");
                    DataTable dt = new DataTable();
                    DataTable dtSubDet = (DataTable)Session["SubDetails"];
                    DataRow[] foundrows = dtSubDet.Select(" App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "' AND Boe='" + hdnBoe.Value + "' AND Item='" + hdnItem.Value + "'");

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

                    DataColumn Boe = new DataColumn("Boe");
                    dt.Columns.Add(Boe);
                    for (int i = 0; i < foundrows.Length; i++)
                    {
                        dt.Rows.Add(foundrows[i]["SamID"].ToString(), foundrows[i]["LAB"].ToString(), foundrows[i]["S_ID"].ToString(),
                        foundrows[i]["Res"].ToString(), foundrows[i]["App_ID"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["Item"].ToString(),
                        foundrows[i]["Boe"].ToString());
                    }
                    gvSample.DataSource = dt;
                    gvSample.DataBind();
                }

                // Added by mansi for blank grid for reject in scruitny on 07.08.2018
                else if(hdnStatus.Value == "ScrFailed")
                {
                   
                    GridView gvRejDtls = (GridView)e.Row.FindControl("gridRejVI");
                   
                    
                    gvRejDtls.EmptyDataText="N/A";
                    gvRejDtls.DataSource=null;
                    gvRejDtls.DataBind();
                    gvRejDtls.EmptyDataRowStyle.HorizontalAlign = HorizontalAlign.Center;
                   
                }
                // Ended by mansi  on 07.08.2018
                else
                {
                    LinkButton linkRpt = (LinkButton)e.Row.FindControl("lnkReport");
                    Label lblBar = (Label)e.Row.FindControl("lblBar");
                    GridView gvRejDtls = (GridView)e.Row.FindControl("gridRejVI");
                    DataTable dtRej = new DataTable();
                    DataTable dtSubDet = (DataTable)Session["RejDetails"];
                    DataRow[] foundrows = dtSubDet.Select(" App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "' AND Boe='" + hdnBoe.Value + "' AND Item='" + hdnItem.Value + "'");
                    DataColumn RsnSmplNotCollcted = new DataColumn("RsnSmplNotCollcted");
                    dtRej.Columns.Add(RsnSmplNotCollcted);
                    DataColumn NocDate = new DataColumn("NocDate");
                    dtRej.Columns.Add(NocDate);
                    DataColumn Doc = new DataColumn("Doc");
                    dtRej.Columns.Add(Doc);

                    for (int i = 0; i < foundrows.Length; i++)
                    {
                        dtRej.Rows.Add(foundrows[i]["RsnSmplNotCollcted"].ToString(), foundrows[i]["NocDate"].ToString(), foundrows[i]["Doc"].ToString());
                    }

                    gvRejDtls.DataSource = dtRej;
                    gvRejDtls.DataBind();
                    lblBar.Visible = false;
                    linkRpt.Visible = false;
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


                //*************************************************************************//
                //if (dt.Rows.Count == 0)
                //{
                //    lblSam.Visible = true;
                //}

                //}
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




    protected void gridRejVI_RowDataBound(object sender, GridViewRowEventArgs e)
    {
       
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                /*****  Commented by mansi ************/
                //HiddenField hdnDoc = (HiddenField)e.Row.FindControl("hdnDoc");
                //HyperLink lnkDoc = (HyperLink)e.Row.FindControl("lnkDoc");
                //if (!string.IsNullOrEmpty(hdnDoc.Value))
                //{
                //    lnkDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDoc.Value;
                //}
                //else
                //{
                //    lnkDoc.Text="N/A";
                //}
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
        /// <summary>
        /// Purpose                     : lnkReport link button click event to use to display the LAB  report of the application.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnkReport = (LinkButton)sender;

            HiddenField hdnAppID = (HiddenField)lnkReport.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)lnkReport.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)lnkReport.FindControl("hdnItem");
            HiddenField hdnBOE = (HiddenField)lnkReport.FindControl("hdnBOE");

            //DataTable d1 = (DataTable)Session["Details"];
            //DataRow[] foundrows = d1.Select(" App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "' AND Item='" + hdnItem.Value + "'");


            //Session["BOE"] = foundrows[0].ItemArray[1].ToString();
            //Session["HS"] = foundrows[0].ItemArray[8].ToString();
            //Session["App_ID"] = foundrows[0].ItemArray[9].ToString();
            //Session["Item"] = foundrows[0].ItemArray[2].ToString();
            Session["BOE"] = hdnBOE.Value;
            Session["HS"] = hdnHS.Value;
            Session["App_ID"] = hdnAppID.Value;
            Session["Item"] = hdnItem.Value;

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
    //protected void lnkNOCRej_Click(object sender, EventArgs e)
    //{
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    FSSAI_OfficerClient client = new FSSAI_OfficerClient();
    //    try
    //    {
    //        LinkButton lnkNOC = (LinkButton)sender;

    //        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppIDRej");
    //        HiddenField hdnHS = (HiddenField)lnkNOC.FindControl("hdnHSRej");
    //        HiddenField hdnItem = (HiddenField)lnkNOC.FindControl("hdnItemRej");
    //        HiddenField hdnBOE = (HiddenField)lnkNOC.FindControl("hdnBoeRej");
    //        Session["BOE"] = hdnBOE.Value;
    //        Session["HS"] = hdnHS.Value;
    //        Session["App_ID"] = hdnAppID.Value;
    //        Session["Item"] = hdnItem.Value;

    //        Response.Redirect("NCC_Certificate.aspx", false);
    //    }
    //    catch (Exception Ex)
    //    {
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string ssn = Session["USERTYPE"].ToString();
    //        string MassageST = Ex.Message + " On " + Ex.StackTrace;
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
    //        LGN.Close();
    //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C704')", true);
    //    }

    //}
    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : lnkNOC link button click event to use to display the NOC of the application which has been rejected.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnkNOC = (LinkButton)sender;
            HiddenField hdnBOE = (HiddenField)lnkNOC.FindControl("hdnBOE");
            HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)lnkNOC.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)lnkNOC.FindControl("hdnItem");
            HiddenField hdnNCCDt = (HiddenField)lnkNOC.FindControl("hdnNCCDt");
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
            DateTime NocDate = DateTime.Parse(hdnNCCDt.Value.ToString(), format);
            if (NocDate < NocCheckDt)
            {
                Response.Redirect("Rej_CertificateOld.aspx", false);
            }
            else
            {
                //Response.Redirect("NCC_Certificate.aspx", false);
                Server.Transfer("NCC_Certificate.aspx", true);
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
        /// <summary>
        /// Purpose                     : To Get the list of application for rejected NOC (After Search).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        FSSAIProperty MyProp = new FSSAIProperty();
        if (txtSrchAppID.Text == "" || txtSrchAppID.Text == "ICA2012110000XXXX")
        {
            consignmentID = "";
        }
        else
        {
            consignmentID = txtSrchAppID.Text.Trim();
        }

        if (txtSrchFDate.Text == "" || txtSrchFDate.Text == "DD/MM/DDDD")
        {
            FromDate = "";
        }
        else
        {
            FromDate = txtSrchFDate.Text;
        }

        if (txtSrchTDate.Text == "" || txtSrchTDate.Text == "DD/MM/DDDD")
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
        if (drpPort.SelectedValue.ToString() == "0")
        {
            SourcePort = "";
        }
        else
        {
            SourcePort = drpPort.SelectedValue.ToString();
        }

        if (TxtBOE.Text == "Bill of Entry" || TxtBOE.Text == "")
        {
            MyProp.BOE = "";
        }

        else
        {
            MyProp.BOE = TxtBOE.Text.Trim();
        }

        MyProp.AOID = Session["InspOfficerID"].ToString();
        MyProp.ConsignmentID = consignmentID;
        MyProp.Country = SourceC;
        MyProp.AppliedFDate = FromDate;
        MyProp.AppliedTDate = Todate;
        MyProp.PortID = SourcePort;

        try
        {
            client.Open();
            ds = client.SearchBindRejectedNOC(MyProp);
            Sflag = false;
            Session["Details"] = ds.Tables[1];
            Session["SubDetails"] = ds.Tables[2];
            Session["RejDetails"] = ds.Tables[5];
            client.Close();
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
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C704')", true);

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
        /// <summary>
        /// Purpose                     : This function used to Reset all search control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        txtSrchAppID.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        TxtBOE.Text = "";
    }
    protected void gvApplication_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        gvApplication.PageIndex = e.NewSelectedIndex;
        bindApplication();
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
    #region Added by jitendra as on 15.09.2015**********************************//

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
