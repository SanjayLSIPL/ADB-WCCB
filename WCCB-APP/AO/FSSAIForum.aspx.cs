using System;
using System.IO;
using System.Data;
using System.Web.UI.WebControls;
using FSSAI_ImportLogin;
using FSSAI_AdminRole;
using System.Configuration;
public partial class Admin_FSSAIForum : System.Web.UI.Page
{
    private string _Keyword, _Records, _Category;
   
    public string Keyword
    {
        get
        {
            _Keyword = Session["keyword"] != null ? Session["keyword"].ToString() : "";
            return _Keyword;
        }
        set { _Keyword = value; }
    }
    public string Category
    {
        get
        {
            _Category = Session["CategId"] != null ? Session["CategId"].ToString() : "";
            return _Keyword;
        }
        set { _Keyword = value; }
    }
    public string Records
    {
        get
        {
            return _Records;
        }
        set { _Records = value; }
    }
    #region Private Properties
    private int CurrentPage
    {
        get
        {
            object objPage = ViewState["_CurrentPage"];
            int _CurrentPage = 0;
            if (objPage == null)
            {
                _CurrentPage = 0;
            }
            else
            {
                _CurrentPage = (int)objPage;
            }
            return _CurrentPage;
        }
        set { ViewState["_CurrentPage"] = value; }
    }
    private int fistIndex
    {
        get
        {

            int _FirstIndex = 0;
            if (ViewState["_FirstIndex"] == null)
            {
                _FirstIndex = 0;
            }
            else
            {
                _FirstIndex = Convert.ToInt32(ViewState["_FirstIndex"]);
            }
            return _FirstIndex;
        }
        set { ViewState["_FirstIndex"] = value; }
    }
    private int lastIndex
    {
        get
        {

            int _LastIndex = 0;
            if (ViewState["_LastIndex"] == null)
            {
                _LastIndex = 0;
            }
            else
            {
                _LastIndex = Convert.ToInt32(ViewState["_LastIndex"]);
            }
            return _LastIndex;
        }
        set { ViewState["_LastIndex"] = value; }
    }
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        imgBtnClose.Style.Add("cursor", "pointer");
        lblMsg.Visible = false;
        if (!IsPostBack)
        {
            if (Session["ForumDtlsCat"] == null)
            {
                ViewState["PageIndex"] = "N";
                BindData();
            }
            else
            {
                ViewState["PageIndex"] = "Y";              
                SearchDtls();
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
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            bool insertflg = true;
            FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            try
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

                AddNew ForumDtl = new AddNew();
                if (Session["USERID"] != null)
                {
                    ForumDtl.UserID = Session["USERID"].ToString();
                }
                client.Open();
                DataSet DsUniqId = client.GetUniqueId();

                if (FileAttachmnt.HasFile == true)
                {

                    //string Virualpath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + "/ForumDoc";
                    //string Virualpath = Server.MapPath("../writereaddata/ForumDoc");

                    string fileName = DsUniqId.Tables[0].Rows[0][0].ToString() + FileAttachmnt.FileName;

                    //**************By jitendra as  on 15-01-2015************************//

                    // string fileName = "BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                    string FilePath = "ForumDoc" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                    string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                    string FilePath1 = path + FilePath;
                    fileName = FilePath + "/" + fileName;
                    if (!Directory.Exists(FilePath1))
                    {
                        Directory.CreateDirectory(FilePath1);
                    }
                    //*********************End*****************************************//
                    clsFileUpload.CHA_Doc_Save(FileAttachmnt, fileName);
                    //FileAttachmnt.PostedFile.SaveAs(Virualpath + "\\" + fileName);

                    //ForumDtl.FileAttach = "ForumDoc" + "/" + fileName;
                    ForumDtl.FileAttach = fileName;
                    //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                    string FilePath2 = path + "\\" + fileName;
                    FileUploadValidation FUVal = new FileUploadValidation();
                    int count = FilePath2.Split('.').Length - 1;
                    if (count > 1)
                    {
                        // Display error message to prevent double extension...  
                        //Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('File you are trying to upload has multiple extensions, hence can not be uploaded');", true);
                        lblMsg.Text = "File you are trying to upload has multiple extensions, hence can not be uploaded";
                        lblMsg.Visible = true;
                        insertflg = false;

                    }
                    else if (!FUVal.IsValidMimeType(FilePath2))
                    {
                        string PathF1 = FilePath2;

                        if (File.Exists(PathF1))
                        {

                            File.Delete(PathF1);

                            lblMsg.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                            lblMsg.Visible = true;
                            insertflg = false;
                            // ScriptManager.RegisterStartupScript(btnAttach, this.GetType(), "Popup", "alert('File you are trying to upload is either corrupted or not supported file, hence can not be uploaded');", true);
                        }

                    }
                }


                if (insertflg)
                {
                    ForumDtl.QType = 1;
                    ForumDtl.Remark = txtRemarks.Text.Trim();
                    ForumDtl.Topic = txtSubject.Text.Trim();
                    ForumDtl.CCATID = DrpForumCat.SelectedValue;
                    int status = client.InsertForumDetails(ForumDtl);
                    if (status == 2)
                    {
                        txtRemarks.Text = "";
                        txtSubject.Text = "";
                        BindData();
                        lblMsg.Text = "You have Created New Thread Successfully";
                        lblMsg.Visible = true;
                        MPE1.Show();
                    }
                    client.Close();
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

    }
    private void BindData()
    {
        PagedDataSource pds = new PagedDataSource();
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = null;
        try
        {
            AddNew ForumDtl = new AddNew();
            ForumDtl.QType = 3;
            client.Open();
            ds = client.GetForumDtls(ForumDtl);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DtListTopicList.DataSource = null;
                DtListTopicList.DataSource = ds;
                DtListTopicList.DataBind();

                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                pds.DataSource = dt.DefaultView;
                pds.AllowPaging = true;
                pds.PageSize = Convert.ToInt16(ddlPageSize.SelectedValue);
                pds.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = pds.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + pds.PageCount;
                this.lbtnPrevious.Enabled = !pds.IsFirstPage;
                this.lbtnNext.Enabled = !pds.IsLastPage;
                this.lbtnFirst.Enabled = !pds.IsFirstPage;
                this.lbtnLast.Enabled = !pds.IsLastPage;

                DtListTopicList.DataSource = pds;
                DtListTopicList.DataBind();

                Records = ds.Tables[0].Rows.Count.ToString();
                //lblText.Text = "Search Result : " + Records + " results found for your searched term(s) '" + obj.SearchTerm.ToString() + "'";
                if (Convert.ToInt32(Records) > 0)
                {
                    doPaging();
                    tblPaging.Visible = true;

                }
                else
                {
                    tblPaging.Visible = false;
                }
            }

            else
            {
                DtListTopicList.DataSource = "";
                DtListTopicList.DataBind();
                //pds.DataSource = "";
                //pds.AllowPaging = false;
                tblPaging.Visible = false;
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                DrpForumCat.DataSource = ds.Tables[1];
                DrpForumCat.DataTextField = "CatName";
                DrpForumCat.DataValueField = "CATID";
                DrpForumCat.DataBind();

                DrpCatSearch.DataSource = ds.Tables[1];
                DrpCatSearch.DataTextField = "CatName";
                DrpCatSearch.DataValueField = "CATID";
                DrpCatSearch.DataBind();
                DrpCatSearch.Items.Insert(0, "Select");
            }

            //DataSet Objds = new DataSet();
            // Objds = client.AdvancedSearch(obj);
           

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
    protected void DtListTopicList_ItemCommand(object source, System.Web.UI.WebControls.DataListCommandEventArgs e)
    {
        string TopicId = DtListTopicList.DataKeys[e.Item.ItemIndex].ToString();
        Session["TopicId"] = TopicId;
        Response.Redirect("FSSAIForumDtls.aspx");
    }
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        txtSubject.Text = "";
        txtRemarks.Text = "";
    }
    #region Paging
    /// <summary>
    /// Binding Paging List
    /// </summary>
    private void doPaging()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("PageIndex");
        dt.Columns.Add("PageText");

        fistIndex = CurrentPage - 5;


        if (CurrentPage > 5)
        {
            lastIndex = CurrentPage + 5;
        }
        else
        {
            lastIndex = 10;
        }
        if (lastIndex > Convert.ToInt32(ViewState["TotalPages"]))
        {
            lastIndex = Convert.ToInt32(ViewState["TotalPages"]);
            fistIndex = lastIndex -10;
        }

        if (fistIndex < 0)
        {
            fistIndex = 0;
        }

        for (int i = fistIndex; i < lastIndex; i++)
        {
            DataRow dr = dt.NewRow();
            dr[0] = i;
            dr[1] = i + 1;
            dt.Rows.Add(dr);
        }

        this.dlPaging.DataSource = dt;
        this.dlPaging.DataBind();
       
    }
    protected void lbtnNext_Click(object sender, EventArgs e)
    {

        CurrentPage += 1;
        if (ViewState["PageIndex"].ToString() == "N")
        {
            this.BindData();
        }
        else
        {
            this.SearchDtls();
        }
        

    }
    protected void lbtnPrevious_Click(object sender, EventArgs e)
    {
        CurrentPage -= 1;
        if (ViewState["PageIndex"].ToString() == "N")
        {
            this.BindData();
        }
        else
        {
            this.SearchDtls();
        }

    }
    protected void dlPaging_ItemCommand(object source, DataListCommandEventArgs e)
    {
        if (e.CommandName.Equals("Paging"))
        {
            CurrentPage = Convert.ToInt16(e.CommandArgument.ToString());
            if (ViewState["PageIndex"].ToString() == "N")
            {
                this.BindData();
            }
            else
            {
                this.SearchDtls();
            }
        }
    }
    protected void dlPaging_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        LinkButton lnkbtnPage = (LinkButton)e.Item.FindControl("lnkbtnPaging");
        if (lnkbtnPage.CommandArgument.ToString() == CurrentPage.ToString())
        {
            lnkbtnPage.Enabled = false;
            lnkbtnPage.Style.Add("fone-size", "14px");
            lnkbtnPage.Font.Bold = true;

        }
    }
    protected void lbtnLast_Click(object sender, EventArgs e)
    {

        CurrentPage = (Convert.ToInt32(ViewState["TotalPages"]) - 1);
        if (ViewState["PageIndex"].ToString() == "N")
        {
            this.BindData();
        }
        else
        {
            this.SearchDtls();
        }

    }
    protected void lbtnFirst_Click(object sender, EventArgs e)
    {

        CurrentPage = 0;
        if (ViewState["PageIndex"].ToString() == "N")
        {
            this.BindData();
        }
        else
        {
            this.SearchDtls();
        }


    }
    #endregion
    protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        CurrentPage = 0;
        if (ViewState["PageIndex"].ToString() == "N")
        {
            BindData();
        }
        else
        {
            SearchDtls();
        }
     
