<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ViewParam.aspx.cs" Inherits="FSSAI_AO_ViewParam" Title ="FOOD IMPORT CLEARANCE SYSTEM" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>View Parameters</title>
    <link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
   
   <%-- <style type="text/css">
        .mGrid2
        {
            width: 100%;
            background-color: #fff;
            margin: 2px 0 5px 0;
            border: solid 1px #525252;
            border-collapse: collapse;
        }
        .mGrid2 td
        {
            padding: 0px;
            border: solid 1px #c1c1c1;
            color: #404040;
            font-family: Tahoma;
            font-weight: bold;
            font-size: x-small;
        }
        .mGrid2 th
        {
            padding: 1px 0px;
            color: #fff;
            background: #3B5998 url(../Imagess/grd_head.png) repeat-x top;
            border-left: solid 1px #525252;
            font-size: 0.9em;
        }
        .mGrid2 .alt
        {
            background: #3B5998 url(../Imagess/grd_alt.png) repeat-x top;
        }
        .mGrid2 .pgr
        {
            background: #3B5998 url(../Imagess/grd_pgr.png) repeat-x top;
        }
        .mGrid2 .pgr table
        {
            margin: 2px 0;
        }
        .mGrid2 .pgr td
        {
            border-width: 0;
            padding: 0 2px;
            border-left: solid 1px #666;
            font-weight: bold;
            color: #fff;
            line-height: 5px;
        }
        .mGrid2 .pgr a
        {
            color: #fff;
            text-decoration: none;
        }
        .mGrid2 .pgr a:hover
        {
            color: #C1CDCD;
            text-decoration: none;
        }
    </style>--%>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table width="100%">
            <tr>
                <td align="center" 
                    style="font-family: Tahoma; font-size: small; font-weight: bold; color: #000000">
                    Sample ID :
                    <asp:Label ID="lblSam" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:GridView ID="GVLabPFA" CssClass="mGrid1" runat="server" Width="100%" AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField HeaderText="Parameter Tested" DataField="ParameterTested" HeaderStyle-Width="20%"
                                ItemStyle-Width="20%" ItemStyle-Height="20px" />
                            <asp:BoundField HeaderText="PFA/DGCHS Value" DataField="PFA_Value" HeaderStyle-Width="20%"
                                ItemStyle-Width="20%" ItemStyle-Height="20px" />
                            <asp:BoundField HeaderText="Method" DataField="Method" HeaderStyle-Width="20%" ItemStyle-Width="20%"
                                ItemStyle-Height="20px" />
                            <asp:BoundField HeaderText="Result Value" DataField="Result" HeaderStyle-Width="20%"
                                ItemStyle-Width="20%" ItemStyle-Height="20px" />
                            <asp:BoundField HeaderText="Remarks" DataField="Remarks" HeaderStyle-Width="20%"
                                ItemStyle-Height="20px" />
                        </Columns>
                    </asp:GridView>
                    <asp:Label ID="lblMsg" Font-Bold="true" ForeColor="Red" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
