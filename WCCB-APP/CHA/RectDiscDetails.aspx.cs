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
using FSSAI_ImportLogin;

public partial class CHA_RectDiscDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)        
        {
            BindDiscDtls();       
        
        }
        else
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
        }


    }

    private void BindDiscDtls()
    {
        /// <summary>
        /// Purpose                     : This function is used to get the rectifiable Discrepancy raised by inspector officers in Visual Inspection.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CompositeDataTypes myProp = new CompositeDataTypes();
        myProp.QType = "2";
        //myProp.CHA_LicenceNo = Session["LicenseNo"].ToString();
        myProp.ConsignmentID = Session["CID_A"].ToString();
        myProp.ItemCode = Session["DiscItemCd"].ToString();
        myProp.CFSLocation = Session["CFSLocDisc"].ToString();
        try
        {
            Client.Open();
            DataSet ds = Client.GetRectDiscrepancy(myProp);
            Client.Close();
            gridDiscDtls.DataSource = ds.Tables[0];
            gridDiscDtls.DataBind();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            
        } 
    
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("RectDisc.aspx", false);
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This function is used to update the rectifiable Discrepancy raised by inspector officers.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CompositeDataTypes myProp = new CompositeDataTypes();
        myProp.QType = "3";
        myProp.CHA_LicenceNo = Session["LicenseNo"].ToString();
        myProp.ConsignmentID = Session["CID_A"].ToString();
        myProp.UserRemark = txtRemark.Text.Trim();
        myProp.DiscStatus = drpStatus.SelectedItem.Value;
        myProp.DiscDate = txtDate.Text.Trim();
        myProp.CFSLocation = Session["CFSLocDisc"].ToString();
        myProp.ItemCode = Session["DiscItemCd"].ToString();
        try
        {
            Client.Open();
            int rtnVal = Client.UpdateDiscDetails(myProp);
            Client.Close();
            if (rtnVal == 1)
            {
                divMsg.Visible = true;
                btnSave.Enabled = false;
                txtDate.Text = "";
                txtRemark.Text = "";
                //ViewState["pageVal"] = 1;
                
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
        
    }
}
