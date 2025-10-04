using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using System.Data;

public partial class AO_Result_scoreCard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            if (!IsPostBack)
            {
                BindConDetails();
                BindNewCon();
            }
   
    }
   protected void BindNewCon()
    {
        /// <summary>
        /// Purpose                     : To bind the details of already Scoredcard is generated.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        try
        {
            FSSAI_ImportLoginClient Client = new FSSAI_ImportLoginClient();
            Client.Open();
           DataSet DSallready = Client.Consignment_AllreadyScoreGenerated(Session["CID_A"].ToString(), Session["Hscode"].ToString());
            Client.Close();

            if (DSallready.Tables[0].Rows.Count > 0)
            {
                grd_NewCon.DataSource = DSallready;
                grd_NewCon.DataBind();
          
            }
       }
        catch
        {

        }
    }

    private void BindConDetails()
    {
        /// <summary>
        /// Purpose                     : To bind the details consignment resullt scorecard.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_ImportLoginClient Client = new FSSAI_ImportLoginClient();
        Client.Open();
        DataSet Ds = Client.BindProductForConsignmentScorecard(Session["CID_A"].ToString());
        Session["MainDataSet"] = Ds;
        Client.Close();
        grd_NewCon.DataSource = Ds;
        //grd_NewCon.DataBind();
        if (Ds.Tables[0].Rows.Count > 0)
        {
            lblConsId.Text = Ds.Tables[0].Rows[0]["CID"].ToString();
            lblImporter.Text = Ds.Tables[0].Rows[0]["IMP"].ToString();
            lblSrcCntry.Text = Ds.Tables[0].Rows[0]["SRC"].ToString();
            lblIecode.Text = Ds.Tables[0].Rows[0]["IECODE"].ToString();
            lblAppliedOn.Text = Ds.Tables[0].Rows[0]["DT"].ToString();
        }

    }

    protected void grd_NewCon_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[3].Width = 400;
            e.Row.Cells[3].ColumnSpan = 4;
            e.Row.Cells[3].Text = "IRM";
            e.Row.Cells[4].Width = 200;
            e.Row.Cells[4].ColumnSpan = 2;
            e.Row.Cells[4].Text = "Frequency";
            e.Row.Cells[5].Width = 200;
            e.Row.Cells[5].ColumnSpan = 2;
            e.Row.Cells[5].Text = "CRM";
            e.Row.Cells[6].Width = 200;
            e.Row.Cells[6].ColumnSpan = 2;
            e.Row.Cells[6].Text = "Alert";
            e.Row.Cells[7].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = false;
            e.Row.Cells[10].Visible = false;
            e.Row.Cells[11].Visible = false;
            e.Row.Cells[12].Visible = false;

        }

    }
    protected void grd_NewCon_PreRender(object sender, EventArgs e)
    {

    }
}