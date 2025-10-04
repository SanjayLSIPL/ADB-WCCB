using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.IO;
using System.Globalization;
using CHA;
using System.Web.Services;
using FSSAI_ImportLogin;
using InspectionOfficer;
using System.Drawing;

public partial class CHA_Update_Date : System.Web.UI.Page
{
    DataSet dsSam, ds;
    string InsID;
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        if (!Page.IsPostBack)
        {
            if (Session["USERTYPE"] == null)
                Response.Redirect("~/Default.aspx");
            if (Session["InspOfficerID"] == null)
            {
                Response.Redirect("~/AOLogin.aspx");
            }
            else
            {
                //InsID = Session["InspOfficerID"].ToString();
                if (!Page.IsPostBack)
                {
                    BindApplication();
                }
            }
            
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

    

    protected void btn_Update_Click(object sender, EventArgs e)
    {
        if (!ValidateManfDate())
        {
            MPE1.Show();

        }
        else if (lnk_DeleteFile.Visible == false)
        {
            dverro.Visible = true;
            lblerror.Text = "Please Upload Document.";
             MPE1.Show();
        }
        else
        {
            InspectionOfficerClient client = new InspectionOfficerClient();
            try
            {
                client.Open();

                client.Insert_LabelsDate_Log(Convert.ToString(ViewState["ConsID"]), Convert.ToString(ViewState["SampId"]), ViewState["ManfDate"].ToString(), txtManfDate.Text.Trim(), ViewState["BBDate"].ToString(), txtExpDate.Text.ToString(), Convert.ToString(Session["USERID"]), ViewState["FileName"].ToString(), txtremarks.Text);
                client.Close();

                SC.Visible = true;
                lbl_Success.Text = "Date(s) updated successfully."; 
                btn_Update.Enabled = false;
                inpFileIGM1.Attributes.Clear();
                hypDoc.Visible = false;
                inpFileIGM1.Visible = true;
                 btnAttachIGM1.Visible = true;
                lnk_DeleteFile.Visible = false;
                txtremarks.Text = "";
                MPE1.Show();
                
            }
            catch (Exception ex)
            {
                client.Close();
            }
        }
    }

    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        inpFileIGM1.Visible = true;
        btnAttachIGM1.Visible = true;
        lnk_DeleteFile.Visible = false;
        MPE1.Hide();
        BindApplication();

    }

