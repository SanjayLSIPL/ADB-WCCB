using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using InspectionOfficer;
using FSSAI_ImportLogin;

public partial class AO_ViewLabDetals : System.Web.UI.Page
{
    string App_ID, HSCode, BOE, Item;

    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                if (Session["App_ID"] != null && Session["HS"] != null && Session["BOE"] != null && Session["Item"] != null)
                {
                    App_ID = Session["App_ID"].ToString();
                    HSCode = Session["HS"].ToString();
                    BOE = Session["BOE"].ToString();
                    Item = Session["Item"].ToString();
                    BindNOCForm();
                }
            }
            catch (Exception Ex)
            {

            }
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

    /// <summary>
    /// Purpose                     : To get the all details of the application
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    void BindNOCForm()
    {
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindNOCForm(App_ID, HSCode, BOE, Item, Session["hdnSr_Num"].ToString(), Session["InspOfficerID"].ToString());
            client.Close();
            lbl_AppDT.Text = ds.Tables[0].Rows[0]["AppDt"].ToString();
            lbl_AppNo.Text = ds.Tables[0].Rows[0]["AppID"].ToString();
            lbl_BOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
            lbl_BOEDate.Text = ds.Tables[0].Rows[0]["BOEDt"].ToString();
            lbl_ChaName.Text = ds.Tables[0].Rows[0]["CHA"].ToString();
            lbl_IECode.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
            lbl_ImporterName.Text = ds.Tables[0].Rows[0]["IMPCo"].ToString();
            lbl_VesselName.Text = ds.Tables[0].Rows[0]["ContNo"].ToString();
            lblImpType.Text = ds.Tables[0].Rows[0]["ImpType"].ToString();

            if (ds.Tables[7].Rows.Count > 0)
            {
                lblInsOfficer.Text = ds.Tables[7].Rows[0]["Name"].ToString();
                lblAppointed.Text = ds.Tables[7].Rows[0]["Date"].ToString();
                lblAppointmentTime.Text = ds.Tables[7].Rows[0]["From"].ToString();
                lblAppointmentTimeTo.Text = ds.Tables[7].Rows[0]["To"].ToString();
            }
            gvDetails.DataSource = ds.Tables[4];
            gvDetails.DataBind();

            BindVisualInspection(ds.Tables[5]);
            BindSampleResult(ds.Tables[6]);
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
    /// <summary>
    /// Purpose                     : To Bind the details for VisualInspection.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    private void BindVisualInspection(DataTable dt)
    {
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (dt.Rows.Count > 0)
            {
                //TrVisual.Visible = true;
                TVisualVal.Visible = true;

                //lbl_ConsignmentID.Text = dt.Rows[0][0].ToString();
                lblSpecialCondition.Text = dt.Rows[0][1].ToString();
                lblSpecialConditionRemark.Text = dt.Rows[0][2].ToString();
                lblDamages.Text = dt.Rows[0][3].ToString();
                lblDamagesRemarks.Text = dt.Rows[0][4].ToString();
                lblLabeling.Text = dt.Rows[0][5].ToString();
                lblLabelingRemarks.Text = dt.Rows[0][6].ToString();
                lblPhysical.Text = dt.Rows[0][7].ToString();
                lblPhysicalRemark.Text = dt.Rows[0][8].ToString();
            }
            else
            {
                //TrVisual.Visible = false;
                TVisualVal.Visible = false;
                //lbl_ConsignmentID.Text = "Not Available";
                lblSpecialCondition.Text = "Not Available";
                lblSpecialConditionRemark.Text = "Not Available";
                lblDamages.Text = "Not Available";
                lblDamagesRemarks.Text = "Not Available";
                lblLabeling.Text = "Not Available";
                lblLabelingRemarks.Text = "Not Available";
                lblPhysical.Text = "Not Available";
                lblPhysicalRemark.Text = "Not Available";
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

    /// <summary>
    /// Purpose                     : To Bind the Sample Result.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    private void BindSampleResult(DataTable dt)
    {
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            if (dt.Rows.Count > 0)
            {
                TLab.Visible = true;
                //TrLabVal.Visible = true;
                // lblResult.Visible = false;
                GV_Result.Visible = true;
                GV_Result.DataSource = dt;
                GV_Result.DataBind();
            }
            else
            {
                TLab.Visible = false;
                //TrLabVal.Visible = false;
                //lblResult.Visible = true;
                GV_Result.Visible = false;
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

    /// <summary>
    /// Purpose                     : RowDataBound event of GV_Result  gridview used to bind grid data and bind data with Hyperlink.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    protected void GV_Result_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("hyp_ViewApp");

            if (hdnAppID.Value != "")
            {
                //by vaseem on 24-12-2013
                string strpath= ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + hdnAppID.Value;
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnAppID.Value;
                //string myDocURL = "../writereaddata/" +  hdnAppID.Value;
                //End

                if (File.Exists(strpath))
                {

                    hypDoc.NavigateUrl = myDocURL;
                }
                else
                {
                    hypDoc.Attributes.Add("onClick", "alert('Please contact to System administrator to view this document.');");

                }

            }

        }
    }

}
