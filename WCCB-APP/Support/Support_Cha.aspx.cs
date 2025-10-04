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

public partial class Support_Support_Cha : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
       
        if (!IsPostBack)
        {
            Bind_port();
          
            Bind_Cha();
            Bind_CHA_Security();// ------------added by jitendra as on 06_Feb-2014
            getrandom_number();
            txtPhone.Visible = false;
            txtPhoneStd.Visible = false;
            txtFax.Visible = false;
            txtFaxStd.Visible = false;
            txtEmail.Visible = false;
            txtMobile.Visible = false;
        }
        
    }

    void Bind_Cha()
    {
        FSSAI_SupportClient support = new FSSAI_SupportClient();
        string licenceno = Session["search_licence"].ToString();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            support.Open();
            ds = support.Bind_CHA_Single(licenceno);
            lblCompany.Text = ds.Tables[0].Rows[0]["Company"].ToString();
            lblLicenceno.Text = ds.Tables[0].Rows[0]["CHA_LicenceNo"].ToString().Trim();
            lblIssue.Text = ds.Tables[0].Rows[0]["issue"].ToString();
            lblValidupto.Text = ds.Tables[0].Rows[0]["valid"].ToString();
            lblAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
            txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            lblemail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            txtMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
            lblMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
            lblStatus.Text = ds.Tables[0].Rows[0]["status"].ToString();
            lblRemark.Text = ds.Tables[0].Rows[0]["AORemark"].ToString();
            lblCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
            lblState.Text = ds.Tables[0].Rows[0]["state_name"].ToString();
            lblCreatedOn.Text = ds.Tables[0].Rows[0]["CreatedOn"].ToString();
            lblApprovedon.Text = ds.Tables[0].Rows[0]["ApprovedOn"].ToString();

            txtPhone.Text = ds.Tables[0].Rows[0]["TelNoOff"].ToString().Trim();
            txtPhoneStd.Text = ds.Tables[0].Rows[0]["TelStdoff"].ToString().Trim();
            lblPhone.Text = ds.Tables[0].Rows[0]["TelNoOff"].ToString().Trim();
            lblphonestd.Text = ds.Tables[0].Rows[0]["TelStdoff"].ToString().Trim();

            txtFax.Text = ds.Tables[0].Rows[0]["Faxno"].ToString().Trim();
            txtFaxStd.Text = ds.Tables[0].Rows[0]["FaxStd"].ToString().Trim();
            lblFax.Text = ds.Tables[0].Rows[0]["Faxno"].ToString().Trim();
            lblfaxstd.Text = ds.Tables[0].Rows[0]["FaxStd"].ToString().Trim();

            lblLicence_Pass.Text = ds.Tables[0].Rows[0]["CHA_LicenceNo"].ToString().Trim();

            hdnMasterPort.Value = ds.Tables[0].Rows[0]["Portid"].ToString().Trim();

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                string data = ds.Tables[1].Rows[i]["port_name"].ToString();
                // chkPort.SelectedValue = data;

                ListItem currentCheckBox = chkPort.Items.FindByText(data);
                if (currentCheckBox != null)
                {
                    currentCheckBox.Selected = true;
                }
            }
            
            support.Close();

            if (lblStatus.Text.Trim() == "Approved")
            {
                TR_CONTACT.Visible = true;
                TR_PORT.Visible = true;
                TR_EMAIL.Visible = true;
            }
            else
            {
                TR_CONTACT.Visible = false;
                TR_PORT.Visible = false;
                TR_EMAIL.Visible = false;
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
            CF.WCFProxyHandlingContracts(ref support);

            CF.WCFProxyHandlingContracts(ref LGN);
            // ds.Dispose();

        }
    }

    /// <summary>
    /// Purpose                     : To bind the Importer Security.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2014

    /// Modification History        : Comments Added by Jitendra on 07-02-2014
    /// </summary>
    void Bind_CHA_Security()
    {
        FSSAI_SupportClient support = new FSSAI_SupportClient();
        string iecode = Session["search_licence"].ToString().Trim();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            support.Open();
            ds = support.Bind_Importer_Security(iecode);
            if(ds.Tables[0].Rows.Count>0)
             {
            lblUserId.Text = ds.Tables[0].Rows[0]["UserID"].ToString();
            //lblPass.Text = ds.Tables[0].Rows[0]["PasswordOld"].ToString();
            lblPass.Text = Convert.ToString(ViewState["passwordold"]);
            lblSecurityQue.Text = ds.Tables[0].Rows[0]["SecQuestion"].ToString();
            lblSecurityAns.Text = ds.Tables[0].Rows[0]["SecAnswer"].ToString();
            lblActiveFlag.Text = ds.Tables[0].Rows[0]["Active"].ToString();
            lblUserType.Text = ds.Tables[0].Rows[0]["UserType"].ToString();
             }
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
    void Bind_port()
    {
        FSSAI_SupportClient support = new FSSAI_SupportClient();    
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            support.Open();
            ds = support.Bind_Port_Active();
            chkPort.DataSource = ds;
            chkPort.DataValueField = "port_id";
            chkPort.DataTextField = "port_name";
            chkPort.DataBind();

            //for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            //{
            //    ListItemCollection itemsCollection = chkPort.Items;
            //    itemsCollection.Add(new ListItem(ds.Tables[0].Rows[i]["port_name"].ToString(), ds.Tables[0].Rows[i]["port_id"].ToString()));
               
            //}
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
            // ds.Dispose();

        }
    }
    protected void chkPort_SelectedIndexChanged(object sender, EventArgs e)
    {
        DIV_ER.Visible = false;
        DIV_SC.Visible = false;
        string result = Request.Form["__EVENTTARGET"];
        string[] checkedBox = result.Split('$'); ;
        int index = int.Parse(checkedBox[checkedBox.Length - 1]);
        if (chkPort.Items[index].Value.Trim() != hdnMasterPort.Value.Trim())
        {
            lblMsg.Visible = false;
            if (chkPort.Items[index].Selected == true)
            {
                FSSAI_SupportClient support = new FSSAI_SupportClient();
                CommonFunctions CF = new CommonFunctions();
                FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
                DataSet ds = new DataSet();
                string new_port=chkPort.Items[index].Value.Trim();
                try
                {
                    support.Open();
                    string inserted_flag = support.Insert_Cha_Port(lblLicenceno.Text.Trim(), new_port);
                     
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
                    // ds.Dispose();

                }
            }
            else
            {
                FSSAI_SupportClient support = new FSSAI_SupportClient();
                CommonFunctions CF = new CommonFunctions();
                FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
                DataSet ds = new DataSet();
                string new_port = chkPort.Items[index].Value.Trim();
                try
                {
                    support.Open();
                    string inserted_flag = support.Delete_Cha_Port(lblLicenceno.Text.Trim(), new_port);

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
                    // ds.Dispose();

                }
            }
        }
        else
        {
            string masterport = chkPort.Items[index].Text.Trim();
            ListItem currentCheckBox = chkPort.Items.FindByText(masterport);
            if (currentCheckBox != null)
            {
                currentCheckBox.Selected = true;
            }
          
           lblMsg.Visible = true;
        }
        //string dsd = chkPort.Items[index].Value;
    }


    protected void btnEdit_Click(object sender, EventArgs e)
    {
        btnEdit.Visible = false;
        btnUpdate.Visible = true;

        txtPhone.Visible = true;
        txtPhoneStd.Visible = true;
        txtFax.Visible = true;
        txtFaxStd.Visible = true;
        txtEmail.Visible = true;
        txtMobile.Visible = true;

        lblMobile.Visible = false;
        lblPhone.Visible=false;
        lblphonestd.Visible=false;
        lblFax.Visible=false;
        lblfaxstd.Visible=false;
        lblemail.Visible = false;

        DIV_SC.Visible = false;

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
            string licenceno=lblLicenceno.Text.Trim();
            string email=txtEmail.Text.Trim();
            string phone=txtPhone.Text.Trim();
            string phonestd=txtPhoneStd.Text.Trim();
            string fax=txtFax.Text.Trim();
            string faxstd=txtFaxStd.Text.Trim();
            string mobile = txtMobile.Text.Trim();
            
            // Update By Jitendra as on 06-Feb-2014/////
            if (phone == string.Empty && mobile == string.Empty)
            { DIV_ER.Visible = true; lbl_Error.Text = "Plesae enter atleast mobile or phone number"; return; }
            else
            {
                DIV_ER.Visible = false;
                string inserted_flag = support.Update_Cha_Master_Contact(licenceno, email, phone, phonestd, fax, faxstd, mobile);
            }

            //*****************************************************///
            support.Close();
            DIV_SC.Visible = true;
            lbl_Success.Visible = true;
            lbl_Success.Text = "Contact's Updated Successfully";
            btnEdit.Visible = true;
            btnUpdate.Visible = false;

            lblMobile.Text = txtMobile.Text;
            lblPhone.Text = txtPhone.Text;
            lblphonestd.Text = txtPhoneStd.Text;
            lblFax.Text = txtFax.Text; ;
            lblfaxstd.Text = txtFaxStd.Text;
            lblemail.Text = txtEmail.Text;

            txtPhone.Visible = false;
            txtPhoneStd.Visible = false;
            txtFax.Visible = false;
            txtFaxStd.Visible = false;
            txtEmail.Visible = false;
            txtMobile.Visible = false;

            lblMobile.Visible = true;
            lblPhone.Visible = true;
            lblphonestd.Visible = true;
            lblFax.Visible = true;
            lblfaxstd.Visible = true;
            lblemail.Visible = true;
                    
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
                string licenceno = lblLicenceno.Text.Trim();
                string password = txtpwd.Value.Substring(8, 32).ToString().Replace("'", "''");
                string passwordold = hdn_pwd.Value.Trim();
                
                string inserted_flag = support.Update_Cha_password(licenceno,password,passwordold );
                ViewState["passwordold"] = passwordold.ToString();
                support.Close();
                Send_Email();
                Bind_CHA_Security();
                DIV2.Visible = true;
                lblEmail_Su.Text = "Password for Licence No: "+licenceno+" was reset and login details was communicated to the user on email address "+txtEmail.Text;                           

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

            lbl_email_fl.Text = "Please Update Custom House Agent Email First to Change Password";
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
            string licenceno = lblLicenceno.Text.Trim();
            string password = hdn_pwd.Value.Trim();
            string email=txtEmail.Text.Trim();
            string subject="FSSAI: New password for your Account "+licenceno;
            string message="Dear CUSTOM HOUSE AGENT";
            message=message+"<br>We have received a password change request for the user associated with Licence no: "+licenceno;
            message=message+"<br>Your password has been reset and new login details are given below." ;
            message=message+"<br>If you have not initiated any password change request please conatct to FSSAI";
            message=message+"<br>New Login Details are:";
            message=message+"<br>Licence No: "+licenceno;
            message=message+"<br>New Password: "+hdn_pwd.Value;
            message=message+"<br>";
            message=message+"<br>Thanks";
            message=message+"<br>";
            bool  inserted_flag = support.Mail(email, subject, message);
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
 