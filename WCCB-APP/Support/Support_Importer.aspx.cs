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
using FSSAI_Support;
using Email;
using System.Text;

public partial class Support_Support_Importer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            getrandom_number();
            Bind_Importer();
            Bind_Importer_Security();// ------------added by jitendra as on 06_Feb-2014
            txtMobile.Visible = false;
            txtEmail.Visible = false;
            txtPhone.Visible = false;
            txtPhoneStd.Visible = false;
            DIV_ER.Visible = false;// ------------added by jitendra as on 06_Feb-2014
        }
 
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        btnEdit.Visible = false;
        btnUpdate.Visible = true;

        txtMobile.Visible = true;
        txtEmail.Visible = true;
        txtPhone.Visible = true;
        txtPhoneStd.Visible = true;

        lblMobile.Visible = false;
        lblEmail.Visible = false;
        lblPhone.Visible = false;
        lblPhonestd.Visible = false;

        DIV1.Visible = false;
        DIV2.Visible = false;
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        FSSAI_SupportClient support = new FSSAI_SupportClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            support.Open();
            string iecode = lblIECODE.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string phonestd = txtPhoneStd.Text.Trim();            
            string mobile = txtMobile.Text.Trim();
            // Update By Jitendra as on 06-Feb-2014/////
            if (phone == string.Empty && mobile == string.Empty)
            { DIV_ER.Visible = true; lbl_Error.Text = "Plesae enter atleast mobile or phone number"; return; }
            else
            {
                DIV_ER.Visible = false;
                string inserted = support.Update_Importer_Contact(iecode, email, phone, phonestd, mobile);
            }

          //*****************************************************///
            support.Close();
            DIV_SC.Visible = true;
            lbl_Success.Visible = true;
            lbl_Success.Text = "Contact's Updated Successfully";
            btnEdit.Visible = true;
            btnUpdate.Visible = false;
     

            lblMobile.Text = txtMobile.Text.Trim();
            lblEmail.Text = txtEmail.Text.Trim();
            lblPhone.Text = txtPhone.Text.Trim();
            lblPhonestd.Text = txtPhoneStd.Text.Trim();


            txtMobile.Visible = false;
            txtEmail.Visible = false;
            txtPhone.Visible = false;
            txtPhoneStd.Visible = false;

            lblMobile.Visible = true;
            lblEmail.Visible = true;
            lblPhone.Visible = true;
            lblPhonestd.Visible = true;


            DIV1.Visible = false;
            DIV2.Visible = false;

        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            DIV_ER.Visible = true;
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref support);

            CF.WCFProxyHandlingContracts(ref LGN);
            // ds.Dispose();

        }
    }
    void Bind_Importer()
    {
        FSSAI_SupportClient support = new FSSAI_SupportClient();
        string iecode = Session["search_iecode"].ToString().Trim();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            support.Open();
            ds = support.Bind_Importer_Single(iecode);
            lblCompany.Text = ds.Tables[0].Rows[0]["ComapnyName"].ToString();
            lblIECODE.Text = ds.Tables[0].Rows[0]["IECODE"].ToString().Trim();
            lblIssue.Text = ds.Tables[0].Rows[0]["IssueDate"].ToString();
            lblValidupto.Text = ds.Tables[0].Rows[0]["valid"].ToString();
            lblAddress.Text = ds.Tables[0].Rows[0]["ImpAddress"].ToString();
            txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            lblEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();

            txtMobile.Text = ds.Tables[0].Rows[0]["mobile"].ToString();
            lblMobile.Text = ds.Tables[0].Rows[0]["mobile"].ToString();
            lblImpname.Text = ds.Tables[0].Rows[0]["Impname"].ToString();
          
            lblCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
            lblState.Text = ds.Tables[0].Rows[0]["State_name"].ToString();

            txtPhone.Text = ds.Tables[0].Rows[0]["TelePhone"].ToString().Trim();
            lblPhone.Text = ds.Tables[0].Rows[0]["TelePhone"].ToString().Trim();
            txtPhoneStd.Text = ds.Tables[0].Rows[0]["StdCode"].ToString().Trim();
            lblPhonestd.Text = ds.Tables[0].Rows[0]["StdCode"].ToString().Trim();

            lblLicence_Pass.Text = ds.Tables[0].Rows[0]["IECODE"].ToString().Trim();                       

            support.Close();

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
            CF.WCFProxyHandlingContracts(ref support);
            CF.WCFProxyHandlingContracts(ref LGN);           
        }
    }

    /// <summary>
    /// Purpose                     : To bind the Importer Security.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2014
  
    /// Modification History        : Comments Added by Jitendra on 06-02-2014
    /// </summary>
    void Bind_Importer_Security()
    {
        FSSAI_SupportClient support = new FSSAI_SupportClient();
        string iecode = Session["search_iecode"].ToString().Trim();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            support.Open();
            ds = support.Bind_Importer_Security(iecode);
            lblUserId.Text=ds.Tables[0].Rows[0]["UserID"].ToString();
            //lblPass.Text = ds.Tables[0].Rows[0]["PasswordOld"].ToString();
            lblPass.Text = Convert.ToString(ViewState["passwordold"]);
            lblSecurityQue.Text=ds.Tables[0].Rows[0]["SecQuestion"].ToString();
            lblSecurityAns.Text=ds.Tables[0].Rows[0]["SecAnswer"].ToString();
            lblActiveFlag.Text = ds.Tables[0].Rows[0]["Active"].ToString();
            lblUserType.Text=ds.Tables[0].Rows[0]["UserType"].ToString();
            support.Close();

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
            CF.WCFProxyHandlingContracts(ref support);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void btnEmail_Click(object sender, EventArgs e)
    {
        if (txtEmail.Text.Trim() != "")
        {
            FSSAI_SupportClient support = new FSSAI_SupportClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            DataSet ds = new DataSet();
            try
            {
                support.Open();
                string iecode = lblIECODE.Text.Trim();
                string password = txtpwd.Value.Substring(8, 32).ToString().Replace("'", "''");
                string passwordold = hdn_pwd.Value.Trim();

                string inserted_flag = support.Update_Cha_password(iecode, password, passwordold);
                ViewState["passwordold"] = passwordold.ToString();
                support.Close();
                Send_Email();
                Bind_Importer();
                Bind_Importer_Security();// ------------added by jitendra as on 06_Feb-2014
                DIV2.Visible = true;
                lblEmail_Su.Text = "Password for Licence No: " + iecode + " was reset and login details was communicated to the user on email address " + txtEmail.Text;

            }
            catch (Exception Ex)
            {
                string PageName = System.IO.Path.GetFileName(Request.Path);
                string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
                string ssn = Session["USERTYPE"].ToString();
                LGN.Open();
                int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
                LGN.Close();
                DIV_ER.Visible = true;
            }

            finally
            {
                CF.WCFProxyHandlingContracts(ref support);

                CF.WCFProxyHandlingContracts(ref LGN);
                // ds.Dispose();

            }
        }
        else
        {

            lbl_email_fl.Text = "Please Update Importer's Email First to Change Password";
        }
        DIV_ER.Visible = false;
        DIV_SC.Visible = false;
    }
    void getrandom_number()
    {      
        var chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        //var result = new string(Enumerable.Repeat(chars, 8).Select(s => s[random.Next(s.Length)]).ToArray());
        var result = "fics@123";
        txtpwd.Value = result;
        hdn_pwd.Value = result;
    }
    void Send_Email()
    {
        EmailClient support = new EmailClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            support.Open();
            string iecode = lblIECODE.Text.Trim();
            string password = hdn_pwd.Value.Trim();
            string email = txtEmail.Text.Trim();
            string subject = "FSSAI: New password for your Account " + iecode;
            string message = "Dear IMPORTER";
            message = message + "<br>We have received a password change request for the user associated with Licence no: " + iecode;
            message = message + "<br>Your password has been reset and new login details are given below.";
            message = message + "<br>If you have not initiated any password change request please conatct to FSSAI";
            message = message + "<br>New Login Details are:";
            message = message + "<br>IECODE " + iecode;
            message = message + "<br>New Password: " + hdn_pwd.Value;
            message = message + "<br>";
            message = message + "<br>Thanks";
            message = message + "<br>";


            bool inserted_flag = support.Mail(email, subject, message);

            support.Close();

        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            DIV_ER.Visible = true;
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref support);

            CF.WCFProxyHandlingContracts(ref LGN);
            // ds.Dispose();

        }
    }
}
