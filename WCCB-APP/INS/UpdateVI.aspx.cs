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
using FSSAI_Officer;
using FSSAI_ImportLogin;
using System.IO;
using CHA;
using INS_PNOC;
using System.Net;

public partial class INS_UpdateVI : System.Web.UI.Page
{
    DataTable Lab = new DataTable();
    DataTable Test = new DataTable();
    DataTable Final = new DataTable();
    DataTable Z = new DataTable();
    string portID, AOID;
    int result;
    string IMP_email = "";
    string AppID;
    static bool DateChk;
    string CFS,INSID,InsDate;
    CompositeDataTypes1 objProp = new CompositeDataTypes1();

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        Page.MaintainScrollPositionOnPostBack = true;
       

        if (Session["InspOfficerID"] != null)
        {
            portID = Session["PortID"].ToString();
            AppID = Session["CID_A"].ToString();
            INSID = Session["InspOfficerID"].ToString();
            CFS = Session["VICFSLoc"].ToString();
            InsDate = Session["InsDate"].ToString();
          if (Session["VICFSLoc"] == null)
            {
                Response.Redirect("updateVisualInsp.aspx", false);
            }
        }
        else
        {
            Response.Redirect("../AOLogin.aspx");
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
            Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "HideAll();", true);
            bindApplication();
            tr_BackAll.Visible = false;
            //******Added by jitendra as on 17.09.2015***************//
            int ival = CheckPNOC_status(AppID);
            ViewState["Val"] = ival;
            if (ival > 0)
            {
                btnPNOC.Visible = true;
            }
            else
            {
                btnPNOC.Visible = false;
            }
            //**************End************************************//
           
        }  
    }


    #region Update VI Details

    void bindApplication()
    {

        /// <summary>
        /// Purpose                     : This code block used to Get the record and bind the dropdowns for spacial condition and labling.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            CompositeDataTypes1 myProp = new CompositeDataTypes1();
            myProp.QType = "3";
            myProp.ConsignmentID = AppID;
            myProp.CfsLocation = Session["VICFSLoc"].ToString();
            client.Open();
            ds = client.GetContainerDtls(myProp);
            client.Close();
    
            if (ds.Tables[3].Rows.Count > 0)
            {
                hdnAppSfileDate.Value = ds.Tables[0].Rows[0][1].ToString();
                GrdPrdChecklist.DataSource = ds.Tables[3];
                GrdPrdChecklist.DataBind();

                if (ds.Tables[1].Rows[0]["ApplicationType"].ToString() == "B")
                {
                    List_Container.Items.Add(ds.Tables[2].Rows[0]["ContainerTobeGrounded"].ToString());
                }
                else
                {
                    string StrContainer = "";
                    if (ds.Tables[1].Rows.Count > 1)
                    {
                        for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                        {
                            if (StrContainer == "")
                            {
                                StrContainer = ds.Tables[1].Rows[i][0].ToString();
                            }
                            else
                            {

                                StrContainer = StrContainer + "," + ds.Tables[1].Rows[i][0].ToString();
                            }
                        }


                    }
                    else
                    {
                        StrContainer = ds.Tables[1].Rows[0][0].ToString();
                    }

                    List_Container.DataSource = StrContainer.Split(',');
                    List_Container.DataBind();
                    List_Container.SelectedIndex = 0;

                    //To show AO Remak (ASAD - 28/05/2015)
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[4].Rows[0]["AORemark"])) && ds.Tables[4].Rows[0]["ShowRemarkToInsp"].ToString() == "Y")
                    {
                        fsScrRmrk.Visible = true;

                        grdAORmrk.DataSource = ds.Tables[4];
                        grdAORmrk.DataBind();
                    }
                    else
                    {
                        fsScrRmrk.Visible = false;
                    }
                }
            }

            else
            {
                Div_ER.Visible = true;
                lbl_Err.Text = "Application is not available for processing";
                row_CFSVisitedYN.Visible = false;
            }

        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MessageST = Ex.Message + "On" + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageST, ssn);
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

    protected void btn_Submit_CFS_NotVisited_Click(object sender, EventArgs e)
    {

        /// <summary>
        /// Purpose                     : To Submit the Details When CFS Not Visited.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            objProp.ConsignmentID = Session["CID_A"].ToString();
            //objProp.CFSVisitedN = CFSNVN.Value;
            objProp.CFSRemarkNOTVisited = txt_RemarkNOTVisited.Text;
            objProp.ReqNewAppDT = "Y";
            objProp.Createdby = Session["InspOfficerID"].ToString();
            objProp.InspDate = Session["InsDate"].ToString();
            objProp.CfsLocation = Session["VICFSLoc"].ToString();
            int i = Client.InsCFS_NotVisited(objProp);

            if (i != 0)
            {
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "HideAll();", true);
                ScriptManager.RegisterStartupScript(btn_Submit_CFS_NotVisited, this.GetType(), "alert", "HideAll();", true);

                Div1_Succ.Visible = true;
                Div_ER.Visible = false;
                lbl_Suc.Text = "DETAILS SUBMITTED SUCCESSFULLY!";

                row_CFSVisitedYN.Visible = false;
                td_visualIns.Visible = false;
                tr_BackAll.Visible = true;
                btnPNOC.Visible = false;//*************Added by jitendra as on 16122015
                string MailMsg;
                string MobileMsg = "INSPECTOR <b>" + Session["FULLNAME"].ToString() + "</b> IS NOT VISITING CFS LOCATION <b>" + CFS + "</b> FOR CONSIGNMENT ID <b>" + AppID + "</b> WITH SAMPLE COLLECTION DATE <b>" + InsDate + "</b>  <b>REASON</b>:" + txt_RemarkNOTVisited.Text + "";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                MailMsg = MailMsg + "</table>";

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=http://indialog-pga.commerce.gov.in/wccb/Home.aspx>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                MailMsg = MailMsg + "</font>";

                System.Threading.Thread t = new System.Threading.Thread(delegate()
                {
                    string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);

                });
                t.IsBackground = true;
                t.Start();

            }
            else
            
            {
                Div1_Succ.Visible = false;
                Div_ER.Visible = true;
                lbl_Err.Text = "ERROR OCCURRED : DETAILS ARE NOT UPDATED, PLEASE TRY AGAIN LATER.";

                ScriptManager.RegisterStartupScript(btn_Submit_CFS_NotVisited, this.GetType(), "alert", "HideAll();", true);
                row_CFSVisitedYN.Visible = true;
                tr_BackAll.Visible = false;
            }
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
    protected void btn_Submit_SMPLNOT_Col_Click(object sender, EventArgs e)
    {

        /// <summary>
        /// Purpose                     : To Submit the Details When Sample Not Collected.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
         
            objProp.ConsignmentID = Session["CID_A"].ToString();
            objProp.ReasonsSmplNotCol = drpdwn_ReasonsSmpl.SelectedItem.ToString();
            objProp.OthersNOT_INS = txt_OthersNOT_INS.Text;
            objProp.Createdby = Session["InspOfficerID"].ToString();
            objProp.InspDate = Session["InsDate"].ToString();
            objProp.CfsLocation = Session["VICFSLoc"].ToString();
            int i = Client.InsSampleNotCollected(objProp);

            if (i == 1)
            {

                ScriptManager.RegisterStartupScript(btn_Submit_SMPLNOT_Col, this.GetType(), "alert", "HideAll();", true);
                Div1_Succ.Visible = true;
                Div_ER.Visible = false;
                lbl_Suc.Text = "DETAILS SUBMITTED SUCCESSFULLY!";
                row_CFSVisitedYN.Visible = false;

                td_visualIns.Visible = false;
                tr_BackAll.Visible = true;
                btnPNOC.Visible = false;//***************Added by Jitendra as on 16122015
                string reasion;
                if (drpdwn_ReasonsSmpl.SelectedValue == "6")
                {
                    reasion = txt_OthersNOT_INS.Text;
                }
                else
                {
                    reasion = drpdwn_ReasonsSmpl.SelectedItem.ToString();
                }

                string MailMsg;
                string MobileMsg = "INSPECTOR <b>" + Session["FULLNAME"].ToString() + "</b> DID NOT INSPECT CONTAINER FOR CONSIGNMENT ID <b>" + Session["CID_A"].ToString() + "</b> FOR CFS LOCATION <b>" + Session["VICFSLoc"].ToString() + "</b> WITH DATE <b>" + Session["InsDate"].ToString() + "</b> <b>REASON</b>:" + reasion + "";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                MailMsg = MailMsg + "</table>";

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=http://indialog-pga.commerce.gov.in/wccb/Home.aspx>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                MailMsg = MailMsg + "</font>";

                System.Threading.Thread t = new System.Threading.Thread(delegate()
                {
                    string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);

                });
                t.IsBackground = true;
                t.Start();


            }

            else if (i == 2) //Added by vishwa
            {
                ScriptManager.RegisterStartupScript(btn_Submit_SMPLNOT_Col, this.GetType(), "alert", "HideAll();", true);
                Div1_Succ.Visible = true;
                Div_ER.Visible = false;
                lbl_Suc.Text = "DETAILS SUBMITTED SUCCESSFULLY!";
                row_CFSVisitedYN.Visible = false;

                td_visualIns.Visible = false;
                tr_BackAll.Visible = true;

                string reasion;
                if (drpdwn_ReasonsSmpl.SelectedValue == "6")
                {
                    reasion = txt_OthersNOT_INS.Text;
                }
                else
                {
                    reasion = drpdwn_ReasonsSmpl.SelectedItem.ToString();
                }

                string MailMsg;
                string MobileMsg = "Inspection Scheduling is Deactivated for the Consignment <b>" + Session["CID_A"].ToString() + "</b> and CFS <b>" + Session["VICFSLoc"].ToString() + " </b> </br>REASON : <b> " + reasion + " </b></br> Please Login to FICS to Request for Activation";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                MailMsg = MailMsg + "</table>";

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=http://indialog-pga.commerce.gov.in/wccb/Home.aspx>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                MailMsg = MailMsg + "</font>";

                System.Threading.Thread t = new System.Threading.Thread(delegate()
                {
                    string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);

                });
                t.IsBackground = true;
                t.Start();
            }
            else
            {
                Div1_Succ.Visible = false;
                Div_ER.Visible = true;
                lbl_Err.Text = "ERROR OCCURRED : DETAILS ARE NOT UPDATED, PLEASE TRY AGAIN LATER.";
                ScriptManager.RegisterStartupScript(btn_Submit_SMPLNOT_Col, this.GetType(), "alert", "HideAll();", true);
                tr_BackAll.Visible = false;
            }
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
    protected void btn_Submit_RejRec_Click(object sender, EventArgs e)
    {

        /// <summary>
        /// Purpose                     : To Submit the Details For Rejection Recommendation.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            objProp.ConsignmentID = Session["CID_A"].ToString();
            objProp.Createdby = Session["InspOfficerID"].ToString();
            objProp.InspDate = Session["InsDate"].ToString();

            objProp.SampleNotCollected_drp = drp_SampleNotCollected.SelectedItem.ToString();
            if (drp_SampleNotCollected.SelectedValue == "3")
            {
                objProp.DetNonRec_txt = txt_DetNonRec.Text;
            }
            else if (drp_SampleNotCollected.SelectedValue == "4")
            {
                objProp.DetNonRec_txt = txt_Other.Text;
            }
            else if (drp_SampleNotCollected.SelectedValue == "5")
            {
                string Items = string.Empty;
                foreach (ListItem lst in lstRectWOSam.Items)
                {
                    if (lst.Selected == true)
                    {
                        Items += lst.Text + ",";
                    }
                }
                int a = Items.Length;
                Items = Items.Substring(0, a - 1);
                objProp.DiscDetails = Items;
                objProp.RectifyRemark = txt_Other.Text;
            }
            else
            {
                objProp.DetNonRec_txt = "";
            }
            objProp.RejRecomm_drp = "Y";
            objProp.RemSampleNotDone_txt = "NON RECTIFIABLE DISCREPANCIES HAS BEEN OBSERVED DURING VISUAL INSPECTION FOR THIS CONSIGNMENT";
            objProp.CfsLocation = Session["VICFSLoc"].ToString();
            //if (drp_RejRecomm.SelectedValue == "2")
            //{
            //    objProp.RejRecomm_drp = "Y";
            //    objProp.RemSampleNotDone_txt = txt_RemSampleNotDone.Text;
            //    if (drp_SampleNotCollected.SelectedValue == "3")
            //    {
            //        objProp.DetNonRec_txt = txt_DetNonRec.Text.Trim();
            //    }
            //    else if (drp_SampleNotCollected.SelectedValue == "4")
            //    {
            //        objProp.DetNonRec_txt = txt_Other.Text;

            //    }
            //    else
            //    {
            //        objProp.DetNonRec_txt = "";
            //    }

            //}
            //else
            //{
            //    objProp.RejRecomm_drp = "N";
            //    objProp.RemSampleNotDone_txt = "";
            //    if (drp_SampleNotCollected.SelectedValue != "4")
            //    {
            //        objProp.DetNonRec_txt = txt_DetNonRec.Text.Trim();
            //    }

            //}

            int i = Client.InsRejRecom(objProp);

            if (i != 0)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "HideAll();", true);

                Div1_Succ.Visible = true;
                Div_ER.Visible = false;
                lbl_Suc.Text = "DETAILS SUBMITTED SUCCESSFULLY!";

                row_CFSVisitedYN.Visible = false;
                td_visualIns.Visible = false;
                tr_BackAll.Visible = true;
                btnPNOC.Visible = false;//***************Added by Jitendra as on 1612201
                string reasion;
                if (drp_SampleNotCollected.SelectedValue.ToString() == "4")
                {
                    reasion = txt_Other.Text;
                }
                else
                {
                    reasion = drp_SampleNotCollected.SelectedItem.ToString();
                }

                string MailMsg;
                string MobileMsg = "INSPECTOR <b>" + Session["FULLNAME"].ToString() + "</b> DID NOT COLLECT SAMPLE FOR CONSIGNMENT ID <b>" + Session["CID_A"].ToString() + "</b> FOR CFS LOCATION <b>" + Session["VICFSLoc"].ToString() + "</b> WITH DATE <b>" + Session["InsDate"].ToString() + " </b> <b>REASION</b>:" + reasion + " FOR MORE DETAILS PLEASE LOGIN ON FICS.";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                MailMsg = MailMsg + "</table>";

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=http://indialog-pga.commerce.gov.in/wccb/Home.aspx>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                MailMsg = MailMsg + "</font>";

               

                System.Threading.Thread t = new System.Threading.Thread(delegate()
                {
                    string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);

                });
                t.IsBackground = true;
                t.Start();

            }
            else
            {
                Div1_Succ.Visible = false;
                Div_ER.Visible = true;
                lbl_Err.Text =  "ERROR OCCURRED : DETAILS ARE NOT UPDATED, PLEASE TRY AGAIN LATER." + i.ToString();

                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "HideAll();", true);
                row_CFSVisitedYN.Visible = false;
                tr_BackAll.Visible = false;
            }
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
    protected void btn_SubmitVI_Click(object sender, EventArgs e)
    {
        int checkcount=0;
        foreach (GridViewRow row in GrdPrdChecklist.Rows)
        {
            CheckBox chk = row.FindControl("chkBxSelect") as CheckBox;
            LinkButton lnk = row.FindControl("hypDoc") as LinkButton;
            Label Label1 = row.FindControl("Label1") as Label;
            HiddenField hdn = (HiddenField)row.FindControl("hdnDocFile");
            DropDownList DrpDiscrepancy = row.FindControl("DrpDiscrepancy") as DropDownList;
            TextBox txtComment = row.FindControl("txtComment") as TextBox;
            if (chk.Checked == false && hdn.Value == "")
              //  if ( hdn.Value == "")
                {

                    ScriptManager.RegisterStartupScript(btn_SubmitVI, this.GetType(), "alert", "HidePanel();", true);
                //string message = "Please Upload Discrepancy Proof for S.No." + Label1.Text + " and Remark ";
                string message = "Please Upload Visual Inspection report for S.No." + Label1.Text + " and Remark ";

                ScriptManager.RegisterStartupScript(btn_SubmitVI, this.GetType(), "Popup", "alert('" + message + "');", true);
                return;
            }
            if (chk.Checked == false && txtComment.Text == "")
            {
                ScriptManager.RegisterStartupScript(btn_SubmitVI, this.GetType(), "alert", "HidePanel();", true);
                string message = "Please Enter Remark  for S.No." + Label1.Text + " " + DrpDiscrepancy.SelectedItem.Text + " Discrepancy ";
               
                ScriptManager.RegisterStartupScript(btn_SubmitVI, this.GetType(), "Popup", "alert('" + message + "');", true);
                return;
            }
            //***************Added by Jitendra as on 16122015

            if (chk.Checked == true)
            {
                checkcount += 1;
               
            }
            if (checkcount > 0 && Convert.ToInt32(ViewState["Val"].ToString()) > 0)
                btnPNOC.Visible = true;
            else
                btnPNOC.Visible = false;
            //******End****************************************//
        }

        //if (txt_SampleColDt.Text == "")

        //{
           
            
        //    ScriptManager.RegisterStartupScript(btn_SubmitVI, this.GetType(), "alert", "HidePanel();", true);
        //    string message = "Please Enter Sample Collection date";
        //    //ClientScript.RegisterStartupScript(this.GetType(), "Popup", "alert('" + message + "');", true);
        //    ScriptManager.RegisterStartupScript(btn_SubmitVI, this.GetType(), "Popup", "alert('" + message + "');", true);
            
        //    txt_SampleColDt.Focus();

        //    return;
        //}
        SubmitVI();
    }

    //bool validate()ss
    //{
    //    if (txt_SampleColDt.Text != "")
    //    {

    //    }
    //    else
    //    {

    //    }
    //}

    void 
        SubmitVI()
    {
        /// <summary>
        /// Purpose                     : To Submit Visual Inspection Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        string InspectionDetail = "<table align=center width=100% cellpadding=1 cellspacing=0 style=\"margin-top:10px;\">";
        InspectionDetail = InspectionDetail + "<tr><td style=\"border-style: solid; border-width: 1px; font-weight:bold; border-color: #000000\">Product Description</td><td style=\"border-style: solid; border-width: 1px;font-weight:bold; border-color: #000000\"> Discrepancy  </td> <td style=\"border-style: solid; border-width: 1px;font-weight:bold; border-color: #000000\"> Inspector Remark  </td></tr>";

        try
        {
            objProp.ConsignmentID = AppID;
            objProp.Createdby = INSID;
            objProp.InspDate = Session["InsDate"].ToString();
            objProp.InspOfficerID = INSID;
            string Items = string.Empty;
            foreach (ListItem lst in txt_Disc.Items)
            {
                if (lst.Selected == true)
                {
                    Items += lst.Text + ",";
                }
            }
            int a = Items.Length;
            Items = Items.Substring(0, a - 1);
            objProp.RemDisc = Items;//txt_Disc.SelectedItem.Text;//.Text.ToString();
            objProp.AnyRectDisc = "";
            //drp_RectDiscObserved.SelectedItem.ToString();
            objProp.SpecialCondition = drp_SpclCond.SelectedItem.ToString(); ;
            objProp.RemarkSpclCond = txt_RemSpclCond.Text.ToString();
            objProp.Damage = drp_Dmgs.SelectedItem.ToString(); ;
            objProp.RemarksDam = txt_RemDamages.Text.ToString();
            objProp.Labeling = drp_Labelling.SelectedItem.ToString();
            objProp.RemarksLabel = txt_RemLabel.Text.Replace("'", "");
            objProp.PhysicalItemFound = drp_Physical.SelectedItem.ToString();
            objProp.RemarksPhys = txt_RemPhy.Text.ToString(); ;
            objProp.PackagingType = drp_PackType.SelectedItem.ToString();
            objProp.PackagingConditions = drp_Pack.SelectedItem.ToString();
            objProp.RemarkPackCond = txt_RemPackCond.Text;
            objProp.Remarks = txt_RemPackType.Text.ToString();
            objProp.SampleCollectionDate = txt_SampleColDt.Text.ToString();
            objProp.CfsLocation = Session["VICFSLoc"].ToString();
            objProp.NotGroundContainer = txtNotGrndContainer.Text.Trim();
            string lstContainers = "";

            foreach (ListItem li in List_Container.Items) //lstbox is ID of ListBox
            {
                if (li.Selected == true)
                {
                    if (lstContainers == "")
                    {
                        lstContainers = li.Value;
                    }
                    else
                    {
                        lstContainers = lstContainers + "," + li.Value;
                    }
                }
            }

            objProp.ContainerNo = lstContainers;
            objProp.ContainerNoRemarks = txtContainerRmrks.Text;
            string InspTime = drpTimeHR.SelectedValue + ":" + drpTimeMM.SelectedValue + " " + drpTimeAP.SelectedValue;

            DataTable DtPrdCheckList = new DataTable("DtProduct");
            DtPrdCheckList.Columns.Add("ConsigmentID");
            DtPrdCheckList.Columns.Add("InspOfficerID");
            DtPrdCheckList.Columns.Add("AnyRectDisc");
            DtPrdCheckList.Columns.Add("RemDisc");
            DtPrdCheckList.Columns.Add("SpecialCondition"); 
            DtPrdCheckList.Columns.Add("RemarkSpclCond");
            DtPrdCheckList.Columns.Add("Damage");
            DtPrdCheckList.Columns.Add("RemarksDam");
            DtPrdCheckList.Columns.Add("Labeling");
            DtPrdCheckList.Columns.Add("RemarksLabel");
            DtPrdCheckList.Columns.Add("PhysicalItemFound");
            DtPrdCheckList.Columns.Add("RemarksPhys");
            DtPrdCheckList.Columns.Add("PackagingType");
            DtPrdCheckList.Columns.Add("PackagingConditions");
            DtPrdCheckList.Columns.Add("RemarkPackCond");
            DtPrdCheckList.Columns.Add("Remarks");
            DtPrdCheckList.Columns.Add("SampleCollectionDate");           
            DtPrdCheckList.Columns.Add("Createdby");
            DtPrdCheckList.Columns.Add("SampleCollectionTime");
            DtPrdCheckList.Columns.Add("NoofContainer");
            DtPrdCheckList.Columns.Add("RemarksNoofContainer");
            DtPrdCheckList.Columns.Add("CfsLoc");
            DtPrdCheckList.Columns.Add("NotGrndContainer");
            DtPrdCheckList.Columns.Add("ItemCode");
            DtPrdCheckList.Columns.Add("CheckStatus");
            DtPrdCheckList.Columns.Add("DiscStatus");
            DtPrdCheckList.Columns.Add("UserRmk");
            DtPrdCheckList.Columns.Add("Image");

            foreach (GridViewRow row in GrdPrdChecklist.Rows)
            {
                //HiddenField hdnItemCd =(HiddenField) row.FindControl("hdnItem");
                CheckBox chkSelect =(CheckBox) row.FindControl("chkBxSelect");
                DropDownList drpDisc = (DropDownList)row.FindControl("DrpDiscrepancy");
                TextBox TextRemark = (TextBox)row.FindControl("txtComment");
                HiddenField hdnDocFile = (HiddenField)row.FindControl("hdnDocFile");
                if (TextRemark.Text == "")
                {
                    TextRemark.Text = "Not Available";
                }
                 else
                {
                    //if(TextRemark.Text.Contains('’',''');

                    TextRemark.Text = TextRemark.Text.Replace("’", "`");
                    TextRemark.Text = TextRemark.Text.Replace("–", "-");

                }

                
                Label lblPrd = (Label)row.FindControl("lblPrd");
                //int key= GrdPrdChecklist.DataKeys[row].Value;
                string PrimaryKey = GrdPrdChecklist.DataKeys[row.RowIndex].Values[0].ToString();
                string  chkStatus="Y";
                objProp.RemDisc = drpDisc.SelectedItem.Text;
                if(chkSelect.Checked==false)
                {
                    chkStatus="N";
                }
                else if (chkSelect.Checked == true && drpDisc.SelectedItem.Value != "3" && drpDisc.SelectedItem.Value != "4")
                {
                    objProp.RemDisc = "No Discrepancy";
                    objProp.AnyRectDisc = "N";
                }                
                if (drpDisc.SelectedItem.Value == "3")
                {
                    objProp.RemDisc = "Veg, Non-Veg Logo";
                    objProp.AnyRectDisc = "Y";
                }
                else if (drpDisc.SelectedItem.Value == "4")
                {
                    objProp.RemDisc = "Name and Address of Importer";
                    objProp.AnyRectDisc = "Y";
                }                
                DtPrdCheckList.Rows.Add(new object[] { objProp.ConsignmentID, objProp.InspOfficerID, objProp.AnyRectDisc,objProp.RemDisc
                ,objProp.SpecialCondition,objProp.RemarkSpclCond,objProp.Damage,objProp.RemarksDam,objProp.Labeling,
                 objProp.RemarksLabel,objProp.PhysicalItemFound,objProp.RemarksPhys,objProp.PackagingType,
                 objProp.PackagingConditions,objProp.RemarkPackCond,objProp.Remarks,objProp.SampleCollectionDate
                ,objProp.Createdby,InspTime,objProp.ContainerNo,objProp.ContainerNoRemarks,objProp.CfsLocation,objProp.NotGroundContainer,
                PrimaryKey,chkStatus,drpDisc.SelectedItem.Value,TextRemark.Text.Replace("'", ""),hdnDocFile.Value});

                InspectionDetail = InspectionDetail + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + lblPrd.Text + "</td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + objProp.RemDisc + " </td> <td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + TextRemark.Text + " </td></tr>";

            }
            InspectionDetail = InspectionDetail + "</table>";

            MemoryStream str = new MemoryStream();
            DtPrdCheckList.WriteXml(str, true);
            str.Seek(0, SeekOrigin.Begin);
            StreamReader sr = new StreamReader(str);
            string xmlstr;
            xmlstr = sr.ReadToEnd();           
             //objProp.XmlData = xmlstr;
            Client.Open();          
            //int i = Client.InsAllDetails(objProp, InspTime);
            int i = Client.InsertInspPrdDetails(xmlstr);
            Client.Close();

            if (i == 1)
            {
              
                ScriptManager.RegisterStartupScript(btn_SubmitVI, this.GetType(), "alert", "HideAll();", true);
                
                row_CFSVisitedYN.Visible = false;
                td_visualIns.Visible = false;

                btn_SubmitVI.Enabled = false;
                Div1_Succ.Visible = true;
                Div_ER.Visible = false;
                lbl_Suc.Text = "DETAILS SUBMITTED SUCCESSFULLY!";
                tr_BackAll.Visible = true;


                string MailMsg;
                string MobileMsg = "INSPECTOR <b>" + Session["FULLNAME"].ToString() + "</b> VISITED  CFS LOCATION <b>" + CFS + "</b> FOR CONSIGNMENT ID <b>" + AppID + "</b> WITH DATE <b>" + InsDate + " SUCCESSFULLY. FOR MORE DETAILS PLEASE LOGIN ON FICS.";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";

                string RecfbleD;
                string Descp = "";
                //Commented for discrepancy
                //if (drp_RectDiscObserved.SelectedValue.ToString() == "3")
                //{
                //    RecfbleD = "No";
                //}
                //else
                //{


                //    foreach (ListItem Item in txt_Disc.Items)
                //    {
                //        if (Item.Selected == true)
                //        {
                //            Descp = Descp + Item.Text.Trim() + ",";
                //        }
                //    }
                    
                //    Descp = Descp.Substring(0, Descp.Trim().Length - 1);
                //}

                RecfbleD = "Yes Reasion: " + Descp + "";

                MailMsg = MailMsg + "<tr><td colspan=\"2\" align =\"center\" style=\"border-style: solid; font-weight: bold; border-width: 1px; border-color: #000000\"> VISUAL INSPECTION DETAILS </td></tr>";

                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> INSPECTOR NAME </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["FULLNAME"].ToString() + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CONSIGNMENT ID </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["CID_A"].ToString() + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CFS LOCATION </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["VICFSLoc"].ToString() + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> DATE OF VISUAL INSPECTION </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["InsDate"].ToString() + " </td></tr>";
                


                MailMsg = MailMsg + "</table>" + InspectionDetail;

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=http://indialog-pga.commerce.gov.in/wccb/Home.aspx>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                MailMsg = MailMsg + "</font>";

              

                // Added by Vishwa //
                System.Threading.Thread t = new System.Threading.Thread(delegate()
                {
                    string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);

                });
                t.IsBackground = true;
                t.Start();


            }
            else
            {
                btn_SubmitVI.Enabled = false;
                Div1_Succ.Visible = false;
                Div_ER.Visible = true;
                lbl_Err.Text = "ERROR OCCURRED : DETAILS ARE NOT UPDATED, PLEASE TRY AGAIN LATER.";
                row_CFSVisitedYN.Visible = true;
                tr_BackAll.Visible = false;
            }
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

    # endregion

    #region Manual Laboratory Assignment For Inspector

    //void AnalysisAndLabDetailsManual()
    //{
    //    /// <summary>
    //    /// Purpose                     : This code block used to Get the record and bind the dropdowns for spacial condition and labling.
    //    /// Created by                  : FICS Development Team
    //    /// Created on                  : Feb 2011
    //    /// Modification History        : Comments Added by Bhanu on 19-10-2012
    //    /// </summary>

    //    InspectionOfficerClient client = new InspectionOfficerClient();
    //    CommonFunctions CF = new CommonFunctions();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    DataSet ds = new DataSet();

    //    try
    //    {
    //        objProp.ConsignmentID = Session["ConsignmentID"].ToString();

    //        client.Open();
    //        ds = client.AnalysisAndLabDetailsManual(objProp);
    //        client.Close();

    //        Session["LabList"] = ds.Tables[1];
    //        Session["TestList"] = ds.Tables[2];

    //        grd_Analysis.DataSource = ds.Tables[0];
    //        grd_Analysis.DataBind();

    //        if (ds.Tables[3].Rows.Count > 0)
    //        {
    //            AssignedLab.Visible = true;
    //            GV_UAL.DataSource = ds.Tables[3];
    //            GV_UAL.DataBind();
    //        }
    //        else
    //        {
    //            AssignedLab.Visible = false;
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        string ssn;
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string MessageST = Ex.Message + "On" + Ex.StackTrace;
    //        if (Session["USERTYPE"] == null)
    //        {
    //            ssn = "Time Out";
    //        }
    //        else
    //        {
    //            ssn = Session["USERTYPE"].ToString();
    //        }
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, MessageST, ssn);
    //        LGN.Close();
    //    }

    //    finally
    //    {
    //        CF.WCFProxyHandlingContracts(ref client);
    //        CF.WCFProxyHandlingContracts(ref LGN);
    //        ds.Dispose();
    //        ds = null;
    //    }
    //}

    //protected void grd_Analysis_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        Lab = (DataTable)Session["LabList"];
    //        Test = (DataTable)Session["TestList"];
    //        DropDownList drp_Lab = (DropDownList)e.Row.FindControl("drp_LabName");
    //        DropDownList drp_Test = (DropDownList)e.Row.FindControl("drp_Tests");
    //        drp_Lab.DataSource = Lab;
    //        drp_Lab.DataTextField = Lab.Columns["LNM"].ToString();
    //        drp_Lab.DataValueField = Lab.Columns["LID"].ToString();
    //        drp_Lab.DataBind();
    //        drp_Lab.Items.Insert(0, new ListItem("-Select-"));

    //        drp_Test.DataSource = Test;
    //        drp_Test.DataTextField = Test.Columns["TNM"].ToString();
    //        drp_Test.DataValueField = Test.Columns["TID"].ToString();
    //        drp_Test.DataBind();
    //        drp_Test.Items.Insert(0, new ListItem("-Select-"));

    //        Label lbl_Sam = (Label)e.Row.FindControl("lbl_Sam");
    //        Label lbl_Rad = (Label)e.Row.FindControl("lbl_Rad");
    //        if (lbl_Sam.Text.Contains("[R]"))
    //        {
    //            drp_Test.Visible = false;
    //            lbl_Rad.Visible = true;
    //            e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFC0CB");
    //            drp_Test.SelectedItem.Text = "RADIATION TESTS ONLY";
    //        }
    //        else
    //        {
    //            lbl_Rad.Visible = false;
    //            drp_Test.Visible = true;

    //        }

    //    }
    //}

    //protected void btn_Submit_Click(object sender, EventArgs e)
    //{
    //    SC_DIV.Visible = false;
    //    lbl_Success.Text = "";

    //    DataColumn SAM = new DataColumn("SAM");
    //    Z.Columns.Add(SAM);
    //    DataColumn CID = new DataColumn("CID");
    //    Z.Columns.Add(CID);
    //    DataColumn PRD = new DataColumn("LAB");
    //    Z.Columns.Add(PRD);
    //    DataColumn Test = new DataColumn("Test");
    //    Z.Columns.Add(Test);
    //    DataColumn MODE = new DataColumn("MODE");
    //    Z.Columns.Add(MODE);
    //    foreach (GridViewRow Grow in grd_Analysis.Rows)
    //    {
    //        Label lbl_Sam = (Label)Grow.FindControl("lbl_Sam");
    //        HiddenField hdn_CID = (HiddenField)Grow.FindControl("hdn_CID");
    //        DropDownList drp_Mode = (DropDownList)Grow.FindControl("drp_Mode");
    //        DropDownList drp_Lab = (DropDownList)Grow.FindControl("drp_LabName");
    //        DropDownList drp_Tests = (DropDownList)Grow.FindControl("drp_Tests");
    //        if (drp_Lab.SelectedItem.Text != "-Select-" && drp_Mode.SelectedItem.Text != "-Select-" && drp_Tests.SelectedItem.Text != "-Select-")
    //        {
    //            Z.Rows.Add(lbl_Sam.Text, hdn_CID.Value.ToString(), drp_Lab.SelectedValue.ToString(), drp_Tests.SelectedItem.Text, drp_Mode.SelectedItem.Text);
    //        }
    //        else
    //        {
    //            ER1.Visible = true;
    //            lbl_ER1.Text = "PLEASE SELECT MODE OF DISPATCH, LABORATORY NAME AND TESTS TO PERFORM.";
    //        }
    //        SubmitToLab();
    //    }
    //}
    //protected void btn_Forward_Click(object sender, EventArgs e)
    //{
    //    Button btn = (Button)sender;
    //    GridViewRow grow = (GridViewRow)btn.NamingContainer;
    //    Label lbl_Sam = (Label)grow.FindControl("lbl_Sam");
    //    HiddenField hdn_CID = (HiddenField)grow.FindControl("hdn_CID");
    //    DropDownList drp_Mode = (DropDownList)grow.FindControl("drp_Mode");
    //    DropDownList drp_Lab = (DropDownList)grow.FindControl("drp_LabName");
    //    DropDownList drp_Tests = (DropDownList)grow.FindControl("drp_Tests");
    //    if (drp_Lab.SelectedItem.Text != "-Select-" && drp_Mode.SelectedItem.Text != "-Select-" && drp_Tests.SelectedItem.Text != "-Select-")
    //    {
    //        ER.Visible = false;
    //        btn.Enabled = false;
    //        drp_Mode.Enabled = false;
    //        drp_Lab.Enabled = false;
    //        drp_Tests.Enabled = false;
    //        ER1.Visible = false;
    //    }
    //    else
    //    {
    //        ER1.Visible = true;
    //        lbl_ER1.Text = "PLEASE SELECT MODE OF DISPATCH, LABORATORY NAME AND TESTS TO PERFORM.";
    //    }
    //}
    //void SubmitToLab()
    //{
    //    /// <summary>
    //    /// Purpose                     : To Manual Laboratory Assignment For Inspector.
    //    /// Created by                  : FICS Development Team
    //    /// Created on                  : Jan 2013
    //    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
    //    /// Page                        : UpdateVI.aspx
    //    /// </summary>

    //    int Count = Z.Rows.Count;
    //    if (Count == grd_Analysis.Rows.Count)
    //    {
    //        InspectionOfficerClient client = new InspectionOfficerClient();
    //        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //        CommonFunctions CF = new CommonFunctions();
    //        try
    //        {
    //            string[] ConsID = new string[Count];
    //            string[] SamID = new string[Count];
    //            string[] LabID = new string[Count];
    //            string[] Mode = new string[Count];
    //            string[] Tests = new string[Count];
    //            int index = 0;
    //            foreach (DataRow dr in Z.Rows)
    //            {
    //                ConsID[index] = dr["CID"].ToString();
    //                SamID[index] = dr["SAM"].ToString();
    //                LabID[index] = dr["LAB"].ToString();
    //                Mode[index] = dr["MODE"].ToString();
    //                Tests[index++] = dr["Test"].ToString();
    //            }
    //            client.Open();
    //            int j = client.InsertLabManual(portID, SamID, ConsID, LabID, Mode, Tests, "", Session["InspOfficerID"].ToString(), txt_Remarks.Text, "");
    //            client.Close();
    //            SC_DIV.Visible = true;
    //            lbl_Success.Text = "SAMPLES FORWARDED TO LAB(S) SUCCESSFULLY";
    //            ER1.Visible = false;
    //            btn_Submit.Enabled = false;
    //        }

    //        catch (Exception Ex)
    //        {
    //            ER1.Visible = true;
    //            lbl_ER1.Text = "ERROR OCCURRED : SAMPLES COULD NOT BE FORWARDED PLEASE TRY AGAIN LATER.";
    //            string PageName = System.IO.Path.GetFileName(Request.Path);
    //            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //            string ssn = Session["USERTYPE"].ToString();
    //            LGN.Open();
    //            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
    //            LGN.Close();
    //        }

    //        finally
    //        {
    //            CF.WCFProxyHandlingContracts(ref client);
    //            CF.WCFProxyHandlingContracts(ref LGN);
    //        }
    //    }
    //}

    # endregion

    #region Automatic Laboratory Assignment For Inspector

    //void AnalysisAndLabDetailsAuto()
    //{
    //    /// <summary>
    //    /// Purpose                     : To List Sample ID's Which Has Assign Lab For This Consignment.
    //    /// Created by                  : FICS Development Team
    //    /// Created on                  : Dec 2012
    //    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
    //    /// Page                        : UpdateVI.aspx
    //    /// </summary>

    //    InspectionOfficerClient client = new InspectionOfficerClient();
    //    CommonFunctions CF = new CommonFunctions();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    DataSet ds = new DataSet();

    //    try
    //    {
    //        objProp.ConsignmentID = Session["ConsignmentID"].ToString();

    //        client.Open();
    //        ds = client.AnalysisAndLabDetailsAuto(objProp);
    //        client.Close();

    //        Session["LabList"] = ds.Tables[1];
    //        Session["TestList"] = ds.Tables[2];

    //        grd_Analysis1.DataSource = ds.Tables[0];
    //        grd_Analysis1.DataBind();

    //        if (ds.Tables[3].Rows.Count > 0)
    //        {
    //            AssignedLab.Visible = true;
    //            GV_UAL.DataSource = ds.Tables[3];
    //            GV_UAL.DataBind();
    //        }
    //        else
    //        {
    //            AssignedLab.Visible = false;
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        string ssn;
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string MessageST = Ex.Message + "On" + Ex.StackTrace;
    //        if (Session["USERTYPE"] == null)
    //        {
    //            ssn = "Time Out";
    //        }
    //        else
    //        {
    //            ssn = Session["USERTYPE"].ToString();
    //        }
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, MessageST, ssn);
    //        LGN.Close();
    //    }

    //    finally
    //    {
    //        CF.WCFProxyHandlingContracts(ref client);
    //        CF.WCFProxyHandlingContracts(ref LGN);
    //        ds.Dispose();
    //        ds = null;
    //    }
    //}

    //protected void grd_Analysis1_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        Label lbl_Sam1 = (Label)e.Row.FindControl("lbl_Sam1");
    //        if (lbl_Sam1.Text.Contains("[R]"))
    //        {
    //            e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFC0CB");
    //        }
    //    }
    //}

    //protected void btn_Forward1_Click(object sender, EventArgs e)
    //{
    //    Button btn = (Button)sender;
    //    GridViewRow grow = (GridViewRow)btn.NamingContainer;
    //    Label lbl_Sam = (Label)grow.FindControl("lbl_Sam");
    //    HiddenField hdn_CID = (HiddenField)grow.FindControl("hdn_CID1");
    //    DropDownList drp_Mode1 = (DropDownList)grow.FindControl("drp_Mode1");
    //    TextBox txtDate = (TextBox)grow.FindControl("txtDate");

    //    if (drp_Mode1.SelectedItem.Text != "-Select-" && txtDate.Text != "")
    //    {
    //        ER.Visible = false;
    //        lbl_ER.Text = "";
    //        btn.Enabled = false;
    //        drp_Mode1.Enabled = false;
    //        txtDate.Enabled = false;
    //    }
    //    else
    //    {
    //        ER.Visible = true;
    //        lbl_ER.Text = "PLEASE SELECT MODE OF DISPATCH AND DISPATCH DATE.";
    //    }
    //}
    protected void btn_Submit1_Click(object sender, EventArgs e)
    {
        //ER.Visible = false;
        //lbl_ER.Text = "";
        //SC_DIV1.Visible = false;
        //lbl_Success1.Text = "";

        //DataColumn SAM = new DataColumn("SAM");
        //Z.Columns.Add(SAM);
        //DataColumn CID = new DataColumn("CID");
        //Z.Columns.Add(CID);
        //DataColumn PRD = new DataColumn("LAB");
        //Z.Columns.Add(PRD);
        //DataColumn Test = new DataColumn("Test");
        //Z.Columns.Add(Test);
        //DataColumn MODE = new DataColumn("MODE");
        //Z.Columns.Add(MODE);
        //DataColumn DisDate = new DataColumn("DisDate");
        //Z.Columns.Add(DisDate);
        //foreach (GridViewRow Grow in grd_Analysis1.Rows)
        //{
        //    Label lbl_Sam1 = (Label)Grow.FindControl("lbl_Sam1");
        //    HiddenField hdn_CID1 = (HiddenField)Grow.FindControl("hdn_CID1");
        //    DropDownList drp_Mode1 = (DropDownList)Grow.FindControl("drp_Mode1");
        //    TextBox txtDate = (TextBox)Grow.FindControl("txtDate");

        //    if (drp_Mode1.SelectedItem.Text != "-Select-" && txtDate.Text != "")
        //    {
        //        Z.Rows.Add(lbl_Sam1.Text, hdn_CID1.Value.ToString(), "", "", drp_Mode1.SelectedItem.Text, txtDate.Text);
        //    }
        //    else
        //    {
        //        ER.Visible = true;
        //        lbl_ER.Text = "PLEASE SELECT MODE OF DISPATCH AND DATE OF DISPATCH.";
        //    }
        //}
        //SubmitToLab1();
        //if (result == 1)
        //{
        //    MPE1.Show();
        //}
        //if (result == 2)
        //{
        //    tbl_New.Visible = true;
        //    ER.Visible = false;
        //    MPE1.Show();
        //}
    }

    void SubmitToLab1()
    {
        /// <summary>
        /// Purpose                     : To Manual Laboratory Assignment For Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        //int Count = Z.Rows.Count;
        //if (Count == grd_Analysis1.Rows.Count)
        //{
        //    InspectionOfficerClient client = new InspectionOfficerClient();
        //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        //    CommonFunctions CF = new CommonFunctions();
        //    try
        //    {
        //        string[] ConsID = new string[Count];
        //        string[] SamID = new string[Count];
        //        string[] Mode = new string[Count];
        //        string[] Tests = new string[Count];
        //        string[] DisDate = new string[Count];
        //        int index = 0;
        //        foreach (DataRow dr in Z.Rows)
        //        {
        //            ConsID[index] = dr["CID"].ToString();
        //            SamID[index] = dr["SAM"].ToString();
        //            Mode[index] = dr["MODE"].ToString();
        //            DisDate[index] = dr["DisDate"].ToString();
        //            Tests[index++] = dr["Test"].ToString();

        //        }
        //        client.Open();


        //        int j = client.InsertLabAuto(portID, SamID, ConsID, Mode, "", Session["InspOfficerID"].ToString(), txt_Remarks.Text, DisDate, "");
        //        client.Close();

        //        BindAssignedLabGrid();
        //        if (j == 0)
        //        {
        //            result = 2;
        //        }
        //        else
        //        {
        //            result = 1;
        //        }
        //    }

        //    catch (Exception Ex)
        //    {
        //        result = 2;
        //        ER.Visible = true;
        //        lbl_ER.Text = "ERROR OCCURRED : SAMPLES COULD NOT BE FORWARDED PLEASE TRY AGAIN LATER.";
        //        string PageName = System.IO.Path.GetFileName(Request.Path);
        //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
        //        string ssn = Session["USERTYPE"].ToString();
        //        LGN.Open();
        //        int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
        //        LGN.Close();
        //    }
        //    finally
        //    {
        //        CF.WCFProxyHandlingContracts(ref client);
        //        CF.WCFProxyHandlingContracts(ref LGN);
        //    }
        //}
    }

    //protected void imgBtnClose_Click(object sender, EventArgs e)
    //{
    //    MPE1.Hide();
    //    Response.Redirect("updateVisualInsp.aspx");
    //    ER.Visible = false;
    //    lbl_ER.Text = "";
    //}

    protected void btn_Cancel1_Click(object sender, EventArgs e)
    {
        Response.Redirect("updateVisualInsp.aspx");
    }

    //protected void GV_Lab_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    GV_Lab.PageIndex = e.NewPageIndex;
    //    BindAssignedLabGrid();
    //}

    # endregion

    //public void BindAssignedLabGrid()
    //{
    //    /// <summary>
    //    /// Purpose                     : To Bind Sample ID's Which Lab has Assigned For This Consignment ID.
    //    /// Created by                  : FICS Development Team
    //    /// Created on                  : Jan 2013
    //    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
    //    /// Page                        : UpdateVI.aspx
    //    /// </summary>

    //    InspectionOfficerClient client = new InspectionOfficerClient();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    CommonFunctions CF = new CommonFunctions();
    //    try
    //    {
    //        client.Open();
    //        DataSet ds = client.BindAssignedLabGrid(Session["InspOfficerID"].ToString(), Session["ConsignmentID"].ToString());
    //        client.Close();
    //        if (ds.Tables[0].Rows.Count > 0)
    //        {
    //            lblMsg.Text = "";
    //            GV_Lab.DataSource = ds;
    //            GV_Lab.DataBind();
    //            tr_GV_Lab.Visible = true;
    //        }
    //        else
    //        {
    //            tr_GV_Lab.Visible = false;
    //            ER.Visible = false;
    //        }

    //        if (ds.Tables[1].Rows.Count > 0)
    //        {
    //            GV_NLab.DataSource = ds.Tables[1];
    //            GV_NLab.DataBind();
    //            btnProcess.Visible = true;
    //            tr_GV_NLab.Visible = true;

    //            btnProcess.Visible = true;
    //        }
    //        else
    //        {
    //            tr_GV_NLab.Visible = false;
    //            btnProcess.Visible = false;

    //            btnProcess.Visible = false;
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        ER.Visible = true;
    //        lbl_ER.Text = "ERROR OCCURRED WHILE LOADING THE PAGE : PAGE DIDN'T LOAD CORRECTLY";
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string ssn = Session["USERTYPE"].ToString();
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
    //        LGN.Close();
    //    }
    //    finally
    //    {
    //        CF.WCFProxyHandlingContracts(ref client);
    //        CF.WCFProxyHandlingContracts(ref LGN);
    //    }
    //}

    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("updateVisualInsp.aspx");
    }

    //protected void btnProcess_click(object sender, EventArgs e)
    //{
    //    AnalysisAndLabDetailsManual();
    //    Maunual_Div.Visible = true;
    //    tbl_New.Visible = false;
    //}

    protected void CFS_NotVisited_Click(object sender, EventArgs e)
    {
        Response.Redirect("updateVisualInsp.aspx");
    }


    protected void SMPLNOT_Col_Click(object sender, EventArgs e)
    {
        Response.Redirect("updateVisualInsp.aspx");
    }

    protected void RejRec_Click(object sender, EventArgs e)
    {
        Response.Redirect("updateVisualInsp.aspx");
    }

    protected void btn_CancelVI_Click(object sender, EventArgs e)
    {
        Response.Redirect("updateVisualInsp.aspx");
    }


    protected void btnBack_click(object sender, EventArgs e)
    {
        Response.Redirect("updateVisualInsp.aspx");
    }

    string BindUserDetailsForMailMsg(string Msg, string MobileMsg)
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : FICS TECHNICAL TEAM.
        /// Created on                  : OCT 2012.
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by Bhanu on OCT 2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();
        string Rtn = "";
        int k = 0;

        try
        {
            client.Open();
            DSUserDetails = client.BindUserDetailsForMailMsg(AppID);
            client.Close();
            string MailSubject = "NOC Application - WCCB Import Clearance System";
            //********************Added By Jitendra as on 13.04.2015**************************//
            IMP_email = bind_IMPEmailID(AppID);
            IMP_email = DSUserDetails.Tables[0].Rows[0]["Email"].ToString() + "," + IMP_email;
            int j = mail.Mail(IMP_email, MailSubject, Msg);
           // int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
            //**********************************End********************************************//
            
            //int k = mail.SendSMS(DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), MobileMsg);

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

        }
        catch (Exception Ex)
        {

            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return Rtn;

        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            DSUserDetails.Dispose();
            DSUserDetails = null;

        }
    }

    protected void GrdPrdChecklist_RowCreated(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow &&(e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        //{
        //    CheckBox chkBxSelect = (CheckBox)e.Row.Cells[1].FindControl("chkBxSelect");
        //    CheckBox chkBxHeader = (CheckBox)this.GrdPrdChecklist.HeaderRow.FindControl("chkBxHeader");
        //    TextBox TextArea = (TextBox)e.Row.FindControl("txtComment");
        //    string s = TextArea.ClientID;
        //    chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClick(this,'{0}',{1});",chkBxHeader.ClientID,TextArea.ClientID );
        //}
    }
    protected void GrdPrdChecklist_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.FindControl("chkBxSelect");
            CheckBox chkBxHeader = (CheckBox)this.GrdPrdChecklist.HeaderRow.FindControl("chkBxHeader");
            TextBox TextArea = (TextBox)e.Row.FindControl("txtComment");
            DropDownList drpDisc = (DropDownList)e.Row.FindControl("DrpDiscrepancy");
            string s = TextArea.ClientID;
            //chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClick(this,'{0}',{1},{2});", chkBxHeader.ClientID, TextArea.ClientID, drpDisc.ClientID);
            //drpDisc.Attributes["onchange"] = string.Format("javascript:ChangeDrp(this,{0},{1});", chkBxSelect.ClientID, TextArea.ClientID);
            e.Row.Cells[3].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            e.Row.Cells[4].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
        }

    }

    protected void btnAttach_Click(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CHAClient client = new CHAClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
           

            
            Button btnAttach = (Button)sender;
            ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "alert", "HidePanel();", true);
            GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;
            GridView gv = (GridView)itm.NamingContainer;
            HtmlInputFile inpFile = (HtmlInputFile)itm.FindControl("inpFile");
            HiddenField hdnDocFile = (HiddenField)itm.FindControl("hdnDocFile");
            //HiddenField DocName = (HiddenField)itm.FindControl("hdnDocName");
            LinkButton hypDoc = (LinkButton)itm.FindControl("hypDoc");
            //HiddenField hdnIECODE = (HiddenField)itm.FindControl("hdnIECODE");
            //HiddenField hdnCommonDoc = (HiddenField)itm.FindControl("hdnCommonDoc");
            LinkButton lnk_DeleteFile = (LinkButton)itm.FindControl("lnk_DeleteFile");
            Button btnAtt = (Button)itm.FindControl("btnAttach");
            
            if ((inpFile.PostedFile.FileName == ""))
            {
                string message = "Please Select File ";

                ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "Popup", "alert('" + message + "');", true);
            }
            else
            {

                string fileExt = System.IO.Path.GetExtension(inpFile.PostedFile.FileName);

                if (fileExt == ".doc" || fileExt == ".DOC" || fileExt == ".docx" || fileExt == ".DOCX" || fileExt == ".pdf" || fileExt == ".PDF" || fileExt == ".gif" || fileExt == ".GIF" || fileExt == ".png" || fileExt == ".PNG" || fileExt == ".jpeg" || fileExt == ".JPEG" || fileExt == ".jpg" || fileExt == ".JPG")
                {

                }
                else
                {
                    string message = "File type not supported, Only doc,docx,gif,png,jpg,jpeg,pdf";

                    ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "Popup", "alert('" + message + "');", true);

                    return;
                }

                int filesize = inpFile.PostedFile.ContentLength;
                if (filesize > 8388608)
                {

                    string message = "File size exceeds 8 MB ";

                    ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "Popup", "alert('" + message + "');", true);
                    return;
                }
                client.Open();

                string doc_ID = client.Get_DocumentID();
                client.Close();
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                //string fileName = "AppDocs/" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 15-01-2015************************//

                string fileName = doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//
                clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName);
                hdnDocFile.Value = fileName;

                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                //Session["Path1"] = FilePath2.ToString();

                int count = FilePath2.Split('.').Length - 1;
                if (count > 1)
                {
                    // Display error message to prevent double extension...  

                    ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "Popup", "alert('File you are trying to upload has multiple extensions, hence can not be uploaded');", true);

                }
                else if (!FUVal.IsValidMimeType(FilePath2.ToString()))
                {
                    string PathF1 = FilePath2.ToString();
                    //Session["BOEDocFile"] = null;
                    if (File.Exists(PathF1))
                    {
                        //Session["BOEDocFile"] = null;
                        File.Delete(PathF1);

                        ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "Popup", "alert('File you are trying to upload is either corrupted or not supported file, hence can not be uploaded');", true);
                    }

                }
                else
                {

                    client = new CHAClient();
                    client.Open();
                    //client.insert_DocumentDetails(DocID.Value, DocName.Value, fileName, License, hdnIECODE.Value, hdnCommonDoc.Value, hdn_RefNo.Value);
                    client.Close();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;

                    //End

                    hypDoc.Visible = true;
                    lnk_DeleteFile.Visible = true;
                    inpFile.Visible = false;
                    //hypDoc.NavigateUrl = myDocURL;
                    btnAtt.Visible = false;


                    //ER.Visible = false;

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

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }


    protected void lnk_DeleteFile_Click(object sender, EventArgs e)
    {
      
        LinkButton btnAttach = (LinkButton)sender;
        ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "alert", "HidePanel();", true);
        GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;
        GridView gv = (GridView)itm.NamingContainer;
        HtmlInputFile inpFile = (HtmlInputFile)itm.FindControl("inpFile");
        //HiddenField DocID = (HiddenField)itm.FindControl("hdnDocID");
        HiddenField hdnDocFile = (HiddenField)itm.FindControl("hdnDocFile");
        LinkButton hypDoc = (LinkButton)itm.FindControl("hypDoc");
        //HiddenField hdnIECODE = (HiddenField)itm.FindControl("hdnIECODE");
        //HiddenField hdnCommonDoc = (HiddenField)itm.FindControl("hdnCommonDoc");
        LinkButton lnk_DeleteFile = (LinkButton)itm.FindControl("lnk_DeleteFile");
        Button btnAtt = (Button)itm.FindControl("btnAttach");

        string filePath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hdnDocFile.Value;

        if (File.Exists(filePath))
        {
            hdnDocFile.Value = "";
            //Deltes the file from the Physical path on the server
            File.Delete(filePath);
            inpFile.Visible = true;
            btnAtt.Visible = true;
            hypDoc.Visible = false;
            lnk_DeleteFile.Visible = false;

        }


    }

    protected void chkboxSelectAll_CheckedChanged(object sender, EventArgs e)
    {
        Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "HidePanel();", true);
        CheckBox ChkBoxHeader = (CheckBox)GrdPrdChecklist.HeaderRow.FindControl("chkBxHeader");
        foreach (GridViewRow row in GrdPrdChecklist.Rows)
        {
            CheckBox ChkBoxRows = (CheckBox)row.FindControl("chkBxSelect");
            if (ChkBoxHeader.Checked == true)
            {
                ChkBoxRows.Checked = true;
                DropDownList ddl = row.FindControl("DrpDiscrepancy") as DropDownList;
                //Button btn = row.FindControl("btnAttach") as Button;
                //FileUpload inpFile = row.FindControl("inpFile") as FileUpload;
                //btn.Visible = false;
                //inpFile.Visible = false;
                ddl.Items.Clear();
                ListItem itemToRemove = ddl.Items.FindByValue("1");
                ListItem itemToRemove1 = ddl.Items.FindByValue("2");
                ddl.Items.Add(new ListItem("No Discrepancy", "-1"));
                ddl.Items.Add(new ListItem("Rectifiable Discrepancy Veg, Non-Veg Logo", "3"));
                ddl.Items.Add(new ListItem("Rectifiable Discrepancy Name and Address of Importer", "4"));
                ddl.Items.Remove(itemToRemove);
                ddl.Items.Remove(itemToRemove1);
                ddl.ClearSelection();
                ddl.Items.FindByValue("-1").Selected = true;
            }
            else
            {
                ChkBoxRows.Checked = false;
                DropDownList ddl = row.FindControl("DrpDiscrepancy") as DropDownList;
                //Button btn = row.FindControl("btnAttach") as Button;
                //FileUpload inpFile = row.FindControl("inpFile") as FileUpload;
                //btn.Visible = true;
                //inpFile.Visible = true;
                ddl.Items.Clear();
                ddl.Items.Add(new ListItem("Product(s) Shelf Life Less Than 60%.", "1"));
                ddl.Items.Add(new ListItem("Non Rectifiable Defect(s).", "2"));
                ddl.Items.Add(new ListItem("Rectifiable Discrepancy Veg, Non-Veg Logo", "3"));
                ddl.Items.Add(new ListItem("Rectifiable Discrepancy Name and Address of Importer", "4"));

                ListItem itemToRemove = ddl.Items.FindByValue("-1");
                ddl.Items.Remove(itemToRemove);
            }
        }
    }

    protected void chkBxSelect_CheckedChanged(object sender, EventArgs e)
    {
        Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "HidePanel();", true);
        CheckBox chk = (CheckBox)sender;
        GridViewRow gvRow = (GridViewRow)chk.NamingContainer;
        CheckBox chkbox = gvRow.FindControl("chkBxSelect") as CheckBox;
        if (chkbox.Checked == true)
        {
            DropDownList ddl = gvRow.FindControl("DrpDiscrepancy") as DropDownList;

            ddl.Items.Clear();
            //Button btn = gvRow.FindControl("btnAttach") as Button;
           // btn.Visible = false;
            ListItem itemToRemove = ddl.Items.FindByValue("1");
            ListItem itemToRemove1 = ddl.Items.FindByValue("2");
            ddl.Items.Add(new ListItem("No Discrepancy", "-1"));
            ddl.Items.Add(new ListItem("Rectifiable Discrepancy Veg, Non-Veg Logo", "3"));
            ddl.Items.Add(new ListItem("Rectifiable Discrepancy Name and Address of Importer", "4"));
            ddl.Items.Remove(itemToRemove);
            ddl.Items.Remove(itemToRemove1);
            ddl.ClearSelection();
            ddl.Items.FindByValue("-1").Selected=true;
        }
        else
        {
            DropDownList ddl = gvRow.FindControl("DrpDiscrepancy") as DropDownList;
            //Button btn = gvRow.FindControl("btnAttach") as Button;
            //btn.Visible = true;
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("Product(s) Shelf Life Less Than 60%.", "1"));
            ddl.Items.Add(new ListItem("Non Rectifiable Defect(s).", "2"));
            ddl.Items.Add(new ListItem("Rectifiable Discrepancy Veg, Non-Veg Logo", "3"));
            ddl.Items.Add(new ListItem("Rectifiable Discrepancy Name and Address of Importer", "4"));
           
            ListItem itemToRemove = ddl.Items.FindByValue("-1");
            ddl.Items.Remove(itemToRemove);
            
        }
    }
    //******************Added by jitendra as on 13.04.2015******************************//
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
    protected void btnPNOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("PrintPNOC.aspx");
    }

    #region****** Added by jitendra as on 30.09.2015****************

    int CheckPNOC_status(string consid)
    {
        /// <summary>
        /// Purpose                     : List of Sample(s) to be Submitted to Laboratory.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        INS_PNOCClient client = new INS_PNOCClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypesPNOC MyProp = new CompositeDataTypesPNOC();
        int val = 0;
        try
        {
            DataSet ds = new DataSet();
            client.Open();
            MyProp.ConsignmentID = consid;
            ds = client.CheckPNOCStatus(MyProp);
            if (ds.Tables[0].Rows.Count > 0)
            {
                val = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString());
            }
            return val;
            client.Close();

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
            return val;
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    #endregion

    protected void hypDoc_Click(object sender, EventArgs e)
    {
        LinkButton hypDoc = (LinkButton)sender;
        string myDocURL = Session["VisualINSDoc"].ToString();

        if (myDocURL != "")
        {
            ViewDocument(myDocURL);
        }

    }

    void ViewDocument(string FileNamewithextension)
    {

        WebClient client = new WebClient();
        string path = FileNamewithextension;

        WebClient req = new WebClient();
        HttpResponse response = HttpContext.Current.Response;
        response.Clear();
        response.ClearContent();
        response.ClearHeaders();
        response.Buffer = true;
        response.AddHeader("Content-Disposition", "attachment;filename=\"" + FileNamewithextension + "\"");
        byte[] data = req.DownloadData(path);
        response.BinaryWrite(data);
        response.End();
    }
}
