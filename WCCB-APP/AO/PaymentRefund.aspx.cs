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
using FSSAI_Officer;
using FSSAI_ImportLogin;
using System.Text;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Reflection;
using System.Data.SqlClient;
using System.Drawing;
using FSSAI_AdminRole;

public partial class AO_PaymentRefund : System.Web.UI.Page 
{
    DataSet ds;
    float SumAmt;
    int TotalSample;
    float GrandAmt;
    int TotalNOSample;
    string AOID = string.Empty;
    string DDNmbr = string.Empty;
    string Lab = string.Empty;
    Hashtable htControls = new Hashtable();
    SqlCommand cmd;
    SqlConnection conn;
    SqlDataAdapter adop;
    string PayCat = "", PayType = "", TxnType = "";
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null)
        {
            Response.Redirect("~/error.htm");
        }
        else
        {
        if (!string.IsNullOrEmpty(Convert.ToString(Session["AOID"])))
        {
            AOID = Session["AOID"].ToString();
            //rdlstPayType.SelectedValue = "1";
            ddlPort.Enabled=false;
            trPort.Visible = false;
        }
        else
        {
            rdlstPayType.SelectedValue = "2";
            trPort.Visible = true;

        }
            if (!IsPostBack)
            {
                BindPorts();
                //GetRecords();
                //BindLabs();
                lbl_FRMDT.Text = " All";
                lbl_TODT.Text = " All";
                //lbl_LabName.Text = " All";
                lblPGateway.Text = " All";
                //lblPtype.Text = "Both";
               // lbl_FRMDT1.Text = " All";
                //lbl_TODT1.Text = " All";
                //lbl_LabName1.Text = " All";
                //lblPGateway1.Text = " All";
                //lblPtype1.Text = "Both";
               // tblgrandtotal.Visible = false;
            }
            //ShowPayOption();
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

    }
     
    private void BindPorts()
    {
        /// <summary>
        /// Purpose : To bind the port details
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        FSSAI_AdminRoleClient client = new FSSAI_AdminRoleClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet dsPort = new DataSet();
        try
        {
            client.Open();
            dsPort = client.BindPort(3);
            client.Close();

            if (dsPort.Tables.Count > 0)
            {
                if (dsPort.Tables[0].Rows.Count > 0)
                {
                    ddlPort.DataSource = dsPort;
                    ddlPort.DataTextField = "port_name";
                    ddlPort.DataValueField = "port_id";
                    ddlPort.DataBind();
                    ddlPort.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-ALL-", "0"));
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
            dsPort.Dispose();
            dsPort = null;
        }
    }

    void GetRecords()
    {
        /// <summary>
        /// Purpose : TO FETCH THE LIST OF PAYMENTS MADE BY CHAs OR IMPORTERS FOR A SPECIFIC TIME AND LAB OR ALL
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            //if (ValidateDate())
           // {
                  
                   lbl_FRMDT.Text = txtFromDate.Text;
                   lbl_TODT.Text = txtToDate.Text;
            //lbl_LabName.Text = " All";
                   //lblPGateway.Text = rdlstPayType.SelectedItem.Text;
                
                    //PayCat = "Online";
                    //if (Convert.ToInt32(rdlstPayType.SelectedValue) == 1)
                    //{
                    //    PayType = "BOB";
                    //}
                    //if (Convert.ToInt32(rdlstPayType.SelectedValue) == 2)
                    //{
                    //    PayType = "SBI";
                    //}
                    //if (Convert.ToInt32(rdlstPayType.SelectedValue) == 3)
                    //{
                    //    PayType = "BOTH";
                    //}
                    if (Convert.ToInt32(rdlistTRXN.SelectedValue) == 1)
                    {
                        TxnType = "All";
                    }
                    else if (Convert.ToInt32(rdlistTRXN.SelectedValue) == 2)
                    {
                        TxnType = "Refund";
                    }

                    else if (Convert.ToInt32(rdlistTRXN.SelectedValue) == 3)
                    {
                        TxnType = "Refunded";
                    }
               
               

                //client.Open();
              // ds = client.GetRecordsP(AOID, txtFromDate.Text.Trim(), txtToDate.Text.Trim(), drpdwn_LabNames.SelectedItem.Value.ToString(), PayCat, PayType);
              // client.Close();
                //conn = new SqlConnection(ConfigurationManager.AppSettings["MyConnectionStringRefund"].ToString());
                  EMitraEncryption EMEncry = new EMitraEncryption();
                conn = new SqlConnection(EMEncry.Decrypt(ConfigurationManager.AppSettings["MyConnectionString"].ToString()));
               
                conn.Open();
                cmd = new SqlCommand("AO_REFUND_NEW", conn);
       
                cmd.CommandType = CommandType.StoredProcedure;
              
                
                if (!string.IsNullOrEmpty(AOID))
                {
                    cmd.Parameters.AddWithValue("@AOID", AOID);
                    //rdlstPayType.SelectedValue = "1";
                    cmd.Parameters.AddWithValue("@Qtype",4);
                }
               else
                {
                  cmd.Parameters.AddWithValue("@Qtype",1);
                }
                
                if (!string.IsNullOrEmpty(txtConsId.Text.ToString()))
                {
                    cmd.Parameters.AddWithValue("@ConsignmentID", txtConsId.Text.ToString());
                }
                if (!string.IsNullOrEmpty(txtTxnRef.Text.ToString()))
                {
                    cmd.Parameters.AddWithValue("@TXNREFNO", txtTxnRef.Text.ToString());
                }
                if(txtFromDate.Text.Trim()!="")
                cmd.Parameters.AddWithValue("@FromDate", txtFromDate.Text.Trim());
                if (txtToDate.Text.Trim() != "")
                cmd.Parameters.AddWithValue("@ToDate", txtToDate.Text.Trim());
               // cmd.Parameters.AddWithValue("@LabID", drpdwn_LabNames.SelectedItem.Value.ToString());
                //cmd.Parameters.AddWithValue("@PaymentType",PayCat==""?null: PayCat.ToString());
                cmd.Parameters.AddWithValue("@PG", PayType==""?null:PayType.ToString());
                cmd.Parameters.AddWithValue("@TXNTYPE", TxnType == "" ? null : TxnType);
                 if (ddlPort.SelectedIndex>0)
                cmd.Parameters.AddWithValue("@PortID", ddlPort.SelectedItem.Text.ToString().Trim());
                
                adop = new SqlDataAdapter(cmd);
             
                adop.Fill(ds);
                conn.Close();
                //if (ds.Tables[1].Rows.Count > 0)
                //{
                //    ViewState["Details"] = ds.Tables[0];
                //    ViewState["SampleDetails"] = ds.Tables[2];
                //    //dtlstLab.DataSource = ds.Tables[1];
                //    //dtlstLab.DataBind();
                //}
                // grd_Payment.DataSource = ds.Tables[0];
                // grd_Payment.DataBind();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lnk_Export.Visible = true;
                    //tblgrandtotal.Visible = true;
                    //Div1.Visible = true;
                    //Div2.Visible = true;
                    //dtlstLab.Visible = true;
                    //tdbutton.Visible = true;
                    grd_Payment.DataSource = ds.Tables[0];
                    grd_Payment.DataBind();
                }
                else
                {
                    lnk_Export.Visible = false;
                    tdbutton.Visible = false;
                    //tblgrandtotal.Visible = false;
                    //Div1.Visible = false;
                    //Div2.Visible = false;
                   // dtlstLab.DataSource = ds.Tables[1];
                    //dtlstLab.DataBind();
                    // dtlstLab.Visible = false;
                    grd_Payment.DataSource = ds.Tables[0];
                    grd_Payment.DataBind();
                }
                //msgCol.Visible = true;
            //}
        }
        catch (Exception Ex)
        {
             string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            string ssn ="ADMIN";
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
        }

        finally
        {
            ds.Dispose();
            ds = null;
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    

    protected void grd_Payment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose : GRIDVIEW NEXT PAGE REDIRECTION
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
       grd_Payment.PageIndex = e.NewPageIndex;
       GetRecords();
    }

    
    protected void btn_Search_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose : TO BIND THE SEARCH INPUTS LABLE AND TO CALL THE FUNCTION FOR FETCHING THE DATA AS PER USER INPUTS
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        if (txtToDate.Text != "" && txtToDate.Text != "")
        {
            lbl_FRMDT.Text = " " + txtFromDate.Text;
            lbl_TODT.Text = " " + txtToDate.Text;
        
        }
        else
        {
            lbl_FRMDT.Text = " All";
            lbl_TODT.Text = " All";
        
        }

        GetRecords();
    }

    

    protected void lnkAction_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
       GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnPGNo = (HiddenField)row.FindControl("hdnPGNo");
        HiddenField hdnPGNAME = (HiddenField)row.FindControl("hdnPGNAME");
        Label lbl_APPID = (Label)row.FindControl("lbl_APPID");
        lblConsing.Text = lbl_APPID.Text.ToString();
        lblTxnRefNo.Text = hdnPGNo.Value.ToString();
        hdnPG.Value = hdnPGNAME.Value.ToString();
        MPE1.Show();
        lblMsg.Visible = false;

        }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
       // conn = new SqlConnection(ConfigurationManager.AppSettings["MyConnectionStringRefund"].ToString());
                          EMitraEncryption EMEncry = new EMitraEncryption();
                conn = new SqlConnection(EMEncry.Decrypt(ConfigurationManager.AppSettings["MyConnectionString"].ToString()));

        conn.Open();
        cmd = new SqlCommand("AO_REFUND_NEW", conn);

        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@Qtype", 2);
        cmd.Parameters.AddWithValue("@PG", hdnPG.Value.ToString());

        // cmd.Parameters.AddWithValue("@LabID", drpdwn_LabNames.SelectedItem.Value.ToString());
        //cmd.Parameters.AddWithValue("@PaymentType",PayCat==""?null: PayCat.ToString());
        cmd.Parameters.AddWithValue("@TXNREFNO", lblTxnRefNo.Text.ToString());
        cmd.Parameters.AddWithValue("@Remark", txtRefundRemark.Text.ToString());
        cmd.Parameters.AddWithValue("@RefundedOn", txtRefundDate.Text.ToString());


        int i = cmd.ExecuteNonQuery();
        //if (i > 0)
        //{
            lblMsg.Text = "Refund status updated successfully!!!";
        //}
       // else
       //{
       //     lblMsg.Text = "Refund status not updated. Please try again. ";
       // }
        lblMsg.Visible = true;
             
   
        //adop.Fill(ds);
        conn.Close();
        //GetRecords();
         MPE1.Show();
        
    }

    protected void grd_Payment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {

            if (TxnType == "All" || TxnType == "Refunded")
            {
                e.Row.Cells[12].Visible = false;

            }

            //if (TxnType == "Refunded")
            //{
            //    e.Row.Cells[8].Visible = false;
            //    e.Row.Cells[9].Visible = false;

            //}
            if (TxnType == "All" || TxnType == "Refund")
            {
                e.Row.Cells[9].Visible = false;
                e.Row.Cells[10].Visible = false;

            }
            if (TxnType != "All")
            {
                e.Row.Cells[11].Visible = false;

            }
        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
           // CheckBox headerchk = (CheckBox)grd_Payment.HeaderRow.FindControl("chkheader");
            HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnStatus");
            LinkButton lnkAction = (LinkButton)e.Row.FindControl("lnkAction");
            Label lblStatus = (Label)e.Row.FindControl("lblStatus");
            if (hdnStatus.Value == "Payment Updated")
            {
                lnkAction.Text = "Payment Updated";
                lnkAction.Enabled = false;
                e.Row.BackColor = System.Drawing.Color.LightBlue;
            }
            else if (hdnStatus.Value == "Refunded")
            {
                //lnkAction.Text = "For Refund";
                //lnkAction.Enabled = false;
                //lblStatus.Text = "";
                e.Row.BackColor = System.Drawing.Color.Lavender;
            }

            else
            {
                lblStatus.Text = "For Refund";
                lnkAction.Text = "Update Refund Status";
                e.Row.BackColor = System.Drawing.Color.Khaki;
            }

            if (TxnType == "All" || TxnType == "Refunded")
            {
                e.Row.Cells[12].Visible = false;

            }

            //if (TxnType == "Refunded")
            //{
            //    e.Row.Cells[8].Visible = false;
            //    e.Row.Cells[9].Visible = false;

            //}
            if (TxnType == "All" || TxnType == "Refund")
            {
                e.Row.Cells[9].Visible = false;
                e.Row.Cells[10].Visible = false;

            }
            if (TxnType != "All")
            {
                e.Row.Cells[11].Visible = false;

            } 
        }

   }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        GetRecords();

    }
   

    protected void grd_Payment_DataBound(object sender, EventArgs e)
    {

    }

    protected void rdlstPayCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        //ShowPayOption();
    }
    
    
    bool ValidateDate()
    {
        /// <summary>
        /// Purpose : This function used to validate of control.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Comments added by Mukesh on Aug,2012.
        /// </summary>
        bool flag = true;

        if (txtFromDate.Text == "")
        {
            flag = false;

            spnfrmdt.Visible = true;
            lblfrmdt.Text = "Please Select From date.";
        }
        else
        {
            spnfrmdt.Visible = false;
        }
        if (txtToDate.Text == "")
        {
            flag = false;
            spnTodt.Visible = true;
            lblTodt.Text = "Please Select To date.";
        }
        else
        {
            spnTodt.Visible = false;
        }
        return flag;
    }
    
    protected void btn_ClearSearch_Click(object sender, EventArgs e)
    {
        txtFromDate.Text = ""; txtToDate.Text = ""; txtConsId.Text = ""; txtTxnRef.Text = "";
    }

   
}
