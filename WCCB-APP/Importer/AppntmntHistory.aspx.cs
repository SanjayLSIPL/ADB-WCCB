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

public partial class Importer_AppntmntHistory : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }

    }
    protected void btnGoBack_Click(object sender, EventArgs e)
    {
        if (Session["ViewHistType"] != null)
        {
            string ViewHistType = Session["ViewHistType"].ToString();
            switch (ViewHistType)
            {
                case "ACK":
                    Response.Redirect("AckAppts.aspx", false);
                    break;

                case "ACKD":
                    Response.Redirect("AckdAppts.aspx", false);
                    break;

                case "REQ":
                    Response.Redirect("Apptreqsts.aspx", false);
                    break;
            }

        }
    }
}
