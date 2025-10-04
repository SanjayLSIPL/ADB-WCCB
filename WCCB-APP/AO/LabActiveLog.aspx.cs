using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FSSAI_Officer;
using FSSAI_ImportLogin;
using System.Data;
using System.Web.Services;
using System.Collections;


public partial class AO_LabActiveLog : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
       if(!IsPostBack)
       {
          
           BindLab();
           DataBind();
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
    void BindLab()
    {
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        if (!string.IsNullOrEmpty(Convert.ToString(HttpContext.Current.Session["AOID"].ToString())))
        {
            ds = Client.ActiveStatusBind("14", Session["AOID"].ToString(), "","");
            drpLab.DataSource = ds;
            drpLab.DataTextField = "LabName";
            drpLab.DataValueField = "LabID";
            drpLab.DataBind();
            drpLab.Items.Insert(0, new ListItem("-Select-", ""));
        }
       
    }
    void DataBind()
    {
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {

            if (!string.IsNullOrEmpty(Convert.ToString(Session["AOID"].ToString())))
            {
                ds = Client.ActiveStatusBind("15", Session["AOID"].ToString(), drpLab.SelectedValue.ToString(), RdStatus.SelectedValue.ToString());
                if (ds.Tables.Count > 1)
                {
                    Session["LabDetails"] = ds.Tables[1];
                }
                GvStatusLog.DataSource = ds.Tables[0];
                GvStatusLog.DataBind();

               
            }
        }
        catch (Exception ex)
        { }
    }

    

    protected void Btn_Log_Click(object sender, EventArgs e)
    {
        LinkButton Lnk_Logdetail = (LinkButton)sender;
        Label LblLabName = (Label)Lnk_Logdetail.FindControl("LblLabName");
        HiddenField HdnLabId = (HiddenField)Lnk_Logdetail.FindControl("hdnCFSLoc");
        Lbl_LabName.Text = LblLabName.Text;
        DataTable dtGrid = (DataTable)Session["LabDetails"];
        IEnumerable<DataRow> row = from Tbl_Details in dtGrid.AsEnumerable() where Tbl_Details.Field<string>("LabID") == HdnLabId.Value select Tbl_Details;
            if(row.Any())
            {
                dtGrid=row.CopyToDataTable();
                Gv_LabDetails.DataSource = dtGrid;
                Gv_LabDetails.DataBind();
            }
            else
            {
                Gv_LabDetails.DataSource = null;
                Gv_LabDetails.DataBind();
            }
            ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowLabdetails();", true);
           
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        DataBind();
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        drpLab.SelectedIndex = 0;
        RdStatus.SelectedIndex = 1;
        DataBind();
    }
}