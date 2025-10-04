using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FSSAI_Support;
using FSSAI_ImportLogin;
using System.Data;

public partial class UserControl_EditProductDetails : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERTYPE"] == "SUP")
        {
          
            if (!IsPostBack)
            {
                GetProducts();
            }
        }
        else
        {
            Response.Redirect("~/error.htm");
        }
    }

  void GetProducts()
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_SupportClient client = new FSSAI_SupportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetProducts(CID);
            client.Close();
            grd_Products.DataSource = ds;
            grd_Products.DataBind();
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

  protected void lnkPrdEdit_OnClick(object sender, EventArgs e)
  {
      LinkButton lnkBtn = (LinkButton)sender;
      HiddenField hdnItemCode = (HiddenField)lnkBtn.FindControl("hdnItemCode");
      HiddenField hdnHSCode = (HiddenField)lnkBtn.FindControl("hdnProduct");
      HiddenField hdnBOE = (HiddenField)lnkBtn.FindControl("hdnBOE");
      Session["ItemCodePrd"] = hdnItemCode.Value;
      ViewState["BOE"] = hdnBOE.Value;
      ViewState["HSCode"] = hdnHSCode.Value;
     // trAddGADetails.Visible = true;
      BindDetailsforProduct(hdnItemCode.Value, hdnHSCode.Value, hdnBOE.Value);

  }
  void BindDetailsforProduct(string ItemCode, string Hscode,string BOE)
  {
      trAddGADetails.Visible = true;
      FSSAI_SupportClient client = new FSSAI_SupportClient();
      FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
      CommonFunctions CF = new CommonFunctions();
      DataSet ds = new DataSet();
      FSSAISupportProperty myProp = new FSSAISupportProperty();
      string CID = Session["CID_A"].ToString();
      myProp.ConsignmentID = CID;
      myProp.HSCode = Hscode;
      myProp.ItemCode = ItemCode;
      myProp.BOENo = BOE;

      try
      {
          client.Open();
          ds = client.BindDetailsforProduct(myProp);
          client.Close();
          DDL_COPMGA.DataSource = ds.Tables[3];
          DDL_COPMGA.DataTextField = "Country_Name";
          DDL_COPMGA.DataValueField = "Country_Code";
          DDL_COPMGA.DataBind();
          DDL_COPMGA.Items.Insert(0, new ListItem("--Select--", "0"));
          txt_ItemDBOE.Text = ds.Tables[4].Rows[0]["ItemDesc"].ToString();
          txtNoofContGA.Text = ds.Tables[4].Rows[0]["NoofContainer"].ToString();
          ViewState["EXTContainer"] = ds.Tables[4].Rows[0]["NoofContainer"].ToString();
          DDL_COPMGA.SelectedValue = ds.Tables[4].Rows[0]["CountryOPM"].ToString();

         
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
  void UpdateProductDetailsForAllApp()
  {

      FSSAI_SupportClient client = new FSSAI_SupportClient();
      FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
      CommonFunctions CF = new CommonFunctions();
      FSSAISupportProperty myProp = new FSSAISupportProperty();

      try
      {
          client.Open();
          int Count = 0;
          string CID = Session["CID_A"].ToString();
          myProp.ConsignmentID = CID;
          myProp.ItemDesc = txt_ItemDBOE.Text;
          string SplitValue = txtNoofContGA.Text.Trim();
          string[] SplitVal = SplitValue.Split(',');

          string ExistString = ViewState["EXTContainer"].ToString();
          string[] EXTvalues = ExistString.Split(',');
          for (int i = 0; i < SplitVal.Length; i++)
          {
              string EXTStr = EXTvalues[i].Trim();
              string SplitStr = SplitVal[i].Trim();
              if (EXTStr != SplitStr)
              {
                  myProp.ContainerNo = txtNoofContGA.Text;
                  myProp.COPM = DDL_COPMGA.SelectedItem.Text == "--Select--" ? "" : DDL_COPMGA.SelectedValue.ToString();
                  myProp.ItemCode = Session["ItemCodePrd"].ToString();
                  myProp.BOENo = ViewState["BOE"] == null ? "" : ViewState["BOE"].ToString();
                  myProp.HSCode = ViewState["HSCode"] == null ? "" : ViewState["HSCode"].ToString();
                  myProp.EXTContainerNo = EXTStr;
                  myProp.SplitConNo = SplitStr;
                  myProp.UserID = Session["USERID"] == null ? "" : Session["USERID"].ToString();
                  myProp.EditDetails = "Product Details";
                  client.Update_ProductDetails(myProp);
                  Count += 1;
              }
          }
         
          
          if (Count == 0)
          {
              myProp.ContainerNo = txtNoofContGA.Text;
              myProp.COPM = DDL_COPMGA.SelectedItem.Text == "--Select--" ? "" : DDL_COPMGA.SelectedValue.ToString();
              myProp.ItemCode = Session["ItemCodePrd"].ToString();
              myProp.BOENo = ViewState["BOE"] == null ? "" : ViewState["BOE"].ToString();
              myProp.HSCode = ViewState["HSCode"] == null ? "" : ViewState["HSCode"].ToString();
              myProp.EXTContainerNo = null;
              myProp.SplitConNo = null;
              myProp.UserID = Session["USERID"] == null ? "" : Session["USERID"].ToString();
              myProp.EditDetails = "Product Details";
              client.Update_ProductDetails(myProp);
          }

          client.Close();
          GetProducts();
          trAddGADetails.Visible = false;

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
  protected void lnkUpdateProduct_Click(object sender, EventArgs e)
  {
       UpdateProductDetailsForAllApp();
  }
  protected void lnkEditCancel_Click(object sender, EventArgs e)
  {
      trAddGADetails.Visible = false;
  }
}