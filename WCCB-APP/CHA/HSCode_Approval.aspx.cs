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
using System.IO;
using System.Runtime.InteropServices;
using FSSAI_ImportLogin;
using System.Threading;

public partial class CHA_HSCode_Approval : System.Web.UI.Page
{
    string HSDoc1 = string.Empty;
    string HSDoc2 = string.Empty;
    string HSDoc3 = string.Empty;
    string HSDoc4 = string.Empty;
    string HSDoc5 = string.Empty;
    int fileSize;
    string HSCodeTempApp, HSCodeTempDesc;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null)
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            Bind();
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
    protected void Btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            Result();

        }
        catch (Exception)
        {


        }

    }
    public void Bind()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the HSCode and Product Description(s)
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        if (Session["HSCodeTempApp"] != null && Session["HSCodeTempDesc"] != null)
        {
            Txt_HSCode.Text = Session["HSCodeTempApp"].ToString();
            Txt_Prtct_Desc.Text = Session["HSCodeTempDesc"].ToString();
        }
    }

    void Clear()
    {
        /// <summary>
        /// Purpose                     : This Function is used to clear the controls.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        Txt_Email.Text = "";
        Txt_HSCode.Text = "";
        Txt_Mobile.Text = "";
        Txt_Prtct_Desc.Text = "";
        Txt_Remarks.Text = "";
        Txt_TelePhone.Text = "";

    }

    void Result()
    {
        /// <summary>
        /// Purpose                     : This Function is used to add the new HSCode.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        int result = 0;
        int docs = 0;
        CHAClient Client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            Client.Open();
            CompositeDataTypes Property = new CompositeDataTypes();

            if (Txt_HSCode.Text.Trim() != "")
            {
                Property.HSCode = Txt_HSCode.Text.Replace("'", "");
            }
            else
            {
                //result++;
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('HS Code Required')", true);
            }

            if (Txt_Prtct_Desc.Text.Trim() != "")
            {
                Property.Product_Desc = Txt_Prtct_Desc.Text.Trim();
            }
            else
            {
                result++;
                ER_DIV.Visible = true;
                lbl_ER.Text = "Product Description Required";
            }

            if (Session["LicenseNo"] != null && Session["LicenseNo"].ToString().Trim() != "")
            {
                Property.CHA_LicNumber = Session["LicenseNo"].ToString().Trim();
            }
            else
            {
                Property.CHA_LicNumber = "";
            }

            if (Session["USERTYPE"].ToString() != "")
            {
                Property.RequestedBy = Session["USERTYPE"].ToString().Trim();
            }
            else
            {
                Property.RequestedBy = "";
            }

            if (Session["IECode"] != null && Session["IECode"].ToString().Trim() != "")
            {
                Property.Imp_IECode = Session["IECode"].ToString().Trim();
            }
            else
            {
                Property.Imp_IECode = "";
            }

            if (txt_Name.Text.Trim() != "")
            {
                Property.Your_Name = txt_Name.Text.Trim();
            }
            else
            {
                result++;
            }


            if (Txt_Email.Text.Trim() != "")
            {
                Property.Email = Txt_Email.Text.Trim();
            }
            else
            {
                result++;
                ER_DIV.Visible = true;
                lbl_ER.Text = "Please enter your E-mail address";
            }

            if (Txt_Mobile.Text.Trim() != "")
            {
                Property.Mobile = Txt_Mobile.Text.Trim();
            }
            else
            {
                result++;
                ER_DIV.Visible = true;
                lbl_ER.Text = "Please enter your Mobile number";
            }

            if (Txt_TelePhone.Text.Trim() != "")
            {
                Property.Telephone = Txt_TelePhone.Text.Trim();
            }
            else
            {
                result++;
                ER_DIV.Visible = true;
                lbl_ER.Text = "Please enter your Telephone number";
            }

            if (Txt_Remarks.Text.Trim() != "")
            {
                Property.HSRemarks = Txt_Remarks.Text.Trim();
            }
            else
            {
                result++;
                ER_DIV.Visible = true;
                lbl_ER.Text = "Justification field is mandatory";
            }




            if (Session["HSDoc1"] != null && Session["HSDoc1"].ToString().Trim() != "")
            {
                docs++;
                Property.HSDoc1 = Session["HSDoc1"].ToString().Trim();
            }
            else
            {

                Property.HSDoc1 = "";
            }

            if (Session["HSDoc2"] != null && Session["HSDoc2"].ToString().Trim() != "")
            {
                docs++;
                Property.HSDoc2 = Session["HSDoc2"].ToString().Trim();
            }
            else
            {

                Property.HSDoc2 = "";
            }

            if (Session["HSDoc3"] != null && Session["HSDoc3"].ToString().Trim() != "")
            {
                docs++;
                Property.HSDoc3 = Session["HSDoc3"].ToString().Trim();
            }
            else
            {

                Property.HSDoc3 = "";
            }

            if (Session["HSDoc4"] != null && Session["HSDoc4"].ToString().Trim() != "")
            {
                docs++;
                Property.HSDoc4 = Session["HSDoc4"].ToString().Trim();
            }
            else
            {

                Property.HSDoc4 = "";
            }

            if (Session["HSDoc5"] != null && Session["HSDoc5"].ToString().Trim() != "")
            {
                docs++;
                Property.HSDoc5 = Session["HSDoc5"].ToString().Trim();
            }
            else
            {

                Property.HSDoc5 = "";
            }

            if (result < 1)
            {
                if (docs > 0)
                {
                    string y = Client.insert_HSCode_Details(Property);
                    //if (y != null && y != "")
                    //{
                    lbl_Success.Text = "Your Request For HS Code has been sent Successfully";
                    SC_DIV.Visible = true;
                    ER_DIV.Visible = false;
                    Btn_Cont.Visible = true;
                    Btn_Cancel.Visible = false;
                    Btn_Submit.Visible = true;
                    TR_Error.Visible = false;
                    //Response.Redirect("../CHA/NewApplication.aspx");
                    //}
                }
                else
                {
                    ER_DIV.Visible = true;
                    lbl_ER.Text = "Without attaching supporting documents you can not apply for this HS code";
                }
            }
            else
            {
                ER_DIV.Visible = true;
                lbl_ER.Text = "Please fill all the fields";
            }
            Client.Close();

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


    [DllImport("urlmon.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = false)]
    private static extern int FindMimeFromData(IntPtr pBC,
    [MarshalAs(UnmanagedType.LPWStr)] string pwzUrl,
    [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.I1, SizeParamIndex = 3)] byte[] pBuffer,
    int cbSize,
    [MarshalAs(UnmanagedType.LPWStr)] string pwzMimeProposed,
    int dwMimeFlags,
    out IntPtr ppwzMimeOut,
    int dwReserved);

    public string getMimeFromFile(string filename)
    {


        if (!File.Exists(filename))
            throw new FileNotFoundException(filename + " not found");

        const int maxContent = 256;

        var buffer = new byte[maxContent];
        using (var fs = new FileStream(filename, FileMode.Open))
        {
            if (fs.Length >= maxContent)
                fs.Read(buffer, 0, maxContent);
            else
                fs.Read(buffer, 0, (int)fs.Length);
        }

        var mimeTypePtr = IntPtr.Zero;
        try
        {
            var result = FindMimeFromData(IntPtr.Zero, null, buffer, maxContent, null, 0, out mimeTypePtr, 0);
            if (result != 0)
            {
                Marshal.FreeCoTaskMem(mimeTypePtr);
                throw Marshal.GetExceptionForHR(result);
            }

            var mime = Marshal.PtrToStringUni(mimeTypePtr);
            Marshal.FreeCoTaskMem(mimeTypePtr);
            return mime;
        }
        catch (Exception e)
        {
            if (mimeTypePtr != IntPtr.Zero)
            {
                Marshal.FreeCoTaskMem(mimeTypePtr);
            }
            return "unknown/unknown";
        }
    }

    bool IsValidMimeType(string filename)
    {
        /// <summary>
        /// Purpose                     : This Function is used to validate Mime Type of the uploaded file.
        /// Created by                  : FICS Development Team
        /// Created on                  : Mar 2014
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        bool flag = false;
        string MIME = getMimeFromFile(filename);
        MIME = MIME.ToLower();
        if (MIME == "application/pdf" || MIME == "image/jpeg" || MIME == "application/octet-stream" || MIME == "image/pjpeg" || MIME == "image/bmp" || MIME == "image/gif" || MIME == "text / plain" || MIME == "text/plain")
        {
            flag = true;

            ER_DIV.Visible = false;


        }
        else
        {
            ER_DIV.Visible = true;
            lbl_ER.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
        }
        return flag;
    }

    protected void btn_Upload1_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();



        try
        {
            if (FUPLD_Doc1.PostedFile.FileName == "")
            {
                HSDoc1 = "";
                //TR_Error.Visible = true;
                //lblErrMessage.Text = "Error - a file name must be specified.";

                SC_DIV.Visible = false;
                lbl_ER.Text = "Error - a file name must be specified.";
                ER_DIV.Visible = true;
            }
            else
            {
                fileSize = FUPLD_Doc1.PostedFile.ContentLength;
                if (fileSize > 3145728)
                {
                    //TR_Error.Visible = true;
                    //lblErrMessage.Text = "File size exceeds  3 MB";

                    SC_DIV.Visible = false;
                    lbl_ER.Text = "Error - File size exceeds  3 MB.";
                    ER_DIV.Visible = true;

                    return;

                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata/AppDocs");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + "AppDocs";
                string fileName = "HSProof" + doc_ID + DateTime.Today.ToString("ddMMyyyy") + DateTime.Now.TimeOfDay.Hours.ToString() + DateTime.Now.TimeOfDay.Minutes.ToString() + DateTime.Now.TimeOfDay.Seconds.ToString() + DateTime.Now.TimeOfDay.Milliseconds.ToString() + Path.GetExtension(FUPLD_Doc1.PostedFile.FileName); // Path.GetFileName(FlpChaLicences.PostedFile.FileName);
                string extn = Path.GetExtension(FUPLD_Doc1.PostedFile.FileName);

                if (extn == ".doc" || extn == ".DOC" || extn == ".docx" || extn == ".DOCX" || extn == ".pdf" || extn == ".PDF" || extn == ".xls" || extn == ".xlsx" || extn == ".XLS" || extn == ".XLSX" || extn == ".txt" || extn == ".TXT")
                {

                    string FilePath = path + "\\" + fileName;
                    FUPLD_Doc1.PostedFile.SaveAs(path + "\\" + fileName);
                    HSDoc1 = fileName.ToString();
                    Session["HSDoc1"] = HSDoc1;
                    Session["File1"] = fileName.ToString();
                    Session["Path1"] = FilePath.ToString();
                    //string myDocURL = "../writereaddata/AppDocs/" + fileName;
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + "AppDocs/" + fileName;
                    hypDoc1.Visible = true;
                    hypDoc1.NavigateUrl = myDocURL;
                    //hypDoc1.Attributes.Add("href", "javascript:void(0);");
                    //hypDoc1.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    FUPLD_Doc1.Visible = false;
                    revd1.Visible = false;
                    btn_Upload1.Visible = false;
                    lnk_DeleteFile1.Visible = true;
                    if (!IsValidMimeType(Session["Path1"].ToString()))
                    {
                        string PathF1 = Session["Path1"].ToString();
                        Session["File1"] = null;
                        if (File.Exists(PathF1))
                        {
                            Session["File1"] = null;
                            File.Delete(PathF1);
                            FUPLD_Doc1.Visible = true;
                            revd1.Visible = false;
                            btn_Upload1.Visible = true;
                            lnk_DeleteFile1.Visible = false;
                            hypDoc1.Visible = false;
                        }

                    }
                }
                else
                {
                    ER_DIV.Visible = true;
                    lbl_ER.Text = extn + " File Type is not supported";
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

    protected void btn_Upload2_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (FUPLD_Doc2.PostedFile.FileName == "")
            {
                HSDoc2 = "";
                //TR_Error.Visible = true;
                //lblErrMessage.Text = "Error - a file name must be specified.";

                SC_DIV.Visible = false;
                lbl_ER.Text = "Error - a file name must be specified.";
                ER_DIV.Visible = true;
            }
            else
            {

                fileSize = FUPLD_Doc2.PostedFile.ContentLength;
                if (fileSize > 3145728)
                {
                    //TR_Error.Visible = true;
                    //lblErrMessage.Text = "File size exceeds 3 MB";
                    SC_DIV.Visible = false;
                    lbl_ER.Text = "Error - File size exceeds 3 MB.";
                    ER_DIV.Visible = true;
                    return;

                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();

                //string path = Server.MapPath("../writereaddata/AppDocs");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + "AppDocs";
                string fileName = "HSProof" + doc_ID + DateTime.Today.ToString("ddMMyyyy") + DateTime.Now.TimeOfDay.Hours.ToString() + DateTime.Now.TimeOfDay.Minutes.ToString() + DateTime.Now.TimeOfDay.Seconds.ToString() + DateTime.Now.TimeOfDay.Milliseconds.ToString() + Path.GetExtension(FUPLD_Doc2.PostedFile.FileName); // Path.GetFileName(FlpChaLicences.PostedFile.FileName);
                string extn = Path.GetExtension(FUPLD_Doc2.PostedFile.FileName);
                if (extn == ".doc" || extn == ".DOC" || extn == ".docx" || extn == ".DOCX" || extn == ".pdf" || extn == ".PDF" || extn == ".xls" || extn == ".xlsx" || extn == ".XLS" || extn == ".XLSX" || extn == ".txt" || extn == ".TXT")
                {
                    string FilePath = path + "\\" + fileName;
                    FUPLD_Doc2.PostedFile.SaveAs(path + "\\" + fileName);
                    HSDoc2 = fileName.ToString();
                    Session["HSDoc2"] = HSDoc2;
                    Session["File1"] = fileName.ToString();
                    Session["Path1"] = FilePath.ToString();
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                    hypDoc2.Visible = true;
                    hypDoc2.NavigateUrl = myDocURL;
                    //hypDoc2.Attributes.Add("href", "javascript:void(0);");
                    //hypDoc2.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    FUPLD_Doc2.Visible = false;
                    revd2.Visible = false;
                    btn_Upload2.Visible = false;
                    lnk_DeleteFile2.Visible = true;
                    if (!IsValidMimeType(Session["Path1"].ToString()))
                    {
                        string PathF1 = Session["Path1"].ToString();
                        Session["File1"] = null;
                        if (File.Exists(PathF1))
                        {
                            Session["File1"] = null;
                            File.Delete(PathF1);
                            FUPLD_Doc2.Visible = true;
                            revd2.Visible = false;
                            btn_Upload2.Visible = true;
                            lnk_DeleteFile2.Visible = false;
                            hypDoc2.Visible = false;
                        }

                    }
                }
                else
                {
                    ER_DIV.Visible = true;
                    lbl_ER.Text = extn + " File Type is not supported";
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
    protected void btn_Upload3_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (FUPLD_Doc3.PostedFile.FileName == "")
            {
                HSDoc3 = "";
                //TR_Error.Visible = true;
                //lblErrMessage.Text = "Error - a file name must be specified.";

                SC_DIV.Visible = false;
                lbl_ER.Text = "Error - a file name must be specified.";
                ER_DIV.Visible = true;
            }
            else
            {
                fileSize = FUPLD_Doc3.PostedFile.ContentLength;
                if (fileSize > 3145728)
                {
                    //TR_Error.Visible = true;
                    //lblErrMessage.Text = "File size exceeds 3 MB";

                    SC_DIV.Visible = false;
                    lbl_ER.Text = "Error - File size exceeds 3 MB.";
                    ER_DIV.Visible = true;

                    return;

                }

                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata/AppDocs");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + "AppDocs";
                string fileName = "HSProof" + doc_ID + DateTime.Today.ToString("ddMMyyyy") + DateTime.Now.TimeOfDay.Hours.ToString() + DateTime.Now.TimeOfDay.Minutes.ToString() + DateTime.Now.TimeOfDay.Seconds.ToString() + DateTime.Now.TimeOfDay.Milliseconds.ToString() + Path.GetExtension(FUPLD_Doc3.PostedFile.FileName); // Path.GetFileName(FlpChaLicences.PostedFile.FileName);
                string extn = Path.GetExtension(FUPLD_Doc3.PostedFile.FileName);
                if (extn == ".doc" || extn == ".DOC" || extn == ".docx" || extn == ".DOCX" || extn == ".pdf" || extn == ".PDF" || extn == ".xls" || extn == ".xlsx" || extn == ".XLS" || extn == ".XLSX" || extn == ".txt" || extn == ".TXT")
                {
                    string FilePath = path + "\\" + fileName;
                    FUPLD_Doc3.PostedFile.SaveAs(path + "\\" + fileName);
                    HSDoc3 = fileName.ToString();
                    Session["HSDoc3"] = HSDoc3;
                    Session["File1"] = fileName.ToString();
                    Session["Path1"] = FilePath.ToString();
                    //string myDocURL = "../writereaddata/AppDocs/" + fileName;
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + "/AppDocs/" + fileName;
                    hypDoc3.Visible = true;
                    hypDoc3.NavigateUrl = myDocURL;
                    //hypDoc3.Attributes.Add("href", "javascript:void(0);");
                    //hypDoc3.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    FUPLD_Doc3.Visible = false;
                    revd3.Visible = false;
                    btn_Upload3.Visible = false;
                    lnk_DeleteFile3.Visible = true;
                    if (!IsValidMimeType(Session["Path1"].ToString()))
                    {
                        string PathF1 = Session["Path1"].ToString();
                        Session["File1"] = null;
                        if (File.Exists(PathF1))
                        {
                            Session["File1"] = null;
                            File.Delete(PathF1);
                            FUPLD_Doc3.Visible = true;
                            revd3.Visible = false;
                            btn_Upload3.Visible = true;
                            lnk_DeleteFile3.Visible = false;
                            hypDoc3.Visible = false;
                        }

                    }
                }
                else
                {
                    ER_DIV.Visible = true;
                    lbl_ER.Text = extn + " File Type is not supported";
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
    protected void btn_Upload4_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (FUPLD_Doc4.PostedFile.FileName == "")
            {
                HSDoc4 = "";
                //TR_Error.Visible = true;
                //lblErrMessage.Text = "Error - a file name must be specified.";

                SC_DIV.Visible = false;
                lbl_ER.Text = "Error - a file name must be specified.";
                ER_DIV.Visible = true;

            }
            else
            {
                fileSize = FUPLD_Doc4.PostedFile.ContentLength;
                if (fileSize > 3145728)
                {
                    //TR_Error.Visible = true;
                    //lblErrMessage.Text = "File size exceeds 3 MB";
                    SC_DIV.Visible = false;
                    lbl_ER.Text = "Error - File size exceeds 3 MB.";
                    ER_DIV.Visible = true;
                    return;

                }


                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata/AppDocs");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + "AppDocs";
                string fileName = "HSProof" + doc_ID + DateTime.Today.ToString("ddMMyyyy") + DateTime.Now.TimeOfDay.Hours.ToString() + DateTime.Now.TimeOfDay.Minutes.ToString() + DateTime.Now.TimeOfDay.Seconds.ToString() + DateTime.Now.TimeOfDay.Milliseconds.ToString() + Path.GetExtension(FUPLD_Doc4.PostedFile.FileName); // Path.GetFileName(FlpChaLicences.PostedFile.FileName);
                string extn = Path.GetExtension(FUPLD_Doc4.PostedFile.FileName);
                if (extn == ".doc" || extn == ".DOC" || extn == ".docx" || extn == ".DOCX" || extn == ".pdf" || extn == ".PDF" || extn == ".xls" || extn == ".xlsx" || extn == ".XLS" || extn == ".XLSX" || extn == ".txt" || extn == ".TXT")
                {
                    string FilePath = path + "\\" + fileName;
                    FUPLD_Doc4.PostedFile.SaveAs(path + "\\" + fileName);
                    HSDoc4 = fileName.ToString();
                    Session["HSDoc4"] = HSDoc4;
                    Session["File1"] = fileName.ToString();
                    Session["Path1"] = FilePath.ToString();
                    //string myDocURL = "../writereaddata/AppDocs/" + fileName;
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + "/AppDocs/" + fileName;
                    hypDoc4.Visible = true;
                    hypDoc4.NavigateUrl = myDocURL;
                    //hypDoc4.Attributes.Add("href", "javascript:void(0);");
                    //hypDoc4.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    FUPLD_Doc4.Visible = false;
                    revd4.Visible = false;
                    btn_Upload4.Visible = false;
                    lnk_DeleteFile4.Visible = true;
                    if (!IsValidMimeType(Session["Path1"].ToString()))
                    {
                        string PathF1 = Session["Path1"].ToString();
                        Session["File1"] = null;
                        if (File.Exists(PathF1))
                        {
                            Session["File1"] = null;
                            File.Delete(PathF1);
                            FUPLD_Doc4.Visible = true;
                            revd4.Visible = false;
                            btn_Upload4.Visible = true;
                            lnk_DeleteFile4.Visible = false;
                            hypDoc4.Visible = false;
                        }

                    }
                }
                else
                {
                    ER_DIV.Visible = true;
                    lbl_ER.Text = extn + " File Type is not supported";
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
    protected void btn_Upload5_Click(object sender, EventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (FUPLD_Doc5.PostedFile.FileName == "")
            {
                HSDoc5 = "";
                //TR_Error.Visible = true;
                //lblErrMessage.Text = "Error - a file name must be specified.";
                SC_DIV.Visible = false;
                lbl_ER.Text = "Error - a file name must be specified.";
                ER_DIV.Visible = true;

            }
            else
            {
                fileSize = FUPLD_Doc5.PostedFile.ContentLength;
                if (fileSize > 3145728)
                {
                    //TR_Error.Visible = true;
                    //lblErrMessage.Text = "File size exceeds 3 MB";

                    SC_DIV.Visible = false;
                    lbl_ER.Text = "Error - File size exceeds 3 MB.";
                    ER_DIV.Visible = true;
                    return;

                }


                client.Open();
                string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata/AppDocs");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + "/AppDocs";
                string fileName = "HSProof" + doc_ID + DateTime.Today.ToString("ddMMyyyy") + DateTime.Now.TimeOfDay.Hours.ToString() + DateTime.Now.TimeOfDay.Minutes.ToString() + DateTime.Now.TimeOfDay.Seconds.ToString() + DateTime.Now.TimeOfDay.Milliseconds.ToString() + Path.GetExtension(FUPLD_Doc5.PostedFile.FileName); // Path.GetFileName(FlpChaLicences.PostedFile.FileName);
                string extn = Path.GetExtension(FUPLD_Doc5.PostedFile.FileName);
                if (extn == ".doc" || extn == ".DOC" || extn == ".docx" || extn == ".DOCX" || extn == ".pdf" || extn == ".PDF" || extn == ".xls" || extn == ".xlsx" || extn == ".XLS" || extn == ".XLSX" || extn == ".txt" || extn == ".TXT")
                {
                    string FilePath = path + "\\" + fileName;
                    FUPLD_Doc5.PostedFile.SaveAs(path + "\\" + fileName);
                    HSDoc5 = fileName.ToString();
                    Session["HSDoc5"] = HSDoc5;
                    Session["File1"] = fileName.ToString();
                    Session["Path1"] = FilePath.ToString();
                    //string myDocURL = "../writereaddata/AppDocs/" + fileName;
                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + "/AppDocs/" + fileName;
                    hypDoc5.Visible = true;
                    hypDoc5.NavigateUrl = myDocURL;
                    //hypDoc5.Attributes.Add("href", "javascript:void(0);");
                    //hypDoc5.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                    FUPLD_Doc5.Visible = false;
                    revd5.Visible = false;
                    btn_Upload5.Visible = false;
                    lnk_DeleteFile5.Visible = true;
                    if (!IsValidMimeType(Session["Path1"].ToString()))
                    {
                        string PathF1 = Session["Path1"].ToString();
                        Session["File1"] = null;
                        if (File.Exists(PathF1))
                        {
                            Session["File1"] = null;
                            File.Delete(PathF1);
                            FUPLD_Doc5.Visible = true;
                            revd5.Visible = false;
                            btn_Upload5.Visible = true;
                            lnk_DeleteFile5.Visible = false;
                            hypDoc5.Visible = false;
                        }

                    }
                }
                else
                {
                    ER_DIV.Visible = true;
                    lbl_ER.Text = extn + " File Type is not supported";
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
    protected void lnk_DeleteFile1_Click(object sender, EventArgs e)
    {
        DeleteBillofEntry1();
    }
    protected void lnk_DeleteFile2_Click(object sender, EventArgs e)
    {
        DeleteBillofEntry2();
    }
    protected void lnk_DeleteFile3_Click(object sender, EventArgs e)
    {
        DeleteBillofEntry3();
    }
    protected void lnk_DeleteFile4_Click(object sender, EventArgs e)
    {
        DeleteBillofEntry4();
    }
    protected void lnk_DeleteFile5_Click(object sender, EventArgs e)
    {
        DeleteBillofEntry5();
    }

    void DeleteBillofEntry1()
    {
        hypDoc1.Visible = false;
        FUPLD_Doc1.Visible = true;
        revd1.Visible = true;
        btn_Upload1.Visible = true;
        lnk_DeleteFile1.Visible = false;
        Session["HSDoc1"] = "";
    }

    void DeleteBillofEntry2()
    {


        hypDoc2.Visible = false;
        FUPLD_Doc2.Visible = true;
        revd2.Visible = true;
        btn_Upload2.Visible = true;
        lnk_DeleteFile2.Visible = false;
        Session["HSDoc2"] = "";
    }

    void DeleteBillofEntry3()
    {


        hypDoc3.Visible = false;
        FUPLD_Doc3.Visible = true;
        revd3.Visible = true;
        btn_Upload3.Visible = true;
        lnk_DeleteFile3.Visible = false;
        Session["HSDoc3"] = "";
    }

    void DeleteBillofEntry4()
    {


        hypDoc4.Visible = false;
        FUPLD_Doc4.Visible = true;
        revd4.Visible = true;
        btn_Upload4.Visible = true;
        lnk_DeleteFile4.Visible = false;
        Session["HSDoc4"] = "";
    }

    void DeleteBillofEntry5()
    {


        hypDoc5.Visible = false;
        FUPLD_Doc5.Visible = true;
        revd5.Visible = true;
        btn_Upload5.Visible = true;
        lnk_DeleteFile5.Visible = false;
        Session["HSDoc5"] = "";
    }
    protected void Btn_Cancel_Click(object sender, EventArgs e)
    {
        //Response.Redirect("../CHA/ChaHome.aspx");
        //Response.Redirect("../CHA/NewApplication.aspx");

        if (Convert.ToString(Session["USERTYPE"]) == "CHA")
        {
            Response.Redirect("../CHA/DraftApplications.aspx");
        }
        else
        {
            Response.Redirect("../Importer/DraftApplications.aspx");
        }



    }

    protected void Btn_Cont_Click(object sender, EventArgs e)
    {
        if (Convert.ToString(Session["USERTYPE"]) == "CHA")
        {
            Response.Redirect("../CHA/DraftApplications.aspx");
        }
        else
        {
            Response.Redirect("../Importer/DraftApplications.aspx");
        }
    }
}
