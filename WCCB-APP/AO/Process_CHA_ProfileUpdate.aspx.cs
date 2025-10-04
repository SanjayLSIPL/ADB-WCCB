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
using System.Text.RegularExpressions;
using System.IO;
using System.Collections.Generic;
using CHA;
using System.Text;
using System.Globalization;
using FSSAI_ImportLogin;
using System.Runtime.InteropServices;
using FSSAI_ImportLogin;
using FSSAI_Officer;

public partial class AO_Process_CHA_ProfileUpdate : System.Web.UI.Page
{
    HiddenField DocID = new HiddenField();
    HiddenField hdnValue = new HiddenField();
    private Random random = new Random();
    //URLRandomNumber randomnumber = new URLRandomNumber();
    DataTable dtAOPerson;
    DataTable dtPortAuth;
  
    DataTable dtLogin = new DataTable();
    DataTable dt = new DataTable();
    DataTable DataTableLogin;
    string Port = "", PortID = "",ErrMsg = "";
    string PortValue = "", PortValue1 = "";
    string PortData = "", PortDataValue = "";
    DataTable dtPort;
    DataTable DataTablePort;
    DataSet ds;
    string CHALicNo = "", UserID = "", Password = "", CHAName = "", UserType = "";
    string CHA_LicenceNo, AOID;
    int ChangePortID = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            if (Session["AOID"] == null)
            {
                Response.Redirect("~/AOLogin.aspx");
            }
            else
            {
                CHA_LicenceNo = Session["CHA_LicenceNo"].ToString();
                AOID = Session["AOID"].ToString();
                if (!IsPostBack)
                {
                    txtPass.Value = GetPassword();
                    ViewState["AuthPerID"] = "0";
                    ViewState["ChangePortID"] = "0";
                    ViewState["EDITINFOID"] = "5";
                    //Added By Jitendra as on 22.07.2014**********************//
                    Bind_port();
                    HideControls();
                    BindCHA_ProfileUpdateDetails(Session["CHA_LicenceNo"].ToString(), Session["CHA_id"].ToString());
                    // BindApplication();

                    //*********END********************************************//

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

    //************ADDED BY JITENDRA AS ON 22.07.2014**************************//

    void BindCHA_ProfileUpdateDetails(string License,string id)
    {
        /// <summary>
        /// Purpose                     : To get the details for update the cha profile.
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2014
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By jitendra on July 2016.
       /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            Client.Open();
            DataSet ds = Client.CHAProfileUpdateForApprovalRejection(License, id);
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblChaLicense.Text = ds.Tables[0].Rows[0]["CHA_LicenceNo"].ToString();
                lblCompyName.Text = ds.Tables[0].Rows[0]["ComapnyName"].ToString();
                lblCompyName1.Text = ds.Tables[0].Rows[0]["ComapnyName"].ToString();
                lblEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                lblMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                lblValidDate.Text = ds.Tables[0].Rows[0]["ValidUpto"].ToString();
                lblIssueDate.Text = ds.Tables[0].Rows[0]["DateofIssue"].ToString();
                lblChaAdd1.Text = ds.Tables[0].Rows[0]["CHAAddress"].ToString();
                lblCityName.Text = ds.Tables[0].Rows[0]["city"].ToString();
                lblState.Text = ds.Tables[0].Rows[0]["State_Name"].ToString();
                hdnIssuedLocation.Value = ds.Tables[0].Rows[0]["IssueLocation"].ToString();
                hdnportId.Value = ds.Tables[0].Rows[0]["Portid"].ToString();
                hdnLicenseCopy.Value = ds.Tables[0].Rows[0]["UploadLicencee"].ToString();
                lblPinCode.Text = ds.Tables[0].Rows[0]["PIN"].ToString();
                lblRemarks.Text = ds.Tables[0].Rows[0]["CHARemarks"].ToString();
                Session["EmailTo"] = ds.Tables[0].Rows[0]["Email"].ToString();
                Session["Mobile"] = ds.Tables[0].Rows[0]["Mobile"].ToString();

               // Session["Port_Master"] = ds.Tables[1];
                Session["Active_Master"] = ds.Tables[2];
                for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                {
                    string data = ds.Tables[2].Rows[i]["port_name"].ToString();
                    string PortID = ds.Tables[2].Rows[i]["Portid"].ToString();
                    // chkPort.SelectedValue = data;
                   ListItem currentCheckBox = chkPort.Items.FindByText(data);
                    if (currentCheckBox != null)
                    {
                        currentCheckBox.Selected = true;
                    }
                    if (PortID == hdnportId.Value)
                    {
                        chkPort.Items.FindByText(data).Enabled = false;
                    }
                }
                if ((ds.Tables[0].Rows[0]["UploadLicencee"].ToString() == "") || (ds.Tables[0].Rows[0]["UploadLicencee"] == DBNull.Value))
                {
                    lblNotAvailable.Visible = true;
                    HypView.Visible = false;
                }
                else
                {

                    lblNotAvailable.Visible = false;
                    HypView.Visible = true;

                    string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + ds.Tables[0].Rows[0]["UploadLicencee"].ToString();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[0]["UploadLicencee"].ToString();
                   if (File.Exists(mpath))
                    {

                        HypView.NavigateUrl = myDocURL;
                    }
                    else
                    {
                        HypView.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                    }
                }
                if ((ds.Tables[0].Rows[0]["SupportingDOC1"].ToString() == "") || (ds.Tables[0].Rows[0]["SupportingDOC1"] == DBNull.Value))
                {
                    lblDOC1.Visible = true;
                    HypViewAdd1.Visible = false;
                }
                else
                {

                    lblDOC1.Visible = false;
                    HypViewAdd1.Visible = true;

                    string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + ds.Tables[0].Rows[0]["SupportingDOC1"].ToString();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[0]["SupportingDOC1"].ToString();
                    if (File.Exists(mpath))
                    {

                        HypViewAdd1.NavigateUrl = myDocURL;
                    }
                    else
                    {
                        HypViewAdd1.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                    }
                }
                if ((ds.Tables[0].Rows[0]["SupportingDOC2"].ToString() == "") || (ds.Tables[0].Rows[0]["SupportingDOC2"] == DBNull.Value))
                {
                    lblDOC2.Visible = true;
                    HypViewAdd2.Visible = false;
                }
                else
                {

                    lblDOC2.Visible = false;
                    HypViewAdd2.Visible = true;

                    string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + ds.Tables[0].Rows[0]["SupportingDOC2"].ToString();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[0]["SupportingDOC2"].ToString();
                    if (File.Exists(mpath))
                    {

                        HypViewAdd2.NavigateUrl = myDocURL;
                    }
                    else
                    {
                        HypViewAdd2.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                    }
                }
                if (ds.Tables[1].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                       
                        if (ds.Tables[1].Rows[i]["EDITINFOID"].ToString() == "1")
                        {
                            trRegDetails.Visible = true;
                            trCHAliceValidty.Visible = true;
                            trCHALicense.Visible = true;
                            ViewState["EDITINFOID"] = ds.Tables[1].Rows[i]["EDITINFOID"].ToString();
                        }
                        if (ds.Tables[1].Rows[i]["EDITINFOID"].ToString() == "2")
                        {
                            trBDetails.Visible = true;
                            trCHAAdd1.Visible = true;
                            trCHAAdd2.Visible = true;
                            trChaName.Visible = true;
                            ViewState["EDITINFOID"] = ds.Tables[1].Rows[i]["EDITINFOID"].ToString();
                        }
                        if (ds.Tables[1].Rows[i]["EDITINFOID"].ToString() == "3")
                        {
                            trBDetails.Visible = true;
                            trChaRegAdd.Visible = true;
                            trChaRegState.Visible = true;
                            trCHAAdd1.Visible = true;
                            trCHAAdd2.Visible = true;
                            ViewState["EDITINFOID"] = ds.Tables[1].Rows[i]["EDITINFOID"].ToString();
                        }
                        if (ds.Tables[1].Rows[i]["EDITINFOID"].ToString() == "4")
                        {
                            ViewState["AuthPerID"] = ds.Tables[1].Rows[i]["EDITINFOID"].ToString();
                            trAuthPerDetails.Visible = true;
                            trAlreadyAddedAuth.Visible = true;
                            BindApplication();
                            ViewState["EDITINFOID"] = ds.Tables[1].Rows[i]["EDITINFOID"].ToString();
                           

                        }
                        if (ds.Tables[1].Rows[i]["EDITINFOID"].ToString() == "5")
                        {
                            TR_PORT.Visible = true;
                            ViewState["ChangePortID"] =ds.Tables[1].Rows[i]["EDITINFOID"].ToString();
                        }
                    }
                    trSubmit.Visible = true;
                    trRemarks.Visible = true;
                }
                else
                { trSubmit.Visible = false; trRemarks.Visible = false; }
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

    //END

    //************ADDED BY JITENDRA AS ON 22.07.2014**************************//
    void HideControls()
    {
        trAuthPerDetails.Visible = false;
        trChaMobile.Visible = false;
        trChaEmail.Visible = false;
        trChaRegState.Visible = false;
        trChaRegAdd.Visible = false;
        trChaName.Visible = false;
        trBDetails.Visible = false;
        trCHAAdd2.Visible = false;
        trCHAAdd1.Visible = false;
        trCHAPhoto.Visible = false;
        trCHALicense.Visible = false;
        trCHAliceValidty.Visible = false;
       
        trRegDetails.Visible = false;
        trSubmit.Visible = false;
        trRemarks.Visible = false;
        trAlreadyAddedAuth.Visible = false;
        TR_PORT.Visible = false;
    }
    //***********************************END*************************************//


 
  
 
 

    void BindApplication()
    {
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.BindAuthPerson(Session["CHA_LicenceNo"].ToString());
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                    GVAuthorizedPersons.DataSource = ds.Tables[0];
                    GVAuthorizedPersons.DataBind();
                    trAlreadyAddedAuth.Visible = true;
                    dt = ds.Tables[0];
                   // dt.Rows.Add(lblCompyName.Text, lblChaLicense.Text, "", "", "", "");

                    Session["Data"] = dt;
            }
            else
            {
                trAlreadyAddedAuth.Visible = false;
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


    /// <summary>
    /// Purpose                     : The btnApprove_Click event to approv the CHA after check the valid CHA license.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    protected void btnApprove_Click(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (ProcessApplication("A") != 0)
            {
                if (ViewState["AuthPerID"].ToString() == "4")
                {
                    UpdateLoginDetails();
                }
                string Subject = "Profile Update Request- FSSAI Food Import Clearance System";
                StringBuilder str = new StringBuilder();
                StringBuilder MailMsg = new StringBuilder();
                MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                MailMsg.AppendFormat("Dear " + lblCompyName.Text);
                MailMsg.AppendFormat("<br/>Your profile has been updated successfully, <br/> please login on FICS for more details.<br/><br/> ");
               if( ViewState["AuthPerID"].ToString() == "4")
               {
                MailMsg.AppendFormat("<table align=center width=100% cellpadding=1 cellspacing=1  border=thin border-color=#000000>");
                foreach (DataRow r in DataTableLogin.Rows)
                {
                    MailMsg.AppendFormat("<tr>");
                    MailMsg.AppendFormat("<td>Name : " + r["Name"].ToString() + "</td><td> User ID : " + r["UserID"].ToString() + "</td><td> Password : " + txtPass.Value + "</td><td>UserType : " + r["Type"].ToString() + "</td>");
                    MailMsg.AppendFormat("</tr>");
                }
                MailMsg.AppendFormat("</table>");
               }
                MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ");
                // string SMS = MailMsg.ToString();
                MailMsg.AppendFormat("<br/>-----------------------");
                MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
                MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
                MailMsg.AppendFormat("</font>");

                SendMail objMail = new SendMail();
                if (Session["EmailTo"].ToString() != "")
                {
                    objMail.Mail(Session["EmailTo"].ToString(), Subject, MailMsg.ToString());
                    //objMail.Mail(Session["AO_Email"].ToString(), Subject, MailMsg.ToString());

                    //**************Added by jitendra as on 16.08.2014*******************//
                    //System.Threading.Thread t = new System.Threading.Thread(delegate()
                    //{
                       // objMail.Mail(Session["EmailTo"].ToString(), Subject, MailMsg.ToString());
                   // });
                    //t.IsBackground = true;
                    //t.Start();
                    //*************END********************//

                    Context.Items.Add("Msg", "A");
                    Session["Cha_UID"] = lblChaLicense.Text;
                    Session["Cha_STS"] = "A";
                    Session["EmailConfirm"] = "Y";
                    


                    SC_DIV.Visible = true;
                    //Added by jitendra as on 07-Mar-2014
                    lbl_Success.Text = "CHA Profile Updated successfully !!";

                    btnApprove.Visible = false;
                    BtReject.Visible = false;
                    //
                }
                else
                {
                    Context.Items.Add("Msg", "A");
                    Session["Cha_UID"] = lblChaLicense.Text;
                    Session["Cha_STS"] = "A";
                    Session["EmailConfirm"] = "N";
               
                    Response.Redirect("rejappmsg.aspx");
                }


            }
        }

        catch (Exception Ex)
        {
            lblErrMsg.Visible = true;
            lblErrMsg.Text = Ex.Message.ToString();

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


    int ProcessApplication(string Status)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        int i = 0;

        try
        {
            client.Open();
            FSSAIProperty objFSSAI = new FSSAIProperty();
            //string AppNo = Request.QueryString["applno"].ToString();
            if (ViewState["ChangePortID"].ToString() == "5")
            {
                        objFSSAI.CHALicNo = lblChaLicense.Text;
                        objFSSAI.ApprovedBy = AOID;
                        objFSSAI.ApprovedStatus = Status;
                        objFSSAI.ChangeRequestID = Session["CHA_id"].ToString();
                        objFSSAI.Remarks = txtRemark.Text;
                        i = client.ApproveRejectCHA_Prot(objFSSAI);
             }

            if (ViewState["EDITINFOID"].ToString() != "5")
            {
                objFSSAI.CHALicNo = lblChaLicense.Text;
                objFSSAI.ApprovedBy = AOID;
                objFSSAI.ApprovedStatus = Status;
                objFSSAI.Remarks = txtRemark.Text;
                objFSSAI.CHACompany = lblCompyName1.Text;
                objFSSAI.DateofIssue = lblIssueDate.Text;
                objFSSAI.ValidUpto = lblValidDate.Text;
                objFSSAI.DocsUpload = hdnLicenseCopy.Value;
                objFSSAI.CHAAdd1 = lblChaAdd1.Text;
                objFSSAI.City = lblCityName.Text;
                objFSSAI.State = lblState.Text;
                objFSSAI.PIN = lblPinCode.Text;
                objFSSAI.ChangeRequestID = Session["CHA_id"].ToString();
                i = client.ApproveRejectCHA_ProfileUpdate(objFSSAI);
                
            }
            client.Close();
            return i;


        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return i = 0;

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected void BtReject_Click(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        if (txtRemark.Text.Length == 0)
        {
            ER.Visible = true;
            lbl_ER.Visible = true;
            lbl_ER.Text = "Please enter reason for rejection";
        }
        else
        {
            try
            {
                if (ProcessApplication("R") != 0)
                {
                    string Subject = "Profile Update Request Application - FSSAI Food Import Clearance System";
                    StringBuilder str = new StringBuilder();
                    StringBuilder MailMsg = new StringBuilder();
                    MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                    MailMsg.AppendFormat("Dear " + lblCompyName.Text);
                    MailMsg.AppendFormat("<br/>Your request for profile update with FICS has been Rejected. Due to following reason. <br/> ");
                    MailMsg.AppendFormat("<br/>" + txtRemark.Text + " <br/> <br/> ");
                    MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ");
                    MailMsg.AppendFormat("<br/>-----------------------");
                    MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
                    MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
                    MailMsg.AppendFormat("</font>");

                    SendMail objMail = new SendMail();
                    if (Session["EmailTo"].ToString() != "")
                    {
                        objMail.Mail(Session["EmailTo"].ToString(), Subject, MailMsg.ToString());
                        //objMail.Mail(Session["AO_Email"].ToString(), Subject, MailMsg.ToString());
                        Context.Items.Add("Msg", "R");
                        Session["Cha_UID"] = lblChaLicense.Text;
                        Session["Cha_STS"] = "R";
                        Session["EmailConfirm"] = "Y";
              
                        SC_DIV.Visible = true;
                        lbl_Success.Text = "CHA Profile Update Request has been Rejected.";
                        //Response.Redirect("rejappmsg.aspx");
                    }
                    //else
                    //{
                    //    Context.Items.Add("Msg", "R");
                    //    Session["Cha_UID"] = lblChaLicense.Text;
                    //    Session["Cha_STS"] = "R";
                    //    Session["EmailConfirm"] = "N";

                    //    Response.Redirect("rejappmsg.aspx");
                    //}
                }
            }

            catch (Exception Ex)
            {
                lblErrMsg.Visible = true;
                lblErrMsg.Text = Ex.Message.ToString();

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
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
       Response.Redirect("CHA_ProfileChange.aspx");
    }
    void Bind_port()
    {
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.Bind_Port_Active();
            chkPort.DataSource = ds;
            chkPort.DataValueField = "port_id";
            chkPort.DataTextField = "port_name";
            chkPort.DataBind();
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
            // ds.Dispose();

        }
    }
    /// <summary>
    /// Purpose                     : The function to Update Login Details.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    void UpdateLoginDetails()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            GetTable();

            client.Open();
            FSSAIProperty objFSSAI = new FSSAIProperty();
            DataTable dtDataLog = (DataTable)Session["Data"];
            DataTableLogin = (DataTable)Session["Login"];

            if (DataTableLogin.Rows[0]["ID"].ToString().Length == 0)
            {
                DataTableLogin.Rows.RemoveAt(0);
            }
            // string AppNo = Request.QueryString["applno"].ToString();
            //Session["CHA_LicenceNo"].ToString();
            for (int j = dtDataLog.Rows.Count - 1; j >= 0; j--)
            {
                string Password = fssai.Value;
                Password = Password.Substring(8, 32).ToString().Replace("'", "''");
                if (dtDataLog.Rows[j][2].ToString().Trim() == "")
                {
                    CHAName = dtDataLog.Rows[j]["CHA_AuthPerson"].ToString();
                    CHALicNo = CHA_LicenceNo;
                    UserID = CHA_LicenceNo;
                    Password = Password.ToString();
                    DataTableLogin.Rows.Add(CHAName.ToString(), CHALicNo.ToString(), UserID.ToString(), Password.ToString(), P1.Value, J1.Value, "CHA", txtPass.Value);
                }
                else
                {
                    CHAName = dtDataLog.Rows[j]["CHA_AuthPerson"].ToString();
                    CHALicNo = dtDataLog.Rows[j]["CHA_AuthID"].ToString();
                    UserID = dtDataLog.Rows[j]["CHA_AuthID"].ToString();
                    Password = Password.ToString();
                    DataTableLogin.Rows.Add(CHAName.ToString(), CHALicNo.ToString(), UserID.ToString(), Password.ToString(), P1.Value, J1.Value, "Authorized Person", txtPass.Value);
                }
            }

            DataSet dsLog = null;
            dsLog = new DataSet();
            dsLog.Tables.Add(DataTableLogin.Copy());
            string XmlLogin = dsLog.GetXml();
            Session["User"] = DataTableLogin;
            objFSSAI.XMLLogin = XmlLogin.ToString();
            objFSSAI.CHALicNo = CHA_LicenceNo;
            int i = client.UpdateCHA_AuthLoginDetails(objFSSAI);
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



    void GetTable()
    {
        try
        {
            if (Session["Login"] != null)
            {
                Session.Remove("Login");
            }

            dtLogin = new DataTable("Login");

            DataColumn Name = new DataColumn("Name", typeof(string));
            dtLogin.Columns.Add(Name);

            DataColumn ID = new DataColumn("ID", typeof(string));
            dtLogin.Columns.Add(ID);

            DataColumn UserID = new DataColumn("UserID", typeof(string));
            dtLogin.Columns.Add(UserID);

            DataColumn Password = new DataColumn("Password", typeof(string));
            dtLogin.Columns.Add(Password);

            DataColumn SecQuestion = new DataColumn("SecQuestion", typeof(string));
            dtLogin.Columns.Add(SecQuestion);

            DataColumn SecAnswer = new DataColumn("SecAnswer", typeof(string));
            dtLogin.Columns.Add(SecAnswer);

            DataColumn Type = new DataColumn("Type", typeof(string));
            dtLogin.Columns.Add(Type);

            DataColumn PasswordOrg = new DataColumn("PasswordOrg", typeof(string));
            dtLogin.Columns.Add(PasswordOrg);

            Session["Login"] = dtLogin;
            dtLogin.Rows.Add("", "", "", "", "", "");

        }
        catch (Exception Ex)
        {
            ErrMsg = Ex.Message.ToString();
        }
    }

    public string GetPassword()
    {
        StringBuilder builder = new StringBuilder();
        builder.Append(RandomString(4, true));
        builder.Append(RandomNumber(1000, 9999));
        builder.Append(RandomString(2, false));
        return builder.ToString();
    }
    private int RandomNumber(int min, int max)
    {
        Random random = new Random();
        return random.Next(min, max);
    }
    private string RandomString(int size, bool lowerCase)
    {
        StringBuilder builder = new StringBuilder();
        Random random = new Random();
        char ch;
        for (int i = 0; i < size; i++)
        {
            ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
            builder.Append(ch);
        }
        if (lowerCase)
            return builder.ToString().ToLower();
        return builder.ToString();
    }
}
