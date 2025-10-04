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
public partial class UserControl_Scrutiny : System.Web.UI.UserControl
{
    bool flag = true;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetPRDforScrutiny();
            
        }
    }
    void GetPRDforScrutiny()
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindAppScrutiny(CID);
            client.Close();

            grd_Scrutiny.DataSource = ds;
            grd_Scrutiny.DataBind();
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
    protected void grd_Scrutiny_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ListBox lstCNTR = (ListBox)e.Row.FindControl("lst_CNTRG");
            HiddenField hdnCTNR = (HiddenField)e.Row.FindControl("hdn_CID");
            DataTable dt = new DataTable();
            DataColumn dc = new DataColumn("ID");
            dt.Columns.Add(dc);
            string[] CntID = hdnCTNR.Value.Split(',');

            foreach (string id in CntID)
            {
                if (id != "")
                {
                    dt.Rows.Add(id);
                }
            }

            lstCNTR.DataSource = dt;
            lstCNTR.DataTextField = "id";
            lstCNTR.DataValueField = "id";
            lstCNTR.DataBind();

            if (lstCNTR.Items.Count > 0)
            {
                lstCNTR.SelectedIndex = 1;
            }
        }
    }

    bool Validation()
    {
        ER1.Visible = false;
        lbl_ER1.Text = "";
        bool Flag = true;
        foreach (GridViewRow GVRow in grd_Scrutiny.Rows)
        {
            TextBox txt_SMPL = (TextBox)GVRow.FindControl("txt_NumSample");
            TextBox txt_Remarks = (TextBox)GVRow.FindControl("txt_Remarks");
            RadioButtonList rbtn_SMPL = (RadioButtonList)GVRow.FindControl("rbtn_ScrutinyReq");
            DropDownList drp_Scrutiny = (DropDownList)GVRow.FindControl("drp_Scrutiny");
            Label lblSamErr = (Label)GVRow.FindControl("lblSamErr");
            Label lblContErr = (Label)GVRow.FindControl("lblContErr");
            Label lblStatusErrErr = (Label)GVRow.FindControl("lblStatusErrErr");
            Label lblRemarkErr = (Label)GVRow.FindControl("lblRemarkErr");
            ListBox lstCNTR = (ListBox)GVRow.FindControl("lst_CNTRG");

            if (drp_Scrutiny.SelectedIndex == 0)
            {
             
                Flag = false;
                ER1.Visible = true;
                lbl_ER1.Text = "ERROR : SELECT SCRUTINY STATUS...!!!";

            }
            else
            {


                if (drp_Scrutiny.SelectedValue == "1")
                {
                    if (rbtn_SMPL.SelectedValue == "1")
                    {
                        if (txt_SMPL.Text.Trim() == "")
                        {
                            Flag = false;
                            ER1.Visible = true;
                            lbl_ER1.Text = "ERROR : ENTER NUMBER OF SAMPLES TO BE COLLECTED...!!!";
                        }


                        //bool selected = false;
                        //foreach (ListItem itm in lstCNTR.Items)
                        //{
                        //    if (itm.Selected == true)
                        //    {
                        //        selected = true;

                        //    }
                        //}

                    }
                    else if (drp_Scrutiny.SelectedValue == "1" && rbtn_SMPL.SelectedValue == "0")
                    {
                        Flag = false;
                        ER1.Visible = true;
                        lbl_ER1.Text = "ERROR : ENTER REMARKS FOR NOT COLLECTING SAMPLES FOR THIS CONSIGNMENT...!!!";
                    }
                }

                if (drp_Scrutiny.SelectedValue == "3")
                {

                    if (txt_Remarks.Text.Trim() == "")
                    {
                        Flag = false;
                        ER1.Visible = true;
                        lbl_ER1.Text = "ERROR : ENTER REASONS/REMARKS FOR REJECTION...!!!";
                    }
                    else
                    {
                        ER1.Visible = false;
                        lbl_ER1.Text = "";
                    }
                }

            }
        }
        return Flag;
    }


    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        if (Validation())
        {
            UpdateScrutiny();
            if (flag == true)
            {
                Session["MSG"] = "SCRUTINY STATUS UPDATED SUCCESSFULLY FOR FICS APPLICATION : " + Session["CID_A"].ToString();
                Response.Redirect("~/SuccessIn.aspx");
                
            }
            else
            {
                Session["MSG"] = "ERROR OCCURRED : SCRUTINY STATUS COULD NOT BE UPDATED AT THIS TIME";
                Response.Redirect("~/ErrorIn.aspx");
            }
        }
    }
    void UpdateScrutiny()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            string ApplicationNo = Session["CID_A"].ToString();
            int i;
            int Tot_Doc = 0;

            i = grd_Scrutiny.Rows.Count;
            int Tot_Sam = 0;

            string[] HSCODE = new string[i];
            string[] Status = new string[i];
            string[] Remark = new string[i];
            string[] NoofSample = new string[i];
            string[] ContToBeGrounded = new string[i];
            string[] SamlingReqired = new string[i];
            string[] ItemCode = new string[i];
            string[] ClarificationReq = new string[i];
            string[] ClarificationAccepted = new string[i];
            foreach (GridViewRow row in grd_Scrutiny.Rows)
            {
                HiddenField hdnHSCode = (HiddenField)row.FindControl("hdn_HS");
                HiddenField hdnItemCode = (HiddenField)row.FindControl("hdn_ITM");
                DropDownList drpStatus = (DropDownList)row.FindControl("drp_Scrutiny");
                TextBox txtSamRemark = (TextBox)row.FindControl("txt_Remarks");
                TextBox txtSam = (TextBox)row.FindControl("txt_NumSample");
                RadioButtonList rbtn_SMPL = (RadioButtonList)row.FindControl("rbtn_ScrutinyReq");
                if (rbtn_SMPL.SelectedItem.Value == "1")
                {
                    SamlingReqired[Tot_Sam] = "Y";
                }
                else
                {
                    SamlingReqired[Tot_Sam] = "N";
                }
                ListBox lstContToBeGrounded = (ListBox)row.FindControl("lst_CNTRG");

                string cntnr = "";
                if (lstContToBeGrounded.Items.Count > 0)
                    cntnr = lstContToBeGrounded.Items[0].Text;
                foreach (ListItem itm in lstContToBeGrounded.Items)
                {
                    if (itm.Selected == true)
                    {
                        if (cntnr == "")
                            cntnr = itm.Text;
                        else
                            cntnr = cntnr + ", " + itm.Text;
                    }
                }

                Status[Tot_Sam] = drpStatus.SelectedItem.Text;
                Remark[Tot_Sam] = txtSamRemark.Text;
                HSCODE[Tot_Sam] = hdnHSCode.Value;
                NoofSample[Tot_Sam] = txtSam.Text;
                ContToBeGrounded[Tot_Sam] = cntnr;
                ItemCode[Tot_Sam] = hdnItemCode.Value;

                if (drpStatus.SelectedValue == "1")
                {
                    ClarificationAccepted[Tot_Sam] = "Y";
                }
                else
                {
                    ClarificationAccepted[Tot_Sam] = "N";
                }

                if (drpStatus.SelectedValue == "2")
                {
                    ClarificationReq[Tot_Sam] = "Y";
                }
                else
                {
                    ClarificationReq[Tot_Sam] = "N";
                }

                Tot_Sam++;
                FSSAIProperty objProp = new FSSAIProperty();
                objProp.UserID = Session["AOID"].ToString();
                objProp.ApplicationID = ApplicationNo;

                objProp.ClarificationAccepted = ClarificationAccepted;
                objProp.IsSampleRequired = SamlingReqired;
                objProp.ItemCode = ItemCode;
                objProp.ClarificationRequired = ClarificationReq;

                objProp.TotalDocument = Tot_Doc;

                objProp.TotalSample = Tot_Sam;
                objProp.HSCODE = HSCODE;
                objProp.SampleStatus = Status;
                objProp.AORemark = Remark;
                objProp.NoofSample = NoofSample;
                objProp.ContanersToBeGrounded = ContToBeGrounded;

                client.Open();
                client.ForwardAmendedApplication(objProp);
                client.Close();
               
            }
        }
        catch (Exception Ex)
        {
            flag = false;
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
    protected void drp_Scrutiny_IndexChanged(object sender, EventArgs e)
    { 
      DropDownList drpdwn = (DropDownList)sender;
      GridViewRow Row = (GridViewRow)drpdwn.NamingContainer;
      RadioButtonList rbtn = (RadioButtonList)Row.FindControl("rbtn_ScrutinyReq");
      if (drpdwn.SelectedValue == "1")
      {
          rbtn.Enabled = true;
      }
      else
      {
          rbtn.SelectedValue = "0";
          rbtn.Enabled = false;
      }
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ListClarified.aspx");
    }
}
