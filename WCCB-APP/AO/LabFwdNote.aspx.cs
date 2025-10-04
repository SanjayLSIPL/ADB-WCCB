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
using FSSAI_Officer;
using FSSAI_ImportLogin;
using System.Globalization;

public partial class AO_LabFwdNote : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindLaboratory();
           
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
    protected void btn_search_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To Search Considnment according to lab and ao officer
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        if (ValidateForm())
        {
             FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
           
            client.Open();
            string labcode=ddl_lab.SelectedValue.Trim();
            ds = client.BindLaboratorySearch_Details(Session["AOID"].ToString(),labcode,txt_frmdate.Text.Trim(),txt_todate.Text.Trim());
            client.Close();
           
            if (ds.Tables[0].Rows.Count != 0)
            {

                GV_Sample.DataSource = ds.Tables[0];

                GV_Sample.DataBind();
                pnl_search.Visible = true;
                lblSearchresult.Text = "Displaying Results for " + ddl_lab.SelectedItem.Text;
                lblSearchresult.Visible = true;
                 GV_Sample.Columns[1].Visible=false;

            }
            else
            {
                lblSearchresult.Visible = true;
                lblSearchresult.Text = "No Data Available";
            }
            Bind_AO_Details();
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
        else
        {

        }
    }
    private void BindLaboratory()
    {
        /// <summary>
        /// Purpose                     : To List Of Laboratories.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
           
            client.Open();
            ds = client.BindLaboratorySearch(Session["AOID"].ToString());
            client.Close();          
          

            ddl_lab.DataSource = ds.Tables[0];
            ddl_lab.DataTextField = "LAB";
            ddl_lab.DataValueField = "LabID";
            ddl_lab.DataBind();
            ddl_lab.Items.Insert(0, new ListItem("Select", "0"));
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
    bool ValidateForm()
    {
        /// <summary>
        /// Purpose                     : This function is used to validate the page controls .
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        ER1.Visible = false;
        lblSearchresult.Visible = false;
        pnl_search.Visible = false;
        lbl_ER1.Text = "";
        bool flag = true;

        string fromdate = txt_frmdate.Text.ToString();
        string todate = txt_todate.Text.ToString();
        string CurDate = DateTime.Today.ToString("dd/MM/yyyy");

        if (ddl_lab.SelectedValue != "0")
        {
            if (txt_todate.Text.Trim() == "" || txt_frmdate.Text.Trim() == "")
            {
                ER1.Visible = true;
                lbl_ER1.Text = "From Date/To Date can not  be blank.";
                flag = false;
            }
            else
            {
                DateTimeFormatInfo format = new DateTimeFormatInfo();
                format.ShortDatePattern = "dd/MM/yyyy";

                DateTime fromdt = DateTime.Parse(fromdate, format);
                DateTime todt = DateTime.Parse(todate, format);
                DateTime CurrentDate = DateTime.Parse(CurDate, format);


                if (fromdt > CurrentDate)
                {
                    ER1.Visible = true;
                    lbl_ER1.Text = "From Date can not  be after today's date.";
                    flag = false;
                }
                else if (todt > CurrentDate)
                {
                    ER1.Visible = true;
                    lbl_ER1.Text = "To Date can not  be after today's date.";
                    flag = false;
                }
                else if (fromdt > todt)
                {
                    ER1.Visible = true;
                    lbl_ER1.Text = "From Date can not  be greater than To Date.";
                    flag = false;
                }
            }
        }
        else
        {
            ER1.Visible = true;
            lbl_ER1.Text = "Select Lab Name.";
            flag = false;
        }

        return flag;
    }
    protected void GV_Sample_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Left;

           
        }
    }
    void Bind_AO_Details()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {

            client.Open();
            ds = client.Bind_AO_Details(Session["AOID"].ToString());
            client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lbl_Name.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                lbl_Add.Text = ds.Tables[0].Rows[0]["ADDR"].ToString();
                lbl_State.Text = ds.Tables[0].Rows[0]["STT"].ToString();
                //lblaoname.Text = ds.Tables[0].Rows[0]["AOName"].ToString().Trim();
                //lbldesig.Text = ds.Tables[0].Rows[0]["Desig"].ToString().Trim();
                //lblCity.Text = ds.Tables[0].Rows[0]["City"].ToString().Trim();
                //lblState.Text = ds.Tables[0].Rows[0]["statename"].ToString().Trim();
                //lblPortname.Text = ds.Tables[0].Rows[0]["port_name"].ToString().Trim();
                //lblAddress.Text = ds.Tables[0].Rows[0]["addres"].ToString().Trim();
                //lblPhone.Text = ds.Tables[0].Rows[0]["Phone"].ToString().Trim();
                //lblmobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString().Trim();
                //lblEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString().Trim();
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
            ds.Dispose();
            ds = null;
        }
    }
}
