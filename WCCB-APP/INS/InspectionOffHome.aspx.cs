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
using System.Data.SqlClient;
using FSSAI_ImportLogin;

public partial class InspectionOfficer_InspectionOffHome : System.Web.UI.Page
{
    HiddenField HD, BOE, Item, hid_CID, lbl_SMPL;
    string InsID;
    string LastSampleID = string.Empty;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["InspOfficerID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            InsID = Session["InspOfficerID"].ToString();
            if (!IsPostBack)
            {
                BindaAppAckByAO();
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

    }
    void BindaAppAckByAO()
    {
        /// <summary>
        /// Purpose                     : This code block used to fetch unprocessed Samples/Sample Nos/CHA for Inspection Officer Home Page.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.BindaAppAckByAO(InsID);
            Client.Close();
            grd_AppAcknoledgedByAO.DataSource = ds;
            grd_AppAcknoledgedByAO.DataBind();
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
            ds.Dispose();
            ds = null;
        }
    }
    protected void lnk_Process_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To process the application 
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        try
        {
            LinkButton lnkP = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lnkP.NamingContainer;
            HiddenField hid_CID = (HiddenField)row.FindControl("hid_CID");
            HiddenField lbl_SMPL = (HiddenField)row.FindControl("lbl_NoSMPL");
            HiddenField HD = (HiddenField)row.FindControl("hid_HSCode");
            HiddenField Item = (HiddenField)row.FindControl("hid_Item");
            Label lblNSample = (Label)row.FindControl("lblSamples");
            Label lblRSample = (Label)row.FindControl("lblSamples1");

            HiddenField Hdn_BillOfEntry = (HiddenField)row.FindControl("Hdn_BillOfEntry");
            Session["SMPL"] = lbl_SMPL.Value;
            Session["ItemC"] = Item.Value;
            Session["ConsID"] = hid_CID.Value;
            InsertSampleID(hid_CID.Value, Item.Value, HD.Value, lbl_SMPL.Value, lblNSample.Text, lblRSample.Text, Hdn_BillOfEntry.Value);
            BindaAppAckByAO();
            Response.Redirect("PrintSampleID.aspx");
        }
        catch (Exception Ex)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred " + Ex.Message.ToString() + "')", true);
        }
    }
    public void InsertSampleID(string CID, string Item, string HD, string SMPL, string NSample, string RSample, string BillOfEntry)
    {
        /// <summary>
        /// Purpose                     : To insert the SampleID.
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
            CompositeDataTypes1 myprop1 = new CompositeDataTypes1();
            myprop1.ConsignmentID = CID;
            myprop1.InspOfficerID = InsID;//Session["InspOfficerID"].ToString();
            myprop1.HSCode = HD;
            myprop1.NoOfSMPL = NSample;
            myprop1.ItemCode = Item;
            myprop1.NSample = NSample;
            myprop1.RSample = RSample;
            myprop1.BillofEntry = BillOfEntry;
            CompositeDataTypes1 obj = Client.InsertSampleID(myprop1);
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
    protected void grd_AppAcknoledgedByAO_RowCreated(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Design the grid.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                GridView HeaderGrid = (GridView)sender;

                GridViewRow HeaderRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);

                TableCell Cell_Header0 = new TableCell();

                Cell_Header0.Text = "Sr No";
                //Cell_Header0.RowSpan = 2;
                Cell_Header0.HorizontalAlign = HorizontalAlign.Center;
                Cell_Header0.BorderColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header0.Font.Size = 8;
                Cell_Header0.ColumnSpan = 0;
                Cell_Header0.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header0.ForeColor = System.Drawing.ColorTranslator.FromHtml("#E5E5E5");
                HeaderRow.Cells.Add(Cell_Header0);
                HeaderRow.Cells.Add(Cell_Header0);
                grd_AppAcknoledgedByAO.Controls[0].Controls.AddAt(0, HeaderRow);

                TableCell Cell_Header1 = new TableCell();
                //Cell_Header1.RowSpan = 2;
                Cell_Header1.Text = "Consignment ID";
                Cell_Header1.BorderColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header1.HorizontalAlign = HorizontalAlign.Center;
                Cell_Header1.Font.Size = 8;
                Cell_Header1.ColumnSpan = 0;
                Cell_Header1.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header1.ForeColor = System.Drawing.ColorTranslator.FromHtml("#E5E5E5");
                HeaderRow.Cells.Add(Cell_Header1);
                HeaderRow.Cells.Add(Cell_Header1);
                grd_AppAcknoledgedByAO.Controls[0].Controls.AddAt(0, HeaderRow);

                TableCell Cell_Header2 = new TableCell();
                //Cell_Header2.RowSpan = 2;
                Cell_Header2.Text = "Applicant";
                Cell_Header2.BorderColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header2.HorizontalAlign = HorizontalAlign.Center;
                Cell_Header2.Font.Size = 8;
                Cell_Header2.ColumnSpan = 0;
                Cell_Header2.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#E5E5E5");
                HeaderRow.Cells.Add(Cell_Header2);
                HeaderRow.Cells.Add(Cell_Header2);
                grd_AppAcknoledgedByAO.Controls[0].Controls.AddAt(0, HeaderRow);

                TableCell Cell_Header3 = new TableCell();
                //Cell_Header3.RowSpan = 2;
                Cell_Header3.Text = "Products";
                Cell_Header3.Font.Size = 8;
                Cell_Header3.BorderColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header3.HorizontalAlign = HorizontalAlign.Center;
                Cell_Header3.ColumnSpan = 0;
                Cell_Header3.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header3.ForeColor = System.Drawing.ColorTranslator.FromHtml("#E5E5E5");
                HeaderRow.Cells.Add(Cell_Header3);
                HeaderRow.Cells.Add(Cell_Header3);
                grd_AppAcknoledgedByAO.Controls[0].Controls.AddAt(0, HeaderRow);

                TableCell Cell_Header4 = new TableCell();
                Cell_Header4.Text = "Samples";

                Cell_Header4.Font.Size = 8;
                Cell_Header4.BorderColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header4.HorizontalAlign = HorizontalAlign.Center;
                Cell_Header4.ColumnSpan = 2;
                // Cell_Header4.RowSpan = 0;
                Cell_Header4.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header4.ForeColor = System.Drawing.ColorTranslator.FromHtml("#E5E5E5");
                HeaderRow.Cells.Add(Cell_Header4);
                HeaderRow.Cells.Add(Cell_Header4);
                grd_AppAcknoledgedByAO.Controls[0].Controls.AddAt(0, HeaderRow);

                TableCell Cell_Header5 = new TableCell();
                //Cell_Header5.RowSpan = 2;
                Cell_Header5.Text = "Container IDs";
                Cell_Header5.Font.Size = 8;
                Cell_Header5.BorderColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header5.HorizontalAlign = HorizontalAlign.Center;
                Cell_Header5.ColumnSpan = 0;
                Cell_Header5.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header5.ForeColor = System.Drawing.ColorTranslator.FromHtml("#E5E5E5");
                HeaderRow.Cells.Add(Cell_Header5);
                HeaderRow.Cells.Add(Cell_Header5);
                grd_AppAcknoledgedByAO.Controls[0].Controls.AddAt(0, HeaderRow);

                TableCell Cell_Header6 = new TableCell();
                //Cell_Header5.RowSpan = 2;
                Cell_Header6.Text = "Appointment Date";
                Cell_Header6.Font.Size = 8;
                Cell_Header6.BorderColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header6.HorizontalAlign = HorizontalAlign.Center;
                Cell_Header6.ColumnSpan = 0;
                Cell_Header6.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header6.ForeColor = System.Drawing.ColorTranslator.FromHtml("#E5E5E5");
                HeaderRow.Cells.Add(Cell_Header6);
                HeaderRow.Cells.Add(Cell_Header6);
                grd_AppAcknoledgedByAO.Controls[0].Controls.AddAt(0, HeaderRow);


                TableCell Cell_Header7 = new TableCell();
                //Cell_Header5.RowSpan = 2;
                Cell_Header7.Text = "Appointment Time";
                Cell_Header7.Font.Size = 8;
                Cell_Header7.BorderColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header7.HorizontalAlign = HorizontalAlign.Center;
                Cell_Header7.ColumnSpan = 0;
                Cell_Header7.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header7.ForeColor = System.Drawing.ColorTranslator.FromHtml("#E5E5E5");
                HeaderRow.Cells.Add(Cell_Header7);
                HeaderRow.Cells.Add(Cell_Header7);
                grd_AppAcknoledgedByAO.Controls[0].Controls.AddAt(0, HeaderRow);


                TableCell Cell_Header8 = new TableCell();
                //Cell_Header6.RowSpan = 2;
                Cell_Header8.Text = "Actions";
                Cell_Header8.Font.Size = 8;
                Cell_Header8.BorderColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header8.HorizontalAlign = HorizontalAlign.Center;
                Cell_Header8.ColumnSpan = 0;
                Cell_Header8.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
                Cell_Header8.ForeColor = System.Drawing.ColorTranslator.FromHtml("#E5E5E5");
                HeaderRow.Cells.Add(Cell_Header8);
                HeaderRow.Cells.Add(Cell_Header8);
                grd_AppAcknoledgedByAO.Controls[0].Controls.AddAt(0, HeaderRow);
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
    }
    protected void grd_AppAcknoledgedByAO_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AppAcknoledgedByAO.PageIndex = e.NewPageIndex;
        BindaAppAckByAO();
    }


}
