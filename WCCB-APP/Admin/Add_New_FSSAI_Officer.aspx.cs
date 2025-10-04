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
using FSSAI_ImportLogin;


public partial class Admin_Add_New_FSSAI_Officer : System.Web.UI.Page
{

    string StatusUpdateOfficer = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        lbl_Success.Visible = false;
        lbl_Error.Visible = false;
        DIV_ER.Visible = false;
        DIV_SC.Visible = false;
       
        if (!IsPostBack)
        {
           
            BindPorts();
            BindStates();
            BindAvailableUsers();
            btnbutton.Visible = true;
            Btn_Update.Visible = false;
           // TD_Free.Visible = false;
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

    void BindPorts()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindPort();
            ddlPort.DataSource = ds;
            ddlPort.DataTextField = "port_name";
            ddlPort.DataValueField = "port_id";
            ddlPort.DataBind();
            ddlPort.Items.Insert(0, new ListItem("Please Select", "0"));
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
            objFSSAI.AOID = "";

            ds = client.BindAllUsers(objFSSAI);
            client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                GVUsersAvailable.DataSource = ds.Tables[0];
                GVUsersAvailable.DataBind();
                Hdn_MaxAOID.Value = ds.Tables[1].Rows[0][0].ToString();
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
                string AOmaxID = Hdn_MaxAOID.Value.Substring(2, 6).ToString();
                AOmaxID = (int.Parse(AOmaxID) + 1).ToString();
                string initial = "";
                for (int i = 6; i > AOmaxID.Length; i--)
                {
                    initial += "0";
                }
                myprop.ID = AOmaxID;
                AOmaxID = "AO" + initial + AOmaxID;
                myprop.AOID = AOmaxID;
                myprop.initial = ddlInitial.SelectedItem.Text.ToString().Trim().Replace("'", "''");
                myprop.AOName = txtAOName.Text.Replace("'", "''");
                myprop.Designation = txtDesignation.Text.Replace("'", "''");
                myprop.City = txtCityName.Text.Replace("'", "''");
                myprop.StateCode = ddlState.SelectedValue.Replace("'", "''");
                myprop.Email = txtEmailID.Text.Replace("'", "''");
                myprop.Phone = txtPhone.Text.Replace("'", "''");
                myprop.Mobile = txtMobile.Text.Replace("'", "''");
                myprop.Portid = ddlPort.SelectedValue.Replace("'", "''");
                AddNew obj = client.CreateNewUser(myprop);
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
            int i = client.UpdateUserLoginDetails(objFSSAI);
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
                Label lblLogiName = (Label)row.FindControl("lblAOName");
                Label lblPassword = (Label)row.FindControl("lblDesignation");
                Label lblID = (Label)row.FindControl("lblID");
                LinkButton lnkEdit = (LinkButton)row.FindControl("lnkEdit");

                client.Open();
                AddNew objFSSAI = new AddNew();
                objFSSAI.AOID = lblID.Text.ToString().Trim();
                client.ActivateDeactivateUser(objFSSAI);
                client.Close();
                BindAvailableUsers();
                lnkEdit.Visible = false;

            }

            if (e.CommandName == "Edit")
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                Label lblID = (Label)row.FindControl("lblID");
                lbl_AOID.Text = lblID.Text.ToString();
                client.Open();
                AddNew objFSSAI = new AddNew();
                objFSSAI.AOID = lblID.Text.ToString().Trim();
                dsEdit = client.BindAllUsers(objFSSAI);
                client.Close();
                BindPorts();
                if (dsEdit.Tables.Count > 0)
                {
                    if (dsEdit.Tables[0].Rows.Count > 0)
                    {
                        btnbutton.Visible = false;
                        Btn_Update.Visible = true;
                        Tr_User.Visible = false;
                        Tr_User1.Visible = false;
                       // TD_Free.Visible = true;
                        Tr_cnf.Visible = false;
                        Tr_cnfpwd.Visible = false;
                        Tr_Pass.Visible = false;
                        Tr_Pass1.Visible = false;
                        Tr_Free.Visible = false;
                        txtcnfpwd.Visible = false;
                        ddlInitial.SelectedItem.Text = dsEdit.Tables[0].Rows[0]["initial"].ToString();
                        txtAOName.Text = dsEdit.Tables[0].Rows[0]["AONAME1"].ToString();
                        txtDesignation.Text = dsEdit.Tables[0].Rows[0]["Designation"].ToString();
                        txtCityName.Text = dsEdit.Tables[0].Rows[0]["City"].ToString();
                        ddlState.SelectedValue = dsEdit.Tables[0].Rows[0]["StateCode"].ToString();
                        txtEmailID.Text = dsEdit.Tables[0].Rows[0]["Email"].ToString();
                        txtPhone.Text = dsEdit.Tables[0].Rows[0]["Phone"].ToString();
                        txtMobile.Text = dsEdit.Tables[0].Rows[0]["Mobile"].ToString();
                        string port_id = dsEdit.Tables[0].Rows[0]["Portid"].ToString().Trim();
                        ddlPort.SelectedValue = port_id.Trim();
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

    protected void Btn_GOHOME_Click(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx", false);
    }

    protected void Btn_Update_Click(object sender, EventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            int l = txtAOName.Text.Length;
            string length = txtAOName.Text.Substring(3, txtAOName.Text.Length - 3);

            AddNew myprop = new AddNew();
            myprop.AOID = lbl_AOID.Text;
            //myprop.initial = txtAOName.Text.Replace("'", "''").Substring(0, 3);
            myprop.initial = ddlInitial.SelectedItem.Text;
            myprop.AOName = txtAOName.Text.Replace("'", "''").Trim();
            myprop.Designation = txtDesignation.Text.Replace("'", "''");
            myprop.City = txtCityName.Text.Replace("'", "''");
            myprop.StateCode = ddlState.SelectedValue.ToString();
            myprop.Email = txtEmailID.Text.Replace("'", "''");
            myprop.Phone = txtPhone.Text.Replace("'", "''");
            myprop.Mobile = txtMobile.Text.Replace("'", "''");
            myprop.Portid = ddlPort.SelectedValue.ToString();
            client.Open();
            StatusUpdateOfficer = client.UpdateUser(myprop);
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

    protected void GVUsersAvailable_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVUsersAvailable.PageIndex = e.NewPageIndex;
        BindAvailableUsers();

    }
    protected void GVUsersAvailable_RowEditing(object sender, GridViewEditEventArgs e)
    {

    }
    protected void GVUsersAvailable_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[4].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[7].HorizontalAlign = HorizontalAlign.Left;
        }
    }
}
