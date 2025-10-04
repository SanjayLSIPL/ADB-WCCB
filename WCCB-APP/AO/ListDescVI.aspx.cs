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
using FSSAI_ImportLogin;
using InspectionOfficer;

public partial class AO_ListDescVI : System.Web.UI.Page
{
    static int dir;
    string ConID = "", SCountry = "", Importer = "", InspName = "";
    string PortID;
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        PortID = Session["PortID"].ToString();
        if (!IsPostBack)
        {
            BindDescripencyDetai();
            dir = 1;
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

    void BindDescripencyDetai()
    {
        /// <summary>
        /// Purpose                     : To Bind the List Of Application(s) For Which Discrepancies Were Reported By Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// </summary>

        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            Sflag = true;
            //string PortID = Session["PortID"].ToString();
            CompositeDataTypes1 objProp = new CompositeDataTypes1();
            objProp.PortId = PortID; //Session["PortID"].ToString();

            client.Open();
            DataSet ds = client.BindDescripencyDetai(objProp);
            client.Close();
            GV_Descdetail.DataSource = ds.Tables[0];
            GV_Descdetail.DataBind();

            drpSrchSourceCountry.DataSource = ds.Tables[1];
            drpSrchSourceCountry.DataTextField = "CNAME";
            drpSrchSourceCountry.DataValueField = "CCODE";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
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

    protected void GV_Descdetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_Descdetail.PageIndex = e.NewPageIndex;

        if (Sflag == true)
        {
            BindDescripencyDetai();
        }
        else
        {
            Search();
        }
    }

    protected void lnk_ViewApp_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnCID = (HiddenField)row.FindControl("hdnAppIDL");
        Session["CID_A"] = hdnCID.Value.ToString();
        Response.Redirect("ViewDescVI.aspx");
    }


    protected void GV_Descdetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            BindDescripencyDetai();
        }
        else
        {
            Search();
        }

        DataTable ds = (DataTable)GV_Descdetail.DataSource;
        DataTable dtSortTable = ds;

        if (dtSortTable != null)
        {
            if (dir == 1)
            {
                e.SortDirection = SortDirection.Ascending;
            }
            else
            {
                e.SortDirection = SortDirection.Descending;
            }

            DataView dvSortedView = new DataView(dtSortTable);
            dvSortedView.Sort = e.SortExpression + " " + getSortDirectionString(e.SortDirection);

            GV_Descdetail.DataSource = dvSortedView;
            GV_Descdetail.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }
    private string getSortDirectionString(SortDirection sortDireciton)
    {
        string newSortDirection = String.Empty;
        if (sortDireciton == SortDirection.Ascending)
        {
            newSortDirection = "ASC";
            dir = 2;
        }
        else
        {
            newSortDirection = "DESC";
            dir = 1;
        }
        return newSortDirection;
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }

    void Search()
    {
        /// <summary>
        /// Purpose                     : To Bind the List Of Application(s) For Which Discrepancies Were Reported By Inspector(After search).
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// </summary>
        InspectionOfficerClient client = new InspectionOfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        CompositeDataTypes1 objProp = new CompositeDataTypes1();

        DataSet ds = new DataSet();
        if (txtConsignmentID.Text == "ICA20110600XXXXXX" || txtConsignmentID.Text == "")
        {
            ConID = "";
        }
        else
        {
            ConID = txtConsignmentID.Text;
        }
        if (drpSrchSourceCountry.SelectedIndex.ToString() == "0")
        {
            SCountry = "";
        }
        else
        {
            SCountry = drpSrchSourceCountry.SelectedValue.ToString();
        }
        if (txtImporter.Text == "Company Name" || txtImporter.Text == "")
        {
            Importer = "";
        }
        else
        {
            Importer = txtImporter.Text;
        }
        if (txtInspName.Text == "CFS Location" || txtInspName.Text == "")
        {
            InspName = "";
        }
        else
        {
            InspName = txtInspName.Text;
        }
        objProp.ConsignmentID = ConID.Trim();
        objProp.Country = SCountry;
        objProp.InspOfficerName = InspName.Trim();
        objProp.ImporterName = Importer.Trim();
        //objProp.PortID = PortID;
        objProp.PortId = PortID;

        try
        {
            Sflag = false;
            ds = client.BindDescripencyDetaiLSearch(objProp);
            GV_Descdetail.DataSource = ds.Tables[0];
            GV_Descdetail.DataBind();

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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindDescripencyDetai();
        Reset();
    }
    void Reset()
    {
        /// <summary>
        /// Purpose                     : This function used to Reset all search control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// </summary>
        txtConsignmentID.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        txtImporter.Text = "";
        txtInspName.Text = "";
    }
}
