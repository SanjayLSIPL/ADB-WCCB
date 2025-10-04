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
using System.Data.SqlClient;
using CHA;
using FSSAI_ImportLogin;

public partial class CHA_List_Payment : System.Web.UI.Page
{
    DataSet ds;
    double Total = 0;
    double TotalPayment = 00;
    double VIFee = 00;
    int NoofSample = 0;
    string ServiceTax = "";
    string LicenseNo;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["LicenseNo"] != null)
        {
            LicenseNo = Session["LicenseNo"].ToString();
        }

        BtnClose.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", BtnClose.UniqueID, "");
        HypOnline.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", HypOnline.UniqueID, "");
        HypDemand.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", HypDemand.UniqueID, "");
        if(!IsPostBack)
        {
            BindAppForPayment();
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

    void BindAppForPayment()
    {

        /// <summary>
        /// Purpose                     : This function is used to bind Bind Application For Payment.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            ds = client.BindApplicationForPayment(LicenseNo, "");
            client.Close();
            if (ds.Tables.Count > 0) // created by nandan rai (21/08/2015) add only if condition  if (ds.Tables.Count > 0)
            {
                Session["dtGrid"] = ds.Tables[1];
                GV_Payment.DataSource = ds.Tables[0];
                GV_Payment.DataBind();
                if (ds.Tables.Count > 1)// created by nandan rai (21/08/2015) add only if condition  if (ds.Tables.Count > 1)
                {
                    if (ds.Tables[2].Rows.Count > 0)//// created by nandan rai (21/08/2015) add only if condition  if (ds.Tables[2].Rows.Count > 0)
                    {
                        Cost.Value = ds.Tables[2].Rows[0][0].ToString();
                        Tax.Value = ds.Tables[2].Rows[0][1].ToString();
                    }// end nandan rai
                }// end nandan rai
            }// end nandan rai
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

    protected void GV_Payment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int TS = 0;
        double TC = 0;
        double STX = 0;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvSampleDetails = (GridView)e.Row.FindControl("gvSampleDetails");
            HiddenField AppType = (HiddenField)e.Row.FindControl("AppType");
            HiddenField AOflag = (HiddenField)e.Row.FindControl("hdnAOflag");
            HiddenField Createdby = (HiddenField)e.Row.FindControl("hdn_by");
            HiddenField hdnSTax = (HiddenField)e.Row.FindControl("hdnSTax");
            Label lblAppNum = (Label)e.Row.FindControl("lblAppNum");
            

            LinkButton lnkProcess1 = (LinkButton)e.Row.FindControl("lnkProcess"); ;
            HiddenField hdnAOflagPay1 = (HiddenField)e.Row.FindControl("hdnAOflagPay");

            //string lblAppNum = ds.Tables[0].Rows[e.Row.RowIndex]["ConsignmentID"].ToString();//e.Row.Cells[1].Text;

            //************** added by Jitendra as on 22-04-2014*************************/

            HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnstatus");
            HiddenField hdnTransId = (HiddenField)e.Row.FindControl("hdnTransId");
            LinkButton lnkVerify = (LinkButton)e.Row.FindControl("lnkVerify");
            HiddenField hdnResponseCode = (HiddenField)e.Row.FindControl("hdnResponseCode");
            HiddenField VerifyMinute = (HiddenField)e.Row.FindControl("hdnVerifyMinute");
            //HiddenField hdnVerifyCount = (HiddenField)e.Row.FindControl("hdnVerifyCount");

            //**************Added By Jitendra as on 15.01.2016*************************//
            lnkProcess1.Enabled = true;
            lnkVerify.Enabled = true;
            LinkButton lnkEnterBOE = (LinkButton)e.Row.FindControl("lnkEnterBOE");
            HiddenField hdnPADR = (HiddenField)e.Row.FindControl("hdnPADR");
            HiddenField hdnPADR_Status = (HiddenField)e.Row.FindControl("hdnPADR_Status");
            Label lblBoeBrk = (Label)e.Row.FindControl("lblBoEBrk");
            Label lblBrk = (Label)e.Row.FindControl("lblBrk");
            lnkEnterBOE.Enabled = true;
            //if (lnkEnterBOE.Text == "Enter BOE")
               
            if (!string.IsNullOrEmpty(Convert.ToString(hdnPADR)))
            {
                if (hdnPADR.Value == "Y" && (hdnPADR_Status.Value == "Submit" || hdnPADR_Status.Value == "N/A"))
                {
                    lnkEnterBOE.Visible = true;
                    lnkProcess1.Enabled = false;
                    lnkVerify.Enabled = false;
                }
   
                 else
                {
                    lnkEnterBOE.Visible = false;
                    lnkProcess1.Enabled = true;
                    lnkVerify.Enabled = true;
                    lblBoeBrk.Visible = false;
                }

            }
            else
            {
                lnkEnterBOE.Visible = false;
                lnkProcess1.Enabled = true;
                lnkVerify.Enabled = true;
                lblBoeBrk.Visible = false;
            }

            //*********************End*************************************************//
            CheckPaymentTimeSatus(lblAppNum.Text);



            if (!string.IsNullOrEmpty(hdnTransId.Value) )
            {
                if(string.IsNullOrEmpty(hdnResponseCode.Value) || hdnResponseCode.Value.Trim() != "0")
                {
                    UpdateVIFee(lblAppNum.Text);
                }

            }



            if (!string.IsNullOrEmpty(hdnTransId.Value) && string.IsNullOrEmpty(hdnResponseCode.Value))// Condition added by jitendra as on 20.11.2014
            {

                lnkVerify.Visible = true;
                lnkProcess1.Visible = false;
                lblBrk.Visible = false;
            }
            else if (!string.IsNullOrEmpty(hdnTransId.Value) && !string.IsNullOrEmpty(hdnStatus.Value) && hdnResponseCode.Value.Trim() == "4") // Condition added by jitendra as on 20.12.2014
            {
                 if (Convert.ToInt32(ViewState["VerifyCount"].ToString().Trim()) <= 1)
                    {
                       lnkVerify.Visible = true;
                       lnkProcess1.Visible = false;
                       lblBrk.Visible = false;

                    }

                 else
                    {
                       lnkVerify.Visible = false;
                       lnkProcess1.Visible = true;
                       lblBrk.Visible = false;
                   }
            }
      
            else
            {
                lnkVerify.Visible = false;
                lnkProcess1.Visible = true;
                lblBrk.Visible = false;
            }
            //************************************************************//

            DataTable dtGrid = (DataTable)Session["dtGrid"];

            DataRow[] foundrow;
            foundrow = dtGrid.Select("ConsignmentID = '" + lblAppNum.Text.ToString() + "'");

            DataTable dt = new DataTable();
            DataColumn HS = new DataColumn("HS");
            dt.Columns.Add(HS);

            DataColumn Prd = new DataColumn("Prd");
            dt.Columns.Add(Prd);

            DataColumn NormalSample = new DataColumn("NS");
            dt.Columns.Add(NormalSample);

            DataColumn RadiationSample = new DataColumn("RS");
            dt.Columns.Add(RadiationSample);

            DataColumn NormalCost = new DataColumn("NCOST");
            dt.Columns.Add(NormalCost);

            DataColumn RadiationCost = new DataColumn("RCOST");
            dt.Columns.Add(RadiationCost);

           

            DataColumn TotalAMT = new DataColumn("Total");
            dt.Columns.Add(TotalAMT);

            DataColumn TaxFee = new DataColumn("TaxFee");
            dt.Columns.Add(TaxFee);

            if (hdnAOflagPay1.Value == "N")
            {
                lnkProcess1.Enabled = false;
                lnkProcess1.Text = "Deposited";
            }

            if (AppType.Value == "B")
            {
                for (int i = 0; i < foundrow.Length; i++)
                {
                    TC += (double.Parse(foundrow[i]["NCOST"].ToString())) + (double.Parse(foundrow[i]["RCOST"].ToString()));
                    Total = (double.Parse(foundrow[i]["NCOST"].ToString())) + (double.Parse(foundrow[i]["RCOST"].ToString()));
                    dt.Rows.Add(foundrow[i]["HS"].ToString(), foundrow[i]["Prd"].ToString(), foundrow[i]["NS"].ToString(), foundrow[i]["RS"].ToString(), foundrow[i]["NCOST"].ToString(), foundrow[i]["RCOST"].ToString(), Total, foundrow[i]["TaxFee"].ToString());
                    TS += int.Parse(foundrow[i]["NS"].ToString()) + int.Parse(foundrow[i]["RS"].ToString());
                    STX += double.Parse(foundrow[i]["TaxFee"].ToString());
                }
            }
            else
            {
                for (int i = 0; i < foundrow.Length; i++)
                {
                    TC += (double.Parse(foundrow[i]["NCOST"].ToString())) + (double.Parse(foundrow[i]["RCOST"].ToString()));
                    Total = (double.Parse(foundrow[i]["NCOST"].ToString())) + (double.Parse(foundrow[i]["RCOST"].ToString()));
                    dt.Rows.Add(foundrow[i]["HS"].ToString(), foundrow[i]["Prd"].ToString(), foundrow[i]["NS"].ToString(), foundrow[i]["RS"].ToString(), foundrow[i]["NCOST"].ToString(), foundrow[i]["RCOST"].ToString(), Total, foundrow[i]["TaxFee"].ToString());
                    TS += int.Parse(foundrow[i]["NS"].ToString()) + int.Parse(foundrow[i]["RS"].ToString());
                    STX += double.Parse(foundrow[i]["TaxFee"].ToString());
                }
            }
            string VIFee = CheckVIFeeSatus(lblAppNum.Text);

            if (VIFee == "Already Paid")
            {
                TotalPayment = TC ;
            }
            else
            {
                TotalPayment = TC + double.Parse(VIFee.ToString());
            }           
            NoofSample = TS;
            gvSampleDetails.DataSource = dt;
            gvSampleDetails.DataBind();
            e.Row.Cells[3].Text = VIFee.ToString(); 
            e.Row.Cells[4].Text = TotalPayment.ToString() + ".00";
            HiddenField hdn_Noofsmpls = (HiddenField)e.Row.FindControl("hdn_Noofsmpls");
            hdnSTax.Value = STX.ToString();
            hdn_Noofsmpls.Value = TS.ToString();
            
        }
    }

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        LinkButton lnkProcess = (LinkButton)sender;
        GridViewRow Row = (GridViewRow)lnkProcess.NamingContainer;
        HiddenField hdnAppID = (HiddenField)Row.FindControl("hdnAppID");
        HiddenField hdn_Noofsmpls = (HiddenField)Row.FindControl("hdn_Noofsmpls");
        HiddenField hdnSTax = (HiddenField)Row.FindControl("hdnSTax");

        //Added By Jitendra as on 22-04-2014
        HiddenField hdnTransId = (HiddenField)Row.FindControl("hdnTransId");
        Session["TxnRefID"] = hdnTransId.Value;
        //
        //******************Added By Jitendra as on 13.01.2016**********************//
         HiddenField HdnPort = (HiddenField)Row.FindControl("HdnPort");
         Session["Port"] = HdnPort.Value;
         //********End*************************************************************//
         //******************Added By Jitendra as on 11.02.2016**********************//
         HiddenField hdnPADR_Status = (HiddenField)Row.FindControl("hdnPADR_Status");
         Session["PADR_Status"] = hdnPADR_Status.Value;
        //********End*************************************************************//
        double TT = Convert.ToDouble(Row.Cells[4].Text);
        double Pay = TT;//double.Parse(NoofSample.ToString()) * double.Parse(Cost.Value);
        double ServiceTax = (Pay * Convert.ToDouble(Tax.Value)) / 100;
        //double ServiceTax = Pay * double.Parse(Tax.Value) / 100;
        Session["CID_A"] = hdnAppID.Value;
        Session["Amount"] = Pay.ToString();
        Session["Pay"] = Convert.ToString(Pay);
        Session["Tax"] = ServiceTax;
        Session["Sample"] = hdn_Noofsmpls.Value.ToString();
        Session["STax"] = hdnSTax.Value;
        Session["ReTest"] = null;
        Session["Item"] = null;
        if (lnkProcess.Text == "Pay")
           this.MPE1.Show();
         // Response.Redirect("~/CHA/PaymentGateway.aspx?ConsignmentID=" + Session["CID_A"].ToString() + "&Payment=" + Session["Pay"].ToString() + "&Amount=" +                  Session["Amount"].ToString() + "&ServiceTax=" + Session["Tax"].ToString() + "&TotalSample=" + Session["Sample"].ToString() + "");
        else if (lnkProcess.Text == "Enter BoE")
        {
            Response.Redirect("~/CHA/UpdateBOE_PADR.aspx");
        }
        else 
        {
            Response.Redirect("~/CHA/VerifyPayment.aspx");
        }
    }

    protected void btn_Find_Click(object sender, EventArgs e)
    {
        BindAppForPayment();
    }

    protected void HypOnline_Click(object sender, EventArgs e)
    {

        if (!string.IsNullOrEmpty(txtGSTNumber.Text))
        {
            if (string.IsNullOrEmpty(txtGSTHolderName.Text))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please provide GST Holder Name')", true);
               

            }
            if (string.IsNullOrEmpty(txtAddress.Text))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please provide Address')", true);
                
               
            }

            if (!string.IsNullOrEmpty(txtGSTNumber.Text) && !string.IsNullOrEmpty(txtAddress.Text))
            {
                InsertGSTStatus(Session["CID_A"].ToString(), txtGSTNumber.Text, txtGSTHolderName.Text, txtAddress.Text);
                Response.Redirect("~/CHA/PaymentGateway.aspx?ConsignmentID=" + Session["CID_A"].ToString() + "&Payment=" + Session["Pay"].ToString() + "&Amount=" + Session["Amount"].ToString() + "&ServiceTax=" + Session["Tax"].ToString() + "&TotalSample=" + Session["Sample"].ToString() + "");
            }
        }
        else
        {
            Response.Redirect("~/CHA/PaymentGateway.aspx?ConsignmentID=" + Session["CID_A"].ToString() + "&Payment=" + Session["Pay"].ToString() + "&Amount=" + Session["Amount"].ToString() + "&ServiceTax=" + Session["Tax"].ToString() + "&TotalSample=" + Session["Sample"].ToString() + "");
        }
    }

    protected void HypDemand_Click(object sender, EventArgs e)
    {

        Response.Redirect("~/CHA/MultipleDD.aspx");
    }

    protected void BtnClose_Click(object sender, EventArgs e)
    {
        this.MPE1.Hide();
    }

    protected void GV_Payment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Payment.PageIndex = e.NewPageIndex;
        BindAppForPayment();
    }
    string CheckVIFeeSatus(string consignID)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        string Status = "";
        DataSet ds = new DataSet();
        try
        {

            client.Open();
            ds = client.CheckVIFeeStatus(consignID);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                Status = "Already Paid";

            }
            else
            {
                Status = "2000";
            }
            return Status;
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return Status = "";
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }
   private void UpdateVIFee(string consignID)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       
        DataSet ds = new DataSet();
        try
        {

            client.Open();
            ds = client.UpdateVIFee(consignID);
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



    #region//******CheckPaymentTimeSatus******ADDED BY JITENDRA AS ON 20.12.2014**************************//

    void CheckPaymentTimeSatus(string ConsID)
    {

        /// <summary>
        /// Purpose                     : This function is used to check the verification count in case of forwarded transaction to enable/disable payment link.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2014
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            DataSet ds = Client.CheckPaymentTimeStatus(ConsID.ToString(), Session["Item"] == null ? "" : Session["Item"].ToString(), Session["ReTest"] == null ? "" : Session["ReTest"].ToString());
            Client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewState["VerifyCount"] = ds.Tables[1].Rows[0]["VerifyCount"].ToString();
            }
            else
                ViewState["VerifyCount"] = "0";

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
        }
    }
    void InsertGSTStatus(string ConsID,string GSTNumber, string GSTHolderName,string Address)
    {

        /// <summary>
        /// Purpose                     : This function is used to check the verification count in case of forwarded transaction to enable/disable payment link.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2014
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
       
        try
        {
            Client.Open();
            DataSet ds = Client.InsertGSTStatus(ConsID.ToString(),GSTNumber.ToString(),GSTHolderName.ToString(),Address.ToString());
            Client.Close();            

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

       
    }

    #endregion//END
}
