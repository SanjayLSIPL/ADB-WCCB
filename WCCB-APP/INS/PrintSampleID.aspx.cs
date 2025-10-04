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
using FSSAI_ImportLogin;
using InspectionOfficer;

public partial class AO_PrintSampleID : System.Web.UI.Page
{
    Table tbl;
    string InsID, ConID, ItemCode; //NSample, RSample, HSCode;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
     
        if (!string.IsNullOrEmpty(Convert.ToString(Request["Flag"])))
        {
            ViewState["Flag"] = Request["Flag"].ToString();

        }

        if (Session["InspOfficerID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            InsID = Session["InspOfficerID"].ToString();
            ConID = Session["ConsID"].ToString();
         if (!IsPostBack)
            {
                BindSampleGenrated();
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

    }

    void BindSampleGenrated()
    {
        /// <summary>
        /// Purpose                     : This code block used to fetch the sample details after generate the sample.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            CompositeDataTypes1 myProp = new CompositeDataTypes1();
            myProp.QType = "1";
            myProp.ConsignmentID = Session["ConsID"].ToString();
            myProp.InspOfficerID = Session["InspOfficerID"].ToString();
            myProp.CfsLocation = Convert.ToString(Session["SampCFSLoc"]);
            myProp.ItemCode="";
            if (!string.IsNullOrEmpty(Convert.ToString(ViewState["Flag"])))
            {
                myProp.QType = "8";
                myProp.ConsignmentID = Session["ConsID"].ToString();
                myProp.InspOfficerID = Session["InspOfficerID"].ToString();
                myProp.CfsLocation = Session["CfsforSample"].ToString();
                myProp.ItemCode = Session["ItemCodeForsamp"].ToString();
                lnkUpdate.Visible = false;
            }
            Client.Open();
            ds = Client.GetSampleDtls(myProp);           
            Client.Close();
            dtl_SampleSlipFormat.DataSource = ds.Tables[0];
            dtl_SampleSlipFormat.DataBind();
            GVCHARepresentative.DataSource = ds.Tables[1];
            GVCHARepresentative.DataBind();
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[2].Rows[0]["AORemark"])) && ds.Tables[2].Rows[0]["ShowRemarkToInsp"].ToString() == "Y")
            {
                fsScrRmrk.Visible = true;

                grdAORmrk.DataSource = ds.Tables[2];
                grdAORmrk.DataBind();
            }
        }

        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MessageST = Ex.Message + "ON" + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }

            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageST, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }
    int count = 0;
    protected void dtl_SampleSlipFormat_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block is the event ItemDataBound of the dtl_SampleSlipFormat gridview to bind the Item at some specific condition.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

            //Label lbl_SampleR = (Label)e.Item.FindControl("lbl_SampleR");
            HiddenField hdn = (HiddenField)e.Item.FindControl("hdnSam");
            HiddenField hdn1 = (HiddenField)e.Item.FindControl("hdnSam1");
            Label lbl = (Label)e.Item.FindControl("lbl");
            Label lbl1 = (Label)e.Item.FindControl("lbl1");
            Image img = (Image)e.Item.FindControl("img");
            Image img1 = (Image)e.Item.FindControl("img1");
            HtmlGenericControl divSample = e.Item.FindControl("divSmpl") as HtmlGenericControl;
            if (hdn.Value.ToString().Contains("[R]"))
            {
                lbl.Visible = true;
                img.Visible = true;

            }
            if (hdn1.Value.ToString().Contains("[R]"))
            {
                lbl1.Visible = true;
                img1.Visible = true;
            }
            count++;
            if (count % 3 == 0)
            {
                divSample.Style.Add("page-break-before", "always");

            }

        }
    }


    protected void lnk_ReturnBack_Click(object sender, EventArgs e)
    {
        if (Convert.ToString(ViewState["Flag"]) == "R")
        {
            Response.Redirect("~/INS/RejNotFitAnalysisApp.aspx");
        }
        else
        {
            Response.Redirect("~/INS/updateVisualInsp.aspx");
        }
    }

    protected void lnkUpdate_Click(object sender, EventArgs e)
    {
        Response.Redirect("Update_LabelDetails.aspx");
    }
}
