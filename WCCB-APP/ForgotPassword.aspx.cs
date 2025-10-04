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
using FSSAI_ImportLogin;

public partial class ForgotPassword : System.Web.UI.Page
{
    private Random random = new Random();
    protected void Page_Load(object sender, EventArgs e)
    {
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
            BindSecurityQuestion();
            this.Session["CaptchaImageText"] = GenerateRandomCode();
        }
    }

    void BindSecurityQuestion()
    {
        FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            DataSet ds = client.BindQuestion();
            client.Close();
            drpQuestion.DataTextField = "Question";
            drpQuestion.DataValueField = "Question";
            drpQuestion.DataSource = ds;
            drpQuestion.DataBind();
            drpQuestion.Items.Insert(0, new ListItem("-Select your security question-", "0"));
        }
        catch (Exception Ex)
        {
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    protected void btnValidate_Click(object sender, EventArgs e)
    {
        if (ValidateForm() == true)
        {
            if (ValidateQuestion() == true)
            {
                lblUserID.Text = txtUserName.Text;
                tblSecDetails.Visible = false;
                tblNewPass.Visible = true;
            }
            else
            {
                txt_Captcha.Text = "";
                lblMsg.Text = "Invalid Account Information.";
                this.Session["CaptchaImageText"] = GenerateRandomCode();
            }
        }
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {

        Response.Redirect("Home.aspx");
    }
    protected void btn_Cancel1_Click(object sender, EventArgs e)
    {

        Response.Redirect("Home.aspx");
    }
    bool ValidateQuestion()
    {
        FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        bool IsUserInfoValid = false;
        try
        {

            client.Open();
            IsUserInfoValid = client.ValidateSecurityQuestion(txtUserName.Text, drpQuestion.SelectedValue, txtAnswer.Text);
            client.Close();
        }
        catch (Exception Ex)
        {
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


        return IsUserInfoValid;
    }
    protected void btnChagePassword_Click(object sender, EventArgs e)
    {
        FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        //int j = 0;
        // j = fssai.Value.Length - 16;
        // string Password = fssai.Value.Substring(8, j);
        //Password = Password + Password_Rv();

        string Password = fssai.Value.Substring(8, 32).ToString() + Password_Rv();

        try
        {

            if (txtNewPass.Text.Length < 6)
            {
                lblMsg1.Text = "Password should have atleast six character";
            }
            else
            {

                client.Open();
                //string Password = txtNewPass.ToString();
                client.UpdateUserPassword(txtUserName.Text, Password, txtNewPass.Text);
                //client.UpdateUserPassword(txtUserName.Text, txtNewPass.Text);
                client.Close();
                tblNewPass.Visible = false;
                tblMsg.Visible = true;
            }
        }
        catch (Exception Ex)
        {
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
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

    private string Password_Rv()
    {
        string s = "";
        for (int i = 0; i < 3; i++)
            s = String.Concat(s, this.random.Next(10).ToString());
        return s;
    }

    bool ValidateForm()
    {
        bool flag = true;

        if (txt_Captcha.Text == "")
        {
            flag = false;
            lblMsg.Text = " Please Enter the  Characters as Shown in Captch Image";
            this.Session["CaptchaImageText"] = GenerateRandomCode();
            txt_Captcha.Text = "";
            return flag;

        }
        if (txt_Captcha.Text.ToString() != this.Session["CaptchaImageText"].ToString().Trim())
        {
            flag = false;
            lblMsg.Text = "Invalid Characters, Please Re-Type The Correct Characters as Shown in Captch Image";
            this.Session["CaptchaImageText"] = GenerateRandomCode();
            txt_Captcha.Text = "";

        }
        return flag;
    }
}
