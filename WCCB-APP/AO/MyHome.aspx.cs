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
using System.Data.SqlClient;
using FSSAI_Officer;
using FSSAI_ImportLogin;
using System.Collections.Generic;

public partial class AO_MyHome : System.Web.UI.Page
{
    string AOID;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AOID"] == null || Session["AOID"].ToString() == "")
        {
            Response.Redirect("../Home.aspx");
        }
        else
        {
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
                GetData(AOID);
            }
            
        }
    }
    protected void Timer_Tick(object sender, EventArgs e)
    {
        GetData(AOID);
    }
    public void GetData(string AOID)
    {
        /// <summary>
        /// Purpose                     : To bind the application status.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Mukesh Kumar on Feb 2012.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetAOHomeStatus(AOID);
            if (ds != null && ds.Tables.Count > 0)//condition added by manjur 26/11/2014 exception name cannot find table 0
            {
            lnk_New.Text = ds.Tables[0].Rows[0][0].ToString();
            lnk_Sent_Clarification.Text = ds.Tables[1].Rows[0][0].ToString();
            lnk_Clarified.Text = ds.Tables[2].Rows[0][0].ToString();
            lnk_Rjctd_scrtny.Text = ds.Tables[3].Rows[0][0].ToString();
            lnk_Payment_Done.Text = ds.Tables[4].Rows[0][0].ToString();

            lnk_Waiting_Appoint.Text = ds.Tables[5].Rows[0][0].ToString();
            lnk_Wtng_UsrAck.Text = ds.Tables[6].Rows[0][0].ToString();
            lnk_CR_Applicant.Text = ds.Tables[7].Rows[0][0].ToString();
            lnk_CR_INS.Text = ds.Tables[8].Rows[0][0].ToString();
            lnk_discrepancies_INS.Text = ds.Tables[9].Rows[0][0].ToString();
            lnk_CHA_Regstrtn.Text = ds.Tables[10].Rows[0][0].ToString();
            lnk_Apprvd_Regtrtn.Text = ds.Tables[11].Rows[0][0].ToString();
            lnk_Rejctd_Regtrtn.Text = ds.Tables[12].Rows[0][0].ToString();

            lnk_Wtng_FrwdLab.Text = ds.Tables[13].Rows[0][0].ToString();
            lnk_Frwrdd_ToLab.Text = ds.Tables[14].Rows[0][0].ToString();
            lnk_Ack_ByLab.Text = ds.Tables[15].Rows[0][0].ToString();
            lnk_NotFit_Anlysis.Text = ds.Tables[16].Rows[0][0].ToString();
            lnk_Rtst_Rqst.Text = ds.Tables[17].Rows[0][0].ToString();
            lnk_Rtst_Pymnt.Text = ds.Tables[18].Rows[0][0].ToString();
            lnk_FrwrdSmpl_Lab.Text = ds.Tables[19].Rows[0][0].ToString();
            lnk_Rtst_Issuance_NOC.Text = ds.Tables[20].Rows[0][0].ToString();
            lnk_Descrepancy_Vrfctn.Text = ds.Tables[21].Rows[0][0].ToString();
            lnk_RR_Insp.Text = ds.Tables[22].Rows[0][0].ToString();
            lnk_Issuance_NOC.Text = ds.Tables[23].Rows[0][0].ToString();
            lnk_Descrepancy_FxdByApplcnt.Text = ds.Tables[24].Rows[0][0].ToString();
            linkappsampling.Text = ds.Tables[25].Rows[0][0].ToString();
            lnk_CHALicRenewal.Text = ds.Tables[26].Rows[0][0].ToString();//******************Added By Jitendra as on 29.08.2014******************//
            lnkRejsample.Text = ds.Tables[27].Rows[0][0].ToString();
            lblRejsAppr.Text = ds.Tables[28].Rows[0][0].ToString();
            lnkRejsApIns.Text = ds.Tables[29].Rows[0][0].ToString();
            lnkRecall.Text = ds.Tables[30].Rows[0][0].ToString();
            lnkLog.Text = ds.Tables[31].Rows[0][0].ToString();
            lnk_AssignTO_NOC.Text = ds.Tables[32].Rows[0][0].ToString();
            lnk_TOPendingApp.Text = ds.Tables[33].Rows[0][0].ToString();//******************Added By Jitendra as on 01.07.2015******************//
             lnk_Recomm_NOC.Text = ds.Tables[34].Rows[0][0].ToString();//******************Added By Jitendra as on 20.07.2015******************//
             lnkBOEDtl.Text = ds.Tables[35].Rows[0][0].ToString();//******************Added By Jitendra as on 30.01.2016******************//


                lnkAppScrunity.Text= ds.Tables[36].Rows[0][0].ToString();
                lnk_Sent_Clarification.Text = ds.Tables[37].Rows[0][0].ToString();
                lnk_Clarified.Text = ds.Tables[38].Rows[0][0].ToString();
                lnk_Rjctd_scrtny.Text = ds.Tables[39].Rows[0][0].ToString();
                lnk_new_Inspection.Text = ds.Tables[40].Rows[0][0].ToString();
                lnk_Issuance_NOC.Text = ds.Tables[41].Rows[0][0].ToString();
                lnk_RR_Insp.Text = ds.Tables[42].Rows[0][0].ToString();
            }
            client.Close();
            List<LinkButton> listOfButtons = new List<LinkButton>();
            listOfButtons.Add(lnk_New);
            listOfButtons.Add(lnk_Sent_Clarification);
            listOfButtons.Add(lnk_Clarified);
            listOfButtons.Add(lnk_Rjctd_scrtny);
            listOfButtons.Add(lnk_Payment_Done);
            listOfButtons.Add(lnk_Waiting_Appoint);
            listOfButtons.Add(lnk_Wtng_UsrAck);
            listOfButtons.Add(lnk_CR_Applicant);
            listOfButtons.Add(lnk_CR_INS);
            listOfButtons.Add(lnk_discrepancies_INS);
            listOfButtons.Add(lnk_CHA_Regstrtn);
            listOfButtons.Add(lnk_Apprvd_Regtrtn);
            listOfButtons.Add(lnk_Rejctd_Regtrtn);
            listOfButtons.Add(lnk_Wtng_FrwdLab);
            listOfButtons.Add(lnk_Frwrdd_ToLab);
            listOfButtons.Add(lnk_Ack_ByLab);
            listOfButtons.Add(lnk_NotFit_Anlysis);
            listOfButtons.Add(lnk_Rtst_Rqst);
            listOfButtons.Add(lnk_Rtst_Pymnt);
            listOfButtons.Add(lnk_FrwrdSmpl_Lab);
            listOfButtons.Add(lnk_Rtst_Issuance_NOC);
            listOfButtons.Add(lnk_Descrepancy_Vrfctn);
            listOfButtons.Add(lnk_RR_Insp);
            listOfButtons.Add(lnk_Issuance_NOC);
            listOfButtons.Add(lnk_Descrepancy_FxdByApplcnt);
            listOfButtons.Add(linkappsampling);
            listOfButtons.Add(lnk_CHALicRenewal);
            listOfButtons.Add(lnkRejsample);
            listOfButtons.Add(lblRejsAppr);
            listOfButtons.Add(lnkRejsApIns);
            listOfButtons.Add(lnkRecall);
            listOfButtons.Add(lnkLog);
            listOfButtons.Add(lnk_AssignTO_NOC);
            listOfButtons.Add(lnk_TOPendingApp);
            listOfButtons.Add(lnk_Recomm_NOC);
            listOfButtons.Add(lnkBOEDtl);//**************Added by Jitendra as on 30.01.2016
            listOfButtons.Add(lnkAppScrunity);
            listOfButtons.Add(lnk_new_Inspection);
             
            int B;

            for (int i = 0; i < listOfButtons.Count; i++)
            {
                if (listOfButtons[i].Text.Length < 2)
                {

                    if (listOfButtons[i].Text.Length == 1)
                    {
                        listOfButtons[i].Text = "0" + listOfButtons[i].Text;

                    }
                    else
                    {
                        listOfButtons[i].Text = "00";
                        listOfButtons[i].Enabled = false;


                    }
                }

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
    }
    protected void btn_Search_Click(object sender, EventArgs e)
    {
        string Stype = drp_Search.SelectedValue;
        string Squery = txt_Search.Text;
        Response.Redirect("../AO/SearchResult.aspx?Stype=" + Stype + "&Squery=" + Squery);

    }

    protected void lnkRejsample_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/RejSamUnackapp.aspx");
    }

    protected void lblRejsAppr_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/RejectSamAppReq.aspx");
    }
    protected void lnkRejsApIns_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListRejSamAppReq.aspx");
    }
    protected void lnk_New_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/FreshApps.aspx");
    }
    protected void lnk_Sent_Clarification_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListScrResubmit.aspx");
    }

    protected void lnk_Clarified_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListClarified.aspx");
    }
    protected void lnk_Wtng_FrwdLab_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/FwdSampleToLab.aspx");
    }
    protected void lnk_Frwrdd_ToLab_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/SampleSubmittedtoLab.aspx");
    }
    protected void lnk_Ack_ByLab_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/SampleAckByLab.aspx");
    }
    protected void lnk_NotFit_Anlysis_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/Samplesnotfitforanalysis.aspx");
    }
    protected void lnk_CHA_Regstrtn_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/CHA_ApplicationForApproval.aspx");
    }
    protected void lnk_Apprvd_Regtrtn_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ApprovedRequests.aspx");
    }
    protected void lnk_Rejctd_Regtrtn_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ApprovedRequests.aspx");
    }
    protected void lnk_CFS_Lctn_Click(object sender, EventArgs e)
    {
        //HardCode "00";
    }
    protected void lnk_Rtst_Rqst_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListRetest.aspx");
    }
    protected void lnk_Rtst_Pymnt_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ReTest_ApprovePayment.aspx");

    }
    protected void lnk_FrwrdSmpl_Lab_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/Retest_SampleFarwardtoLab.aspx");
    }
    protected void lnk_Rtst_Issuance_NOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ReTest_ListPendingNOC.aspx");

    }
    protected void lnk_Waiting_Appoint_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListAssignInsp.aspx");
    }
    protected void lnk_Wtng_UsrAck_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/PendingAppointments.aspx");
    }
    protected void lnk_CR_Applicant_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ViApptStatus.aspx");
    }
    protected void lnk_CR_INS_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/AppReqIns.aspx");
    }
    protected void lnk_discrepancies_INS_Click(object sender, EventArgs e)
    {
        //Application(s) for which discrepancies where Reported by Inspector 
        Response.Redirect("../AO/ListDescVI.aspx");
    }

    protected void lnk_Descrepancy_Vrfctn_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/LstDiscVer.aspx");
    }
    protected void lnk_Descrepancy_FxdByApplcnt_Click(object sender, EventArgs e)
    {
        //Don`t have Bin for this....
        Response.Redirect("../AO/ListDescVIfx.aspx");

    }
    protected void lnk_RR_Insp_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListRejNOC.aspx");
    }
    protected void lnk_Issuance_NOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/Issuenoc.aspx");
    }
    protected void lnk_Payment_Done_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListofDraftPayment.aspx");

    }
    protected void lnk_Rjctd_scrtny_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListScrRejected.aspx");
    }

    protected void linkappsampling_click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListAppsWaitingSmpl.aspx");
    }
    
    //************Added By Jitendra as on 29.08.2014******************//
    protected void lnk_CHALicRenewal_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/CHA_ProfileChange.aspx");
    }
    //

    protected void lnkRecall_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/Recall.aspx");
    }
    protected void lnkLog_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/AssignedAppTO.aspx");
        
    }
    protected void lnk_IAssignTO_NOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ScrutinyListAO.aspx");
        
    }
    protected void lnk_TOPendingApp_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListClarifiedTO.aspx");
    }
    
    protected void lnk_Recomm_NOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/SamplesFor_NOC_Approval.aspx");
    }
    //*************Added by Jitendra as on 30.01.2016**********//
    protected void lnkBOEDtl_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/ListClarified_PADR.aspx");
    }
    //****************end***************************************//
    protected void lnkAppScrunity_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/TO_Scrutiny.aspx", false);
    }
    protected void lnk_new_Inspection_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/PendingAppointments.aspx", false);

    }
}
