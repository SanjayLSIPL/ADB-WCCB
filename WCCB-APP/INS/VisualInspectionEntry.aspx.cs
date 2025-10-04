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
using FSSAI_Officer;
using FSSAI_ImportLogin;

public partial class InspectionOfficer_VisualInspectionEntry : System.Web.UI.Page
{
    int x = 10, chkdate = 0;
    bool flag = false;
    string AppID, InspOfficerID;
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

        AppID = Session["AppID"].ToString();
        InspOfficerID = Session["InspOfficerID"].ToString();
        lbl_ConsignmentID.Text = AppID;
        if (!IsPostBack)
        {
            tblNotDone.Visible = false;
            bindApplicationMaster();
            if (Session["Sender"].ToString() == "1")
            {
                CHABasic.Visible = false;
            }
            DropdownBind();
            bindApplication();
            tblConfirm.Visible = false;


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

    private void bindApplicationMaster()
    {
        /// <summary>
        /// Purpose                     : To get all application for visual inspection. 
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
            client.Open();
            string HS = Session["HSCode"].ToString();
            string IT = Session["ItemC"].ToString();
            string ItemC = Session["ItemC"].ToString();
            ds = client.BindSampleForSumissionToLab(lbl_ConsignmentID.Text, HS.ToString(), ItemC);
            client.Close();
            BindLaboratory(ds.Tables[1]);
            BindTesttoPerform(ds.Tables[2]);
            BindSamplingNotDone(ds.Tables[3]);
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MessageST = Ex.Message + "On" + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time out";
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

    protected void btn_Submit_Click(object sender, EventArgs e)
    {

        /// <summary>
        /// Purpose                     : To Submit the application after fill al viaual inspection details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        try
        {
            TextBox[] txtArr = { txt_RemarksDamages, txt_RemarksLabeling, txt_RemarksPhy, txt_RemarksPhy, txt_RemarksSpclCond };
            foreach (TextBox T in txtArr)
            {
                if (T.Text == "")
                {
                    T.Text = "NA";
                }

            }
            DropDownList[] drp = { drpdwn_Damages, drpdwn_Labeling, drpdwn_PhysicalItems, drpdwn_SpclConditions, drpdwn_Packaging, drpdwn_PackagingConditions };
            foreach (DropDownList D in drp)
            {
                if (D.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please select a value for the following fields, 1.Special Conditions .Damages 3.Labeling 4.Physical Items')", true);
                    flag = true;
                    break;
                }
            }

            if (flag == false)
            {
                InsertVisualDetails();
            }

            if (x == 0)
            {

                //lbl_Confirm1.Visible = true;
                //lbl_Confirm1.Text = "Error Occurred : Details NOT Saved";
                tblConfirm.Visible = true;
                ER_DIV.Visible = true;
                trbtnback.Visible = false;
                lbl_ER.Text = "Error Occurred : Details NOT Saved";
            }
            else
            {
                if (flag == false)
                {
                    tbmain.Visible = false;
                    tblConfirm.Visible = true;
                    SC_DIV.Visible = true;
                    lbl_Success.Text = "Visual Inspection Details Saved SUCCESSFULLY.";
                    ER_DIV.Visible = false;
                    trbtnback.Visible = true;
                    tblbtnSub.Visible = false;


                    //ER_DIV.Visible = true;
                    //lbl_ER.Text = "Visual Inspection Details Saved SUCCESSFULLY.";
                    //SC_DIV.Visible = false;
                    //lbl_Confirm.Text = "Visual Inspection Details Saved SUCCESSFULLY.";
                    //lbl_Confirm.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    if (chkdate == 1)
                    {
                        tblConfirm.Visible = true;
                        ER_DIV.Visible = true;
                        lbl_ER.Text = "Sample Collection Date is mandatory fields.";
                        SC_DIV.Visible = false;
                        trbtnback.Visible = false;
                    }
                    else
                    {
                        tblConfirm.Visible = true;
                        ER_DIV.Visible = true;
                        lbl_ER.Text = "Remark and Date are mandatory fields.";
                        SC_DIV.Visible = false;
                        trbtnback.Visible = false;
                    }
                }

            }
        }
        catch (Exception ex)
        {
            //tbl_header.Visible = false;
            //tbl_Remarks.Visible = false;
            //tblhead.Visible = false;
            //tblEntry.Visible = false;
            //Tbl_cha.Visible = false;
            //Tbl_chaD.Visible = false;
            //Tbl_ConD.Visible = false;
            tblConfirm.Visible = true;
            //Tr_Sample.Visible = false;
            ER_DIV.Visible = true;
            lbl_ER.Text = "Error Occurred : Entry already Exists or Technical Error Occurred, <br/> Contact Program Vendor, Error Code(703)";
            SC_DIV.Visible = false;
            //lbl_Confirm.Text = "Error Occurred : Entry already Exists or Technical Error Occurred, <br/> Contact Program Vendor, Error Code(703)";
            //lbl_Confirm.ForeColor = System.Drawing.Color.Red;
        }
    }

    void InsertVisualDetails()
    {
        /// <summary>
        /// Purpose                     : This code block used to Insert Visual Details in the database.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (rblDecision.SelectedValue == "1")
            {
                string FromTime = drpHHFrom.SelectedValue + ":" + drpMMfrom.SelectedValue + " " + drpAPfrom.SelectedValue;
                DateTime fromTm = Convert.ToDateTime(FromTime);

                if (chkInspection.Checked == false)
                {

                    Client.Open();
                    CompositeDataTypes1 myprop1 = new CompositeDataTypes1();
                    myprop1.ConsignmentID = lbl_ConsignmentID.Text.ToString();
                    myprop1.InspOfficerID = Session["InspOfficerID"].ToString();
                    myprop1.SpecialConditions = drpdwn_SpclConditions.SelectedItem.Text;
                    myprop1.RemarksSpecialConditions = txt_RemarksSpclCond.Text.Replace("'", "''");
                    myprop1.Damages = drpdwn_Damages.SelectedItem.Text;
                    myprop1.RemarksDamages = txt_RemarksDamages.Text.Replace("'", "''");
                    myprop1.Labeling = drpdwn_Labeling.SelectedItem.Text;
                    myprop1.RemarksLabeling = txt_RemarksLabeling.Text.Replace("'", "''");
                    myprop1.PhysicalItems = drpdwn_PhysicalItems.SelectedItem.Text;
                    myprop1.RemarkPhysicalItems = txt_RemarksPhy.Text.Replace("'", "''");
                    myprop1.Remarks = txt_Remarks.Text.Replace("'", "''");
                    myprop1.PackingType = drpdwn_Packaging.SelectedItem.Text;
                    myprop1.PackingCondition = drpdwn_PackagingConditions.SelectedItem.Text;
                    myprop1.SamTime = fromTm.TimeOfDay.ToString();

                    if (txtDate.Text != "")
                    {
                        myprop1.SamDate = txtDate.Text;
                        x = Client.InsertVisual(myprop1);
                    }
                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please Enter Sample Collection Date .')", true);
                        flag = true;
                        chkdate = 1;
                    }

                    Client.Close();
                }
                else
                {
                    Client.Open();
                    CompositeDataTypes1 myprop1 = new CompositeDataTypes1();
                    myprop1.ConsignmentID = lbl_ConsignmentID.Text.ToString();
                    myprop1.InspOfficerID = Session["InspOfficerID"].ToString();
                    myprop1.SpecialConditions = drpdwn_SpclConditions.SelectedItem.Text;
                    myprop1.RemarksSpecialConditions = txt_RemarksSpclCond.Text.Replace("'", "''");
                    myprop1.Damages = drpdwn_Damages.SelectedItem.Text;
                    myprop1.RemarksDamages = txt_RemarksDamages.Text.Replace("'", "''");
                    myprop1.Labeling = drpdwn_Labeling.SelectedItem.Text;
                    myprop1.RemarksLabeling = txt_RemarksLabeling.Text.Replace("'", "''");
                    myprop1.PhysicalItems = drpdwn_PhysicalItems.SelectedItem.Text;
                    myprop1.RemarkPhysicalItems = txt_RemarksPhy.Text.Replace("'", "''");
                    myprop1.Remarks = txt_Remarks.Text.Replace("'", "''");
                    myprop1.PackingType = drpdwn_Packaging.SelectedItem.Text;
                    myprop1.PackingCondition = drpdwn_PackagingConditions.SelectedItem.Text;
                    myprop1.SamDate = txtDate.Text;
                    myprop1.SamTime = fromTm.TimeOfDay.ToString();

                    if (txtDate.Text != "")
                    {
                        myprop1.SamDate = txtDate.Text;
                        x = Client.InsertVisual(myprop1);
                        if (ValidateForm())
                        {
                            SubmitToLab();
                        }


                    }
                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please Enter Sample Collection Date .')", true);
                        flag = true;
                        chkdate = 1;
                    }
                     Client.Close();

                }


        
            }
            else
            {
                if (txt_Remarks.Text != "" && txtDateNotDone.Text != "")
                {
                    Client.Open();
                    int i = Client.SamplingNotDone(AppID.Trim(), txtDateNotDone.Text, InspOfficerID, txt_Remarks.Text);
                    Client.Close();

                    tblConfirm.Visible = true;
                   rblDecision.Visible = false;
                    Tbl_cha.Visible = false;
                    Tbl_ConD.Visible = false;
                    Tr_Sample.Visible = false;
                    tr_VSND.Visible = false;
                    tr_HSND.Visible = false;
                    tblNotDone.Visible = false;
                }
                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Remark and Date are mandatory fields.')", true);
                    flag = true;
                }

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
                ssn = "Time out";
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }

