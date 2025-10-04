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

public partial class Consignment_Details : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindDDL();
        }
    }

    protected void BindDDL()
    {
        DataSet ds_ddl = new DataSet();
        AdminReportClient client = new AdminReportClient();
        ReportProp objRep = new ReportProp();
        try
        {
            client.Open();
            ds_ddl = client.SelectFood_Country_Master();
            client.Close();

            ddl_source_country.DataSource = ds_ddl;
            ddl_source_country.DataTextField = "Country_Name";
            ddl_source_country.DataValueField = "Country_Code";
            ddl_source_country.DataBind();
            ddl_source_country.Items.Insert(0, new ListItem("--Select Food Country--", ""));

            ddlUpdate_Source_Country.DataSource = ds_ddl;
            ddlUpdate_Source_Country.DataTextField = "Country_Name";
            ddlUpdate_Source_Country.DataValueField = "Country_Code";
            ddlUpdate_Source_Country.DataBind();
            ddlUpdate_Source_Country.Items.Insert(0, new ListItem("--Select Food Country--", ""));

        }
        catch (Exception ex)
        {
        }
        finally
        {
            ds_ddl.Dispose();
        }

    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        AdminReportClient client = new AdminReportClient();
        ReportProp objreportprop = new ReportProp();
        DataSet ds_insert = new DataSet();
        try
        {
            objreportprop.CHA_IECode = txt_CHA.Text;
            objreportprop.IECode = txt_Iecode.Text;
            objreportprop.Hscode = txt_HSCode.Text;
            objreportprop.Country = ddl_source_country.SelectedItem.Value;
            objreportprop.Manf_Name = txtManf.Text.ToString();

            client.Open();
            ds_insert = client.Insert_Consignment_details_master(objreportprop);
            client.Close();
            string scope = ds_insert.Tables[0].Rows[0]["Scope"].ToString();
            reset();
            lblmsg.Text = "The New Consignment ID :" + "  " + scope.ToString() + "  " + "has been entered Successfully!!";
        }
        catch (Exception ex)
        {
        }
        finally
        {
            ds_insert.Dispose();
        }
    }

    void reset()
    {
        txt_CHA.Text = "";
        txt_Iecode.Text = "";
        txt_HSCode.Text = "";
        ddl_source_country.SelectedValue = "";
    }

    protected void btnLab_Submit_Click(object sender, EventArgs e)
    {
        AdminReportClient client = new AdminReportClient();
        ReportProp objreportprop = new ReportProp();
        DataSet ds_insert_Lab = new DataSet();
        try
        {
            objreportprop.Id = txtlab_consID.Text;
            objreportprop.Result = ddllab_result.SelectedItem.Text;
            objreportprop.Hscode = ddlLab_HSCode.SelectedItem.Text;

            if (ddlLab_HSCode.SelectedValue != "")
            {
                client.Open();
                ds_insert_Lab = client.Insert_SampleAckByLab(objreportprop);
                client.Close();

                lblLab_msg.Text = "Sample Details For this Consignment has been Updated Successfully!!";
            }
            else
            {
                string jScript;
                jScript = "<script>alert ('Please Enter the HSCode')</script>";
                Page.RegisterStartupScript("keyClientBlock", jScript);
            }
        }
        catch (Exception ex)
        {
        }
        finally
        {
            txtlab_consID.Text = "";
            ddllab_result.SelectedValue = "";
            ddlLab_HSCode.SelectedValue = "";
            ds_insert_Lab.Dispose();
        }
    }

    protected void txtlab_consID_TextChanged(object sender, EventArgs e)
    {
        AdminReportClient client = new AdminReportClient();
        DataSet ds = new DataSet();
        try
        {
            if(!string.IsNullOrEmpty(txtlab_consID.Text))
            {
                client.Open();
                ds = client.Bind_ddl_HsCode_Lab(txtlab_consID.Text);
                client.Close();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblLab_msg.Text = "";
                    hscode.Visible = true;
                    lbllab_consID.Visible = false;
                    ddlLab_HSCode.Visible = true;

                    ddlLab_HSCode.DataSource = ds;
                    ddlLab_HSCode.DataTextField = "HSCode";
                    ddlLab_HSCode.DataValueField = "HSCode";
                    ddlLab_HSCode.DataBind();
                    ddlLab_HSCode.Items.Insert(0, new ListItem("--Select HSCode--", ""));
                }
                else
                {
                    lbllab_consID.Text = "Please Enter the Valid Consignment Id";
                }

            }
            else
            {
                lbllab_consID.Text = "Please Enter the Consignment Id";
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

    protected void txtupdate_consID_TextChanged(object sender, EventArgs e)
    {
        AdminReportClient client = new AdminReportClient();
        DataSet ds = new DataSet();
        try
        {
            if (!string.IsNullOrEmpty(txtupdate_consID.Text))
            {
                client.Open();
                ds = client.Bind_ddl_HsCode_Lab(txtupdate_consID.Text);
                client.Close();                

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblUpdate_msg.Text = "";
                    HSCode_Update.Visible = true;
                    lblupdate_consID.Visible = false;
                    ddlUpdate_HSCode.Visible = true;

                    ddlUpdate_HSCode.DataSource = ds;
                    ddlUpdate_HSCode.DataTextField = "HSCode";
                    ddlUpdate_HSCode.DataValueField = "HSCode";
                    ddlUpdate_HSCode.DataBind();
                    ddlUpdate_HSCode.Items.Insert(0, new ListItem("--Select HSCode--", ""));

                    ddlUpdate_Source_Country.SelectedItem.Value = ds.Tables[1].Rows[0]["Country_Code"].ToString();
                    ddlUpdate_Source_Country.SelectedItem.Text = ds.Tables[1].Rows[0]["Country_Name"].ToString();
                }
                else
                {
                    lblupdate_consID.Text = "Please Enter the Valid Consignment Id";
                }

            }
            else
            {
                lblupdate_consID.Text = "Please Enter the Consignment Id";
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

    protected void btnUpdate_Submit_Click(object sender, EventArgs e)
    {
        AdminReportClient client = new AdminReportClient();
        ReportProp objreportprop = new ReportProp();
        DataSet ds_update_con = new DataSet();
        try
        {
            objreportprop.Id = txtupdate_consID.Text;
            objreportprop.Hscode = ddlUpdate_HSCode.SelectedItem.Text;
            objreportprop.HsCode_New = txtUpdate_HSCode_New.Text;
            objreportprop.IECode = txtUpdate_IECode_New.Text;
            objreportprop.Food_Country_Origin = ddlUpdate_Source_Country.SelectedItem.Value;

            if (ddlUpdate_HSCode.SelectedValue != "" && ddlUpdate_Source_Country.SelectedValue != "")
            {
                client.Open();
                ds_update_con = client.Update_HSCode(objreportprop);
                client.Close();

                lblUpdate_msg.Text = "Update For this Consignment has been Updated Successfully!!";
            }
            else
            {
                string jScript;
                jScript = "<script>alert ('Please Enter the HSCode & Source_Country')</script>";
                Page.RegisterStartupScript("keyClientBlock", jScript);
            }
        }
        catch (Exception ex)
        {
        }
        finally
        {
            txtupdate_consID.Text = "";
            ddlUpdate_HSCode.SelectedValue = "";
            ddlUpdate_Source_Country.SelectedItem.Text = "";
            txtUpdate_HSCode_New.Text = "";
            txtUpdate_IECode_New.Text = "";

            ds_update_con.Dispose();
        }
    }   
}