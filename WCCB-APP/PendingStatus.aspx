<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PendingStatus.aspx.cs" Inherits="PendingStatus" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<title>Untitled Document</title>
<style>
body{
	font-family:Arial, Helvetica, sans-serif;
	font-size:12px;
	color:#000000;	
	background-color: #D3D3D3;
	margin:0px;
	padding:0px;
}
.firsthd{
font-family:Arial, Helvetica, sans-serif;
font-size:14px;
color:#ffffff;
font-weight:bold;
}
.sechd{
	font-family:Arial, Helvetica, sans-serif;
	font-size:14px;
	color:#000000;
}
.ntxt{
font-family:Arial, Helvetica, sans-serif;
font-size:12px;
color:#4B4B4B;
}
.style2 {
	color: #974B00;
	font-weight: bold;
}
.txtbl{
font-family:Arial, Helvetica, sans-serif;
	font-size:12px;
	color:#ffffff;
}
.txtrd{
font-family:Arial, Helvetica, sans-serif;
	font-size:12px;
	color:#ffffff;
}
.txtyelo{
	font-family:Arial, Helvetica, sans-serif;
	font-size:12px;
	color:#000000;
}
tr td{
margin:0px;
padding:0px;
border-right:1px solid #e4e4e4;
border-left:1px solid #e4e4e4;
border-bottom:1px solid #e4e4e4;
padding:5px;


}

</style>
</head>
<body>
<table width="900" border="0" align="center" cellpadding="1" cellspacing="1" bgcolor="#FFFFFF" style="border:1px solid #366B85;">
  <tr>
<td width="734" colspan="7" valign="top" class="ntxt" style="border:none;" ><strong><em>Dear Sir/Madam <br />
            <br />
    Greetings...!!!</em></strong><br />
    <br />
          <strong><em>List of Pending Applications for NOC/NCC Generation for last 48 hours as on 14/02/2014 (Friday)</em></strong></td>
  </tr>
  <tr>
    <td colspan="7" valign="top" height="7" style="border:none;"  ></td>
  </tr>
  
  <tr>
    <td colspan="7" valign="top" style="border:none;" >
    <div style=" width:1000px;height:1000px; "><%-- overflow:auto;--%>
    <table width="3000" border="0" cellpadding="0" cellspacing="0" style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;" >

      <tbody>
        <tr style="height:20px; background-color:#0E386B; color:white;font-family: 'Calibri',Times,serif;
font-size:10pt;">
          <td width="455" colspan="2" rowspan="2" style="color:white;font-family: 'Calibri',Times,serif;
font-size:10pt;"><div align="center"><strong>Application Stages</strong></div></td>
          <td width="377" colspan="5" style="border-right:1px solid #ffffff;color:white;font-family: 'Calibri',Times,serif;
font-size:10pt;"><div align="center"><strong>Chennai</strong></div></td>
          <td width="320" colspan="5" valign="bottom" style="border-right:1px solid #ffffff;color:white;font-family: 'Calibri',Times,serif;
font-size:10pt;"><div align="center"><strong>Cochin</strong></div></td>
          <td width="320" colspan="5" valign="bottom" style="border-right:1px solid #ffffff;color:white;font-family: 'Calibri',Times,serif;
font-size:10pt;"><div align="center"><strong>Delhi</strong></div></td>
          <td width="320" colspan="5" valign="bottom" style="border-right:1px solid #ffffff;color:white;font-family: 'Calibri',Times,serif;
font-size:10pt;"><div align="center"><strong>Haldia</strong></div></td>
          <td width="320" colspan="5" valign="bottom"><div align="center"><strong>Kolkata</strong></div></td>
           <td width="320" colspan="5" valign="bottom"><div align="center"><strong>Kolkata air</strong></div></td>
            <td width="320" colspan="5" valign="bottom"><div align="center"><strong>Mumbai air cargo</strong></div></td>
             <td width="320" colspan="5" valign="bottom"><div align="center"><strong>Mumbai sea port</strong></div></td>
              <td width="320" colspan="5" valign="bottom"><div align="center"><strong>Mumbai JNPT</strong></div></td>
        </tr>
        <tr>
          <td width="377" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Opening Data</strong></div></td>
          <td width="377" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Today</strong></div></td>
          <td width="377" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total</strong></div></td>
          <td width="377" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Processed Today</strong></div></td>
          <td width="377" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;border-right:1px solid #5099EB;" ><div align="center"><strong>Total Pending</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Opening Data</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Processed Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;border-right:1px solid #5099EB;" ><div align="center"><strong>Total Pending</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Opening Data</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Processed Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;border-right:1px solid #5099EB;" ><div align="center"><strong>Total Pending</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Opening Data</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Processed Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4Bborder-right:1px solid #5099EB;"><div align="center"><strong>Total Pending</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Opening Data</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Processed Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total Pending</strong></div></td>
<td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Opening Data</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Processed Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total Pending</strong></div></td>
<td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Opening Data</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Processed Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total Pending</strong></div></td>
<td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Opening Data</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Processed Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total Pending</strong></div></td>
<td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Opening Data</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Processed Today</strong></div></td>
          <td width="320" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Total Pending</strong></div></td>
        </tr>
        <tr style="font-family:Arial, Helvetica, sans-serif;font-size:12px;color:#4B4B4B;">
          <td width="455" rowspan="6" valign="top" style="color:#710000;font-family: 'Calibri',Times,serif;
