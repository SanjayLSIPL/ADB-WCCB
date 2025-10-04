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

public partial class FSSAI_AO_SampleSubmittoLab : System.Web.UI.Page
{
    DataSet ds;
    string InsID, SrchAppID = "", AppliedBy = "";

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
        if (Session["InspOfficerID"] != null)
        {
            InsID = Session["InspOfficerID"].ToString();
        }
        else
        {
            Response.Redirect("../AOLogin.aspx");
        }
        if (!Page.IsPostBack)
        {
            BindSampleForSumissionToLab();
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



    void BindSampleForSumissionToLab()
    {
        /// <summary>
        /// Purpose                     : List of Sample(s) to be Submitted to Laboratory.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            ds = client.BindSampleListForSumissionToLab(InsID);
            client.Close();
            Session["dsDetails"] = ds.Tables[1];
            GV_Sample.DataSource = ds.Tables[0];
            GV_Sample.DataBind();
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

    protected void lnkAction_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to Submit Sample to Lab.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            LinkButton lnkAction = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnkAction.NamingContainer;
            HiddenField hdnApp = (HiddenField)row.FindControl("hdnApp");
            HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
            HiddenField hdnPortID = (HiddenField)row.FindControl("hdnPortID");//--Asad(08052014)
            HiddenField hdnSender = (HiddenField)row.FindControl("hdnSender");
            Session["CID_A"] = hdnApp.Value;
            Session["AppID"] = hdnApp.Value;
            //Session["HSCode"] = hdnHS.Value;
            //Session["Item"] = hdnItem.Value;
            Session["Sender"] = hdnSender.Value;
            Session["PortID"] = hdnPortID.Value;
            Response.Redirect("SampleSubmittoLabProcess.aspx", false);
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

    protected void btn_Find_Click(object sender, EventArgs e)
    {
        BindSampleForSumissionToLab();
    }



    protected void GV_Sample_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to bind the nested grid with sample details.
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
                //HiddenField hdnApp = (HiddenField)e.Row.FindControl("hdnApp");
                //HiddenField hdnHS = (HiddenField)e.Row.FindControl("hdnHS");
                //HiddenField hdnItem = (HiddenField)e.Row.FindControl("hdnItem");
                //GridView GV_SampleDetails = (GridView)e.Row.FindControl("GV_SampleDetails");

                //DataTable dt = new DataTable();
                //DataTable dtDet = (DataTable)Session["dsDetails"];
                //DataRow[] foundrows = dtDet.Select(" AppID = '" + hdnApp.Value + "' AND HSCode = '" + hdnHS.Value + "' AND Item = '" + hdnItem.Value + "'");

                //DataColumn dcSamID = new DataColumn("SamID");
                //dt.Columns.Add(dcSamID);

                //DataColumn dcImporter = new DataColumn("Importer");
                //dt.Columns.Add(dcImporter);

                //DataColumn dcContainer = new DataColumn("Container");
                //dt.Columns.Add(dcContainer);

                //for (int i = 0; i < foundrows.Length; i++)
                //{
                //    dt.Rows.Add(foundrows[i]["SamID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["Container"].ToString());
                //}
                HiddenField hdnApp = (HiddenField)e.Row.FindControl("hdnApp");
                GridView GV_SampleDetails = (GridView)e.Row.FindControl("GV_SampleDetails");
                DataTable dt = new DataTable();
                DataTable dtDet = (DataTable)Session["dsDetails"];
                DataRow[] foundrows = dtDet.Select(" AppID = '" + hdnApp.Value + "'");

                DataColumn hsCode = new DataColumn("HSCode");
                dt.Columns.Add(hsCode);

                DataColumn PrdDesc = new DataColumn("DESC");
                dt.Columns.Add(PrdDesc);

                DataColumn dcSamID = new DataColumn("SamID");
                dt.Columns.Add(dcSamID);

                DataColumn dcImporter = new DataColumn("Importer");
                dt.Columns.Add(dcImporter);

                DataColumn dcContainer = new DataColumn("Container");
                dt.Columns.Add(dcContainer);

                DataColumn dcBOE = new DataColumn("BillofEntry");
                dt.Columns.Add(dcBOE);

                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["HSCode"].ToString(), foundrows[i]["DESC"].ToString(),
                    foundrows[i]["SamID"].ToString(), foundrows[i]["Importer"].ToString(),
                    foundrows[i]["Container"].ToString(), foundrows[i]["BillofEntry"].ToString());
                }
                GV_SampleDetails.DataSource = dt;
                GV_SampleDetails.DataBind();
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
        /// Purpose                     : This code block used to create the design for the GV_SampleDetails.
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



    protected void GV_Sample_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used in paging of gridview.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        GV_Sample.PageIndex = e.NewPageIndex;
        BindSampleForSumissionToLab();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindSampleForSumissionToLab();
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

        MyProp.ConsignmentID = SrchAppID;
        MyProp.AppliedBy = AppliedBy;
        MyProp.InspOfficerID = Session["InspOfficerID"].ToString();

        client.Open();
        DS = client.BindSampleListForSumissionToLabSearch(MyProp);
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
}
