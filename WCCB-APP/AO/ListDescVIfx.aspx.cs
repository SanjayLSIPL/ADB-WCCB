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
using System.Globalization;
using FSSAI_ImportLogin;
using InspectionOfficer;
using FSSAI_Officer;

public partial class AO_ListDescVIfx : System.Web.UI.Page
{
    static int dir;
    string PortID;
    string ConID = "", SCountry = "", Importer = "", InspName = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        PortID = Session["PortID"].ToString();
        if (!IsPostBack)
        {
            BindFixedDescripencyDetail();
            dir = 1;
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

    void BindFixedDescripencyDetail()
    {

        /// <summary>
        /// Purpose                     : To List Of Application(s) For Which Discrepancies Were Fixed By CHA/Imporets.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ListDescVIfx.aspx
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Sflag = true;
            string PortID = Session["PortID"].ToString();
            CompositeDataTypes1 objProp = new CompositeDataTypes1();
            objProp.PortId = PortID;

            client.Open();
            DataSet ds = client.BindFixedDescripencyDetail(objProp);
            client.Close();
            GV_DescFixdetail.DataSource = ds.Tables[0];
            GV_DescFixdetail.DataBind();


            drpSrchSourceCountry.DataSource = ds.Tables[1];
            drpSrchSourceCountry.DataTextField = "CNAME";
            drpSrchSourceCountry.DataValueField = "CCODE";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));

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

