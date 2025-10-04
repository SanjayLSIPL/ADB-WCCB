using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CHA;
using FSSAI_ImportLogin;
using System.IO;

public partial class CHA_KachaBOE_AppList : System.Web.UI.Page
{
    string LicenseNo;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] != null && Session["USERTYPE"] != null)
        {
            if (Session["USERTYPE"].ToString() == "CHA" || Session["USERTYPE"].ToString() == "IMP")
            {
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
                    bindApplication();
                }
                
            }
            else
            {
                Response.Redirect("~/error.htm");
            }
        }
        else
        {
            Response.Redirect("~/error.htm");
        }
    }

    /// <summary>
    /// Purpose : Bind application for Clarifation.
    /// Created by : FICS Development Team.
    /// Created on : Feb 2011
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    void bindApplication()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            string str = Convert.ToString(Session["LicenseNo"]);
            client.Open();
            ds = client.BindListToUpdateKBE(str);
            client.Close();

            Session["Details1"] = ds.Tables[1];
            grd_AllNew.DataSource = ds.Tables[0];
            grd_AllNew.DataBind();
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
            ds.Dispose();
            ds = null;
        }
    }
    /// <summary>
    /// Purpose :               : To Bind the grid with added dtattable column.
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 27-08-2012.
    /// </summary>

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
            DataTable dtDet = (DataTable)Session["Details1"];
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

    /// <summary>
    /// Purpose :               : To process for clarification..
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 27-08-2012.
    /// </summary>

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow Row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdn = (HiddenField)Row.FindControl("hdnAppIDL");
            Session["CID_A"] = hdn.Value;
            Response.Redirect("Update_KachaBOE.aspx");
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
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void grd_AllNew_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllNew.PageIndex = e.NewPageIndex;
        bindApplication();
    }
}
