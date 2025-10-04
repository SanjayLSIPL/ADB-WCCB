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
using FSSAI_Officer;
using System.Globalization;

public partial class AO_SampleReturnApprov : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            GetData();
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
    private void GetData()
    {
        /// <summary>
        /// Purpose                     : To Bind the List Of Application(s) for return sample process.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.ReturnSampleProcess(Session["SampleReturn"].ToString());
            Client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lblBOE.Text = ds.Tables[0].Rows[0]["BOE"].ToString();
                lblBOEDate.Text = ds.Tables[0].Rows[0]["BOEDATE"].ToString();
                lblInspectedby.Text = ds.Tables[0].Rows[0]["INSP"].ToString();
                lblInspecteddate.Text = ds.Tables[0].Rows[0]["SAMPLECDATE"].ToString();
                lblNocDate.Text = ds.Tables[0].Rows[0]["NOCDATE"].ToString();
                lblNocRmks.Text = ds.Tables[0].Rows[0]["NOCREMARKS"].ToString();
                lblProduct.Text = ds.Tables[0].Rows[0]["PRD"].ToString();
                lblSampleID.Text = ds.Tables[0].Rows[0]["SampleID"].ToString();
                lblRmkbyUser.Text = ds.Tables[0].Rows[0]["RqSRemark"].ToString();
                lblRequestedDate.Text = ds.Tables[0].Rows[0]["RequestedDate"].ToString();

                ViewState["NOCDate"] = ds.Tables[0].Rows[0]["NOCDate1"].ToString();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }
    protected void btnApprov_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To approve the sample return process details.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// </summary>
        if (Validate())
        {
            FSSAI_OfficerClient client = new FSSAI_OfficerClient();
            FSSAIProperty MyProp = new FSSAIProperty();

            MyProp.SampleID = Session["SampleReturn"].ToString();
            MyProp.SampleCollectedBy = txtSamCollctedBy.Text;
            MyProp.SampleCollectionDate = txtSamCollctedByDate.Text;
            MyProp.SampleReturnApprovedRemark = txtRemarks.Text;
            MyProp.SampleReturnApprovBy = Session["AOID"].ToString();

            client.Open();
            int i = client.ApprovSampleReturn(MyProp);
            client.Close();


                if (i == 1)
                {
                    ER.Visible = false;
                    SC_DIV.Visible = true;
                    lbl_Success.Text = "SampleID " + Session["SampleReturn"].ToString() + " has been return successfully.";
                    btnApprov.Enabled = false;
                }
        }

    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("ListSampleReturn.aspx", false);
    }


    bool Validate()
    {
        bool flag = true;
        DateTimeFormatInfo format = new DateTimeFormatInfo();
        format.ShortDatePattern = "dd/MM/yyyy";

        string SamCollctedDate = txtSamCollctedByDate.Text;
        string CurDate = DateTime.Today.ToString("dd/MM/yyyy");

        DateTime SamCollctedDatet = DateTime.Parse(SamCollctedDate, format);
        DateTime CurrentDate = DateTime.Parse(CurDate, format);
        DateTime NocDate = DateTime.Parse(ViewState["NOCDate"].ToString(), format);


        if (SamCollctedDatet > CurrentDate)
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "Sample Return Date Can't greater then today date.";
        }

        else if (SamCollctedDatet < NocDate)
        {
            flag = false;
            ER.Visible = true;
            SC_DIV.Visible = false;
            lbl_ER.Text = "Sample Return Date Can't before then NOC date.";
        }

        return flag;
    }
}
