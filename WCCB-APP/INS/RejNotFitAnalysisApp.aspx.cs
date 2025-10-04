using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InspectionOfficer;
using FSSAI_ImportLogin;
using System.Data;


public partial class INS_RejNotFitAnalysisApp : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        { 
            BindApplication();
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
    void BindApplication()
    {

        /// <summary>
        /// Purpose                     : To get List of Application(s) which is Not Fit By lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            DataSet ds = new DataSet();
            Client.Open();
            ds = Client.GetRejRecAppointment(Session["InspOfficerID"].ToString());
            ViewState["dsDetails"] = ds.Tables[1];
            gvSampleUpdate.DataSource = ds;
            gvSampleUpdate.DataBind();
            Client.Close();
            

        }
        catch (Exception Ex)
        {
            
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, "INS");
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    protected void gvSampleUpdate_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                GridView gvSampleUpdateDetails = (GridView)e.Row.FindControl("gvSampleUpdateDetails");
                Label lblAppID = (Label)e.Row.FindControl("lblID");
                Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
                Label lbl = (Label)e.Row.FindControl("lbl");
                Label lblm = (Label)e.Row.FindControl("lblm");
                LinkButton lnkProcess = (LinkButton)e.Row.FindControl("lnkProcess");
                HiddenField hdnDate = (HiddenField)e.Row.FindControl("hdnAppDate");
                HiddenField hdnSample = (HiddenField)e.Row.FindControl("hdnSample");
                LinkButton lnk_View = (LinkButton)e.Row.FindControl("lnk_View");
                if (hdnSample.Value == "N")
                {
                    lnk_View.Text="Generate SampleId";
                    lnkProcess.Visible = false;
                    lblm.Visible = false;
                }
                else
                {
                    lnkProcess.Visible = true;
                    lblm.Visible = true;
                }

                DataRow[] foundrow;
                DataTable dtDet = (DataTable)ViewState["dsDetails"];
                foundrow = dtDet.Select("ConsignmentID = '" + lblAppID.Text + "'and  AppointmentDateTime = '" + hdnDate.Value + "'");
                DataTable dt = new DataTable();

                DataColumn dcSamID = new DataColumn("SAMID");
                dt.Columns.Add(dcSamID);

                DataColumn ItemCode = new DataColumn("ItemCode");
                dt.Columns.Add(ItemCode);

                DataColumn dcPRD = new DataColumn("PRDCTS");
                dt.Columns.Add(dcPRD);


                DataColumn dcBOE = new DataColumn("BOE");
                dt.Columns.Add(dcBOE);

                DataColumn RemarkByAO = new DataColumn("RemarkByAO");
                dt.Columns.Add(RemarkByAO);
            for (int i = 0; i < foundrow.Length; i++)
                {
                    dt.Rows.Add(foundrow[i]["SampleID"].ToString(), foundrow[i]["ItemCode"].ToString(), foundrow[i]["PRDCTS"].ToString(), foundrow[i]["BOE"].ToString(),
                     foundrow[i]["RemarkByAO"].ToString());
                }

               
                gvSampleUpdateDetails.DataSource = dt;
                gvSampleUpdateDetails.DataBind();
            }
        }
        catch (Exception Ex)
        {
            
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, "INS");
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    protected void lnk_View_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To get List of Application(s) which sample is genereated.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
            Label lblCFSLoc = (Label)row.FindControl("lblCFSLoc");
            LinkButton lnkbtn = (LinkButton)row.FindControl("lnk_View");
            Session["ConsID"] = hdnAppID.Value;
            Session["CfsforSample"] = lblCFSLoc.Text;

            GridView gv = (GridView)row.FindControl("gvSampleUpdateDetails");
            string ItemCodes = "";
            string ItemCodeForsamp = "";
            foreach (GridViewRow gvrow in gv.Rows)
            {
                Label lblSampleid = (Label)gvrow.FindControl("lblSampleid");
                HiddenField hdnc = (HiddenField)gvrow.FindControl("hdnItemCode");
                ItemCodes = ItemCodes + lblSampleid.Text + ",";
                ItemCodeForsamp = ItemCodeForsamp + hdnc.Value + ",";
            }

             Session["Sampleids"] = ItemCodes;
             Session["ItemCodeForsamp"] = ItemCodeForsamp;
            if (lnkbtn.Text == "Print Sample ID")
            {
                Response.Redirect("~/INS/SampleDetails.aspx?Flag=" + "R", false);
            }
            else
            {
                
                int rtnVal = 0;
                Client.Open();
                rtnVal = Client.GererateSampleID(Session["ConsID"].ToString(), lblCFSLoc.Text, ItemCodeForsamp, Session["PortID"].ToString(), Session["InspOfficerID"].ToString());
                 Client.Close();
                if (rtnVal == 1)
                {
                    
                    Response.Redirect("PrintSampleID.aspx?Flag=" + "R", false);
                }

               
            }
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }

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

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
     
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
            HiddenField hdnSender = (HiddenField)row.FindControl("hdnSender");
            Label lblCFSLoc = (Label)row.FindControl("lblCFSLoc");
            GridView gv = (GridView)row.FindControl("gvSampleUpdateDetails");
            string ItemCodes = "";
            string Products = "";
            foreach (GridViewRow gvrow in gv.Rows)
            {
                HiddenField hdnc = (HiddenField)gvrow.FindControl("hdnItemCode");
                Label lblProduct = (Label)gvrow.FindControl("lblProduct");
                Products = Products + lblProduct.Text + ",";
                ItemCodes = ItemCodes + hdnc.Value + ",";
            }
            Session["AppID"] = hdnAppID.Value;
            Session["CID_A"] = hdnAppID.Value;
            Session["VICFSLoc"] = lblCFSLoc.Text;
           
            Session["Sender"] = hdnSender.Value;
            Session["ItemCodes"] = ItemCodes;
            Session["Products"] = Products;

            //Altaf 28122012
            HiddenField hdnnewdate = (HiddenField)row.FindControl("hdnnewdate");
            Session["InsDate"] = hdnnewdate.Value;
            Response.Redirect("~/INS/RejectSamUpdateVI.aspx", false);
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }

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