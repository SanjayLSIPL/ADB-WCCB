using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using InspectionOfficer;
using FSSAI_ImportLogin;

public partial class InspectionOfficer_InspectionLog : System.Web.UI.Page
{
    string InspOfficerID;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
        }
        InspOfficerID = Session["InspOfficerID"].ToString();
        if (!IsPostBack)
        {
            BlockCSRF obj = new BlockCSRF();
            bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

            if (!ValidFlag)
            {
                Session.Abandon();
                Response.Redirect("../csrfattack.htm");
            }
            URLRandomNumber randomnumber = new URLRandomNumber();
            Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            lbl_Date.Text = System.DateTime.Today.ToString("dd/MM/yyyy");
            lbl_Name.Text = Session["FULLNAME"].ToString();
            BindSampleGenrated();
        }
        
    }


    void BindSampleGenrated()
    {

        /// <summary>
        /// Purpose                     : This code block used to get the Inspection application.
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
            ds = Client.InspectionLog(InspOfficerID);
            Client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                dtl_InsLog.DataSource = ds.Tables[0];
                dtl_InsLog.DataBind();
            }
            else
            {
                tblmain.Visible = false;
                tblmsg.Visible = true;
            }


        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MessageST = Ex.Message + "ON" + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageST, ssn);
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

    protected void dtl_InsLog_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        /// <summary>
        /// Purpose                     : This code block used to bind the dtl_InsLog DataList dtl_InsLog_ItemDataBound
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 16-10-2012
        /// </summary>

        InspectionOfficerClient Client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblContainer = (Label)e.Item.FindControl("Label6");
                Label lblProduct = (Label)e.Item.FindControl("Label7");
                int countCONT = lblContainer.Text.Replace("\t", "").Length;
                int countPRD = lblProduct.Text.Length;
                string Cont = "";
                string Prd = "";
              if (countPRD > 13)
                {
                    string Char1 = "";
                    int CountChar = 0;
                    int index = 0;
                    string Text = "";
                    while (countPRD > 0)
                    {
                        int Char = countPRD - 13;
                        if (Char >= 13)
                        {
                            Prd = Prd + lblProduct.Text.ToString().Substring(CountChar, 13) + "<br />";
                        }
                        else
                        {
                            Prd = Prd + lblProduct.Text.ToString().Substring(CountChar) + "<br />";
                        }
                        CountChar += 13;
                        countPRD = countPRD - CountChar;
                    }
                    lblProduct.Text = Prd.ToString();
                }
              lblContainer.Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            }
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string MessageST = Ex.Message + "ON" + Ex.StackTrace;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageST, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
}
