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
using FSSAI_Officer;

public partial class UserControl_ConsignmentProducts : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetProducts();
        }
    }
    void GetProducts()
    {
        string CID = Session["CID_A"].ToString();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetProducts(CID);
            client.Close();
            grd_Products.DataSource = ds;
            grd_Products.DataBind();
            // Added By nandan Rai date (04/02/2016) for check PADS or NON-PADS
            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["PADS"].ToString())))
            {
                if(ds.Tables[0].Rows[0]["PADS"].ToString()!="PADS")
                {
                    //grd_Products.Columns[12].Visible=false;
                    //grd_Products.Columns[13].Visible=false;
                    //grd_Products.Columns[14].Visible=false;
                }
                else
                {
                    //grd_Products.Columns[9].Visible = false;
                    //grd_Products.Columns[10].Visible = false;
                }
            }
            //   End Nandan Rai
            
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
    protected void grd_Products_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnprddocfile = (HiddenField)e.Row.FindControl("hdnprdDocfile");
            HyperLink hlnkviewprddoc = (HyperLink)e.Row.FindControl("hlnk_prddocview");

            // Added By nandan Rai date (16/01/2016)
            HiddenField hdnaSpecimen = (HiddenField)e.Row.FindControl("hdnaSpecimen");
            HiddenField hdnaIngredientList = (HiddenField)e.Row.FindControl("hdnaIngredientList");
            HiddenField hdnEndDeclaration = (HiddenField)e.Row.FindControl("hdnEndDeclaration");
            HyperLink hlnk_Specimen = (HyperLink)e.Row.FindControl("hlnk_Specimen");
            HyperLink hlnk_IngredientList = (HyperLink)e.Row.FindControl("hlnk_IngredientList");
            HyperLink hlnk_EndDeclaration = (HyperLink)e.Row.FindControl("hlnk_EndDeclaration");
            if (hdnEndDeclaration != null && hdnEndDeclaration.Value != "")
            {
                hlnk_EndDeclaration.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnEndDeclaration.Value;
            }
            else
            {
                hlnk_EndDeclaration.Text = "N/A";
                hlnk_EndDeclaration.NavigateUrl = "";
            }
            if (hdnaSpecimen != null && hdnaSpecimen.Value != "")
            {
                hlnk_Specimen.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnaSpecimen.Value;
            }
            else
            {
                hlnk_Specimen.Text = "N/A";
                hlnk_Specimen.NavigateUrl = "";
            }
            if (hdnaIngredientList != null && hdnaIngredientList.Value != "")
            {
                hlnk_IngredientList.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnaIngredientList.Value;
            }
            else
            {
                hlnk_IngredientList.Text = "N/A";
                hlnk_IngredientList.NavigateUrl = "";
            }

            // End Nandan Rai 

            if (hdnprddocfile != null && hdnprddocfile.Value != "")
            {
                hlnkviewprddoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnprddocfile.Value;
            }
            else
            {
                hlnkviewprddoc.Text = "N/A";
                hlnkviewprddoc.NavigateUrl = "";
            }
            e.Row.Cells[1].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 24.11.2014
            e.Row.Cells[2].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[3].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[4].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 24.11.2014
            e.Row.Cells[5].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[6].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[7].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 24.11.2014
            e.Row.Cells[8].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[9].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[10].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 24.11.2014
            e.Row.Cells[11].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[12].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[13].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Jitendra as on 24.11.2014
            e.Row.Cells[14].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[15].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[16].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[17].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[18].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[19].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[20].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[21].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[22].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[23].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
            e.Row.Cells[24].Attributes.Add("style", "word-break:break-all;word-wrap:break-word;");// Added By Nandan Rai as on 02/02/2016
        }
    }
}
