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
using System.IO;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using System.Net;
using IMPORTER;
using CHA;

public partial class UserControl_ConsignmentDocs : System.Web.UI.UserControl
{
    string commonDocId = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetRefNo();
            bind_Documents();
        }
    }


    void bind_Documents()
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

            client.Open();
            DataSet ds = client.GetDocsDetails_IMP(Session["IECODE"].ToString(), Hdn_RefNo.Value, Session["CID_A"].ToString());
            client.Close();

            //**********Jitendra as on 19.05.2015************//
            int ival1 = 0;
            DataTable dt1 = ds.Tables[0];
            foreach (DataRow drr in dt1.Rows)
            {
                ival1 += 1;
                if (drr["DocID"].ToString() == "11")
                {
                    break;
                }
            }
           
            ViewState["DocID"] = "0";
            //**********End**********************************//

            DataView dv = new DataView(ds.Tables[0]);
            //dv.Sort = "DocID";
            GV_Document.DataSource = dv;
            GV_Document.DataBind();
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


    protected void lnk_removeFile_Click(object sender, EventArgs e)
    {

        //string createdBy = Session["USERID"].ToString();
        //string LicenseNo = Session["LicenseNo"].ToString();
        LinkButton lnk_removeFile = (LinkButton)sender;
        GridViewRow itm = (GridViewRow)lnk_removeFile.NamingContainer;
        HiddenField DocID = (HiddenField)itm.FindControl("hdnDocID");
        HiddenField DocFile = (HiddenField)itm.FindControl("hdnDocFile");
        HiddenField fileUploadDt = (HiddenField)itm.FindControl("hdnFileUploadDt");
        HiddenField hdnURL = (HiddenField)itm.FindControl("hdnURL");
        HiddenField comDocFile = (HiddenField)itm.FindControl("hdnComDocFile");
        //CHAClient client = new CHAClient();
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            ImporterDataTypes myProp = new ImporterDataTypes();
            //myProp.CreatedBy = Session["USERID"].ToString();
            myProp.DocId = Convert.ToInt32(DocID.Value);
            //GetRefNo();
            myProp.ConRefNo = Hdn_RefNo.Value;
            myProp.UploadedBy = Session["USERID"].ToString();
            if (lnk_removeFile.Text == "||Detach")
            {

                myProp.DocFile = hdnURL.Value;
                myProp.QType = "7";
                myProp.IECODE = Session["IECODE"].ToString();
                myProp.ConsignmentID = Session["CID_A"].ToString();
                //myProp.FileUploadDt = fileUploadDt.Value;
                int returnVal = client.DeleteDocument(myProp);
                if (returnVal == 1)
                {
                    lblAppMsg.Visible = false;
                    ER.Visible = false;
                    bind_Documents();

                }

            }
            else
            {
                // int i = client.DeleteDocument(LicenseNo, DocID.Value, DocFile.Value);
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
                    lblAppMsg.Visible = false;
                    ER.Visible = false;
                    if (File.Exists(filePath))
                    {
                        //Deltes the file from the Physical path on the server
                        File.Delete(filePath);

                    }
                    bind_Documents();

                }


            }

            //PrintGridHeader();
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


        //string DocumentID = DocID.Value;


    }
    protected void lnk_DOCURL_Click(object sender, EventArgs e)
    {
        LinkButton lnk_DOCURL = (LinkButton)sender;
        HiddenField hdnDocFile = (HiddenField)lnk_DOCURL.FindControl("hdn_DocName");
        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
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
    void GetRefNo()
    {
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        DateTime dt = new DateTime();
        dt = DateTime.Now;
        try
        {
            if (Session["RID"] == null || Session["RID"].ToString() == "")
            {
                if (ViewState["BrfFlag"] == null)
                {
                    client.Open();
                    ds = client.Get_RefNo(Session["IECODE"].ToString());
                    client.Close();
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0][0])))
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
                            RN = (int.Parse(RN.Substring(3, 2)) + 1).ToString();
                            string initial = "";
                            for (int i = 2; i > RN.Length; i--)
                            {
                                initial += "0";
                            }
                            Hdn_RefNo.Value = "CON" + initial + RN + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + dt.Millisecond.ToString();


                        }
                        else
                        {
                            Hdn_RefNo.Value = "CON01" + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + dt.Millisecond.ToString();
                        }
                    }
                    else
                    {
                        Hdn_RefNo.Value = "CON01" + dt.Year.ToString() + dt.Month.ToString("d2") + dt.Day.ToString("d2") + dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + dt.Millisecond.ToString();
                    }
                }
            }
            else
            {
                Hdn_RefNo.Value = Session["RID"].ToString();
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
    protected void btnAttach1_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            //PrintGridHeader();
            Button btnAttach = (Button)sender;//Gets id of the button clicked
            GridViewRow itm = (GridViewRow)btnAttach.NamingContainer;//get the gridview row of the button.
            Label lblErrDocument = (Label)itm.FindControl("lblErrDocument");
            HtmlInputFile inpFile = (HtmlInputFile)itm.FindControl("inpFile");
            HiddenField DocID = (HiddenField)itm.FindControl("hdnDocID");
            HiddenField DocName = (HiddenField)itm.FindControl("hdnDocName");
            LinkButton hypDoc = (LinkButton)itm.FindControl("hypDoc");
            HiddenField hdnCommonDoc = (HiddenField)itm.FindControl("hdnCommonDoc");
            if(hdnCommonDoc.Value=="")
            {
                hdnCommonDoc.Value = "N";
            }


            if ((inpFile.PostedFile.FileName == ""))
            {
                //lblAppMsg.Text = "Error - a file name must be specified.";
                //TR_gridUpload.Visible = true;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please Select File to Upload.')", true);

            }
            else
            {
                int fileSize = inpFile.PostedFile.ContentLength;
                if (fileSize > 8388608)
                {
                    ER.Visible = true;
                    lblAppMsg.Text = "File size exceeds 8 MB";

                    return;

                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                //string fileName = "AppDocs/" + DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//

                //by vaseem on 23-12-2013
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
                        lblErrDocument.Visible = true;
                        lblErrDocument.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new CHAClient();
                    client.Open();
                    client.insert_DocumentDetails_IMP(Session["CID_A"].ToString(), DocID.Value, DocName.Value, fileName,
                        Session["IECODE"].ToString(), hdnCommonDoc.Value, Session["BOE"].ToString(), Session["IECODE"].ToString(), Hdn_RefNo.Value);
                    client.Close();

                    //by vaseem on 23-12-2013
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    Session["DocumentGrid"] = myDocURL;
                    //string myDocURL = "../writereaddata/" + fileName;
                    //End

                    hypDoc.Visible = true;
                    //hypDoc.NavigateUrl = myDocURL;
                    lblAppMsg.Visible = false;
                    ER.Visible = false;
                    //hypDoc.Attributes.Add("href", "javascript:void(0);");
                    //hypDoc.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    bind_Documents();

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
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    protected void hypDoc_Click1(object sender, EventArgs e)
    {
        LinkButton hypDoc = (LinkButton)sender;
        string myDocURL = Session["DocumentGrid"].ToString();

        if (myDocURL != "")
        {
            ViewDocument(myDocURL);
        }
    }

    protected void GV_Document_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Visible = false;
            e.Row.Cells[4].Visible = false;
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HiddenField hdnUpFlag = (HiddenField)e.Row.FindControl("hdnUpFlag");
            LinkButton hypDoc = (LinkButton)e.Row.FindControl("hypDoc");
            HyperLink hypcomDoc = (HyperLink)e.Row.FindControl("hypComDoc");
            LinkButton lnkComDoc = (LinkButton)e.Row.FindControl("lnkComDoc");
            HtmlInputFile inpFile = (HtmlInputFile)e.Row.FindControl("inpFile");
            Button btnAttach = (Button)e.Row.FindControl("btnAttach");
            LinkButton lnk_removeFile = (LinkButton)e.Row.FindControl("lnk_removeFile");
            HiddenField DocID = (HiddenField)e.Row.FindControl("hdnDocID");
            Label lblDoc = (Label)e.Row.FindControl("lblDoc");
            HiddenField hdnTempDoc = (HiddenField)e.Row.FindControl("hdnTempDoc");
            HiddenField hdnComDoc = (HiddenField)e.Row.FindControl("hdnCommonDoc");
            HiddenField hdnTotComDoc = (HiddenField)e.Row.FindControl("hdnTotComDoc");
            HiddenField hdnComDocFile = (HiddenField)e.Row.FindControl("hdnComDocFile");
            HiddenField hdnConsignmentID = (HiddenField)e.Row.FindControl("hdnConsignmentID");
            string ConsignmentID = e.Row.Cells[4].Text;
            Label lbl_Type = (Label)e.Row.FindControl("lbl_Type");
            Label lblDocName = (Label)e.Row.FindControl("lblDocName");
            Label lblStarMsg = (Label)e.Row.FindControl("lblCompMsg");
            e.Row.Cells[0].Visible = false;
            e.Row.Cells[4].Visible = false;
            //int countComDoc = 0;
            //********jitendra as on 25.04.2015****************************************//
            HyperLink HypDocFormate = (HyperLink)e.Row.FindControl("HypDocFormate");
            HiddenField hdnDocUrl = (HiddenField)e.Row.FindControl("hdnDocUrl");
            //******************End******************************************************//
            if (DocID.Value == "100" || DocID.Value == "101" || DocID.Value == "102" || DocID.Value == "103")
            {
                lblDoc.Visible = false;
                hypDoc.Visible = false;
                //lnk_DeleteFile.Visible = false;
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
                    e.Row.Cells[1].Text = "OR (Either DGFT License OR FSSAI License/Acknowledgement Receipt)";
                    e.Row.Cells[1].Style.Add("text-align", "center");
                }
                //********jitendra as on 25.04.2015****************************************//
                if (DocID.Value == "103")
                {
                    e.Row.Cells[1].Text = "Self Declaration Document(s) As Applicable ";
                    e.Row.Style.Add("background-color", "#536675");
                    e.Row.Cells[1].Style.Add("color", "#FFFFFF");
                    ViewState["DocID"] = DocID.Value;

                }
                //***********************end*******************************************//
                //e.Row.Cells.RemoveAt(1);
                //e.Row.Cells.RemoveAt(2);

            }

            else
            {
                //  Added By Nandan Rai Date (03/06/2016) for download single window
                //if (Session["SW"].ToString() != "Y")
                //{
                //    if (DocID.Value == "23")
                //    {
                //        lblDocName.Text = "Declarations BoE has not been reffered on SW (Declaration required to be in company letter head)";
                //        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocUrl.Value;
                //        HypDocFormate.NavigateUrl = myDocURL;
                //        HypDocFormate.Visible = true;
                //    }
                //}
                //  End Nandan Rai
                if (hdnComDoc.Value == "N" && ConsignmentID!= "&nbsp;")
                   // if (ConsignmentID != "&nbsp;")
                    {
                    //lblDocName.Text = lblDocName.Text + " " + "(C)";

                    lbl_Type.Text = "(C)";
                    lnk_removeFile.Visible = false;
                    hypDoc.Visible = false;
                    lblDoc.Visible = false;
                    if (hdnTempDoc.Value != "")
                    {
                        
                    }
                    //if (DocID.Value == "2" || DocID.Value == "28")
                    //{
                    //    lblStarMsg.Visible = true;
                    //}
                    ////if (hdnTotComDoc.Value != "0")
                    //{
                        //hypDoc.NavigateUrl = "";

                        //if (hdnComDocFile.Value != "")
                        //{
                            hypDoc.Visible = true;
                            hypDoc.Text = "View Document";
                            hypDoc.ToolTip = "Clicke here to view the uploaded file";
                            //by vaseem on 23-12-2013
                            //hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnComDocFile.Value;
                            //hypDoc.NavigateUrl = "../writereaddata/" + hdnComDocFile.Value;
                            //End

                            lnk_removeFile.Visible = true;
                            lnk_removeFile.Text = "||Detach";
                            lblDoc.Visible = false;
                            //countComDoc += 1;
                            if (ViewState["totComDoc"] == null)
                            {
                                ViewState["totComDoc"] = "0";
                            }
                            ViewState["totComDoc"] = int.Parse(ViewState["totComDoc"].ToString()) + 1;
                        //}

                        //if (commonDocId != DocID.Value)
                        //{
                        //    lnkComDoc.Visible = true;
                        //    lnkComDoc.Text = "Select Document from Briefcase";
                        //    lnkComDoc.ToolTip = "'" + hdnTotComDoc.Value + "' Documents available Click here to choose the Document from the Briercase";
                        //    lnkComDoc.Style.Add("cursor", "pointer");
                        //    lnkComDoc.Style.Add("color", "green");
                        //    commonDocId = DocID.Value;
                        //}

                    //}

                    //else
                    //{
                    //    hypDoc.Visible = false;
                    //    lblDoc.Visible = true;
                    //    lnkComDoc.Visible = false;
                    //}

                }

                else
                {
                    //lblDocName.Text = lblDocName.Text + " " + "(N)";
                    //********jitendra as on 25.04.2015****************************************//
                    if (ViewState["DocID"].ToString() == "103")
                    {
                        string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocUrl.Value;
                        HypDocFormate.NavigateUrl = myDocURL;
                        HypDocFormate.Visible = true;
                    }
                    //**************************End********************************************//
                    lbl_Type.Text = "(N)";
                    if (DocID.Value == "10")
                    {
                        lblStarMsg.Visible = true;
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
                        lnk_removeFile.Visible = true;
                        lnk_removeFile.Text = "||Remove File";
                    }

                }
            }
            //end of main if else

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
                }
                else
                {
                    DL_Row.Cells[0].RowSpan = DL_PreviousRow.Cells[0].RowSpan + 1;
                    DL_Row.Cells[1].RowSpan = DL_PreviousRow.Cells[1].RowSpan + 1;
                    DL_Row.Cells[3].RowSpan = DL_PreviousRow.Cells[3].RowSpan + 1;
                }

                DL_PreviousRow.Cells[0].Visible = false;
                DL_PreviousRow.Cells[1].Visible = false;
                DL_PreviousRow.Cells[3].Visible = false;


 

            }

        }



        #endregion
    }

}
