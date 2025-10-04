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
using FSSAI_ImportLogin;
using System.Globalization;
using FSSAI_Officer;
using InspectionOfficer;

public partial class AO_ForwardSecondToLab : System.Web.UI.Page
{
    DataTable Z = new DataTable();
    CompositeDataTypes1 objProp = new CompositeDataTypes1();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            AnalysisAndLabDetailsManual();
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

 
    void AnalysisAndLabDetailsManual()
    {
        /// <summary>
        /// Purpose                     : To get the details of Analysis and lab details manual.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            objProp.QType = "6";
            objProp.ConsignmentID = Session["SecCID"].ToString();
            objProp.ItemCode = Session["SecItemCode"].ToString();

            client.Open();
            ds = client.GetSampleDtlsforSubToLab(objProp);
            client.Close();

            ViewState["LabList"] = ds.Tables[1];
            ViewState["TestList"] = ds.Tables[2];

            if (ds.Tables[0].Rows.Count > 0)
            {
                grd_Analysis.DataSource = ds.Tables[0];
                grd_Analysis.DataBind();
            }
            else
            {
                grd_Analysis.DataSource = null;
                grd_Analysis.DataBind();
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
           DataTable Lab = (DataTable)ViewState["LabList"];
           DataTable Test = (DataTable)ViewState["TestList"];
            DropDownList drp_Lab = (DropDownList)e.Row.FindControl("drp_LabName");
            ListBox drp_Test = (ListBox)e.Row.FindControl("drp_Tests");
            drp_Lab.DataSource = Lab;
            drp_Lab.DataTextField = Lab.Columns["LNM"].ToString();
            drp_Lab.DataValueField = Lab.Columns["LID"].ToString();
            drp_Lab.DataBind();
            drp_Lab.Items.FindByValue(Session["LabID"].ToString()).Selected = true;
            drp_Lab.Items.Insert(0, new ListItem("-Select-"));

            drp_Test.DataSource = Test;
            drp_Test.DataTextField = Test.Columns["TNM"].ToString();
            drp_Test.DataValueField = Test.Columns["TID"].ToString();
            drp_Test.DataBind();
            drp_Test.Items.Insert(0, new ListItem("-Select-"));

            
       }
    }

    protected void drp_LabName_SelectedIndexChanged(object sender, EventArgs e)
    {
        foreach (GridViewRow Row in grd_Analysis.Rows)
        {
            DropDownList drp_LabName = (DropDownList)Row.FindControl("drp_LabName");
            TextBox txt_Lab_Remark = (TextBox)Row.FindControl("txt_Lab_Remark");
            if (drp_LabName.SelectedValue == TempLab.Text.ToString())
            {
                txt_Lab_Remark.Enabled = false;
            }
            else
            {
                txt_Lab_Remark.Enabled = true;
            }
        }

    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {

        /// <summary>
        /// Purpose                     : To insert the lab analysis details
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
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
            if (drp_Lab.SelectedItem.Text != "-Select-" && drp_Mode.SelectedItem.Text != "-Select-" && (drp_Tests.SelectedItem != null))
            {
                
                    Z.Rows.Add(lbl_Sam.Text, hdn_CID.Value.ToString(), drp_Lab.SelectedValue.ToString(), drp_Tests.SelectedItem.Text, drp_Mode.SelectedItem.Text, txt_Lab_Remark.Text);
                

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
        string endUserRmk = null, remark = null;
        if (txtEndUsesRemarksManu.Text == "")
        {
            endUserRmk = "";
        }
        else
        {
            endUserRmk = txtEndUsesRemarksManu.Text.Trim();
        }
        remark = txt_Remarks.Text.Trim();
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

                client.Open();
                int j = client.ForwardSecondSample(Session["PortID"].ToString(), SamID, ConsID, LabID, Mode, xmlTesttoPerform, "", Session["AOID"].ToString(), remark, endUserRmk, TempLab.Text.ToString(), Remarks);
                client.Close();

                if (j == 1)
                {
                    SC_DIV.Visible = true;
                    lbl_Success.Text = "SAMPLES FORWARDED TO LAB(S) SUCCESSFULLY";
                    ER1.Visible = false;
                }

                else { ER1.Visible = true; lbl_ER1.Text = "ERROR OCCURRED : SAMPLES COULD NOT BE FORWARDED PLEASE TRY AGAIN LATER."; }
               
                btn_Submit.Enabled = false;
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


    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/AO/Samplesnotfitforanalysis.aspx");
    }
}