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

public partial class INS_INSPHome : System.Web.UI.Page
{
    string InsID;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        else
        {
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
                InsID = Session["InspOfficerID"].ToString();
                BindData();
                BindaAppAckByAO();
            }
        }
    }

    void BindData()
    {
        int mint = Convert.ToInt32(ConfigurationManager.AppSettings["Default_Time"]);
        //************************ Added by Nandan rai date (01/01/2016) to for dynamic caching genrete*
        string CacheId = Session["USERID"].ToString();

        DataSet ds = new DataSet();
        //created by nandan rai date (01/01/2016)
      //  if (Cache[CacheId] == null)  //************************ Added by Nandan rai date (01/01/2016) Check condition Cache momory null *
       // {
            InspectionOfficerClient Client = new InspectionOfficerClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            Client.Open();
            ds = Client.INSPHome(InsID);
            Cache.Insert(CacheId, ds, null, DateTime.Now.AddMinutes(mint), TimeSpan.Zero);// insert data in cache and  data one mint hold in cache
            Session["GetApp"] = ds.Tables[7];
            Session["sampDtls"] = ds.Tables[8];
            Client.Close();
            lnk_New.Text = ds.Tables[0].Rows[0][0].ToString();
            lnk_Sent_Clarification.Text = ds.Tables[1].Rows[0][0].ToString();
            lnk_Clarified.Text = ds.Tables[2].Rows[0][0].ToString();
            lnk_Rjctd_scrtny.Text = ds.Tables[3].Rows[0][0].ToString();
           lnkAppScrunity.Text = ds.Tables[9].Rows[0][0].ToString();
            lnk_new_Inspection.Text = ds.Tables[6].Rows[0][0].ToString();
            lnk_Inspected_App.Text = ds.Tables[10].Rows[0][0].ToString();
            lnkBOEDtl.Text = ds.Tables[5].Rows[0][0].ToString();
            lnk_TOPendingApp.Text = ds.Tables[4].Rows[0][0].ToString();

        lnk_Waiting_Appoint.Text = ds.Tables[11].Rows[0][0].ToString();
        lnk_Wtng_UsrAck.Text = ds.Tables[12].Rows[0][0].ToString();
        lnk_CR_INS.Text = ds.Tables[13].Rows[0][0].ToString();

        lnk_RR_Insp.Text = ds.Tables[14].Rows[0][0].ToString();
        lnk_Issuance_NOC.Text = ds.Tables[15].Rows[0][0].ToString();
        lnk_AssignTO_NOC.Text = ds.Tables[16].Rows[0][0].ToString();

        ////commented by nandan rai lnk_SampleNotDone,lnk_FrwredLaB,lnkLog,
        LinkButton[] LNK = { lnk_New, lnk_Sent_Clarification, lnk_Clarified, lnk_Rjctd_scrtny, lnk_new_Inspection, lnk_Inspected_App, 
            lnkBOEDtl, lnk_TOPendingApp, lnkAppScrunity ,lnk_Waiting_Appoint,lnk_Wtng_UsrAck,lnk_CR_INS,lnk_RR_Insp,lnk_Issuance_NOC,lnk_AssignTO_NOC};
          foreach (LinkButton L in LNK)
        {
            if (L.Text.Length < 2)
            {
                L.Text = "0" + L.Text;
            }
        }

        foreach (LinkButton L in LNK)
        {
            if (int.Parse(L.Text) > 0)
            {
                L.Enabled = true;
            }
            else
            {
              //  L.Enabled = false;
            }
        }
        //}
        //else
        //{
        //    ds = (DataSet)Cache[CacheId];//********  Cache data insert into data set when memory not null
        //    Session["GetApp"] = ds.Tables[6];
        //    Session["sampDtls"] = ds.Tables[7];
        //    lnk_New.Text = ds.Tables[0].Rows[0][0].ToString();
        //    lnk_Pending.Text = ds.Tables[1].Rows[0][0].ToString();
        //    lnk_forwordtoLab.Text = ds.Tables[2].Rows[0][0].ToString();
        //    lnk_Descrpncy.Text = ds.Tables[5].Rows[0][0].ToString();
        //    lnkRejsam.Text = ds.Tables[8].Rows[0][0].ToString();
        //    lnkRejclr.Text = ds.Tables[9].Rows[0][0].ToString();
        //    lnkScrutiny.Text = ds.Tables[10].Rows[0][0].ToString();
        //   lnkNOCApproval.Text = ds.Tables[12].Rows[0][0].ToString();
        //    lnkPendingNOC.Text = ds.Tables[13].Rows[0][0].ToString();
        //    //commented by nandan rai lnk_SampleNotDone,lnk_FrwredLaB,lnkLog,
        //    LinkButton[] LNK = { lnk_New, lnk_Pending, lnk_forwordtoLab, lnk_Descrpncy, lnkRejsam, lnkRejclr, lnkScrutiny, lnkNOCApproval, lnkPendingNOC };
        //    foreach (LinkButton L in LNK)
        //    {
        //        if (L.Text.Length < 2)
        //        {
        //            L.Text = "0" + L.Text;
        //        }
        //    }

        //    foreach (LinkButton L in LNK)
        //    {
        //        if (int.Parse(L.Text) > 0)
        //        {
        //            L.Enabled = true;
        //        }
        //        else
        //        {
        //            L.Enabled = false;
        //        }
        //    }
        //}
    }
    void BindaAppAckByAO()
    {
        /// <summary>
        /// Purpose                     : This code block used to fetch unprocessed Samples/Sample Nos/CHA for Inspection Officer Home Page.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            DataTable DT = (DataTable)Session["GetApp"];
           // grd_AppAcknoledgedByAO.DataSource = DT;
           // grd_AppAcknoledgedByAO.DataBind();
            if (DT.Rows.Count > 10)
            {

            }

        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }
    protected void lnk_Process_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To process the application 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        try
        {
            LinkButton lnkP = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnkP.NamingContainer;
            HiddenField hid_CID = (HiddenField)row.FindControl("hid_CID");
            HiddenField lbl_SMPL = (HiddenField)row.FindControl("lbl_NoSMPL");
            HiddenField HD = (HiddenField)row.FindControl("hid_HSCode");
            HiddenField Item = (HiddenField)row.FindControl("hid_Item");
            Label lblNSample = (Label)row.FindControl("lblSamples");
            Label lblRSample = (Label)row.FindControl("lblSamples1");
            HiddenField Hdn_BillOfEntry = (HiddenField)row.FindControl("Hdn_BillOfEntry");
            Session["SMPL"] = lbl_SMPL.Value;
            Session["ItemC"] = Item.Value;
            Session["ConsID"] = hid_CID.Value;
           InsertSampleID(hid_CID.Value, Item.Value, HD.Value, lbl_SMPL.Value, lblNSample.Text, lblRSample.Text, Hdn_BillOfEntry.Value);
            BindaAppAckByAO();
            Response.Redirect("PrintSampleID.aspx");
        }
        catch (Exception Ex)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred " + Ex.Message.ToString() + "')", true);
        }
    }
    public void InsertSampleID(string CID, string Item, string HD, string SMPL, string NSample, string RSample, string BillOfEntry)
    {
        /// <summary>
        /// Purpose                     : To insert the SampleID.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            Client.Open();
            CompositeDataTypes1 myprop1 = new CompositeDataTypes1();
            myprop1.ConsignmentID = CID;
            myprop1.InspOfficerID = InsID;
            Session["InspOfficerID"] = InsID;
            myprop1.HSCode = HD;
            myprop1.NoOfSMPL = NSample;
            myprop1.ItemCode = Item;
            myprop1.NSample = NSample;
            myprop1.RSample = RSample;
            myprop1.BillofEntry = BillOfEntry;
            CompositeDataTypes1 obj = Client.InsertSampleID(myprop1);
            Client.Close();

        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MassageST = Ex.Message + " On " + Ex.StackTrace;

            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }

            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }
    
    protected void grd_AppAcknoledgedByAO_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
       // grd_AppAcknoledgedByAO.PageIndex = e.NewPageIndex;
        BindaAppAckByAO();
    }

    protected void lnkRejsam_Click(object sender, EventArgs e)
    {
        //New Inspection Assignment:
        Response.Redirect("../INS/RejNotFitAnalysisApp.aspx", false);
    }

    protected void lnkRejclr_Click(object sender, EventArgs e)
    {
        //New Inspection Assignment:
        Response.Redirect("../INS/ListofRejRecmmClar.aspx", false);
    }

    protected void lnk_New_Click(object sender, EventArgs e)
    {
        //New Inspection Assignment:
        Response.Redirect("../INS/FreshApps.aspx", false);
    }
    protected void lnk_Pending_Click(object sender, EventArgs e)
    {
        //Pending For Sampling: 
        Response.Redirect("../INS/updateVisualInsp.aspx", false);
    }
    protected void lnk_Inspected_Click(object sender, EventArgs e)
    {
        //Sampling Not Done: 
        Response.Redirect("../INS/AllInspected.aspx", false);
    }
    protected void lnk_forwordtoLab_Click(object sender, EventArgs e)
    {
        //Sample forword to LAB:
        Response.Redirect("../INS/SampleSubmittoLab.aspx", false);
    }
    protected void lnk_ViewAll_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/InspectionOffHome.aspx", false);
    }

    protected void lnk_FrwredLaB_Click(object sender, EventArgs e)
    {
        //Sample forwarded to be LAB:  
        Response.Redirect("../INS/SampleSubmittedtoLab.aspx", false);
    }
    protected void lnk_Descrpncy_Click(object sender, EventArgs e)
    {
        //Descrpncy Verification
              Response.Redirect("../INS/DiscVarAssgn.aspx", false);

    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        string Stype = drp_Search.SelectedValue;
        string Squery = txt_Search.Text;
        Response.Redirect("SearchResult.aspx?Stype=" + Stype + "&Squery=" + Squery);

    }

    protected void grd_AppAcknoledgedByAO_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            GridView gridSampDtl = (GridView)e.Row.FindControl("gridSampDtls");
            Label lblConsID = (Label)e.Row.FindControl("lblConsignID");
            Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
            DataTable sampDetails = (DataTable)Session["sampDtls"];
            DataTable dtSample = new DataTable();
            DataRow[] foundrows = sampDetails.Select("ConsignmentID = '" + lblConsID.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "' ");

            DataColumn dcPrd = new DataColumn("Description");
            dtSample.Columns.Add(dcPrd);
            DataColumn dcRadSample = new DataColumn("NoofRadSamples");
            dtSample.Columns.Add(dcRadSample);
            DataColumn dcSample = new DataColumn("NoofSample");
            dtSample.Columns.Add(dcSample);
            DataColumn dcContId = new DataColumn("ContainerTobeGrounded");
            dtSample.Columns.Add(dcContId);
            for (int i = 0; i < foundrows.Length; i++)
            {
                dtSample.Rows.Add(foundrows[i]["Description"].ToString(), foundrows[i]["NoofRadSamples"].ToString(), foundrows[i]["NoofSample"].ToString(),
                foundrows[i]["ContainerTobeGrounded"].ToString());
            }

            gridSampDtl.DataSource = dtSample;
            gridSampDtl.DataBind();
        }
    }
    protected void lnkScrutiny_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/TO_Scrutiny.aspx", false);
    }
    protected void lnkLog_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/ScrutinyAppDetails.aspx", false);
    }
    protected void lnkNOCApproval_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/Samples_NOCProcess.aspx", false);
    }
    protected void lnkPendingNOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/Issuenoc_TO.aspx", false);
    }

    //****************************  Added by nandan rai date (01/01/2016) for refresh this page**************************************//
    void BindDataRefresh()
    {
        int mint = Convert.ToInt32(ConfigurationManager.AppSettings["Default_Time"]);
        //************************ Added by Nandan rai date (01/01/2016) to for dynamic caching genrete*
        string CacheId = Session["USERID"].ToString();
        DataSet ds = new DataSet();
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        Client.Open();
        ds = Client.INSPHome(InsID);
        Cache.Insert(CacheId, ds, null, DateTime.Now.AddMinutes(mint), TimeSpan.Zero);// insert data in cache and  data one mint hold in cache
        //Session["GetApp"] = ds.Tables[6];
        //Session["sampDtls"] = ds.Tables[7];
        Client.Close();
        LinkButton[] LNK = { lnk_New, lnk_Sent_Clarification, lnk_Clarified, lnk_Rjctd_scrtny, lnk_new_Inspection, lnk_Inspected_App, lnkBOEDtl, lnk_TOPendingApp };
        foreach (LinkButton L in LNK)
        {
            if (L.Text.Length < 2)
            {
                L.Text = "0" + L.Text;
            }
        }

        foreach (LinkButton L in LNK)
        {
            if (int.Parse(L.Text) > 0)
            {
                L.Enabled = true;
            }
            else
            {
                L.Enabled = false;
            }
        }
        }
    protected void LnkRefresh_Click(object sender, EventArgs e)
    {
        BindDataRefresh();
    }
    //*************************************  End Nandan Rai **************************************************//

    protected void lnk_Sent_Clarification_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/ListScrResubmit.aspx", false);

    }

    protected void lnk_Clarified_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/ListClarified.aspx", false);
    }

    protected void lnk_Rjctd_scrtny_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/ListScrRejected.aspx", false);
    }

    protected void lnk_TOPendingApp_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/ListClarifiedTO.aspx", false);

    }

    protected void lnkBOEDtl_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/Sw_itemapprove_reject.aspx", false);

    }

    protected void lnk_new_Inspection_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/ApptRec.aspx", false);

    }

    protected void lnk_Inspected_App_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/AllInspected.aspx", false);

    }

    protected void lnkAppScrunity_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/TO_Scrutiny.aspx", false);
    }
    protected void lnk_Waiting_Appoint_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/ApptRec.aspx");
    }
    protected void lnk_Wtng_UsrAck_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/PendingAppointments.aspx");
    }
    protected void lnk_CR_INS_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/AppReqIns.aspx");
    }
    protected void lnk_RR_Insp_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/RejRecomm.aspx");
    }
    protected void lnk_Issuance_NOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../INS/Issuenoc.aspx");
    }
    protected void lnk_IAssignTO_NOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/Recall_NOC.aspx");

    }
}
