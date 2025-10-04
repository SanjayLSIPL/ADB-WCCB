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
public partial class AO_NotFitNCC : System.Web.UI.Page
{
    
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.MaintainScrollPositionOnPostBack = true;
        
        if (!IsPostBack)
        {
            BindDtlsForGenerateNCC();
           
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
    private void BindDtlsForGenerateNCC()
    {
        /// <summary>
        /// Purpose                     : To Bind the application details for generate NCC.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on 25-09-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "2";
            myProp.ConsignmentID = Session["App_ID"].ToString();
            myProp.CfsLocation = Session["VICFSLoc"].ToString();
            myProp.ItemCodeStr = Session["ItemCdRej"].ToString();
            client.Open();
            ds = client.GetDtlsForGenerateNCC(myProp);
            client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lbl_AppDT.Text = ds.Tables[0].Rows[0]["AppDt"].ToString();
                lbl_AppNo.Text = ds.Tables[0].Rows[0]["AppID"].ToString();
                lbl_BOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
                lbl_BOEDate.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
                lbl_ChaName.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
                lbl_IECode.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
                lbl_ImporterName.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();
                Session["ImpEmail"] = ds.Tables[0].Rows[0]["Email"].ToString();
                Session["ImpMobile"] = ds.Tables[0].Rows[0]["ImpMob"].ToString();
                Session["CHAEmail"] = ds.Tables[0].Rows[0]["CHAEmail"].ToString();
                Session["CHAMobile"] = ds.Tables[0].Rows[0]["CHAMob"].ToString();
                lbl_VesselName.Text = ds.Tables[0].Rows[0]["ContNo"].ToString();
                lblImpType.Text = ds.Tables[0].Rows[0]["ImpType"].ToString();
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                lblInsOfficer.Text = ds.Tables[1].Rows[0]["Name"].ToString();
                lblAppointed.Text = ds.Tables[1].Rows[0]["Date"].ToString();
                lblAppointmentTime.Text = ds.Tables[1].Rows[0]["From"].ToString();
                lblAppointmentTimeTo.Text = ds.Tables[1].Rows[0]["To"].ToString();
            }

          

            if (ds.Tables[3].Rows.Count > 0)
            {
                if (ds.Tables[3].Rows.Count > 1)
                {

                    for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                    {
                        // lbl_SamplNos.Text = ds.Tables[3].Rows[i]["SampleID"].ToString() + ",";
                        string sampleIDs = null;
                        sampleIDs = ds.Tables[3].Rows[i]["SampleID"].ToString();
                        // lbl_SamplNos.Text += sampleIDs+" ";

                    }
                }
            }
            if (ds.Tables[4].Rows.Count > 0)
            {
                grd_Products.DataSource = ds.Tables[4];
                grd_Products.DataBind();
            }
            if (ds.Tables[5].Rows.Count > 0)
            {
                gvSampleDetails.DataSource = ds.Tables[5];
                gvSampleDetails.DataBind();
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

    protected void btn_Approve_Click(object sender, EventArgs e)
    {

        if (txt_Remarks.Text == "")
        {

            ER.Visible = true;
            lbl_ER.Text = "Please Enter Remark";
            SC_DIV.Visible = false;
            return;
        }
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "3";
            myProp.NOCStatus = "REJ";
            myProp.Remark = txt_Remarks.Text;
            myProp.AOID = Session["AOID"].ToString();
            myProp.ConsignmentID = Session["App_ID"].ToString();
            myProp.CfsLocation = Session["VICFSLoc"].ToString();
            myProp.ItemCodeStr = Session["ItemCdRej"].ToString();
            client.Open();
            int rtnVal = client.GenerateNCC(myProp);
            client.Close();

            if (rtnVal == 1)
            {
                btn_Approve.Enabled = false;
                ViewState["NCC"] = "Y";
                lblConsIdMsg.Text = Session["App_ID"].ToString();
                lblCFSLocMsg.Text = Session["VICFSLoc"].ToString();
                tabMsg.Visible = true;
            }

            string MailMsg;
            string MobileMsg = "NOC FOR CONSIGNMENT ID <b>" + Session["App_ID"].ToString() + " </b>  Product : " + Session["Product"].ToString() + " FOR CFS LOCATION <b>" + Session["VICFSLoc"].ToString() + " HAS BEEN REJECTED ALL PRODUCTS FROM VISUAL INSPECTION. FOR MORE DETAILS PLEASE LOGIN ON FICS.";
            MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";

            MailMsg = MailMsg + "<tr><td colspan=\"2\" align =\"center\" style=\"border-style: solid; font-weight: bold; border-width: 1px; border-color: #000000\"> NOC STATUS REJECTED FOR FOLLOWING DETAILS. </td></tr>";

            MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CONSIGNMENT ID </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["App_ID"].ToString() + "  Product : " + Session["Product"].ToString() + "  </td></tr>";
            MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CFS LOCATION </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["VICFSLoc"].ToString() + " </td></tr>";
            //MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> BILL OF ENTRY </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + Session["BOE"].ToString() + " </td></tr>";

            MailMsg = MailMsg + "</table>";

            MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
            MailMsg = MailMsg + "<br/><a href=ics.fssai.gov.in>Click here to login</a>";
            MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> FICS Support Team ";
            MailMsg = MailMsg + "<br/>-----------------------";
            MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
            MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
            MailMsg = MailMsg + "</font>";


            // Added by Vishwa //
            System.Threading.Thread t = new System.Threading.Thread(delegate()
            {
                string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);

            });
            t.IsBackground = true;
            t.Start();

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
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("Samplesnotfitforanalysis.aspx", false);
    }
    protected void linkProcess_Click(object sender, EventArgs e)
    {
        Response.Redirect("ListRejNOC.aspx", false);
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
        int k = 0;

        try
        {
            client.Open();
            DSUserDetails = client.BindUserDetailsForMailMsg(Session["App_ID"].ToString());
            client.Close();
            string MailSubject = "NOC Application - WCCB Import Clearance System";
            int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
            // k = mail.SendSMS(DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), MobileMsg);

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


    //Added by jitendra as on 25.11.2014****
    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[7].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 25.11.2014
        }
    }

    protected void gvSampleDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[4].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 25.11.2014
        }
    }

    //End
    


  

 

   

  


    
}