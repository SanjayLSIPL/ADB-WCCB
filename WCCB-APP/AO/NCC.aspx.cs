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
using System.Globalization;
using System.IO;
public partial class AO_NCC : System.Web.UI.Page
{

    DateTime fromTm;
    DateTime toTm;

    DateTime AppointmentFrmDate;
    DateTime AppointmentToDate;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (ViewState["NCC"] != null)
        {
            if (ViewState["NCC"].ToString() == "Y")
            {
                btn_Approve.Enabled = false;
                tabMsg.Visible = true;
            }
        }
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
            BindDtlsForGenerateNCC();
            BindInspector();
        }

    }
    private void BindDtlsForGenerateNCC()
    {
        /// <summary>
        /// Purpose                     : To bind the application which NCC is generated..
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Mukesh Kumar on Feb 2012.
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
                hdnCustom.Value = ds.Tables[0].Rows[0]["CustomFlag"].ToString();//Added by Asad for BE from Custom (AO_PROC_24 2)
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                lblInsOfficer.Text = ds.Tables[1].Rows[0]["Name"].ToString();
                lblAppointed.Text = ds.Tables[1].Rows[0]["Date"].ToString();
                lblAppointmentTime.Text = ds.Tables[1].Rows[0]["From"].ToString();
                lblAppointmentTimeTo.Text = ds.Tables[1].Rows[0]["To"].ToString();
            }

            if (ds.Tables[2].Rows.Count > 0)
            {
                gridRejRecommDtls.DataSource = ds.Tables[2];
                gridRejRecommDtls.DataBind();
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

    private void BindInspector()
    {
        /// <summary>
        /// Purpose                     : To bind the inspector details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Mukesh Kumar on Feb 2012.
        /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myProp = new FSSAIProperty();
            myProp.QType = "3";
            myProp.AOID = Session["AOID"].ToString();
            Client.Open();
            DataSet ds = Client.GetInspector(myProp);
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                drp_Inspectors.DataSource = ds.Tables[0];
                drp_Inspectors.DataTextField = "INS";
                drp_Inspectors.DataValueField = "INID";
                drp_Inspectors.DataBind();
                drp_Inspectors.Items.Insert(0, new ListItem("-Select-"));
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

    protected void btn_Approve_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To genereated the NCC of the application(s)
        /// Created by                  : FICS Development Team
        /// Created on                  : Apr 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Mukesh Kumar on Apr 2013.
        /// </summary>

       if (txt_Remarks.Text == "")
        {

          ER.Visible = true;
            lbl_ER.Text = "Please Enter Remark";
            SC_DIV.Visible = false;
           return; }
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
                rdlActionList.Enabled = false;
                //For SW RLO Message
                if (hdnCustom.Value == "Y")
                {
                    GetDetails();
                }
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

    void GetDetails()
    {

        /// <summary>
        /// Purpose                     : To get the NOC status for the Custom Table and update the release order number.
        /// Created by                  : FICS Development Team
        /// Created on                  : Apr 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Mukesh Kumar on Apr 2013.
        /// </summary>
        int i = 0;

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();

            ds = client.GetNOCStatusForCustomTables(lbl_AppNo.Text, lbl_BOE.Text, lbl_BOEDate.Text,"", Session["ItemCdRej"].ToString(), Session["AOID"].ToString());

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                StringBuilder str = new StringBuilder();
                dt = ds.Tables[0];
                //string UniqueId = "Error";
                foreach (DataRow dr in dt.Rows)
                {
                    string header = "";
                    if (dr["header"].ToString().Trim() != "")
                    {
                        header = dr["header"].ToString().Trim();
                        string cfs = header.Substring(8, 6);
                        header = header.Substring(0, 8) + "FSSAI" + header.Substring(14, 4) + cfs + header.Substring(23, 12) + "SWCHI02" + header.Substring(42, header.Length - 42);
                    }
                    string[] FileName1 = dr["FileName"].ToString().Split('.');
                    str.Append(header);
                    str.Append("\n");
                    str.Append("<BE_RELORDER>");
                    str.Append("\n");
                    str.Append("F" + (char)29);
                    str.Append(dr["UniqueId"].ToString() + (char)29);
                    str.Append(FileName1[0].ToString() + (char)29);
                    str.Append("FSSAI" + (char)29);
                    str.Append(dr["CHA_Code"].ToString() + (char)29);
                    str.Append(dr["BOE_NO"].ToString() + (char)29);
                    str.Append(dr["BOE_Date"].ToString() + (char)29);
                    str.Append(dr["INVOICE_SR_NO"].ToString() + (char)29);
                    str.Append(dr["ITEM_NO"].ToString() + (char)29);
                    str.Append(dr["PERMIT_NO"].ToString() + (char)29);
                    str.Append(dr["PERMIT_DATE"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_TYPE"].ToString() + (char)29);
                    str.Append(dr["NO_OF_DAYS"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_NO"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_DATE"].ToString() + (char)29);
                    str.Append(dr["NATURE_OF_NON_COMPLIANCE"].ToString() + (char)29);
                    str.Append(dr["RO_OFFICE_CODE_OR_NAME"].ToString());
                    // str.Append(dr["ErrorCode"].ToString());

                    str.Append("\n");
                    str.Append("<END_BE_RELORDER>");
                    str.Append("\n");
                    str.Append(dr["Footer"].ToString());
                    str.Append("\n");

                    //UniqueId = dr["UniqueId"].ToString();

                }

                string AckFileName = "FSSAISWCHI02" + ds.Tables[0].Rows[0]["CHA_CODE"].ToString() + ds.Tables[0].Rows[0]["BOE_DATE"].ToString() + ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString() + ".rlo";

                //File.WriteAllText("D:\\FSSAI-Applications\\FICS_SingleWindow\\OUTBOUND\\Out_Tmp\\" + AckFileName, str.ToString());


                string RLO_Path = ConfigurationManager.AppSettings["FSSAI_RLO_Path"].ToString();
                File.WriteAllText(RLO_Path + AckFileName, str.ToString());
                UpdateRLOFileDetail(AckFileName, ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString());//--To update RLO file Name (Asad, 23072015)


            }
            //}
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

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }

    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("RejRecomm.aspx", false);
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

    protected void btnSeekClar_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To insert the lab clarification details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
       if (txt_Remarks.Text == "")
        {

            ER.Visible = true;
            lbl_ER.Text = "Please Enter Remark";
            SC_DIV.Visible = false;
           return; }
        int i = 0;
        i = SeekClarification(Session["App_ID"].ToString(), Session["ItemCdRej"].ToString(), txt_Remarks.Text, Session["AOID"].ToString());
        if (i == 1)
        {
            SC_DIV.Visible = true;
            lbl_Success.Text = "Application has been sent for clarification successfully";
            btnSeekClar.Visible = false;
            btn_Approve.Visible = false;
            btnAssign.Visible = false;
            rdlActionList.Enabled = false;
            ClearControls();
        }
        else
        {
            ER.Visible = true;
            SC_DIV.Visible = false;
            lbl_ER.Text = "Server Error try Again";
        }
       
    }

    protected void btnAssign_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Re-assignment of Inspector For Reject Recommendation by AO. 
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        if (txt_Remarks.Text == "")
        {
            ER.Visible = true;
            lbl_ER.Text = "Please Enter Remark";
            SC_DIV.Visible = false;
            return; }
        if (ValidateForm())
        {
                  int j = 0;
                  string FromTime1 = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + ":00 " + drpAPfrom.SelectedValue;
                    string ToTime1 = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + ":00 " + drpAPto.SelectedValue;
                    string AppDate = txt_AppntDT.Text.ToString();

                    DateTimeFormatInfo format1 = new DateTimeFormatInfo();
                    format1.ShortDatePattern = "dd-MM-yyyy";

                    string AppDatefrmTime = AppDate + " " + FromTime1;
                    string AppDateToTime = AppDate + " " + ToTime1;

                    AppointmentFrmDate = DateTime.Parse(AppDatefrmTime, format1);
                    AppointmentToDate = DateTime.Parse(AppDateToTime, format1);
                    j = AssignInspector(Session["App_ID"].ToString(), Session["ItemCdRej"].ToString(), Session["VICFSLoc"].ToString(), drp_Inspectors.SelectedValue.ToString(), AppointmentFrmDate.ToString("yyyy-MM-dd HH:mm:ss"), AppointmentToDate.ToString("yyyy-MM-dd HH:mm:ss"), txt_Remarks.Text, "R", Session["AOID"].ToString());

               if (j == 1)
            {
                SC_DIV.Visible = true;
                ER.Visible = false;
                lbl_Success.Text = "Application(s) have been Re-assigned Successfully";
                rdlActionList.Enabled = false;
                btnAssign.Visible = false;
                ViewState["INS"] = drp_Inspectors.Text;
                ViewState["Date"] = txt_AppntDT.Text;
               

                string Msg = "<table align=center width=70% cellpadding=1 cellspacing=1  border=thin border-color=#000000>";


                Msg = Msg + "<tr><td>ApplicationID : " + Session["App_ID"].ToString()+"," + " Product : " + Session["Product"].ToString() + " CFS Location : " + Session["VICFSLoc"].ToString() + "</td></tr>";

                
                Msg = Msg + "</table>";

                // Added by Vishwa //
                System.Threading.Thread t = new System.Threading.Thread(delegate()
                {
                    SendMailToCHA(Session["App_ID"].ToString() + ",", ViewState["Date"].ToString(), FromTime1, ToTime1, ViewState["INS"].ToString());
                    BindUserDetailsForMailMsgToInspector(Msg, ViewState["INS"].ToString());

                });
                t.IsBackground = true;
                t.Start();
                ClearControls();
            }

            else
            {
                ER.Visible = true;
                lbl_ER.Text = "Server Error Please try Again";
                SC_DIV.Visible = false;
            }


           
        }

    }


    private int SeekClarification(string ConsignmentId, string Itemcode, string AORemark, string CreatedBy)
    {
        /// <summary>
        /// Purpose                     : To insert the lab clarification details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty myProp = new FSSAIProperty();
        int i = 0;
        try
        {

            Client.Open();
            i = Client.SeekClarification(ConsignmentId, Itemcode, AORemark, CreatedBy);
            Client.Close();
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

        return i;
    }


    bool ValidateForm()
    {
        /// <summary>
        /// Purpose                     : To validate the controls.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        
        bool flag = true;
       DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";

            string AppDate = txt_AppntDT.Text.ToString();
            string CurDate = DateTime.Today.ToString("dd/MM/yyyy");

            if (drp_Inspectors.SelectedIndex == 0)
            {
                flag = false;
                ER.Visible = true;
                SC_DIV.Visible = false;
                lbl_ER.Text = "PLEASE SELECT INSPECTOR NAME FROM THE LIST";
            }
            string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + " " + drpAPfrom.SelectedValue;
            fromTm = Convert.ToDateTime(FromTime);

            string ToTime = drpHHto.SelectedValue + ":" + drpMMto.SelectedValue + " " + drpAPto.SelectedValue;
            toTm = Convert.ToDateTime(ToTime);

            if (txt_AppntDT.Text != "")
            {
                DateTime AppointDate = DateTime.Parse(AppDate, format);
                DateTime CurrentDate = DateTime.Parse(CurDate, format);
                if (AppointDate == CurrentDate)
                {
                    if (fromTm.TimeOfDay > toTm.TimeOfDay)
                    {
                        flag = false;
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
                        SC_DIV.Visible = false;
                    }
                    else if (fromTm.TimeOfDay == toTm.TimeOfDay)
                    {
                        flag = false;
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                        SC_DIV.Visible = false;
                    }
                    else if ((fromTm.TimeOfDay < DateTime.Now.TimeOfDay) || toTm.TimeOfDay < DateTime.Now.TimeOfDay)
                    {
                        flag = false;
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' AND 'TO TIME' CAN NOT BE EARLIER THAN CURRENT TIME";
                        SC_DIV.Visible = false;
                    }

                }
                else if (AppointDate > CurrentDate)
                {
                    if (fromTm.TimeOfDay > toTm.TimeOfDay)
                    {
                        flag = false;
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE GREATER THAN 'TO' TIME";
                        SC_DIV.Visible = false;
                    }
                    else if (fromTm.TimeOfDay == toTm.TimeOfDay)
                    {
                        flag = false;
                        ER.Visible = true;
                        lbl_ER.Text = "APPOINTMENT 'FROM TIME' CAN NOT BE EQUAL 'TO' TIME";
                        SC_DIV.Visible = false;
                    }
                }
                else if (AppointDate < CurrentDate)
                {
                    flag = false;
                    ER.Visible = true;
                    lbl_ER.Text = "APPOINTMENT DATE CAN NOT BE EARLIER THAN CURRENT DATE";
                    SC_DIV.Visible = false;
                }
            }
            else
            {
                ER.Visible = true;
                lbl_ER.Text = "SELECT APPOINTMENT DATE";
                SC_DIV.Visible = false;
                flag = false;
            }

     
     
        return flag;
    }

    private int AssignInspector(string ConsignmentId, string Itemcode, string CFSLocation, string Inspector, string AppointFromDateTime, string AppointToDateTime, string Remark, string AppointmentType, string CreatedBy)
    {
        /// <summary>
        /// Purpose                     : To insert the application detail for assign inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty myProp = new FSSAIProperty();
        int i = 0;
        try
        {

            Client.Open();
            i = Client.AssignInspector(ConsignmentId, Itemcode, CFSLocation, Inspector, AppointFromDateTime, AppointToDateTime, Remark, AppointmentType, CreatedBy);
            Client.Close();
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

        return i;
    }

    void ClearControls()
    {
        drp_Inspectors.ClearSelection();
        txt_AppntDT.Text = "";
        txt_Remarks.Text = "";
    }

    void SendMailToCHA(string ConsignmentIds, string date, string fromtime, string totime, string inspector)
    {
        /// <summary>
        /// Purpose                     : To get the details of cha for sending mail.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        SendMail mail = new SendMail();

        try
        {
            DataSet ds = new DataSet();
            client.Open();
            ds = client.BindUserDetailsForMailMsg(ConsignmentIds);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    string MailMsg;
                    string MobileMsg = "INSPECTION OFFICER HAS BEEN RE-ASSIGNED  APPLICATION ID " + ds.Tables[0].Rows[i]["APPID"].ToString() + "</br><b>Product :</b> " + Session["Product"].ToString() + " CFS LOCATION " + ds.Tables[0].Rows[i]["CFSLoc"].ToString() + " WITH DATE " + date + " AND TIME FROM " + fromtime + " TO " + totime + " PLEASE LOGIN ON FICS FOR CONFIRMATION. </br> PLEASE LOGIN ON FICS FOR MORE DETAILS.";
                    MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";
                    MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\">" + MobileMsg + " </td></tr>";

                    MailMsg = MailMsg + "<tr><td><font color=#666666 face=Cambria>";
                    MailMsg = MailMsg + "<br/><a href=ics.WCCB.gov.in>Click here to login</a>";
                    MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ";
                    MailMsg = MailMsg + "<br/>-----------------------";
                    MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                    MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                    MailMsg = MailMsg + "</font></td></tr>";

                    MailMsg = MailMsg + "</table>";

                    string MailSubject = "NOC Application - WCCB Import Clearance System";

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Email"].ToString())))
                    {
                        int j = mail.Mail(ds.Tables[0].Rows[i]["Email"].ToString(), MailSubject, MailMsg);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Mobile"].ToString())))
                    {
                        //int k = mail.SendSMS(ds.Tables[0].Rows[i]["Mobile"].ToString(), MobileMsg);
                    }



                }
            }
        }

        catch (Exception Ex)
        {
            //ER.Visible = true;
            //lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY FICS SUPPORT TEAM ABOUT THIS ERROR";
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();


        }
        finally
        {


        }


    }


    void BindUserDetailsForMailMsgToInspector(string Msg, string InsID)
    {
        /// <summary>
        /// Purpose                     : To get the details of cha for sending mail.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();

        try
        {
            client.Open();
            DSUserDetails = client.GetUserDetailsForINSMailMsg(InsID);
            client.Close();
            string aa = mail.SendMailMsgForApplicationINS(DSUserDetails.Tables[0].Rows[0]["NAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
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
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            DSUserDetails.Dispose();
            DSUserDetails = null;

        }
    }

    //--To update RLO file Name (Asad, 23072015)
    protected void UpdateRLOFileDetail(string Filename, string Rlono)
    {
        /// <summary>
        /// Purpose                     : To update the  RLO file.
        /// Created by                  : FICS Development Team
        /// Created on                  : July 2015
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Asad onJuly 2015.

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
