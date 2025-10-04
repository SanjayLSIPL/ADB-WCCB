using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CHA;
using FSSAI_ImportLogin;
using System.Data;
using System.Web.Services;
using ShortPayment;
public partial class ShortPayment_PaymentGateway : System.Web.UI.Page
{
    private Random random = new Random();
    string id = "", amount = "", ErrMsg = "", amountWithoutTax = "", ServiceTax = "", Sample = "";
    int Status = 0;
    ShortPaymentClient client = new ShortPaymentClient();
    //CompositeDataTypes myprop = new CompositeDataTypes();
    URLRandomNumber randomnumber = new URLRandomNumber();
    
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["USERID"] != null && Session["USERTYPE"] != null)
        {
            if (Session["USERTYPE"].ToString() == "CHA" || Session["USERTYPE"].ToString() == "IMP")
            {
                Session["TransactionID"] = null;
                //id = Session["CID_A"].ToString();// Request.QueryString["ConsignmentID"].ToString();
                amount = Session["SP_Amount"].ToString();
                //amountWithoutTax = Session["Amount"].ToString();// Request.QueryString["Amount"].ToString();
               // ServiceTax = Session["Tax"].ToString();// Request.QueryString["ServiceTax"].ToString();
                //Sample = Session["SP_SAample"].ToString();// Request.QueryString["TotalSample"].ToString();



                if (!Page.IsPostBack)
                {
                    BindPGDetailsForApp();

                    //lblAppid.Text = id.ToString();

                    lblPayment.Text = amount.ToString();
                    lblNoofsamples.Text = Session["SAMPLECOUNT"].ToString();
                    double GrossAmt = double.Parse(lblPayment.Text.ToString());
                    Session["AmountBOB_SP"] = GrossAmt;//For BOB
                    //Session["AmountBOB_SP"] = "1.0";//For BOB
                    //double NetAmount = ((GrossAmt * 1.8) / 100) + GrossAmt;
                    //double NetAmount = GrossAmt;
                   // NetAmount = Math.Round(NetAmount, 2);
                    // lbl_netAmount.Text = NetAmount.ToString();
                    //Session["AppID_Tr"] = lblAppid.Text;
                    //Session["NetAmount"] = NetAmount.ToString();//For SBI
                    DateTime dt = new DateTime();
                    dt = DateTime.Now;
                    string MrtxnId = Session["USERID"].ToString() + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString() + dt.Minute.ToString() + dt.Second.ToString();
                    Session["TransactionID_SP"] = MrtxnId;
                    //lblAmount.Text = amountWithoutTax.ToString();
                    //lblService.Text = ServiceTax.ToString();
                    //lblSample.Text = Sample.ToString();
                    //lblErrCaptcha.Visible = false;
                    //hdnConID.Value = id.ToString();
                    //if (Session["Item"] == null)
                    //    hdnItemCode.Value = null;
                    //else
                    //    hdnItemCode.Value = Session["Item"].ToString();
                    //if (Session["ReTest"] == null)
                    //    hdnRetestFlag.Value = null;
                    //else
                    //    hdnRetestFlag.Value = Session["ReTest"].ToString();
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

    void BindPGDetailsForApp()
    {
        ShortPaymentClient client = new ShortPaymentClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            DataSet ds = new DataSet();
            client.Open();
            ds = client.BindPGDetailsForShortPayment(Session["SP_Location"].ToString());
            client.Close();
            //GV_Payment.DataSource = ds.Tables[0];
            //GV_Payment.DataBind();
            //Cost.Value = ds.Tables[2].Rows[0][0].ToString();
            //Tax.Value = ds.Tables[2].Rows[0][1].ToString();
           // hdnSecKey.Value = ds.Tables[0].Rows[0]["SecretKey"].ToString();

            //***********Added By jitendra as on 26/04/2014***********************//
            if(ds.Tables[0].Rows.Count>0)
            {
                //if (string.IsNullOrEmpty(Convert.ToString(Session["Seckey"])))
               // {
                    Session["Seckey"] = ds.Tables[0].Rows[0]["SecretKey"].ToString();
                    hdnURL.Value = ds.Tables[0].Rows[0]["URL"].ToString();
               // }
            }
            //if (ds.Tables[1].Rows.Count > 0)
            //{
            //    //if (string.IsNullOrEmpty(Convert.ToString(Session["Seckey"])))
            //    //{
            //        Session["Seckey"] = ds.Tables[1].Rows[0]["SecretKey"].ToString();
            //        hdnURL.Value = ds.Tables[1].Rows[0]["URL"].ToString();
            //   // }
            //}
            //**************************************************************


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
           // CF.WCFProxyHandlingContracts(ref client);
            //CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("ListShortPaymentApp");
       
                if (Session["USERTYPE"] == "CHA")
                {
                    Response.Redirect("../CHA/ListShortPaymentApp");
                }
                else if (Session["USERTYPE"] == "IMP")
                {
                    Response.Redirect("../Importer/ListShortPaymentApp");
                }
                else
                {
                    Response.Redirect("../AOLogin.aspx");
                }
            
        //    if (Session["ReTest"] == "Y")
        //    {
        //        if (Session["USERTYPE"] == "CHA")
        //        {
        //            Response.Redirect("~/CHA/List_Retest_Payment.aspx");
        //        }
        //        else if (Session["USERTYPE"] == "IMP")
        //        {
        //            Response.Redirect("~/Importer/List_Retest_Payment.aspx");
        //        }
        //        else
        //        {
        //            Response.Redirect("~/AOLogin.aspx");
        //        }

        //    }
        //}
    }

    protected void btn_Pay_Click(object sender, EventArgs e)
    {
       Response.Redirect("../PG/PG_SSL1.aspx");
    }

    protected void rdlpayment_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdlPayment.SelectedValue == "1")
        {
           // trSrtax.Visible = true;
            Fieldset1.Visible = true;
            trBOBPay.Visible = false;
           // trSBIPay.Visible = true;
            trBOBTxnCharges.Visible = false;
        }
        else
        {
           // trSrtax.Visible = false;
            Fieldset1.Visible = true;
            trBOBPay.Visible=true;
           // trSBIPay.Visible=false;
            trBOBTxnCharges.Visible = true;

        }
    }
    /// <summary>
    /// Created By jitendra On 20-12-2014
    /// </summary>
    /// <returns></returns>
    [WebMethod]
    public static int CheckPayStatus(string ConsID, string Itemcode, string RetestFlag)
    {
        CHAClient client = new CHAClient();
        client.Open();
        int boolFlag = client.CheckPayStatus(ConsID, Itemcode, RetestFlag);
        client.Close();
        return boolFlag;
    }
}
