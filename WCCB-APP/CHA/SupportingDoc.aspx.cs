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
public partial class CHA_SupportingDoc : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindDetails();

            if (!string.IsNullOrEmpty(Request["Flag"]))
            {
                lblMsg.Text = "Document Saved Successfully";
                ddlDocName.ClearSelection();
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


     void BindDetails()
    {

        /// <summary>
        /// Purpose                     : This Function is used to Get the Supporting Documents.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2016
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DS = new DataSet();

        try
        {
            if ((Session["VIConsID"] != "" && Session["VIConsID"] != null) && (Session["VICfsLoc"] != "" && Session["VICfsLoc"] != null))// created by nandan rai (05/08/2015) only add if contion  if ((Session["VIConsID"] != "" || Session["VIConsID"] != null) && (Session["VICfsLoc"] != "" || Session["VICfsLoc"] != null))
            {
                Client.Open();
           
                    DS = Client.GetSupportingDocs(Session["VIConsID"].ToString(), Session["VICfsLoc"].ToString());
                Client.Close();
            if (DS.Tables.Count > 0)// created by nandan rai (05/08/2015) only add if contion  if (DS.Tables.Count>0)
            {
                if (DS.Tables[0].Rows.Count > 0)
                {
                    GVDoclist.DataSource = DS.Tables[0];
                    GVDoclist.DataBind();
                }
                else
                {
                    GVDoclist.DataSource = null;
                    GVDoclist.DataBind();

                }
            }
           }// end nanda rai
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
            DS.Dispose();
            DS = null;
        }

    }


    protected void GVDoclist_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnDocumentPath = (HiddenField)e.Row.FindControl("hdnDocumentPath");
            HyperLink lnkFile = (HyperLink)e.Row.FindControl("lnkFile");

            if (hdnDocumentPath.Value !="")
            {

                lnkFile.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocumentPath.Value;
                
            }
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CHAClient client = new CHAClient();

        try
        {

            if (ddlDocName.SelectedItem.Text == "--Select--")
            {
                lblMsg.Text = "Select Supporting Document";
                return;
            }
            if (FileUploadDoc.HasFile==false)
            {
                lblMsg.Text = "Upload Supporting Document";
                return;
            }

            foreach (GridViewRow row in GVDoclist.Rows)
            {
                Label lblDoc = row.FindControl("DocName") as Label;
                if (lblDoc.Text == ddlDocName.SelectedItem.Text)
                {
                    lblMsg.Text = ddlDocName.SelectedItem.Text + " already Uploaded";
                    return;
                }

            }


            string fileExt = System.IO.Path.GetExtension(FileUploadDoc.PostedFile.FileName);

            if (fileExt == ".doc" || fileExt == ".DOC" || fileExt == ".docx" || fileExt == ".DOCX" || fileExt == ".pdf" || fileExt == ".PDF" || fileExt == ".gif" || fileExt == ".GIF" || fileExt == ".jpg" || fileExt == ".JPG" || fileExt == ".jpeg" || fileExt == ".JPEG")
            {

            }
            else
            {
                string message = "File type not supported, Only doc,docx,xls,xlsx,pdf,GIF,JPG,JPEG";

                ScriptManager.RegisterStartupScript(btnSave, this.GetType(), "Popup", "alert('" + message + "');", true);

                return;
            }

            int filesize = FileUploadDoc.PostedFile.ContentLength;
            if (filesize > 3145728)
            {

                string message = "File size exceeds 3 MB ";

                ScriptManager.RegisterStartupScript(btnSave, this.GetType(), "Popup", "alert('" + message + "');", true);
                return;
            }

            client.Open();
            string doc_ID = client.Get_DocumentID();
            string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
            string ext = Path.GetExtension(Path.GetFileName(FileUploadDoc.PostedFile.FileName));
           
            string fileName = "SupDOc_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
            string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
            string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
            string FilePath1 = path + FilePath;
            fileName = FilePath + "/" + fileName;
            if (!Directory.Exists(FilePath1))
            {
                Directory.CreateDirectory(FilePath1);
            }


            clsFileUpload.CHA_Doc_Save(FileUploadDoc, fileName);
            int i = client.InsertSupportingDocs(Session["VIConsID"].ToString(), Session["VICfsLoc"].ToString(), ddlDocName.SelectedItem.Text, fileName);
                if (i== 1)
                {
                    lblMsg.Text =  " Document Saved Successfully";
                    ddlDocName.ClearSelection();
                    client.Close();
                    BindDetails();
                    Response.Redirect("SupportingDoc.aspx?Flag="+1);
                   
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


    protected void Btn_Back(object sender, EventArgs e)
    {
        Response.Redirect("InsVINotdone.aspx");
    }

    protected void GVDoclist_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CHAClient client = new CHAClient();
        GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;


        try
        {
            if (e.CommandName == "Delete")
            {
                HiddenField DocID = (HiddenField)row.FindControl("DocID");
                client.Open();
                int i = client.DeleteDoc(DocID.Value);
                client.Close();
                BindDetails();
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
       
     
    }

    public void GVDoclist_RowDeleting(Object sender, GridViewDeleteEventArgs e)
    {

    }

    protected void Btn_Submit(object sender, EventArgs e)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CHAClient client = new CHAClient();

        if (txtRemark.Text=="")
        {
            string message = "Please Enter Remark ";

            ScriptManager.RegisterStartupScript(BtnSubmit, this.GetType(), "Popup", "alert('" + message + "');", true);
            return;
        }

        if (GVDoclist.Rows.Count == 0)
        {
            string message = "Please Upload supporting Document ";

            ScriptManager.RegisterStartupScript(BtnSubmit, this.GetType(), "Popup", "alert('" + message + "');", true);
            return;
        }

        try
        {
            
                client.Open();
                int i = client.SubmitDoc(Session["VIConsID"].ToString(), Session["VICfsLoc"].ToString(), txtRemark.Text);
                Session.Remove("VIConsID");
                Session.Remove("VICfsLoc");
                client.Close();
                BindDetails();
                Response.Redirect("SuccessMSG.aspx");
            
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
    }
}
