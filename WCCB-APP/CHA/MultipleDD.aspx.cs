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
using System.Configuration;

public partial class CHA_MultipleDD : System.Web.UI.Page
{
    private Random random = new Random();
    string Appid = "", amount = "", ErrMsg = "", amountWithoutTax = "", ServiceTax = "", Samples = "";
    int Status = 0;
    private static string EncryptionKey = "!#853g`de";
    private static byte[] key = { };
    private static byte[] IV = { 0x12, 0x34, 0x56, 0x78, 0x90, 0xAB, 0xCD, 0xEF };

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || (Session["USERTYPE"].ToString() != "CHA" && Session["USERTYPE"].ToString() != "IMP"))
        {
            Response.Redirect("~/error.htm");
        }
        Appid = Session["CID_A"].ToString();
        amountWithoutTax = Session["Amount"].ToString();
        ServiceTax = Session["Tax"].ToString();
        amount = Session["Pay"].ToString();
        Samples = Session["Sample"].ToString();
        if (!Page.IsPostBack)
        {
            lblNetAmount.Text = amount.ToString() + ".00";
            lblSample.Text = Samples.ToString();
            lblGross.Text = amountWithoutTax.ToString() + ".00";
            BindDetails();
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

    private void BindPayment()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the DD Payment Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            DataTable DTPayment;
            if (Session["DTPayment"] == null)
            {
                DTPayment = new DataTable();
            }
            else
            {
                DTPayment = (DataTable)Session["DTPayment"];
            }

            TextBox txt_Amount = (TextBox)GV_Payment.FooterRow.FindControl("txt_Amount");
            TextBox txt_DDNmbr = (TextBox)GV_Payment.FooterRow.FindControl("txt_DDNmbr");
            Label lbl_DDFavour = (Label)GV_Payment.FooterRow.FindControl("lbl_DDFavour");
            TextBox txtDDDate = (TextBox)GV_Payment.FooterRow.FindControl("txtDDDate");
            TextBox txt_Bank = (TextBox)GV_Payment.FooterRow.FindControl("txt_Bank");
            TextBox txt_Branch = (TextBox)GV_Payment.FooterRow.FindControl("txt_Branch");
            Label lblService = (Label)GV_Payment.FooterRow.FindControl("lblService");

            FileUpload inpFileDDscaCopy = (FileUpload)GV_Payment.FooterRow.FindControl("inpFileDDscaCopy");
            //HyperLink hypDDView = (HyperLink)GV_Payment.FooterRow.FindControl("hypDDView");

            CHAClient client = new CHAClient();

            client.Open();
            string doc_ID = client.Get_DocumentID();
            client.Close();

            string path = Server.MapPath("../writereaddata");
            string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
            string ext = Path.GetExtension(Path.GetFileName(inpFileDDscaCopy.PostedFile.FileName));
            string fileName = "DDCopy_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

            //by vaseem on 26-12-2013
            clsFileUpload.CHA_Doc_Save(inpFileDDscaCopy, fileName);
            //inpFileDDscaCopy.PostedFile.SaveAs(path + "\\" + fileName);

            //By vaseem on 26-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
            //string myDocURL = "../writereaddata/" + fileName;
            
            ViewState["myDDURL"] = myDocURL;

            if (DTPayment.Rows.Count < 1 && Session["DTPayment"] == null)
            {
                DataColumn Amount = new DataColumn("Amount", typeof(string));
                DTPayment.Columns.Add(Amount);
                DataColumn DraftNo = new DataColumn("DraftNo", typeof(string));
                DTPayment.Columns.Add(DraftNo);
                DataColumn DDIssueDate = new DataColumn("DDIssueDate", typeof(string));
                DTPayment.Columns.Add(DDIssueDate);
                DataColumn Bank = new DataColumn("DDIssueBank", typeof(string));
                DTPayment.Columns.Add(Bank);
                DataColumn DDBankBranch = new DataColumn("DDBankBranch", typeof(string));
                DTPayment.Columns.Add(DDBankBranch);

                DataColumn DDName = new DataColumn("DDName", typeof(string));
                DTPayment.Columns.Add(DDName);
            }
            if (txt_Amount.Text.Trim() != "" && txt_DDNmbr.Text.Trim() != "" && CheckDD())
            {
                DTPayment.Rows.Add(txt_Amount.Text.Trim().Replace("'", "''"), txt_DDNmbr.Text.Trim().Replace("'", "''"), txtDDDate.Text.Trim().Replace("'", "''"), txt_Bank.Text.Trim().Replace("'", "''"), txt_Branch.Text.Trim().Replace("'", "''"), myDocURL);
                lbl_ER.Text = "";
                ER.Visible = false;
            }
            else
            {
                lbl_ER.Text = "DD Number cannot be same...!";
                ER.Visible = true;
            }

            Session["DTPayment"] = DTPayment;
            GV_Payment.DataSource = DTPayment;
            GV_Payment.DataBind();
            lblNetAmount.Text = amount.ToString();
            double Amt = 0;
            for (int i = 0; i < DTPayment.Rows.Count; i++)
            {
                double B = double.Parse(DTPayment.Rows[i]["Amount"].ToString());
                Amt += B;
            }
            if (Amt < double.Parse(lblNetAmount.Text.Trim()))
            {
                BtnSubmit.Enabled = false;
                //BtnUpdate.Enabled = false;
            }
            else
            {
                BtnSubmit.Enabled = true;
                //BtnUpdate.Enabled = true;
            }
            if (DTPayment.Rows.Count < 1)
            {
                BindDetails();
            }
            lblSample.Text = Samples.ToString();
            lblGross.Text = amountWithoutTax.ToString() + ".00";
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
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    bool CheckDD()
    {
        /// <summary>
        /// Purpose                     : This Function is used to check the DD number duplicacy.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        bool flag = true;
        TextBox txt_DDNmbr = (TextBox)GV_Payment.FooterRow.FindControl("txt_DDNmbr");
        foreach (GridViewRow row in GV_Payment.Rows)
        {
            Label lbl_DDNmbr = (Label)row.FindControl("lbl_DDNmbr");
            if (txt_DDNmbr.Text.Trim() == lbl_DDNmbr.Text.Trim())
            {
                flag = false;
            }
        }
        return flag;
    }

    private void BindDetails()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the DD payment details
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        DataTable DTPayment = new DataTable();
        try
        {
            client.Open();
            ds = client.BindPaymentOfDraft(Appid);
            client.Close();

            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count == 0)
                {
                    DataColumn Amount = new DataColumn("Amount", typeof(string));
                    DTPayment.Columns.Add(Amount);

                    DataColumn DraftNo = new DataColumn("DraftNo", typeof(string));
                    DTPayment.Columns.Add(DraftNo);

                    DataColumn DDIssueDate = new DataColumn("DDIssueDate", typeof(string));
                    DTPayment.Columns.Add(DDIssueDate);

                    DataColumn Bank = new DataColumn("DDIssueBank", typeof(string));
                    DTPayment.Columns.Add(Bank);

                    DataColumn DDBankBranch = new DataColumn("DDBankBranch", typeof(string));
                    DTPayment.Columns.Add(DDBankBranch);

                    DataColumn DDName = new DataColumn("DDName", typeof(string));
                    DTPayment.Columns.Add(DDName);

                    DTPayment.Rows.Add("", "", "", "", "", "");
                    GV_Payment.DataSource = DTPayment;
                    GV_Payment.DataBind();
                }
                else
                {
                    DataColumn Amount = new DataColumn("Amount", typeof(string));
                    DTPayment.Columns.Add(Amount);
                    DataColumn DraftNo = new DataColumn("DraftNo", typeof(string));
                    DTPayment.Columns.Add(DraftNo);
                    DataColumn DDIssueDate = new DataColumn("DDIssueDate", typeof(string));
                    DTPayment.Columns.Add(DDIssueDate);
                    DataColumn Bank = new DataColumn("DDIssueBank", typeof(string));
                    DTPayment.Columns.Add(Bank);

                    DataColumn DDBankBranch = new DataColumn("DDBankBranch", typeof(string));
                    DTPayment.Columns.Add(DDBankBranch);

                    DataColumn DDName = new DataColumn("DDName", typeof(string));
                    DTPayment.Columns.Add(DDName);

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DTPayment.Rows.Add(ds.Tables[0].Rows[i]["Amount"].ToString(), ds.Tables[0].Rows[i]["DraftNo"].ToString(), ds.Tables[0].Rows[i]["DDIssueDate"].ToString(), ds.Tables[0].Rows[i]["DDIssueBank"].ToString(), ds.Tables[0].Rows[i]["DDBankBranch"].ToString(), ds.Tables[0].Rows[i]["DDName"].ToString());
                    }

                    Session["DTPayment"] = DTPayment;
                    GV_Payment.DataSource = DTPayment;
                    GV_Payment.DataBind();
                    TR_Clrfction.Visible = true;

                    lblClerfctionRmrks.Text = ds.Tables[0].Rows[0]["ClrRMk"].ToString();
                    //BtnUpdate.Visible = true;
                    BtnSubmit.Text = "Update";


                }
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

    protected void BtnCancel_Click(object sender, EventArgs e)
    {
        if (Session["USERTYPE"] == "CHA")
        {
            Response.Redirect("~/CHA/List_Payment.aspx");
        }
        else if (Session["USERTYPE"] == "IMP")
        {
            Response.Redirect("~/Importer/List_Payment.aspx");
        }
        else
        {
            Response.Redirect("~/AOLogin.aspx");
        }
    }

   

    protected void btn_AddDD_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            TextBox txt_DDNmbr = (TextBox)GV_Payment.FooterRow.FindControl("txt_DDNmbr");
            TextBox txtDDDate = (TextBox)GV_Payment.FooterRow.FindControl("txtDDDate");
            Label lblDuplicateDD = (Label)GV_Payment.FooterRow.FindControl("lblDuplicateDD");
            RegularExpressionValidator revd001 = (RegularExpressionValidator)GV_Payment.FooterRow.FindControl("revd001");


            client.Open();
            bool chk = client.CheckDuplicateDraftNo(txt_DDNmbr.Text, txtDDDate.Text);
            client.Close();
            if (chk == true)
            {
                //Duplicate Draft 
                lblDuplicateDD.Visible = true;
                lblDuplicateDD.Text = "Duplicate DD Number";
                revd001.Visible = false;
                
            }
            else
            {
                lblDuplicateDD.Visible = false;
                BindPayment();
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
        }
    }

    protected void GV_Payment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lbl_Amount = (Label)e.Row.FindControl("lbl_Amount");
 
            if (lbl_Amount.Text.Length == 0)
            {
                e.Row.Visible = false;
            }
        }
    }
    protected void lnk_delete_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes myprop = new CompositeDataTypes();
        DataTable dt = (DataTable)Session["DTPayment"];
        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnk.NamingContainer;
            Label val = (Label)row.FindControl("lbl_DDNmbr");
            client.Open();
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = dt.Rows[i];
                myprop.ConsignmentID = Appid;
                myprop.PGNo = dr["DraftNo"].ToString();

                if (dr["DraftNo"].ToString() == val.Text)
                {
                    dr.Delete();
                    Status = client.Delete_PaymentViaDD_details(myprop);
                }
            }
            client.Close();
            BindPayment();
            Session["DTPayment"] = dt;
            ER.Visible = false;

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
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes myprop = new CompositeDataTypes();
        try
        {
           Label lbl_DDFavour = (Label)GV_Payment.FooterRow.FindControl("lbl_DDFavour");
           Label lblService = (Label)GV_Payment.FooterRow.FindControl("lblService");
           DataTable dt = (DataTable)Session["DTPayment"];
            if (validate())
            {
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows.Count > 1)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            int lenth = lblGross.Text.Length;
                            myprop.ConsignmentID = Appid;
                            myprop.PGNo = "M" + Appid.Substring(13, 4);
                            myprop.NetAmount = lblGross.Text.ToString().Replace("'", "");
                            myprop.ServiceTaxAmt = lblService.Text.Replace("'", "");
                            myprop.Sample = lblSample.Text;//dr["Sample"].ToString();
                            myprop.Payment = dr["Amount"].ToString();
                            myprop.CHA_LicenceNo = Session["USERNAME"].ToString().Replace("'", "");
                            myprop.UserType = Session["USERTYPE"].ToString().Replace("'", "");
                            myprop.DDIssuedate = dr["DDIssueDate"].ToString();
                            myprop.DDIssueBank = dr["DDIssueBank"].ToString();
                            myprop.DDBranchName = dr["DDBankBranch"].ToString();
                            myprop.DDName = dr["DDName"].ToString();
                            myprop.PType = "M";
                            myprop.PGNoM = dr["DraftNo"].ToString();


                            Status = client.Insert_MPaymentViaDD_details(myprop);

                        }
                        if (Status == -1)
                        {
                            lbl_ER.Text = "Your Payment have been Already submitted!";
                            ER.Visible = true;
                        }
                        else if (Status == 0)
                        {
                            lbl_ER.Text = "Error Occured, Please Try Again!";
                            ER.Visible = true;
                        }
                        else
                        {

                            string AppID = Session["CID_A"].ToString();
                            lbl_Success.Text = "Payment Submited Successfully!";
                            SC_DIV.Visible = true;
                            Btn_GoBack.Visible = true;
                            BtnSubmit.Visible = false;
                            Session.Remove("DTPayment");
                            // string Enc = Encrypt(AppID);
                            Response.Redirect("~/CHA/PaymentMessage.aspx?AppID=" + AppID + "", false);

                        }
                    }
                    else
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            int lenth = lblGross.Text.Length;
                            myprop.ConsignmentID = Appid;
                            myprop.PGNo = dr["DraftNo"].ToString();
                            myprop.NetAmount = lblGross.Text.ToString().Replace("'", "");
                            myprop.ServiceTaxAmt = lblService.Text.Replace("'", "");
                            myprop.Sample = lblSample.Text;//dr["Sample"].ToString();
                            myprop.Payment = dr["Amount"].ToString();
                            myprop.CHA_LicenceNo = Session["USERNAME"].ToString().Replace("'", "");
                            myprop.UserType = Session["USERTYPE"].ToString().Replace("'", "");
                            myprop.DDIssuedate = dr["DDIssueDate"].ToString();
                            myprop.DDIssueBank = dr["DDIssueBank"].ToString();
                            myprop.DDBranchName = dr["DDBankBranch"].ToString();
                            myprop.DDName = dr["DDName"].ToString();
                            //myprop.PType = "M";
                            myprop.PGNoM = dr["DraftNo"].ToString();

                            Status = client.Insert_PaymentViaDD_details(myprop);
                        }
                        if (Status == -1)
                        {
                            lbl_ER.Text = "Your Payment have been Already submitted!";
                            ER.Visible = true;
                        }
                        else if (Status == 0)
                        {
                            lbl_ER.Text = "Error Occured, Please Try Again!";
                            ER.Visible = true;
                        }
                        else
                        {
                            string AppID = Session["CID_A"].ToString();
                            lbl_Success.Text = "Payment Submited Successfully!";
                            SC_DIV.Visible = true;
                            Btn_GoBack.Visible = true;
                            BtnSubmit.Visible = false;
                            Session.Remove("DTPayment");
                            //string Enc = Encrypt(AppID);
                            Response.Redirect("~/CHA/PaymentMessage.aspx?AppID=" + AppID + "", false);

                        }
                    }
                }
            }
            else
            {
                lbl_ER.Text = "Total DD Amount Cannot be greater then Total Amount...!!!";
                ER.Visible = true;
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
        }
    }

    bool validate()
    {
        /// <summary>
        /// Purpose                     : This Function is used to validate the DD amount.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        bool flag = true;
        DataTable dt = (DataTable)Session["DTPayment"];
        if (dt.Rows.Count > 0)
        {
            double Amtcheck = 0;
            foreach (DataRow dr in dt.Rows)
            {
                Amtcheck += double.Parse(dr["Amount"].ToString());
            }
            if (Amtcheck > double.Parse(lblNetAmount.Text.Trim()))
            {
                flag = false;
            }
        }
        return flag;
    }
    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes myprop = new CompositeDataTypes();
        try
        {
            Label lbl_DDFavour = (Label)GV_Payment.FooterRow.FindControl("lbl_DDFavour");
            Label lblService = (Label)GV_Payment.FooterRow.FindControl("lblService");
            DataTable dt = (DataTable)Session["DTPayment"];
            if (validate())
            {
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows.Count > 1)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            int lenth = lblGross.Text.Length;
                            myprop.ConsignmentID = Appid;
                            myprop.PGNo = "M" + Appid.Substring(13, 4);
                            myprop.NetAmount = lblGross.Text.ToString().Replace("'", "");
                            myprop.ServiceTaxAmt = lblService.Text.Replace("'", "");
                            myprop.Sample = lblSample.Text;//dr["Sample"].ToString();
                            myprop.Payment = dr["Amount"].ToString();
                            myprop.CHA_LicenceNo = Session["USERNAME"].ToString().Replace("'", "");
                            myprop.UserType = Session["USERTYPE"].ToString().Replace("'", "");
                            myprop.DDIssuedate = dr["DDIssueDate"].ToString();
                            myprop.DDIssueBank = dr["DDIssueBank"].ToString();
                            myprop.DDBranchName = dr["DDBankBranch"].ToString();
                            myprop.PType = "M";
                            myprop.PGNoM = dr["DraftNo"].ToString();

                            Status = client.Update_MPaymentViaDD_details(myprop);
                        }
                        if (Status == -1)
                        {
                            lbl_ER.Text = "Your Payment have been Already submitted!";
                            ER.Visible = true;
                        }
                        else if (Status == 0)
                        {
                            lbl_ER.Text = "Error Occured, Please Try Again!";
                            ER.Visible = true;
                        }
                        else
                        {

                            string AppID = Session["CID_A"].ToString();
                            lbl_Success.Text = "Payment Submited Successfully!";
                            SC_DIV.Visible = true;
                            Btn_GoBack.Visible = true;
                            BtnSubmit.Visible = false;
                            Session.Remove("DTPayment");
                            string Enc = Encrypt(AppID);
                            Response.Redirect("~/CHA/PaymentMessage.aspx?AppID=" + Enc + "");

                        }
                    }
                    else
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            int lenth = lblGross.Text.Length;
                            myprop.ConsignmentID = Appid;
                            myprop.PGNo = dr["DraftNo"].ToString();
                            myprop.NetAmount = lblGross.Text.ToString().Replace("'", "");
                            myprop.ServiceTaxAmt = lblService.Text.Replace("'", "");
                            myprop.Sample = lblSample.Text;//dr["Sample"].ToString();
                            myprop.Payment = dr["Amount"].ToString();
                            myprop.CHA_LicenceNo = Session["USERNAME"].ToString().Replace("'", "");
                            myprop.UserType = Session["USERTYPE"].ToString().Replace("'", "");
                            myprop.DDIssuedate = dr["DDIssueDate"].ToString();
                            myprop.DDIssueBank = dr["DDIssueBank"].ToString();
                            myprop.DDBranchName = dr["DDBankBranch"].ToString();
                            //myprop.PType = "M";
                            myprop.PGNoM = dr["DraftNo"].ToString();

                            Status = client.Update_PaymentViaDD_details(myprop);

                        }
                        if (Status == -1)
                        {
                            lbl_ER.Text = "Your Payment have been Already submitted!";
                            ER.Visible = true;
                        }
                        else if (Status == 0)
                        {
                            lbl_ER.Text = "Error Occured, Please Try Again!";
                            ER.Visible = true;
                        }
                        else
                        {
                            string AppID = Session["CID_A"].ToString();
                            lbl_Success.Text = "Payment Submited Successfully!";
                            SC_DIV.Visible = true;
                            Btn_GoBack.Visible = true;
                            BtnSubmit.Visible = false;
                            Session.Remove("DTPayment");
                            string Enc = Encrypt(AppID);
                            Response.Redirect("~/CHA/PaymentMessage.aspx?AppID=" + Enc.Trim() + "");

                        }
                    }
                }
            }
            else
            {
                lbl_ER.Text = "Total DD Amount Cannot be greater then Total Amount...!!!";
                ER.Visible = true;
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
        }

    }

    public string Encrypt(string Input)
    {
        /// <summary>
        /// Purpose                     : This Function is used to Encrypt the string.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        try
        {
            key = System.Text.Encoding.UTF8.GetBytes(EncryptionKey.Substring(0, 8));
            DESCryptoServiceProvider des = new DESCryptoServiceProvider();
            Byte[] inputByteArray = Encoding.UTF8.GetBytes(Input);
            MemoryStream ms = new MemoryStream();
            CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(key, IV), CryptoStreamMode.Write);
            cs.Write(inputByteArray, 0, inputByteArray.Length);
            cs.FlushFinalBlock();
            string Rtn;
            Rtn = Convert.ToBase64String(ms.ToArray());
            return Rtn;

        }
        catch (Exception Ex)
        {
            return "";
        }
    }
    protected void GV_Payment_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}
