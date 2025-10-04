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

public partial class ChangePassword : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] != null && Session["USERTYPE"] != null)
        {
            if (Session["USERTYPE"].ToString() == "FAO" || Session["USERTYPE"].ToString() == "INS")
            {

            }
            else
            {
                Response.Redirect("~/error.htm");
            }

        }
        else
        {
            Response.Redirect("~/error.htm");
        }

     }
}