font-size:10pt;
"><strong>Before Generation of Sample ID</strong></td>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;" >Consignment Applications</td>
          <td width="377">DtApp[0][1]</td>
          <td width="377">DtApp[0][2] </td>
          <td width="377">DtApp[0][3] </td>
          <td width="377">DtApp[0][4] </td>
          <td width="377"> DtApp[0][5]</td>
          <td width="320" valign="bottom"> DtApp[1][1]</td>
          <td width="320" valign="bottom">DtApp[1][2] </td>
          <td width="320" valign="bottom">DtApp[1][3] </td>
          <td width="320" valign="bottom"> DtApp[1][4]</td>
          <td width="320" valign="bottom"> DtApp[1][5]</td>
          <td width="320" valign="bottom">DtApp[2][1] </td>
          <td width="320" valign="bottom">DtApp[2][2] </td>
          <td width="320" valign="bottom">DtApp[2][3] </td>
          <td width="320" valign="bottom">DtApp[2][4] </td>
          <td width="320" valign="bottom">DtApp[2][5] </td>
          <td width="320" valign="bottom">DtApp[3][1] </td>
          <td width="320" valign="bottom">DtApp[3][2] </td>
          <td width="320" valign="bottom"> DtApp[3][3]</td>
          <td width="320" valign="bottom">DtApp[3][4] </td>
          <td width="320" valign="bottom">DtApp[3][5] </td>
          <td width="320" valign="bottom"> DtApp[4][1]</td>
          <td width="320" valign="bottom">DtApp[4][2] </td>
          <td width="320" valign="bottom"> DtApp[4][3]</td>
          <td width="320" valign="bottom">DtApp[4][4] </td>
          <td width="320" valign="bottom"> DtApp[4][5]</td>
           <td width="320" valign="bottom"> DtApp[5][1]</td>
          <td width="320" valign="bottom">DtApp[5][2] </td>
          <td width="320" valign="bottom"> DtApp[5][3]</td>
          <td width="320" valign="bottom"> DtApp[5][4]</td>
          <td width="320" valign="bottom">DtApp[5][5] </td>
            <td width="320" valign="bottom">DtApp[6][1] </td>
          <td width="320" valign="bottom"> DtApp[6][2]</td>
          <td width="320" valign="bottom">DtApp[6][3] </td>
          <td width="320" valign="bottom">DtApp[6][4] </td>
          <td width="320" valign="bottom">DtApp[6][5] </td>
            <td width="320" valign="bottom">DtApp[7][1] </td>
          <td width="320" valign="bottom">DtApp[7][2] </td>
          <td width="320" valign="bottom">DtApp[7][3] </td>
          <td width="320" valign="bottom"> DtApp[7][4]</td>
          <td width="320" valign="bottom"> DtApp[7][5]</td>
            <td width="320" valign="bottom">DtApp[8][1] </td>
          <td width="320" valign="bottom">DtApp[8][2] </td>
          <td width="320" valign="bottom">DtApp[8][3] </td>
          <td width="320" valign="bottom"> DtApp[8][4]</td>
          <td width="320" valign="bottom">DtApp[8][5] </td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Application sent for Clarification to CHA/Importer</td>
          <td width="377">DtAppClr[0][1] </td>
          <td width="377">DtAppClr[0][2] </td>
          <td width="377">DtAppClr[0][3] </td>
          <td width="377">DtAppClr[0][4] </td>
          <td width="377">DtAppClr[0][5] </td>
          <td width="320" valign="bottom">DtAppClr[1][1] </td>
          <td width="320" valign="bottom">DtAppClr[1][2] </td>
          <td width="320" valign="bottom"> DtAppClr[1][3]</td>
          <td width="320" valign="bottom">DtAppClr[1][4] </td>
          <td width="320" valign="bottom">DtAppClr[1][5] </td>
          <td width="320" valign="bottom">DtAppClr[2][1] </td>
          <td width="320" valign="bottom">DtAppClr[2][2]  </td>
          <td width="320" valign="bottom">DtAppClr[2][3]  </td>
          <td width="320" valign="bottom">DtAppClr[2][4]  </td>
          <td width="320" valign="bottom"> DtAppClr[2][5] </td>
          <td width="320" valign="bottom"> DtAppClr[3][1] </td>
          <td width="320" valign="bottom"> DtAppClr[3][2]</td>
          <td width="320" valign="bottom">DtAppClr[3][3] </td>
          <td width="320" valign="bottom">DtAppClr[3][4] </td>
          <td width="320" valign="bottom">DtAppClr[3][5] </td>
          <td width="320" valign="bottom"> DtAppClr[4][1]</td>
          <td width="320" valign="bottom"> DtAppClr[4][2] </td>
          <td width="320" valign="bottom">  DtAppClr[4][3]</td>
          <td width="320" valign="bottom">  DtAppClr[4][4]</td>
          <td width="320" valign="bottom"> DtAppClr[4][5] </td>
          <td width="320" valign="bottom">DtAppClr[5][1] </td>
          <td width="320" valign="bottom">DtAppClr[5][2] </td>
          <td width="320" valign="bottom">DtAppClr[5][3] </td>
          <td width="320" valign="bottom">DtAppClr[5][4] </td>
          <td width="320" valign="bottom">DtAppClr[5][5] </td>
            <td width="320" valign="bottom">DtAppClr[6][1] </td>
          <td width="320" valign="bottom">DtAppClr[6][2] </td>
          <td width="320" valign="bottom"> DtAppClr[6][3]</td>
          <td width="320" valign="bottom"> DtAppClr[6][4]</td>
          <td width="320" valign="bottom"> DtAppClr[6][5]</td>
            <td width="320" valign="bottom"> DtAppClr[7][1]</td>
          <td width="320" valign="bottom">DtAppClr[7][2] </td>
          <td width="320" valign="bottom">DtAppClr[7][3] </td>
          <td width="320" valign="bottom"> DtAppClr[7][4]</td>
          <td width="320" valign="bottom"> DtAppClr[7][5]</td>
            <td width="320" valign="bottom"> DtAppClr[8][1]</td>
          <td width="320" valign="bottom">DtAppClr[8][2] </td>
          <td width="320" valign="bottom"> DtAppClr[8][3]</td>
          <td width="320" valign="bottom"> DtAppClr[8][4]</td>
          <td width="320" valign="bottom">DtAppClr[8][5] </td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">List of Applications Waiting for Payment</td>
          <td width="377"> DtAppPay[0][1]</td>
          <td width="377">DtAppPay[0][2] </td>
          <td width="377"> DtAppPay[0][3]</td>
          <td width="377">DtAppPay[0][4] </td>
          <td width="377">DtAppPay[0][5] </td>
          <td width="320" valign="bottom">DtAppPay[1][1] </td>
          <td width="320" valign="bottom">DtAppPay[1][2] </td>
          <td width="320" valign="bottom">DtAppPay[1][3] </td>
          <td width="320" valign="bottom">DtAppPay[1][4] </td>
          <td width="320" valign="bottom"> DtAppPay[1][5]</td>
          <td width="320" valign="bottom"> DtAppPay[2][1]</td>
          <td width="320" valign="bottom">DtAppPay[2][2] </td>
          <td width="320" valign="bottom">DtAppPay[2][3] </td>
          <td width="320" valign="bottom">DtAppPay[2][4] </td>
          <td width="320" valign="bottom"> DtAppPay[2][5]</td>
          <td width="320" valign="bottom"> DtAppPay[3][1]</td>
          <td width="320" valign="bottom"> DtAppPay[3][2]</td>
          <td width="320" valign="bottom">DtAppPay[3][3] </td>
          <td width="320" valign="bottom">DtAppPay[3][4] </td>
          <td width="320" valign="bottom"> DtAppPay[3][5]</td>
          <td width="320" valign="bottom">DtAppPay[4][1] </td>
          <td width="320" valign="bottom"> DtAppPay[4][2]</td>
          <td width="320" valign="bottom">DtAppPay[4][3] </td>
          <td width="320" valign="bottom"> DtAppPay[4][4]</td>
          <td width="320" valign="bottom">DtAppPay[4][5] </td>
          <td width="320" valign="bottom">DtAppPay[5][1] </td>
          <td width="320" valign="bottom"> DtAppPay[5][2]</td>
          <td width="320" valign="bottom"> DtAppPay[5][3]</td>
          <td width="320" valign="bottom"> DtAppPay[5][4]</td>
          <td width="320" valign="bottom">DtAppPay[5][5] </td>
            <td width="320" valign="bottom">DtAppPay[6][1] </td>
          <td width="320" valign="bottom"> DtAppPay[6][2]</td>
          <td width="320" valign="bottom">DtAppPay[6][3] </td>
          <td width="320" valign="bottom">DtAppPay[6][4] </td>
          <td width="320" valign="bottom"> DtAppPay[6][5]</td>
            <td width="320" valign="bottom">DtAppPay[7][1] </td>
          <td width="320" valign="bottom"> DtAppPay[7][2]</td>
          <td width="320" valign="bottom"> DtAppPay[7][3]</td>
          <td width="320" valign="bottom">DtAppPay[7][4] </td>
          <td width="320" valign="bottom"> DtAppPay[7][5]</td>
            <td width="320" valign="bottom">DtAppPay[8][1] </td>
          <td width="320" valign="bottom"> DtAppPay[8][2]</td>
          <td width="320" valign="bottom"> DtAppPay[8][3]</td>
          <td width="320" valign="bottom"> DtAppPay[8][4]</td>
          <td width="320" valign="bottom">DtAppPay[8][5] </td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Inspection Assigned/Re-Assigned</td>
          <td width="377"> DtInsAss[0][1]</td>
          <td width="377"> DtInsAss[0][2] </td>
          <td width="377"> DtInsAss[0][3] </td>
          <td width="377"> DtInsAss[0][4] </td>
          <td width="377">  DtInsAss[0][5]</td>
          <td width="320" valign="bottom"> DtInsAss[1][1] </td>
          <td width="320" valign="bottom">DtInsAss[1][2] </td>
          <td width="320" valign="bottom"> DtInsAss[1][3]</td>
          <td width="320" valign="bottom">DtInsAss[1][4] </td>
          <td width="320" valign="bottom">DtInsAss[1][5] </td>
          <td width="320" valign="bottom">DtInsAss[2][1] </td>
          <td width="320" valign="bottom">DtInsAss[2][2] </td>
          <td width="320" valign="bottom">DtInsAss[2][3] </td>
          <td width="320" valign="bottom">DtInsAss[2][4] </td>
          <td width="320" valign="bottom"> DtInsAss[2][5]</td>
          <td width="320" valign="bottom"> DtInsAss[3][1]</td>
          <td width="320" valign="bottom"> DtInsAss[3][2]</td>
          <td width="320" valign="bottom">DtInsAss[3][3] </td>
          <td width="320" valign="bottom"> DtInsAss[3][4]</td>
          <td width="320" valign="bottom">DtInsAss[3][5] </td>
          <td width="320" valign="bottom"> DtInsAss[4][1]</td>
          <td width="320" valign="bottom">DtInsAss[4][2] </td>
          <td width="320" valign="bottom">DtInsAss[4][3] </td>
          <td width="320" valign="bottom">DtInsAss[4][4] </td>
          <td width="320" valign="bottom"> DtInsAss[4][5]</td>
          <td width="320" valign="bottom"> DtInsAss[5][1]</td>
          <td width="320" valign="bottom">  DtInsAss[5][2]</td>
          <td width="320" valign="bottom">  DtInsAss[5][3]</td>
          <td width="320" valign="bottom">  DtInsAss[5][4]</td>
          <td width="320" valign="bottom">  DtInsAss[5][5]</td>
            <td width="320" valign="bottom"> DtInsAss[6][1] </td>
          <td width="320" valign="bottom">DtInsAss[6][2] </td>
          <td width="320" valign="bottom">DtInsAss[6][3] </td>
          <td width="320" valign="bottom"> DtInsAss[6][4]</td>
          <td width="320" valign="bottom"> DtInsAss[6][5]</td>
            <td width="320" valign="bottom">DtInsAss[7][1] </td>
          <td width="320" valign="bottom"> DtInsAss[7][2]</td>
          <td width="320" valign="bottom"> DtInsAss[7][3]</td>
          <td width="320" valign="bottom"> DtInsAss[7][4]</td>
          <td width="320" valign="bottom"> DtInsAss[7][5]</td>
            <td width="320" valign="bottom">DtInsAss[8][1] </td>
          <td width="320" valign="bottom">DtInsAss[8]2] </td>
          <td width="320" valign="bottom"> DtInsAss[8][3]</td>
          <td width="320" valign="bottom">DtInsAss[8][4] </td>
          <td width="320" valign="bottom">DtInsAss[8][5] </td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Pending with CHA/Importer for Appointment</td>
          <td width="377"> DtCHaApp[0][1]</td>
          <td width="377">DtCHaApp[0][2] </td>
          <td width="377">DtCHaApp[0][3] </td>
          <td width="377"> DtCHaApp[0][4]</td>
          <td width="377"> DtCHaApp[0][5]</td>
          <td width="320" valign="bottom"> DtCHaApp[1][1]</td>
          <td width="320" valign="bottom"> DtCHaApp[1][2]</td>
          <td width="320" valign="bottom">DtCHaApp[1][3] </td>
          <td width="320" valign="bottom"> DtCHaApp[1][4]</td>
          <td width="320" valign="bottom">DtCHaApp[1][5] </td>
          <td width="320" valign="bottom"> DtCHaApp[2][1]</td>
          <td width="320" valign="bottom">DtCHaApp[2][2] </td>
          <td width="320" valign="bottom">DtCHaApp[2][3] </td>
          <td width="320" valign="bottom">DtCHaApp[2][4] </td>
          <td width="320" valign="bottom">DtCHaApp[2][5] </td>
          <td width="320" valign="bottom">DtCHaApp[3][1] </td>
          <td width="320" valign="bottom"> DtCHaApp[3][2]</td>
          <td width="320" valign="bottom">DtCHaApp[3][3] </td>
          <td width="320" valign="bottom">DtCHaApp[3][4]  </td>
          <td width="320" valign="bottom">DtCHaApp[3][5]  </td>
          <td width="320" valign="bottom">DtCHaApp[4][1]  </td>
          <td width="320" valign="bottom">DtCHaApp[4][2] </td>
          <td width="320" valign="bottom"> DtCHaApp[4][3]</td>
          <td width="320" valign="bottom"> DtCHaApp[4][4]</td>
          <td width="320" valign="bottom"> DtCHaApp[4][5]</td>
          <td width="320" valign="bottom"> DtCHaApp[5][1]</td>
          <td width="320" valign="bottom">DtCHaApp[5][2] </td>
          <td width="320" valign="bottom"> DtCHaApp[5][3]</td>
          <td width="320" valign="bottom"> DtCHaApp[5][4]</td>
          <td width="320" valign="bottom">DtCHaApp[5][5] </td>
            <td width="320" valign="bottom"> DtCHaApp[6][1]</td>
          <td width="320" valign="bottom">  DtCHaApp[6][2]</td>
          <td width="320" valign="bottom"> DtCHaApp[6][3] </td>
          <td width="320" valign="bottom">  DtCHaApp[6][4]</td>
          <td width="320" valign="bottom">  DtCHaApp[6][5]</td>
            <td width="320" valign="bottom"> DtCHaApp[7][1] </td>
          <td width="320" valign="bottom"> DtCHaApp[7][2] </td>
          <td width="320" valign="bottom"> DtCHaApp[7][3] </td>
          <td width="320" valign="bottom"> DtCHaApp[7][4] </td>
          <td width="320" valign="bottom"> DtCHaApp[7][5] </td>
            <td width="320" valign="bottom">DtCHaApp[8][1]  </td>
          <td width="320" valign="bottom"> DtCHaApp[8][2]</td>
          <td width="320" valign="bottom"> DtCHaApp[8][3]</td>
          <td width="320" valign="bottom"> DtCHaApp[8][4]</td>
          <td width="320" valign="bottom"> DtCHaApp[8][5]</td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Appointment Change Request by CHA/Importer</td>
          <td width="377">DtAppChange[0][1] </td>
          <td width="377"> DtAppChange[0][2]</td>
          <td width="377">DtAppChange[0][3] </td>
          <td width="377"> DtAppChange[0][4]</td>
          <td width="377"> DtAppChange[0][5]</td>
          <td width="320" valign="bottom">DtAppChange[1][1] </td>
          <td width="320" valign="bottom">DtAppChange[1][2] </td>
          <td width="320" valign="bottom"> DtAppChange[1][3]</td>
          <td width="320" valign="bottom"> DtAppChange[1][4]</td>
          <td width="320" valign="bottom">DtAppChange[1][5] </td>
          <td width="320" valign="bottom"> DtAppChange[2][1]</td>
          <td width="320" valign="bottom"> DtAppChange[2][2]</td>
          <td width="320" valign="bottom"> DtAppChange[2][3]</td>
          <td width="320" valign="bottom"> DtAppChange[2][4]</td>
          <td width="320" valign="bottom">DtAppChange[2][5] </td>
          <td width="320" valign="bottom"> DtAppChange[3][1]</td>
          <td width="320" valign="bottom">DtAppChange[3][2] </td>
          <td width="320" valign="bottom"> DtAppChange[3][3]</td>
          <td width="320" valign="bottom"> DtAppChange[3][4]</td>
          <td width="320" valign="bottom"> DtAppChange[3][5]</td>
          <td width="320" valign="bottom">DtAppChange[4][1] </td>
          <td width="320" valign="bottom"> DtAppChange[4][2]</td>
          <td width="320" valign="bottom"> DtAppChange[4][3]</td>
          <td width="320" valign="bottom"> DtAppChange[4][4]</td>
          <td width="320" valign="bottom">DtAppChange[4][5] </td>
          <td width="320" valign="bottom">DtAppChange[5][1] </td>
          <td width="320" valign="bottom"> DtAppChange[5][2]</td>
          <td width="320" valign="bottom"> DtAppChange[5][3]</td>
          <td width="320" valign="bottom">DtAppChange[5][4] </td>
          <td width="320" valign="bottom"> DtAppChange[5][5]</td>
            <td width="320" valign="bottom">DtAppChange[6][1] </td>
          <td width="320" valign="bottom"> DtAppChange[6][2]</td>
          <td width="320" valign="bottom">DtAppChange[6][3] </td>
          <td width="320" valign="bottom"> DtAppChange[6][4]</td>
          <td width="320" valign="bottom">DtAppChange[6][5] </td>
            <td width="320" valign="bottom">DtAppChange[7][1] </td>
          <td width="320" valign="bottom">DtAppChange[7][2] </td>
          <td width="320" valign="bottom">DtAppChange[7][3] </td>
          <td width="320" valign="bottom">DtAppChange[7][4] </td>
          <td width="320" valign="bottom"> DtAppChange[7][5]</td>
            <td width="320" valign="bottom">DtAppChange[8][1] </td>
          <td width="320" valign="bottom"> DtAppChange[8][2]</td>
          <td width="320" valign="bottom">DtAppChange[8][3] </td>
          <td width="320" valign="bottom">DtAppChange[8][4] </td>
          <td width="320" valign="bottom"> DtAppChange[8][5]</td>
        </tr>
        
        <tr>
          <td width="455" rowspan="11" valign="top" style="color:#710000;font-family: 'Calibri',Times,serif;
