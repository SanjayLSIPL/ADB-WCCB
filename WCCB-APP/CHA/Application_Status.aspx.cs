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
using CHA;
using FSSAI_ImportLogin;

public partial class CHA_Application_Status : System.Web.UI.Page
{
    string License = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LicenseNo"] != null)
        {
            License = Session["LicenseNo"].ToString();
        }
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
            BindApplications();
        }
        
    }

    void BindApplications()
    {
        CHAClient Client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DS = new DataSet();
        try
        {
            Client.Open();
            DS = Client.BindApplicationStatus(License);
            Client.Close();
            if (DS.Tables.Count > 0)// Created by nandan rai (17/08/2015) add only if condition if(ds.tables.count>0)
            {
                if (DS.Tables.Count > 1)// Created by nandan rai (17/08/2015) add only if condition if(ds.tables.count>1)
                {
                    Session["PrdDetails"] = DS.Tables[1];
                }
                if (DS.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(Session["NewApp"])))// changed by jitendra as on 04.05.2015
                    {
                        if (Session["NewApp"] == "Y")
                        {
                            if (DS.Tables.Count > 1)// Created by nandan rai (17/08/2015) add only if condition if(ds.tables.count>1)
                            {
                                grd_Current.DataSource = DS.Tables[2];
                                grd_Current.DataBind();
                            }// end nandan rai
                        }
                        else
                        {
                            grd_Current.DataSource = DS.Tables[0];
                            grd_Current.DataBind();
                        }
                    }//******End

                }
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

    protected void grd_Current_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvProducts = (GridView)e.Row.FindControl("gridPrdDtls");
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnConsId");
            if (Session["PrdDetails"] != null && Session["PrdDetails"] != "")// created by nandan rai (24/08/2015) add only if condition if (Session["PrdDetails"] != null && Session["PrdDetails"] != "")
            {
                DataTable prdDetails = (DataTable)Session["PrdDetails"];
                DataTable dt = new DataTable();
                DataRow[] foundrows = prdDetails.Select(" CID_A = '" + hdnAppID.Value + "' ");

                DataColumn dcImporter = new DataColumn("IMP");
                dt.Columns.Add(dcImporter);

                DataColumn dcPrd = new DataColumn("Prd");
                dt.Columns.Add(dcPrd);

                DataColumn CTG = new DataColumn("CTG");
                dt.Columns.Add(CTG);

                DataColumn dcScrutiny = new DataColumn("STTS");
                dt.Columns.Add(dcScrutiny);

                DataColumn dcPmt = new DataColumn("PMTST");
                dt.Columns.Add(dcPmt);

                DataColumn dcInsp = new DataColumn("INSPOFF");
                dt.Columns.Add(dcInsp);

                DataColumn dcLab = new DataColumn("LAB");
                dt.Columns.Add(dcLab);

                DataColumn dcAnalysis = new DataColumn("RES");
                dt.Columns.Add(dcAnalysis);

                DataColumn dcSrcClrReqByTO = new DataColumn("SrcClrReqByTO");
                dt.Columns.Add(dcSrcClrReqByTO);


                //*********Modified this block by Jitendra as on 26.02.2016********************//
                DataColumn FRCM = new DataColumn("FRCM");
                dt.Columns.Add(FRCM);
                //*********Added by Jitendra as on 17.03.2016********************//
                DataColumn BSTTS = new DataColumn("BSTTS");
                dt.Columns.Add(BSTTS);
                //*********Added by Jitendra as on 21.05.2016********************//
                DataColumn PADR = new DataColumn("PADR");
                dt.Columns.Add(PADR);


                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["CTG"].ToString(), foundrows[i]["STTS"].ToString(), foundrows[i]["PMTST"].ToString(),
                    foundrows[i]["INSPOFF"].ToString(), foundrows[i]["LAB"].ToString(), foundrows[i]["RES"].ToString(), foundrows[i]["SrcClrReqByTO"].ToString()
                    , foundrows[i]["FRCM"].ToString(), foundrows[i]["BSTTS"].ToString(), foundrows[i]["PADR"].ToString());
                }
                //******************End********************************************************//
                gvProducts.DataSource = dt;
                gvProducts.DataBind();

            }
        }
    }
    protected void gridPrdDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            //LinkButton Lnk_Payment = (LinkButton)e.Row.FindControl("lnk_Payment");
            //LinkButton Lnk_Clarify = (LinkButton)e.Row.FindControl("lnk_Clarification");

            //if (e.Row.Cells[5].Text == "RESUBMIT")
            //{
            //    e.Row.Cells[5].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            //    Lnk_Clarify.Visible = true;

            //}
            //if (e.Row.Cells[6].Text == "&nbsp;")
            //{
            //    e.Row.Cells[6].Text = "NOT SCRUTINIZED YET";
            //}
            //else if (e.Row.Cells[6].Text == "Y")
            //{
            //    e.Row.Cells[5].Text = "ACCEPTED";
            //    e.Row.Cells[6].Text = "PAID";
            //    e.Row.Cells[6].ForeColor = System.Drawing.Color.Green;
            //}
            //else if (e.Row.Cells[6].Text == "N")
            //{
            //    e.Row.Cells[6].Text = "NOT PAID";
            //    e.Row.Cells[6].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            //}
            //if (e.Row.Cells[7].Text == "&nbsp;")
            //{
            //    e.Row.Cells[7].Text = "NOT GRANTED YET";
            //    e.Row.Cells[7].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            //    e.Row.Cells[8].Text = "NOT SENT YET";
            //    e.Row.Cells[8].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            //    e.Row.Cells[9].Text = "-NA-";
            //    e.Row.Cells[9].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            //}
            //if (e.Row.Cells[8].Text == "NOT SENT")
            //{
            //    e.Row.Cells[9].Text = "-NA-";
            //    e.Row.Cells[9].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            //}
            //if (e.Row.Cells[8].Text.Contains("LAB"))
            //{
            //    e.Row.Cells[8].Text = "NABL Accreditted Lab";
            //}
            //if (e.Row.Cells[5].Text == "ACCEPT" && e.Row.Cells[6].Text == "NOT SCRUTINIZED YET")
            //{
            //    e.Row.Cells[5].Text = "ACCEPTED";
            //    e.Row.Cells[6].Text = "PAY";
            //    e.Row.Cells[6].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            //    Lnk_Payment.Visible = true;
            //}

            LinkButton Lnk_Payment = (LinkButton)e.Row.FindControl("lnk_Payment");
            LinkButton Lnk_Clarify = (LinkButton)e.Row.FindControl("lnk_Clarification");
            HiddenField hdnAppStatus = (HiddenField)e.Row.FindControl("hdnAppStatus");
            if (hdnAppStatus.Value == "Y")
            {
                e.Row.Cells[2].Text = "-NA-";
                e.Row.Cells[3].Text = "NEW APPLICATION";
                e.Row.Cells[4].Text = "NOT SCRUTINIZED YET";
                e.Row.Cells[5].Text = "-NA-";
            }
             if (e.Row.Cells[3].Text == "RESUBMIT")
            {
                e.Row.Cells[3].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                Lnk_Clarify.Visible = true;

            }
             // Changed by Jitendra as on 04.05.2015
            if (Server.HtmlDecode (e.Row.Cells[4].Text).Trim() =="")
            {
                if (e.Row.Cells[3].Text == "ACCEPT")
                {
                    e.Row.Cells[4].Text = "NOT PAID";
                    e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                    Lnk_Payment.Visible = true;
                }
             
                else
                    e.Row.Cells[4].Text = "NOT SCRUTINIZED YET";
            }
                //*********************End******************************//
            else if (e.Row.Cells[4].Text == "Y")
            {
                e.Row.Cells[3].Text = "ACCEPT";
                e.Row.Cells[4].Text = "PAID";
                e.Row.Cells[4].ForeColor = System.Drawing.Color.Green;
            }
            else if (e.Row.Cells[4].Text == "N")
            {
                e.Row.Cells[4].Text = "NOT APPROVED BY AO";
                e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            }
            if (Server.HtmlDecode (e.Row.Cells[5].Text).Trim() =="")
            {
                e.Row.Cells[5].Text = "NOT GRANTED YET";
                e.Row.Cells[5].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                e.Row.Cells[6].Text = "NOT SENT YET";
                e.Row.Cells[6].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                e.Row.Cells[7].Text = "-NA-";
                e.Row.Cells[7].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            }
            if (e.Row.Cells[6].Text == "NOT SENT")
            {
                e.Row.Cells[7].Text = "-NA-";
                e.Row.Cells[7].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            }
            if (e.Row.Cells[6].Text.Contains("LAB"))
            {
                e.Row.Cells[6].Text = "NABL Accreditted Lab";
            }
            if (e.Row.Cells[3].Text == "ACCEPT" && e.Row.Cells[3].Text == "NOT SCRUTINIZED YET" || e.Row.Cells[2].Text == "ACCEPT" && e.Row.Cells[3].Text == "NOT PAID/APPROVED")
            {
                e.Row.Cells[3].Text = "ACCEPTED";
                e.Row.Cells[4].Text = "PAY";
                e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                Lnk_Payment.Visible = true;
            }
           
            //*********************Added By Jitendra as on 08.04.2015**********************************//
            if (e.Row.Cells[3].Text == "REJECT")
            {
                e.Row.Cells[2].Text = "-NA-";
                e.Row.Cells[3].Text = "REJECTED";
                e.Row.Cells[4].Text = "-NA-";
                e.Row.Cells[5].Text = "-NA-";
                e.Row.Cells[6].Text = "-NA-";
                e.Row.Cells[7].Text = "-NA-";
            }
            if (e.Row.Cells[4].Text == "PAID" || e.Row.Cells[4].Text == "NOT PAID")
            {
                e.Row.Cells[3].Text = "ACCEPTED";
            }
            Label lbl_Action = (Label)e.Row.FindControl("lbl_Action");
            if (Lnk_Clarify.Visible == true || Lnk_Payment.Visible == true)
            {
                lbl_Action.Visible = false;
            }
            else
            {
                lbl_Action.Visible = true;
            }
            //******************Added By Jitendra as on 11.02.2016********************//
            if (e.Row.Cells[2].Text != "ACCEPT")
            {
                e.Row.Cells[4].Text = "-NA-";
            }
            //*********************************End***********************************//
         
            e.Row.Cells[3].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");
            //****************************End************************************************************//
            //*******************Added BY Jitendra as on 26.02.2016************************//
            HiddenField hdnFRCM = (HiddenField)e.Row.FindControl("hdnFRCM");
            HiddenField hdnPADR = (HiddenField)e.Row.FindControl("hdnPADR");// Added By Jitendra as on 20.05.2016
            Label lbl_NOC = (Label)e.Row.FindControl("lbl_NOC");
            if (hdnFRCM.Value.Trim() == "N" && e.Row.Cells[3].Text == "ACCEPTED")
            {
                lbl_NOC.Visible = true;
                Lnk_Payment.Visible = false;
                Lnk_Clarify.Visible = false;
                lbl_Action.Visible = false;
                e.Row.Cells[4].Text = "Sampling Not Required.";
                e.Row.Cells[6].Text = "N/A";
            }
            else
                lbl_NOC.Visible = false;
            //***************************End***********************************************//
            //*******************Added BY Jitendra as on 17.03.2016************************//

            if (e.Row.Cells[8].Text == "REJECTED")
            {
                lbl_NOC.Visible = false;
                Lnk_Payment.Visible = false;
                Lnk_Clarify.Visible = false;
                lbl_Action.Visible = true;
            }
            //else
               // lbl_NOC.Visible = false;
            //***************************End***********************************************//
        }
    }

    protected void lnk_Payment_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CHA/List_Payment.aspx");
    }

    protected void lnk_Clarification_Click(object sender, EventArgs e)
    {
        Response.Redirect("../CHA/ClarificationAppList.aspx");
    }

    protected void grd_Current_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_Current.PageIndex = e.NewPageIndex;
        BindApplications();
    }
}
