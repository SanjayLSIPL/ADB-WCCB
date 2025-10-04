using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using System.IO;
using System.Text;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.xml;
using System.Xml;
using iTextSharp.text.html.simpleparser;
using Laboratory;
using CHA;
using System.Threading;
using System.Globalization;
using System.Runtime.InteropServices;

public partial class Labs_AllTested : System.Web.UI.Page
{
    string LabID;
    string IMP_email = "";
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["LabID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        if (!IsPostBack)
        {
             BindAllTested();
        }
    }

    void BindAllTested()
    {
        /// <summary>
        /// Purpose                     : Function to get the all tested sampleid and details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        LabID = Session["LabID"].ToString();
        try
        {
            Client.Open();
            ds = Client.BindAllTestedForUploadFile(LabID);
            Client.Close();
            grd_Summary.DataSource = ds;
            grd_Summary.DataBind();
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "TMT";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
          
        }

    }
    protected void grd_Summary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : grd_Summary_RowDataBound event of the grd_Summary to bind the row with some spacific condition.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        FileUpload inpFile = (FileUpload)e.Row.FindControl("inpFile");
        HyperLink hypDoc = (HyperLink)e.Row.FindControl("hypDoc");
        HiddenField hdnSID = (HiddenField)e.Row.FindControl("hdnSID");
        Button btnAttach = (Button)e.Row.FindControl("btnAttach");

        HiddenField hdnNocProcess = (HiddenField)e.Row.FindControl("hdnNocProcess");
        LinkButton lnkRemovePDF = (LinkButton)e.Row.FindControl("lnkRemovePDF");
        HiddenField hdnRptID = (HiddenField)e.Row.FindControl("hdnRptID");
       try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                 Label lbl_Report = (Label)e.Row.FindControl("lbl_Report");
                 LinkButton ReportHTMT = (LinkButton)e.Row.FindControl("ReportHTMT");
             if (hypDoc.NavigateUrl != "")
                {
                    hypDoc.Visible = true;
                    inpFile.Visible = false;
                    btnAttach.Visible = false;
                  
                }
                else
                {
                    hypDoc.Visible = false;
                    inpFile.Visible = true;
                    btnAttach.Visible = true;
                }

