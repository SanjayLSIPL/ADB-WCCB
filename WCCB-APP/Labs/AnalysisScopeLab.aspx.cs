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
using FSSAI_Officer;

public partial class Labs_AnalysisScopeLab : System.Web.UI.Page
{
    FSSAIProperty objProp = new FSSAIProperty();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindCategory();
            BindAssignedCategory();
        }
    }
    void BindCategory()
    {
        /// <summary>
        /// Purpose                     : To Bind Product Categories From Which Lab's Will Assign Their Scope of Category Testing.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : AnalysisScopeLab.aspx
        /// </summary>

        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            objProp.LabID = Session["LabID"].ToString();
            DataSet ds = Client.BindCategory(objProp);
            txtLabName.Text = ds.Tables[1].Rows[0]["LabName"].ToString();

            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                GV_Cat.DataSource = ds.Tables[0];
                GV_Cat.DataBind();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    protected void lnkBtnAdd_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Add Product Categories.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : AnalysisScopeLab.aspx
        /// </summary>

        if (ValidateForm())
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow Grow = (GridViewRow)lnk.NamingContainer;
            HiddenField hdnScatID = (HiddenField)Grow.FindControl("hdnScatID");
            HiddenField hdnMcatID = (HiddenField)Grow.FindControl("hdnMcatID");

            CheckBox chkDisNameChem = (CheckBox)Grow.FindControl("chkDisNameChem");
            CheckBox chkDiscNameBio = (CheckBox)Grow.FindControl("chkDiscNameBio");
            if (chkDisNameChem.Checked == true)
            {
                objProp.Chemical = "Y";
            }
            else
            {
                objProp.Chemical = "N";
            }

            if (chkDiscNameBio.Checked == true)
            {
                objProp.Biological = "Y";
            }
            else
            {
                objProp.Biological = "N";
            }

            FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
            objProp.LabID = Session["LabID"].ToString();
            objProp.ProductCategory = hdnScatID.Value;
            objProp.MasterProductCategory = hdnMcatID.Value;
	    Client.Open();
            int Insert = Client.InsertProduct(objProp);
	    Client.Close();
            BindCategory();
            BindAssignedCategory();

            if (Insert != 0)
            {
                ER.Visible = false;
                lbl_ER.Text = "";
                SC_DIV.Visible = true;
                lbl_Success.Text = "RECORD UPDATED SUCCESSFULLY!";
                
            }
            else
            {
                ER.Visible = true;
                lbl_ER.Text = "ERROR OCCURRED : RECORD IS NOT UPDATED PLEASE TRY AGAIN LATER.";
                lbl_Success.Text = "";
                SC_DIV.Visible = false;
               
            }
        }
    }

    protected void lnkBtnDelete_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Delete Product Categories From Assigned Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : AnalysisScopeLab.aspx
        /// </summary>

        LinkButton lnk = (LinkButton)sender;
        GridViewRow Grow = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnScatID1 = (HiddenField)Grow.FindControl("hdnScatID1");
        HiddenField hdnMcatID1 = (HiddenField)Grow.FindControl("hdnMcatID1");

        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        objProp.LabID = Session["LabID"].ToString();
        objProp.ProductCategory = hdnScatID1.Value;
        objProp.MasterProductCategory = hdnMcatID1.Value;
	    Client.Open();
        int Delete = Client.DeleteProduct(objProp);
	    Client.Close();
        BindCategory();
        BindAssignedCategory();

        if (Delete != 0)
        {
            ER.Visible = false;
            SC_DIV.Visible = true;
            lbl_Success.Text = "RECORD DELETED SUCCESSFULLY!";

            
        }
        else
        {
            ER.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED : RECORD IS NOT DELETED PLEASE TRY AGAIN LATER.";
            SC_DIV.Visible = false;
            
        }
    }

    protected void GV_Cat_RowDataBound(object sender, GridViewRowEventArgs e)
    {
    }
    protected void GV_Cat_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Cat.PageIndex = e.NewPageIndex;
        BindCategory();
    }

    void BindAssignedCategory()
    {
        /// <summary>
        /// Purpose                     : To Bind Assigned Product Categories With Lab Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : AnalysisScopeLab.aspx
        /// </summary>

        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            objProp.LabID = Session["LabID"].ToString();
            DataSet ds = Client.BindAssignedCategory(objProp);
            Client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                GV_Assigned.DataSource = ds;
                GV_Assigned.DataBind();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    protected void GV_Assigned_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Assigned.PageIndex = e.NewPageIndex;
        BindAssignedCategory();
    }
    protected void GV_Assigned_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblChemFlag = (Label)e.Row.FindControl("lblChemFlag");
            Label lblBioFlag = (Label)e.Row.FindControl("lblBioFlag");
            HiddenField hdnChemFlag = (HiddenField)e.Row.FindControl("hdnChemFlag");
            HiddenField hdnBioFlag = (HiddenField)e.Row.FindControl("hdnBioFlag");

            if (hdnChemFlag.Value == "Y")
            {
                lblChemFlag.Text = "Chemical";
            }
            if (hdnBioFlag.Value == "Y")
            {
                lblBioFlag.Text = "Biological";
            }
        }
    }

    bool ValidateForm()
    {
        /// <summary>
        /// Purpose                     : This Function is used the validate the page controls.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        bool flag = true;
        foreach (GridViewRow GV in GV_Cat.Rows)
        {
            CheckBox chkBox = (CheckBox)GV.FindControl("chkBox");
            CheckBox chkDisNameChem = (CheckBox)GV.FindControl("chkDisNameChem");
            CheckBox chkDiscNameBio = (CheckBox)GV.FindControl("chkDiscNameBio");

            if (chkBox.Checked == true && (chkDisNameChem.Checked == true || chkDiscNameBio.Checked == true))
            {
                flag = true;
                break;
            }
            else
            {
                ER.Visible = true;
                lbl_ER.Text = "Please Select Category And At Least One Discipline to Add!";
                SC_DIV.Visible = false;
                flag = false;
            }
        }
        return flag;
    }
}