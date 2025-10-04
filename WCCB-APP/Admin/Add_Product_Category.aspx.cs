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
using System.Web.UI.DataVisualization.Charting;
using System.IO;
using FSSAI_ImportLogin;
using FSSAI_AdminRole;


public partial class Admin_Add_Product_Category : System.Web.UI.Page
{
    AddNew objProp = new AddNew();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindCategoryDetails();
        }
    }

    void BindCategoryDetails()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.ListProductCategory();
            GVCategory.DataSource = ds;
            GVCategory.DataBind();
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
    protected void GVCategory_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVCategory.PageIndex = e.NewPageIndex;
        BindCategoryDetails();
    }
    protected void btn_Add_Click(object sender, EventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            TextBox txt_Prdcat = (TextBox)GVCategory.FooterRow.FindControl("txt_AddCategory");
            client.Open();
            ds = client.ListProductCategory();
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                string[] CCATIDArry = new string[ds.Tables[0].Rows.Count];
                int b = 0;

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    CCATIDArry[b] = row[0].ToString();
                    b++;
                }
                Array.Sort(CCATIDArry);
                Array.Reverse(CCATIDArry);
                string CCATIDNew = CCATIDArry[0].ToString();
                CCATIDNew = (int.Parse(CCATIDNew.Substring(1, 2)) + 1).ToString();
                string initial = "";
                for (int i = 2; i > CCATIDNew.Length; i--)
                {
                    initial += "0";
                }
                objProp.CCATID = "L" + initial + CCATIDNew;
                
                objProp.CategoryName = txt_Prdcat.Text.Replace("'", "''");
                client = new FSSAI_AdminRoleClient();
                client.Open();
                string Category = client.InsertNewProductCategory(objProp);
                txt_Prdcat.Text = "";
                BindCategoryDetails();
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
    protected void Lnk_edit_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        Label lblCategory = (Label)lnk.FindControl("lblCategory");
        TextBox txt_EditCategory = (TextBox)lnk.FindControl("txt_EditCategory");
        LinkButton Lnk_edit = (LinkButton)lnk.FindControl("Lnk_edit");
        LinkButton Lnk_Update = (LinkButton)lnk.FindControl("Lnk_Update");

        lblCategory.Visible = false;
        txt_EditCategory.Visible = true;
        Lnk_edit.Visible = false;
        Lnk_Update.Visible = true;
    }
    protected void Lnk_Update_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        Label lblCategory = (Label)lnk.FindControl("lblCategory");
        TextBox txt_EditCategory = (TextBox)lnk.FindControl("txt_EditCategory");
        HiddenField MstrCat = (HiddenField)lnk.FindControl("MstrCat");
        LinkButton Lnk_edit = (LinkButton)lnk.FindControl("Lnk_edit");
        LinkButton Lnk_Update = (LinkButton)lnk.FindControl("Lnk_Update");

        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            objProp.CategoryName = txt_EditCategory.Text.Replace("'", "''");
            objProp.CCATID = MstrCat.Value;
            client.Open();
            int i = client.UpdateProductCategory(objProp);
            client.Close();
            lblCategory.Visible = true;
            txt_EditCategory.Visible = false;
            Lnk_edit.Visible = true;
            Lnk_Update.Visible = false;
            BindCategoryDetails();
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