    protected void btnAttachIGM1_Click(object sender, EventArgs e)
    {

        /// <summary>
        /// Purpose                     : To attach the Document which is related the IGM.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        lblerror.Visible = false;
        lblErrBOEAttGA.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
          
            if ((inpFileIGM1.FileName == ""))
            {
               
                lblErrBOEAttGA.Visible = true;
                lblErrBOEAttGA.Text = "Select File to Attach";
               MPE1.Show();

            }
            else
            {
                int fileSzBOE = inpFileIGM1.PostedFile.ContentLength;
                if (fileSzBOE > 3145728)
                {
                    lblErrBOEAttGA.Visible = true;
                    lblErrBOEAttGA.Text = "File size exceeds  3 MB";
                   // return;
                    MPE1.Show();

                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileIGM1.PostedFile.FileName));
                string str = doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string fileName = "AppDocs/" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                ViewState["FileName"] = fileName;

                clsFileUpload.CHA_Doc_Save(inpFileIGM1, fileName);
                //inpFileBOEGA.PostedFile.SaveAs(path + "\\" + fileName);

                hypDoc.Visible = true;
                hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                inpFileIGM1.Visible = false;
                //RequiredFieldValidator11.Visible = false;
                revd.Visible = false;
                btnAttachIGM1.Visible = false;
                lnk_DeleteFile.Visible = true;
                //lnkAddDoc.Visible = true;
                MPE1.Show();
                 
                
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

    

    protected void lnk_DeleteFile_Click(object sender, EventArgs e)
    {
        inpFileIGM1.Attributes.Clear();
        hypDoc.Visible = false;
        inpFileIGM1.Visible = true;
        btnAttachIGM1.Visible = true;
        lnk_DeleteFile.Visible = false;
        MPE1.Show();
    }

    

    protected void lnk_AddMore_Click(object sender, EventArgs e)
    {
       lnkAddDoc.Visible = false;
    }
    

    void BindApplication()
    {
        /// <summary>
        /// Purpose                     : To Get List of Application(s) - For Visual Inspection
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            Client.Open();
            ds = Client.BindPrdforUpdateDates(Session["InspOfficerID"].ToString(), Session["ConsID"].ToString(), "");
            //dsSam = Client.BindSampleforUpdateVisualInsp(InsID);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                Session["dsDetails"] = ds.Tables[1];
                //Session["dsDetails1"] = ds.Tables[1];
                gvSampleUpdate.DataSource = ds;
                gvSampleUpdate.DataBind();
                Client.Close();
                Sflag = true;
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

    protected void gvSampleUpdate_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Bind the nested grid with respect the master grid consignmentID.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                GridView gvSampleUpdateDetails = (GridView)e.Row.FindControl("gvSampleUpdateDetails");
                Label lblAppID = (Label)e.Row.FindControl("lblID");
                Label lblCFSLoc = (Label)e.Row.FindControl("lblCFSLoc");
                Label lbl = (Label)e.Row.FindControl("lbl");
                LinkButton lnkProcess = (LinkButton)e.Row.FindControl("lnkProcess");

                DataRow[] foundrow;
                DataTable dtDet = (DataTable)Session["dsDetails"];
                foundrow = dtDet.Select(" C_ID = '" + lblAppID.Text + "' AND CFSLocation='" + lblCFSLoc.Text + "'");
                DataTable dt = new DataTable();

                DataColumn dcConsId = new DataColumn("C_Id");
                dt.Columns.Add(dcConsId);

                DataColumn dcSamID = new DataColumn("SAMID");
                dt.Columns.Add(dcSamID);

                DataColumn dcPRD = new DataColumn("PRDCTS");
                dt.Columns.Add(dcPRD);

                DataColumn dcBOE = new DataColumn("Cntnr");
                dt.Columns.Add(dcBOE);

                DataColumn HS = new DataColumn("HS");
                dt.Columns.Add(HS);

                DataColumn DESC = new DataColumn("DESC");
                dt.Columns.Add(DESC);

                DataColumn BOE = new DataColumn("BillofEntry");
                dt.Columns.Add(BOE);

                DataColumn MFDate = new DataColumn("ManfDate");
                dt.Columns.Add(MFDate);

                DataColumn BBDate = new DataColumn("BBDate");
                dt.Columns.Add(BBDate);

                DataColumn IGMDate = new DataColumn("IGMDate");
                dt.Columns.Add(IGMDate);
               
                for (int i = 0; i < foundrow.Length; i++)
                {
                    dt.Rows.Add(foundrow[i]["C_Id"].ToString(), foundrow[i]["SAMID"].ToString(), foundrow[i]["PRDCTS"].ToString(), foundrow[i]["Cntnr"].ToString(),
                    foundrow[i]["HS"].ToString(), foundrow[i]["DESC"].ToString(), foundrow[i]["BillofEntry"].ToString(), foundrow[i]["ManfDate"].ToString(), foundrow[i]["BBDate"].ToString(), foundrow[i]["IGMDate"].ToString());
                }

                DataRow[] foundrowPending;
                DataTable dtDet1 = (DataTable)Session["dsDetails1"];
                foundrowPending = dtDet1.Select(" ConsignmentID = '" + lblAppID.Text + "'");

                if (foundrowPending.Length > 0)
                {
                    lbl.Visible = true;
                    lnkProcess.Visible = false;
                }

                if (dt.Rows.Count == 0)
                {
                    gvSampleUpdateDetails.EmptyDataText = "";
                }

                gvSampleUpdateDetails.DataSource = dt;
                gvSampleUpdateDetails.DataBind();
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

    protected void lnk_Update_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To view and print the sample details. 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>
        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
            Label SampId = (Label)row.FindControl("lblSmpId");
            Label lblMfDate = (Label)row.FindControl("lblMfDate");
            Label lblExpDate = (Label)row.FindControl("lblExpDate");
            Label lblArrivalDate = (Label)row.FindControl("lblArrivalDate");
            //HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
            //HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
            //HiddenField hdnSender = (HiddenField)row.FindControl("hdnSender");
            //Label lblCFSLoc = (Label)row.FindControl("lblCFSLoc");
            ViewState["ConsID"] = hdnAppID.Value;
            //Session["HSCode"] = hdnHS.Value;
            ViewState["SampId"] = SampId.Text;
            ViewState["ManfDate"] = lblMfDate.Text;
            ViewState["BBDate"] = lblExpDate.Text;
           // ViewState["ItemCode"] = hdnAppID.Value;


            //Session["Sender"] = hdnSender.Value;
            //Session["CfsforSample"] = lblCFSLoc.Text;
            //Response.Redirect("~/INS/PrintSampleID.aspx");
            //Response.Redirect("~/INS/SampleDetails.aspx", false);
            txtManfDate.Text = lblMfDate.Text;
            txtExpDate.Text = lblExpDate.Text;
            lblSampleId.Text = SampId.Text;
            lblConsId.Text = hdnAppID.Value;
            lblIGMDate.Text = lblArrivalDate.Text;
            hdnIGMDate.Value = lblArrivalDate.Text;
           
            if (!inpFileIGM1.HasFile)
            {
                hypDoc.Visible = false;
            }
            trIGMDtls.Visible = true;
            dverro.Visible = false;
            SC.Visible = false;
            btn_Update.Enabled = true;
            MPE1.Show();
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

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        inpFileIGM1.Visible = true;
        //RequiredFieldValidator11.Visible = true;
        btnAttachIGM1.Visible = true;
        lnk_DeleteFile.Visible = false;
        MPE1.Hide();
        BindApplication();
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("updateVisualInsp.aspx");
    }

    public bool ValidateManfDate()//For validating Manf. Date against IGM Date
    {

        if (lblIGMDate.Text != "" && txtManfDate.Text != "")
        {
            
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            DateTime IGMDate = DateTime.Parse(lblIGMDate.Text, format); //document.getElementById("<%=txtIGMDate.ClientID %>").value;
            DateTime ManfDate = DateTime.Parse(txtManfDate.Text, format);
            if (IGMDate < ManfDate)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Manufacturing Date can not be greater than IGM/Arrival Date.')", true);
                return false;
            }
            else
            {
              return true;
            }
        }
        else
        {
            return true;
        }

    }
  
}
