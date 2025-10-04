using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for clsFileUpload
/// </summary>
public static class clsFileUpload
{
    /// <summary>
    /// BY vaseem on 23-12-2013
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="strFileName"></param>
    /// <returns></returns>
    public static int CHA_Doc_Save(FileUpload obj, string strFileName)
    {
        int intcount = 0;
        try
        {
            obj.PostedFile.SaveAs(ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"] + "/" + strFileName);
            intcount = 1;
        }
        catch (Exception ex)
        {
            intcount = 0;
        }

        return intcount;
    }
    /// <summary>
    /// BY vaseem on 23-12-2013
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="strFileName"></param>
    /// <returns></returns>
    public static int CHA_Html_Doc_Save(HtmlInputFile obj, string strFileName)
    {
        int intcount = 0;
        try
        {
            obj.PostedFile.SaveAs(ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"] + "/" + strFileName);
            intcount = 1;
        }
        catch (Exception ex)
        {
            intcount = 0;
        }

        return intcount;
    }
}