<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ConVsPrdCategory.aspx.cs" Inherits="AO_MIS_ConVsPrdCategory" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="3" cellspacing="3">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Report on Consignment Number(s) Vs Product Category</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td colspan="2" align="center" style="border: 1px solid #808080; width: 100%; color: #E5E5E5;
                                background-color: #3B5998; height: 25px; font-family: Tahoma; font-size: 9pt;
                                font-weight: bold">
                                Consignment(s) Vs Product Category Statistics
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="border-style: none solid solid solid; width: 100%; border-width: 1px;
                                border-color: #808080">
                                <asp:Chart ID="Chart1" Width="1000px" Height="600px" runat="server">
                                    <Titles>
                                        <asp:Title Font="Tahoma, 8.25pt" Text="Variation In Number Of New Application(s) For Last 15 Days."
                                            Name="Title1">
                                        </asp:Title>
                                    </Titles>
                                    <Series>
                                        <asp:Series Name="Categories" Color="59, 89, 152" IsXValueIndexed="true" MarkerStyle="Circle" MarkerColor="#5E2612" ChartType="Line" MarkerStep="1"
                                            ChartArea="ChartArea1" BorderWidth="3">
                                        </asp:Series>
                                    </Series>
                                    <ChartAreas>
                                        <asp:ChartArea Name="ChartArea1">
                                        
                                        </asp:ChartArea>
                                    </ChartAreas>
                                </asp:Chart>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
