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
using InspectionOfficer;
using FSSAI_ImportLogin;

public partial class INS_DiscVarAssgn : System.Web.UI.Page
{
    string SrchAppID = "", CfsLocation = "", VerFromDate = "", VerToDate = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindDiscApps();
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

    private void BindDiscApps()
    {
        /// <summary>
        /// Purpose                     : To get List of Application(s) which discrepancy is assigned.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes1 myProp = new CompositeDataTypes1();
        myProp.QType = "1";
        myProp.InspOfficerID = Session["InspOfficerID"].ToString();

        try
        {

            DataSet ds = new DataSet();
            Client.Open();
            ds = Client.GetDiscDetails(myProp);
            Client.Close();
            gridDiscApplication.DataSource = ds.Tables[0];
            gridDiscApplication.DataBind();

            Sflag = true;

        }

        catch (Exception Ex)
        {

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }



    }

    protected void linkProcess_Click(object sender, EventArgs e)
    {
        imgBtnClose.Style.Add("cursor", "pointer");
        divMsg.Visible = false;
        btnSubmit.Enabled = true;
        LinkButton linkProcess = (LinkButton)sender;
        Label lblConsignId = (Label)linkProcess.FindControl("lblConsignId");
        Label lblCFS = (Label)linkProcess.FindControl("lblCFS");
        HiddenField hdnItem = (HiddenField)linkProcess.FindControl("hdnItemCode");
        ViewState["ItemCode"] = hdnItem.Value;
        lblCFSLoc.Text = lblCFS.Text;
        lblConsignmentID.Text = lblConsignId.Text;
        MPE1.Show();

    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        drpDiscreapancy.SelectedIndex = 0;
        txtVerification.Text = "";
        txtRectifiation.Text = "";

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To update the discrepancy details which is assigned.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        if (txtRectifiation.Text == "")
        {
            divMsg.InnerHtml = " Remark for Discreapancy Rectification Required";
            divMsg.Style.Add("background-Color", "#FFCCFF");
            divMsg.Visible = true;
            MPE1.Show();
            return;
        }

        else if (txtVerification.Text == "")
        {
            divMsg.InnerHtml = " Remarks for  Verification Required";
            divMsg.Style.Add("background-Color", "#FFCCFF");
            divMsg.Visible = true;
            MPE1.Show();
            return;

        }

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes1 myProp = new CompositeDataTypes1();
        myProp.ConsignmentID = lblConsignmentID.Text;
        myProp.RectifyRemark = txtRectifiation.Text.Trim();
        myProp.VerifyRemark = txtVerification.Text.Trim();
        myProp.DiscStatus = drpDiscreapancy.SelectedItem.Value;
        myProp.CfsLocation = lblCFSLoc.Text;
        myProp.ItemCode = ViewState["ItemCode"].ToString();
        int rtnVal = 0;

        try
        {

            myProp.QType = "2";
            myProp.ConsignmentID = lblConsignmentID.Text;
            Client.Open();
            rtnVal = Client.UpdateDiscDetails(myProp);
            Client.Close();
            if (rtnVal == 1)
            {
                BindDiscApps();
                divMsg.InnerHtml = "Discrepancy Verification Details Updated Successfully";
                divMsg.Style.Add("Background-Color", "#C1FFC1");
                divMsg.Visible = true;
                MPE1.Show();
                txtVerification.Text = "";
                txtRectifiation.Text = "";
                btnSubmit.Enabled = false;

            }            

        }

        catch (Exception Ex)
        {
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            
        }


    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        drpDiscreapancy.SelectedIndex = 0;
        txtVerification.Text = "";
        txtRectifiation.Text = "";
    }
    protected void gridDiscApplication_DataBound(object sender, EventArgs e)
    {

        #region Merge Cell

        for (int rowIndex = gridDiscApplication.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow gvRow = gridDiscApplication.Rows[rowIndex];
            GridViewRow gvPreviousRow = gridDiscApplication.Rows[rowIndex + 1];

            Label lblConsignId = (Label)gvRow.FindControl("lblConsignId");
            Label lblConsignIdNext = (Label)gvPreviousRow.FindControl("lblConsignId");

            Label lblCFS = (Label)gvRow.FindControl("lblCFS");
            Label lblCFSNext = (Label)gvPreviousRow.FindControl("lblCFS");


            #region========Commneted by Jitendra as on 11122015=================//
            if (lblConsignId.Text == lblConsignIdNext.Text && lblCFS.Text == lblCFSNext.Text)
            {
                gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan < 2 ? 2 :
                                          gvPreviousRow.Cells[1].RowSpan + 1;
                gvPreviousRow.Cells[1].Visible = false;
            }
            #endregion

            #region Commneted by Jitendra as on 08122015
            //if (lblConsignId.Text == lblConsignIdNext.Text && lblCFS.Text == lblCFSNext.Text)
            //{
            //    if (gvPreviousRow.Cells[0].RowSpan < 2)
            //    {
            //        //gvRow.Cells[0].RowSpan = 2;
            //        gvRow.Cells[1].RowSpan = 2;
            //        //gvRow.Cells[2].RowSpan = 2;
            //        //gvRow.Cells[3].RowSpan = 2;
            //        //gvRow.Cells[4].RowSpan = 2;
            //        //gvRow.Cells[5].RowSpan = 2;
            //        //gvRow.Cells[6].RowSpan = 2;
            //        //gvRow.Cells[7].RowSpan = 2;
            //    }
            //    else
            //    {
            //        //gvRow.Cells[0].RowSpan = gvPreviousRow.Cells[0].RowSpan + 1;
            //        gvRow.Cells[1].RowSpan = gvPreviousRow.Cells[1].RowSpan + 1;
            //        //gvRow.Cells[2].RowSpan = gvPreviousRow.Cells[2].RowSpan + 1;
            //        //gvRow.Cells[3].RowSpan = gvPreviousRow.Cells[3].RowSpan + 1;
            //        //gvRow.Cells[4].RowSpan = gvPreviousRow.Cells[4].RowSpan + 1;
            //        //gvRow.Cells[5].RowSpan = gvPreviousRow.Cells[5].RowSpan + 1;
            //        //gvRow.Cells[6].RowSpan = gvPreviousRow.Cells[6].RowSpan + 1;
            //        //gvRow.Cells[7].RowSpan = gvPreviousRow.Cells[6].RowSpan + 1;
            //    }
            //    //gvPreviousRow.Cells[0].Visible = false;
            //    gvPreviousRow.Cells[1].Visible = false;
            //    //gvPreviousRow.Cells[2].Visible = false;
            //    //gvPreviousRow.Cells[3].Visible = false;
            //    //gvPreviousRow.Cells[4].Visible = false;
            //    //gvPreviousRow.Cells[5].Visible = false;
            //    //gvPreviousRow.Cells[6].Visible = false;
            //    //gvPreviousRow.Cells[7].Visible = false;
            //}
            #endregion

        }

        #endregion
    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindDiscApps();
        ResetSearch();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : To search the discrepancy details which is assigned.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        if (txtSrchAppID.Text == "ICA2013020000XXXX" || txtSrchAppID.Text == "")
        {
            SrchAppID = "";
        }
        else
        {
            SrchAppID = txtSrchAppID.Text.Trim();
        }

        if (txtCfsLocation.Text == "CFS Location" || txtCfsLocation.Text == "")
        {
            CfsLocation = "";
        }
        else
        {
            CfsLocation = txtCfsLocation.Text.Trim();
        }

        if (txtVerFromDate.Text == "DD/MM/YYYY" || txtVerFromDate.Text == "")
        {
            VerFromDate = "";
        }
        else
        {
            VerFromDate = txtVerFromDate.Text;
        }

        if (txtVerToDate.Text == "DD/MM/YYYY" || txtVerToDate.Text == "")
        {
            VerToDate = "";
        }
        else
        {
            VerToDate = txtVerToDate.Text;
        }


        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes1 myProp = new CompositeDataTypes1();

        myProp.InspOfficerID = Session["InspOfficerID"].ToString();
        myProp.ConsignmentID = SrchAppID;
        myProp.CfsLocation = CfsLocation;
        myProp.VerFrmDate = VerFromDate;
        myProp.VerToDate = VerToDate;

        try
        {

            DataSet ds = new DataSet();
            Client.Open();
            ds = Client.GetDiscDetailsSearch(myProp);
            Client.Close();
            gridDiscApplication.DataSource = ds.Tables[0];
            gridDiscApplication.DataBind();
            Sflag = false;
        }

        catch (Exception Ex)
        {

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
        txtCfsLocation.Text = "";
        txtVerFromDate.Text = "";
        txtVerToDate.Text = "";
    }
}
