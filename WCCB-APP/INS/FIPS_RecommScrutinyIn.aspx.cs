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
using System.Text;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using CHA;

public partial class INS_FIPS_RecommScrutinyIn : System.Web.UI.Page
{
    string Scrutiny;
    string SmplR;
    string NoSMPL;
    string Remarks;
    string mesage;
    string Clarfi;
    string IMP_email = "";
   
    bool b = false;
    bool c = false;
    URLRandomNumber rndnum = new URLRandomNumber();
    int a, Check; 
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        this.MaintainScrollPositionOnPostBack = true;

        if (!IsPostBack)
        {
           // Session["CID_A"] = "ICA20160300004337";
            Get_FIPS_ReCommendation(Session["CID_A"].ToString());
            GetListOfApplicationForScrutiny();
            hdnConsignID.Value = Session["CID_A"].ToString();
            string cutomeflag = "", PortID = "", CFSLocation = "";
            lbl_Success.Text = "SCRUTINY FOR NOC APPLICATION NUMBER " + Session["CID_A"].ToString() + " HAS BEEN UPDATED SUCCESSFULLY WITH FOLLOWING STATUS.";
            SC.Visible = true;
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
    void GetListOfApplicationForScrutiny()
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : Jitendra Kumar
        /// Created on                  : 04.03.2016
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Jitendra as  on 04-03-2016.
        /// Modification History        : Comments Added by Jitendra kumar as on MAR 2016
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
          // BindEdiInfo();
            client.Open();
            DataSet ds = client.GetProductsForScrutiny(Session["CID_A"].ToString());
            client.Close();
            if (ds.Tables.Count > 0)
            {
               
                ViewState["ScrutinyAppType"] = ds.Tables[6].Rows[0]["AppType"].ToString();
                grd_Scrutiny.DataSource = ds.Tables[6];
                grd_Scrutiny.DataBind();
                 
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
        }

    }

  
  protected void grd_Scrutiny_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet status = new DataSet();
        LGN.Open();
        status = LGN.ScoreCardStatus();
        LGN.Close();
      if (e.Row.RowType == DataControlRowType.DataRow)
        {
          
            CheckBox chkBxSelect = (CheckBox)e.Row.FindControl("chkBxSelect");
            DropDownList drp_ScrStatus = (DropDownList)e.Row.FindControl("drp_ScrStatus");
            RadioButtonList rbtn_SampleReq = (RadioButtonList)e.Row.FindControl("rbtn_SampleReq");
            DropDownList drp_SampleType = (DropDownList)e.Row.FindControl("drp_SampleType");
            TextBox txt_NoOfSamples = (TextBox)e.Row.FindControl("txt_NoOfSamples");
            TextBox txt_Clarification = (TextBox)e.Row.FindControl("txt_Clarification");
            HiddenField hdnFIPS_Reco = (HiddenField)e.Row.FindControl("hdnFIPS_Reco");
          
            
     
           // if (ViewState["ScrutinyAppType"] != null)
           // {
               // DropDownList drpContainer = (DropDownList)e.Row.FindControl("drpContainer");
               // DataTable DtContainer = (DataTable)Session["ContainerList"];
                //HiddenField hdnHSCode = (HiddenField)e.Row.FindControl("hdn_HS");
               // HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdn_ITEM");
               
                //if (ViewState["ScrutinyAppType"].ToString() == "B")
                //{
                //    if (DtContainer.Rows.Count > 1)
                //    {
                //        string bulkContainer = null;
                //        //Count the Number of rows 
                //        int rowContCount = DtContainer.Rows.Count;
                //        for (int i = 0; i < rowContCount; i++)
                //        {
                //            if (i == rowContCount - 1)
                //            {
                //                bulkContainer += DtContainer.Rows[i]["NoofContainer"].ToString();
                //            }
                //            else
                //            {
                //                bulkContainer += DtContainer.Rows[i]["NoofContainer"].ToString() + ",";
                //            }


                //        }
                //        string[] strBulkContainer = bulkContainer.Split(',');
                //        foreach (string container in strBulkContainer)
                //        {
                //            drpContainer.Items.Add(container);
                //        }

                //    }
                //    else
                //    {
                //       if (DtContainer.Rows.Count > 0)
                //        {
                //        string bulkContId = DtContainer.Rows[0]["NoofContainer"].ToString();
                //        //drpContainer.DataSource = bulkContId;
                //        //drpContainer.DataBind();
                //        drpContainer.Items.Insert(0, bulkContId);
                //        //drpContainer.DataTextField = bulkContId;
                //        //drpContainer.DataValueField = bulkContId;
                //         }
                //    }


                //}
               // else
              //  {
                    // For General, ReImport and Partial Import this code block will be executed
                    //DataTable dtContList = new DataTable();
                    //DataRow[] foundrows = DtContainer.Select("ItemCode = '" + hdnItem.Value + "' AND HSCode='" + hdnHSCode.Value + "'  ");

                    //DataColumn dcContainer = new DataColumn("NoofContainer");
                    //dtContList.Columns.Add(dcContainer);

                    //DataColumn dcHSCode = new DataColumn("HSCode");
                    //dtContList.Columns.Add(dcHSCode);

                    //for (int i = 0; i < foundrows.Length; i++)
                    //{
                    //    dtContList.Rows.Add(foundrows[i]["NoofContainer"].ToString());
                    //}
                    // Check the Length of the Container 
                    //string contNo = dtContList.Rows[0]["NoofContainer"].ToString();
                    //if (contNo.Length > 11)
                    //{
                    //    bool flag = true;
                    //    string[] strContainer = contNo.Split(',');
                    //    foreach (string container in strContainer)
                    //    {
                    //        drpContainer.Items.Add(container);
                    //        flag = false;
                    //    }

                    //    if (flag)
                    //    {
                    //        drpContainer.Items.Add(contNo);
                    //    }


                    //}

                    //else
                    //{
                    //    drpContainer.DataSource = dtContList;
                    //    drpContainer.DataTextField = "NoofContainer";
                    //    drpContainer.DataValueField = "NoofContainer";
                    //    drpContainer.DataBind();

                    //}


               // }

            //}
            LinkButton Lnkscorecard = (LinkButton)e.Row.FindControl("Lnkscorecard");
            HiddenField hdn_HS = (HiddenField)e.Row.FindControl("hdn_HS");
            HiddenField hdnSlotNo = (HiddenField)e.Row.FindControl("hdnSlotNo");
            HiddenField hdnRepetitionNo = (HiddenField)e.Row.FindControl("hdnRepetitionNo");
            HiddenField hdnSeqNo = (HiddenField)e.Row.FindControl("hdnSeqNo");
            HiddenField hdnType = (HiddenField)e.Row.FindControl("hdnType");
            DataTable AppntDetails = (DataTable)Session["FIPS_ReComm"];
            HiddenField Hdn_Iecode = (HiddenField)e.Row.FindControl("Hdn_Iecode");
            HiddenField hdnManf = (HiddenField)e.Row.FindControl("hdnManf");
            HiddenField hdnCoO = (HiddenField)e.Row.FindControl("hdnCoO");
           
            string SrchQry = "ConID='" + Session["CID_A"].ToString() + "' and  HSCODE = '" + hdn_HS.Value + "' ";
            if (AppntDetails.Rows.Count > 0)
            {
                if (AppntDetails.Rows[e.Row.RowIndex]["IECODE"].ToString() != "")
                {
                    SrchQry += " and IECODE='" + Hdn_Iecode.Value + "'";
                }
                if (AppntDetails.Rows[e.Row.RowIndex]["COO"].ToString() != "")
                {
                    SrchQry += " and COO='" + hdnCoO.Value + "'";
                }
                if (AppntDetails.Rows[e.Row.RowIndex]["MNF"].ToString() != "")
                {
                    SrchQry += " and MNF='" + hdnManf.Value + "'";
                }

                DataTable dt = new DataTable();
                DataRow[] foundrows1 = AppntDetails.Select(SrchQry);

                DataColumn dcAppntDate = new DataColumn("FIPS_RCMDN");
                dt.Columns.Add(dcAppntDate);

                DataColumn dcCfsLoc = new DataColumn("SlotNo");
                dt.Columns.Add(dcCfsLoc);

                DataColumn dcInspOfficer = new DataColumn("RepetitionNo");
                dt.Columns.Add(dcInspOfficer);

                DataColumn dcRemark = new DataColumn("SeqNo");
                dt.Columns.Add(dcRemark);

                DataColumn dcCfsFlag = new DataColumn("Type");
                dt.Columns.Add(dcCfsFlag);

                DataColumn dcAlertMsg = new DataColumn("AlertMsg");
                dt.Columns.Add(dcAlertMsg);


                for (int i = 0; i < foundrows1.Length; i++)
                {
                    dt.Rows.Add(foundrows1[i]["FIPS_RCMDN"].ToString(), foundrows1[i]["SlotNo"].ToString(), foundrows1[i]["RepetitionNo"].ToString(),
                    foundrows1[i]["SeqNo"].ToString(), foundrows1[i]["Type"].ToString(), foundrows1[i]["AlertMsg"].ToString());
                }
                if (dt.Rows.Count > 0)
                {
                    Lnkscorecard.Enabled = true;
                    if (dt.Rows[0]["Type"].ToString().Trim() == "R")
                    {
                        if (dt.Rows[0]["FIPS_RCMDN"].ToString().Trim() == "Y")
                            Lnkscorecard.Text = "Inspection Required";
                        if (dt.Rows[0]["FIPS_RCMDN"].ToString().Trim() == "N")
                          {
                            Lnkscorecard.Text = "Inspection Not Required";
                            Lnkscorecard.ForeColor = System.Drawing.Color.Red;
                          }

                    }
                    else if (dt.Rows[0]["Type"].ToString().Trim() == "A")
                    {
                        Lnkscorecard.Text = dt.Rows[0]["AlertMsg"].ToString();
                    }

                    else
                    {
                        Lnkscorecard.Text = "HS Code of food item is not classified under risk category";
                        Lnkscorecard.Enabled = false;
                    }
                    hdnFIPS_Reco.Value = dt.Rows[0]["FIPS_RCMDN"].ToString();
                    hdnSlotNo.Value = dt.Rows[0]["SlotNo"].ToString();
                    hdnRepetitionNo.Value = dt.Rows[0]["RepetitionNo"].ToString();
                    hdnSeqNo.Value = dt.Rows[0]["SeqNo"].ToString();
                    hdnType.Value = dt.Rows[0]["Type"].ToString();

                }
                else
                {
                    Lnkscorecard.Text = "HS Code of food item is not classified under risk category";
                    Lnkscorecard.Enabled = false;
                }
            }
            else
            {
                Lnkscorecard.Text = "HS Code of food item is not classified under risk category";
                Lnkscorecard.Enabled = false;
            }

            
        }
  

    }
    protected void rbtn_SampleReq_IndexChanged(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : VARIOUS EVENTS HANDLING & CONTROLS ENABLE DISABLE.
        /// Created by                  : Jitendra Kumar
        /// Created on                  : MAR 2016
        /// Modification History        : ..
        /// Modification History        : Comments Added by Jitendra Kumar as on MAR 2016
        /// </summary>
        //GridVwHeaderChckbox

       

        RadioButtonList rbtn_SReq = (RadioButtonList)sender;
        GridViewRow Grow = (GridViewRow)rbtn_SReq.NamingContainer;
        TextBox txt_Remarks = (TextBox)Grow.FindControl("txt_Clarification");
        TextBox txt_NoSample = (TextBox)Grow.FindControl("txt_NoOfSamples");
        DropDownList drp_SmplType = (DropDownList)Grow.FindControl("drp_SampleType");
        DropDownList drpSmplT = (DropDownList)Grow.FindControl("drp_SampleType");

        if (rbtn_SReq.SelectedValue == "0")
        {
            txt_NoSample.Enabled = false;
            txt_Remarks.Enabled = true;
            drp_SmplType.Enabled = false;
            drpSmplT.Enabled = false;
        }
        else if (rbtn_SReq.SelectedValue == "1")
        {
            txt_NoSample.Enabled = true;
            txt_Remarks.Enabled = true;
            drp_SmplType.Enabled = true;
            drpSmplT.Enabled = true;
        }

    }
    bool GridCheck1()
    {
        /// <summary>
        /// Purpose                     : VALIDATIONS OF PAGE CONTROLS.
        /// Created by                  : Jitendra Kumar
        /// Created on                  : MAR 2016
        /// Modification History        : ..
        /// Modification History        : Comments Added by MUKESH on MAR 2016
        /// </summary>
        bool Flag = true;
        foreach (GridViewRow Grow in grd_Scrutiny.Rows)
        {
            DropDownList drp_Status = (DropDownList)Grow.FindControl("drp_ScrStatus");
            if (drp_Status.SelectedValue == "0")
            {
                Flag = false;
                Label SRNO = (Label)Grow.FindControl("SRNO");
                Scrutiny += SRNO.Text + ",";
            }
        }
        return Flag;
    }
    bool GridCheck2()
    {
        /// <summary>
        /// Purpose                     : VARIOUS VALIDATIONS OF PAGE CONTROLS.
        /// Created by                  : Jitendra Kumar
        /// Created on                  : MAR 2016
        /// Modification History        : ..
        /// Modification History        : Comments Added by MUKESH on MAR 2016
        /// </summary>
        bool Flag = true;
        SmplR = "";
        foreach (GridViewRow Grow in grd_Scrutiny.Rows)
        {
            DropDownList drp_Status = (DropDownList)Grow.FindControl("drp_ScrStatus");

            if (drp_Status.SelectedValue == "1")
            {
                RadioButtonList rbtn = (RadioButtonList)Grow.FindControl("rbtn_SampleReq");
                TextBox txt_Remarks = (TextBox)Grow.FindControl("txt_Clarification");
                TextBox txt_NoS = (TextBox)Grow.FindControl("txt_NoOfSamples");
                HiddenField hdnFIPS_Reco = (HiddenField)Grow.FindControl("hdnFIPS_Reco");//***********(hdnFIPS_Reco) is added by jitendr as on 25.02.2016

                if (rbtn.SelectedValue == "0" && txt_Remarks.Text.Length <= 0 && hdnFIPS_Reco.Value == "Y")//***********(hdnFIPS_Reco) is added by jitendr as on 26.02.2016
                {
                    Flag = false;
                    Label SRNO = (Label)Grow.FindControl("SRNO");
                    SmplR += SRNO.Text + ",";
                    mesage = "For Serial Number(s) " + SmplR + " Please provide a Reason/Remark why sample is NOT required.";
                }
                else if (rbtn.SelectedValue == "1" && txt_NoS.Text.Length <= 0 && hdnFIPS_Reco.Value == "Y")//***********(hdnFIPS_Reco) is added by jitendr as on 25.02.2016
                {
                    Flag = false;
                    Label SRNO = (Label)Grow.FindControl("SRNO");
                    NoSMPL += SRNO.Text + ",";
                    mesage = "For Serial Number(s) " + NoSMPL + " Please provide number of samples to be drawn.";
                }

            }
            else if (drp_Status.SelectedValue == "2")
            {
                TextBox txt_Remarks = (TextBox)Grow.FindControl("txt_Clarification");
                if (txt_Remarks.Text.Length <= 0)
                {
                    Flag = false;
                    Label SRNO = (Label)Grow.FindControl("SRNO");
                    Remarks += SRNO.Text + ",";
                    mesage = "For Serial Number(s) " + Remarks + " Please provide a Reason/Remark for rejection.";
                }

            }
            else if (drp_Status.SelectedValue == "3")
            {
                TextBox txt_Remarks = (TextBox)Grow.FindControl("txt_Clarification");
                if (txt_Remarks.Text.Length <= 0)
                {
                    Flag = false;
                    Label SRNO = (Label)Grow.FindControl("SRNO");
                    Clarfi += SRNO.Text + ",";
                    mesage = "For Serial Number(s) " + Clarfi + " Please provide a Reason/Remark for clarification.";
                }

            }
            else if (drp_Status.SelectedValue == "4")
            {
                TextBox txt_Remarks = (TextBox)Grow.FindControl("txt_Clarification");
                if (txt_Remarks.Text.Length <= 0)
                {
                    Flag = false;
                    Label SRNO = (Label)Grow.FindControl("SRNO");
                    Clarfi += SRNO.Text + ",";
                    mesage = "For Serial Number(s) " + Clarfi + " Please provide a Reason/Remark for Not In Scope.";
                }

            }
        }
        return Flag;
    }
    void UpdateScrutiny()
    {
        /// <summary>
        /// Purpose                     : FINAL SUBMISSION OF DATA AFTER VALIDATIONS
        /// Created by                  : Jitendra Kumar
        /// Created on                  : MAR 2016
        /// Modification History        : DISPOSAL OF CLIENTS. TRY CATCH ADDED ETC
        /// Modification History        : Comments Added by MUKESH on MAR 2016
        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            int i = grd_Scrutiny.Rows.Count;
            int Counter = 0;
            string AppStatus = string.Empty;// Added By jitendra as on 21-Feb-2014
             ViewState["NotInScope"] = "N";// Added By jitendra as on 23-Jun-2015
            //string[] BOE = new string[i];
            string[] HSCODE = new string[i];
            string[] Status = new string[i];
            string[] Remark = new string[i];
            string[] NoofSample = new string[i];
            string[] ContToBeGrounded = new string[i];
            string[] SamlingReqired = new string[i];
            string[] NoofRadSample = new string[i];
            string[] RadSamlingReqired = new string[i];
            string[] ItemCode = new string[i];
            string[] ClarificationReq = new string[i];
            string[] ClarificationAccepted = new string[i];
            //*********Added By Jitendra as on 17.02.2016*************************//
            string[] FIPS_RCMDN = new string[i];
            string[] SlotNo = new string[i];
            string[] RepetitionNo = new string[i];
            string[] SeqNo = new string[i];
            string[] Type = new string[i];

           //******************End***********************************************/
            //*********Added By Jitendra as on 02.03.2016*************************//
            string[] IECODE = new string[i];
            string[] CoO = new string[i];
            string[] MANF = new string[i];
            //******************End***********************************************/
            //string[] CfsLoc = new string[i];
            string[] ContainerID = new string[i];
            foreach (GridViewRow Grow in grd_Scrutiny.Rows)
            {
                DropDownList drp_Status = (DropDownList)Grow.FindControl("drp_ScrStatus");
                DropDownList drp_SanpleTyep = (DropDownList)Grow.FindControl("drp_SampleType");
                RadioButtonList rbtn = (RadioButtonList)Grow.FindControl("rbtn_SampleReq");
                TextBox txt_Remarks = (TextBox)Grow.FindControl("txt_Clarification");
                TextBox txt_NoS = (TextBox)Grow.FindControl("txt_NoOfSamples");
                Label lbl_Container = (Label)Grow.FindControl("lbl_Cont");
                HiddenField hdn_HS = (HiddenField)Grow.FindControl("hdn_HS");
                HiddenField hdn_ITEM = (HiddenField)Grow.FindControl("hdn_ITEM");
                //HiddenField hdn_BOE = (HiddenField)Grow.FindControl("hdn_BOE");
                //HiddenField hdnCFSLoc = (HiddenField)Grow.FindControl("hdnCFSLoc");
                DropDownList drpContainer = (DropDownList)Grow.FindControl("drpContainer");
               
                //*********Added By Jitendra as on 17.02.2016*************************//
                LinkButton Lnkscorecard = (LinkButton)Grow.FindControl("Lnkscorecard");
                HiddenField hdnFIPS_Reco = (HiddenField)Grow.FindControl("hdnFIPS_Reco");
                HiddenField hdnSlotNo = (HiddenField)Grow.FindControl("hdnSlotNo");
                HiddenField hdnRepetitionNo = (HiddenField)Grow.FindControl("hdnRepetitionNo");
                HiddenField hdnSeqNo = (HiddenField)Grow.FindControl("hdnSeqNo");
                HiddenField hdnType = (HiddenField)Grow.FindControl("hdnType");
                FIPS_RCMDN[Counter] = hdnFIPS_Reco.Value;
                SlotNo[Counter] = hdnSlotNo.Value;
                RepetitionNo[Counter] = hdnRepetitionNo.Value;
                SeqNo[Counter] = hdnSeqNo.Value;
                Type[Counter] = hdnType.Value;
                //******************End***********************************************/
                //*********Added By Jitendra as on 02.03.2016*************************//

                HiddenField Hdn_Iecode = (HiddenField)Grow.FindControl("Hdn_Iecode");
                HiddenField hdnCoO = (HiddenField)Grow.FindControl("hdnCoO");
                HiddenField hdnManf = (HiddenField)Grow.FindControl("hdnManf");
                IECODE[Counter] = Hdn_Iecode.Value;
                CoO[Counter] = hdnCoO.Value;
                MANF[Counter] = hdnManf.Value;

                //******************End***********************************************/
                // BOE[Counter] = hdn_BOE.Value.ToString();
                HSCODE[Counter] = hdn_HS.Value.ToString();
                //CfsLoc[Counter] = hdnCFSLoc.Value;
                ContToBeGrounded[Counter] = drpContainer.SelectedItem.Text;
                // ContainerID[Counter] = drpContainer.SelectedItem.Text;
                if (drp_Status.SelectedValue == "3")
                {
                    Status[Counter] = "ReSubmit";
                }
                else
                {
                    Status[Counter] = drp_Status.SelectedItem.Text;
                }
                Remark[Counter] = txt_Remarks.Text;
                NoofSample[Counter] = txt_NoS.Text;
                //------------To SELECT RANDOM CONTAINER FOR GROUNDING----------------
                //string[] Contaners = lbl_Container.Text.Split(',');
                //int Length = int.Parse(Contaners.Length.ToString());
                //string cntnr = "";

                //if (txt_NoS.Text != "")
                //{
                //    if (int.Parse(txt_NoS.Text.ToString()) < Length)
                //    {
                //        cntnr = rndnum.GetRandomNumbers(int.Parse(txt_NoS.Text.ToString()), lbl_Container.Text.ToString());
                //    }
                //    else
                //    {
                //        cntnr = lbl_Container.Text.ToString();
                //    }
                //}
                //else
                //{
                //    cntnr = lbl_Container.Text.ToString();
                //}

                //--------------ENDS HERE--------------
                //ContToBeGrounded[Counter] = cntnr;
      //****************Modify By Jitendra as on 25.02.2016*******************************//
                if (hdnFIPS_Reco.Value == "N")
                {
                    SamlingReqired[Counter] = "N";
                }
                else
                {

                    if (rbtn.SelectedItem.Text == "Yes")
                    {
                        SamlingReqired[Counter] = "Y";
                    }
                    else
                    {
                        SamlingReqired[Counter] = "N";
                    }
                }
                //**************************End****************************************//
                if (drp_SanpleTyep.SelectedValue == "3")
                {
                    RadSamlingReqired[Counter] = "Y";
                    NoofRadSample[Counter] = "1";
                }
                else
                {
                    RadSamlingReqired[Counter] = "N";
                    NoofRadSample[Counter] = "0";
                }
                ItemCode[Counter] = hdn_ITEM.Value.ToString();
                if (drp_Status.SelectedValue == "3")
                {
                    AppStatus = drp_Status.SelectedValue;
                    ClarificationReq[Counter] = "Y";
                    ClarificationAccepted[Counter] = "N";
                }
                else if (drp_Status.SelectedValue == "2")
                {
                    ClarificationReq[Counter] = "";
                    ClarificationAccepted[Counter] = "";
                }
                else
                {
                    ClarificationReq[Counter] = "N";
                    ClarificationAccepted[Counter] = "";
                }

                if (drp_Status.SelectedValue == "4")
                {
                    SamlingReqired[Counter] = "N";
                    NoofRadSample[Counter] = "0";
                    NoofSample[Counter] = "0";
                }
          
           
                Counter++;
                //*********Added By Jitendra as on 23.06.2015********************// 
                if (drp_Status.SelectedItem.Text.Trim() == "Not In Scope")
                    ViewState["NotInScope"] = "Y";
                //**************End************************************************//
            }

      
           FSSAIProperty objProp = new FSSAIProperty();
           objProp.UserID = Session["AOID"].ToString();
           objProp.ApplicationID = Session["CID_A"].ToString();

           objProp.ClarificationAccepted = ClarificationAccepted;
           objProp.IsSampleRequired = SamlingReqired;
           objProp.ItemCode = ItemCode;
           objProp.ClarificationRequired = ClarificationReq;
           objProp.TotalSample = Counter;
           //objProp.BillofEntry = BOE;
           objProp.HSCODE = HSCODE;
           objProp.SampleStatus = Status;
           objProp.AORemark = Remark;
           objProp.NoofSample = NoofSample;
           objProp.ContanersToBeGrounded = ContToBeGrounded;
           objProp.RadiationSampleReq = RadSamlingReqired;
           objProp.RadiationSampleNos = NoofRadSample;

            //*****Added By Jitendra as on 17.02.2016*****************************//

           objProp.FIPS_RCMDN = FIPS_RCMDN;
           objProp.SlotNo = SlotNo;
           objProp.RepetitionNo = RepetitionNo;
           objProp.SeqNo =SeqNo;
           objProp.Type = Type;

            //*****************End*************************************************//

           //*****Added By Jitendra as on 02.03.2016*****************************//

           objProp.IE_CODE = IECODE;
           objProp.CoO = CoO;
           objProp.MANF = MANF;
        

           //*****************End*************************************************//

        
           client.Open();
           a = client.ForwardApplication(objProp);
           client.Close();
       
            //**************************************************//
        }
        catch (Exception Ex)
        {
            //ER.Visible = true;
            //lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
            lbl_ClarMessage.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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
    string BindUserDetailsForMailMsg(string Msg, string MobileMsg)
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : Jitendra Kumar
        /// Created on                  : MAR 2016
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Jitendra Kumar on 04-03-2016.
        /// Modification History        : Comments Added by Jitendra Kumar on MAR 2016
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();
        string Rtn = "";

        try
        {
            client.Open();
            DSUserDetails = client.BindUserDetailsForMailMsg(Session["CID_A"].ToString());
            client.Close();
            string MailSubject = "NOC Application - WCCB Import Clearance System";
            //********************Added By Jitendra as on 13.04.2015**************************//
            IMP_email = bind_IMPEmailID(Session["CID_A"].ToString());
            IMP_email = DSUserDetails.Tables[0].Rows[0]["Email"].ToString() + "," + IMP_email;
            int j = mail.Mail(IMP_email, MailSubject, Msg);
           //  int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
  
            //********************End**********************************************************//
           
            int k = mail.SendSMS(DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), MobileMsg);

            if (j == 1 && k == 1)
            {
                Rtn = "Mail and Msg sent successfully.";
            }

            if (j == 1 && k == 0)
            {
                Rtn = "Msg not sent and Mail sent successfully.";
            }

            if (j == 0 && k == 1)
            {
                Rtn = "Mail not sent and Msg sent successfully.";
            }

            if (j == 0 && k == 0)
            {
                Rtn = "Mail and Msg are not sent.";
            }
            return Rtn;
            //string aa = mail.SendMailMsgForApplicationScrutiny(DSUserDetails.Tables[0].Rows[0]["CNAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["APPID"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
        }
        catch (Exception Ex)
        {
            //ER.Visible = true;
           // lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

            return Rtn = "Exception";

        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            DSUserDetails.Dispose();
            DSUserDetails = null;

        }
        return Rtn;
    }
    private void Bind_CHA_Details()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindAppDetailsForCHA(Session["CID_A"].ToString(), "");
            client.Close();

            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    fldset_CHADetails.Visible = true;
            //}
            //else
            //{
            //    fldset_CHADetails.Visible = false;
            //}
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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
    protected void Lnkscorecard_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;

        HiddenField hdhscode = (HiddenField)row.FindControl("hdn_HS");

        HiddenField Iecode = (HiddenField)row.FindControl("Hdn_Iecode");

        HiddenField SourceCountry = (HiddenField)row.FindControl("HdnSorceCountry");
        //***************Added By Jitendra as on 25.02.2016****************************//

        HiddenField hdnManf = (HiddenField)row.FindControl("hdnManf");
        HiddenField hdnCoO = (HiddenField)row.FindControl("hdnCoO");
        //********************End*****************************************************//

        string strhscode = hdhscode.Value.ToString();
        string strIecode = Iecode.Value.ToString();
       // string strSourceCountry = SourceCountry.Value.ToString();

        // Session["CID_A"].ToString();
        Session["Hscode"] = strhscode.ToString();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        //DataSet ds = LGN.LastFiveTestRecord(Session["CID_A"].ToString(), strhscode, strIecode, strSourceCountry);
        DataSet ds = LGN.GetFIPS_RecommDetails(Session["CID_A"].ToString(), strhscode, strIecode, hdnManf.Value, hdnCoO.Value);
        LGN.Close();

        if (ds.Tables[0].Rows.Count > 0)
        {
            lblPrrecord.Text = "Previous Consignments Record";
            GVtestresult.DataSource = ds;
            GVtestresult.DataBind();
            
            lblFIPSImp.Text = "Importer : " + ds.Tables[0].Rows[0]["imp"].ToString();
            lblFIPSPrd.Text = "Product Details : " + ds.Tables[0].Rows[0]["prd"].ToString();
            lblFIPSCoO.Text = "CoO : " + ds.Tables[0].Rows[0]["CoO"].ToString();
            lblFIPSManf.Text = "Manufacturer Details : " + ds.Tables[0].Rows[0]["Manf"].ToString();
        }
        else
        {
            //GVtestresult.DataSource = null;
            GVtestresult.DataBind();//*************Added By Jitendra as on 18.02.2016
            lblPrrecord.Text = "This is the first consignment";
            lblFIPSImp.Text = "";
            lblFIPSPrd.Text = "";
            lblFIPSCoO.Text = "";
            lblFIPSManf.Text ="";
            

        }
        MPE1.Show();



        //Response.Redirect("Result_scoreCard.aspx");

        //OnClientClick="OpenViewHistory(Result_scoreCard.aspx)"

        //Response.Write("<script type='text/javascript'>window.open('Result_scoreCard.aspx','_blank');</script>");


        //Response.Write("<script>");
        //Response.Write("window.open('Result_scoreCard.aspx',null,'scrollbars=yes,height=800px,width=500px,status=0,toolbar=0,menubar=0,location=0')");
        //Response.Write("</script>");
    }
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {

    }
   
   
    protected void btn_Clarification_Click(object sender, EventArgs e)
    {
        lbl_ClarMessage.Text = "";

        MPECLR.Show();

    }
    protected void imgBtnClarify_Click(object sender, EventArgs e)
    {
        lbl_ClarMessage.Text = "";
        MPECLR.Hide();
        if (ViewState["clarify"] != null)
        {
            if (ViewState["clarify"].ToString() == "Y")
            {
                Response.Redirect("FreshApps.aspx", false);
            }

        }


    }
    protected void btn_ClarCancel_Click(object sender, EventArgs e)
    {

        lbl_ClarMessage.Text = "";
        MPECLR.Hide();
        if (ViewState["clarify"] != null)
        {
            if (ViewState["clarify"].ToString() == "Y")
            {
                Response.Redirect("FreshApps.aspx", false);
            }

        }

    }
    protected void btn_PopClarification_Click(object sender, EventArgs e)
    {
        
        if (txt_SCRRemarks.Text != "")
        {
            foreach (GridViewRow Grow in grd_Scrutiny.Rows)
            {
                DropDownList drp_Status = (DropDownList)Grow.FindControl("drp_ScrStatus");
                DropDownList drp_SanpleTyep = (DropDownList)Grow.FindControl("drp_SampleType");
                RadioButtonList rbtn = (RadioButtonList)Grow.FindControl("rbtn_SampleReq");
                TextBox txt_Remarks = (TextBox)Grow.FindControl("txt_Clarification");
                TextBox txt_NoS = (TextBox)Grow.FindControl("txt_NoOfSamples");
                TextBox txt_Rem = (TextBox)Grow.FindControl("txt_Clarification");
                drp_Status.Items.Insert(drp_Status.Items.Count, new ListItem("Send For Clarification", "3"));
                rbtn.SelectedValue = "0";
                txt_NoS.Text = "";
                drp_SanpleTyep.SelectedValue = "1";
                drp_Status.SelectedValue = "3";
                txt_Rem.Text = txt_SCRRemarks.Text;
                drp_Status.Items.Remove("Send For Clarification");
            }
            UpdateScrutiny();

            lbl_ClarMessage.Text = "SCRUTINY FOR NOC APPLICATION NUMBER " + Session["CID_A"].ToString() + " HAS BEEN UPDATED SUCCESSFULLY";
            lbl_ClarMessage.ForeColor = System.Drawing.ColorTranslator.FromHtml("#008B45");
            btn_ClarCancel.Text = "Go Back";
            btn_PopClarification.Enabled = false;
            MPECLR.Show();
            ViewState["clarify"] = "Y";

            string MailMsg;
            string MobileMsg = "SCRUTINY FOR NOC APPLICATION NUMBER " + Session["CID_A"].ToString() + " HAS BEEN IN CLARIFICATION. Please LOGIN ON FICS FOR CLARIFIED.";
            MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
            MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"><b></b> " + MobileMsg + " </td></tr>";


            MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
            MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
            MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
            MailMsg = MailMsg + "<br/>-----------------------";
            MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
            MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
            MailMsg = MailMsg + "</font>";

            MailMsg = MailMsg + "</table>";

            string Rtnv = BindUserDetailsForMailMsg(MailMsg, MobileMsg);
        }
        else
        {
            lbl_ClarMessage.Text = "Please enter remarks about the clarification you are seeking";
            lbl_ClarMessage.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FF3E96");

            MPECLR.Show();
        }
    }


        string bind_IMPEmailID(string consignID)
        {
            CHAClient client = new CHAClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            DataSet ds = new DataSet();
            string Emails = "";
            try
            {

                client.Open();
                ds = client.BindImporterMailID(consignID);
                client.Close();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];
                    foreach (DataRow row in dt.Rows)
                    {
                        if (Emails == "")
                            Emails = row["IMP_EMAIL"].ToString();
                        else if (Emails != "")
                        {
                            Emails += "," + row["IMP_EMAIL"].ToString();
                        }

                    }

                }
                return Emails;
            }
            catch (Exception Ex)
            {
                string PageName = System.IO.Path.GetFileName(Request.Path);
                string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
                string ssn = Session["USERTYPE"].ToString();
                LGN.Open();
                int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
                LGN.Close();
                return Emails = "";
            }

            finally
            {
                CF.WCFProxyHandlingContracts(ref client);
                CF.WCFProxyHandlingContracts(ref LGN);
            }


        }
        

    #region ==============Added By Jitendra as on 17.02.2016================================

        protected void Get_FIPS_ReCommendation(string ConID)
        {
            FSSAI_OfficerClient client = new FSSAI_OfficerClient();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAIProperty myProp = new FSSAIProperty();
            DataSet ds1 = new DataSet();
            try
            {

                if (!string.IsNullOrEmpty(ConID))
                {
                    client.Open();
                   // DataSet dshscode = client.GETHSCode(ConID);


                    //DataTable dtApp = new DataTable("App");
                    //dtApp.Columns.Add("ConID");
                    //dtApp.Columns.Add("HSCODE");
                    //dtApp.Columns.Add("IECODE");
                    //dtApp.Columns.Add("MNF");
                    //dtApp.Columns.Add("CoO");
                    //dtApp.Columns.Add("FIPS_RCMDN");
                    //dtApp.Columns.Add("SlotNo");
                    //dtApp.Columns.Add("RepetitionNo");
                    //dtApp.Columns.Add("SeqNo");
                    //dtApp.Columns.Add("Type");
                    //dtApp.Columns.Add("AlertMsg");
                  
                    //DataRow drApp;

                   // for (int i = 0; i < dshscode.Tables[0].Rows.Count; i++)
                    //{

                    DataSet ds = client.BindFIPS_ReCommendation(ConID);
                      DataTable dtApp = ds.Tables[0];
                      //if (ds.Tables.Count > 0)
                      //{
                      //    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                      //    {
                      //    string myval = ds.Tables[0].Rows[i]["Result"].ToString();
                      //    string Rtype = ds.Tables[0].Rows[i]["RType"].ToString();
                      //    string[] paramval = myval.Split(',');
                      //    int count = 0;
                      //    string FIPS_RCMDN = "", SlotNo = "", RepetitionNo = "", SeqNo = "", RType = "",AlertMsg="";
                      //    if (Rtype == "R")
                      //    {
                      //        foreach (string v in paramval)
                      //        {

                      //            if (count == 0)
                      //                FIPS_RCMDN = v.ToString();
                      //            else if (count == 1)
                      //                SlotNo = v.ToString();

                      //            else if (count == 2)
                      //                RepetitionNo = v.ToString();

                      //            else if (count == 3)
                      //                SeqNo = v.ToString();
                      //               count += 1;

                      //        }
                      //        drApp = dtApp.NewRow();
                      //        drApp["ConID"] = ds.Tables[0].Rows[i]["ConsignmentID"].ToString();
                      //        drApp["HSCODE"] = ds.Tables[0].Rows[i]["HSCODE"].ToString();
                      //        drApp["IECODE"] = ds.Tables[0].Rows[i]["IECODE"].ToString();
                      //        drApp["MNF"] = ds.Tables[0].Rows[i]["Manf_Name"].ToString();
                      //        drApp["CoO"] = ds.Tables[0].Rows[i]["COO"].ToString();
                      //        drApp["FIPS_RCMDN"] = FIPS_RCMDN;
                      //        drApp["SlotNo"] = SlotNo;
                      //        drApp["RepetitionNo"] = RepetitionNo;
                      //        drApp["SeqNo"] = SeqNo;
                      //        drApp["Type"] = Rtype;
                      //        dtApp.Rows.Add(drApp);
                      //    }
                      //    else if (Rtype == "A")
                      //    {
                      //        foreach (string v in paramval)
                      //        {

                      //            if (count == 0)
                      //                FIPS_RCMDN = v.ToString();
                      //            else if (count == 1)
                      //                SeqNo = v.ToString();
                      //            else if (count == 2)
                      //                AlertMsg = v.ToString();
                      //                count += 1;

                      //        }
                      //        drApp = dtApp.NewRow();
                      //        drApp["ConID"] = ds.Tables[0].Rows[i]["ConsignmentID"].ToString();
                      //        drApp["HSCODE"] = ds.Tables[0].Rows[i]["HSCODE"].ToString();
                      //        drApp["IECODE"] = ds.Tables[0].Rows[i]["IECODE"].ToString();
                      //        drApp["MNF"] = ds.Tables[0].Rows[i]["Manf_Name"].ToString();
                      //        drApp["CoO"] = ds.Tables[0].Rows[i]["COO"].ToString();
                      //        drApp["FIPS_RCMDN"] = FIPS_RCMDN;
                      //        drApp["SlotNo"] = SlotNo;
                      //        drApp["SeqNo"] = SeqNo;
                      //        drApp["Type"] = Rtype;
                      //        drApp["AlertMsg"] = AlertMsg;
                      //        dtApp.Rows.Add(drApp);

                      //    }
                      //}
                      //}
                    //}
                    Session["FIPS_ReComm"] = dtApp;
                }
                client.Close();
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
                ds1.Dispose();
                ds1 = null;
                CF.WCFProxyHandlingContracts(ref client);
                CF.WCFProxyHandlingContracts(ref LGN);
            }

        }

    #endregion
     
}
