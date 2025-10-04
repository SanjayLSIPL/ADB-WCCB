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

public partial class UserControl_PaymentDetails : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindPaymentDtls();
        }
    }
    private void BindPaymentDtls()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            FSSAIProperty myProp=new FSSAIProperty ();            
            myProp.ConsignmentID=Session["CID_A"].ToString();
            myProp.QType = "1";
            client.Open();
            DataSet ds = client.GetPaymentDtls(myProp);
            gridPayment.DataSource = ds.Tables[0];
            gridPayment.DataBind();
            client.Close();
        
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

    protected void gridPayment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gridPmt = (GridView)e.Row.FindControl("gridPmtType");
            FSSAI_OfficerClient client = new FSSAI_OfficerClient();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            CommonFunctions CF = new CommonFunctions();
            try
            {
                FSSAIProperty myProp = new FSSAIProperty();
                myProp.ConsignmentID = Session["CID_A"].ToString();
                myProp.QType = "2";
                client.Open();
                DataSet ds = client.GetPaymentDtls(myProp);
                gridPmt.DataSource = ds.Tables[0];
                gridPmt.DataBind();
                client.Close();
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

            //string todayDt = DateTime.Today.ToShortDateString();
            //HiddenField hdnDate = (HiddenField)e.Row.FindControl("hdnAppointDt");
            //LinkButton linkAck = (LinkButton)e.Row.FindControl("linkAcknowledge");
            //DateTime todayDateTime;
            //todayDateTime = new DateTime();
            //todayDateTime = DateTime.Parse(todayDt);
            //DateTime previousDtTime;
            //previousDtTime = new DateTime();
            //string previousDt = hdnDate.Value;
            //previousDtTime = DateTime.Parse(previousDt);
            //if (todayDateTime > previousDtTime)
            //{

            //    linkAck.Enabled = false;

            //}


        }
    }
}
