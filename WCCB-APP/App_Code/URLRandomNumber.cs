using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

/// <summary>
/// Summary description for URLRandomNumber
/// </summary>
public class URLRandomNumber
{
    private Random random = new Random();
    public URLRandomNumber()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public string GenerateRandomCode()
    {
        string s = "";
        for (int i = 0; i < 8; i++)
            s = String.Concat(s, this.random.Next(10).ToString());
        return s;
    }

    public string GetRandomNumbers(int numChars, string value)
    {
        string[] chars = value.ToString().Split(',');
        Random rnd = new Random();
        string random = string.Empty;
        string[] con = new string[numChars];

        for (int i = 0; i < numChars; i++)
        {
            string ab = chars[rnd.Next(0, chars.Length)];
            bool flag = true;

            for (int j = 0; j < numChars; j++)
            {
                if (con[j] == null)
                {
                    flag = true;
                }
                else
                {
                    if (con[j] == ab)
                    {
                        flag = false;
                        ab = chars[rnd.Next(0, chars.Length)];
                        j = 0;
                        continue;
                    }
                    else
                    {
                        flag = true;
                    }
                }

            }
            if (flag == true)
            {
                con[i] = con[i] + ab;
            }


            if (flag == true)
            {
                random += ab + ",";
            }
        }
        random = random.ToString().Substring(0, random.ToString().Length - 1);
        return random;
    }
}
