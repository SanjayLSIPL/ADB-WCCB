using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class INS_PENDINGAPP_DASHBOARD : System.Web.UI.Page
{
    SqlConnection conn;
    SqlCommand cmd;
    SqlDataAdapter adop;
    // public string Constring = "";
    int qtyTotal = 0;
    int grQtyTotal = 0;
    int portid = 0;
    int rowIndex = 1;
    int Gtotal_FSSAI = 0;
    int Gtotal_FBO = 0;
    int Gtotal_LAB = 0;
    int Gtotal_All = 0;
    string pending_with = "";
    EMitraEncryption EMEncry = new EMitraEncryption();

    string Constring = ConfigurationManager.AppSettings["MyConnectionString"].ToString();
	

     public INS_PENDINGAPP_DASHBOARD()
     {
        
         //TODO: Add constructor logic here
        
        // Constring = EMEncry.Decrypt(Constring);
     }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }

        if (!IsPostBack)
        {
            //txtSrchFDate.Text = DateTime.Now.AddDays(-30).ToString("dd/MM/yyyy");
            //txtSrchTDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            ddlFiling.SelectedIndex = 1;
           // BindData();
            BindBreakUpData(Session["PortID"].ToString());

            // BindApplications();
        }
        else
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
        }




    }
    void BindData()
    {
        /// <summary>
        /// Purpose : To bind all application status details.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            if (ddlFiling.SelectedValue != "0")
            {
                lblStatusMsg.Text = "Status of applications pending for " + " " + ddlFiling.SelectedItem.Text + " " + "since filing.";
            }
            if (ddlLastAction.SelectedValue != "0")
            {
                lblStatusMsg.Text = "Status of applications pending for " + " " + ddlLastAction.SelectedItem.Text + " " + "since last action.";
            }
            if (ddlFiling.SelectedValue != "0" && ddlLastAction.SelectedValue != "0")
            {
                lblStatusMsg.Text = "Status of applications pending for " + " " + ddlFiling.SelectedItem.Text + " " + "since filing " + " " + "and  " + ddlLastAction.SelectedItem.Text + " " + "since last action";
            }
            if ((ddlFiling.SelectedValue == "0" && ddlLastAction.SelectedValue == "0") && (txtFilingDate_Frm.Text == "" && txtFilingDate_To.Text == "") && (txtLastAction_Frm.Text == "" && txtLastAction_To.Text == ""))
            {
                GridView1.Visible = false;
            }
            else
            {
                GridView1.Visible = true;
                //Sflag = true;
                conn = new SqlConnection(Constring);
                conn.Open();
                cmd = new SqlCommand("PENDING_APP_DASHBOARD", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Qtype", 4);
                cmd.Parameters.AddWithValue("@PendingSince1", ddlFiling.SelectedValue);
                cmd.Parameters.AddWithValue("@PendingSince2", ddlLastAction.SelectedValue);
                cmd.Parameters.AddWithValue("@AppFiling_Frm", txtFilingDate_Frm.Text);
                cmd.Parameters.AddWithValue("@AppFiling_To", txtFilingDate_To.Text);
                cmd.Parameters.AddWithValue("@LastAction_Frm", txtLastAction_Frm.Text);
                cmd.Parameters.AddWithValue("@LastAction_To", txtLastAction_To.Text);
                cmd.Parameters.AddWithValue("@AOID", Session["AOID"].ToString());
                adop = new SqlDataAdapter(cmd);
                adop.Fill(ds);
                conn.Close();
                //Bind Country
                GridView1.DataSource = ds.Tables[0];
                GridView1.DataBind();
            }

        }
        catch (Exception ex)
        {
        }
    }
    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                int fssaiTotal = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "FSSAI").ToString());
                int fboTotal = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "FBO").ToString());
                int labTotal = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "LAB").ToString());
                //portid = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "port_id").ToString());
                int tmpTotal = fssaiTotal + fboTotal + labTotal;// Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "total").ToString());
                Gtotal_FSSAI += fssaiTotal;
                Gtotal_FBO += fboTotal;
                Gtotal_LAB += labTotal;
                qtyTotal += tmpTotal;
                //grQtyTotal += tmpTotal;
                Label lnk = (Label)e.Row.FindControl("lnkGtotal");
                lnk.Text = tmpTotal.ToString();
                Gtotal_All = qtyTotal;
            }
            catch (Exception ex)
            {
                string str = ex.ToString();
            }
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            //Label lblTotalqty = (Label)e.Row.FindControl("lblTotalqty");
            //lblTotalqty.Text = grQtyTotal.ToString();
            e.Row.ForeColor = System.Drawing.Color.White;
            e.Row.Cells[0].ForeColor = System.Drawing.Color.White;
            e.Row.Cells[1].ForeColor = System.Drawing.Color.White;
            e.Row.Cells[2].ForeColor = System.Drawing.Color.White;
            e.Row.Cells[3].ForeColor = System.Drawing.Color.White;
            e.Row.Cells[4].ForeColor = System.Drawing.Color.White;

            e.Row.Cells[0].Font.Size = 10;
            e.Row.Cells[1].Font.Size = 10;
            e.Row.Cells[2].Font.Size = 10;
            e.Row.Cells[3].Font.Size = 10;
            e.Row.Cells[4].Font.Size = 10;

            e.Row.Cells[0].Text = "Grand Total";
            e.Row.Cells[1].Text = Gtotal_FSSAI.ToString();
            e.Row.Cells[2].Text = Gtotal_FBO.ToString();
            e.Row.Cells[3].Text = Gtotal_LAB.ToString();
            e.Row.Cells[4].Text = Gtotal_All.ToString();
        }
    }
    protected void lnkFSSAI_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        LinkButton lnkPort = (LinkButton)row.FindControl("lnkPort");
        Label lblPortID = (Label)row.FindControl("lblPortID");
        LinkButton lnkFssai = (LinkButton)row.FindControl("lnkFssai");
        Session["PortID"] = lblPortID.Text.ToString();
        Session["PortName"] = lnkPort.Text.ToString();
        Session["PendingWith"] = "FSSAI";
        Session["PendingSinceFiling"] = ddlFiling.SelectedValue;
        Session["PendingSinceLastStatus"] = ddlLastAction.SelectedValue;
        Session["AppFilingDate_Frm"] = txtFilingDate_Frm.Text;
        Session["AppFilingDate_To"] = txtFilingDate_To.Text;
        Session["LastActionDate_Frm"] = txtLastAction_Frm.Text;
        Session["LastActionDate_To"] = txtLastAction_To.Text;
        //Session["Category"] = hdnCID.Value.ToString();
        string pendingstatus = lblStatusMsg.Text.Replace("Status of applications", "Application");
        Session["pendingstatus"] = pendingstatus.ToString();
        Session["Status"] = null;
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "window.open('ConsignmentDetails.aspx');", true);

    }
    protected void lnkFBO_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        LinkButton lnkPort = (LinkButton)row.FindControl("lnkPort");
        Label lblPortID = (Label)row.FindControl("lblPortID");
        //LinkButton lnkFssai = (LinkButton)row.FindControl("lnkFssai");
        Session["PortID"] = lblPortID.Text.ToString();
        Session["PendingWith"] = "FBO";
        Session["PortID"] = lblPortID.Text.ToString();
        Session["PortName"] = lnkPort.Text.ToString();
        Session["PendingSinceFiling"] = ddlFiling.SelectedValue;
        Session["PendingSinceLastStatus"] = ddlLastAction.SelectedValue;
        Session["AppFilingDate_Frm"] = txtFilingDate_Frm.Text;
        Session["AppFilingDate_To"] = txtFilingDate_To.Text;
        Session["LastActionDate_Frm"] = txtLastAction_Frm.Text;
        Session["LastActionDate_To"] = txtLastAction_To.Text;
        Session["Status"] = null;
        //Session["Category"] = hdnCID.Value.ToString();
        // Response.Redirect("ConsignmentDetails.aspx");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "window.open('ConsignmentDetails.aspx');", true);


    }
    protected void lnkPort_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        LinkButton lnkPort = (LinkButton)row.FindControl("lnkPort");
        Label lblPortID = (Label)row.FindControl("lblPortID");
        LblPendingStatus.Text = lblStatusMsg.Text;

        //divPortBreakUp.Visible = true;
        BindBreakUpData(lblPortID.Text);
       // MPE1.Show();
        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Ready", "endProgress()", true);


    }
    protected void lnkLab_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        LinkButton lnkPort = (LinkButton)row.FindControl("lnkPort");
        Label lblPortID = (Label)row.FindControl("lblPortID");
        //LinkButton lnkFssai = (LinkButton)row.FindControl("lnkFssai");
        Session["PortID"] = lblPortID.Text.ToString();
        Session["PendingWith"] = "LAB";
        Session["PortID"] = lblPortID.Text.ToString();
        Session["PortName"] = lnkPort.Text.ToString();
        Session["PendingSinceFiling"] = ddlFiling.SelectedValue;
        Session["PendingSinceLastStatus"] = ddlLastAction.SelectedValue;
        Session["AppFilingDate_Frm"] = txtFilingDate_Frm.Text;
        Session["AppFilingDate_To"] = txtFilingDate_To.Text;
        Session["LastActionDate_Frm"] = txtLastAction_Frm.Text;
        Session["LastActionDate_To"] = txtLastAction_To.Text;
        Session["Status"] = null;
        //Session["Category"] = hdnCID.Value.ToString();
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "window.open('ConsignmentDetails.aspx');", true);

    }

    void BindBreakUpData(string portid)
    {
        /// <summary>
        /// Purpose : To bind all application status details.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        DataSet ds = new DataSet();
        try
        {
            if (ddlFiling.SelectedValue != "0")
            {
                lblStatusMsg.Text = "Status of applications pending for " + " " + ddlFiling.SelectedItem.Text + " " + "since filing.";
            }
            if (ddlLastAction.SelectedValue != "0")
            {
                lblStatusMsg.Text = "Status of applications pending for " + " " + ddlLastAction.SelectedItem.Text + " " + "since last action.";
            }
            if (ddlFiling.SelectedValue != "0" && ddlLastAction.SelectedValue != "0")
            {
                lblStatusMsg.Text = "Status of applications pending for " + " " + ddlFiling.SelectedItem.Text + " " + "since filing " + " " + "and  " + ddlLastAction.SelectedItem.Text + " " + "since last action";
            }
            if ((ddlFiling.SelectedValue == "0" && ddlLastAction.SelectedValue == "0") && (txtFilingDate_Frm.Text == "" && txtFilingDate_To.Text == "") && (txtLastAction_Frm.Text == "" && txtLastAction_To.Text == ""))
            {
                GridView1.Visible = false;
            }
            else
            {
                //Sflag = true;
                conn = new SqlConnection(Constring);
                conn.Open();
                cmd = new SqlCommand("PENDING_APP_DASHBOARD", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Qtype", 5);
                cmd.Parameters.AddWithValue("@Port", portid);
                cmd.Parameters.AddWithValue("@PendingSince1", ddlFiling.SelectedValue);
                cmd.Parameters.AddWithValue("@PendingSince2", ddlLastAction.SelectedValue);
                cmd.Parameters.AddWithValue("@AppFiling_Frm", txtFilingDate_Frm.Text);
                cmd.Parameters.AddWithValue("@AppFiling_To", txtFilingDate_To.Text);
                cmd.Parameters.AddWithValue("@LastAction_Frm", txtLastAction_Frm.Text);
                cmd.Parameters.AddWithValue("@LastAction_To", txtLastAction_To.Text);
                cmd.Parameters.AddWithValue("@AOID", Session["AOID"].ToString());
                adop = new SqlDataAdapter(cmd);
                adop.Fill(ds);
                conn.Close();
                //Bind Country
                GridView2.DataSource = ds.Tables[0];
                GridView2.DataBind();
            }

        }
        catch (Exception ex)
        {
        }
    }

    protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            pending_with = DataBinder.Eval(e.Row.DataItem, "Pending_With").ToString();
            int tmpTotal = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "total").ToString());
            qtyTotal += tmpTotal;
            grQtyTotal += tmpTotal;

        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {

            e.Row.ForeColor = System.Drawing.Color.White;

            e.Row.Cells[2].ForeColor = System.Drawing.Color.White;
            e.Row.Cells[3].ForeColor = System.Drawing.Color.White;



            e.Row.Cells[2].Font.Size = 10;
            e.Row.Cells[3].Font.Size = 10;


            //Label lblTotalqty = (Label)e.Row.FindControl("lblTotalqty");
            //lblTotalqty.Text = grQtyTotal.ToString();
            e.Row.Cells[2].Text = "Grand Total";
            //e.Row.Cells[1].Text = Gtotal_FSSAI.ToString();
            //e.Row.Cells[2].Text = Gtotal_FBO.ToString();
            //e.Row.Cells[3].Text = Gtotal_LAB.ToString();
            e.Row.Cells[3].Text = grQtyTotal.ToString();

        }
    }
    protected void GridView2_RowCreated(object sender, GridViewRowEventArgs e)
    {
        //if (ViewState["CheckRow"].ToString() == "0")
        //{
        bool newRow = false;
        if ((pending_with != "") && (DataBinder.Eval(e.Row.DataItem, "Pending_With") != null))
        {
            if (pending_with != DataBinder.Eval(e.Row.DataItem, "Pending_With").ToString())
                newRow = true;
        }
        if ((pending_with != "") && (DataBinder.Eval(e.Row.DataItem, "Pending_With") == null))
        {
            newRow = true;
            rowIndex = 0;
        }

        //if (newRow)
        //{
        //    GridView GridView2 = (GridView)sender;
        //    GridViewRow NewTotalRow = new GridViewRow(0, 0, DataControlRowType.DataRow, DataControlRowState.Insert);
        //    NewTotalRow.Font.Bold = true;
        //    NewTotalRow.BackColor = System.Drawing.Color.Silver;
        //    NewTotalRow.ForeColor = System.Drawing.Color.White;
        //    TableCell HeaderCell = new TableCell();
        //    HeaderCell.Text = pending_with + " Sub Total";
        //    HeaderCell.HorizontalAlign = HorizontalAlign.Right;
        //    HeaderCell.ColumnSpan = 3;
        //    NewTotalRow.Cells.Add(HeaderCell);
        //    HeaderCell = new TableCell();
        //    HeaderCell.HorizontalAlign = HorizontalAlign.Right;
        //    HeaderCell.Text = qtyTotal.ToString();
        //    NewTotalRow.Cells.Add(HeaderCell);
        //    GridView2.Controls[0].Controls.AddAt(e.Row.RowIndex + rowIndex, NewTotalRow);
        //    rowIndex++;
        //    qtyTotal = 0;
        //}
        // }


    }
    protected void Grd_result_DataBound(object sender, System.EventArgs e)
    {
        GridView gvDocument = (GridView)sender;
        #region Merge Cell

        for (int rowIndex = gvDocument.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow gvRow = gvDocument.Rows[rowIndex];
            GridViewRow gvPreviousRow = gvDocument.Rows[rowIndex + 1];

            string GardenOne = ((Label)gvRow.FindControl("lblPendingWith")).Text;

            string GardenTwo = ((Label)gvPreviousRow.FindControl("lblPendingWith")).Text;

            string PortOne = ((Label)gvRow.FindControl("lblPort")).Text;

            string PortTwo = ((Label)gvPreviousRow.FindControl("lblPort")).Text;
            //if (PortOne == PortTwo)
            //{
            //    if (gvPreviousRow.Cells[0].RowSpan < 2)
            //    {
            //        gvRow.Cells[0].RowSpan = 2;

            //    }
            //    else
            //    {

            //        gvRow.Cells[0].RowSpan = gvPreviousRow.Cells[0].RowSpan + 1;
            //    }

            //    gvPreviousRow.Cells[0].Visible = false;
            //}

            if (GardenOne == GardenTwo)
            {
                if (gvPreviousRow.Cells[1].RowSpan < 2)
                {
                    gvRow.Cells[0].RowSpan = 2;
                    gvRow.Cells[1].RowSpan = 2;
                }
                else
                {
                    gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan + 1;
                    gvRow.Cells[0].RowSpan = gvPreviousRow.Cells[0].RowSpan + 1;
                }
                gvPreviousRow.Cells[1].Visible = false;
                gvPreviousRow.Cells[0].Visible = false;

            }

        }
        #endregion
    }

    protected void rbtAppFiling_CheckChanged(object sender, EventArgs e)
    {
        //if (rbtAppFiling.Checked)
        //{
        //    ddlLastAction.Enabled = false;
        //    ddlLastAction.SelectedIndex = 0;
        //    ddlFiling.Enabled = true;
        //    ddlFiling.SelectedIndex = 0;

        //}
        //else
        //{
        //    ddlLastAction.Enabled = true;
        //    ddlLastAction.SelectedIndex = 0;
        //    ddlFiling.Enabled = false;
        //    ddlFiling.SelectedIndex = 0;
        //}

    }
    //protected void rbtAppFiling_CheckChanged(object sender, EventArgs e)
    //{
    //    if (rbtAppFiling.Checked)
    //    {
    //        rbtnLastAction.Checked = false;
    //        ddlLastAction.Enabled = false;
    //        ddlLastAction.SelectedIndex = 0;
    //        ddlFiling.Enabled = true;
    //        ddlFiling.SelectedIndex = 0;

    //    }
    //    else
    //    {
    //        rbtAppFiling.Checked = false;
    //        ddlLastAction.Enabled = true;
    //        ddlLastAction.SelectedIndex = 0;
    //        ddlFiling.Enabled = false;
    //        ddlFiling.SelectedIndex = 0;
    //    }

    //}
    protected void ddlFiling_SelectedIndexChanged(object sender, EventArgs e)
    {
        divGV2.Visible = true;
        if (ddlFiling.SelectedValue != "0")
        {
            lblStatusMsg.Text = "Status of applications pending for " + " " + ddlFiling.SelectedItem.Text;
        }
        else if (ddlLastAction.SelectedValue != "0")
        {
            lblStatusMsg.Text = "Status of applications pending for " + " " + ddlLastAction.SelectedItem.Text;
        }
        else if (ddlFiling.SelectedValue != "0" && ddlLastAction.SelectedValue != "0")
        {
            lblStatusMsg.Text = "Status of applications pending for " + " " + ddlFiling.SelectedItem.Text + " " + "since application filing " + " " + "and  " + ddlLastAction.SelectedItem.Text + " " + "since last action";
        }
        else
        {
            lblStatusMsg.Text = "";
            divGV2.Visible = false;
        }

        txtLastAction_Frm.Text = "";
        txtLastAction_To.Text = "";
        txtFilingDate_Frm.Text = "";
        txtFilingDate_To.Text = "";
        //BindData();
        BindBreakUpData(Session["PortID"].ToString());

    }
    protected void ddlLastAction_SelectedIndexChanged(object sender, EventArgs e)
    {
        divGV2.Visible = true;
        if (ddlFiling.SelectedValue != "0")
        {
            lblStatusMsg.Text = "Status of applications pending for more than" + " " + ddlFiling.SelectedItem.Text + " " + "since application filing.";
        }
        else if (ddlLastAction.SelectedValue != "0")
        {
            lblStatusMsg.Text = "Status of applications pending for more than" + " " + ddlLastAction.SelectedItem.Text + " " + "since last action.";
        }
        else if (ddlFiling.SelectedValue != "0" && ddlLastAction.SelectedValue != "0")
        {
            lblStatusMsg.Text = "Status of applications pending for more than" + " " + ddlFiling.SelectedItem.Text + " " + "since application filing " + " " + "and more than " + ddlLastAction.SelectedItem.Text + " " + "since last action";
        }
        else
        {
            lblStatusMsg.Text = "";
            divGV2.Visible = false;
        }
        txtLastAction_Frm.Text = "";
        txtLastAction_To.Text = "";
        txtFilingDate_Frm.Text = "";
        txtFilingDate_To.Text = "";
        //BindData();
        BindBreakUpData(Session["PortID"].ToString());

    }

    protected void lnkTotal_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        //LinkButton lnkPort = (LinkButton)row.FindControl("lnkPort");
        //Label lblPortID = (Label)row.FindControl("lblPortID");
        Label lblPortID = (Label)row.FindControl("lblPortID");
        Label lblPort = (Label)row.FindControl("lblPort");
        Label lblPendingWith = (Label)row.FindControl("lblPendingWith");
        Label lblStatus = (Label)row.FindControl("lblStatus");
        Session["PortID"] = lblPortID.Text.ToString();
        Session["PendingWith"] = lblPendingWith.Text;
        //Session["PortID"] = lblPortID.Text.ToString();
        Session["PortName"] = lblPort.Text.ToString();
        Session["PendingSinceFiling"] = ddlFiling.SelectedValue;
        Session["PendingSinceLastStatus"] = ddlLastAction.SelectedValue;
        Session["AppFilingDate_Frm"] = txtFilingDate_Frm.Text;
        Session["AppFilingDate_To"] = txtFilingDate_To.Text;
        Session["LastActionDate_Frm"] = txtLastAction_Frm.Text;
        Session["LastActionDate_To"] = txtLastAction_To.Text;
        Session["Status"] = lblStatus.Text;
        //divPortBreakUp.Visible = true;
        BindBreakUpData(Session["PortID"].ToString());
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "window.open('ConsignmentDetails.aspx');", true);


    }

    protected void btnFilingDate_Click(object sender, EventArgs e)
    {
        ddlFiling.SelectedIndex = 0;
        ddlLastAction.SelectedIndex = 0;
        //txtLastAction_Frm.Text = "";
        //txtLastAction_To.Text = "";
        lblStatusMsg.Text = "";
        if (ddlFiling.SelectedIndex == 0 && ddlLastAction.SelectedIndex == 0 && txtLastAction_Frm.Text == "" && txtLastAction_To.Text == "" && txtFilingDate_Frm.Text == "" && txtFilingDate_To.Text == "")
        {
            lblStatusMsg.Text = "";
            divGV2.Visible = false;
        }
        else
        {
            divGV2.Visible = true;
            if (txtFilingDate_To.Text != "")
            {
                lblStatusMsg.Text = "Application filling date" + " " + txtFilingDate_To.Text;
            }
            if (txtFilingDate_Frm.Text != "")
            {
                lblStatusMsg.Text = "Application filling date" + " " + txtFilingDate_Frm.Text;
            }
            if (txtLastAction_Frm.Text != "")
            {
                lblStatusMsg.Text = "Last action date" + " " + txtLastAction_Frm.Text;
            }
            if (txtLastAction_To.Text != "")
            {
                lblStatusMsg.Text = "Last action date" + " " + txtLastAction_To.Text;
            }

            if ((txtFilingDate_Frm.Text != "" || txtFilingDate_To.Text != "") && (txtLastAction_Frm.Text != "" || txtLastAction_To.Text != ""))
            {
                lblStatusMsg.Text = "Application filling date" + " " + txtFilingDate_Frm.Text + " TO " + txtFilingDate_To.Text + " " + "and Last action date" + txtLastAction_Frm.Text + " TO " + txtLastAction_To.Text;
            }
            else if ((txtFilingDate_Frm.Text != "" && txtFilingDate_To.Text != "") && (txtLastAction_Frm.Text != "" && txtLastAction_To.Text != ""))
            {
                lblStatusMsg.Text = "Application filling date" + " " + txtFilingDate_Frm.Text + " TO " + txtFilingDate_To.Text + " " + "and Last action date" + txtLastAction_Frm.Text + " TO " + txtLastAction_To.Text;
            }
            else if (txtFilingDate_Frm.Text != "" && txtFilingDate_To.Text != "")
            {
                lblStatusMsg.Text = "Application filling date" + " " + txtFilingDate_Frm.Text + " TO " + txtFilingDate_To.Text;
            }
            else if (txtLastAction_Frm.Text != "" && txtLastAction_To.Text != "")
            {
                lblStatusMsg.Text = "Last action date" + " " + txtLastAction_Frm.Text + " TO " + txtLastAction_To.Text;
            }

            // BindData();
            BindBreakUpData(Session["PortID"].ToString());
        }
    }

    //protected void btnLastAction_Click(object sender, EventArgs e)
    //{
    //    ddlFiling.SelectedIndex = 0;
    //    ddlLastAction.SelectedIndex = 0;
    //    txtFilingDate_Frm.Text = "";
    //    txtFilingDate_To.Text = "";
    //    BindData();

    //}

}