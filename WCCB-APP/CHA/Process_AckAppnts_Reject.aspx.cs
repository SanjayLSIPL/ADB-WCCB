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
using System.Globalization;
using CHA;
using FSSAI_ImportLogin;


public partial class CHA_Process_AckAppnts_Reject : System.Web.UI.Page
{
    int count = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindAcknowledgeAppointments();
            CheckValidation();
            ViewState["rtnVal"] = "0";
  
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
    void CheckValidation()
    {
        /// <summary>
        /// Purpose                     : This Function is used to validate the date time in case of after 11 am.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
            btnAcknowledge.Enabled = true;
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            string todayDt = DateTime.Today.ToString("dd/MM/yyyy");
            string appointDt = ViewState["AppointDt"].ToString();
            btnAcknowledge.Attributes.Add("onclick", "return GetAlert();");
            DateTime TodayDate = DateTime.Parse(DateTime.Today.ToString("dd/MM/yyyy"), format);
            DateTime ApptDate = DateTime.Parse(appointDt.ToString(), format);
            if (TodayDate == ApptDate)//(todayDt == appointDt)
            {                
                string currentTime = DateTime.Now.ToString("HHmm");
                string appntTime = "1100";
                if (int.Parse(currentTime) > int.Parse(appntTime))
                {
                    btnAcknowledge.Attributes.Remove("onclick");
                    btnAcknowledge.Attributes.Add("onclick", "return DateTimeAlert()");
                }
                else
                {
                    // btnAcknowledge.Attributes.Add("onclick", "return GetAlert();");
                }
            }
         
            if (TodayDate > ApptDate)
            {
                //btnAcknowledge.Enabled = false;
                btnAcknowledge.Attributes.Remove("onclick");
                btnAcknowledge.Attributes.Add("onclick", "return PassedDateTimeAlert()");
            }
        
          
    }

    
  private void BindAcknowledgeAppointments()
    {
        /// <summary>
        /// Purpose                     :  This function is used to get the Acknowledge Appointments viewed by CHA.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DS = new DataSet();

        try
        { 
           //  Session["ApptDt"]
            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.QType = "6";
            myProp.CHA_LicenceNo = Session["LicenseNo"].ToString();
            Client.Open();
            DS = Client.GetAcknowledgeAppointments(myProp);
            Client.Close();
           Session["ImpDtlforCHA"] = DS.Tables[1];
           Session["PrdDetails"] = DS.Tables[2];
         //  ViewState["AppointDt"] = DS.Tables[2].Rows[0]["AppointmentDtCheck"].ToString();
           //ViewState["AppointmentType"] = DS.Tables[1].Rows[0]["AppointmentType"].ToString();
            lblApplication.Text = Session["CID"].ToString();
            DataTable Prddt = new DataTable();

            DataRow[] foundrows1 = DS.Tables[2].Select("ConsignmentID = '" + Session["CID"].ToString() + "' AND CFSLocation='" + Session["CFS"].ToString() + "'AND ApptDate='" + Session["ApptDt"].ToString() + "' AND Inspector='" + Session["hdnInsp"].ToString() + "' ");
            DataColumn dcPrd = new DataColumn("Prd");
            Prddt.Columns.Add(dcPrd);

            DataColumn dcHSCode = new DataColumn("HS");
            Prddt.Columns.Add(dcHSCode);

            DataColumn dcCFSLocation = new DataColumn("CFSLocation");
            Prddt.Columns.Add(dcCFSLocation);

            DataColumn dcAppointmentDt = new DataColumn("AppointmentDt");
            Prddt.Columns.Add(dcAppointmentDt);

            DataColumn dcItemCode = new DataColumn("ItemCode");
            Prddt.Columns.Add(dcItemCode);

            DataColumn dcAppointmentDtCheck = new DataColumn("AppointmentDtCheck");
            Prddt.Columns.Add(dcAppointmentDtCheck);

            DataColumn dcAppointmentType = new DataColumn("AppointmentType");
            Prddt.Columns.Add(dcAppointmentType);

            for (int i = 0; i < foundrows1.Length; i++)
            {
                Prddt.Rows.Add(foundrows1[i]["Prd"].ToString(), foundrows1[i]["HS"].ToString(), foundrows1[i]["CFSLocation"].ToString(), foundrows1[i]["AppointmentDt"].ToString(), foundrows1[i]["ItemCode"].ToString(), foundrows1[i]["AppointmentDtCheck"].ToString(), foundrows1[i]["AppointmentType"].ToString());
                 ViewState["AppointDt"]= foundrows1[i]["AppointmentDtCheck"].ToString();
            }
            if (Prddt.Rows.Count > 0)
            {
                tblAppid.Visible = true;
                trSubmit.Visible = true;
                gvPrd.DataSource = Prddt;
                gvPrd.DataBind();
               
            }
            else
            {
                tblAppid.Visible = false;
                trSubmit.Visible = false;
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

            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            DS.Dispose();
            DS = null;
        }

    }
  

  protected void imgBtnClose_Click(object sender, EventArgs e)
  {
      MPE1.Hide();
      if (ViewState["rtnVal"].ToString() == "1")
      {
          Response.Redirect("AckAppnts_Reject.aspx");
      }

  }

  protected void btnSubmit_Click(object sender, EventArgs e)
  {
      /// <summary>
      /// Purpose                     : This button event is used to update the New Appointment by CHA
      /// Created by                  : FICS Development Team
      /// Created on                  : Feb 2011
      /// Modification History        : Comments Added by jitendra on 09/06/2016
      /// </summary>
      divMsg.Visible = false;
      divDateMsg.Visible = false;
      divVal.Visible = false;

      CHAClient Client = new CHAClient();
      FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
      CommonFunctions CF = new CommonFunctions();
      int rtnVal = 0;

      try
      {
          if (txtAppntmntDt.Text == "")
          {
              divDateMsg.Visible = true;
              MPE1.Show();
              return;
          }

          DateTimeFormatInfo format = new DateTimeFormatInfo();
          format.ShortDatePattern = "dd/MM/yyyy";
          string todayDt = DateTime.Today.ToString("dd/MM/yyyy");
          //HiddenField hdnDate = (HiddenField)e.Row.FindControl("hdnAppointDt");
          //LinkButton linkAck = (LinkButton)e.Row.FindControl("linkAcknowledge");
          //string previousDt = hdnDate.Value.ToString();
          DateTime CurrentDate = DateTime.Parse(todayDt, format);
          DateTime futureAppointDt = DateTime.Parse(txtAppntmntDt.Text.Trim(), format);
          if (futureAppointDt < CurrentDate)
          {

              divVal.Visible = true;
              MPE1.Show();
              return;

          }
          Client.Open();
          foreach (GridViewRow Gv in gvPrd.Rows)
          {

              CheckBox Chk = (CheckBox)Gv.FindControl("chkBxSelect");
              HiddenField hdnCFS = (HiddenField)Gv.FindControl("hdnCFS");
              HiddenField hdnItem = (HiddenField)Gv.FindControl("hdnItem");
              //if (Chk.Checked == true)
              //{
                  CompositeDataTypes myProp = new CompositeDataTypes();
                  myProp.QType = "6";
                  myProp.CreatedBy = Session["LicenseNo"].ToString();
                  myProp.ConsignmentID = hdnConsignmentId.Value;
                  myProp.AppointmentDt = txtAppntmntDt.Text.Trim();
                  myProp.UpdatedBy = Session["LicenseNo"].ToString();
                  myProp.UserRemark = txtReason.Text.Trim();
                  myProp.AppointmntTime = drpAppointTime.SelectedValue;
                  myProp.CHA_LicenceNo = Session["LicenseNo"].ToString();
                  myProp.CFSLocation = hdnCFS.Value;
                  myProp.ItemCode = hdnItem.Value;
                  
                  rtnVal = Client.UpdateRejNewAppointment(myProp);
                 
              //}
          }
          Client.Close();
          if (rtnVal == 1)
          {
              txtAppntmntDt.Text = "";
              txtReason.Text = "";
              BindAcknowledgeAppointments();
              divMsg.Visible = true;
              MPE1.Show();
              btnSubmit.Enabled = false;
              ViewState["rtnVal"] = rtnVal.ToString();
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

          CF.WCFProxyHandlingContracts(ref Client);
          CF.WCFProxyHandlingContracts(ref LGN);


      }

  }

  protected void btnCancel_Click(object sender, EventArgs e)
  {
  }

  private void UpdateAckAppointments(string consignmentId, string appointmntDt, string cfsLoc, string nFlag,string Itemcode,string ApptType)
  {
      /// <summary>
      /// Purpose                     : This Function is used to update the New Appointment by CHA
      /// Created by                  : FICS Development Team
      /// Created on                  : Feb 2011
      /// Modification History        : Comments Added by jitendra on 09/06/2016
      /// </summary>
      CHAClient Client = new CHAClient();
      FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
      CommonFunctions CF = new CommonFunctions();
      int rtnVal = 0;

      try
      {
          CompositeDataTypes myProp = new CompositeDataTypes();
          myProp.QType = "7";
          myProp.CreatedBy = Session["LicenseNo"].ToString();
          myProp.ConsignmentID = consignmentId;
          myProp.AppointmentDt = appointmntDt;
          myProp.CFSLocation = cfsLoc;
          myProp.NextDay = nFlag;
          myProp.ItemCode = Itemcode;
          myProp.AppointmentType = ApptType;
          Client.Open();
          rtnVal = Client.UpdateRejAckAppointments(myProp);
          Client.Close();
          if (rtnVal == 1)
          {
              ViewState["rtnVal"] = rtnVal.ToString();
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
          CF.WCFProxyHandlingContracts(ref Client);
          CF.WCFProxyHandlingContracts(ref LGN);
      }

  }
  protected void btnNewAppntmnt_Click(object sender, EventArgs e)
  {
      int Count = 0;
      DataTable Prddt = new DataTable();
      ViewState["CfsLocNewAppnt"] = Session["CFS"].ToString();
      hdnConsignmentId.Value = Session["CID"].ToString();
      //*************BIND PRODUCT DETAILS*********************************//
      lblApptid.Text = Session["CID"].ToString();
      DataColumn dcPrd = new DataColumn("Prd");
      Prddt.Columns.Add(dcPrd);

      DataColumn dcHSCode = new DataColumn("HS");
      Prddt.Columns.Add(dcHSCode);

      DataColumn dcCFSLocation = new DataColumn("CFSLocation");
      Prddt.Columns.Add(dcCFSLocation);

      DataColumn dcAppointmentDt = new DataColumn("AppointmentDt");
      Prddt.Columns.Add(dcAppointmentDt);
      foreach (GridViewRow Gv in gvPrd.Rows)
      {
          
          CheckBox Chk = (CheckBox)Gv.FindControl("chkBxSelect");
          HiddenField hdnCFS = (HiddenField)Gv.FindControl("hdnCFS");
          HiddenField hdnItem = (HiddenField)Gv.FindControl("hdnItem");
      
         // if (Chk.Checked == true)
        //  {
              Count += 1;
              DataTable PrdDtls = (DataTable)Session["PrdDetails"];
             
              //DataRow[] foundrows1 = PrdDtls.Select("ConsignmentID = '" + lblConsignId.Text + "' AND CFSLocation='" + hdnCFS.Value + "'  ");
              DataRow[] foundrows1 = PrdDtls.Select("ConsignmentID = '" + Session["CID"].ToString() + "' AND CFSLocation='" + hdnCFS.Value + "' AND ItemCode='" + hdnItem.Value + "' ");
             for (int i = 0; i < foundrows1.Length; i++)
              {
                  Prddt.Rows.Add(foundrows1[i]["Prd"].ToString(), foundrows1[i]["HS"].ToString(), foundrows1[i]["CFSLocation"].ToString(), foundrows1[i]["AppointmentDt"].ToString());
              }
         // }
      }

      if (Prddt.Rows.Count > 0)
      {
          ER.Visible = false;
          gridAppointment.DataSource = Prddt;
          gridAppointment.DataBind();
          MPE1.Show();
          btnSubmit.Enabled = true;

      }

      //=======================================================//
   
  }
  protected void btnAcknowledge_Click(object sender, EventArgs e)
  {

      ER.Visible = false;

      foreach (GridViewRow Gv in gvPrd.Rows)
      {
          CheckBox Chk = (CheckBox)Gv.FindControl("chkBxSelect");
          HiddenField hdnCFS = (HiddenField)Gv.FindControl("hdnCFS");
          HiddenField hdnItem = (HiddenField)Gv.FindControl("hdnItem");
          HiddenField hdnDate1 = (HiddenField)Gv.FindControl("hdnAppointDt");
          HiddenField hdnApptType = (HiddenField)Gv.FindControl("hdnApptType");
          //if (Chk.Checked == true)
          //{
          string checktodayDt = DateTime.Today.ToString("dd/MM/yyyy");
          string checkAppntDt = hdnDate1.Value.ToString();
          string nextDayFlag = null;
          if (checktodayDt == checkAppntDt)
          {
              string currentTime = DateTime.Now.ToString("HHmm");
              string appntTime = "1100";
              if (int.Parse(currentTime) > int.Parse(appntTime))
              {
                  nextDayFlag = "Y";
              }

          }
          UpdateAckAppointments(Session["CID"].ToString(), hdnDate1.Value, hdnCFS.Value, nextDayFlag, hdnItem.Value, hdnApptType.Value);
          //}
      }
      if (ViewState["rtnVal"].ToString() == "1")
      {
          Response.Redirect("AckAppnts_Reject.aspx");
      }

     
  }

  protected void gvPrd_RowDataBound(object sender, GridViewRowEventArgs e)
  {
      if (e.Row.RowType == DataControlRowType.DataRow)
      {
        
      }
  }
}