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
using Laboratory;
using System.Data.SqlClient;
using FSSAI_ImportLogin;
public partial class Labs_UpdateProfile : System.Web.UI.Page
{
    string LabID;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        else
        {
            LabID = Session["LabID"].ToString();

            if (!IsPostBack)
            {
                BindDetails();
            }
        }
    }

    void BindDetails()
    {  
        /// <summary>
        /// Purpose                     :This Function is used to Bind the Lab Details fro update the profile.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        DataSet ds = new DataSet();
        LaboratoryClient client = new LaboratoryClient();
        client.Open();
        ds = client.GetProfileDetails(LabID);
        client.Close();

        if (ds.Tables[0].Rows.Count > 0)
        {
            lblName.Text = ds.Tables[0].Rows[0]["LABNAME"].ToString();
            lblEmail.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
            lblAdd.Text = ds.Tables[0].Rows[0]["ADD"].ToString();
            lblcity.Text = ds.Tables[0].Rows[0]["CITY"].ToString();
            lblState.Text = ds.Tables[0].Rows[0]["STATE"].ToString();
            lblPhone.Text = ds.Tables[0].Rows[0]["TelPhone"].ToString();
            lblMobile.Text = ds.Tables[0].Rows[0]["MOBILE"].ToString();
            lblFax.Text = ds.Tables[0].Rows[0]["FAX"].ToString();

            txtEmail.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
            txtAddress.Text = ds.Tables[0].Rows[0]["ADD"].ToString();
            txtPhone.Text = ds.Tables[0].Rows[0]["TelPhone"].ToString();
            txtMobile.Text = ds.Tables[0].Rows[0]["MOBILE"].ToString();
            txtFax.Text = ds.Tables[0].Rows[0]["FAX"].ToString();
        }
    }
    protected void btnPrfUpdate_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     :This Function is used to update the Lab  profile.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        try
        {
            MyProperties MyInputData = new MyProperties();
            LaboratoryClient client = new LaboratoryClient();
            MyInputData.Address = txtAddress.Text.Replace("'", "");
            MyInputData.Email = txtEmail.Text.Replace("'", "");
            if (txtPhone.Text == "N/A")
            {
                txtPhone.Text = "";
            }
            MyInputData.Phone = txtPhone.Text.Replace("'", "");
            if (txtMobile.Text == "N/A")
            {
                txtMobile.Text = "";
            }
            MyInputData.Mobile = txtMobile.Text.Replace("'", "");
            MyInputData.FaxNumber = txtFax.Text.Replace("'", "");
            MyInputData.LabID = LabID;
            client.Open();
            int check = client.UpdateProfile(MyInputData);
            client.Close();

            if (check == 0)
            {
                TR_Error.Visible = true;
                SC_DIV.Visible = false;
                ER_DIV.Visible = true;
                lbl_Error.Text = "Error Occured.";

            }
            else
            {
                ER_DIV.Visible = false;
                TR_Error.Visible = true;
                SC_DIV.Visible = true;
                lbl_Success.Text = "Profile Updated Successfully.";
                BindDetails();
                btnPrfUpdate.Enabled = false;
            }

        }
        catch (Exception Ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred " + Ex.Message.ToString() + "')", true);
        }


    }
    protected void btnResetUpdate_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This Function is used to reset the controls.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        txtEmail.Text = "";
        txtAddress.Text = "";
        txtPhone.Text = "";
        txtMobile.Text = "";
        txtFax.Text = "";
    }
}
