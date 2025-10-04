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

public partial class CHA_UpdateBOE : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        Page.MaintainScrollPositionOnPostBack = true;
        if (!Page.IsPostBack)
        {
            Bind_KBOE_Log();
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
        /// Purpose                     : This function is used to bind the application details which is filed without BoE.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2014
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        try
        {
            client.Open();
            DataSet ds = client.GetBOEBYConsignmnetId(Convert.ToString(Session["CID_A"]));
            GVLabPFA.DataSource = ds.Tables[1];
            GVLabPFA.DataBind();
            if (ds.Tables[0].Rows.Count > 0)
            {
                dvkboegrd.Visible = true;
                grdKBOEDetails.DataSource = ds.Tables[0];
                grdKBOEDetails.DataBind();
                lblboenotupdat.Visible = false;
            }
            else
            {
                dvlabl.Visible = true;
                lblboenotupdat.Text = "You have not updated  BOE details yet.";
                lblboenotupdat.Visible = true;
            }
            client.Close();
        }
        catch (Exception ex)
        {
            client.Close();
        }
    }

    protected void GVLabPFA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblPFa = (Label)e.Row.FindControl("lblFile");
            HyperLink lnkFile = (HyperLink)e.Row.FindControl("lnkFile");

            if (lblPFa != null)
            {
                if (lblPFa.Text == "N/A")
                {
                    lnkFile.Visible = false;
                }
                else
                {
                    lnkFile.Visible = true;
                    lblPFa.Visible = false;
                    lnkFile.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + lblPFa.Text;
                }
            }
        }
    }

    protected void GVLabPFA_RowEditing(object sender, GridViewEditEventArgs e)
    {

        GVLabPFA.EditIndex = e.NewEditIndex;
        Bind_KBOE_Log();
    }
    protected void GVLabPFA_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
      
        GVLabPFA.EditIndex = -1;
        Bind_KBOE_Log();
    }
    protected void GVLabPFA_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CHAClient client = new CHAClient();
        FileUploadValidation FUVal = new FileUploadValidation();

        try
        {
            string UniqueId = GVLabPFA.DataKeys[e.RowIndex].Value.ToString();
            TextBox txtBOE = (TextBox)GVLabPFA.Rows[e.RowIndex].FindControl("txtBOE");
            TextBox txtDate = (TextBox)GVLabPFA.Rows[e.RowIndex].FindControl("txtDate");
            FileUpload FileUpload = (FileUpload)GVLabPFA.Rows[e.RowIndex].FindControl("FileUpload");
            HiddenField hdnIEcode = (HiddenField)GVLabPFA.Rows[e.RowIndex].FindControl("hdnIECODE");
            Label lblName = (Label)GVLabPFA.Rows[e.RowIndex].FindControl("lblName");
            //*********************Added By Jitendra as on 10.09.2014**********************************//
            Label lblErrBOEAttGA1 = (Label)GVLabPFA.Rows[e.RowIndex].FindControl("lblErrBOEAttGA1");
            lblErrBOEAttGA1.Visible = true;
            //*******************************************************************************************//

            client.Open();
            string doc_ID = client.Get_DocumentID();

            string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
            string ext = Path.GetExtension(Path.GetFileName(FileUpload.PostedFile.FileName));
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


            clsFileUpload.CHA_Doc_Save(FileUpload, fileName);
            if (txtBOE.Text.Trim() == "N/A" || txtDate.Text.Trim() == "N/A")
            {
                lblMsg.Text = "Invalid Value  N/A ";
            }
            else
            {
               
                bool boolFlag = client.CheckDuplicateBOEByConsID(txtBOE.Text.Trim(), Convert.ToString(Session["CID_A"]), Convert.ToString(Session["IGMNo"]), Convert.ToString(Session["PortID"]),txtDate.Text.Trim());
              if (boolFlag == true)
                {
                    lblMsg.Text = "Bill Of Entry No. Already Exists!!";
                    txtBOE.Text = string.Empty;
                    txtBOE.Focus();
                    Form.DefaultFocus = "txtBOEGA";
                    client.Close();
                    return;
                }
                else
                {
                    //************ADDED BY JITENDRA AS ON 17.06.2015***********************//

                    //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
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
                        string returnvalue = client.UpdateBOE_Log(Convert.ToString(Session["CID_A"]), hdnIEcode.Value, txtBOE.Text.Trim(), fileName, Convert.ToString(Session["USERID"]), txtDate.Text.Trim(), "", UniqueId, "10");
                        if (returnvalue == "1")
                        {
                            lblMsg.Text = "BOE Updated for" + " " + lblName.Text;
                            GVLabPFA.EditIndex = -1;
                            Bind_KBOE_Log();
                        }
                        else
                        {
                            lblMsg.Text = "Bill Of Entry No. Already Exists!!";
                            GVLabPFA.EditIndex = -1;
                            Bind_KBOE_Log();
                        }
                    }
      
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

    
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CHA/WithoutBOE_AppList.aspx");
    }
  
  
    /// <summary>
    /// vaseem on 18-12-2013
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void grdKBOEDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDoc");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("lnkview");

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

        }
    }
}