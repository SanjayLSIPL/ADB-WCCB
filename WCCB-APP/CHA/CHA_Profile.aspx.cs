using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CHA;
using System.IO;
using FSSAI_ImportLogin;
using System.Configuration;

public partial class CHA_Module_CHA_Profile : System.Web.UI.Page
{

    string ErrMsg = "";
    string LicenseNo;

    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["LicenseNo"] != null)
        {
            LicenseNo = Session["LicenseNo"].ToString();
        }

        if (!Page.IsPostBack)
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
            BindCHAProfile();
        }
        
    }
    /// <summary>
    /// Purpose                     : This function is used to get License Detail of CHA Profile.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>

    private void BindCHAProfile()
    {
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet dsCHA = new DataSet();
        //string LicenseNo= Session["LicenseNo"].ToString();
        try
        {
            client.Open();
            dsCHA = client.BindCHAProfile(LicenseNo);
            client.Close();

            if (dsCHA.Tables.Count > 0)
            {
                if (dsCHA.Tables[0].Rows.Count > 0)
                {
                    lblDGFTLicences.Text = dsCHA.Tables[0].Rows[0][0].ToString();
                    lblIssue.Text = dsCHA.Tables[0].Rows[0][1].ToString();
                    lblValid.Text = dsCHA.Tables[0].Rows[0][2].ToString();
                    lblLocation.Text = dsCHA.Tables[0].Rows[0][3].ToString();
                }
                else
                {
                    lblDGFTLicences.Text = "-N/A-";
                    lblIssue.Text = "-N/A-";
                    lblValid.Text = "-N/A-";
                    lblLocation.Text = "-N/A-";
                }

                if (dsCHA.Tables[1].Rows.Count > 0)
                {
                    //lblCHAName.Text = dsCHA.Tables[1].Rows[0][0].ToString();
                    lblCompanyName.Text = dsCHA.Tables[1].Rows[0][1].ToString();
                    lblAddress.Text = dsCHA.Tables[1].Rows[0][2].ToString();
                    lblCity.Text = dsCHA.Tables[1].Rows[0][3].ToString();
                    lblState.Text = dsCHA.Tables[1].Rows[0][4].ToString();
                    lblPin.Text = dsCHA.Tables[1].Rows[0][5].ToString();
                    lblEmail.Text = dsCHA.Tables[1].Rows[0][6].ToString();
                    lblPanCard.Text = dsCHA.Tables[1].Rows[0][10].ToString();
                    lblVat.Text = dsCHA.Tables[1].Rows[0][8].ToString();
                    lblCST.Text = dsCHA.Tables[1].Rows[0][9].ToString();

                    if (dsCHA.Tables[1].Rows[0][11].ToString() == "-N/A-")
                    {
                        BtnAttached.Visible = true;
                        FlpChaLicences.Visible = true;
                        HypView.Visible = false;
                    }
                    else
                    {
                        BtnAttached.Visible = false;
                        FlpChaLicences.Visible = false;
                        HypView.Visible = true;

                        //by vaseem on 23-12-2013
                        HypView.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + dsCHA.Tables[1].Rows[0]["LicCopy"].ToString();
                        // HypView.NavigateUrl = "../writereaddata/" + dsCHA.Tables[1].Rows[0]["LicCopy"].ToString();
                        //End
                     }

                    if (dsCHA.Tables[1].Rows[0][12].ToString() == "-N/A-")
                    {
                        BtnAttachedID.Visible = true;
                        FlpIDProof.Visible = true;

                        hypViewID.Visible = false;
                    }
                    else
                    {
                        BtnAttachedID.Visible = false;
                        FlpIDProof.Visible = false;

                        hypViewID.Visible = true;
                        //by jitendra on 14-08-2014
                        hypViewID.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + dsCHA.Tables[1].Rows[0]["PhotoID"].ToString();
                        // HypView.NavigateUrl = "../writereaddata/" +dsCHA.Tables[1].Rows[0]["PhotoID"].ToString();
                        //End
                    }

                }
                else
                {
                    //lblCHAName.Text = "-N/A-";
                    lblCompanyName.Text = "-N/A-";
                    lblAddress.Text = "-N/A-";
                    lblCity.Text = "-N/A-";
                    lblState.Text = "-N/A-";
                    lblPin.Text = "-N/A-";
                    lblEmail.Text = "-N/A-";
                    lblPanCard.Text = "-N/A-";
                    lblVat.Text = "-N/A-";
                    lblCST.Text = "-N/A-";
                }


                GV_CHAAuthPerson.DataSource = dsCHA.Tables[2];
                GV_CHAAuthPerson.Visible = true;
                GV_CHAAuthPerson.DataBind();
                lblCHAAuthorized.Visible = false;

                GV_ImportersDetalsOFCHA.DataSource = dsCHA.Tables[3];
                GV_ImportersDetalsOFCHA.Visible = true;
                GV_ImportersDetalsOFCHA.DataBind();
                lblCHAImporter.Visible = false;

                GV_CHADetails.DataSource = dsCHA.Tables[4];
                GV_CHADetails.Visible = true;
                GV_CHADetails.DataBind();
                lblCHADetails.Visible = false;

            }
            else
            {
                lblDGFTLicences.Text = "-N/A-";
                lblIssue.Text = "-N/A-";
                lblValid.Text = "-N/A-";
                lblLocation.Text = "-N/A-";

                //lblCHAName.Text = "-N/A-";
                lblCompanyName.Text = "-N/A-";
                lblAddress.Text = "-N/A-";
                lblCity.Text = "-N/A-";
                lblState.Text = "-N/A-";
                lblPin.Text = "-N/A-";
                lblEmail.Text = "-N/A-";
                lblPanCard.Text = "-N/A-";
                lblVat.Text = "-N/A-";
                lblCST.Text = "-N/A-";
                lblCHAAuthorized.Visible = true;
                lblCHAAuthorized.Text = "No Authorized Person for this Custom House Agent(CHA)";
                lblCHADetails.Visible = true;
                lblCHADetails.Text = "No Import Details For this Custom House Agent (CHA)";
                lblCHAImporter.Visible = true;
                lblCHAImporter.Text = "There No Importer(s) For this Coustom House Agent(CHA)";
       
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            dsCHA.Dispose();
            dsCHA = null;
        }
    }

    protected void BtnHome_Click(object sender, EventArgs e)
    {
        Response.Redirect("ChaHome.aspx");
    }
    /// <summary>
    /// Purpose                     : To get the incremented ID of last document and to Upload the CHA License.
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>
    protected void BtnAttached_Click(object sender, EventArgs e)
    {
        if ((FlpChaLicences.PostedFile.FileName == ""))
        {

        }
        else
        {
            CHAClient client = new CHAClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            try
            {
                client.Open();

                string doc_ID = client.Get_DocumentID();
                client.Close();
                string path = Server.MapPath("../writereaddata");
                string fileName = doc_ID + Path.GetFileName(FlpChaLicences.PostedFile.FileName);
                string FilePath = path + "\\" + fileName;

                //By vaseem on 23-12-2013
                clsFileUpload.CHA_Doc_Save(FlpChaLicences, fileName);
                //FlpChaLicences.PostedFile.SaveAs(path + "\\" + fileName);
                //end

                //by vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                //string myDocURL = "../writereaddata/" + fileName;
                //End


                HypView.Visible = true;
                HypView.Attributes.Add("href", "javascript:void(0);");
                HypView.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                FlpChaLicences.Visible = false;
                revd.Visible = false;
                BtnAttached.Visible = false;
                client = new CHAClient();
                client.Open();

                //client.Update_CHA_License(fileName, Session["LicenseNo"].ToString());
                client.Update_CHA_License(fileName, LicenseNo);

                client.Close();
            }
            catch (Exception Ex)
            {
                string PageName = System.IO.Path.GetFileName(Request.Path);
                string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
                string ssn = Session["USERTYPE"].ToString();
                string MassageST = Ex.Message + " On " + Ex.StackTrace;
                LGN.Open();
                int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
                LGN.Close();
            }

            finally
            {
                CF.WCFProxyHandlingContracts(ref client);
                CF.WCFProxyHandlingContracts(ref LGN);
            }
        }
    }
    /// <summary>
    /// Purpose                     : To get the incremented ID of last document and to Upload the Photo ID
    /// Created by                  : FICS Development Team
    /// Created on                  : Feb 2011
    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
    /// Modification History        : Comments Added by Bhanu on 27-08-2012
    /// </summary>
    protected void BtnAttachedID_Click(object sender, EventArgs e)
    {
        LicenseNo = Session["LicenseNo"].ToString();
        if ((FlpIDProof.PostedFile.FileName == ""))
        {

        }
        else
        {
            CHAClient client = new CHAClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            try
            {
                client.Open();

                string doc_ID = client.Get_DocumentID();
                client.Close();
                string path = Server.MapPath("../writereaddata");
                string fileName = doc_ID + Path.GetFileName(FlpIDProof.PostedFile.FileName);
                string FilePath = path + "\\" + fileName;

                //By vaseem on 23-12-2013
                clsFileUpload.CHA_Doc_Save(FlpIDProof, fileName);
                //FlpIDProof.PostedFile.SaveAs(path + "\\" + fileName);
                //end
                
                //by vaseem on 23-12-2013
                string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;
                //string myDocURL = "../writereaddata/" + fileName;
                //End
                hypViewID.Visible = true;
                hypViewID.Attributes.Add("href", "javascript:void(0);");
                hypViewID.Attributes.Add("onclick", "javascript:OpenWindowBig('" + myDocURL + "', 'Document')");
                FlpIDProof.Visible = false;
                revd55.Visible = false;
                BtnAttachedID.Visible = false;
                client = new CHAClient();
                client.Open();
                client.Update_CHA_PhotoID(fileName, LicenseNo);
                client.Close();
            }
            catch (Exception Ex)
            {
                string PageName = System.IO.Path.GetFileName(Request.Path);
                string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
                string ssn = Session["USERTYPE"].ToString();
                string MassageST = Ex.Message + " On " + Ex.StackTrace;
                LGN.Open();
                int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
                LGN.Close();
            }

            finally
            {
                CF.WCFProxyHandlingContracts(ref client);
                CF.WCFProxyHandlingContracts(ref LGN);
            }

        }
    }
    protected void GV_CHADetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_CHADetails.PageIndex = e.NewPageIndex;
        BindCHAProfile();
    }
    protected void lnk_NewApplication_Click(object sender, EventArgs e)
    {
        Session["AlertVisible"] = "N";
        Response.Redirect("CHALicenseRenewal.aspx");
    }
}
