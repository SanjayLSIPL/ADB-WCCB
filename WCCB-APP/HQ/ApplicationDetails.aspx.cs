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
using CHA;
using System.Text;
using System.Globalization;
using FSSAI_ImportLogin;

public partial class ApplicationDetails : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Convert.ToString(Request["Id"])))
        {
            Session["CID_A"] = Request["Id"].ToString();
            
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() =="" || Session["USERTYPE"].ToString() != "HQ")
        {
            Response.Redirect("~/error.htm");
        }
        
    }
}