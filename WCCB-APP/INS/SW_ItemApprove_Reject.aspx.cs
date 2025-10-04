using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FSSAI_Officer;
using FSSAI_ImportLogin;
using System.Data;
using FSSAI_ImportLogin;
using System.Text;
using System.IO;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Configuration;


public partial class AO_SW_ItemApprove_Reject : System.Web.UI.Page
{
    string Password = "5f5cc9a04db1566fc274a3c7ccea2553", PasswordOld = "fics@123";
    string iecode = ""; string impAddress = ""; string impEmail = ""; string impPhone = ""; string impPin = "";
    string UserType = "", UserId = "", UserName = "", Email = "", Mobile = "", CustomFlag = "", Date = "";
    string Imp_Code = "", IMP_Name = "";
    EMitraEncryption EMEncry = new EMitraEncryption();

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            if (Session["InspOfficerID"] != null && Session["InspOfficerID"].ToString() != "")
            {
            bindApplication();
            }
            else
            {
                Response.Redirect("../error.htm");
            }
           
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
    void bindApplication()
    {

        /// <summary>
        /// Purpose                     : To get List of BoE which is coming from SW.
        /// Created by                  : FICS Development Team
        /// Created on                  : July  2011
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            if (Session["InspOfficerID"] != "" && Session["InspOfficerID"] != null) // created by nandan rai (20/08/2015) add only if condition if (Session["AOID"] != "" && Session["AOID"] != null) 
            {
                client.Open();
                ds = client.SW_BindBOEDetails(Session["InspOfficerID"].ToString(), "");
                if (ds.Tables.Count > 0)
                {
                    Session["Details"] = ds.Tables[1];
                    client.Close();
                    gvApplication.DataSource = ds.Tables[0];
                    gvApplication.DataBind();
                }
                else
                {
                    gvApplication.DataBind();
                }

            }// end nandan rai
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Session["PortID"].ToString()+Ex.Message, ssn);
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
    protected void gvApplication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnBOE = (HiddenField)e.Row.FindControl("hdnBOE");
		HiddenField hdnUniqueID1 = (HiddenField)e.Row.FindControl("hdnUniqueID1");			
            GridView gvProducts = (GridView)e.Row.FindControl("gvProducts");

            DataTable dt = new DataTable();
            DataTable dtDetail = (DataTable)Session["Details"];
            DataRow[] foundrows = dtDetail.Select(" BOE = '" + hdnBOE.Value + "'  and UniqueID='" + hdnUniqueID1.Value + "'");
            DataColumn dcBOE = new DataColumn("BOE");
            dt.Columns.Add(dcBOE);

            DataColumn dcHS = new DataColumn("HS");
            dt.Columns.Add(dcHS);

            DataColumn dcItem = new DataColumn("ITEM_NO");
            dt.Columns.Add(dcItem);

            DataColumn dcITEM_DESC = new DataColumn("ITEM_DESC");
            dt.Columns.Add(dcITEM_DESC);

            DataColumn dcINVOICE_SR_NO = new DataColumn("INVOICE_SR_NO");
            dt.Columns.Add(dcINVOICE_SR_NO);

            DataColumn dcUniqieID = new DataColumn("UniqueID");
            dt.Columns.Add(dcUniqieID);

            DataColumn dcApprovedbyAO = new DataColumn("ApprovedbyAO");
            dt.Columns.Add(dcApprovedbyAO);

            DataColumn dcFileName = new DataColumn("FileName");
            dt.Columns.Add(dcFileName);
            
            DataColumn dcHearder = new DataColumn("Header");
            dt.Columns.Add(dcHearder);

            DataColumn dcFooter = new DataColumn("Footer");
            dt.Columns.Add(dcFooter);

            DataColumn dcCHCode = new DataColumn("CHCode");
            dt.Columns.Add(dcCHCode);

             DataColumn dcBOEDate= new DataColumn("BOE_Date");
            dt.Columns.Add(dcBOEDate);