font-size:10pt;
"><strong>After Generation of Sample ID</strong></td>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Samples waiting for Visual Inspection</td>
          <td width="377"> DtWaitVI[0][1]</td>
          <td width="377"> DtWaitVI[0][2] </td>
          <td width="377">  DtWaitVI[0][3]</td>
          <td width="377"> DtWaitVI[0][4] </td>
          <td width="377"> DtWaitVI[0][5] </td>
          <td width="320" valign="bottom">  DtWaitVI[1][1]</td>
          <td width="320" valign="bottom"> DtWaitVI[1][2]</td>
          <td width="320" valign="bottom">DtWaitVI[1][3] </td>
          <td width="320" valign="bottom">DtWaitVI[1][4] </td>
          <td width="320" valign="bottom">DtWaitVI[1][5] </td>
          <td width="320" valign="bottom">DtWaitVI[2][1] </td>
          <td width="320" valign="bottom">DtWaitVI[2][2] </td>
          <td width="320" valign="bottom">DtWaitVI[2][3] </td>
          <td width="320" valign="bottom">DtWaitVI[2][4] </td>
          <td width="320" valign="bottom"> DtWaitVI[2][5]</td>
          <td width="320" valign="bottom"> DtWaitVI[3][1]</td>
          <td width="320" valign="bottom">DtWaitVI[3][2] </td>
          <td width="320" valign="bottom">DtWaitVI[3][3] </td>
          <td width="320" valign="bottom">DtWaitVI[3][4] </td>
          <td width="320" valign="bottom">DtWaitVI[3][5] </td>
          <td width="320" valign="bottom">DtWaitVI[4][1] </td>
          <td width="320" valign="bottom"> DtWaitVI[4][2]</td>
          <td width="320" valign="bottom">DtWaitVI[4][3] </td>
          <td width="320" valign="bottom"> DtWaitVI[4][4]</td>
          <td width="320" valign="bottom"> DtWaitVI[4][5]</td>
          <td width="320" valign="bottom"> DtWaitVI[5][1]</td>
          <td width="320" valign="bottom">DtWaitVI[5][2] </td>
          <td width="320" valign="bottom"> DtWaitVI[5][3]</td>
          <td width="320" valign="bottom"> DtWaitVI[5][4]</td>
          <td width="320" valign="bottom"> DtWaitVI[5][5]</td>
            <td width="320" valign="bottom">DtWaitVI[6][1] </td>
          <td width="320" valign="bottom">DtWaitVI[6][2] </td>
          <td width="320" valign="bottom">DtWaitVI[6][3] </td>
          <td width="320" valign="bottom">DtWaitVI[6][4] </td>
          <td width="320" valign="bottom">DtWaitVI[6][5] </td>
            <td width="320" valign="bottom"> DtWaitVI[7][1]</td>
          <td width="320" valign="bottom">DtWaitVI[7][2] </td>
          <td width="320" valign="bottom">DtWaitVI[7][3] </td>
          <td width="320" valign="bottom">DtWaitVI[7][4] </td>
          <td width="320" valign="bottom"> DtWaitVI[7][5]</td>
            <td width="320" valign="bottom"> DtWaitVI[8][1]</td>
          <td width="320" valign="bottom">  DtWaitVI[8][2]</td>
          <td width="320" valign="bottom">  DtWaitVI[8][3]</td>
          <td width="320" valign="bottom"> DtWaitVI[8][4] </td>
          <td width="320" valign="bottom">  DtWaitVI[8][5]</td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Samples sent to CHA/Importer for rectifiable Discrepancies During Visual Inspection</td>
          <td width="377">  DtRecDesc[0][1]</td>
          <td width="377">DtRecDesc[0][2] </td>
          <td width="377"> DtRecDesc[0][3]</td>
          <td width="377">DtRecDesc[0][4] </td>
          <td width="377"> DtRecDesc[0][5]</td>
          <td width="320" valign="bottom">DtRecDesc[1][1] </td>
          <td width="320" valign="bottom">DtRecDesc[1][2] </td>
          <td width="320" valign="bottom">DtRecDesc[1][3] </td>
          <td width="320" valign="bottom"> DtRecDesc[1][4]</td>
          <td width="320" valign="bottom">DtRecDesc[1][5] </td>
          <td width="320" valign="bottom"> DtRecDesc[2][1]</td>
          <td width="320" valign="bottom"> DtRecDesc[2][2]</td>
          <td width="320" valign="bottom">DtRecDesc[2][3] </td>
          <td width="320" valign="bottom"> DtRecDesc[2][4]</td>
          <td width="320" valign="bottom"> DtRecDesc[2][5]</td>
          <td width="320" valign="bottom">DtRecDesc[3][1] </td>
          <td width="320" valign="bottom"> DtRecDesc[3][2]</td>
          <td width="320" valign="bottom"> DtRecDesc[3][3]</td>
          <td width="320" valign="bottom">DtRecDesc[3][4] </td>
          <td width="320" valign="bottom">DtRecDesc[3][5] </td>
          <td width="320" valign="bottom"> DtRecDesc[4][1]</td>
          <td width="320" valign="bottom"> DtRecDesc[4][2]</td>
          <td width="320" valign="bottom"> DtRecDesc[4][3]</td>
          <td width="320" valign="bottom"> DtRecDesc[4][4]</td>
          <td width="320" valign="bottom"> DtRecDesc[4][5]</td>
          <td width="320" valign="bottom">DtRecDesc[5][1] </td>
          <td width="320" valign="bottom"> DtRecDesc[5][2]</td>
          <td width="320" valign="bottom"> DtRecDesc[5][3]</td>
          <td width="320" valign="bottom"> DtRecDesc[5][4]</td>
          <td width="320" valign="bottom"> DtRecDesc[5][5]</td>
            <td width="320" valign="bottom"> DtRecDesc[6][1]</td>
          <td width="320" valign="bottom">DtRecDesc[6][2] </td>
          <td width="320" valign="bottom"> DtRecDesc[6][3]</td>
          <td width="320" valign="bottom"> DtRecDesc[6][4]</td>
          <td width="320" valign="bottom"> DtRecDesc[6][5]</td>
            <td width="320" valign="bottom"> DtRecDesc[7][1]</td>
          <td width="320" valign="bottom"> DtRecDesc[7][2]</td>
          <td width="320" valign="bottom"> DtRecDesc[7][3]</td>
          <td width="320" valign="bottom"> DtRecDesc[7][4]</td>
          <td width="320" valign="bottom"> DtRecDesc[7][5]</td>
            <td width="320" valign="bottom"> DtRecDesc[8][1]</td>
          <td width="320" valign="bottom"> DtRecDesc[8][2]</td>
          <td width="320" valign="bottom">DtRecDesc[8][3] </td>
          <td width="320" valign="bottom">DtRecDesc[8][4] </td>
          <td width="320" valign="bottom"> DtRecDesc[8][5]</td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Samples to be forwarded to LAB</td>
          <td width="377"> DtSamFrdLab[0][1]</td>
          <td width="377"> DtSamFrdLab[0][2]</td>
          <td width="377">DtSamFrdLab[0][3] </td>
          <td width="377">DtSamFrdLab[0][4] </td>
          <td width="377"> DtSamFrdLab[0][5]</td>
          <td width="320" valign="bottom">DtSamFrdLab[1][1] </td>
          <td width="320" valign="bottom">DtSamFrdLab[1][2] </td>
          <td width="320" valign="bottom"> DtSamFrdLab[1][3]</td>
          <td width="320" valign="bottom">DtSamFrdLab[1][4] </td>
          <td width="320" valign="bottom">DtSamFrdLab[1][5] </td>
          <td width="320" valign="bottom">DtSamFrdLab[2][1] </td>
          <td width="320" valign="bottom"> DtSamFrdLab[2][2]</td>
          <td width="320" valign="bottom">DtSamFrdLab[2][3] </td>
          <td width="320" valign="bottom"> DtSamFrdLab[2][4]</td>
          <td width="320" valign="bottom"> DtSamFrdLab[2][5]</td>
          <td width="320" valign="bottom">DtSamFrdLab[3][1] </td>
          <td width="320" valign="bottom"> DtSamFrdLab[3][2]</td>
          <td width="320" valign="bottom">DtSamFrdLab[3][3] </td>
          <td width="320" valign="bottom">DtSamFrdLab[3][4] </td>
          <td width="320" valign="bottom"> DtSamFrdLab[3][5]</td>
          <td width="320" valign="bottom">DtSamFrdLab[4][1] </td>
          <td width="320" valign="bottom">DtSamFrdLab[4][2] </td>
          <td width="320" valign="bottom"> DtSamFrdLab[4][3]</td>
          <td width="320" valign="bottom"> DtSamFrdLab[4][4]</td>
          <td width="320" valign="bottom"> DtSamFrdLab[4][5]</td>
          <td width="320" valign="bottom"> DtSamFrdLab[5][1]</td>
          <td width="320" valign="bottom"> DtSamFrdLab[5][2]</td>
          <td width="320" valign="bottom">DtSamFrdLab[5][3] </td>
          <td width="320" valign="bottom"> DtSamFrdLab[5][4]</td>
          <td width="320" valign="bottom"> DtSamFrdLab[5][5]</td>
            <td width="320" valign="bottom">  DtSamFrdLab[6][1]</td>
          <td width="320" valign="bottom"> DtSamFrdLab[6][2] </td>
          <td width="320" valign="bottom">  DtSamFrdLab[6][3]</td>
          <td width="320" valign="bottom">  DtSamFrdLab[6][4]</td>
          <td width="320" valign="bottom">  DtSamFrdLab[6][5]</td>
            <td width="320" valign="bottom"> DtSamFrdLab[7][1]</td>
          <td width="320" valign="bottom"> DtSamFrdLab[7][2]</td>
          <td width="320" valign="bottom">DtSamFrdLab[7][3] </td>
          <td width="320" valign="bottom">DtSamFrdLab[7][4] </td>
          <td width="320" valign="bottom"> DtSamFrdLab[7][5]</td>
            <td width="320" valign="bottom">DtSamFrdLab[8][1] </td>
          <td width="320" valign="bottom"> DtSamFrdLab[8][2]</td>
          <td width="320" valign="bottom">DtSamFrdLab[8][3] </td>
          <td width="320" valign="bottom">DtSamFrdLab[8][4] </td>
          <td width="320" valign="bottom"> DtSamFrdLab[8][5]</td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Samples Acknowledged by Laboratory</td>
          <td width="377"> DtSamAckLab[0][1]</td>
          <td width="377"> DtSamAckLab[0][2]</td>
          <td width="377">DtSamAckLab[0][3] </td>
          <td width="377"> DtSamAckLab[0][4]</td>
          <td width="377"> DtSamAckLab[0][5]</td>
          <td width="320" valign="bottom">DtSamAckLab[1][1] </td>
          <td width="320" valign="bottom">DtSamAckLab[1][2] </td>
          <td width="320" valign="bottom">DtSamAckLab[1][3] </td>
          <td width="320" valign="bottom">DtSamAckLab[1][4] </td>
          <td width="320" valign="bottom"> DtSamAckLab[1][5]</td>
          <td width="320" valign="bottom">DtSamAckLab[2][1] </td>
          <td width="320" valign="bottom"> DtSamAckLab[2][2]</td>
          <td width="320" valign="bottom">DtSamAckLab[2][3] </td>
          <td width="320" valign="bottom"> DtSamAckLab[2][4]</td>
          <td width="320" valign="bottom">DtSamAckLab[2][5] </td>
          <td width="320" valign="bottom"> DtSamAckLab[3][1]</td>
          <td width="320" valign="bottom">DtSamAckLab[3][2] </td>
          <td width="320" valign="bottom">DtSamAckLab[3][3] </td>
          <td width="320" valign="bottom">DtSamAckLab[3][4] </td>
          <td width="320" valign="bottom">DtSamAckLab[3][5] </td>
          <td width="320" valign="bottom">DtSamAckLab[4][1] </td>
          <td width="320" valign="bottom"> DtSamAckLab[4][2]</td>
          <td width="320" valign="bottom"> DtSamAckLab[4][3]</td>
          <td width="320" valign="bottom"> DtSamAckLab[4][4]</td>
          <td width="320" valign="bottom">DtSamAckLab[4][5] </td>
          <td width="320" valign="bottom">DtSamAckLab[5][1] </td>
          <td width="320" valign="bottom">DtSamAckLab[5][2] </td>
          <td width="320" valign="bottom"> DtSamAckLab[5][3]</td>
          <td width="320" valign="bottom">DtSamAckLab[5][4] </td>
          <td width="320" valign="bottom">DtSamAckLab[5][5] </td>
            <td width="320" valign="bottom">DtSamAckLab[6][1] </td>
          <td width="320" valign="bottom"> DtSamAckLab[6][2]</td>
          <td width="320" valign="bottom"> DtSamAckLab[6][3]</td>
          <td width="320" valign="bottom"> DtSamAckLab[6][4]</td>
          <td width="320" valign="bottom"> DtSamAckLab[6][5]</td>
            <td width="320" valign="bottom">DtSamAckLab[7][1] </td>
          <td width="320" valign="bottom">DtSamAckLab[7][2] </td>
          <td width="320" valign="bottom">DtSamAckLab[7][3] </td>
          <td width="320" valign="bottom">DtSamAckLab[7][4]</td>
          <td width="320" valign="bottom">DtSamAckLab[7][5] </td>
            <td width="320" valign="bottom">DtSamAckLab[8][1]</td>
          <td width="320" valign="bottom"> DtSamAckLab[8][2]</td>
          <td width="320" valign="bottom"> DtSamAckLab[8][3]</td>
          <td width="320" valign="bottom"> DtSamAckLab[8][4]</td>
          <td width="320" valign="bottom"> DtSamAckLab[8][5]</td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Samples Not Fit for Analysis</td>
          <td width="377"> DtSamNotFit[0][1]</td>
          <td width="377"> DtSamNotFit[0][2]</td>
          <td width="377">DtSamNotFit[0][3] </td>
          <td width="377">DtSamNotFit[0][4] </td>
          <td width="377"> DtSamNotFit[0][5]</td>
          <td width="320" valign="bottom">DtSamNotFit[1][1] </td>
          <td width="320" valign="bottom">DtSamNotFit[1][2] </td>
          <td width="320" valign="bottom">DtSamNotFit[1][3] </td>
          <td width="320" valign="bottom"> DtSamNotFit[1][4]</td>
          <td width="320" valign="bottom">DtSamNotFit[1][5] </td>
          <td width="320" valign="bottom">DtSamNotFit[2][1] </td>
          <td width="320" valign="bottom"> DtSamNotFit[2][2]</td>
          <td width="320" valign="bottom">DtSamNotFit[2][3] </td>
          <td width="320" valign="bottom"> DtSamNotFit[2][4]</td>
          <td width="320" valign="bottom"> DtSamNotFit[2][5]</td>
          <td width="320" valign="bottom">DtSamNotFit[3][1] </td>
          <td width="320" valign="bottom"> DtSamNotFit[3][2]</td>
          <td width="320" valign="bottom"> DtSamNotFit[3][3]</td>
          <td width="320" valign="bottom"> DtSamNotFit[3][4]</td>
          <td width="320" valign="bottom"> DtSamNotFit[3][5]</td>
          <td width="320" valign="bottom"> DtSamNotFit[4][1]</td>
          <td width="320" valign="bottom"> DtSamNotFit[4][2]</td>
          <td width="320" valign="bottom"> DtSamNotFit[4][3]</td>
          <td width="320" valign="bottom">DtSamNotFit[4][4] </td>
          <td width="320" valign="bottom"> DtSamNotFit[4][5]</td>
          <td width="320" valign="bottom"> DtSamNotFit[5][1]</td>
          <td width="320" valign="bottom">DtSamNotFit[5][2] </td>
          <td width="320" valign="bottom"> DtSamNotFit[5][3]</td>
          <td width="320" valign="bottom">DtSamNotFit[5][4] </td>
          <td width="320" valign="bottom"> DtSamNotFit[5][5]</td>
            <td width="320" valign="bottom">DtSamNotFit[6][1] </td>
          <td width="320" valign="bottom"> DtSamNotFit[6][2]</td>
          <td width="320" valign="bottom"> DtSamNotFit[6][3]</td>
          <td width="320" valign="bottom">DtSamNotFit[6][4] </td>
          <td width="320" valign="bottom"> DtSamNotFit[6][5]</td>
            <td width="320" valign="bottom"> DtSamNotFit[7][1]</td>
          <td width="320" valign="bottom"> DtSamNotFit[7][2]</td>
          <td width="320" valign="bottom"> DtSamNotFit[7][3]</td>
          <td width="320" valign="bottom">DtSamNotFit[7][4] </td>
          <td width="320" valign="bottom"> DtSamNotFit[7][5]</td>
            <td width="320" valign="bottom">DtSamNotFit[8][1] </td>
          <td width="320" valign="bottom"> DtSamNotFit[8][2] </td>
          <td width="320" valign="bottom">DtSamNotFit[8][3]  </td>
          <td width="320" valign="bottom">DtSamNotFit[8][4]  </td>
          <td width="320" valign="bottom"> DtSamNotFit[8][5] </td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Samples Pending for Lab Report</td>
          <td width="377"> DtSamPendingLab[0][1] </td>
          <td width="377">DtSamPendingLab[0][2]  </td>
          <td width="377">DtSamPendingLab[0][3]  </td>
          <td width="377">DtSamPendingLab[0][4]  </td>
          <td width="377"> DtSamPendingLab[0][5] </td>
          <td width="320" valign="bottom">DtSamPendingLab[1][1]  </td>
          <td width="320" valign="bottom">DtSamPendingLab[1][2]  </td>
          <td width="320" valign="bottom">DtSamPendingLab[1][3]  </td>
          <td width="320" valign="bottom">DtSamPendingLab[1][4]  </td>
          <td width="320" valign="bottom"> DtSamPendingLab[1][5] </td>
          <td width="320" valign="bottom">DtSamPendingLab[2][1]  </td>
          <td width="320" valign="bottom">DtSamPendingLab[2][2] </td>
          <td width="320" valign="bottom"> DtSamPendingLab[2][3]</td>
          <td width="320" valign="bottom">DtSamPendingLab[2][4] </td>
          <td width="320" valign="bottom">DtSamPendingLab[2][5] </td>
          <td width="320" valign="bottom"> DtSamPendingLab[3][1]</td>
          <td width="320" valign="bottom"> DtSamPendingLab[3][2]</td>
          <td width="320" valign="bottom"> DtSamPendingLab[3][3]</td>
          <td width="320" valign="bottom">DtSamPendingLab[3][4] </td>
          <td width="320" valign="bottom">DtSamPendingLab[3][5] </td>
          <td width="320" valign="bottom">DtSamPendingLab[4][1] </td>
          <td width="320" valign="bottom">DtSamPendingLab[4][2] </td>
          <td width="320" valign="bottom">DtSamPendingLab[4][3] </td>
          <td width="320" valign="bottom"> DtSamPendingLab[4][4]</td>
          <td width="320" valign="bottom">DtSamPendingLab[4][5] </td>
          <td width="320" valign="bottom">DtSamPendingLab[5][1] </td>
          <td width="320" valign="bottom"> DtSamPendingLab[5][2] </td>
          <td width="320" valign="bottom"> DtSamPendingLab[5][3] </td>
          <td width="320" valign="bottom">DtSamPendingLab[5][4]  </td>
          <td width="320" valign="bottom">DtSamPendingLab[5][5]  </td>
            <td width="320" valign="bottom">DtSamPendingLab[6][1]  </td>
          <td width="320" valign="bottom"> DtSamPendingLab[6][2] </td>
          <td width="320" valign="bottom">DtSamPendingLab[6][3]  </td>
          <td width="320" valign="bottom">DtSamPendingLab[6][4]  </td>
          <td width="320" valign="bottom"> DtSamPendingLab[6][5] </td>
            <td width="320" valign="bottom">DtSamPendingLab[7][1]  </td>
          <td width="320" valign="bottom"> DtSamPendingLab[7][2]</td>
          <td width="320" valign="bottom">DtSamPendingLab[7][3] </td>
          <td width="320" valign="bottom"> DtSamPendingLab[7][4]</td>
          <td width="320" valign="bottom"> DtSamPendingLab[7][5]</td>
            <td width="320" valign="bottom"> DtSamPendingLab[8][1]</td>
          <td width="320" valign="bottom">DtSamPendingLab[8][2] </td>
          <td width="320" valign="bottom">DtSamPendingLab[8][3] </td>
          <td width="320" valign="bottom">DtSamPendingLab[8][4] </td>
          <td width="320" valign="bottom">DtSamPendingLab[8][5] </td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">List of Samples  Sent for Clarification to Lab</td>
          <td width="377"> DtSamClrForLab[0][1]</td>
          <td width="377">DtSamClrForLab[0][2] </td>
          <td width="377">DtSamClrForLab[0][3] </td>
          <td width="377"> DtSamClrForLab[0][4]</td>
          <td width="377">DtSamClrForLab[0][5] </td>
          <td width="320" valign="bottom"> DtSamClrForLab[1][1]</td>
          <td width="320" valign="bottom"> DtSamClrForLab[1][2]</td>
          <td width="320" valign="bottom">DtSamClrForLab[1][3] </td>
          <td width="320" valign="bottom">DtSamClrForLab[1][4] </td>
          <td width="320" valign="bottom"> DtSamClrForLab[1][5]</td>
          <td width="320" valign="bottom">DtSamClrForLab[2][1] </td>
          <td width="320" valign="bottom"> DtSamClrForLab[2][2]</td>
          <td width="320" valign="bottom"> DtSamClrForLab[2][3]</td>
          <td width="320" valign="bottom">DtSamClrForLab[2][4] </td>
          <td width="320" valign="bottom">DtSamClrForLab[2][5] </td>
          <td width="320" valign="bottom"> DtSamClrForLab[3][1]</td>
          <td width="320" valign="bottom">DtSamClrForLab[3][2] </td>
          <td width="320" valign="bottom">DtSamClrForLab[3][3] </td>
          <td width="320" valign="bottom">DtSamClrForLab[3][4] </td>
          <td width="320" valign="bottom"> DtSamClrForLab[3][5]</td>
          <td width="320" valign="bottom">DtSamClrForLab[4][1] </td>
          <td width="320" valign="bottom">DtSamClrForLab[4][2] </td>
          <td width="320" valign="bottom">DtSamClrForLab[4][3] </td>
          <td width="320" valign="bottom"> DtSamClrForLab[4][4]</td>
          <td width="320" valign="bottom">DtSamClrForLab[4][5] </td>
          <td width="320" valign="bottom"> DtSamClrForLab[5][1]</td>
          <td width="320" valign="bottom">DtSamClrForLab[5][2] </td>
          <td width="320" valign="bottom">DtSamClrForLab[5][3] </td>
          <td width="320" valign="bottom">DtSamClrForLab[5][4] </td>
          <td width="320" valign="bottom">DtSamClrForLab[5][5] </td>
            <td width="320" valign="bottom">DtSamClrForLab[6][1] </td>
          <td width="320" valign="bottom">DtSamClrForLab[6][2] </td>
          <td width="320" valign="bottom">DtSamClrForLab[6][3] </td>
          <td width="320" valign="bottom"> DtSamClrForLab[6][4]</td>
          <td width="320" valign="bottom">DtSamClrForLab[6][5] </td>
            <td width="320" valign="bottom"> DtSamClrForLab[7][1]</td>
          <td width="320" valign="bottom"> DtSamClrForLab[7][2]</td>
          <td width="320" valign="bottom">DtSamClrForLab[7][3] </td>
          <td width="320" valign="bottom">DtSamClrForLab[7][4] </td>
          <td width="320" valign="bottom"> DtSamClrForLab[7][5]</td>
            <td width="320" valign="bottom"> DtSamClrForLab[8][1]</td>
          <td width="320" valign="bottom">DtSamClrForLab[8][2] </td>
          <td width="320" valign="bottom">DtSamClrForLab[8][3] </td>
          <td width="320" valign="bottom"> DtSamClrForLab[8][4]</td>
          <td width="320" valign="bottom"> DtSamClrForLab[8][5]</td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Rejection Recommended</td>
          <td width="377"> DtSamRejected[0][1]</td>
          <td width="377">DtSamRejected[0][2] </td>
          <td width="377">DtSamRejected[0][3]  </td>
          <td width="377">DtSamRejected[0][4]  </td>
          <td width="377"> DtSamRejected[0][5] </td>
          <td width="320" valign="bottom">DtSamRejected[1][1]  </td>
          <td width="320" valign="bottom"> DtSamRejected[1][2]</td>
          <td width="320" valign="bottom">DtSamRejected[1][3] </td>
          <td width="320" valign="bottom"> DtSamRejected[1][4]</td>
          <td width="320" valign="bottom"> DtSamRejected[1][5]</td>
          <td width="320" valign="bottom"> DtSamRejected[2][1]</td>
          <td width="320" valign="bottom">DtSamRejected[2][2] </td>
          <td width="320" valign="bottom"> DtSamRejected[2][3]</td>
          <td width="320" valign="bottom"> DtSamRejected[2][4]</td>
          <td width="320" valign="bottom">DtSamRejected[2][5] </td>
          <td width="320" valign="bottom"> DtSamRejected[3][1]</td>
          <td width="320" valign="bottom">DtSamRejected[3][2] </td>
          <td width="320" valign="bottom">DtSamRejected[3][3] </td>
          <td width="320" valign="bottom"> DtSamRejected[3][4]</td>
          <td width="320" valign="bottom"> DtSamRejected[3][5]</td>
          <td width="320" valign="bottom"> DtSamRejected[4][1]</td>
          <td width="320" valign="bottom"> DtSamRejected[4][2]</td>
          <td width="320" valign="bottom"> DtSamRejected[4][3]</td>
          <td width="320" valign="bottom">DtSamRejected[4][4] </td>
          <td width="320" valign="bottom">DtSamRejected[4][5] </td>
          <td width="320" valign="bottom"> DtSamRejected[5][1]</td>
          <td width="320" valign="bottom"> DtSamRejected[5][2]</td>
          <td width="320" valign="bottom">DtSamRejected[5][3] </td>
          <td width="320" valign="bottom"> DtSamRejected[5][4]</td>
          <td width="320" valign="bottom">DtSamRejected[5][5] </td>
          <td width="320" valign="bottom"> DtSamRejected[6][1]</td>
          <td width="320" valign="bottom"> DtSamRejected[6][2]</td>
            <td width="320" valign="bottom">DtSamRejected[6][3] </td>
          <td width="320" valign="bottom"> DtSamRejected[6][4]</td>
          <td width="320" valign="bottom">DtSamRejected[6][5] </td>
          <td width="320" valign="bottom"> DtSamRejected[7][1]</td>
          <td width="320" valign="bottom"> DtSamRejected[7][2]</td>
            <td width="320" valign="bottom">DtSamRejected[7][3] </td>
          <td width="320" valign="bottom"> DtSamRejected[7][4]</td>
          <td width="320" valign="bottom">DtSamRejected[7][5] </td>
          <td width="320" valign="bottom"> DtSamRejected[8][1]</td>
          <td width="320" valign="bottom"> DtSamRejected[8][2]</td>
            <td width="320" valign="bottom"> DtSamRejected[8][3]</td>
          <td width="320" valign="bottom"> DtSamRejected[8][4]</td>
          <td width="320" valign="bottom">DtSamRejected[8][5] </td>
          
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">Samples for Issue of NOC</td>
          <td width="377"> DtSamIssNoc[0][1]</td>
          <td width="377">DtSamIssNoc[0][2] </td>
          <td width="377">DtSamIssNoc[0][3] </td>
          <td width="377"> DtSamIssNoc[0][4]</td>
          <td width="377">DtSamIssNoc[0][5] </td>
          <td width="320" valign="bottom">DtSamIssNoc[1][1] </td>
          <td width="320" valign="bottom"> DtSamIssNoc[1][2]</td>
          <td width="320" valign="bottom">DtSamIssNoc[1][3] </td>
          <td width="320" valign="bottom">DtSamIssNoc[1][4] </td>
          <td width="320" valign="bottom">DtSamIssNoc[1][5] </td>
          <td width="320" valign="bottom">DtSamIssNoc[2][1] </td>
          <td width="320" valign="bottom"> DtSamIssNoc[2][2]</td>
          <td width="320" valign="bottom">DtSamIssNoc[2][3] </td>
          <td width="320" valign="bottom">DtSamIssNoc[2][4] </td>
          <td width="320" valign="bottom">DtSamIssNoc[2][5] </td>
          <td width="320" valign="bottom"> DtSamIssNoc[3][1]</td>
          <td width="320" valign="bottom">DtSamIssNoc[3][2] </td>
          <td width="320" valign="bottom">DtSamIssNoc[3][3] </td>
          <td width="320" valign="bottom">DtSamIssNoc[3][4] </td>
          <td width="320" valign="bottom">DtSamIssNoc[3][5] </td>
          <td width="320" valign="bottom">DtSamIssNoc[4][1] </td>
          <td width="320" valign="bottom">DtSamIssNoc[4][2] </td>
          <td width="320" valign="bottom"> DtSamIssNoc[4][3]</td>
          <td width="320" valign="bottom"> DtSamIssNoc[4][4]</td>
          <td width="320" valign="bottom">DtSamIssNoc[4][5] </td>
          <td width="320" valign="bottom">DtSamIssNoc[5][1] </td>
          <td width="320" valign="bottom">DtSamIssNoc[5][2] </td>
          <td width="320" valign="bottom">DtSamIssNoc[5][3] </td>
          <td width="320" valign="bottom">DtSamIssNoc[5][4] </td>
          <td width="320" valign="bottom"> DtSamIssNoc[5][5]</td>
            <td width="320" valign="bottom"> DtSamIssNoc[6][1]</td>
          <td width="320" valign="bottom"> DtSamIssNoc[6][2]</td>
          <td width="320" valign="bottom">DtSamIssNoc[6][3] </td>
          <td width="320" valign="bottom">DtSamIssNoc[6][4] </td>
          <td width="320" valign="bottom">DtSamIssNoc[6][5] </td>
            <td width="320" valign="bottom"> DtSamIssNoc[7][1]</td>
          <td width="320" valign="bottom"> DtSamIssNoc[7][2]</td>
          <td width="320" valign="bottom">DtSamIssNoc[7][3] </td>
          <td width="320" valign="bottom">DtSamIssNoc[7][4] </td>
          <td width="320" valign="bottom">DtSamIssNoc[7][5] </td>
            <td width="320" valign="bottom">DtSamIssNoc[8][1] </td>
          <td width="320" valign="bottom"> DtSamIssNoc[8][2]</td>
          <td width="320" valign="bottom">DtSamIssNoc[8][3] </td>
          <td width="320" valign="bottom">DtSamIssNoc[8][4] </td>
          <td width="320" valign="bottom"> DtSamIssNoc[8][5]</td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">NOC Generated</td>
          <td width="377">DtSamNoc[0][1] </td>
          <td width="377">DtSamNoc[0][2] </td>
          <td width="377"> DtSamNoc[0][3]</td>
          <td width="377">DtSamNoc[0][4] </td>
          <td width="377">DtSamNoc[0][5] </td>
          <td width="320" valign="bottom"> DtSamNoc[1][1]</td>
          <td width="320" valign="bottom">DtSamNoc[1][2] </td>
          <td width="320" valign="bottom"> DtSamNoc[1][3]</td>
          <td width="320" valign="bottom">DtSamNoc[1][4] </td>
          <td width="320" valign="bottom">DtSamNoc[1][5] </td>
          <td width="320" valign="bottom">DtSamNoc[2][1] </td>
          <td width="320" valign="bottom">DtSamNoc[2][2] </td>
          <td width="320" valign="bottom">DtSamNoc[2][3] </td>
          <td width="320" valign="bottom">DtSamNoc[2][4] </td>
          <td width="320" valign="bottom"> DtSamNoc[2][5]</td>
          <td width="320" valign="bottom"> DtSamNoc[3][1]</td>
          <td width="320" valign="bottom">DtSamNoc[3][2] </td>
          <td width="320" valign="bottom"> DtSamNoc[3][3]</td>
          <td width="320" valign="bottom">DtSamNoc[3][4] </td>
          <td width="320" valign="bottom">DtSamNoc[3][5] </td>
          <td width="320" valign="bottom"> DtSamNoc[4][1]</td>
          <td width="320" valign="bottom"> DtSamNoc[4][2]</td>
          <td width="320" valign="bottom"> DtSamNoc[4][3]</td>
          <td width="320" valign="bottom">DtSamNoc[4][4] </td>
          <td width="320" valign="bottom">DtSamNoc[4][5] </td>
          <td width="320" valign="bottom">DtSamNoc[5][1] </td>
          <td width="320" valign="bottom">DtSamNoc[5][2] </td>
          <td width="320" valign="bottom">DtSamNoc[5][3] </td>
          <td width="320" valign="bottom">DtSamNoc[5][4] </td>
          <td width="320" valign="bottom">DtSamNoc[5][5] </td>
            <td width="320" valign="bottom">DtSamNoc[6][1] </td>
          <td width="320" valign="bottom">DtSamNoc[6][2] </td>
          <td width="320" valign="bottom">DtSamNoc[6][3] </td>
          <td width="320" valign="bottom">DtSamNoc[6][4] </td>
          <td width="320" valign="bottom">DtSamNoc[6][5] </td>
            <td width="320" valign="bottom"> DtSamNoc[7][1]</td>
          <td width="320" valign="bottom">DtSamNoc[7][2] </td>
          <td width="320" valign="bottom"> DtSamNoc[7][3]</td>
          <td width="320" valign="bottom"> DtSamNoc[7][4]</td>
          <td width="320" valign="bottom">DtSamNoc[7][5] </td>
            <td width="320" valign="bottom">DtSamNoc[8][1] </td>
          <td width="320" valign="bottom">DtSamNoc[8][2] </td>
          <td width="320" valign="bottom">DtSamNoc[8][3] </td>
          <td width="320" valign="bottom">DtSamNoc[8][4] </td>
          <td width="320" valign="bottom">DtSamNoc[8][5] </td>
        </tr>
        <tr>
          <td width="455" valign="top" style="font-family: 'Calibri',Times,serif;
