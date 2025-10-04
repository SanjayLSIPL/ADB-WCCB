using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CHA_SuccessMSG : System.Web.UI.Page
{
    string value = "";
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!string.IsNullOrEmpty(Request["flag"]))
        {
           value = Request["flag"].ToString();
        }
    }
    protected void lnkBack_Click(object sender, EventArgs e)
    {
       
            Response.Redirect("InsVINotdone.aspx");
     
    }
}