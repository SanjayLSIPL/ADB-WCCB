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
using System.Data;
using FSSAI_ImportLogin;
using FSSAI_AdminRole;

public partial class Admin_FSSAIForumDtls : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindDetails();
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
    protected void btnSave_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To insert the forum details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        if (Page.IsValid)
        {
            if (FileAttachmnt.HasFile)
            {
                int fileSize = FileAttachmnt.PostedFile.ContentLength;
                if (fileSize > 3145728)
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "File size exceeds  3 MB";
                    return;

                }
            }
            FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            try
            {
                AddNew ForumDtl = new AddNew();
                if (Session["USERID"] != null)
                {
                    ForumDtl.UserID = Session["USERID"].ToString();
                }
                client.Open();
                DataSet DsUniqId = client.GetUniqueId();

                if (FileAttachmnt.HasFile == true)
                {
                    string Virualpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + "/ForumDoc";
                    //string Virualpath = Server.MapPath("../writereaddata/ForumDoc");

                    string fileName = DsUniqId.Tables[0].Rows[0][0].ToString() + FileAttachmnt.FileName;

                    //**************By jitendra as  on 20-01-2015************************//

                    // string fileName = "BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                    string FilePath = "ForumDoc" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                    string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                    string FilePath1 = path + FilePath;
                    fileName = FilePath + "/" + fileName;
                    if (!Directory.Exists(FilePath1))
                    {
                        Directory.CreateDirectory(FilePath1);
                    }

                    clsFileUpload.CHA_Doc_Save(FileAttachmnt, fileName);
                    //FileAttachmnt.PostedFile.SaveAs(Virualpath + "\\" + fileName);

                    ForumDtl.FileAttach = "ForumDoc" + "/" + fileName;
                }

                ForumDtl.QType = 5;
                ForumDtl.Remark = txtRemarks.Text.Trim();
                if (Session["TopicId"] != null)
                {
                    ForumDtl.TopicId = Session["TopicId"].ToString();
                }

                int status = client.InsertForumDetails(ForumDtl);
                if (status == 2)
                {
                    txtRemarks.Text = "";
                    lblMsg.Text = "Your Reply Posted Successfully";
                    BindDetails();
                }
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

    }

    private void BindDetails()
    {
        /// <summary>
        /// Purpose                     : To get the forum details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
       /// </summary>
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = null;
        try
        {
            AddNew ForumDtl = new AddNew();
            ForumDtl.QType = 4;
            if (Session["TopicId"] != null)
            {
                ForumDtl.TopicId = Session["TopicId"].ToString();
            }
            client.Open();
            ds = client.GetForumDtls(ForumDtl);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {

                LinkTopic.Text = ds.Tables[0].Rows[0]["Topic"].ToString();
                lblCreatedBy.Text = ds.Tables[0].Rows[0]["CreatedBy"].ToString();
                lblCreatedOn.Text = ds.Tables[0].Rows[0]["CreatedOn"].ToString();
                lblTopicComment.Text = ds.Tables[0].Rows[0]["Remarks"].ToString();
                lblCategory.Text = ds.Tables[0].Rows[0]["CatName"].ToString();
                hdnCatId.Value = ds.Tables[0].Rows[0]["CatId"].ToString();
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                GridForumDtl.DataSource = ds.Tables[1];
                GridForumDtl.DataBind();
            }
            else
            {
                GridForumDtl.DataSource = null;
                GridForumDtl.DataBind();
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
    protected void GridForumDtl_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        //CommonFunctions CF = new CommonFunctions();
        //FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        //if (e.CommandName == "DeleteRow")
        //{
        //    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //    HiddenField hdnTranId = (HiddenField)row.FindControl("hdnTranId");
        //    //int id = int.Parse(hdnTranId.Value);
        //    try
        //    {
        //        AddNew ForumDtl = new AddNew();
        //        int rtnVal = 0;
        //        if (Session["USERID"] != null)
        //        {
        //            ForumDtl.UserID = Session["USERID"].ToString();
        //        }
        //        ForumDtl.TranId = hdnTranId.Value;
        //        ForumDtl.QType = 1;
        //        rtnVal = client.UpdateForumDetails(ForumDtl);
        //        if (rtnVal == 2)
        //        {
        //            BindDetails();
        //        }
        //    }
        //    catch (Exception Ex)
        //    {
        //        string PageName = System.IO.Path.GetFileName(Request.Path);
        //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
        //        string ssn = Session["USERTYPE"].ToString();
        //        LGN.Open();
        //        int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
        //        LGN.Close();

        //    }
        //    finally
        //    {
        //        CF.WCFProxyHandlingContracts(ref client);
        //        CF.WCFProxyHandlingContracts(ref LGN);
        //    }
        //}
    }
    protected void GridForumDtl_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink linkAttach = ((HyperLink)e.Row.FindControl("linkAttach"));
            if (linkAttach.NavigateUrl == "")
            {
                linkAttach.Text = "No Attachment";
                linkAttach.Enabled = false;
            }
            else
            {
                linkAttach.Text = "View File";
                linkAttach.Enabled = true;
            }
        }
    }
    protected void LinkTopic_Click(object sender, EventArgs e)
    {
        Session["ForumDtlsCat"] = hdnCatId.Value;
        Response.Redirect("FSSAIForum.aspx");
    }
}
