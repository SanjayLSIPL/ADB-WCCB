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
using FSSAI_ImportLogin;
using FSSAI_AdminRole;

public partial class Admin_Add_Product_SubCategory : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindSubCategory();
           
        }
    }
    void BindSubCategory()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.ListProductSubCategory();
            GVSubCategory.DataSource = ds;
            GVSubCategory.DataBind();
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

    protected void btn_Add_Click(object sender, EventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            TextBox txt_Prdcat = (TextBox)GVSubCategory.FooterRow.FindControl("txt_AddSubCategory");

            DropDownList ddl_AddCategory = (DropDownList)GVSubCategory.FooterRow.FindControl("ddl_AddCategory");

            client.Open();
            ds = client.ListProductSubCategory();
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
                string CSUBCATIDNew = CCATIDArry[0].ToString();
                CSUBCATIDNew = (int.Parse(CSUBCATIDNew.Substring(1, 2)) + 1).ToString();
                string initial = "";
                for (int i = 2; i > CSUBCATIDNew.Length; i--)
                {
                    initial += "0";
                }
                string CCATID = ddl_AddCategory.SelectedValue;
                string CSUBCATID = "P" + initial + CSUBCATIDNew;

                string SubCategoryName = txt_Prdcat.Text.Replace("'", "''");

                client = new FSSAI_AdminRoleClient();
                client.Open();
                string Category = client.InsertNewSubProductCategory(CCATID, CSUBCATID, SubCategoryName);
                txt_Prdcat.Text = "";
                BindSubCategory();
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
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.ListProductCategory();
            LinkButton lnk = (LinkButton)sender;
            DropDownList ddlcategory = (DropDownList)lnk.FindControl("ddlCategory");
            ddlcategory.Visible = true;
            ddlcategory.DataSource = ds;
            ddlcategory.DataValueField = "MCatID";
            ddlcategory.DataTextField = "MCatName";
            ddlcategory.DataBind();
            client.Close();
            HiddenField mstrcat = (HiddenField)lnk.FindControl("MstrCat");
            ddlcategory.SelectedValue = mstrcat.Value;

            Label lblSubCategory = (Label)lnk.FindControl("lblSubCategory");
            lblSubCategory.Visible = false;

            TextBox txt_EditSubCategory = (TextBox)lnk.FindControl("txt_EditSubCategory");
            txt_EditSubCategory.Visible = true;

            Label lblCategory = (Label)lnk.FindControl("lblCategory");
            lblCategory.Visible = false;

            LinkButton Lnk_edit = (LinkButton)lnk.FindControl("Lnk_edit");
            Lnk_edit.Visible = false;

            LinkButton Lnk_Update = (LinkButton)lnk.FindControl("Lnk_Update");
            Lnk_Update.Visible = true;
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
    protected void Lnk_Update_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        Label lblCategory = (Label)lnk.FindControl("lblCategory");
        TextBox txt_EditSubCategory = (TextBox)lnk.FindControl("txt_EditSubCategory");
        HiddenField MstrSubCat = (HiddenField)lnk.FindControl("MstrSubCat");

        DropDownList ddlCategory = (DropDownList)lnk.FindControl("ddlCategory");
        //LinkButton Lnk_edit = (LinkButton)lnk.FindControl("Lnk_edit");
        //LinkButton Lnk_Update = (LinkButton)lnk.FindControl("Lnk_Update");

        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            string CCATID = ddlCategory.SelectedValue;

            string SubCategoryName = txt_EditSubCategory.Text.Replace("'", "''");
            string CSUBCATID = MstrSubCat.Value;            

            client.Open();
            int i = client.UpdateProductSubCategory(CCATID,CSUBCATID,SubCategoryName);
            client.Close();
            
            BindSubCategory();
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

    void fill_AddCategory()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.ListProductCategory();

            DropDownList ddl_AddCategory = (DropDownList)GVSubCategory.FindControl("ddl_AddCategory");
            ddl_AddCategory.Visible = true;
            ddl_AddCategory.DataSource = ds;
            ddl_AddCategory.DataValueField = "MCatID";
            ddl_AddCategory.DataTextField = "MCatName";
            ddl_AddCategory.DataBind();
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
    protected void GVSubCategory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            DropDownList ddl_AddCategory = (DropDownList)e.Row.FindControl("ddl_AddCategory");


            FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
             CommonFunctions CF = new CommonFunctions();
             FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
             DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.ListProductCategory();
            ddl_AddCategory.Visible = true;
            ddl_AddCategory.DataSource = ds;
            ddl_AddCategory.DataValueField = "MCatID";
            ddl_AddCategory.DataTextField = "MCatName";
            ddl_AddCategory.DataBind();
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
    protected void GVSubCategory_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVSubCategory.PageIndex = e.NewPageIndex;
        BindSubCategory();
    }
}
