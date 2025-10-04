using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using InspectionOfficer;
using FSSAI_ImportLogin;
using System.Net;

public partial class InspectionOfficer_AllInspected : System.Web.UI.Page
{

    string InspOfficerID, SrchAppID = "", AppliedBy = "";
    static bool Sflag;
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
        
        if (!Page.IsPostBack)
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
            string s = Session["InspOfficerID"].ToString();
            InspOfficerID = Session["InspOfficerID"].ToString();
            BindApplication();

        }
        
    }
    void BindApplication()
    {
        /// <summary>
        /// Purpose                     : List of Application(s) of the Updated Visual Inspection.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        DataSet dsSam = new DataSet();
        try
        {
            Sflag = true;
            Client.Open();
            ds = Client.BindUpdatedVisualInsp_INS(InspOfficerID);           
            dsSam = Client.BindSampleforUpdateVisualInsp_INS(InspOfficerID);
            Client.Close();
            Session["dsSam"] = dsSam.Tables[0];
            // add by nandan rai date 01/01/2016 
            if (ds.Tables.Count > 1)
            {
                if (ds.Tables[1].Rows.Count > 0)
                {

                    LblInspectedCount.Text = ds.Tables[1].Rows[0]["CountInspData"].ToString();
                }
                else
                {
                    LblInspectedCount.Text = "0";
                }
            }
            else
            {
                LblInspectedCount.Text = "0";
            }
            // end nandan rai
            gvSampleUpdate.DataSource = ds;
            gvSampleUpdate.DataBind();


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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            //ds.Dispose();
            //dsSam.Dispose();
            //dsSam = null;
            //ds = null;

        }


    }
    protected void lnkView_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to view full details of the application.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        Label lbl = (Label)row.FindControl("lblAppID");
        Session["AppID"] = lbl.Text;
        Session["CID_A"] = lbl.Text;
        Response.Redirect("FullDetails.aspx");
    }

    protected void gvSampleDetails_DataBound(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This Code block used to merge cell of the Gridview.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        #region Merge Cell
        GridView GV_SampleDetails = (GridView)sender;

        for (int rowIndex = GV_SampleDetails.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow DL_Row = GV_SampleDetails.Rows[rowIndex];
            GridViewRow DL_PreviousRow = GV_SampleDetails.Rows[rowIndex + 1];


            if (DL_Row.Cells[1].Text == DL_PreviousRow.Cells[1].Text)
            {
                if (DL_PreviousRow.Cells[1].RowSpan < 2)
                {
                    DL_Row.Cells[1].RowSpan = 2;
                }
                else
                {
                    DL_Row.Cells[1].RowSpan = DL_PreviousRow.Cells[1].RowSpan + 1;
                }
                DL_PreviousRow.Cells[1].Visible = false;

            }

            if (DL_Row.Cells[2].Text == DL_PreviousRow.Cells[2].Text)
            {
                if (DL_PreviousRow.Cells[2].RowSpan < 2)
                {
                    DL_Row.Cells[2].RowSpan = 2;
                }
                else
                {
                    DL_Row.Cells[2].RowSpan = DL_PreviousRow.Cells[2].RowSpan + 1;
                }
                DL_PreviousRow.Cells[2].Visible = false;

            }
        }
        #endregion
    }
    protected void gvSampleUpdate_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : This Code block used to bind the nested grid.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                GridView gvSampleUpdateDetails = (GridView)e.Row.FindControl("gvSampleUpdateDetails");
                Label lblAppID = (Label)e.Row.FindControl("lblID");

                DataTable dtSample = (DataTable)Session["dsSam"];

                DataRow[] foundrow;

                foundrow = dtSample.Select(" C_ID = '" + lblAppID.Text + "'");
                DataTable dt = new DataTable();

                DataColumn dcC_ID = new DataColumn("C_ID");
                dt.Columns.Add(dcC_ID);

                DataColumn dcSamID = new DataColumn("SAMID");
                dt.Columns.Add(dcSamID);

                DataColumn dcPRD = new DataColumn("PRDCTS");
                dt.Columns.Add(dcPRD);

                DataColumn dcAPP_ID = new DataColumn("APP_ID");
                dt.Columns.Add(dcAPP_ID);

                DataColumn DESC = new DataColumn("DESC");
                dt.Columns.Add(DESC);


                DataColumn HS = new DataColumn("HS");
                dt.Columns.Add(HS);

                // added by mansi for VI report 
                DataColumn VIrpt = new DataColumn("Doc");
                dt.Columns.Add(VIrpt);

                for (int i = 0; i < foundrow.Length; i++)
                {
                    dt.Rows.Add(foundrow[i]["C_ID"].ToString(), foundrow[i]["SAMID"].ToString(), foundrow[i]["PRDCTS"].ToString(), foundrow[i]["C_ID"].ToString(), foundrow[i]["DESC"].ToString(), foundrow[i]["HS"].ToString()
                                                           , foundrow[i]["Doc"].ToString()); // Added by mansi for VI report 

                }

                gvSampleUpdateDetails.DataSource = dt;
                gvSampleUpdateDetails.DataBind();
            }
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }
    protected void gvSampleUpdateDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : This Code block used to bind the nested grid.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //***Added by mansi for VI Report ********/

                HiddenField hdnDoc = (HiddenField)e.Row.FindControl("hdnDoc");
                LinkButton lnkDoc = (LinkButton)e.Row.FindControl("lnkDoc");
                if (!string.IsNullOrEmpty(hdnDoc.Value))
                {
                    string MyDocUrl= ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDoc.Value;
                    Session["MyDocUrl"] = MyDocUrl;
                }
                else
                {
                    lnkDoc.Text = "N/A";
                }
                // ***************/
            }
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }

    protected void gvSampleUpdate_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvSampleUpdate.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindApplication();
        }
        else
        {
            Search();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindApplication();
        ResetSearch();
    }

    void Search()
    {
        /// <summary>
        /// Purpose                     : To search the List of Application(s) of the Updated Visual Inspection.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes1 MyProp = new CompositeDataTypes1();
        DataSet DS = new DataSet();

        if (txtSrchAppID.Text == "ICA2013020000XXXX" || txtSrchAppID.Text == "")
        {
            SrchAppID = "";
        }
        else
        {
            SrchAppID = txtSrchAppID.Text.Trim();
        }

        if (txtAppliedBy.Text == "Company Name" || txtAppliedBy.Text == "")
        {
            AppliedBy = "";
        }
        else
        {
            AppliedBy = txtAppliedBy.Text.Trim();
        }


        try
        {
            Sflag = false;
            MyProp.ConsignmentID = SrchAppID;
            MyProp.AppliedBy = AppliedBy;
            MyProp.InspOfficerID = Session["InspOfficerID"].ToString();
            Client.Open();
            DS = Client.BindUpdatedVisualInspSearch(MyProp);
            Client.Close();
            Session["dsSam"] = DS.Tables[1];
            gvSampleUpdate.DataSource = DS;
            gvSampleUpdate.DataBind();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);



        }
    }
    void ResetSearch()
    {
        txtSrchAppID.Text = "";
        txtAppliedBy.Text = "";
    }


    void ViewDocument(string FileNamewithextension)
    {

        WebClient client = new WebClient();
        string path = FileNamewithextension;

        WebClient req = new WebClient();
        HttpResponse response = HttpContext.Current.Response;
        response.Clear();
        response.ClearContent();
        response.ClearHeaders();
        response.Buffer = true;
        response.AddHeader("Content-Disposition", "attachment;filename=\"" + FileNamewithextension + "\"");
        byte[] data = req.DownloadData(path);
        response.BinaryWrite(data);
        response.End();
    }

    protected void lnkDoc_Click(object sender, EventArgs e)
    {
        LinkButton hypDocEO = (LinkButton)sender;
        string myDocURL = Session["MyDocUrl"].ToString();

        if (myDocURL != "")
        {
            ViewDocument(myDocURL);
        }
    }

    
}
