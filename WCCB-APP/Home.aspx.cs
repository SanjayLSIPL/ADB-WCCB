using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using FSSAI_Officer;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Text;
using FSSAI_ImportLogin;
using System.Management;
using System.Net.NetworkInformation;
using System.Globalization;
using System.Threading;
using Newtonsoft.Json;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.Web.Script.Serialization;

public partial class Home : System.Web.UI.Page
{
    string PostString = "YES";
    string valSecurityCode = "";
    private Random random = new Random();
    SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["MyConnectionString"].ToString());
    FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
    CommonFunctions CF = new CommonFunctions();
    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            txtUserid.Focus();

            if (!IsPostBack)
            {

                Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));//CSRF
                Response.Cookies.Add(new HttpCookie("__AntiXsrfToken", ""));//CSRF


                if (Session["Message"] != null)
                {
                    LoginFailed.Visible = true;
                }



                ViewState["UN"] = "";
                ViewState["Logcount"] = "0";
                //  tblCatcha.Visible = false;

                valSecurityCode = Password_RandomCode();
                hdnChallengeval.Value = valSecurityCode;
                ViewState["hdnChallengeval"] = valSecurityCode;
            }
            //CSRF
            Form.Attributes["autocomplete"] = "off";
            txtpwd.Attributes["onfocus"] = "$(this).removeAttr('readonly');";//javascript:this.value=\'\'; 
            txtUserid.Attributes["onfocus"] = "" + txtpwd.ClientID + ".value=\'\';";
        }
        catch (Exception ex)
        {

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
    private string Password_RandomCode()
    {
        string s = "";
        for (int i = 0; i < 8; i++)
        {
            s = String.Concat(s, this.random.Next(10).ToString());
        }
        return s;

    }
    protected void RegisterLinkButton_Click(object sender, EventArgs e)
    {
        URLRandomNumber randomnumber = new URLRandomNumber();
        Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
        Response.Redirect("CHA/Registration.aspx");
    }


    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        URLRandomNumber randomnumber = new URLRandomNumber();
        Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
        Response.Redirect("Importer/ImpReg.aspx");
    }

    protected void LoginButton_Click(object sender, EventArgs e)
    {
        FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (Session["LogSuccess"] == null)
            {
                LoginFailed.Visible = false;
                bool ServerValidation = false;

                Regex reg = new Regex("[^a-zA-Z0-9]");
                // txtpwd.Text = "bf67bfac29468572782f168de89e42a8";
                if ((!reg.IsMatch(txtUserid.Text)) && (!reg.IsMatch(txtpwd.Text)))
                {
                    ServerValidation = true;
                }

                if (int.Parse(wrongCount.Value) >= 0)
                {
                    if (txtCaptcha.Text.ToString() == this.Session["CaptchaImageText"].ToString())
                    {
                        PostString = "YES";
                    }
                    else
                    {
                        PostString = "NO";
                    }
                }
                else
                {
                    PostString = "YES";
                }

                if (PostString == "YES")
                {

                    client.Open();
                    //DataSet ds = client.ValidateUser(txtUserid.Text, txtpwd.Text);
                    string password = fssai.Value.Substring(8, 32).ToString() + Password_Rv();

                    DataSet ds = client.ValidateUser(txtUserid.Text.Trim(), password);
                    client.Close();

                    string randamstring = fssai.Value.Substring(0, 8).ToString();

                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        // security audit
                        string ChkPwd = fssai.Value.Substring(8, 32).ToString();
                        //ViewState["hdnChallengeval"] //txtpwd.Text
                        if (string.Concat(ChkPwd, randamstring) == string.Concat(ds.Tables[0].Rows[0]["Password"].ToString(), ViewState["hdnChallengeval"].ToString()))
                        {


                            string LoginAs = ds.Tables[0].Rows[0]["UserType"].ToString();
                            string UniqueID = ds.Tables[0].Rows[0]["ID"].ToString();
                            client = new FSSAI_ImportLoginClient();
                            client.Open();
                            URLRandomNumber randomnumber = new URLRandomNumber();
                            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
                            DataSet ds1 = client.BindUser(LoginAs, UniqueID);
                            DataSet ds2 = client.BindSuperAdmin(LoginAs, UniqueID);

                            Session["Time"] = System.DateTime.Now.ToString();
                            Session["IP"] = Context.Request.ServerVariables["REMOTE_ADDR"];
                            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                            string mac = string.Empty; ;
                            foreach (NetworkInterface adapter in nics)
                            {
                                IPInterfaceProperties properties = adapter.GetIPProperties();
                                mac += adapter.GetPhysicalAddress().ToString();
                            }
                            int a = client.IPtrack(txtUserid.Text, Session["Time"].ToString(), Session["IP"].ToString(), "Y", mac);
                            Session["LogSuccess"] = "Y";

                            client.Close();
                            if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "FAO")
                            {

                                Session["USERTYPE"] = "FAO";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["PortID"] = ds1.Tables[0].Rows[0]["PortID"].ToString();
                                Session["AOID"] = ds1.Tables[0].Rows[0]["AOID"].ToString();
                                Session["AO_Name"] = ds1.Tables[0].Rows[0]["AO_Name"].ToString();
                                Session["port_name"] = ds1.Tables[0].Rows[0]["port_name"].ToString();
                                Session["UNIQUEID"] = Session["AOID"];
                                Response.Redirect("AO/MyHome.aspx", false);
                            }
                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "CHA")
                            {

                                Session["USERTYPE"] = "CHA";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["CHAEmail"] = ds1.Tables[0].Rows[0]["Email"].ToString();
                                Session["PortID"] = ds1.Tables[0].Rows[0]["PortID"].ToString();
                                Session["LicenseNo"] = ds1.Tables[0].Rows[0]["CHA_LicenceNo"].ToString();
                                Session["UNIQUEID"] = Session["LicenseNo"];
                                Session["Mobile"] = ds1.Tables[0].Rows[0]["Mobile"].ToString();
                                Response.Redirect("CHA/ChaHome.aspx", false);
                            }
                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "INS")
                            {

                                Session["USERTYPE"] = "INS";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["AO_Officer"] = ds1.Tables[0].Rows[0]["AO_Officer"].ToString();
                                Session["InspOfficerID"] = ds1.Tables[0].Rows[0]["InspOfficerID"].ToString();
                                Session["UNIQUEID"] = Session["InspOfficerID"];
                                Session["InsCity"] = ds1.Tables[0].Rows[0]["City"].ToString();
                                Session["PortID"] = ds1.Tables[0].Rows[0]["Portid"].ToString();

                                Response.Redirect("INS/INSPHome.aspx", false);
                            }
                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "IMP")
                            {

                                Session["USERTYPE"] = "IMP";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["IMPEmail"] = ds1.Tables[0].Rows[0]["Email"].ToString();
                                Session["IMPMobile"] = ds1.Tables[0].Rows[0]["Mobile"].ToString();
                                Session["IECode"] = ds1.Tables[0].Rows[0]["IECode"].ToString();
                                Session["UNIQUEID"] = Session["IECode"];

                                Response.Redirect("Importer/Imp_Home.aspx", false);
                            }
                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "LAB")
                            {

                                Session["USERTYPE"] = "LAB";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["LabID"] = ds1.Tables[0].Rows[0]["ID"].ToString();
                                Session["UNIQUEID"] = Session["LabID"];

                                Response.Redirect("Labs/LabHomeNew.aspx", false);
                            }
                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "ADM")
                            {

                                Session["USERTYPE"] = "ADM";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["UNIQUEID"] = UniqueID;

                                Response.Redirect("Admin/Home.aspx", false);
                            }
                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && (LoginAs == "RADM" || LoginAs == "RADM1"))
                            {

                                Session["USERTYPE"] = "RADM";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["UNIQUEID"] = UniqueID;

                                Response.Redirect("Admin/Home.aspx", false);
                            }
                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "CST")
                            {

                                Session["USERTYPE"] = "CST";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["Port"] = ds1.Tables[0].Rows[0]["Port"].ToString();
                                Session["UNIQUEID"] = UniqueID;

                                //Response.Redirect("CUSTOMS/CustomsHome.aspx");
                                Response.Redirect("CUSTOMS/Search.aspx", false);
                            }
                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "SUP")
                            {

                                Session["USERTYPE"] = "SUP";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["UNIQUEID"] = UniqueID;

                                Response.Redirect("Support/Support.aspx", false);
                            }

                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "SADM")
                            {
                                Session["USERTYPE"] = "SADM";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["UNIQUEID"] = UniqueID;

                                //Response.Redirect("Admin/FSSAIForum.aspx");
                                Response.Redirect("Admin/Home.aspx");
                            }

                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "HQ")
                            {
                                Session["USERTYPE"] = "HQ";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["UNIQUEID"] = UniqueID;

                                //Response.Redirect("Admin/FSSAIForum.aspx");
                                Response.Redirect("HQ/ConsignmentDetails.aspx", false);
                            }

                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "ACC")
                            {

                                Session["USERTYPE"] = "ACC";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                //Session["PortID"] = ds1.Tables[0].Rows[0]["PortID"].ToString();
                                //Session["AOID"] = ds1.Tables[0].Rows[0]["AOID"].ToString();
                                //Session["AO_Name"] = ds1.Tables[0].Rows[0]["AO_Name"].ToString();
                                //Session["port_name"] = ds1.Tables[0].Rows[0]["port_name"].ToString();
                                //Session["UNIQUEID"] = Session["AOID"];
                                Response.Redirect("AO/PaymentRefund.aspx", false);

                            }

                            else if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "FIPSADMIN")
                            {

                                Session["USERTYPE"] = "FIPSADMIN";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                //Session["PortID"] = ds1.Tables[0].Rows[0]["PortID"].ToString();
                                //Session["AOID"] = ds1.Tables[0].Rows[0]["AOID"].ToString();
                                //Session["AO_Name"] = ds1.Tables[0].Rows[0]["AO_Name"].ToString();
                                //Session["port_name"] = ds1.Tables[0].Rows[0]["port_name"].ToString();
                                //Session["UNIQUEID"] = Session["AOID"];
                                Response.Redirect("Admin/FIPS_AdminDashboard.aspx", false);

                            }

                            else if (ds2.Tables.Count > 0 && ds2.Tables[0].Rows.Count > 0 && LoginAs == "BHQ")
                            {

                                Session["USERTYPE"] = "BHQ";
                                Session["USERID"] = txtUserid.Text.Trim().ToString();
                                Session["USERNAME"] = txtUserid.Text.ToString();
                                Session["PASSWORD"] = txtpwd.Text.ToString();
                                Session["FULLNAME"] = ds2.Tables[0].Rows[0]["fullname"].ToString();
                                Session["SuperAdminID"] = ds2.Tables[0].Rows[0]["SuperAdminID"].ToString();
                                // Session["SAName"] = ds2.Tables[0].Rows[0]["SA_Name"].ToString();
                                //Session["UNIQUEID"] = Session["SuperAdminID"];
                                Response.Redirect("AO/BHQ_Dashboard.aspx", false);

                            }

                        }
                        else
                        {

                            client = new FSSAI_ImportLoginClient();
                            client.Open();
                            Session["Time"] = System.DateTime.Now.ToString();
                            Session["IP"] = Context.Request.ServerVariables["REMOTE_ADDR"];
                            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                            string mac1 = string.Empty;
                            foreach (NetworkInterface adapter in nics)
                            {
                                IPInterfaceProperties properties = adapter.GetIPProperties();
                                mac1 += adapter.GetPhysicalAddress().ToString();
                            }

                            int a = client.IPtrack(txtUserid.Text.Trim(), Session["Time"].ToString(), Session["IP"].ToString(), "N", mac1);
                            client.Close();
                            txtCaptcha.Text = "";
                            LoginFailed.Visible = true;
                            //txtUserid.Text = "";
                        }

                    }

                    else
                    {
                        if (ViewState["UN"].ToString() == txtUserid.Text.ToString())
                        {
                            ViewState["Logcount"] = int.Parse(ViewState["Logcount"].ToString()) + 1;
                        }
                        else
                        {
                            ViewState["Logcount"] = "0";
                        }
                        ViewState["UN"] = txtUserid.Text.Replace("'", "");
                        wrongCount.Value = ViewState["Logcount"].ToString();
                        if (int.Parse(ViewState["Logcount"].ToString()) >= 2)
                        {
                            // call captcha images code
                            tblCatcha.Visible = true;
                            this.Session["CaptchaImageText"] = GenerateRandomCode();

                        }
                        client = new FSSAI_ImportLoginClient();
                        client.Open();
                        Session["Time"] = System.DateTime.Now.ToString();
                        Session["IP"] = Context.Request.ServerVariables["REMOTE_ADDR"];
                        NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                        string mac1 = string.Empty;
                        foreach (NetworkInterface adapter in nics)
                        {
                            IPInterfaceProperties properties = adapter.GetIPProperties();
                            mac1 += adapter.GetPhysicalAddress().ToString();
                        }

                        int a = client.IPtrack(txtUserid.Text.Trim(), Session["Time"].ToString(), Session["IP"].ToString(), "N", mac1);
                        client.Close();
                        txtCaptcha.Text = "";
                        LoginFailed.Visible = true;
                        txtUserid.Text = "";
                        valSecurityCode = Password_RandomCode();
                        hdnChallengeval.Value = valSecurityCode;
                        ViewState["hdnChallengeval"] = valSecurityCode;
                    }

                }
                else
                {
                    valSecurityCode = Password_RandomCode();
                    hdnChallengeval.Value = valSecurityCode;
                    ViewState["hdnChallengeval"] = valSecurityCode;

                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "InvalidArgs", "alert('Invalid Characters! Kindly enter the characters displayed on Image.');", true);

                    // this.Session["CaptchaImageText"] = GenerateRandomCode();
                    txtCaptcha.Text = "";
                }   
            }
            else
            {
                valSecurityCode = Password_RandomCode();
                hdnChallengeval.Value = valSecurityCode;
                ViewState["hdnChallengeval"] = valSecurityCode;
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "InvalidArgs", "alert('Please close all tabs in your browser and try again.');", true);
            }
        }

        catch (NullReferenceException)
        {
            Response.Redirect("Home.aspx");
        }
        catch (Exception Ex)
        {
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = "LGN";//Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();
            Response.Write(Ex.Message);
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        URLRandomNumber randomnumber = new URLRandomNumber();
        Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
        Response.Redirect("ForgotPassword.aspx");
    }

    private string Password_Rv()
    {
        string s = "";
        for (int i = 0; i < 3; i++)
            s = String.Concat(s, this.random.Next(10).ToString());
        return s;

    }



    public class RetrnModel
    {
        public string iecCode { get; set; }
        public string statusCode { get; set; }
        public string access_token { get; set; }
    }
    public class ParamModel
    {
        public string icegateId { get; set; }
        public string password { get; set; }
    }

    protected void IceLoginButton_Click(object sender, EventArgs e)
    {

        DataTable dt = new DataTable();

        try
        {
            if (Session["LogSuccess"] == null)
            {
                IceLoginFailed.Visible = false;
                bool ServerValidation = false;

                Regex reg = new Regex("[^a-zA-Z0-9]");
                if ((!reg.IsMatch(txtIceUser.Text)) && (!reg.IsMatch(txtIcePass.Text)))
                {
                    ServerValidation = true;
                }

                if (int.Parse(IcewrongCount.Value) >= 0)
                {
                    if (txtIceCaptcha.Text.ToString() == this.Session["CaptchaImageText"].ToString())
                    {
                        PostString = "YES";
                    }
                    else
                    {
                        PostString = "NO";
                    }
                }
                else
                {
                    PostString = "YES";
                }

                if (PostString == "YES")
                {
                    //---------------------------------------------------------

                    string AuthKey = "Basic " + "a0NkdThQS3kycUNudTFWdXBJTHNqSkJnamF3YTpWaXhCSlpYdkRzbFg4TXgwdzl6RExKZXA1RUVh";
                    string GenToken = string.Empty;
                    string AutUserResult = string.Empty;
                    string IECODE = string.Empty;
                    System.Net.ServicePointManager.ServerCertificateValidationCallback += (s, cert, chain, sslPolicyErrors) => true;
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    try
                    {
                        //Generate Token----------------Through request.AddParameter
                        var valuesT = new NameValueCollection();
                        valuesT["grant_type"] = "password";
                        valuesT["username"] = "sso_aqcs";
                        valuesT["password"] = "aqcs_2024!";

                        using (WebClient webClientT = new WebClient())
                        {
                            //webClientT.BaseAddress = "https://121.241.246.239:443/";
                            webClientT.BaseAddress = "https://cisapi.icegate.gov.in/";
                            var urlT = "token";
                            webClientT.Headers.Add("user-agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705;)");
                            webClientT.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
                            webClientT.Headers.Add("Authorization", AuthKey);
                            var responseT = webClientT.UploadValues(urlT, valuesT);
                            var responseStringT = Encoding.Default.GetString(responseT);

                            var serializerT = new JavaScriptSerializer();
                            RetrnModel msgObjectT = serializerT.Deserialize<RetrnModel>(responseStringT);
                            GenToken = msgObjectT.access_token;
                            GenToken = "Bearer " + GenToken;
                        }
                        //Authanticate User----------------------Through body Parameter
                        ParamModel info = new ParamModel();
                        info.icegateId = txtIceUser.Text.Trim();
                        //info.password = txtIcePass.Text.Trim();
                        string originalString = txtIcePass.Text.Trim();
                        //byte[] originalBytes = Encoding.UTF8.GetBytes(originalString);
                        //string encodedString = Convert.ToBase64String(originalBytes);
                        string encodedString = Encryp_Decryp.Encrypt(originalString, "PQMS@ICEGATE-135790");
                        //string encodedString = "";
                        info.password = encodedString;
                        using (WebClient webClient = new WebClient())
                        {
                            webClient.BaseAddress = "https://cisapi.icegate.gov.in/"; //"https://121.241.246.239:443/";
                            var url = "singleSignOn/1.0/authenticateUser";
                            webClient.Headers.Add("user-agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705;)");
                            webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
                            webClient.Headers.Add("Authorization", GenToken);

                            string data = JsonConvert.SerializeObject(info);
                            var response = webClient.UploadString(url, data);

                            var serializer = new JavaScriptSerializer();
                            RetrnModel msgObject = serializer.Deserialize<RetrnModel>(response);
                            AutUserResult = msgObject.statusCode;
                            IECODE = msgObject.iecCode;
                        }
                    }
                    catch (Exception Ex)
                    {
                        string PageName = System.IO.Path.GetFileName(Request.Path);
                        string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
                        string ssn = "Ice";
                        LGN.Open();
                        int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
                        LGN.Close();

                    }
                    finally
                    {
                        CF.WCFProxyHandlingContracts(ref LGN);
                    }
                    //IECODE= "0203004922";
                    //AutUserResult = "1";
                    //----------------------------------------------------------
                    if (AutUserResult == "1")
                    {
                        // Validate User from Database
                        dt = ValidateUsers(IECODE);
                        if (dt.Rows.Count > 0)
                        {

                            string LoginAs = dt.Rows[0]["UserType"].ToString();
                            string UniqueID = dt.Rows[0]["ID"].ToString();
                            client = new FSSAI_ImportLoginClient();
                            client.Open();
                            URLRandomNumber randomnumber = new URLRandomNumber();
                            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
                            DataSet ds1 = client.BindUser(LoginAs, UniqueID);

                            Session["Time"] = System.DateTime.Now.ToString();
                            Session["IP"] = Context.Request.ServerVariables["REMOTE_ADDR"];
                            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                            string mac = string.Empty; ;
                            foreach (NetworkInterface adapter in nics)
                            {
                                IPInterfaceProperties properties = adapter.GetIPProperties();
                                mac += adapter.GetPhysicalAddress().ToString();
                            }
                            int a = client.IPtrack(txtIceUser.Text, Session["Time"].ToString(), Session["IP"].ToString(), "I", mac);//Success Login
                            Session["LogSuccess"] = "Y";

                            client.Close();



                            if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "IMP")
                            {

                                Session["USERTYPE"] = "IMP";
                                Session["USERID"] = IECODE;//txtIceUser.Text.Trim().ToString();
                                Session["USERNAME"] = IECODE;//txtIceUser.Text.ToString();
                                Session["PASSWORD"] = txtIcePass.Text.ToString();
                                Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                Session["IMPEmail"] = ds1.Tables[0].Rows[0]["Email"].ToString();
                                Session["IMPMobile"] = ds1.Tables[0].Rows[0]["Mobile"].ToString();
                                Session["IECode"] = ds1.Tables[0].Rows[0]["IECode"].ToString();
                                Session["UNIQUEID"] = Session["IECode"];
                                Session["PassportFlag"] = ds1.Tables[0].Rows[0]["PassportFlag"].ToString();

                                Response.Redirect("Importer/Imp_Home.aspx", false);
                            }


                        }
                        else
                        {

                            client = new FSSAI_ImportLoginClient();
                            client.Open();
                            Session["Time"] = System.DateTime.Now.ToString();
                            Session["IP"] = Context.Request.ServerVariables["REMOTE_ADDR"];
                            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                            string mac1 = string.Empty;
                            foreach (NetworkInterface adapter in nics)
                            {
                                IPInterfaceProperties properties = adapter.GetIPProperties();
                                mac1 += adapter.GetPhysicalAddress().ToString();
                            }

                            int a = client.IPtrack(txtIceUser.Text.Trim(), Session["Time"].ToString(), Session["IP"].ToString(), "F", mac1);//Failure
                            client.Close();
                            txtIceCaptcha.Text = "";
                            //IceLoginFailed.Visible = true;
							URLRandomNumber randomnumber = new URLRandomNumber();
                            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
                            Response.Redirect("Importer/ImpReg.aspx");

                        }

                    }
                    else
                    {
                        if (ViewState["UN"].ToString() == txtIceUser.Text.ToString())
                        {
                            ViewState["Logcount"] = int.Parse(ViewState["Logcount"].ToString()) + 1;
                        }
                        else
                        {
                            ViewState["Logcount"] = "0";
                        }
                        ViewState["UN"] = txtIceUser.Text.Replace("'", "");
                        wrongCount.Value = ViewState["Logcount"].ToString();
                        if (int.Parse(ViewState["Logcount"].ToString()) >= 2)
                        {
                            // call captcha images code
                            tblIceCatcha.Visible = true;

                        }
                        client = new FSSAI_ImportLoginClient();
                        client.Open();
                        Session["Time"] = System.DateTime.Now.ToString();
                        Session["IP"] = Context.Request.ServerVariables["REMOTE_ADDR"];
                        NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                        string mac1 = string.Empty;
                        foreach (NetworkInterface adapter in nics)
                        {
                            IPInterfaceProperties properties = adapter.GetIPProperties();
                            mac1 += adapter.GetPhysicalAddress().ToString();
                        }

                        int a = client.IPtrack(txtIceUser.Text.Trim(), Session["Time"].ToString(), Session["IP"].ToString(), "F", mac1);//Failure
                        client.Close();
                        txtIceCaptcha.Text = "";
                        IceLoginFailed.Visible = true;

                        valSecurityCode = Password_RandomCode();
                        hdnChallengeval.Value = valSecurityCode;
                        ViewState["hdnChallengeval"] = valSecurityCode;
                    }

                }
                else
                {
                    valSecurityCode = Password_RandomCode();
                    hdnChallengeval.Value = valSecurityCode;
                    ViewState["hdnChallengeval"] = valSecurityCode;

                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "InvalidArgs", "alert('Invalid Characters! Kindly enter the characters displayed on Image.');", true);

                    txtIceCaptcha.Text = "";
                }
            }
            else
            {
                valSecurityCode = Password_RandomCode();
                hdnChallengeval.Value = valSecurityCode;
                ViewState["hdnChallengeval"] = valSecurityCode;
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "InvalidArgs", "alert('Please close all tabs in your browser and try again.');", true);
            }
        }

        catch (NullReferenceException)
        {
            Response.Redirect("Home.aspx");
        }
        catch (Exception Ex)
        {
            Response.Write(Ex.Message);
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }

    public DataTable ValidateUsers(string user)
    {
        //CommonFunctions CF = new CommonFunctions();
        //FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
		DataTable dt = new DataTable();
        try
        {
            SqlCommand cmd = new SqlCommand("WCCB_API", con);
            cmd.CommandType = CommandType.StoredProcedure;
            int qtype = 1;
            cmd.Parameters.AddWithValue("@Condition", qtype.ToString());
            cmd.Parameters.AddWithValue("@IEC", user);
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            adp.Fill(ds);
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = "Ice";
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
		 if (ds.Tables.Count > 0) { return ds.Tables[0]; }
        else { return dt; }
        //return ds.Tables[0];
    }

    protected void BtnSwitchIcegate_Click(object sender, EventArgs e)
    {
        divICEGATE.Visible = true;
        divWCCB.Visible = false;
        divSwitchWCCB.Visible = true;
        divSwitchIcegate.Visible = false;

    }

    protected void BtnSwitchWCCB_Click(object sender, EventArgs e)
    {
        divICEGATE.Visible = false;
        divWCCB.Visible = true;
        divSwitchWCCB.Visible = false;
        divSwitchIcegate.Visible = true;
    }
    //To Icegate Password encryption/Decryption used Encryp_Decryp.cs



}