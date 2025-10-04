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
using System.IO;

public partial class HorizontalMenu : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindMenuHorizontal();
        }
    }

    void BindMenuHorizontal()
    {
        FSSAI_ImportLoginClient Menuclient = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {

            Menuclient.Open();

            DataSet ds = new DataSet();
            ds = Menuclient.GetUserMenu(Session["USERTYPE"].ToString());
            Menuclient.Close();

            //string path = HttpContext.Current.Request.Url.AbsolutePath;
            //string[] PageUrl = path.Split('/');
            //int aaa = PageUrl.Length;
            //string b = PageUrl[aaa - 1];
            //string expression = "MenuURL = '" + b + "'";
            //string PgName = string.Empty;
            //DataRow [] rows = ds.Tables[0].Select(expression);
            //PgName = rows[0]["HD"].ToString();

            Session["PageHeader"] = ""; //PgName;  

            DataTable dtMenuMaster = new DataTable();
            dtMenuMaster = ds.Tables[0];

            DataView dv = dtMenuMaster.DefaultView;
            string[] ColumnforDistinct = new string[] { "MenuID", "MenuName", "MenuURL" };

            DataTable ParentMenu = new DataTable();
            ParentMenu = dv.ToTable(true, ColumnforDistinct);

            DataTable tempdt = dtMenuMaster;
            tempdt.TableName = "Childs";
            ds.Tables.Remove(dtMenuMaster);

            DataSet dss = new DataSet();
            dss.Tables.Add(ParentMenu);
            dss.Tables[0].TableName = "Parent";

            dss.Tables.Add(tempdt);


            dss.Relations.Add("PCRelation", dss.Tables[0].Columns["MenuID"], dss.Tables[1].Columns["MenuID"]);


            td_menu.InnerHtml += "<ul id=\"nav\">";
            foreach (DataRow masterRow in dss.Tables[0].Rows)
            {
                td_menu.InnerHtml += "<li><a href=\"" + masterRow["MenuUrl"].ToString() + "\">" + masterRow["MenuName"].ToString() + "</a>";
                int a = 1;
                foreach (DataRow childRow in masterRow.GetChildRows("PCRelation"))
                {
                    if (childRow["SubMenuName"].ToString().Trim() != "" && a == 1)
                    {
                        td_menu.InnerHtml += "<ul>";
                        a++;
                    }
                    if (childRow["SubMenuName"].ToString().Trim() != "")
                    {
                        td_menu.InnerHtml += "<li><a href=\"" + childRow["ApplicationFormName"].ToString() + "\">" + childRow["SubMenuName"].ToString() + "</a></li>";
                    }
                    if (a == 1)
                    {
                        td_menu.InnerHtml += "</li>";
                    }
                }
                if (a > 1)
                {
                    td_menu.InnerHtml += "</ul></li>";
                }
            }
            //td_menu.InnerHtml += "<li><a href=\"" + "../Logout.aspx\">" + "Logout" + "</a></li>";
            //td_menu.InnerHtml += "</ul>";

if (Convert.ToString(Session["USERTYPE"]) == "CST")
                td_menu.Visible = false;

        }
        catch (Exception Ex)
        {
            //    string PageName = System.IO.Path.GetFileName(Request.Path);
            //    string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //    string ssn = Session["USERTYPE"].ToString();
            //    Menuclient.Open();
            //    int a = Menuclient.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //    Menuclient.Close();

        }

        finally
        {

            // CF.WCFProxyHandlingContracts(Menuclient);
        }





    }
}
