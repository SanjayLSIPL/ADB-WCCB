using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Net.Mail;
using System.IO;
using System.Web.Script.Serialization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using System.Data.SqlClient;
using FSSAI_ImportLogin;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Collections.Specialized;

public partial class IcegateLogin : System.Web.UI.Page
{
   
    string RequestID = string.Empty;
    string IECode = string.Empty;
    string ICEGATEID = string.Empty;
    string AuthToken = string.Empty;
    string SessionID = string.Empty;
    string AuthKey = "Basic " + "a0NkdThQS3kycUNudTFWdXBJTHNqSkJnamF3YTpWaXhCSlpYdkRzbFg4TXgwdzl6RExKZXA1RUVh";
    string GenToken = string.Empty;
    string valSecurityCode = "";
    string ValTokenResult = string.Empty;
    private Random random = new Random();
    SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["MyConnectionString"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        //Requested Parameters
        if (Request.QueryString["IEC"] != null)
        { 
            IECode = Request.QueryString["IEC"].ToString();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(),"alert", "alert('Invalid details !');window.location ='http://52.140.197.117/wccb-ics/Home.aspx';", true);
        }
        if (Request.QueryString["ICEGATEID"] != null)
        { 
            ICEGATEID = Request.QueryString["ICEGATEID"].ToString();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(),"alert", "alert('Invalid details !');window.location ='http://52.140.197.117/wccb-ics/Home.aspx';", true);
        }
        if (Request.QueryString["AuthToken"] != null)
            { 
                AuthToken = Request.QueryString["AuthToken"].ToString();
            }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(),"alert", "alert('Invalid details !');window.location ='http://52.140.197.117/wccb-ics/Home.aspx';", true);
        }
        if (Request.QueryString["SessionID"] != null)
            { 
                SessionID = Request.QueryString["SessionID"].ToString();
            }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(),"alert", "alert('Invalid details !');window.location ='http://52.140.197.117/wccb-ics/Home.aspx';", true);
        }
        if (Request.QueryString["ReqID"] != null)
            { RequestID = Request.QueryString["ReqID"].ToString().Trim(); }
		else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(),"alert", "alert('Invalid details !');window.location ='http://52.140.197.117/wccb-ics/Home.aspx';", true);
        }

            DataTable dt = new DataTable();
            ParamModel info = new ParamModel();
            info.token = AuthToken;
            info.icegateId = ICEGATEID;
            info.sessionId = SessionID;
            
            var valuesT = new NameValueCollection();
            valuesT["grant_type"] = "password";
            valuesT["username"] = "ICEGATE";
            valuesT["password"] = "icegate";


            //var values = new NameValueCollection();
            //values["icegateId"] = ICEGATEID;
            //values["sessionId"] = SessionID;
            //values["token"] = AuthToken;

            if (RequestID == "A@23q5c7S")
            {
                try
                {
                
                    System.Net.ServicePointManager.ServerCertificateValidationCallback += (s, cert, chain, sslPolicyErrors) => true;

                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    //Generate Token--------------------------------------------------------------
                    using (WebClient webClientT = new WebClient())
                    {
                        webClientT.BaseAddress = "https://cisapi.icegate.gov.in/";
                        //webClientT.BaseAddress ="https://apiwso2uat.icegate.gov.in/";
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
                     //Validate Token----------------------------------------------------------------
                     using (WebClient webClient = new WebClient())
                     {
                        //ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;
                        webClient.BaseAddress = "https://cisapi.icegate.gov.in/";   //"https://apiwso2uat.icegate.gov.in/";
                        var url = "singleSignOn/1.0/validateToken";
                        webClient.Headers.Add("user-agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705;)");
                        webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
                        webClient.Headers.Add("Authorization", GenToken);

                        string data = JsonConvert.SerializeObject(info);
                        var response = webClient.UploadString(url, data);

                        var serializer = new JavaScriptSerializer();
                        RetrnModel msgObject = serializer.Deserialize<RetrnModel>(response);
                        ValTokenResult = msgObject.statusCode;
                        
                    }
                FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
                CommonFunctions CF = new CommonFunctions();
                if (ValTokenResult == "1")
                        { 
                          // Validate User from Database
                            dt = ValidateUsers(IECode);
                            if (dt.Rows.Count > 0)
                            {
                                    //start Login Process----------------------------------------------------------
                                    string LoginAs = dt.Rows[0]["UserType"].ToString();
                                    string UniqueID = dt.Rows[0]["ID"].ToString();
                                    string PASSWORD = dt.Rows[0]["Password"].ToString();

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
                                    int a = client.IPtrack(IECode, Session["Time"].ToString(), Session["IP"].ToString(), "I", mac);//Success Login
                                    Session["LogSuccess"] = "Y";

                                    client.Close();

                                    if (ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && LoginAs == "IMP")
                                    {

                                        Session["USERTYPE"] = "IMP";
                                        Session["USERID"] = IECode.Trim().ToString();
                                        Session["USERNAME"] = IECode.ToString();
                                        Session["PASSWORD"] = PASSWORD.ToString();
                                        Session["FULLNAME"] = ds1.Tables[0].Rows[0]["fullname"].ToString();
                                        Session["IMPEmail"] = ds1.Tables[0].Rows[0]["Email"].ToString();
                                        Session["IMPMobile"] = ds1.Tables[0].Rows[0]["Mobile"].ToString();
                                        Session["IECode"] = ds1.Tables[0].Rows[0]["IECode"].ToString();
                                        Session["UNIQUEID"] = Session["IECode"];
                                        Session["PassportFlag"] = ds1.Tables[0].Rows[0]["PassportFlag"].ToString();
                            //To insert Log
                            InsertIcegateUsers(IECode, ICEGATEID);
                            Response.Redirect("Importer/Imp_Home.aspx?ReqID=" + Session["AdminRandomNumber"].ToString()+ "&returnUrl=" + Request.ServerVariables["SCRIPT_NAME"] + "", false);
                            
                        }
                        //End Login Process-------------------------------------------------------------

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

                                int a = client.IPtrack(IECode, Session["Time"].ToString(), Session["IP"].ToString(), "F", mac1);//Failure
                                client.Close();
                                //To Redirect Importter Registration Page
                            URLRandomNumber randomnumber = new URLRandomNumber();
                            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
                            Response.Redirect("Importer/ImpReg.aspx");
                            }

                    }
                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Invalid User id!')", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(),"alert", "alert('Invalid details !');window.location ='http://52.140.197.117/wccb-ics/Home.aspx';", true);
                    }

                }
                catch (Exception ex)
                {
                    //lblMsg.Text = ex.Message.ToString();
                    ScriptManager.RegisterStartupScript(this, this.GetType(),"alert", "alert('Invalid details !');window.location ='http://52.140.197.117/wccb-ics/Home.aspx';", true);
                }


    }//end RequestID

}


    public DataTable ValidateUsers(string user)
    {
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
        catch (Exception)
        {


        }
        finally
        { }
		if (ds.Tables.Count > 0) { return ds.Tables[0]; }
        else { return dt; }
        //return ds.Tables[0];
    }

    public void InsertIcegateUsers(string user, string icegateid)
    {
        try
        {
            SqlCommand command = new SqlCommand("WCCB_API", con);
            command.CommandType = CommandType.StoredProcedure;
            int qtype = 2;
            command.Parameters.AddWithValue("@Condition", qtype.ToString());
            command.Parameters.AddWithValue("@IEC", user);
            command.Parameters.AddWithValue("@IcegateId", icegateid);
            con.Open();
            command.ExecuteNonQuery();
            

        }
        catch (Exception)
        {


        }
        finally
        { con.Close(); }
    }
    /*private string Password_RandomCode()
    {
        string s = "";
        for (int i = 0; i < 8; i++)
        {
            s = String.Concat(s, this.random.Next(10).ToString());
        }
        return s;

    }*/

    /*private static bool ValidateRemoteCertificate(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors error)
    {
        // If the certificate is a valid, signed certificate, return true.
        if (error == System.Net.Security.SslPolicyErrors.None)
        {
            return true;
        }

        Console.WriteLine("X509Certificate [{0}] Policy Error: '{1}'",
            cert.Subject,
            error.ToString());

        return false;
    }*/




    public class ParamModel
    {
        public string IEC { get; set; }
        public string icegateId { get; set; }
        public string sessionId { get; set; }
        public string token { get; set; }
        public string grant_type { get; set; }
        public string username { get; set; }
        public string password { get; set; }

    }
    public class RetrnModel
    {
        public string Message { get; set; }
        public string statusCode { get; set; }
        public string access_token { get; set; }

    }

    

}