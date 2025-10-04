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
using Laboratory;
using System.Data.SqlClient;
using FSSAI_ImportLogin;
using System.Globalization;

public partial class Labs_LabHomeNew : System.Web.UI.Page
{
    string LabID;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }

        if (Session["LabID"] == null)
        {

        }
        else
        {
            LabID = Session["LabID"].ToString();
            if (!IsPostBack)
            {
                BindData();
                bind_Acknowledgement();//add nandan rai for show acknowledgement and ample awaiting update
            }
        }



    }

    // created by nandan rai (28/10/2015)
    protected void bind_Acknowledgement()
    {

        /// <summary>
        /// Purpose                     : function is used to bind the application(s) which is Forwarded By Authorized Officers.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            ds = Client.BindPandingAcknowledagement(LabID);
            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    tabColHeading.Visible = true;
                    Gvpanding.DataSource = ds;
                    Gvpanding.DataBind();
                    MPE1.Show();
                }
                else
                {
                    tabColHeading.Visible = false;
                }
                if (ds.Tables.Count > 1)
                {
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        Tdsamplelab.Visible = true;
                        Gvsamplelab.DataSource = ds.Tables[1];
                        Gvsamplelab.DataBind();
                        MPE1.Show();
                    }
                    else
                    {
                        Tdsamplelab.Visible = false;
                    }
                }

            }
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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
    // end nandan rai
    void BindData()
    {
        /// <summary>
        /// Purpose                     : To get List of Application(s) Sent For Payment.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
 	try
        {

        Client.Open();
        ds = Client.BindDeshBoard(LabID);
        Session["BindGrid"] = ds.Tables[7];
        Client.Close();

        gv_Appication.DataSource = ds.Tables[7];
        gv_Appication.DataBind();

        if (ds.Tables[7].Rows.Count > 0)
        {
            TR_Viewall.Visible = true;
        }
        else
        {
            TR_Viewall.Visible = false;
        }

        lnk_Received.Text = ds.Tables[0].Rows[0][0].ToString();
        lnk_TestResult.Text = ds.Tables[1].Rows[0][0].ToString();
        lnk_Payment.Text = ds.Tables[2].Rows[0][0].ToString();
        lnk_NotFit.Text = ds.Tables[3].Rows[0][0].ToString();
        lnkAnalysyRpt.Text = ds.Tables[4].Rows[0][0].ToString();
        lnkSmplRecReTst.Text = ds.Tables[5].Rows[0][0].ToString();
        lnkResultUpdateReTest.Text = ds.Tables[6].Rows[0][0].ToString();
        LinkButton[] LNK = { lnk_Received, lnk_TestResult, lnk_Payment, lnk_NotFit, lnkAnalysyRpt, lnkSmplRecReTst, lnkResultUpdateReTest };
        foreach (LinkButton L in LNK)
        {
            if (L.Text.Length < 2)
            {
                L.Text = "0" + L.Text;
            }
        }

        foreach (LinkButton L in LNK)
        {
            if (int.Parse(L.Text) > 0)
            {
                L.Enabled = true;
            }
            else
            {
                L.Enabled = false;
            }
        }
        PendingApplicationCheck();

 	}
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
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
    ///Added to  check pending dispatch date should not be less then 24 hr before
    void PendingApplicationCheck()
    {
        DataTable MyDs = (DataTable)Session["BindGrid"];
        int Pending = 0;
        DateTime CurrentDate = DateTime.Now.AddDays(-1);
        for (int i = 0; i < MyDs.Rows.Count; i++)
        {
            DateTime DateOfDispatch = Convert.ToDateTime(MyDs.Rows[i].ItemArray[10]);
            if (DateOfDispatch < CurrentDate)
            {
                Pending = Pending + 1;
            }

        }
        if (Pending >= 1)
        {
            mpe.Show();
        }
    }

    protected void OKButton_Click(object sender, EventArgs e)
    {
        Response.Redirect("../labs/LabHome.aspx", false);
        mpe.Hide();
    }
    protected void lnk_Received_Click(object sender, EventArgs e)
    {
        //Sample's for Receive:
        Response.Redirect("../labs/LabHome.aspx", false);

    }
    protected void lnk_TestResult_Click(object sender, EventArgs e)
    {
        //Sample's for Test Result
        Response.Redirect("../labs/TestResult.aspx", false);

    }
    protected void lnk_Payment_Click(object sender, EventArgs e)
    {
        //sample for Payment
        Response.Redirect("../Labs/PaymentRequests.aspx", false);

    }
    protected void lnk_NotFit_Click(object sender, EventArgs e)
    {
        //Sample Not Fit for Analysis
        Response.Redirect("../Labs/ListNotFit.aspx", false);

    }

    protected void lnkAnalysyRpt_Click(object sender, EventArgs e)
    {
        // Generate Analysis Report(s)  Labs/AllTested.aspx
        Response.Redirect("../Labs/AllTested.aspx", false);
    }
    protected void lnkSmplRecReTst_Click(object sender, EventArgs e)
    {
        // Sample Recieve - ReTest
        Response.Redirect("../Labs/Retest_SamRec.aspx", false);
    }
    protected void lnkResultUpdateReTest_Click(object sender, EventArgs e)
    {
        // Result Update- ReTest
        Response.Redirect("../Labs/ReTest_TestResult.aspx", false);

    }
    protected void lnk_ViewAll_Click(object sender, EventArgs e)
    {
        //Response.Redirect("../Labs/LabHomeAll.aspx", false);
        Response.Redirect("../labs/LabHome.aspx", false);

    }
}
