using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using System.Data;

public partial class UserControl_PNOC : System.Web.UI.UserControl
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
            GV_PNOC.DataSource = ds.Tables[2];
            GV_PNOC.DataBind();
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
    #region----Added by jitendra as on 18.09.2015---------------------------------//
    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to Insert Print P-NOC.
        /// Created by                  : FICS Development Team
        /// Created on                  : Sep 2015
        /// Modification History        : Comments Added by jitendra on 18-09-2015
        /// </summary>
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            LinkButton lnkAction = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnkAction.NamingContainer;
            HiddenField hdnApp = (HiddenField)row.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");

            HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
            Session["App_ID"] = hdnApp.Value;
            Session["HS"] = hdnHS.Value;
            Session["BOE"] = hdnBOE.Value;
            Session["Item"] = hdnItem.Value;

            Server.Transfer("PNOC_Certificate.aspx", true);



        }
        catch (Exception Ex)
        {
            //string ssn;
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string MassageST = Ex.Message + " On " + Ex.StackTrace;
            //if (Session["USERTYPE"] == null)
            //{
            //    ssn = "Time Out";
            //}
            //else
            //{
            //    ssn = Session["USERTYPE"].ToString();
            //}

            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            //LGN.Close();
        }
        finally
        {
            //CF.WCFProxyHandlingContracts(ref client);
            //CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    #endregion
}