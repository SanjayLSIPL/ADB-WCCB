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
using FSSAI_Officer;
using System.Text;
using FSSAI_ImportLogin;
using System.IO;
using CHA;
using System.Collections.Generic;
using System.Web.Services;
using System.Web.Script.Services;
public partial class AO_AssignRole : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string PortID = Session["PortID"].ToString();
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
            GetDetails();
        }
       
    }

    void GetDetails()
    {
        /// <summary>
        /// Purpose                     : To get details for assign role to TO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jun 2015
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Vishwa as on Jun 2015.
       /// </summary>
      
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.GetAllRoles("2", Session["PortID"].ToString(),"");
            client.Close();
            if (ds.Tables[2].Rows.Count > 0)
            {
                gridRoles.DataSource = ds.Tables[2];
                gridRoles.DataBind();
            }

            else{
            
                gridRoles.DataSource = null;
                gridRoles.DataBind();
            };

            drp_Inspectors.DataSource = ds.Tables[0];
            drp_Inspectors.DataTextField = "INS";
            drp_Inspectors.DataValueField = "INID";
            drp_Inspectors.DataBind();
            drp_Inspectors.Items.Insert(0, new ListItem("-Select-","0"));

            chklistRole.DataSource = ds.Tables[1];
            chklistRole.DataTextField = "RoleName";
            chklistRole.DataValueField = "RoleID";
            chklistRole.DataBind();

            

            
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }


    void GetSearchDetails()
    {
        /// <summary>
        /// Purpose                     : To search the details for assign role to TO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jun 2015
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Vishwa as on Jun 2015.
        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.GetDetails("5", txtUserName.Text, txtStatus.Text, Session["PortID"].ToString());
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                gridRoles.DataSource = ds.Tables[0];
                gridRoles.DataBind();
            }

            else
            {
                gridRoles.DataSource = null;
                gridRoles.DataBind();
            };

            




        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }

    protected void btn_Save_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To insert  the details for assign role to TO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jun 2015
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Vishwa as on Jun 2015.
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        SendMail mail = new SendMail();
        CommonFunctions CF = new CommonFunctions();
        try
        {

            if(string.IsNullOrEmpty(hdnStatus.Value))
            {
                hdnStatus.Value = "Inactive";
            }
            string Roles = "";
            foreach (ListItem list in chklistRole.Items)
            {
                if (list.Selected == true)
                {
                    Roles = Roles + list.Value + ",";
                }
            }
            client.Open();
            string Qtype = "";
            if (hdnSavetext.Value == "Save")
            {
                Qtype = "1";
            }
            else
            { Qtype = "3"; }

            int i = client.AssignRole(Qtype, drp_Inspectors.SelectedValue == "0" ? lblUserID.Value : drp_Inspectors.SelectedValue, Session["PortID"].ToString(), Roles, Session["AOID"].ToString(), hdnStatus.Value.Trim(), txtRemark.Text);
            client.Close();

            if (i == 1)
            {
                //Response.Redirect("../AO/AssignRole.aspx");
                GetDetails();
            }
            if (i == 2)
            { lblMsg.Text = "User Already Exists"; }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }




    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
   public static List<object> GetDetails(string UserID)
    {
        /// <summary>
        /// Purpose                     : To get the details for assign role to TO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jun 2015
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Vishwa as on Jun 2015.
        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

       
            client.Open();
            ds = client.GetAllRoles("4", HttpContext.Current.Session["PortID"].ToString(), UserID);
            client.Close();
          List<object> chartData = new List<object>();

             chartData.Add(new object[]
            {
        
                "Name",
                
                "Roles",
                "AOName",
                "Status",
                "Date"
           });





             for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
             {
                 chartData.Add(new object[]
                    {
                        ds.Tables[0].Rows[i]["InspOfficerName"], ds.Tables[0].Rows[i]["Roles"],ds.Tables[0].Rows[i]["AOName"],
                        ds.Tables[0].Rows[i]["Status"],ds.Tables[0].Rows[i]["Remark"],ds.Tables[0].Rows[i]["Date"]
                    });

             }
             return chartData;

       }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetSearchDetails();
    }
    protected void btnShowAll_Click(object sender, EventArgs e)
    {
        GetDetails();
    }
}