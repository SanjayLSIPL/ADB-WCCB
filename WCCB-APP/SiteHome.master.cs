using AO_HomeSearch;
using CHA;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using System;
using System.Linq;
using System.Web;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SiteHome : System.Web.UI.MasterPage
{
    private Random random = new Random();
    protected dynamic sessionVar;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));//CSRF
            Response.Cookies.Add(new HttpCookie("__AntiXsrfToken", ""));//CSRF
            ViewState["UN"] = "";
            ViewState["Logcount"] = "YES";
        }
        BindHomedetails();
    }
    protected void btnshow_Click(object sender, EventArgs e)
    {
       // Modalpopupextender1.Show();
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
       // Modalpopupextender1.Hide();
    }

    void BindHomedetails()
    {
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindHomePageDetails();
            if (ds.Tables.Count > 0)
            {
                lblExport.InnerText = ds.Tables[0].Rows[0][0].ToString();
                lblImport.InnerText = ds.Tables[1].Rows[0][0].ToString();
                lblOther.InnerText = ds.Tables[2].Rows[0][0].ToString();
                lblCertification.InnerText = ds.Tables[3].Rows[0][0].ToString();
            }
            client.Close();
        }

        catch (Exception Ex)
        {

        }
        finally
        {

        }

    }

    private string GenerateRandomCode()
    {
        string s = "";
        for (int i = 0; i < 6; i++)
            s = String.Concat(s, this.random.Next(10).ToString());
        return s;
    }



    ////protected void btnSubmit_Click(object sender, EventArgs e)
    ////{

    ////    if (txt_Captcha.Text == "")
    ////    {
    ////        ER_DIV.Visible = true;
    ////        lbl_Error.Text = " Please Enter the  Characters as Shown in Captch Image";
    ////    }
    ////    else if (txt_Captcha.Text.ToString() != this.Session["CaptchaImageText"].ToString().Trim())
    ////    {
    ////        ER_DIV.Visible = true;
    ////        lbl_Error.Text = "Invalid Characters, Please Re-Type The Correct Characters as Shown in Captch Image";
    ////    }
    ////    else
    ////    {
    ////        if (ViewState["Logcount"].ToString() == "YES")
    ////        {
    ////            Success_Div.Visible = true;
    ////            lbl_Success.Text = "Your message has been sent. Thank you!";
    ////            lbl_Success.ForeColor = System.Drawing.Color.Gray;
    ////            txt_Captcha.Text = "";
    ////            btnSubmit.Enabled = false;
    ////        }
    ////    }
    ////}
}
