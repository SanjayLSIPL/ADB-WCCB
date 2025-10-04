using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ENCClass
/// </summary>
public class ENCClass
{
	public ENCClass()
	{
		//
		// TODO: Add constructor logic here
		//
	}

   public string endecrypt_Cs(Boolean Bool, string Password)
    {

        int diff = 81, Char;
        string code, temp, text;

        temp = "";
        text = Password;
        int Val = 1;
        for (int i = 0; i < Password.Length; i++)
        {

            Char = Convert.ToChar(Password.Substring(i, 1).ToString());

            if (Bool)
            {
                code = Convert.ToString(Char + diff);
            }
            else
            {
                code = Convert.ToString(Char - diff);
            }

            temp = temp + char.ConvertFromUtf32(int.Parse(code.ToString()));

            // Val = Val + 1;
        }

        //Response.Write(temp);
       // omyu.Value = temp;
        return temp;

    }
}
