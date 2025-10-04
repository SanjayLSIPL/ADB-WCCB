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
using INS_PNOC;
using FSSAI_ImportLogin;

public partial class AO_ListIssuedPNOC : System.Web.UI.Page
{
    DataSet ds;
    string AoID, SrchAppID = "", AppliedBy = "";
    static bool Sflag;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["AOID"] != null)
        {
            AoID = Session["AOID"].ToString();
        }
        else
        {
            Response.Redirect("../AOLogin.aspx");
        }
        if (!Page.IsPostBack)
        {
            BindGeneratedPNOC();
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



    void BindGeneratedPNOC()
    {
        /// <summary>
        /// Purpose                     : To get the List of issued PNOC Applicaton(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Nov 2015
        /// Modification History        : Comments Added by jitendra on Nov 2015
        /// </summary>

        INS_PNOCClient client = new INS_PNOCClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypesPNOC MyProp = new CompositeDataTypesPNOC();
        try
        {
            client.Open();
            MyProp.AOID = AoID;
            ds = client.BindSampleListForPrintPNOC(MyProp);
            client.Close();
            Session["dsDetails"] = ds.Tables[3];
            gvApplication.DataSource = ds.Tables[2];
            gvApplication.DataBind();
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
        }
    }

    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to Insert Print P-NOC.
        /// Created by                  : FICS Development Team
        /// Created on                  : Nov 2015
        /// Modification History        : Comments Added by jitendra on 11-09-2015
        /// </summary>

        INS_PNOCClient client = new INS_PNOCClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            LinkButton lnkAction = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnkAction.NamingContainer;
            HiddenField hdnApp = (HiddenField)row.FindControl("hdnConID");
            HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
            HiddenField hdnPortID = (HiddenField)row.FindControl("hdnPortID");
            HiddenField hdnSender = (HiddenField)row.FindControl("hdnSender");
            HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
            Session["App_ID"] = hdnApp.Value;
            Session["HS"] = hdnHS.Value;
            Session["BOE"] = hdnBOE.Value;
            Session["Item"] = hdnItem.Value;

            Server.Transfer("PNOC_Certificate.aspx", true);
          
            
           
        }
        catch (Exception Ex)
        {
            //string ssn;
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string MassageST = Ex.Message + " On " + Ex.StackTrace;
            //if (Session["USERTYPE"] == null)
            //{
            //    ssn = "Time Out";
            //}
            //else
            //{
            //    ssn = Session["USERTYPE"].ToString();
            //}

            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            //LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    protected void btn_Find_Click(object sender, EventArgs e)
    {
        BindGeneratedPNOC();
    }



    protected void gvApplication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to bind the nested grid with sample details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Nov 2015
        /// Modification History        : Comments Added by jitendra on Nov 2015
        /// </summary>

        INS_PNOCClient client = new INS_PNOCClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                HiddenField hdnApp = (HiddenField)e.Row.FindControl("hdnAppID");
                GridView GV_SampleDetails = (GridView)e.Row.FindControl("gvProducts");
                DataTable dt = new DataTable();
                DataTable dtDet = (DataTable)Session["dsDetails"];
                DataRow[] foundrows = dtDet.Select(" AppID = '" + hdnApp.Value + "'");

                DataColumn AppID = new DataColumn("AppID");
                dt.Columns.Add(AppID);

                DataColumn hsCode = new DataColumn("HSCode");
                dt.Columns.Add(hsCode);

                DataColumn PrdDesc = new DataColumn("DESC");
                dt.Columns.Add(PrdDesc);

                DataColumn dcSamID = new DataColumn("SampleID");
                dt.Columns.Add(dcSamID);

                DataColumn dcIMP = new DataColumn("IMP");
                dt.Columns.Add(dcIMP);

                DataColumn dcContainer = new DataColumn("Container");
                dt.Columns.Add(dcContainer);

                DataColumn dcBOE = new DataColumn("BOE");
                dt.Columns.Add(dcBOE);

                DataColumn dcNoofSample = new DataColumn("NoofSample");
                dt.Columns.Add(dcNoofSample);

                DataColumn dcItem = new DataColumn("Item");
                dt.Columns.Add(dcItem);

                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["AppID"].ToString(), foundrows[i]["HSCode"].ToString(), foundrows[i]["DESC"].ToString(),
                    foundrows[i]["SampleID"].ToString(), foundrows[i]["IMP"].ToString(),
                    foundrows[i]["Container"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["NoofSample"].ToString(),
                    foundrows[i]["Item"].ToString());
                }
                GV_SampleDetails.DataSource = dt;
                GV_SampleDetails.DataBind();
                #region===================== Merge Column===============================//

                foreach (DataRow dr in dt.Rows)
                {
                    if (Convert.ToInt32(dr["NoofSample"].ToString()) > 1)
                    {
                        for (int rowIndex = GV_SampleDetails.Rows.Count - 2; rowIndex >= 0; rowIndex--)
                        {
                            GridViewRow row = GV_SampleDetails.Rows[rowIndex];
                            GridViewRow previousRow = GV_SampleDetails.Rows[rowIndex + 1];

                            HiddenField row1 = (HiddenField)GV_SampleDetails.Rows[rowIndex].FindControl("hdnItem");
                            HiddenField previousRow1 = (HiddenField)GV_SampleDetails.Rows[rowIndex + 1].FindControl("hdnItem");
                            if (row1.Value == previousRow1.Value)
                            {
                                row.Cells[5].RowSpan = previousRow.Cells[5].RowSpan < 2 ? 2 :
                                                        previousRow.Cells[5].RowSpan + 1;
                                previousRow.Cells[5].Visible = false;
                            }

                        }
                    }
                }
                #endregion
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


    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used in paging of gridview.
        /// Created by                  : FICS Development Team
        /// Created on                  : Nov 2015
        /// Modification History        : Comments Added by jitendra on Nov 2015
        /// </summary>

        gvApplication.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindGeneratedPNOC();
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
        BindGeneratedPNOC();
        ResetSearch();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : To search the Generated PNOC Application(s)
        /// Created by                  : FICS Development Team
        /// Created on                  : Nov 2015
        /// Modification History        : Comments Added by jitendra on Nov 2015
        /// </summary>

        INS_PNOCClient client = new INS_PNOCClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypesPNOC MyProp = new CompositeDataTypesPNOC();
       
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
        MyProp.AOID = Session["AOID"].ToString();
        
        client.Open();
        DS = client.BindGeneratedPNOCSearch(MyProp);
        client.Close();
        Sflag = false;
        Session["dsDetails"] = DS.Tables[1];
        gvApplication.DataSource = DS.Tables[0];
        gvApplication.DataBind();

    }
    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     : This function used to Reset all search control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        txtSrchAppID.Text = "";
        txtAppliedBy.Text = "";
        TxtBOE.Text = "";
        TxtSampID.Text = "";
    }
  

}
