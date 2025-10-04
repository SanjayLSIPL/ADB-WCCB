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
using FSSAI_Officer;
using System.Text;
using FSSAI_ImportLogin;
using System.IO;
using CHA;
using INS_PNOC;

public partial class AO_NOC : System.Web.UI.Page
{
    string App_ID, HSCode, BOE, Item, ItemSrNo;
    string IMP_email = "";
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        //Session["NCCtoNOC"] = "";
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
            {
                Response.Redirect("~/error.htm");
            }
            if (Session["NCCtoNOC"] != null)
            {
                btn_Reject.Visible = false;
                TR_Attach.Visible = true;
            }
            else
            {
                btn_Reject.Visible = true;
                TR_Attach.Visible = false;
            }

        if (Session["App_ID"] == null || Session["HS"] == null || Session["BOE"] == null || Session["Item"] == null)
        {
            Response.Redirect("~/error.htm");
        }
        else
        {
            imgBtnClose.Style.Add("cursor", "pointer");
            //imgBtnClarification.Style.Add("cursor", "pointer");
            btn_Approve.Text = "Approve";
            btnVerifyNoc.Visible = false;
            tabWarning.Visible = false;
            tabInspectionDtl.Visible = false;
           
   
            if (!IsPostBack)
            {
                hdnAppID.Value = Session["App_ID"].ToString();
                hdnHSCODE.Value = Session["HS"].ToString();
                hdnBOE.Value = Session["BOE"].ToString();
                hdnItem.Value = Session["Item"].ToString();
                hdnItemSrNo.Value = Session["hdnSr_Num"].ToString();
                hdnINVOICE_SR_NO.Value= Session["INVOICE_SR_NO"].ToString();
                GetDetails(hdnAppID.Value, hdnHSCODE.Value, hdnBOE.Value, hdnItem.Value);//Added By Jitendra as on 14.09.2015
                BindNOCForm();

                //Added by vishwa to invisible approve button

                if(!string.IsNullOrEmpty(Convert.ToString(ViewState["LabResult"])) )
                {
                    if (Convert.ToString(ViewState["LabResult"]) == "Fail")
                    { btn_Approve.Visible = false; }
                    else 
                    { 
                        if(!trKBE.Visible && !trWBOE.Visible)
                        btn_Approve.Visible = true; 
                    }
                }
                CheckAttachFileForApproval();
                ViewState["MyValue"] = "0";//******************Added By Jitendra as on 10122015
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
       
    }
    /// <summary>
    /// Purpose                     : Function to bind the NOC details.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>
    void BindNOCForm()
    {
        Session.Remove("ImpEmail");
        Session.Remove("ImpMobile");
        Session.Remove("CHAEmail");
        Session.Remove("CHAMobile");
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
   
            //- Session["hdnSr_Num"].ToString() One Parameter added by vishwa For Bulk Import Without BOE

            //ds = client.BindNOCForm(Session["App_ID"].ToString(), Session["HS"].ToString(), Session["BOE"].ToString(), Session["Item"].ToString(),Session["hdnSr_Num"].ToString());
            ds = client.BindNOCForm(hdnAppID.Value,hdnHSCODE.Value,hdnBOE.Value,hdnItem.Value,hdnItemSrNo.Value);
            client.Close();

           if (ds.Tables[0].Rows.Count > 0)
            {
                lbl_AppDT.Text = ds.Tables[0].Rows[0]["AppDt"].ToString();
                lbl_AppNo.Text = ds.Tables[0].Rows[0]["AppID"].ToString();
                Session["AppID"]= ds.Tables[0].Rows[0]["AppID"].ToString();
                lbl_BOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
                lbl_BOEDate.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
                lbl_ChaName.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
                lbl_IECode.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
                ViewState["ItemDesc"] = ds.Tables[0].Rows[0]["ItemDesc"].ToString();
                
                    // ViewState["IECode"] added by vishwa in case of Bulk Import without BOE

                ViewState["IECode"] = ds.Tables[0].Rows[0]["IEC"].ToString();
                lbl_ImporterName.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();
                Session["ImpEmail"] = ds.Tables[0].Rows[0]["Email"].ToString();
                Session["ImpMobile"] = ds.Tables[0].Rows[0]["ImpMob"].ToString();
                Session["CHAEmail"] = ds.Tables[0].Rows[0]["CHAEmail"].ToString();
                Session["CHAMobile"] = ds.Tables[0].Rows[0]["CHAMob"].ToString();
                lbl_VesselName.Text = ds.Tables[0].Rows[0]["ContNo"].ToString();
                lblImpType.Text = ds.Tables[0].Rows[0]["ImpType"].ToString();

                hdnCustom.Value = ds.Tables[0].Rows[0]["CustomFlag"].ToString();//Added by Asad for BE from Custom (AO_BINDNOCFORM_1)

                if (Convert.ToString(ds.Tables[0].Rows[0]["IsKachaBOE"]) == "Y")
                {
                    lblIsKacha.Text = "Kacha Bill Of Entry";
                    trKBE.Visible = true;
                    trWBOE.Visible = false;

                    if (ds.Tables[12].Rows.Count > 1)
                    {
                        if (Convert.ToString(ds.Tables[12].Rows[ds.Tables[12].Rows.Count-1]["UniId"]) != Convert.ToString(Session["InspOfficerID"]))
                        {
                            //dvkboegrd.Visible = true;
                           // fldKachaBOE.Visible = true;
                            grdKBOEDetails.DataSource = ds.Tables[12];
                            grdKBOEDetails.DataBind();
                            ViewState["KBOEAppId"] = ds.Tables[12].Rows[ds.Tables[12].Rows.Count - 1]["ConsignmentId"];
                            ViewState["KBOENo"] = ds.Tables[12].Rows[ds.Tables[12].Rows.Count - 1]["IGMNO"];
                            ViewState["KBOEDocFile"] = ds.Tables[12].Rows[ds.Tables[12].Rows.Count - 1]["IGMDOC1"];
                            ViewState["KBOEDate"] = ds.Tables[12].Rows[ds.Tables[12].Rows.Count - 1]["IGMDATE"];
                            ViewState["KBOEDocFile1"] = ds.Tables[12].Rows[ds.Tables[12].Rows.Count - 1]["IGMDOC2"];
                        }
                        else
                        {
                            dvlabl.Visible = true;
                            //fldKachaBOE.Visible = true;

                            lblboenotupdat.Text = "IGM Details(Kacha BOE) not updated by CHA/Importer from " + Convert.ToString(ds.Tables[12].Rows[ds.Tables[12].Rows.Count - 1]["CreatedOn"]) + " so you are not able to generate NOC/NCC";
                            btn_Approve.Visible = false;
                            btnVerifyNoc.Visible = false;
                            btn_Reject.Visible = false;
                            btn_Cancel.Visible = false;
                        }
                    }
                    else
                    {
                        dvlabl.Visible = true;
                        //fldKachaBOE.Visible = true;

                        lblboenotupdat.Text = "IGM Details(Kacha BOE) not updated by CHA/Importer so you are not able to generate NOC/NCC";
                        btn_Approve.Visible = false;
                        btnVerifyNoc.Visible = false;
                        btn_Reject.Visible = false;
                        KBOECls.Visible = false;
                    }
                }

                if (Convert.ToString(ds.Tables[0].Rows[0]["IsWithoutBOE"]) == "Y")
                {
                    ViewState["IsWithoutBOE"] = "Y";
                    lblIsKacha.Text = "Without Bill Of Entry";
                   // fldKachaBOE.Visible = true;
                    trKBE.Visible = false;
                    trWBOE.Visible = true;

                    if (ds.Tables[13].Rows.Count > 0)
                    {
                        if (ds.Tables[13].Rows.Count == 1)
                        {
                            //dvkboegrd.Visible = true;
                            //fldKachaBOE.Visible = true;
                            grdWBOEDetails.DataSource = ds.Tables[13];
                            grdWBOEDetails.DataBind();
                            ViewState["KBOEAppId"] = ds.Tables[13].Rows[0]["ConsignmentId"];
                            ViewState["KBOENo"] = ds.Tables[13].Rows[0]["BillOfEntryNo"];
                            ViewState["KBOEDocFile"] = ds.Tables[13].Rows[0]["BOEDocFile"];
                            ViewState["KBOEDate"] = ds.Tables[13].Rows[0]["BillOfEntryDate"];
                        }
                        if (Convert.ToString(ds.Tables[13].Rows[ds.Tables[13].Rows.Count - 1]["UniId"]) != Convert.ToString(Session["InspOfficerID"]))
                        {
                            //dvkboegrd.Visible = true;
                            //fldKachaBOE.Visible = true;
                            grdWBOEDetails.DataSource = ds.Tables[13];
                            grdWBOEDetails.DataBind();
                            ViewState["KBOEAppId"] = ds.Tables[13].Rows[ds.Tables[13].Rows.Count - 1]["ConsignmentId"];
                            ViewState["KBOENo"] = ds.Tables[13].Rows[ds.Tables[13].Rows.Count - 1]["BillOfEntryNo"];
                            ViewState["KBOEDocFile"] = ds.Tables[13].Rows[ds.Tables[13].Rows.Count - 1]["BOEDocFile"];
                            ViewState["KBOEDate"] = ds.Tables[13].Rows[ds.Tables[13].Rows.Count - 1]["BillOfEntryDate"];

                        }
                        else
                        {
                            dvlabl1.Visible = true;

                            lblboenotupdat1.Text = "BOE not updated by CHA/Importer from " + Convert.ToString(ds.Tables[13].Rows[ds.Tables[13].Rows.Count - 1]["CreatedOn"]) + " so you are not able to generate NOC/NCC";
                            btn_Approve.Visible = false;
                            btnVerifyNoc.Visible = false;
                            btn_Reject.Visible = false;
                        }
                        
                     
                    }
                    else
                    {
                        dvlabl1.Visible = true;

                        lblboenotupdat1.Text = "BOE not updated by CHA/Importer so you are not able to generate NOC/NCC";
                        btn_Approve.Visible = false;
                        btnVerifyNoc.Visible = false;
                        btn_Reject.Visible = false;
                        trBoeCls.Visible = false;
                    }
                }
            }

           if (ds.Tables[1].Rows.Count > 0)
           {
               lbl_SamplNos.Text = ds.Tables[1].Rows[0]["SID"].ToString(); 
               
           }
            if (ds.Tables[2].Rows.Count > 0)
            {
                //WithSample.Visible = true;
                //WithOutSample.Visible = false;
                ////lbl_LabName.Text = ds.Tables[2].Rows[0]["LabName"].ToString();
            }
            else
            {
                //WithOutSample.Visible = true;
                //WithSample.Visible = false;
            }
            if (ds.Tables[3].Rows.Count > 0)
                lblDate.Text = ds.Tables[3].Rows[0][0].ToString();
            if (ds.Tables[7].Rows.Count > 0)
            {
                lblInsOfficer.Text = ds.Tables[7].Rows[0]["Name"].ToString();
                lblAppointed.Text = ds.Tables[7].Rows[0]["Date"].ToString();
                lblAppointmentTime.Text = ds.Tables[7].Rows[0]["AppointFromDateTime"].ToString();
                lblAppointmentTimeTo.Text = ds.Tables[7].Rows[0]["AppointToDateTime"].ToString();
                lblNOCStatus.Text = ds.Tables[7].Rows[0]["NOCStatus"].ToString();
                Session["NOCStatus"] = lblNOCStatus.Text;
                
                if (Session["NOCStatus"].ToString() == "TRA")
                {
                  Rdlist.Items[4].Selected = true;
                }
                else if (Session["NOCStatus"].ToString() == "Hold")
                {
                    Rdlist.Items[1].Selected = true;
                }

            }
            else {
                lblInsOfficer.Text = "Not Available";
                lblAppointed.Text = "Not Available";
                lblAppointmentTime.Text = "Not Available";
                lblAppointmentTimeTo.Text = "Not Available";
                //lblApp_Type.Text = "Not Available";
            }
            gvDetails.DataSource = ds.Tables[4];
            gvDetails.DataBind();

            BindVisualInspection(ds.Tables[5]);
            BindSampleResult(ds.Tables[6]);
            BindLabClarification(ds.Tables[10]);
            if (Session["RejRecomm"].ToString() == "N")
            {
                fieldNOC.Visible = true;
                //fieldRejection.Visible = false; 
               if (ds.Tables[8].Rows.Count > 0)//line added by manjur
                {             
                if (ds.Tables[8].Rows[0]["AnyRectDisc"].ToString() == "Y" && ds.Tables[8].Rows[0]["IsDiscFixed"].ToString() == "N")
                {
                    lblDiscList.Text = ds.Tables[8].Rows[0]["RemDisc"].ToString();
                    lblInspName.Text = ds.Tables[8].Rows[0]["InspOfficerName"].ToString();
                    btn_Approve.Text = "Generate NOC Anyway";
                    btnVerifyNoc.Visible = false;
                    tabWarning.Visible = true;
                    HtmlGenericControl body = (HtmlGenericControl)Master.FindControl("MPage");
                    body.Attributes.Add("onload", "blinklink()");
                    body.Attributes.Add("onunload", "stoptimer()");
                }
                else if (ds.Tables[8].Rows[0]["AnyRectDisc"].ToString() == "Y" && ds.Tables[8].Rows[0]["Verified"].ToString() != "Y")
                {
                    lblDiscList.Text = ds.Tables[8].Rows[0]["RemDisc"].ToString();
                    lblInspName.Text = ds.Tables[8].Rows[0]["InspOfficerName"].ToString();
                    btn_Approve.Text = "Generate NOC Anyway";
                    btnVerifyNoc.Visible = true;
                    tabWarning.Visible = true;
                    HtmlGenericControl body = (HtmlGenericControl)Master.FindControl("MPage");
                    body.Attributes.Add("onload", "blinklink()");
                    body.Attributes.Add("onunload", "stoptimer()");
                }

                else if (ds.Tables[8].Rows[0]["AnyRectDisc"].ToString() == "Y" && ds.Tables[8].Rows[0]["Verified"].ToString() == "Y")
                {
                    gridDiscDtls.DataSource = ds.Tables[8];
                    gridDiscDtls.DataBind();
                    tabInspectionDtl.Visible = true;
                }
              }
            }

            else if (Session["RejRecomm"].ToString() == "Y")
            {
                //Fieldset4.Style.Add("height", "100");
                tabResult.Height = "50 px";
                btn_Approve.Visible = false;
                btn_Reject.Text = "Generate Non Conformance Certificate";
                btn_Reject.Width = 250;
                legResult.InnerHtml = "Product Details";
                GV_Result.DataSource = null;
                GV_Result.DataBind();
                Fieldset3.Visible = false;
                tabWarning.Visible = false;
                //fieldRejection.Visible = true;
                fieldNOC.Visible = false;
                tabSampDtl.Visible = true;
                gridSampDtls.DataSource = ds.Tables[9];
                gridSampDtls.DataBind();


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
    /// <summary>
    /// Purpose                     : Approve button click event to approv the NOC
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>
 

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        try
        {
            if (Rdlist.SelectedItem.ToString() == "NOC")
            {
                client.Open();

                client.InsertNOCLOG(Context.Request.ServerVariables["REMOTE_ADDR"].ToString(), Session["InspOfficerID"].ToString(), "Approve", lbl_AppNo.Text, hdnBOE.Value, hdnItem.Value, "APP", txt_Remarks.Text);

                client.Close();
                if (Session["NCCtoNOC"] != null)
                {
                    if (inpFileApproval.Visible == false && txt_Remarks.Text != "")
                    {
                        ProcessNOC("APP");

                        Session.Remove("ImpEmail");
                        Session.Remove("ImpMobile");
                        Session.Remove("CHAEmail");
                        Session.Remove("CHAMobile");

                        Session["ApprvlfileName"] = null;
                        Session["NCCtoNOC"] = null;

                        this.Context.Items["App_ID"] = hdnAppID.Value;
                        this.Context.Items["HS"] = hdnHSCODE.Value;
                        this.Context.Items["BOE"] = hdnBOE.Value;
                        this.Context.Items["Item"] = hdnItem.Value;
                        this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;
                    }
                    else
                    {
                        lblErrlblMessage.Visible = true;

                        //ScriptManager.RegisterStartupScript(this, this.GetType(),"alert","alert('User details saved sucessfully');window.location ='frmDisplayUsers.aspx';",true);
                        lblErrlblMessage.Text = "Remarks and Choose one Generate NOC are mandatory.";
                    }
                }
                else if (Session["NCCtoNOC"] == null)
                {
                    ProcessNOC("APP");

                    Session.Remove("ImpEmail");
                    Session.Remove("ImpMobile");
                    Session.Remove("CHAEmail");
                    Session.Remove("CHAMobile");

                    this.Context.Items["App_ID"] = hdnAppID.Value;
                    this.Context.Items["HS"] = hdnHSCODE.Value;
                    this.Context.Items["BOE"] = hdnBOE.Value;
                    this.Context.Items["Item"] = hdnItem.Value;
                    this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;
                    btn_Submit.Enabled = false;
                    txt_Remarks.Enabled = false;
                    //btnCancel1.Enabled = false;
                    DIV.Visible = true;
                    lbl_Success.Text = "NOC Issued successfully ";
                    //Server.Transfer("NOC_Certificate.aspx", true);
                    //if (Session["App_Type"].ToString() == "3")
                    //{
                    //    DIV.Visible = true;
                    //    Server.Transfer("NOC_Certificate.aspx", true);
                    //}
                    //else if (Session["App_Type"].ToString() == "2")
                    //{
                    //    DIV.Visible = true;
                    //    Server.Transfer("PetNOC_Certificate.aspx", true);
                    //}
                    //else
                    //{
                    //    DIV.Visible = false;
                    //    lbl_Success.Text = "";
                    //    Server.Transfer("FinalNOC_Certificate.aspx", true);
                    //}

                }
            }
            else if (Rdlist.SelectedItem.ToString() == "Reject")
            {
                client.Open();

                client.InsertNOCLOG(Context.Request.ServerVariables["REMOTE_ADDR"].ToString(), Session["InspOfficerID"].ToString(), "REJ", lbl_AppNo.Text, hdnBOE.Value, hdnItem.Value, "REJ", txt_Remarks.Text);

                client.Close();
                if (txt_Remarks.Text != "")
                {
                    ProcessNOC("REJ");

                    Session.Remove("ImpEmail");
                    Session.Remove("ImpMobile");
                    Session.Remove("CHAEmail");
                    Session.Remove("CHAMobile");

                    this.Context.Items["App_ID"] = hdnAppID.Value;
                    this.Context.Items["HS"] = hdnHSCODE.Value;
                    this.Context.Items["BOE"] = hdnBOE.Value;
                    this.Context.Items["Item"] = hdnItem.Value;
                    this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;
                    btn_Submit.Enabled = false;
                    txt_Remarks.Enabled = false;
                   // btnCancel1.Enabled = false;
                    DIV.Visible = true;
                    lbl_Success.Text = "Rejceted - NOC Not Issued";
                    //if (Session["App_Type"].ToString() == "3")
                    //{
                    //    DIV.Visible = true;
                    //    lbl_Success.Text = "Rejcet application successfully ";
                    //}
                    //else
                    //{
                    //    DIV.Visible = true;
                    //    lbl_Success.Text = "Rejcet application successfully ";
                    //}
                }
                else
                {
                    lblErrlblMessage.Visible = true;
                    lblErrlblMessage.Text = "Remarks is mandatory for Non Confirmance Certificate.";
                }
            }
            if (Rdlist.SelectedItem.ToString() == "Out of Scope")
            {
                client.Open();

                client.InsertNOCLOG(Context.Request.ServerVariables["REMOTE_ADDR"].ToString(), Session["InspOfficerID"].ToString(), "Approve", lbl_AppNo.Text, hdnBOE.Value, hdnItem.Value, "OutofScope", txt_Remarks.Text);

                client.Close();
                if (Session["NCCtoNOC"] != null)
                {
                    if (inpFileApproval.Visible == false && txt_Remarks.Text != "")
                    {
                        ProcessNOC("OS");

                        Session.Remove("ImpEmail");
                        Session.Remove("ImpMobile");
                        Session.Remove("CHAEmail");
                        Session.Remove("CHAMobile");

                        Session["ApprvlfileName"] = null;
                        Session["NCCtoNOC"] = null;

                        this.Context.Items["App_ID"] = hdnAppID.Value;
                        this.Context.Items["HS"] = hdnHSCODE.Value;
                        this.Context.Items["BOE"] = hdnBOE.Value;
                        this.Context.Items["Item"] = hdnItem.Value;
                        this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;




                    }
                    else
                    {
                        lblErrlblMessage.Visible = true;

                        //ScriptManager.RegisterStartupScript(this, this.GetType(),"alert","alert('User details saved sucessfully');window.location ='frmDisplayUsers.aspx';",true);
                        lblErrlblMessage.Text = "Remarks and Choose one Generate NOC are mandatory.";
                    }
                }
                else if (Session["NCCtoNOC"] == null)
                {
                    ProcessNOC("OS");

                    Session.Remove("ImpEmail");
                    Session.Remove("ImpMobile");
                    Session.Remove("CHAEmail");
                    Session.Remove("CHAMobile");

                    this.Context.Items["App_ID"] = hdnAppID.Value;
                    this.Context.Items["HS"] = hdnHSCODE.Value;
                    this.Context.Items["BOE"] = hdnBOE.Value;
                    this.Context.Items["Item"] = hdnItem.Value;
                    this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;
                    btn_Submit.Enabled = false;
                    txt_Remarks.Enabled = false;
                   // btnCancel1.Enabled = false;
                    DIV.Visible = true;
                    lbl_Success.Text = "Application Out of Scope ";
                }
            }

            if (Rdlist.SelectedItem.ToString() == "Testing Result Awaited")
            {
                client.Open();

                client.InsertNOCLOG(Context.Request.ServerVariables["REMOTE_ADDR"].ToString(), Session["InspOfficerID"].ToString(), "Approve", lbl_AppNo.Text, hdnBOE.Value, hdnItem.Value, "TRA", txt_Remarks.Text);

                client.Close();
                if (Session["NCCtoNOC"] != null)
                {
                    if (inpFileApproval.Visible == false && txt_Remarks.Text != "")
                    {
                        ProcessNOC("TRA");

                        Session.Remove("ImpEmail");
                        Session.Remove("ImpMobile");
                        Session.Remove("CHAEmail");
                        Session.Remove("CHAMobile");

                        Session["ApprvlfileName"] = null;
                        Session["NCCtoNOC"] = null;

                        this.Context.Items["App_ID"] = hdnAppID.Value;
                        this.Context.Items["HS"] = hdnHSCODE.Value;
                        this.Context.Items["BOE"] = hdnBOE.Value;
                        this.Context.Items["Item"] = hdnItem.Value;
                        this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;
                       


                    }
                    else
                    {
                        lblErrlblMessage.Visible = true;

                        //ScriptManager.RegisterStartupScript(this, this.GetType(),"alert","alert('User details saved sucessfully');window.location ='frmDisplayUsers.aspx';",true);
                        lblErrlblMessage.Text = "Remarks and Choose one Generate NOC are mandatory.";
                    }
                }
                else if (Session["NCCtoNOC"] == null)
                {
                    ProcessNOC("TRA");

                    Session.Remove("ImpEmail");
                    Session.Remove("ImpMobile");
                    Session.Remove("CHAEmail");
                    Session.Remove("CHAMobile");

                    this.Context.Items["App_ID"] = hdnAppID.Value;
                    this.Context.Items["HS"] = hdnHSCODE.Value;
                    this.Context.Items["BOE"] = hdnBOE.Value;
                    this.Context.Items["Item"] = hdnItem.Value;
                    this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;
                    btn_Submit.Enabled = false;
                    txt_Remarks.Enabled = false;
                    //btnCancel1.Enabled = false;
                    DIV.Visible = true;
                    lbl_Success.Text = "Application Testing Result Awaited";
                   

                }
            }

            if (Rdlist.SelectedItem.ToString() == "Withhold")
            {
                client.Open();

                client.InsertNOCLOG(Context.Request.ServerVariables["REMOTE_ADDR"].ToString(), Session["InspOfficerID"].ToString(), "Approve", lbl_AppNo.Text, hdnBOE.Value, hdnItem.Value, "Hold", txt_Remarks.Text);

                client.Close();
                if (Session["NCCtoNOC"] != null)
                {
                    if (inpFileApproval.Visible == false && txt_Remarks.Text != "")
                    {
                        ProcessNOC("Hold");

                        Session.Remove("ImpEmail");
                        Session.Remove("ImpMobile");
                        Session.Remove("CHAEmail");
                        Session.Remove("CHAMobile");

                        Session["ApprvlfileName"] = null;
                        Session["NCCtoNOC"] = null;

                        this.Context.Items["App_ID"] = hdnAppID.Value;
                        this.Context.Items["HS"] = hdnHSCODE.Value;
                        this.Context.Items["BOE"] = hdnBOE.Value;
                        this.Context.Items["Item"] = hdnItem.Value;
                        this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;



                    }
                    else
                    {
                        lblErrlblMessage.Visible = true;

                        //ScriptManager.RegisterStartupScript(this, this.GetType(),"alert","alert('User details saved sucessfully');window.location ='frmDisplayUsers.aspx';",true);
                        lblErrlblMessage.Text = "Remarks and Choose one Generate NOC are mandatory.";
                    }
                }
                else if (Session["NCCtoNOC"] == null)
                {
                    ProcessNOC("Hold");

                    Session.Remove("ImpEmail");
                    Session.Remove("ImpMobile");
                    Session.Remove("CHAEmail");
                    Session.Remove("CHAMobile");

                    this.Context.Items["App_ID"] = hdnAppID.Value;
                    this.Context.Items["HS"] = hdnHSCODE.Value;
                    this.Context.Items["BOE"] = hdnBOE.Value;
                    this.Context.Items["Item"] = hdnItem.Value;
                    this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;
                    btn_Submit.Enabled = false;
                    txt_Remarks.Enabled = false;
                    //btnCancel1.Enabled = false;
                    DIV.Visible = true;
                    lbl_Success.Text = "Application Withold successfully";
                
            }
        }
        }
        catch (Exception ex)
        {

        }
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("issuenoc.aspx");
    }
    /// <summary>
    /// Purpose                     : Approve button click event to Reject the NOC
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>
    protected void btn_Approve_Click(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        try
        {
            client.Open();
            client.InsertNOCLOG(Context.Request.ServerVariables["REMOTE_ADDR"].ToString(), Session["InspOfficerID"].ToString(), "Reject", lbl_AppNo.Text, hdnBOE.Value, hdnItem.Value, "REJ", txt_Remarks.Text);
            client.Close();
            if (txt_Remarks.Text != "")
            {
                ProcessNOC("REJ");

                Session.Remove("ImpEmail");
                Session.Remove("ImpMobile");
                Session.Remove("CHAEmail");
                Session.Remove("CHAMobile");

                this.Context.Items["App_ID"] = hdnAppID.Value;
                this.Context.Items["HS"] = hdnHSCODE.Value;
                this.Context.Items["BOE"] = hdnBOE.Value;
                this.Context.Items["Item"] = hdnItem.Value;
                this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;
                // Response.Redirect("NCC_Certificate.aspx");
                //Server.Transfer("NCC_Certificate.aspx", true);


                
            }
            else
            {
                lblErrlblMessage.Visible = true;
                lblErrlblMessage.Text = "Remarks is mandatory for Non Confirmance Certificate.";
            }
        }
        catch (Exception)
        {

        }
    }
    protected void btn_Reject_Click(object sender, EventArgs e)
    {
    }

    protected void btnVerifyNoc_Click(object sender, EventArgs e)
    {
        divDateMsg.Visible = false;
        btnAssignInsp.Enabled = true;
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        DataSet ds = new DataSet();
        FSSAIProperty myProp = new FSSAIProperty();
        myProp.AOID = Session["InspOfficerID"].ToString();
        myProp.QType = "3";

        try
        {
            Client.Open();
            ds = Client.GetInspector(myProp);
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {

                drpInspector.DataSource = ds.Tables[0];
                drpInspector.DataTextField = "INS";
                drpInspector.DataValueField = "INID";
                drpInspector.DataBind();


            }
            lblDiscDtls.Text = lblDiscList.Text;
            MPE1.Show();
            ViewState["MyValue"] = "0";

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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }



    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        //BindDiscrepanciesStatus();
	//*****************Added by Jitendra as on 10122015**************//
    if (ViewState["MyValue"].ToString() == "1")
        Response.Redirect("LstDiscVer.aspx");
    else
        Response.Redirect("NOC.aspx");

        //******************end**************************************//

    }

    /// <summary>
    /// Purpose                     : Function to used to issue noc.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    void ProcessNOC(string Status)
    {
        int returnValue = 0;

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            string sts;
            if (Status == "APP")
            {
                sts = "APPROVED";
            }
            else
            {
                sts = "REJECTED";
            }

            client.Open();



            if (Session["NCCtoNOC"] != null)
            {
                //client.IssueNCCToNOC(lbl_AppNo.Text, Session["HS"].ToString(), Session["BOE"].ToString(), Status, txt_Remarks.Text, Session["AOID"].ToString(), Session["Item"].ToString(), Session["ApprvlfileName"].ToString());
                client.IssueNCCToNOC(lbl_AppNo.Text, hdnHSCODE.Value, hdnBOE.Value, Status, txt_Remarks.Text, Session["InspOfficerID"].ToString(), hdnItem.Value, Session["ApprvlfileName"].ToString());

            }
            else
            {
                returnValue = client.IssueNOC(lbl_AppNo.Text, hdnHSCODE.Value, hdnBOE.Value, lblDate.Text, Status, txt_Remarks.Text, Session["InspOfficerID"].ToString(), hdnItem.Value, hdnINVOICE_SR_NO.Value);
            }

            client.Close();

            if (returnValue == 1)
            {
                if (hdnCustom.Value == "Y")
                {
                    GetDetails();
                }
                string MailMsg;
                string MobileMsg = "NOC FOR CONSIGNMENT ID <b>" + lbl_AppNo.Text + "</b> FOR PRODUCT <b>" + hdnHSCODE.Value + " " + "[" + ViewState["ItemDesc"].ToString() + "]" + "</b> WITH BILL OF ENTRY ID <b>" + hdnBOE.Value + " HAS BEEN " + sts + " . FOR MORE DETAILS PLEASE LOGIN ON WCCB Import Clearance System.";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";

                MailMsg = MailMsg + "<tr><td colspan=\"2\" align =\"center\" style=\"border-style: solid; font-weight: bold; border-width: 1px; border-color: #000000\"> NOC STATUS " + sts + " FOR FOLLOWING DETAILS. </td></tr>";

                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CONSIGNMENT ID </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + lbl_AppNo.Text + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> PRODUCT </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + hdnHSCODE.Value + " " + "[" + ViewState["ItemDesc"].ToString() + "]" + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> BILL OF ENTRY </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + hdnBOE.Value + " </td></tr>";


                MailMsg = MailMsg + "</table>";

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=http://indialog-pga.commerce.gov.in/wccb/Home.aspx>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                MailMsg = MailMsg + "</font>";


                string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);
                //**************Added by jitendra as on 18.08.2014*******************//
                // System.Threading.Thread t = new System.Threading.Thread(delegate()
                //{
                //  string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);
                // });
                // t.IsBackground = true;
                //t.Start();
                //*************END********************//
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


    /// <summary>
    /// Purpose                     : Function to bind the visual inspection details.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    private void BindVisualInspection(DataTable dt)
    {
        try
        {
            if (dt.Rows.Count > 0)
            {
                //TrVisual.Visible = true;
                //TrVisualVal.Visible = true;
                lbl_ConsignmentID.Text = dt.Rows[0][0].ToString();
                lblSpecialCondition.Text = dt.Rows[0][1].ToString();
                lblSpecialConditionRemark.Text = dt.Rows[0][2].ToString();
                lblDamages.Text = dt.Rows[0][3].ToString();
                lblDamagesRemarks.Text = dt.Rows[0][4].ToString();
                lblLabeling.Text = dt.Rows[0][5].ToString();
                lblLabelingRemarks.Text = dt.Rows[0][6].ToString();
                lblPhysical.Text = dt.Rows[0][7].ToString();
                lblPhysicalRemark.Text = dt.Rows[0][8].ToString();
                lbl_Reason.Text = dt.Rows[0][9].ToString();
            }
            else
            {
                //TrVisual.Visible = false;
                // TrVisualVal.Visible = false;
                lbl_ConsignmentID.Text = "Not Available";
                lblSpecialCondition.Text = "Not Available";
                lblSpecialConditionRemark.Text = "Not Available";
                lblDamages.Text = "Not Available";
                lblDamagesRemarks.Text = "Not Available";
                lblLabeling.Text = "Not Available";
                lblLabelingRemarks.Text = "Not Available";
                lblPhysical.Text = "Not Available";
                lblPhysicalRemark.Text = "Not Available";
                lbl_Reason.Text = "Not Available";
            }
        }
        catch (Exception Ex)
        {
            //ErrMsg = Ex.Message.ToString();
        }
    }
    /// <summary>
    /// Purpose                     : Function to bind the visual Sample Result details.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>
    private void BindSampleResult(DataTable dt)
    {
        try
        {
            if (dt.Rows.Count > 0)
            {
                //TrLab.Visible = true;
                //TrLabVal.Visible = true;
                // lblResult.Visible = false;
                GV_Result.Visible = true;
                GV_Result.DataSource = dt;
                GV_Result.DataBind();
            }
            else
            {
                //TrLab.Visible = false;
                //TrLabVal.Visible = false;
                // lblResult.Visible = true;
                GV_Result.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            //ErrMsg = Ex.Message.ToString();
        }
    }

    protected void GV_Result_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("lnk_Report");
            //**********Added by jitendra as on 18.09.2015*******************************//
            Label lblBrk = (Label)e.Row.FindControl("lblBrk");
             LinkButton lnkPNOC = (LinkButton)e.Row.FindControl("lnkViewPNOC");
            //**********End*******************************//
            //Added by vishwa to invisible approve button

            Label lblLabResult = (Label)e.Row.FindControl("lblTestResult");
            ViewState["LabResult"] = lblLabResult.Text;
            
            if (hdnDocFile.Value != "")
            {
                //by vaseem on 24-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hdnDocFile.Value;
                string myDocURLview = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
                //End

                if (File.Exists(myDocURL))
                {

                    hypDoc.NavigateUrl = myDocURLview;
                }
                else
                {
                    hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }
            if(!string.IsNullOrEmpty(Convert.ToString(ViewState["ViewPNOC"])))
            {
               
                if (ViewState["ViewPNOC"].ToString() == "Y")
                {
                    lnkPNOC.Visible = true;
                    lblBrk.Visible = true;
                }
                else
                {
                    lnkPNOC.Visible = false;
                    lblBrk.Visible = false;
                }
            }
            else
            {
                lnkPNOC.Visible = false;
                lblBrk.Visible = false;
            }

        }
    }

   protected void gridlabClarify_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

           // HiddenField hdnDocFileClar = (HiddenField)e.Row.FindControl("hdnDocFileClar");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("hypViewRpt");

            if (hypDoc.NavigateUrl != "")
            {
                //by vaseem on 24-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hypDoc.NavigateUrl;
                string myDocURLview = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hypDoc.NavigateUrl;
                //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
                //End

                if (File.Exists(myDocURL))
                {

                    hypDoc.NavigateUrl = myDocURLview;
                }
                else
                {
                    hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }

        }
    }


    private void BindDiscrepanciesStatus()
    {

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        DataSet ds = new DataSet();
        FSSAIProperty myProp = new FSSAIProperty();
        myProp.AOID = Session["InspOfficerID"].ToString();
        myProp.ConsignmentID = Session["App_ID"].ToString();
        myProp.QType = "5";
        try
        {
            Client.Open();
            ds = Client.GetDiscrepanciesStatus(myProp);
            Client.Close();

            //if (ds.Tables[0].Rows[0]["AnyRectDisc"].ToString() == "Y")
            //{
            //    lblDiscList.Text = "Discrepancies Available";
            //    //ds.Tables[0].Rows[0]["DiscDetails"].ToString();
            //    lblInspName.Text = ds.Tables[0].Rows[0]["InspOfficerName"].ToString();
            //    btn_Approve.Text = "Generate NOC Anyway";
            //    btnVerifyNoc.Visible = true;
            //    tabWarning.Visible = true;

            //}

            //if (ds.Tables[0].Rows[0]["Verified"].ToString() == "Y")
            //{

            //    Response.Redirect("LstDiscVer.aspx", false);

            //}
            if (Session["RejRecomm"].ToString() == "N")
            {
                fieldNOC.Visible = true;
                //fieldRejection.Visible = false;              

                if (ds.Tables[0].Rows[0]["AnyRectDisc"].ToString() == "Y")
                {
                    lblDiscList.Text = ds.Tables[0].Rows[0]["RemDisc"].ToString();
                    //"Discrepancies Available";
                    //ds.Tables[0].Rows[0]["DiscDetails"].ToString();
                    lblInspName.Text = ds.Tables[0].Rows[0]["InspOfficerName"].ToString();
                    btn_Approve.Text = "Generate NOC Anyway";
                    btnVerifyNoc.Visible = true;
                    tabWarning.Visible = true;
                }

                if (ds.Tables[0].Rows[0]["Verified"].ToString() == "")
                {
                    gridDiscDtls.DataSource = ds.Tables[0];
                    gridDiscDtls.DataBind();
                    tabInspectionDtl.Visible = true;
                }
                else if (ds.Tables[0].Rows[0]["Verified"].ToString() == "Y")
                {

                    Response.Redirect("LstDiscVer.aspx", false);

                }

            }

            else if (Session["RejRecomm"].ToString() == "Y")
            {
                //Fieldset4.Style.Add("height", "100");
                tabResult.Height = "50 px";
                btn_Approve.Visible = false;
                btn_Reject.Text = "Generate Non Conformance Certificate";
                btn_Reject.Width = 250;
                legResult.InnerHtml = "Product Details";
                GV_Result.DataSource = null;
                GV_Result.DataBind();
                Fieldset3.Visible = false;
                tabWarning.Visible = false;
                //fieldRejection.Visible = true;
                fieldNOC.Visible = false;
                tabSampDtl.Visible = true;
                gridSampDtls.DataSource = ds.Tables[9];
                gridSampDtls.DataBind();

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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }


    }
    protected void btnAssignInsp_Click(object sender, EventArgs e)
    {
        if (txtVerificationDt.Text == "")
        {
            //BindDiscrepanciesStatus();
            divDateMsg.InnerHtml = "Verification  Date Required";
            divDateMsg.Visible = true;
            MPE1.Show();
            return;
        }

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        DataSet ds = new DataSet();
        FSSAIProperty myProp = new FSSAIProperty();
        //myProp.AOID = Session["AOID"].ToString();
        myProp.ConsignmentID = Session["App_ID"].ToString();
        myProp.Inspector = drpInspector.SelectedValue;
        myProp.VerifyDate = txtVerificationDt.Text.Trim();
        myProp.VerifyTime = drpTime.SelectedValue;
        myProp.Remark = txtAoRemark.Text.Trim();
        myProp.Discrepancy = lblDiscDtls.Text;

        //*******************Added By Jitendra as on 09122015**************************//

        //myProp.CfsLocation = Session["CFS_NOC"].ToString();
        myProp.CfsLocation = null;

        //*********************End******************************************************//
       
        myProp.CreatedBy = Session["InspOfficerID"].ToString();
        myProp.ItemCodeStr = Session["Item"].ToString(); // Item code added by vishwa

        myProp.QType = "1";
        try
        {
            Client.Open();
            //int rtnVal = 0;
            int rtnVal = Client.InsertVerificationDtls(myProp);
            Client.Close();
            if (rtnVal == 1)
            {
                MPE1.Show();
                divDateMsg.InnerHtml = "You have assigned verification details successfully";
                divDateMsg.Visible = true;
                btnAssignInsp.Enabled = false;
                txtVerificationDt.Text = "";
                ViewState["MyValue"] = "1";
                //ScriptManager.RegisterStartupScript(this, this.GetType(),"alert","alert('User details saved sucessfully');window.location ='frmDisplayUsers.aspx';",true);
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (Session["RejRecomm"].ToString() == null)
        {
            //BindDiscrepanciesStatus();

        }
//************Added by Jitendra as on 09122015*************************//
        else
        {
            if (ViewState["MyValue"].ToString() == "1")
                Response.Redirect("LstDiscVer.aspx");
            else
            Response.Redirect("NOC.aspx");
        }
        
//****************************End******************************************//
    }

    protected void LinkProcess_Click(object sender, EventArgs e)
    {
        //lblSampId,lblLabNm,lblLabCode,lblTestResult
        divSampMsg.Visible = false;
        imgBtnClarification.Style.Add("cursor", "pointer");
        LinkButton lnkClarify = (LinkButton)sender;
        Label SampId = (Label)lnkClarify.FindControl("lblSampId");
        Label LabNm = (Label)lnkClarify.FindControl("lblLabNm");
        Label LabCode = (Label)lnkClarify.FindControl("lblLabCode");
        Label TestResult = (Label)lnkClarify.FindControl("lblTestResult");
        HiddenField LabId = (HiddenField)lnkClarify.FindControl("hdnLabId");
        ViewState["LabId"] = LabId.Value;
        lblSampId.Text = SampId.Text;
        lblLabNm.Text = LabNm.Text;
        lblLabCode.Text = LabCode.Text;
        lblAnalysisResult.Text = TestResult.Text;
        MPEClarification.Show();
    }
    protected void imgBtnClarification_Click(object sender, EventArgs e)
    {
        if (ViewState["Clarification"] != null)
        {
            if (ViewState["Clarification"].ToString() == "Y")
            {
                Response.Redirect("Issuenoc.aspx", false);
            }

        }

    }
    protected void btnSubmitClarify_Click(object sender, EventArgs e)
    {
        if (txtAORmk.Text == "")
        {
            divSampMsg.InnerHtml = "Enter AO Remark";
            divSampMsg.Visible = true;
            divSampMsg.Style.Add("background-color", "red");
            return;

        }
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAIProperty myProp = new FSSAIProperty();
        myProp.QType = "4";
        myProp.LabCode = lblLabCode.Text;
        myProp.LabID = ViewState["LabId"].ToString();
        myProp.SampleID = lblSampId.Text;
        myProp.Remark = txtAORmk.Text;
        try
        {
            Client.Open();
            int rtnVal = Client.SentSampForClarification(myProp);
            Client.Close();
            if (rtnVal == 1)
            {

                MPEClarification.Show();
                divSampMsg.Visible = true;
                txtAORmk.Text = "";
                btnSubmitClarify.Enabled = false;
                ViewState["Clarification"] = "Y";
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }


    }
    protected void btnCancelClarify_Click(object sender, EventArgs e)
    {
        if (ViewState["Clarification"] != null)
        {
            if (ViewState["Clarification"].ToString() == "Y")
            {
                Response.Redirect("Issuenoc.aspx", false);
            }

        }


    }

    protected void BindLabClarification(DataTable dtClarification)
    {

        if (dtClarification.Rows.Count > 0)
        {
            gridlabClarify.DataSource = dtClarification;
            gridlabClarify.DataBind();
            rptsent.Visible = true;
        }
        else
        {
            rptsent.Visible =false;
        }
    }
    //--NCC to NOC
    protected void btnAttachApproval_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        string ApprovalDoc;
        int fileSize;
        try
        {
            if (inpFileApproval.PostedFile.FileName == "")
            {
                ApprovalDoc = "";
                lblErrlblMessage.Visible = true;
                lblErrlblMessage.Text = "Please attach the approval document.";

            }
            else
            {
                fileSize = inpFileApproval.PostedFile.ContentLength;
                if (fileSize > 3145728)
                {
                    lblErrlblMessage.Text = "File size exceeds 3 MB.";
                    return;

                }


                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata/AppDocs");
                
                string fileName = "NCCtoNOCApprvl" + doc_ID + DateTime.Today.ToString("ddMMyyyy") + DateTime.Now.TimeOfDay.Hours.ToString() + DateTime.Now.TimeOfDay.Minutes.ToString() + DateTime.Now.TimeOfDay.Seconds.ToString() + DateTime.Now.TimeOfDay.Milliseconds.ToString() + Path.GetExtension(inpFileApproval.PostedFile.FileName);
                string extn = Path.GetExtension(inpFileApproval.PostedFile.FileName);
                if (extn == ".doc" || extn == ".DOC" || extn == ".docx" || extn == ".DOCX" || extn == ".pdf" || extn == ".PDF" || extn == ".xls" || extn == ".xlsx" || extn == ".XLS" || extn == ".XLSX")
                {
                    //string FilePath = path + "\\" + fileName;

                    //by vaseem on 24-12-2013
                    clsFileUpload.CHA_Doc_Save(inpFileApproval, fileName);
                    //inpFileApproval.PostedFile.SaveAs(path + "\\" + fileName);
                    //End
                    

                    //by vaseem on 24-12-2013
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    //string myDocURL = "../writereaddata/" + fileName;
                    //End

                    Session["ApprvlfileName"] = fileName.ToString();
                    inpFileApproval.Visible = false;
                    btnAttachApproval.Visible = false;
                    hypDocApproval.Visible = true;
                    hypDocApproval.NavigateUrl = myDocURL;
                    lnk_DeleteFile.Visible = true;

                    RequiredFieldValidator11.Visible = false;
                    revd.Visible = false;
                    lblErrlblMessage.Visible = false;

                }
                else
                {
                    lblErrlblMessage.Visible = true;
                    lblErrlblMessage.Text = extn + " File Type is not supported";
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

        string fileName = Session["ApprvlfileName"].ToString();

        //by vaseem on 24-12-2013
        string serverPath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + fileName;
        //string serverPath = "../writereaddata/AppDocs/" + fileName;
        //End

        if (File.Exists(serverPath))
        {
            File.Delete(serverPath);

            inpFileApproval.Visible = true;
            btnAttachApproval.Visible = true;
            hypDocApproval.Visible = false;
            lnk_DeleteFile.Visible = false;

            Session["ApprvlfileName"] = null;

            lblErrlblMessage.Text = "";
            lblErrlblMessage.Visible = false;

        }
        else
        {
            lblErrlblMessage.Visible = true;
            lblErrlblMessage.Text = "File Not found to delete.";
        }

    }

    void CheckAttachFileForApproval()
    {
        if (Session["ApprvlfileName"] != null)
        {
            //by vaseem on 24-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + Session["ApprvlfileName"].ToString();
            //string myDocURL = "../writereaddata/AppDocs/" + Session["ApprvlfileName"].ToString();
            //End
            

            inpFileApproval.Visible = false;
            btnAttachApproval.Visible = false;
            hypDocApproval.Visible = true;
            hypDocApproval.NavigateUrl = myDocURL;
            lnk_DeleteFile.Visible = true;

            RequiredFieldValidator11.Visible = false;
            revd.Visible = false;
            lblErrlblMessage.Visible = false;
        }
    }

    string BindUserDetailsForMailMsg(string Msg, string MobileMsg)
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by Bhanu on OCT 2012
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
            DSUserDetails = client.BindUserDetailsForMailMsg(hdnAppID.Value);
            client.Close();
            string MailSubject = "NOC Application - WCCB Import Clearance System";
            //********************Added By Jitendra as on 13.04.2015**************************//
            IMP_email = bind_IMPEmailID(hdnAppID.Value);
            IMP_email = DSUserDetails.Tables[0].Rows[0]["Email"].ToString() + "," + IMP_email;
            int j = mail.Mail(IMP_email, MailSubject, Msg);
            //int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
            //**********************************End********************************************//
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

    protected void LinkViewParam_Click(object sender, EventArgs e)
    {        
        LinkButton lnkViewParam = (LinkButton)sender;
        Label SampId = (Label)lnkViewParam.FindControl("lblSampId");
        LinkButton linkParam = (LinkButton)lnkViewParam.FindControl("LinkViewParam");
        Session["SampIDforViewParam"] = SampId.Text;
        Response.Redirect("ParameterList.aspx", false);
        //string strJavascript = "<script type='text/javascript'>window.open('ParameterList.aspx','_blank');</script>";
        //Response.Write(strJavascript);        
        //ScriptManager.RegisterStartupScript(linkParam, typeof(LinkButton), "viewparam", "<script type='text/javascript'>window.open('ParameterList.aspx','_blank');</script>", true);
        //strJavascript += txtName.Text + "&Email=" + txtEmail.Text + "','_blank');</script>";
       // Response.Redirect("ParameterList.aspx");
    }
    /// <summary>
    /// by vaseem on 01-01-2014 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnsendForClarification_Click(object sender, EventArgs e)
    {

        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();

            if  (Convert.ToString(ViewState["IsWithoutBOE"]) == "Y")
            {
                client.UpdateBOE_Log(Convert.ToString(ViewState["KBOEAppId"]), ViewState["IECode"].ToString(), Convert.ToString(ViewState["KBOENo"]), Convert.ToString(ViewState["KBOEDocFile"]), Convert.ToString(Session["InspOfficerID"]), Convert.ToString(ViewState["KBOEDate"]), txtRemarkWBOE.Text, Session["hdnSr_Num"].ToString(), "11");
            }
            else
            {
                //client.Insert_BillOfentry_Log(Convert.ToString(ViewState["KBOEAppId"]), Convert.ToString(ViewState["KBOENo"]), Convert.ToString(ViewState["KBOEDocFile"]), Convert.ToString(Session["AOID"]), Convert.ToString(ViewState["KBOEDate"]), txtremarks.Text);
                if (ViewState["KBOEDocFile1"] == null)
                {
                    ViewState["KBOEDocFile1"] = "";
                }
                client.Insert_IGM_Log(hdnAppID.Value, Convert.ToString(ViewState["KBOENo"]), "", "", Convert.ToString(Session["InspOfficerID"]), Convert.ToString(ViewState["KBOEDate"]), txtremarks.Text);
            }
           client.Close();
            Response.Redirect("Issuenoc.aspx");

        }
        catch (Exception ex)
        {
          
	    string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, ex.Message, ssn);
            LGN.Close();

        }
    }
    /// <summary>
    /// vaseem on 18-12-2013
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void grdKBOEDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int index = ((DataTable)grdKBOEDetails.DataSource).Rows.Count-1; 

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDoc");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("lnkview");
            HiddenField hdnDocFile1 = (HiddenField)e.Row.FindControl("hdnDoc1");
            HyperLink hypDoc1 = (HyperLink)e.Row.FindControl("lnkview1");


            if (hdnDocFile.Value != "")
            {

                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hdnDocFile.Value;

                if (File.Exists(mpath))
                {

                    hypDoc.NavigateUrl = myDocURL;
                }
                else
                {
                    hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }

            else
            {
                hypDoc.Visible = false;
            }

            if (e.Row.RowIndex == index)
            {
                Image img = e.Row.FindControl("img") as Image;
                img.Visible = true;
            }
            if (hdnDocFile1.Value != "")
            {

                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile1.Value;
                string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hdnDocFile1.Value;

                if (File.Exists(mpath))
                {

                    hypDoc1.NavigateUrl = myDocURL;
                }
                else
                {
                    hypDoc1.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }
            else
            {
                hypDoc1.Visible = false;
            }
       }
    }

    protected void grdWBOEDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int index = ((DataTable)grdWBOEDetails.DataSource).Rows.Count - 1;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDoc");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("lnkview");

            if (hdnDocFile.Value != "")
            {

                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hdnDocFile.Value;

                if (File.Exists(mpath))
                {

                    hypDoc.NavigateUrl = myDocURL;
                }
                else
                {
                    hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }
            if (e.Row.RowIndex == index)
            {
                Image img = e.Row.FindControl("img") as Image;
                img.Visible = true;
            }
        }
    }

    void GetDetails()
    {
        //App_ID = "ICA20121000005592";// Session["App_ID"].ToString();
        //HS = "08081000";//Session["HS"].ToString();
        //BOE = "0567567";//Session["BOE"].ToString();
        //Item = "1";//Session["Item"].ToString();

        int i = 0;

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
           
            //ds = client.GetNOCStatusForCustomTables(lbl_AppNo.Text, lbl_BOE.Text, lbl_BOEDate.Text,hdnHSCODE.Value, hdnItem.Value, Session["AOID"].ToString());
            ds = client.GetNOCStatusForRLO(lbl_AppNo.Text, lbl_BOE.Text, lbl_BOEDate.Text, hdnHSCODE.Value, hdnItem.Value, Session["InspOfficerID"].ToString());

            //Session["App_ID"].ToString(), Session["HS"].ToString(), Session["BOE"].ToString(), Session["Item"].ToString(),Session["hdnSr_Num"].ToString()

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                StringBuilder str = new StringBuilder();
                dt = ds.Tables[0];
                //string UniqueId = "Error";
                foreach (DataRow dr in dt.Rows)
                {
                    string header = "";
                    if (dr["header"].ToString().Trim() != "")
                    {
                        header = dr["header"].ToString().Trim();
                        string cfs = header.Substring(8, 6);
                        header = header.Substring(0, 8) + "FSSAI" + header.Substring(14, 4) + cfs + header.Substring(23, 12) + "SWCHI02" + header.Substring(42, header.Length - 42);
                    }
                    string[] FileName1 = dr["FileName"].ToString().Split('.');
                    str.Append(header);
                    str.Append("\n");
                    str.Append("<BE_RELORDER>");
                    str.Append("\n");
                    str.Append("F" + (char)29);
                    str.Append(dr["UniqueId"].ToString() + (char)29);
                    str.Append(FileName1[0].ToString() + (char)29);
                    str.Append("FSSAI" + (char)29);
                    str.Append(dr["CHA_Code"].ToString() + (char)29);
                    str.Append(dr["BOE_NO"].ToString() + (char)29);
                    str.Append(dr["BOE_Date"].ToString() + (char)29);
                    str.Append(dr["INVOICE_SR_NO"].ToString() + (char)29);
                    str.Append(dr["ITEM_NO"].ToString() + (char)29);
                    str.Append(dr["PERMIT_NO"].ToString() + (char)29);
                    str.Append(dr["PERMIT_DATE"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_TYPE"].ToString() + (char)29);
                    str.Append(dr["NO_OF_DAYS"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_NO"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_DATE"].ToString() + (char)29);
                    str.Append(dr["NATURE_OF_NON_COMPLIANCE"].ToString() + (char)29);
                    str.Append(dr["RO_OFFICE_CODE_OR_NAME"].ToString());
                    // str.Append(dr["ErrorCode"].ToString());

                    str.Append("\n");
                    str.Append("<END_BE_RELORDER>");
                    str.Append("\n");
                    str.Append(dr["Footer"].ToString());
                    str.Append("\n");

                    //UniqueId = dr["UniqueId"].ToString();

                }

                string AckFileName = "FSSAISWCHI02" + ds.Tables[0].Rows[0]["CHA_CODE"].ToString() + ds.Tables[0].Rows[0]["BOE_DATE"].ToString() + ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString() + ".rlo";

		       // UpdateRLOFileDetail(AckFileName, ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString());//--To update RLO file Name (Asad, 23072015)

                UpdateRLOFileDetail(AckFileName, ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString(), ds.Tables[0].Rows[0]["RODATE"].ToString(), ds.Tables[0].Rows[0]["RELEASE_ORDER_TYPE"].ToString(), ds.Tables[0].Rows[0]["ItemNo_SW"].ToString(), ds.Tables[0].Rows[0]["BOE_NO"].ToString(), ds.Tables[0].Rows[0]["BOEDATE"].ToString(), ds.Tables[0].Rows[0]["RO_OFFICE_CODE_OR_NAME"].ToString());//--To update RLO details (Asad, 23072015)
                //File.WriteAllText("D:\\FSSAI-Applications\\FICS_SingleWindow\\OUTBOUND\\Out_Tmp\\" + AckFileName, str.ToString());

                string RLO_Path = ConfigurationManager.AppSettings["FSSAI_RLO_Path"].ToString();
                File.WriteAllText(RLO_Path + AckFileName, str.ToString());
               
            }
            //}
            client.Close();
        }

        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] != null)
            {
                ssn = Session["USERTYPE"].ToString();
            }
            else
            {
                ssn = "TMO";
            }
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
    //******************Added by jitendra as on 14.04.2015******************************//
    string bind_IMPEmailID(string consignID)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        string Emails = "", IEcode = "";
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
                    if (row["IECODE"].ToString() == lbl_IECode.Text.Trim())
                    {
                        Emails = row["IMP_EMAIL"].ToString();
                        break;
                    }
                    //if (Emails == "")
                    //    Emails = row["IMP_EMAIL"].ToString();
                    //else if (Emails != "")
                    //{
                    //    Emails += "," + row["IMP_EMAIL"].ToString();
                    //}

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

   

    protected void UpdateRLOFileDetail(string Filename, string Rlono, string Rlodate, string Rlotype, string Itemno_sw, string Boe, string Boedate, string Aoid)
    {

        int i = 0;

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            // client.SW_UpdateRLOFileName(Filename, Rlono);
            client.SW_InsertRLODetails(Filename, Rlono, Rlodate, Rlotype, Itemno_sw, Boe, Boedate, Aoid);
            client.Close();
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] != null)
            {
                ssn = Session["USERTYPE"].ToString();
            }
            else
            {
                ssn = "TMO";
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }
    }


    #region Added by jitendra as on 14.09.2015**********************************//
    void GetDetails(string App_ID, string HS, string BOE, string Item)
    {

        INS_PNOCClient client = new INS_PNOCClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindPNOCCerificate(App_ID, HS, BOE, Item);
            client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {

                //ds.Tables[0].Rows[0]["PNOCNo"].ToString();//;
                //ds.Tables[0].Rows[0]["BOE"].ToString();
                //ds.Tables[0].Rows[0]["BOEDt"].ToString();
                //lblCompanyAddess.Text = ds.Tables[0].Rows[0]["COMPANY_NAME"].ToString();
                //lblPortAdd.Text = ds.Tables[1].Rows[0]["AO_Details"].ToString();
                //lblPNOCDate.Text = ds.Tables[0].Rows[0]["PNOCDate"].ToString();
                ViewState["ViewPNOC"] = "Y";
            }

            else
            {
                ViewState["ViewPNOC"] = "N";
                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Key", string.Format("alert('{0}');", "here is some problem in showing P-NOC certificate. Please contact system administrator for the details."), true);
            }
        }

        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] != null)
            {
                ssn = Session["USERTYPE"].ToString();
            }
            else
            {
                ssn = "TMO";
            }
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
    protected void lnkViewPNOC_Click(object sender, EventArgs e)
    {

        this.Context.Items["App_ID"] = hdnAppID.Value;
        this.Context.Items["HS"] = hdnHSCODE.Value;
        this.Context.Items["BOE"] = hdnBOE.Value;
        this.Context.Items["Item"] = hdnItem.Value;

        Server.Transfer("PNOC_Certificate.aspx", true);

    }
    #endregion



