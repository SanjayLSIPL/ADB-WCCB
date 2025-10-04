using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using AdminReport;
using CHA;
using System.Web.Services;

public partial class TempConsignment_Details : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (rbtn_applicant.SelectedItem.Text == "Importer")
        {
            trcha.Visible = false;
            txt_CHACode.Text = "";
            ViewState["LicenseNo"] = txtIE_Code.Text.Trim();
        }
        else
        {
            trcha.Visible = true;
            ViewState["LicenseNo"] = txt_CHACode.Text.Trim();

        }
        if (!IsPostBack)
        {
            BindDDL();
            tblmain.Visible = false;
            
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

    protected void BindDDL()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the Food country master.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 14/06/2016
        /// </summary>
        DataSet ds_ddl = new DataSet();
        AdminReportClient client = new AdminReportClient();
        ReportProp objRep = new ReportProp();
        try
        {
            client.Open();
            ds_ddl = client.SelectFood_Country_Master();
            client.Close();


            drp_Scountry.DataSource = ds_ddl;
            drp_Scountry.DataTextField = "Country_Name";
            drp_Scountry.DataValueField = "Country_Code";
            drp_Scountry.DataBind();
            drp_Scountry.Items.Insert(0, new ListItem("--Select Food Country--", ""));

            ddl_source_country.DataSource = ds_ddl;
            ddl_source_country.DataTextField = "Country_Name";
            ddl_source_country.DataValueField = "Country_Code";
            ddl_source_country.DataBind();
            ddl_source_country.Items.Insert(0, new ListItem("--Select Food Country--", ""));

            ddlUpdate_Source_Country.DataSource = ds_ddl;
            ddlUpdate_Source_Country.DataTextField = "Country_Name";
            ddlUpdate_Source_Country.DataValueField = "Country_Code";
            ddlUpdate_Source_Country.DataBind();
            ddlUpdate_Source_Country.Items.Insert(0, new ListItem("--Select Food Country--", ""));



        }
        catch (Exception ex)
        {
        }
        finally
        {
            ds_ddl.Dispose();
        }

    }
    void GetRefNo()
    {
        /// <summary>
        /// Purpose                     : This function is used to get all reference number.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        //FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        DateTime dt = new DateTime();
        dt = DateTime.Now;
        try
        { 
            if (Session["RID"] == null || Session["RID"].ToString() == "")
            {
                client.Open();
                ds = client.Get_RefNo(ViewState["LicenseNo"].ToString());
                client.Close();
                if (ds.Tables[0].Rows.Count > 0)
                {

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0][0])))
                    {
                        string[] refno = new string[ds.Tables[0].Rows.Count];
                        int b = 0;

                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            refno[b] = row[0].ToString();
                            b++;
                        }
                        Array.Sort(refno);
                        Array.Reverse(refno);
                        string RN = refno[0].ToString();
                        RN = (int.Parse(RN.Substring(3, 2)) + 1).ToString();
                        string initial = "";
                        for (int i = 2; i > RN.Length; i--)
                        {
                            initial += "0";
                        }
                        Hdn_RefNo.Value = "CON" + initial + RN + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + dt.Millisecond.ToString();

                    }
                    else
                    {
                        Hdn_RefNo.Value = "CON01" + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + dt.Millisecond.ToString();
                    }
                }
                else
                {
                    Hdn_RefNo.Value = "CON01" + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + dt.Millisecond.ToString();
                }
            }
            else
            {
                Hdn_RefNo.Value = Session["RID"].ToString();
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
           // CF.WCFProxyHandlingContracts(ref client);
           // CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This Function is used to insert the consignment details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 14/06/2016
        /// </summary>
        AdminReportClient client = new AdminReportClient();
        ReportProp objreportprop = new ReportProp();
        DataSet ds_insert = new DataSet();

        //if (CheckBOE(txtBoE.Text, drpdwn_PortofEntry.SelectedValue, txtIGMNo.Text, txtBOEDateGA.Text) == true)
        //{
        //    Div2.Visible = true;
        //    lblAppMsg.Visible = true;
        //    lblAppMsg.Text = "Bill Of Entry Num. Exist Please Try Another One.";
        //    txtBOEGA.Text = string.Empty;
        //    txtBOEGA.Focus();
        //}

        try
        {
            objreportprop.CHA_IECode = txt_CHA.Text;
            objreportprop.IECode = txt_Iecode.Text;
            objreportprop.Hscode = txt_HSCode.Text;
            objreportprop.Country = ddl_source_country.SelectedItem.Value;
            objreportprop.Manf_Name = txtManf.Text.ToString();

            client.Open();
            ds_insert = client.Insert_Consignment_details_master(objreportprop);
            client.Close();
            string scope = ds_insert.Tables[0].Rows[0]["Scope"].ToString();
            reset();
            lblmsg.Text = "The New Consignment ID :" + "  " + scope.ToString() + "  " + "has been entered Successfully!!";
        }
        catch (Exception ex)
        {
        }
        finally
        {
            ds_insert.Dispose();
        }
    }

    void reset()
    {
        /// <summary>
        /// Purpose                     : This Function is used to reset the page control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 14/06/2016
        /// </summary>
        txt_CHA.Text = "";
        txt_Iecode.Text = "";
        txt_HSCode.Text = "";
        ddl_source_country.SelectedValue = "";
    }

    protected void btnLab_Submit_Click(object sender, EventArgs e)
    {
        AdminReportClient client = new AdminReportClient();
        ReportProp objreportprop = new ReportProp();
        DataSet ds_insert_Lab = new DataSet();
        try
        {
            objreportprop.Id = txtlab_consID.Text;
            objreportprop.Result = ddllab_result.SelectedItem.Text;
            objreportprop.Hscode = ddlLab_HSCode.SelectedItem.Text;

            if (ddlLab_HSCode.SelectedValue != "")
            {
                client.Open();
                ds_insert_Lab = client.Insert_SampleAckByLab(objreportprop);
                client.Close();

                lblLab_msg.Text = "Sample Details For this Consignment has been Updated Successfully!!";
            }
            else
            {
                string jScript;
                jScript = "<script>alert ('Please Enter the HSCode')</script>";
                Page.RegisterStartupScript("keyClientBlock", jScript);
            }
        }
        catch (Exception ex)
        {
        }
        finally
        {
            txtlab_consID.Text = "";
            ddllab_result.SelectedValue = "";
            ddlLab_HSCode.SelectedValue = "";
            ds_insert_Lab.Dispose();
        }
    }

    protected void txtlab_consID_TextChanged(object sender, EventArgs e)
    {
        AdminReportClient client = new AdminReportClient();
        DataSet ds = new DataSet();
        try
        {
            if(!string.IsNullOrEmpty(txtlab_consID.Text))
            {
                client.Open();
                ds = client.Bind_ddl_HsCode_Lab(txtlab_consID.Text);
                client.Close();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblLab_msg.Text = "";
                    hscode.Visible = true;
                    lbllab_consID.Visible = false;
                    ddlLab_HSCode.Visible = true;

                    ddlLab_HSCode.DataSource = ds;
                    ddlLab_HSCode.DataTextField = "HSCode";
                    ddlLab_HSCode.DataValueField = "HSCode";
                    ddlLab_HSCode.DataBind();
                    ddlLab_HSCode.Items.Insert(0, new ListItem("--Select HSCode--", ""));
                }
                else
                {
                    lbllab_consID.Text = "Please Enter the Valid Consignment Id";
                }

            }
            else
            {
                lbllab_consID.Text = "Please Enter the Consignment Id";
            }
        }
        catch (Exception ex)
        {
        }
        finally
        {
            ds.Dispose();
        }
    }

    protected void txtupdate_consID_TextChanged(object sender, EventArgs e)
    {
        AdminReportClient client = new AdminReportClient();
        DataSet ds = new DataSet();
        try
        {
            if (!string.IsNullOrEmpty(txtupdate_consID.Text))
            {
                client.Open();
                ds = client.Bind_ddl_HsCode_Lab(txtupdate_consID.Text);
                client.Close();                

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblUpdate_msg.Text = "";
                    HSCode_Update.Visible = true;
                    lblupdate_consID.Visible = false;
                    ddlUpdate_HSCode.Visible = true;

                    ddlUpdate_HSCode.DataSource = ds;
                    ddlUpdate_HSCode.DataTextField = "HSCode";
                    ddlUpdate_HSCode.DataValueField = "HSCode";
                    ddlUpdate_HSCode.DataBind();
                    ddlUpdate_HSCode.Items.Insert(0, new ListItem("--Select HSCode--", ""));

                    ddlUpdate_Source_Country.SelectedItem.Value = ds.Tables[1].Rows[0]["Country_Code"].ToString();
                    ddlUpdate_Source_Country.SelectedItem.Text = ds.Tables[1].Rows[0]["Country_Name"].ToString();
                }
                else
                {
                    lblupdate_consID.Text = "Please Enter the Valid Consignment Id";
                }

            }
            else
            {
                lblupdate_consID.Text = "Please Enter the Consignment Id";
            }
        }
        catch (Exception ex)
        {
        }
        finally
        {
            ds.Dispose();
        }
    }

    protected void btnUpdate_Submit_Click(object sender, EventArgs e)
    {

        AdminReportClient client = new AdminReportClient();
        ReportProp objreportprop = new ReportProp();
        DataSet ds_update_con = new DataSet();
        try
        {
            objreportprop.Id = txtupdate_consID.Text;
            objreportprop.Hscode = ddlUpdate_HSCode.SelectedItem.Text;
            objreportprop.HsCode_New = txtUpdate_HSCode_New.Text;
            objreportprop.IECode = txtUpdate_IECode_New.Text;
            objreportprop.Food_Country_Origin = ddlUpdate_Source_Country.SelectedItem.Value;

            if (ddlUpdate_HSCode.SelectedValue != "" && ddlUpdate_Source_Country.SelectedValue != "")
            {
                client.Open();
                ds_update_con = client.Update_HSCode(objreportprop);
                client.Close();

                lblUpdate_msg.Text = "Update For this Consignment has been Updated Successfully!!";
            }
            else
            {
                string jScript;
                jScript = "<script>alert ('Please Enter the HSCode & Source_Country')</script>";
                Page.RegisterStartupScript("keyClientBlock", jScript);
            }
        }
        catch (Exception ex)
        {
        }
        finally
        {
            txtupdate_consID.Text = "";
            ddlUpdate_HSCode.SelectedValue = "";
            ddlUpdate_Source_Country.SelectedItem.Text = "";
            txtUpdate_HSCode_New.Text = "";
            txtUpdate_IECode_New.Text = "";

            ds_update_con.Dispose();
        }
    }
    protected void rbtn_applicant_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtn_applicant.SelectedItem.Text == "Importer")
        {
            trcha.Visible = false;
            txt_CHACode.Text = "";
            ViewState["LicenseNo"] = "";
        }
        else
            trcha.Visible = true;

    }
    protected void btnTempSubmit_Click(object sender, EventArgs e)
    {
        AdminReportClient client = new AdminReportClient();
        ReportProp objreportprop = new ReportProp();
        DataSet ds_insert = new DataSet();

        

        if (CheckBOE(txtBoE.Text, Session["PortID"].ToString(), txtIGM.Text, txtBOEDate.Text) == true)
        {

            //Div2.Visible = true;
            lblmsg1.Visible = true;
            lblmsg1.Text = "Bill Of Entry No. Already Exists!!";
            txtBoE.Text = string.Empty;
            txtIGM.Text = string.Empty;
            txtBOEDate.Text = string.Empty;
            txtBoE.Focus();
            //Form.DefaultFocus = "txtBOEGA";


        }
        else if (CheckCustomBOE() == true)
        {
            //Div2.Visible = true;
            lblmsg1.Visible = true;
            lblmsg1.Text = "Bill Of Entry No. Already Exists in a Draft Application!!";
            txtBoE.Text = string.Empty;
            txtIGM.Text = string.Empty;
            txtBOEDate.Text = string.Empty;
            txtBoE.Focus();
            //Form.DefaultFocus = "txtBOEGA";
        }
        else if (rbtn_applicant.SelectedItem.Text == "CHA" && CheckCHALic(txt_CHACode.Text.Trim()) == false)
        {
            lblmsg1.Visible = true;
            lblmsg1.Text = "CHA not registered in FICS! Pls advise CHA for self registration.";
            txt_CHACode.Text = string.Empty;
            txt_CHACode.Focus();
        }
        else if (rbtn_applicant.SelectedItem.Text == "Importer" && CheckImporterLic(txtIE_Code.Text.Trim()) == false)
        {
            lblmsg1.Visible = true;
            lblmsg1.Text = "Importer not registered in FICS! Pls advise Importer for self registration.";
            txt_CHACode.Text = string.Empty;
            txt_CHACode.Focus();
        }
        else
        {
            try
            {
                if (rbtn_applicant.SelectedItem.Text == "Importer")
                {
                    trcha.Visible = false;
                    ViewState["LicenseNo"] = txtIE_Code.Text.Trim();
                }
                else
                {
                    trcha.Visible = true;
                    ViewState["LicenseNo"] = txt_CHACode.Text.Trim();
                    
                }
                GetRefNo();
                objreportprop.CHA_IECode = txt_CHACode.Text;
                objreportprop.IECode = txtIE_Code.Text;
                objreportprop.Port = Session["PortID"].ToString();
                objreportprop.CreatedBy = ViewState["LicenseNo"].ToString();
                objreportprop.ConRefNo = Hdn_RefNo.Value;
                objreportprop.BillOfEntry = txtBoE.Text;
                objreportprop.Country = drp_Scountry.SelectedItem.Value;
                objreportprop.BoEDt = txtBOEDate.Text.Trim();
                objreportprop.AOID = Session["AOID"].ToString();
                objreportprop.IGM = txtIGM.Text;

                client.Open();
                ds_insert = client.Insert_TempConsignment_details_master(objreportprop);
                client.Close();
                string scope = ds_insert.Tables[0].Rows[0]["Scope"].ToString();
                reset();
                //lblmsg1.Text = "The New Consignment ID :" + "  " + scope.ToString() + "  " + "has been entered Successfully!!";
                lblmsg1.Text = "New Draft Application Created Successfully with Ref No. :" + "  " + scope.ToString() + "!!";
            }
            
            catch (Exception ex)
            {
            }
            finally
            {
                ds_insert.Dispose();
            }
        }
    }

    [WebMethod]
    public static bool CheckBOE(string strBOE, string POE, string IGMNO, string BOEDt)
    {
        CHAClient client = new CHAClient();
        client.Open();
        bool boolFlag = client.CheckDuplicateBOE(strBOE, POE, IGMNO, BOEDt);
        client.Close();
        return boolFlag;
    }

    bool CheckCustomBOE()// To check duplicate BOE in draft applications
    {
        bool boolFlag;
        CHAClient client = new CHAClient();
        client.Open();
        boolFlag = client.Check_DupliacteBoE_Draft(txtBoE.Text, Session["PortID"].ToString(), txtIGM.Text, txtBOEDate.Text);
        client.Close();
        return boolFlag;
    }
    public static bool CheckCHALic(string licno)
    {
        CHAClient client = new CHAClient();
        client.Open();
        bool boolFlag = client.GetCHALicenseExist(licno);
        client.Close();
        return boolFlag;
    }
    public static bool CheckImporterLic(string licno)
    {
        CHAClient client = new CHAClient();
        client.Open();
        bool boolFlag=true;

        if (client.Check_ImporterMaster(licno).Tables[0].Rows.Count == 0)
        {  
            boolFlag = false; 
        }
        else
        {
            boolFlag=true;
        }
        
        client.Close();
        return boolFlag;
    }


}