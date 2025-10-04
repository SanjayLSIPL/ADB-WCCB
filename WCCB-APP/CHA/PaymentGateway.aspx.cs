using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CHA;
using FSSAI_ImportLogin;
using System.Data;
using System.Web.Services;
using System.IO;
using System.Configuration;


public partial class CHA_PaymentGateway : System.Web.UI.Page
{
    private Random random = new Random();
    string id = "", amount = "", ErrMsg = "", amountWithoutTax = "", ServiceTax = "", Sample = "";
    int Status = 0;
    CHAClient client = new CHAClient();
    CompositeDataTypes myprop = new CompositeDataTypes();
    URLRandomNumber randomnumber = new URLRandomNumber();
    
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] != null && Session["USERTYPE"] != null)
        {
            if (Session["USERTYPE"].ToString() == "CHA" || Session["USERTYPE"].ToString() == "IMP")
            {
                Session["TransactionID"] = null;
                id = Session["CID_A"].ToString();// Request.QueryString["ConsignmentID"].ToString();
                amount = Session["Pay"].ToString();// Request.QueryString["Payment"].ToString();
                amountWithoutTax = Session["Amount"].ToString();// Request.QueryString["Amount"].ToString();
                ServiceTax = Session["Tax"].ToString();// Request.QueryString["ServiceTax"].ToString();
                Sample = Session["Sample"].ToString();// Request.QueryString["TotalSample"].ToString();
               if (!Page.IsPostBack)
                {
                    BindPGDetailsForApp();

                    lblAppid.Text = id.ToString();
                    Session["CID_A"] = id.ToString();
                    lblPayment.Text = amount.ToString();

                    double GrossAmt = double.Parse(lblPayment.Text.ToString());
                    Session["AmountBOB"] = GrossAmt;//For BOB
                    double NetAmount = ((GrossAmt * 1.8) / 100) + GrossAmt;
                    //double NetAmount = GrossAmt;
                    NetAmount = Math.Round(NetAmount, 2);
                    // lbl_netAmount.Text = NetAmount.ToString();
                    Session["AppID_Tr"] = lblAppid.Text;
                    Session["NetAmount"] = NetAmount.ToString();//For SBI
                    DateTime dt = new DateTime();
                    dt = DateTime.Now;
                    string MrtxnId = lblAppid.Text.ToString() + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString() + dt.Minute.ToString() + dt.Second.ToString();
                    Session["TransactionID"] = MrtxnId.Substring(3, MrtxnId.Length - 3);
                    //lblAmount.Text = amountWithoutTax.ToString();
                    //lblService.Text = ServiceTax.ToString();
                    //lblSample.Text = Sample.ToString();
                    //lblErrCaptcha.Visible = false;
                    hdnConID.Value = id.ToString();
                    if (Session["Item"] == null)
                        hdnItemCode.Value = null;
                    else
                        hdnItemCode.Value = Session["Item"].ToString();
                    if (Session["ReTest"] == null)
                        hdnRetestFlag.Value = null;
                    else
                        hdnRetestFlag.Value = Session["ReTest"].ToString();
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
            else
            {
                Response.Redirect("~/error.htm");
            }
        }
        else
        {
            Response.Redirect("~/error.htm");
        }
      }

    void BindPGDetailsForApp()
    {
        /// <summary>
        /// Purpose                     : This function is used to get the SecretKey and url port wise to pass as a parameter in payment gateway.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>

        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            DataSet ds = new DataSet();
            client.Open();
            ds = client.BindPGDetailsForConsignment(id);
            client.Close();
         //***********Added By jitendra as on 26/04/2014***********************//
            if(ds.Tables[0].Rows.Count>0)
            {
              Session["Seckey"] = ds.Tables[0].Rows[0]["SecretKey"].ToString();
              hdnURL.Value = ds.Tables[0].Rows[0]["URL"].ToString();
            
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
               Session["Seckey"] = ds.Tables[1].Rows[0]["SecretKey"].ToString();
               hdnURL.Value = ds.Tables[1].Rows[0]["URL"].ToString();
             
            }
            //**************************************************************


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
        if (Session["ReTest"] != "")
        {
            if (Session["ReTest"] != "Y")
            {
                if (Session["USERTYPE"] == "CHA")
                {
                    Response.Redirect("../CHA/List_Payment.aspx");
                }
                else if (Session["USERTYPE"] == "IMP")
                {
                    Response.Redirect("../Importer/List_Payment.aspx");
                }
                else
                {
                    Response.Redirect("../AOLogin.aspx");
                }
            }
            if (Session["ReTest"] == "Y")
            {
                if (Session["USERTYPE"] == "CHA")
                {
                    Response.Redirect("~/CHA/List_Retest_Payment.aspx");
                }
                else if (Session["USERTYPE"] == "IMP")
                {
                    Response.Redirect("~/Importer/List_Retest_Payment.aspx");
                }
                else
                {
                    Response.Redirect("~/AOLogin.aspx");
                }

            }
        }
    }
    protected void btn_Pay_Click(object sender, EventArgs e)
    {
       Response.Redirect("../PG/PG_SSL1.aspx");
    }

    protected void rdlpayment_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdlPayment.SelectedValue == "1")
        {
          
            Fieldset1.Visible = true;
            trBOBPay.Visible = false;
            trBOBTxnCharges.Visible = false;
        }
        else
        {
         
            Fieldset1.Visible = true;
            trBOBPay.Visible=true;
            trBOBTxnCharges.Visible = true;

        }
    }

    [WebMethod]
    public static int CheckPayStatus(string ConsID, string Itemcode, string RetestFlag)
    {
        /// <summary>
        /// Purpose                     :This function is used to check the duplicate payment which is done by user.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        /// 
      

        CHAClient client = new CHAClient();
        client.Open();
        int boolFlag = client.CheckPayStatus(ConsID, Itemcode, RetestFlag);
        client.Close();
        return boolFlag;
    }

    protected void btn_Update_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : this button event is used to insert the IGM log Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        if (lnk_DeleteFile.Visible == false)
        {
            dverro.Visible = true;
            lblerror.Visible = true;
            lblerror.Text = "Please Upload Out Check/Delivery Order/ Detention Memo.";
        }
        else
        {
            CHAClient client = new CHAClient();
            try
            {
                client.Open();
                if (ViewState["IGMDoc2"] == null)
                {
                    ViewState["IGMDoc2"] = "";
                }
                client.Insert_IGM_Log(Convert.ToString(Session["CID_A"]), txtIGM.Text.Trim(), ViewState["IGMDoc1"].ToString(), ViewState["IGMDoc2"].ToString(), Convert.ToString(Session["USERID"]), txtIGMDATE.Text.Trim(), txtremarks.Text);
                client.Close();

                SC.Visible = true;
                lbl_Success.Text = "IGM has been updated successfully.";
                btn_Update.Enabled = false;
                //Bind_KBOE_Log();
                inpFileIGM1.Attributes.Clear();
                hypDoc.Visible = false;

                inpFileIGM1.Visible = true;
                //RequiredFieldValidator11.Visible = true;
                btnAttachIGM1.Visible = true;
                lnk_DeleteFile.Visible = false;

                inpFileIGM2.Attributes.Clear();
                hypDoc1.Visible = false;

                inpFileIGM2.Visible = true;
                //RequiredFieldValidator11.Visible = true;
                btnAttachIGM2.Visible = true;
                lnk_DeleteFile1.Visible = false;
                txtremarks.Text = "";
                //trIGMDtls.Visible = false;
                btn_Update.Visible = false;
            }
            catch (Exception ex)
            {
                client.Close();
            }
        }
    }

    protected void btnAttachIGM1_Click(object sender, EventArgs e)
    {
        lblerror.Visible = false;
        lblErrBOEAttGA.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            //Finds the controls in the gridview row.
            if ((inpFileIGM1.FileName == ""))
            {
                //lblMessage.Text = "Error - a file name must be specified.";
                lblErrBOEAttGA.Visible = true;
                lblErrBOEAttGA.Text = "Select File to Attach";
                return;

            }
            else
            {
                int fileSzBOE = inpFileIGM1.PostedFile.ContentLength;
                if (fileSzBOE > 3145728)
                {
                    lblErrBOEAttGA.Visible = true;
                    lblErrBOEAttGA.Text = "File size exceeds  3 MB";
                    return;

                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileIGM1.PostedFile.FileName));
                string str = doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                // string fileName = "AppDocs/BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = "BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                ViewState["IGMDoc1"] = fileName;

                clsFileUpload.CHA_Doc_Save(inpFileIGM1, fileName);
                //inpFileBOEGA.PostedFile.SaveAs(path + "\\" + fileName);

                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                // string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {

                        File.Delete(PathF1);
                        lblErrBOEAttGA.Visible = true;
                        lblErrBOEAttGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    ViewState["IGMDoc1"] = fileName;
                    hypDoc.Visible = true;
                    hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    inpFileIGM1.Visible = false;
                    //RequiredFieldValidator11.Visible = false;
                    revd.Visible = false;
                    btnAttachIGM1.Visible = false;
                    lnk_DeleteFile.Visible = true;
                    lnkAddDoc.Visible = true;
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


    protected void btnAttachIGM2_Click(object sender, EventArgs e)
    {
        lblerror.Visible = false;
        lblErrBOEAttGA.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            //Finds the controls in the gridview row.
            if ((inpFileIGM2.FileName == ""))
            {
                //lblMessage.Text = "Error - a file name must be specified.";
                lblErrBOEAttGA1.Visible = true;
                lblErrBOEAttGA1.Text = "Select File to Attach";
                return;

            }
            else
            {
                int fileSzBOE = inpFileIGM2.PostedFile.ContentLength;
                if (fileSzBOE > 3145728)
                {
                    lblErrBOEAttGA1.Visible = true;
                    lblErrBOEAttGA1.Text = "File size exceeds  3 MB";
                    return;

                }


                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileIGM2.PostedFile.FileName));
                string str = doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                //string fileName = "AppDocs/BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = "BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//
                ViewState["IGMDoc2"] = fileName;

                clsFileUpload.CHA_Doc_Save(inpFileIGM2, fileName);
                //inpFileBOEGA.PostedFile.SaveAs(path + "\\" + fileName);

                //************ADDED BY JITENDRA AS ON 06.09.2014***********************//

                // string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        lblErrBOEAttGA1.Visible = true;
                        lblErrBOEAttGA1.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    ViewState["IGMDoc2"] = fileName;
                    hypDoc1.Visible = true;
                    hypDoc1.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    inpFileIGM2.Visible = false;
                    //RequiredFieldValidator11.Visible = false;
                    revd.Visible = false;
                    btnAttachIGM2.Visible = false;
                    lnk_DeleteFile1.Visible = true;
                    lnkAddDoc.Visible = false;

                }
                //**************************************************************************************************//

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

    protected void lnk_DeleteFile_Click(object sender, EventArgs e)
    {
        inpFileIGM1.Attributes.Clear();
        hypDoc.Visible = false;

        inpFileIGM1.Visible = true;
        //RequiredFieldValidator11.Visible = true;
        btnAttachIGM1.Visible = true;
        lnk_DeleteFile.Visible = false;
    }

    protected void lnk_DeleteFile1_Click(object sender, EventArgs e)
    {
        inpFileIGM2.Attributes.Clear();
        hypDoc1.Visible = false;
        lnk_DeleteFile1.Visible = false;
        lnkAddDoc.Visible = true;
        trDoc2.Visible = false;
    }

    protected void lnk_AddMore_Click(object sender, EventArgs e)
    {
        trDoc2.Visible = true;
        lnkAddDoc.Visible = false;
    }
}