        //BindResults();
    }
    protected void DtListTopicList_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
           HyperLink HypLink = (HyperLink)e.Item.FindControl("linkAttach");
           if (HypLink.NavigateUrl == "")
           {
               HypLink.Text = "No Attachment";
               HypLink.NavigateUrl = "ABC";
               HypLink.Enabled = false;
           }
           else
           {

               HypLink.Text = "View";              
               HypLink.Enabled = true;
           }

           
        }
        

    }
    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        ViewState["PageIndex"] = "Y";
        SearchDtls();
    }
    private void SearchDtls()
    {
        PagedDataSource pds = new PagedDataSource();
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        AddNew ForumDtl = new AddNew();
        DataSet dsSearch = null;
        if (DrpCatSearch.Items.Count != 0)
        {
            if (DrpCatSearch.SelectedItem.Text != "Select")
            {
                ForumDtl.CategoryName = DrpCatSearch.SelectedValue;
            }
        }
        else
        {
            ForumDtl.CategoryName = Session["ForumDtlsCat"].ToString();
        }
       

        if (txtThread.Text != "")
        {
            ForumDtl.Topic = txtThread.Text.Trim();
        }
        ForumDtl.QType = 2;
        try
        {
           
            dsSearch = client.SearchForumDetails(ForumDtl);
            if (dsSearch != null)
            {
                if (dsSearch.Tables[0].Rows.Count > 0)
                {
                    DtListTopicList.DataSource = dsSearch.Tables[0];
                    DtListTopicList.DataBind();

                    DrpCatSearch.DataSource = dsSearch.Tables[1];
                    DrpCatSearch.DataTextField = "CatName";
                    DrpCatSearch.DataValueField = "CATID";
                    DrpCatSearch.DataBind();
                    DrpCatSearch.Items.Insert(0, "Select");
                    DrpCatSearch.SelectedValue = Session["ForumDtlsCat"].ToString();
                    if (Session["ForumDtlsCat"] != null)
                    {
                        DrpForumCat.DataSource = dsSearch.Tables[1];
                        DrpForumCat.DataTextField = "CatName";
                        DrpForumCat.DataValueField = "CATID";
                        DrpForumCat.DataBind();
                    }                  

                    DataTable dt = new DataTable();
                    dt = dsSearch.Tables[0];
                    pds.DataSource = dt.DefaultView;
                    pds.AllowPaging = true;
                    pds.PageSize = Convert.ToInt16(ddlPageSize.SelectedValue);
                    pds.CurrentPageIndex = CurrentPage;
                    ViewState["TotalPages"] = pds.PageCount;

                    this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + pds.PageCount;
                    this.lbtnPrevious.Enabled = !pds.IsFirstPage;
                    this.lbtnNext.Enabled = !pds.IsLastPage;
                    this.lbtnFirst.Enabled = !pds.IsFirstPage;
                    this.lbtnLast.Enabled = !pds.IsLastPage;

                    DtListTopicList.DataSource = pds;
                    DtListTopicList.DataBind();

                    Records = dsSearch.Tables[0].Rows.Count.ToString();
                    //lblText.Text = "Search Result : " + Records + " results found for your searched term(s) '" + obj.SearchTerm.ToString() + "'";
                    if (Convert.ToInt32(Records) > 0)
                    {
                        doPaging();
                        tblPaging.Visible = true;

                    }
                    else
                    {
                        tblPaging.Visible = false;
                    }
                }

                else
                {

                    DtListTopicList.DataSource = "";
                    DtListTopicList.DataBind();
                    tblPaging.Visible = false;

                }
            }

            else
            {

                DtListTopicList.DataSource = "";
                DtListTopicList.DataBind();
                tblPaging.Visible = false;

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
            if (Session["ForumDtlsCat"] != null)
            {
                Session["ForumDtlsCat"] = null;
               
            }
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
        
    }
    protected void btnSearchAll_Click(object sender, EventArgs e)
    {
        BindData();
        txtThread.Text = "";
      
    }
}



