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
using FSSAI_AdminRole;
using FSSAI_Officer;
using FSSAI_ImportLogin;
using IMPORTER;

public partial class Admin_AddNewInspection_Officer : System.Web.UI.Page
{
    string StatusUpdateOfficer = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindStates();
            Bind_AO_Officer();
            BindAvailableUsers();
            Btn_Update.Visible = false;
        }
    }
    protected void btnbutton_Click(object sender, EventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        BindAvailableUsers();
        try
        {
            string UserID = txtUserid.Text.ToString().Replace("'", "''");
            if (!CheckToUserData())
            {
                client.Open();
                AddNew myprop = new AddNew();
                string INmaxID = Hdn_MaxINID.Value.Substring(2, 6).ToString();
                INmaxID = (int.Parse(INmaxID) + 1).ToString();
                string initial = "";
                for (int i = 6; i > INmaxID.Length; i--)
                {
                    initial += "0";
                }
                myprop.ID = INmaxID;
                INmaxID = "IN" + initial + INmaxID;
                myprop.InspOfficerID = INmaxID;
                myprop.Ininitial = ddlInitial.SelectedItem.Text.ToString().Trim().Replace("'", "''");
                myprop.InspOfficerName = txtINName.Text.Replace("'", "''");
                myprop.InDesignation = txtDesignation.Text.Replace("'", "''");
                myprop.InCity = txtCityName.Text.Replace("'", "''");
                myprop.InStateCode = ddlState.SelectedValue.Replace("'", "''");
                myprop.InEmail = txtEmailID.Text.Replace("'", "''");
                myprop.InPhone = txtPhone.Text.Replace("'", "''");
                myprop.InMobile = txtMobile.Text.Replace("'", "''");
                myprop.InAO_Officer = ddlAO_Officer.SelectedValue.Trim().Replace("'", "''");

                AddNew obj = client.CreateNewUser_InspectionOfficer(myprop);
                UpdateLoginDetails();
                BindAvailableUsers();
                lbl_Success.Text = "Data Saved Successfully!";
                lbl_Success.Visible = true;
                DIV_SC.Visible = true;
                lbl_Error.Visible = false;
                DIV_ER.Visible = false;
                DIV_SC.Visible = true;
                client.Close();
            }
            else
            {
                lbl_Error.Text = "User already registered with FSSAI.";
                lbl_Error.Visible = true;
                DIV_SC.Visible = false;
                DIV_ER.Visible = true;
                lbl_Success.Visible = false;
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
    void UpdateLoginDetails()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            AddNew objFSSAI = new AddNew();
            objFSSAI.UserID = txtUserid.Text.Replace("'", "''");
            objFSSAI.Password = hdn_pwd.Value;
            objFSSAI.Passwordold = txtpwd.Text.Substring(8, 32).ToString().Replace("'", "''");
            int i = client.UpdateUserLoginDetails_InspectionOfficer(objFSSAI);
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
    bool CheckToUserData()
    {
        bool Userexist = false;
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            Userexist = client.GetUserExist(txtUserid.Text.ToString().Replace("'", "''"));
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

    void Bind_AO_Officer()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.ListAO_Officers();
            ddlAO_Officer.DataSource = ds;
            ddlAO_Officer.DataTextField = "AOName";
            ddlAO_Officer.DataValueField = "AOID";
            ddlAO_Officer.DataBind();
            ddlAO_Officer.Items.Insert(0, new ListItem("Please Select", "0"));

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
            ds.Dispose();
            ds = null;
        }
    }
    void BindStates()
    {
      
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindStates();
            ddlState.DataSource = ds;
            ddlState.DataTextField = "Name";
            ddlState.DataValueField = "Code";
            ddlState.DataBind();
            ddlState.Items.Insert(0, new ListItem("Please Select", "0"));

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
            ds.Dispose();
            ds = null;
        }
    }

    void BindAvailableUsers()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            AddNew objFSSAI = new AddNew();
            objFSSAI.InspOfficerID = "";

            ds = client.BindAllUsers_Inspection(objFSSAI);
            client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                GVUsersAvailable.DataSource = ds.Tables[0];
                GVUsersAvailable.DataBind();
                Hdn_MaxINID.Value = ds.Tables[1].Rows[0][0].ToString();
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
    protected void Btn_GOHOME_Click(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx", false);
    }
    protected void GVUsersAvailable_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVUsersAvailable.PageIndex = e.NewPageIndex;
        BindAvailableUsers();
    }
    protected void GVUsersAvailable_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[4].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[8].HorizontalAlign = HorizontalAlign.Left;
          
        }
    }
    protected void GVUsersAvailable_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet dsEdit = new DataSet();
        try
        {
            if (e.CommandName == "ActDct")
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                //Label lblLogiName = (Label)row.FindControl("lblAOName");
                //Label lblPassword = (Label)row.FindControl("lblDesignation");
                Label lblID = (Label)row.FindControl("lblID");
                LinkButton lnkEdit = (LinkButton)row.FindControl("lnkEdit");

                client.Open();
                AddNew objFSSAI = new AddNew();
                objFSSAI.InspOfficerID = lblID.Text.ToString().Trim();
                client.ActivateDeactivateUser_InspOfficer(objFSSAI);
                client.Close();
                BindAvailableUsers();
                lnkEdit.Visible = false;

            }

            if (e.CommandName == "Edit")
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                Label lblID = (Label)row.FindControl("lblID");
                lbl_INID.Text = lblID.Text.ToString();
                client.Open();
                AddNew objFSSAI = new AddNew();
                objFSSAI.InspOfficerID = lblID.Text.ToString().Trim();
                dsEdit = client.BindAllUsers_Inspection(objFSSAI);
                client.Close();
              //  BindPorts();
                if (dsEdit.Tables.Count > 0)
                {
                    if (dsEdit.Tables[0].Rows.Count > 0)
                    {
                        btnbutton.Visible = false;
                        Btn_Update.Visible = true;
                        Tr_User.Visible = false;
                        Tr_User1.Visible = false;
                       
                        Tr_cnf.Visible = false;
                        Tr_cnfpwd.Visible = false;
                        Tr_Pass.Visible = false;
                        Tr_Pass1.Visible = false;
                        Tr_Free.Visible = false;
                        txtcnfpwd.Visible = false;
                        ddlInitial.SelectedItem.Text = dsEdit.Tables[0].Rows[0]["initial"].ToString().Trim();
                        txtINName.Text = dsEdit.Tables[0].Rows[0]["InspOfficerName"].ToString().Trim();
                        txtDesignation.Text = dsEdit.Tables[0].Rows[0]["Designation"].ToString();
                        txtCityName.Text = dsEdit.Tables[0].Rows[0]["City"].ToString();
                        ddlState.SelectedValue = dsEdit.Tables[0].Rows[0]["StateCode"].ToString();
                        txtEmailID.Text = dsEdit.Tables[0].Rows[0]["Email"].ToString();
                        txtPhone.Text = dsEdit.Tables[0].Rows[0]["Phone"].ToString();
                        txtMobile.Text = dsEdit.Tables[0].Rows[0]["Mobile"].ToString();
                        ddlAO_Officer.SelectedValue = dsEdit.Tables[0].Rows[0]["AO_Officer"].ToString();
                    }
                    else
                    {
                        Tr_User.Visible = true;
                        Tr_User1.Visible = true;
                        Tr_Pass.Visible = true;
                        //TD_Free.Visible = false;
                        Tr_Pass1.Visible = true;
                        Tr_Free.Visible = true;
                        btnbutton.Visible = true;
                        Btn_Update.Visible = false;
                    }
                }
                else
                {
                    Tr_User.Visible = true;
                    Tr_User1.Visible = true;
                    Tr_Pass.Visible = true;
                    // TD_Free.Visible = false;
                    Tr_Pass1.Visible = true;
                    Tr_Free.Visible = true;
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
            dsEdit.Dispose();
            dsEdit = null;
        }
    }
    protected void GVUsersAvailable_RowEditing(object sender, GridViewEditEventArgs e)
    {

    }
    protected void Btn_Update_Click(object sender, EventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            //int l = txtAOName.Text.Length;
           // string length = txtAOName.Text.Substring(3, txtAOName.Text.Length - 3);

            AddNew myprop = new AddNew();
            myprop.InspOfficerID = lbl_INID.Text;

            myprop.Ininitial = ddlInitial.SelectedItem.Text;
            myprop.InspOfficerName = txtINName.Text.Replace("'", "''").Trim();
            myprop.InDesignation = txtDesignation.Text.Replace("'", "''");
            myprop.InCity = txtCityName.Text.Replace("'", "''");
            myprop.InStateCode = ddlState.SelectedValue.ToString();
            myprop.InEmail = txtEmailID.Text.Replace("'", "''");
            myprop.InPhone = txtPhone.Text.Replace("'", "''");
            myprop.InMobile = txtMobile.Text.Replace("'", "''");
            myprop.InAO_Officer = ddlAO_Officer.SelectedValue.ToString();
            client.Open();
            StatusUpdateOfficer = client.UpdateUser_InspectionOfficer(myprop);
            client.Close();
            BindAvailableUsers();
            lbl_Success.Text = "Data Updated Successfully!";
            lbl_Success.Visible = true;
            DIV_SC.Visible = true;
            lbl_Error.Visible = false;
            DIV_ER.Visible = false;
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
