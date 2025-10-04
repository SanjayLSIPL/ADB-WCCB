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

public partial class AO_GenerateSampleID : System.Web.UI.Page
{
    HiddenField hdn_RadSam;
    HiddenField hdn_NorSam;
    HiddenField hdn_ConID;
    HiddenField hdn_ItemC;
    HiddenField hdn_HS;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindPageData();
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
    void BindPageData()
    {
        /// <summary>
        /// Purpose                     : TO LOAD THE LIST OF CONSIGNMENTS FOR WHICH SAMPLE IDS CAN BE GENERATED.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 17-10-2012
        /// </summary>
        ER1.Visible = false;
        lbl_ER1.Text = "";
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindApplicationForGenerationofSampleID(Session["AOID"].ToString());
            client.Close();
            grd_GenSampleID.DataSource = ds.Tables[0];
            grd_GenSampleID.DataBind();

        }
        catch (Exception Ex)
        {
            ER1.Visible = true;
            lbl_ER1.Text = "An error occourred while loading the data, Please try again later.".ToUpper();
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
    
    protected void grd_GenSampleID_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : REDIRECTION TO NEXT PAGE OF THE LIST
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 17-10-2012
        /// </summary>
        grd_GenSampleID.PageIndex = e.NewPageIndex;
        BindPageData();
    }
    protected void grd_GenSampleID_RowCreated(object sender, GridViewRowEventArgs e)
    {
        /// <summary>
        /// Purpose                     : TO CREATE DYNAMIC HEADER FOR GRID
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 17-10-2012
        /// </summary>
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
            grd_GenSampleID.Controls[0].Controls.AddAt(0, HeaderRow);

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
            grd_GenSampleID.Controls[0].Controls.AddAt(0, HeaderRow);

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
            grd_GenSampleID.Controls[0].Controls.AddAt(0, HeaderRow);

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
            grd_GenSampleID.Controls[0].Controls.AddAt(0, HeaderRow);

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
            grd_GenSampleID.Controls[0].Controls.AddAt(0, HeaderRow);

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
            grd_GenSampleID.Controls[0].Controls.AddAt(0, HeaderRow);

            TableCell Cell_Header6 = new TableCell();
            //Cell_Header6.RowSpan = 2;
            Cell_Header6.Text = "Actions";
            Cell_Header6.Font.Size = 8;
            Cell_Header6.BorderColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
            Cell_Header6.HorizontalAlign = HorizontalAlign.Center;
            Cell_Header6.ColumnSpan = 0;
            Cell_Header6.BackColor = System.Drawing.ColorTranslator.FromHtml("#3B5998");
            Cell_Header6.ForeColor = System.Drawing.ColorTranslator.FromHtml("#E5E5E5");
            HeaderRow.Cells.Add(Cell_Header6);
            HeaderRow.Cells.Add(Cell_Header6);
            grd_GenSampleID.Controls[0].Controls.AddAt(0, HeaderRow);


        }
    }
    protected void lnk_Generate_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : TO GENERATE SAMPLE IDS AND TO REDIRECT TO PRINT SAMPLE PAGE
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 17-10-2012
        /// </summary>
        LinkButton lnkGenerateID = (LinkButton)sender;
        GridViewRow Grow = (GridViewRow)lnkGenerateID.NamingContainer;
        hdn_RadSam = (HiddenField)Grow.FindControl("hdn_RadSam");
        hdn_NorSam = (HiddenField)Grow.FindControl("hdn_NorSam");
        hdn_ConID = (HiddenField)Grow.FindControl("hdn_ConID");
        hdn_ItemC = (HiddenField)Grow.FindControl("hdn_ItemC");
        hdn_HS = (HiddenField)Grow.FindControl("hdn_HS");
        Session["ITEM"] = hdn_ItemC.Value.ToString();
        Session["CID_A"] = hdn_ConID.Value.ToString();
        InsertSample();
        Response.Redirect("PrintSampleID.aspx?Sender=A");
    }
    void InsertSample()
    {
        /// <summary>
        /// Purpose                     : TO GENERATE SAMPLE IDS AND INSERT IN TO DATABASE
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : SEP 2012
        /// Modification History        : 
        /// Modification History        : Comments Added by MUKESH on 17-10-2012
        /// </summary>
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            FSSAIProperty myprop1 = new FSSAIProperty();
            myprop1.ConsignmentID = hdn_ConID.Value.ToString();
            myprop1.AOID = Session["AOID"].ToString();
            myprop1.HSCodeStr = hdn_HS.Value.ToString();
            myprop1.NoOfSMPL = hdn_NorSam.Value;
            myprop1.ItemCodeStr = hdn_ItemC.Value;
            myprop1.RadSample = int.Parse(hdn_RadSam.Value.ToString());

            FSSAIProperty obj = Client.InsertSampleID(myprop1);
            Client.Close();
        }

        catch (Exception Ex)
        {
            ER1.Visible = true;
            lbl_ER1.Text = "AN ERROR OCCURRED WHILE GENERATING THE SAMPLE IDS, SAMPLE IDs NOT DENERATED CORRECTLY.".ToUpper();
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

}
