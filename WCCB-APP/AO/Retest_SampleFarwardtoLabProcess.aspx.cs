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
using ReTest;

public partial class AO_Retest_SampleFarwardtoLabProcess : System.Web.UI.Page
{
    DataTable DTLab = new DataTable();
    DataTable DTTests = new DataTable();
    bool flag = true;
    bool flag1 = false;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            /// <summary>
            /// Purpose                     : BINDING OF LABS AND TESTS LISTS.
            /// Created by                  : Mukesh Kumar
            /// Created on                  : OCT 2012
            /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
            /// Modification History        : Comments Added by Mukesh on 19-10-2012
            /// </summary>
            DTLab = (DataTable)Session["LAB"];
            DTTests = (DataTable)Session["TESTS"];
            drp_Labs.DataSource = DTLab;
            drp_Labs.DataTextField = DTLab.Columns["LN"].ToString();
            drp_Labs.DataValueField = DTLab.Columns["LID"].ToString();
            drp_Labs.DataBind();
            drp_Labs.Items.Insert(0, new ListItem("-Select-"));
            lst_Tests.DataSource = DTTests;
            lst_Tests.DataTextField = DTTests.Columns["TT"].ToString();
            lst_Tests.DataValueField = DTTests.Columns["TID"].ToString();
            lst_Tests.DataBind();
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
    bool Validate1()
    {
        /// <summary>
        /// Purpose                     : VALIDATION OF DATA ENTRY AND SELECTION IN TEXT BOXES AND DROP DOWN LISTS.
        /// Created by                  : Mukesh Kumar
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
        /// Modification History        : Comments Added by Mukesh on 19-10-2012
        /// </summary>
        if (drp_DispatchMode.SelectedIndex == 0)
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "PLEASE SELECT MODE OF DISPATCH FROM THE LIST.";
        }
        else if (drp_Labs.SelectedIndex == 0)
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "PLEASE SELECT NAME OF THE LABORATORY FROM THE LIST TO WHICH SAMPLES ARE TO BE SENT.";
        }
        else if (flag1==false)
        {
            flag = false;
            ER.Visible = true;
            lbl_ER.Text = "PLEASE SELECT ATLEAST ONE TEST TO PERFORM ON THE SAMPLE(S), FROM THE LIST OF TESTS.";
        }
        return flag;
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : VALIDATION AND SUBMISSION OF DATA IN SUBMISSION TO LAB TABLE.
        /// Created by                  : Mukesh Kumar
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
        /// Modification History        : Comments Added by Mukesh on 19-10-2012
        /// </summary>
        ER.Visible = false;
        lbl_ER.Text = "";
        SC_DIV.Visible = false;
        lbl_Success.Text = "";
        foreach (ListItem lst in lst_Tests.Items)
        {
            if (lst.Selected == true)
            {
                flag1 = true;
            }
        }
        if (Validate1())
        {
            SC_DIV.Visible = true;
            SubmitToLab();
        }
       
    }
    void SubmitToLab()
    {
        /// <summary>
        /// Purpose                     : FUNCTION TO INSERT SUBMISSION TO LAB DETAILS.
        /// Created by                  : Mukesh Kumar
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 03-09-2012.
        /// Modification History        : Comments Added by Mukesh on 19-10-2012
        /// </summary>
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        ReTestClient client = new ReTestClient();

        try
        {
            //if (Session["myTestToPerform"] != null)
               // Session.Remove("myTestToPerform");
            DataTable dtTest = new DataTable("TestToPerform");

            DataColumn TestToPerform = new DataColumn("TestToPerform", typeof(string));
            dtTest.Columns.Add(TestToPerform);

            //Session["myTestToPerform"] = dtTest;


            foreach (ListItem lst in lst_Tests.Items)
            {
                if (lst.Selected == true)
                    dtTest.Rows.Add(lst.Text);
            }
            dtTest.Rows.Add(txt_SpecialTests.Text);
            string SamID = Session["SAM"].ToString();

            DataSet dsTest = new DataSet();
            dsTest.Tables.Add(dtTest.Copy());
            string xmlTesttoPerform = dsTest.GetXml();

            client.Open();
            int i = client.ForwardSampletoLab(SamID, Session["CID_A"].ToString().Trim(), drp_Labs.SelectedValue, drp_DispatchMode.SelectedItem.Text, txt_DispatchDT.Text.ToString(), Session["AOID"].ToString(), xmlTesttoPerform, txt_Remarks.Text);
            client.Close();
            lbl_Success.Text = "Sample Forwarded To Lab Successfully";
            btn_Submit.Enabled = false;
            btn_Cancel.Text = "Go Back";
        }

        catch (Exception Ex)
        {
            ER.Visible = true;
            lbl_ER.Text = "Error Occurred : Sample Not Forwarded To Lab";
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
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("../AO/Retest_SampleFarwardtoLab.aspx");
    }
}
