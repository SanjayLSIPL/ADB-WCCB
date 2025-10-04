using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;
using System.Xml;
using DALClassLibraryLogicsoft;
using System.Web.UI.WebControls;

// NOTE: If you change the class name "AdminReport" here, you must also update the reference to "AdminReport" in Web.config.
public class AdminReport : IAdminReport
{
    MyConnectionString objcon;
    CommonFunction cmf;

    public void DoWork()
    {
    }

    public DataSet BindReport(ReportProp objFssai)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "AdminReports";
        int qtype = 1;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()}
            ,{"@FromDate", objFssai.FromDate.ToString()}
            ,{"@ToDate", objFssai.ToDate.ToString()}
            ,{"@Port", objFssai.Port.ToString()}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    public DataSet BindReportMonthly(int Mode, ReportProp objFssai)
    {
        /// <summary>
        /// Purpose : This function is used to bind the Monthly Report.
        /// Page Name : Consignment_Details.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()}
            ,{"@FromDate", objFssai.FromDate.ToString()}
            ,{"@ToDate", objFssai.ToDate.ToString()}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }


    public DataSet BindPorts(int Mode)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    public DataSet BindReportBySampleCollection(int Mode, ReportProp objFssai)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()}
            ,{"@FromDate", objFssai.FromDate.ToString()}
            ,{"@ToDate", objFssai.ToDate.ToString()}
            ,{"@Port", objFssai.Port.ToString()}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    public DataSet BindYear(int Mode)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }


    public DataSet BindReportByQuantityofImport(int Mode, ReportProp objFssai)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()}
            ,{"@Year", objFssai.Year.ToString()}
            ,{"@Port", objFssai.Port.ToString()}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    public DataSet GetAllImportProductforQntyUnit(int Mode, ReportProp prop)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@Port",prop.Port.ToString()}
                ,{"@FromDate",prop.FromDate.ToString()}
                ,{"@ToDate",prop.ToDate.ToString()}
            };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet Selectlabname(int Mode)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}       
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet ShowReport(int Mode, ReportProp prop)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AdminReports";
        int qtype = Mode;// 3;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()} 
                ,{"@LabID",prop.LabID}
                ,{"@HSCODE",prop.Hscode}
                ,{"@FromDate",prop.FromDate}
                ,{"@ToDate",prop.ToDate}
                
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindApprovedSample(int Mode, ReportProp objFssai)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@FromDate",objFssai.FromDate.ToString()}
               ,{"@ToDate",objFssai.ToDate.ToString()}
               ,{"@AOID",objFssai.AOID.ToString()}              
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindApprovedNOC(int Mode, ReportProp objFssai)
    {
        /// <summary>
        /// Purpose : TO FETCH THE RESULTS AS PER USER UNPUTS ON NOC APPROVED/REJECTED REPOTR
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// 
        /// Change History : Mukesh : comments and try catch added
        /// In Use : YES
        /// Page : NOCApplicationReportForAO.aspx : 
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AdminReports_Procedure2";
        int qtype = Mode;//(New 1 (Approved) or 2(reject))   -   (Old13(Approved) OR 14 (Reject); AdminReports),AdminReports_Procedure1
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@FromDate",objFssai.FromDate.ToString()}
                ,{"@ToDate",objFssai.ToDate.ToString()}
                ,{"@AOID",objFssai.AOID.ToString()}
                ,{"@Country",objFssai.Country}
                ,{"@NOCIssueFrmDate",objFssai.NOCIssuefrmDate}
                ,{"@NOCIssueToDate",objFssai.NOCIssueToDate}
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet fcoumtry_consignment(int Mode, ReportProp objFssai)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string constr = objcon.Constring;
        int Quarytype = 0;
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
            {
                {"@qtype",qtype.ToString()}
               ,{"@FromDate",objFssai.FromDate.ToString()}
               ,{"@ToDate",objFssai.ToDate.ToString()}
               ,{"@Port",objFssai.Port.ToString()}
            
            };
        DataSet DataSet = cmf.Execute_DSSPQuery(constr, Quarytype, SPName, MySPValues);
        return DataSet;
    }
    public DataSet fcoumtry_consignmentLab(int Mode, ReportProp objFssai)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string constr = objcon.Constring;
        int Quarytype = 0;
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
            {
                {"@qtype",qtype.ToString()}
               ,{"@FromDate",objFssai.FromDate.ToString()}
               ,{"@ToDate",objFssai.ToDate.ToString()}
               ,{"@LabID",objFssai.LabID.ToString()}
            
            };
        DataSet DataSet = cmf.Execute_DSSPQuery(constr, Quarytype, SPName, MySPValues);
        return DataSet;
    }
    public DataSet fcoumtry_consignmentProduct(int Mode, ReportProp objFssai)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string constr = objcon.Constring;
        int Quarytype = 0;
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
            {
                {"@qtype",qtype.ToString()}
               ,{"@FromDate",objFssai.FromDate.ToString()}
               ,{"@ToDate",objFssai.ToDate.ToString()}
               ,{"@HSCODE",objFssai.Hscode.ToString()}
            
            };
        DataSet DataSet = cmf.Execute_DSSPQuery(constr, Quarytype, SPName, MySPValues);
        return DataSet;
    }
    public DataSet fcoumtry_consignmentCountry(int Mode, ReportProp objFssai)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string constr = objcon.Constring;
        int Quarytype = 0;
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
            {
                {"@qtype",qtype.ToString()}
               ,{"@FromDate",objFssai.FromDate.ToString()}
               ,{"@ToDate",objFssai.ToDate.ToString()}
               ,{"@Country",objFssai.Country.ToString()}
            
            };
        DataSet DataSet = cmf.Execute_DSSPQuery(constr, Quarytype, SPName, MySPValues);
        return DataSet;
    }

    public DataSet SelectCountry(int Mode)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AdminReports";
        int qtype = Mode;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}       
            };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

    public DataSet BindMonthReport(string Portid)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "AdminReports";
        int qtype = 23;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()}
            ,{"@Port", Portid}
          
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }
    public DataSet GetProducts(string Qtype)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "AdminReports";
        //int qtype = 24;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", Qtype}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }
    public DataSet GetProductDetails(int SRNO)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "AdminReports";
        int qtype = 25;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()},
             {"@SRNO", SRNO.ToString()}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }
    public string InsertProduct(string HScode, string Descr, string Remarks, string ReqBy, string srno, string UpdatedBy)
    {
        /// <summary>
        /// Purpose : This Function is used to approved the product.
        /// Page Name : ..Admin\ProductApprovalProcess.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AdminReports_Procedure4";
        int qtype = 5;//AdminReports,26
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@HSCODE",HScode.ToString()}
                ,{"@Dscr",Descr.ToString()}
                ,{"@Remarks",Remarks.ToString()}
                ,{"@Requester",ReqBy.ToString()}
                ,{"@SRNO",srno.ToString()}
                ,{"@Updatedby",UpdatedBy.ToString()}

            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        string Result = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        return Result;
    }

    public string RejectProduct(string srno, string Remarks, string UpdatedBy)
    {
        /// <summary>
        /// Purpose : This Function is used to rejected the product.
        /// Page Name : ..Admin\ProductApprovalProcess.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AdminReports_Procedure5";
        int qtype = 1;//AdminReports,27
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@Remarks",Remarks}
               ,{"@SRNO",srno}
               ,{"@Updatedby",UpdatedBy}

            };

        // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
        string Result = Convert.ToString(cmf.Execute_InsUpScalarSPQuery(myconnection, Querytype, SPName, MySPValues));
        return Result;
    }

    public DataSet GetLabsPorts()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0; // for Query type i.e. parameter or SP
        string SPName = "AdminReports";
        int qtype = 32;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
            };

        DataSet ds = new DataSet();
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }
    public DataSet GetSummary(string PortID)
    {

        /// <summary>
        /// Purpose                     : This Function is used to get the application summary report.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 14/06/2016
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "SummaryReport";
        int qtype = 1;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()}
            ,{"@PortID", PortID}
          
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }
    public DataSet GetQuantityReport()
    {
        /// <summary>
        /// Purpose : This Function is used to bind Report On Quantity Of Imports From Begining details 
        /// Page Name : ..Admin\QtyYrReport.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "SummaryReport";
        int qtype = 2;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()}
            
          
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }
    public DataSet GetSaMPLEReport()
    {
        /// <summary>
        /// Purpose : This Function is used to bind Report On Number Of Samples Collected For Consignments Begining details.
        /// Page Name : ..Admin\QtyYrReport.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "SummaryReport";
        int qtype = 3;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()}
            
          
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }
    public DataSet GetSamplingPercentageReport(string From, string To)
    {
        /// <summary>
        /// Purpose : This Function is used to bind Report On Sampling Percentage Against BOEs.
        /// Page Name : ..CHA\NewApplication.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "SummaryReport";
        int qtype = 4;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()},
            {"@Fromdt", From},
            {"@ToDate", To}
          
    };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    public DataSet GetImportValueReport()
    {
        /// <summary>
        /// Purpose : This Function is used to bind Year Wise Report On Import Value In INR(Crores).
        /// Page Name : ..Admin\RepValue.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "SummaryReport";
        int qtype = 5;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()}
                     
    };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    public DataSet GetProductCatReport(string Port, string from, string To)
    {
        /// <summary>
        /// Purpose : This function is used to bind the product category details.
        /// Page Name : ..CHA\NewApplication.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "SummaryReport";
        int qtype = 6;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()},
            {"@PortID", Port},
            {"@Fromdt", from},
            {"@ToDate", To}
                     
        };
        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }
    public DataSet ListOfProductsApproval()
    {
        /// <summary>
        /// Purpose : This Function is used to bind list of product which approval is pending. 
        /// Page Name : ..Admin\NewProductApprovalList.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        int qtype = 3;
        string SPName = "AdminReports_Procedure4";
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString ()}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }


    public DataSet GetProductdetailsForApprval(string SrNo, string HSCode)
    {
        /// <summary>
        /// Purpose : This Function is used to bind list of product which approval is pending. 
        /// Page Name : ..Admin\NewProductApprovalList.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        int qtype = 4;
        string SPName = "AdminReports_Procedure4";
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString ()},
            {"@SRNO", SrNo.ToString ()},
            {"@HSCode", HSCode.ToString ()}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }
    public DataSet GetApprovedRejectedPRoduct()
    {
        /// <summary>
        /// Purpose : This Function is used to reject the temp approval of product.
        /// Page Name : ..UserControl\NewProductsApprovedRejected.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        int qtype = 2;
        string SPName = "AdminReports_Procedure5";
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString ()}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }


    public DataSet GetConsignmentReport(string PortID)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        int qtype = 3;
        string SPName = "AdminReports_Procedure5";
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString ()},
             {"@PortID", PortID}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }




    //Created By Sathish Kumar.M  on 13.03.2013//
    //To Bind the Food_Catgory_Master in DDL

    public DataSet SelectFood_Country_Master()
    {
        /// <summary>
        /// Purpose : This Function is used to bind the Food country master.
        /// Page Name : Consignment_Details.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "proc_admin_food_category_master";
        int qtype = 6;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()}                     
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }


    //Created By Sathish Kumar.M  on 18.03.2013//
    //To Store the Consignment details for testing purpose

    public DataSet Insert_Consignment_details_master(ReportProp objReportProp)
    {
        /// <summary>
        /// Purpose : This function is used to insert the consignment details.
        /// Page Name : Consignment_Details.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "proc_Sample_Consignment_Details";
        int qtype = 1;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()},
            {"@IECode", objReportProp.IECode},
            {"@HSCode", objReportProp.Hscode},
            {"@CHA_IECode", objReportProp.CHA_IECode},
            {"@Source_Country", objReportProp.Country}, 
            {"@Manf_Name", objReportProp.Manf_Name},  
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    //Created By Sathish Kumar.M  on 18.03.2013//
    //To Store the Consignment details for testing purpose

    public DataSet Insert_SampleAckByLab(ReportProp objReportProp)
    {
        /// <summary>
        /// Purpose : thie function is used  to insert the application details after lab acknowledgement.
        /// Page Name : Consignment_Details.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "proc_Sample_Consignment_Details";
        int qtype = 2;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()},
            {"@ConsignmentID", objReportProp.Id},
            {"@HSCode",objReportProp.Hscode},
            {"@Result", objReportProp.Result}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }


    //Created By Sathish Kumar.M  on 25.03.2013//
    //To Bind the HSCode on ddl for particular Consignment details for testing purpose

    public DataSet Bind_ddl_HsCode_Lab(string conId)
    {
        /// <summary>
        /// Purpose : To get the details HSCode.
        /// Page Name : Consignment_Details.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "proc_Sample_Consignment_Details";
        int qtype = 3;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()},
            {"@ConsignmentID", conId}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }


    public DataSet Update_HSCode(ReportProp objReportProp)
    {
        /// <summary>
        /// Purpose : This function is used to update the HSCode Details.
        /// Page Name : Consignment_Details.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "proc_Sample_Consignment_Details";
        int qtype = 4;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()},
            {"@ConsignmentID", objReportProp.Id},
            {"@HSCode", objReportProp.Hscode},
            {"@HSCode_New", objReportProp.HsCode_New},
            {"@IECode", objReportProp.IECode},
            {"@Source_Country",objReportProp.Food_Country_Origin}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    //Created By Sathish Kumar.M  on 13.03.2013//
    //To Bind the Food_Catgory_Master in DDL

    public DataSet SelectFood_Category_Master()
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "proc_admin_food_category_master";
        int qtype = 3;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()}                     
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    //Created By Sathish Kumar.M  on 13.03.2013//
    //To Update the Food_Catgory_Master

    public DataSet Update_Food_Category_Master(ReportProp objReportProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "proc_admin_food_category_master";
        int qtype = 4;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()},
            {"@Id", objReportProp.Id},
            {"@HSCode", objReportProp.Hscode},
            {"@Name", objReportProp.Name},
            {"@Description", objReportProp.Description},
            {"@Food_Category", objReportProp.Food_Category},
            {"@Food_Country_Origin", objReportProp.Food_Country_Origin}
                     
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    //Created By Sathish Kumar.M  on 13.03.2013//
    //To Delete the Food_Catgory_Master

    public string Delete_Food_Category_Master(string Id, string name)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "proc_admin_food_category_master";
        int qtype = 5;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()},
            {"@Id", Id.ToString()},
            {"@Name", name.ToString()}            
        };

        string val = Convert.ToString(cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues));
        return val;
    }

    //Created By Sathish Kumar.M  on 13.03.2013//
    //To Insert the New_Food_Catgory By Admin

    public DataSet Insert_Admin_Food_Category(ReportProp objReportProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "proc_admin_food_category_master";
        int qtype = 1;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()},
            {"@HSCode", objReportProp.Hscode},
            {"@Description", objReportProp.Description},
            {"@Name", objReportProp.Name},
            {"@Food_Category", objReportProp.Food_Category},
            {"@Food_Country_Origin", objReportProp.Food_Country_Origin}
                     
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    //Created By Sathish Kumar.M  on 13.03.2013//
    //To View All Food_Catgory By Admin

    public DataSet SelectFood_List(string search_HSCode, string search_Description)
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the all food category.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 11/06/2016
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "proc_admin_food_category_master";
        int qtype = 2;
        string[,] MySPValues = new string[,]
        {
             {"@qtype", qtype.ToString()}
            ,{"@HSCode", search_HSCode.ToString()}
            ,{"@Description", search_Description.ToString()}
                     
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }

    public DataSet SearchConsignmentsDetails(ReportProp MyProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "AdminReports_Procedure5";
        int qtype = 4;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()}
            ,{"@HSCode", MyProp.Hscode}
            ,{"@IECode", MyProp.IECode}
            ,{"@ConsignmentID", MyProp.ConsignmentID}
            ,{"@PortID", MyProp.Port}
            ,{"@BOE", MyProp.BillOfEntry}
           
            ,{"@NOCFrmDate", MyProp.NOCIssuefrmDate}
            ,{"@NOCToDate", MyProp.NOCIssueToDate}
            ,{"@AppCreateFrmDate", MyProp.ApplicationCreateFrmDate}
            ,{"@AppCreateToDate", MyProp.ApplicationCreateToDate}
            ,{"@SampleID", MyProp.Food_Category}         
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }
    #region PortStatus
    /// <summary>
    /// Purpose : This function is used to Get the Port Status viewed by Admin
    /// Page Name : ..Admin\PortStatus.aspx
    /// Procedure Name : AdminReports_Procedure6
    /// Created by : FICS Development Team
    /// Change History : ----
    /// 15/05/2013 : Comments Added By Saroj
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>Dataset</returns>
    public DataSet GetPortStatus(ReportProp myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "AdminReports_Procedure6";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@PortID",myProp.Port},
                {"@NoOfDays",myProp.NoOfDays},
                {"@AppSubmitTyp",myProp.AppSubmitType},
                {"@fromDate",myProp.FromDate},
                {"@ToDate",myProp.ToDate},
                {"@ConsignSts",myProp.ConsignSts} ,
                {"@NocSts",myProp.NocStatus}           
            
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;

    }
    #endregion

    #region NOC/NCC Report
    /// <summary>
    /// Purpose : This function is used to Get the NOC/NCC Report viewed by Admin
    /// Page Name : ..Admin\CertificateReport.aspx
    /// Procedure Name : AdminReports_Procedure6
    /// Created by : FICS Development Team
    /// Change History : ----
    /// 23/05/2013 : Comments Added By Saroj
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>Dataset</returns>
    public DataSet GetNOCRpt(ReportProp myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "AdminReports_Procedure6";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@PortID",myProp.Port},
                {"@NoOfDays",myProp.NoOfDays},
                {"@AppSubmitTyp",myProp.AppSubmitType},
                {"@fromDate",myProp.FromDate},
                {"@ToDate",myProp.ToDate}, 
                {"@AppStsDtTyp",myProp.AppStsDtType},
		{"@NocSts",myProp.NocStatus}            
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;
    }
    #endregion

    #region Importing Country
    /// <summary>
    /// Purpose : This function is used to Get the Top Importing Country Report viewed by Admin
    /// Page Name : ..Admin\ImportingCountry.aspx
    /// Procedure Name : AdminReports_Procedure6
    /// Created by : FICS Development Team
    /// Change History : ----
    /// 27/05/2013 : Comments Added By Saroj
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>Dataset</returns>
    public DataSet GetImportingCountryRpt(ReportProp myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "AdminReports_Procedure6";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType} ,   
                {"@PortID",myProp.Port},               
                {"@fromDate",myProp.FromDate},
                {"@ToDate",myProp.ToDate},
                {"@Units",myProp.Unit} 
                                 
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;


    }
    #endregion

    #region Importing Product
    /// <summary>
    /// Purpose : This function is used to Get the Top Importing Product Report viewed by Admin
    /// Page Name : ..Admin\ImportingProduct.aspx
    /// Procedure Name : AdminReports_Procedure6
    /// Created by : FICS Development Team
    /// Change History : ----
    /// 27/05/2013 : Comments Added By Saroj
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>Dataset</returns>
    public DataSet GetImportingProduct(ReportProp myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "AdminReports_Procedure6";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType} ,   
                {"@PortID",myProp.Port},               
                {"@fromDate",myProp.FromDate},
                {"@ToDate",myProp.ToDate},
                {"@Units",myProp.Unit}        
                                 
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;


    }
    #endregion

    #region TopImporter
    /// <summary>
    /// Purpose : This function is used to Get the Top Importer Report viewed by Admin
    /// Page Name : ..Admin\TopImporter.aspx
    /// Procedure Name : AdminReports_Procedure6
    /// Created by : FICS Development Team
    /// Change History : ----
    /// 27/05/2013 : Comments Added By Saroj
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>Dataset</returns>

    public DataSet GetTopImporterDtls(ReportProp myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "AdminReports_Procedure6";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType} ,   
                {"@PortID",myProp.Port},               
                {"@fromDate",myProp.FromDate},
                {"@ToDate",myProp.ToDate},
                {"@Units",myProp.Unit}            
                                 
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;


    }

    #endregion

    public DataSet GetHSCodeDetails(ReportProp myProp)
    {
        #region HSCode Details
        /// <summary>
        /// Purpose : This function is used to Get the HSCode Details viewed by Admin
        /// Page Name : ..Admin\HSCodeEntry.aspx
        /// Procedure Name : AdminReports_Procedure7
        /// Created by : FICS Development Team
        /// Change History : ----
        /// 24/07/2013 : Comments Added By Saroj
        /// </summary>
        /// <param name="myProp"></param>
        /// <returns>Dataset</returns>
        #endregion

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "AdminReports_Procedure7";
            string[,] MySPValues = new string[,]
            {
                //{"@Qtype",myProp.QType} ,   
                //{"@HSCode",myProp.Hscode}
                 {"@Qtype",myProp.QType} ,   
                {"@HSCode",myProp.Hscode}
                // Added by nandan rai date 23/10/2015 
               , {"@FoodCat",myProp.Food_Category}
                // End nandan rai 
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;
    }

    public int SaveFoodCategory(ReportProp myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "AdminReports_Procedure7";
            List<string> hscodes = new List<string>();
            hscodes = myProp.HSCodes;
            foreach (string hscode in hscodes)
            {

                if (myProp.CountryName == null)
                {
                    string[,] MySPValues = new string[,]
                     {
                       {"@Qtype",myProp.QType} ,   
                       {"@HSCode",hscode},              
                       {"@FoodCat",myProp.Food_Category}
                     };
                    rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@OutputVal");
                }
                else
                {
                    List<string> county = new List<string>();
                    county = myProp.CountryName;
                    foreach (string name in county)
                    {
                        string[,] MySPValues = new string[,]
                    {
                        {"@Qtype",myProp.QType} ,   
                        {"@HSCode",hscode},
                        {"@CountryCode",name},
                        {"@FoodCat",myProp.Food_Category}
                     };
                        rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@OutputVal");
                    }

                }
            }


        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }

        return rtnVal;
    }

    public DataSet GetFoodCategoryDetails(ReportProp myProp)
    {
        #region HSCode Details
        /// <summary>
        /// Purpose : This function is used to Get the Food Category  Details viewed by Admin
        /// Page Name : ..Admin\ViewHSCodeDetails.aspx
        /// Procedure Name : AdminReports_Procedure7
        /// Created by : FICS Development Team
        /// Change History : ----
        /// 29/07/2013 : Comments Added By Saroj
        /// </summary>
        /// <param name="myProp"></param>
        /// <returns>Dataset</returns>
        #endregion

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "AdminReports_Procedure7";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType}               
                
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;

    }

    public int UpdateFoodCategoryDetails(ReportProp myProp)
    {
        #region HSCode Details
        /// <summary>
        /// Purpose : This function is used to Update the Food Category  Details by Admin
        /// Page Name : ..Admin\ViewHSCodeDetails.aspx
        /// Procedure Name : AdminReports_Procedure7
        /// Created by : FICS Development Team
        /// Change History : ----
        /// 29/07/2013 : Comments Added By Saroj
        /// </summary>
        /// <param name="myProp"></param>
        /// <returns>Dataset</returns>
        #endregion

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        int rtnVal = 0;

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "AdminReports_Procedure7";

            string[,] MySPValues = new string[,]
             {
               {"@Qtype",myProp.QType} ,                          
               {"@FoodCat",myProp.Food_Category},
               {"@UniqId",myProp.Id},
               {"@CountryCode",myProp.Country},
               {"@status",myProp.FlagStatus}

             };
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@OutputVal");

        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }

        return rtnVal;
    }

    public DataSet GetTestDetails(ReportProp myProp)
    {
        #region HSCode Details
        /// <summary>
        /// Purpose : This function is used to Get the Test Sample Details.
        /// Page Name : ..Admin\TestedSample.aspx
        /// Procedure Name : AdminReports_Procedure8
        /// Created by : FICS Development Team
        /// Change History : ----
        /// 03/08/2013 : Comments Added By Saroj
        /// </summary>
        /// <param name="myProp"></param>
        /// <returns>Dataset</returns>
        #endregion

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "AdminReports_Procedure8";

            string[,] MySPValues = new string[,]
             {
               {"@Qtype",myProp.QType} ,
               {"@PortId",myProp.Port},
               {"@LabID",myProp.LabID},
               {"@FromDt",myProp.FromDate},
               {"@ToDt",myProp.ToDate},
               {"@PmtType",myProp.PmtType},
               {"@BOE",myProp.BillOfEntry}     
               

             };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }
        catch (Exception Ex)
        {

        }

        finally
        {
            cmf = null;
            objcon = null;
        }
        return ds;
    }

    public DataSet View_HSCodeCatHistory(ReportProp objReportProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "AdminReports_Procedure7";
        string[,] MySPValues = new string[,]
        {
            {"@Qtype", objReportProp.QType},
            {"@HSCode", objReportProp.Hscode},
            {"@CountryCode",objReportProp.Food_Country_Origin}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }
    public DataSet Insert_TempConsignment_details_master(ReportProp objReportProp)
    {
        /// <summary>
        /// Purpose : This function is used to insert the consignment details.
        /// Page Name : Consignment_Details.aspx
        /// Created by : FICS Development Team
        /// Created on : Feb 2011
        /// </summary>
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int QueryType = 0;
        string SPName = "proc_Sample_Consignment_Details";
        int qtype = 5;
        string[,] MySPValues = new string[,]
        {
            {"@qtype", qtype.ToString()},
            {"@IECODE", objReportProp.IECode},
            {"@CHA_IECode", objReportProp.CHA_IECode},
            {"@Source_Country", objReportProp.Country}, 
            {"@PortofEntry", objReportProp.Port}, 
            {"@CreatedBy", objReportProp.CreatedBy}, 
            {"@ConRefNo", objReportProp.ConRefNo}, 
            {"@BOE", objReportProp.BillOfEntry}, 
            {"@BOEDate", objReportProp.BoEDt},
            {"@CreatedByAO", objReportProp.AOID},
            {"@IGMNo", objReportProp.IGM}
        };

        DataSet ds = cmf.Execute_DSSPQuery(myconnection, QueryType, SPName, MySPValues);
        return ds;
    }
}
