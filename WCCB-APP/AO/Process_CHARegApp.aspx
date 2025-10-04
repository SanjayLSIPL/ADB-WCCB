<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Process_CHARegApp.aspx.cs" Inherits="AO_Process_CHARegApp" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <script src="../JS/encmd5.js" type="text/javascript"></script>

    <script src="../JS/JScript.js" type="text/javascript"></script>
    
    <input id="fssai" runat="server" type="hidden" />
    <input type="hidden" name="challenge" value="$$CHALLENGE" />
    <input id="txtPass" type="hidden" name="TxtPass" runat="server" />
         <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #006400;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">CHA Registration - Application Detail(s) </legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <table width="100%" class="imagetable">
                                <tr style="height: 30px">
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; CHA License No.
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblCHALicNo" runat="server"></asp:Label></td>
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;Custom House Agent/Company Name
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblCompName" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="height: 30px">
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; Issued Location
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblLocation" runat="server"></asp:Label></td>
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;Date of Issue
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblDtofIssue" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="height: 30px">
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; Valid Upto
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblValUpto" runat="server"></asp:Label></td>
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;Address (Off.)
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblCHAAdd1" runat="server"></asp:Label>&nbsp;&nbsp;<asp:Label
                                            ID="lblCHAAdd2" runat="server" Visible="false"></asp:Label></td>
                                </tr>
                                <tr style="height: 30px">
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; City
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblCity" runat="server"></asp:Label></td>
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;State
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblState" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="height: 30px">
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; PIN
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblPIN" runat="server"></asp:Label></td>
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;Email
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblEmail" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="height: 30px">
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; Mobile
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;
                                        <asp:Label ID="lblMobile" runat="server"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;VAT No
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblVatNo" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="height: 30px">
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; PAN No.
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblPANNo" runat="server"></asp:Label></td>
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;CST No.
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblCSTNo" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="height: 30px">
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; Alternate Port(s) (if any)
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblAlternateport" runat="server"></asp:Label></td>
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;Telephone No.
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:Label ID="lblTeliPhone" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="height: 30px" runat="server" visible="false">
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;&nbsp; Scanned Copy of CHA License
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:HyperLink ID="lnkView" runat="server" Target="_blank" Font-Size="X-Small"
                                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="true" Font-Underline="true">View Document</asp:HyperLink>&nbsp;&nbsp;<asp:Label
                                                ID="lblNotAvailable" runat="server" Text="-N/A-" Visible="false"></asp:Label></td>
                                    <td align="left" style="width: 25%;" class="bold">
                                        &nbsp;&nbsp;Scanned Copy of Photo ID Proof
                                    </td>
                                    <td align="left" style="width: 25%;">
                                        &nbsp;&nbsp;<asp:HyperLink ID="HyperLink1" runat="server" Target="_blank" Font-Size="X-Small"
                                            Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="true" Font-Underline="true">View Document</asp:HyperLink>&nbsp;&nbsp;<asp:Label
                                                ID="lblCopyNA" runat="server" Text="-N/A-" Visible="false"></asp:Label></td>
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
                                            EmptyDataText="No Authorized person added by CHA.." EmptyDataRowStyle-HorizontalAlign="Center">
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
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
                <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Account Process options </legend>
                    <table width="100%" border="1px">
                        <tr style="height: 30px">
                            <td align="left" style="width: 25%; font-family: Tahoma" class="bold">
                                &nbsp;&nbsp;&nbsp;Remarks / Reason for Rejection&nbsp;
                            </td>
                            <td align="left" style="width: 70%">
                                <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" MaxLength="500" Width="500"
                                    Height="30px" ToolTip="Please Enter Remark(s)"></asp:TextBox>
                                <asp:HiddenField ID="P1" runat="server" Visible="false" />
                                <asp:HiddenField ID="J1" runat="server" Visible="false" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <table width="100%" border="0" cellspacing="0" cellpadding="2" align="center">
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblErrMsg" Visible="false" runat="server" ForeColor="Red"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                           <%--     <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #006400;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>--%>
                            </td>
                        </tr>
                        <tr style="height: 50px">
                            <td align="center" colspan="2">
                                <asp:Button ID="btnApprove" CssClass="button" Width="80px" runat="server" Text="Approve"
                                    OnClick="btnApprove_Click" OnClientClick="return convertTomd5_processcha();" />
                                &nbsp;&nbsp;<asp:Button Width="80px" CssClass="button" ID="BtReject" runat="server"
                                    Text="Reject" OnClientClick="return confirm('Are you sure you want to Reject Application?')"
                                    OnClick="BtReject_Click" ToolTip="Click Here To Reject Custom House Agent(CHA) Registration" />
                                &nbsp;&nbsp;<asp:Button Width="80px" CssClass="button" ID="btnBack" runat="server"
                                    Text="Back" OnClick="btnBack_Click" ToolTip="Click Here To Return Back" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
