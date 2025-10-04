<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConsignmentProducts.ascx.cs"
    Inherits="UserControl_ConsignmentProducts" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />


<table width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td>
            <asp:GridView Width="100%" runat="server" ID="grd_Products" AutoGenerateColumns="False"
                CssClass="mGrid1" OnRowDataBound="grd_Products_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="2%" />
                        <ItemStyle HorizontalAlign="Center" Width="2%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Products Description" DataField="PRD">
                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                        <ItemStyle HorizontalAlign="Left" Width="12%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Manufacturer" DataField="MNF">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Exporter" DataField="ExpDtl">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>

                     <asp:TemplateField HeaderText="Quantity" Visible="false">
                        <ItemTemplate>
                               <asp:Label ID="Lbl_UnitQty" Text='<%#Eval("QT_UNIT") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                    </asp:TemplateField>

                    <%--<asp:BoundField HeaderText="Quantity" DataField="QT">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Units" DataField="UNIT">
                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                    </asp:BoundField
                    <asp:BoundField HeaderText="Invoice Value" DataField="INV">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>>--%>
                    <asp:BoundField HeaderText="Container IDs" DataField="CNT">
                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="CFS Location" DataField="CFS">
                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                    </asp:BoundField>
                  <asp:BoundField HeaderText="No. of Packages" DataField="PKGN">
                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                    </asp:BoundField>
                       <asp:BoundField HeaderText="Scientific Name" DataField="ScientificName">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                       <asp:BoundField HeaderText="Invoice No" DataField="InvoiceNo">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                     <asp:BoundField HeaderText="Invoice Date" DataField="InvoiceDate">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>

                     <asp:BoundField HeaderText="Gross Quantity" DataField="GrossQty">
                        <HeaderStyle HorizontalAlign="Center" Width="18%" />
                        <ItemStyle HorizontalAlign="Center" Width="18%" />
                    </asp:BoundField>

                    <asp:BoundField HeaderText="Net Quantity" DataField="Qty">
                        <HeaderStyle HorizontalAlign="Center" Width="18%" />
                        <ItemStyle HorizontalAlign="Center" Width="18%" />
                    </asp:BoundField>

                      <asp:BoundField HeaderText="Invoice Value (In INR)" DataField="InvoiceValue">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>

                     <asp:BoundField HeaderText="Permit No" DataField="Permitno">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Permit Date" DataField="PermitDate">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>



                      <asp:BoundField HeaderText="Type of Package" DataField="PKGT" Visible="false">
                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Certificate of Analysis" Visible="false">
                        <ItemTemplate>
                            <asp:HiddenField ID="hdnprdDocfile" runat="server" Value='<%# Eval("prdDocFile") %>' />
                            <asp:HyperLink ID="hlnk_prddocview" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                     <%--Added Nandan Rai date 16/01/2015--%>
                    <asp:TemplateField HeaderText="Label Specimen" Visible="false">
                        <ItemTemplate>
                            <asp:HiddenField ID="hdnaSpecimen" runat="server" Value='<%# Eval("Specimen_label") %>' />
                            <asp:HyperLink ID="hlnk_Specimen" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ingredient List" Visible="false">
                        <ItemTemplate>
                            <asp:HiddenField ID="hdnaIngredientList" runat="server" Value='<%# Eval("Ingredients_list") %>' />
                            <asp:HyperLink ID="hlnk_IngredientList" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="End Usage Declaration" Visible="false">
                        <ItemTemplate>
                                <asp:Label ID="lblEndUsage"  runat="server"></asp:Label><br /> <%--Added by mansi for End usage--%>
                           <asp:HiddenField ID="hdnEndDeclaration" runat="server" Value='<%# Eval("EndDeclaration") %>' />
                            <asp:HyperLink ID="hlnk_EndDeclaration" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Width="10%" Wrap="true" />
                    </asp:TemplateField>
                    <%--end nandan rai --%>
                    <asp:BoundField HeaderText="Country of Origin" DataField="COPM">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>

                    <asp:BoundField HeaderText="Manf./Date" DataField="ManfDate" Visible="false">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Expiry Date" DataField="BBDate" Visible="false">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Storage Condition" DataField="SC" Visible="false">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
