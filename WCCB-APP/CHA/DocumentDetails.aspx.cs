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
using System.IO;
using CHA;
using System.Net;

public partial class CHA_DocumentDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["LicenseNo"] == null)
        {

            Response.Redirect("../logout.aspx");

        }

        if (Session["docId"] == null)
        {

            Response.Redirect("../logout.aspx");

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

            BindDetais();

        }
        
        BindLable();

    }

    ///  /// <summary>
    /// Function Name  : BindDetais
    /// Parameters     : no parameters
    /// Purpose        : This function is used to bind the Document details to the gridview
    /// /// Created by : FICS Development Team
    /// Created on     : November 2012
    /// Change History : ----
    /// 06/11/2012     : Comments Added By Saroj
    /// </summary>
    /// <returns>void</returns>
    private void BindDetais()
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        try
        {
            //int documentId = Convert.ToInt32(Session["docId"]);
            ImporterDataTypes myProp = new ImporterDataTypes();
            myProp.QType = "4";
            //myProp.UserID=Session["USERID"].ToString();
            myProp.UserID = Session["LicenseNo"].ToString();
            myProp.DocId=Convert.ToInt32(Session["docId"].ToString());
            client.Open();
            DataSet ds = client.GetDocumentDetailsbyDocId(myProp);
            client.Close();

            if (ds.Tables.Count > 0)
            {
                gridDocDetails.DataSource = ds;
                gridDocDetails.DataBind();
               // lblFileMsg.Text = ds.Tables[0].Rows[0]["DocName"].ToString();
            }          

        }

        catch (Exception ex)
        {

            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            lgn.Open();
            int a = lgn.ErrorLog(PageName, Method_name, ex.Message, ssn);
            lgn.Close();

        }

        finally
        {
            cf.WCFProxyHandlingContracts(ref client);
            cf.WCFProxyHandlingContracts(ref lgn);
        }
    }
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            if (txtIECODEGA.Text == "")
            {
                DivER.Visible = true;
                DivER.InnerHtml = "Please Enter IECODE";
                
            }
            else if (lblImpName.Text == "IECODE NOT REGISTERED WITH FICS")
            {
                DivER.Visible = true;
                DivER.InnerHtml = txtIECODEGA.Text + " IECODE IS NOT REGISTERED WITH WCCB";
            }

            else
            {
                string docAbbr = "";
                int docId = Convert.ToInt32(Session["docId"]);
                switch (docId)
                {
                    case 12:
                        docAbbr = "NRC";
                        break;
                    case 2:
                        docAbbr = "ILD";
                        break;
                    case 4:
                        docAbbr = "MAP";
                        break;
                    case 5:
                        docAbbr = "MAHP";
                        break;
                    case 6:
                        docAbbr = "ADCP";
                        break;
                    case 28:
                        docAbbr = "IMLC";
                        break;
                    case 29:
                        docAbbr = "PA";
                        break;

                }

                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileDoc.PostedFile.FileName));
                // string fileName = "AppDocs/" + docAbbr + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 14-01-2015************************//
                string fileName = docAbbr + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //**************End************************//
                clsFileUpload.CHA_Doc_Save(inpFileDoc, fileName);

                //************ADDED BY JITENDRA AS ON 23.06.2015***********************//

                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {

                        File.Delete(PathF1);
                        inpFileDoc.Visible = true;
                        revd.Visible = false;
                        lblFileMsgUpload.Visible = true;
                        lblFileMsgUpload.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
         
                    ImporterDataTypes impObj = new ImporterDataTypes();
                    impObj.DocId = Convert.ToInt32(Session["docId"]);
                    //impObj.UserID = Session["USERID"].ToString();
                    impObj.UserID = Session["LicenseNo"].ToString();
                    impObj.ValidFrom = txtValidFrom.Text.Trim();
                    impObj.ValidTill = txtValidTill.Text.Trim();
                    impObj.FileName = fileName;
                    impObj.IECODE = txtIECODEGA.Text.Trim();
                    client.Open();
                    int outVal = client.InsertDocDetails(impObj);
                    client.Close();
                    if (outVal != 0)
                    {
                        BindDetais();
                        txtValidFrom.Text = "";
                        txtValidTill.Text = "";
                        txtIECODEGA.Text = "";
                        lblImpName.Text = "";
                        RequiredFieldValidator11.Visible = false;
                        revd.Visible = false;
                        lblFileMsgUpload.Visible = false;
                        DivER.Visible = false;
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('File Uploaded Successfully');", true);


                    }
                }


            }


        }

        catch (Exception ex)
        {

            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            lgn.Open();
            int a = lgn.ErrorLog(PageName, Method_name, ex.Message, ssn);
            lgn.Close();

        }

        finally
        {
            cf.WCFProxyHandlingContracts(ref client);
            cf.WCFProxyHandlingContracts(ref lgn);


        }


    }
    protected void gridDocDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //hypDoc
            LinkButton hypDocView = (LinkButton)e.Row.FindControl("hypDoc");
            HiddenField hidFldDoc = (HiddenField)e.Row.FindControl("hidFldDoc");
            string myDocURL = "../writereaddata/" + hidFldDoc.Value;
            Session["ViewDocuent"] = myDocURL;
            //string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hidFldDoc.Value;//Added By Jitendra as on *******19.01.2015******
            //hypDocView.NavigateUrl = myDocURL;

        }

    }
    private void BindLable()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the label for different stages.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        int docId = Convert.ToInt32(Session["docId"]);
        switch (docId)
        {
            case 12:
                lblFileMsg.Text = "Narcotics certificate";
                break;
            case 2:
                lblFileMsg.Text = "Import License (DGFT)";
                break;
            case 4:
                lblFileMsg.Text = "Ministry of Agriculture Permit";
                break;
            case 5:
                lblFileMsg.Text = "Ministry of Animal Husbandry Permit";
                break;
            case 6:
                lblFileMsg.Text = "Assistant Drug Controller permit";
                break;
            case 29:
                lblFileMsg.Text = "Product Approval";
                break;


        }
    
    
    }
    protected void txtIECODEGA_TextChanged(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This event is used to bind the Importer  Details by IECode.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (txtIECODEGA.Text == "")
            {
                lblImpName.Text = "";
            }
            client.Open();
            DataSet ds = new DataSet();
            ds=client.BindImporterNameByIECODE(txtIECODEGA.Text);
            lblImpName.Text = ds.Tables[0].Rows[0][0].ToString();

            client.Close();
            if (lblImpName.Text != "")
            {
                lblImpName.ForeColor = System.Drawing.Color.Green;
                DivER.Visible = false;
            }
            else
            {
                lblImpName.Text = "IECODE NOT REGISTERED WITH WCCB";
                lblImpName.ForeColor = System.Drawing.Color.Red;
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
    protected void gridDocDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gridDocDetails.PageIndex = e.NewPageIndex;
        BindDetais();        
    }
    protected void btnSearchAll_Click(object sender, EventArgs e)
    {
        txtIECodeSearch.Text = "";
        BindDetais();
    }
    protected void btnSearchIECode_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : This event is used to bind the Importer's document after search.
        /// Created by                  : FICS Development Team
        /// Created on                  : Apr 2013
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        CHAClient Client = new CHAClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        try
        {
            CompositeDataTypes MyProp = new CompositeDataTypes();
            MyProp.QType = "1";
            MyProp.CHA_LicenceNo = Session["LicenseNo"].ToString();
            MyProp.IECODE = txtIECodeSearch.Text.Trim();
            MyProp.DocId =Session["docId"].ToString();
            DataSet ds = Client.GetDocDtlsByIECode(MyProp);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gridDocDetails.DataSource = ds.Tables[0];
                gridDocDetails.DataBind();

            }
            else
            {
                gridDocDetails.DataSource = null;
                gridDocDetails.DataBind();
            }
        }

        catch (Exception ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            lgn.Open();
            int a = lgn.ErrorLog(PageName, Method_name, ex.Message, ssn);
            lgn.Close();

        }

        finally
        {
            cf.WCFProxyHandlingContracts(ref Client);
            cf.WCFProxyHandlingContracts(ref lgn);
        }
    }

    protected void hypDoc_Click(object sender, EventArgs e)
    {
        LinkButton hypDoc = (LinkButton)sender;
        string myDocURL = Session["ViewDocuent"].ToString();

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