    private void SubmitToLab()
    {

        /// <summary>
        /// Purpose                     : This code block used to Insert the details which forword to LAB.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

            if (Session["myTestToPerform"] != null)
                Session.Remove("myTestToPerform");
            DataTable dtTest = new DataTable("TestToPerform");

            DataColumn TestToPerform = new DataColumn("TestToPerform", typeof(string));
            dtTest.Columns.Add(TestToPerform);

            Session["myTestToPerform"] = dtTest;


            foreach (ListItem lst in lstTesttoPerform.Items)
            {
                if (lst.Selected == true)
                    dtTest.Rows.Add(lst.Text);
            }

            string[] SamID = new string[gvSampleDetails.Rows.Count];

            int index = 0;
            foreach (GridViewRow row in gvSampleDetails.Rows)
            {
                SamID[index++] = row.Cells[0].Text;
            }

            DataSet dsTest = new DataSet();
            dsTest.Tables.Add(dtTest.Copy());
            string xmlTesttoPerform = dsTest.GetXml();


            client.Open();
            int i = client.ForwardSampletoLab(SamID, AppID.Trim(), drpLabs.SelectedValue, drpTranportMode.SelectedItem.Text, Txt_DateDispatch.Text.ToString(), InspOfficerID, xmlTesttoPerform, txtRemarks.Text);
            client.Close();
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MessageST = Ex.Message + "On" + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time out";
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
        }

    }

    bool ValidateForm()
    {
        /// <summary>
        /// Purpose                     : This Code block used to validate the form before insert details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        bool flag = true;
        lblMsg.Text = "";
        if (drpLabs.SelectedIndex == 0)
        {
            flag = false;
            //lblInsErr.Visible = true;
            //lblInsErr.ToolTip = "Select Laboratory.";
        }
        else
        {
            //lblInsErr.Visible = false;
        }
        bool Select = false;
        foreach (ListItem lst in lstTesttoPerform.Items)
        {
            if (lst.Selected == true)
            {
                Select = true;
            }
        }

        if (!Select)
        {
            flag = false;
            lblErrTesttoPerform.Text = "Select Test to Perform";
        }
        else
            lblErrTesttoPerform.Text = "";

        return flag;
    }

    protected void lnk_Back_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to redirect to the updateVisualInsp.aspx page.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        Response.Redirect("~/INS/updateVisualInsp.aspx");
    }

    void DropdownBind()
    {
        /// <summary>
        /// Purpose                     : This code block used to Get the record and bind the dropdowns for spacial condition and labling.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {

            Client.Open();
            ds = Client.BindDropDowns();
            drpdwn_SpclConditions.DataSource = ds.Tables[0];
            drpdwn_SpclConditions.DataTextField = "ITEM";
            drpdwn_SpclConditions.DataValueField = "VALUE";
            drpdwn_SpclConditions.DataBind();
            drpdwn_SpclConditions.Items.Insert(0, "-Select-");
            drpdwn_SpclConditions.SelectedValue = "1";

            drpdwn_Labeling.DataSource = ds.Tables[1];
            drpdwn_Labeling.DataTextField = "ITEM";
            drpdwn_Labeling.DataValueField = "VALUE";
            drpdwn_Labeling.DataBind();
            drpdwn_Labeling.Items.Insert(0, "-Select-");
            drpdwn_Labeling.SelectedValue = "1";

            Client.Close();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }
    void bindApplication()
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

            client.Open();

            ds = client.BindAppDetailsForAppointinInspOfficer(AppID, "");
            client.Close();
            //BindMaster(ds.Tables[0]);
            BindSampleDetals(ds.Tables[0]);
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

    void BindMaster(DataTable dt)
    {

    }

    void BindSampleDetals(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : This code block used to bind the gridview .
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        gvSampleDetails.DataSource = dt;
        gvSampleDetails.DataBind();
    }

    protected void chkInspection_CheckedChanged(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to hode and show table row at inspection cheched chage.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        bindApplicationMaster();
        if (chkInspection.Checked == true)
        {
            Tr_Forward.Visible = true;
        }
        else
        {
            Tr_Forward.Visible = false;
        }
    }

    void BindLaboratory(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : This code block used to hode and show table row at inspection cheched chage.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            drpLabs.DataSource = dt;
            drpLabs.DataTextField = "LabName";
            drpLabs.DataValueField = "LabID";
            drpLabs.DataBind();
            drpLabs.Items.Insert(0, new ListItem("-Select-", "0"));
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

        }
    }

    void BindTesttoPerform(DataTable dt)
    {
        /// <summary>
        /// Purpose                     : This code block used to bind list of test to perform in the dropdown.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>
        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            lstTesttoPerform.DataSource = dt;
            lstTesttoPerform.DataTextField = "TestType";
            lstTesttoPerform.DataValueField = "TestTypeID";
            lstTesttoPerform.DataBind();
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

        }

    }

    void BindSamplingNotDone(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            tr_HSND.Visible = true;
            tr_VSND.Visible = true;
          
        }
        else
        {
            tr_HSND.Visible = false;
            tr_VSND.Visible = false;
        }
    }


    protected void rblDecision_SelectedIndexChanged(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Hide and show table at the radio button check and uncheck.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (rblDecision.SelectedValue == "0")
            {
                chkInspection.Checked = false;
                chkInspection.Visible = true;
                txt_Remarks.Enabled = true;
                tblNotDone.Visible = true;
                Tr_Sample.Visible = false;
                row.Visible = false;

            }
            else
            {

                chkInspection.Visible = true;
                txt_Remarks.Enabled = false;
                tblNotDone.Visible = false;
                Tr_Sample.Visible = true;
                Tr_Forward.Visible = false;
                row.Visible = true;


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
                ssn = "Time out";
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
        }

    }
    protected void gvSampleDetails_DataBound(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to merge cell of the gridview.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 19-10-2012
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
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

                if (DL_Row.Cells[3].Text == DL_PreviousRow.Cells[3].Text)
                {
                    if (DL_PreviousRow.Cells[3].RowSpan < 2)
                    {
                        DL_Row.Cells[3].RowSpan = 2;
                    }
                    else
                    {
                        DL_Row.Cells[3].RowSpan = DL_PreviousRow.Cells[3].RowSpan + 1;
                    }
                    DL_PreviousRow.Cells[3].Visible = false;

                }


            }
            #endregion
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MessageST = Ex.Message + "On" + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time out";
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
        }
    }
    protected void lnk_ReturnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/INS/updateVisualInsp.aspx");
    }
}
