using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Laboratory;
using System.IO;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using FSSAI_ImportLogin;
using FSSAI_Officer;

public partial class Labs_Lab_Employee : System.Web.UI.Page
{
    string SampleID1, LabID;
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
                Bind_Grid(LabID);
            
            }
           
        }
    }
    protected void Bind_Grid(string lab_ID)
    {
        /// <summary>
        /// Purpose                     : To get the lab details on the basis of lab id.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        bool Flag = true;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {            
            client.Open();
            ds = client.Bind_labDetails(lab_ID);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                Grd_labdetails.DataSource = ds.Tables[0];
                Grd_labdetails.DataBind();
            }
            else
            {
                lbl_no.Text = "No Employee Data on Your lab";
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                ddl_designation.DataSource = ds.Tables[1];
                ddl_designation.DataTextField = "Designation_Name";
                ddl_designation.DataValueField = "Designation_ID";
                ddl_designation.DataBind();
                ddl_designation.Items.Insert(0, new ListItem("Select the Designation", "0"));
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void btn_Actionclick(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To update the lab employee details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try{
        LinkButton lnk = (LinkButton)sender;
        GridViewRow GRD = (GridViewRow)lnk.NamingContainer;
        HiddenField hdn_empid = (HiddenField)GRD.FindControl("hdn_empid");
        string employee_ID = hdn_empid.Value;
        string action ="";
        if (lnk.Text == "Active")
        {
            action = "Y";
        }
        else
        {
            action = "N";
        }
   /***************************************************/
        client.Open();
        int i = client.update_labEmployee(employee_ID,action);
        client.Close();
        if (i != 0)
        {
            ScriptManager.RegisterClientScriptBlock(Page,Page.GetType(),"msg","alert('Update Successfully!')",true);
            Bind_Grid(LabID);
            update_Grid.Update();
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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void btn_saveclick(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This function is used to insert the lab employee details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {          
            client.Open();
             int i = client.insert_labEmployee(Session["LabID"].ToString(), txt_employeeName.Text, txt_employeeMobile.Text, txt_emailID.Text, ddl_designation.SelectedValue);
            client.Close();
            if (i != 0)
            {
                //Added By Jitendra as on 14-Feb-2014
                if (i == -1)
                {
                    ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "msg", "alert('Employee name exists !!')", true);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "msg", "alert('Inserted Successfully!')", true);
                }
                //***********************************//
                txt_emailID.Text = ""; txt_employeeMobile.Text = ""; txt_employeeName.Text = "";
                Bind_Grid(LabID);
                update_table.Update();
                update_Grid.Update();
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "msg", "alert('Value Not Inserted!')", true);
                txt_emailID.Text = ""; txt_employeeMobile.Text = ""; txt_employeeName.Text = "";
                Bind_Grid(LabID);
                update_table.Update();
                update_Grid.Update();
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

 

    protected void Grd_labdetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnkStatus=(LinkButton)e.Row.FindControl("lnk_action");
            if (lnkStatus.Text == "Active")
            {
                lnkStatus.Text = "In-Active";
            }
            else  if (lnkStatus.Text == "In-Active")
            {
                lnkStatus.Text = "Active";
            }
        }
    }

    /**************************************************/
}