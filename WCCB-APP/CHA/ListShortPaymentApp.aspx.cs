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
using ShortPayment;
using FSSAI_ImportLogin;
using System.IO;

public partial class CHA_ListShortPaymentApp : System.Web.UI.Page
{

    DataSet ds;
    double Total = 0;
    double TotalPayment = 00;
    int NoofSample = 0;
    string ServiceTax = "";
    string LicenseNo;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null )
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["USERTYPE"].ToString() == "CHA" || Session["USERTYPE"].ToString() == "IMP")
        {
                if(Session["USERTYPE"].ToString() == "CHA")
                LicenseNo = Session["LicenseNo"].ToString();
            else
                LicenseNo = Session["USERID"].ToString();
           

        }

        //BtnClose.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", BtnClose.UniqueID, "");
        //HypOnline.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", HypOnline.UniqueID, "");
        //HypDemand.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", HypDemand.UniqueID, "");
        //BtnGo.OnClientClick = String.Format("fnClickUpdate('{0}','{1}')", BtnGo.UniqueID, "");


        if (!IsPostBack)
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
        ShortPaymentClient client = new ShortPaymentClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            ds = client.BindApplicationForPayment(LicenseNo, Session["USERTYPE"].ToString());
            client.Close();
            Session["dtGrid"] = ds.Tables[1];
            GV_Payment.DataSource = ds.Tables[0];
            GV_Payment.DataBind();
            //Cost.Value = ds.Tables[2].Rows[0][0].ToString();
            //Tax.Value = ds.Tables[2].Rows[0][1].ToString();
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
            //CF.WCFProxyHandlingContracts(ref client);
            //CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    protected void GV_Payment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int TS = 0;
        double TC = 0;
        double STX = 0;
        //string[] SampleID = new string[];
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvSampleDetails = (GridView)e.Row.FindControl("gvSampleDetails");
          

            HiddenField hdnLocation = (HiddenField)e.Row.FindControl("hdnLocation");
            LinkButton lnkProcess1 = (LinkButton)e.Row.FindControl("lnkProcess"); ;
           

            DataTable dtGrid = (DataTable)Session["dtGrid"];

            DataRow[] foundrow;
            foundrow = dtGrid.Select("Location = '" + hdnLocation.Value.ToString() + "'");

            DataTable dt = new DataTable();


            //DataColumn Importer = new DataColumn("Importer");
            //dt.Columns.Add(Importer);

            //DataColumn BillofEntry = new DataColumn("BillofEntry");
            //dt.Columns.Add(BillofEntry);

            DataColumn ConsID = new DataColumn("ConsignmentID");
            dt.Columns.Add(ConsID);

            DataColumn SmplID = new DataColumn("SampleID");
            dt.Columns.Add(SmplID);

            DataColumn SampleType = new DataColumn("SampleType");
            dt.Columns.Add(SampleType);

            DataColumn ShortPayment = new DataColumn("ShortPayment");
            dt.Columns.Add(ShortPayment);

            DataColumn Port = new DataColumn("Port");
            dt.Columns.Add(Port);

            DataColumn PaymentDate = new DataColumn("PaymentDate");
            dt.Columns.Add(PaymentDate);

            DataColumn AEDate = new DataColumn("AEDate");
            dt.Columns.Add(AEDate);

           
                for (int i = 0; i < foundrow.Length; i++)
                {
                    TC += (double.Parse(foundrow[i]["ShortPayment"].ToString()));
                    //Total = (double.Parse(foundrow[i]["NCOST"].ToString())) + (double.Parse(foundrow[i]["RCOST"].ToString()));
                    dt.Rows.Add(foundrow[i]["ConsignmentID"].ToString(), foundrow[i]["SampleID"].ToString(), foundrow[i]["SampleType"].ToString(), foundrow[i]["ShortPayment"].ToString(), foundrow[i]["Port"].ToString(), foundrow[i]["PaymentDate"].ToString(), foundrow[i]["AEDate"].ToString());
                   
                }
            
            TotalPayment = TC;
            NoofSample = foundrow.Length;
            Session["SAMPLECOUNT"] = NoofSample;
            gvSampleDetails.DataSource = dt;
            gvSampleDetails.DataBind();

            e.Row.Cells[3].Text = TotalPayment.ToString() + ".00 (" + NoofSample + " Sample(s))";
            string mTxnId = VerifyPayment(hdnLocation.Value);
            //e.Row.Cells[2].Text = dt.Rows[0]["Importer"].ToString();
            if (mTxnId != "")
            {
                HiddenField hdnMTxnID = (HiddenField)e.Row.FindControl("hdnMTxnID");
                hdnMTxnID.Value = mTxnId;
                lnkProcess1.Text = "Verify Payment";
            }
            //hdnSTax.Value = STX.ToString();
           // hdn_Noofsmpls.Value = TS.ToString();

        }
    }

    protected string VerifyPayment(string location)
    {
        ShortPaymentClient client = new ShortPaymentClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        string mrchid = "";
        try
        {
            client.Open();
            ds = client.VerifyShortPayment(location, LicenseNo);
            client.Close();
           
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count>0 && ds.Tables[0].Rows[0]["Status"].ToString() == "" && ds.Tables[0].Rows[0]["ResponseCode"].ToString() == "")
                mrchid = ds.Tables[0].Rows[0]["MTxnId"].ToString();
            
            //Cost.Value = ds.Tables[2].Rows[0][0].ToString();
            //Tax.Value = ds.Tables[2].Rows[0][1].ToString();
            return mrchid;
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return mrchid;
        }
    }

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        double totalamount = 0;
       
        LinkButton lnkProcess = (LinkButton)sender;
        GridViewRow Row = (GridViewRow)lnkProcess.NamingContainer;
        HiddenField hdnLocation = (HiddenField)Row.FindControl("hdnLocation");
        HiddenField hdnMTxnID = (HiddenField)Row.FindControl("hdnMTxnID");
        //HiddenField hdn_Noofsmpls = (HiddenField)Row.FindControl("hdn_Noofsmpls");
        //HiddenField hdnSTax = (HiddenField)Row.FindControl("hdnSTax");
        GridView grd = (GridView)Row.FindControl("gvSampleDetails");


        DataTable dtGrid = (DataTable)Session["dtGrid"];

        DataRow[] foundrow;
        foundrow = dtGrid.Select("Location = '" + hdnLocation.Value.ToString() + "'");

        DataTable dt = new DataTable();


        //DataColumn Importer = new DataColumn("Importer");
        //dt.Columns.Add(Importer);

        //DataColumn BillofEntry = new DataColumn("BillofEntry");
        //dt.Columns.Add(BillofEntry);

        DataColumn ConsID = new DataColumn("ConsignmentID");
        dt.Columns.Add(ConsID);

        DataColumn SmplID = new DataColumn("SampleID");
        dt.Columns.Add(SmplID);

        DataColumn SampleType = new DataColumn("SampleType");
        dt.Columns.Add(SampleType);

        DataColumn ShortPayment = new DataColumn("ShortPayment");
        dt.Columns.Add(ShortPayment);

        DataColumn Port = new DataColumn("Port");
        dt.Columns.Add(Port);

        DataColumn CHALic = new DataColumn("CHA_LicenceNo");
        dt.Columns.Add(CHALic);



        for (int i = 0; i < foundrow.Length; i++)
        {
            totalamount += (double.Parse(foundrow[i]["ShortPayment"].ToString()));
            //Total = (double.Parse(foundrow[i]["NCOST"].ToString())) + (double.Parse(foundrow[i]["RCOST"].ToString()));
            dt.Rows.Add(foundrow[i]["ConsignmentID"].ToString(), foundrow[i]["SampleID"].ToString(), foundrow[i]["SampleType"].ToString(), foundrow[i]["ShortPayment"].ToString(), foundrow[i]["Port"].ToString(), foundrow[i]["CHA_LicenceNo"].ToString());
           
        }
        Session["SP_Amount"] = totalamount;
        Session["SP_Location"] = hdnLocation.Value.ToString();
        Session["SP_mTxnId"] = hdnMTxnID.Value.ToString();
        dt.TableName = "myTable";
        string result;
        using (StringWriter sw = new StringWriter())
        {
            dt.WriteXml(sw);
            result = sw.ToString();
            Session["SP_Sample"] = result;
        }
        if (lnkProcess.Text == "Pay")
            //this.MPE1.Show();
            Response.Redirect("~/CHA/PaymentGateway_SP.aspx");
        else
        {
            Response.Redirect("~/CHA/VerifyShortPayment.aspx");
        }
    }

    protected void btn_Find_Click(object sender, EventArgs e)
    {
        BindAppForPayment();
    }

    protected void HypOnline_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/CHA/PaymentGateway.aspx?ConsignmentID=" + Session["CID_A"].ToString() + "&Payment=" + Session["Pay"].ToString() + "&Amount=" + Session["Amount"].ToString() + "&ServiceTax=" + Session["Tax"].ToString() + "&TotalSample=" + Session["Sample"].ToString() + "");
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

}