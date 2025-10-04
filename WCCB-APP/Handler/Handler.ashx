<%@ WebHandler Language="C#" Class="Handler" %>

using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.SessionState;
using Newtonsoft.Json;

public class Handler : IHttpHandler, IRequiresSessionState {
   

    public void ProcessRequest(HttpContext context)
    {
        FSSAI_Support.FSSAI_SupportClient client = new FSSAI_Support.FSSAI_SupportClient();
        DataSet ds = new DataSet();
        context.Response.ContentType = "text/plain";
        //context.Response.ContentType = "text/json";
        context.Response.Write(client.InsertDuplicateBOE(context.Request["CONS"], context.Request["BOENO"], context.Request["BOEDATE"], context.Request["IGMNO"], context.Request["PORTID"], context.Request["DuplicateBOE"]));
       
       
    }
    

 
    public bool IsReusable {
        get {
            return false;
        }
    }
   

}