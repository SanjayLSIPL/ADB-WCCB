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

public partial class Login : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx");
        txt_UserName.Focus();
        if (!IsPostBack)
        {
            LoginFailed.Visible = false;
        }
    }
    protected void LoginButton_Click(object sender, EventArgs e)
    {

        string Utype = string.Empty;
        if (txt_Password.Text == "ao" && txt_UserName.Text == "ao")
        {
            Session["USERTYPE"] = "FAO";
            Utype = Session["USERTYPE"].ToString();
            Session["PortID"] = "609";
            LoginFailed.Visible = false;
            Session["AOID"] = "AO000008";
            Response.Redirect("AO/MyHome.aspx");
        }
        else if (txt_Password.Text == "cha" && txt_UserName.Text == "cha")
        {
            Session["USERTYPE"] = "CHA";
            Utype = Session["USERTYPE"].ToString();
            Session["Mobile"] = "9716579620";
            Session["CHAEmail"] = "saurabh.lsipl@gmail.com";
            Session["LicenseNo"] = "AAGFA0315CCH003";
            Session["USERNAME"] = "AAGFA0315CCH003";
            Session["USERID"] = "AAGFA0315CCH003";
            //Session["USERID"] = "AAACL1251FCH001";
            //AAGFA0315CCH003
            //Session["USERID"] = "AAGCS2827JCH002"AABCR2819NCH001;
            LoginFailed.Visible = false;
            Response.Redirect("CHA/ChaHome.aspx");
        }

        else if (txt_Password.Text == "imp" && txt_UserName.Text == "imp")
        {
            Session["USERTYPE"] = "IMP";
            Utype = Session["USERTYPE"].ToString();
            Session["IMPEmail"] = "saurabh.lsipl@gmail.com";
            Session["IECODE"] = "0503057525";
            Session["USERNAME"] = "0503057525";
            Session["USERID"] = "0503057525";
            LoginFailed.Visible = false;
            Response.Redirect("Importer/Imp_Home.aspx");
        }
        else if (txt_Password.Text == "lab" && txt_UserName.Text == "lab")
        {
            Session["USERTYPE"] = "LAB";
            Utype = Session["USERTYPE"].ToString();
            Session["LabID"] = "LAB000004";
            Session["UID"] = "LAB000004";
            Session["USERNAME"] = "envirocare";
            Session["Password"] = "b073654d39832b4a3f59e6828e410b54";
            LoginFailed.Visible = false;

            //Response.Redirect("Labs/LabHomeAll.aspx");
            Response.Redirect("Labs/LabHomeNew.aspx");
        }
        else if (txt_Password.Text == "cst" && txt_UserName.Text == "cst")
        {
            Session["USERTYPE"] = "CST";
            Utype = Session["USERTYPE"].ToString();
            Session["OfficerID"] = "C0001";
            Session["Port"] = "609";
            Session["USERNAME"] = txt_UserName.Text;
            Session["USERID"] = txt_UserName.Text;

            LoginFailed.Visible = false;
            Response.Redirect("CUSTOMS/CustomsHome.aspx");
        }
        else if (txt_Password.Text == "ins" && txt_UserName.Text == "ins")
        {
            Session["USERTYPE"] = "INS";
            Utype = Session["USERTYPE"].ToString();
            Session["UID"] = "IN000018";
            Session["InspOfficerID"] = "IN000018";
            Session["InsCity"] = "Mumbai-JNPT";
            Session["USERNAME"] = "gurunath";
            Session["FULLNAME"] = "Mr. Gurunath Sathe";
            Session["Password"] = "cec7bcd08b7938598b8afaa19fafd57a";
            LoginFailed.Visible = false;
            //Response.Redirect("INS/InspectionOffHome.aspx");
            Response.Redirect("INS/INSPHome.aspx");
        }
        else
        {
            LoginFailed.Visible = true;
            //Response.Redirect("Importer/ImpReg.aspx");

        }

    }

    protected void RegisterLinkButton_Click(object sender, EventArgs e)
    {
        Response.Redirect("CHA/Registration.aspx");
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("Importer/ImpReg.aspx");
    }
    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        Response.Redirect("PasswordRecovery.aspx");
    }
}
