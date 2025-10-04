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
using InspectionOfficer;
using FSSAI_ImportLogin;
using FSSAI_Officer;

public partial class INS_ApptRec : System.Web.UI.Page
{
    string InsID = "";

    string ConsignmentID = "", HSCode = "", AppointmentFromDate = "", AppointmentToDate = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
            URLRandomNumber randomnumber = new URLRandomNumber();
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            BindAppntAckByAo();

        }
        
    }
    private void BindAppntAckByAo()
    {

        /// <summary>
        /// Purpose                     : This code block  is used for getting the Appointment Details Acknowledged by AO.
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Comments Added by Saroj on 21-12-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            Sflag = true;
            CompositeDataTypes1 myProp = new CompositeDataTypes1();
            myProp.QType = "4";
            myProp.InspOfficerID = Session["InspOfficerID"]==null?"":Session["InspOfficerID"].ToString();//Check session value by manjur on 16-09-2014
            Client.Open();
            DataSet ds = Client.GetAcknowledgedAppointments(myProp);
            Client.Close();
            //DataTable DT = (DataTable)Session["GetApp"];
            Session["sampDtls"] = ds.Tables[1];
            grd_AppAcknoledgedByAO.DataSource = ds.Tables[0];
            grd_AppAcknoledgedByAO.DataBind();
            if (ds.Tables[0].Rows.Count > 10)
            {
                //lnk_ViewAll.Visible = true;
            }

        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "TMT";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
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
    
    protected void lnk_Process_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To process the application 
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Comments Added by Saroj on 21-12-2012
        /// </summary>
        try
        {
          
            InspectionOfficerClient Client = new InspectionOfficerClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

            try
            {
                LinkButton lnkP = (LinkButton)sender;
                Label lblConsignId = (Label)lnkP.FindControl("lblConsignID");
                Label lblCFSLoc = (Label)lnkP.FindControl("lblCFSLoc");
                HiddenField hdnPort = (HiddenField)lnkP.FindControl("hdnPort");
                CompositeDataTypes1 myprop = new CompositeDataTypes1();
                myprop.QType = "2";
                myprop.ConsignmentID = lblConsignId.Text;
                myprop.PortId = hdnPort.Value;
                myprop.CfsLocation = lblCFSLoc.Text;
                myprop.InspOfficerID = Session["InspOfficerID"].ToString();
                Session["SampCFSLoc"] = lblCFSLoc.Text;
                int rtnVal = 0;
                Client.Open();
                rtnVal = Client.GenerateSample(myprop);
                Client.Close();
                if (rtnVal == 1)
                {
                    Session["ConsID"] = lblConsignId.Text;
                    BindAppntAckByAo();
                   // Response.Redirect("PrintSampleID.aspx", false);
                }

            }
            catch (Exception Ex)
            {
                string ssn;
                string PageName = System.IO.Path.GetFileName(Request.Path);
                string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
                string MassageST = Ex.Message + " On " + Ex.StackTrace;

                if (Session["USERTYPE"] == null)
                {
                    ssn = "Time Out";
                }
                else
                {
                    ssn = Session["USERTYPE"].ToString();
                }

                LGN.Open();
                int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
                LGN.Close();

            }

            finally
            {
                CF.WCFProxyHandlingContracts(ref Client);
                CF.WCFProxyHandlingContracts(ref LGN);
            }


            //Response.Redirect("PrintSampleID.aspx",false);

        }
        catch (Exception Ex)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred " + Ex.Message.ToString() + "')", true);
        }
    }
    public void InsertSampleID(string CID, string Item, string HD, string SMPL, string NSample, string RSample, string BillOfEntry, string portId)
    {
        /// <summary>
        /// Purpose                     : To Create the Sample ID
        /// Created by                  : FICS Development Team
        /// Created on                  : Dec 2012
        /// Modification History        : Comments Added by Saroj on 21-12-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

            CompositeDataTypes1 myprop1 = new CompositeDataTypes1();
            myprop1.ConsignmentID = CID;
            myprop1.InspOfficerID = Session["InspOfficerID"].ToString();
            myprop1.HSCode = HD;
            myprop1.NoOfSMPL = NSample;
            myprop1.ItemCode = Item;
            myprop1.NSample = NSample;
            myprop1.RSample = RSample;
            myprop1.BillofEntry = BillOfEntry;
            myprop1.PortId = portId;
            Client.Open();
            CompositeDataTypes1 obj = Client.InsertSampleID(myprop1);
            //CompositeDataTypes1 obj = Client.InsertSampleID(myprop1);
            Client.Close();

        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MassageST = Ex.Message + " On " + Ex.StackTrace;

            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }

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
    protected void grd_AppAcknoledgedByAO_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AppAcknoledgedByAO.PageIndex = e.NewPageIndex;
        BindAppntAckByAo();
    }
    protected void grd_AppAcknoledgedByAO_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnSampleId = e.Row.FindControl("sampleid") as HiddenField;
            if (hdnSampleId.Value == "Y")
            {
                Label lblMsg = e.Row.FindControl("lblMsg") as Label;
                LinkButton lnkbtnProcess = e.Row.FindControl("lnk_Process") as LinkButton;
                lnkbtnProcess.Visible = false;
                lblMsg.Visible = true;
                lblMsg.Text = "sample ID already generated please go to update inspection page";
            }
            else
            {

                Label lblMsg = e.Row.FindControl("lblMsg") as Label;
                LinkButton lnkbtnProcess = e.Row.FindControl("lnk_Process") as LinkButton;
                lnkbtnProcess.Visible = true;
                lblMsg.Visible = false;

            }

            //GridView gridSampDtl = (GridView)e.Row.FindControl("gridSampDtls");
            //Label lblConsID = (Label)e.Row.FindControl("lblConsignID");
            //Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
            //DataTable sampDetails = (DataTable)Session["sampDtls"];
            //DataTable dtSample = new DataTable();
            //DataRow[] foundrows = sampDetails.Select("ConsignmentID = '" + lblConsID.Text + "' AND CFSLocation='"+lblCFSLoc.Text+"' ");

            //DataColumn dcPrd = new DataColumn("Description");
            //dtSample.Columns.Add(dcPrd);
            //DataColumn dcRadSample = new DataColumn("NoofRadSamples");
            //dtSample.Columns.Add(dcRadSample);
            //DataColumn dcSample = new DataColumn("NoofSample");
            //dtSample.Columns.Add(dcSample);
            //DataColumn dcContId = new DataColumn("ContainerTobeGrounded");
            //dtSample.Columns.Add(dcContId);
            //DataColumn dcBOE = new DataColumn("BillofEntry");
            //dtSample.Columns.Add(dcBOE);
            //for (int i = 0; i < foundrows.Length; i++)
            //{
            //    dtSample.Rows.Add(foundrows[i]["Description"].ToString(), foundrows[i]["NoofRadSamples"].ToString(), foundrows[i]["NoofSample"].ToString(),
            //    foundrows[i]["ContainerTobeGrounded"].ToString(), foundrows[i]["BillofEntry"].ToString());
            //}

            //gridSampDtl.DataSource = dtSample;
            //gridSampDtl.DataBind();
           
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindAppntAckByAo();
        ResetSearch();
    }

    void Search()
    {

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CompositeDataTypes1 myProp = new CompositeDataTypes1();

        if (txtSrchAppID.Text == "" || txtSrchAppID.Text == "")
        {
            ConsignmentID = "";
        }
        else
        {
            ConsignmentID = txtSrchAppID.Text.Trim();
        }

        if (txtAppntFrmDate.Text == "DD/MM/YYYY" || txtAppntFrmDate.Text == "")
        {
            AppointmentFromDate = "";
        }
        else
        {
            AppointmentFromDate = txtAppntFrmDate.Text;
        }
        if (txtAppntToDate.Text == "DD/MM/YYYY" || txtAppntToDate.Text == "")
        {
            AppointmentToDate = "";
        }
        else
        {
            AppointmentToDate = txtAppntToDate.Text;
        }

        if (TxtBOE.Text == "BOE" || TxtBOE.Text == "")
        {
            myProp.BillofEntry = "";
        }
        else
        {
            myProp.BillofEntry = TxtBOE.Text.Trim();
        }
        

        try
        {


            myProp.InspOfficerID = Session["InspOfficerID"].ToString();
            myProp.HSCode = HSCode;
            myProp.AppointmentFromDate = AppointmentFromDate;
            myProp.AppointmentToDate = AppointmentToDate;
            myProp.ConsignmentID = ConsignmentID;
            Client.Open();
            DataSet ds = Client.GetAcknowledgedAppointmentsSearch(myProp);

            Client.Close();
            Session["sampDtls"] = ds.Tables[1];
            grd_AppAcknoledgedByAO.DataSource = ds.Tables[0];
            grd_AppAcknoledgedByAO.DataBind();
            Sflag = false;
            if (ds.Tables[0].Rows.Count > 10)
            {
                
            }

        }

        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "TMT";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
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

    void ResetSearch()
    {
        txtAppntFrmDate.Text = "";
        txtAppntToDate.Text = "";
        txtSrchAppID.Text = "";
        TxtBOE.Text = "";

    }
    protected void lnkViewHistory_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnCID = (HiddenField)row.FindControl("hdnAppIDL");
        Session["CID_A"] = hdnCID.Value.ToString();
        Response.Redirect("AppView.aspx");
    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("ApptRec.aspx");

    }
    protected void lnkViewDetails_Click(object sender, EventArgs e)
    {
        MPE1.Show();
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppIDL");
        GetAcknowledgedAppointmentsDetails(hdnAppID.Value);
    }

    void GetAcknowledgedAppointmentsDetails(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.GetAcknowledgedAppointmentsDetails(Session["InspOfficerID"].ToString(), ConignmentID);
            client.Close();
            Sflag = true;
            gridPrdDtls.DataSource = ds.Tables[0];
            gridPrdDtls.DataBind();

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


}
