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
using IMPORTER;
using System.IO;
using System.Text;
using FSSAI_ImportLogin;
using System.Threading;
using System.Net;

public partial class CHA_Module_Docs_Entry : System.Web.UI.Page
{
    DataSet ds;
    string License;
    string commonDocId = null;
    string IMP_email = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null)
        {
            Response.Redirect("~/error.htm");
        }
        Page.MaintainScrollPositionOnPostBack = true;
        imgBtnClose.Style.Add("cursor", "pointer");
        if (Session["AppTypeDoc"] != null)
        {
            if (Session["AppTypeDoc"].ToString() == "B")
            {
                TabBulkDocMsg.Visible = true;
            }
        }
        if (Session["LicenseNo"] != null && Session["LicenseNo"].ToString() != "")
        {
            License = Session["LicenseNo"].ToString();
        }
        else if (Session["USERTYPE"] == "IMP")
        {
            License = Session["IECode"].ToString();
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
            if (Session["RID"] != null && Session["RID"].ToString() != "")
            {
                BindIECodeforDoc();
                hdn_RefNo.Value = Session["RID"].ToString();
                bind_Documents();
            }
            else
            {
                Response.Redirect("~/error.htm");
            }
        }
       
    }
    private void BindIECodeforDoc()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            CompositeDataTypes myProp = new CompositeDataTypes();
            myProp.CreatedBy = Session["LicenseNo"] == null ? "" : Session["LicenseNo"].ToString();
            myProp.QType = "3";
            myProp.ConRefNo = Session["RID"].ToString();
            client.Open();
            DataSet ds = client.GetIECodeforDoc(myProp);
            client.Close();
            string IECodeforDoc = null;
            if (ds.Tables[0].Rows.Count > 1)
            {
                int ieCodeCount = ds.Tables[0].Rows.Count - 1;
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if (i == ieCodeCount)
                    {
                        IECodeforDoc += ds.Tables[0].Rows[i]["IECODE"].ToString();
                    }
                    else
                    {
                        IECodeforDoc += ds.Tables[0].Rows[i]["IECODE"].ToString() + ",";
                    }

                }

            }
            else if (ds.Tables[0].Rows.Count > 0) //Added by Manjur on 19-01-2015
            {
                IECodeforDoc = ds.Tables[0].Rows[0]["IECODE"].ToString();
            }
            ViewState["IECodeDoc"] = IECodeforDoc;
            if (Session["USERTYPE"] == "IMP")
            {
                ViewState["IECodeDoc"] = Session["IECode"].ToString();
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
    void bind_Documents()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            int count = 0;
            client.Open();

            ////Session["docIECode"].ToString()
            ds = client.Bind_Document(License, hdn_RefNo.Value, ViewState["IECodeDoc"].ToString());
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {

                hdnIECODE.Value = ds.Tables[0].Rows[0]["IECODE"].ToString();
                Session["IECODE"] = hdnIECODE.Value;
            }

            //**************************  Added By nandan Rai date (01/02/106) for bind some selected document in PADR case 
            if (!string.IsNullOrEmpty(Convert.ToString(Session["PADR"])))
            {
                if (Session["PADR"].ToString() == "Y")
                {
                    if (ds.Tables[3].Rows.Count > 0)
                    {
                        //**********Jitendra as on 01.02.2016************//
                        int ival1 = 0;
                        DataTable dt1 = ds.Tables[3];
                        foreach (DataRow drr in dt1.Rows)
                        {
                            ival1 += 1;
                            if (drr["DocID"].ToString() == "11")
                            {
                                break;
                            }
                        }
                        // DataRow dr = ds.Tables[3].NewRow();
                        // dr["DocID"] = "100";
                        //// ds.Tables[3].Rows.InsertAt(dr, ival1 - 1);
                        // //**********End************************************//
                        // DataRow dr1 = ds.Tables[3].NewRow();
                        // dr1["DocID"] = "101";
                        //// ds.Tables[3].Rows.InsertAt(dr1, 0);
                        // DataRow dr2 = ds.Tables[3].NewRow();
                        // dr2["DocID"] = "102";
                        //// ds.Tables[3].Rows.InsertAt(dr2, 2);
                        // //*****Jitendra as on 01.02.2016****//
                        // int ival = 0;
                        // DataTable dt = ds.Tables[3];
                        // foreach (DataRow drr in dt.Rows)
                        // {
                        //     ival += 1;
                        //     if (drr["DocID"].ToString() == "30")
                        //     {
                        //         break;
                        //     }
                        // }
                        // DataRow dr3 = ds.Tables[3].NewRow();
                        // dr3["DocID"] = "103";
                        // ds.Tables[3].Rows.InsertAt(dr3, ival - 1);
                        ViewState["DocID"] = "0";
                        //*************End****************//

                        GV_Document.DataSource = ds.Tables[3];
                        GV_Document.DataBind();


                    }
                }
                // End Nandan
                else //add
                {

                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        //**********Jitendra as on 19.05.2015************//
                        // int ival1 = 0;
                        // DataTable dt1 = ds.Tables[1];
                        // foreach (DataRow drr in dt1.Rows)
                        // {
                        //     ival1 += 1;
                        //     if (drr["DocID"].ToString() == "11")
                        //     {
                        //         break;
                        //     }
                        // }
                        // DataRow dr = ds.Tables[1].NewRow();
                        // dr["DocID"] = "100";
                        //// ds.Tables[1].Rows.InsertAt(dr, ival1 - 1);
                        // //**********End************************************//
                        // DataRow dr1 = ds.Tables[1].NewRow();
                        // dr1["DocID"] = "101";
                        // ds.Tables[1].Rows.InsertAt(dr1, 0);
                        // DataRow dr2 = ds.Tables[1].NewRow();
                        // dr2["DocID"] = "102";
                        //// ds.Tables[1].Rows.InsertAt(dr2, 2);
                        // //*****Jitendra as on 25.04.2015****//
                        // int ival = 0;
                        // DataTable dt = ds.Tables[1];
                        // foreach (DataRow drr in dt.Rows)
                        // {
                        //     ival += 1;
                        //     if (drr["DocID"].ToString() == "30")
                        //     {
                        //         break;
                        //     }
                        // }
                        // DataRow dr3 = ds.Tables[1].NewRow();
                        // dr3["DocID"] = "103";
                        //  ds.Tables[1].Rows.InsertAt(dr3, ival - 1);
                        ViewState["DocID"] = "0";

                        //*************End****************//
                        GV_Document.DataSource = ds.Tables[1];
                        GV_Document.DataBind();
                    }
                }

            }

            hdn_DocCount.Value = ds.Tables[2].Rows.Count.ToString();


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
    protected void GV_Document_DataBound(object sender, EventArgs e)
    {
        GridView GV_Document = (GridView)sender;
        #region Merge Cell
        for (int rowIndex = GV_Document.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow DL_Row = GV_Document.Rows[rowIndex];
            GridViewRow DL_PreviousRow = GV_Document.Rows[rowIndex + 1];

            if (DL_Row.Cells[0].Text == DL_PreviousRow.Cells[0].Text)
            {
                if (DL_PreviousRow.Cells[0].RowSpan < 2)
                {
                    DL_Row.Cells[0].RowSpan = 2;
                    DL_Row.Cells[1].RowSpan = 2;
                    DL_Row.Cells[3].RowSpan = 2;
                    //DL_Row.Cells[4].RowSpan = 2;
                    //DL_Row.Cells[2].RowSpan = 2;
                }
                else
                {
                    DL_Row.Cells[0].RowSpan = DL_PreviousRow.Cells[0].RowSpan + 1;
                    DL_Row.Cells[1].RowSpan = DL_PreviousRow.Cells[1].RowSpan + 1;
                    DL_Row.Cells[3].RowSpan = DL_PreviousRow.Cells[3].RowSpan + 1;
                    //DL_Row.Cells[4].RowSpan = DL_PreviousRow.Cells[4].RowSpan + 1;
                    //DL_Row.Cells[2].RowSpan = DL_PreviousRow.Cells[2].RowSpan + 1;
                }
                DL_PreviousRow.Cells[0].Visible = false;
                DL_PreviousRow.Cells[1].Visible = false;
                DL_PreviousRow.Cells[3].Visible = false;
                //DL_PreviousRow.Cells[4].Visible = false;
                //DL_PreviousRow.Cells[2].Visible = false;

                //if (DL_PreviousRow.Cells[2].RowSpan < 2)
                //{
                //    DL_Row.Cells[2].RowSpan = 2;
                //}
                //else
                //{
                //    DL_Row.Cells[2].RowSpan = DL_PreviousRow.Cells[2].RowSpan + 1;
                //}
                //DL_PreviousRow.Cells[2].Visible = false;

            }

        }
        #endregion
    }
    protected void GV_Document_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Visible = false;
        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HiddenField hdnUpFlag = (HiddenField)e.Row.FindControl("hdnUpFlag");
            LinkButton hypDoc = (LinkButton)e.Row.FindControl("hypDoc");
            HyperLink hypcomDoc = (HyperLink)e.Row.FindControl("hypComDoc");
            LinkButton lnk_DeleteFile = (LinkButton)e.Row.FindControl("lnk_DeleteFile");
            HiddenField DocID = (HiddenField)e.Row.FindControl("hdnDocID");
            HtmlInputFile inpFile = (HtmlInputFile)e.Row.FindControl("inpFile");
            Button btnAttach = (Button)e.Row.FindControl("btnAttach");
            Label lblDoc = (Label)e.Row.FindControl("lblDoc");
            LinkButton lnkComDoc = (LinkButton)e.Row.FindControl("lnkComDoc");
            HiddenField hdnTempDoc = (HiddenField)e.Row.FindControl("hdnTempDoc");
            HiddenField hdnComDoc = (HiddenField)e.Row.FindControl("hdnCommonDoc");
            HiddenField hdnTotComDoc = (HiddenField)e.Row.FindControl("hdnTotComDoc");
            HiddenField hdnComDocFile = (HiddenField)e.Row.FindControl("hdnComDocFile");
            Label lblDocName = (Label)e.Row.FindControl("lblDocName");
            Label lbl_Type = (Label)e.Row.FindControl("lbl_Type");

            Label lblStarMsg = (Label)e.Row.FindControl("lblCompMsg");
            e.Row.Cells[0].Visible = false;

            HyperLink HypDocFormate = (HyperLink)e.Row.FindControl("HypDocFormate");
            HiddenField hdnDocUrl = (HiddenField)e.Row.FindControl("hdnDocUrl");

            if (DocID.Value == "100" || DocID.Value == "101" || DocID.Value == "102" || DocID.Value == "103")
            {
                lblDoc.Visible = false;
                hypDoc.Visible = false;
                lnk_DeleteFile.Visible = false;
                lnkComDoc.Visible = false;
                btnAttach.Visible = false;
                inpFile.Visible = false;
                e.Row.Cells[1].ColumnSpan = 3;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].Visible = false;

                if (DocID.Value == "100")
                {
                    e.Row.Style.Add("background-color", "#536675");
                    e.Row.Cells[1].Style.Add("color", "#FFFFFF");
                    e.Row.Cells[1].Text = "Mandatory Document(s) As Applicable ";

                }
                if (DocID.Value == "101")
                {
                    e.Row.Cells[1].Text = "Mandatory Document(s) ";
                    e.Row.Style.Add("background-color", "#536675");
                    e.Row.Cells[1].Style.Add("color", "#FFFFFF");
                }
                if (DocID.Value == "102")
                {
                    e.Row.Cells[1].Visible = false;
                    //e.Row.Cells[1].Text = "OR (Either DGFT License OR FSSAI License/Acknowledgement Receipt)";
                    //e.Row.Cells[1].Style.Add("text-align", "center");
                }
                if (DocID.Value == "103")
                {
                    e.Row.Cells[1].Text = "Self Declaration Document(s) As Applicable ";
                    e.Row.Style.Add("background-color", "#536675");
                    e.Row.Cells[1].Style.Add("color", "#FFFFFF");
                    ViewState["DocID"] = DocID.Value;

                }
                //e.Row.Cells.RemoveAt(1);
                //e.Row.Cells.RemoveAt(2);

            }

            else
            {
                //  Added By Nandan Rai date (03/06/2016) for check single window
                if (Session["SW"].ToString() != "Y")
                {
                    if (DocID.Value == "23")
                    {
                        lblDocName.Text = "Declarations BoE has not been reffered on SW (Declaration required to be in company letter head)";
                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocUrl.Value;
                        HypDocFormate.NavigateUrl = myDocURL;
                        HypDocFormate.Visible = true;
                    }
                }
                //  End Nandan Rai
                if (hdnComDoc.Value == "Y")
                {
                    lblDocName.Text = lblDocName.Text;
                    lbl_Type.Text = "(C)";
                    lnk_DeleteFile.Visible = false;
                    hypDoc.Visible = false;
                    if (Session["AppTypeDoc"] != null)
                    {
                        if (Session["AppTypeDoc"].ToString() == "B")
                        {
                            btnAttach.Enabled = false;
                        }
                    }
                    if (hdnTempDoc.Value != "")
                    {
                        lblDoc.Visible = false;
                    }
                    //if (DocID.Value == "2" || DocID.Value == "28")
                    //{
                    //    lblStarMsg.Visible = true;
                    //}
                    if (hdnTotComDoc.Value != "0")
                    {
                        //hypDoc.NavigateUrl = "";
                        if (hdnComDocFile.Value != "")
                        {
                            hypDoc.Visible = true;
                            hypDoc.Text = "View Document";
                            hypDoc.ToolTip = "Clicke here to view the uploaded file";

                            //By Vaseem Ahamad on 23-12-2013
                           // hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnComDocFile.Value;
                            //hypDoc.NavigateUrl = "../writereaddata/" + hdnComDocFile.Value;

                            lblDoc.Visible = false;
                            lnk_DeleteFile.Visible = true;
                            lnk_DeleteFile.Text = "||Detach";
                        }
                        if (commonDocId != DocID.Value)
                        {
                            lnkComDoc.Visible = true;
                            lnkComDoc.Text = "Select Document from Briefcase";
                            lnkComDoc.ToolTip = "'" + hdnTotComDoc.Value + "' Documents available Click here to choose the Document from the Briefcase";
                            string url1 = "DocumentList.aspx?id=" + DocID.Value;
                            lnkComDoc.Style.Add("cursor", "pointer");
                            lnkComDoc.Style.Add("color", "green");
                            commonDocId = DocID.Value;
                        }
                    }
                    else
                    {
                        hypDoc.Visible = false;
                        lblDoc.Visible = true;
                        lnkComDoc.Visible = false;
                    }
                }

                else
                {
                    if (ViewState["DocID"].ToString() == "103")
                    {
                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocUrl.Value;
                        HypDocFormate.NavigateUrl = myDocURL;
                        HypDocFormate.Visible = true;
                    }
                    lblDocName.Text = lblDocName.Text;
                    lbl_Type.Text = "(N)";
                    if (DocID.Value == "10")
                    {
                        //lblStarMsg.Visible = true;
                        lbl_Type.Text = "(N)"; //+ lblStarMsg.Text;
                    }

                    hypDoc.Visible = false;
                    lnkComDoc.Visible = false;
                    lblDoc.Visible = true;
                    if (hdnTempDoc.Value != "")
                    {
                        lblDoc.Visible = false;
                        hypDoc.Visible = true;


                        //by vaseem on 23-12-2013
                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                        //string myDocURL = "../writereaddata/" + hdnDocFile.Value;
                        //End


                        //hypDoc.NavigateUrl = myDocURL;
                        //btnAttach.Text = "Update";
                        lnk_DeleteFile.Visible = true;
                        lnk_DeleteFile.Text = "||Remove File";
                    }

                }
            }
            //main if and else part ends
        }
    }

    void PrintGridHeader()
    {
        foreach (GridViewRow row in GV_Document.Rows)
        {
            HiddenField DocID = (HiddenField)row.FindControl("hdnDocID");


            Label lblStarMsg = (Label)row.FindControl("lblCompMsg");
            row.Cells[0].Visible = false;
            if (DocID.Value == "100" || DocID.Value == "101" || DocID.Value == "102" || DocID.Value == "103")
            {

                if (DocID.Value == "100")
                {
                    row.Style.Add("background-color", "#536675");
                    row.Cells[1].Style.Add("color", "#FFFFFF");
                    row.Cells[1].Text = "Mandatory Document(s) As Applicable ";

                }
                if (DocID.Value == "101")
                {
                    row.Cells[1].Text = "Mandatory Document(s) ";
                    row.Style.Add("background-color", "#536675");
                    row.Cells[1].Style.Add("color", "#FFFFFF");
                }
                if (DocID.Value == "102")
                {
                    row.Cells[1].Visible = false;
                    //row.Cells[1].Text = "OR (Either DGFT License OR FSSAI License/Acknowledgement Receipt)";
                }

                if (DocID.Value == "103")
                {
                    row.Cells[1].Text = "Self Declaration Document(s) As Applicable ";
                    row.Style.Add("background-color", "#536675");
                    row.Cells[1].Style.Add("color", "#FFFFFF");
                    ViewState["DocID"] = DocID.Value;

                }

                //e.Row.Cells.RemoveAt(1);
                //e.Row.Cells.RemoveAt(2);

            }
        }
    }
    protected void btnAttach_Click(object sender, EventArgs e)
    {
        ER.Visible = false;
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            PrintGridHeader();
            Button btnAttach = (Button)sender;//Gets id of the button clicked
            GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;//get the gridview row of the button.
            GridView gv = (GridView)itm.NamingContainer;
            // DataListItem dlItem = (DataListItem)gv.NamingContainer;

            //Finds the controls in the gridview row.
            HtmlInputFile inpFile = (HtmlInputFile)itm.FindControl("inpFile");
            HiddenField DocID = (HiddenField)itm.FindControl("hdnDocID");
            HiddenField DocName = (HiddenField)itm.FindControl("hdnDocName");
            LinkButton hypDoc = (LinkButton)itm.FindControl("hypDoc");
            //HiddenField hdnIECODE = (HiddenField)itm.FindControl("hdnIECODE");
            HiddenField hdnCommonDoc = (HiddenField)itm.FindControl("hdnCommonDoc");
            // Added By Jitendra as on 08.09.2014
            Label lblErrBOEAttGA = (Label)itm.FindControl("lblErrBOEAttGA");
            lblErrBOEAttGA.Visible = false;
            //end
            if ((inpFile.PostedFile.FileName == ""))
            {
                lbl_ER.Text = "File name must be specified.";
                ER.Visible = true;
            }
            else
            {
                int filesize = inpFile.PostedFile.ContentLength;
                if (filesize > 8388608)
                {
                    lbl_ER.Text = "File size exceeds 8 MB";
                    ER.Visible = true;
                    return;
                }
                client.Open();

                string doc_ID = client.Get_DocumentID();
                client.Close();


                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                //string fileName = "AppDocs/" + DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                //**************By jitendra as  on 14-01-2015************************//
                string fileName = DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }

                //By Vaseem on 23-12-2013
                clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName);
                //inpFile.PostedFile.SaveAs(path + "\\" + fileName);
                //End

                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        lblErrBOEAttGA.Visible = true;
                        lblErrBOEAttGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    //string path = Server.MapPath("../writereaddata");
                    //string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                    //string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                    //string fileName = doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                    //inpFile.PostedFile.SaveAs(path + "\\" + fileName);


                    //string path = Server.MapPath("../writereaddata");
                    //string fileName = doc_ID + Path.GetFileName(inpFile.PostedFile.FileName);
                    //inpFile.PostedFile.SaveAs(path + "\\" + fileName);
                    //string docIECode = Session["docIECode"].ToString();
                    client = new CHAClient();
                    client.Open();
                    client.insert_DocumentDetails(DocID.Value, DocName.Value, fileName, License, hdnIECODE.Value, hdnCommonDoc.Value, hdn_RefNo.Value);
                    client.Close();

                    //By vaseem on 23-12-2013
                    //string myDocURL = "../writereaddata/" + fileName;
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    Session["DocumentGrid"] = myDocURL;
                    //End

                    hypDoc.Visible = true;
                    //hypDoc.NavigateUrl = myDocURL;
                    //hypDoc.Attributes.Add("href", "javascript:void(0);");
                    //hypDoc.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    bind_Documents();
                    //ER.Visible = false;
                }


                //******************END**********************************************//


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
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("ChaHome.aspx");
    }
    protected void btnSubmitApplication_Click(object sender, EventArgs e)
    {

        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            lbl_ER.Visible = false;
            ER.Visible = false;
            if (ValidateFormDetails())
            {
                string AppID = InsertApplication();
                Session["AppID"] = AppID;
                if (AppID != "-1")
                {
                    //***********Added By Jitendra as on 18.05.2015*****************//
                    GV_Document.Columns[3].Visible = false;
                    for (int i = 0; i < GV_Document.Rows.Count; i++)
                    {
                        LinkButton lnkRemove = (LinkButton)GV_Document.Rows[i].Cells[1].FindControl("lnk_DeleteFile");
                        lnkRemove.Visible = false;
                    }
                    //*******************End****************************************//


                    //Added By Nandan Rai date (16/01/2016) 
                    if (Session["PADR"] == "Y")
                    {
                        Div1.Visible = true;
                        lblMsg.Visible = true;
                        lbl_ER.Visible = false;
                    //    lbl_Success.Text = "PADS Application submitted SUCCESSFULLY. <br /> Application Id " + AppID + " <br /> You update BOE details and required document before making the payment.";
                        lblMsg.Text = "PADS Application submitted SUCCESSFULLY. <br /> Application Id " + AppID + " <br /> You update BOE details and required document before making the payment.";
                       // Div1.Visible = true;
                        ER.Visible = false;
                        btnCancel.Visible = false;
                        btnSubmitApplication.Visible = false;
                        btn_Cont.Visible = true;
                        Session.Remove("RID");
                    }
                    else
                    {
                        Div1.Visible = true;
                        lblMsg.Visible = true;
                        lbl_ER.Visible = false;
                        lblMsg.Text = "Dear " + "CHA" + " NOC application no " + AppID + " with WCCB Import Clearance System has been submitted SUCCESSFULLY.";
                       
                        ER.Visible = false;
                        btnCancel.Visible = false;
                        btnSubmitApplication.Visible = false;
                        btn_Cont.Visible = true;

                        string Subject = "NOC Application - WCCB Import Clearance System";
                        StringBuilder str = new StringBuilder();
                        StringBuilder MailMsg = new StringBuilder();
                        MailMsg.AppendFormat("<font color=#666666 face=Cambria>");
                        MailMsg.AppendFormat("Dear " + Session["FULLNAME"].ToString());
                        MailMsg.AppendFormat("<br/>Your NOC Application with WCCB Import Clearance System has been submitted successfully.<br/> Your NOC Application No is " + AppID + ". <br/> ");

                        MailMsg.AppendFormat("<br/> <br/><br/> Thanks & Regards <br/> WCCB Import Clearance System Support Team ");
                        MailMsg.AppendFormat("<br/>-----------------------");
                        MailMsg.AppendFormat("<br/> <br/><br/>Disclaimer");
                        MailMsg.AppendFormat("<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify WCCB Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>");
                        MailMsg.AppendFormat("</font>");

                        SendMail objMail = new SendMail();
                        if (Session["CHAEmail"] != null && Session["CHAEmail"].ToString() != "")
                        {
                            objMail.Mail(Session["CHAEmail"].ToString(), Subject, MailMsg.ToString());
                            if (Session["Mobile"].ToString() != "")
                            {
                                try
                                {
                                    string mob = Session["Mobile"].ToString();
                                    string msg = "Dear " + Session["FULLNAME"].ToString() + " NOC application no " + AppID + " with WCCB Import Clearance System has been submitted SUCCESSFULLY.";
                                    objMail.SendSMS(mob, msg);
                                }
                                catch (Exception)
                                {


                                }

                            }
                        }
                    }
                }
                else
                {
                    Div1.Visible = true;
                    lbl_Success.Visible = false;
                    lblMsg.Visible = true;
                    lblMsg.Text = "Error Occurred Details NOT saved : Try again later, If the problem persists contact programm vendor.";
                    SC_DIV.Visible = false;
                   // Div1.Visible = true;
                    lbl_ER.Visible = true;
                    btnCancel.Visible = false;
                    btnSubmitApplication.Visible = false;
                    btn_Cont.Visible = true;
                    Session.Remove("RID");
                }
                //Response.Redirect("ApplicationMsg.aspx?AppID=" + AppID);
            }
            btn_Cont.Visible = true;
            Div1.Visible = false;
            SC_DIV.Visible = true;
            lbl_Success.Visible = true;
            lblMsg.Visible = false;
            lbl_Success.Text = "Your CHA NOC application no " + Session["AppID"].ToString() + " with WCCB has been submitted SUCCESSFULLY. ";

            PrintGridHeader();
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            ER.Visible = true;
            lbl_ER.Visible = true;
            lbl_ER.Text = Ex.Message;
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
        }

        finally
        {

            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    string InsertApplication()
    {

        CompositeDataTypes objProp = new CompositeDataTypes();

        CHAClient client = new CHAClient();
        string AppID = "";
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            client.Open();
            AppID = client.insert_Application(License, hdn_RefNo.Value);
            if (Convert.ToString(Session["IsKachaBOE"]) == "Y")
                //client.Insert_BillOfentry_Log(AppID, Convert.ToString(Session["KBOENo"]),Convert.ToString(Session["BOEDocFile"]), License, Convert.ToString(Session["KBOEDate"]), "");
                client.Insert_IGM_Log(AppID, Convert.ToString(Session["KBOENo"]), "", "", License, "", "");

            client.Close();
            //LGN.Open();
            //DataSet status = new DataSet();
            //status = LGN.ScoreCardStatus();
            //LGN.Close();

            //if (status.Tables[0].Rows[0]["Scorecard_Status"].ToString() == "ENABLED")
            //{
            //    Scorecard(AppID);
            //}
            return AppID;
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
        return AppID;
    }
    protected void Scorecard(string conid)
    {

        try
        {
            string hscodes = "";
            FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
            DataSet ds1 = client.GetNewConsignmentsHSCODE(conid);

            string SourceCountry = ds1.Tables[0].Rows[0]["SourceCountry"].ToString();
            string Iecode = ds1.Tables[0].Rows[0]["IECODE"].ToString();
            string Portcode = ds1.Tables[0].Rows[0]["PortofEntry"].ToString();
            for (int i = 0; i <= ds1.Tables[0].Rows.Count - 1; i++)
            {
                DataSet DS = client.Consignment_ScoreResult(conid, SourceCountry, ds1.Tables[0].Rows[i]["hscode"].ToString(), Iecode, Portcode);


                string scorecard = DS.Tables[0].Rows[0]["RiskFoodItem"].ToString() + DS.Tables[0].Rows[0]["TemperatureControled"].ToString() + DS.Tables[0].Rows[0]["BiologicalHazard"].ToString() + DS.Tables[0].Rows[0]["ComsumptionFrequency"].ToString() + DS.Tables[0].Rows[0]["SamePort_InIndia"].ToString() + DS.Tables[0].Rows[0]["CurrentFoodItemsame/OtherImporter"].ToString() + DS.Tables[0].Rows[0]["Fail_Test_Currentimp_food"].ToString() + DS.Tables[0].Rows[0]["Fail_Test_Otherimp_food"].ToString() + DS.Tables[0].Rows[0]["PhohibitedAlert"].ToString() + DS.Tables[0].Rows[0]["InspectionAlert"].ToString();

                string freqSamePortIndia = DS.Tables[0].Rows[0]["SamePort_InIndia"].ToString();
                string freqinOtherportIndia = DS.Tables[0].Rows[0]["CurrentFoodItemsame/OtherImporter"].ToString();
                string testFailCurrentimp = DS.Tables[0].Rows[0]["Fail_Test_Currentimp_food"].ToString();
                string textFailOtherimp = DS.Tables[0].Rows[0]["Fail_Test_Otherimp_food"].ToString();

                client.Consignment_InsertScorecard(conid, ds1.Tables[0].Rows[i]["hscode"].ToString(), scorecard, freqSamePortIndia, freqinOtherportIndia, testFailCurrentimp, textFailOtherimp);
            }

        }
        catch (Exception Ex)
        {
        }
    }

    protected void lnk_DeleteFile_Click(object sender, EventArgs e)
    {
        LinkButton lnk_DeleteFile = (LinkButton)sender;
        GridViewRow itm = (GridViewRow)lnk_DeleteFile.NamingContainer;
        HiddenField DocID = (HiddenField)itm.FindControl("hdnDocID");
        HiddenField DocFile = (HiddenField)itm.FindControl("hdnDocFile");
        HiddenField comDocFile = (HiddenField)itm.FindControl("hdnComDocFile");
        //string DocumentID = DocID.Value;
        //CHAClient client = new CHAClient();
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            PrintGridHeader();
            ImporterDataTypes myProp = new ImporterDataTypes();
            //myProp.CreatedBy = Session["USERID"].ToString();
            myProp.DocId = Convert.ToInt32(DocID.Value);
            myProp.ConRefNo = hdn_RefNo.Value;
            myProp.UploadedBy = Session["LicenseNo"].ToString();//Changed UserId to License Number
            if (lnk_DeleteFile.Text == "||Detach")
            {

                myProp.DocFile = comDocFile.Value;
                myProp.QType = "4";
                int returnVal = client.DeleteDocument(myProp);
                if (returnVal == 1)
                {

                    bind_Documents();

                }

            }
            else
            {

                myProp.DocFile = DocFile.Value;
                myProp.QType = "3";

                //by vaseem on 23-12-2013
                string filePath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + DocFile.Value;
                //string filePath = "../writereaddata/" + DocFile.Value;
                //End
                client.Open();
                int returnVal = client.DeleteDocument(myProp);
                client.Close();
                if (returnVal == 1)
                {
                    if (File.Exists(filePath))
                    {
                        //Deltes the file from the Physical path on the server
                        File.Delete(filePath);
                        lbl_ER.Visible = false;
                        ER.Visible = false;

                    }
                    bind_Documents();

                }


            }


        }

        catch (Exception ex)
        {

            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, ex.Message, ssn);
            LGN.Close();

        }

        finally
        {


            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }

        //string LicenseNo = Session["LicenseNo"].ToString();

        //int i = client.DeleteDocument(License, DocID.Value, DocFile.Value);
        //bind_Documents();
    }
    bool ValidateFormDetails()
    {
        bool flag = false;
        int countFlag = 0;
        for (int i = 0; i < GV_Document.Rows.Count; i++)
        {
            Label lblDoc = (Label)GV_Document.Rows[i].Cells[0].FindControl("lblDoc");
            LinkButton hypDoc = (LinkButton)GV_Document.Rows[i].Cells[1].FindControl("hypDoc");
            HiddenField hdnDocID = (HiddenField)GV_Document.Rows[i].Cells[2].FindControl("hdnDocID");
            //Country Of Origin Certificate
            if (hdnDocID.Value == "10" || hdnDocID.Value == "28" || hdnDocID.Value == "2")
            {

                if (lblDoc.Visible == true)

                {

                    lbl_ER.Text = "Please upload the Mandatory Document(s)";
                    lbl_ER.Visible = true;
                    ER.Visible = true;
                    return flag;
                }
            }

            // Added by nandan date (16/01/2016) For check document mendetory 
            if (Session["PADR"] == "Y")
            {
                if (hdnDocID.Value == "7")
                {

                    if (lblDoc.Visible == true)
                    {

                        lbl_ER.Text = "Please upload the Mandatory Document(s)";
                        lbl_ER.Visible = true;
                        ER.Visible = true;
                        return flag;
                    }
                }
                if (hdnDocID.Value == "9")
                {

                    if (lblDoc.Visible == true)
                    {

                        lbl_ER.Text = "Please upload the Mandatory Document(s)";
                        lbl_ER.Visible = true;
                        ER.Visible = true;
                        return flag;
                    }
                }
            }

            //  Add New Code For Single window Mendortry date(03/06/2016) 
            if (Session["SW"].ToString() != "Y")
            {
                if (hdnDocID.Value == "23")
                {

                    if (lblDoc.Visible == true)
                    {

                        lbl_ER.Text = "Please upload the Mandatory Document(s)";
                        lbl_ER.Visible = true;
                        ER.Visible = true;
                        return flag;
                    }
                }
                if (lblDoc.Visible == true)
                {

                    lbl_ER.Text = "Please upload the Mandatory Document(s)";
                    lbl_ER.Visible = true;
                    ER.Visible = true;
                    return flag;
                }

            }
            // End Nandan Rai
            // end nandan rai

            //if (hdnDocID.Value == "2" || hdnDocID.Value == "28")
            //{              
            if (lblDoc.Visible != true)
            {
                countFlag += 1;
            }

            //}

        }

        if (countFlag == 0)
        {
            lbl_ER.Text = "Please upload the Mandatory Document(s)";
            lbl_ER.Visible = true;
            ER.Visible = true;
            return flag;
        }
        else
        {
            flag = true;
        }

        //if (int.Parse(hdn_DocCount.Value) > 1)
        //{
        //    flag = true;
        //    lbl_ER.Text = "";
        //    lbl_ER.Visible = false;
        //    ER.Visible = false;
        //}
        //else
        //{
        //    flag = false;
        //    lbl_ER.Text = "Please upload the supporting documents, Country of origin certificate and atleast two more common document is mandatory.";
        //    lbl_ER.Visible = true;
        //    ER.Visible = true;
        //}
        return flag;
    }
    //protected void DL_DocMain_ItemDataBound(object sender, DataListItemEventArgs e)
    //{
    //    if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
    //    {
    //        string docID = "";

    //        GridView GV_Document = (GridView)e.Item.FindControl("GV_Document");
    //        HiddenField hdnIECODE = (HiddenField)e.Item.FindControl("hdnIECODE");
    //        DataTable dt = new DataTable();
    //        DataRow[] foundrows = ds.Tables[1].Select(" IECODE = '" + hdnIECODE.Value + "'");

    //        DataColumn dcDocID = new DataColumn("DocID");
    //        dcDocID.DataType = System.Type.GetType("System.Int32");
    //        dt.Columns.Add(dcDocID);

    //        DataColumn dcDocName = new DataColumn("DocName");
    //        dt.Columns.Add(dcDocName);

    //        DataColumn dcDocFile = new DataColumn("DocFile");
    //        dt.Columns.Add(dcDocFile);

    //        DataColumn dcUPLOADFlag = new DataColumn("UPLOADFlag");
    //        dt.Columns.Add(dcUPLOADFlag);

    //        DataColumn dcIECODE = new DataColumn("IECODE");
    //        dt.Columns.Add(dcIECODE);

    //        DataColumn dcCommonDocument = new DataColumn("CommonDocument");
    //        dt.Columns.Add(dcCommonDocument);

    //        for (int i = 0; i < foundrows.Length; i++)
    //        {
    //            docID += foundrows[i]["DocID"].ToString() + ",";
    //            dt.ImportRow(foundrows[i]);
    //        }
    //        if (docID.Length >= 2)
    //        {
    //            docID = docID.Substring(0, docID.Length - 1);
    //            foundrows = ds.Tables[2].Select(" docID Not IN (" + docID + ")");
    //        }
    //        else
    //        {
    //            foundrows = ds.Tables[2].Select();
    //        }
    //        for (int i = 0; i < foundrows.Length; i++)
    //        {
    //            dt.ImportRow(foundrows[i]);
    //        }

    //        DataView dv = new DataView(dt);
    //        dv.Sort = "DocID";
    //        GV_Document.DataSource = dv;
    //        GV_Document.DataBind();
    //    }
    //}
    protected void btn_Cont_Click(object sender, EventArgs e)
    {
        if (Session["USERTYPE"].ToString() == "CHA")
            Response.Redirect("ChaHome.aspx");
        else if (Session["USERTYPE"].ToString() == "IMP")
        {
            Response.Redirect("../Importer/Imp_Home.aspx");
        }
    }
    protected void linkAttach_Click(object sender, EventArgs e)
    {

        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        LinkButton linkBtn = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)linkBtn.NamingContainer;
        HiddenField hdnDocNm = (HiddenField)gvr.FindControl("hdnDocNm");
        HiddenField hdnDocFile = (HiddenField)gvr.FindControl("hdnDocFile");
        HiddenField DocID = (HiddenField)gvr.FindControl("hdnDocId");
        HiddenField docIECode = (HiddenField)gvr.FindControl("hdnDocIECode");
        ImporterDataTypes impObj = new ImporterDataTypes();
        impObj.DocId = Convert.ToInt32(DocID.Value);
        impObj.DocName = hdnDocNm.Value;
        impObj.DocFile = hdnDocFile.Value;
        //impObj.IECODE = Session["IECODE"].ToString();
        impObj.IECODE = docIECode.Value;
        //impObj.UploadedBy = Session["LicenseNo"].ToString();//Changed UserId to LicenseNo // commented by nandan rai date(06/02/2016) for PADS case wise 
        // Added By Nandan Rai date(06/02/2016) for IMPOTER check 
        if (Session["USERTYPE"].ToString() == "CHA")
            impObj.UploadedBy = Session["LicenseNo"].ToString();
        else
            impObj.UploadedBy = Session["IECode"].ToString();
        // End Nandan Rai
        impObj.QType = "1";
        GetRefNo();
        impObj.ConRefNo = hdnRefNo.Value;
        try
        {
            PrintGridHeader();
            client.Open();
            int outVal = client.InsertComDocument(impObj);
            client.Close();
            if (outVal == 1)
            {
                BindListofDocument(Convert.ToInt32(DocID.Value));
                MPE1.Show();
                bind_Documents();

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
    protected void linkRemove_Click(object sender, EventArgs e)
    {
        PrintGridHeader();
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        LinkButton linkBtn = (LinkButton)sender;
        HiddenField hdnDocNm = (HiddenField)linkBtn.FindControl("hdnDocNm");
        HiddenField hdnDocFile = (HiddenField)linkBtn.FindControl("hdnDocFile");
        HiddenField DocID = (HiddenField)linkBtn.FindControl("hdnDocID");

        ImporterDataTypes myProp = new ImporterDataTypes();
        myProp.DocId = Convert.ToInt32(DocID.Value);
        myProp.DocName = hdnDocNm.Value;
        myProp.DocFile = hdnDocFile.Value;
        // myProp.IECODE = Session["IECODE"].ToString();
        myProp.UploadedBy = Session["LicenseNo"].ToString();//Changed UserId to LicenseNo
        myProp.QType = "2";
        GetRefNo();
        myProp.ConRefNo = hdnRefNo.Value;
        try
        {

            client.Open();
            int outVal = client.DeleteDocument(myProp);
            client.Close();
            if (outVal == 1)
            {
                BindListofDocument(Convert.ToInt32(DocID.Value));
                bind_Documents();
                MPE1.Show();
            }

        }

        catch (Exception ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, ex.Message, ssn);
            LGN.Close();


        }

        finally
        {


            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }
    protected void gridListofDoc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnUploadedDoc = (HiddenField)e.Row.FindControl("hdnUploadedDoc");
            LinkButton linkAttach = (LinkButton)e.Row.FindControl("linkAttach");
            LinkButton linkRemove = (LinkButton)e.Row.FindControl("linkRemove");
            Label lblCheck = (Label)e.Row.FindControl("lblCheck");
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");

            //by vaseem on 23-12-2013
            string documentPath = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
            //string documentPath = "../writereaddata/" + hdnDocFile.Value;
            //End



            if (hdnUploadedDoc.Value != "")
            {
                linkAttach.Visible = false;
                linkRemove.Visible = true;
            }

        }
    }
    protected void lnkComDoc_Click(object sender, EventArgs e)
    {
        PrintGridHeader();
        LinkButton lnkBtn = (LinkButton)sender;
        // GridViewRow row = (GridViewRow)btn.NamingContainer;
        HiddenField DocID = (HiddenField)lnkBtn.FindControl("hdnDocID");
        BindListofDocument(Convert.ToInt32(DocID.Value));
        MPE1.Show();
    }
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        PrintGridHeader();
        MPE1.Hide();
    }
    ///  /// <summary>
    /// Function Name  : BindListofDocument
    /// Parameters     : no parameters
    /// Purpose        : This function is used to bind the List of document to the gridview
    /// /// Created by : FICS Development Team
    /// Created on     : November 2012
    /// Change History : ----
    /// 06/11/2012     : Comments Added By Saroj
    /// </summary>
    /// <returns>void</returns>
    private void BindListofDocument(int docId)
    {
        //IMPORTERClient client = new IMPORTERClient();
        // ImporterDataTypes myProp = new ImporterDataTypes();
        CHAClient Client = new CHAClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        CompositeDataTypes myProp = new CompositeDataTypes();
        if (Session["docIECode"] != null)
        {
            // myProp.IECODE = Session["docIECode"].ToString();
            if (ViewState["IECodeDoc"] != null)
            {
                myProp.IECODE = ViewState["IECodeDoc"].ToString();

            }

        }
        GetRefNo();
        //myProp.UploadBy = Session["LicenseNo"].ToString(); Commented By Nandan Rai date(06/02/2016)

        if (Session["USERTYPE"].ToString() == "CHA")
            myProp.UploadBy = Session["LicenseNo"].ToString();
        else
            myProp.UploadBy = Session["IECode"].ToString();


        myProp.DocId = docId.ToString();
        myProp.ConRefNo = hdnRefNo.Value;
        myProp.QType = "4";
        //myProp.UserID = Session["USERID"].ToString();
        //myProp.QType = "6";
        //GetRefNo();
        //myProp.ConRefNo = hdnRefNo.Value;
        //client.Open();
        //DataSet ds = client.GetDocumentDetailsbyDocId(myProp);
        //client.Close();
        Client.Open();
        DataSet ds = Client.GetComDocDtlsOfCHA(myProp);
        Client.Close();
        if (ds.Tables[0].Rows.Count > 0)
        {
            gridListofDoc.DataSource = ds.Tables[0];
            gridListofDoc.DataBind();
        }
    }
    ///  /// <summary>
    /// Function Name  : BindListofDocument
    /// Parameters     : no parameters
    /// Purpose        : This function is used to bind the List of document to the gridview
    /// /// Created by : FICS Development Team
    /// Created on     : November 2012
    /// Change History : ----
    /// 06/11/2012     : Comments Added By Saroj
    /// </summary>
    /// <returns>void</returns>
    private void GetRefNo()
    {
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            if (Session["RID"] == null || Session["RID"].ToString() == "")
            {
                client.Open();
                ds = client.Get_RefNo(Session["IECODE"].ToString());
                client.Close();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string[] refno = new string[ds.Tables[0].Rows.Count];
                    int b = 0;

                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        refno[b] = row[0].ToString();
                        b++;
                    }
                    Array.Sort(refno);
                    Array.Reverse(refno);
                    string RN = refno[0].ToString();
                    RN = (int.Parse(RN.Substring(3, 6)) + 1).ToString();
                    string initial = "";
                    for (int i = 6; i > RN.Length; i--)
                    {
                        initial += "0";
                    }
                    hdnRefNo.Value = "CON" + initial + RN;

                }
                else
                {
                    hdnRefNo.Value = "CON000001";
                }
            }
            else
            {
                hdnRefNo.Value = Session["RID"].ToString();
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

    string bind_IMPEmailID(string consignID)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        string Emails = "";
        DataSet ds = new DataSet();
        try
        {

            client.Open();
            ds = client.BindImporterMailID(consignID);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    if (Emails == "")
                        Emails = row["IMP_EMAIL"].ToString();
                    else if (Emails != "")
                    {
                        Emails += "," + row["IMP_EMAIL"].ToString();
                    }

                }

            }
            return Emails;
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return Emails = "";
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }

    protected void hypDoc_Click(object sender, EventArgs e)
    {
        LinkButton hypDoc = (LinkButton)sender;
        string myDocURL = Session["DocumentGrid"].ToString();

        if (myDocURL != "")
        {
            ViewDocument(myDocURL);
        }

    }

    void ViewDocument(string FileNamewithextension)
    {

        WebClient client = new WebClient();
        string path = FileNamewithextension;

        WebClient req = new WebClient();
        HttpResponse response = HttpContext.Current.Response;
        response.Clear();
        response.ClearContent();
        response.ClearHeaders();
        response.Buffer = true;
        response.AddHeader("Content-Disposition", "attachment;filename=\"" + FileNamewithextension + "\"");
        byte[] data = req.DownloadData(path);
        response.BinaryWrite(data);
        response.End();
    }
    
}
