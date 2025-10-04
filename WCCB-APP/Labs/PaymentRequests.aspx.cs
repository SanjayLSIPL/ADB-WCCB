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
using Laboratory;
using System.Data.SqlClient;
using FSSAI_ImportLogin;

public partial class Labs_PaymentRequests : System.Web.UI.Page
{
    string LabID;
    bool flag = false;
    string[] SampleID, ConsID;
    double Fee, Tax;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }

        if (Session["LabID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            LabID = Session["LabID"].ToString();
            if (!IsPostBack)
            {
                BindSampleForPayment();
            }

        }

    }



    void BindSampleForPayment()
    {
        /// <summary>
        /// Purpose                     : List of Tested Sample(s) for payment .
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {

            Client.Open();
            ds = Client.BindSampleForPayment(LabID);
            Client.Close();


            gv_Application.DataSource = ds;
            gv_Application.DataBind();

            if (ds.Tables[0].Rows.Count == 0)
            {
                row1.Visible = false;

            }


            drp_AOList.DataTextField = "AO";
            drp_AOList.DataValueField = "ID";
            drp_AOList.DataSource = ds.Tables[1];
            drp_AOList.DataBind();
            drp_AOList.Items.Insert(0, new ListItem("-Select-", "0"));

            hdnfee.Value = (ds.Tables[2].Rows[0]["TF"].ToString());
            hdnTax.Value = (ds.Tables[2].Rows[0]["ST"].ToString());
            Fee = Convert.ToDouble(hdnfee.Value);
            Tax = Convert.ToDouble(hdnTax.Value);
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;           
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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



    protected void btn_PaymentReq_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To update the payment.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            foreach (GridViewRow gvr in gv_Application.Rows)
            {
                CheckBox chk = (CheckBox)gvr.FindControl("Chkbx");
                if (chk.Checked == true)
                {
                    flag = true;
                    break;
                }
            }

            int i = 0, count = 0;
            if (flag == true)
            {
                if (drp_AOList.SelectedItem.Value == "0")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please select an Auhtorized Officer to whom the application for payment is to be sent.')", true);
                }
                else
                {
                    foreach (GridViewRow gvr in gv_Application.Rows)
                    {
                        CheckBox chk = (CheckBox)gvr.FindControl("Chkbx");
                        if (chk.Checked == true)
                        {
                            count++;
                        }
                    }
                    SampleID = new string[count];
                    ConsID = new string[count];

                    foreach (GridViewRow gvr in gv_Application.Rows)
                    {
                        CheckBox chk = (CheckBox)gvr.FindControl("Chkbx");

                        HiddenField hdnSamID = gvr.FindControl("hdnSamID") as HiddenField;
                        HiddenField hdnConID = gvr.FindControl("hdnConID") as HiddenField;

                        string lbl_SampleID = hdnSamID.Value;
                        string lbl_ConID = hdnConID.Value;
                        if (chk.Checked == true)
                        {
                            SampleID[i] = lbl_SampleID;
                            ConsID[i++] = lbl_ConID;
                        }
                    }
                    double TotalGrossPayment = Convert.ToDouble(hdnfee.Value) * SampleID.Length;
                    double TotalTax = (TotalGrossPayment * Convert.ToDouble(hdnTax.Value)) / 100;
                    double TotaleNetPayement = TotalGrossPayment + TotalTax;

                    LaboratoryClient client = new LaboratoryClient();
                    client.Open();
                    string AppID = client.NewPaymentApplication(SampleID, ConsID, LabID, drp_AOList.SelectedItem.Value.ToString(), TotaleNetPayement);

                    client.Close();

                    if (AppID == "1")
                    {
                        tbl_Main.Visible = false;
                        tbl_Msg.Visible = true;
                        SC_DIV.Visible = true;
                        lbl_Success.Text = "Payment request sent Successfully.";
                    }
                    

                }
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please select at least one sample.')", true);
            }
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;           
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    protected void lnk_ReturnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Labs/PaymentRequests.aspx");
    }

    protected void gv_Application_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Application.PageIndex = e.NewPageIndex;
        BindSampleForPayment();
    }
}
