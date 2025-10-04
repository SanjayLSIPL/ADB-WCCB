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


public partial class FICS_Rejection_Details : System.Web.UI.Page
{
    string ConsignmentID = "", FoodName = "", HSCode = "", BOE = "", SourceC = "", FromDate = "", Todate = "", Port = "";
    SqlConnection conn;
    SqlCommand cmd;
    SqlDataAdapter adop;
    static bool Sflag;

     EMitraEncryption EMEncry = new EMitraEncryption();
    //public string Constring = ConfigurationManager.AppSettings["MyConnectionString"].ToString();
    public string Constring1 = ConfigurationManager.AppSettings["MyConnectionString"].ToString();
    public string Constring = "";
     public FICS_Rejection_Details()
     {
        //
        // TODO: Add constructor logic here
        //
         Constring = EMEncry.Decrypt(Constring1);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        conn = new SqlConnection(Constring);
        if (!IsPostBack)
        {
            txtSrchFDate.Text = DateTime.Now.AddDays(-30).ToString("dd/MM/yyyy");
            txtSrchTDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            Search();
           // BindApplications();
        }

    }
    void BindApplications()
    {
        DataSet ds = new DataSet();
        try
        {
            Sflag = true;
            conn.Open();
            cmd = new SqlCommand("AO_HomeSearchNEW", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Qtype", 22);
            adop = new SqlDataAdapter(cmd);
            adop.Fill(ds);
            conn.Close();
            //Bind Country
            drpSrchSourceCountry.DataSource = ds.Tables[0];
            drpSrchSourceCountry.DataTextField = "Country_Name";
            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
            //Bind Port
            drpPort.DataSource = ds.Tables[1];
            drpPort.DataTextField = "port_name";
            drpPort.DataValueField = "port_id";
            drpPort.DataBind();
            drpPort.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));

            grd_Reject.DataSource = ds.Tables[2];
            grd_Reject.DataBind();

        }
        catch (Exception ex)
        { }
    }
    void Search()
    {
        Sflag = false;
        DataSet ds = new DataSet();
        try
        {
            if (txtSrchFDate.Text == "" || txtSrchFDate.Text == "DD/MM/YYYY")
            {
                FromDate = "01/01/2002";
            }
            else
            {
                FromDate = txtSrchFDate.Text;
            }

            if (txtSrchTDate.Text == "" || txtSrchTDate.Text == "DD/MM/YYYY")
            {
                Todate = "01/01/2050";
            }

            else
            {
                Todate = txtSrchTDate.Text;
            }
            if (drpSrchSourceCountry.SelectedValue.ToString() == "0")
            {
                SourceC = "";
            }
            else
            {
                SourceC = drpSrchSourceCountry.SelectedValue.ToString();
            }
            if (drpPort.SelectedValue.ToString() == "0")
            {
                Port = "";
            }
            else
            {
                Port = drpPort.SelectedValue.ToString();
            }
            if (txtPrdName.Text == "Enter Product")
            {
                FoodName = "";
            }
            else
            {
                //HSCode = "";
                FoodName = txtPrdName.Text.Trim();
            }
            if (txtHSCode.Text.Trim() == "09070XXX")
            {
                HSCode = "";
            }
            else
            {
                //HSCode = "";
                HSCode = txtHSCode.Text.Trim();
            }
            conn.Open();
            cmd = new SqlCommand("AO_HomeSearchNEW", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Qtype", 23);
            cmd.Parameters.AddWithValue("@FromDate",FromDate);
            cmd.Parameters.AddWithValue("@ToDate",Todate);
            cmd.Parameters.AddWithValue("@Port", Port);
            cmd.Parameters.AddWithValue("@Country",SourceC);
            cmd.Parameters.AddWithValue("@Product", FoodName);
            cmd.Parameters.AddWithValue("@HSCODE", HSCode);
     
            adop = new SqlDataAdapter(cmd);
            adop.Fill(ds);
            conn.Close();

            grd_Reject.DataSource = ds;
            grd_Reject.DataBind();

        }
        catch (Exception Ex)
        {
         

        }

       

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["Search"] = "Y";
        Search();
    }
    protected void grd_Reject_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_Reject.PageIndex = e.NewPageIndex;

        if (Sflag == true)
        {
            BindApplications(); 
        }
        else
        {
            Search(); 
        }
    }

    protected void btnViewAll_Click(object sender, EventArgs e)
    {
       // BindApplications();
        txtSrchFDate.Text = DateTime.Now.AddDays(-30).ToString("dd/MM/yyyy");
        txtSrchTDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        Search();
        ResetSearch();
    }

    void ResetSearch()
    {
       
        //txtSrchFDate.Text = "";
        //txtSrchTDate.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        drpPort.SelectedValue = "0";
        txtHSCode.Text = "";
        txtPrdName.Text = "";
        
    }
}