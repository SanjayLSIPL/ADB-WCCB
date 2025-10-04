<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ApprovedCHAFullDetails.aspx.cs" Inherits="AO_ApprovedCHAFullDetails"
    Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
<style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">CHA Detail(s)</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <table width="100%" class="imagetable">
                                <tr style="height: 30px">
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; CHA License No.
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblCHALicNo" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp;Custom House Agent/Company Name
                                    </td>
                                    <td style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblCompName" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 30px">
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; Issued Location
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblLocation" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp;Date of Issue
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblDtofIssue" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 30px">
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; Valid Upto
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;
                                        <asp:Label ID="lblValUpto" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp;Address (Off.)
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblCHAAdd1" runat="server"></asp:Label>
                                        &nbsp;&nbsp;<asp:Label ID="lblCHAAdd2" runat="server" Visible="false"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 30px">
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; City
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblCity" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp;State
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblState" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 30px">
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; PIN
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblPIN" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp;Email
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblEmail" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 30px">
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; Mobile
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblMobile" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp;VAT No
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblVatNo" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 30px">
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; PAN No.
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblPANNo" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp;CST No.
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblCSTNo" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 30px">
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; Alternate Port(s) (if any)
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblAlternateport" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp;TeliPhone No.
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        <asp:Label ID="lblTeliPhone" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 30px" runat="server" visible="false">
                                    <td style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; Scanned Copy of CHA License
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:HyperLink ID="lnkView" runat="server" Target="_blank" Font-Size="X-Small"
                                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Font-Underline="true">View Document</asp:HyperLink>
                                        &nbsp;&nbsp;<asp:Label ID="lblNotAvailable" runat="server" Text="-N/A-" Visible="false"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp;Scanned Copy of Photo ID Proof
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:HyperLink ID="lnkView1" runat="server" Target="_blank" Font-Size="X-Small"
                                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Font-Underline="true">View Document</asp:HyperLink>
                                        &nbsp;&nbsp;<asp:Label ID="lblNotAvailable1" runat="server" Text="-N/A-" Visible="false"></asp:Label>
                                    </td>
                                </tr>

                                 <tr style="height: 30px">
                                    <td style="width: 25%;" class="bold" >
                                        &nbsp;&nbsp;&nbsp; Remark By AO
                                    </td>
                                     <td style="width: 25%;"  colspan="3">
                                         <asp:Label ID="lblRemark" runat="server" Text="N/A"></asp:Label>
                                    </td>
                                   
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Authorized Persons Detail(s) </legend>
                    <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Always">
                        <ContentTemplate>
                            <table width="100%">
                                <tr>
                                    <td style="width: 100%">
                                        <asp:GridView ID="GVAuthorizedPersons" CssClass="mGrid2" runat="server" AutoGenerateColumns="false"
                                            EmptyDataText="No authorized person added by CHA.." EmptyDataRowStyle-HorizontalAlign="Center">
                                            <Columns>
                                                <asp:BoundField HeaderText="Name" DataField="CHA_AuthPerson" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                <asp:BoundField HeaderText="Designation" DataField="Designation" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                <asp:BoundField HeaderText="Email" DataField="Email" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                <asp:BoundField HeaderText="Mobile" DataField="Mobile" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                <asp:BoundField HeaderText="City" DataField="City" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                                <asp:BoundField HeaderText="Port" DataField="Port" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px" />
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                            <table width="100%">
                                <tr>
                                    <td align="center" style="width: 100%">
                                        <asp:Button ID="btnBack" runat="server" CssClass="button" Width="70px" Text="Back"
                                            OnClick="btnBack_Click" />
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
