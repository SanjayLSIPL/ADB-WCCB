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
using InspectionOfficer;
using FSSAI_ImportLogin;
using INS_PNOC;

public partial class FSSAI_AO_SampleSubmittedtoLab : System.Web.UI.Page
{
    string ErrMsg = "", InspOfficerID;

    string InsID, SrchAppID = "", AppliedBy = "";
    static bool Sflag;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        InspOfficerID = Session["InspOfficerID"].ToString();
        if (!Page.IsPostBack)
        {
            BindSampleSubmittedToLab();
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

    private void BindSampleSubmittedToLab()
    {
        /// <summary>
        /// Purpose                     : This code block used to Bind Sample List Submitted To Lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindSampleListSubmittedToLab(InspOfficerID);
            client.Close();
            Session["dsDetails"] = ds.Tables[1];
            // added by nandan rai date 01/01/2016 add for count sample forword to lab
            if (ds.Tables.Count > 2)
            {
                if (ds.Tables[2].Rows.Count > 0)
                {
                    LblSamplesCount.Text = ds.Tables[2].Rows[0]["No"].ToString();
                }
                else
                {
                    LblSamplesCount.Text = "0";
                }
            }
            else
            {
                LblSamplesCount.Text = "0";
            }


            // end Nandan rai date 
            GV_Sample.DataSource = ds.Tables[0];
            GV_Sample.DataBind();
            Sflag = true;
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

    protected void lnkAction_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to display complete of the sample.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        LinkButton lnkAction = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnkAction.NamingContainer;
        HiddenField hdnApp = (HiddenField)row.FindControl("hdnApp");
        Session["CID_A"] = hdnApp.Value;
        Response.Redirect("../INS/AppView.aspx");
    }


    protected void GV_Sample_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to bind the sample details in the nested grid.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>
        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField hdnApp = (HiddenField)e.Row.FindControl("hdnApp");
                HiddenField hdnHS = (HiddenField)e.Row.FindControl("hdnHS");
                HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdnItem");
                GridView GV_SampleDetails = (GridView)e.Row.FindControl("GV_SampleDetails");

                DataTable dt = new DataTable();
                DataTable dtDet = (DataTable)Session["dsDetails"];
                DataRow[] foundrows = dtDet.Select(" AppID = '" + hdnApp.Value + "'");

                DataColumn dcSamID = new DataColumn("SamID");
                dt.Columns.Add(dcSamID);

                DataColumn dcLab = new DataColumn("Lab");
                dt.Columns.Add(dcLab);

                DataColumn dcImporter = new DataColumn("Importer");
                dt.Columns.Add(dcImporter);

                DataColumn dcContainer = new DataColumn("Container");
                dt.Columns.Add(dcContainer);

                DataColumn PrdDesc = new DataColumn("PrdDesc");
                dt.Columns.Add(PrdDesc);

                DataColumn BOE = new DataColumn("BillofEntry");
                dt.Columns.Add(BOE);

                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["SamID"].ToString(), foundrows[i]["Lab"].ToString(), foundrows[i]["Importer"].ToString(),
                    foundrows[i]["Container"].ToString(), foundrows[i]["PrdDesc"].ToString(), foundrows[i]["BOE"].ToString());
                }

                GV_SampleDetails.DataSource = dt;
                GV_SampleDetails.DataBind();

                //*********Added by Jitendra as on 30.09.2015*******************//

                LinkButton lnkPNOC = (LinkButton)e.Row.FindControl("lnkPNOC");
                Label lblBrk = (Label)e.Row.FindControl("lblBrk");
                int retval = 0; 
                retval = CheckPNOC_status(hdnApp.Value);
                if (retval > 0)
                { lnkPNOC.Visible = true; lblBrk.Visible = true; }
                else
                { lnkPNOC.Visible = false; lblBrk.Visible = false; }

                //*************End*************************************//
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }

    }

    protected void GV_SampleDetails_DataBound(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to Merge Cell of the grid.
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

            if (DL_Row.Cells[0].Text == DL_PreviousRow.Cells[0].Text)
            {
                if (DL_PreviousRow.Cells[0].RowSpan < 2)
                {
                    DL_Row.Cells[0].RowSpan = 2;
                }
                else
                {
                    DL_Row.Cells[0].RowSpan = DL_PreviousRow.Cells[0].RowSpan + 1;
                }
                DL_PreviousRow.Cells[0].Visible = false;

            }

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
    protected void GV_Sample_DataBound(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to Merge Cell of the grid.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        for (int rowIndex = GV_Sample.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow DL_Row = GV_Sample.Rows[rowIndex];
            GridViewRow DL_PreviousRow = GV_Sample.Rows[rowIndex + 1];

            HiddenField hdnApp = (HiddenField)DL_Row.FindControl("hdnApp");
            HiddenField hdnAppPrev = (HiddenField)DL_PreviousRow.FindControl("hdnApp");

            if (hdnApp.Value == hdnAppPrev.Value)
            {
                if (DL_PreviousRow.Cells[5].RowSpan < 2)
                {
                    DL_Row.Cells[5].RowSpan = 2;
                }
                else
                {
                    DL_Row.Cells[5].RowSpan = DL_PreviousRow.Cells[5].RowSpan + 1;
                }
                DL_PreviousRow.Cells[5].Visible = false;

                if (DL_PreviousRow.Cells[0].RowSpan < 2)
                {
                    DL_Row.Cells[0].RowSpan = 2;
                }
                else
                {
                    DL_Row.Cells[0].RowSpan = DL_PreviousRow.Cells[0].RowSpan + 1;
                }
                DL_PreviousRow.Cells[0].Visible = false;

                if (DL_PreviousRow.Cells[1].RowSpan < 2)
                {
                    DL_Row.Cells[1].RowSpan = 2;
                }
                else
                {
                    DL_Row.Cells[1].RowSpan = DL_PreviousRow.Cells[1].RowSpan + 1;
                }
                DL_PreviousRow.Cells[1].Visible = false;

                if (DL_PreviousRow.Cells[4].RowSpan < 2)
                {
                    DL_Row.Cells[4].RowSpan = 2;
                }
                else
                {
                    DL_Row.Cells[4].RowSpan = DL_PreviousRow.Cells[4].RowSpan + 1;
                }
                DL_PreviousRow.Cells[4].Visible = false;
            }

        }
    }
    protected void GV_Sample_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        GV_Sample.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindSampleSubmittedToLab();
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
        BindSampleSubmittedToLab();
        ResetSearch();
    }

    void Search()
    {
        InspectionOfficerClient client = new InspectionOfficerClient();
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

        if (TxtSampID.Text == "Sample ID" || TxtSampID.Text == "")
        {
            MyProp.SampleID = "";
        }
        else
        {
            MyProp.SampleID = TxtSampID.Text.Trim();
        }
        if (TxtBOE.Text == "BOE" || TxtBOE.Text == "")
        {
            MyProp.BillofEntry = "";
        }
        else
        {
            MyProp.BillofEntry = TxtBOE.Text.Trim();
        }
        Sflag = false;
        MyProp.ConsignmentID = SrchAppID;
        MyProp.AppliedBy = AppliedBy;
        MyProp.InspOfficerID = Session["InspOfficerID"].ToString();

        client.Open();
        DS = client.BindSampleListSubmittedToLabSearch(MyProp);
        client.Close();

        Session["dsDetails"] = DS.Tables[1];
        GV_Sample.DataSource = DS.Tables[0];
        GV_Sample.DataBind();
    }

    void ResetSearch()
    {
        txtSrchAppID.Text = "";
        txtAppliedBy.Text = "";
        TxtBOE.Text = "";
        TxtSampID.Text = "";
    }
    #region****** Added by jitendra as on 30.09.2015****************
    protected void lnkPNOC_Click(object sender, EventArgs e)
    {
        LinkButton lnkAction = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnkAction.NamingContainer;
        HiddenField hdnApp = (HiddenField)row.FindControl("hdnApp");
        Session["CID_A"] = hdnApp.Value;
        Response.Redirect("PrintPNOC.aspx");
    }
    int CheckPNOC_status(string consid)
    {
        /// <summary>
        /// Purpose                     : This function is check List of Sample(s) to be Submitted to Laboratory.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        INS_PNOCClient client = new INS_PNOCClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypesPNOC MyProp = new CompositeDataTypesPNOC();
        int val = 0;
        try
        {
            DataSet ds = new DataSet();
            client.Open();
            MyProp.ConsignmentID = consid;
            ds = client.CheckPNOCStatus(MyProp);
            if (ds.Tables[0].Rows.Count > 0)
            {
                val=Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString());
            }
            return val;
            client.Close();
           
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
            return val;
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    #endregion

}