    protected void GV_DescFixdetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_DescFixdetail.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindFixedDescripencyDetail();
        }
        else
        {
            Search();
        }

    }

    protected void lnk_ViewApp_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To View The Application
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ListDescVIfx.aspx
        /// </summary>
        btnAssignInsp.Enabled = true;
        imgBtnClose.Style.Add("cursor", "pointer");
        divDateMsg.Visible = false;
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnCID = (HiddenField)row.FindControl("hdnAppIDL");
        HiddenField hdnDiscRkm = (HiddenField)row.FindControl("hdnDiscRmkDtl");
        HiddenField hdnFixDt = (HiddenField)row.FindControl("hdnDiscFxDt");
        HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
        ViewState["ItemCode"] = hdnItem.Value;
        Label lblCFS = (Label)row.FindControl("lblCFSLoc");
        ViewState["fixDt"] = hdnFixDt.Value;
        Session["CID_A"] = hdnCID.Value.ToString();
        MPE1.Show();

        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        DataSet ds = new DataSet();
        FSSAIProperty myProp = new FSSAIProperty();
        myProp.AOID = Session["AOID"].ToString();
        myProp.QType = "3";

        try
        {
            Client.Open();
            ds = Client.GetInspector(myProp);
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                drpInspector.DataSource = ds.Tables[0];
                drpInspector.DataTextField = "INS";
                drpInspector.DataValueField = "INID";
                drpInspector.DataBind();

            }
            lblCFSDisp.Text = lblCFS.Text;
            lblDiscDtls.Text = hdnDiscRkm.Value;
            MPE1.Show();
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
            ds.Dispose();
            ds = null;
        }
    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        txtAoRemark.Text = "";
        txtVerificationDt.Text = "";

    }

    protected void btnAssignInsp_Click(object sender, EventArgs e)
    {

        /// <summary>
        /// Purpose                     : To Insert Verification Details
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ListDescVIfx.aspx
        /// </summary>


        if (txtVerificationDt.Text == "")
        {
            divDateMsg.InnerHtml = "Verification  Date Required";
            divDateMsg.Style.Add("background-Color", "#FFCCFF");
            //divDateMsg.Style.Add("Color", "#FFFFFF");
            divDateMsg.Visible = true;
            MPE1.Show();
            return;
        }

        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";
        string todayDt = DateTime.Today.ToString("dd/MM/yyyy");
        //DateTime CurrentDate = DateTime.Parse(todayDt, format);
        DateTime discVerifyDt = DateTime.Parse(txtVerificationDt.Text.Trim(), format);
        DateTime discFixDt = DateTime.Today;
        if (ViewState["fixDt"] != null)
        {
            discFixDt = DateTime.Parse(ViewState["fixDt"].ToString(), format);
        }

        if (discVerifyDt < discFixDt)
        {
            divDateMsg.InnerHtml = "Verification Date Cannot be before than Discrepancy Fixed date by Applicant";
            divDateMsg.Visible = true;
            divDateMsg.Style.Add("background-Color", "#FFCCFF");
            //divDateMsg.Style.Add("Color", "#FFFFFF");
            MPE1.Show();
            return;
            
        }
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        DataSet ds = new DataSet();
        FSSAIProperty myProp = new FSSAIProperty();
        //myProp.AOID = Session["AOID"].ToString();
        myProp.ConsignmentID = Session["CID_A"].ToString();
        myProp.Inspector = drpInspector.SelectedValue;
        myProp.VerifyDate = txtVerificationDt.Text.Trim();
        myProp.VerifyTime = drpTime.SelectedValue;
        myProp.Remark = txtAoRemark.Text.Trim();
        myProp.Discrepancy = lblDiscDtls.Text;
        myProp.CreatedBy = Session["AOID"].ToString();
        myProp.CfsLocation = lblCFSDisp.Text;
        myProp.ItemCodeStr = ViewState["ItemCode"].ToString();
        myProp.QType = "1";
        try
        {
            Client.Open();
            int rtnVal = Client.InsertVerificationDtls(myProp);
            Client.Close();
            if (rtnVal == 1)
            {
                MPE1.Show();
                divDateMsg.InnerHtml = "Discrepancy Verification Assigned Successfully.";
                divDateMsg.Style.Add("Background-Color", "#C1FFC1");
                divDateMsg.Style.Add("Color", "Black"); 
                divDateMsg.Visible = true;
                btnAssignInsp.Enabled = false;
                txtVerificationDt.Text = "";
                BindFixedDescripencyDetail();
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
            ds.Dispose();
            ds = null;
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        txtAoRemark.Text = "";
        txtVerificationDt.Text = "";
    }
    protected void GV_DescFixdetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        BindFixedDescripencyDetail();
        DataTable ds = (DataTable)GV_DescFixdetail.DataSource;
        DataTable dtSortTable = ds;

        if (dtSortTable != null)
        {
            if (dir == 1)
            {
                e.SortDirection = SortDirection.Ascending;
            }
            else
            {
                e.SortDirection = SortDirection.Descending;
            }

            DataView dvSortedView = new DataView(dtSortTable);
            dvSortedView.Sort = e.SortExpression + " " + getSortDirectionString(e.SortDirection);

            GV_DescFixdetail.DataSource = dvSortedView;
            GV_DescFixdetail.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }
    private string getSortDirectionString(SortDirection sortDireciton)
    {
        string newSortDirection = String.Empty;
        if (sortDireciton == SortDirection.Ascending)
        {
            newSortDirection = "ASC";
            dir = 2;
        }
        else
        {
            newSortDirection = "DESC";
            dir = 1;
        }
        return newSortDirection;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : To List Of Application(s) For Which Discrepancies Were Fixed By CHA/Imporets(After search).
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ListDescVIfx.aspx
        /// </summary>
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CompositeDataTypes1 objProp = new CompositeDataTypes1();

        DataSet ds = new DataSet();
        if (txtConsignmentID.Text == "ICA20110600XXXXXX" || txtConsignmentID.Text == "")
        {
            ConID = "";
        }
        else
        {
            ConID = txtConsignmentID.Text;
        }
        if (drpSrchSourceCountry.SelectedIndex.ToString() == "0")
        {
            SCountry = "";
        }
        else
        {
            SCountry = drpSrchSourceCountry.SelectedValue.ToString();
        }
        if (txtImporter.Text == "Company Name" || txtImporter.Text == "")
        {
            Importer = "";
        }
        else
        {
            Importer = txtImporter.Text;
        }
        if (txtInspName.Text == "CFS Location" || txtInspName.Text == "")
        {
            InspName = "";
        }
        else
        {
            InspName = txtInspName.Text;
        }
        objProp.ConsignmentID = ConID.Trim();
        objProp.Country = SCountry;
        objProp.InspOfficerName = InspName.Trim();
        objProp.ImporterName = Importer.Trim();
        objProp.PortId = PortID;

        try
        {
            Sflag = false;
            ds = client.BindFixedDescripencyDetailSearch(objProp);
            GV_DescFixdetail.DataSource = ds.Tables[0];
            GV_DescFixdetail.DataBind();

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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindFixedDescripencyDetail();
        Reset();
    }
    void Reset()
    {
        /// <summary>
        /// Purpose                     : This function used to Reset all search control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ListDescVIfx.aspx
        /// </summary>
        txtConsignmentID.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        txtImporter.Text = "";
        txtInspName.Text = "";
    }

    protected void GV_DescFixdetail_DataBound(object sender, EventArgs e)
    {
        GridView grdDescFixdetail = (GridView)sender;

        #region Merge Cell
        for (int rowIndex = grdDescFixdetail.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow gvRow = grdDescFixdetail.Rows[rowIndex];
            GridViewRow gvPreviousRow = grdDescFixdetail.Rows[rowIndex + 1];

            Label lblPrd = (Label)gvRow.FindControl("lbl_CID");
            Label lblPrdPrev = (Label)gvPreviousRow.FindControl("lbl_CID");

            Label lnkPrd = (Label)gvRow.FindControl("lblAppID");
            Label lnkPrdPrev = (Label)gvPreviousRow.FindControl("lblAppID");


            if (lblPrd.Text == lblPrdPrev.Text)
            {
                if (gvPreviousRow.Cells[0].RowSpan < 2)
                {
                    gvRow.Cells[0].RowSpan = 2;
                }
                else
                {
                    gvRow.Cells[0].RowSpan = gvPreviousRow.Cells[0].RowSpan + 1;
                }
                gvPreviousRow.Cells[0].Visible = false;
            }

            if (lblPrd.Text == lblPrdPrev.Text)
            {
                if (gvPreviousRow.Cells[1].RowSpan < 2)
                {
                    gvRow.Cells[1].RowSpan = 2;
                }
                else
                {
                    gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan + 1;
                }
                gvPreviousRow.Cells[1].Visible = false;
            }

            if (lblPrd.Text == lblPrdPrev.Text)
            {
                if (gvPreviousRow.Cells[2].RowSpan < 2)
                {
                    gvRow.Cells[2].RowSpan = 2;
                }
                else
                {
                    gvRow.Cells[2].RowSpan = gvPreviousRow.Cells[2].RowSpan + 1;
                }
                gvPreviousRow.Cells[2].Visible = false;
            }

            if (lblPrd.Text == lblPrdPrev.Text)
            {
                if (gvPreviousRow.Cells[3].RowSpan < 2)
                {
                    gvRow.Cells[3].RowSpan = 2;
                }
                else
                {
                    gvRow.Cells[3].RowSpan = gvPreviousRow.Cells[3].RowSpan + 1;
                }
                gvPreviousRow.Cells[3].Visible = false;
            }

            if (lblPrd.Text == lblPrdPrev.Text)
            {
                if (gvPreviousRow.Cells[4].RowSpan < 2)
                {
                    gvRow.Cells[4].RowSpan = 2;
                }
                else
                {
                    gvRow.Cells[4].RowSpan = gvPreviousRow.Cells[4].RowSpan + 1;
                }
                gvPreviousRow.Cells[4].Visible = false;
            }


            //if (lnkPrd.Text == lnkPrdPrev.Text)
            //{
            //    if (gvPreviousRow.Cells[1].RowSpan < 2)
            //    {
            //        gvRow.Cells[1].RowSpan = 2;
            //    }
            //    else
            //    {
            //        gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan + 1;
            //    }
            //    gvPreviousRow.Cells[1].Visible = false;
            //}


        }
        #endregion
    }
}