    protected void btnCancel_Click1(object sender, EventArgs e)
    {
        Response.Redirect("Issuenoc.aspx");
    }

    protected void Rejected()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        try
        {
            client.Open();
            client.InsertNOCLOG(Context.Request.ServerVariables["REMOTE_ADDR"].ToString(), Session["InspOfficerID"].ToString(), "Reject", lbl_AppNo.Text, hdnBOE.Value, hdnItem.Value, "REJ", txt_Remarks.Text);
            client.Close();
            if (txt_Remarks.Text != "")
            {
                ProcessNOC("REJ");

                Session.Remove("ImpEmail");
                Session.Remove("ImpMobile");
                Session.Remove("CHAEmail");
                Session.Remove("CHAMobile");

                this.Context.Items["App_ID"] = hdnAppID.Value;
                this.Context.Items["HS"] = hdnHSCODE.Value;
                this.Context.Items["BOE"] = hdnBOE.Value;
                this.Context.Items["Item"] = hdnItem.Value;
                this.Context.Items["hdnSr_Num"] = hdnItemSrNo.Value;
                // Response.Redirect("NCC_Certificate.aspx");
              //  Server.Transfer("NCC_Certificate.aspx", true);



            }
            else
            {
                lblErrlblMessage.Visible = true;
                lblErrlblMessage.Text = "Remarks is mandatory for Non Confirmance Certificate.";
            }
        }
        catch (Exception)
        {

        }
    }
}
