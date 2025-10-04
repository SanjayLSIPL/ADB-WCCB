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
using Customs;
using FSSAI_ImportLogin;
using System.Globalization;

public partial class CUSTOMS_CustomsHome : System.Web.UI.Page
{
    FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
    CommonFunctions CF = new CommonFunctions();
    DataTable dt = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CST")
        {
            Response.Redirect("~/error.htm");
        }
        GetNOCList();
    }
    void GetNOCList()
    {
        /// <summary>
        /// Purpose                     : This function is used to get the application details which NOC has been generated.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : FEB 2011
        /// Modification History        : Comments Added by Nandan on 14-06-2016
        /// </summary>
        CustomsClient CLIENT = new CustomsClient();
        string Port = Session["Port"].ToString();
        try
        {
           
            CLIENT.Open();
            DataSet ds = CLIENT.GetRECENTList(Port);
            CLIENT.Close();
            dt = ds.Tables[0];
            DataRow dr = dt.NewRow();
            dr["Name"] = "Total";
            dr["CNT"] = (int.Parse(dt.Rows[0]["CNT"].ToString()) + int.Parse(dt.Rows[1]["CNT"].ToString()) + int.Parse(dt.Rows[2]["CNT"].ToString())).ToString();
            dt.Rows.Add(dr);
            BindChart();
            grd_NOC.DataSource = ds.Tables[1];
            grd_NOC.DataBind();
            grd_NCC.DataSource = ds.Tables[2];
            grd_NCC.DataBind();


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
            CF.WCFProxyHandlingContracts(ref CLIENT);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    void BindChart()
    {
        /// <summary>
        /// Purpose                     : This function is used to get the application details which used to bind chart.
        /// Created by                  : FICS Dovelopment Team
        /// Created on                  : FEB 2011
        /// Modification History        : Comments Added by Nandan on 14-06-2016
        /// </summary>
        Chart1.ChartAreas["ChartArea1"].AxisX.Title = "NOC Status";
        Chart1.ChartAreas["ChartArea1"].AxisX.TitleFont = new System.Drawing.Font("Verdana", 9, System.Drawing.FontStyle.Bold);
        Chart1.ChartAreas["ChartArea1"].AxisY.Title = "Count";
        Chart1.ChartAreas["ChartArea1"].AxisX.MajorGrid.LineColor = System.Drawing.ColorTranslator.FromHtml("#D4D4D4");
        Chart1.ChartAreas["ChartArea1"].AxisY.TitleFont = new System.Drawing.Font("Verdana", 9, System.Drawing.FontStyle.Bold);
        Chart1.ChartAreas["ChartArea1"].AxisY.MajorGrid.LineColor = System.Drawing.ColorTranslator.FromHtml("#D4D4D4");
        Chart1.DataSource = dt;
        Chart1.Series["Categories"].IsValueShownAsLabel = true;
        Chart1.Series["Categories"].IsVisibleInLegend = true;
        Chart1.Series["Categories"].XValueMember = "NAME";
        Chart1.Series["Categories"].YValueMembers = "CNT";
        Chart1.DataBind();
        lnk_AllNOC.Text = dt.Rows[0]["CNT"].ToString();
        lnk_AllNCC.Text = dt.Rows[1]["CNT"].ToString();
        lnk_AllPend.Text = dt.Rows[2]["CNT"].ToString();
        lnk_Total.Text = dt.Rows[3]["CNT"].ToString();
    }
   
   
    protected void lnk_NOC_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : VIEW NOC LINK CLICK EVENT HANDLED HERE.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : NEW
        /// Modification History        : NEW
        /// </summary>
        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow grow = (GridViewRow)lnk.NamingContainer;
            HiddenField hdn_CID = (HiddenField)grow.FindControl("hdn_CID");
            HiddenField hdn_Item = (HiddenField)grow.FindControl("hdn_Item");
            HiddenField hdn_BOE = (HiddenField)grow.FindControl("hdn_BOE");
            HiddenField hdn_HS = (HiddenField)grow.FindControl("hdn_HS");

            Session["App_ID"] = hdn_CID.Value.ToString();
            Session["HS"] = hdn_HS.Value.ToString();
            Session["BOE"] = hdn_BOE.Value.ToString();
            Session["Item"] = hdn_Item.Value.ToString();
            Label lbl_Status = (Label)grow.FindControl("lbl_Status");
            if (lbl_Status.Text == "APPROVED")
            {

                Response.Redirect("NOC.aspx");
            }
            else if (lbl_Status.Text == "REJECTED")
            {
                Response.Redirect("NCC.aspx");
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
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected void lnk_NCC_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : VIEW NOC LINK CLICK EVENT HANDLED HERE.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : NEW
        /// Modification History        : NEW
        /// </summary>
        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow grow = (GridViewRow)lnk.NamingContainer;
            HiddenField hdn_CID = (HiddenField)grow.FindControl("hdn_CID");
            HiddenField hdn_Item = (HiddenField)grow.FindControl("hdn_Item");
            HiddenField hdn_BOE = (HiddenField)grow.FindControl("hdn_BOE");
            HiddenField hdn_HS = (HiddenField)grow.FindControl("hdn_HS");

            Session["App_ID"] = hdn_CID.Value.ToString();
            Session["HS"] = hdn_HS.Value.ToString();
            Session["BOE"] = hdn_BOE.Value.ToString();
            Session["Item"] = hdn_Item.Value.ToString();
            Label lbl_Status = (Label)grow.FindControl("lbl_Status");
            if (lbl_Status.Text == "APPROVED")
            {

                Response.Redirect("NOC.aspx");
            }
            else if (lbl_Status.Text == "REJECTED")
            {
                Response.Redirect("NCC.aspx");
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
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CUSTOMS/NOCs.aspx");
    }
    protected void lnk_ViewAllCurrent_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CUSTOMS/NCCs.aspx");
    }
    protected void lnk_AllNOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CUSTOMS/NOCs.aspx");
    }
    protected void lnk_AllNCC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CUSTOMS/NCCs.aspx");
    }
    protected void lnk_AllPend_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CUSTOMS/PendingNOCs.aspx");
    }
    protected void lnk_Total_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CUSTOMS/NocStatus.aspx");
    }
}
