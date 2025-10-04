using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Support_EditSupportView : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
   protected void Page_Load(object sender, EventArgs e)
    {
        Page.MaintainScrollPositionOnPostBack = true;
       // Added by jitendra as on 07-Feb-2014*****
        if (!IsPostBack)
        {
            trEditCD.Visible = false;
            trCFS.Visible = false;
            Session["ViewGrd"] = "C";//Added by jitendra as on 13-Feb-2014***** 
        }
        else
            if (Request.QueryString["ID"] != null)
            {
                if (Request.QueryString["ID"] == "P")
                { }
                if (Request.QueryString["ID"] == "B")
                {
                    EditDetails();
                }
                if (Request.QueryString["ID"] == "C")
                {
                   trEditCD.Visible = false;
                }
                if (Request.QueryString["ID"] == "CFS")
                {
                    trCFS.Visible = true;
                }
            }

        /**************************************/
    }

   // Added by jitendra as on 07-Feb-2014*****
    void EditDetails()
    {
        if (btnBasicEdit.Text == "Edit")
        {
           trEditCD.Visible = true;
        }
    }


    /**************************************/
}