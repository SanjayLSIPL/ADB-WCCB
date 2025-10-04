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
using FSSAI_Officer;
using System.Globalization;
using System.Web.Services;
using CHA;
using FSSAI_Support;
public partial class UserControl_EditConsignmentDetail : System.Web.UI.UserControl
{

    string CID, LicenseNo;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERTYPE"] == "SUP")
        {
            CID = Session["CID_A"].ToString();//Added by jitendra as on 11-Feb-2014
            if (!IsPostBack)
            {
                BindSourceCountry();
                ConsignmentDetails();
                DIV_ER.Visible = false;
            }
        }
        else
        {
            Response.Redirect("~/error.htm");
        }
    }
    /// <summary>
    /// For Check Bulk Upload ......
    /// </summary>
    /// <param name="sender">Added by jitendra as on 11-Feb-2014</param>
    /// <param name="e"></param>
    void BindSourceCountry()
    {
        //Function to get country list : Created By Mukesh Kr.
        FSSAI_SupportClient client = new FSSAI_SupportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindSourceCountry();
            client.Close();
           ddlSourceCountry.DataSource = ds.Tables[0];
            ddlSourceCountry.DataTextField = "Country_Name";
            ddlSourceCountry.DataValueField = "Country_Code";
            ddlSourceCountry.DataBind();
            ddlSourceCountry.Items.Insert(0, new ListItem("-Select-", "0"));
            //ddlSourceCountry.SelectedIndex = 0;

 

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

        

    
    void ConsignmentDetails()
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_SupportClient client = new FSSAI_SupportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindAppDetailsForCHAConsignment(CID);
            client.Close();
            txtBOENo.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
            txtBOEDateGA.Text = ds.Tables[0].Rows[0]["BOED"].ToString();
            txtConDes.Text = ds.Tables[0].Rows[0]["DESCR"].ToString();
            txtIGM.Text = ds.Tables[0].Rows[0]["IGM"].ToString();
          //  ddlSourceCountry.SelectedItem.Text = ds.Tables[0].Rows[0]["CNT"].ToString();
            ddlSourceCountry.Items.FindByText(ds.Tables[0].Rows[0]["CNT"].ToString()).Selected = true;
           string AppType = ds.Tables[0].Rows[0]["AppType"].ToString();
           hdnPortID.Value = ds.Tables[0].Rows[0]["PortID"].ToString();
            Session["AppType"] = AppType; // for bulk import
            if (Session["AppType"].ToString()=="B")
            trBOEHide.Visible = false;
            else
                trBOEHide.Visible = true;
 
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
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
       
        string inserted_flag;
        string CID = Session["CID_A"].ToString();
        FSSAI_SupportClient client = new FSSAI_SupportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DateTimeFormatInfo formatNew = new DateTimeFormatInfo();
            formatNew.ShortDatePattern = "dd/MM/yyyy";
            string IECODE = string.Empty;
            string CFSLocation = string.Empty;
            string ContainerNo = string.Empty;
            string PrefDate = txtBOEDateGA.Text.ToString();
            string IGM_No = txtIGM.Text.Trim(); 
            string ConsDtl = txtConDes.Text.Trim();
            string CountryCode = ddlSourceCountry.SelectedValue;
            //bool boolFlag = client.CheckDuplicateBOEByConsID(txtBOENo.Text, CID);
            bool boolFlag = client.CheckDuplicateBOEByConsID(txtBOENo.Text.Trim(), CID, IGM_No, hdnPortID.Value, PrefDate);
            if (boolFlag == true)
            {
                DIV_ER.Visible = true;
                lbl_Error.Text = "Bill Of Entry NO. Exist Please Try Another One.";
                txtBOENo.Text = string.Empty;
                txtBOENo.Focus();
                return;
            }
            else
            {
                if (!string.IsNullOrEmpty(Convert.ToString(Session["USERID"])))
                {
                    DIV_ER.Visible = false;
                    if (Session["AppType"].ToString() == "B")
                        inserted_flag = client.UpdateBasicConsigmentDetail(CID, IGM_No, ConsDtl, string.Empty, PrefDate, IECODE, CFSLocation, ContainerNo, CountryCode, Session["USERID"].ToString(), "Consignment Basic Details").ToString();
                    else
                        inserted_flag = client.UpdateBasicConsigmentDetail(CID, IGM_No, ConsDtl, txtBOENo.Text, PrefDate, IECODE, CFSLocation, ContainerNo, CountryCode, Session["USERID"].ToString(), "Consignment Basic Details").ToString();
                }
            }

            lbl_Success.Visible = true;
            lbl_Success.Text = "Contact's Updated Successfully";

            Response.Redirect("../Support/EditSupportView.aspx");
      }
        catch (Exception Ex)
        {

            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            DIV_ER.Visible = true;
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);

            CF.WCFProxyHandlingContracts(ref LGN);
            // ds.Dispose();

        }
    }


}