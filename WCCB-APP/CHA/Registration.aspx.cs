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
using System.Security.Cryptography;

public partial class CHA_Registration : System.Web.UI.Page
{
    HiddenField DocID = new HiddenField();
    HiddenField hdnValue = new HiddenField();
    private Random random = new Random();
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
        Page.MaintainScrollPositionOnPostBack = false;
        lblChaLicenseMsg.Visible = false;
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
            dvmain.Visible = true; // Added  by jitendra as on 06-Mar-2014
            if (Session["myAOPersonsdata"] != null)
            {
                Session["myAOPersonsdata"] = null;
            }
            if (Session["CHA_Port_Auth"] != null)
            {
                Session["CHA_Port_Auth"] = null;
            }
            this.Session["CaptchaImageText"] = GenerateRandomCode();

            BindStates();
            BindPorts();

            BindAOPersons();
            BindSecurityQuestion();

        }
    }
   
    void BindSecurityQuestion()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the Security Question(s) for Forgot Password .
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>

        FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindQuestion();
            client.Close();
            drpQuestion.DataTextField = "Question";
            drpQuestion.DataValueField = "Question";
            drpQuestion.DataSource = ds;
            drpQuestion.DataBind();
            drpQuestion.Items.Insert(0, new ListItem("-Select your security question-", "0"));
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading security Questions.Error Code : C707')", true);

            //Response.Write(Ex.Message);        

}
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    private string GenerateRandomCode()
    {
        /// <summary>
        /// Purpose                     : This Function is used to Generate Random Code.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        //string s = "";
        //for (int i = 0; i < 6; i++)
        //    s = String.Concat(s, this.random.Next(10).ToString());
        //return s;
        string s = "";
        Random r = new Random();
        int startIndex = r.Next(1, 6);
        int length = r.Next(6, 6);
        s = Guid.NewGuid().ToString().Replace("-", "0").Substring(startIndex, length);
        return s;
    }
    void BindStates()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the list of states.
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
    void BindPorts()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the list of ports.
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
            ds = client.BindPort();

            ddlPort.DataSource = ds;
            ddlPort.DataTextField = "port_name";
            ddlPort.DataValueField = "port_id";
            ddlPort.DataBind();

            ddlPPortLocation.DataSource = ds;
            ddlPPortLocation.DataTextField = "port_name";
            ddlPPortLocation.DataValueField = "port_id";
            ddlPPortLocation.DataBind();
            ddlPPortLocation.Items.Insert(0, new ListItem("-Select-", "0"));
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
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading Port List.Error Code : C709')", true);
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    
    protected void btnAOpersonAdd_Click(object sender, EventArgs e)
    {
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
        /// <summary>
        /// Purpose                     : This Function is used to check cha license duplicacy.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        bool iecodeexist = false;
        CHAClient client = new CHAClient();
        client.Open();
        iecodeexist = client.GetCHALicenseExist(txtChaLicense.Text.ToString());
        client.Close();
        return iecodeexist;
    }
    protected void btnSubmit_Click1(object sender, EventArgs e)
    {

        ER3.Visible = false;
        ER1.Visible = false;
        ER2.Visible = false;
        ER4.Visible = false;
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
            //if (myChaLicense.ToString().Length == 15)
            //{
            ER1.Visible = false;
            lbl_ER1.Text = "";
            // check in database
            if (!CheckToCHAData() || txtChaLicense.Text == "1234567890")  //if CHA Liecense not found in existing Database
            {
                ER1.Visible = false;
                lbl_ER1.Text = "";
                if (ValidateForm())
                {

                    check_btn();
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
                    myprop.IssueLocation = txtIssuedLocation.Text.Replace("'", "''");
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
                    myprop.VatNo = txtVatNo.Text.Replace("'", "''");
                    myprop.CSTNo = txtCstNo.Text.Replace("'", "''");
                    myprop.PANNo = CHA_Registration.DecryptStringAES(hdnPanNo.Value);
                    myprop.SecurityQuestion = drpQuestion.SelectedValue.Replace("'", "''");
                    myprop.SecurityAnswer = txtAnswer.Text.Replace("'", "''");
                    foreach (ListItem l in ddlPort.Items)
                    {
                        if (l.Selected)
                        {
                            PortData = PortData + l.Value + ",";
                        }
                    }
                    if (PortData.ToString() == "")
                    {
                        PortDataValue = "";
                    }
                    else
                    {
                        PortDataValue = PortData.ToString().Substring(0, PortData.Length - 1);
                    }
                    myprop.PrimaryPort = ddlPPortLocation.SelectedValue.Trim();
                    myprop.port_id = PortDataValue.ToString() + "," + ddlPPortLocation.SelectedValue.Replace("'", "''");
                    myprop.TelNoOff = txtTelephone.Text.Replace("'", "''");
                    myprop.TelSTDoff = txtStdCodeOff.Text.ToString();
                    myprop.FaxSTD = txtSTdFax.Text.Replace("'", "''");
                    myprop.FaxNo = txtFax.Text.Replace("'", "''");
                    if (Session["File1"] == null)
                    {
                        myprop.DocsUpload = "";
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
                    myprop.XMLRCMC_Branch = xmlbranch;
                    myprop.XMLRCMC_Port = XmlPort;
                    CompositeDataTypes obj = client.CreateNewUser(myprop);
                    //Response.Redirect("RegistrationSuccessful.aspx");
                    client.Close();
                    SC_DIV.Visible = true;
                    lbl_Success.Text = "Registration SUCCESSFULL, Your login Details Will Be Sent To You Via Email If Your Account Is Approved !!! Thank You.";
                    btnSubmit.Visible = false;
                    Btn_login.Visible = true;
                    dvmain.Visible = false;// added by jitendra as on 06-Mar-2014
                    SendMail objSMS = new SendMail();
                    if (Session["Mobile"] != "")
                    {
                        string Mobile = Session["Mobile"].ToString();
                        string Msg = "Dear custom house agent, your registration application with WCCB Import Clearance System has been successfully submitted, You'll be notified after it is processed. Thank You";
                        objSMS.SendSMS(Mobile, Msg);
                    }
                    if (Session["Email"] != "")
                    {
                        string Subject = "Registration Application - WCCB Import Clearance System";
                        StringBuilder str = new StringBuilder();
                        StringBuilder MailMsg = new StringBuilder();
                        MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                        MailMsg.AppendFormat("Dear " + Session["CHAName"].ToString());
                        MailMsg.AppendFormat("<br/>Your Registration Application with WCCB Import Clearance System has been submitted SUCCESSFULLY, <br/> You will be notified whenever it is processed by concerned authorities.<br/><br/> ");
                        MailMsg.AppendFormat("<br/>  Thanks & Regards <br/> WCCB Import Clearance System Support Team ");
                        MailMsg.AppendFormat("<br/>-----------------------");
                        MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
                        MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
                        MailMsg.AppendFormat("</font>");
                        string email = Session["Email"].ToString();
                        objSMS.Mail(email, Subject, MailMsg.ToString());
                    }
                }
            }
            else // CHA License found in existing Database
            {
                ER1.Visible = true;
                lbl_ER1.Text = "CHA License already registered with WCCB.";
                //lblMessage.Visible = true;
                //lblMessage.Text = "CHA License already registered with FSSAI.";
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
            //ER1.Visible = true;
            //lbl_ER1.Text = "Error : " + Ex.Message.ToString() + ",Error Code : C711";
            //lblMessage.Visible = true;
            //lblMessage.Text = "Error : " + Ex.Message.ToString() + ",Error Code : C711";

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
        /// <summary>
        /// Purpose                     : This Function is used to validate the form data.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        ER1.Visible = false;
        ER2.Visible = false;
        lbl_ER1.Text = "";
        lbl_ER2.Text = "";
        bool flag = true;
        // lblMessage.Text = "";

        string IssueDate = txtIssueDate.Text.ToString();
        string ValidDate = txtValidDate.Text.ToString();
        string CurDate = DateTime.Today.ToString("dd/MM/yyyy");

        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";

        DateTime IssueDt = DateTime.Parse(IssueDate, format);
        DateTime ValidDt = DateTime.Parse(ValidDate, format);
        DateTime CurrentDate = DateTime.Parse(CurDate, format);

        if (ValidDt < CurrentDate)
        {
            flag = false;
            ER1.Visible = true;
            lbl_ER1.Text = "Valid upto date cannot be earlier than today's date.";
            // lblMessage.Text = "Valid upto date cannot be earlier than today's date.";
        }
        else if (IssueDt > CurrentDate)
        {
            flag = false;
            ER1.Visible = true;
            lbl_ER1.Text = "Date of issue cannot be later than today's date.";
            // lblMessage.Text = "Date of issue cannot be later than today's date.";
        }
        if (txt_Captcha.Text == "")
        {
            flag = false;
            ER3.Visible = true;
            lbl_ER3.Text = " Please Enter the  Characters as Shown in Captch Image";
            return flag;
        
        }
        if (txt_Captcha.Text.ToString() != this.Session["CaptchaImageText"].ToString().Trim())
        {
            flag = false;
            ER3.Visible = true;
            lbl_ER3.Text = "Invalid Characters, Please Re-Type The Correct Characters as Shown in Captch Image";
            //RFV_Captcha.Visible = true;
            //RFV_Captcha.ErrorMessage = "Invalid Characters, Please Re-Type The Correct Characters";

        }
        //if (ddlPPortLocation.SelectedValue == "" || ddlPPortLocation.SelectedValue == "0")
        //{
        //    flag = false;
        //    ER2.Visible = true;
        //    lbl_ER2.Text = "Attach Copy of Photo ID Proof";
        //    //lblMessage.Text = "Select Primary Port.";
        //}
        //if (Session["File1"] == null && Session["File2"] == null)
        //{
        //    flag = false;
        //    ER1.Visible = true;
        //    lbl_ER1.Text = "Attach Copy of CHA License and Photo ID Proof";

        //}

        //else if (Session["File1"] == null)
        //{
        //    flag = false;
        //    ER1.Visible = true;
        //    lbl_ER1.Text = "Attach Copy of CHA License.";
        //    //lblMessage.Text = "Attach Copy of CHA License.";
        //}

        //else if (Session["File2"] == null)
        //{
        //    flag = false;
        //    ER1.Visible = true;
        //    lbl_ER1.Text = "Attach Copy of Photo ID Proof";
        //    //lblMessage.Text = "Attach Copy of Photo ID Proof";
        //}
        else if (chk_TC.Checked == false)
        {
            flag = false;
            ER1.Visible = true;
            lbl_ER1.Text = "Please accept the Term and Condition !!";
            //lblMessage.Text = "Attach Copy of Photo ID Proof";
        }
     
        // lblMessage.Visible = true;
        return flag;
    }
    void BindAOPersons()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the cha authorized person details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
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
            //ListBox LstPort = (ListBox)e.Row.FindControl("LstPort1");
            //BindPortList(LstPort);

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
        /// Purpose                     : This Function is used to bind the port list.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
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
        /// Purpose                     : This Function is used to Generate Random Code.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        var chars = "0123456789ABCDEFDGIJKLMNOPQRSTUVWXYZ";
        var random = new Random();
        var result = new string(Enumerable.Repeat(chars, 2).Select(s => s[random.Next(s.Length)]).ToArray());
        return result;
    }
    protected void ddlPPortLocation_SelectedIndexChanged1(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            lblPortMessage.Visible = false;
            //lblMessage.Visible = false;
            GetPortByDataTable();
            DataTable DataTablePort = (DataTable)Session["Port_Master"];

            if (DataTablePort.Rows[0]["Port_name"].ToString().Length == 0)
            {
                DataTablePort.Rows.RemoveAt(0);
            }

            DataTablePort.Rows.Add(ddlPPortLocation.SelectedItem.Text, ddlPPortLocation.SelectedValue.Trim());
            Session["Port_Master"] = DataTablePort;
            BindAOPersons();

            CHAClient client = new CHAClient();
            client.Open();
            ds = client.BindPort();
            client.Close();


            DataTable DataPort = (DataTable)ds.Tables[0];
            DataRow[] FoundrowPort = DataPort.Select("port_id='" + ddlPPortLocation.SelectedValue.Trim() + "'");
            DataPort.Rows.Remove(FoundrowPort[0]);

            ddlPort.DataSource = DataPort;
            ddlPort.DataTextField = "port_name";
            ddlPort.DataValueField = "port_id";
            ddlPort.DataBind();
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : Last action was not completed, Error Code : C714')", true);
        }
        finally
        {

            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected void ddlPort_SelectedIndexChanged1(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (Session["Port_Master"] == null)
            {
                // lblMessage.Text = "Please Select Primary Port Location Before Selecting Alternate Port";
                lblPortMessage.Visible = true;
                lblPortMessage.Text = "<br/>Please Select Primary Port Location";
                ddlPPortLocation.Focus();
            }
            else
            {
                DataTable DataTablePort = (DataTable)Session["Port_Master"];
                //DataTablePort.Rows.Remove(
                foreach (ListItem li in ddlPort.Items)
                {
                    if (li.Selected)
                    {
                        DataRow[] foundrow = DataTablePort.Select("port_id='" + li.Value + "'");
                        if (foundrow.Length == 0)
                            DataTablePort.Rows.Add(li.Text.ToString(), li.Value.Trim());
                    }
                    else if (li.Selected == false)
                    {
                        DataRow[] foundrow = DataTablePort.Select("port_id='" + li.Value + "'");
                        if (foundrow.Length != 0)
                            DataTablePort.Rows.Remove(foundrow[0]);
                    }
                }
                BindAOPersons();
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
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : Last action was not completed, Error Code : C715')", true);
        }
        finally
        {

            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    void GetPortByDataTable()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the port.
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
        Response.Redirect("../Home.aspx");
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
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString()  + fileName;
                HypView.Visible = true;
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
                string FilePath = path + "\\" + fileName;

                clsFileUpload.CHA_Doc_Save(FlpIDProof, fileName);
               // FlpIDProof.PostedFile.SaveAs(path + "\\" + fileName);
                
                DocID.Value = fileName.ToString();
                Session["File2"] = fileName.ToString();
                Session["Path2"] = FilePath.ToString();
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                //string myDocURL = "../writereaddata/" + fileName;
                hypViewID.Visible = true;
                //hypViewID.Attributes.Add("href", "javascript:void(0);");
                //hypViewID.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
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
        /// Purpose                     : This Function is used to validate Mime Type of the uploaded file.
        /// Created by                  : FICS Development Team
        /// Created on                  : Mar 2014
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
            lbl_ER4.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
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
        check_btn();
    }

    void check_btn()
    {
        /// <summary>
        /// Purpose                     : This Function is used to check the Term and condition.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        if (chk_TC.Checked == true)
        {
            btnSubmit.Enabled = true;
            ER4.Visible = false;
        }
        else
        {
            ER4.Visible = true;
            lbl_ER4.Text = "Please accept the Term and Condition !!";
            btnSubmit.Enabled = false;
        }
    }
    protected void Btn_login_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Home.aspx");
    }
    protected void btnCancel_Click1(object sender, EventArgs e)
    {
        Response.Redirect("../Home.aspx");
    }

    private static string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv)
    {
        // Check arguments.  
        if (cipherText == null || cipherText.Length <= 0)
        {
            throw new ArgumentNullException("cipherText");
        }
        if (key == null || key.Length <= 0)
        {
            throw new ArgumentNullException("key");
        }
        if (iv == null || iv.Length <= 0)
        {
            throw new ArgumentNullException("key");
        }

        // Declare the string used to hold  
        // the decrypted text.  
        string plaintext = null;

        // Create an RijndaelManaged object  
        // with the specified key and IV.  
        using (var rijAlg = new RijndaelManaged())
        {
            //Settings  
            rijAlg.Mode = CipherMode.CBC;
            rijAlg.Padding = PaddingMode.PKCS7;
            rijAlg.FeedbackSize = 128;

            rijAlg.Key = key;
            rijAlg.IV = iv;

            // Create a decrytor to perform the stream transform.  
            var decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);

            try
            {
                // Create the streams used for decryption.  
                using (var msDecrypt = new MemoryStream(cipherText))
                {
                    using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {

                        using (var srDecrypt = new StreamReader(csDecrypt))
                        {
                            // Read the decrypted bytes from the decrypting stream  
                            // and place them in a string.  
                            plaintext = srDecrypt.ReadToEnd();

                        }

                    }
                }
            }
            catch
            {
                plaintext = "keyError";
            }
        }

        return plaintext;
    }
    public static string DecryptStringAES(string cipherText)
    {
        var keybytes = Encoding.UTF8.GetBytes("8080808080808080");
        var iv = Encoding.UTF8.GetBytes("8080808080808080");

        var encrypted = Convert.FromBase64String(cipherText);
        var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
        return string.Format(decriptedFromJavascript);
    }


}