font-size:10pt;">NCC Generated</td>
          <td width="377">DtSamNcc[0][1] </td>
          <td width="377">DtSamNcc[0][2] </td>
          <td width="377"> DtSamNcc[0][3]</td>
          <td width="377">DtSamNcc[0][4] </td>
          <td width="377"> DtSamNcc[0][5]</td>
          <td width="320" valign="bottom">DtSamNcc[1][1] </td>
          <td width="320" valign="bottom"> DtSamNcc[1][2]</td>
          <td width="320" valign="bottom">DtSamNcc[1][3] </td>
          <td width="320" valign="bottom">DtSamNcc[1][4] </td>
          <td width="320" valign="bottom"> DtSamNcc[1][5]</td>
          <td width="320" valign="bottom">DtSamNcc[2][1] </td>
          <td width="320" valign="bottom"> DtSamNcc[2][2]</td>
          <td width="320" valign="bottom"> DtSamNcc[2][3]</td>
          <td width="320" valign="bottom"> DtSamNcc[2][4]</td>
          <td width="320" valign="bottom">DtSamNcc[2][5] </td>
          <td width="320" valign="bottom">DtSamNcc[3][1] </td>
          <td width="320" valign="bottom"> DtSamNcc[3][2]</td>
          <td width="320" valign="bottom">  DtSamNcc[3][3]</td>
          <td width="320" valign="bottom">  DtSamNcc[3][4]</td>
          <td width="320" valign="bottom">  DtSamNcc[3][5]</td>
          <td width="320" valign="bottom"> DtSamNcc[4][1] </td>
          <td width="320" valign="bottom">  DtSamNcc[4][2]</td>
          <td width="320" valign="bottom">  DtSamNcc[4][3]</td>
          <td width="320" valign="bottom"> DtSamNcc[4][4] </td>
          <td width="320" valign="bottom"> DtSamNcc[4][5] </td>
          <td width="320" valign="bottom">  DtSamNcc[5][1]</td>
          <td width="320" valign="bottom">  DtSamNcc[5][2]</td>
          <td width="320" valign="bottom"> DtSamNcc[5][3]</td>
          <td width="320" valign="bottom">DtSamNcc[5][4] </td>
          <td width="320" valign="bottom">DtSamNcc[5][5] </td>
          <td width="320" valign="bottom"> DtSamNcc[6][1]</td>
            <td width="320" valign="bottom">DtSamNcc[6][2] </td>
          <td width="320" valign="bottom"> DtSamNcc[6][3]</td>
          <td width="320" valign="bottom"> DtSamNcc[6][4]</td>
          <td width="320" valign="bottom">DtSamNcc[6][5] </td>
          <td width="320" valign="bottom">DtSamNcc[7][1] </td>
            <td width="320" valign="bottom">DtSamNcc[7][2] </td>
          <td width="320" valign="bottom"> DtSamNcc[7][3]</td>
          <td width="320" valign="bottom"> DtSamNcc[7][4]</td>
          <td width="320" valign="bottom"> DtSamNcc[7][5]</td>
          <td width="320" valign="bottom">DtSamNcc[8][1] </td>
            <td width="320" valign="bottom"> DtSamNcc[8][2] </td>
          <td width="320" valign="bottom"> DtSamNcc[8][3] </td>
          <td width="320" valign="bottom">DtSamNcc[8][4]  </td>
          <td width="320" valign="bottom">DtSamNcc[8][5]  </td>
          
        </tr>
      </tbody>
    </table>  
    
    
    <hr />
    <table width="100%" border="0" cellspacing="0" cellpadding="0" style="border:none;">
  <tr>
    <td style="border:none;"><table width="500" border="0" cellpadding="0" cellspacing="0" style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B; float:left;" >
      <tbody>
        <tr style="height:20px; background-color:#0E386B; color:white;font-family: 'Calibri',Times,serif;