                if (hdnNocProcess.Value != "")
                {
                    lnkRemovePDF.Visible = false;
                }
                else if (hdnRptID.Value != "")
                {
                    lnkRemovePDF.Visible = true;
                }
                else
                {
                    lnkRemovePDF.Visible = false;
                }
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
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }


    protected void ReportHTMT_Click(object sender, EventArgs e)
    {
        LinkButton ReportHTMT = (LinkButton)sender;
        HiddenField hdnSID = (HiddenField)ReportHTMT.FindControl("hdnSID");
        HiddenField hdn_resultdeclared = (HiddenField)ReportHTMT.FindControl("hdn_resultdeclared");
        Session["SID"] = hdnSID.Value;
        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";        
        DateTime dtt=Convert.ToDateTime(hdn_resultdeclared.Value,format );
        DateTime dtt1 = Convert.ToDateTime("06/2/2015", format);
        if (dtt >= dtt1)
        {
            Response.Redirect("LabTestedReportBformat.aspx", false);
        }
        else
        {
            Response.Redirect("LabTestedReport.aspx", false);
        }
    }


    protected void btnAttach_Click(object sender, EventArgs e)
    {
        LaboratoryClient client = new LaboratoryClient();

        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {

            Button btnAttach = (Button)sender;//Gets id of the button clicked
            GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;//get the gridview row of the button.

            FileUpload inpFile = (FileUpload)itm.FindControl("inpFile");
            HiddenField hdnSID = (HiddenField)itm.FindControl("hdnSID");
            HyperLink hypDoc = (HyperLink)itm.FindControl("hypDoc");
            LinkButton lnkRemovePDF = (LinkButton)itm.FindControl("lnkRemovePDF");
            //**************Added By Jitendra as on 18.06.2015***************//
            Label lblMessageGA = (Label)itm.FindControl("lblMessageGA");
            lblMessageGA.Visible = false;
            //*******************************************************//
            int fileSize = inpFile.PostedFile.ContentLength;
            if (fileSize > 3145728)
            {
                   return;

            }
            string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
            string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
            if (ext == ".PDF" || ext == ".pdf")
            {
                //**************By jitendra as  on 15-01-2015************************//
                string fileName = "ANALYSIS_REP_" + hdnSID.Value.Trim().ToString() + "_" + datetime + ext;
                string FilePath = "LabDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//

                //by vaseem on 24-12-2013
                clsFileUpload.CHA_Doc_Save(inpFile, fileName);
               //End
               //************ADDED BY JITENDRA AS ON 18.06.2015************************************//
                string path1 = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path1 + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
               
                {
                    string PathF1 = Session["Path1"].ToString();
                 
                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        lblMessageGA.Visible = true;
                        lblMessageGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                       // lblMessageGA.Text = MIME;
                    }

                }
                else
                {
                    client.Open();
                    int Insert = client.Insert_SignedPDF(fileName, hdnSID.Value, Session["LabID"].ToString());
                    client.Close();
                   //by vaseem on 24-12-2013
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    //string myDocURL = "../writereaddata/" + fileName;
                    //End

                    hypDoc.Visible = true;
                    hypDoc.NavigateUrl = myDocURL;

                    inpFile.Visible = false;
                    btnAttach.Visible = false;
                    lnkRemovePDF.Visible = true;
                    BindAllTested();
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

    
    protected void grd_Summary_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : grd_Summary_PageIndexChanging used to cange the Page Index.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        grd_Summary.PageIndex = e.NewPageIndex;
        BindAllTested();
    }


    protected void lnkRemovePDF_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To remove the report which is uploaded by lab after Tested Parameters.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        LaboratoryClient client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnkRemovePDF = (LinkButton)sender; //Gets id of the button clicked
            GridViewRow itm = (GridViewRow)lnkRemovePDF.NamingContainer;//get the gridview row of the button.
            FileUpload inpFile = (FileUpload)itm.FindControl("inpFile");
            HiddenField hdnSID = (HiddenField)itm.FindControl("hdnSID");
            Button btnAttach = (Button)itm.FindControl("btnAttach");
            HyperLink hypDoc = (HyperLink)itm.FindControl("hypDoc");
            HiddenField hdnRptID = (HiddenField)itm.FindControl("hdnRptID");

            client.Open();
            client.Delele_SignedPDF(hdnSID.Value, Session["LabID"].ToString());
            client.Close();

            inpFile.Visible = true;
            btnAttach.Visible = true;
            lnkRemovePDF.Visible = false;
            hypDoc.Visible = false;
      }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "TMT";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }


    }
    //*****************Added By Jitendra as on 14.04.2015****************//
    void bind_IMPEmailID(string SampleID)
    {
        /// <summary>
        /// Purpose                     : To get details of importer's email for sending the mail.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        string User_Email = "", UserType = "",CID="",UserName="";
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        string Emails = "";
        DataSet ds = new DataSet();
        try
        {

            client.Open();
            ds = client.BindImporterMailID(SampleID);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    if (Emails == "")
                        Emails = row["IMP_EMAIL"].ToString();
                    else if (Emails != "")
                    {
                        Emails += "," + row["IMP_EMAIL"].ToString();
                    }

                }

            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                User_Email = ds.Tables[1].Rows[0]["EMAIL"].ToString();
                CID = ds.Tables[1].Rows[0]["CID"].ToString();
                UserType = ds.Tables[1].Rows[0]["UserType"].ToString();
                UserName = ds.Tables[1].Rows[0]["Name"].ToString();
                if (UserType=="CHA")
                   Emails = User_Email +","+ Emails;
                else
                    Emails = User_Email;
            }
            SendMailtoUser(CID, SampleID, Emails, UserName);
           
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
    void SendMailtoUser(string consignID,string sampleid,string email,string username)
    {
        /// <summary>
        /// Purpose                     : This Function is used to sending the mail to the users.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        if (consignID != "" && sampleid!="")
        {
            string Subject = "NOC Application - WCCB Import Clearance System";
            StringBuilder str = new StringBuilder();
            StringBuilder MailMsg = new StringBuilder();
            MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
            MailMsg.AppendFormat("Dear " + username);
            MailMsg.AppendFormat("<br/>The LAB report for Sample ID " + sampleid + " against your NOC Application no. " + consignID + " has been submitted by LAB.");

            MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ");
            MailMsg.AppendFormat("<br/>-----------------------");
            MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
            MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
            MailMsg.AppendFormat("</font>");

            SendMail objMail = new SendMail();
            if (email != null && email != "")
            {
                objMail.Mail(email, Subject, MailMsg.ToString());
            }
        }
    }
    //*********************************End**************************************//
 

   
}



