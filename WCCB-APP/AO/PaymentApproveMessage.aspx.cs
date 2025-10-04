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

public partial class AO_PaymentApproveMessage : System.Web.UI.Page
{
    string Status = "";
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            Status = Request.QueryString["Status"].ToString();

            if (Status == "A")
            {
                lblMessage.Text = "Payment has been approved.";
            }
            else if (Status == "C")
            {
                lblMessage.Text = "Payment has been sent for clairification.";
            }
            else if (Status == "R")
            {
                lblMessage.Text = "Payment has been rejected.";
            }
    
    }
}
