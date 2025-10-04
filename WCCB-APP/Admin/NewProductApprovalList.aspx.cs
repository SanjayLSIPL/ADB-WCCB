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
using System.Text.RegularExpressions;
using System.IO;
using System.Collections.Generic;
using System.Text;
using FSSAI_ImportLogin;
using AdminReport;

public partial class Admin_NewProductApprovalList : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            Bind();
        }
    }
    void Bind()
    {
        AdminReportClient client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.ListOfProductsApproval();
            client.Close();
            GV_Approv.DataSource = ds.Tables[0];
            GV_Approv.DataBind();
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
    protected void GV_Approv_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Approv.PageIndex = e.NewPageIndex;
        Bind();
    }

    protected void LnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton LnkProcess = (LinkButton)sender;
        HiddenField hdnHSCode = (HiddenField)LnkProcess.FindControl("hdnHSCode");
        HiddenField hidSrNo = (HiddenField)LnkProcess.FindControl("hidSrNo");
        Session["HSCode"] = hdnHSCode.Value;
        Session["SrNo"] = hidSrNo.Value;
        Response.Redirect("../Admin/ProductApprovalProcess.aspx", false);


    }

}
