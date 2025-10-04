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

public partial class Admin_HSCode_Category : System.Web.UI.Page
{
    bool flag = false;
    string[] ProductName;
    Label lbl_Alpha = new Label();
    AddNew objProp = new AddNew();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindCategory();
            BindProduct();
            BindProductDetails();
        }
        Sort_Alphbets();
    }

    private void BindCategory()
    {
        ER.Visible = false;
        lblAppMsg.Visible = false;
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindCategory();
            client.Close();

            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlCategory.DataSource = ds.Tables[0];
                    ddlCategory.DataTextField = "SCName";
                    ddlCategory.DataValueField = "SCID";
                    ddlCategory.DataBind();
                }
            }
        }
        catch (Exception Ex)
        {
            lblAppMsg.Text = "Some technical problem occurred";
            ER.Visible = true;
            lblAppMsg.Visible = true;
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

    private void BindProduct()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindProduct(lbl_Alpha.Text);
            //ds = client.BindProduct();
            client.Close();

            GVProduct.DataSource = ds.Tables[0];
            GVProduct.DataBind();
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

    protected void btnMark_Click(object sender, EventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        client.Open();
        foreach (GridViewRow gvp in GVProduct.Rows)
        {
            CheckBox ChkbxProduct = (CheckBox)gvp.FindControl("ChkbxProduct");
            if (ChkbxProduct.Checked == true)
            {
                flag = true;
                break;
            }
        }
        int i = 0, count = 0;
        if (flag == true)
        {
            foreach (GridViewRow gvr in GVProduct.Rows)
            {
                CheckBox ChkbxProduct = (CheckBox)gvr.FindControl("ChkbxProduct");
                if (ChkbxProduct.Checked == true)
                {
                    count++;
                }
            }

            ProductName = new string[count];

            foreach (GridViewRow gvp in GVProduct.Rows)
            {
                CheckBox ChkbxProduct = (CheckBox)gvp.FindControl("ChkbxProduct");

                if (ChkbxProduct.Checked == true)
                {
                    HiddenField HdnProduct = gvp.FindControl("HdnProduct") as HiddenField;
                    HiddenField HdnHSCODE = gvp.FindControl("HdnHSCODE") as HiddenField;
                    string lbl_HSCODE = HdnHSCODE.Value;
                    ProductName[i] = lbl_HSCODE;
                    i++;
                }

            }

            objProp.CategoryName = ddlCategory.SelectedValue;
            string Product = client.TempProductInsert(ProductName, objProp);

            string Category = ddlCategory.SelectedItem.ToString();
            Div1.Visible = false;
            SC_DIV.Visible = true;
            lbl_Success.Text = "No. of Product(s): " + count + " has been added successfully for category: " + Category;
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please select atleast one product.')", true);
        }
        BindProductDetails();
        client.Close();

    }
    protected void GVProduct_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVProduct.PageIndex = e.NewPageIndex;
        BindProduct();
    }

    private void BindProductDetails()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            string cat = ddlCategory.SelectedValue.ToString();
            client.Open();
            ds = client.BindProductDetails(ddlCategory.SelectedValue.ToString());

            ds = client.BindProductDetails(ddlCategory.SelectedValue.ToString());
            client.Close();

            GVDetails.DataSource = ds.Tables[0];
            GVDetails.DataBind();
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
    protected void GVDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVDetails.PageIndex = e.NewPageIndex;
        BindProductDetails();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        Response.Redirect("HSCode_Category.aspx");
    }
    protected void GVDetails_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GVDetails.EditIndex = -1;
        BindProductDetails();

        btnClear.Enabled = true;
        btnMark.Enabled = true;
        ddlCategory.Enabled = true;
        GVProduct.Enabled = true;
    }
    protected void GVDetails_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GVDetails.EditIndex = e.NewEditIndex;
        BindProductDetails();

        btnClear.Enabled = false;
        btnMark.Enabled = false;
        ddlCategory.Enabled = false;
        GVProduct.Enabled = false;

        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        DropDownList ddlECategory = (DropDownList)GVDetails.Rows[e.NewEditIndex].FindControl("ddlECategory");

        HiddenField HdnID = (HiddenField)GVDetails.Rows[e.NewEditIndex].FindControl("HdnID");
        ddlECategory.SelectedValue = HdnID.Value;

        client.Open();
        ds = client.BindCategory();

        ddlECategory.DataSource = ds;
        ddlECategory.DataValueField = "SCID";
        ddlECategory.DataTextField = "SCName";
        ddlECategory.DataBind();
    }
    protected void GVDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        TextBox txtHSCode = (TextBox)GVDetails.Rows[e.RowIndex].FindControl("txtHSCode");
        //TextBox txtCategory = (TextBox)GVDetails.Rows[e.RowIndex].FindControl("txtCategory");
        DropDownList ddlECategory = (DropDownList)GVDetails.Rows[e.RowIndex].FindControl("ddlECategory");

        btnClear.Enabled = true;
        btnMark.Enabled = true;
        ddlCategory.Enabled = true;
        GVProduct.Enabled = true;

        objProp.HSCode = txtHSCode.Text;
        objProp.CategoryName = ddlECategory.SelectedItem.Text;
        client.Open();
        string Update = client.UpdateDetails(objProp);
        client.Close();

        GVDetails.EditIndex = -1;
        BindProductDetails();

        if (Update == null)
        {
            Div1.Visible = true;
            lblMsg.Text = "Record is updated successfully.";
        }
    }

    protected void GVDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if ((e.Row.RowType == DataControlRowType.DataRow) && (GVDetails.EditIndex == e.Row.RowIndex))
        //{
        //    DropDownList ddlECategory = (DropDownList)e.Row.FindControl("ddlECategory");
        //    ddlECategory.Items.FindByValue((e.Row.FindControl("lblECategoryValue") as Label).Text).Selected = true;
        //}     
    }

    public void Sort_Alphbets()
    {
        for (char c = 'A'; c <= 'Z'; c++)
        {
            LinkButton Lnk_Alphabets = new LinkButton();
            Lnk_Alphabets.Text += "&nbsp;&nbsp;" + c.ToString() + "&nbsp;&nbsp;|";
            Lnk_Alphabets.ForeColor = System.Drawing.ColorTranslator.FromHtml("#36648B");
            Lnk_Alphabets.Font.Name = "tahoma";
            Lnk_Alphabets.Font.Bold = true;
            Lnk_Alphabets.Font.Size = 9;
            Lnk_Alphabets.Click += new EventHandler(Lnk_Alphabets_Click);
            TR_Alpha.Controls.Add(Lnk_Alphabets);
        }
    }

    protected void Lnk_Alphabets_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        lbl_Alpha.Text = lnk.Text.Replace(" ", "").Replace("|", "");
        lbl_Alpha.Text = lbl_Alpha.Text.Replace("&nbsp;", "");
        BindProduct();
    }
    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        SC_DIV.Visible = false;
        ER.Visible = false;
        Div1.Visible = false;
        Div2.Visible = false;
        BindProductDetails();
    }
}
