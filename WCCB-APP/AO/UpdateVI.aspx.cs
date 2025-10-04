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
//using InspectionOfficer;
using FSSAI_ImportLogin;
public partial class AO_UpdateVI : System.Web.UI.Page
{
    bool flag = true;
    bool flag1 = true;
    bool flag2 = true;
    string ConID = string.Empty;
    int x;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if(IsPostBack)
        {
                BlockCSRF obj = new BlockCSRF();
                bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

                if (!ValidFlag)
                {
                    Session.Abandon();
                    Response.Redirect("../csrfattack.htm");
                }
        }
        ConID = Session["CID_A"].ToString();
    }
    protected void rbtn_SamplDone_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtn_SamplDone.SelectedValue == "0")
        {
            txt_Remarks.Enabled = true;
            row.Visible = false;
            drpHHFrom.Enabled = false;
            drpMMfrom.Enabled = false;
            drpAPfrom.Enabled = false;

            ER.Visible = false;
            lbl_ER.Text = "";
        }
        else
        {
            txt_Remarks.Enabled = false;
            row.Visible = true;
            drpHHFrom.Enabled = true;
            drpMMfrom.Enabled = true;
            drpAPfrom.Enabled = true;
            ER.Visible = false;
            lbl_ER.Text = "";
        }
    }

    

    bool Validate()
    {
        /// <summary>
        /// Purpose                     : This Function is used to validate the controls.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        ER.Visible = false;
        lbl_ER.Text = "";
        if (drpdwn_Damages.SelectedValue == "0")
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "Select a ValueFor Damages From the Dropdown List";
        }
        else if (drpdwn_PhysicalItems.SelectedValue == "0")
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "Select a Value For Physical Conditions From the Dropdown List";
        }
        else if (drpdwn_Packaging.SelectedValue == "0")
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "Select a ValueFor Packing Type From the Dropdown List";
        }
        else if (drpdwn_PackagingConditions.SelectedValue == "0")
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "Select a ValueFor Packing Conditions From the Dropdown List";
        }
        else if (txtDate.Text.Length < 7)
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "Select Sample Collection Date From the Calender";
        }
        return flag;
    }
    
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        if (rbtn_SamplDone.SelectedValue == "0" && txt_Remarks.Text == "")
        {
            ER.Visible = true;
            lbl_ER.Text = "Please provide Reasons/Remarks why samples were not collected.";
        }
        else if (rbtn_SamplDone.SelectedValue == "0" && txt_Remarks.Text.Length > 0)
        {
            if (txtDate.Text.Length < 7)
            {
                ER.Visible = true;
                lbl_ER.Text = "Select Field Visit Date From the Calender";
            }
            else 
            {
                InsertVisualInspectionNotDone();
            }
        }
        else if (rbtn_SamplDone.SelectedValue == "1")
        {
            if (Validate())
            {
                InsertVisualInspection();
            }
        }


    }
    void InsertVisualInspectionNotDone()
    {
        /// <summary>
        /// Purpose                     : This Function is used to insert the application details which visula inspection not done by inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 16/06/2016
        /// </summary>
        SC_DIV.Visible = false;
        lbl_Success.Text = "";
        ER.Visible = false;
        lbl_ER.Text = "";
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myprop = new FSSAIProperty();
            myprop.ConsignmentID = ConID;
            myprop.AOID = Session["AOID"].ToString();
            myprop.SampleCollectionDate = txtDate.Text.Replace("'", "''");
            myprop.Remarks = txt_Remarks.Text.Replace("'", "''");
            Client.Open();
            int a = Client.InsertVisualInspNotDone(myprop);
            Client.Close();
            SC_DIV.Visible = true;
            lbl_Success.Text = "Visual Inspection NOT DONE Details Saved Successfully !!!";
            btn_Submit.Enabled = false;
            btn_Cancel.Text = "Go Back";
        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "Error Occurred : Visual Inspection NOT DONE Details Are NOT Saved, Please Try Again Later.";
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
    void InsertVisualInspection()
    {
        SC_DIV.Visible = false;
        lbl_Success.Text = "";
        ER.Visible = false;
        lbl_ER.Text = "";
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myprop = new FSSAIProperty();
            myprop.SpecialConditions = drpdwn_SpclConditions.SelectedItem.Text.Replace("'", "''");
            myprop.ConsignmentID = ConID;
            myprop.AOID = Session["AOID"].ToString();
            myprop.RemSpecialConditions = txt_RemarksSpclCond.Text.Replace("'", "''");
            myprop.Labelling = drpdwn_Labeling.SelectedItem.Text.Replace("'", "''");
            myprop.RemLabelling = txt_RemarksLabeling.Text.Replace("'", "''");
            myprop.Damages = drpdwn_Damages.SelectedItem.Text;
            myprop.RemDamages = txt_RemarksDamages.Text.Replace("'", "''");
            myprop.PhysicalConditions = drpdwn_PhysicalItems.SelectedItem.Text;
            myprop.RemPhysicalConditions = txt_RemarksPhy.Text.Replace("'", "''");
            myprop.PackingType = drpdwn_Packaging.SelectedItem.Text;
            myprop.PackagingConditions = drpdwn_PackagingConditions.SelectedItem.Text;
            myprop.SampleCollectionDate = txtDate.Text.Replace("'", "''");
            myprop.SampleCollectionTime = drpHHFrom.SelectedItem.Text + ":" + drpMMfrom.SelectedItem.Text + ":" + drpAPfrom.SelectedItem.Text;
            myprop.Remarks = "";
            Client.Open();
            x = Client.InsertVisualInsp(myprop);
            Client.Close();
            SC_DIV.Visible = true;
            lbl_Success.Text = "Visual Inspection Details Saved Successfully !!!";
            btn_Submit.Enabled = false;
            btn_Cancel.Text = "Go Back";

        }
        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "Error Occurred : Visual Inspection Details Are NOT Saved, Please Try Again Later.";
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
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/VisualInspAO.aspx");
    }
}
