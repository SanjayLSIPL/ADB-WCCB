using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.IO;
using System.Globalization;
using CHA;
using System.Web.Services;
using FSSAI_ImportLogin;

public partial class CHA_Update_KachaBOE : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || (Session["USERTYPE"].ToString() != "CHA" && Session["USERTYPE"].ToString() != "IMP"))
        {
            Response.Redirect("~/error.htm");
        }
        if (!Page.IsPostBack)
        {
            Bind_KBOE_Log();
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
            lnkAddDoc.Visible = false;
            trDoc2.Visible = false;
            trIGMDtls.Visible = true;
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

    private void Bind_KBOE_Log()
    {
        /// <summary>
        /// Purpose :This function is used to bind the BoE details which application is filed by kacha BoE.
        /// Created by : FICS Development Team.
        /// Created on : Feb 2011
        /// 27/08/2012 : Comments Added By Bhanu
        /// </summary>
        CHAClient client = new CHAClient();
        try
        {
            btn_Update.Visible = true;
            client.Open();
            DataSet ds = client.Select_KBOE_LogByCID(Convert.ToString(Session["CID_A"]));
            if (ds.Tables[0].Rows.Count > 1)
            {
                dvkboegrd.Visible = true;
                grdKBOEDetails.DataSource = ds.Tables[0];

                grdKBOEDetails.DataBind();
                hypDoc.Visible = true;
                hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[ds.Tables[0].Rows.Count - 1]["IGMDOC1"].ToString();
                lnk_DeleteFile.Visible = true;

                inpFileIGM1.Visible = false;
                btnAttachIGM1.Visible = false;
                lblboenotupdat.Visible = false;
                if (ds.Tables[0].Rows[ds.Tables[0].Rows.Count - 1]["IGMDOC1"].ToString() != "" && ds.Tables[0].Rows[ds.Tables[0].Rows.Count - 1]["IGMDOC1"].ToString() != null)
                {
                    hypDoc1.Visible = true;
                    hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + ds.Tables[0].Rows[ds.Tables[0].Rows.Count - 1]["IGMDOC2"].ToString();
                    lnk_DeleteFile.Visible = true;
                    trDoc2.Visible = false;
                }
            }
            else
            {
                dvlabl.Visible = true;
                lblboenotupdat.Text = "You have not updated IGM Details(Kacha BOE) yet.";
                lblboenotupdat.Visible = true;
            }
            client.Close();
        }
        catch (Exception ex)
        {
            client.Close();
        }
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
                client.Insert_IGM_Log(Convert.ToString(Session["CID_A"]), txtIGM.Text.Trim(), ViewState["IGMDoc1"].ToString(), ViewState["IGMDoc2"].ToString(),Convert.ToString(Session["USERID"]), txtIGMDATE.Text.Trim(), txtremarks.Text);
                client.Close();

                SC.Visible = true;
                lbl_Success.Text = "IGM has been updated successfully.";
                btn_Update.Enabled = false;
                Bind_KBOE_Log();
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
                trIGMDtls.Visible = false;
                btn_Update.Visible = false;
            }
            catch (Exception ex)
            {
                client.Close();
            }
        }
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CHA/KachaBOE_AppList.aspx");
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
   
    protected void grdKBOEDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDoc");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("lnkview");
            HiddenField hdnDocFile1 = (HiddenField)e.Row.FindControl("hdnDoc1");
            HyperLink hypDoc1 = (HyperLink)e.Row.FindControl("lnkview1");

            if (hdnDocFile.Value != "")
            {

                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hdnDocFile.Value;

                if (File.Exists(mpath))
                {

                    hypDoc.NavigateUrl = myDocURL;
                }
                else
                {
                    hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }
            else
            {
                hypDoc.Visible = false;
            }

            if (hdnDocFile1.Value != "")
            {

                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile1.Value;
                string mpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hdnDocFile1.Value;

                if (File.Exists(mpath))
                {

                    hypDoc1.NavigateUrl = myDocURL;
                }
                else
                {
                    hypDoc1.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }
            else
            {
                hypDoc1.Visible = false;
            }

        }
    }
  
}
