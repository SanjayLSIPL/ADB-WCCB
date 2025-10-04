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
using IMPORTER;
using System.Globalization;
using FSSAI_ImportLogin;

public partial class UserControl_ImporterDet : System.Web.UI.UserControl
{
    string AppID;
    /// <summary>
    /// Purpose                     : To Bind the Details of IMPORTER.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : CREATED NEW.
    /// </summary>
    protected void Page_Load(object sender, EventArgs e)
    {
        AppID = Session["CID_A"].ToString();
        if (!IsPostBack)
        {
            Bind_Imp_Details();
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
            ds = client.BindIMPDetails(AppID, "");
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
                    lbl_IssueDate.Text = ds.Tables[0].Rows[0]["DT"].ToString();
                    lbl_IssuedFrom.Text = ds.Tables[0].Rows[0]["LOC"].ToString();

                    if (ds.Tables[0].Rows[0]["MB"].ToString() == "")
                    {
                        lbl_Mobile.Text = "NOT AVAILABLE";
                    }
                    else
                    {
                        lbl_Mobile.Text = ds.Tables[0].Rows[0]["MB"].ToString();
                    }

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
