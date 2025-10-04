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
using CHA;

public partial class AO_PrcAmmended : System.Web.UI.Page
{
    string Scrutiny;
    string SmplR;
    string NoSMPL;
    string Remarks;
    string mesage;
    string Clarfi;
    URLRandomNumber rndnum = new URLRandomNumber();
    int a,Check; //Added BY jitendra as on 26-02-2014
    string Msg;
    string IMP_email = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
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
            hdnConsignID.Value = Session["CID_A"].ToString();
            InsertFIPS_Recomm(Session["CID_A"].ToString());//******Added by Jitendra as on 02.05.2016
            Get_HSCode(Session["CID_A"].ToString());//******Added by Jitendra as on 01.03.2016
            GetListOfProductsForScrutiny();
            GetListOfItemsForEdit();//Added by jitendra as on 11-Mar-2014
            if (!string.IsNullOrEmpty(Convert.ToString(Request["values"])))
            {

                Sucessmsg();
            }
        }
        

        if (hdnChkSelectAll.Value == "1")
        {
            foreach (GridViewRow gr in grd_Scrutiny.Rows)
            {
                CheckBox chk = (CheckBox)gr.FindControl("chkBxSelect");
                chk.Checked = true;
                //chk.Enabled = false;
            }
        }
        else
        {
            foreach (GridViewRow gr in grd_Scrutiny.Rows)
            {
                CheckBox chk = (CheckBox)gr.FindControl("chkBxSelect");
                chk.Checked = false;

            }
        }

    }
    void GetListOfProductsForScrutiny()
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            BindEdiInfo();// Added By Jitendra as on 21-Feb-2014
            client.Open();
            DataSet ds = client.BindAppScrutiny(Session["CID_A"].ToString());//GetProductsForScrutiny(Session["CID_A"].ToString());
            client.Close();
            if (ds.Tables.Count > 0)//created by nandan rai (05/08/2015) add only this code  if (ds.Tables.Count>0)
            {
                Session["ContainerList"] = ds.Tables[2];
                ViewState["ScrutinyAppType"] = ds.Tables[0].Rows[0]["AppType"].ToString();
                grd_Scrutiny.DataSource = ds;
                grd_Scrutiny.DataBind();
                Bind_CHA_Details();
            }// end nandan rai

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

    void GetListOfItemsForEdit()
    {
        /// <summary>
        /// Purpose                     : BIND Items TO BE SEND FOR CLARIFICATION.
        /// Created by                  : JITENDRA KUMAR
        /// Created on                  :10 MAR 2012

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            BindEdiInfo();
            client.Open();
            DataSet ds = client.GetProductsForScrutiny(Session["CID_A"].ToString());
            client.Close();

            Session["ContainerList"] = ds.Tables[2];
            ViewState["ScrutinyAppType"] = ds.Tables[0].Rows[0]["AppType"].ToString();
            grdItem.DataSource = ds.Tables[4];
            grdItem.DataBind();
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
    protected void drp_ScrStatus_IndexChanged(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : VARIOUS EVENTS HANDLING & CONTROLS ENABLE DISABLE.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : ..
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>
        DropDownList drp = (DropDownList)sender;
        GridViewRow Grow = (GridViewRow)drp.NamingContainer;
        TextBox txt_Remarks = (TextBox)Grow.FindControl("txt_Clarification");
        TextBox txt_NoSample = (TextBox)Grow.FindControl("txt_NoOfSamples");
        DropDownList drp_SmplType = (DropDownList)Grow.FindControl("drp_SampleType");
        RadioButtonList rbtn_SReq = (RadioButtonList)Grow.FindControl("rbtn_SampleReq");

        DropDownList drpContainer = (DropDownList)Grow.FindControl("drpContainer");
         
        
	// Added by Jitendra as on 15-Mar-2014
        treditInfo.Visible = false;
        trItems.Visible = false;
        ER.Visible = false;
        chkEditInfo.SelectedIndex = -1;
        //****************************************//

        if (drp.SelectedValue.ToString() == "1")
        {
            txt_Remarks.Enabled = true;
            //rbtn_SReq.Enabled = true;
            drpContainer.Enabled = true;
            foreach (GridViewRow Rw in grd_Scrutiny.Rows)
            {
                DropDownList drp1 = (DropDownList)Rw.FindControl("drp_ScrStatus");
                TextBox txt_Remarks1 = (TextBox)Rw.FindControl("txt_Clarification");
                TextBox txt_Samples = (TextBox)Rw.FindControl("txt_NoOfSamples");
                RadioButtonList rbtn_SReq1 = (RadioButtonList)Rw.FindControl("rbtn_SampleReq");
                DropDownList drp_SampleType = (DropDownList)Grow.FindControl("drp_SampleType");
                

                if (drp1.SelectedValue.ToString() == "3")
                {
                    drp1.SelectedValue = "0";
                    txt_Remarks1.Enabled = false;
                    //rbtn_SReq1.Enabled = false;

                }
                else
                {
                    if (drp1.SelectedValue.ToString() == "1")
                    {

                        //rbtn_SReq1.Enabled = false;
                       // rbtn_SReq1.SelectedValue = "1";
                        txt_Samples.Enabled = true;
                        txt_Samples.Text = "1";
                        drp_SampleType.Enabled = true;
                    }
                }

            }
        }
        else if (drp.SelectedValue.ToString() == "2")
        {

            foreach (GridViewRow Rw in grd_Scrutiny.Rows)
            {
                DropDownList drp2 = (DropDownList)Rw.FindControl("drp_ScrStatus");
                TextBox txt_Remarks2 = (TextBox)Rw.FindControl("txt_Clarification");
                TextBox txt_NoSample2 = (TextBox)Rw.FindControl("txt_NoOfSamples");
                DropDownList drp_SmplType2 = (DropDownList)Rw.FindControl("drp_SampleType");
                RadioButtonList rbtn_SReq2 = (RadioButtonList)Rw.FindControl("rbtn_SampleReq");
                DropDownList drpContainer2 = (DropDownList)Rw.FindControl("drpContainer");
            if (drp2.SelectedValue.ToString() == "1")
                {

                    txt_Remarks2.Enabled = true;
                    //rbtn_SReq2.Enabled = false;

                }
                if (drp2.SelectedValue.ToString() == "2" )
                {
                    txt_Remarks2.Enabled = true;
                    drp_SmplType2.Enabled = false;
                    drp_SmplType2.SelectedValue = "1";
                    //rbtn_SReq2.Enabled = false;


                    //rbtn_SReq2.SelectedValue = "0";
                    txt_NoSample2.Text = "";
                    txt_NoSample2.Enabled = false;
                }

            }
        }

        else if (drp.SelectedValue.ToString() == "5")
        {

            foreach (GridViewRow Rw in grd_Scrutiny.Rows)
            {
                DropDownList drp2 = (DropDownList)Rw.FindControl("drp_ScrStatus");
                TextBox txt_Remarks2 = (TextBox)Rw.FindControl("txt_Clarification");


                if (drp2.SelectedValue.ToString() == "5")
                {
                    txt_Remarks2.Enabled = true;
                }



            }

        }

        //**************Added By jitendra as on 25.05.2015***************************//
        else if (drp.SelectedValue.ToString() == "4")
        {

            foreach (GridViewRow Rw in grd_Scrutiny.Rows)
            {
                DropDownList drp4 = (DropDownList)Rw.FindControl("drp_ScrStatus");
                TextBox txt_Remarks4 = (TextBox)Rw.FindControl("txt_Clarification");
                TextBox txt_NoSample4 = (TextBox)Rw.FindControl("txt_NoOfSamples");
                DropDownList drp_SmplType4 = (DropDownList)Rw.FindControl("drp_SampleType");
                RadioButtonList rbtn_SReq4 = (RadioButtonList)Rw.FindControl("rbtn_SampleReq");
                DropDownList drpContainer4 = (DropDownList)Rw.FindControl("drpContainer");
                if (drp4.SelectedValue.ToString() == "3")
                {
                    drp4.SelectedValue = "0";
                    txt_Remarks4.Enabled = false;
                    //rbtn_SReq4.Enabled = false;

                }
                else
                {
                    if (drp4.SelectedValue.ToString() == "1")
                    {

                        txt_Remarks4.Enabled = true;
                       // rbtn_SReq4.Enabled = false;

                    }
                    if (drp4.SelectedValue.ToString() == "4")
                    {
                        txt_Remarks4.Enabled = true;
                        drp_SmplType4.Enabled = false;
                        drp_SmplType4.SelectedValue = "1";
                       // rbtn_SReq4.Enabled = false;


                        //rbtn_SReq4.SelectedValue = "0";
                        txt_NoSample4.Text = "";
                        txt_NoSample4.Enabled = false;
                    }
                }

            }
        }
        else if (drp.SelectedValue.ToString() == "3")
        {

            treditInfo.Visible = true;// Added by Jitendra as on 21-Feb-2014
            foreach (GridViewRow Rw in grd_Scrutiny.Rows)
            {
                DropDownList drp3 = (DropDownList)Rw.FindControl("drp_ScrStatus");
                TextBox txt_Remarks3 = (TextBox)Rw.FindControl("txt_Clarification");
                TextBox txt_NoSample3 = (TextBox)Rw.FindControl("txt_NoOfSamples");
                DropDownList drp_SmplType3 = (DropDownList)Rw.FindControl("drp_SampleType");
                RadioButtonList rbtn_SReq3 = (RadioButtonList)Rw.FindControl("rbtn_SampleReq");
                DropDownList drpContainer3 = (DropDownList)Rw.FindControl("drpContainer");


                if (drp3.SelectedValue.ToString() == "3" || drp3.SelectedValue.ToString() == "1" || drp3.SelectedValue.ToString() == "0" || drp3.SelectedValue.ToString() == "4")
                {
                    drp3.SelectedValue = "3";

                    txt_Remarks3.Enabled = true;
                    drp_SmplType3.Enabled = false;
                    //rbtn_SReq3.Enabled = false;
                    drp_SmplType3.SelectedValue = "1";
                    //rbtn_SReq3.SelectedValue = "0";
                    txt_NoSample3.Text = "";
                    txt_NoSample3.Enabled = false;
                    drpContainer3.Enabled = false;
                }
            }
        }

        else
        {

            txt_Remarks.Enabled = false;
            drp_SmplType.Enabled = false;
            //rbtn_SReq.Enabled = false;
            drp_SmplType.SelectedValue = "1";
            //rbtn_SReq.SelectedValue = "0";
            txt_NoSample.Text = "";
            txt_NoSample.Enabled = false;
        }
        foreach (GridViewRow Rw in grd_Scrutiny.Rows)
        {
            DropDownList drplst = (DropDownList)Rw.FindControl("drp_ScrStatus");
            if (drplst.SelectedValue.ToString() == "3")
            {
                treditInfo.Visible = true;
            }
        }
        

    }

    protected void rbtn_SampleReq_IndexChanged(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : VARIOUS EVENTS HANDLING & CONTROLS ENABLE DISABLE.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : ..
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>
        //GridVwHeaderChckbox
        RadioButtonList rbtn_SReq = (RadioButtonList)sender;
        RadioButtonList phy_SReq = (RadioButtonList)sender;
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

    protected void phy_SampleReq_IndexChanged(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : VARIOUS EVENTS HANDLING & CONTROLS ENABLE DISABLE.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : ..
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>
        //GridVwHeaderChckbox

        RadioButtonList phy_SReq = (RadioButtonList)sender;
        GridViewRow Grow = (GridViewRow)phy_SReq.NamingContainer;
        // RadioButtonList rbtn_SReq = (RadioButtonList)sender;
        RadioButtonList rbtn_SampleReq = (RadioButtonList)Grow.FindControl("rbtn_SampleReq");
        TextBox txt_Remarks = (TextBox)Grow.FindControl("txt_Clarification");
        TextBox txt_NoSample = (TextBox)Grow.FindControl("txt_NoOfSamples");
        DropDownList drp_SmplType = (DropDownList)Grow.FindControl("drp_SampleType");
        DropDownList drpSmplT = (DropDownList)Grow.FindControl("drp_SampleType");

        if (phy_SReq.SelectedValue == "0")
        {
            txt_NoSample.Enabled = false;
            txt_Remarks.Enabled = true;
            drp_SmplType.Enabled = false;
            drpSmplT.Enabled = false;
            rbtn_SampleReq.Enabled = false;
            rbtn_SampleReq.SelectedValue = "0";
        }
        else if (phy_SReq.SelectedValue == "1")
        {
            txt_NoSample.Enabled = true;
            txt_Remarks.Enabled = true;
            drp_SmplType.Enabled = true;
            drpSmplT.Enabled = true;
            rbtn_SampleReq.Enabled = true;
        }

    }
    bool GridCheck1()
    {
        /// <summary>
        /// Purpose                     : VALIDATIONS OF PAGE CONTROLS.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : ..
        /// Modification History        : Comments Added by MUKESH on OCT 2012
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
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : ..
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>
        bool Flag = true;
        SmplR = "";
        foreach (GridViewRow Grow in grd_Scrutiny.Rows)
        {
            DropDownList drp_Status = (DropDownList)Grow.FindControl("drp_ScrStatus");

            if (drp_Status.SelectedValue == "1")
            {
                RadioButtonList rbtn = (RadioButtonList)Grow.FindControl("rbtn_SampleReq");
                RadioButtonList Phy = (RadioButtonList)Grow.FindControl("Phy_SampleReq");
                TextBox txt_Remarks = (TextBox)Grow.FindControl("txt_Clarification");
                TextBox txt_NoS = (TextBox)Grow.FindControl("txt_NoOfSamples");


                if (rbtn.SelectedValue == "0" && txt_Remarks.Text.Length <= 0)
                {
                    Flag = false;
                    Label SRNO = (Label)Grow.FindControl("SRNO");
                    SmplR += SRNO.Text + ",";
                    mesage = "For Serial Number(s) " + SmplR + " Please provide a Reason/Remark why sample is NOT required.";
                }
                else if (rbtn.SelectedValue == "1" && txt_NoS.Text.Length <= 0)
                {
                    Flag = false;
                    Label SRNO = (Label)Grow.FindControl("SRNO");
                    NoSMPL += SRNO.Text + ",";
                    mesage = "For Serial Number(s) " + NoSMPL + " Please provide number of samples to be drawn.";
                }

                else if (Phy.SelectedValue == "1" && rbtn.SelectedValue == "1" && txt_NoS.Text.Length <= 0)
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
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : DISPOSAL OF CLIENTS. TRY CATCH ADDED ETC
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        Msg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
        //Msg = "<table align=center width=100% cellpadding=1 cellspacing=1  border=thin border-color=#000000>";
        try
        {
            int i = grd_Scrutiny.Rows.Count;
            int Counter = 0;
            string AppStatus = string.Empty;// Added By jitendra as on 21-Feb-2014
            ViewState["NotInScope"] = "N";// Added By jitendra as on 22-Jun-2015
            ViewState["AppStatus"] = "N";//Added By Jitendra as on 09.03.2016
            //string[] BOE = new string[i];
            string[] HSCODE = new string[i];
            string[] FoodCategory = new string[i];
            string[] Status = new string[i];
            string[] Remark = new string[i];
            string[] NoofSample = new string[i];
            string[] ContToBeGrounded = new string[i];
            string[] SamlingReqired = new string[i];
            string[] PhyReqired = new string[i];
            string[] NoofRadSample = new string[i];
            string[] RadSamlingReqired = new string[i];
            string[] ItemCode = new string[i];
            string[] ClarificationReq = new string[i];
            string[] ClarificationAccepted = new string[i];

            //*********Added By Jitendra as on 01.03.2016*************************//
            string[] FIPS_RCMDN = new string[i];
            string[] SlotNo = new string[i];
            string[] RepetitionNo = new string[i];
            string[] SeqNo = new string[i];
            string[] IECODE = new string[i];
            string[] CoO = new string[i];
            string[] MANF = new string[i];
            string[] Type = new string[i];
            string[] AlertMsg = new string[i];
            string[] INVOICE_SR_NO = new string[i];
            //******************End***********************************************/

            foreach (GridViewRow Grow in grd_Scrutiny.Rows)
            {
                DropDownList drp_Status = (DropDownList)Grow.FindControl("drp_ScrStatus");
                DropDownList drp_SanpleTyep = (DropDownList)Grow.FindControl("drp_SampleType");
                DropDownList drp_Category = (DropDownList)Grow.FindControl("drp_FoodCategory");
                RadioButtonList rbtn = (RadioButtonList)Grow.FindControl("rbtn_SampleReq");
                RadioButtonList Phy = (RadioButtonList)Grow.FindControl("phy_SampleReq");
                TextBox txt_Remarks = (TextBox)Grow.FindControl("txt_Clarification");
                TextBox txt_NoS = (TextBox)Grow.FindControl("txt_NoOfSamples");
                //Label lbl_Container = (Label)Grow.FindControl("lbl_Cont");
                HiddenField hdn_HS = (HiddenField)Grow.FindControl("hdn_HS");
                HiddenField hdn_ITEM = (HiddenField)Grow.FindControl("hdn_ITEM");
                HiddenField Prd_Desc = (HiddenField)Grow.FindControl("hdn_Prd");
                DropDownList drpContainer = (DropDownList)Grow.FindControl("drpContainer");
                HiddenField hdnDesc = (HiddenField)Grow.FindControl("hdn_Prd1");
                //HiddenField hdn_BOE = (HiddenField)Grow.FindControl("hdn_BOE");
                // BOE[Counter] = hdn_BOE.Value.ToString();
                ContToBeGrounded[Counter] = drpContainer.SelectedItem.Text;
                HSCODE[Counter] = hdn_HS.Value.ToString();
                FoodCategory[Counter] = drp_Category.SelectedValue.ToString();
                AppStatus = drp_Status.SelectedValue.ToString();
                //*********Added By Jitendra as on 01.03.2016*************************//
                LinkButton Lnkscorecard = (LinkButton)Grow.FindControl("Lnkscorecard");
                HiddenField hdnFIPS_Reco = (HiddenField)Grow.FindControl("hdnFIPS_Reco");
                HiddenField hdnSlotNo = (HiddenField)Grow.FindControl("hdnSlotNo");
                HiddenField hdnRepetitionNo = (HiddenField)Grow.FindControl("hdnRepetitionNo");
                HiddenField hdnSeqNo = (HiddenField)Grow.FindControl("hdnSeqNo");
                HiddenField hdnType = (HiddenField)Grow.FindControl("hdnType");
                HiddenField Hdn_Iecode = (HiddenField)Grow.FindControl("Hdn_Iecode");
                HiddenField hdnCoO = (HiddenField)Grow.FindControl("hdnCoO");
                HiddenField hdnManf = (HiddenField)Grow.FindControl("hdnManf");
                HiddenField Hdn_AlertMsg = (HiddenField)Grow.FindControl("Hdn_AlertMsg");
                HiddenField hdn_INVOICE_SR_NO = (HiddenField)Grow.FindControl("hdn_INVOICE_SR_NO");
                FIPS_RCMDN[Counter] = hdnFIPS_Reco.Value;
                SlotNo[Counter] = hdnSlotNo.Value;
                RepetitionNo[Counter] = hdnRepetitionNo.Value;
                SeqNo[Counter] = hdnSeqNo.Value;
                Type[Counter] = hdnType.Value;
                IECODE[Counter] = Hdn_Iecode.Value;
                CoO[Counter] = hdnCoO.Value;
                MANF[Counter] = hdnManf.Value;
                AlertMsg[Counter] = Hdn_AlertMsg.Value;
                INVOICE_SR_NO[Counter] = hdn_INVOICE_SR_NO.Value;
                if (drp_Status.SelectedValue == "1")
                    ViewState["AppStatus"] = "Y";
                //******************End***********************************************/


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

                //****************Modify By Jitendra as on 01.03.2016*******************************//
                if (hdnFIPS_Reco.Value == "N")
                {
                    //SamlingReqired[Counter] = "N"; //Commented by jitendra as on 03.05.2016
                    //NoofSample[Counter] = "0"; //Commented by jitendra as on 03.05.2016
                }
                else
                {

                    if (hdnFIPS_Reco.Value != "N")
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
                    if (Phy.SelectedItem.Text == "Yes")
                    {
                        PhyReqired[Counter] = "Y";
                    }
                    else
                    {
                        PhyReqired[Counter] = "N";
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
                    ClarificationAccepted[Counter] = "Y";
                }
                if (drp_Status.SelectedValue == "4")
                {
                    SamlingReqired[Counter] = "N";
                    PhyReqired[Counter] = "N";
                    NoofRadSample[Counter] = "0";
                    NoofSample[Counter] = "0";
                }
                Counter++;
                //*********Added By Jitendra as on 22.06.2015********************// 
                if (drp_Status.SelectedItem.Text.Trim() == "Not In Scope")
                    ViewState["NotInScope"] = "Y";
                //**************End************************************************//
                string Sts;
                if (drp_Status.SelectedItem.Text.Trim() == "Accept")
                {
                    Sts = "Accepted";
                    //Msg = Msg + "<tr><td>Product : " + Prd_Desc.Value + "</td><td> Number of Sample(s) : " + txt_NoS.Text + "</td><td> Status : " + drp_Status.SelectedItem.Text + "</td></tr>";
                    Msg = Msg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\">Product : " + hdnDesc.Value+ " </td> <td style=\"border-style: solid solid solid none; border-width: 1px; border-color: #000000\"> Number of Sample(s) : " + txt_NoS.Text + " </td> <td style=\"border-style: solid solid solid none; border-width: 1px; border-color: #000000\"> Status : " + Sts + " </td> </tr>";
                }
                else if (drp_Status.SelectedValue == "3")
                {
                    //*****Modify by Jitendra as on 20.07.2015****//
                            // Sts = "ReSubmit";
                            Sts = "Sent for clarification";
                      //********End****************************//
                    //Msg = Msg + "<tr><td>Product : " + Prd_Desc.Value + "</td><td> Status : " + Sts + "</td><td> Remark : " + txt_Remarks.Text + "</td> </tr>";
                    Msg = Msg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\">Product : " + hdnDesc.Value + " </td> <td style=\"border-style: solid solid solid none; border-width: 1px; border-color: #000000\">Remark : " + txt_Remarks.Text + " </td> <td style=\"border-style: solid solid solid none; border-width: 1px; border-color: #000000\"> Status : " + Sts + " </td> </tr>";
                }
                else
                {
                    Sts = "Rejected";
                    Msg = Msg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\">Product : " + hdnDesc.Value + " </td> <td style=\"border-style: solid solid solid none; border-width: 1px; border-color: #000000\">Remark : " + txt_Remarks.Text + " </td> <td style=\"border-style: solid solid solid none; border-width: 1px; border-color: #000000\"> Status : " + Sts + " </td> </tr>";
                }
            
           }
            Msg = Msg + "</table>";
            //********** Added by jitendra as on 21-Feb-2014******************//

            if(AppStatus == "3")
          {
             Check = validateCheckAndGrid(AppStatus);
            // Check= SaveEditInfoDetails(AppStatus);
            if (Check == 0)
            { ER.Visible = true; lbl_ER.Text = "Please check atleast one option for Clarification.";return;}
            else if (Check == 3)
            { ER.Visible = true; lbl_ER.Text = "Please check atleast one Product for Clarification."; return;}
            else
            {
                SaveEditInfoDetails(AppStatus);
            }
          }
           FSSAIProperty objProp = new FSSAIProperty();
           objProp.UserID = Session["USERID"].ToString();/*Session["AOID"].ToString();*/
           objProp.ApplicationID =hdnConsignID.Value.ToString();

           objProp.ClarificationAccepted = ClarificationAccepted;
           objProp.IsSampleRequired = SamlingReqired;
           objProp.IsPhyRequired = PhyReqired;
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
           //*****Added By Jitendra as on 01.03.2016*****************************//
           objProp.FIPS_RCMDN = FIPS_RCMDN;
           objProp.SlotNo = SlotNo;
           objProp.RepetitionNo = RepetitionNo;
           objProp.SeqNo = SeqNo;
           objProp.Type = Type;
           objProp.IE_CODE = IECODE;
           objProp.CoO = CoO;
           objProp.MANF = MANF;
           objProp.AlertMsg = AlertMsg;
            //*****************End*************************************************//



            //************** Added by Deepak for food category (Payment acknoledge )
            objProp.FoodCategory = FoodCategory;
            objProp.INVOICE_SR_NO = INVOICE_SR_NO;
            objProp.QType = "16";
            //*********************** END *****************


            //--For AO Special Remark
            if ((chkRmrkInsp.Checked || chkRmrkLab.Checked) && txtAORmrk.Text == "")
           {
               ER.Visible = true; lbl_ER.Text = "Please enter scrutiny remark."; return;
           }
           else
           {
               objProp.Remark = txtAORmrk.Text.Replace("'", "").ToString();
               if (chkRmrkInsp.Checked)
                   objProp.ShowRmrkToInsp = "Y";
               if (chkRmrkLab.Checked)
                   objProp.ShowRmrkToLab = "Y";
           }
           //------------

           client.Open();
           a = client.ForwardAmendedApplication(objProp);
           client.Close();
       
         
        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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
    protected void btn_Clarification_Click(object sender, EventArgs e)
    {
        lbl_ClarMessage.Text = "";
        MPECLR1.Show();
    }
    protected void imgBtnClarify_Click(object sender, EventArgs e)
    {
        lbl_ClarMessage.Text = "";
        MPECLR1.Hide();
        if (ViewState["clarify1"] != null)
        {
            if (ViewState["clarify1"].ToString() == "Y")
            {
                Response.Redirect("ListClarified.aspx", false);
            }

        }


    }
    protected void btn_ClarCancel_Click(object sender, EventArgs e)
    {

        lbl_ClarMessage.Text = "";
        MPECLR1.Hide();
        if (ViewState["clarify1"] != null)
        {
            if (ViewState["clarify1"].ToString() == "Y")
            {
                Response.Redirect("ListClarified.aspx", false);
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
            lbl_ClarMessage.Text = "SCRUTINY FOR NOC APPLICATION NUMBER " + hdnConsignID.Value.ToString() + " HAS BEEN UPDATED SUCCESSFULLY";
            lbl_ClarMessage.ForeColor = System.Drawing.ColorTranslator.FromHtml("#008B45");
            btn_ClarCancel.Text = "Go Back";
            btn_PopClarification.Enabled = false;
            MPECLR1.Show();
            ViewState["clarify1"] = "Y";
            
        }
        else
        {
            lbl_ClarMessage.Text = "Please enter remarks about the clarification you are seeking";
            lbl_ClarMessage.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FF3E96");

            MPECLR1.Show();
        }
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        Page.MaintainScrollPositionOnPostBack = true;
        if (ViewState["GetError"].ToString() == "N")//***************Added By Jitendra as on 30.04.2016
        {
            if (GridCheck1())
            {
                ER.Visible = false;
                lbl_ER.Text = "";
                if (GridCheck2())
                {
                    ER.Visible = false;
                    lbl_ER.Text = "";
                    SC.Visible = false;
                    lbl_Success.Text = "";
                    UpdateScrutiny();
                    if (a == 1)
                    {
                        SC.Visible = true;
                        ER.Visible = false;
                        lbl_Success.Text = "SCRUTINY FOR NOC APPLICATION NUMBER " + hdnConsignID.Value.ToString() + " HAS BEEN UPDATED SUCCESSFULLY";
                        btn_Submit.Enabled = false;
                        btn_Cancel.Text = "GO BACK";
                        btn_Clarification.Enabled = false;
                        //  if (ViewState["NotInScope"] == "N")//***********Added by jitendra as on 22.06.2015*******************//
                        BindUserDetailsForMailMsg(Msg);


                        //***********Added By Jitendra as on 30.06.2015***************//
                        Session["SucessMsg"] = lbl_Success.Text;
                        //Response.Redirect("PrcAmmended.aspx?values=" + 1);
                        //**************End*******************************************//

                        //**************Added By Jitendra as on 09.03.2016************//

                        if (ViewState["AppStatus"].ToString() == "Y")
                        {
                            Session["ScrType"] = "Prc";
                            Response.Redirect("FIPS_RecommScrutinyIn.aspx?values");
                        }
                        else
                            Response.Redirect("PrcAmmended.aspx?values=" + 1);
                        //*********************End*************************************//

                    }
                    else
                    {
                        if (Check > 3)// ******Added By Jitendra as on 26_feb-2014********
                        {
                            ER.Visible = true;
                            lbl_ER.Text = "ERROR OCCURRED : SCRUTINY FOR NOC APPLICATION NUMBER " + hdnConsignID.Value.ToString() + " COULD NOT BE UPDATED, PLEASE TRY AGAIN LATER.";
                        }
                    }
                }
                else
                {
                    ER.Visible = true;
                    lbl_ER.Text = mesage;
                }
            }
            else
            {
                ER.Visible = true;
                lbl_ER.Text = "For Serial Number(s) " + Scrutiny + " Please select a scrutiny status in scrutiny options.";
            }
        }
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("ListClarified.aspx");
    }
    void BindUserDetailsForMailMsg(string Msg)
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();

        try
        {
            client.Open();
            DSUserDetails = client.BindUserDetailsForMailMsg(hdnConsignID.Value.ToString());
            client.Close();
            //********************Added By Jitendra as on 13.04.2015**************************//
            IMP_email = bind_IMPEmailID(hdnConsignID.Value.ToString());
            IMP_email=DSUserDetails.Tables[0].Rows[0]["Email"].ToString()+","+IMP_email;
           
            //string aa = mail.SendMailMsgForApplicationScrutiny(DSUserDetails.Tables[0].Rows[0]["CNAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["APPID"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
            string aa = mail.SendMailMsgForApplicationScrutiny(DSUserDetails.Tables[0].Rows[0]["CNAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["APPID"].ToString(), IMP_email, DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
            //********************End**********************************************************//
        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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
    //Function Used to hide the CHA details when records will not be avalaible.
    private void Bind_CHA_Details()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the cha details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindAppDetailsForCHA(hdnConsignID.Value.ToString(), "");
            client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                fldset_CHADetails.Visible = true;
            }
            else
            {
                fldset_CHADetails.Visible = false;
            }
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
    protected void grd_Scrutiny_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet status = new DataSet();
        LGN.Open();
        status = LGN.ScoreCardStatus();
        LGN.Close();


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            TextBox txt_NoOfSamples = (TextBox)e.Row.FindControl("txt_NoOfSamples");
            txt_NoOfSamples.Attributes["onblur"] = string.Format("javascript:checkSample({0});", txt_NoOfSamples.ClientID);
            //*******************Added By Jitendra as on 01.03.2016*****************************************//
            CheckBox chkBxSelect = (CheckBox)e.Row.FindControl("chkBxSelect");
            DropDownList drp_ScrStatus = (DropDownList)e.Row.FindControl("drp_ScrStatus");
            RadioButtonList rbtn_SampleReq = (RadioButtonList)e.Row.FindControl("rbtn_SampleReq");
            DropDownList drp_SampleType = (DropDownList)e.Row.FindControl("drp_SampleType");
            TextBox txt_Clarification = (TextBox)e.Row.FindControl("txt_Clarification");
            HiddenField hdnFIPS_Reco = (HiddenField)e.Row.FindControl("hdnFIPS_Reco");

            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildCheckandUncheck({0},{1},{2},{3},{4},{5});", chkBxSelect.ClientID, drp_ScrStatus.ClientID, rbtn_SampleReq.ClientID, drp_SampleType.ClientID, txt_NoOfSamples.ClientID, txt_Clarification.ClientID);
            //***********************End**********************************************************************//
            if (ViewState["ScrutinyAppType"] != null)
            {
                DropDownList drpContainer = (DropDownList)e.Row.FindControl("drpContainer");
                DataTable DtContainer = (DataTable)Session["ContainerList"];
                HiddenField hdnHSCode = (HiddenField)e.Row.FindControl("hdn_HS");
                HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdn_ITEM");
                // Check the Type of Application  If bulk Import then this block of is executed otherwise else part is executed
                if (ViewState["ScrutinyAppType"].ToString() == "B")
                {
                    if (DtContainer.Rows.Count > 1)
                    {
                        string bulkContainer = null;
                        //Count the Number of rows 
                        int rowContCount = DtContainer.Rows.Count;
                        for (int i = 0; i < rowContCount; i++)
                        {
                            if (i == rowContCount - 1)
                            {
                                bulkContainer += DtContainer.Rows[i]["NoofContainer"].ToString();
                            }
                            else
                            {
                                bulkContainer += DtContainer.Rows[i]["NoofContainer"].ToString() + ",";
                            }


                        }
                        string[] strBulkContainer = bulkContainer.Split(',');
                        foreach (string container in strBulkContainer)
                        {
                            drpContainer.Items.Add(container);
                        }

                    }
                    else
                    {
                        if (DtContainer.Rows.Count > 0)
                        {
                        string bulkContId = DtContainer.Rows[0]["NoofContainer"].ToString();
                        drpContainer.Items.Insert(0, bulkContId);
                       }

                    }


                }
                else
                {
                    // For General, ReImport and Partial Import this code block will be executed
                    DataTable dtContList = new DataTable();
                    DataRow[] foundrows = DtContainer.Select("ItemCode = '" + hdnItem.Value + "' AND HSCode='" + hdnHSCode.Value + "'  ");

                    DataColumn dcContainer = new DataColumn("NoofContainer");
                    dtContList.Columns.Add(dcContainer);

                    //DataColumn dcHSCode = new DataColumn("HSCode");
                    //dtContList.Columns.Add(dcHSCode);

                    for (int i = 0; i < foundrows.Length; i++)
                    {
                        dtContList.Rows.Add(foundrows[i]["NoofContainer"].ToString());
                    }
                    // Check the Length of the Container 
                    string contNo = dtContList.Rows[0]["NoofContainer"].ToString();
                    if (contNo.Length > 11)
                    {
                        string[] strContainer = contNo.Split(',');
                        foreach (string container in strContainer)
                        {
                            drpContainer.Items.Add(container);
                        }

                    }

                    else
                    {
                        drpContainer.DataSource = dtContList;
                        drpContainer.DataTextField = "NoofContainer";
                        drpContainer.DataValueField = "NoofContainer";
                        drpContainer.DataBind();

                    }


                }

            }
            //***************Added By Jitendra as on 01.03.2016***************************//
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
            HiddenField Hdn_AlertMsg = (HiddenField)e.Row.FindControl("Hdn_AlertMsg");

            string SrchQry = "ConID='" + hdnConsignID.Value.ToString() + "' and  HSCODE = '" + hdn_HS.Value + "' ";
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
                            Lnkscorecard.Text = "Inspection Not Required";

                    }
                    else if (dt.Rows[0]["Type"].ToString() == "A")
                    {
                        Lnkscorecard.Text = dt.Rows[0]["AlertMsg"].ToString();
                    }

                    else
                    {
                        Lnkscorecard.Text = "NA";
                        Lnkscorecard.Enabled = false;
                    }
                    hdnFIPS_Reco.Value = dt.Rows[0]["FIPS_RCMDN"].ToString();
                    hdnSlotNo.Value = dt.Rows[0]["SlotNo"].ToString();
                    hdnRepetitionNo.Value = dt.Rows[0]["RepetitionNo"].ToString();
                    hdnSeqNo.Value = dt.Rows[0]["SeqNo"].ToString();
                    hdnType.Value = dt.Rows[0]["Type"].ToString();
                    Hdn_AlertMsg.Value = dt.Rows[0]["AlertMsg"].ToString();

                }
                else
                {
                    Lnkscorecard.Text = "NA";
                    Lnkscorecard.Enabled = false;
                }
            }
           else
                {
                    Lnkscorecard.Text = "NA";
                    Lnkscorecard.Enabled = false;
                }

            //***************************End*******************************************//

        }

    }
    protected void Lnkscorecard_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdhscode = (HiddenField)row.FindControl("hdn_HS");
        HiddenField Iecode = (HiddenField)row.FindControl("Hdn_Iecode");
        HiddenField SourceCountry = (HiddenField)row.FindControl("HdnSorceCountry");
        HiddenField hdnManf = (HiddenField)row.FindControl("hdnManf");
        HiddenField hdnCoO = (HiddenField)row.FindControl("hdnCoO");
      
        string strhscode = hdhscode.Value.ToString();
        string strIecode = Iecode.Value.ToString();
        Session["Hscode"] = strhscode.ToString();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = LGN.GetFIPS_RecommDetails(hdnConsignID.Value.ToString(), strhscode, strIecode, hdnManf.Value, hdnCoO.Value);
        LGN.Close();

        if (ds.Tables[0].Rows.Count > 0)
        {
            lblPrrecord.Text = "Previous Consignments Record";
            GVtestresult.DataSource = ds;
            GVtestresult.DataBind();

            lblFIPSImp.Text = "Importer : " + ds.Tables[0].Rows[0]["imp"].ToString();
            lblFIPSPrd.Text = "Product Details : " + ds.Tables[0].Rows[0]["prd"].ToString();
            lblFIPSCoO.Text = "CoO : " + ds.Tables[0].Rows[0]["CoO"].ToString();
            
        }
        else
        {
            //GVtestresult.DataSource = null;
            GVtestresult.DataBind();
            lblPrrecord.Text = "This is the first consignment";


        }
        MPE1.Show();
     }
    private void BindConDetails()
    {
        FSSAI_ImportLoginClient Client = new FSSAI_ImportLoginClient();
        Client.Open();
        DataSet Ds = Client.BindProductForConsignmentScorecard(hdnConsignID.Value.ToString());
        Session["MainDataSet"] = Ds;
        Client.Close();
        grd_NewCon.DataSource = Ds;
        //grd_NewCon.DataBind();
        if (Ds.Tables[0].Rows.Count > 0)
        {

        }

    }
    protected void BindNewCon(string hsCode)
    {
        FSSAI_ImportLoginClient Client = new FSSAI_ImportLoginClient();
        try
        {

            Client.Open();
            DataSet DSallready = Client.Consignment_AllreadyScoreGenerated(hdnConsignID.Value.ToString(), hsCode);
            Client.Close();

            if (DSallready.Tables[0].Rows.Count > 0)
            {
                grd_NewCon.DataSource = DSallready;
                grd_NewCon.DataBind();
               
            }

        }

        catch
        {

        }

    }
    protected void grd_NewCon_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[3].Width = 400;
            e.Row.Cells[3].ColumnSpan = 4;

            e.Row.Cells[3].Text = "IRM";
            e.Row.Cells[4].Width = 200;
            e.Row.Cells[4].ColumnSpan = 2;
            e.Row.Cells[4].Text = "Frequency";

            e.Row.Cells[5].Width = 200;
            e.Row.Cells[5].ColumnSpan = 2;
            e.Row.Cells[5].Text = "CRM";

            e.Row.Cells[6].Width = 200;
            e.Row.Cells[6].ColumnSpan = 2;
            e.Row.Cells[6].Text = "Alert";
        
            e.Row.Cells[7].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = false;
            e.Row.Cells[10].Visible = false;
            e.Row.Cells[11].Visible = false;
            e.Row.Cells[12].Visible = false;

        }

        else if (e.Row.RowType == DataControlRowType.DataRow)
        {
           

        }

    }
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {

    }

    void SaveEditInfoDetails(string status)
    {
        /// <summary>
        /// Purpose                     : VARIOUS EVENTS HANDLING & CONTROLS ENABLE DISABLE.
        /// Created by                  : JITENDRA KUMAR
        /// Created on                  : Feb 2014
        /// Modification History        : ..
        /// Modification History        : Comments Added by jitendra on 11 Mar 2014
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        int CheckCount = 0, ConsIncrementId;
        string checkvalue = "";
        try
        {
           
            if (status == "3")
            {
                client.Open();
                DataSet ds = client.BindEditInfoDtls(hdnConsignID.Value.ToString());
                DataTable dt = ds.Tables[0];
                ViewState["CountConsID"] = ds.Tables[3].Rows[0][0].ToString();
                ConsIncrementId = Convert.ToInt32(ViewState["CountConsID"])+1;
                // For Genereal Case
                if (ViewState["ScrutinyAppType"].ToString() == "G" || ViewState["ScrutinyAppType"].ToString() == "P" || ViewState["ScrutinyAppType"].ToString() == "R")
                {
                    foreach (ListItem chk in chkEditInfo.Items)
                    {
                        if (chk.Selected == true)
                        {
                            if (chk.Value == "5" || chk.Value == "3")
                                {
                                    foreach (GridViewRow GV in grdItem.Rows)
                                    {
                                        CheckBox Chkgrd = (CheckBox)GV.FindControl("chkBxSelectItems");
                                        HiddenField hdnItem = (HiddenField)GV.FindControl("hdn_ITEM");
                                        string BOE = GV.Cells[2].Text;
                                        if (Chkgrd.Checked == true)
                                        {
                                            int a2 = client.InsertEditInfoDtls(chk.Value, hdnConsignID.Value.ToString(), null, hdnItem.Value, BOE.ToString(), ConsIncrementId.ToString());
                                           
                                        }
                                       
                                    }
                                }
                                else
                                {
                                    int a2 = client.InsertEditInfoDtls(chk.Value, hdnConsignID.Value.ToString(), null, null, null, ConsIncrementId.ToString());
                                   
                                }
                        }
                    }
                   
                }
                 //
                   //for Bulk Case
                if (ViewState["ScrutinyAppType"].ToString() == "B")
                {
                    foreach (ListItem chk in chkEditInfo.Items)
                    {
                        if (chk.Selected == true)
                        {
                        if (chk.Value == "5" || chk.Value == "3" || chk.Value == "1" || chk.Value == "2")
                            {
                                foreach (GridViewRow GV in grdItem.Rows)
                                {
                                    CheckBox Chkgrd = (CheckBox)GV.FindControl("chkBxSelectItems");
                                    HiddenField hdnItem = (HiddenField)GV.FindControl("hdn_ITEM");
                                    string BOE = GV.Cells[2].Text;
                                    if (Chkgrd.Checked == true)
                                    {
                                        int a3 = client.InsertEditInfoDtls(chk.Value, hdnConsignID.Value.ToString(), null, hdnItem.Value, BOE.ToString(), ConsIncrementId.ToString());
                                       
                                    }
                                    
                                }
                            }
                            else
                            {

                                int a3 = client.InsertEditInfoDtls(chk.Value, hdnConsignID.Value.ToString(), null, null, null, ConsIncrementId.ToString());
                                
                            }
                        }
                    }
                   
                }
                //
               
               client.Close();
            }
         
        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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

    /// <summary>
    /// Purpose                     : BIND EDIT INFO TO BE SCRUTINIZED.
    /// Created by                  : JITENDRA KUMAR
    /// Created on                  : FEB 2012
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By JITENDRA on 21-02-2014.
    /// Modification History        : Comments Added by JITENDRA on 21  FEB 2012
    /// </summary>
    void BindEdiInfo()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindEditInfoDtls(hdnConsignID.Value.ToString());
            client.Close();
            DataTable dt = ds.Tables[0];
            ViewState["CountConsID"] = ds.Tables[3].Rows[0][0].ToString();// Added By Jitendra as on 11-Mar-2014
            if (dt.Rows.Count > 0)
            {
                //**************  Modifie by nandan rai date (28/01/2016) for padr case not bind ome data****//
                if (!string.IsNullOrEmpty(Convert.ToString(Session["LPADR"].ToString())))
                {
                    if (Session["LPADR"].ToString() == "PADR")
                    {
                        chkEditInfo.DataSource = ds.Tables[5];
                        chkEditInfo.DataTextField = "EditInfoType";
                        chkEditInfo.DataValueField = "EditInfoId";
                        chkEditInfo.DataBind();
                    }
                    else
                    {
                        chkEditInfo.DataSource = dt;
                        chkEditInfo.DataTextField = "EditInfoType";
                        chkEditInfo.DataValueField = "EditInfoId";
                        chkEditInfo.DataBind();
                    }
                }
                else
                {
                    chkEditInfo.DataSource = dt;
                    chkEditInfo.DataTextField = "EditInfoType";
                    chkEditInfo.DataValueField = "EditInfoId";
                    chkEditInfo.DataBind();
                }
                // End nandan rai
              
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
    // Added By Jitendra as on 11- March-2014
    protected void chkEditInfo_SelectedIndexChanged(object sender, EventArgs e)
    {
        int Count = 0;
        if (chkEditInfo.SelectedIndex > -1)
        {
            foreach (ListItem chk in chkEditInfo.Items)
            {
                if (chk.Selected == true)
                {
                    if (ViewState["ScrutinyAppType"].ToString() == "G" || ViewState["ScrutinyAppType"].ToString() == "P" || ViewState["ScrutinyAppType"].ToString() == "R")
                    {
                        if (chk.Value == "5" || chk.Value == "3")
                        {
                            trItems.Visible = true;
                            Count += 1;
                        }
                        else {
                            if(Count==0)
                            trItems.Visible = false;
                        }
                    }
                    if (ViewState["ScrutinyAppType"].ToString() == "B")
                    {
                        if (chk.Value == "5" || chk.Value == "3" || chk.Value == "1"||chk.Value == "2")
                        {
                            trItems.Visible = true;
                            Count += 1;
                        }
                        else 
                        {
                            if (Count == 0)
                            trItems.Visible = false;
                        }
                    }
                   
                }
            }
        
           
        }
        else { trItems.Visible = false; }

    }
    //


    // Validate Chech And Grid***Added by jitendra as on 15-Mar-2014***************//

    int validateCheckAndGrid(string status)
    {
        /// <summary>
        /// Purpose                     :THIS FUNCTION IS USED TO VARIOUS EVENTS HANDLING & CONTROLS ENABLE DISABLE.
        /// Created by                  : JITENDRA KUMAR
        /// Created on                  : Feb 2014
        /// Modification History        : ..
        /// Modification History        : Comments Added by jitendra on 11 Mar 2014
        /// </summary>

        int a = 0;
        if (status == "3")
        {
            if (ViewState["ScrutinyAppType"].ToString() == "G" || ViewState["ScrutinyAppType"].ToString() == "P" || ViewState["ScrutinyAppType"].ToString() == "R")
            {
                foreach (ListItem chk in chkEditInfo.Items)
                {
                    if (chk.Selected == true)
                    {
                        a = 1;
                    }
                }
                if (a > 0)
                {
                    foreach (ListItem chk in chkEditInfo.Items)
                    {
                        if (chk.Selected == true)
                        {
                            if (chk.Value == "5" || chk.Value == "3")
                            {
                                foreach (GridViewRow GV in grdItem.Rows)
                                {
                                    CheckBox Chkgrd = (CheckBox)GV.FindControl("chkBxSelectItems");
                                    HiddenField hdnItem = (HiddenField)GV.FindControl("hdn_ITEM");
                                    string BOE = GV.Cells[2].Text;
                                    if (Chkgrd.Checked == true)
                                    {
                                        a = 2;

                                    }
                                    else
                                    {
                                        if (a == 1)
                                        {
                                            a = 3;
                                        }
                                    }
                                }

                            }

                        }


                    }

                }


            }
            //
            //for Bulk Case
            if (ViewState["ScrutinyAppType"].ToString() == "B")
            {
                foreach (ListItem chk in chkEditInfo.Items)
                {
                    if (chk.Selected == true)
                    {
                        a = 1;
                    }
                }
                if (a > 0)
                {
                    foreach (ListItem chk in chkEditInfo.Items)
                    {
                        if (chk.Selected == true)
                        {
                            if (chk.Value == "5" || chk.Value == "3" || chk.Value == "1" || chk.Value == "2")
                            {
                                foreach (GridViewRow GV in grdItem.Rows)
                                {
                                    CheckBox Chkgrd = (CheckBox)GV.FindControl("chkBxSelectItems");
                                    HiddenField hdnItem = (HiddenField)GV.FindControl("hdn_ITEM");
                                    string BOE = GV.Cells[2].Text;
                                    if (Chkgrd.Checked == true)
                                    {
                                        a = 2;

                                    }
                                    else
                                    {
                                        if (a == 1)
                                        {
                                            a = 3;
                                        }
                                    }
                                }

                            }

                        }


                    }

                }


            }

        }
        return a;
    }
    //******************Added by jitendra as on 13.04.2015******************************//
    string bind_IMPEmailID(string consignID)
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the Importer Email details for sending the mail after scrutiny.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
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
    //***********Added By Jitendra as on 30.06.2015***************//
    void Sucessmsg()
    {
        /// <summary>
        /// Purpose                     : This Function is used to show the success message.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        SC.Visible = true;
        ER.Visible = false;
        lbl_Success.Text = Session["SucessMsg"].ToString();
        btn_Submit.Enabled = false;
        btn_Cancel.Text = "GO BACK";
        btn_Clarification.Enabled = false;
    }
    //*****************End**************************************//

    #region ==============Added By Jitendra as on 01.03.2016================================

    protected void Get_HSCode(string ConID)
    {
        /// <summary>
        /// Purpose                     : To get the FIPS Recommendation of the application(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : May 2016
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By jitendra on May 2016.

        /// </summary>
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

                ViewState["GetError"] = "N";//*****Added By Jitendra as on 30.04.2016
                DataTable dtApp = new DataTable("App");
                dtApp.Columns.Add("ConID");
                dtApp.Columns.Add("HSCODE");
                dtApp.Columns.Add("IECODE");
                dtApp.Columns.Add("MNF");
                dtApp.Columns.Add("CoO");
                dtApp.Columns.Add("FIPS_RCMDN");
                dtApp.Columns.Add("SlotNo");
                dtApp.Columns.Add("RepetitionNo");
                dtApp.Columns.Add("SeqNo");
                dtApp.Columns.Add("Type");
                dtApp.Columns.Add("AlertMsg");

                DataRow drApp;
                DataSet ds = client.Get_FIPS_ReCommendation(ConID, "");
                if (ds.Tables.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        string myval = ds.Tables[0].Rows[i]["Result"].ToString();
                        string Rtype = ds.Tables[0].Rows[i]["RType"].ToString();
                        string[] paramval = myval.Split(',');
                        int count = 0;
                        string FIPS_RCMDN = "", SlotNo = "", RepetitionNo = "", SeqNo = "", RType = "", AlertMsg = "";
                        if (Rtype == "R")
                        {
                            foreach (string v in paramval)
                            {

                                if (count == 0)
                                    FIPS_RCMDN = v.ToString();
                                else if (count == 1)
                                    SlotNo = v.ToString();

                                else if (count == 2)
                                    RepetitionNo = v.ToString();

                                else if (count == 3)
                                    SeqNo = v.ToString();
                                count += 1;

                            }
                            drApp = dtApp.NewRow();
                            drApp["ConID"] = ds.Tables[0].Rows[i]["ConsignmentID"].ToString();
                            drApp["HSCODE"] = ds.Tables[0].Rows[i]["HSCODE"].ToString();
                            drApp["IECODE"] = ds.Tables[0].Rows[i]["IECODE"].ToString();
                            drApp["MNF"] = ds.Tables[0].Rows[i]["Manf_Name"].ToString();
                            drApp["CoO"] = ds.Tables[0].Rows[i]["COO"].ToString();
                            drApp["FIPS_RCMDN"] = FIPS_RCMDN;
                            drApp["SlotNo"] = SlotNo;
                            drApp["RepetitionNo"] = RepetitionNo;
                            drApp["SeqNo"] = SeqNo;
                            drApp["Type"] = Rtype;
                            drApp["AlertMsg"] ="NA";
                            dtApp.Rows.Add(drApp);
                        }
                        else if (Rtype == "A")
                        {
                            foreach (string v in paramval)
                            {

                                if (count == 0)
                                    FIPS_RCMDN = v.ToString();
                                else if (count == 1)
                                    SeqNo = v.ToString();
                                else if (count == 2)
                                    AlertMsg = v.ToString();
                                count += 1;

                            }
                            drApp = dtApp.NewRow();
                            drApp["ConID"] = ds.Tables[0].Rows[i]["ConsignmentID"].ToString();
                            drApp["HSCODE"] = ds.Tables[0].Rows[i]["HSCODE"].ToString();
                            drApp["IECODE"] = ds.Tables[0].Rows[i]["IECODE"].ToString();
                            drApp["MNF"] = ds.Tables[0].Rows[i]["Manf_Name"].ToString();
                            drApp["CoO"] = ds.Tables[0].Rows[i]["COO"].ToString();
                            drApp["FIPS_RCMDN"] = FIPS_RCMDN;
                            drApp["SlotNo"] = SlotNo;
                            drApp["SeqNo"] = SeqNo;
                            drApp["Type"] = Rtype;
                            drApp["AlertMsg"] = AlertMsg;
                            dtApp.Rows.Add(drApp);

                        }
                    }
                }
                //}
                if (dtApp.Rows.Count > 0)
                {
                    for (int i = 0; i < dtApp.Rows.Count; i++)
                    {
                        if (dtApp.Rows[i]["FIPS_RCMDN"].ToString() == "")
                        {
                            ER.Visible = true;
                            lbl_ER.Text = "There is some issue in getting FIPS Recommendation.Please contact the fics@fssai.gov.in";
                            ViewState["GetError"] = "Y"; //*****Added By Jitendra as on 30.04.2016
                            return;
                        }
                    }
                    DataSet dsxml = new DataSet();
                    dsxml.Tables.Add(dtApp);
                    myProp.ApplicationID = ConID;
                    myProp.XmlAppInsert = dsxml.GetXml();
                    DataSet dsmain = client.GetFIPS_ReCommendation(myProp);
                    DataTable dtm = dsmain.Tables[0];
                    Session["FIPS_ReComm"] = dtm;
                }
                else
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
    #region ==============Added By Jitendra as on 02.05.2016================================//

    void InsertFIPS_Recomm(string ConID)
    {
        /// <summary>
        /// Purpose                     : To insert the FIPS Recommendation of the application(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : May 2016
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By jitendra on May 2016.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            a = client.Insert_FIPS_ReCommendation(ConID);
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

            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    #endregion
}
