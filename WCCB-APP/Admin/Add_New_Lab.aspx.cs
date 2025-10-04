using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IMPORTER;
using CHA;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Net;
using FSSAI_AdminRole;
using FSSAI_Officer;
using System.IO;
using FSSAI_ImportLogin;

public partial class Admin_Add_New_Lab : System.Web.UI.Page
{
    string AttachFile, attachment = "", StatusLabUpdate = "";
    DataSet dsEdit = new DataSet();
    DataSet dsRowbound = new DataSet();
    int i = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        lbl_Success.Visible = false;
        DIV_SC.Visible = false;
        Page.MaintainScrollPositionOnPostBack = true;
        if (!IsPostBack)
        {
            BindAllLabUsers();
            BindStates();
            //BindSelectedCategory();
            //BindCategory();
            // BindAllInspectionUsers();
            Tr_User.Visible = true;
            Tr_Pass.Visible = true;
            btnbutton.Visible = true;
            Btn_Update.Visible = false;
        }
    }
    void BindStates()
    {

        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            DataSet ds = client.BindStates();
            ddlLabState.DataSource = ds;
            ddlLabState.DataTextField = "Name";
            ddlLabState.DataValueField = "Code";
            ddlLabState.DataBind();
            ddlLabState.Items.Insert(0, new ListItem("Please Select", "0"));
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

    

    //protected void GV_Cat_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    GV_Cat.PageIndex = e.NewPageIndex;
    //    BindCategory();
    //}

    protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    void BindAllLabUsers()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            AddNew objFSSAI = new AddNew();
            objFSSAI.LABID = "";
            DataSet ds = new DataSet();
            ds = client.BindAllLabUsers(objFSSAI);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                dsRowbound = ds;
                Session["dt"] = ds.Tables[0];
                hdn_LABID.Value = ds.Tables[1].Rows[0][0].ToString();

                //GVUsersAvailable.DataSource = ds;
                //GVUsersAvailable.DataBind();

                GVUsersAvailableNew.DataSource = ds;
                GVUsersAvailableNew.DataBind();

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

    bool CheckToUserData()
    {
        bool Userexist = false;
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            Userexist = client.GetUserExist(txtUserID.Text.ToString().Replace("'", "''"));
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

        return Userexist;
    }

    void UpdateLoginDetails()
    {

        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            AddNew objFSSAI = new AddNew();

            objFSSAI.UserID = txtUserID.Text.Replace("'", "''");
            objFSSAI.Password = hdn_pwd.Value;
            objFSSAI.Passwordold = txtpwd.Text.Substring(8, 32).ToString().Replace("'", "''");

            int i = client.UpdateLabLoginDetails(objFSSAI);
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

    protected void btnbutton_Click(object sender, EventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            string UserID = txtUserID.Text.ToString().Replace("'", "''");
            // check in database
            if (!CheckToUserData())
            {
                client.Open();
                AddNew myprop = new AddNew();
                string LABmaxID = hdn_LABID.Value.Substring(3, 6).ToString();
                LABmaxID = (int.Parse(LABmaxID) + 1).ToString();
                string initial = "";
                for (int i = 6; i > LABmaxID.Length; i--)
                {
                    initial += "0";
                }
                myprop.ID = LABmaxID;
                LABmaxID = "LAB" + initial + LABmaxID;
                myprop.LABID = LABmaxID;
                myprop.LabName = txtLabName.Text.Replace("'", "''");
                myprop.LabAddress = txtLabAddress.Text.Replace("'", "''");
                myprop.LabCity = txtLabCityName.Text.Replace("'", "''");
                myprop.LabState = ddlLabState.SelectedValue.Replace("'", "''");
                myprop.LabPin = txtLabPin.Text.Replace("'", "''");
                myprop.LabEmail = txtLabEmailID.Text.Replace("'", "''");
                myprop.LabTel = txtLabPhone.Text.Replace("'", "''");
                myprop.LabFax = txtLabFax.Text.Replace("'", "''");
                myprop.LabMobile = txtLabMobile.Text.Replace("'", "''");
                if (ViewState["LabLogo"] == null)
                {
                    myprop.LabLogo = "";
                }
                else
                {
                    myprop.LabLogo = ViewState["LabLogo"].ToString();
                }
                if (ViewState["NABLLogo"] == null)
                {
                    myprop.NablLogo = "";
                }
                else
                {
                    myprop.NablLogo = ViewState["NABLLogo"].ToString();
                }

                myprop.NablCertNo = txtNablCertNo.Text.Replace("'", "''");
                AddNew obj = client.CreateNewLabUser(myprop);
                hdn_NEWLABID.Value = LABmaxID;
                UpdateLoginDetails();
                BindAllLabUsers();
                lbl_Success.Text = "New Added Saved Successfully";
                lbl_Success.Visible = true;
                DIV_SC.Visible = true;
                
                client.Close();
            }
            else
            {
                lblMessage.Text = "UserID already registered with FSSAI.Please Choose another User ID";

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

    protected void GVUsersAvailable_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.CommandName == "ActDct")
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                Label lblID = (Label)row.FindControl("lblID");
                LinkButton lnkEdit = (LinkButton)row.FindControl("lnkEdit");

                client.Open();
                AddNew objFSSAI = new AddNew();
                objFSSAI.LABID = lblID.Text.ToString().Trim().Replace("'", "''");
                client.ActivateDeactivateLab(objFSSAI);
                client.Close();
                BindAllLabUsers();
            }

            if (e.CommandName == "Edit")
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                Label lblID = (Label)row.FindControl("lblID");
                ViewState["LabID"] = lblID.Text.ToString().Trim().Replace("'", "''");
                client.Open();
                AddNew objFSSAI = new AddNew();
                objFSSAI.LABID = lblID.Text.ToString().Trim().Replace("'", "''");
                dsEdit = client.BindAllLabUsers(objFSSAI);
                client.Close();

                if (dsEdit.Tables.Count > 0)
                {
                    if (dsEdit.Tables[0].Rows.Count > 0)
                    {
                        Tr_User.Visible = false;
                        Tr_Pass.Visible = false;
                        btnbutton.Visible = false;
                        Btn_Update.Visible = true;
                        txtLabName.Text = dsEdit.Tables[0].Rows[0]["LabName"].ToString();
                        txtLabAddress.Text = dsEdit.Tables[0].Rows[0]["LabAddress"].ToString();
                        txtLabCityName.Text = dsEdit.Tables[0].Rows[0]["LabCity"].ToString();
                        ddlLabState.SelectedValue = dsEdit.Tables[0].Rows[0]["LabState"].ToString();
                        txtLabPin.Text = dsEdit.Tables[0].Rows[0]["LabPin"].ToString();
                        txtLabEmailID.Text = dsEdit.Tables[0].Rows[0]["LabEmail"].ToString();
                        txtLabPhone.Text = dsEdit.Tables[0].Rows[0]["LabTel"].ToString();
                        txtLabFax.Text = dsEdit.Tables[0].Rows[0]["LabFax"].ToString();
                        txtLabMobile.Text = dsEdit.Tables[0].Rows[0]["LabMobile"].ToString();
                        txtNablCertNo.Text = dsEdit.Tables[0].Rows[0]["NABLCertNo"].ToString();
                    }
                    else
                    {
                        Tr_User.Visible = true;
                        Tr_Pass.Visible = true;
                        btnbutton.Visible = true;
                        Btn_Update.Visible = false;
                    }
                }
                else
                {
                    Tr_User.Visible = true;
                    Tr_Pass.Visible = true;
                    btnbutton.Visible = true;
                    Btn_Update.Visible = false;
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

    protected void btn_UploadFile_Click(object sender, EventArgs e)
    {

    }



    bool CheckFileType(string fileName)
    {
        string ext = Path.GetExtension(fileName);
        switch (ext.ToLower())
        {
            case ".gif":
                return true;
            case ".png":
                return true;
            case ".jpg":
                return true;
            case ".jpeg":
                return true;

            default:
                return false;
        }
    }


    protected void Btn_Update_Click(object sender, EventArgs e)
    {
        try
        {

        }
        catch (Exception Ex)
        {

        }
    }

    protected void Btn_GOHOME_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Fssai_Admin/Admin_Home.aspx", false);
    }



    protected void GVUsersAvailable_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataTable dt = (DataTable)Session["dt"];

            GridViewRow row = (GridViewRow)sender;
            DropDownList CountriesComboBox = (DropDownList)row.FindControl("CountriesComboBox");

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[i]["LabBlockedByAdmin"].ToString().Trim() == "Yes")
                    {
                        CountriesComboBox.SelectedValue = "Y";
                    }
                    else
                    {
                        CountriesComboBox.SelectedValue = "N";
                    }
                }
            }
        }
    }


    protected void GVUsersAvailableNew_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GVUsersAvailableNew.EditIndex = -1;
        BindAllLabUsers();
    }
    protected void GVUsersAvailableNew_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;

        //LinkButton lnk_edit = (LinkButton)row.FindControl("lnkEdit");
        //LinkButton lnkBtnAction = (LinkButton)row.FindControl("lnkBtnAction");
        //LinkButton lnk_update = (LinkButton)row.FindControl("lnk_update");
        //LinkButton lnk_cancel = (LinkButton)row.FindControl("lnk_cancel");

        if (e.CommandName.Equals("Edit"))
        {
            BindAllLabUsers();
            //lnk_edit.Visible = false;
            //lnkBtnAction.Visible = false;

        }
        if (e.CommandName.Equals("Update"))
        {

        }
    }

    protected void GVUsersAvailableNew_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

        }

    }
    protected void GVUsersAvailableNew_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    protected void GVUsersAvailableNew_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GVUsersAvailableNew.EditIndex = e.NewEditIndex;
        BindAllLabUsers();
    }
    protected void GVUsersAvailableNew_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            AddNew myprop = new AddNew();

            myprop.LABID = Convert.ToString(((HiddenField)GVUsersAvailableNew.Rows[e.RowIndex].FindControl("hdnlabID")).Value);
            myprop.LabName = Convert.ToString(((TextBox)GVUsersAvailableNew.Rows[e.RowIndex].FindControl("txt_lab")).Text);
            myprop.LabAddress = Convert.ToString(((TextBox)GVUsersAvailableNew.Rows[e.RowIndex].FindControl("txt_labAddress")).Text);
            myprop.LabCity = Convert.ToString(((TextBox)GVUsersAvailableNew.Rows[e.RowIndex].FindControl("txt_LabCity")).Text);
            myprop.LabEmail = Convert.ToString(((TextBox)GVUsersAvailableNew.Rows[e.RowIndex].FindControl("txt_LabEmail")).Text);
            myprop.LabMobile = Convert.ToString(((TextBox)GVUsersAvailableNew.Rows[e.RowIndex].FindControl("txt_LabMobile")).Text);
            myprop.NablCertNo = Convert.ToString(((DropDownList)GVUsersAvailableNew.Rows[e.RowIndex].FindControl("DDL_ActiveFlag")).SelectedValue);
            StatusLabUpdate = client.UpdateLabUser(myprop);
            client.Close();
            if (int.Parse(StatusLabUpdate) == 1)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Data Updated Successfully!')", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occured, Please Try Again..!')", true);
            }
            BindAllLabUsers();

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
        GVUsersAvailableNew.EditIndex = -1;
        BindAllLabUsers();

    }
    protected void ChkbxLabs_CheckedChanged(object sender, EventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            AddNew myprop = new AddNew();

            CheckBox chk = (CheckBox)sender;
            HiddenField hdn_CCATID = (HiddenField)chk.FindControl("HdnCCATID");
            HiddenField hdn_CategoryName = (HiddenField)chk.FindControl("HdnCategoryName");
            client.Open();
            myprop.LABID = hdn_NEWLABID.Value;
            myprop.CCATID = hdn_CCATID.Value;

            string result = client.Insert_LabVsTestingCategories(myprop);
            //BindCategory();
            //BindSelectedCategory();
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
    protected void lnk_delete_Click(object sender, EventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            AddNew myprop = new AddNew();

            LinkButton lnk = (LinkButton)sender;
            HiddenField hdn_CCATID = (HiddenField)lnk.FindControl("HdnCCATID");
            HiddenField hdn_CategoryName = (HiddenField)lnk.FindControl("HdnCategoryName");
            client.Open();
            myprop.LABID = hdn_NEWLABID.Value;
            myprop.CCATID = hdn_CCATID.Value;

            string result = client.Delete_LabVsTestingCategories(myprop);
            //BindCategory();
            //BindSelectedCategory();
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

