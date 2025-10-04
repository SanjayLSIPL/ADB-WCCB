using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CHA;
using System.Data;
using FSSAI_ImportLogin;
using System.Security.Cryptography;
using System.IO;
using System.Text;

public partial class CHA_PaymentMessage : System.Web.UI.Page
{
    string ID = "";
    private static string EncryptionKey = "!#853g`de";
    private static byte[] key = { };
    private static byte[] IV = { 0x12, 0x34, 0x56, 0x78, 0x90, 0xAB, 0xCD, 0xEF };

    protected void Page_Load(object sender, EventArgs e)
    {if (Session["USERID"] == null || Session["USERTYPE"] == null || (Session["USERTYPE"].ToString() != "CHA" && Session["USERTYPE"].ToString() != "IMP"))
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            string RID = Request.QueryString["AppID"].ToString().Trim();
            //ID = Decrypt(RID);
            BindReceipt(RID);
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
        /// Purpose                     : This Function is used to bind the draft payment receipt details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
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
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblAckBy.Text = ds.Tables[0].Rows[0]["InfavourOf"].ToString();

                    lbl_BOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
                    lbl_BOED.Text = ds.Tables[0].Rows[0]["BOED"].ToString();
                    lblImporterName.Text = ds.Tables[0].Rows[0]["IMP"].ToString();
                    lblTxAmnt.Text = Session["STax"].ToString() + ".00";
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

                    if (ds.Tables[0].Rows[0][7].ToString() != null)
                    {
                        lbl_by.Text = ds.Tables[0].Rows[0][7].ToString();
                    }
                    else
                    {
                        lbl_by.Text = ds.Tables[0].Rows[0][8].ToString();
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
    public string Decrypt(string Input)
    {
        /// <summary>
        /// Purpose                     : This Function is used to Decrypt the string value.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        Byte[] inputByteArray = new Byte[Input.Length];

        try
        {
            key = System.Text.Encoding.UTF8.GetBytes(EncryptionKey.Substring(0, 8));
            DESCryptoServiceProvider des = new DESCryptoServiceProvider();
            inputByteArray = Convert.FromBase64String(Input);
            MemoryStream ms = new MemoryStream();
            CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(key, IV), CryptoStreamMode.Write);
            cs.Write(inputByteArray, 0, inputByteArray.Length);
            cs.FlushFinalBlock();
            Encoding encoding = Encoding.UTF8;
            return encoding.GetString(ms.ToArray());
        }
        catch (Exception Ex)
        {
            return "";
        }
    }
}
