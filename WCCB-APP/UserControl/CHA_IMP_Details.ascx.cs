using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Sql;
using System.Data;
using CHA;
using FSSAI_ImportLogin;
using IMPORTER;

public partial class UserControl_CHA_IMP_Details : System.Web.UI.UserControl
{
    string ErrMsg = "";
    string LicenseNo;

    string USERTYPE;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LicenseNo"] != null)
        {
            LicenseNo = Session["LicenseNo"].ToString();
        }
        else if (Session["IECODE"] != null)
        {
            LicenseNo = Session["IECODE"].ToString();
        }

        USERTYPE = Session["USERTYPE"].ToString();
        if (!IsPostBack)
        {
            if (USERTYPE == "CHA")
            {
                TR_CHA.Visible = true;
                TR_IMP.Visible = false;
                Bind_CHA_Details();
            }
            else if (USERTYPE == "IMP")
            {
                TR_CHA.Visible = false;
                TR_IMP.Visible = true;
                Bind_Imp_Details();
            }
        }
    }

    private void Bind_CHA_Details()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindAppDetailsForCHA("", LicenseNo);
            client.Close();
            if (ds.Tables.Count > 0)
            {

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblCHACoName.Text = ds.Tables[0].Rows[0]["Comp"].ToString();
                    Session["CHACompany"] = ds.Tables[0].Rows[0]["Comp"].ToString();
                    lblIssueLocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
                    lblValidFrom.Text = ds.Tables[0].Rows[0]["ValidFrom"].ToString();
                    lblValidUpto.Text = ds.Tables[0].Rows[0]["ValidUpto"].ToString();
                    lblAdd.Text = ds.Tables[0].Rows[0]["Add"].ToString();
                    lblCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
                    lblState.Text = ds.Tables[0].Rows[0]["State"].ToString();
                    lblPin.Text = ds.Tables[0].Rows[0]["PINCODE"].ToString();
                    lblTel.Text = ds.Tables[0].Rows[0]["Tel"].ToString();
                    lblFax.Text = ds.Tables[0].Rows[0]["Fax"].ToString();
                    lblMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                    Session["CHAMobile"] = ds.Tables[0].Rows[0]["Mobile"].ToString();
                    lblCHAEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                    Session["CHAEmail"] = ds.Tables[0].Rows[0]["Email"].ToString();
                    lblPrimary.Text = ds.Tables[0].Rows[0]["Port"].ToString();
                    lblAlter.Text = ds.Tables[0].Rows[0]["AlternatePort"].ToString();
                }
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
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

    void Bind_Imp_Details()
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindIMPDetails("", LicenseNo);
            client.Close();
            if (ds.Tables.Count > 0)
            {

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lbl_Add.Text = ds.Tables[0].Rows[0]["ADDR"].ToString();
                    lbl_City.Text = ds.Tables[0].Rows[0]["CT"].ToString();
                    lbl_Email.Text = ds.Tables[0].Rows[0]["EM"].ToString();
                    lbl_Fax.Text = ds.Tables[0].Rows[0]["FAX"].ToString();
                    lbl_IEc.Text = ds.Tables[0].Rows[0]["IEC"].ToString();
                    lbl_ImporterName.Text = ds.Tables[0].Rows[0]["NM"].ToString();
                    Session["FULLNAME"] = ds.Tables[0].Rows[0]["NM"].ToString();
                    lbl_IssueDate.Text = ds.Tables[0].Rows[0]["DT"].ToString();
                    lbl_IssuedFrom.Text = ds.Tables[0].Rows[0]["LOC"].ToString();
                    lbl_Mobile.Text = ds.Tables[0].Rows[0]["MB"].ToString();
                    lbl_Pin.Text = ds.Tables[0].Rows[0]["PIN"].ToString();
                    lbl_State.Text = ds.Tables[0].Rows[0]["STT"].ToString();
                    lbl_Tel.Text = ds.Tables[0].Rows[0]["TEL"].ToString();

                }

            }

        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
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
}
