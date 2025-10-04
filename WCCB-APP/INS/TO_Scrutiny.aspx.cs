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
using InspectionOfficer;
using FSSAI_ImportLogin;
using System.IO;
using FSSAI_ImportLogin;
using FSSAI_Officer;
public partial class INS_TO_Scrutiny : System.Web.UI.Page
{
    static int dir;
    string consignmentID = "", SourceC = "", FromDate = "", Todate = "", BOES = "", IECODES = "", BOEFdate = "", BOEToDate = "";
    bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "INS")
        {
            Response.Redirect("~/error.htm");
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
            BindPageData();
            dir = 1;
        }
       
    }
    void BindPageData()
    {
        /// <summary>
        /// Purpose                     : To Bind Application For Scrutiny which is assign to Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Mar 2015
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        InspectionOfficerClient client = new InspectionOfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {

            client.Open();
            DataSet ds = client.BindApplicationForScrutiny(Session["InspOfficerID"].ToString());
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewState["Details1"] = ds.Tables[1];
                grd_AllNew.DataSource = ds.Tables[0];
                grd_AllNew.DataBind();
            }
            else
            {
                grd_AllNew.DataSource = null;
                grd_AllNew.DataBind();
            }
         
        }
        catch (Exception Ex)
        {
            
            //Fieldset2.Visible = false;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Session["InspOfficerID"].ToString()+ Ex.Message, ssn);
            LGN.Close();

        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    protected void grd_AllNew_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Image img = (Image)e.Row.FindControl("img_Cnt");
            string path = img.ImageUrl.ToString();
            if (!(File.Exists(Server.MapPath(path))))
            {
                img.ImageUrl = "../Country/22.gif";
            }

            GridView Products = (GridView)e.Row.FindControl("grd_Products");
            HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");

            string expression = "ConsignmentID = '" + hdnCID.Value + "'";
            DataRow[] foundrows;
            DataTable dtDet = (DataTable)ViewState["Details1"];
            foundrows = dtDet.Select(expression);
            DataTable dt = new DataTable();

            DataColumn IMP = new DataColumn("IMP");
            dt.Columns.Add(IMP);

            DataColumn BOE = new DataColumn("BOE");
            dt.Columns.Add(BOE);

            DataColumn BOED = new DataColumn("BOED");
            dt.Columns.Add(BOED);

            DataColumn PRD = new DataColumn("PRD");
            dt.Columns.Add(PRD);

            DataColumn HS = new DataColumn("HS");
            dt.Columns.Add(HS);


            DataColumn ITM = new DataColumn("ITM");
            dt.Columns.Add(ITM);

            DataColumn CNTR = new DataColumn("CNTR");
            dt.Columns.Add(CNTR);


            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["ITM"].ToString(), foundrows[i]["CNTR"].ToString());
            }

            Products.DataSource = dt;
            Products.DataBind();
        }
    }
   
    protected void lnk_Process_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow Row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdn = (HiddenField)Row.FindControl("hdnAppIDL");
        //created by nandan rai(28/07/2015) 
        HiddenField Hdncutomeflag = (HiddenField)Row.FindControl("Hdncutomeflag");
        HiddenField HdnPortID = (HiddenField)Row.FindControl("HdnPortID");
        HiddenField HdnCFSLocation = (HiddenField)Row.FindControl("HdnCFSLocation");
        Label Labl_PADR = (Label)Row.FindControl("Labl_PADR"); //-Added By Nandan Rai date 22/01/2016 for show PADR or NON PADR
        // end nandan rai
        Session["CID_A"] = hdn.Value;
        //created by nandan rai(28/07/2015)
        Session["cutomeflag"] = Hdncutomeflag.Value;
        Session["PortID"] = HdnPortID.Value;
        Session["CFSLocation"] = HdnCFSLocation.Value;
        // end nandan rai
       //-Added By Nandan Rai date 16/01/2016 for show PADR or NON PADR
        Session["TOPADR"] = Labl_PADR.Text;
        // End Nandan Rai
        Response.Redirect("ToScrutinyApp.aspx");

    }
  protected void grd_AllNew_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllNew.PageIndex = e.NewPageIndex;
        if (Sflag)
        {
           Search();
        }
        else
        {
            BindPageData();
        }
    }

   

    protected void btnSearch_Click(object sender, EventArgs e)
    {

        Search();
    }

    void Search()
    {
        /// <summary>
        /// Purpose                     : To Search the  Application For Scrutiny which is assign to Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Mar 2015
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
       try
        {
            client.Open();
            DataSet ds = client.BindApplicationForScrutinySearch(txtSrchAppID.Text.Trim(), txtBOES.Text.Trim(), Session["InspOfficerID"].ToString());
            client.Close();

            Sflag = true;
            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewState["Details1"] = ds.Tables[1];
                grd_AllNew.DataSource = ds.Tables[0];
                grd_AllNew.DataBind();
            }
            else
            {
                grd_AllNew.DataSource = null;
                grd_AllNew.DataBind();
            }
              
        }
        catch (Exception Ex)
        {
           
            //Fieldset2.Visible = false;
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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindPageData();
        ResetSearch();
    }

    void ResetSearch()
    {
        txtSrchAppID.Text = "";
        
        txtBOES.Text = "";
       
    }
  

   


  


}