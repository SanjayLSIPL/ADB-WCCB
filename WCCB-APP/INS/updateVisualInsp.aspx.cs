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
using InspectionOfficer;
using FSSAI_ImportLogin;
using FSSAI_Officer;

public partial class InspectionOfficer_updateVisualInsp : System.Web.UI.Page
{
    DataSet dsSam, ds;
    string InsID;

    string SrchAppID = "", AppliedBy = "", InspFrmDate = "", InspToDate = "";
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
        if (Session["USERTYPE"] == null)
            Response.Redirect("~/Default.aspx");
        if (Session["InspOfficerID"] == null)
        {
            Response.Redirect("~/error.htm");
        }
        else
        {
            InsID = Session["InspOfficerID"].ToString();

            if (!Page.IsPostBack)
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
                RemoveItemFromCache();
                InsID = Session["InspOfficerID"].ToString();
                BindApplication();
            }
            
        }
    }

    public void RemoveItemFromCache()
    {
        if (Cache["AppforUpdateVisualInsp"] != null )
            Cache.Remove("AppforUpdateVisualInsp");
        if (Cache["SampleforUpdateVisualInsp"] != null)
            Cache.Remove("SampleforUpdateVisualInsp");
    }
    void BindApplication()
    {
        /// <summary>
        /// Purpose                     : To Get List of Application(s) - For Visual Inspection
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            int mint = Convert.ToInt32(ConfigurationManager.AppSettings["Default_Time"].ToString());
            //************************ Added by Nandan rai date (24/12/2015) to for dynamic caching genrete*
            string AppforUpdateVisualInsp = "VIAPP" + Session["USERID"].ToString();
            string SampleforUpdateVisualInsp = "VISAMPLE" + Session["USERID"].ToString();

            //if (Cache[AppforUpdateVisualInsp] == null && Cache[SampleforUpdateVisualInsp] == null)//************************ Added by Nandan rai date (24/12/2015) Check condition Cache momory null *
            //{

                Client.Open();
                ds = Client.BindAppforUpdateVisualInsp(InsID);
                dsSam = Client.BindSampleforUpdateVisualInsp_INS(InsID);
                //cerated by nandan rai(05/08/2015) add only if condition  if (dsSam.Tables.Count > 0)
                if (dsSam.Tables.Count > 0)
                {
                    Cache.Insert(SampleforUpdateVisualInsp, dsSam, null, DateTime.Now.AddMinutes(mint), TimeSpan.Zero);// insert data in cache and  data one mint hold in cache
                    Session["dsDetails"] = dsSam.Tables[0];
                }// end nandan rai
                //cerated by nandan rai(05/08/2015) add only if condition if (ds.Tables.Count > 0)
                if (ds.Tables.Count > 0)
                {
                    Cache.Insert(AppforUpdateVisualInsp, ds, null, DateTime.Now.AddMinutes(mint), TimeSpan.Zero);// insert data in cache and  data one mint hold in cache
                    if (ds.Tables.Count == 2)//Condition added by Manjur 06.11.2014
                    {
                        Session["dsDetails1"] = ds.Tables[1];
                    }
                    gvSampleUpdate.DataSource = ds;
                    gvSampleUpdate.DataBind();
                    Client.Close();
                    Sflag = true;
                }// end nandan rai
            //}
            //else
            //{
            //    dsSam = (DataSet)Cache[SampleforUpdateVisualInsp]; //********  Cache data insert into data set when memory not null
            //    ds = (DataSet)Cache[AppforUpdateVisualInsp]; //********  Cache data insert into data set when memory not null
               
            //    //cerated by nandan rai(05/08/2015) add only if condition  if (dsSam.Tables.Count > 0)
            //    if (dsSam.Tables.Count > 0)
            //    {
                    
            //        Session["dsDetails"] = dsSam.Tables[0];
            //    }// end nandan rai
            //    //cerated by nandan rai(05/08/2015) add only if condition if (ds.Tables.Count > 0)
            //    if (ds.Tables.Count > 0)
            //    {
                   
            //        if (ds.Tables.Count == 2)//Condition added by Manjur 06.11.2014
            //        {
            //            Session["dsDetails1"] = ds.Tables[1];
            //        }
            //        gvSampleUpdate.DataSource = ds;
            //        gvSampleUpdate.DataBind();
                  
            //        Sflag = true;
            //    }// end nandan rai
            //}

        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }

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
    protected void gvSampleUpdate_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Bind the nested grid with respect the master grid consignmentID.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    GridView gvSampleUpdateDetails = (GridView)e.Row.FindControl("gvSampleUpdateDetails");
            //    Label lblAppID = (Label)e.Row.FindControl("lblID");
            //    Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
            //    Label lbl = (Label)e.Row.FindControl("lbl");
            //    LinkButton lnkProcess = (LinkButton)e.Row.FindControl("lnkProcess");

            //    DataRow[] foundrow;
            //    DataTable dtDet = (DataTable)Session["dsDetails"];
            //    foundrow = dtDet.Select(" C_ID = '" + lblAppID.Text + "' AND CFSLocation='"+lblCFSLoc.Text+"'");
            //    DataTable dt = new DataTable();

            //    DataColumn dcSamID = new DataColumn("SAMID");
            //    dt.Columns.Add(dcSamID);

            //    DataColumn dcPRD = new DataColumn("PRDCTS");
            //    dt.Columns.Add(dcPRD);

            //    DataColumn dcBOE = new DataColumn("BOE");
            //    dt.Columns.Add(dcBOE);

            //    DataColumn HS = new DataColumn("HS");
            //    dt.Columns.Add(HS);

            //    DataColumn DESC = new DataColumn("DESC");
            //    dt.Columns.Add(DESC);

            //    DataColumn BOE = new DataColumn("BillofEntry");
            //    dt.Columns.Add(BOE);             


            //    for (int i = 0; i < foundrow.Length; i++)
            //    {
            //        dt.Rows.Add(foundrow[i]["SAMID"].ToString(), foundrow[i]["PRDCTS"].ToString(), foundrow[i]["BOE"].ToString(),
            //        foundrow[i]["HS"].ToString(), foundrow[i]["DESC"].ToString(), foundrow[i]["BillofEntry"].ToString());
            //    }

            //    DataRow[] foundrowPending;
            //    DataTable dtDet1 = (DataTable)Session["dsDetails1"];
            //    foundrowPending = dtDet1.Select(" ConsignmentID = '" + lblAppID.Text + "'");

            //    if (foundrowPending.Length > 0)
            //    {
            //        lbl.Visible = true;
            //        lnkProcess.Visible = false;
            //    }

            //    if (dt.Rows.Count == 0)
            //    {
            //        gvSampleUpdateDetails.EmptyDataText = "";
            //    }

            //    gvSampleUpdateDetails.DataSource = dt;
            //    gvSampleUpdateDetails.DataBind();
            //}
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }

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

    protected void lnk_View_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To view and print the sample details. 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
            HiddenField hdnSender = (HiddenField)row.FindControl("hdnSender");
            Label lblCFSLoc = (Label)row.FindControl("lblCFSLoc");
            Session["ConsID"] = hdnAppID.Value;
            //Session["HSCode"] = hdnHS.Value;
            //Session["ItemC"] = hdnItem.Value;
            Session["Sender"] = hdnSender.Value;
            Session["CfsforSample"] = lblCFSLoc.Text;
            //Response.Redirect("~/INS/PrintSampleID.aspx");
            Response.Redirect("~/INS/SampleDetails.aspx", false);
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }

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
    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Process the sample for update the visual inspection details for the sample.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
            HiddenField hdnSender = (HiddenField)row.FindControl("hdnSender");
            Label lblCFSLoc = (Label)row.FindControl("lblCFSLoc");
            Session["AppID"] = hdnAppID.Value;
            Session["CID_A"] = hdnAppID.Value;
            Session["VICFSLoc"] = lblCFSLoc.Text;
            //Session["HSCode"] = hdnHS.Value;
            //Session["ItemC"] = hdnItem.Value;
            Session["Sender"] = hdnSender.Value;

            //Altaf 28122012
            Label lblINS = (Label)row.FindControl("lblINS");
            Session["InsDate"] = lblINS.Text;
            //Response.Redirect("~/INS/VisualInspectionEntry.aspx");
            Response.Redirect("~/INS/UpdateVI.aspx", false);
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }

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

    protected void gvSampleUpdate_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvSampleUpdate.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindApplication();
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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindApplication();
        ResetSearch();
    }

    void Search()
    {

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        CompositeDataTypes1 MyProp = new CompositeDataTypes1();

        if (txtSrchAppID.Text == "ICA2013020000XXXX" || txtSrchAppID.Text == "")
        {
            SrchAppID = "";
        }
        else
        {
            SrchAppID = txtSrchAppID.Text.Trim();
        }

        if (txtAppliedBy.Text == "Company Name" || txtAppliedBy.Text == "")
        {
            AppliedBy = "";
        }
        else
        {
            AppliedBy = txtAppliedBy.Text.Trim();
        }

        if (txtInspFrmDate.Text == "DD/MM/YYYY" || txtInspFrmDate.Text == "")
        {
            InspFrmDate = "";
        }
        else
        {
            InspFrmDate = txtInspFrmDate.Text;
        }

        if (txtInspToDate.Text == "DD/MM/YYYY" || txtInspToDate.Text == "")
        {
            InspToDate = "";
        }
        else
        {
            InspToDate = txtInspToDate.Text;
        }

        if (TxtSampID.Text == "Sample ID" || TxtSampID.Text == "")
        {
            MyProp.SampleID = "";
        }
        else
        {
            MyProp.SampleID = TxtSampID.Text.Trim();
        }
        if (TxtBOE.Text == "BOE" || TxtBOE.Text == "")
        {
            MyProp.BillofEntry = "";
        }
        else
        {
            MyProp.BillofEntry = TxtBOE.Text.Trim();
        }
        

        try
        {
            MyProp.InspOfficerID = InsID;
            MyProp.ConsignmentID = SrchAppID;
            MyProp.AppliedBy = AppliedBy;
            MyProp.AppointmentFromDate = InspFrmDate;
            MyProp.AppointmentToDate = InspToDate;

            Client.Open();
            ds = Client.BindSampleforUpdateVisualInspSearch(MyProp);
            Client.Close();

            //Session["dsDetails1"] = ds.Tables[1];
            //Session["dsDetails"] = ds.Tables[2];

            gvSampleUpdate.DataSource = ds.Tables[0];
            gvSampleUpdate.DataBind();



            Sflag = true;

        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }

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
    void ResetSearch()
    {
        txtSrchAppID.Text = "";
        txtAppliedBy.Text = "";
        txtInspFrmDate.Text = "";
        txtInspToDate.Text = "";
        TxtBOE.Text = "";
        TxtSampID.Text = "";
    }

     //********************************************   Refresh Page call data from database make method by************************//
    void BindApplicationRefresh()
    {
        /// <summary>
        /// Purpose                     : To bind the data which is store in cache the Document which is related the IGM.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            int mint = Convert.ToInt32(ConfigurationManager.AppSettings["Default_Time"].ToString());
            //************************ Added by Nandan rai date (01/01/2016) to for dynamic caching genrete*
            string AppforUpdateVisualInsp = "VIAPP" + Session["USERID"].ToString();
            string SampleforUpdateVisualInsp = "VISAMPLE" + Session["USERID"].ToString();

           

                Client.Open();
                ds = Client.BindAppforUpdateVisualInsp(InsID);
                dsSam = Client.BindSampleforUpdateVisualInsp(InsID);
                //cerated by nandan rai(05/08/2015) add only if condition  if (dsSam.Tables.Count > 0)
                if (dsSam.Tables.Count > 0)
                {
                    Cache.Insert(SampleforUpdateVisualInsp, dsSam, null, DateTime.Now.AddMinutes(mint), TimeSpan.Zero);// insert data in cache and  data one mint hold in cache
                    Session["dsDetails"] = dsSam.Tables[0];
                }// end nandan rai
                //cerated by nandan rai(05/08/2015) add only if condition if (ds.Tables.Count > 0)
                if (ds.Tables.Count > 0)
                {
                    Cache.Insert(AppforUpdateVisualInsp, ds, null, DateTime.Now.AddMinutes(mint), TimeSpan.Zero);// insert data in cache and  data one mint hold in cache
                    if (ds.Tables.Count == 2)//Condition added by Manjur 06.11.2014
                    {
                        Session["dsDetails1"] = ds.Tables[1];
                    }
                    gvSampleUpdate.DataSource = ds;
                    gvSampleUpdate.DataBind();
                    Client.Close();
                    Sflag = true;
                }// end nandan rai
           

        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }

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
   
    protected void LnkRefresh_Click(object sender, EventArgs e)
    {
        BindApplication();
    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("updateVisualInsp.aspx");

    }
    protected void lnkViewDetails_Click(object sender, EventArgs e)
    {
        MPE1.Show();
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
        BindAppforUpdateVisualInspDetails(hdnAppID.Value);
    }

    void BindAppforUpdateVisualInspDetails(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindAppforUpdateVisualInspDetails(Session["InspOfficerID"].ToString(), ConignmentID);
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
    //*********************************  End Seema Verma **************************************//

}
