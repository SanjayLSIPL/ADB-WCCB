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

public partial class UserControl_ChangePassword : System.Web.UI.UserControl
{
    string ID, UserType, EncrptPass = "";
    bool chkValid = true;
    private Random random = new Random();

    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERTYPE"] == null)
            {
                Response.Redirect("AOLogin.aspx", false);

            }
            else
            {
               
                ID = Session["USERID"].ToString();
                UserType = Session["USERTYPE"].ToString();
                EncrptPass = Session["PASSWORD"].ToString();
                lbl_LggdIn.Text = Session["FULLNAME"].ToString();
                string type = Session["USERTYPE"].ToString();
                if (type == "FAO")
                { lbl_AccType.Text = "AQCS Authorized Officer's Account"; }
                else if (type == "CHA")
                { lbl_AccType.Text = "Custom House Agent's Account"; }
                else if (type == "IMP")
                { lbl_AccType.Text = "Importer's Account"; }
                else if (type == "INS")
                { lbl_AccType.Text = "AQCS Inspector's Account"; }
                else if (type == "LAB")
                { lbl_AccType.Text = "Laboratory's Account"; }
                else if (type == "CST")
                { lbl_AccType.Text = "Custom Commissioner's Account"; }
                else if (type == "SUP")
                { lbl_AccType.Text = "AQCS Support Specialyst's Account"; }
                else if (type == "HQ")
                { lbl_AccType.Text = "AQCS Head Office Account"; }
                else if (type == "FIPSADMIN")
                { lbl_AccType.Text = "AQCS Head Office Account"; }
            }
        if (!IsPostBack)
        {
            this.Session["CaptchaImageText"] = GenerateRandomCode();
        }


    }
    protected void btnChgPass_Click(object sender, EventArgs e)
    {

        try
        {
            InspectionOfficerClient client = new InspectionOfficerClient();
            CompositeDataTypes1 MyInputData = new CompositeDataTypes1();

            string oldPassword = fssai1.Value.Substring(8, 32);
            string newPassword = fssai2.Value.Substring(8, 32);

            FSSAI_ImportLoginClient clientC = new FSSAI_ImportLoginClient();
            clientC.Open();
            DataSet DS = clientC.GetUserDetailsforchangePassword(ID);
            clientC.Close();

            if (oldPassword != DS.Tables[0].Rows[0]["Password"].ToString())
            {
                TR_Error.Visible = true;
                ER_DIV.Visible = true;
                lbl_Error.Text = "Old Password is Incorrect.";
                chkValid = false;
            }

            else if (txtNewPwd.Text.Trim() != txtConPwd.Text.Trim())
            {
                chkValid = false;
                TR_Error.Visible = true;
                ER_DIV.Visible = true;
                lbl_Error.Text = "New Password and Confirm Password does not Match";
                chkValid = false;
            }
            else if (txt_Captcha.Text == "")
            {
                chkValid = false;
                TR_Error.Visible = true;
                ER_DIV.Visible = true;
                lbl_Error.Text = " Please Enter the  Characters as Shown in Captch Image";


            }
            else if (txt_Captcha.Text.ToString() != this.Session["CaptchaImageText"].ToString().Trim())
            {
                chkValid = false;
                TR_Error.Visible = true;
                ER_DIV.Visible = true;
                lbl_Error.Text = "Invalid Characters, Please Re-Type The Correct Characters as Shown in Captch Image";

            }
            else if (DS.Tables[0].Rows.Count > 0)
            {
                if (DS.Tables[0].Rows[0]["Password"].ToString() == newPassword)
                {
                    chkValid = false;
                    TR_Error.Visible = true;
                    ER_DIV.Visible = true;
                    lbl_Error.Text = "Previously Used Password, Kindly Choose Another One.";
                    chkValid = false;
                }
                if (DS.Tables[0].Rows.Count > 1)
                {
                    if (DS.Tables[0].Rows[0]["Password"].ToString() == newPassword)
                    {
                        chkValid = false;
                        TR_Error.Visible = true;
                        ER_DIV.Visible = true;
                        lbl_Error.Text = "Previously Used Password, Kindly Choose Another One.";
                        chkValid = false;
                    }
                }
                 if (DS.Tables[0].Rows.Count > 2)
                {
                    if (DS.Tables[0].Rows[0]["Password"].ToString() == newPassword)
                    {
                        chkValid = false;
                        TR_Error.Visible = true;
                        ER_DIV.Visible = true;
                        lbl_Error.Text = "Previously Used Password, Kindly Choose Another One.";
                        chkValid = false;
                    }
                }

            }
            

            if (chkValid == true)
            {
                MyInputData.EncptPassword= newPassword+ Password_Rv();
                MyInputData.Password = txtConPwd.Text.Replace("'", "");
                MyInputData.ID = ID;
                MyInputData.UserType = UserType;
                client.Open();
                int i = client.UpdatePassword(MyInputData);
                client.Close();
                chkValid = true;
            }

            if (chkValid == true)
            {
                TR_Error.Visible = true;
                SC_DIV.Visible = true;
                ER_DIV.Visible = false;
                lbl_Success.Text = "Password Has been changed Succesfully.";
                btnChgPass.Enabled = false;
                btnCencel.Visible = false;
                txt_Captcha.Text = "";
                btnReset.Text = "Go to Login";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "InvalidArgs", "alert('Password Has been changed Succesfully.');window.location='../logout.aspx'", true);


            }

        }

        catch (Exception Ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred " + Ex.Message.ToString() + "')", true);
        }
    }

    private string Password_Rv()
    {
        string s = "";
        for (int i = 0; i < 3; i++)
            s = String.Concat(s, this.random.Next(10).ToString());
        return s;

    }
    //bool flag()
    //{
    //    if (txtOldPwd.Text.Trim() != oldPassword)
    //    {
    //        TR_Error.Visible = true;
    //        ER_DIV.Visible = true;
    //        lbl_Error.Text = "Old Password is Incorrect.";
    //        chkValid = false;
    //    }
    //    if (txtNewPwd.Text.Trim() != txtConPwd.Text.Trim())
    //    {
    //        chkValid = false;
    //        TR_Error.Visible = true;
    //        ER_DIV.Visible = true;
    //        lbl_Error.Text = "New Password and Confirm Password does not Match";
    //        chkValid = false;
    //    }

    //    return chkValid;
    //}

    void ChangePassword()
    {
        InspectionOfficerClient client = new InspectionOfficerClient();
        CompositeDataTypes1 MyInputData = new CompositeDataTypes1();

        string oldPassword = fssai1.Value.Substring(8, 32);
        string newPassword = fssai2.Value.Substring(8, 32);

        MyInputData.EncptPassword = newPassword;
        MyInputData.Password = txtConPwd.Text.Replace("'", "");
        MyInputData.ID = ID;
        MyInputData.UserType = UserType;
        client.Open();
        int i = client.UpdatePassword(MyInputData);
        client.Close();
        txt_Captcha.Text = "";
    }

    protected void btnCencel_Click(object sender, EventArgs e)
    {

    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (btnReset.Text == "Reset")
        {
            txtOldPwd.Text = "";
            txtNewPwd.Text = "";
            txtConPwd.Text = "";
            txt_Captcha.Text = "";
        }
        else
        {
            Session["USERTYPE"] = null;
            Response.Redirect("~/Logout.aspx", false);
            
        }
    }

    private string GenerateRandomCode()
    {
        //string s = "";
        //for (int i = 0; i < 6; i++)
        //    s = String.Concat(s, this.random.Next(10).ToString());
        //return s;
        string s = "";
        Random r = new Random();
        int startIndex = r.Next(1, 6);
        int length = r.Next(6, 6);
        s = Guid.NewGuid().ToString().Replace("-", "0").Substring(startIndex, length);
        return s;

    }

}
