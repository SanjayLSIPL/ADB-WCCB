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
public partial class AO_PrintSampleID : System.Web.UI.Page
{
    Table tbl; 
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
            {
                Response.Redirect("~/error.htm");
            }
            string S = Request.QueryString["Sender"].ToString();
            if (S == "G")
            {
                BindSampleGenrated1();
            }
            else
            {
                BindSampleGenrated();
            }
      
    }

    void BindSampleGenrated()
    {
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();


        try
        {
            Client.Open();
            DataSet ds = Client.BindSampleGeneratedInForm(Session["AOID"].ToString(), Session["CID_A"].ToString(), Session["ITEM"].ToString());
            dtl_SampleSlipFormat.DataSource = ds.Tables[0];
            dtl_SampleSlipFormat.DataBind();
           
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
    void BindSampleGenrated1()
    {
        FSSAI_OfficerClient Client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();


        try
        {
            Client.Open();
            DataSet ds = Client.BindSampleGeneratedInForm1(Session["AOID"].ToString(), Session["CID_P"].ToString());
            dtl_SampleSlipFormat.DataSource = ds.Tables[0];
            dtl_SampleSlipFormat.DataBind();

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
    protected void dtl_SampleSlipFormat_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

            //Label lbl_SampleR = (Label)e.Item.FindControl("lbl_SampleR");
            HiddenField hdn = (HiddenField)e.Item.FindControl("hdnSam");
            HiddenField hdn1 = (HiddenField)e.Item.FindControl("hdnSam1");
            Label lbl = (Label)e.Item.FindControl("lbl");
            Label lbl1 = (Label)e.Item.FindControl("lbl1");
            Image img = (Image)e.Item.FindControl("img");
            Image img1 = (Image)e.Item.FindControl("img1");
            if (hdn.Value.ToString().Contains("[R]"))
            {
                lbl.Visible = true;
                img.Visible = true;
               
            }
            if (hdn1.Value.ToString().Contains("[R]"))
            {
                lbl1.Visible = true;
                img1.Visible = true;
            }

        }
    }
}
