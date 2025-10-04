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
using CHA;

public partial class CHA_DocumentList : System.Web.UI.Page
{
    int docId = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        docId = Convert.ToInt32(Request.QueryString["id"]);
        if (!IsPostBack)
        {

            BindListofDocument();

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

    private void BindListofDocument()
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        ImporterDataTypes myProp = new ImporterDataTypes();
        myProp.UserID = Session["USERID"].ToString();
        myProp.DocId = docId;
        myProp.QType = "6";
        GetRefNo();
        myProp.ConRefNo = hdnRefNo.Value;
        client.Open();
        DataSet ds = client.GetDocumentDetailsbyDocId(myProp);
        client.Close();
        if (ds.Tables[0].Rows.Count > 0)
        {

            gridListofDoc.DataSource = ds.Tables[0];
            gridListofDoc.DataBind();

        }




    }


    protected void linkAttach_Click(object sender, EventArgs e)
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        LinkButton linkBtn = (LinkButton)sender;
        HiddenField hdnDocNm = (HiddenField)linkBtn.FindControl("hdnDocNm");
        HiddenField hdnDocFile = (HiddenField)linkBtn.FindControl("hdnDocFile");
        ImporterDataTypes impObj = new ImporterDataTypes();
        impObj.DocId = docId;
        impObj.DocName = hdnDocNm.Value;
        impObj.DocFile = hdnDocFile.Value;
        impObj.IECODE = Session["IECODE"].ToString();
        impObj.UploadedBy = Session["USERID"].ToString();
        impObj.QType = "1";
        GetRefNo();
        impObj.ConRefNo = hdnRefNo.Value;
        try
        {
            client.Open();
            int outVal = client.InsertComDocument(impObj);
            client.Close();
            if (outVal == 1)
            {
                BindListofDocument();
                //string newwin = "window.close();window.opener.__doPostBack('ChildWindowPostBack', '');";
                //ClientScript.RegisterStartupScript(this.GetType(), "ReloadWin", newwin, true);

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

        //GetRefNo();

        // ClientScript.RegisterClientScriptBlock(GetType(), "sas", "<script> alert('Document Attached Successfully');</script>", true);
        // Response.Redirect("DocumentDetails.aspx", false);


    }

    protected void linkRemove_Click(object sender, EventArgs e)
    {

        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        LinkButton linkBtn = (LinkButton)sender;
        HiddenField hdnDocNm = (HiddenField)linkBtn.FindControl("hdnDocNm");
        HiddenField hdnDocFile = (HiddenField)linkBtn.FindControl("hdnDocFile");
        ImporterDataTypes myProp = new ImporterDataTypes();
        myProp.DocId = docId;
        myProp.DocName = hdnDocNm.Value;
        myProp.DocFile = hdnDocFile.Value;
       // myProp.IECODE = Session["IECODE"].ToString();
        myProp.UploadedBy = Session["USERID"].ToString();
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
                BindListofDocument();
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

    protected void gridListofDoc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnUploadedDoc = (HiddenField)e.Row.FindControl("hdnUploadedDoc");
            LinkButton linkAttach = (LinkButton)e.Row.FindControl("linkAttach");
            LinkButton linkRemove = (LinkButton)e.Row.FindControl("linkRemove");
            Label lblCheck = (Label)e.Row.FindControl("lblCheck");
            if (hdnUploadedDoc.Value != "")
            {
                 linkAttach.Visible = false;
                linkRemove.Visible = true;
             }

        }
    }

}
