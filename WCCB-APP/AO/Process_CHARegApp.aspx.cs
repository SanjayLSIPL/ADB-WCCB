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
using System.IO;
using FSSAI_Officer;
using System.Text;
using System.Drawing;
using FSSAI_ImportLogin;

public partial class AO_Process_CHARegApp : System.Web.UI.Page
{
    string P = "", ErrMsg = "";
    DataTable dt = new DataTable();
    DataTable dtLogin = new DataTable();
    DataTable DataTableLogin;
    string CHALicNo = "", UserID = "", Password = "", CHAName = "", UserType = "";
    string CHA_LicenceNo, AOID;
    protected void Page_Load(object sender, EventArgs e)
    {


        if (Session["AOID"] == null)
        {
            Response.Redirect("~/Home.aspx");
        }
        else
        {
            CHA_LicenceNo = Session["CHA_LicenceNo"].ToString();
            AOID = Session["AOID"].ToString();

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

                BindApplication();
                txtPass.Value = GetPassword();

                //Added by jitendra as on 07-mar-2014

                btnApprove.Visible = true;
                BtReject.Visible = true;

                //

            }
            
        }
    }

    /// <summary>
    /// Purpose                     : To get the details of the perculler CHA .
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    void BindApplication()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.CHAApplicationForApprovalRejection(CHA_LicenceNo, "A");
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblCHALicNo.Text = ds.Tables[0].Rows[0]["CHA_LicenceNo"].ToString();
                lblDtofIssue.Text = ds.Tables[0].Rows[0]["DateofIssue"].ToString();
                lblValUpto.Text = ds.Tables[0].Rows[0]["ValidUpto"].ToString();
                lblLocation.Text = ds.Tables[0].Rows[0]["IssueLocation"].ToString();
                //lblCHAName.Text = ds.Tables[0].Rows[0]["CHAName"].ToString();
                lblCompName.Text = ds.Tables[0].Rows[0]["ComapnyName"].ToString();
                lblCHAAdd1.Text = ds.Tables[0].Rows[0]["CHAAddress"].ToString();

                lblCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
                lblState.Text = ds.Tables[0].Rows[0]["State_Name"].ToString();
                lblPIN.Text = ds.Tables[0].Rows[0]["PIN"].ToString();
                lblEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                Session["EmailTo"] = ds.Tables[0].Rows[0]["Email"].ToString();
                lblMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                Session["Mobile"] = ds.Tables[0].Rows[0]["Mobile"].ToString();
                P1.Value = ds.Tables[0].Rows[0]["SecQue"].ToString();
                J1.Value = ds.Tables[0].Rows[0]["SecAns"].ToString();

                if (ds.Tables[0].Rows[0]["TelSTDoff"].ToString() != "" || ds.Tables[0].Rows[0]["TelNoOff"].ToString() != "")
                {
                    lblTeliPhone.Text = "(" + ds.Tables[0].Rows[0]["TelSTDoff"].ToString() + ")" + ds.Tables[0].Rows[0]["TelNoOff"].ToString();
                }
                else
                {
                    lblTeliPhone.Text = "-N/A-";
                }
                if ((ds.Tables[0].Rows[0]["VatNo"].ToString() == "") || (ds.Tables[0].Rows[0]["VatNo"] == DBNull.Value))
                {
                    lblVatNo.Text = "-N/A-";
                }
                else
                {
                    lblVatNo.Text = ds.Tables[0].Rows[0]["VatNo"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["CSTNo"].ToString() == "") || (ds.Tables[0].Rows[0]["CSTNo"] == DBNull.Value))
                {
                    lblCSTNo.Text = "-N/A-";
                }
                else
                {
                    lblCSTNo.Text = ds.Tables[0].Rows[0]["CSTNo"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["PANNo"].ToString() == "") || (ds.Tables[0].Rows[0]["PANNo"] == DBNull.Value))
                {
                    lblPANNo.Text = "-N/A-";
                }
                else
                {
                    lblPANNo.Text = ds.Tables[0].Rows[0]["PANNo"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["AlternatePort"].ToString() == "") || (ds.Tables[0].Rows[0]["AlternatePort"] == DBNull.Value))
                {
                    lblAlternateport.Text = "-N/A-";
                }
                else
                {
                    lblAlternateport.Text = ds.Tables[0].Rows[0]["AlternatePort"].ToString();
                }

                if ((ds.Tables[0].Rows[0]["Upload"].ToString() == "") || (ds.Tables[0].Rows[0]["Upload"] == DBNull.Value))
                {
                    lblNotAvailable.Visible = true;
                    lnkView.Visible = false;
                }
                else
                {
                    lblNotAvailable.Visible = false;
                    lnkView.Visible = true;
          //string myDocURL = "../writereaddata/" + ds.Tables[0].Rows[0]["Upload"].ToString();
//by vaseem on 24-12-2013
                    string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + ds.Tables[0].Rows[0]["Upload"].ToString();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[0]["Upload"].ToString();
                    //string myDocURL = "../writereaddata/" + ds.Tables[0].Rows[0]["Upload"].ToString();
                    //End
                   if (File.Exists(mpath))
                    {
                        lnkView.NavigateUrl = myDocURL;
                    }
                    else
                    {
                        lnkView.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                    }
                }
                if ((ds.Tables[0].Rows[0]["ScanCopy"].ToString() == "") || (ds.Tables[0].Rows[0]["ScanCopy"] == DBNull.Value))
                {
                    lblCopyNA.Visible = true;
                    HyperLink1.Visible = false;
                }
                else
                {
                    lblCopyNA.Visible = false;
                    HyperLink1.Visible = true;
                    //string myDocURL="../writereaddata/" + ds.Tables[0].Rows[0]["ScanCopy"].ToString();
//by vaseem on 24-12-2013
                    string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + ds.Tables[0].Rows[0]["ScanCopy"].ToString();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[0]["ScanCopy"].ToString();
                    //string myDocURL = "../writereaddata/" + ds.Tables[0].Rows[0]["ScanCopy"].ToString();
                    //End
                    if (File.Exists(mpath))
                    {
                        HyperLink1.NavigateUrl = myDocURL;
                    }
                    else
                    {
                        HyperLink1.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                    }
                }
                GVAuthorizedPersons.DataSource = ds.Tables[1];
                GVAuthorizedPersons.DataBind();
                dt = ds.Tables[1];
                dt.Rows.Add(lblCompName.Text, lblCHALicNo.Text, "", "", "", "");
                Session["Data"] = dt;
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
            CF.WCFProxyHandlingContracts(ref client);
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
                UpdateLoginDetails();
                string Subject = "Registration Application - WCCB Import Clearance System";
                StringBuilder str = new StringBuilder();
                StringBuilder MailMsg = new StringBuilder();
                MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                MailMsg.AppendFormat("Dear " + lblCompName.Text);
                MailMsg.AppendFormat("<br/>The Registration Application with WCCB Import Clearance System has been Approved, <br/> WCCB Login Credentials are as follows :<br/><br/> ");
                MailMsg.AppendFormat("<table align=center width=100% cellpadding=1 cellspacing=1  border=thin border-color=#000000>");
                foreach (DataRow r in DataTableLogin.Rows)
                {
                    MailMsg.AppendFormat("<tr>");
                    MailMsg.AppendFormat("<td>Name : " + r["Name"].ToString() + "</td><td> User ID : " + r["UserID"].ToString() + "</td><td> Password : " + txtPass.Value + "</td><td>UserType : " + r["Type"].ToString() + "</td>");
                    MailMsg.AppendFormat("</tr>");
                }
                MailMsg.AppendFormat("</table>");
                MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ");
                // string SMS = MailMsg.ToString();
                MailMsg.AppendFormat("<br/>-----------------------");
                MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
                MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB Import Clearance System Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
                MailMsg.AppendFormat("</font>");

                SendMail objMail = new SendMail();
                if (Session["EmailTo"].ToString() != "")
                {
                    objMail.Mail(Session["EmailTo"].ToString(), Subject, MailMsg.ToString());
                    //objMail.Mail(Session["AO_Email"].ToString(), Subject, MailMsg.ToString());

                    Context.Items.Add("Msg", "A");
                    Session["Cha_UID"] = lblCHALicNo.Text;
                    Session["Cha_STS"] = "A";
                    Session["EmailConfirm"] = "Y";
                    if (Session["Mobile"] != null)
                    {
                        try
                        {
                            string Mobile = Session["Mobile"].ToString();
                            string Email = Session["EmailTo"].ToString();
                            string Message = Convert.ToString("Dear " + lblCompName.Text + " your registration with WCCB Import Clearance System has been approved.Login details are sent to your email ID " + Email + " Thank You");
                            objMail.SendSMS(Mobile, Message);
                        }
                        catch (Exception)
                        {


                        }

                    }


                    SC_DIV.Visible = true;
                    //Added by jitendra as on 07-Mar-2014
                    lbl_Success.Text = "CHA Registration approved successfully, and CHA's login details are sent via email.";

                    btnApprove.Visible = false;
                    BtReject.Visible = false;
                    //    //
                    //}
                    //else
                    //{
                    //    Context.Items.Add("Msg", "A");
                    //    Session["Cha_UID"] = lblCHALicNo.Text;
                    //    Session["Cha_STS"] = "A";
                    //    Session["EmailConfirm"] = "N";
                    //    if (Session["Mobile"].ToString() != "")
                    //    {
                    //        try
                    //        {
                    //            string Mobile = Session["Mobile"].ToString();
                    //            string Email = Session["EmailTo"].ToString();
                    //            string Message = Convert.ToString("Dear " + lblCompName.Text + " your Registration with WCCB has been approved.Login details are sent to your email ID " + Email + " Thank You");
                    //            objMail.SendSMS(Mobile, Message);
                    //        }
                    //        catch (Exception)
                    //        {


                    //        }

                    //    }
                    //    Response.Redirect("rejappmsg.aspx");
                    //}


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
 
            for (int j = dtDataLog.Rows.Count - 1; j >= 0; j--)
            {
                string Password = fssai.Value;
                //Password = Password.Substring(8, 32).ToString().Replace("'", "''");
                Password = "bf67bfac29468572782f168de89e42a8";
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
            int i = client.UpdateCHALoginDetails(objFSSAI);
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

    /// <summary>
    /// Purpose                     : The function to create datatable to login details.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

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
            objFSSAI.CHALicNo = CHA_LicenceNo;
            objFSSAI.ApprovedBy = AOID;
            objFSSAI.ApprovedStatus = Status;
            objFSSAI.Remarks = txtRemark.Text;
            objFSSAI.PortID = P.ToString();
            i = client.ApproveRejectApplication(objFSSAI);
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

    /// <summary>
    /// Purpose                     : The function GetPassword,RandomNumber,RandomString to generate the password.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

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
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("CHA_ApplicationForApproval.aspx");
    }

    /// <summary>
    /// Purpose                     : The BtReject_Click event use to reject the NOC registration of the CHA and update in database.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    protected void BtReject_Click(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        if (txtRemark.Text.Length == 0)
        {
            lblErrMsg.Visible = true;
            lblErrMsg.Text = "Please enter reason for rejection";
        }
        else
        {
            try
            {
                if (ProcessApplication("R") != 0)
                {
                    string Subject = "Registration Application - WCCB Import Clearance System";
                    StringBuilder str = new StringBuilder();
                    StringBuilder MailMsg = new StringBuilder();
                    MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                    MailMsg.AppendFormat("Dear " + lblCompName.Text);
                    MailMsg.AppendFormat("<br/>The Registration Application with WCCB Import Clearance System has been Rejected. Due to following reason. <br/> ");
                    MailMsg.AppendFormat("<br/>" + txtRemark.Text + " <br/> <br/> ");
                    MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ");
                    MailMsg.AppendFormat("<br/>-----------------------");
                    MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
                    MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
                    MailMsg.AppendFormat("</font>");

                    SendMail objMail = new SendMail();
                    if (Session["EmailTo"].ToString() != "")
                    {
                        objMail.Mail(Session["EmailTo"].ToString(), Subject, MailMsg.ToString());
                        //objMail.Mail(Session["AO_Email"].ToString(), Subject, MailMsg.ToString());
                        Context.Items.Add("Msg", "R");
                        Session["Cha_UID"] = lblCHALicNo.Text;
                        Session["Cha_STS"] = "R";
                        Session["EmailConfirm"] = "Y";
                        if (Session["Mobile"] != null)
                        {
                            try
                            {
                                string Mobile = Session["Mobile"].ToString();
                                string Email = Session["EmailTo"].ToString();
                                string Message = Convert.ToString("Dear " + lblCompName.Text + " your Registration application with WCCB Import Clearance System has been REJECTED.Please contact authorized officer's office for more information. Thank You");
                                objMail.SendSMS(Mobile, Message);
                            }
                            catch (Exception)
                            {


                            }

                        }
                        SC_DIV.Visible = true;
                        lbl_Success.Text = "your Registration application with WCCB Import Clearance System has been REJECTED.Please contact authorized officer's office for more information. Thank You";
                        //Response.Redirect("rejappmsg.aspx");
                    }
                    else
                    {
                        Context.Items.Add("Msg", "R");
                        Session["Cha_UID"] = lblCHALicNo.Text;
                        Session["Cha_STS"] = "R";
                        Session["EmailConfirm"] = "N";
                        if (Session["Mobile"].ToString() != "")
                        {
                            try
                            {
                                string Mobile = Session["Mobile"].ToString();
                                string Email = Session["EmailTo"].ToString();
                                string Message = Convert.ToString("Dear " + lblCompName.Text + " your Registration application with WCCB Import Clearance System has been REJECTED.Please contact authorized officer's office for more information. Thank You");
                                objMail.SendSMS(Mobile, Message);
                            }
                            catch (Exception)
                            {


                            }

                        }
                        //Response.Redirect("rejappmsg.aspx");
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
    }
}
