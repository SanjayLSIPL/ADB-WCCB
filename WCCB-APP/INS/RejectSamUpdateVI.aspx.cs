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

public partial class INS_RejectSamUpdateVI : System.Web.UI.Page
{
    DataTable Lab = new DataTable();
    DataTable Test = new DataTable();
    DataTable Final = new DataTable();
    DataTable Z = new DataTable();
    string portID, AOID;
    int result;

    string AppID;
    static bool DateChk;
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
           
        }
        else
        {
            Response.Redirect("../AOLogin.aspx");
        }

        Session["ConsignmentID"] = Session["CID_A"].ToString();
        string INSID = Session["InspOfficerID"].ToString();
        AppID = Session["AppID"].ToString();
        string InsDate = Session["InsDate"].ToString();

        if (!IsPostBack)
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "HideAll();", true);
            bindApplication();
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


    #region Update VI Details

    void bindApplication()
    {

        /// <summary>
        /// Purpose                     : To get List of Application(s) which is rejected in VI.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.GetRejRecProduct(Session["InspOfficerID"].ToString(), AppID, Session["VICFSLoc"].ToString(), Session["ItemCodes"].ToString());
            client.Close();
            
            hdnAppSfileDate.Value = ds.Tables[0].Rows[0][1].ToString();
           
            if (ds.Tables[0].Rows.Count > 0)
            {
                GrdPrdChecklist.DataSource = ds.Tables[0];
                GrdPrdChecklist.DataBind();
            }
          List_Container.Items.Add(ds.Tables[0].Rows[0]["ContainerTobeGrounded"].ToString());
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
        /// Purpose                     : To update the visual inspection details by the Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        int j = 0;

        try
        {
            Client.Open();
            string[] SplitItemCodeIds = Session["ItemCodes"].ToString().Split(',');

            for (int i = 0; i < SplitItemCodeIds.Length; i++)
            {
                if (!string.IsNullOrEmpty(SplitItemCodeIds[i]))
                {
                    j = Client.CFS_NOT_Visited(Session["CID_A"].ToString(), txt_RemarkNOTVisited.Text, Session["InsDate"].ToString(), Session["InspOfficerID"].ToString(), Session["VICFSLoc"].ToString(), SplitItemCodeIds[i].ToString());
                }
            }
           
         Client.Close();
            if (j == 1)
            {
                ScriptManager.RegisterStartupScript(btn_Submit_CFS_NotVisited, this.GetType(), "alert", "HideAll();", true);

                Div1_Succ.Visible = true;
                Div_ER.Visible = false;
                lbl_Suc.Text = "DETAILS SUBMITTED SUCCESSFULLY!";

                row_CFSVisitedYN.Visible = false;
                td_visualIns.Visible = false;
                tr_BackAll.Visible = true;

                string MailMsg;
                string MobileMsg = "INSPECTOR <b>" + Session["FULLNAME"].ToString() + "</b> IS NOT VISITING CFS LOCATION <b>" + Session["VICFSLoc"].ToString() + "</b> FOR CONSIGNMENT ID <b>" + Session["CID_A"].ToString() + "</b> Product : "+ Session["Products"].ToString() + " WITH SAMPLE COLLECTION DATE <b>" + Session["InsDate"].ToString() + "</b>  <b>REASON</b>:" + txt_RemarkNOTVisited.Text + " FOR MORE DETAILS PLEASE LOGIN ON FICS.";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                MailMsg = MailMsg + "</table>";

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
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
                Div1_Succ.Visible = false;
                Div_ER.Visible = true;
                lbl_Err.Text = "ERROR OCCURRED : DETAILS ARE NOT UPDATED, PLEASE TRY AGAIN LATER.";

                ScriptManager.RegisterStartupScript(btn_Submit_CFS_NotVisited, this.GetType(), "alert", "HideAll();", true);
                row_CFSVisitedYN.Visible = true;
                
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
        /// Purpose                     : To update the sample not collected by the inspector in VI.
        /// /// Created by               : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        int J = 0;
        try
        {

            Client.Open();
            string[] SplitItemCodeIds = Session["ItemCodes"].ToString().Split(',');

            for (int i = 0; i < SplitItemCodeIds.Length; i++)
            {
                if (!string.IsNullOrEmpty(SplitItemCodeIds[i]))
                {
                    J = Client.VI_NOT_DONE(Session["CID_A"].ToString(), drpdwn_ReasonsSmpl.SelectedItem.ToString(), txt_OthersNOT_INS.Text, Session["InsDate"].ToString(), Session["InspOfficerID"].ToString(), Session["VICFSLoc"].ToString(), SplitItemCodeIds[i].ToString());
                }
            }

            Client.Close();
           

            if (J == 1)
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
                string MobileMsg = "INSPECTOR <b>" + Session["FULLNAME"].ToString() + "</b> DID NOT INSPECT CONTAINER FOR CONSIGNMENT ID <b>" + Session["CID_A"].ToString() + "</b> FOR CFS LOCATION <b>" + Session["VICFSLoc"].ToString() + "</b> Product : " + Session["Products"].ToString() + " WITH DATE <b>" + Session["InsDate"].ToString() + "</b> <b>REASON</b>:" + reasion + " FOR MORE DETAILS PLEASE LOGIN ON FICS.";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                MailMsg = MailMsg + "</table>";

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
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
                Div1_Succ.Visible = false;
                Div_ER.Visible = true;
                lbl_Err.Text = "ERROR OCCURRED : DETAILS ARE NOT UPDATED, PLEASE TRY AGAIN LATER.";
                ScriptManager.RegisterStartupScript(btn_Submit_SMPLNOT_Col, this.GetType(), "alert", "HideAll();", true);
                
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
        /// /// Created by               : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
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
                string MobileMsg = "INSPECTOR <b>" + Session["FULLNAME"].ToString() + "</b> DID NOT COLLECT SAMPLE FOR CONSIGNMENT ID <b>" + Session["CID_A"].ToString() + "</b> FOR CFS LOCATION <b>" + Session["VICFSLoc"].ToString() + "</b> WITH DATE <b>" + Session["InsDate"].ToString() + " </b> <b>REASON</b>:" + reasion + " FOR MORE DETAILS PLEASE LOGIN ON FICS.";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + MobileMsg + " </td></tr>";
                MailMsg = MailMsg + "</table>";

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                MailMsg = MailMsg + "</font>";

                string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);

            }
            else
            {
                Div1_Succ.Visible = false;
                Div_ER.Visible = true;
                lbl_Err.Text = "ERROR OCCURRED : DETAILS ARE NOT UPDATED, PLEASE TRY AGAIN LATER." + i.ToString();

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
        /// <summary>
        /// Purpose                     : To Submit the VI Details by the inspector officers
        /// /// Created by               : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>

        foreach (GridViewRow row in GrdPrdChecklist.Rows)
        {
            CheckBox chk = row.FindControl("chkBxSelect") as CheckBox;
            HyperLink lnk = row.FindControl("hypDoc") as HyperLink;
            Label Label1 = row.FindControl("Label1") as Label;
            DropDownList DrpDiscrepancy = row.FindControl("DrpDiscrepancy") as DropDownList;
            TextBox txtComment = row.FindControl("txtComment") as TextBox;
            HiddenField hdn = (HiddenField)row.FindControl("hdnDocFile");
            if (chk.Checked == false && hdn.Value == "")
            {

                ScriptManager.RegisterStartupScript(btn_SubmitVI, this.GetType(), "alert", "HidePanel();", true);
                string message = "Please Upload Discrepancy Proof for S.No." + Label1.Text + " and Remark ";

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

        }

        if (txt_SampleColDt.Text == "")
        {


            ScriptManager.RegisterStartupScript(btn_SubmitVI, this.GetType(), "alert", "HidePanel();", true);
            string message = "Please Enter Sample Collection date";
            //ClientScript.RegisterStartupScript(this.GetType(), "Popup", "alert('" + message + "');", true);
            ScriptManager.RegisterStartupScript(btn_SubmitVI, this.GetType(), "Popup", "alert('" + message + "');", true);

            txt_SampleColDt.Focus();

            return;
        }

        SubmitVI();
    }

    //bool validate()ss
  

    void SubmitVI()
    {
        /// <summary>
        /// Purpose                     : To Submit the VI Details by the inspector officers
        /// /// Created by               : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>


        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        string InspectionDetail = "<table align=center width=100% cellpadding=1 cellspacing=0 style=\"margin-top:10px;\">";
        InspectionDetail = InspectionDetail + "<tr><td style=\"border-style: solid; border-width: 1px; font-weight:bold; border-color: #000000\">Product Description</td><td style=\"border-style: solid; border-width: 1px;font-weight:bold; border-color: #000000\"> Discrepancy  </td> <td style=\"border-style: solid; border-width: 1px;font-weight:bold; border-color: #000000\"> Inspector Remark  </td></tr>";

        try
        {
            objProp.ConsignmentID = Session["CID_A"].ToString();
            objProp.Createdby = Session["InspOfficerID"].ToString();
            objProp.InspDate = Session["InsDate"].ToString();
            objProp.InspOfficerID = Session["InspOfficerID"].ToString();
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
            objProp.SpecialCondition = drp_SpclCond.SelectedItem.ToString(); ;
            objProp.RemarkSpclCond = txt_RemSpclCond.Text.ToString();
            objProp.Damage = drp_Dmgs.SelectedItem.ToString(); ;
            objProp.RemarksDam = txt_RemDamages.Text.ToString();
            objProp.Labeling = drp_Labelling.SelectedItem.ToString();
            objProp.RemarksLabel = txt_RemLabel.Text.ToString();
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
                CheckBox chkSelect = (CheckBox)row.FindControl("chkBxSelect");
                DropDownList drpDisc = (DropDownList)row.FindControl("DrpDiscrepancy");
                TextBox TextRemark = (TextBox)row.FindControl("txtComment");
                HiddenField hdnDocFile = (HiddenField)row.FindControl("hdnDocFile");
                if (TextRemark.Text == "")
                {
                    TextRemark.Text = "Not Available";
                }


                Label lblPrd = (Label)row.FindControl("lblPrd");
                //int key= GrdPrdChecklist.DataKeys[row].Value;
                string PrimaryKey = GrdPrdChecklist.DataKeys[row.RowIndex].Values[0].ToString();
                string chkStatus = "Y";
                objProp.RemDisc = drpDisc.SelectedItem.Text;
                if (chkSelect.Checked == false)
                {
                    chkStatus = "N";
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
                PrimaryKey,chkStatus,drpDisc.SelectedItem.Value,TextRemark.Text,hdnDocFile.Value});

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
                string MobileMsg = "INSPECTOR <b>" + Session["FULLNAME"].ToString() + "</b> VISITED  CFS LOCATION <b>" + Session["VICFSLoc"].ToString() + "</b> FOR CONSIGNMENT ID <b>" + Session["CID_A"].ToString() + "</b> WITH DATE <b>" + Session["InsDate"].ToString() + " SUCCESSFULLY. FOR MORE DETAILS PLEASE LOGIN ON FICS.";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";

                string RecfbleD;
                string Descp = "";


                RecfbleD = "Yes Reasion: " + Descp + "";

                MailMsg = MailMsg + "<tr><td colspan=\"2\" align =\"center\" style=\"border-style: solid; font-weight: bold; border-width: 1px; border-color: #000000\"> VISUAL INSPECTION DETAILS </td></tr>";

                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> INSPECTOR NAME </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["FULLNAME"].ToString() + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CONSIGNMENT ID </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["CID_A"].ToString() + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CFS LOCATION </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["VICFSLoc"].ToString() + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> DATE OF VISUAL INSPECTION </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["InsDate"].ToString() + " </td></tr>";



                MailMsg = MailMsg + "</table>" + InspectionDetail;

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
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

    protected void btn_Cancel1_Click(object sender, EventArgs e)
    {
        Response.Redirect("RejNotFitAnalysisApp.aspx");
    }

  

    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("RejNotFitAnalysisApp.aspx");
    }

   

    protected void CFS_NotVisited_Click(object sender, EventArgs e)
    {
        Response.Redirect("RejNotFitAnalysisApp.aspx");
    }


    protected void SMPLNOT_Col_Click(object sender, EventArgs e)
    {
        Response.Redirect("RejNotFitAnalysisApp.aspx");
    }

    protected void RejRec_Click(object sender, EventArgs e)
    {
        Response.Redirect("RejNotFitAnalysisApp.aspx");
    }

    protected void btn_CancelVI_Click(object sender, EventArgs e)
    {
        Response.Redirect("RejNotFitAnalysisApp.aspx");
    }


    protected void btnBack_click(object sender, EventArgs e)
    {
        Response.Redirect("RejNotFitAnalysisApp.aspx");
    }

    string BindUserDetailsForMailMsg(string Msg, string MobileMsg)
    {
        /// <summary>
        /// Purpose                     : To get the user details for sending mail.
        /// /// Created by               : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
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
            DSUserDetails = client.BindUserDetailsForMailMsg(Session["CID_A"].ToString());
            client.Close();
            string MailSubject = "NOC Application - WCCB Import Clearance System";
            int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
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

        }

    }

    protected void btnAttach_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : Function is used to upload the neccessary documents.
        /// /// Created by               : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CHAClient client = new CHAClient();
        try
        {
           
            Button btnAttach = (Button)sender;
            ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "alert", "HidePanel();", true);
            GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;
            GridView gv = (GridView)itm.NamingContainer;
            HtmlInputFile inpFile = (HtmlInputFile)itm.FindControl("inpFile");
            HiddenField hdnDocFile = (HiddenField)itm.FindControl("hdnDocFile");
           
            HyperLink hypDoc = (HyperLink)itm.FindControl("hypDoc");
            LinkButton lnk_DeleteFile=  (LinkButton)itm.FindControl("lnk_DeleteFile");
            Button btnAtt = (Button)itm.FindControl("btnAttach");
             if ((inpFile.PostedFile.FileName == ""))
            {
                string message = "Please Select File ";

                ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "Popup", "alert('" + message + "');", true);
            }
            else
            {
                int filesize = inpFile.PostedFile.ContentLength;

                string fileExt = System.IO.Path.GetExtension(inpFile.PostedFile.FileName);
                
                if (fileExt == ".doc" || fileExt == ".DOC" || fileExt == ".docx" || fileExt == ".DOCX" || fileExt == ".pdf" || fileExt == ".PDF" || fileExt == ".xls" || fileExt == ".xlsx" || fileExt == ".txt" || fileExt == ".TXT")
                {
                    
                }
                else
                {
                    string message = "File type not supported, Only doc,docx,xls,xlsx,pdf";

                    ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "Popup", "alert('" + message + "');", true);

                    return;
                }

                if (filesize > 3145728)
                {
                    string message = "File size exceeds 3 MB ";

                    ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "Popup", "alert('" + message + "');", true);
                    
                    return;
                }
                client.Open();

                string doc_ID = client.Get_DocumentID();
                client.Close();
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                //string fileName = "AppDocs/" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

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
                
                client = new CHAClient();
                client.Open();
                //client.insert_DocumentDetails(DocID.Value, DocName.Value, fileName, License, hdnIECODE.Value, hdnCommonDoc.Value, hdn_RefNo.Value);
                client.Close();
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                //End

                hypDoc.Visible = true;
                lnk_DeleteFile.Visible = true;
                inpFile.Visible = false;
                hypDoc.NavigateUrl = myDocURL;
                btnAtt.Visible = false;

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
        /// <summary>
        /// Purpose                     : Function is used to delete the specific documents.
        /// /// Created by               : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        LinkButton btnAttach = (LinkButton)sender;
        ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "alert", "HidePanel();", true);
        GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;
        GridView gv = (GridView)itm.NamingContainer;
        HtmlInputFile inpFile = (HtmlInputFile)itm.FindControl("inpFile");
        HiddenField hdnDocFile = (HiddenField)itm.FindControl("hdnDocFile");
        HyperLink hypDoc = (HyperLink)itm.FindControl("hypDoc");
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
                ddl.Items.Clear();
                ListItem itemToRemove = ddl.Items.FindByValue("1");
                ListItem itemToRemove1 = ddl.Items.FindByValue("2");
                ddl.Items.Add(new ListItem("No Discrepancy", "-1"));
                
                ddl.Items.Remove(itemToRemove);
                ddl.Items.Remove(itemToRemove1);
                ddl.ClearSelection();
                ddl.Items.FindByValue("-1").Selected = true;
            }
            else
            {
                ChkBoxRows.Checked = false;
                DropDownList ddl = row.FindControl("DrpDiscrepancy") as DropDownList;
                ddl.Items.Clear();
                ddl.Items.Add(new ListItem("Product(s) Shelf Life Less Than 60%.", "1"));
                ddl.Items.Add(new ListItem("Non Rectifiable Defect(s).", "2"));
                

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
            ListItem itemToRemove = ddl.Items.FindByValue("1");
            ListItem itemToRemove1 = ddl.Items.FindByValue("2");
            ddl.Items.Add(new ListItem("No Discrepancy", "-1"));
            
            ddl.Items.Remove(itemToRemove);
            ddl.Items.Remove(itemToRemove1);
            ddl.ClearSelection();
            ddl.Items.FindByValue("-1").Selected = true;
        }
        else
        {
            DropDownList ddl = gvRow.FindControl("DrpDiscrepancy") as DropDownList;
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("Product(s) Shelf Life Less Than 60%.", "1"));
            ddl.Items.Add(new ListItem("Non Rectifiable Defect(s).", "2"));
           

            ListItem itemToRemove = ddl.Items.FindByValue("-1");
            ddl.Items.Remove(itemToRemove);

        }
    }
}