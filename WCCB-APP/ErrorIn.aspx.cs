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

public partial class ErrorIn : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["MSG"] != null)
        {
            lbl_MSG.Text = Session["MSG"].ToString();
        }
        else
        {
            lbl_MSG.Text = "LAST ACTION WAS NOT SUCCESSFULL.";
        }
    }
    protected void lnk_Home_Click(object sender, EventArgs e)
    {
        Response.Redirect("Login.aspx");
    }
}