font-size:10pt;">
          <td colspan="5" style="border-right:1px solid #ffffff;color:white;font-family: 'Calibri',Times,serif;
font-size:10pt;"><div align="center"><strong>Pending Summary</strong></div></td>
        </tr>
        <tr>
          <td width="203"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;">&nbsp;</td>
          <td width="100" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>AO</strong></div></td>
          <td width="109" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>CHA/Imorter</strong></div></td>
          <td width="88" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Inspector</strong></div></td>

             <td width="88" bgcolor="#E2EEFC"  style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B;"><div align="center"><strong>Lab</strong></div></td>
        </tr>
        <tr style="font-family:Arial, Helvetica, sans-serif;font-size:12px;color:#4B4B4B;">
          <td width="203">Before Generation of sample ID</td>
          <td width="100"> </td>
          <td width="109"> </td>
          <td width="88"> </td>
            <td width="88"> </td>
        </tr>
        <tr>
          <td width="203"> After Generation of sample ID</td>
          <td width="100"> </td>
          <td width="109"> </td>
          <td width="88"> </td>
            <td width="88"> </td>
        </tr>
      </tbody>
    </table></td>
    <td style="border:none;"><table width="300" border="0" align="left" cellpadding="0" cellspacing="0" style="font-family: 'Calibri',Times,serif;
