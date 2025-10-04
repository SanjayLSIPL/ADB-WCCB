using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using AdminReport;

public partial class Admin_Food : System.Web.UI.Page
{
    DataTable FromTable = new DataTable();
    DataTable FromTable1 = new DataTable();
    DataSet ds = new DataSet();
    DataSet ds1 = new DataSet();
    DataSet ds2 = new DataSet();
   
    ReportProp objReportProp = new ReportProp();

    string search_HSCode = "";
    string search_Description = "";
    string name = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["FULLNAME"] == null || Session["FULLNAME"] == "")
        {
            Response.Redirect("../AOlogin.aspx");

        }
        else
        {
            name = Session["FULLNAME"].ToString();
        }

        if (!IsPostBack)
        {          
               BindData(search_HSCode, search_Description);
        }
    }

    /// <summary>
    /// To Bind the GridView of ALL Food Category
    /// </summary>

    protected void BindData(string search_HSCode, string search_Description)
    {
        AdminReportClient client = new AdminReportClient();
        try
        {
           
            objReportProp.Hscode = search_HSCode.ToString();
            objReportProp.Description = search_HSCode.ToString();
            
            client.Open();
            ds = client.SelectFood_List(search_HSCode, search_Description);
            client.Close();
            
            FromTable = ds.Tables[0];

            if (FromTable.Rows.Count > 0)
            {
                gvFood.DataSource = ds;
                gvFood.DataBind();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    Label lblCountry = (Label)gvFood.Rows[i].FindControl("lblCountry");
                    string Food_Category_Id = ds.Tables[0].Rows[i]["Food_Category_Id"].ToString();
                    if (Food_Category_Id.ToString() == "C")
                    {
                        lblCountry.Visible = true;
                    }
                }
            }
            else
            {
                FromTable.Rows.Add(FromTable.NewRow());
                gvFood.DataSource = FromTable;
                gvFood.DataBind();

                int totalcolumns = gvFood.Rows[0].Cells.Count;
                gvFood.Rows[0].Cells.Clear();
                gvFood.Rows[0].Cells.Add(new TableCell());
                gvFood.Rows[0].Cells[0].ColumnSpan = totalcolumns;
                gvFood.Rows[0].Cells[0].Text = "No Records Found";
            }    
        }
         catch (Exception ex)
        {
        }
        finally
        {
            
            ds.Dispose();
        }
    }

    protected void gvFood_RowBound(object sender, GridViewRowEventArgs e)
    {
        AdminReportClient client = new AdminReportClient();
        try
        {
            client.Open();
            ds1 = client.SelectFood_Category_Master();
            ds2 = client.SelectFood_Country_Master();
            client.Close();
            FromTable = ds1.Tables[0];
            FromTable1 = ds2.Tables[0];

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblCategory = (Label)e.Row.FindControl("lblEdit_Category");
                Label lblCategory_code = (Label)e.Row.FindControl("lblEdit_Category_Code");
                Control Ctr = e.Row.FindControl("ddlCategory");
                DropDownList dd = (DropDownList)Ctr;

                dd.DataSource = FromTable;
                dd.DataTextField = "Food_Category";
                dd.DataValueField = "Food_Category_Id";
                dd.DataBind();
                dd.Items.Insert(0, new ListItem("--Select Food Category--", ""));
                dd.SelectedItem.Text = lblCategory.Text;
                dd.SelectedItem.Value = lblCategory_code.Text;                

                Label lblCountry = (Label)e.Row.FindControl("lblEdit_Country");
                Label lblCountry_code = (Label)e.Row.FindControl("lblEdit_Country_Code");
                Control Ctr1 = e.Row.FindControl("ddlCountry");
                DropDownList dd1 = (DropDownList)Ctr1;

                dd1.DataSource = FromTable1;
                dd1.DataTextField = "Country_Name";
                dd1.DataValueField = "Country_Code";
                dd1.DataBind();
                dd1.Items.Insert(0, new ListItem("--Select Food Country--", ""));
                dd1.SelectedItem.Text = lblCountry.Text;
                dd1.SelectedItem.Value = lblCountry_code.Text;

                if (lblCategory_code.Text == "C")
                {
                    dd1.Visible = true;
                }
            }

            if (e.Row.RowType == DataControlRowType.Footer)
            {
                Control Ctr = e.Row.FindControl("ddlFooter_Category");
                DropDownList dd = (DropDownList)Ctr;

                dd.DataSource = FromTable;
                dd.DataTextField = "Food_Category";
                dd.DataValueField = "Food_Category_Id";
                dd.DataBind();
                dd.Items.Insert(0, new ListItem("--Select Food Category--", ""));
            }
        }
        catch (Exception ex)
        {
        }
        finally
        {
            ds1.Dispose();
            ds2.Dispose();
        }
    }

    /// <summary>
    /// To Edit the Food_Category_Master through GridView
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>

    protected void gvFood_RowEditing(object sender, GridViewEditEventArgs e)
    {        
            gvFood.EditIndex = e.NewEditIndex;
            BindData(search_HSCode, search_Description);
    }

    /// <summary>
    /// To Cancel the Food_Category_Master through GridView
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>

    protected void gvFood_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvFood.EditIndex = -1;
        BindData(search_HSCode, search_Description);
    }

    /// <summary>
    /// To Update the Food_Category_Master through GridView
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>

    protected void gvFood_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataSet ds_update = new DataSet();
        AdminReportClient client = new AdminReportClient();
        try
        {
            Label lblId = (Label)gvFood.Rows[e.RowIndex].FindControl("lblEditId");

            TextBox txtEdit_Hscode = (TextBox)gvFood.Rows[e.RowIndex].FindControl("txtEdit_Hscode");
            TextBox txtDescription = (TextBox)gvFood.Rows[e.RowIndex].FindControl("txtDescription");
            DropDownList ddlCategory = (DropDownList)gvFood.Rows[e.RowIndex].FindControl("ddlCategory");
            DropDownList ddlCountry = (DropDownList)gvFood.Rows[e.RowIndex].FindControl("ddlCountry");

            objReportProp.Id = lblId.Text;
            objReportProp.Hscode = txtEdit_Hscode.Text;
            objReportProp.Description = txtDescription.Text;
            objReportProp.Food_Category = ddlCategory.SelectedItem.Value;
            if (ddlCountry.SelectedItem.Value == "" || ddlCategory.SelectedItem.Value == "R" || ddlCategory.SelectedItem.Value == "S")
            {
                objReportProp.Food_Country_Origin = "";
            }
            else
            {
                objReportProp.Food_Country_Origin = ddlCountry.SelectedItem.Value;
            }
            
            objReportProp.Name = name;
            client.Open();
            ds_update = client.Update_Food_Category_Master(objReportProp);
            client.Close();
        }
        catch (Exception ex)
        {
        }
        finally
        {
            ds_update.Dispose();
            gvFood.EditIndex = -1;
            BindData(search_HSCode, search_Description);
        }
    }

    /// <summary>
    /// To Delete The Food_Category_Master through GridView
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>

    protected void gvFood_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
            AdminReportClient client = new AdminReportClient();
            string lblId = ((Label)gvFood.Rows[e.RowIndex].FindControl("lblId")).Text;
            client.Open();
            string val = client.Delete_Food_Category_Master(lblId.ToString(), name);
            client.Close();
            BindData(search_HSCode, search_Description);       
    }

    /// <summary>
    /// Grid Row Insert Event
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// 

    protected void lbtnAdd_InsertRow(object sender, EventArgs e)
    {
        DataSet ds_insert = new DataSet();
        AdminReportClient client = new AdminReportClient();
        try
        {
           
            TextBox txtFooter_Hscode = ((TextBox)gvFood.FooterRow.FindControl("txtFooter_Hscode"));
            TextBox txtFooter_Description = ((TextBox)gvFood.FooterRow.FindControl("txtFooter_Description"));
            DropDownList ddlFooter_Category = (DropDownList)gvFood.FooterRow.FindControl("ddlFooter_Category");
            DropDownList ddlFooter_Country = (DropDownList)gvFood.FooterRow.FindControl("ddlFooter_Country");

            if ((ddlFooter_Category.SelectedItem.Value == "C" && ddlFooter_Country.SelectedItem.Value != "") || ddlFooter_Category.SelectedItem.Value != "C")
            {
                objReportProp.Hscode = txtFooter_Hscode.Text;
                objReportProp.Description = txtFooter_Description.Text;
                objReportProp.Food_Category = ddlFooter_Category.SelectedItem.Value;
                if (ddlFooter_Country.SelectedItem.Value == "")
                {
                    objReportProp.Food_Country_Origin = "";
                }
                else
                {
                    objReportProp.Food_Country_Origin = ddlFooter_Country.SelectedItem.Value;
                }
                objReportProp.Name = name;                
                client.Open();
                ds_insert = client.Insert_Admin_Food_Category(objReportProp);
                client.Close();

                string output = ds_insert.Tables[0].Rows[0]["Available"].ToString();
                if (output == "1")
                {
                    Page.RegisterStartupScript("UserMsg", "<script>alert('HSCODE doesnot exists in our database.Please Enter Valid One !!');if(alert){ window.location='Admin_Food.aspx';}</script>");
                }
                else
                {
                    Page.RegisterStartupScript("UserMsg", "<script>alert('Record Added Successfully !!');if(alert){ window.location='Admin_Food.aspx';}</script>");
                }

                BindData(search_HSCode, search_Description);
            }
            else
            {
                string jScript;
                jScript = "<script>alert ('Please Enter the Origin Country')</script>";
                Page.RegisterStartupScript("keyClientBlock", jScript);
            }
            
        }
        catch (Exception ex)
        {
        }
        finally
        {
            ds_insert.Dispose();            
        }

          
    }


    /// <summary>
    /// Method for Page indexing
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>

    protected void gvFood_OnPageIndexChanged(object sender, GridViewPageEventArgs e)
    {
        gvFood.PageIndex = e.NewPageIndex;
        BindData(search_HSCode, search_Description);
    }

    /// <summary>
    /// Search By Hscode and Description
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        search_HSCode = txtSearch_HSCode.Text;
        search_Description = txtSearch_Description.Text;
        BindData(search_HSCode, search_Description);
    }

     protected void ddlFooter_Category_SelectedIndexChanged(object sender, EventArgs e)
     {
         DataSet ds_footerddl = new DataSet();
         AdminReportClient client = new AdminReportClient();
        try
        {
            
            DropDownList ddlFooter_Category = (DropDownList)gvFood.FooterRow.FindControl("ddlFooter_Category");
            DropDownList ddlFooter_Country = (DropDownList)gvFood.FooterRow.FindControl("ddlFooter_Country");

            client.Open();
            ds_footerddl = client.SelectFood_Country_Master();
            client.Close();

            FromTable = ds_footerddl.Tables[0];

            ddlFooter_Country.DataSource = FromTable;
            ddlFooter_Country.DataTextField = "Country_Name";
            ddlFooter_Country.DataValueField = "Country_Code";
            ddlFooter_Country.DataBind();
            ddlFooter_Country.Items.Insert(0, new ListItem("--Select Origin Country--", ""));

            if (gvFood.Rows[0].Cells[0].Text == "No Records Found")
            {
                int totalcolumns = gvFood.Rows[0].Cells.Count;
                gvFood.Rows[0].Cells.Clear();
                gvFood.Rows[0].Cells.Add(new TableCell());
                gvFood.Rows[0].Cells[0].ColumnSpan = totalcolumns;
                gvFood.Rows[0].Cells[0].Text = "No Records Found";
            }   


            if (ddlFooter_Category.SelectedItem.Value == "C")
            {
                ddlFooter_Country.Visible = true;
            }
            else
            {
                ddlFooter_Country.Visible = false;
            }
        }
        catch (Exception ex)
        {
        }
        finally
        {
            ds_footerddl.Dispose();
        }
    }

     protected void ddl_Category_SelectedIndexChanged(object sender, EventArgs e)
     {        
             DropDownList ddlCategory = (DropDownList)sender;
             GridViewRow row = (GridViewRow)ddlCategory.Parent.Parent;
             int idx = row.RowIndex;

             DropDownList ddlCountry = (DropDownList)row.Cells[0].FindControl("ddlCountry");
             Label lblEdit_Country_Code = (Label)row.Cells[0].FindControl("lblEdit_Country_Code");

             if (ddlCategory.SelectedItem.Value == "C")
             {
                 ddlCountry.Visible = true;
             }
             else
             {
                 ddlCountry.Visible = false;
             }
     }
}