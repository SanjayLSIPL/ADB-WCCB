using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IMPORTER;
using CHA;
using FSSAI_ImportLogin;
using System.Data;
using System.Web.Services;

public partial class Admin_Add_ImporterDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
           BindListofImporters();
            BindStates();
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

            // ******  Update time dropdownlist *************//
            ddlstateName.DataSource = ds;
            ddlstateName.DataTextField = "Name";
            ddlstateName.DataValueField = "Code";
            ddlstateName.DataBind();
            ddlstateName.Items.Insert(0, new ListItem("Please Select", "0"));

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



  

   

    protected void BindListofImporters()
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        ImporterDataTypes myprop = new ImporterDataTypes();
        DataSet ds = new DataSet();
        try
        {
            myprop.IECODE = TxtSearchIecode.Text.Replace("'", "");

            myprop.ComapnyName = TxtSearchComapanyname.Text.Replace("'", "");
            client.Open();
            ds = client.Bind_Importer(myprop);
            GVUsersAvailable.DataSource = ds;
            GVUsersAvailable.DataBind();
            client.Close();
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = "LGN";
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
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
           
                client.Open();
                ImporterDataTypes myprop = new ImporterDataTypes();
              
                string xmlbranch = "";
                myprop.IECODE = txtiecode.Text.Replace("'", "");
              
                myprop.ComapnyName = txtcompanyName.Text.Replace("'", "");
                myprop.ImpAdd1 = txtaddress.Text.Replace("'", "");
                myprop.City = txtCityName.Text.Replace("'", "");
                myprop.State = ddlState.SelectedValue;//txtstate.Text.Replace("'", "");
                myprop.PIN = TxtPin.Text;
                myprop.Email = txtEmailID.Text.Replace("'", "");
                myprop.Mobile = txtMobile.Text.Replace("'", "");
                
                myprop.TelePhone = txtPhone.Text.Replace("'", "");
               
                client.insert_Importer(myprop);
                lbl_Error.Visible = false;
                DIV_SC.Visible = false;
                DIV_ER.Visible = false;
                lbl_Success.Visible = false;
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Key", "alert('Importer Added successfully.');", true);
                lbl_Success.Text = "Importer Added successfully";
                DIV_SC.Visible = false;
                
                client.Close();
                BindListofImporters();
           
        }
        catch (Exception Ex)
        {
            lbl_Error.Visible = true;
            DIV_SC.Visible = false;
            DIV_ER.Visible = true;
            lbl_Success.Visible = false;
            DIV_SC.Visible = true;
            lbl_Error.Text="Error occure please contact program vendor";
        }
    }
    protected void GVUsersAvailable_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVUsersAvailable.PageIndex = e.NewPageIndex;
        BindListofImporters();
    }
  
    ////****************************  Created by nandan rai date 13-11-2015 for check Iecode ********************

      [WebMethod]
    public static string getIecode(string Iecode)
      {
            IMPORTERClient client = new IMPORTERClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            DataSet ds=new DataSet();
            ds=client.CkeckIECODE(Iecode);
           string IecodeResult=ds.Tables[0].Rows[0]["Data"].ToString();
           return IecodeResult;

      }

    //// ************************  End Nandan rai*******************************************************
      protected void btn_submi_Click(object sender, EventArgs e)
      {
          IMPORTERClient client = new IMPORTERClient();
          CommonFunctions CF = new CommonFunctions();
          FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
          try
          {

              client.Open();
              ImporterDataTypes myprop = new ImporterDataTypes();
              string xmlbranch = "";
              myprop.IECODE = HdnIec.Value;
              myprop.ComapnyName = Txtcompany.Text;
              myprop.ImpAdd1 = txtAdd.Text.Replace("'", "");
              myprop.City = txtCity.Text.Replace("'", "");
              myprop.State = ddlstateName.SelectedValue;
              myprop.PIN = txtPinNo.Text;
              myprop.Email = TxtE_mail.Text.Replace("'", "");
              myprop.Mobile = TxtMobileNo.Text.Replace("'", "");
              myprop.TelePhone = TxtPhoneNo.Text.Replace("'", "");
              client.insert_Importer(myprop);
              lbl_Error.Visible = false;
              DIV_ER.Visible = false;
              ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Key", "alert('Importer Updated successfully.');", true);
              client.Close();
              BindListofImporters();
          }
          catch (Exception Ex)
          {
              lbl_Error.Visible = true;
              DIV_SC.Visible = false;
              DIV_ER.Visible = true;
              lbl_Success.Visible = false;
              DIV_SC.Visible = true;
              ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Key", "alert('Importer not Updated.');", true);
              lbl_Error.Text = "Error occure please contact program vendor";
          }
      }
      protected void BtnSearch_Click(object sender, EventArgs e)
      {
          BindListofImporters();
      }
      protected void BtnSearchCancel_Click(object sender, EventArgs e)
      {
          TxtSearchComapanyname.Text = string.Empty;
          TxtSearchIecode.Text = string.Empty;
          BindListofImporters();
      }
}