font-size:10pt;
color:#4B4B4B; margin-left:20px; margin-top:25px; float:left;" >
      <tbody>
        <tr style="font-family:Arial, Helvetica, sans-serif;font-size:12px;color:#4B4B4B;">
          <td width="188" style="border-top:1px solid #e4e4e4"><strong>Before Generation of sample ID</strong></td>
          <td width="112" style="border-top:1px solid #e4e4e4">   10000000</td>
        </tr>
        <tr>
          <td width="188"><strong> After Generation of sample ID</strong></td>
          <td>   </td>
        </tr>
      </tbody>
    </table></td>
  </tr>
</table>

    
    </div></td>
  </tr>
  <tr>
    <td colspan="7" valign="top" style="border:none;" >&nbsp;</td>
  </tr>
  <tr>
    <td colspan="7" valign="top" style="border:none;" >&nbsp;</td>
  </tr>
  
  <tr>
    <td colspan="7" valign="top" class="sechd"><p class="ntxt"><strong><em>Thank  You,</em></strong><br />
      <br />
          <strong><em>Have  a Nice Day. </em></strong><br />
          <br />
          <span class="style2">Disclaimer : This is a SYSTEM generated message, Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify FSSAI New Delhi immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions. </span> </p></td>
  </tr>
</table>
</body>
</html>
