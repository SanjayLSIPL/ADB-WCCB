using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Security.Cryptography;
using System.Xml.Linq;
using IMPORTER;
using CHA;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Net;
using FSSAI_Officer;
using System.Globalization;
using System.Text;
using FSSAI_ImportLogin;
using System.Security.Cryptography;


public partial class Importer_ImpReg : System.Web.UI.Page
{
    private Random random = new Random();
    URLRandomNumber randomnumber = new URLRandomNumber();
    DataTable dtAOPerson;
    static int slno = 0;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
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
            this.Session["CaptchaImageText"] = GenerateRandomCode();
            BindStates();
            BindAOPersons();
            BindSecurityQuestion();
            GetPassword objPwd = new GetPassword();
           // txtPass.Value = objPwd.GetPwd();
            txtPass.Value = "bf67bfac29468572782f168de89e42a8";

            //Added By Jitendra as on 18.11.2014
            QueryStringEncrypt objSecurityHelper = new QueryStringEncrypt();
            string randonno = objSecurityHelper.GenerateCode();
            Session["Token"] = randonno.ToString();
            Session["code"] = objSecurityHelper.GetRandomString();
            hdn_fnd.Value = Session["code"].ToString();
            //End
            // GetEncript();
        }
    }

    private string GenerateRandomCode()
    {
        /// <summary>
        /// Purpose                     : This Function is used to Generate Random Code.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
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
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            DataSet ds = client.BindStates();
            ddlState.DataSource = ds;
            ddlState.DataTextField = "Name";
            ddlState.DataValueField = "Code";
            ddlState.DataBind();
            ddlState.Items.Insert(0, new ListItem("Please Select", "0"));

            ddlMDState.DataSource = ds;
            ddlMDState.DataTextField = "Name";
            ddlMDState.DataValueField = "Code";
            ddlMDState.DataBind();
            ddlMDState.Items.Insert(0, new ListItem("Please Select", "0"));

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

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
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
            string ssn = "LGN";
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
    protected void btnAOpersonAdd_Click(object sender, EventArgs e)
    {
        TextBox txtAOName = (TextBox)GVAuthorizedPersons.FooterRow.FindControl("txtName1");
        TextBox txtAODesignation = (TextBox)GVAuthorizedPersons.FooterRow.FindControl("txtAoDesignation1");
        TextBox txtAOEmail = (TextBox)GVAuthorizedPersons.FooterRow.FindControl("txtEmail1");
        TextBox txtAOMobile = (TextBox)GVAuthorizedPersons.FooterRow.FindControl("txtMobile1");
        TextBox txtAOCity = (TextBox)GVAuthorizedPersons.FooterRow.FindControl("txtCity1");

        DataTable DataTableAOPerson = (DataTable)Session["myAOPersonsdata"];
        //if (DataTableAOPerson.Rows[0]["Mobile"].ToString().Length == 0)
        if (DataTableAOPerson.Rows[0]["Importer_AuthPerson"].ToString().Length == 0)
        {
            DataTableAOPerson.Rows.RemoveAt(0);
        }
        if (DataTableAOPerson.Select().ToList().Exists(row => row["Importer_AuthPerson"].ToString().Trim()+ row["Mobile"].ToString().Trim() == txtAOName.Text.Trim()+txtAOMobile.Text.Trim()))
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Person Details already exists, Please enter new Details.')", true);
        }
        else
        {
            DataTableAOPerson.Rows.Add(slno, txtAOName.Text, txtAODesignation.Text, txtAOEmail.Text, txtAOMobile.Text, txtAOCity.Text);
            slno++;
        }
        if (DataTableAOPerson.Rows.Count > 0)
        {
            GVAuthorizedPersons.DataSource = DataTableAOPerson;
            GVAuthorizedPersons.DataBind();
            txtAOName.Focus();
        }
    }

    void BindAOPersons()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the cha authorized person details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        if (Session["myAOPersonsdata"] != null)
            Session.Remove("myAOPersonsdata");
        dtAOPerson = new DataTable("Importer_Auth_Person");

        DataColumn CHA_Auth_Slno = new DataColumn("S_No", typeof(string));
        dtAOPerson.Columns.Add(CHA_Auth_Slno);

        DataColumn Importer_AuthPerson = new DataColumn("Importer_AuthPerson", typeof(string));
        dtAOPerson.Columns.Add(Importer_AuthPerson);

        DataColumn Designation = new DataColumn("Designation", typeof(string));
        dtAOPerson.Columns.Add(Designation);

        DataColumn Email = new DataColumn("Email", typeof(string));
        dtAOPerson.Columns.Add(Email);

        DataColumn Mobile = new DataColumn("Mobile", typeof(string));
        dtAOPerson.Columns.Add(Mobile);

        DataColumn City = new DataColumn("City", typeof(string));
        dtAOPerson.Columns.Add(City);

        Session["myAOPersonsdata"] = dtAOPerson;
        DataTable DataTableBranch = (DataTable)Session["myAOPersonsdata"];
        dtAOPerson.Rows.Add("", "", "", "", "");

        GVAuthorizedPersons.DataSource = dtAOPerson;
        GVAuthorizedPersons.DataBind();

    }

    protected void GVAuthorizedPersons_RowCommand1(object sender, GridViewCommandEventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

           // string Importer_AuthPerson = e.CommandArgument.ToString();
            string NameMobileno = e.CommandArgument.ToString();
            if (e.CommandName == "DeleteRow")
            {
                int a = 0;
                client.Open();
                DataTable myAOPersonsdata = (DataTable)Session["myAOPersonsdata"];
                foreach (DataRow dr in myAOPersonsdata.Rows)
                {
                    // string APName = dr["Importer_AuthPerson"].ToString();
                    // if (APName == Importer_AuthPerson)
                    //{
                    //    a = Convert.ToInt32(dr["S_No"].ToString());
                    //}
                    if (dr["Importer_AuthPerson"].ToString().Trim()+ ","+dr["Mobile"].ToString().Trim()== NameMobileno.Trim())
                    {
                        dr.Delete();
                        break;
                    }

                }
                myAOPersonsdata.AcceptChanges();
                // myAOPersonsdata.Rows.RemoveAt(a);
                a = 0;
                slno--;
                foreach (DataRow dr in myAOPersonsdata.Rows)
                {
                    dr["S_No"] = a++;
                }

                GVAuthorizedPersons.DataSource = myAOPersonsdata;
                GVAuthorizedPersons.DataBind();


                client.Close();
                if (myAOPersonsdata.Rows.Count < 1)
                {
                    BindAOPersons();
                }
                //int i = client.DeleteAOPersons(Importer_AuthPerson);
                client.Close();


            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string Str = Ex.Message + Ex.StackTrace;
            string ssn = "LGN";
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Str, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }

    protected void GVAuthorizedPersons_RowDataBound1(object sender, GridViewRowEventArgs e)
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
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (ValidateForm())
            {
                if ((Session["code"] != null && Session["code"] != "") && (Session["myAOPersonsdata"] != null && Session["myAOPersonsdata"] != ""))// created by nandan rai (21/08/2015) add only if condition if  if ((Session["code"] != null && Session["code"] != "") && (Session["myAOPersonsdata"] != null && Session["myAOPersonsdata"]!=""))
                {
                    if (hdn_fnd.Value == Session["code"].ToString())
                    {

                        QueryStringEncrypt objSecurityHelper = new QueryStringEncrypt();
                        Session["code"] = objSecurityHelper.GetRandomString();
                        hdn_fnd.Value = Session["code"].ToString();

                        client.Open();
                        ImporterDataTypes myprop = new ImporterDataTypes();
                        DataTable mydtAODetails = null;
                        mydtAODetails = new DataTable();
                        mydtAODetails = (DataTable)Session["myAOPersonsdata"];
                        DataSet dsAODetails = null;
                        dsAODetails = new DataSet();
                        dsAODetails.Tables.Add(mydtAODetails.Copy());
                        string xmlbranch = dsAODetails.GetXml();
                        myprop.IECODE = txtIECode.Text.Replace("'", "");
                        myprop.DateofIssue = txtIssueDate.Text.Replace("'", "");

                        myprop.ValidUpto = "Lifetime Validity";
                        myprop.IssueLocation = txtIssuedLocation.Text.Replace("'", "");
                        myprop.ImporterName = "";
                        myprop.ComapnyName = txtCompyName.Text.Replace("'", "");
                        myprop.ImpAdd1 = txtImpoterAdd1.Text.Replace("'", "");
                        myprop.City = txtCityName.Text.Replace("'", "");
                        myprop.State = ddlState.SelectedValue.Replace("'", "");
                        myprop.PIN = txtPinCode.Text.Replace("'", "");
                        myprop.Email = txtEmail.Text.Replace("'", "");
                        myprop.Mobile = txtMobile.Text.Replace("'", "");
                        myprop.VatNo = txtVatNo.Text.Replace("'", "");
                        myprop.CSTNo = txtCstNo.Text.Replace("'", "");
                        myprop.PANNo = Importer_ImpReg.DecryptStringAES(hdnPanNo.Value);
                        myprop.TelePhone = txtTelephone.Text.Replace("'", "");
                        myprop.Std_Code = txtStd.Text.Replace("'", "");
                        myprop.date_of_Estd = txtDateofEstd.Text.Replace("'", "");

                        myprop.MDImpName = "";
                        myprop.MDState_Code = "";
                        myprop.MDComapnyName = txtMDCompanyName.Text.Replace("'", "");
                        myprop.MDAddress = txtMDImpoterAdd1.Text.Replace("'", "");
                        myprop.MDCity = txtMDCityName.Text.Replace("'", "");
                        myprop.MDState = ddlMDState.SelectedValue.Replace("'", "");
                        myprop.MDPIN = txtMDPinCode.Text.Replace("'", "");
                        myprop.MDEmail = txtMDEmail.Text.Replace("'", "");
                        myprop.MDMobile = txtMDMobile.Text.Replace("'", "");
                        myprop.MDVAT = txtMDVatNo.Text.Replace("'", "");
                        myprop.MDCST = txtMDCstNo.Text.Replace("'", "");
                        myprop.MDPANNo = txtMDPanNo.Text.Replace("'", "");
                        myprop.MDTelephone = txtMDTelephone.Text.Replace("'", "");
                        myprop.MDStd = txtMDStd.Text.Replace("'", "");
                        myprop.MDDateEST = txtMDDateofEstd.Text.Replace("'", "");


                        myprop.XMLRCMC_Branch = xmlbranch;
                        ImporterDataTypes obj = client.CreateNewUser(myprop);
                        UpdateLoginDetails();
                        client.Close();

                        Session["User_ID"] = txtIECode.Text;
                        Session["Password"] = txtPass.Value;

                        string Subject = "Registration Application - WCCB Import Clearance System";
                        StringBuilder str = new StringBuilder();
                        StringBuilder MailMsg = new StringBuilder();
                        MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                        MailMsg.AppendFormat("Dear " + txtCompyName.Text);
                        MailMsg.AppendFormat("<br/>Your Registration with WCCB Import Clearance System has been successfull, <br/> Your login Credentials are as follows :<br/><br/> ");
                        MailMsg.AppendFormat("<table align=center width=100% cellpadding=1 cellspacing=1  border=thin border-color=#000000>");

                        MailMsg.AppendFormat("<tr>");
                        MailMsg.AppendFormat("<td>Name : " + txtCompyName.Text + "</td><td> User ID : " + txtIECode.Text + "</td><td> Password : " + "password" + "</td><td>UserType : Importer</td>");
                        MailMsg.AppendFormat("</tr>");

                        MailMsg.AppendFormat("</table>");
                        MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ");
                        MailMsg.AppendFormat("<br/>-----------------------");
                        MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
                        MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
                        MailMsg.AppendFormat("</font>");
                        SendMail objMail = new SendMail();
                        objMail.Mail(txtEmail.Text, Subject, MailMsg.ToString());
                        Session["MSG"] = "Registration SUCCESSFULL !!! Your login details has been sent to the email address you provided during registration. Thank You.";
                        SC_DIV.Visible = true;
                        lbl_Success.Text = Session["MSG"].ToString();
                        btnSubmit.Visible = false;
                        Btn_Login.Visible = true;
                        //Response.Redirect("~/Success.aspx");

                        lbl_ER4.Text = "";
                        ER4.Visible = false;

                    }
                    else
                    {
                        Response.Redirect("~/error.htm");
                    }
                }// end nandan rai  
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = "LGN";
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            //Session["MSG"] = "Due to some technical difficulties your registration was NOT SUCCESSFULL, Please try again later.Thank You";
            //Response.Redirect("~/Error.aspx");
        }


    }

    bool ValidateForm()
    {
        /// <summary>
        /// Purpose                     : This Function is used to validate the form data.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        ER4.Visible = false;
        lbl_ER4.Text = "";
        bool flag = true;

        if (txtIssueDate.Text != "")
        {

            string IssueDate = txtIssueDate.Text.ToString();
            string CurDate = DateTime.Today.ToString("dd/MM/yyyy");

            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";

            DateTime IssueDt = DateTime.Parse(IssueDate, format);
            DateTime CurrentDate = DateTime.Parse(CurDate, format);

            if (IssueDt > CurrentDate)
            {
                flag = false;
                lbl_ER4.Text = "Date of issue cannot be later than today's date.";
            }
        }

        if (txtIssuedLocation.Text == "" || txtIssueDate.Text == "" || txtCompyName.Text == "" || txtDateofEstd.Text == "" || txtCityName.Text == "" || txtTelephone.Text == "" || txtPinCode.Text == "" || txtEmail.Text == "" || txtMobile.Text == "" || txtAnswer.Text == "" || drpQuestion.SelectedValue.ToString() == "0")
        {
            flag = false;
            ER4.Visible = true;
            lbl_ER4.Text = "All fiels with Mark as * are mandatory. Please enter the respective values then click on submit button.";

        }

        if (txt_Captcha.Text.ToString() != this.Session["CaptchaImageText"].ToString().Trim())
        {

            flag = false;
            ER4.Visible = true;
            lbl_ER4.Text = "Please enter the valid Characters as shown in the Image";
        }
         return flag;
    }

    void UpdateLoginDetails()
    {
        /// <summary>
        /// Purpose                     : This Function is used to update the user login details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        //Page.ClientScript.RegisterStartupScript(Page.GetType(), "my", "convertTomd5_processIMP();", true);
        string pass = "";
        int j = 0;
        j = fssai.Value.Length - 16;
        //pass = fssai.Value.Substring(8, j);
        pass = "bf67bfac29468572782f168de89e42a8"; 
        try
        {


            client.Open();
            ImporterDataTypes objFSSAI = new ImporterDataTypes();
            string AppNo = txtIECode.Text;
            objFSSAI.IECODE = AppNo;
            objFSSAI.UserID = AppNo;
            objFSSAI.Password = pass;
            objFSSAI.PasswordOrg = txtPass.Value;
            objFSSAI.SecurityQuestion = drpQuestion.SelectedItem.Text.ToString();
            objFSSAI.SecurityAnswer = txtAnswer.Text.Replace("'", "").ToString();

            int i = client.UpdateImporterLoginDetails(objFSSAI);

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

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }

    bool CheckToRCMCData()
    {
        /// <summary>
        /// Purpose                     : This Function is used to check the IEcode which is already exists in FICS database.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>

        bool iecodeexist = false;
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            iecodeexist = client.GetIECODEExist(txtIECODE1.Text.ToString());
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

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


        return iecodeexist;
    }

    void BindIECodeDATAFromDGFT()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the IEcode from DGFT.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>

        ER1.Visible = false;
        lbl_ER1.Text = "";

        IecValidation objiec = new IecValidation();
        IecValidation.IECODEInfo MyData = objiec.RequestValidationIMP(txtIECODE1.Text, txtNameThree.Text);
        if (MyData.ToString() == "SERVER NOT AVAILABLE" || MyData.errorDesc != null)
        {
            string MyData1 = objiec.RequestValidationDgft(txtIECODE1.Text, txtNameThree.Text);
            if (MyData1.ToString() == "SERVER NOT AVAILABLE")
            {
                ER1.Visible = true;
                lbl_ER1.Text = "Sorry! We are facing some technical difficulties while validating your IE Code in DGFT Database, Please try again later.";
            }
            else if (MyData.errorDesc != null)
            {
                ER1.Visible = true;
                lbl_ER1.Text = "IEC Not Found";

            }
            else
            {
                FilterAndSave(MyData1);

            }

        }
        else
        {
            FilterAndSave(MyData);

        }

    }

    public void FilterAndSave(IecValidation.IECODEInfo strResHTML)
    {
        /// <summary>
        /// Purpose                     : This function is used to filter the IEcode which is coming from DGFT.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        ER1.Visible = false;
        lbl_ER1.Text = "";
        IecValidation objie = new IecValidation();
        //string strHtmlRemove = RemoveHTML(strResHTML.ToString());
        //if (strHtmlRemove == "Invalid")
        //{
        //    ER1.Visible = true;
        //    lbl_ER1.Text = "It appears that you have entered an Invalid IECODE/Name, Please try again.";


        //}
        //else
        //{
        //Regex r = new Regex(@"\s+");
        //strHtmlRemove = r.Replace(strHtmlRemove, @" ");
        SaveDetailToDB(strResHTML);

        tbl1.Visible = false;
        tbl2.Visible = true;
        btnCancel.Visible = true;

        //}
    }

    private string RemoveHTML(string strHTML)
    {
        /// <summary>
        /// Purpose                     : This function is used to remove the html unused tag.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        ER1.Visible = false;
        lbl_ER1.Text = "";
        string strOutput = "Invalid";

        try
        {
            int searchIndex = strHTML.IndexOf("Importer Exporter Code");
            int readUpToIndex = strHTML.IndexOf("Directors");
            int charToRead = (readUpToIndex - searchIndex);
            if (searchIndex < 0 || readUpToIndex < 0)
            {
                strOutput = "Invalid";
                ER1.Visible = false;
                lbl_ER1.Text = "No Data Available With DGFT For The Given IEC " + txtIECODE1.Text;

            }
            else
            {
                strHTML = strHTML.Substring(searchIndex, charToRead).Replace("<BR>", "~");

                Regex objregex = new Regex("<(.|\n)+?>");

                strOutput = objregex.Replace(strHTML, " ");
            }
        }
        catch (Exception ex)
        {

        }

        return strOutput;
    }

    public void SaveDetailToDB(IecValidation.IECODEInfo strResult)
    {
        /// <summary>
        /// Purpose                     : This function is used to insert the IEcode into FICS Database which is coming from DGFT.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        //List<string> strDataList = new List<string>();


        //try
        //  {
        //    int startIndex = 0;
        //    int endIndex = 0;
        //    int charToRead = 0;
        //    string strData = "";


        //    //Get IEC Code
        //    startIndex = strResult.IndexOf("IEC");
        //    endIndex = strResult.IndexOf("IEC Allotment Date");
        //    charToRead = endIndex - startIndex;

        //    if (startIndex < 0 || endIndex < 0)
        //    {

        //        txtIECode.Text = "";
        //    }
        //    else
        //    {
        //        strData = strResult.Substring((startIndex + "IEC :".Length), (charToRead - "IEC :".Length));

        //        txtIECode.Text = strData.TrimEnd().TrimStart();
        //        strData = "";
        //    }
        //    startIndex = strResult.IndexOf("IEC Allotment Date");
        //    endIndex = strResult.IndexOf("File Number");
        //    charToRead = endIndex - startIndex;

        //    if (startIndex < 0 || endIndex < 0)
        //    {

        //        txtIssueDate.Text = "";
        //    }
        //    else
        //    {
        //        strData = strResult.Substring((startIndex + "IEC Allotment Date :".Length), (charToRead - "IEC Allotment Date :".Length));
        //        strData = strData.Replace('.', '/');

        //        txtIssueDate.Text = strData.TrimEnd().TrimStart();
        //        strData = "";
        //    }
        //    startIndex = strResult.IndexOf("File Number");
        //    endIndex = strResult.IndexOf("File Date");
        //    charToRead = endIndex - startIndex;

        //    if (startIndex < 0 || endIndex < 0)
        //    {


        //    }
        //    else
        //    {
        //        strData = strResult.Substring((startIndex + "File Number :".Length), (charToRead - "File Number :".Length));

        //        strData = "";
        //    }
        //    //startIndex = strResult.IndexOf("File Date");
        //    //endIndex = strResult.LastIndexOf("IEC :");
        //    //charToRead = endIndex - startIndex;

        //    //if (startIndex < 0 || endIndex < 0)
        //    //{
        //    //    // strDataList.Add(null);
        //    //}
        //    //else
        //    //{
        //    //    strData = strResult.Substring((startIndex + "File Date :".Length), (charToRead - "File Date :".Length));
        //    //    strData = strData.Replace('.', '/');

        //    //    strData = "";
        //    //}
        //    startIndex = strResult.IndexOf("Party Name and Address");
        //    endIndex = strResult.LastIndexOf("Phone No");
        //    charToRead = endIndex - startIndex;

        //    if (startIndex < 0 || endIndex < 0)
        //    {

        //    }
        //    else
        //    {
        //        strData = strResult.Substring((startIndex + "Party Name and Address :".Length), (charToRead - "Party Name and Address :".Length));
        //        endIndex = strData.IndexOf('~');
        //        string name = strData.Substring(0, strData.IndexOf('~'));

        //        txtCompyName.Text = name.TrimEnd().TrimStart();


        //        startIndex = endIndex;
        //        if (startIndex > 0)
        //        {
        //            try
        //            {
        //                int len = strData.IndexOf("PIN-");
        //                len = len - startIndex;
        //                string Address = strData.Substring(startIndex, len);
        //                txtImpoterAdd1.Text = Address.Replace("~", "").TrimEnd().TrimStart();
        //            }
        //            catch (Exception ex)
        //            {

        //            }
        //        }


        //        startIndex = strData.IndexOf("PIN-");
        //        if (startIndex > 0)
        //        {
        //            string pin = strData.Substring(startIndex + "PIN-".Length, 6);

        //            txtPinCode.Text = pin.TrimEnd().TrimStart();
        //        }
        //        else
        //        {

        //        }
        //    }

        //    strData = "";

        //    startIndex = strResult.IndexOf("Phone No");
        //    endIndex = strResult.IndexOf("e_mail");
        //    charToRead = endIndex - startIndex;

        //    if (startIndex < 0 || endIndex < 0)
        //    {

        //    }
        //    else
        //    {
        //        strData = strResult.Substring((startIndex + "Phone No :".Length), (charToRead - "Phone No :".Length));
        //        strData = strData.Replace("-", "");

        //        txtTelephone.Text = strData.TrimEnd().TrimStart();
        //        strData = "";
        //    }
        //    startIndex = strResult.IndexOf("e_mail");
        //    endIndex = strResult.IndexOf("Exporter Type");
        //    charToRead = endIndex - startIndex;

        //    if (startIndex < 0 || endIndex < 0)
        //    {

        //    }
        //    else
        //    {
        //        strData = strResult.Substring((startIndex + "e_mail :".Length), (charToRead - "e_mail :".Length));

        //        txtEmail.Text = strData.TrimEnd().TrimStart();
        //        strData = "";
        //    }
        //    startIndex = strResult.IndexOf("Exporter Type");
        //    endIndex = strResult.IndexOf("Date of Establishment");
        //    charToRead = endIndex - startIndex;

        //    if (startIndex < 0 || endIndex < 0)
        //    {

        //    }
        //    else
        //    {
        //        strData = strResult.Substring((startIndex + "Exporter Type :".Length), (charToRead - "Exporter Type :".Length));
        //        strData = strData.Substring(1, 2);


        //        strData = "";
        //    }
        //    startIndex = strResult.IndexOf("Date of Establishment");
        //    endIndex = strResult.LastIndexOf("BIN");
        //    charToRead = endIndex - startIndex;

        //    if (startIndex < 0 || endIndex < 0)
        //    {

        //    }
        //    else
        //    {
        //        strData = strResult.Substring((startIndex + "Date of Establishment :".Length), (charToRead - "Date of Establishment :".Length));
        //        strData = strData.Replace('.', '/');

        //        txtDateofEstd.Text = strData.TrimEnd().TrimStart();
        //        strData = "";
        //    }
        //    startIndex = strResult.IndexOf("BIN (PAN+Extension)");
        //    endIndex = strResult.LastIndexOf("PAN ISSUE DATE");
        //    charToRead = endIndex - startIndex;

        //    if (startIndex < 0 || endIndex < 0)
        //    {
        //        //strDataList.Add(null);
        //    }
        //    else
        //    {
        //        strData = strResult.Substring((startIndex + "BIN (PAN+Extension) :".Length), (charToRead - "BIN (PAN+Extension) :".Length));
        //        strData = strData.Replace('.', '/');
        //        //strDataList.Add(strData);
        //        txtPanNo.Text = strData.Substring(1, 10).TrimEnd().TrimStart();
        //        strData = "";
        //    }
        //    // Nature of concern
        //    startIndex = strResult.IndexOf("Nature Of Concern");
        //    endIndex = strResult.IndexOf("Banker Detail");
        //    charToRead = endIndex - startIndex;

        //    if (startIndex < 0 || endIndex < 0)
        //    {
        //        strDataList.Add(null);
        //    }
        //    else
        //    {
        //        strData = strResult.Substring((startIndex + "Nature Of Concern :".Length), (charToRead - "Nature Of Concern :".Length));
        //        strData = strData.Substring(2, (strData.Length - 2));
        //        strDataList.Add(strData);
        //        strData = "";
        //    }
        //    //Banker Name
        //    startIndex = strResult.IndexOf("Banker Detail");
        //    endIndex = strResult.Length;
        //    charToRead = endIndex - startIndex;

        //    if (startIndex < 0 || endIndex < 0)
        //    {
        //        //strDataList.Add(null);

        //    }
        //    else
        //    {
        //        strData = strResult.Substring((startIndex + "Banker Detail :".Length), (charToRead - "Banker Detail :".Length));
        //        endIndex = strData.IndexOf(',');
        //        string bankername = strData.Substring(0, strData.IndexOf(','));
        //    }
        //    strData = "";

        var issueDate = "";
        var date = strResult.iecModificationDate;
        var date1 = strResult.iecModificationDate;
        var dt = date.Length;
        if (date.Length == 8)
        {
            for (var i = 0; i < date.Length; i++)
            {
                if (i == 1)
                {
                    issueDate += date1[i] + ".";
                }
                else if (i == 3)
                {
                    issueDate += date1[i] + ".";
                }
                else
                {
                    issueDate += date1[i];
                }

            }
            strResult.iecModificationDate = issueDate;
        }

        issueDate = "";
        date = strResult.iecIssueDate;
        date1 = strResult.iecIssueDate;
        if (date.Length == 8)
        {
            for (var i = 0; i < date.Length; i++)
            {
                if (i == 1)
                {
                    issueDate += date1[i] + ".";
                }
                else if (i == 3)
                {
                    issueDate += date1[i] + ".";
                }
                else
                {
                    issueDate += date1[i];
                }

            }
            strResult.iecIssueDate = issueDate;


        }
        txtDateofEstd.Text = strResult.iecModificationDate;
        txtIssueDate.Text = strResult.iecIssueDate;
        txtCompyName.Text = strResult.entityName;
        txtImpoterAdd1.Text = strResult.add1 + strResult.add2;
        txtCityName.Text = strResult.city;
        ddlState.DataTextField = strResult.state;
        txtPinCode.Text = strResult.pin;
        txtPanNo.Text = strResult.pan;
    }

    void getIECode()
    {
        /// <summary>
        /// Purpose :  This Function is used to bind IECode .
        /// Page Name : ..Importer\ImpReg.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        txtIECode.Text = txtIECODE1.Text;
        txtIECode.Enabled = false;
    }

    void GetIECODEDetail()
    {
        /// <summary>
        /// Purpose                     : This Function is used to get the IECode details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        ER1.Visible = false;
        lbl_ER1.Text = "";
        WebClient client = new WebClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            Stream data = client.OpenRead(ConnectToWebConfig.myDGFTURL + "?iecode2=" + txtIECODE1.Text.ToString() + "&Submit=Submit");

            StreamReader reader = new StreamReader(data);
            string myresponse = reader.ReadToEnd();
            myresponse = myresponse.Substring(48);
            if (myresponse == "IECODE DOES NOT EXIST") // show error message
            {
                ER1.Visible = true;
                lbl_ER1.Text = "IECODE DOES NOT EXIST";

            }
            else // Bind Detail to Controls
            {
                string[] wholedata;
                wholedata = myresponse.ToString().Split('|');
                string iecode_dgft, name_dgft, add1_dgft, add2_dgft, cist_dgft, pin_dgft;
                string tel_dgft, email_dgft, date_est_dgft, iec_aldt_dgft, exp_type_dgft;
                string exp_othr_dgft, exp_pan_dgft, pan_issue_dgft, pan_date_dgft, nat_firm_dgft;
                string nat_othr_dgft, exp_bknm_dgft, exp_acty_dgft, exp_acno_dgft, file_num_dgft;
                string date_rec_dgft, iec_stat_dgft, dat_modi_dgft, tran_sts_dgft, eth_numb_dgft;
                string brn_code_dgft, brn_add1_dgft, brn_add2_dgft, brn_cist_dgft, brn_pinc_dgft;
                string brn_stat_dgft, dir_code_dgft, dir_name_dgft, dir_fnam_dgft, dir_add1_dgft;
                string dir_add2_dgft, dir_cist_dgft, dir_pinc_dgft, dir_phon_dgft;


                if (wholedata.GetUpperBound(0) < 5)
                {
                    ER1.Visible = true;
                    lbl_ER1.Text = "Unable to connect to DGFT Server. Please try again after some time.";
                    //lblMessage.Text = "Unable to connect to DGFT Server. Please try again after some time.";
                }
                else
                {
                    iecode_dgft = wholedata[0].ToString().Replace("^", " ");
                    txtIECode.Text = iecode_dgft;
                    txtIECode.Enabled = false;

                    name_dgft = wholedata[1].ToString().Replace("^", " ");
                    txtCompyName.Text = name_dgft;
                    //txtCompName.Enabled = false;

                    if (iecode_dgft.ToString().Length != 10)
                    {
                        ER1.Visible = true;
                        lbl_ER1.Text = "Please enter correct IECode.";
                        //lblMessage.Text = "Please enter correct IECode.";
                    }
                    else if (txtCompyName.Text.Length == 0)
                    {
                        ER1.Visible = true;
                        lbl_ER1.Text = "Enter First 3 letters of your company name.";
                        //lblMessage.Text = "Unable to connect to DGFT Server. Please try again after some time.";
                    }
                    else
                    {
                        tbl1.Visible = false;
                        tbl2.Visible = true;



                        add1_dgft = wholedata[2].ToString().Replace("^", " ");
                        add2_dgft = wholedata[3].ToString().Replace("^", " ");
                        txtImpoterAdd1.Text = add1_dgft + "  " + add2_dgft;


                        cist_dgft = wholedata[4].ToString().Replace("^", " ");
                        txtCityName.Text = cist_dgft;

                        pin_dgft = wholedata[5].ToString().Replace("^", " ");
                        txtPinCode.Text = pin_dgft;

                        tel_dgft = wholedata[6].ToString().Replace("^", " ");
                        txtTelephone.Text = tel_dgft;

                        email_dgft = wholedata[7].ToString().Replace("^", " ");
                        txtEmail.Text = email_dgft;

                        date_est_dgft = wholedata[8].ToString().Replace("^", " ").Replace("..", "/");
                        txtDateofEstd.Text = date_est_dgft;

                        iec_aldt_dgft = wholedata[9].ToString().Replace("^", " ");
                        txtIssueDate.Text = iec_aldt_dgft;

                        exp_type_dgft = wholedata[10].ToString().Replace("^", " ");


                        exp_othr_dgft = wholedata[11].ToString().Replace("^", " ");


                        exp_pan_dgft = wholedata[12].ToString().Replace("^", " ");
                        txtPanNo.Text = exp_pan_dgft;

                        pan_issue_dgft = wholedata[13].ToString().Replace("^", " ");
                        pan_date_dgft = wholedata[14].ToString().Replace("^", " ");

                        nat_firm_dgft = wholedata[15].ToString().Replace("^", " ");



                        nat_othr_dgft = wholedata[16].ToString().Replace("^", " ");

                        exp_bknm_dgft = wholedata[17].ToString().Replace("^", " ");

                        exp_acty_dgft = wholedata[18].ToString().Replace("^", " ");


                        exp_acno_dgft = wholedata[19].ToString().Replace("^", " ");


                        file_num_dgft = wholedata[20].ToString().Replace("^", " ");

                        date_rec_dgft = wholedata[21].ToString().Replace("^", " ");

                        iec_stat_dgft = wholedata[22].ToString().Replace("^", " ");


                        dat_modi_dgft = wholedata[23].ToString().Replace("^", " ");

                        tran_sts_dgft = wholedata[24].ToString().Replace("^", " ");
                        eth_numb_dgft = wholedata[25].ToString().Replace("^", " ");
                        brn_code_dgft = wholedata[26].ToString().Replace("^", " ");
                        brn_add1_dgft = wholedata[27].ToString().Replace("^", " ");
                        brn_add2_dgft = wholedata[28].ToString().Replace("^", " ");
                        brn_cist_dgft = wholedata[29].ToString().Replace("^", " ");
                        brn_pinc_dgft = wholedata[30].ToString().Replace("^", " ");
                        brn_stat_dgft = wholedata[31].ToString().Replace("^", " ");
                        dir_code_dgft = wholedata[32].ToString().Replace("^", " ");
                        dir_name_dgft = wholedata[33].ToString().Replace("^", " ");
                        dir_fnam_dgft = wholedata[34].ToString().Replace("^", " ");
                        dir_add1_dgft = wholedata[35].ToString().Replace("^", " ");
                        dir_add2_dgft = wholedata[36].ToString().Replace("^", " ");
                        dir_cist_dgft = wholedata[37].ToString().Replace("^", " ");
                        dir_pinc_dgft = wholedata[38].ToString().Replace("^", " ");
                        dir_phon_dgft = wholedata[39].ToString().Replace("^", " ");

                    }
                }
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = "LGN";
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }

        finally
        {
           // CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    protected void btnWithDgft_Click1(object sender, EventArgs e)
    {
        ER1.Visible = false;
        lbl_ER1.Text = "";
        try
        {
            if (hdn_fnd.Value == Session["code"].ToString())
            {

                QueryStringEncrypt objSecurityHelper = new QueryStringEncrypt();
                Session["code"] = objSecurityHelper.GetRandomString();
                hdn_fnd.Value = Session["code"].ToString();
                string myIECODE = txtIECODE1.Text.ToString();

                if (myIECODE.ToString().Length == 10)
                {
                    // check in database
                    if (!CheckToRCMCData() || txtIECODE1.Text == "1234567890")  //if IECODE not found in existing Database
                    {
                        if (txtNameThree.Text.Length != 0)
                        {
                            BindIECodeDATAFromDGFT();

                        }
                        else
                        {

                        }

                        getIECode();
                    }
                    else
                    {
                        ER1.Visible = true;
                        lbl_ER1.Text = "IECode already registered with WCCB.";
                        //lblMessage.Text = "IECode already registered with FSSAI.";
                    }
                }
                else
                {
                    ER1.Visible = true;
                    lbl_ER1.Text = "Please enter correct IECode.";
                    //lblMessage.Text = "Please enter correct IECode.";
                }
                if (txtIECODE1.Text.Length < 10)
                {
                    ER1.Visible = true;
                    lbl_ER1.Text = "IECODE must be minimum 10 digits long.";
                    //lblMessage.Text = "IECODE must be minimum 10 digits long.";
                }
            }
            else
            {
                Response.Redirect("~/error.htm");
            }

        }
        catch (Exception ex)
        {
            ER1.Visible = true;
            lbl_ER1.Text = "Error : " + ex.Message.ToString();
            //lblMessage.Text = "Error : " + ex.Message.ToString();
        }
    }

    protected void Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Home.aspx");
    }
    protected void Btn_Login_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Home.aspx");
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
