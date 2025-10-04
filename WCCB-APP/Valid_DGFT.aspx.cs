using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using System.Xml;
using DALClassLibraryLogicsoft;
using System.Text.RegularExpressions;
using System.Globalization;

public partial class Valid_DGFT : System.Web.UI.Page
{
    string iecode = ""; string impAddress = ""; string impEmail = ""; string impPhone = ""; string impPin = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        BindImporters_WithoutDetails();

    }

    #region IECODE GET DATA NEW Way

    void BindIECodeDATAFromDGFT(string iecode, string importername)
    {
        IecValidation objiec = new IecValidation();
        string MyData = objiec.RequestValidation(iecode, importername.Trim());
        if (MyData.ToString() == "SERVER NOT AVAILABLE")
        {
        }
        else
        {
            FilterAndSave(MyData);

        }




    }

    public void FilterAndSave(string strResHTML)
    {
        IecValidation objie = new IecValidation();
        string strHtmlRemove = RemoveHTML(strResHTML);
        if (strHtmlRemove == "Invalid")
        {
            //RecNo = 0;
        }
        else
        {
            //Extract data from string
            Regex r = new Regex(@"\s+");
            strHtmlRemove = r.Replace(strHtmlRemove, @" ");
            SaveDetailToDB(strHtmlRemove);
            //tblInput.Visible = false;
            //tbldisplay.Visible = true;


        }
    }

    private string RemoveHTML(string strHTML)
    {
        string strOutput = "Invalid";

        try
        {
            int searchIndex = strHTML.IndexOf("Importer Exporter Code");
            int readUpToIndex = strHTML.IndexOf("Directors");
            int charToRead = (readUpToIndex - searchIndex);
            if (searchIndex < 0 || readUpToIndex < 0)
            {
                strOutput = "Invalid";
                //lblMessage.Text = "No Data Available With DGFT For The Given IEC " + txtIECODE.Text;
            }
            else
            {
                strHTML = strHTML.Substring(searchIndex, charToRead).Replace("<BR>", "~").Replace("&","and");

                Regex objregex = new Regex("<(.|\n)+?>");

                strOutput = objregex.Replace(strHTML, " ");
            }
        }
        catch (Exception ex)
        {

        }

        return strOutput;
    }

    public void SaveDetailToDB(string strResult)
    {
        List<string> strDataList = new List<string>();


        try
        {
            int startIndex = 0;
            int endIndex = 0;
            int charToRead = 0;
            string strData = "";


            //Get IEC Code
            startIndex = strResult.IndexOf("IEC");
            endIndex = strResult.IndexOf("IEC Allotment Date");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                //strDataList.Add(null);
                //txtIECODEFinal.Text = "";
            }
            else
            {
                strData = strResult.Substring((startIndex + "IEC :".Length), (charToRead - "IEC :".Length));
                //strDataList.Add(strData);
                iecode = strData.TrimEnd().TrimStart();
                strData = "";
            }

            //IEC Allotment Date

            startIndex = strResult.IndexOf("IEC Allotment Date");
            endIndex = strResult.IndexOf("File Number");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                //strDataList.Add(null);
                //txtIECODEDate.Text = "";
            }
            else
            {
                try
                {
                    strData = strResult.Substring((startIndex + "IEC Allotment Date :".Length), (charToRead - "IEC Allotment Date :".Length));
                    strData = strData.Replace('.', '/');
                    //strDataList.Add(strData);
                    //txtIECODEDate.Text = strData.TrimEnd().TrimStart();
                    strData = "";
                }
                catch (Exception ex)
                {
                    
                }
            }

            //File Number

            startIndex = strResult.IndexOf("File Number");
            endIndex = strResult.IndexOf("File Date");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                //strDataList.Add(null);

            }
            else
            {
                strData = strResult.Substring((startIndex + "File Number :".Length), (charToRead - "File Number :".Length));
                // strDataList.Add(strData);
                strData = "";
            }


            //File Date

            startIndex = strResult.IndexOf("File Date");
            endIndex = strResult.LastIndexOf("IEC :");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                // strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "File Date :".Length), (charToRead - "File Date :".Length));
                strData = strData.Replace('.', '/');
                // strDataList.Add(strData);
                strData = "";
            }


            //Party Name and pin
            startIndex = strResult.IndexOf("Party Name and Address");
            endIndex = strResult.LastIndexOf("Phone No");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                // strDataList.Add(null);
                // strDataList.Add(null);
            }
            else
            {
                strData = strResult.Substring((startIndex + "Party Name and Address :".Length), (charToRead - "Party Name and Address :".Length));
                endIndex = strData.IndexOf('~');
                string name = strData.Substring(0, strData.IndexOf('~'));
                //strDataList.Add(address);
                //txtCompName.Text = name.TrimEnd().TrimStart();

                //-- Party Address
                startIndex = endIndex;
                if (startIndex > 0)
                {
                    try
                    {
                        string Address = strData.Substring(startIndex.ToString().Length-1, strData.IndexOf("PIN")-3);
                        impAddress = Address.Replace("~", "").TrimEnd().TrimStart();
                    }
                    catch (Exception ex)
                    {
                        impAddress = "";
                    }
                }


                startIndex = strData.IndexOf("PIN");
                if (startIndex > 0)
                {
                     try
                    {
                                    
                     string pin = strData.Substring(startIndex + "PIN-".Length, 6);
                     impPin = pin;
                    }
                     catch (Exception ex)
                     {
                         impPin = "";
                     }
                    // strDataList.Add(pin);
                    //txtPin.Text = pin.TrimEnd().TrimStart();
                }
                else
                {
                    //  strDataList.Add(null);
                }


            }

            strData = "";



            // Phone No

            startIndex = strResult.IndexOf("Phone No");
            endIndex = strResult.IndexOf("e_mail");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                // strDataList.Add(null);
            }
            else
            {
                try
                {
                    strData = strResult.Substring((startIndex + "Phone No :".Length), (charToRead - "Phone No :".Length));
                    strData = strData.Replace("-", "");
                    //strDataList.Add(strData);
                    impPhone = strData.TrimEnd().TrimStart();
                    strData = "";
                }
                catch (Exception ex)
                {
                    impPhone = "";
                } 
            }

            // Email

            startIndex = strResult.IndexOf("e_mail");
            endIndex = strResult.IndexOf("Exporter Type");
            charToRead = endIndex - startIndex;

            if (startIndex < 0 || endIndex < 0)
            {
                //strDataList.Add(null);
            }
            else
            {
                try
                {
                strData = strResult.Substring((startIndex + "e_mail :".Length), (charToRead - "e_mail :".Length));
                //strDataList.Add(strData);
                impEmail = strData.TrimEnd().TrimStart();
                strData = "";
                }
                catch (Exception ex)
                {
                    impEmail = "";
                } 
            }


            // Exporter Type

            //startIndex = strResult.IndexOf("Exporter Type");
            //endIndex = strResult.IndexOf("Date of Establishment");
            //charToRead = endIndex - startIndex;

            //if (startIndex < 0 || endIndex < 0)
            //{
            //    //strDataList.Add(null);
            //}
            //else
            //{
            //    strData = strResult.Substring((startIndex + "Exporter Type :".Length), (charToRead - "Exporter Type :".Length));
            //    strData = strData.Substring(1, 2);
            //    ddlTypeExporter.SelectedValue = strData.ToString().TrimEnd().TrimStart();
            //    // strDataList.Add(strData);

            //    strData = "";
            //}


            //// Date of establishment

            //startIndex = strResult.IndexOf("Date of Establishment");
            //endIndex = strResult.LastIndexOf("BIN");
            //charToRead = endIndex - startIndex;

            //if (startIndex < 0 || endIndex < 0)
            //{
            //    //strDataList.Add(null);
            //}
            //else
            //{
            //    strData = strResult.Substring((startIndex + "Date of Establishment :".Length), (charToRead - "Date of Establishment :".Length));
            //    strData = strData.Replace('.', '/');
            //    //strDataList.Add(strData);
            //    txtDateofEstd.Text = strData.TrimEnd().TrimStart();
            //    strData = "";
            //}

            //// PAN No

            //startIndex = strResult.IndexOf("BIN (PAN+Extension)");
            //endIndex = strResult.LastIndexOf("PAN ISSUE DATE");
            //charToRead = endIndex - startIndex;

            //if (startIndex < 0 || endIndex < 0)
            //{
            //    //strDataList.Add(null);
            //}
            //else
            //{
            //    strData = strResult.Substring((startIndex + "BIN (PAN+Extension) :".Length), (charToRead - "BIN (PAN+Extension) :".Length));
            //    strData = strData.Replace('.', '/');
            //    //strDataList.Add(strData);
            //   // txtPANNo.Text = strData.Substring(1, 10).TrimEnd().TrimStart();
            //    strData = "";
            //}





            //// Nature of concern
            //startIndex = strResult.IndexOf("Nature Of Concern");
            //endIndex = strResult.IndexOf("Banker Detail");
            //charToRead = endIndex - startIndex;

            //if (startIndex < 0 || endIndex < 0)
            //{
            //    strDataList.Add(null);
            //}
            //else
            //{
            //    strData = strResult.Substring((startIndex + "Nature Of Concern :".Length), (charToRead - "Nature Of Concern :".Length));
            //    strData = strData.Substring(2, (strData.Length - 2));
            //    strDataList.Add(strData);
            //    strData = "";
            //}




            ////Banker Name
            //startIndex = strResult.IndexOf("Banker Detail");
            //endIndex = strResult.Length;
            //charToRead = endIndex - startIndex;

            //if (startIndex < 0 || endIndex < 0)
            //{
            //    //strDataList.Add(null);

            //}
            //else
            //{
            //    strData = strResult.Substring((startIndex + "Banker Detail :".Length), (charToRead - "Banker Detail :".Length));
            //    endIndex = strData.IndexOf(',');
            //    string bankername = strData.Substring(0, strData.IndexOf(','));
            //    //strDataList.Add(bankername);
            //    //txtBankName.Text = bankername;



            //}

            strData = "";

            //cleBL.generals objgeneral = new cleBL.generals();

            //RecNo = objgeneral.SaveDataFetchedFromDGFT(strDataList);
            Update_ImporterDetails(iecode, impAddress, impEmail, impPhone, impPin);


        }
        catch (Exception ex)
        {

        }
    }

    public string Update_ImporterDetails(string iecode, string address, string email, string phone, string pin)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "Update_ImporterDetails";
        int qtype = 1;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()},
            {"@IECode", iecode},
            //{"@Importer", objReportProp.Hscode},
            {"@ImpAddress", address},
            {"@ImpEmail", email},
            {"@ImpPhone", phone},
            {"@ImpPin", phone}
           
        };

        string j = cmf.Execute_InsUpScalarSPQuery(myconnection, QueryType, SPName, MySPValues);
         return j;
    }

     public void BindImporters_WithoutDetails()
     {
           CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "Update_ImporterDetails";
        int qtype = 2;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                                             
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        if(ds.Tables[0].Rows.Count>0)
        {
            for(int i=0;i<ds.Tables[0].Rows.Count;i++)
            {
                BindIECodeDATAFromDGFT(ds.Tables[0].Rows[i]["IECODE"].ToString(), ds.Tables[0].Rows[i]["Comapnyname"].ToString());
            }
        }



     }
    #endregion
}