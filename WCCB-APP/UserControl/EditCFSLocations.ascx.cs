using FSSAI_ImportLogin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FSSAI_Support;
using System.Data;

public partial class UserControl_EditCFSLocations : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetCFSByConsID();
        }
    }
    void GetCFSByConsID()
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_SupportClient client = new FSSAI_SupportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetCFSByConsID(CID);
            client.Close();
            lstExtCFS.DataSource = ds.Tables[0];
            lstExtCFS.DataTextField = "CFSLocation";
            lstExtCFS.DataValueField = "CFSLocation";
            lstExtCFS.DataBind();

            //*****Bind CFS Port Wise****************//

            drpCFSLocation.DataSource = ds.Tables[1];
            drpCFSLocation.DataTextField = "CFSName";
            drpCFSLocation.DataValueField = "CFSId";
            drpCFSLocation.DataBind();
            drpCFSLocation.Items.Insert(0, new ListItem("-Select-", "0"));


            //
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
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_SupportClient client = new FSSAI_SupportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["USERID"])))
            {
                foreach (ListItem item in lstExtCFS.Items)
                {
                    if (item.Selected == true)
                    {
                        string ret = client.Update_CFSLocation(CID, item.Text.Trim(), drpCFSLocation.SelectedItem.Text.Trim(), Session["USERID"].ToString(),"CFS Location");
                    }
                }
                Response.Redirect("../Support/EditSupportView.aspx");
            }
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
}