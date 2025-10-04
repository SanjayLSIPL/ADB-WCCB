using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "FIPS_Admin" in code, svc and config file together.
public class FIPS_Admin : IFIPS_Admin
{
    public void DoWork()
    {
    }

    #region Kuldeep Methods start on 17/Feb/2016 for FIPS Admin
    public bool ContainsKeyValue(Dictionary<string, string> dictionary, string expectedKey, string expectedValue)
    {
        string actualValue;
        if (!dictionary.TryGetValue(expectedKey, out actualValue))
        {
            return false;
        }
        return actualValue == expectedValue;
    }
    public DataSet GetDataset(Dictionary<string, string> ParametersList)
    {
        string SPName = "FIPS_Admin";
        //if (ContainsKeyValue(ParametersList, "SPName", "Kuldeep"))
        //{
        //    SPName = "Kuldeep";
        //}

        string[,] param = new string[ParametersList.Count, ParametersList.Count];
        int i = 0;
        foreach (var t in ParametersList)
        {
            param[i, 0] = t.Key;
            param[i, 1] = t.Value;
            i++;
        }

        DALClassLibraryLogicsoft.CommonFunction cmf = new DALClassLibraryLogicsoft.CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        DataSet ds = new DataSet();

        return cmf.Execute_DSSPQuery(myconnection, 0, SPName, param);
    }
    public string InsertUpdateDetails(Dictionary<string, string> ParametersList)
    {
        string SPName = "FIPS_Admin";
        if (ContainsKeyValue(ParametersList, "SPName", "Kuldeep"))
        {
            SPName = "Kuldeep";
        }

        string[,] param = new string[ParametersList.Count, ParametersList.Count];
        int i = 0;
        foreach (var t in ParametersList)
        {
            param[i, 0] = t.Key;
            param[i, 1] = t.Value;
            i++;
        }

        DALClassLibraryLogicsoft.CommonFunction cmf = new DALClassLibraryLogicsoft.CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        DataSet ds = new DataSet();

        return cmf.Execute_InsUpScalarSPQuery(myconnection, 0, SPName, param);
    }
    #endregion
}