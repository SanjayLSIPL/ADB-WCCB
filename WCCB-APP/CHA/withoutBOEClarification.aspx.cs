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

public partial class CHA_withoutBOEClarification : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.MaintainScrollPositionOnPostBack = true;
        if (Session["USERID"] != null && Session["USERTYPE"] != null)
        {
            if (Session["USERTYPE"].ToString() == "CHA" || Session["USERTYPE"].ToString() == "IMP")
            {
                Page.MaintainScrollPositionOnPostBack = true;
                if (!Page.IsPostBack)
                {
                    Bind_KBOE_Log();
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
            else
            {
                Response.Redirect("~/error.htm");
            }
        }
        else
        {
            Response.Redirect("~/error.htm");
        }
    }

    private void Bind_KBOE_Log()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind List of Application(s) - Without BOE Pending for Clarification.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2014
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        try
        {
            client.Open();
            DataSet ds = client.BOEForClarification(Convert.ToString(Session["LicenseNo"]));
            GVLabPFA.DataSource = ds.Tables[0];
            GVLabPFA.DataBind();
            client.Close();
        }
        catch (Exception ex)
        {
            client.Close();
        }
    }

    protected void GVLabPFA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblPFa = (Label)e.Row.FindControl("lblFile");
            HyperLink lnkFile = (HyperLink)e.Row.FindControl("lnkFile");

            if (lblPFa != null)
            {
                if (lblPFa.Text == "N/A")
                {
                    lnkFile.Visible = false;
                }
                else
                {
                    lnkFile.Visible = true;
                    lblPFa.Visible = false;
                    lnkFile.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + lblPFa.Text;
                }
            }
        }
    }

    protected void GVLabPFA_RowEditing(object sender, GridViewEditEventArgs e)
    {

        GVLabPFA.EditIndex = e.NewEditIndex;
      
        Bind_KBOE_Log();
    }
    protected void GVLabPFA_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {

        GVLabPFA.EditIndex = -1;
        Bind_KBOE_Log();
    }
    protected void GVLabPFA_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        /// <summary>
        /// Purpose                     : This event is used for update the BoE log.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();

        string UniqueId = GVLabPFA.DataKeys[e.RowIndex].Value.ToString();
        TextBox txtBOE = (TextBox)GVLabPFA.Rows[e.RowIndex].FindControl("txtBOE");
        TextBox txtDate = (TextBox)GVLabPFA.Rows[e.RowIndex].FindControl("txtDate");
        FileUpload FileUpload = (FileUpload)GVLabPFA.Rows[e.RowIndex].FindControl("FileUpload");
        HiddenField hdnIEcode = (HiddenField)GVLabPFA.Rows[e.RowIndex].FindControl("hdnIECODE");
        Label lblName = (Label)GVLabPFA.Rows[e.RowIndex].FindControl("lblName");
        Label ConsignmentID = (Label)GVLabPFA.Rows[e.RowIndex].FindControl("ConsignmentID");
        
        client.Open();
        string doc_ID = client.Get_DocumentID();

        string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
        string ext = Path.GetExtension(Path.GetFileName(FileUpload.PostedFile.FileName));
        string str = doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
        string fileName = "AppDocs/BOE_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;


        clsFileUpload.CHA_Doc_Save(FileUpload, fileName);
        
        if (txtBOE.Text.Trim() == "N/A" || txtDate.Text.Trim() == "N/A")
        {
            lblMsg.Text = "Invalid Value  N/A ";
        }
        else
        {
            string returnvalue = client.UpdateBOE_Log(ConsignmentID.Text, hdnIEcode.Value, txtBOE.Text.Trim(), fileName, Convert.ToString(Session["LicenseNo"]), txtDate.Text.Trim(), "", UniqueId, "13");
        if (returnvalue == "1")
                    {
                        lblMsg.Text = "BOE Updated for" + " " + lblName.Text;
                        GVLabPFA.EditIndex = -1;
                        Bind_KBOE_Log();
                    }
                    else
                    {
                        lblMsg.Text = "Bill Of Entry No. Already Exists!!";
                        GVLabPFA.EditIndex = -1;
                        Bind_KBOE_Log();
                    }

        }
     client.Close();



    }
}