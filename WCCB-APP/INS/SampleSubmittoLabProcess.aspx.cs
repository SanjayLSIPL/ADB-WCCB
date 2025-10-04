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

public partial class FSSAI_AO_SampleSubmittoLabProcess : System.Web.UI.Page
{
    DataTable Lab = new DataTable();
    DataTable Test = new DataTable();
    DataTable Final = new DataTable();
    DataTable Z = new DataTable();
    string portID, AOID;
    int result;

    string AppID;
    CompositeDataTypes1 objProp = new CompositeDataTypes1();

    string HSCode, Item, InspOfficerID;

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
            string INSID = Session["InspOfficerID"].ToString();
        }
        else
        {
            Response.Redirect("../AOLogin.aspx");
        }


        portID = Session["PortID"].ToString();
        Session["ConsignmentID"] = Session["CID_A"].ToString();
        imgBtnClose.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", imgBtnClose.UniqueID, "");
        btnProcess.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", btnProcess.UniqueID, "");
        AppID = Session["AppID"].ToString();
        InspOfficerID = Session["InspOfficerID"].ToString();

        if (!Page.IsPostBack)
        {
            if (Session["Sender"].ToString() == "1")
            {
                CHABasic.Visible = false;
            }

            tblMain.Visible = true;
            bindApplication();
            AnalysisAndLabDetailsManual();
            AnalysisAndLabDetailsAuto();
            BindAutoSelectedLab();
            tr_GVHUAL.Visible = false;
            tr_GVUAL.Visible = false;
            lblconid.Text=Convert.ToString(CheckPNOC_status(AppID));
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

    void bindApplication()
    {
        /// <summary>
        /// Purpose                     : List of Sample(s) to be Submitted to Laboratory.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        DataSet ds = new DataSet();
        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            CompositeDataTypes1 myProp = new CompositeDataTypes1();
            myProp.QType = "4";
            myProp.ConsignmentID = AppID;
            myProp.InspOfficerID = InspOfficerID;
            client.Open();
           ds = client.GetSampleDtlsforSubToLab(myProp);
            client.Close();
            if (ds.Tables.Count > 0 && ds != null && ds.Tables[0].Rows.Count > 0)//condition added by Manjur 26/11/2014
            {
                BindSampleDetails(ds.Tables[0]);
            }
            //BindSampleDetails(ds.Tables[0]);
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


    void BindAutoSelectedLab()
    {
        /// <summary>
        /// Purpose                     : List of Sample(s) to be Submitted to Laboratory.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        DataSet ds = new DataSet();
        DataSet dsNew = new DataSet();//Added For Freezing lab selection(16-10-2014)
        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

            client.Open();
            dsNew = client.CheckLabSelectionLog(AppID, InspOfficerID);
            if (dsNew.Tables.Count > 0 && dsNew.Tables[0].Rows.Count > 0)
            {
                foreach (GridViewRow Grow in grd_Analysis.Rows)
                {
                    DropDownList drp_Lab = (DropDownList)Grow.FindControl("drp_LabName");
                    drp_Lab.ClearSelection();
                    //TempLab.Text = dsNew.Tables[0].Rows[0]["LabID"].ToString();
                    drp_Lab.SelectedValue = dsNew.Tables[0].Rows[0]["LabID"].ToString();
                    //drp_Lab.Items.FindByValue(dsNew.Tables[0].Rows[0]["LabID"].ToString());

                }
            }
            else
            {
                //ds = client.BindSampleForSumissionToLab(AppID, HSCode, Item);
                ds = client.BindSelectedLab(portID);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    int i = client.InsertLabSelection(AppID, ds.Tables[0].Rows[0]["LabID"].ToString(), InspOfficerID, Session["IP"].ToString(), portID);
                    foreach (GridViewRow Grow in grd_Analysis.Rows)
                    {
                        DropDownList drp_Lab = (DropDownList)Grow.FindControl("drp_LabName");
                        drp_Lab.SelectedValue = ds.Tables[0].Rows[0]["LabID"].ToString();
                        TempLab.Text = ds.Tables[0].Rows[0]["LabID"].ToString();
                    }
                }
            }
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
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }


    void BindSampleDetails(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : This Code block used to bind sample details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (dt.Rows.Count > 0) //condition added on 14/01/2015
            {
                Session["AppID"] = dt.Rows[0]["AppID"].ToString();
                //hdnHSCode.Value = Session["HSCode"].ToString();
                lblSC.Text = dt.Rows[0]["SC"].ToString();
                lblPhy.Text = dt.Rows[0]["PhyItm"].ToString();
                lblDamage.Text = dt.Rows[0]["DMG"].ToString();
                lblLabeling.Text = dt.Rows[0]["Lbl"].ToString();
                if (dt.Rows.Count > 0)//check rows in dt by manjur
                {
                    gvSampleDetails.DataSource = dt;
                    gvSampleDetails.DataBind();
                }
                else
                {
                    gvSampleDetails.DataSource = null;
                    gvSampleDetails.DataBind();
                }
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

    protected void gvSampleDetails_DataBound(object sender, EventArgs e)
    {

        /// <summary>
        /// Purpose                     : This Code block used to manage the grid cells.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        //#region Merge Cell
        //GridView GV_SampleDetails = (GridView)sender;

        //for (int rowIndex = GV_SampleDetails.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        //{
        //    GridViewRow DL_Row = GV_SampleDetails.Rows[rowIndex];
        //    GridViewRow DL_PreviousRow = GV_SampleDetails.Rows[rowIndex + 1];

        //    if (DL_Row.Cells[1].Text == DL_PreviousRow.Cells[1].Text)
        //    {
        //        if (DL_PreviousRow.Cells[1].RowSpan < 2)
        //        {
        //            DL_Row.Cells[1].RowSpan = 2;
        //        }
        //        else
        //        {
        //            DL_Row.Cells[1].RowSpan = DL_PreviousRow.Cells[1].RowSpan + 1;
        //        }
        //        DL_PreviousRow.Cells[1].Visible = false;

        //    }

        //    if (DL_Row.Cells[2].Text == DL_PreviousRow.Cells[2].Text)
        //    {
        //        if (DL_PreviousRow.Cells[2].RowSpan < 2)
        //        {
        //            DL_Row.Cells[2].RowSpan = 2;
        //        }
        //        else
        //        {
        //            DL_Row.Cells[2].RowSpan = DL_PreviousRow.Cells[2].RowSpan + 1;
        //        }
        //        DL_PreviousRow.Cells[2].Visible = false;

        //    }


        //}
        //#endregion
    }
    protected void lnk_ReturnBack_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to redirect page SampleSubmittoLab.aspx.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 18-10-2012
        /// </summary>

        Response.Redirect("~/INS/SampleSubmittoLab.aspx");
    }

    //------Altaf Lab Assignment 01-01-2012-----------------//

    #region Manual Laboratory Assignment For Inspector

    void AnalysisAndLabDetailsManual()
    {
        /// <summary>
        /// Purpose                     : This code block used to Get the record and bind the dropdowns for spacial condition and labling.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            objProp.ConsignmentID = Session["ConsignmentID"].ToString();
            objProp.InspOfficerID = InspOfficerID;

            client.Open();
            ds = client.AnalysisAndLabDetailsManual(objProp);
            client.Close();

            Session["LabList"] = ds.Tables[1];
            Session["TestList"] = ds.Tables[2];

            grd_Analysis.DataSource = ds.Tables[0];
            grd_Analysis.DataBind();

            if (ds.Tables[3].Rows.Count > 0)
            {
                tr_GVHUAL.Visible = true;
                tr_GVUAL.Visible = true;
                GV_UAL.DataSource = ds.Tables[3];
                GV_UAL.DataBind();
            }
            else
            {
                tr_GVHUAL.Visible = false;
                tr_GVUAL.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MessageST = Ex.Message + "On" + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageST, ssn);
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

    protected void grd_Analysis_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Lab = (DataTable)Session["LabList"];
            Test = (DataTable)Session["TestList"];
            DropDownList drp_Lab = (DropDownList)e.Row.FindControl("drp_LabName");
            ListBox drp_Test = (ListBox)e.Row.FindControl("drp_Tests");
            drp_Lab.DataSource = Lab;
            drp_Lab.DataTextField = Lab.Columns["LNM"].ToString();
            drp_Lab.DataValueField = Lab.Columns["LID"].ToString();
            drp_Lab.DataBind();
            drp_Lab.Items.Insert(0, new ListItem("-Select-"));

            drp_Test.DataSource = Test;
            drp_Test.DataTextField = Test.Columns["TNM"].ToString();
            drp_Test.DataValueField = Test.Columns["TID"].ToString();
            drp_Test.DataBind();
            drp_Test.Items.Insert(0, new ListItem("-Select-"));

            Label lbl_Sam = (Label)e.Row.FindControl("lbl_Sam");
            Label lbl_Rad = (Label)e.Row.FindControl("lbl_Rad");
            if (lbl_Sam.Text.Contains("[R]"))
            {
                drp_Test.Visible = false;
                lbl_Rad.Visible = true;
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFC0CB");
                //drp_Test.SelectedItem.Text = "RADIATION TESTS ONLY";
                //drp_Test.Items.Insert(0, new ListItem("RADIATION TESTS ONLY"));
                //drp_Test.SelectedValue = "0";
            }
            else
            {
                lbl_Rad.Visible = false;
                drp_Test.Visible = true;

            }

        }
    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        if (lblUrl.Value == "true")
        {
            Response.Redirect("PrintPNOC.aspx");
        }
        else
        {
            imgBtnClose.Style.Add("cursor", "pointer");
            SC_DIV.Visible = false;
            lbl_Success.Text = "";
            ER1.Visible = false;
            DataColumn SAM = new DataColumn("SAM");
            Z.Columns.Add(SAM);
            DataColumn CID = new DataColumn("CID");
            Z.Columns.Add(CID);
            DataColumn PRD = new DataColumn("LAB");
            Z.Columns.Add(PRD);
            DataColumn Test = new DataColumn("Test");
            Z.Columns.Add(Test);
            DataColumn MODE = new DataColumn("MODE");
            Z.Columns.Add(MODE);
            DataColumn Remark = new DataColumn("Remark");
            Z.Columns.Add(Remark);
            foreach (GridViewRow Grow in grd_Analysis.Rows)
            {
                Label lbl_Sam = (Label)Grow.FindControl("lbl_Sam");
                HiddenField hdn_CID = (HiddenField)Grow.FindControl("hdn_CID");
                DropDownList drp_Mode = (DropDownList)Grow.FindControl("drp_Mode");
                DropDownList drp_Lab = (DropDownList)Grow.FindControl("drp_LabName");
                ListBox drp_Tests = (ListBox)Grow.FindControl("drp_Tests");
                Label lbl_Rad = (Label)Grow.FindControl("lbl_Rad");
                TextBox txt_Lab_Remark = (TextBox)Grow.FindControl("txt_Lab_Remark");
                if (drp_Lab.SelectedItem.Text != "-Select-" && drp_Mode.SelectedItem.Text != "-Select-" && (drp_Tests.SelectedItem != null || lbl_Rad.Visible != false))
                {
                    if (lbl_Rad.Visible == true)
                    {
                        Z.Rows.Add(lbl_Sam.Text, hdn_CID.Value.ToString(), drp_Lab.SelectedValue.ToString(), lbl_Rad.Text, drp_Mode.SelectedItem.Text, txt_Lab_Remark.Text);
                    }
                    else
                    {
                        Z.Rows.Add(lbl_Sam.Text, hdn_CID.Value.ToString(), drp_Lab.SelectedValue.ToString(), drp_Tests.SelectedItem.Text, drp_Mode.SelectedItem.Text, txt_Lab_Remark.Text);
                    }

                }
                else
                {
                    ER1.Visible = true;
                    lbl_ER1.Text = "PLEASE SELECT MODE OF DISPATCH, LABORATORY NAME AND TESTS TO PERFORM.";
                }

                if (txt_Lab_Remark.Enabled == true)
                {
                    if (txt_Lab_Remark.Text == "")
                    {
                        ER1.Visible = true;
                        lbl_ER1.Text = "PLEASE ENTER THE REMARK.";

                    }
                }
            }
            if (ER1.Visible == false)
                SubmitToLab();
        }
    }

    protected void btn_Forward_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        GridViewRow grow = (GridViewRow)btn.NamingContainer;
        Label lbl_Sam = (Label)grow.FindControl("lbl_Sam");
        HiddenField hdn_CID = (HiddenField)grow.FindControl("hdn_CID");
        DropDownList drp_Mode = (DropDownList)grow.FindControl("drp_Mode");
        DropDownList drp_Lab = (DropDownList)grow.FindControl("drp_LabName");
        ListBox drp_Tests = (ListBox)grow.FindControl("drp_Tests");
        TextBox txt_Lab_Remark = (TextBox)grow.FindControl("txt_Lab_Remark");
        Label lbl_Rad = (Label)grow.FindControl("lbl_Rad");
        if (drp_Lab.SelectedItem.Text != "-Select-" && drp_Mode.SelectedItem.Text != "-Select-" && (drp_Tests.SelectedItem != null || lbl_Rad.Visible != false))
        {
            //ER.Visible = false;

            if (txt_Lab_Remark.Enabled == true)
            {
                if (txt_Lab_Remark.Text == "")
                {
                    ER1.Visible = true;
                    lbl_ER1.Text = "PLEASE ENTER THE REMARK.";
                }
                else
                {
                    btn.Enabled = false;
                    drp_Mode.Enabled = false;
                    drp_Lab.Enabled = false;
                    //drp_Tests.Enabled = false;
                    ER1.Visible = false;
                    txt_Lab_Remark.Enabled = false;
                }
            }
            else
            {
                btn.Enabled = false;
                drp_Mode.Enabled = false;
                drp_Lab.Enabled = false;
                //drp_Tests.Enabled = false;
                ER1.Visible = false;
            }


        }
        else
        {
            //if (txt_Lab_Remark.Enabled == true)
            //{
            //    if (txt_Lab_Remark.Text == "")
            //    {
            //        ER1.Visible = true;
            //        lbl_ER1.Text = "PLEASE ENTER THE REMARK.";
            //    }
            //}

            ER1.Visible = true;
            lbl_ER1.Text = "PLEASE SELECT MODE OF DISPATCH, LABORATORY NAME AND TESTS TO PERFORM.";
        }
    }
    void SubmitToLab()
    {
        /// <summary>
        /// Purpose                     : To Assign Manual Lab By Inspector For These Sample ID's.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Dec 2012.
        /// Page                        : SampleSubmittoLabProcess.aspx
        /// </summary>

        int Count = Z.Rows.Count;
        string endUserRmk;
        if (txtEndUsesRemarksManu.Text == "")
        {
            endUserRmk = "";
        }
        else
        {
            endUserRmk = txtEndUsesRemarksManu.Text.Trim();
        }
        string Remark = null;
        Remark = txt_Remarks.Text.Trim();
        if (Count == grd_Analysis.Rows.Count)
        {
            InspectionOfficerClient client = new InspectionOfficerClient();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            CommonFunctions CF = new CommonFunctions();
            try
            {
                string[] ConsID = new string[Count];
                string[] SamID = new string[Count];
                string[] LabID = new string[Count];
                string[] Mode = new string[Count];
                string[] Tests = new string[Count];
                string[] TestList = new string[Count];
                string[] Remarks = new string[Count];
                int i = 0;

                if (Session["myTestToPerform"] != null)
                    Session.Remove("myTestToPerform");
                DataTable dtTest = new DataTable("TestToPerform");

                DataColumn TestToPerform = new DataColumn("TestToPerform", typeof(string));
                dtTest.Columns.Add(TestToPerform);

                Session["myTestToPerform"] = dtTest;

                foreach (GridViewRow Row in grd_Analysis.Rows)
                {
                    ListBox drp_Tests = (ListBox)Row.FindControl("drp_Tests");

                    foreach (ListItem lst in drp_Tests.Items)
                    {
                        if (lst.Selected == true)
                            dtTest.Rows.Add(lst.Text);
                    }
                }

                int index = 0;
                foreach (DataRow dr in Z.Rows)
                {
                    ConsID[index] = dr["CID"].ToString();
                    SamID[index] = dr["SAM"].ToString();
                    LabID[index] = dr["LAB"].ToString();
                    Mode[index] = dr["MODE"].ToString();
                    //Tests[index] = TestList[index].ToString();
                    //index++;
                    Tests[index] = dr["Test"].ToString();
                    Remarks[index++] = dr["Remark"].ToString();
                }

                DataSet dsTest = new DataSet();
                dsTest.Tables.Add(dtTest.Copy());
                string xmlTesttoPerform = dsTest.GetXml();

                // Created by nandan rai date 24/11/2015 using for return type dataset
                DataSet ds = new DataSet();
                client.Open();
                //int j = client.InsertLabManual_OLD(portID, SamID, ConsID, LabID, Mode, xmlTesttoPerform, "", Session["InspOfficerID"].ToString(), Remark, endUserRmk, TempLab.Text.ToString(),Remarks);
                //ds = client.InsertLabManual_OLD(portID, SamID, ConsID, LabID, Mode, xmlTesttoPerform, "", Session["AOID"].ToString(), Remark, endUserRmk, TempLab.Text.ToString(), Remarks);
                 ds= client.InsertLabManual_OLD(portID, SamID, ConsID, LabID, Mode, xmlTesttoPerform, "", Session["InspOfficerID"].ToString(), Remark, endUserRmk, TempLab.Text.ToString(), Remarks);
                client.Close();
                if (ds.Tables[0].Rows[0]["ErrorTable"].ToString() == "1")
                {
                    SC_DIV.Visible = true;
                    lbl_Success.Visible = true;
                    lbl_Success.Text = "SAMPLES FORWARDED TO LAB(S) SUCCESSFULLY";
                    ER1.Visible = false;
                    btn_Submit.Enabled = false;
                }
                else
                {
                    SC_DIV.Visible = false;
                    lbl_Success.Visible = false;
                    ER1.Visible = true;
                    lbl_ER1.Text = "ERROR OCCURRED : SAMPLES COULD NOT BE FORWARDED PLEASE TRY AGAIN LATER.";
                }
            }

            catch (Exception Ex)
            {
                ER1.Visible = true;
                lbl_ER1.Text = "ERROR OCCURRED : SAMPLES COULD NOT BE FORWARDED PLEASE TRY AGAIN LATER.";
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

    # endregion

    #region Automatic Laboratory Assignment For Inspector

    void AnalysisAndLabDetailsAuto()
    {
        /// <summary>
        /// Purpose                     : This code block used to Get the record and bind the dropdowns for spacial condition and labling.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            objProp.ConsignmentID = Session["ConsignmentID"].ToString();

            client.Open();
            ds = client.AnalysisAndLabDetailsAuto(objProp);
            client.Close();

            Session["LabList"] = ds.Tables[1];
            Session["TestList"] = ds.Tables[2];

            //grd_Analysis1.DataSource = ds.Tables[0];
            //grd_Analysis1.DataBind();

            if (ds.Tables[3].Rows.Count > 0)
            {
                tr_GVHUAL.Visible = true;
                tr_GVUAL.Visible = true;
                GV_UAL.DataSource = ds.Tables[3];
                GV_UAL.DataBind();
            }
            else
            {
                tr_GVHUAL.Visible = false;
                tr_GVUAL.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MessageST = Ex.Message + "On" + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageST, ssn);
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

    protected void grd_Analysis1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lbl_Sam1 = (Label)e.Row.FindControl("lbl_Sam1");
            if (lbl_Sam1.Text.Contains("[R]"))
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFC0CB");
            }
        }
    }

    //protected void btn_Forward1_Click(object sender, EventArgs e)
    //{
    //    Button btn = (Button)sender;
    //    GridViewRow grow = (GridViewRow)btn.NamingContainer;
    //    Label lbl_Sam = (Label)grow.FindControl("lbl_Sam");
    //    HiddenField hdn_CID = (HiddenField)grow.FindControl("hdn_CID1");
    //    DropDownList drp_Mode1 = (DropDownList)grow.FindControl("drp_Mode1");
    //    TextBox txtDate = (TextBox)grow.FindControl("txtDate");

    //    if (drp_Mode1.SelectedItem.Text != "-Select-" && txtDate.Text != "")
    //    {
    //        ER.Visible = false;
    //        lbl_ER.Text = "";
    //        btn.Enabled = false;
    //        drp_Mode1.Enabled = false;
    //        txtDate.Enabled = false;
    //    }
    //    else
    //    {
    //        ER.Visible = true;
    //        lbl_ER.Text = "PLEASE SELECT MODE OF DISPATCH AND DISPATCH DATE.";
    //    }
    //}
    //protected void btn_Submit1_Click(object sender, EventArgs e)
    //{
    //    imgBtnClose.Style.Add("cursor", "pointer");
    //    ER.Visible = false;
    //    lbl_ER.Text = "";
    //    SC_DIV1.Visible = false;
    //    lbl_Success1.Text = "";

    //    DataColumn SAM = new DataColumn("SAM");
    //    Z.Columns.Add(SAM);
    //    DataColumn CID = new DataColumn("CID");
    //    Z.Columns.Add(CID);
    //    DataColumn PRD = new DataColumn("LAB");
    //    Z.Columns.Add(PRD);
    //    DataColumn Test = new DataColumn("Test");
    //    Z.Columns.Add(Test);
    //    DataColumn MODE = new DataColumn("MODE");
    //    Z.Columns.Add(MODE);
    //    DataColumn DisDate = new DataColumn("DisDate");
    //    Z.Columns.Add(DisDate);
    //    foreach (GridViewRow Grow in grd_Analysis1.Rows)
    //    {
    //        Label lbl_Sam1 = (Label)Grow.FindControl("lbl_Sam1");
    //        HiddenField hdn_CID1 = (HiddenField)Grow.FindControl("hdn_CID1");
    //        DropDownList drp_Mode1 = (DropDownList)Grow.FindControl("drp_Mode1");
    //        TextBox txtDate = (TextBox)Grow.FindControl("txtDate");

    //        if (drp_Mode1.SelectedItem.Text != "-Select-" && txtDate.Text != "")
    //        {
    //            Z.Rows.Add(lbl_Sam1.Text, hdn_CID1.Value.ToString(), "", "", drp_Mode1.SelectedItem.Text, txtDate.Text);
    //        }
    //        else
    //        {
    //            ER.Visible = true;
    //            lbl_ER.Text = "PLEASE SELECT MODE OF DISPATCH AND DATE OF DISPATCH.";
    //        }
    //    }
    //    SubmitToLab1();
    //    if (result == 1)
    //    {
    //        MPE1.Show();
    //    }
    //    if (result == 2)
    //    {
    //        tbl_New.Visible = true;
    //        ER.Visible = false;
    //        MPE1.Show();
    //    }
    //}

    //void SubmitToLab1()
    //{
    //    /// <summary>
    //    /// Purpose                     : To Assign Automatic Lab By Inspector For These Sample ID's.
    //    /// Created by                  : FICS Development Team
    //    /// Created on                  : Dec 2012
    //    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Dec 2012.
    //    /// Page                        : SampleSubmittoLabProcess.aspx
    //    /// </summary>

    //    int Count = Z.Rows.Count;

    //    string Rmrks1;
    //    if (txtEndUsesRemarksAuto.Text == "")
    //    {
    //        Rmrks1 = "";
    //    }
    //    else
    //    {
    //        Rmrks1 = txtEndUsesRemarksAuto.Text.Trim();
    //    }
    //    if (Count == grd_Analysis1.Rows.Count)
    //    {
    //        InspectionOfficerClient client = new InspectionOfficerClient();
    //        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    //        CommonFunctions CF = new CommonFunctions();
    //        try
    //        {
    //            string[] ConsID = new string[Count];
    //            string[] SamID = new string[Count];
    //            string[] Mode = new string[Count];
    //            string[] Tests = new string[Count];
    //            string[] DisDate = new string[Count];
    //            int index = 0;
    //            foreach (DataRow dr in Z.Rows)
    //            {
    //                ConsID[index] = dr["CID"].ToString();
    //                SamID[index] = dr["SAM"].ToString();
    //                Mode[index] = dr["MODE"].ToString();
    //                DisDate[index] = dr["DisDate"].ToString();
    //                Tests[index++] = dr["Test"].ToString();

    //            }
    //            client.Open();


    //            int j = client.InsertLabAuto(portID, SamID, ConsID, Mode, "", Session["InspOfficerID"].ToString(), txt_Remarks.Text, DisDate, Rmrks1);
    //            client.Close();

    //            BindAssignedLabGrid();
    //            if (j == 0)
    //            {
    //                result = 2;
    //            }
    //            else
    //            {
    //                result = 1;
    //            }
    //        }

    //        catch (Exception Ex)
    //        {
    //            result = 2;
    //            ER.Visible = true;
    //            lbl_ER.Text = "ERROR OCCURRED : SAMPLES COULD NOT BE FORWARDED PLEASE TRY AGAIN LATER.";
    //            string PageName = System.IO.Path.GetFileName(Request.Path);
    //            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
    //            string ssn = Session["USERTYPE"].ToString();
    //            LGN.Open();
    //            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
    //            LGN.Close();
    //        }
    //        finally
    //        {
    //            CF.WCFProxyHandlingContracts(ref client);
    //            CF.WCFProxyHandlingContracts(ref LGN);
    //        }
    //    }
    //}

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("SampleSubmittoLab.aspx");
        //ER.Visible = false;
        //lbl_ER.Text = "";
    }

    protected void btn_Cancel1_Click(object sender, EventArgs e)
    {
        Response.Redirect("SampleSubmittoLab.aspx");
    }

    protected void GV_Lab_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Lab.PageIndex = e.NewPageIndex;
        BindAssignedLabGrid();
    }

    # endregion

    public void BindAssignedLabGrid()
    {
        /// <summary>
        /// Purpose                     : To Bind Sample ID's Which Lab has Assigned For This Consignment ID.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Dec 2012.
        /// Page                        : SampleSubmittoLabProcess.aspx
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindAssignedLabGrid(Session["InspOfficerID"].ToString(), Session["ConsignmentID"].ToString());
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblMsg.Text = "";
                GV_Lab.DataSource = ds;
                GV_Lab.DataBind();
                tr_GV_Lab.Visible = true;
            }
            else
            {
                tr_GV_Lab.Visible = false;
                //ER.Visible = false;
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                GV_NLab.DataSource = ds.Tables[1];
                GV_NLab.DataBind();
                btnProcess.Visible = true;
                tr_GV_NLab.Visible = true;

                btnProcess.Visible = true;
            }
            else
            {
                tr_GV_NLab.Visible = false;
                btnProcess.Visible = false;

                btnProcess.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            //ER.Visible = true;
            //lbl_ER.Text = "ERROR OCCURRED WHILE LOADING THE PAGE : PAGE DIDN'T LOAD CORRECTLY";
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

    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("SampleSubmittoLab.aspx");
    }

    protected void btnProcess_click(object sender, EventArgs e)
    {
        AnalysisAndLabDetailsManual();
        Maunual_Div.Visible = true;
        //tbl_New.Visible = false;
    }
    protected void drp_LabName_SelectedIndexChanged(object sender, EventArgs e)
    {
        foreach (GridViewRow Row in grd_Analysis.Rows)
        {
            DropDownList drp_LabName = (DropDownList)Row.FindControl("drp_LabName");
            TextBox txt_Lab_Remark = (TextBox)Row.FindControl("txt_Lab_Remark");
            DropDownList drpdwn_Remark = (DropDownList)Row.FindControl("drpdwn_Remark");
            if (drp_LabName.SelectedValue == TempLab.Text.ToString())
            {
                drpdwn_Remark.Enabled = false;
                txt_Lab_Remark.Enabled = false;
            }
            else
            {
                drpdwn_Remark.Enabled = true;
                txt_Lab_Remark.Enabled = true;
            }
        }

    }

    protected void drpdwn_Remark_SelectedIndexChanged(object sender, EventArgs e)
    {
        foreach (GridViewRow Row in grd_Analysis.Rows)
        {
            DropDownList drpdwn_Remark = (DropDownList)Row.FindControl("drpdwn_Remark");
            TextBox txt_Lab_Remark = (TextBox)Row.FindControl("txt_Lab_Remark");
            if (drpdwn_Remark.SelectedValue == "3")
            {
                txt_Lab_Remark.Text = "";
                txt_Lab_Remark.Visible = true;
            }
            else if(drpdwn_Remark.SelectedValue == "1"|| drpdwn_Remark.SelectedValue == "2")
            {
                txt_Lab_Remark.Visible = false;
                txt_Lab_Remark.Text = drpdwn_Remark.SelectedItem.Text.ToString();
            }
        }

    }
    #region****** Added by jitendra as on 30.09.2015****************

    int CheckPNOC_status(string consid)
    {
        /// <summary>
        /// Purpose                     : List of Sample(s) to be Submitted to Laboratory.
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
                val = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString());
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
