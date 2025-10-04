using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Xml;
using DALClassLibraryLogicsoft;

// NOTE: If you change the class name "InspectionOfficer" here, you must also update the reference to "InspectionOfficer" in Web.config.

public class InspectionOfficer : IInspectionOfficer
{
    MyConnectionString objcon;
    CommonFunction cmf;
    Email email;

    public void DoWork()
    {
    }

    public DataSet BindaAppAckByAO(string InsID)
    {
        /// <summary>
        /// Purpose : To fetch unprocessed Samples/Sample Nos/CHA for Inspection Officer Home Page.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page :  InspectorOffHOme.aspx 
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC1";
            int qtype = 1;//1,INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               ,{"@InsPectorID",InsID.ToString()}
               
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindaAppAckByAO");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }
    public CompositeDataTypes1 InsertSampleID(CompositeDataTypes1 MyInputData)
    {
        /// <summary>
        /// Purpose : To fetch used to generate the sample ID.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page :  InspectorOffHOme
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        string outputmessage;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC1";
            int qtype = 2;//3, INSP_Officer
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@NoofSample",MyInputData.NoOfSMPL}
                ,{"@ConsignmentID",MyInputData.ConsignmentID}
                ,{"@InspOfficerID",MyInputData.InspOfficerID}
                ,{"@HSCode",MyInputData.HSCode}
                ,{"@ItemCode",MyInputData.ItemCode}
                ,{"@NoofRadSample",MyInputData.RSample}
                ,{"@BOE",MyInputData.BillofEntry}
                ,{"@portId",MyInputData.PortId}
            
                
            };


            //MyInputData.RCMCApplNo = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection,Querytype,SPName,MySPValues,""));
            // return MyInputData;

            outputmessage = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, ""));
            return MyInputData;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InsertSampleID");
            MyInputData = null;
            return MyInputData;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }

    }
    public DataSet BindSampleGeneratedInForm(string InsID, string ConID, string ItemCode)
    {
        /// <summary>
        /// Purpose : This code block used to get the sample details after generate the sample.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : NO
        /// Page : 
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {

            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC1";
            int qtype = 3;// INSP_Officer, 14
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()} 
                ,{"@InspOfficerID",InsID.ToString()}
                ,{"@ConsigmentID",ConID.ToString()}
                ,{"@ItemCode",ItemCode.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleGeneratedInForm");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }

    }

    public DataSet GetLastSampleid()
    {
        /// <summary>
        /// Purpose : This Code block used to get the letest sample ID.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : NO
        /// Page : 
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               
            };

            // cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues);
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function GetLastSampleid");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }

    }

    public DataSet BindDropDowns()
    {
        /// <summary>
        /// Purpose : This Code block used Bind the multiple dropdown list.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : VisualInspectionEntry.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC2";
            int qtype = 2;//7  INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}                 
               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindDropDowns");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }

    }

    public DataSet BindAppforUpdateVisualInsp(string InsID)
    {
        /// <summary>
        /// Purpose : This Code block used update the visual inspection details.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : updatevisualInsp.aspx 
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC1";
            int qtype = 4;//4,INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
                ,{"@InsPectorID",InsID.ToString()}               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindAppforUpdateVisualInsp");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }

    }

    public DataSet BindUpdatedVisualInsp_INS(string InsID)
    {
        /// <summary>
        /// Purpose : This Code block used update the visual inspection details.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : AllInspected.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC2";
            int qtype = 10;//8, INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InsPectorID",InsID.ToString()}


            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindUpdatedVisualInsp");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet BindUpdatedVisualInsp(string InsID)
    {
        /// <summary>
        /// Purpose : This Code block used update the visual inspection details.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : AllInspected.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC2";
            int qtype = 3;//8, INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
                ,{"@InsPectorID",InsID.ToString()}
                
               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindUpdatedVisualInsp");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet BindUpdatedVisualInsp_BHQ()
    {
        /// <summary>
        /// Purpose : This Code block used update the visual inspection details.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : AllInspected.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC2";
            int qtype = 9;//8, INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               // ,{"@InsPectorID",InsID.ToString()}


            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindUpdatedVisualInsp");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet BindSampleforUpdateVisualInsp_INS(string InsID)
    {
        /// <summary>
        /// Purpose : This Code block used to Bind Sample for Update VisualInsp.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : AllInspected.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC1";
            int qtype = 12;// 5, INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InsPectorID",InsID.ToString()}


            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleforUpdateVisualInsp");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }
    public DataSet BindSampleforUpdateVisualInsp(string InsID)
    {
        /// <summary>
        /// Purpose : This Code block used to Bind Sample for Update VisualInsp.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : AllInspected.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC1";
            int qtype = 5;// 5, INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
                ,{"@InsPectorID",InsID.ToString()}
                
               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleforUpdateVisualInsp");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet BindSampleforUpdateVisualInsp_BHQ()
    {
        /// <summary>
        /// Purpose : This Code block used to Bind Sample for Update VisualInsp.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : AllInspected.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC1";
            int qtype = 10;// 5, INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                //,{"@InsPectorID",InsID.ToString()}


            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleforUpdateVisualInsp");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

    public int InsertVisual(CompositeDataTypes1 MyInputData)
    {
        /// <summary>
        /// Purpose : This Code block used Insertvisual inspection details.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : VisualInspectionEntry.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int j = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC3";
            int qtype = 1;// 6, INSP_Officer
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@ConsigmentID",MyInputData.ConsignmentID}
                ,{"@InspOfficerID",MyInputData.InspOfficerID}
                ,{"@SpecialCondition",MyInputData.SpecialConditions}
                ,{"@RemarkSpclCond",MyInputData.RemarksSpecialConditions}
                ,{"@PhysicalItemFound",MyInputData.PhysicalItems}
                ,{"@RemarksPhys",MyInputData.RemarkPhysicalItems}
                ,{"@Damage",MyInputData.Damages}
                ,{"@RemarksDam",MyInputData.RemarksDamages}
                ,{"@Labeling",MyInputData.Labeling}
                ,{"@RemarksLabel",MyInputData.RemarksLabeling}
                ,{"@Remarks",MyInputData.Remarks}
                ,{"@PackagingType",MyInputData.PackingType}
                ,{"@PackagingConditions",MyInputData.PackingCondition}
                ,{"@SampleCollectionDate",MyInputData.SamDate}
                ,{"@SampleCollectionTime",MyInputData.SamTime}
               
                
            };
            //MyInputData.RCMCApplNo = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection,Querytype,SPName,MySPValues,""));
            // return MyInputData;

            j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return j;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleforUpdateVisualInsp");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }

    }

    /// <summary>
    /// FOr Sample Created On 25MAR2011 
    /// </summary>
    /// <param name="InspID"></param>
    /// <param name="SearchVal"></param>
    /// <returns></returns>


    public DataSet BindSampleListForSumissionToLab(string InspID)
    {
        /// <summary>
        /// Purpose : This Code block used to get sample submited to lab.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : SampleSubmittoLab.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC3";
            int qtype = 2;// 9, INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspOfficerID",InspID.ToString()} 
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleListForSumissionToLab");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet BindSampleForSumissionToLab(string ConsID, string SamID, string Item)
    {
        /// <summary>
        /// Purpose : This Code block used to get sample submited to lab.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : VisualInspectionEntry.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 10;// 10 INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsID.ToString()} 
               ,{"@SampleID",SamID.ToString()} 
               ,{"@ItemCode",Item.ToString()} 
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleForSumissionToLab");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

    public int ForwardSampletoLab(string[] SamID, string ConsID, string Lab, string TransportMode, string DateDispatch, string CreatedBy, string TestToPerform, string Remarks)
    {
        /// <summary>
        /// Purpose : This Code block used to forword the sample to the LAB.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : VisualInspectionEntry.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        int j = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 11;// 11 INSP_Officer

            for (int i = 0; i < SamID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@SampleID", SamID[i]} 
               ,{"@ConsignmentID", ConsID} 
               ,{"@LabID", Lab} 
               ,{"@TransportMode", TransportMode} 
               ,{"@DateDispatch", DateDispatch }
               ,{"@InspOfficerID", CreatedBy}       
               ,{"@XML_TestToPerform", TestToPerform}
               ,{"@Remarks", Remarks}  
            };
                j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }
            return j;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function ForwardSampletoLab");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }

    }

    public DataSet BindSampleListSubmittedToLab(string InspID)
    {
        /// <summary>
        /// Purpose : This Code block used to Bind SampleList Submitted To Lab.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page : SampleSubmittedtoLab.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 12; // 12 INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspOfficerID",InspID.ToString()} 
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleListSubmittedToLab");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }

    }


    public DataSet BindSampleForSubmittedToLab(string ConsID, string SamID)
    {
        /// <summary>
        /// Purpose : This Code block used to Bind SampleList Submitted To Lab.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : NO
        /// Page : 
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 34;// 34 INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsID.ToString()} 
               ,{"@SampleID",SamID.ToString()} 
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleForSubmittedToLab");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }
    }



    public DataSet BindSampleGeneratedInForm1(string InsID, string ConID)
    {
        /// <summary>
        /// Purpose : This code block used to generate the sample.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : NO
        /// Page : 
        /// </summary>
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 15;// 15 INSP_Officer
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()} 
                ,{"@InspOfficerID",InsID.ToString()}
                ,{"@ConsigmentID",ConID.ToString()}
               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleGeneratedInForm1");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }
    }

    public DataSet BindAppDetailsForAppointinInspOfficer(string AppID, string ConID)
    {
        /// <summary>
        /// Purpose : This code block used bind details for appoint in inspection officer.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page :FullDetails.aspx

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 16; // 16 INSP_Officer
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()} 
                ,{"@ConsignmentID",AppID.ToString()}

               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindAppDetailsForAppointinInspOfficer");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }

    }

    public DataSet BindVisualInspection(string ConsID, string SamID, string Item)
    {

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 17;// 17 INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsID.ToString()} 
               ,{"@SampleID",SamID.ToString()} 
               ,{"@ItemCode",Item.ToString()} 
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindVisualInspection");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }

    }

    public DataSet BindLabDetails(string ConsID, string SamID, string Item)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 18;// 18 INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsID.ToString()} 
               ,{"@SampleID",SamID.ToString()}
               ,{"@ItemCode",Item.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindLabDetails");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }
    }

    public DataSet BindSampleResendToLab(string ConsID, string SamID, string Item)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 19;// 19 INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@ConsignmentID",ConsID.ToString()} 
               ,{"@SampleID",SamID.ToString()} 
               ,{"@ItemCode",Item.ToString()} 
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleResendToLab");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }

    }

    public int ResendSampletoLab(string[] SamID, string ConsID, string Lab, string TransportMode, string DateDispatch, string CreatedBy, string TestToPerform, string Remarks)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int j = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 20;// 20 INSP_Officer

            for (int i = 0; i < SamID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@SampleID", SamID[i]} 
               ,{"@ConsignmentID", ConsID} 
               ,{"@LabID", Lab} 
               ,{"@TransportMode", TransportMode} 
               ,{"@DateDispatch", DateDispatch }
               ,{"@InspOfficerID", CreatedBy}       
               ,{"@XML_TestToPerform", TestToPerform}
               ,{"@Remarks", Remarks}  
            };
                j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }
            return j;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function ResendSampletoLab");
            return j;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }
    }

    public int SamplingNotDone(string ConsID, string DateDispatch, string CreatedBy, string Remarks)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int j = 0;
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 21;// 21 INSP_Officer


            string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsigmentID", ConsID} 
               ,{"@Remarks", Remarks}  
               ,{"@DateDispatch", DateDispatch }
               ,{"@InspOfficerID", CreatedBy}                      
            };
            j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");

            return j;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function SamplingNotDone");
            return j;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }
    }

    public DataSet InspectionLog(string InsID)
    {
        /// <summary>
        /// Purpose :  This code block used to get the Inspection Log.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page :InspectionLog.aspx

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer";
            int qtype = 22;// 22 INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
                ,{"@InspOfficerID",InsID.ToString()}
            };


            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return ds;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }

    }

    public DataSet BindSampleGeneratedInFormNew(string InspOfficerID, string ConID, string ItemCode)
    {
        /// <summary>
        /// Purpose :  This code block used to generate the sample ID.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page :InspectionLog.aspx

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC2";
            int qtype = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
                ,{"@InspOfficerID",InspOfficerID.ToString()}
                ,{"@ConsignmentID",ConID.ToString()}
                ,{"@ItemCode",ItemCode.ToString()}
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return ds;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }
    }

    public DataSet BindProfileDetailsForUpdate(string InspOfficerID, string InsOffCity)
    {
        /// <summary>
        /// Purpose :  This code block used to bind the profile details for update.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page :INS_UpdateProfile.aspx.aspx

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC2";
            int qtype = 4;//23 ,INSP_Officer
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
                ,{"@InspOfficerID",InspOfficerID.ToString()}              
                 ,{"@InsOffCity",InsOffCity.ToString()} 
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return ds;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }
    }

    public int UpdateProfile(CompositeDataTypes1 MyInputData)
    {

        /// <summary>
        /// Purpose :  This code block used update the profile details of inspector officer.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page :INS_UpdateProfile.aspx.aspx

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int j = 0;

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC2";
            int qtype = 5; // 24 INSP_Officer
            string[,] MySPValues = new string[,]
            {
               {"@Qtype",qtype.ToString()}
                ,{"@InsEmail",MyInputData .Email.Replace("'","")}
                ,{"@InsPhone",MyInputData.Phone.Replace("'","")}
                ,{"@InsMobile",MyInputData.Mobile.Replace("'","")}
                ,{"@InsOffCity",MyInputData.City.Replace("'","")}
                ,{"@InspOfficerID",MyInputData.InspOfficerID}
               

            };

            j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return j;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");

            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }
    }

    public int UpdatePassword(CompositeDataTypes1 MyInputData)
    {
        /// <summary>
        /// Purpose :  This code block used changed the password.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page :INS_UpdateProfile.aspx.aspx

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int j = 0;

        try
        {
            string HashingPwd = MyInputData.EncptPassword.Remove(MyInputData.EncptPassword.Length - 3);
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC2";
            int qtype = 6;// 25 INSP_Officer
            string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
                ,{"@EncrptPassword",HashingPwd}
                ,{"@Password",MyInputData.Password.Replace("'","") }
                ,{"@ID",MyInputData.ID}
                ,{"@UserType",MyInputData.UserType}              

            };

            j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return j;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");

            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }

    }


    public DataSet INSPHome(string InspOfficerID)
    {
        /// <summary>
        /// Purpose :  This Code block used to get the count of different process application for LINK.
        /// Created by : FICS Development Team
        /// Created on : OCT 2012
        /// Change History : Bhanu : comments and try catch added
        /// In Use : YES
        /// Page :INSHome.aspx

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC3";
            int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
                ,{"@InsPectorID",InspOfficerID.ToString()}              
                
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return ds;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }
    }


    public DataSet GetAcknowledgedAppointments(CompositeDataTypes1 myProp)
    {

        /// <summary>
        /// Purpose :  This Code block 
        /// Created by : FICS Development Team
        /// Created on : Dec  2012
        /// Change History : Saroj : comments and try catch added
        /// In Use : YES
        /// Page :INSHome.aspx
        /// <summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC3";
            // int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType}, 
                {"@InsPectorID",myProp.InspOfficerID}              
                
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");


        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;
    }



    public int InsCFS_NotVisited(CompositeDataTypes1 objProp) 
    {
        /// <summary>
        /// Purpose                     : To Submit the Details When CFS Not Visited.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int j = 0;

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC4";
            int QType = 1;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",QType.ToString()}
                ,{"@ConsignmentID",objProp.ConsignmentID.ToString()} 
                ,{"@CFSRemarkNOTVisited",objProp.CFSRemarkNOTVisited.ToString()}
                ,{"@ReqNewAppDT",objProp.ReqNewAppDT.ToString()}
                ,{"@CreatedBy",objProp.Createdby.ToString()}
                ,{"@InspectionDate", objProp.InspDate.ToString()}  
                ,{"@CFSLocation",objProp.CfsLocation}
            };
            j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return j;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;

        }

    }

    public int InsSampleNotCollected(CompositeDataTypes1 objProp)
    {
        /// <summary>
        /// Purpose                     : To Submit the Details When Sample Not Collected.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int j = 0;

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "INSP_Officer_PROC4";
            int QType = 2;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",QType.ToString()}
                ,{"@ConsignmentID",objProp.ConsignmentID.ToString()}    
                ,{"@ReasonsSmplNotCol",objProp.ReasonsSmplNotCol.ToString()}
                ,{"@OthersNOT_INS",objProp.OthersNOT_INS.ToString()}               
                ,{"@CreatedBy",objProp.Createdby.ToString()}  
                ,{"@InspectionDate", objProp.InspDate.ToString()}
                ,{"@CFSLocation",objProp.CfsLocation}
            };
            j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
            return j;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    public int InsRejRecom(CompositeDataTypes1 objProp)
    {
        /// <summary>
        /// Purpose                     : To Submit the Details For Rejection Recommendation.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int j = 0;

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "INSP_Officer_PROC4";
            int QType = 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",QType.ToString()}
                ,{"@ConsignmentID",objProp.ConsignmentID}    
                ,{"@SampleNotCollected_drp",objProp .SampleNotCollected_drp}                 
                ,{"@DetNonRec_txt",objProp.DetNonRec_txt}     
                ,{"@RemSampleNotDone_txt",objProp.RemSampleNotDone_txt} 
                ,{"@RejRecomm_drp",objProp.RejRecomm_drp}  
                ,{"@CreatedBy",objProp.Createdby}  
                ,{"@InspectionDate", objProp.InspDate}
                ,{"@CFSLocation",objProp.CfsLocation}
		,{"@DiscDetails", objProp.DiscDetails}
                ,{"@RectifyRemark",objProp.RectifyRemark}
            };
            j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return j;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9999144818", ErMsg);
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    public int InsAllDetails(CompositeDataTypes1 objProp, string InspTime)
    {

        /// <summary>
        /// Purpose                     : To Submit Visual Inspection Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int j = 0;

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "INSP_Officer_PROC4";
            int QType = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",QType.ToString()}
                ,{"@ConsignmentID",objProp.ConsignmentID.ToString()}    
                ,{"@AnyRectDisc",objProp .AnyRectDisc.ToString()}                
                ,{"@InspOfficerID",objProp .InspOfficerID.ToString()}
                ,{"@RemDisc",objProp .RemDisc.ToString()} 
                ,{"@SpecialCondition",objProp.SpecialCondition.ToString()}     
                ,{"@PhysicalItemFound",objProp.PhysicalItemFound.ToString()} 
                ,{"@RemarkSpclCond",objProp.RemarkSpclCond.ToString()}  
                ,{"@Damage",objProp.Damage.ToString()}  
                ,{"@RemarksDam",objProp.RemarksDam.ToString()}  
                ,{"@Labeling",objProp.Labeling.ToString()}  
                ,{"@RemarksLabel",objProp.RemarksLabel.ToString()}  
                ,{"@RemarksPhys",objProp.RemarksPhys.ToString()}  
                ,{"@PackagingType",objProp.PackagingType.ToString()}  
                ,{"@PackagingConditions",objProp.PackagingConditions.ToString()}  
                ,{"@RemarkPackCond",objProp.RemarkPackCond.ToString()} 
                ,{"@Remarks",objProp.Remarks.ToString()}  
                ,{"@SampleCollectionDate",objProp.SampleCollectionDate.ToString()}                          
                ,{"@CreatedBy",objProp.Createdby.ToString()}  
                ,{"@InspectionDate", objProp.InspDate.ToString()} 
                ,{"@SampleCollectionTime",InspTime.ToString()}
                ,{"@NoofContainer",objProp.ContainerNo}
                ,{"@RemarksNoofContainer",objProp.ContainerNoRemarks}
                ,{"@CFSLocation",objProp.CfsLocation}
                ,{"@NotGrndCntr",objProp.NotGroundContainer}
            };
            j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            return j;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    }

    //For Lab

    public DataSet AnalysisAndLabDetailsManual(CompositeDataTypes1 objProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC4";
            int Qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()} 
                ,{"@ConsignmentID",objProp.ConsignmentID.ToString()}
                ,{"@InspOfficerID",objProp.InspOfficerID.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();

            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet AnalysisAndLabDetailsAuto(CompositeDataTypes1 objProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC4";
            int Qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()} 
                ,{"@ConsignmentID",objProp.ConsignmentID.ToString()}
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();

            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }


    public int InsertLabAuto(string portID, string[] SamID, string[] ConsID, string[] TransportMode, string DispatchDate, string InspOfficerID, string Remarks, string[] DisDate, string EndUsesRemarks)
    {
        /// <summary>
        /// Purpose                     : To Manual Laboratory Assignment For Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        int j = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC4";
            int qtype = 7;

            for (int i = 0; i < SamID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID[i]} 
               ,{"@SampleID", SamID[i]}
               ,{"@portID", portID}              
               ,{"@TransportMode", TransportMode[i]} 
               ,{"@InspOfficerID", InspOfficerID}       
               ,{"@DateDispatch", DispatchDate}  
               ,{"@Remarks", Remarks} 
               ,{"@DisDate",DisDate[i]}
               ,{"@EndUsesRemark",EndUsesRemarks}
            };
                j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }
            return j;
        }

        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }

    public DataSet BindAssignedLabGrid(string InspOfficerID, string ConsignmentID)
    {
        /// <summary>
        /// Purpose                     : To Bind Sample ID's Which Lab has Assigned For This Consignment ID.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx & SampleSubmittoLabProcess.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        string myconnection = objcon.Constring;
        int Querytype = 0;
        string SPName = "INSP_Officer_PROC4";
        int qtype = 8;
        string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspOfficerID",InspOfficerID.ToString()}
               ,{"@ConsignmentID",ConsignmentID.ToString()}
              
            };
        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }


    public int InsertLabManual(string portID, string[] SamID, string[] ConsID, string[] Lab, string[] TransportMode, string[] TestToPerform, string DispatchDate, string InspOfficerID, string Remarks, string EndUsesRemarks)
    {
        /// <summary>
        /// Purpose                     : To Manual Laboratory Assignment For Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        int j = 0;
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC4";
            int qtype = 9;

            for (int i = 0; i < SamID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@portID",portID.ToString()} 
               ,{"@ConsignmentID", ConsID[i]} 
               ,{"@SampleID", SamID[i]}                
               ,{"@LabID", Lab[i]} 
               ,{"@TransportMode", TransportMode[i]} 
               ,{"@InspOfficerID", InspOfficerID}        
               ,{"@DateDispatch", DispatchDate}       
               ,{"@TestToPerform", TestToPerform[i]} 
               ,{"@Remarks", Remarks} 
               ,{"@EndUsesRemark", EndUsesRemarks} 
            };
                j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
            }
            return j;
        }

        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
    }

    public DataSet BindDescripencyDetai(CompositeDataTypes1 objProp)
    {
        /// <summary>
        /// Purpose                     : To Bind the List Of Application(s) For Which Discrepancies Were Reported By Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ListDescVI.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC4";
            int Qtype = 10;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}, 
                {"@portID",objProp.PortId.ToString()} 
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }

        return ds;
    }


    public DataSet ViewDescripencyDetail(CompositeDataTypes1 objProp)
    {
        /// <summary>
        /// Purpose                     : To View the Descripency Detail.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ViewDescVI.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC4";
            int Qtype = 11;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}, 
                {"@portID",objProp.PortId.ToString()}, 
                {"@ConsignmentID",objProp.ConsignmentID}//line added by manzoor on 30/09/2014
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;
    }

    public DataSet BindFixedDescripencyDetail(CompositeDataTypes1 objProp)
    {


        /// <summary>
        /// Purpose                     : To List Of Application(s) For Which Discrepancies Were Fixed By CHA/Imporets.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ListDescVIfx.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC4";
            int Qtype = 12;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}, 
                {"@portID",objProp.PortId.ToString()} 
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;
    }

    public DataSet GetDiscDetails(CompositeDataTypes1 myProp)
    {

        /// <summary>
        /// Purpose :  This Code block is used to get the Discrepancy Details viewed by Inspector
        /// Created by : FICS Development Team
        /// Created on : Dec  2012
        /// Change History : Saroj : comments and try catch added
        /// In Use : YES
        /// Page :DiscVarAssgn.aspx

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC5";
            // int qtype = 3;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType}, 
                {"@InsPectorID",myProp.InspOfficerID}              
                
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");


        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }

        return ds;


    }

    public int UpdateDiscDetails(CompositeDataTypes1 myProp)
    {

        /// <summary>
        /// Purpose :  This Code block is used to Update the Inspected Discrepancy details by Inspector
        /// Created by : FICS Development Team
        /// Created on : Dec  2012
        /// Change History : Saroj : comments and try catch added
        /// In Use : YES
        /// Page :DiscVarAssgn.aspx

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        int rtnVal = 0;

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC5";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType}, 
                {"@InsPectorID",myProp.InspOfficerID} ,
                {"@rectifyRemark",myProp.RectifyRemark},
                {"@verifyRemark",myProp.VerifyRemark},
                {"@discStatus",myProp.DiscStatus},
         	{"@ConsignmentID",myProp.ConsignmentID},
		{"@CfsLocation",myProp.CfsLocation},
		{"@ItemCode",myProp.ItemCode}										
						

              
            };

            //ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outVal");

        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");


        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }

        return rtnVal;

    }

    public DataSet BindDescripencyDetaiLSearch(CompositeDataTypes1 objProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC4";
            int Qtype = 13;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}, 
                {"@portID",objProp.PortId.ToString()}, 
                {"@SCountry",objProp.Country.ToString()} ,
                {"@ConsignmentID",objProp.ConsignmentID.ToString()} ,
                {"@ImporterName",objProp.ImporterName.ToString()} ,
                {"@InspOffcerName",objProp.InspOfficerName.ToString()} ,
           
            };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }

    }

    public DataSet BindFixedDescripencyDetailSearch(CompositeDataTypes1 objProp)
    {


        /// <summary>
        /// Purpose                     : To List Of Application(s) For Which Discrepancies search Were Fixed By CHA/Imporets.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ListDescVIfx.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC4";
            //int Qtype = 12;
            int Qtype = 14;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}, 
                {"@portID",objProp.PortId.ToString()}, 
                {"@SCountry",objProp.Country.ToString()} ,
                {"@ConsignmentID",objProp.ConsignmentID.ToString()} ,
                {"@ImporterName",objProp.ImporterName.ToString()} ,
                {"@InspOffcerName",objProp.InspOfficerName.ToString()} ,
            };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return ds;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }

    }
    public DataSet GetPrdSampDtls(CompositeDataTypes1 myProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC5";

            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType}, 
                {"@ConsignmentID",myProp.ConsignmentID}               
            };
            return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }

    }
    public int GenerateSample(CompositeDataTypes1 myProp)
    {

        /// <summary>
        /// Purpose :  This Code block is used to Generate the Sample id of product by Inspector
        /// Created by : FICS Development Team
        /// Created on : Feb  2013
        /// Change History : Saroj : comments and try catch added
        /// In Use : YES
        /// Page :ApptRec.aspx

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        int rtnVal = 0;

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC1";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType}, 
                {"@InspOfficerID",myProp.InspOfficerID},
             	{"@PortId",myProp.PortId},
                {"@CfsLocation",myProp.CfsLocation},
                {"@ConsigmentID",myProp.ConsignmentID}
          
			              
            };

            rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outVal");

        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }

        return rtnVal;

    }
    public DataSet GetSampleDtls(CompositeDataTypes1 myProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC2";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType} 
                ,{"@InspOfficerID",myProp.InspOfficerID}
                ,{"@ConsignmentID",myProp.ConsignmentID}
                ,{"@CFSLoc",myProp.CfsLocation}
                 ,{"@ItemCode",myProp.ItemCode}
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return ds;

        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }

    }
    public DataSet GetSampleDtlsforSubToLab(CompositeDataTypes1 myProp)
    {
        /// <summary>
        /// Purpose : This Code block used to get the  sample details for submission to lab
        /// Created by : FICS Development Team
        /// Created on : Feb 2013
        /// Change History : Saroj : comments and try catch added
        /// In Use : YES
        /// Page : VisualInspectionEntry.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC5";
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType}
               ,{"@ConsignmentID",myProp.ConsignmentID} 
               ,{"@InsPectorID",myProp.InspOfficerID} 
               ,{"@ItemCode",myProp.ItemCode} 
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleForSumissionToLab");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }

    }

    //

    public DataSet GetAcknowledgedAppointmentsSearch(CompositeDataTypes1 myProp)
    {

        /// <summary>
        /// Purpose :  This Code block is used to get the Search Details of Acknowledged Appointments
        /// Created by : FICS Development Team
        /// Created on : Dec  2012
        /// Change History : Saroj : comments and try catch added
        /// In Use : YES
        /// Page :ApptRec.aspx
        /// <summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC3";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()} 
                ,{"@InsPectorID",myProp.InspOfficerID} 
                ,{"@HSCode",myProp.HSCode} 
                ,{"@ConsigmentID",myProp.ConsignmentID} 
                ,{"@AppointmentFromDate",myProp.AppointmentFromDate} 
                ,{"@AppointmentToDate",myProp.AppointmentToDate} 
 	        	,{"@BOE",myProp.BillofEntry}
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");


        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;
    }
    //-------------------------//
    public DataSet BindSampleforUpdateVisualInspSearch(CompositeDataTypes1 myProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC1";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()} 
                ,{"@InsPectorID",myProp.InspOfficerID} 
                ,{"@AppliedBy",myProp.AppliedBy} 
                ,{"@ConsignmentID",myProp.ConsignmentID} 
                ,{"@InspFrmDate",myProp.AppointmentFromDate} 
                ,{"@InspToDate",myProp.AppointmentToDate} 
		,{"@SampleID",myProp.SampleID}
                ,{"@BOE",myProp.BillofEntry}
              
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;

        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleforUpdateVisualInspSearch");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

    public DataSet GetDiscDetailsSearch(CompositeDataTypes1 myProp)
    {

        /// <summary>
        /// Purpose :  This Code block is used to get the Discrepancy Details viewed by Inspector
        /// Created by : FICS Development Team
        /// Created on : Dec  2012
        /// Change History : Saroj : comments and try catch added
        /// In Use : YES
        /// Page :DiscVarAssgn.aspx

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC5";
            int qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString ()}, 
                {"@InsPectorID",myProp.InspOfficerID} ,
                {"@ConsignmentID",myProp.ConsignmentID}, 
                {"@CfsLocation",myProp.CfsLocation} ,
                {"@VerFromDate",myProp.VerFrmDate} ,
                {"@VertToDate",myProp.VerToDate}               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);

        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");


        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }

        return ds;


    }

    public DataSet BindSampleListForSumissionToLabSearch(CompositeDataTypes1 myProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC3";
            int qtype = 6;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspOfficerID",myProp.InspOfficerID} 
               ,{"@ConsignmentID",myProp.ConsignmentID} 
               ,{"@AppliedBy",myProp.AppliedBy} 
 		,{"@SampleID",myProp.SampleID}
                ,{"@BOE",myProp.BillofEntry}
              
                             
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleListForSumissionToLab");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }


    public DataSet BindSampleListSubmittedToLabSearch(CompositeDataTypes1 MyProp)
    {
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC3";
            int qtype = 7; // 
            string[,] MySPValues = new string[,]
            {
               {"@Qtype",qtype.ToString()}
               ,{"@InspOfficerID",MyProp.InspOfficerID} 
               ,{"@ConsignmentID",MyProp.ConsignmentID} 
               ,{"@AppliedBy",MyProp.AppliedBy}  
		,{"@SampleID",MyProp.SampleID}
                ,{"@BOE",MyProp.BillofEntry}             
              
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindSampleListSubmittedToLab");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;

        }

    }
 
    public DataSet BindUpdatedVisualInspSearch(CompositeDataTypes1 MyProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC1";
            int qtype = 7;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InsPectorID",MyProp.InspOfficerID} 
               ,{"@ConsignmentID",MyProp.ConsignmentID} 
               ,{"@AppliedBy",MyProp.AppliedBy}
               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindUpdatedVisualInspSearch");
            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }
    }

    //Old Lab Process
    public DataSet BindSelectedLab(string PortID)
    {
        /// <summary>
        /// Purpose                     : To Bind the List Of Application(s) For Which Discrepancies Were Reported By Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : ListDescVI.aspx
        /// </summary>

        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";
            int Qtype = 5;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}, 
                {"@portID",PortID.ToString()} 
            };
            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
        return ds;
    }

    public DataSet InsertLabManual_OLD(string portID, string[] SamID, string[] ConsID, string[] Lab, string[] TransportMode, string TestToPerform, string DispatchDate, string InspOfficerID, string Remarks, string EndUsesRemarks, string LabsbySystem, string[] LabChangeReason)
    {
        /// <summary>
        /// Purpose                     : To Manual Laboratory Assignment For Inspector.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        int j = 0;
        DataSet ds = new DataSet();
        try
        {
            CommonFunction cmf = new CommonFunction();
            MyConnectionString objcon = new MyConnectionString();
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "Lab_PROCEDURE_Old_1";
            int qtype = 6;

            for (int i = 0; i < SamID.Length; i++)
            {
                string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@portID",portID.ToString()} 
               ,{"@ConsignmentID", ConsID[i]} 
               ,{"@SampleID", SamID[i]}                
               ,{"@LabID", Lab[i]} 
               ,{"@TransportMode", TransportMode[i]} 
               ,{"@InspOfficerID", InspOfficerID}        
               ,{"@DateDispatch", DispatchDate}       
               ,{"@XML_TestToPerform", TestToPerform} 
               ,{"@Remarks", Remarks} 
               ,{"@EndUsesRemark", EndUsesRemarks} 
               ,{"@LabsBySystem", LabsbySystem} 
               ,{"@LabsChangeReason", LabChangeReason[i]} 
            };
                // Commented by nandan rai date (02/12/2015) and new return type for data set //
                //j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
                ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            }
            //return j;
        }

        catch (Exception Ex)
        {
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
            //return j;
        }
        finally
        {
            cmf = null;
            objcon = null;

        }
        return ds;
    }

    //public int InsertLabManual_OLD(string portID, string[] SamID, string[] ConsID, string[] Lab, string[] TransportMode, string TestToPerform, string DispatchDate, string InspOfficerID, string Remarks, string EndUsesRemarks)
    //{
    //    /// <summary>
    //    /// Purpose                     : To Manual Laboratory Assignment For Inspector.
    //    /// Created by                  : FICS Development Team
    //    /// Created on                  : Jan 2013
    //    /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
    //    /// Page                        : UpdateVI.aspx
    //    /// </summary>

    //    int j = 0;
    //    try
    //    {
    //        CommonFunction cmf = new CommonFunction();
    //        MyConnectionString objcon = new MyConnectionString();
    //        string myconnection = objcon.Constring;
    //        int Querytype = 0; // for Query type i.e. parameter or SP
    //        string SPName = "Lab_PROCEDURE_Old_1";
    //        int qtype = 6;

    //        for (int i = 0; i < SamID.Length; i++)
    //        {
    //            string[,] MySPValues = new string[,]
    //        {
    //            {"@Qtype", qtype.ToString()}
    //           ,{"@portID",portID.ToString()} 
    //           ,{"@ConsignmentID", ConsID[i]} 
    //           ,{"@SampleID", SamID[i]}                
    //           ,{"@LabID", Lab[i]} 
    //           ,{"@TransportMode", TransportMode[i]} 
    //           ,{"@InspOfficerID", InspOfficerID}        
    //           ,{"@DateDispatch", DispatchDate}       
    //           ,{"@XML_TestToPerform", TestToPerform} 
    //           ,{"@Remarks", Remarks} 
    //           ,{"@EndUsesRemark", EndUsesRemarks} 
    //        };
    //            j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
    //        }
    //        return j;
    //    }

    //    catch (Exception Ex)
    //    {
    //        //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
    //        //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
    //        return j;
    //    }
    //    finally
    //    {
    //        cmf = null;
    //        objcon = null;

    //    }
    //}
    /// <summary>
    /// Purpose :  This Code block is used to get the Sampling Details CFS Location Wise
    /// Created by : FICS Development Team
    /// Created on : 28th March 2013
    /// Change History : Saroj : comments and try catch added
    /// In Use : YES
    /// Page :UserControl/SampDtlCFSLocWise.ascx
    /// </summary>
    /// <param name="myProp"></param>
    /// <returns>Dataset</returns>
    public DataSet GetSampDtlsCFSLocWise(CompositeDataTypes1 myProp)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();
        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC6";          
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType},
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@CfsLocation",myProp.CfsLocation},
                {"@InspOffID",myProp.InspOfficerID},
                {"@SampleIDs",myProp.ItemCode}
            
               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
           
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindUpdatedVisualInspSearch");
           
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;        
        }

        return ds;
    
    }
   
    public DataSet GetContainerDtls(CompositeDataTypes1 myProp)
    {
        /// <summary>
        /// Purpose : This code block used to Get the Container Details of Particular Consignment CFS Location Wise
        /// Created by : FICS Development Team
        /// Created on : April 2013
        /// Change History : Saroj : comments and try catch added
        /// In Use : YES
        /// Page :UpdateVI.aspx
        /// </summary>
        /// <param name="myProp"></param>
        /// <returns>Dataset</returns>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "INSP_Officer_PROC6";
            
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",myProp.QType}, 
                {"@ConsignmentID",myProp.ConsignmentID},
                {"@CfsLocation",myProp.CfsLocation}               
            };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);           
        }
        catch (Exception Ex)
        {
            email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindAppDetailsForAppointinInspOfficer");
           
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;           

        }

        return ds;
    
    }
	 public int InsertInspPrdDetails(string xmlData)
    {
        /// <summary>
        /// Purpose                     : To Submit Visual Inspection Details.
        /// Created by                  : FICS Development Team
        /// Created on                  : Jan 2013
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
        /// Page                        : UpdateVI.aspx
        /// </summary>

        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        int j = 0;

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0;
            string SPName = "INSP_Officer_PROC4";
            int QType = 4;
            string[,] MySPValues = new string[,]
            {
                {"@Qtype",QType.ToString()},
                {"@XmlData",xmlData}
               
            };
            j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
            return j;
        }
        catch (Exception Ex)
        {
            string ErMsg = Ex.Message.ToString();
            //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
            //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
            return j;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
        }
    
    }

     public DataSet Search(string Qtype, string ConsignmentID, string Sampleid, string IECode, string ImpName, string Country, string Product, string HSCode, string BOE, string CHA, string NOC, string InspID)
     {
         DataSet ds = new DataSet();
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         email = new Email();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "INSP_HomeSearch";
             //int QType = 1;
             string[,] MySPValues = new string[,]
           {
               {"@Qtype",Qtype},
               {"@ConsignmentID",ConsignmentID},
               {"@IECode",IECode},
               {"@IMPName",ImpName},
               {"@Country",Country},
               {"@Product",Product},
               {"@HSCode",HSCode},
               {"@BOE",BOE},
               {"@CHAName",CHA},
               {"@sampleId",Sampleid},
               {"@InspID", InspID},
               {"@NOCNo",NOC}//******Added By Jitendra as on 30.10.2015
           };
             return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         }
         catch (Exception Ex)
         {
             string Msg = Ex.Message.ToString();
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return ds = null;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
             ds.Dispose();
             ds = null;
         }

     }

     // Reject Recommendation Clarification

     public DataSet RejRecommClarification(string CreatedBy)
     {
         DataSet ds = new DataSet();
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         email = new Email();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "RejectRecomm_Clarification";
             int QType = 2;
             string[,] MySPValues = new string[,]
           {
               {"@Qtype",QType.ToString() },
               {"@CreatedBy",CreatedBy},
              
              
           };
             return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         }
         catch (Exception Ex)
         {
             //string Msg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return ds = null;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
             ds.Dispose();
             ds = null;
         }

     }


     public int UpdateRejRecommClarification(string Remark, string Doc, string id, string ConsignmentId, string Itemcode)
     {


         cmf = new CommonFunction();
         objcon = new MyConnectionString();
         email = new Email();
         int j = 0;

         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0;
             string SPName = "RejectRecomm_Clarification";
             int QType = 3;
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",QType.ToString()},
                {"@Remark",Remark},
                {"@RequiredDoc",Doc},
               {"@UniqueId",id},
                {"@ConsignmentId",ConsignmentId},
               {"@Itemcode",Itemcode}
               
            };
             j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
             return j;
         }
         catch (Exception Ex)
         {
             string ErMsg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
             return j;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
         }

     }


     // Reject Recommendation Assignments

     public DataSet GetRejRecAppointment(string InspID)
     {
         DataSet ds = new DataSet();
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         email = new Email();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "RejectRecomm_Clarification";
             int QType = 6;
             string[,] MySPValues = new string[,]
           {
               {"@Qtype",QType.ToString() },
               {"@Inspector",InspID},
              
              
           };
             return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         }
         catch (Exception Ex)
         {
             //string Msg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return ds = null;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
             ds.Dispose();
             ds = null;
         }

     }


     public DataSet GetRejRecProduct(string Inspector, string ConsignmentID, string CFSLocation, string Itemcodes)
     {
         DataSet ds = new DataSet();
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         email = new Email();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "RejectRecomm_Clarification";
             int QType = 7;
             string[,] MySPValues = new string[,]
           {
               {"@Qtype",QType.ToString() },
               {"@Inspector",Inspector},
                {"@ConsignmentID",ConsignmentID},
                 {"@CFSLocation",CFSLocation},
                 {"@ItemCodes",Itemcodes},
              
              
           };
             return ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         }
         catch (Exception Ex)
         {
             //string Msg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return ds = null;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
             ds.Dispose();
             ds = null;
         }

     }

     public int CFS_NOT_Visited(string ConsignmentID, string Remark, string InspectionDate, string CreatedBy, string CFSLocation, string itemCode)
     {
         cmf = new CommonFunction();
         objcon = new MyConnectionString();
         email = new Email();
         int j = 0;

         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "RejectRecomm_Clarification";
             int QType = 8;
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",QType.ToString()}
                ,{"@ConsignmentId",ConsignmentID} 
                ,{"@Remark",Remark}
                ,{"@InspectionDate",InspectionDate}
                ,{"@CreatedBy",CreatedBy}
                ,{"@CFSLocation",CFSLocation} 
                 ,{"@ItemCode",itemCode} 
               
            };
             j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@output");
             return j;
         }
         catch (Exception Ex)
         {
             string ErMsg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
             return j;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;

         }

     }


     public int VI_NOT_DONE(string ConsignmentID, string ReasonsSmplNotCol, string OthersNOT_INS, string InspectionDate, string CreatedBy, string CFSLocation, string itemCode)
     {
         cmf = new CommonFunction();
         objcon = new MyConnectionString();
         email = new Email();
         int j = 0;

         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "RejectRecomm_Clarification";
             int QType = 9;
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",QType.ToString()}
                ,{"@ConsignmentId",ConsignmentID} 
                ,{"@ReasonsSmplNotCol",ReasonsSmplNotCol}
                ,{"@OthersNOT_INS",OthersNOT_INS}
                ,{"@InspectionDate",InspectionDate}
                ,{"@CreatedBy",CreatedBy} 
                 ,{"@CFSLocation",CFSLocation} 
                 ,{"@ItemCode",itemCode}
               
            };
             j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@output");
             return j;
         }
         catch (Exception Ex)
         {
             string ErMsg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
             return j;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;

         }

     }


     public int GererateSampleID(string ConsignmentID, string CFSLocation, string itemCode, string port, string inspector)
     {

         cmf = new CommonFunction();
         objcon = new MyConnectionString();
         email = new Email();
         int i = 0;

         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "RejectRecomm_Clarification";
             int qtype = 14;//3, INSP_Officer
             string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()}
               
                ,{"@ConsignmentId",ConsignmentID}
                ,{"@CFSLocation",CFSLocation}
                ,{"@ItemCodes",itemCode}
                
                ,{"@Inspector",inspector}
                ,{"@PortId",port}
                
            
                
            };


             //MyInputData.RCMCApplNo = Convert.ToString(cmf.Execute_InsUpSPQuery(myconnection,Querytype,SPName,MySPValues,""));
             // return MyInputData;

             i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@output");
             return i;
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InsertSampleID");

             return i;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;

         }

     }

    //For Lab Freezing
     public DataSet CheckLabSelectionLog(string AppID, string InsId)
     {
         /// <summary>
         /// Purpose                     : To Bind the List Of Application(s) For Which Discrepancies Were Reported By Inspector.
         /// Created by                  : FICS Development Team
         /// Created on                  : Jan 2013
         /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
         /// Page                        : ListDescVI.aspx
         /// </summary>

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         email = new Email();
         DataSet ds = new DataSet();

         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "Lab_PROCEDURE_Old_1";
             int Qtype = 13;
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",Qtype.ToString()}, 
                {"@ConsignmentID",AppID}, 
                {"@InspOfficerID",InsId} 
              
            };
             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in INS-WCF Layer.", Ex.ToString());
             //email.SendSMS("", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
         }
         return ds;
     }

     public int InsertLabSelection(string ConsID, string Lab, string InspOfficerID, string IP, string PortID)
     {
         /// <summary>
         /// Purpose                     : To Manual Laboratory Assignment For Inspector.
         /// Created by                  : FICS Development Team
         /// Created on                  : Jan 2013
         /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
         /// Page                        : UpdateVI.aspx
         /// </summary>

         int j = 0;
         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "Lab_PROCEDURE_Old_1";
             int qtype = 14;


             string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
              
               ,{"@ConsignmentID", ConsID} 
                        
               ,{"@LabID", Lab} 
               
               ,{"@InspOfficerID", InspOfficerID}        
               ,{"@IP", IP} 
               ,{"@portID", PortID}
               
            };
             j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");

             return j;
         }

         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return j;
         }
         finally
         {
             cmf = null;
             objcon = null;

         }
     }


    //For Shelf Life Calc.
     public DataSet BindPrdforUpdateDates(string InsID, string ConsId, string SampleID)
     {
         /// <summary>
         /// Purpose : This Code block used update the visual inspection details.
         /// Created by : FICS Development Team
         /// Created on : OCT 2012
         /// Change History : Bhanu : comments and try catch added
         /// In Use : YES
         /// Page : updatevisualInsp.aspx 
         /// </summary>

         cmf = new CommonFunction();
         objcon = new MyConnectionString();
         email = new Email();
         DataSet ds = new DataSet();

         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "INSP_Officer_PROC1";
             int qtype = 8;//4,INSP_Officer
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
                ,{"@InsPectorID",InsID.ToString()} 
                ,{"@ConsigmentID",ConsId.ToString()}
                ,{"@SampleID",SampleID.ToString()}
            };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function BindAppforUpdateVisualInsp");
             return ds;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
             ds.Dispose();
             ds = null;
         }

     }

     public int Insert_LabelsDate_Log(string ConsId, string SampleId, string ManfDateOld, string ManfDateNew, string ExpDateOld, string ExpDateNew, string CreatedBy, string Filename, string Remark)
     {
         /// <summary>
         /// Purpose                     : To Submit Visual Inspection Details.
         /// Created by                  : FICS Development Team
         /// Created on                  : Jan 2013
         /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Altaf on Jan 2013.
         /// Page                        : UpdateVI.aspx
         /// </summary>

         cmf = new CommonFunction();
         //DATAUTILITY Du = new DATAUTILITY();
         objcon = new MyConnectionString();
         email = new Email();
         int j = 0;

         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0;
             string SPName = "INSP_Officer_PROC1";
             int QType = 9;
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",QType.ToString()}
                ,{"@ConsigmentID",ConsId}
                ,{"@SampleID",SampleId}
                ,{"@ManfDate_Old",ManfDateOld}
                ,{"@ManfDate_New",ManfDateNew}
                ,{"@BBDate_Old",ExpDateOld}
                ,{"@BBDate_New",ExpDateNew}
                ,{"@CreatedBy",CreatedBy}
                ,{"@FileName",Filename}
                ,{"@Remarks",Remark}
                               
            };
             j = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
             return j;
         }
         catch (Exception Ex)
         {
             string ErMsg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMS("9582460757", "A transport level Error has occurred in FICS while executing the INS-WCF function InspectionLog");
             return j;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
         }
     }

     public int ForwardSecondSample(string portID, string[] SamID, string[] ConsID, string[] Lab, string[] TransportMode, string TestToPerform, string DispatchDate, string InspOfficerID, string Remarks, string EndUsesRemarks, string LabsbySystem, string[] LabChangeReason)
     {


         int j = 0;
         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "Lab_PROCEDURE_Old_1";
             int qtype = 17;

             for (int i = 0; i < SamID.Length; i++)
             {
                 string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@portID",portID.ToString()} 
               ,{"@ConsignmentID", ConsID[i]} 
               ,{"@SampleID", SamID[i]}                
               ,{"@LabID", Lab[i]} 
               ,{"@TransportMode", TransportMode[i]} 
               ,{"@InspOfficerID", InspOfficerID}        
               ,{"@DateDispatch", DispatchDate}       
               ,{"@XML_TestToPerform", TestToPerform} 
               ,{"@Remarks", Remarks} 
               ,{"@EndUsesRemark", EndUsesRemarks} 
               ,{"@LabsBySystem", LabsbySystem} 
               ,{"@LabsChangeReason", LabChangeReason[i]} 
            };
                 j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@OutVal");
             }
             return j;
         }

         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return j;
         }
         finally
         {
             cmf = null;
             objcon = null;

         }
     }


     // Application Assigned to TO for Scrutiny

     public DataSet BindApplicationForScrutiny(string InspectorID)
     {
         cmf = new CommonFunction();
         objcon = new MyConnectionString();
         email = new Email();
         DataSet ds = new DataSet();

         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AssignRole_TO";
             int qtype = 15;//4,INSP_Officer
             string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()} 
               // ,{"@Inspector",InspectorID} 
                
            };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {

             return ds;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
             ds.Dispose();
             ds = null;
         }

     }

    public DataSet BindApplicationForScrutiny_AO(string InspectorID)
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AssignRole_TO";
            int qtype = 20;//4,INSP_Officer
            string[,] MySPValues = new string[,]
           {
                {"@Qtype",qtype.ToString()}
                ,{"@Inspector",InspectorID} 

           };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {

            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }

    }

    public DataSet BindApplicationForScrutiny_BHQ()
    {
        cmf = new CommonFunction();
        objcon = new MyConnectionString();
        email = new Email();
        DataSet ds = new DataSet();

        try
        {
            string myconnection = objcon.Constring;
            int Querytype = 0; // for Query type i.e. parameter or SP
            string SPName = "AssignRole_TO";
            int qtype = 15;//4,INSP_Officer
            string[,] MySPValues = new string[,]
           {
                {"@Qtype",qtype.ToString()}
               // ,{"@Inspector",InspectorID}

           };

            ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
            return ds;
        }
        catch (Exception Ex)
        {

            return ds;
        }
        finally
        {
            cmf = null;
            objcon = null;
            email = null;
            ds.Dispose();
            ds = null;
        }

    }

    public DataSet BindApplicationForScrutinySearch(string AppId, string BOE, string Inspector)
     {
         cmf = new CommonFunction();
         objcon = new MyConnectionString();
         email = new Email();
         DataSet ds = new DataSet();

         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AssignRole_TO";
             int qtype = 8;//4,INSP_Officer
             string[,] MySPValues = new string[,]
            {
                 {"@Qtype",qtype.ToString()},
                {"@ConsignmentID",AppId} 
                ,{"@BOE",BOE} 
                ,{"@Inspector",Inspector} 
                
            };

             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {

             return ds;
         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
             ds.Dispose();
             ds = null;
         }

     }



     public int TO_DenyApplication(string ConsignmentID, string InspOfficerID, string INS_Remark)
     {


         int j = 0;
         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AssignRole_TO";
             int qtype = 9;


             string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID} 
               ,{"@Inspector", InspOfficerID} 
               ,{"@INS_Remark", INS_Remark}                
               
            };
             j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");

             return j;
         }

         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return j;
         }
         finally
         {
             cmf = null;
             objcon = null;

         }
     }


     public int CheckRecalledApp(string Qtype, string ConsignmentID)
     {


         int j = 0;
         try
         {
             CommonFunction cmf = new CommonFunction();
             MyConnectionString objcon = new MyConnectionString();
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AssignRole_TO";



             string[,] MySPValues = new string[,]
            {
                {"@Qtype", Qtype.ToString()}
               ,{"@ConsignmentID",ConsignmentID} 
               
            };
             j = j + cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");

             return j;
         }

         catch (Exception Ex)
         {
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMS("9210763748", "A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
             return j;
         }
         finally
         {
             cmf = null;
             objcon = null;

         }
     }

    #region *******************Added By Jitendra as on 23.06.2015***************//

     public DataSet BindListNOC(string InspOfficerID)
     {

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "INSP_Officer_PROC6";
         int qtype = 5;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspOffID",InspOfficerID}
              
                    
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
     public DataSet SearchBindListNOC(CompositeDataTypes1 MyProp)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "INSP_Officer_PROC6";
         int qtype = 6;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {

                 {"@Qtype",qtype.ToString()}
                , {"@InspOffID",MyProp.InspOfficerID}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@AppliedBy",MyProp.AppliedBy}
                , {"@InspectedBy",MyProp.InspectedBy}                
                , {"@SourceC",MyProp.Country}
                , {"@FromDate",MyProp.AppliedFDate}
                , {"@ToDate",MyProp.AppliedTDate}
		        ,{"@BillofEntry",MyProp.BillofEntry}
               
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
     public DataSet BindNOCForm(string AppID, string HSCode, string BOE, string ItemCode, string Sr_Num, string InspOfficerID)
     {
         // Function to retrieve the list of Applications for issue NOC. 
         // This function has been used on page: FSSAI_AO/NOC.aspx in subfunction named: BindNOCForm().

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "INSP_Officer_PROC6";
         int qtype = 7;//Auth_Officer 36
         string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",AppID.ToString()}
                , {"@HSCODE",HSCode.ToString()}
                , {"@BillofEntry",BOE.ToString()}
                , {"@ItemCode",ItemCode}
                , {"@Sr_Num",Sr_Num}
                , {"@InspOffID",InspOfficerID}
                
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
     public int SentSampForClarification(CompositeDataTypes1 myProp)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int rtnVal = 0;
         try
         {
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE22";

             string[,] MySPValues = new string[,]
           {              
               {"@Qtype",myProp.QType},
               {"@sampId",myProp.SampleID},
               {"@labCode",myProp.LabCode},
               {"@labId",myProp.LabID},               
               {"@RmkByTO",myProp.Remark}                              
           };
             rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@outParam");


         }

         catch (Exception Ex)
         {
             string Msg = Ex.Message.ToString();
             //email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             //email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function ApprovedCHAView");
         }

         finally
         {
             cmf = null;
             objcon = null;
         }

         return rtnVal;


     }
     public int RecommTONOC_NCC(string ConsID, string SampleID, string Status, string Remark, string InspOffID)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "INSP_Officer_PROC6";
         int qtype = 8;//Auth_Officer, 107
         int i = 0;
         try
         {
             string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID} 
               ,{"@SampleIDs", SampleID} 
               ,{"@Status", Status}       
               ,{"@RemarksByTO", Remark} 
               ,{"@InspOffID",InspOffID}
            };
             i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
             return i;
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
             return i;

         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
         }
     }
     public DataSet BindListSampleForNOC(string InspOfficerID)
     {

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "INSP_Officer_PROC6";
         int qtype = 9;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {
                {"@Qtype",qtype.ToString()}
               ,{"@InspOffID",InspOfficerID}
              
                    
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
     public DataSet SearchSampleListForNOC(CompositeDataTypes1 MyProp)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "INSP_Officer_PROC6";
         int qtype = 10;// 35 ,Auth_Officer
         string[,] MySPValues = new string[,]
            {

                 {"@Qtype",qtype.ToString()}
                , {"@InspOffID",MyProp.InspOfficerID}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@AppliedBy",MyProp.AppliedBy}
                , {"@InspectedBy",MyProp.InspectedBy}                
                , {"@SourceC",MyProp.Country}
                , {"@FromDate",MyProp.AppliedFDate}
                , {"@ToDate",MyProp.AppliedTDate}
		        ,{"@BillofEntry",MyProp.BillofEntry}
               
            };
         DataSet ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
         return ds;
     }
     public int InsertNOCLOG(string IPADDRESS, string USER, string BTN_CLICK, string CONSIGNMENTID, string BOE, string ITEMCODE, string STATUS, string REMARK)
     {
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 9;//Auth_Officer, 107
         int i = 0;
         try
         {
             string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
                ,{"@IPADDRESS", IPADDRESS} 
                ,{"@USER", USER} 
                ,{"@BTN_CLICK", BTN_CLICK} 
                ,{"@ConsignmentID", CONSIGNMENTID} 
                ,{"@BillofEntry" ,BOE} 
                ,{"@ItemCode",ITEMCODE} 
                ,{"@NOCStatus", STATUS} 
                ,{"@Remark", REMARK} 

               

            };
             i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "");
             return i;

         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindWaitPaymentAppSSearch");
             return i;

         }
         finally
         {
             cmf = null;
             objcon = null;
             email = null;
         }
     }


     /// <summary>
     /// Purpose : 
     /// Created by : FICS Development Team
     /// Created on : Mar 2015
     /// 
     /// Change History : Comments added by Jitendra on March,2015.
     /// </summary>
     public int IssueNOC(string ConsID, string HSCode, string BillofEntry, string ReportReceivedOn, string NOCStatus, string Remark, string NOCBy, string ItemCode)
     {
         // Function to Proccess Application for NOC. 
         // This function has been used on page: FSSAI_AO/NOC_TO.aspx in subfunction named: ProcessNOC().

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         string myconnection = objcon.Constring;
         int Querytype = 0; // for Query type i.e. parameter or SP
         string SPName = "AO_PROCEDURE14";
         int qtype = 3;//Auth_Officer,37
         string[,] MySPValues = new string[,]
            {
                {"@Qtype", qtype.ToString()}
               ,{"@ConsignmentID", ConsID} 
               ,{"@HSCODE", HSCode} 
               ,{"@BillofEntry", BillofEntry} 
               ,{"@ReportReceivedOn", ReportReceivedOn}       
               ,{"@NOCStatus", NOCStatus}       
               ,{"@Remark", Remark} 
               ,{"@AOID",NOCBy}
               ,{"@ItemCode",ItemCode}
               
            };
         int i = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
         return i;
     }
     public DataSet BindUserDetailsForMailMsg(string AppID)
     {
         /// <summary>
         /// Purpose : To Bind the details for the users which applid for NOC
         /// Created by : FICS Development Team
         /// Created on : Mar 2015
         /// 
         /// Change History : Jitendra : Comments and try catch added
         /// In Use : YES
         /// Page : usercontorl : Multiple pages
         /// </summary>

         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         DataSet ds = new DataSet();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "AO_PROCEDURE18";
             int qtype = 9;//40,Auth_Officer
             string[,] MySPValues = new string[,]
        {
              {"@Qtype",qtype.ToString()}
            , {"@ConsignmentID",AppID.ToString()}          
        };
             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
             return ds;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
         }
     }
     /// <summary>
     /// Purpose : 
     /// Created by : FICS Development Team
     /// Created on : MAR 2015
     /// 
     /// Change History : Comments added by JITENDRA on MAR 2015.
     /// </summary>BindListNOC

     public DataSet BindNOCCerificate(string AppID, string HSCode, string BOE, string ItemCode)
     {



         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         DataSet ds = new DataSet();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "INSP_Officer_PROC6";
             int qtype = 11;//40,Auth_Officer
             string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@ConsignmentID",AppID.ToString()}
                , {"@HSCODE",HSCode.ToString()}
                , {"@BillofEntry",BOE.ToString()}
                , {"@ItemCode",ItemCode.ToString()}
               
            };
             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindNOCCerificate");
             return ds;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
         }
     }
     public DataSet BindApprovedNOC(string InspID)
     {
         DataSet ds = new DataSet();
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         email = new Email();
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "INSP_Officer_PROC6";
             int qtype = 12; // Auth_Officer, 38
             string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@InspOffID",InspID.ToString()}                            
            };
             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindApprovedNOC");
             return ds;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
         }


     }
     public DataSet SearchBindApprovedNOC(CompositeDataTypes1 MyProp)
     {
         DataSet ds = new DataSet();
         CommonFunction cmf = new CommonFunction();
         MyConnectionString objcon = new MyConnectionString();
         email = new Email();

         try
         {

             string myconnection = objcon.Constring;
             int Querytype = 0; // for Query type i.e. parameter or SP
             string SPName = "INSP_Officer_PROC6";
             int qtype = 13;
             string[,] MySPValues = new string[,]
            {
                  {"@Qtype",qtype.ToString()}
                , {"@InspOffID",MyProp.InspOfficerID}
                , {"@ConsignmentID",MyProp.ConsignmentID}
                , {"@SourceC",MyProp.Country}
                , {"@FromDate",MyProp.AppliedFDate}
                , {"@ToDate",MyProp.AppliedTDate} 
 		        , {"@BillofEntry",MyProp.BillofEntry}               
            };
             ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
             return ds;
         }
         catch (Exception Ex)
         {
             email.Mail("fics@fssai.gov.in", "Error Occourred in AO-WCF Layer.", Ex.ToString());
             email.SendSMSWCF("A transport level Error has occurred in FICS while executing the AO-WCF function BindApprovedNOC");
             return ds = null;
         }
         finally
         {
             cmf = null;
             objcon = null;
             ds.Dispose();
             ds = null;
         }
     }

     public bool CheckSampleStatus(string Sampleid)
     {
         cmf = new CommonFunction();
         objcon = new MyConnectionString();
         int rtnVal = 0;
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0;
             string SPName = "INSP_Officer_PROC6";
             string[,] MySPValues = new string[,]
            {
                {"@Qtype","14"},
                {"@SampleIDs",Sampleid},
              
            };
             rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
             if (rtnVal > 0)
             {
                 return true;
             }
             else
             {
                 return false;
             }

         }
         catch (Exception Ex)
         {
             return false;
         }
         finally
         {
             cmf = null;
             objcon = null;
         }
     }
    #endregion

     public bool CheckSampleRecondedNOCStatus(string Sampleid)
     {
         cmf = new CommonFunction();
         objcon = new MyConnectionString();
         int rtnVal = 0;
         try
         {
             string myconnection = objcon.Constring;
             int Querytype = 0;
             string SPName = "INSP_Officer_PROC6";
             string[,] MySPValues = new string[,]
            {
                {"@Qtype","17"},
                {"@SampleIDs",Sampleid},
              
            };
             rtnVal = cmf.Execute_InsUpSPQuery(myconnection, Querytype, SPName, MySPValues, "@ReturnValue");
             if (rtnVal > 0)
             {
                 return true;
             }
             else
             {
                 return false;
             }

         }
         catch (Exception Ex)
         {
             return false;
         }
         finally
         {
             cmf = null;
             objcon = null;
         }
     }

    public DataSet BindPortName(string portID)
    {
        DataSet ds = new DataSet();
        CommonFunction cmf = new CommonFunction();
        MyConnectionString objcon = new MyConnectionString();
        string myconnection = objcon.Constring;
        int Querytype = 0;  //for Query type i.e. parameter or SP
        string SPName = "AssignRole_TO";
        int qtype = 16;
        string[,] MySPValues = new string[,]
        {
                    {"@Qtype",qtype.ToString()}
                    ,{"@portID",portID.ToString()}

        };


        ds = cmf.Execute_DSSPQuery(myconnection, Querytype, SPName, MySPValues);
        return ds;
    }

}
