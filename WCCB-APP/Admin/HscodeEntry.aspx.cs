using System;
using System.Data;
using System.Collections.Generic;
using AdminReport;
using FSSAI_ImportLogin;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Admin_HscodeEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "ADM")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            tabButton.Visible = false;
            tabCountry.Visible = false;
            tabFoodCat.Visible = false;

        }
    }

    private void GetHSCodDetails()
    {
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet Ds = null;
        try
        {
            ReportProp myProp = new ReportProp();
            myProp.QType = "1";
            myProp.Hscode = txtHSCode.Text.Trim();
            Client.Open();
            Ds = Client.GetHSCodeDetails(myProp);
            Client.Close();
            if (Ds.Tables[0].Rows.Count > 0)
            {
                lblHSCodeDesc.Text = txtHSCode.Text + " (" + Ds.Tables[0].Rows[0]["Description"].ToString() + " )";
                tabHSCodeDesc.Visible = true;
                tabFoodCat.Visible = true;
                tabButton.Visible = true;
                Session["HSCode"] = txtHSCode.Text.Trim();

            }
            else
            {
                lblHSCodeDesc.Text = txtHSCode.Text + " (" + "HSCode Not Available Please Enter Correct HSCode" + " )";
                tabButton.Visible = false;
                tabCountry.Visible = false;
                tabFoodCat.Visible = false;
                tabHSCodeDesc.Visible = true;
                //tabHSCodeDesc.Visible = false;
            }
            txtHSCode.Text = "";
            if (Ds.Tables[1].Rows.Count > 0)
            {
                Session["CountryDetails"] = Ds.Tables[1];
            }
            if (Ds.Tables[2].Rows.Count > 0)
            {
                Session["CountryCode"] = Ds.Tables[2];
            }
            else
            {
                Session["CountryCode"] = null;
                
            }
            if (Ds.Tables[3].Rows.Count > 0)
            {
                Session["HSCodeHistory"] = Ds.Tables[3];
                GVDetails.DataSource = Ds.Tables[3];
                GVDetails.DataBind();
                tabHSCodeHistory.Visible = true;
            }
            else
            {
                tabHSCodeHistory.Visible = false;
                GVDetails.DataSource = null;
                GVDetails.DataBind();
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetHSCodDetails();
        radList.SelectedIndex = 0;
        tabCountry.Visible = false;
        //tabButton.Visible = false;      
        //tabFoodCat.Visible = false;
    }
    protected void radList_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (radList.SelectedItem.Value == "1")
        {
            tabCountry.Visible = false;
        }
        else if (radList.SelectedItem.Value == "2" || radList.SelectedItem.Value == "3")
        {
            tabCountry.Visible = true;
            DataTable dtCountry = null;
            if (Session["CountryDetails"] != null)
            {
                dtCountry = (DataTable)Session["CountryDetails"];
            }

            if (Session["CountryCode"] != null)
            {
                DataTable dtCntryCode = (DataTable)Session["CountryCode"];
                //var searchCountry= from country in dtCountry.AsEnumerable()
                //               join cntCode in dtCntryCode.AsEnumerable()
                //               on country.Field<string>("")equals cntCode.Field<string>("")
                //               where country.Field<int>("") = 10
                //               select country.Field<int>("")
                listCountry.DataSource = dtCountry;
                listCountry.DataTextField = "Country_Name";
                listCountry.DataValueField = "Country_Code";
                listCountry.DataBind();
                if (dtCntryCode.Rows.Count > 0)
                {
                    for (int i = 0; i < dtCntryCode.Rows.Count; i++)
                    {
                        //string val=;
                        for (int j = 0; i < listCountry.Items.Count; j++)
                        {
                            if (listCountry.Items[j].Value == dtCntryCode.Rows[i]["Food_Country_Origin"].ToString())
                            {
                                listCountry.Items[j].Enabled = false;
                                break;
                            }
                        }

                    }


                }

            }
            else
            {

                listCountry.DataSource = dtCountry;
                listCountry.DataTextField = "Country_Name";
                listCountry.DataValueField = "Country_Code";
                listCountry.DataBind();

            }



        }

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        AdminReportClient Client = new AdminReportClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            if (Page.IsValid)
            {
                ReportProp myProp = new ReportProp();
                if (Session["HSCode"] != null)
                {
                    myProp.Hscode = Session["HSCode"].ToString();

                }
                if (radList.SelectedItem.Value != "1")
                {
                    List<string> CountryList = new List<string>();
                    
                    foreach (ListItem cntryName in listCountry.Items)
                    {
                        if (cntryName.Selected == true)
                        {
                            CountryList.Add(cntryName.Value);                           
                        }
                    }
                    myProp.CountryName = CountryList.ToArray();
                }

                myProp.Food_Category = FoodCategoryType(radList.SelectedItem.Value);
                myProp.QType = "2";
                Client.Open();
                int rtnVal = Client.SaveFoodCategory(myProp);
                Client.Close();
                if (rtnVal == 2)
                {
                    //ScriptManager.RegisterStartupScript(this.GetType(), "alert", "alert('HSCODE Saved Successfully');", true);
                    ScriptManager.RegisterStartupScript(updtPnlHSCode, updtPnlHSCode.GetType(), "alert", "alert('HSCODE Saved Successfully');", true);
                    tabButton.Visible = false;
                    tabCountry.Visible = false;
                    tabFoodCat.Visible = false;
                    tabHSCodeDesc.Visible = false;
                    tabHSCodeHistory.Visible = false;
                   

                }
                else if (rtnVal == 3)
                {
                    ScriptManager.RegisterStartupScript(updtPnlHSCode, updtPnlHSCode.GetType(), "alert", "alert('HSCODE Already Exist with Risk food Category');", true);
                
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }

    }

    private string FoodCategoryType(string val)
    {
        switch (val)
        {
            case "1":
                return "R";
                break;
            case "2":
                return "S";
                break;
            case "3":
                return "C";
                break;
            default:
                return "N";
                break;
        }

    }

    protected void GVDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVDetails.PageIndex = e.NewPageIndex;
        if (Session["HSCodeHistory"] != null)
        {
            DataTable dtHSCodeHistory = (DataTable)Session["HSCodeHistory"];
            GVDetails.DataSource = dtHSCodeHistory;
            GVDetails.DataBind();

        }
       
    }
    protected void GVDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnActiveFlag = (HiddenField)e.Row.FindControl("hdnFlag");
            Label lblStatus = (Label)e.Row.FindControl("lblStatus");
            if (hdnActiveFlag.Value == "Y")
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                //linkAck.Text = "Click to  DeActive";
            }
            else
            {
               // linkAck.Text = "Click to  Active";
            }
        }
    }
}
