using System;
using System.Data;
using System.Collections.Generic;
using AdminReport;
using FSSAI_ImportLogin;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Admin_ViewHSCodeDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetFoodCategoryDetails();
        }

    }
    private void GetFoodCategoryDetails()
    {
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet Ds = null;
        try
        {
            ReportProp myProp = new ReportProp();
            myProp.QType = "3";
            Client.Open();
            Ds = Client.GetFoodCategoryDetails(myProp);
            Client.Close();
            if (Ds.Tables[0].Rows.Count > 0)
            {
                GVDetails.DataSource = Ds.Tables[0];
                GVDetails.DataBind();
            }
            else
            {
                GVDetails.DataSource = null;
                GVDetails.DataBind();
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

    protected void GVDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVDetails.PageIndex = e.NewPageIndex;
        GetFoodCategoryDetails();
    }
    protected void GVDetails_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GVDetails.EditIndex = -1;
        GetFoodCategoryDetails();
    }
    protected void GVDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnActiveFlag = (HiddenField)e.Row.FindControl("hdnFlag");
            LinkButton linkAck = (LinkButton)e.Row.FindControl("LinkStatus");
            if (hdnActiveFlag.Value == "Y")
            {
                linkAck.Text = "CLICK TO DEACTIVE";
            }
            else
            {
                linkAck.Text = "CLICK TO ACTIVE";
            }
        }
    }
    //protected void GVDetails_RowEditing(object sender, GridViewEditEventArgs e)
    //{
    //    GVDetails.EditIndex = e.NewEditIndex;
    //    GetFoodCategoryDetails();
    //    HiddenField HdnFCode = (HiddenField)GVDetails.Rows[e.NewEditIndex].FindControl("HdnFCode");
    //    DropDownList drpCategory = (DropDownList)GVDetails.Rows[e.NewEditIndex].FindControl("drpFCategory");
    //    drpCategory.SelectedValue = HdnFCode.Value;


    //}
    //protected void GVDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
    //{
    //    AdminReportClient Client = new AdminReportClient();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    CommonFunctions CF = new CommonFunctions();

    //    try
    //    {
    //        ReportProp myProp = new ReportProp();
    //        myProp.QType = "4";
    //        DropDownList drpCategory = (DropDownList)GVDetails.Rows[e.RowIndex].FindControl("drpFCategory");
    //        HiddenField HdnUniqId = (HiddenField)GVDetails.Rows[e.RowIndex].FindControl("hdnUniqId");
           
    //        myProp.Food_Category = drpCategory.SelectedItem.Value;
    //        myProp.Id = HdnUniqId.Value;
    //        if (drpCategory.SelectedItem.Value == "R")
    //        {
    //            myProp.Country = "";
    //        }
    //        else
    //        {
    //            myProp.Country = "ASK";
    //        }
    //        Client.Open();
    //        int rtnVal = Client.UpdateFoodCategoryDetails(myProp);
    //        Client.Close();
    //        if (rtnVal == 2)
    //        {
    //            GVDetails.EditIndex = -1;
    //            GetFoodCategoryDetails();
    //            ScriptManager.RegisterStartupScript(UpdtPnlView, UpdtPnlView.GetType(), "alert", "alert('Details Updated Successfully');", true);
    //        }

    //    }
    //    catch (Exception Ex)
    //    {
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string ssn = Session["USERTYPE"].ToString();
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
    //        LGN.Close();

    //    }

    //    finally
    //    {
    //        CF.WCFProxyHandlingContracts(ref Client);
    //        CF.WCFProxyHandlingContracts(ref LGN);

    //    }

    //}
    //protected void GVDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    //{
    //    AdminReportClient Client = new AdminReportClient();
    //    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //    CommonFunctions CF = new CommonFunctions();

    //    try
    //    {
    //        ReportProp myProp = new ReportProp();
    //        myProp.QType = "5";
    //        HiddenField HdnUniqId = (HiddenField)GVDetails.Rows[e.RowIndex].FindControl("hdnId");
    //        myProp.Id = HdnUniqId.Value;
    //        Client.Open();
    //        int rtnVal = Client.UpdateFoodCategoryDetails(myProp);
    //        Client.Close();
    //        if (rtnVal == 2)
    //        {
    //            GetFoodCategoryDetails();
    //            ScriptManager.RegisterStartupScript(UpdtPnlView, UpdtPnlView.GetType(), "alert", "alert('Data Deleted Successfully');", true);
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        string PageName = System.IO.Path.GetFileName(Request.Path);
    //        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //        string ssn = Session["USERTYPE"].ToString();
    //        LGN.Open();
    //        int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
    //        LGN.Close();

    //    }

    //    finally
    //    {
    //        CF.WCFProxyHandlingContracts(ref Client);
    //        CF.WCFProxyHandlingContracts(ref LGN);

    //    }
    //}
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet Ds = null;
        try
        {
            ReportProp myProp = new ReportProp();
            myProp.QType = "6";
            myProp.Hscode = txtHSCode.Text.Trim();
            Client.Open();
            Ds = Client.GetHSCodeDetails(myProp);
            Client.Close();
            if (Ds.Tables[0].Rows.Count > 0)
            {
                GVDetails.DataSource = Ds.Tables[0];
                GVDetails.DataBind();
            }
            else
            {
                GVDetails.DataSource = null;
                GVDetails.DataBind();
               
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
    protected void btnShowAll_Click(object sender, EventArgs e)
    {
        txtHSCode.Text = "";
        GetFoodCategoryDetails();
    }

    protected void LinkStatus_Click(object sender, EventArgs e)
    {
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            LinkButton linkFlag = (LinkButton)sender;
            HiddenField hdnFlag = (HiddenField) linkFlag.FindControl("hdnFlag");
            HiddenField hdnUniqId = (HiddenField)linkFlag.FindControl("hdnId");
            ReportProp myProp = new ReportProp();
            if (hdnFlag.Value == "Y")
            {
                myProp.FlagStatus = "N";

            }
            else
            {
                myProp.FlagStatus = "Y";
            }
            myProp.Id = hdnUniqId.Value;
            myProp.QType = "4";

            //myProp.Food_Category = drpCategory.SelectedItem.Value;
            //myProp.Id = HdnUniqId.Value;
            //if (drpCategory.SelectedItem.Value == "R")
            //{
            //    myProp.Country = "";
            //}
            //else
            //{
            //    myProp.Country = "ASK";
            //}
            Client.Open();
            int rtnVal = Client.UpdateFoodCategoryDetails(myProp);
            Client.Close();
            if (rtnVal == 2)
            {
                //GVDetails.EditIndex = -1;
                GetFoodCategoryDetails();
                ScriptManager.RegisterStartupScript(UpdtPnlView, UpdtPnlView.GetType(), "alert", "alert('Details Updated Successfully');", true);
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
}
