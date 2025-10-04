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

public partial class CHA_CHALicenseRenewal : System.Web.UI.Page
{
    HiddenField DocID = new HiddenField();
    HiddenField hdnValue = new HiddenField();
    private Random random = new Random();
    //URLRandomNumber randomnumber = new URLRandomNumber();
    DataTable dtAOPerson;
    DataTable dtPortAuth;

    string Port = "", PortID = "";
    string PortValue = "", PortValue1 = "";
    string PortData = "", PortDataValue = "";
    DataTable dtPort;
    DataTable DataTablePort;
    DataSet ds;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        Page.MaintainScrollPositionOnPostBack = false;
        lblChaLicenseMsg.Visible = false;
        txtChaLicense.Text = Session["LicenseNo"].ToString();
        if (!IsPostBack)
        {
            dvmain.Visible = true; // Added  by jitendra as on 06-Mar-2014
            if (Session["myAOPersonsdata"] != null)
            {
                Session["myAOPersonsdata"] = null;
            }
            if (Session["CHA_Port_Auth"] != null)
            {
                Session["CHA_Port_Auth"] = null;
            }
             BindStates();
             Bind_port();
           // BindPorts();

         
            //Added By Jitendra as on 22.07.2014**********************//
            HideControls();
            CheckCHALicenceValidity(Session["LicenseNo"].ToString());
            BindEdiInfo();
            chklst.SelectedValue = "1";
            ShowHideControls();
           
            //*********END********************************************//
            //lblCHARepresentative.Visible = false;
           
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
        if (!string.IsNullOrEmpty(Convert.ToString(Session["AlertVisible"])))
        {
            if (Session["AlertVisible"].ToString() == "Y")
            {
                DivLicEXPAlert.Visible = true;
                dvmain.Visible = false;
            }
            else
            {
                DivLicEXPAlert.Visible = false;
                CheckCHAProfileUpdateRequest(Session["LicenseNo"].ToString());
            }

        }

        // check_btn();
    }

   
    private string GenerateRandomCode()
    {
        /// <summary>
        /// Purpose                     : This function is used to generate the Random code.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        string s = "";
        for (int i = 0; i < 6; i++)
            s = String.Concat(s, this.random.Next(10).ToString());
        return s;
    }
    void BindStates()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the states.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {

            client.Open();
            DataSet ds = client.BindStates();
            ddlState.DataSource = ds;
            ddlState.DataTextField = "Name";
            ddlState.DataValueField = "Code";
            ddlState.DataBind();
            ddlState.Items.Insert(0, new ListItem("-Select-", "0"));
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
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred              while loading States.Error Code : C708')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    

    protected void btnAOpersonAdd_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This event is used for add the cha authorized person details. is used to bind the states.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            TextBox txtAOName = (TextBox)GVAuthorizedPersons.FooterRow.FindControl("txtName1");
            TextBox txtAODesignation = (TextBox)GVAuthorizedPersons.FooterRow.FindControl("txtAoDesignation1");
            TextBox txtAOEmail = (TextBox)GVAuthorizedPersons.FooterRow.FindControl("txtEmail1");
            TextBox txtAOMobile = (TextBox)GVAuthorizedPersons.FooterRow.FindControl("txtMobile1");
            TextBox txtAOCity = (TextBox)GVAuthorizedPersons.FooterRow.FindControl("txtCity1");
            ListBox lstPort = (ListBox)GVAuthorizedPersons.FooterRow.FindControl("LstPort1");

            DataTable DataTableAOPerson = (DataTable)Session["myAOPersonsdata"];
            DataTable DataTablePortAuth = (DataTable)Session["CHA_Port_Auth"];
            //*******************Check Duplicate Authorized Person*****************************************/
            if (GVAuthorizedPersons.Rows.Count > 0)
            {

                foreach (GridViewRow row in GVAuthorizedPersons.Rows)
                {
                    Label lblName = (Label)row.FindControl("lblName");
                    Label lblDesignamtion = (Label)row.FindControl("lblDesignamtion");
                    Label lblEmail = (Label)row.FindControl("lblEmail");
                    Label lblPhone = (Label)row.FindControl("lblPhone");
                    Label lblCity = (Label)row.FindControl("lblCity");
                    Label lblPort = (Label)row.FindControl("lblPort");
                    if (lblName.Text.Trim() == txtAOName.Text.Trim() && lblDesignamtion.Text.Trim() == txtAODesignation.Text.Trim() && lblEmail.Text.Trim() == txtAOEmail.Text.Trim() && lblPhone.Text.Trim() == txtAOMobile.Text.Trim() && lblCity.Text.Trim() == txtAOCity.Text.Trim() && lstPort.SelectedItem.Text.Trim() == lblPort.Text.Trim())
                    {
                        Div3.Visible = true;
                        return;
                    }
                    else
                    {
                        Div3.Visible = false;
                    }

                }
            }
            //**********************************************************************************************//
            if (DataTablePortAuth.Rows[0]["CHA_AuthID"].ToString().Length == 0)
            {
                DataTablePortAuth.Rows.RemoveAt(0);
            }

            if (DataTableAOPerson.Rows[0]["CHA_AuthPerson"].ToString().Length == 0)
            {
                DataTableAOPerson.Rows.RemoveAt(0);
            }
            string Cha_licenceNo = txtChaLicense.Text.ToString();
            string random_auth = GenerateRandomCodeForAuth();

            string Cha_AuthID = txtChaLicense.Text.ToString() + "_" + random_auth;

            foreach (ListItem Li in lstPort.Items)
            {
                if (Li.Selected)
                {
                    PortID = PortID + Li.Text + ",";
                    PortValue1 = PortValue1 + Li.Value + ",";
                    DataTablePortAuth.Rows.Add(Cha_licenceNo, Cha_AuthID, Li.Text.ToString().Trim(), Li.Value.ToString().Trim());
                   
                }
            }

            Port = PortID.ToString().Trim().Substring(0, (PortID.Length) - 1);
            PortValue = PortValue1.ToString().Trim().Substring(0, (PortValue1.Length) - 1);

            DataTableAOPerson.Rows.Add(Cha_licenceNo, Cha_AuthID, txtAOName.Text, txtAODesignation.Text, txtAOEmail.Text, txtAOMobile.Text, txtAOCity.Text, Port.ToString(), PortValue.ToString());

            if (DataTableAOPerson.Rows.Count > 0)
            {
                GVAuthorizedPersons.DataSource = DataTableAOPerson;
                GVAuthorizedPersons.DataBind();
                txtAOName.Focus();
                Session["myAOPersonsdata"] = DataTableAOPerson;
                ER3.Visible = false;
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
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : Last action was not completed, Error Code : C710')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    bool CheckToCHAData()
    {
        bool iecodeexist = false;
        CHAClient client = new CHAClient();
        client.Open();
        iecodeexist = client.GetCHALicenseExist(txtChaLicense.Text.ToString());
        client.Close();
        return iecodeexist;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This event is used to update the cha license renewal.
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2014
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        ER3.Visible = false;
        ER1.Visible = false;
        ER2.Visible = false;
        ER4.Visible = false;
        txtChaLicense.Text =lblChaLicense.Text;
        if (txtChaLicense.Text == "")
        {
            return;
        }
        
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            ER1.Visible = false;
            lbl_ER1.Text = "";
            string myChaLicense = txtChaLicense.Text.ToString();
        
            ER1.Visible = false;
            lbl_ER1.Text = "";
            if (ValidateForm() == true)
            {
            if (!string.IsNullOrEmpty(Convert.ToString(txtChaLicense.Text)))
            {
                ER1.Visible = false;
                lbl_ER1.Text = "";
                   //********SAVE CHA EDIT INFO************************************//
                    SaveEditInfoDetails();
                    SaveEditPortID();
                    //***************************************************************//
                      client.Open();
                      CompositeDataTypes myprop = new CompositeDataTypes();
                         DataTable mydtAODetails = null;
                         mydtAODetails = new DataTable();
                         if (Session["myAOPersonsdata"] == null)
                             BindAOPersons();
                         mydtAODetails = (DataTable)Session["myAOPersonsdata"];
                         for (int l = 0; l < mydtAODetails.Rows.Count; l++)
                         {
                             if (mydtAODetails.Rows[l]["CHA_AuthID"].ToString() != "")
                             {
                                 if ((mydtAODetails.Rows[l]["CHA_LicenceNo"].ToString() != txtChaLicense.Text.ToString().Trim()) || (mydtAODetails.Rows[l]["CHA_AuthID"].ToString().Substring(0, 15) != txtChaLicense.Text.ToString().Trim()))
                                 {
                                     mydtAODetails.Rows[l].BeginEdit();
                                     mydtAODetails.Rows[l]["CHA_LicenceNo"] = txtChaLicense.Text.ToString();
                                     if (mydtAODetails.Rows[l]["CHA_AuthID"].ToString() != "")
                                     {
                                         string ID = mydtAODetails.Rows[l]["CHA_AuthID"].ToString().Substring(0, 15);
                                         string Suffix = mydtAODetails.Rows[l]["CHA_AuthID"].ToString().Substring(16, 2);
                                         ID = txtChaLicense.Text.ToString();
                                         mydtAODetails.Rows[l]["CHA_AuthID"] = ID + "_" + Suffix;
                                     }
                                     mydtAODetails.Rows[l].EndEdit();
                                 }
                             }
                         }

                         DataSet dsAODetails = null;
                         dsAODetails = new DataSet();
                         dsAODetails.Tables.Add(mydtAODetails.Copy());
                        string xmlbranch = dsAODetails.GetXml();
                         DataTable myDataPort = null;
                         myDataPort = new DataTable();
                         myDataPort = (DataTable)Session["CHA_Port_Auth"];
                         for (int k = 0; k < myDataPort.Rows.Count; k++)
                         {
                             if (mydtAODetails.Rows[0]["CHA_AuthID"].ToString() != "")
                             {
                                 if ((myDataPort.Rows[k]["CHA_LicenceNo"].ToString() != txtChaLicense.Text.Replace("'", "''").ToString().Trim()) || (myDataPort.Rows[k]["CHA_AuthID"].ToString().Substring(0, 15) != txtChaLicense.Text.ToString().Trim().Replace("'", "''")))
                                 {
                                     myDataPort.Rows[k].BeginEdit();
                                     myDataPort.Rows[k]["CHA_LicenceNo"] = txtChaLicense.Text.ToString().Replace("'", "''");
                                     if (myDataPort.Rows[k]["CHA_AuthID"].ToString() != "")
                                     {
                                         string ID = myDataPort.Rows[k]["CHA_AuthID"].ToString().Substring(0, 15);
                                         string Suffix = myDataPort.Rows[k]["CHA_AuthID"].ToString().Substring(16, 2);
                                         ID = txtChaLicense.Text.ToString();
                                         myDataPort.Rows[k]["CHA_AuthID"] = ID + "_" + Suffix;
                                     }
                                     myDataPort.Rows[k].EndEdit();
                                 }
                             }
                         }

                         DataSet dsPortData = null;
                         dsPortData = new DataSet();
                         dsPortData.Tables.Add(myDataPort.Copy());
                        string XmlPort = dsPortData.GetXml();
                         myprop.CHA_LicenceNo = txtChaLicense.Text.Replace("'", "''");
                         myprop.DateofIssue = txtIssueDate.Text.Replace("'", "''");
                         myprop.ValidUpto = txtValidDate.Text.Replace("'", "''");
                         myprop.IssueLocation = hdnIssuedLocation.Value.Replace("'", "''");
                         myprop.CHAName = "";
                         myprop.ComapnyName = txtCompyName.Text.Replace("'", "''");
                         Session["CHAName"] = txtCompyName.Text.Replace("'", "''");
                         myprop.CHAAdd1 = txtChaAdd1.Text.Replace("'", "''");
                         myprop.City = txtCityName.Text.Replace("'", "''");
                         myprop.State = ddlState.SelectedValue;
                         myprop.PIN = txtPinCode.Text.Replace("'", "''");
                         myprop.Email = txtEmail.Text.Replace("'", "''");
                         Session["Email"] = txtEmail.Text.Replace("'", "''");
                         Session["Mobile"] = txtMobile.Text.Replace("'", "''");
                         myprop.Mobile = txtMobile.Text.Replace("'", "''");
                         myprop.UserRemark = txtRemarks.Text.Trim();

                         if (PortData.ToString() == "")
                         {
                             PortDataValue = "";
                         }
                         else
                         {
                             PortDataValue = PortData.ToString().Substring(0, PortData.Length - 1);
                         }

                         if (Session["File1"] == null)
                         {
                             myprop.DocsUpload = hdnLicenseCopy.Value;
                         }
                         else
                         {
                             myprop.DocsUpload = Session["File1"].ToString();
                         }
                         if (Session["File2"] == null)
                         {
                             myprop.ScanCopy = "";
                         }
                         else
                         {
                             myprop.ScanCopy = Session["File2"].ToString();
                         }
                         if (Session["File3"] == null)
                         {
                             myprop.SupportingDOC1 = "";
                         }
                         else
                         {
                             myprop.SupportingDOC1 = Session["File3"].ToString();
                         }
                         if (Session["File4"] == null)
                         {
                             myprop.SupportingDOC2 = "";
                         }
                         else
                         {
                             myprop.SupportingDOC2 = Session["File4"].ToString();
                         }

                         myprop.EditID = ViewState["EditID"].ToString();
                         myprop.PrimaryPort = hdnportId.Value;
                         myprop.XMLRCMC_Branch = xmlbranch;
                         myprop.XMLRCMC_Port = XmlPort;
                         CompositeDataTypes obj = client.UpdateUserProfile(myprop);

                         client.Close();
                 
                    SC_DIV.Visible = true;
                    lbl_Success.Text = "Your Profile Update Request Sent Successfully,You Will Be Inform Via Email If the Update Will Be Approved !!! ";
                    btnSubmit.Visible = false;
                    Btn_login.Visible = true;
                    dvmain.Visible = false;
                    SendMail objSMS = new SendMail();
                    if (Session["Mobile"] != "")
                    {
                        string Mobile = Session["Mobile"].ToString();
                        string Msg = "Dear custom house agent, Your profile update request with FICS has been successfully submitted, You'll be notified whenever it is processed. Thank You";
                        //objSMS.SendSMS(Mobile, Msg);
                    }
                    if (Session["Email"] != "")
                    {
                        string Subject = "Profile Update Request Application - FSSAI Food Import Clearance System";
                        StringBuilder str = new StringBuilder();
                        StringBuilder MailMsg = new StringBuilder();
                        MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                        MailMsg.AppendFormat("Dear " + Session["CHAName"].ToString());
                        MailMsg.AppendFormat("<br/> Your profile update request with FICS has been submitted successfully, <br/> You will be notified whenever it is processed by concerned authorities.<br/><br/> ");
                        MailMsg.AppendFormat("<br/>  Thanks & Regards <br/> FICS Support Team ");
                        MailMsg.AppendFormat("<br/>-----------------------");
                        MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
                        MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
                        MailMsg.AppendFormat("</font>");
                        string email = Session["Email"].ToString();
                        objSMS.Mail(email, Subject, MailMsg.ToString());	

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
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
        //}
    }
    bool ValidateForm()
    {
        ER1.Visible = false;
        ER2.Visible = false;
        lbl_ER1.Text = "";
        lbl_ER2.Text = "";
        bool flag = true;
        string IssueDate = txtIssueDate.Text.ToString();
        string ValidDate = txtValidDate.Text.ToString();
        string CurDate = DateTime.Today.ToString("dd/MM/yyyy");

        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";

        DateTime IssueDt = DateTime.Parse(IssueDate, format);
        DateTime ValidDt = DateTime.Parse(ValidDate, format);
        DateTime CurrentDate = DateTime.Parse(CurDate, format);
        foreach (ListItem chk in chklst.Items)
        {
            if (chk.Selected == true)
            {
                if (chk.Value == "1")
                {

                    if (ValidDt < CurrentDate)
                    {
                        flag = false;
                        ER1.Visible = true;
                        lbl_ER1.Text = "Valid upto date cannot be earlier than today's date.";
                        break;
                        // lblMessage.Text = "Valid upto date cannot be earlier than today's date.";
                    }
                    else if (IssueDt > CurrentDate)
                    {
                        flag = false;
                        ER1.Visible = true;
                        lbl_ER1.Text = "Date of issue cannot be later than today's date.";
                        break;
                        // lblMessage.Text = "Date of issue cannot be later than today's date.";
                    }
                  
                }
                if (chk.Value == "4")
                {
                    if (GVAuthorizedPersons.Rows.Count == 1 && GVAuthorizedPersons.Rows[0].Visible == false)
                    {
                        lbl_ER1.Visible = false;
                        flag = false;
                        ER3.Visible = true;
                        lbl_ER3.Text = "Enter Authorized Person Details.";
                        break;
                    }

                }
            }
        }
           return flag;
    }
    void BindAOPersons()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the cha authorizes person details.
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2014
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        if (Session["myAOPersonsdata"] == null)
        {
            //Session.Remove("myAOPersonsdata");

            dtAOPerson = new DataTable("CHA_Auth_Person");

            DataColumn CHA_LicenceNo = new DataColumn("CHA_LicenceNo", typeof(string));
            dtAOPerson.Columns.Add(CHA_LicenceNo);

            DataColumn CHA_AuthID = new DataColumn("CHA_AuthID", typeof(string));
            dtAOPerson.Columns.Add(CHA_AuthID);

            DataColumn CHA_AuthPerson = new DataColumn("CHA_AuthPerson", typeof(string));
            dtAOPerson.Columns.Add(CHA_AuthPerson);

            DataColumn Designation = new DataColumn("Designation", typeof(string));
            dtAOPerson.Columns.Add(Designation);

            DataColumn Email = new DataColumn("Email", typeof(string));
            dtAOPerson.Columns.Add(Email);

            DataColumn Mobile = new DataColumn("Mobile", typeof(string));
            dtAOPerson.Columns.Add(Mobile);

            DataColumn City = new DataColumn("City", typeof(string));
            dtAOPerson.Columns.Add(City);

            DataColumn Port = new DataColumn("Port", typeof(string));
            dtAOPerson.Columns.Add(Port);

            DataColumn PortID = new DataColumn("PortID", typeof(string));
            dtAOPerson.Columns.Add(PortID);

            Session["myAOPersonsdata"] = dtAOPerson;
            DataTable DataTableBranch = (DataTable)Session["myAOPersonsdata"];
            dtAOPerson.Rows.Add("", "", "", "", "");


            GVAuthorizedPersons.DataSource = dtAOPerson;
            GVAuthorizedPersons.DataBind();


            if (Session["CHA_Port_Auth"] != null)
            {
                Session.Remove("CHA_Port_Auth");
            }

            dtPortAuth = new DataTable("CHA_Port_AuthData");

            DataColumn Cha_LicenceNo = new DataColumn("CHA_LicenceNo", typeof(string));
            dtPortAuth.Columns.Add(Cha_LicenceNo);

            DataColumn Cha_AuthID = new DataColumn("CHA_AuthID", typeof(string));
            dtPortAuth.Columns.Add(Cha_AuthID);

            DataColumn PortName = new DataColumn("Port", typeof(string));
            dtPortAuth.Columns.Add(PortName);

            DataColumn PortId = new DataColumn("PortID", typeof(string));
            dtPortAuth.Columns.Add(PortId);

            Session["CHA_Port_Auth"] = dtPortAuth;
            dtPortAuth.Rows.Add("", "", "", "");
            
        }
        else
        {
            dtAOPerson = (DataTable)Session["myAOPersonsdata"];
            GVAuthorizedPersons.DataSource = dtAOPerson;
            GVAuthorizedPersons.DataBind();
        }
    }
    protected void GVAuthorizedPersons_RowEditing(object sender, GridViewEditEventArgs e)
    {
    }
    protected void GVAuthorizedPersons_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
    }
    protected void GVAuthorizedPersons_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
    }

    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes myprop = new CompositeDataTypes();
        DataTable dt = (DataTable)Session["myAOPersonsdata"];

        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnk.NamingContainer;
            HiddenField val = (HiddenField)row.FindControl("hdn_Srno");
            val.Value = (Convert.ToInt32(val.Value) - 1).ToString();
            client.Open();
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = dt.Rows[i];

                if (i.ToString() == val.Value)
                {
                    dr.Delete();
                }
            }
            client.Close();
            Session["myAOPersonsdata"] = dt;
            if (dt.Rows.Count < 1)
            {
                Session.Remove("myAOPersonsdata");
            }
            BindAOPersons();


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
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void GVAuthorizedPersons_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        
    }
    protected void GVAuthorizedPersons_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton btnDelete = (LinkButton)e.Row.FindControl("lnkDelete");
            Label lblName = (Label)e.Row.FindControl("lblName");
         if (lblName.Text.Length == 0)
            {
                e.Row.Visible = false;
            }
        }

        if (e.Row.RowType == DataControlRowType.Footer)
        {
            ListBox LstPort = (ListBox)e.Row.FindControl("LstPort1");
            BindPortList(LstPort);
        }
    }
    private void BindPortList(ListBox LstPort)
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the port.
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2014
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CHAClient client = new CHAClient();
        try
        {

            client.Open();
            DataTable dtPortdatavalueInsert = new DataTable();
            if (Session["Port_Master"] == null)
            {
                dtPortdatavalueInsert = null;
            }
            else
            {
                dtPortdatavalueInsert = (DataTable)Session["Port_Master"];
            }

            //DataSet ds = client.BindPort();
            LstPort.DataSource = dtPortdatavalueInsert;
            LstPort.DataTextField = "port_name";
            LstPort.DataValueField = "port_id";
            LstPort.DataBind();
            client.Close();
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = "LGN";
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : Last action was not completed, Error Code : C713')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    private string GenerateRandomCodeForAuth()
    {
        /// <summary>
        /// Purpose                     : This function is used to  Generate Random Code .
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        var chars = "0123456789ABCDEFDGIJKLMNOPQRSTUVWXYZ";
        var random = new Random();
        var result = new string(Enumerable.Repeat(chars, 2).Select(s => s[random.Next(s.Length)]).ToArray());
        return result;
    }

    void GetPortByDataTable()
    {        /// <summary>
        /// Purpose                     : This function is used to  get the port.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        if (Session["Port_Master"] != null)
        {
            Session.Remove("Port_Master");
        }

        dtPort = new DataTable("Port_Master");

        DataColumn port_name = new DataColumn("port_name", typeof(string));
        dtPort.Columns.Add(port_name);

        DataColumn port_id = new DataColumn("port_id", typeof(string));
        dtPort.Columns.Add(port_id);

        Session["Port_Master"] = dtPort;
        dtPort.Rows.Add("", "");
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
      //  Response.Redirect("../AOLogin.aspx");
        BindEditID();
    }
    protected void BtnAttached_Click(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            ER1.Visible = false;
            if ((FlpChaLicences.PostedFile.FileName == ""))
            {
                DocID.Value = "";
                lblChaLicenseMsg.Visible = true;
                lblChaLicenseMsg.Text = "Please select file.";
            }
            else
            {
                int fileSz = FlpChaLicences.PostedFile.ContentLength;
                if (fileSz > 3145728)
                {
                    lblChaLicenseMsg.Visible = true;
                    lblChaLicenseMsg.Text = "File size exceeds  3 MB";
                    return;

                }
                CHAClient client = new CHAClient();
                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string fileName = "CHA_Lic" + doc_ID + DateTime.Today.ToString("ddMMyyyy") + DateTime.Now.TimeOfDay.Hours.ToString() + DateTime.Now.TimeOfDay.Minutes.ToString() + DateTime.Now.TimeOfDay.Seconds.ToString() + DateTime.Now.TimeOfDay.Milliseconds.ToString() + Path.GetExtension(FlpChaLicences.PostedFile.FileName); // Path.GetFileName(FlpChaLicences.PostedFile.FileName);

                //**************By jitendra as  on 19-01-2015************************//

                string FilePath1 = "MISDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string FilePath2 = path + FilePath1;
                fileName = FilePath1 + "/" + fileName;
                if (!Directory.Exists(FilePath2))
                {
                    Directory.CreateDirectory(FilePath2);
                }
                //*********************End*****************************************//
                string extn = Path.GetExtension(FlpChaLicences.PostedFile.FileName);
                string FilePath = path + "\\" + fileName;

                clsFileUpload.CHA_Doc_Save(FlpChaLicences, fileName);
                //FlpChaLicences.PostedFile.SaveAs(path + "\\" + fileName);

                DocID.Value = fileName.ToString();
                Session["File1"] = fileName.ToString();
                Session["Path1"] = FilePath.ToString();
                //string myDocURL = "../writereaddata/" + fileName;
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                HypView.Visible = true;
                RequiredFieldValidator4.Visible = false;
                //HypView.Attributes.Add("href", "javascript:void(0);");
                //HypView.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                HypView.NavigateUrl = myDocURL;
                FlpChaLicences.Visible = false;
                revd.Visible = false;
                BtnAttached.Visible = false;
                HypDelete.Visible = true;
                lblChaLicenseMsg.Visible = false;
                if (!IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();
                    Session["File1"] = null;
                    if (File.Exists(PathF1))
                    {
                        Session["File1"] = null;
                        File.Delete(PathF1);
                        FlpChaLicences.Visible = true;
                        revd.Visible = false;
                        BtnAttached.Visible = true;
                        HypDelete.Visible = false;
                        HypView.Visible = false;
                        RequiredFieldValidator4.Visible = true;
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
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : Last action was not completed, Error Code : C716')", true);
        }
        finally
        {

            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void BtnAttachedID_Click(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            ER1.Visible = false;
            if ((FlpIDProof.PostedFile.FileName == ""))
            {
                DocID.Value = "";
                lblErrAttachedID.Visible = true;
                lblErrAttachedID.Text = "Please select file.";
            }
            else
            {

                int fileSz = FlpIDProof.PostedFile.ContentLength;
                if (fileSz > 3145728)
                {
                    lblErrAttachedID.Visible = true;
                    lblErrAttachedID.Text = "File size exceeds  3 MB";
                    return;

                }
                CHAClient client = new CHAClient();
                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string fileName = "CHA_ID" + doc_ID + DateTime.Today.ToString("ddMMyyyy") + DateTime.Now.TimeOfDay.Hours.ToString() + DateTime.Now.TimeOfDay.Minutes.ToString() + DateTime.Now.TimeOfDay.Seconds.ToString() + DateTime.Now.TimeOfDay.Milliseconds.ToString() + Path.GetExtension(FlpIDProof.PostedFile.FileName);

                //**************By jitendra as  on 19-01-2015************************//

                string FilePath1 = "MISDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string FilePath2 = path + FilePath1;
                fileName = FilePath1 + "/" + fileName;
                if (!Directory.Exists(FilePath2))
                {
                    Directory.CreateDirectory(FilePath2);
                }

                //*********************End*****************************************//

                // string extn = Path.GetExtension(FlpChaLicences.PostedFile.FileName);
                string FilePath = path + "\\" + fileName;

                clsFileUpload.CHA_Doc_Save(FlpIDProof, fileName);
                // FlpIDProof.PostedFile.SaveAs(path + "\\" + fileName);

                DocID.Value = fileName.ToString();
                Session["File2"] = fileName.ToString();
                Session["Path2"] = FilePath.ToString();
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                //string myDocURL = "../writereaddata/" + fileName;
                hypViewID.Visible = true;
                 hypViewID.NavigateUrl = myDocURL;
                FlpIDProof.Visible = false;
                revd55.Visible = false;
                BtnAttachedID.Visible = false;
                lnkDeleteID.Visible = true;
                lblErrAttachedID.Visible = false;
                if (!IsValidMimeType(Session["Path2"].ToString()))
                {
                    string PathF2 = Session["Path2"].ToString();
                    Session["File2"] = null;
                    if (File.Exists(PathF2))
                    {

                        Session["File2"] = null;
                        File.Delete(PathF2);
                        FlpIDProof.Visible = true;
                        revd55.Visible = false;
                        BtnAttachedID.Visible = true;
                        lnkDeleteID.Visible = false;
                        hypViewID.Visible = false;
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
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : Last action was not completed, Error Code : C717')", true);
        }
        finally
        {

            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void HypDelete_Click(object sender, EventArgs e)
    {
        ER1.Visible = false;
        string Path = Session["Path1"].ToString();
        Session["File1"] = null;
        if (File.Exists(Path))
        {
            Session["File1"] = null;
            File.Delete(Path);
            FlpChaLicences.Visible = true;
	     RequiredFieldValidator4.Visible = true;
            revd.Visible = false;
            BtnAttached.Visible = true;
            HypDelete.Visible = false;
            HypView.Visible = false;
        }
    }
    protected void lnkDeleteID_Click(object sender, EventArgs e)
    {
        ER1.Visible = false;
        string Path = Session["Path2"].ToString();
        Session["File2"] = null;
        if (File.Exists(Path))
        {
            Session["File2"] = null;
            File.Delete(Path);
            FlpIDProof.Visible = true;
            revd55.Visible = false;
            BtnAttachedID.Visible = true;
            lnkDeleteID.Visible = false;
            hypViewID.Visible = false;
        }

    }
    bool IsValidMimeType(string filename)
    {
        /// <summary>
        /// Purpose                     : This function is used to check the MIME Type of File which is uploaded by applicant.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        bool flag = false;
        string MIME = getMimeFromFile(filename);
        MIME = MIME.ToLower();
        if (MIME == "application/pdf" || MIME == "image/jpeg" || MIME == "application/octet-stream" || MIME == "image/pjpeg" || MIME == "image/bmp" || MIME == "image/gif")
        {
            flag = true;
        }
        else
        {
            //lbl_ER4.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
        }


        return flag;
    }


    [DllImport("urlmon.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = false)]
    private static extern int FindMimeFromData(IntPtr pBC,
    [MarshalAs(UnmanagedType.LPWStr)] string pwzUrl,
    [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.I1, SizeParamIndex = 3)] byte[] pBuffer,
    int cbSize,
    [MarshalAs(UnmanagedType.LPWStr)] string pwzMimeProposed,
    int dwMimeFlags,
    out IntPtr ppwzMimeOut,
    int dwReserved);

    public string getMimeFromFile(string filename)
    {


        if (!File.Exists(filename))
            throw new FileNotFoundException(filename + " not found");

        const int maxContent = 256;

        var buffer = new byte[maxContent];
        using (var fs = new FileStream(filename, FileMode.Open))
        {
            if (fs.Length >= maxContent)
                fs.Read(buffer, 0, maxContent);
            else
                fs.Read(buffer, 0, (int)fs.Length);
        }

        var mimeTypePtr = IntPtr.Zero;
        try
        {
            var result = FindMimeFromData(IntPtr.Zero, null, buffer, maxContent, null, 0, out mimeTypePtr, 0);
            if (result != 0)
            {
                Marshal.FreeCoTaskMem(mimeTypePtr);
                throw Marshal.GetExceptionForHR(result);
            }

            var mime = Marshal.PtrToStringUni(mimeTypePtr);
            Marshal.FreeCoTaskMem(mimeTypePtr);
            return mime;
        }
        catch (Exception e)
        {
            if (mimeTypePtr != IntPtr.Zero)
            {
                Marshal.FreeCoTaskMem(mimeTypePtr);
            }
            return "unknown/unknown";
        }
    }

    protected void chk_TC_CheckedChanged(object sender, EventArgs e)
    {
       // check_btn();
    }

   
    protected void Btn_login_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AOLogin.aspx");
    }
    protected void btnCancel_Click1(object sender, EventArgs e)
    {
        Response.Redirect("../AOLogin.aspx");
    }


    void BindDetails()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the state.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {

            client.Open();
            DataSet ds = client.BindStates();
            ddlState.DataSource = ds;
            ddlState.DataTextField = "Name";
            ddlState.DataValueField = "Code";
            ddlState.DataBind();
            ddlState.Items.Insert(0, new ListItem("-Select-", "0"));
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
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading States.Error Code : C708')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    //************ADDED BY JITENDRA AS ON 22.07.2014**************************//

    void CheckCHALicenceValidity(string License)
    {
        /// <summary>
        /// Purpose                     : This function is used to check the CHA Licence Validity. 
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2014
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            DataSet ds = Client.CheckCHALicenceValidity(License);
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblChaLicense.Text = ds.Tables[0].Rows[0]["CHA_LicenceNo"].ToString();
                lblCompyName.Text = ds.Tables[0].Rows[0]["ComapnyName"].ToString();
                txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                txtMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                txtValidDate.Text = ds.Tables[0].Rows[0]["ValidUpto"].ToString();
                txtIssueDate.Text = ds.Tables[0].Rows[0]["DateofIssue"].ToString();
                txtChaAdd1.Text = ds.Tables[0].Rows[0]["CHAAddress"].ToString();
                txtCityName.Text = ds.Tables[0].Rows[0]["city"].ToString();
                ddlState.SelectedValue = ds.Tables[0].Rows[0]["State_Name"].ToString();
                hdnIssuedLocation.Value = ds.Tables[0].Rows[0]["IssueLocation"].ToString();
                hdnportId.Value = ds.Tables[0].Rows[0]["Portid"].ToString();
                hdnLicenseCopy.Value = ds.Tables[0].Rows[0]["UploadLicencee"].ToString();
                txtCompyName.Text = ds.Tables[0].Rows[0]["ComapnyName"].ToString();
                txtPinCode.Text = ds.Tables[0].Rows[0]["PIN"].ToString();
                Session["Port_Master"] = ds.Tables[1];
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
        /// <summary>
        /// Purpose                     : This function is used to hide the controls.
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2014
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        trAuthPerDetails.Visible=false;
        trChaMobile.Visible=false;
        trChaEmail.Visible=false;
        trChaRegState.Visible=false;
        trChaRegAdd.Visible=false;
        trChaName.Visible=false;
        trBDetails.Visible=false;
        trCHAAdd2.Visible=false;
        trCHAAdd1.Visible=false;
        trCHAPhoto.Visible=false;
        trCHALicense.Visible=false;
        trCHAliceValidty.Visible=false;
        trChaLicenseNo.Visible=false;
        trRegDetails.Visible = false;
        trSubmit.Visible = false;
        trRemarks.Visible = false;
        trAlreadyAddedAuth.Visible = false;
        TR_PORT.Visible = false;
    }
    //***********************************END*************************************//


    //************ADDED BY JITENDRA AS ON 23.07.2014**************************//
    protected void chklst_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowHideControls();

    }
    protected void btnAdd1_Click(object sender, EventArgs e)
    {

        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            ER1.Visible = false;
            if ((FUAddress1.PostedFile.FileName == ""))
            {
                DocID.Value = "";
                lblAdd1.Visible = true;
                lblAdd1.Text = "Please select file.";
            }
            else
            {
                int fileSz = FUAddress1.PostedFile.ContentLength;
                if (fileSz > 3145728)
                {
                    lblAdd1.Visible = true;
                    lblAdd1.Text = "File size exceeds  3 MB";
                    return;

                }
                CHAClient client = new CHAClient();
                client.Open();

      
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string fileName = "CHA_Lic" + doc_ID + DateTime.Today.ToString("ddMMyyyy") + DateTime.Now.TimeOfDay.Hours.ToString() + DateTime.Now.TimeOfDay.Minutes.ToString() + DateTime.Now.TimeOfDay.Seconds.ToString() + DateTime.Now.TimeOfDay.Milliseconds.ToString() + Path.GetExtension(FUAddress1.PostedFile.FileName); // Path.GetFileName(FlpChaLicences.PostedFile.FileName);

                //**************By jitendra as  on 19-01-2015************************//

                string FilePath1 = "MISDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string FilePath2 = path + FilePath1;
                fileName = FilePath1 + "/" + fileName;
                if (!Directory.Exists(FilePath2))
                {
                    Directory.CreateDirectory(FilePath2);
                }
                //*********************End*****************************************//
                string extn = Path.GetExtension(FUAddress1.PostedFile.FileName);
                string FilePath = path + "\\" + fileName;
                clsFileUpload.CHA_Doc_Save(FUAddress1, fileName);
                DocID.Value = fileName.ToString();
                Session["File3"] = fileName.ToString();
                Session["Path3"] = FilePath.ToString();
               string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                HypViewAdd1.Visible = true;
                HypViewAdd1.NavigateUrl = myDocURL;
                FUAddress1.Visible = false;
                RegularExpressionValidator4.Visible = false;
                btnAdd1.Visible = false;
                lnkDeleteAdd1.Visible = true;
                lblAdd1.Visible = false;
                if (!IsValidMimeType(Session["Path3"].ToString()))
                {
                    string PathF3 = Session["Path3"].ToString();
                    Session["File3"] = null;
                    if (File.Exists(PathF3))
                    {
                        Session["File3"] = null;
                        File.Delete(PathF3);
                        FUAddress1.Visible = true;
                      //  revd.Visible = false;
                        btnAdd1.Visible = true;
                        lnkDeleteAdd1.Visible = false;
                        HypViewAdd1.Visible = false;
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
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : Last action was not completed, Error Code : C716')", true);
        }
        finally
        {

            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected void lnkDeleteAdd1_Click(object sender, EventArgs e)
    {

        ER1.Visible = false;
        string Path = Session["Path3"].ToString();
        Session["File3"] = null;
        if (File.Exists(Path))
        {
            Session["File3"] = null;
            File.Delete(Path);
            FUAddress1.Visible = true;
            revd.Visible = false;
            btnAdd1.Visible = true;
            lnkDeleteAdd1.Visible = false;
            HypViewAdd1.Visible = false;
        }

    }
    protected void lnkDeleteAdd2_Click(object sender, EventArgs e)
    {

        ER1.Visible = false;
        string Path = Session["Path4"].ToString();
        Session["File4"] = null;
        if (File.Exists(Path))
        {
            Session["File4"] = null;
            File.Delete(Path);
            FUAddress2.Visible = true;
            revd.Visible = false;
            btnAdd2.Visible = true;
            lnkDeleteAdd2.Visible = false;
            HypViewAdd2.Visible = false;
        }

    }
    protected void btnAdd2_Click(object sender, EventArgs e)
    {

        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            ER1.Visible = false;
            if ((FUAddress2.PostedFile.FileName == ""))
            {
                DocID.Value = "";
                lblAdd2.Visible = true;
                lblAdd2.Text = "Please select file.";
            }
            else
            {
                int fileSz = FUAddress2.PostedFile.ContentLength;
                if (fileSz > 3145728)
                {
                    lblAdd2.Visible = true;
                    lblAdd2.Text = "File size exceeds  3 MB";
                    return;

                }
                CHAClient client = new CHAClient();
                client.Open();

      
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string fileName = "CHA_Lic" + doc_ID + DateTime.Today.ToString("ddMMyyyy") + DateTime.Now.TimeOfDay.Hours.ToString() + DateTime.Now.TimeOfDay.Minutes.ToString() + DateTime.Now.TimeOfDay.Seconds.ToString() + DateTime.Now.TimeOfDay.Milliseconds.ToString() + Path.GetExtension(FUAddress2.PostedFile.FileName); // Path.GetFileName(FlpChaLicences.PostedFile.FileName);

                //**************By jitendra as  on 19-01-2015************************//

                string FilePath1 = "MISDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string FilePath2 = path + FilePath1;
                fileName = FilePath1 + "/" + fileName;
                if (!Directory.Exists(FilePath2))
                {
                    Directory.CreateDirectory(FilePath2);
                }
                //*********************End*****************************************//
                string extn = Path.GetExtension(FUAddress2.PostedFile.FileName);
                string FilePath = path + "\\" + fileName;
                clsFileUpload.CHA_Doc_Save(FUAddress2, fileName);
                DocID.Value = fileName.ToString();
                Session["File4"] = fileName.ToString();
                Session["Path4"] = FilePath.ToString();
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                HypViewAdd2.Visible = true;
                HypViewAdd2.NavigateUrl = myDocURL;
                FUAddress2.Visible = false;
                RegularExpressionValidator3.Visible = false;
                btnAdd2.Visible = false;
                lnkDeleteAdd2.Visible = true;
                lblAdd2.Visible = false;
                if (!IsValidMimeType(Session["Path4"].ToString()))
                {
                    string PathF4 = Session["Path4"].ToString();
                    Session["File4"] = null;
                    if (File.Exists(PathF4))
                    {
                        Session["File4"] = null;
                        File.Delete(PathF4);
                        FUAddress2.Visible = true;
                        //  revd.Visible = false;
                        btnAdd2.Visible = true;
                        lnkDeleteAdd2.Visible = false;
                        HypViewAdd2.Visible = false;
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
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : Last action was not completed, Error Code : C716')", true);
        }
        finally
        {

            //CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    void BindApplication()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the application details which is approved/rejected by AO.
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2014
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.CHAApplicationForApprovalRejection(Session["LicenseNo"].ToString(), "A");
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {


                if (ds.Tables[0].Rows[0]["TelSTDoff"].ToString() != "" || ds.Tables[0].Rows[0]["TelNoOff"].ToString() != "")
                {
                   // lblTeliPhone.Text = "(" + ds.Tables[0].Rows[0]["TelSTDoff"].ToString() + ")" + ds.Tables[0].Rows[0]["TelNoOff"].ToString();
                }
                else
                {
                   // lblTeliPhone.Text = "-N/A-";
                }
                if ((ds.Tables[0].Rows[0]["VatNo"].ToString() == "") || (ds.Tables[0].Rows[0]["VatNo"] == DBNull.Value))
                {
                   // lblVatNo.Text = "-N/A-";
                }
                else
                {
                    //lblVatNo.Text = ds.Tables[0].Rows[0]["VatNo"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["CSTNo"].ToString() == "") || (ds.Tables[0].Rows[0]["CSTNo"] == DBNull.Value))
                {
                   // lblCSTNo.Text = "-N/A-";
                }
                else
                {
                   // lblCSTNo.Text = ds.Tables[0].Rows[0]["CSTNo"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["PANNo"].ToString() == "") || (ds.Tables[0].Rows[0]["PANNo"] == DBNull.Value))
                {
                   // lblPANNo.Text = "-N/A-";
                }
                else
                {
                    //lblPANNo.Text = ds.Tables[0].Rows[0]["PANNo"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["AlternatePort"].ToString() == "") || (ds.Tables[0].Rows[0]["AlternatePort"] == DBNull.Value))
                {
                   // lblAlternateport.Text = "-N/A-";
                }
                else
                {
                   // lblAlternateport.Text = ds.Tables[0].Rows[0]["AlternatePort"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["Upload"].ToString() == "") || (ds.Tables[0].Rows[0]["Upload"] == DBNull.Value))
                {
                  
                }
                else
                {
        
                    //by vaseem on 24-12-2013
                    string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + ds.Tables[0].Rows[0]["Upload"].ToString();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[0]["Upload"].ToString();
                    //string myDocURL = "../writereaddata/" + ds.Tables[0].Rows[0]["Upload"].ToString();
                    //End

                    if (File.Exists(mpath))
                    {

                       // lnkView.NavigateUrl = myDocURL;
                    }
                    else
                    {
                       // lnkView.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                    }
                }

                if ((ds.Tables[0].Rows[0]["ScanCopy"].ToString() == "") || (ds.Tables[0].Rows[0]["ScanCopy"] == DBNull.Value))
                {
                }
                else
                {
         
                    //by vaseem on 24-12-2013
                    string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + ds.Tables[0].Rows[0]["ScanCopy"].ToString();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[0]["ScanCopy"].ToString();
                    //string myDocURL = "../writereaddata/" + ds.Tables[0].Rows[0]["ScanCopy"].ToString();
                    //End


                    if (File.Exists(mpath))
                    {

                      //  HyperLink1.NavigateUrl = myDocURL;
                    }
                    else
                    {
                      //  HyperLink1.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                    }
                }
                if (ds.Tables[1].Rows.Count > 0)
                {
                    GVAlreadyAddedAuth.DataSource = ds.Tables[1];
                    GVAlreadyAddedAuth.DataBind();
                    trAlreadyAddedAuth.Visible =true;
                }
                else
                {
                    trAlreadyAddedAuth.Visible = false;
                }
            }
            else
            {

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
    void BindEditID()
    /// <summary>
    /// Purpose                     : This  function is used to bind the editable information which is cha wants to be updated.
    /// Created by                  : JITENDRA KUMAR
    /// Created on                  : JULY 2014
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By JITENDRA on 25.07.2014.
    /// Modification History        : Comments Added by JITENDRA on 25.07.2014
    /// </summary>
    {
        ViewState["EditID"] = "";
        int count = 0;
        foreach (ListItem chk in chklst.Items)
        {
            if (chk.Selected == true)
            {
                count += 1;
                if (ViewState["EditID"] == "")
                {
                    ViewState["EditID"] = chk.Value;
                    
                }
                if (count > 1)
               {
                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["EditID"])))
                        ViewState["EditID"] = ViewState["EditID"].ToString() + "," + chk.Value;
                }
            }
        }
    }



    void BindEdiInfo()
    {
        /// <summary>
        /// Purpose                     : This  function is used to bind the editable information for profile update.
        /// Created by                  : JITENDRA KUMAR
        /// Created on                  : JULY 2014
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By JITENDRA on 25.07.2014.
        /// Modification History        : Comments Added by JITENDRA on 25.07.2014
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
       
        try
        {
            client.Open();
            DataSet ds = client.BindEditInfoDtls(Session["LicenseNo"].ToString());
            client.Close();
            DataTable dt = ds.Tables[0];
            ViewState["CountConsID"] = ds.Tables[3].Rows[0][0].ToString();
            if (dt.Rows.Count > 0)
            {
                chklst.DataSource = dt;
                chklst.DataTextField = "EditInfoType";
                chklst.DataValueField = "EditInfoId";
                chklst.DataBind();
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

    void SaveEditInfoDetails()
    {
        /// <summary>
        /// Purpose                     : This  function is used to insert the editable information for profile update.
        /// Created by                  : JITENDRA KUMAR
        /// Created on                  : July 2014
        /// Modification History        : ..
        /// Modification History        : Comments Added by jitendra on 25 July 2014
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        int LiceIncrementId;
        try
        {
               client.Open();
                DataSet ds = client.BindEditInfoDtls(Session["LicenseNo"].ToString());
                DataTable dt = ds.Tables[0];
                ViewState["CountConsID"] = ds.Tables[3].Rows[0][0].ToString();
                LiceIncrementId = Convert.ToInt32(ViewState["CountConsID"]) + 1;
                ViewState["EditID"] = LiceIncrementId;
                foreach (ListItem chk in chklst.Items)
                    {
                        if (chk.Selected == true)
                        {
                            int a1 = client.InsertEditInfoDtls(chk.Value, Session["LicenseNo"].ToString(), null, LiceIncrementId.ToString());
                            
                        }
                    }
                client.Close();
           

        }
        catch (Exception Ex)
        {
            //ER.Visible = true;
            //lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
            //lbl_ClarMessage.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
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

    void ShowHideControls()
    {
        /// <summary>
        /// Purpose                     : This function is used to show/hide controls.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>

        int count1 = 0, count2 = 0, count3 = 0, count4 = 0, count5 = 0;
        foreach (ListItem chk in chklst.Items)
        {
            if (chk.Selected == true)
            {
                if (chk.Value == "1")
                {
                    count1 += 1;
                    trRegDetails.Visible = true;
                    trCHAliceValidty.Visible = true;
                    trCHALicense.Visible = true;

                }
                else
                {
                    if (count1 == 0)
                    {
                        trCHAliceValidty.Visible = false;
                        trCHALicense.Visible = false;
                        trRegDetails.Visible = false;
                    }
                }
                if (chk.Value == "2")
                {
                    count2 += 1;
                    trBDetails.Visible = true;
                    trCHAAdd1.Visible = true;
                    trCHAAdd2.Visible = true;
                    trChaName.Visible = true;
                }
                else
                {
                    if (count2 == 0)
                    {
                        if (count3 == 0 && count2 == 0)
                        {
                            trBDetails.Visible = false;
                            trCHAAdd1.Visible = false;
                            trCHAAdd2.Visible = false;
                        }

                        trChaName.Visible = false;
                    }

                }
                if (chk.Value == "3")
                {
                    count3 += 1;
                    trBDetails.Visible = true;
                    trChaRegAdd.Visible = true;
                    trChaRegState.Visible = true;
                    trCHAAdd1.Visible = true;
                    trCHAAdd2.Visible = true;
                }
                else
                {
                    if (count3 == 0)
                    {


                        trChaRegAdd.Visible = false;
                        trChaRegState.Visible = false;
                        if (count3 == 0 && count2 == 0)
                        {
                            trBDetails.Visible = false;
                            trCHAAdd1.Visible = false;
                            trCHAAdd2.Visible = false;
                            trChaName.Visible = false;
                        }


                    }

                }
                if (chk.Value == "4")
                {
                    count4 += 1;
                    trAuthPerDetails.Visible = true;
                    trAlreadyAddedAuth.Visible = true;
                   
                    BindApplication();
                    BindAOPersons();
                }
                else
                {
                    if (count4 == 0)
                    {
                        trAuthPerDetails.Visible = false;
                        trAlreadyAddedAuth.Visible = false;
                    }

                }

                if (chk.Value == "5")
                {
                    count5 += 1;
                    TR_PORT.Visible = true;
                }
                else
                {
                    if (count4 == 0)
                    {
                        TR_PORT.Visible = false;
                    }
               
                }
            }
        }

        if (count1 > 0 || count2 > 0 || count3 > 0 || count4 > 0 || count5 > 0)
        {
            trSubmit.Visible = true;
            trRemarks.Visible = true;
        }
        if (count1 == 0 && count2 == 0 && count3 == 0 && count4 == 0 && count5 == 0)
        {
            HideControls();
        }
       
 
    }

    void Bind_port()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the port.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>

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

    protected void chkPort_SelectedIndexChanged(object sender, EventArgs e)
    {
       
       
    }
    void SaveEditPortID()
    /// <summary>
    /// Purpose                     : This function is used to insert the list of port which is requested by CHA.
    /// Created by                  : FICS Development Team
    /// Created on                  : Aug 2018
    /// Modification History        : Comments Added by jitendra on 10/06/2016
    /// </summary>
    {
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            foreach (ListItem chkList in chklst.Items)
            {
                if (chkList.Value == "5")
                {
                    client.Open();
                    if (chkList.Selected == true)
                    {
                        
                        foreach (ListItem chk in chkPort.Items)
                        {
                            if (chk.Selected == true)
                            {

                                string inserted_flag = client.Insert_Cha_Port(lblChaLicense.Text.Trim(), chk.Value, ViewState["EditID"].ToString());

                            }
                            else
                            {

                                // string inserted_flag = client.Delete_Cha_Port(lblChaLicense.Text.Trim(), chk.Value);

                            }
                        }
                    }
                    client.Close();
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
            // ds.Dispose();

        }
 
    }


    void CheckCHAProfileUpdateRequest(string License)
    {
        /// <summary>
        /// Purpose                     : This function is used to check cha pending request ie. Only one request can be processed at a time.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2018
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.CheckCHAProfileUpdateRequest(License);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                dvmain.Visible = false;
                DivAlert.Visible = true;
                lbl_Alert.Text = "Only one request can be processed at a time and your previous request is pending for Approval !!";
                GVAppDetailOnline.DataSource = ds;
                GVAppDetailOnline.DataBind();
                DivLicEXPAlert.Visible = false;
            }
            else {
                dvmain.Visible = true; 
                DivAlert.Visible = false;
                DivLicEXPAlert.Visible = false;
                lbl_Alert.Text = "";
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

    protected void lnk_Alert_Click(object sender, EventArgs e)
    {
        CheckCHAProfileUpdateRequest(Session["LicenseNo"].ToString());
        Session["AlertVisible"] = "N";
    }
}
