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
using FSSAI_Officer;
using FSSAI_ImportLogin;

public partial class InspectionOfficer_FullDetails : System.Web.UI.Page
{
    string AppID, InspOfficerID;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
            URLRandomNumber randomnumber = new URLRandomNumber();
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            AppID = Session["AppID"].ToString();
            InspOfficerID = Session["InspOfficerID"].ToString();
            bindApplication();
        }
       
    }

    void bindApplication()
    {

        /// <summary>
        /// Purpose                     : This Code block used to bind the nested grid.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindAppDetailsForAppointinInspOfficer(AppID, InspOfficerID);
            client.Close();
            BindMaster(ds.Tables[0]);
            BindSampleDetals(ds.Tables[1]);
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
               ssn = Session["USERTYPE"].ToString();
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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

    void BindMaster(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : This Code block used to bind Sample details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>
    
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            lbl_SpclCond.Text = dt.Rows[0]["SPCLCOND"].ToString();
            lbl_RemarkSpclCond.Text = dt.Rows[0]["REMSPCL"].ToString();
            lbl_PhysicalItem.Text = dt.Rows[0]["PHY"].ToString();
            lbl_RemarkPhysical.Text = dt.Rows[0]["REMPHY"].ToString();
            lbl_Damages.Text = dt.Rows[0]["DAM"].ToString();
            lbl_RemarksDam.Text = dt.Rows[0]["REMDAM"].ToString();
            lbl_Labeling.Text = dt.Rows[0]["LABEL"].ToString();
            lbl_RemarkLabel.Text = dt.Rows[0]["REMLBL"].ToString();
            lbl_Remarks.Text = dt.Rows[0]["sample_remark"].ToString();
            lblPackingType.Text = dt.Rows[0]["PackagingType"].ToString();
            lblPackingType_Remarks.Text = dt.Rows[0]["Remarks"].ToString();
            lblPackingConditions.Text = dt.Rows[0]["PackagingConditions"].ToString();
            lblPackingConditions_Remarks.Text = dt.Rows[0]["RemarkPackCond"].ToString();
            lblContainers.Text = dt.Rows[0]["NoofContainer"].ToString();
            lblContainers_Remarks.Text = dt.Rows[0]["RemarksNoofContainer"].ToString();
            lblContainernoNG.Text = dt.Rows[0]["NGroundedContainer"].ToString();
            lblSampleCollectiondate.Text = dt.Rows[0]["CollectionDate"].ToString();
            lblSampleCollectionTime.Text = dt.Rows[0]["CollectionTime"].ToString();

        }

        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    void BindSampleDetals(DataTable dt)
    {

        /// <summary>
        /// Purpose                     : This code block used to bind the gridview for sample details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>
        
        gvSampleDetails.DataSource = dt;
        gvSampleDetails.DataBind();
    }

    protected void lnk_Home_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/INS/AllInspected.aspx");
    }

    protected void gvSampleDetails_DataBound(object sender, EventArgs e)
    {
        
    }
}
