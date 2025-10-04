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

public partial class Admin_Lab_Para_Category : System.Web.UI.Page
{
    bool flag = false;
    string[] TestID;
    string[] TestCode;
    string[] TestMethod;
    string[] StandardVal;
    Label lbl_Alpha = new Label();
    AddNew objProp = new AddNew();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        Page.MaintainScrollPositionOnPostBack = true;
        if (!IsPostBack)
        {
            BindCategory();
            BindParameters();
            BindTestParaDetails();

        }
        Sort_Alphbets();
    }

    private void BindCategory()
    {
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

    private void BindParameters()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindLabParameters(lbl_Alpha.Text, ddlCategory.SelectedValue.ToString());
            client.Close();
            GV_Lab.DataSource = ds.Tables[0];
            GV_Lab.DataBind();
            //Sort_Alphbets();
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
        foreach (GridViewRow gvp in GV_Lab.Rows)
        {
            CheckBox ChkbxPara = (CheckBox)gvp.FindControl("ChkbxPara");
            if (ChkbxPara.Checked == true)
            {
                flag = true;
                break;
            }
        }
        int i = 0, count = 0;
        if (flag == true)
        {
            foreach (GridViewRow gvr in GV_Lab.Rows)
            {
                CheckBox ChkbxPara = (CheckBox)gvr.FindControl("ChkbxPara");
                if (ChkbxPara.Checked == true)
                {
                    count++;
                }
            }

            TestID = new string[count];
            TestCode = new string[count];
            TestMethod = new string[count];
            StandardVal = new string[count];

            foreach (GridViewRow gvp in GV_Lab.Rows)
            {
                CheckBox ChkbxPara = (CheckBox)gvp.FindControl("ChkbxPara");

                if (ChkbxPara.Checked == true)
                {
                    HiddenField HdnTestID = gvp.FindControl("HdnTestID") as HiddenField;
                    HiddenField HdnTestCode = gvp.FindControl("HdnTestCode") as HiddenField;
                    TextBox txt_TstMat = (TextBox)gvp.FindControl("txt_TstMat");
                    TextBox txt_StndrdVal = (TextBox)gvp.FindControl("txt_StndrdVal");
                    HiddenField HdnTestName = gvp.FindControl("HdnTestName") as HiddenField;

                    string lbl_TestID = HdnTestID.Value;
                    string lbl_TestCode = HdnTestCode.Value;
                    string lbl_TestMethod = txt_TstMat.Text;
                    string lbl_StandardVal = txt_StndrdVal.Text;
                    TestID[i] = lbl_TestID;
                    TestCode[i] = lbl_TestCode;
                    TestMethod[i] = lbl_TestMethod;
                    StandardVal[i] = lbl_StandardVal;
                    i++;
                }
            }

            objProp.CategoryName = ddlCategory.SelectedValue;
            string Product = client.Insert_TestVsCategory(TestID, TestCode, TestMethod, StandardVal, objProp);

            string Category = ddlCategory.SelectedItem.ToString();
            Div1.Visible = false;
            SC_DIV.Visible = true;
            lbl_Success.Text = "No. of Test Parameter(s): " + count + " has been added successfully for category: " + Category;
        }
        else
        {
            ER.Visible = true;
            lbl_ER.Text = "Please select atleast one product.";
        }
        BindTestParaDetails();
        BindParameters();
        client.Close();

    }
    protected void GV_Lab_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Lab.PageIndex = e.NewPageIndex;
        BindParameters();
    }

    private void BindTestParaDetails()
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.Bind_TestParaVSCategoryDetails(ddlCategory.SelectedValue.ToString());
            client.Close();

            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    GVDetails.DataSource = ds.Tables[0];
                    GVDetails.DataBind();
                }
                else
                {
                    //tblPDetail.Visible = false;
                    //tblMsg.Visible = true;
                    Div1.Visible = true;
                    lblMsg.Text = "No Record is Available.";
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
    protected void GVDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVDetails.PageIndex = e.NewPageIndex;
        BindTestParaDetails();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        Response.Redirect("Lab_Para_Category.aspx");
    }
    protected void GVDetails_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GVDetails.EditIndex = -1;
        BindTestParaDetails();
        btnClear.Enabled = true;
        btnMark.Enabled = true;
        ddlCategory.Enabled = true;
        GV_Lab.Enabled = true;
    }
    protected void GVDetails_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GVDetails.EditIndex = e.NewEditIndex;
        BindTestParaDetails();

        btnClear.Enabled = false;
        btnMark.Enabled = false;
        ddlCategory.Enabled = false;
        GV_Lab.Enabled = false;

        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        DropDownList ddlE_CName = (DropDownList)GVDetails.Rows[e.NewEditIndex].FindControl("ddlE_CName");

        HiddenField hdn_SV = (HiddenField)GVDetails.Rows[e.NewEditIndex].FindControl("hdn_SV");
        HiddenField hdn_TM = (HiddenField)GVDetails.Rows[e.NewEditIndex].FindControl("hdn_TM");
        TextBox txt_SV = (TextBox)GVDetails.Rows[e.NewEditIndex].FindControl("txt_SV");
        TextBox txt_TM = (TextBox)GVDetails.Rows[e.NewEditIndex].FindControl("txt_TM");

        txt_SV.Visible = true;
        txt_TM.Visible = true;

        txt_TM.Text = hdn_TM.Value;
        txt_SV.Text = hdn_SV.Value;

        //HiddenField hdn_STID = (HiddenField)GVDetails.Rows[e.NewEditIndex].FindControl("hdn_STID");
        //ddlE_CName.SelectedValue = hdn_STID.Value;

        //client.Open();
        //ds = client.BindTestCategory();

        //ddlE_CName.DataSource = ds;
        //ddlE_CName.DataValueField = "TCode";
        //ddlE_CName.DataTextField = "TPN";
        //ddlE_CName.DataBind();
        client.Close();
    }
    protected void GVDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        btnClear.Enabled = true;
        btnMark.Enabled = true;
        ddlCategory.Enabled = true;
        GV_Lab.Enabled = true;

        //TextBox txtHSCode = (TextBox)GVDetails.Rows[e.RowIndex].FindControl("txtHSCode");
        //Label lbl_TID = (Label)GVDetails.Rows[e.RowIndex].FindControl("lbl_TID");
        //DropDownList ddlE_CName = (DropDownList)GVDetails.Rows[e.RowIndex].FindControl("ddlE_CName");

        TextBox txt_TM = (TextBox)GVDetails.Rows[e.RowIndex].FindControl("txt_TM");
        TextBox txt_SV = (TextBox)GVDetails.Rows[e.RowIndex].FindControl("txt_SV");

        HiddenField hdn_STName = (HiddenField)GVDetails.Rows[e.RowIndex].FindControl("hdn_STName");
        HiddenField hdn_STID = (HiddenField)GVDetails.Rows[e.RowIndex].FindControl("hdn_STID");
        HiddenField hdn_SCID = (HiddenField)GVDetails.Rows[e.RowIndex].FindControl("hdn_SCID");
        //HiddenField hdn_SV = (HiddenField)GVDetails.Rows[e.RowIndex].FindControl("hdn_SV");

        //objProp.HSCode = txtHSCode.Text;
        objProp.StandardVal = txt_SV.Text.Replace("'","");
        objProp.TestMethod = txt_TM.Text.Replace("'", "");
        objProp.SCatID = hdn_SCID.Value;
        objProp.STID = hdn_STID.Value;
        client.Open();
        string Update = client.Update_TestParameterDetails(objProp);
        client.Close();

        GVDetails.EditIndex = -1;
        BindTestParaDetails();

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
        //    DropDownList ddlE_CName = (DropDownList)e.Row.FindControl("ddlE_CName");
        //    ddlE_CName.Items.FindByValue((e.Row.FindControl("lblECategoryValue") as Label).Text).Selected = true;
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
        BindParameters();
    }
    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindTestParaDetails();
    }
    protected void GVDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        btnClear.Enabled = true;
        btnMark.Enabled = true;
        ddlCategory.Enabled = true;
        GV_Lab.Enabled = true;

        GridViewRow row = (GridViewRow)GVDetails.Rows[e.RowIndex];

        HiddenField hdn_STIDWithname = (HiddenField)row.FindControl("hdn_STIDWithname");
        HiddenField hdn_SCIDWithname = (HiddenField)row.FindControl("hdn_SCIDWithname");

        objProp.SCatID = hdn_SCIDWithname.Value;
        objProp.STID = hdn_STIDWithname.Value;
        client.Open();
        string Delete = client.Delete_TestParameterDetails(objProp);
        client.Close();

        GVDetails.EditIndex = -1;
        BindTestParaDetails();

        if (Delete == null)
        {
            Div1.Visible = true;
            lblMsg.Text = "Record is Deleted successfully.";
        }
    }
}
