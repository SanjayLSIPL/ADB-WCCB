<%@ Control Language="C#" AutoEventWireup="true" CodeFile="EditCFSLocations.ascx.cs" Inherits="UserControl_EditCFSLocations" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table id="tblMain" runat="server" width="100%" align="center" border="0">
    <tr>
        <td style="width: 100%;">

            <table width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px; border-width: 1px; border-color: #C0C0C0; width: 25%;">&nbsp;Existing CFS
                        Location&nbsp;<font size="1" color="red">*</font></td>
                    <td align="left" style="border-style: solid solid none solid; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">&nbsp;
                       
                      
                        <asp:ListBox runat="server" ID="lstExtCFS" MultiSelectionSeparator="/" SelectionMode="Multiple"
                                    ToolTip="Press hold Ctrl Key to Select Multiple Country" Width="100%" EmptyText="Select CFS Location..."
                                    Font-Bold="true" Font-Size="8pt"></asp:ListBox>
                        <br />
                        <asp:RequiredFieldValidator ID="rfqIGM" runat="server" ControlToValidate="lstExtCFS" ErrorMessage="Please select atleast one CFS." CssClass="Error" ValidationGroup="CFS"></asp:RequiredFieldValidator>
                    </td>
                    <td align="left" class="bold" style="width: 25%; height: 25px; border-style: solid solid none none; border-width: 1px; border-color: #C0C0C0;">&nbsp;CFS to be Changed&nbsp;<font size="1" color="red">*</font>
                    </td>
                    <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%; vertical-align: middle;">&nbsp;
                       <asp:DropDownList ID="drpCFSLocation" runat="server" Width="100%" Font-Bold="true"
                                    Font-Size="8pt">
                                </asp:DropDownList><br />
                              <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ValidationGroup="CFS"
                                    Display="Dynamic" ControlToValidate="drpCFSLocation" InitialValue="0" ErrorMessage="Select CFS Location."
                                    Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr id="trBOEHide" runat="server">
                    <td align="left" class="bold" style="border-style: solid solid none solid; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%;">&nbsp;</td>
                    <td align="left" style="border-style: solid none none none; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%;">&nbsp;</td>
                    <td align="left" class="bold" style="width: 25%; border-style: solid solid none solid; height: 25px; border-width: 1px; border-color: #C0C0C0;">&nbsp;</td>
                    <td align="left" style="width: 25%; border-style: solid solid none none; border-width: 1px; height: 25px; border-color: #C0C0C0; vertical-align: top">&nbsp;</td>
                </tr>
                <tr>
                    <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px; border-width: 1px; border-color: #C0C0C0; width: 25%;">
                        <asp:HiddenField ID="hdnPortID" runat="server" />
                    </td>
                    <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px; border-color: #C0C0C0; width: 25%;">&nbsp;
                      
                    </td>
                    <td align="left" class="bold" style="width: 25%; height: 25px; border-style: solid solid none none; border-width: 1px; border-color: #C0C0C0;">
                        <asp:Button CssClass="button" runat="server" ID="btnUpdate" Text="Update" ValidationGroup="CFS" OnClick="btnUpdate_Click" Width="79px"></asp:Button>
                    </td>
                    <td align="left" style="width: 25%; border-style: solid solid none none; height: 25px; border-width: 1px; border-color: #C0C0C0;">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; text-align: center">
                        <div align="center" style="width: 100%;">
                            <div align="center" runat="server" id="DIV_SC" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-size: smaller; color: #006400;">
                                <asp:Label runat="server" ID="lbl_Success" Font-Bold="True" Font-Size="9pt"></asp:Label>
                            </div>
                        </div>
                        <div align="center" runat="server" id="DIV_ER" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-size: smaller; color: #CC0066;" visible="false">
                            <asp:Label ID="lbl_Error" runat="server" Width="500px"></asp:Label>
                        </div>

                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>