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
using CHA;
using FSSAI_ImportLogin;

public partial class CHA_Paid_ReceiptPG : System.Web.UI.Page
{
    string ID = "";

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] != null && Session["USERTYPE"] != null)
        {
            if (!IsPostBack)
            {
                if (Session["USERTYPE"].ToString() == "CHA" || Session["USERTYPE"].ToString() == "IMP")
                {
                    ID = Session["CID_A"].ToString();
                    BindReceipt(ID);
                }
                else
                {
                    Response.Redirect("~/error.htm");
                }
            }
            else
            {
                Response.Redirect("~/error.htm");
            }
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

    private void BindReceipt(string ID)
    {
        /// <summary>
        /// Purpose                     : This function is used to Bind the payment receipt at the time of payment done successfully.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindReceipt(ID);
            client.Close();
            if (ds.Tables.Count > 0)
            {
                if (Session["ReTest"] == null || Session["ReTest"] == "")
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblAckBy.Text = ds.Tables[0].Rows[0]["InfavourOf"].ToString();
                        lblTxAmnt.Text = ds.Tables[0].Rows[0]["STAX"].ToString();
                        if (ds.Tables[0].Rows[0][0].ToString() == null)
                        {
                            lblAppID.Text = "-N/A-";
                            lblcid.Text = "-N/A-";
                        }
                        else
                        {
                            lblAppID.Text = ds.Tables[0].Rows[0][0].ToString();
                            lblcid.Text = ds.Tables[0].Rows[0][0].ToString();
                        }

                        if (ds.Tables[0].Rows[0][1].ToString() == null)
                        {
                            lblTranjuction.Text = "-N/A-";

                        }
                        else
                        {
                            lblTranjuction.Text = ds.Tables[0].Rows[0][1].ToString();
                        }

                        if (ds.Tables[0].Rows[0][2].ToString() == null)
                        {
                            lblTotAmt.Text = "-N/A-";
                        }
                        else
                        {
                            lblTotAmt.Text = ds.Tables[0].Rows[0][2].ToString();
                        }

                        if (ds.Tables[0].Rows[0][4].ToString() == null)
                        {
                            lblSample.Text = "-N/A-";
                            lblsmpls.Text = "-N/A-";
                        }
                        else
                        {
                            lblSample.Text = ds.Tables[0].Rows[0][4].ToString();
                            lblsmpls.Text = ds.Tables[0].Rows[0][4].ToString();
                        }

                        if (ds.Tables[0].Rows[0][5].ToString() == null)
                        {

                            lblamt.Text = "-N/A-";
                        }
                        else
                        {

                            lblamt.Text = ds.Tables[0].Rows[0][5].ToString();
                        }

                        if (ds.Tables[0].Rows[0][6].ToString() == null)
                        {
                            lblDatePayment.Text = "-N/A-";
                            lbldt.Text = "-N/A-";
                        }
                        else
                        {
                            lblDatePayment.Text = ds.Tables[0].Rows[0][6].ToString();
                            lbldt.Text = ds.Tables[0].Rows[0][6].ToString();
                        }

                        if (ds.Tables[0].Rows[0][7].ToString() != "")
                        {
                            lbl_by.Text = ds.Tables[0].Rows[0][7].ToString();
                        }
                        else
                        {
                            lbl_by.Text = ds.Tables[0].Rows[0][8].ToString();
                        }

                        if (ds.Tables[0].Rows[0][9].ToString() == null)
                        {
                            lbl_BOE.Text = "-N/A-";
                        }
                        else
                        {
                            lbl_BOE.Text = ds.Tables[0].Rows[0][9].ToString();
                        }

                        if (ds.Tables[0].Rows[0][10].ToString() == null)
                        {
                            lbl_BOED.Text = "-N/A-";
                        }
                        else
                        {
                            lbl_BOED.Text = ds.Tables[0].Rows[0][10].ToString();
                        }
                        lblImporterName.Text = ds.Tables[0].Rows[0]["IMP"].ToString();
                    }
                }
                else if (Session["ReTest"].ToString() == "Y")
                {
                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        lblAckBy.Text = ds.Tables[2].Rows[0]["InfavourOf"].ToString();
                        lblTxAmnt.Text = ds.Tables[2].Rows[0]["STAX"].ToString();
                        if (ds.Tables[2].Rows[0][0].ToString() == null)
                        {
                            lblAppID.Text = "-N/A-";
                            lblcid.Text = "-N/A-";
                        }
                        else
                        {
                            lblAppID.Text = ds.Tables[2].Rows[0][0].ToString();
                            lblcid.Text = ds.Tables[2].Rows[0][0].ToString();
                        }

                        if (ds.Tables[2].Rows[0][1].ToString() == null)
                        {
                            lblTranjuction.Text = "-N/A-";

                        }
                        else
                        {
                            lblTranjuction.Text = ds.Tables[2].Rows[0][1].ToString();
                        }

                        if (ds.Tables[2].Rows[0][2].ToString() == null)
                        {
                            lblTotAmt.Text = "-N/A-";
                        }
                        else
                        {
                            lblTotAmt.Text = ds.Tables[2].Rows[0][2].ToString();
                        }

                        if (ds.Tables[2].Rows[0][4].ToString() == null)
                        {
                            lblSample.Text = "-N/A-";
                            lblsmpls.Text = "-N/A-";
                        }
                        else
                        {
                            lblSample.Text = ds.Tables[2].Rows[0][4].ToString();
                            lblsmpls.Text = ds.Tables[2].Rows[0][4].ToString();
                        }

                        if (ds.Tables[2].Rows[0][5].ToString() == null)
                        {

                            lblamt.Text = "-N/A-";
                        }
                        else
                        {

                            lblamt.Text = ds.Tables[2].Rows[0][5].ToString();
                        }

                        if (ds.Tables[2].Rows[0][6].ToString() == null)
                        {
                            lblDatePayment.Text = "-N/A-";
                            lbldt.Text = "-N/A-";
                        }
                        else
                        {
                            lblDatePayment.Text = ds.Tables[2].Rows[0][6].ToString();
                            lbldt.Text = ds.Tables[2].Rows[0][6].ToString();
                        }

                        if (ds.Tables[2].Rows[0][7].ToString() != "")
                        {
                            lbl_by.Text = ds.Tables[2].Rows[0][7].ToString();
                        }
                        else
                        {
                            lbl_by.Text = ds.Tables[2].Rows[0][8].ToString();
                        }

                        if (ds.Tables[2].Rows[0][9].ToString() == null)
                        {
                            lbl_BOE.Text = "-N/A-";
                        }
                        else
                        {
                            lbl_BOE.Text = ds.Tables[2].Rows[0][9].ToString();
                        }

                        if (ds.Tables[2].Rows[0][10].ToString() == null)
                        {
                            lbl_BOED.Text = "-N/A-";
                        }
                        else
                        {
                            lbl_BOED.Text = ds.Tables[2].Rows[0][10].ToString();
                        }
                        lblImporterName.Text = ds.Tables[2].Rows[0]["IMP"].ToString();
                    }

                }

                else
                {
                    lblAppID.Text = "-N/A-";
                    lblTranjuction.Text = "-N/A-";
                    lblTotAmt.Text = "-N/A-";
                    lblSample.Text = "-N/A-";
                    lblDatePayment.Text = "-N/A-";
                }
            }
            else
            {
                lblAppID.Text = "-N/A-";
                lblTranjuction.Text = "-N/A-";
                lblTotAmt.Text = "-N/A-";
                lblSample.Text = "-N/A-";
                lblDatePayment.Text = "-N/A-";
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }

    protected void lnk_Home_Click(object sender, EventArgs e)
    {
        if (Session["USERTYPE"] == "CHA")
        {
            Response.Redirect("~/CHA/ChaHome.aspx");
        }
        else if (Session["USERTYPE"] == "IMP")
        {
            Response.Redirect("~/Importer/Imp_Home.aspx");
        }
        else
        {
            Response.Redirect("~/AOLogin.aspx");
        }
    }

    void CalculateServiceTax(string NoOfSample, string TypeofSample,string Amount)
    {
        string SrTax;

    }
}