           for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["BOE"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["ITEM_NO"].ToString(),
                foundrows[i]["ITEM_DESC"].ToString(), foundrows[i]["INVOICE_SR_NO"].ToString(), foundrows[i]["UniqueID"].ToString(), foundrows[i]["ApprovedbyAO"].ToString(),foundrows[i]["FileName"].ToString(),foundrows[i]["Header"].ToString(),foundrows[i]["Footer"].ToString(),foundrows[i]["CHCode"].ToString(),foundrows[i]["BOE_Date"].ToString());
            }

            gvProducts.DataSource = dt;
            gvProducts.DataBind();

        }
    }

    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
           HiddenField hdnApproved = (HiddenField)e.Row.FindControl("hdnApproved");
            LinkButton lnkRejItem = (LinkButton)e.Row.FindControl("lnkRejItem");
            Label lblScope = (Label)e.Row.FindControl("lblScope");
            if (hdnApproved.Value != "")
            {
                if (hdnApproved.Value == "N")
                {
                    lnkRejItem.Visible = false;
                    lblScope.Visible = true;
                }
            }
        }
    }
    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvApplication.PageIndex = e.NewPageIndex;
        bindApplication();
     
    }

    protected void lnkRejItem_Click(object sender, EventArgs e)
    {

        /// <summary>
        /// Purpose                     : To reject the list of BoE which is coming from SW.
        /// Created by                  : FICS Development Team
        /// Created on                  : July  2011
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
            LinkButton lnkRejItem = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnkRejItem.NamingContainer;
            HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
            HiddenField hdnBOEDate = (HiddenField)row.FindControl("hdnBOEDate");
            HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
            HiddenField hdnUniqueID = (HiddenField)row.FindControl("hdnUniqueID");
            HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
            HiddenField hdnInvNo = (HiddenField)row.FindControl("hdnInvNo");
            HiddenField hdnFileName = (HiddenField)row.FindControl("hdnFileName");
            HiddenField hdnHeader = (HiddenField)row.FindControl("hdnHeader");
            HiddenField hdnFooter = (HiddenField)row.FindControl("hdnFooter");
            HiddenField hdnCHCode = (HiddenField)row.FindControl("hdnCHCode");
            //LinkButton lnkRejItem = (LinkButton)row.FindControl("lnkRejItem");
        

            FSSAI_OfficerClient client = new FSSAI_OfficerClient();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            CommonFunctions CF = new CommonFunctions();
            try
            {
                string RLONo = "OSC"+hdnBOE.Value+hdnItem.Value+ hdnInvNo.Value;
                string RLODate = Convert.ToString(DateTime.Now.ToString("dd/MM/yyyy")).Replace("/","");
                client.Open();
                client.SW_RejItem(hdnBOE.Value, hdnHS.Value, hdnItem.Value, hdnInvNo.Value, hdnUniqueID.Value);
                lnkRejItem.Enabled = false;
                StringBuilder str = new StringBuilder();
                     string header = "";
                        if (hdnHeader.Value.ToString().Trim() != "")
                        {
                            header = hdnHeader.Value.ToString().Trim();
                            int len = header.Length;
                            header = header.Substring(0, 8) + "FSSAI" + header.Substring(14, 4) + hdnCHCode.Value + header.Substring(23, 12) + "SWCHI02" + header.Substring(42, len-42);
                        }
                        string[] FileName1 = hdnFileName.Value.ToString().Split('.');
                        str.Append(header);
                        str.Append("\n");
                        str.Append("<BE_RELORDER>");
                        str.Append("\n");
                        str.Append("F" + (char)29);
                        str.Append(hdnUniqueID.Value.ToString() + (char)29);
                        str.Append(FileName1[0].ToString() + (char)29);
                        str.Append("FSSAI" + (char)29);
                        str.Append(hdnCHCode.Value.ToString() + (char)29);
                        str.Append(hdnBOE.Value.ToString() + (char)29);
                        str.Append(hdnBOEDate.Value.ToString() + (char)29);
                        str.Append(hdnInvNo.Value.ToString() + (char)29);
                        str.Append(hdnItem.Value.ToString() + (char)29);
                        str.Append("" + (char)29);
                        str.Append("" + (char)29);
                        str.Append("6" + (char)29);
                        str.Append("" + (char)29);
                        str.Append(RLONo + (char)29);
                        str.Append(RLODate + (char)29);
                        str.Append("" + (char)29);
                        str.Append(Session["AOID"].ToString());
                        str.Append("\n");
                        str.Append("<END_BE_RELORDER>");
                        str.Append("\n");
                        str.Append(hdnFooter.Value.ToString());
                        str.Append("\n");
                      string AckFileName = "FSSAISWCHI02" + hdnCHCode.Value.ToString() + RLODate.ToString() + RLONo + ".rlo";
                    // File.WriteAllText("D:\\FSSAI-Applications\\FICS_SingleWindow\\OUTBOUND\\Out_Tmp\\" + AckFileName, str.ToString());

                    string RLO_Path = ConfigurationManager.AppSettings["FSSAI_RLO_Path"].ToString();
                    File.WriteAllText(RLO_Path + AckFileName, str.ToString());

            UpdateRLOFileDetail(AckFileName, RLONo);//--To update RLO file Name (Asad, 23072015)
                //-----------------
                client.Close();

                bindApplication();
            }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }

    protected void lnkAcceptBE_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Accept the list of BoE which is coming from SW.
        /// Created by                  : FICS Development Team
        /// Created on                  : July  2011
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        LinkButton lnkAcceptBE = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnkAcceptBE.NamingContainer;
        HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
        HiddenField hdnUniqueID = (HiddenField)row.FindControl("hdnUniqueID1");
        HiddenField hdnIECODE = (HiddenField)row.FindControl("hdnIECODE");
        HiddenField hdnCHA_No = (HiddenField)row.FindControl("hdnCHA_No");
      
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            client.SW_AcceptBE(hdnBOE.Value, hdnUniqueID.Value);
            client.Close();

            GetChaAndIMP_No(hdnBOE.Value, hdnCHA_No.Value, hdnCHA_No.Value);

            bindApplication();
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }

    protected void lnkRejBE_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To reject the list of BoE which is coming from SW.
        /// Created by                  : FICS Development Team
        /// Created on                  : July  2011
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        LinkButton lnkAcceptBE = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnkAcceptBE.NamingContainer;
        HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
        HiddenField hdnUniqueID = (HiddenField)row.FindControl("hdnUniqueID");

        //LinkButton lnkRejItem = (LinkButton)row.FindControl("lnkRejItem");


        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            client.SW_AcceptBE(hdnBOE.Value, hdnUniqueID.Value);
            client.Close();

            bindApplication();
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }

    #region GetChaAndIMP_No--------Added By Jitendra as on 02.01.2015--//
    void GetChaAndIMP_No(string BOENo,string CHA_no,string IEcode)
    {
        /// <summary>
        /// Purpose                     : To get the cha and importer deatils for sending the mail.
        /// Created by                  : FICS Development Team
        /// Created on                  : May 2016
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        try
        {
            string strcon = EMEncry.Decrypt(ConfigurationManager.AppSettings["MyConnectionString"].ToString());

            DataTable dt = new DataTable();
            StringBuilder str = new StringBuilder();
            SqlConnection sqlConnection = new SqlConnection(strcon);
            SqlCommand command = new SqlCommand("SingleWindow_Procedure", sqlConnection);
            SqlDataAdapter adap;
            DataSet ds = new DataSet();
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@qtype", SqlDbType.VarChar).Value = "12";
            command.Parameters.Add("@BOENoNEW", SqlDbType.VarChar).Value = BOENo;
            command.Parameters.Add("@CHA_No", SqlDbType.VarChar).Value = CHA_no;
            command.Parameters.Add("@IE_CODE", SqlDbType.VarChar).Value = IEcode;
            adap = new SqlDataAdapter(command);
            adap.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                UserType = ds.Tables[0].Rows[0]["UserType"].ToString();
                UserId = ds.Tables[0].Rows[0]["No"].ToString();
                UserName = ds.Tables[0].Rows[0]["Name"].ToString();
                Email = ds.Tables[0].Rows[0]["Email"].ToString();
                Mobile = ds.Tables[0].Rows[0]["Mobile"].ToString();
                CustomFlag = ds.Tables[0].Rows[0]["Custom"].ToString();
                Date = ds.Tables[1].Rows[0]["Date"].ToString();
                if (UserType == "IMP" && Email == "" && CustomFlag == "Y")
                {
                    Insert_Importer(UserId, UserName, UserType);
                }
                if (UserType == "CHA")
                {
                    Imp_Code = ds.Tables[1].Rows[0]["IECODE"].ToString();
                    IMP_Name = ds.Tables[1].Rows[0]["IMP_Name"].ToString();
                    Insert_Importer(UserId, UserName, UserType);

                }
                UpdateLoginDetails(UserId, UserType);
                SendMailToUser(UserType, UserName, UserId, Email, Mobile, CustomFlag, BOENo, Date);


            }
        }
        catch (Exception Ex)
        {
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

    }
    #endregion

    #region---UpdateLoginDetails---Added by Jitendra as on 02.01.2015--//
    void UpdateLoginDetails(string CHA_LicNo, string UserType)
    {
        /// <summary>
        /// Purpose                     : To update the user account details.
        /// Created by                  : FICS Development Team
        /// Created on                  : May 2016
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        
        string strcon = EMEncry.Decrypt(ConfigurationManager.AppSettings["MyConnectionString"].ToString());

        try
        {
            string AppNo = CHA_LicNo.ToString().Trim();
            SqlConnection sqlConnection = new SqlConnection(strcon);
            SqlCommand command = new SqlCommand("SingleWindow_Procedure", sqlConnection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@Qtype", SqlDbType.VarChar).Value = "13";
            command.Parameters.Add("@CHA_No", SqlDbType.VarChar).Value = AppNo;
            //command.Parameters.Add("@UserID", SqlDbType.VarChar).Value = AppNo;
            command.Parameters.Add("@Password", SqlDbType.VarChar).Value = Password;
            command.Parameters.Add("@PasswordOld", SqlDbType.VarChar).Value = PasswordOld;
            command.Parameters.Add("@UserType", SqlDbType.VarChar).Value = UserType;
            sqlConnection.Open();
            int ret = command.ExecuteNonQuery();
            sqlConnection.Close();

        }
        catch (Exception Ex)
        {
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

    }
    #endregion
    void SendMailToUser(string UserType, string UserName, string UserId, string Email, string Mobile, string CustomFlag, string BOENo, string Date)
    {
        /// <summary>
        /// Purpose                     : THIS FUNCTION IS USED TO SEND THE MAIL.
        /// Created by                  : FICS Development Team
        /// Created on                  : May 2016
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        try
        {
            if (UserType == "CHA")
            {
                string Subject = "";
                StringBuilder str = new StringBuilder();
                StringBuilder MailMsg = new StringBuilder();
                if (CustomFlag == "Y")
                {
                    Subject = "FSSAI Food Import Clearance System - Login Credentials";
                    MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                    MailMsg.AppendFormat("Dear " + UserName + ",");
                    MailMsg.AppendFormat("<br/>Your Bill of Entry details with BOE No. " + BOENo.ToString() + " has been received by FSSAI - Food Import Clearance System (FICS) on " + Date.ToString() + ". Kindly visit the site http://fics.fssai.gov.in/  to update your profile and initiate the NOC application process. Your login " +
                    " credentials are as follows:-<br/><br/> ");
                    MailMsg.AppendFormat("<table align=center width=100% cellpadding=1 cellspacing=1  border=thin border-color=#000000>");
                    // foreach (DataRow r in DataTableLogin.Rows)
                    //{

                    MailMsg.AppendFormat("<tr>");
                    MailMsg.AppendFormat("<td>Name : " + UserName.ToString() + "</td><td> User ID : " + UserId.ToString() + "</td><td> Password : " + PasswordOld + "</td><td>UserType : " + UserType.ToString() + "</td>");
                    MailMsg.AppendFormat("</tr>");
                    //  }
                    MailMsg.AppendFormat("</table>");
                }
                else
                {
                    Subject = "NOC Application - FSSAI Food Import Clearance System";
                    MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                    MailMsg.AppendFormat("Dear " + UserName + ",");
                    MailMsg.AppendFormat("<br/>Your Bill of Entry details with BOE No. " + BOENo.ToString() + " has been received by FSSAI - Food Import Clearance System (FICS) on " + Date.ToString() + ". Kindly visit the site http://fics.fssai.gov.in/  to initiate the NOC application process.");
                }
                MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ");
                // string SMS = MailMsg.ToString();
                MailMsg.AppendFormat("<br/>-----------------------");
                MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
                MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
                MailMsg.AppendFormat("</font>");
                SendMail objMail = new SendMail();
                if (Email.ToString() != "")
                {
                    if (impEmail.ToString() != "")
                        Email = Email + "," + impEmail;

                    objMail.Mail(Email.ToString(), Subject, MailMsg.ToString());

                    if (Mobile != null)
                    {
                        try
                        {
                            string Message = Convert.ToString("Dear " + UserName + ", Your Bill of Entry details with BOE No. " + BOENo.ToString() + " has been received by FSSAI - Food Import Clearance System (FICS) on " + Date.ToString() + ". Kindly visit the site http://fics.fssai.gov.in/  to initiate the NOC application process. Details are sent to your email ID " + Email + " Thank You");
                            objMail.SendSMS(Mobile, Message);
                        }
                        catch (Exception)
                        {


                        }

                    }

                }
            }
            if (UserType == "IMP")
            {
                string Subject = "";
                StringBuilder str = new StringBuilder();
                StringBuilder MailMsg = new StringBuilder();


                if (CustomFlag == "Y")
                {
                    //Email = "jitendrabob85@gmail.com,syedasadhasan@gmail.com";// Email is  statically  assign here. because mail sent back to FICS Team.
                    // Email = "jitendrabob85@gmail.com";
                    Subject = "NOC Application - FSSAI Food Import Clearance System";
                    MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                    MailMsg.AppendFormat("Dear " + UserName + ",");
                    MailMsg.AppendFormat("<br/>Your consignment with BOE No. " + BOENo.ToString() + " has been received with FICS on " + Date.ToString() + " Kindly visit the site http://fics.fssai.gov.in/  to update your profile and initiate the NOC application process.");
                    MailMsg.AppendFormat("<table align=center width=100% cellpadding=1 cellspacing=1  border=thin border-color=#000000>");
                    //foreach (DataRow r in DataTableLogin.Rows)
                    //{

                    MailMsg.AppendFormat("<tr>");
                    MailMsg.AppendFormat("<td>Name : " + "" + "</td><td> User ID : " + UserId.ToString() + "</td><td> Password : " + PasswordOld + "</td><td>UserType : " + UserType.ToString() + "</td>");
                    MailMsg.AppendFormat("</tr>");
                    //}
                    MailMsg.AppendFormat("</table>");
                }
                else
                {
                    Subject = "NOC Application - FSSAI Food Import Clearance System";
                    MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                    MailMsg.AppendFormat("Dear " + UserName + ",");
                    MailMsg.AppendFormat("<br/>Your consignment with BOE No. " + BOENo.ToString() + " has been received with FICS on " + Date.ToString() + " Kindly visit the site http://fics.fssai.gov.in/  to update your profile and initiate the NOC application process.");
                }
                MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ");
                // string SMS = MailMsg.ToString();
                MailMsg.AppendFormat("<br/>-----------------------");
                MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
                MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
                MailMsg.AppendFormat("</font>");
                SendMail objMail = new SendMail();

                if (Email.ToString() != "")
                {
                    objMail.Mail(Email.ToString(), Subject, MailMsg.ToString());

                    if (Mobile != null)
                    {
                        try
                        {
                            string Message = Convert.ToString("Dear " + UserName + ", Your Bill of Entry details with BOE No. " + BOENo.ToString() + " has been received by FSSAI - Food Import Clearance System (FICS) on " + Date.ToString() + ". Kindly visit the site http://fics.fssai.gov.in/  to initiate the NOC application process. Details are sent to your email ID " + Email + " Thank You");
                            objMail.SendSMS(Mobile, Message);
                        }
                        catch (Exception)
                        {


                        }

                    }

                }
            }
        }
        catch (Exception Ex)
        {
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }
    }

    #region Insert Importer**************as on 18.03.2015

    void Insert_Importer(string IECode, string Name, string UserType)
    {
        /// <summary>
        /// Purpose                     : To Insert the importer details which is not present in FICS database and coming from SW.
        /// Created by                  : FICS Development Team
        /// Created on                  : May 2016
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        try
        {
            string IMPName = Name.Substring(0, 3);
            IecValidation objiec = new IecValidation();
            string MyData = objiec.RequestValidation(IECode, IMPName);
            if (MyData.ToString() == "SERVER NOT AVAILABLE")
            {

                string MyData1 = objiec.RequestValidationDgft(IECode, IMPName);
                if (MyData1.ToString() == "SERVER NOT AVAILABLE")
                {
                    // ER1.Visible = true;
                    //lbl_ER1.Text = "Sorry! We are facing some technical difficulties while validating your IE Code in DGFT Database,                  Please try again later.";
                }
                else
                {
                    FilterAndSave(MyData1);

                }
                //ER1.Visible = true;
                //lbl_ER1.Text = "Sorry! We are facing some technical difficulties while validating your IE Code in DGFT Database, Please             //try again later.";

            }
            else
            {
                FilterAndSave(MyData);

            }
        }
        catch (Exception Ex)
        {
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

    }

    public void FilterAndSave(string strResHTML)
    {
        //ER1.Visible = false;
        //lbl_ER1.Text = "";
        IecValidation objie = new IecValidation();
        string strHtmlRemove = RemoveHTML(strResHTML);
        if (strHtmlRemove == "Invalid")
        {
 
        }
        else
        {
          Regex r = new Regex(@"\s+");
            strHtmlRemove = r.Replace(strHtmlRemove, @" ");
            SaveDetailToDB(strHtmlRemove);

        }
    }
    public bool SaveDetailToDB(string strResult)
    {
        /// <summary>
        /// Purpose                     : function is used to insert the BoE details in FICS database.
        /// Created by                  : FICS Development Team
        /// Created on                  : May 2016
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        List<string> strDataList = new List<string>();

        bool flag = true, flagName = true;
        try
        {
            int startIndex = 0;
            int endIndex = 0;
            int charToRead = 0;
            string strData = "";
            string IECODE = "", hdnImporter = "", impAddress = "";


            //Get IEC Code
            startIndex = strResult.IndexOf("IEC");
            endIndex = strResult.IndexOf("IEC Allotment Date");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                //strDataList.Add(null);
                IECODE = "";
                flag = false;
            }
            else
            {
                strData = strResult.Substring((startIndex + "IEC :".Length), (charToRead - "IEC :".Length));
                //strDataList.Add(strData);
                IECODE = strData.TrimEnd().TrimStart();
                strData = "";
            }

            //Importer Name
            startIndex = strResult.IndexOf("Party Name and Address");
            endIndex = strResult.LastIndexOf("Phone No");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                flagName = false;
            }
            else
            {
                strData = strResult.Substring((startIndex + "Party Name and Address :".Length), (charToRead - "Party Name and Address :".Length));
                endIndex = strData.IndexOf('~');
                string name = strData.Substring(0, strData.IndexOf('~'));
                hdnImporter = name;

            }
            //Added by Jitendra as on 06-Mar_2014 *****


            //Party Name and pin
            startIndex = strResult.IndexOf("Party Name and Address");
            endIndex = strResult.LastIndexOf("Phone No");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                // strDataList.Add(null);
                // strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "Party Name and Address :".Length), (charToRead - "Party Name and Address :".Length));
                endIndex = strData.IndexOf('~');
                string name = strData.Substring(0, strData.IndexOf('~'));
                //strDataList.Add(address);
                //txtCompName.Text = name.TrimEnd().TrimStart();

                //-- Party Address
                startIndex = endIndex;
                if (startIndex > 0)
                {
                    try
                    {
                        string Address = strData.Substring(startIndex.ToString().Length - 1, strData.IndexOf("PIN") - 3);
                        impAddress = Address.Replace("~", "").TrimEnd().TrimStart();
                    }
                    catch (Exception ex)
                    {
                        impAddress = "";
                    }
                }


                startIndex = strData.IndexOf("PIN");
                if (startIndex > 0)
                {
                    try
                    {

                        string pin = strData.Substring(startIndex + "PIN-".Length, 6);
                        impPin = pin;
                    }
                    catch (Exception ex)
                    {
                        impPin = "";
                    }
                    // strDataList.Add(pin);
                    //txtPin.Text = pin.TrimEnd().TrimStart();
                }
                else
                {
                    //  strDataList.Add(null);
                }


            }

            strData = "";



            // Phone No

            startIndex = strResult.IndexOf("Phone No");
            endIndex = strResult.IndexOf("e_mail");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                // strDataList.Add(null);
            }
            else
            {
                try
                {
                    strData = strResult.Substring((startIndex + "Phone No :".Length), (charToRead - "Phone No :".Length));
                    strData = strData.Replace("-", "");
                    //strDataList.Add(strData);
                    impPhone = strData.TrimEnd().TrimStart();
                    strData = "";
                }
                catch (Exception ex)
                {
                    impPhone = "";
                }
            }

            // Email

            startIndex = strResult.IndexOf("e_mail");
            endIndex = strResult.IndexOf("Exporter Type");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                //strDataList.Add(null);
            }
            else
            {
                try
                {
                    strData = strResult.Substring((startIndex + "e_mail :".Length), (charToRead - "e_mail :".Length));
                    //strDataList.Add(strData);
                    impEmail = strData.TrimEnd().TrimStart();
                    strData = "";
                }
                catch (Exception ex)
                {
                    impEmail = "";
                }
            }
            //
           if (UserType=="IMP")
            {
                if (flag && flagName)
                {
                    string strcon = EMEncry.Decrypt(ConfigurationManager.AppSettings["MyConnectionString"].ToString());

                    SqlConnection sqlConnection = new SqlConnection(strcon);
                    SqlCommand command = new SqlCommand("SingleWindow_Procedure", sqlConnection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@Qtype", SqlDbType.VarChar).Value = "21";
                    command.Parameters.Add("@IE_CODE", SqlDbType.VarChar).Value = IECODE;
                    command.Parameters.Add("@ImporterName", SqlDbType.VarChar).Value = hdnImporter;
                    command.Parameters.Add("@ImpAddress", SqlDbType.VarChar).Value = impAddress;
                    command.Parameters.Add("@PIN", SqlDbType.VarChar).Value = impPin;
                    command.Parameters.Add("@Email", SqlDbType.VarChar).Value = impEmail;
                    command.Parameters.Add("@TelePhone", SqlDbType.VarChar).Value = impPhone;
                    sqlConnection.Open();
                    int ret = command.ExecuteNonQuery();
                    sqlConnection.Close();
                    GetIMP_Details(IECODE);
                }


            }



            strData = "";
        }
        catch (Exception Ex)
        {
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();

        }



        return flag;
    }
    private string RemoveHTML(string strHTML)
    {
        //ER1.Visible = false;
        //lbl_ER1.Text = "";
        string strOutput = "Invalid";

        try
        {
            int searchIndex = strHTML.IndexOf("Importer Exporter Code");
            int readUpToIndex = strHTML.IndexOf("Directors");
            int charToRead = (readUpToIndex - searchIndex);
            if (searchIndex < 0 || readUpToIndex < 0)
            {
                strOutput = "Invalid";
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
    void GetIMP_Details(string IECODE)
    {
        try
        {
            string strcon = EMEncry.Decrypt(ConfigurationManager.AppSettings["MyConnectionString"].ToString());

            DataTable dt = new DataTable();
            StringBuilder str = new StringBuilder();
            // Program PrmObj = new Program();
            SqlConnection sqlConnection = new SqlConnection(strcon);
            SqlCommand command = new SqlCommand("SingleWindow_Procedure", sqlConnection);
            SqlDataAdapter adap;
            DataSet ds = new DataSet();
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@qtype", SqlDbType.VarChar).Value = "22";
            command.Parameters.Add("@IE_CODE", SqlDbType.VarChar).Value = IECODE;
            adap = new SqlDataAdapter(command);
            adap.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                UserType = ds.Tables[0].Rows[0]["UserType"].ToString();
                UserId = ds.Tables[0].Rows[0]["No"].ToString();
                UserName = ds.Tables[0].Rows[0]["Name"].ToString();
                Email = ds.Tables[0].Rows[0]["Email"].ToString();
                Mobile = ds.Tables[0].Rows[0]["Mobile"].ToString();
                CustomFlag = ds.Tables[0].Rows[0]["Custom"].ToString();
                Date = ds.Tables[0].Rows[0]["Date"].ToString();
            }
        }
        catch (Exception Ex)
        {
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

    }
    #endregion


    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        bindApplication();
        ResetSearch();
    }
    void ResetSearch()
    {
        
        //txtBEDate.Text = "";
        TxtBOE.Text = "";

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }

    void Search()
    {
        /// <summary>
        /// Purpose                     : function is used to search the BoE details which is coming from SW.
        /// Created by                  : FICS Development Team
        /// Created on                  : May 2016
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        string BOE = "";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty MyProp = new FSSAIProperty();
        DataSet ds = new DataSet();

        if (TxtBOE.Text == "Bill of Entry" || TxtBOE.Text == "")
        {
            BOE = "";
        }

        else
        {
            BOE = TxtBOE.Text.Trim();
        }
        //if (txtBEDate.Text == "" || txtBEDate.Text == "DD/MM/YYYY")
        //{
        //    txtBEDate.Text = "";
        //}
        
        

        try
        {
            client.Open();
            ds = client.SW_BindBOEDetails(Session["PortID"].ToString(), BOE);
            if (ds.Tables.Count > 0)
            {
                Session["Details"] = ds.Tables[1];
                //Session["SubDetails"] = ds.Tables[2];
                //Sflag = false;
                client.Close();
                gvApplication.DataSource = ds.Tables[0];
                gvApplication.DataBind();
            }
            else
            {
                gvApplication.DataBind();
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

    //--To update RLO file Name (Asad, 23072015)
    protected void UpdateRLOFileDetail(string Filename, string Rlono)
    {

        /// <summary>
        /// Purpose                     : To update the RLO file Name.
        /// Created by                  : FICS Development Team
        /// Created on                  : July  2011
        /// Modification History        : Comments Added by jitendra on 06/06/2016
        /// </summary>
        int i = 0;

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            client.SW_UpdateRLOFileName(Filename, Rlono);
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
    
}