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
using IMPORTER;
using FSSAI_ImportLogin;
using ShortPayment;

public partial class Importer_Imp_Home : System.Web.UI.Page
{
    string IECODE = "";
    int i;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["IECODE"] != null)
        {
            IECODE = Session["IECODE"].ToString();
        }
        if (!IsPostBack)
        {
            BindData();
            BindSampForShortPayment();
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

    void BindData()
    {
        IMPORTERClient Client = new IMPORTERClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Client.Open();
            DataSet DS = Client.IMP_HOMEPAGE(IECODE);
            Client.Close();
            if (DS.Tables[10].Rows[0][0].ToString() == "")
            {
                lnk_New.Text = "00";
            }
            else
            {
                lnk_New.Text = DS.Tables[0].Rows[0][0].ToString();
            }

            lnk_Payment.Text = DS.Tables[1].Rows[0][0].ToString();

            if (DS.Tables[3].Rows[0][0].ToString() == "")
            {
                lnk_Clarification.Text = "00";
            }
            else
            {
                lnk_Clarification.Text = DS.Tables[3].Rows[0][0].ToString();
            }
            
            lnk_Stat.Text = DS.Tables[2].Rows[0][0].ToString();
            lnk_AckChnge.Text = DS.Tables[4].Rows[0][0].ToString();
            lnk_rejAppts.Text = DS.Tables[10].Rows[0][0].ToString();//***Added by Jitendra as on 05.09.2014
            //*******************Added by Jitendra as on 30.01.2016********************//
            lnk_BoEDetails.Text = DS.Tables[12].Rows[0][0].ToString();
            //  lnk_BoEClr.Text = DS.Tables[13].Rows[0][0].ToString();
            //**************End*******************************************************//
            LinkButton[] LNK = { lnk_New, lnk_Payment, lnk_Stat, lnk_Clarification, lnk_AckChnge,
                                    lnk_rejAppts//***Added by Jitendra as on 05.09.2014
                                      ,lnk_BoEDetails,lnk_BoEClr//***Added by Jitendra as on 30.01.2016
                                      
                               };
            foreach (LinkButton L in LNK)
            {
                if (L.Text.Length < 2)
                {
                    L.Text = "0" + L.Text;
                }
            }

            foreach (LinkButton L in LNK)
            {
                if (int.Parse(L.Text) > 0)
                {
                    L.Enabled = true;
                }
                else
                {
                    L.Enabled = false;
                }
            }


            Session["PrdDetails"] = DS.Tables[9];
            grd_Current.DataSource = DS.Tables[5];
            grd_Current.DataBind();
            Session["dtDetails"] = DS.Tables[7];
            Session["dtSample"] = DS.Tables[8];

            gvApplication.DataSource = DS.Tables[6];
            gvApplication.DataBind();

            DS.Dispose();
            DS = null;

        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message + IECODE, ssn);
            LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }

    void BindSampForShortPayment()
    {
        ShortPaymentClient client = new ShortPaymentClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            DataSet ds;
            client.Open();
            ds = client.BindApplicationForPayment(Session["USERID"].ToString(), Session["USERTYPE"].ToString());
            client.Close();
            //Session["dtGrid"] = ds.Tables[1];
            //GV_Payment.DataSource = ds.Tables[0];
            //GV_Payment.DataBind();
            //Cost.Value = ds.Tables[2].Rows[0][0].ToString();
            //Tax.Value = ds.Tables[2].Rows[0][1].ToString();
            if (ds.Tables[0].Rows.Count > 0)
            {
                hypSP.Visible = true;
                trSP.Visible = true;
            }
            else
            {
                hypSP.Visible = false;
                trSP.Visible = false;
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
            //CF.WCFProxyHandlingContracts(ref client);
            //CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    protected void grd_Current_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvProducts = (GridView)e.Row.FindControl("gridPrdDtls");
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnConsId");

            DataTable prdDetails = (DataTable)Session["PrdDetails"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = prdDetails.Select(" CID_A = '" + hdnAppID.Value + "' ");

            DataColumn dcImporter = new DataColumn("IMP");
            dt.Columns.Add(dcImporter);

            DataColumn dcPrd = new DataColumn("Prd");
            dt.Columns.Add(dcPrd);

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

            DataColumn dcAoPmtApprove = new DataColumn("AOApproval");
            dt.Columns.Add(dcAoPmtApprove);

            DataColumn CTB = new DataColumn("CTG");
            dt.Columns.Add(CTB);

            DataColumn SrcClrReqByTO = new DataColumn("SrcClrReqByTO");
            dt.Columns.Add(SrcClrReqByTO);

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
                dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["STTS"].ToString(), foundrows[i]["PMTST"].ToString(),
                foundrows[i]["INSPOFF"].ToString(), foundrows[i]["LAB"].ToString(), foundrows[i]["RES"].ToString(), foundrows[i]["AOApproval"].ToString(), foundrows[i]["CTG"].ToString(),
                 foundrows[i]["SrcClrReqByTO"].ToString(), foundrows[i]["FRCM"].ToString(), foundrows[i]["BSTTS"].ToString(), foundrows[i]["PADR"].ToString());
            }
            //*********end********************//
            gvProducts.DataSource = dt;
            gvProducts.DataBind();
        }
    }

    protected void gridPrdDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //Label lbl_Payment = (Label)e.Row.FindControl("lbl_Payment");
            //Label lbl_Clarify = (Label)e.Row.FindControl("lbl_Clarification");
            //Label lbl_Action = (Label)e.Row.FindControl("lbl_Action");
            //if (e.Row.Cells[5].Text == "RESUBMIT")
            //{
            //    e.Row.Cells[5].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            //    lbl_Clarify.Visible = true;
            //    e.Row.Cells[6].Text = "-NA-";
            //}

            //else if (e.Row.Cells[5].Text == "ACCEPT")
            //{
            //    e.Row.Cells[5].Text = "ACCEPTED";
            //}

            //else if (e.Row.Cells[5].Text == "REJECT")
            //{
            //    e.Row.Cells[5].Text = "REJECTED";
            //    e.Row.Cells[6].Text = "-NA-";
            //    e.Row.Cells[7].Text = "-NA-";
            //    e.Row.Cells[8].Text = "-NA-";
            //    e.Row.Cells[9].Text = "-NA-";
            //}
            //else
            //{
            //    lbl_Clarify.Visible = false;
            //}
            //if (e.Row.Cells[6].Text == "&nbsp;")
            //{
            //    e.Row.Cells[6].Text = "NOT SCRUTINIZED YET";
            //}
            //else if (e.Row.Cells[6].Text == "Y")
            //{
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
            //if (e.Row.Cells[5].Text == "ACCEPTED" && e.Row.Cells[6].Text == "NOT SCRUTINIZED YET")
            //{
            //    e.Row.Cells[6].Text = "NOT PAID";
            //    e.Row.Cells[6].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
            //    lbl_Payment.Visible = true;
            //}
            //else
            //{
            //    lbl_Payment.Visible = false;
            //}
            //if (lbl_Clarify.Visible == true || lbl_Payment.Visible == true)
            //{
            //    lbl_Action.Visible = false;
            //}
            //else
            //{
            //    lbl_Action.Visible = true;
            //}

            Label lbl_Payment = (Label)e.Row.FindControl("lbl_Payment");
            Label lbl_Clarify = (Label)e.Row.FindControl("lbl_Clarification");
            Label lbl_Action = (Label)e.Row.FindControl("lbl_Action");
            HiddenField hdnAppStatus = (HiddenField)e.Row.FindControl("hdnAppStatus");
            if (hdnAppStatus.Value == "Y")
            {
                e.Row.Cells[2].Text = "NEW APPLICATION";
                e.Row.Cells[3].Text = "-NA-";
                e.Row.Cells[4].Text = "NOT SCRUTINIZED YET";
            }
            if (e.Row.Cells[2].Text == "RESUBMIT")
            {
                e.Row.Cells[2].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                lbl_Clarify.Visible = true;
                e.Row.Cells[4].Text = "-NA-";
            }

            else if (e.Row.Cells[2].Text == "ACCEPT")
            {
                e.Row.Cells[2].Text = "ACCEPTED";
            }

            else if (e.Row.Cells[2].Text == "REJECT")
            {
                e.Row.Cells[2].Text = "REJECTED";
                e.Row.Cells[3].Text = "-NA-";
                e.Row.Cells[4].Text = "-NA-";
                e.Row.Cells[5].Text = "-NA-";
                e.Row.Cells[6].Text = "-NA-";
                e.Row.Cells[7].Text = "-NA-";
            }
            else
            {
                lbl_Clarify.Visible = false;
            }
            if (e.Row.Cells[4].Text == "&nbsp;")
            {
                e.Row.Cells[4].Text = "NOT SCRUTINIZED YET";
            }
            else if (e.Row.Cells[4].Text == "Y")
            {
                e.Row.Cells[4].Text = "PAID";
                e.Row.Cells[4].ForeColor = System.Drawing.Color.Green;
            }
            else if (e.Row.Cells[4].Text == "N")
            {
                if (e.Row.Cells[8].Text == "N")
                {
                    e.Row.Cells[4].Text = "NOT APPROVED BY AO";
                    e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                }
                else
                {
                    e.Row.Cells[4].Text = "NOT PAID";
                    e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                }

            }
            if (e.Row.Cells[5].Text == "&nbsp;")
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
            if (e.Row.Cells[2].Text == "ACCEPTED" && e.Row.Cells[4].Text == "NOT SCRUTINIZED YET")
            {
                e.Row.Cells[4].Text = "NOT PAID";
                e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                lbl_Payment.Visible = true;
            }
            else if (e.Row.Cells[2].Text == "ACCEPTED" && e.Row.Cells[4].Text == "NOT PAID")
            {
                e.Row.Cells[4].Text = "NOT PAID";
                e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                lbl_Payment.Visible = true;

            }
            else if (e.Row.Cells[2].Text == "ACCEPTED" && e.Row.Cells[4].Text == "NOT APPROVED BY AO")
            {
                e.Row.Cells[4].Text = "NOT APPROVED BY AO";
                e.Row.Cells[4].ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD8500");
                //lbl_Payment.Visible = true;

            }
            else
            {
                lbl_Payment.Visible = false;
            }
            if (lbl_Clarify.Visible == true || lbl_Payment.Visible == true)
            {
                lbl_Action.Visible = false;
            }
            else
            {
                lbl_Action.Visible = true;
            }
            //******************Added By Jitendra as on 11.02.2016********************//
            if (e.Row.Cells[2].Text != "ACCEPTED")
            {
                e.Row.Cells[4].Text = "-NA-";
            }
            //*********************************End***********************************//
            e.Row.Cells[3].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 24.11.2014
            //*******************Added BY Jitendra as on 26.02.2016************************//
            HiddenField hdnFRCM = (HiddenField)e.Row.FindControl("hdnFRCM");
            HiddenField hdnPADR = (HiddenField)e.Row.FindControl("hdnPADR");
            Label lbl_NOC = (Label)e.Row.FindControl("lbl_NOC");
            if (hdnFRCM.Value.Trim() == "N" && e.Row.Cells[2].Text == "ACCEPTED")
            {
                lbl_NOC.Visible = true;
                lbl_Payment.Visible = false;
                lbl_Clarify.Visible = false;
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
                lbl_Payment.Visible = false;
                lbl_Clarify.Visible = false;
                lbl_Action.Visible = true;
            }
            //else
            // lbl_NOC.Visible = false;
            //***************************End***********************************************//
        }
    }

    protected void gvApplication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvProducts = (GridView)e.Row.FindControl("gvProducts");
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");

            DataTable dtDetails = (DataTable)Session["dtDetails"];
            DataTable dt = new DataTable();
            DataRow[] foundrows = dtDetails.Select(" App_ID = '" + hdnAppID.Value + "' ");
            DataColumn dcAppID = new DataColumn("App_ID");
            dt.Columns.Add(dcAppID);

            DataColumn dcImporter = new DataColumn("Importer");
            dt.Columns.Add(dcImporter);

            DataColumn dcBOE = new DataColumn("BOE");
            dt.Columns.Add(dcBOE);

            DataColumn dcInsOff = new DataColumn("InsOff");
            dt.Columns.Add(dcInsOff);

            DataColumn dcPrd = new DataColumn("Prd");
            dt.Columns.Add(dcPrd);

            DataColumn dcStatus = new DataColumn("st");
            dt.Columns.Add(dcStatus);

            DataColumn dcinsOff = new DataColumn("InspOff");
            dt.Columns.Add(dcinsOff);

            DataColumn dcHS = new DataColumn("HS");
            dt.Columns.Add(dcHS);

            DataColumn dcIT = new DataColumn("IT");
            dt.Columns.Add(dcIT);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["InsOff"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["st"].ToString(), foundrows[i]["InspOff"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["IT"].ToString());
            }

            gvProducts.DataSource = dt;
            gvProducts.DataBind();
        }
    }
    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvSample = (GridView)e.Row.FindControl("gvSample");
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)e.Row.FindControl("hdnHS");

            DataTable dtSample = (DataTable)Session["dtSample"];

            DataTable dt = new DataTable();

            DataRow[] foundrows = dtSample.Select("App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "'");

            DataColumn dcSamID = new DataColumn("SamID");
            dt.Columns.Add(dcSamID);

            DataColumn dcLAB = new DataColumn("LAB");
            dt.Columns.Add(dcLAB);

            DataColumn dcS_ID = new DataColumn("S_ID");
            dt.Columns.Add(dcS_ID);

            DataColumn dcRes = new DataColumn("Res");
            dt.Columns.Add(dcRes);

            DataColumn dcIT = new DataColumn("IT");
            dt.Columns.Add(dcIT);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["SamID"].ToString(), foundrows[i]["LAB"].ToString(), foundrows[i]["S_ID"].ToString(), foundrows[i]["Res"].ToString(), foundrows[i]["IT"].ToString());

            }

            gvSample.DataSource = dt;
            gvSample.DataBind();
        }

    }

    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnBOE = (HiddenField)lnkNOC.FindControl("hdnBOE");
        HiddenField hdnHS = (HiddenField)lnkNOC.FindControl("hdnHS");
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
        //HiddenField hdnItem = (HiddenField)lnkNOC.FindControl("hdnItem");
        HiddenField hdnItem1 = (HiddenField)lnkNOC.FindControl("hdnItem1");

        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["CID_A"] = hdnAppID.Value;
        Session["Item"] = hdnItem1.Value;

        Response.Redirect("../Importer/NOC.aspx");
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Session["NewApp"] = "N";//*****Added By Jitendra as on 04.05.2015
        Response.Redirect("../Importer/Application_Status.aspx");
    }
    protected void lnk_ViewAllCurrent_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Importer/IssuedNOC.aspx");
    }
    protected void lnk_New_Click(object sender, EventArgs e)
    {
        Session["NewApp"] = "Y";//*****Added By Jitendra as on 04.05.2015
        Response.Redirect("../Importer/Application_Status.aspx");
    }
    protected void lnk_Payment_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Importer/List_Payment.aspx");
    }
    protected void lnk_Clarification_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Importer/ClarificationAppList.aspx");
    }
    protected void lnk_Stat_Click(object sender, EventArgs e)
    {
        //Response.Redirect("../Importer/AppointmentForApplication.aspx");
        Response.Redirect("../Importer/AckAppts.aspx");
    }
    protected void lnk_AckChnge_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Importer/Apptreqsts.aspx");
    }

    protected void lnk_RecDesc_Click(object sender, EventArgs e)
    {
        //Response.Redirect("../Importer/Apptreqsts.aspx");
    }
    protected void lnk_PayReTest_Click(object sender, EventArgs e)
    {
        //Response.Redirect("../Importer/Apptreqsts.aspx");
    }
    protected void lnk_Inactive_Click(object sender, EventArgs e)
    {
        //Response.Redirect("../Importer/Apptreqsts.aspx");
    }
    protected void btnshow_Click(object sender, EventArgs e)
    {
        Modalpopupextender1.Show();
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        Modalpopupextender1.Hide();
    }
    protected void lnk_ViewApps_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow grd = (GridViewRow)lnk.NamingContainer;
        HiddenField hdn_CID = (HiddenField)grd.FindControl("hdnConsId");
        Session["CID_A"] = hdn_CID.Value.ToString();
        Response.Redirect("../CHA/AppView.aspx", false);
    }

    //***Added by Jitendra as on 05.09.2014******************//
    protected void lnk_rejAppts_Click(object sender, EventArgs e)
    {
        Response.Redirect("AckAppnts_Reject.aspx");
    }
    //***Added by Jitendra as on 30.01.2016******************//
    protected void lnk_BoEDetails_Click(object sender, EventArgs e)
    {
        Response.Redirect("List_Payment.aspx");
    }
    protected void lnk_BoEClr_Click(object sender, EventArgs e)
    {
        Response.Redirect("List_BoE_Clarification.aspx");
    }
    //******************End************************************//
}
