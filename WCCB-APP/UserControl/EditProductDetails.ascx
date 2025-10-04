<%@ Control Language="C#" AutoEventWireup="true" CodeFile="EditProductDetails.ascx.cs" Inherits="UserControl_EditProductDetails" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table id="tblMain" runat="server" width="100%" align="center" border="0">
    <tr>
        <td id="trAddGAprdHead" runat="server" align="left" colspan="4">
            <fieldset runat="server" id="Fieldset3" class="login" style="width: 940px;">
                <legend>Product Details</legend>
                <table style="width: 940px;">
                    <tr id="trAddGAprdValue" runat="server">
                        <td>
                            <asp:GridView Width="100%" runat="server" ID="grd_Products" AutoGenerateColumns="False"
                                CssClass="mGrid1">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Products Description" DataField="PRD">
                                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                        <ItemStyle HorizontalAlign="Left" Width="20%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Manufacturer" DataField="MNF">
                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Exporter" DataField="ExpDtl">
                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Quantity" DataField="QT">
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Units" DataField="UNIT">
                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Invoice Value" DataField="INV">
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Container IDs" DataField="CNT">
                                        <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                        <ItemStyle HorizontalAlign="Center" Width="13%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="CFS Location" DataField="CFS">
                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="No. of Packages" DataField="PKGN">
                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Type of Package" DataField="PKGT">
                                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Certificate of Analysis">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnprdDocfile" runat="server" Value='<%# Eval("prdDocFile") %>' />
                                            <asp:HyperLink ID="hlnk_prddocview" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                                ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Country of Origin" DataField="COPM">
                                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                    </asp:BoundField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            Action
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnBOE" Value='<%#Bind("BillofEntry")%>' runat="server" />
                                            <asp:HiddenField ID="hdnProduct" Value='<%#Bind("HSCode")%>' runat="server" />
                                            <asp:HiddenField ID="hdnItemCode" Value='<%#Bind("ItemCode")%>' runat="server" />
                                          <asp:LinkButton ID="lnkPrdEdit" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                ForeColor="#3B5998" Font-Bold="True" OnClick="lnkPrdEdit_OnClick" Text="EDIT"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </fieldset>
        </td>
    </tr>
    <tr id="trAddGADetails" runat="server" visible="false">
        <td colspan="4" width="100%">
            <fieldset runat="server" id="Fieldset61" class="login" style="width: 940px;">
                <legend>Edit Product Details </legend>
                <%--<asp:UpdatePanel ID="UpdatePanel3" runat="server" RenderMode="Inline">
                        <ContentTemplate>--%>
                <table cellpadding="0" cellspacing="0" style="width: 940px;">
                    <tr>
                        <td style="border-style: solid solid solid solid; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                            <b>Product description as<br />
                                per Bill of Entry</b>&nbsp;<font size="1" color="red">*</font>
                        </td>
                        <td style="border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                            <asp:TextBox CssClass="textEntry1" ID="txt_ItemDBOE" ToolTip="Enter Item Description as per bill of entry"
                                Width="200px" runat="server" TextMode="MultiLine" Height="50px" MaxLength="200" Font-Bold="true"
                                Font-Size="8pt"></asp:TextBox>

                            <asp:Label ID="lblErrItemDescGA" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                            <asp:RequiredFieldValidator ID="Req_FieldGA0" runat="server" ValidationGroup="GA"
                                ControlToValidate="txt_ItemDBOE" ErrorMessage="Enter Item Description as per BOE"
                                Display="Dynamic" Width="98%" CssClass="Error"></asp:RequiredFieldValidator>
                        </td>
                        <td style="border-color: #C0C0C0; border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px;">
                            <b>
                                <asp:Label ID="lblCntHeader" runat="server" Text="Flight No./Container ID"></asp:Label></b>&nbsp;<font
                                    size="1" color="red">*</font>
                        </td>
                        <td style="border-style: solid solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                            <asp:TextBox CssClass="textEntry1" ID="txtNoofContGA" runat="server" Wrap="true"
                                TextMode="MultiLine" Height="50px" Font-Bold="true" Font-Size="8pt" Width="200px"></asp:TextBox>

                            <asp:Label ID="lbl_ErrorNoofContGA" runat="server" CssClass="Error" Visible="false"></asp:Label>
                            <asp:RequiredFieldValidator ID="Req_FieldGA4" runat="server" ValidationGroup="GA"
                                Display="Dynamic" ControlToValidate="txtNoofContGA" ErrorMessage="Enter Container IDs."
                                CssClass="Error"></asp:RequiredFieldValidator>
                        </td>

                    </tr>
                    <tr>
                        <td align="left" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Country of Origin/Processing/Manufacturing&nbsp;<font size="1" color="red">*</font>
                        </td>
                        <td align="left" style="border-width: 1px; border-style: none solid solid none; width: 25%; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                            <asp:DropDownList runat="server" ID="DDL_COPMGA" ToolTip="Please select country of Origin/Processing/Manufacturing"
                                Width="200px" Font-Bold="true" Font-Size="8pt">
                            </asp:DropDownList>
                            <br />
                 <%--           <asp:RequiredFieldValidator ID="RequiredFieldValidator29" runat="server" ControlToValidate="DDL_COPMGA"
                                ErrorMessage="Select country of Origin/Processing/Manufacturing." InitialValue="0"
                                ValidationGroup="GA" Display="Dynamic" CssClass="Error"></asp:RequiredFieldValidator>--%>
                            <asp:Label ID="Label7" runat="server" Visible="false" ForeColor="Red"
                                CssClass="Error"></asp:Label>
                        </td>
                        <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; font-weight: bold; padding-left: 5px; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"></td>
                        <td style="border-style: none solid solid none; border-width: 1px; width: 25%; text-align: left; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"></td>
                    </tr>
                    <tr>
                        <td style="border-style: none solid none solid; border-width: 1px; width: 100%; text-align: center; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                            colspan="4">
                            <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                <asp:Label ID="lblprderror" runat="server"></asp:Label>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td style="border-style: none solid solid solid; border-width: 1px; width: 100%; text-align: center; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                            colspan="4">
                            <asp:Label ID="lblMessageGA" ForeColor="Red" runat="server" Width="500px"></asp:Label><br />
                            <asp:Button ID="lnkUpdateProduct" ValidationGroup="GA" runat="server" Font-Bold="True" OnClick="lnkUpdateProduct_Click"
                                Text="Update Product" CssClass="button" Width="100px" />
                            &nbsp;&nbsp;
                                        <asp:Button ID="lnkEditCancel" CausesValidation="false" Font-Bold="True" runat="server"
                                            OnClick="lnkEditCancel_Click" Text="Cancel" CssClass="button" Width="100px" />
                        </td>
                    </tr>
                </table>
                <%-- </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="lnkEditProduct" />
                           <%-- <asp:PostBackTrigger ControlID="lnkEditCancel" />
                        </Triggers>
                    </asp:UpdatePanel>--%>
            </fieldset>
        </td>
    </tr>
</table>
