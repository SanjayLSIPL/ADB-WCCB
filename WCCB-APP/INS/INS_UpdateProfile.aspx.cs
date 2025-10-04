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
using InspectionOfficer;
using FSSAI_ImportLogin;

public partial class INS_INS_UpdateProfile : System.Web.UI.Page
{
    string InsOffID, InsCity;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        InsOffID = Session["InspOfficerID"].ToString();
        InsCity = Session["InsCity"].ToString();

        if (!IsPostBack)
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
            URLRandomNumber randomnumber = new URLRandomNumber();
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            BindDetails(InsOffID, InsCity);
        }
        
    }

    void BindDetails(string InsID, string InsCity)
    {
        /// <summary>
        /// Purpose                     : To get List of Application(s) Sent For Payment.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        DataSet ds;
        InspectionOfficerClient client = new InspectionOfficerClient();
        client.Open();
        ds = client.BindProfileDetailsForUpdate(InsID, InsCity);
        client.Close();
        if (ds.Tables[0].Rows.Count > 0)
        {
            lblName.Text = ds.Tables[0].Rows[0]["NAME"].ToString();
            lblDesig.Text = ds.Tables[0].Rows[0]["DES"].ToString();
            lblCity.Text = ds.Tables[0].Rows[0]["CITY"].ToString();
            lblState.Text = ds.Tables[0].Rows[0]["STATE"].ToString();
            lblEmail.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
            lblPhone.Text = ds.Tables[0].Rows[0]["PHONE"].ToString();
            lblMobile.Text = ds.Tables[0].Rows[0]["MOBILE"].ToString();

            txtEmail.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
            txtMobile.Text = ds.Tables[0].Rows[0]["MOBILE"].ToString();
            txtPhone.Text = ds.Tables[0].Rows[0]["PHONE"].ToString();
        }
    }

    protected void btnPrfUpdate_Click(object sender, EventArgs e)
    {
        int Return = 0;
        InspectionOfficerClient client = new InspectionOfficerClient();
        CompositeDataTypes1 Mydatatype = new CompositeDataTypes1();
        Mydatatype.Email = txtEmail.Text;
        Mydatatype.Phone = txtPhone.Text;
        Mydatatype.Mobile = txtMobile.Text;
        Mydatatype.InspOfficerID = InsOffID;
        Mydatatype.City = InsCity;
        client.Open();
        Return = client.UpdateProfile(Mydatatype);
        client.Close();
        if (Return != 0)
        {
            TR_Error.Visible = true;
            SC_DIV.Visible = true;
            lbl_Success.Text = "Profile Updated Successfully!";
            BindDetails(InsOffID, InsCity);
            btnPrfUpdate.Enabled = false;
        }
        else
        {

            TR_Error.Visible = true;
            SC_DIV.Visible = false;
            ER_DIV.Visible = true;
            lbl_Error.Text = "Error Occured.";

        }

    }

    protected void btnResetUpdate_Click(object sender, EventArgs e)
    {
        txtEmail.Text = "";
        txtMobile.Text = "";
        txtPhone.Text = "";
    }




}
