using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InspectionOfficer;
using FSSAI_ImportLogin;
using CHA;
using System.Configuration;


public partial class INS_ListofRejRecmmClar : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        Page.MaintainScrollPositionOnPostBack = true;
        
        if (!IsPostBack)
        {
            Bind_Application();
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

    private void Bind_Application()
    {
        /// <summary>
        /// Purpose                     : To get List of Rejected Recommendation  Application(s) which clarification is pending.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        InspectionOfficerClient client = new InspectionOfficerClient();
        try
        {
            client.Open();
            DataSet ds = client.RejRecommClarification(Session["InspOfficerID"].ToString());
            GVLabPFA.DataSource = ds.Tables[0];
            GVLabPFA.DataBind();
            
          
            client.Close();
        }
        catch (Exception ex)
        {
            client.Close();
        }
    }


    protected void GVLabPFA_RowEditing(object sender, GridViewEditEventArgs e)
    {

        GVLabPFA.EditIndex = e.NewEditIndex;
        Bind_Application();
    }
    protected void GVLabPFA_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {

        GVLabPFA.EditIndex = -1;
        Bind_Application();
    }
    protected void GVLabPFA_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        /// <summary>
        /// Purpose                     : To update the List of Rejected Recommendation  Application(s) which clarification is pending.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        InspectionOfficerClient client = new InspectionOfficerClient();
        CHAClient clientCha = new CHAClient();

        try
        {
            string UniqueId = GVLabPFA.DataKeys[e.RowIndex].Values[0].ToString();
            string ConsignmentID = GVLabPFA.DataKeys[e.RowIndex].Values[1].ToString();
            string ItemCode = GVLabPFA.DataKeys[e.RowIndex].Values[2].ToString();
            TextBox txtInspectorRemark = (TextBox)GVLabPFA.Rows[e.RowIndex].FindControl("txtInspectorRemark");
            FileUpload FileUpload = (FileUpload)GVLabPFA.Rows[e.RowIndex].FindControl("FileUpload");
            client.Open();
            string doc_ID = clientCha.Get_DocumentID();
            string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
            string ext = Path.GetExtension(Path.GetFileName(FileUpload.PostedFile.FileName));

            int filesize = FileUpload.PostedFile.ContentLength;
            if (filesize > 3145728)
            {

                string message = "File size exceeds 3 MB ";

                ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + message + "');", true);
                return;
                
                
            }
            string fileExt = System.IO.Path.GetExtension(FileUpload.PostedFile.FileName);

            if (fileExt == ".doc" || fileExt == ".DOC" || fileExt == ".docx" || fileExt == ".DOCX" || fileExt == ".pdf" || fileExt == ".PDF" || fileExt == ".xls" || fileExt == ".xlsx" || fileExt == ".txt" || fileExt == ".TXT")
            {

            }
            else
            {
                string message = "File type not supported, Only doc,docx,xls,xlsx,pdf";

                ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + message + "');", true);
                return;
                
            }

            string str = doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
            //**************By jitendra as  on 19-01-2015************************//
            string fileName = "INS_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
            string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
            string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
            string FilePath1 = path + FilePath;
            fileName = FilePath + "/" + fileName;
            if (!Directory.Exists(FilePath1))
            {
                Directory.CreateDirectory(FilePath1);
            }
            //*********************End*****************************************//
            clsFileUpload.CHA_Doc_Save(FileUpload, fileName);
            client.UpdateRejRecommClarification(txtInspectorRemark.Text, fileName, UniqueId, ConsignmentID, ItemCode);
            GVLabPFA.EditIndex = -1;
            Bind_Application();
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

}