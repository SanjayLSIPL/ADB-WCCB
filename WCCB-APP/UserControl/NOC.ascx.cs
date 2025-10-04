using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using System.Data;
public partial class UserControl_NOC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        GetNOC();
    }

    void GetNOC()
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetNOCDetails(CID);
            client.Close();
            gvNocDetails.DataSource = ds;
            gvNocDetails.DataBind();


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

    // Added by mansi

    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        LinkButton lnkNOC = (LinkButton)sender;
        Label Labelstatus = (Label)lnkNOC.FindControl("Labelstatus"); ;
        HiddenField hdnBOE = (HiddenField)lnkNOC.FindControl("hdnBOE");
        HiddenField hdnHS = (HiddenField)lnkNOC.FindControl("hdnHS");
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
        //HiddenField hdnItem = (HiddenField)lnkNOC.FindControl("hdnItem");
        HiddenField hdnItem1 = (HiddenField)lnkNOC.FindControl("hdnItem1");

        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["CID_A"] = hdnAppID.Value;
        Session["Item"] = hdnItem1.Value;

        if (Labelstatus.Text.Trim().Equals("Approved"))
        Response.Redirect("../NOC.aspx");
        else
            Response.Redirect("../NCC_Certificate.aspx");


    }
    protected void lnkPNOC_Click(object sender, EventArgs e)
    {
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnBOE = (HiddenField)lnkNOC.FindControl("hdnBOE");
        HiddenField hdnHS = (HiddenField)lnkNOC.FindControl("hdnHS");
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
        //HiddenField hdnItem = (HiddenField)lnkNOC.FindControl("hdnItem");
        HiddenField hdnItem1 = (HiddenField)lnkNOC.FindControl("hdnItem1");

        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["CID_A"] = hdnAppID.Value;
        Session["Item"] = hdnItem1.Value;

        //this.Context.Items["App_ID"] = hdnAppID.Value;
        //this.Context.Items["HS"] = hdnHS.Value;
        //this.Context.Items["BOE"] = hdnBOE.Value;
        //this.Context.Items["Item"] = hdnItem1.Value;

        // Response.Redirect("../CHA/NOC.aspx");
        Response.Redirect("../PNOC_Certificate.aspx");
       // Server.Transfer("PNOC_Certificate.aspx", true);

    }





    protected void gvNocDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnpnocno = (HiddenField)e.Row.FindControl("hdnpnocno");
            LinkButton lnkPNOC = (LinkButton)e.Row.FindControl("lnkPNOC");
            LinkButton lnkNOC = (LinkButton)e.Row.FindControl("lnkNOC");
            Label Labelstatus = (Label)e.Row.FindControl("Labelstatus"); ;

            if (string.IsNullOrEmpty(hdnpnocno.Value))
            {
                lnkPNOC.Visible = false;
            }

            if (Labelstatus.Text.Trim().Equals("Approved"))
            {
                lnkNOC.Text = "View NOC";

            }
            else
            {
                lnkNOC.Text = "View NCC";
            }

        }
    }
    // End by mansi

}