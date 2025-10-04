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

public partial class INS_PrintPNOC : System.Web.UI.Page
{
    DataSet ds;
    string InsID, SrchAppID = "", AppliedBy = "";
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
            BindSampleForPrintPNOC();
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



    void BindSampleForPrintPNOC()
    {
        /// <summary>
        /// Purpose                     : List of Sample(s) which PNOC is generated.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>

        INS_PNOCClient client = new INS_PNOCClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypesPNOC MyProp = new CompositeDataTypesPNOC();
        try
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["CID_A"])))
            {
                client.Open();
                MyProp.InspOfficerID = InsID;
                MyProp.ConsignmentID = Session["CID_A"].ToString();
                ds = client.BindSampleListForPrintPNOC(MyProp);
                client.Close();
                Session["dsDetails"] = ds.Tables[1];
                gvApplication.DataSource = ds.Tables[0];
                gvApplication.DataBind();
                Sflag = true;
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

    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to Insert Print P-NOC.
        /// Created by                  : FICS Development Team
        /// Created on                  : Sep 2015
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
           // Session["CID_A"] = hdnApp.Value;
            //Session["AppID"] = hdnApp.Value;
            //Session["HSCode"] = hdnHS.Value;
            //Session["Item"] = hdnItem.Value;
            //Session["BOE"] = hdnBOE.Value;
            //Session["Sender"] = hdnSender.Value;
            //Session["PortID"] = hdnPortID.Value;
          ProcessPNOC(hdnApp.Value, hdnHS.Value, hdnBOE.Value, hdnItem.Value);
          //Response.Redirect("PNOC_Certificate.aspx");
          this.Context.Items["App_ID"] = hdnApp.Value;
          this.Context.Items["HS"] = hdnHS.Value;
          this.Context.Items["BOE"] = hdnBOE.Value;
          this.Context.Items["Item"] = hdnItem.Value;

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
        BindSampleForPrintPNOC();
    }


    protected void gvApplication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to bind the nested grid with sample details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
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
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>

        gvApplication.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindSampleForPrintPNOC();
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
        BindSampleForPrintPNOC();
        ResetSearch();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : To search the List Of Application(s) which PNOC is generated.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2016
        /// Modification History        : Comments Added by jitendra on 07/06/2016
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
        MyProp.InspOfficerID = Session["InspOfficerID"].ToString();
        
        client.Open();
        DS = client.BindSampleListForPrintPNOCSearch(MyProp);
        client.Close();
        Sflag = false;
        Session["dsDetails"] = DS.Tables[1];
        gvApplication.DataSource = DS.Tables[0];
        gvApplication.DataBind();

    }
    void ResetSearch()
    {
        txtSrchAppID.Text = "";
        txtAppliedBy.Text = "";
        TxtBOE.Text = "";
        TxtSampID.Text = "";
    }
   void ProcessPNOC(string AppID, string HSCODE, string BOE, string ItemCode)
    {
        /// <summary>
        /// Purpose                     : This function is used to generate the PNOC certificate.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2015
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>

        int returnValue = 0;

        INS_PNOCClient client = new INS_PNOCClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            client.Open();
            if (AppID!="")
            returnValue = client.IssuePNOC(AppID, HSCODE, BOE,Session["InspOfficerID"].ToString(), ItemCode);
            client.Close();
           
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

}
