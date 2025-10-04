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
using Laboratory;
using FSSAI_ImportLogin;

public partial class Labs_LabHome : System.Web.UI.Page
{
    string LabID;
    string SampleID = "", HScode = "", SampleDispachFrmDate = "", SampleDispachToDate = "";
    static bool Sflag;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "LAB")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["LabID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            LabID = Session["LabID"].ToString();
            if (!IsPostBack)
            {
                BindApplications();
            }
        }
    }



    void BindApplications()
    {
        /// <summary>
        /// Purpose                     : List of Sample(s) Forwarded By Authorized Officers.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
      

        try
        {

            Client.Open();
            ds = Client.BindaApplicationsInLab(LabID);
            gv_Appication.DataSource = ds;
            gv_Appication.DataBind();           
            Client.Close();
            Sflag = true;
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
                Control myControlMenu = Page.Master.FindControl("menu");
                if (myControlMenu != null)
                {
                    myControlMenu.Visible = false;
                }
            }
            
    }
    
    protected void lnk_Process_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : lnk_Process_Click event used to redirect the LabTestDetails page to show the sample details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnk = (LinkButton)sender;
            Label lbl = (Label)lnk.FindControl("lbl_SampleID");
            Label lbl1 = (Label)lnk.FindControl("lbl_Mode");

            HiddenField HID = (HiddenField)lnk.FindControl("hid_ConsignmentID");
            Session["ConsignmentID"] = HID.Value;
            Session["SampleID"] = lbl.Text;
            Session["Mode"] = lbl1.Text;

            //adde by vaseem on 26-12-2013
            HiddenField hdnItemCode = (HiddenField)lnk.FindControl("hdnItemcode");
            Session["ItemCode"] = hdnItemCode.Value;
            //adde by jitendra on 21-11-2014
            HiddenField hdnSDDt = (HiddenField)lnk.FindControl("hdnSDDt");
            Session["SampleDispachDt"] = hdnSDDt.Value;
            Response.Redirect("~/Labs/LabTestDetails.aspx");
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
        }

    }

    protected void gv_Appication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gv_Appication.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindApplications();
        }
        else
        {
            Search();
        }

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindApplications();
        ResetSearch();
    }

    void Search()
    {
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        MyProperties MyProp = new MyProperties();

        DataSet ds = new DataSet();

        if (txtSrchSampleID.Text == "6090220134DVXXX" || txtSrchSampleID.Text == "")
        {
            SampleID = "";
        }
        else
        {
            SampleID = txtSrchSampleID.Text.Trim();
        }
        if (txtSrchHSCode.Text == "02021xxx" || txtSrchHSCode.Text == "")
        {
            HScode = "";
        }
        else
        {
            HScode = txtSrchHSCode.Text.Trim();
        }

        if (txtSrchDispatchFrmDate.Text == "DD/MM/YYYY" || txtSrchDispatchFrmDate.Text == "")
        {
            SampleDispachFrmDate = "";
        }
        else
        {
            SampleDispachFrmDate = txtSrchDispatchFrmDate.Text;
        }
        if (txtSrchDispatchToDate.Text == "DD/MM/YYYY" || txtSrchDispatchToDate.Text == "")
        {
            SampleDispachToDate = "";
        }
        else
        {
            SampleDispachToDate = txtSrchDispatchToDate.Text;
        }
        MyProp.SampleID = SampleID;
        MyProp.HSCode = HScode;
        MyProp.DispatchFrmDate = SampleDispachFrmDate;
        MyProp.DispachToDate = SampleDispachToDate;
        MyProp.LabID = Session["LabID"].ToString();


        try
        {
            Sflag = false;
            Client.Open();
            ds = Client.BindaApplicationsInLabsearch(MyProp);
            Client.Close();
            gv_Appication.DataSource = ds.Tables[0];
            gv_Appication.DataBind();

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
        }

    }

    void ResetSearch()
    {
        txtSrchSampleID.Text = "";
        txtSrchHSCode.Text = "";
        txtSrchDispatchFrmDate.Text = "";
        txtSrchDispatchToDate.Text = "";

    }
}
