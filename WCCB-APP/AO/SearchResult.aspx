<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="SearchResult.aspx.cs" Inherits="AO_SearchResult" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <%--<fieldset style="margin: 0;" runat="server" id="Fieldset3" class="login">
        <legend>Search Result(s)</legend>--%>

    <script type="text/jscript" language="javascript">
        function SearchValidate() {
            var txtSearch = document.getElementById('ctl00_ContentMainINSIDE_txt_Search');
            if (txtSearch.value == "") {

                alert("Please enter relevant field for the search.");
                return false;
            }
            else {
                return true;
            }
        }

    </script>

    <style type="text/css">
        .highlight {
            text-decoration: none;
            font-weight: bold;
            color: black;
            background: #CDCD00;
        }
    </style>
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td align="right">
                <table cellpadding="0" cellspacing="0">
                    <tr>
                        <td style="font-family: 'Trebuchet MS'; font-size: small; font-weight: bold">Search By :&nbsp;
                        </td>
                        <td style="vertical-align: middle;">
                            <asp:DropDownList BackColor="#EBEBEB" runat="server" ID="drp_Search" Font-Bold="True"
                                Font-Names="Trebuchet MS" Font-Size="Smaller">
                                <asp:ListItem Text="Bill Of Entry" Value="BOE"></asp:ListItem>
                                <asp:ListItem Selected="True" Text="Consignment ID" Value="CID"></asp:ListItem>
                                <asp:ListItem Text="Custom House Agent" Value="CHA"></asp:ListItem>
                                <asp:ListItem Text="Importer IE Code" Value="IEC"></asp:ListItem>
                                <asp:ListItem Text="Importer Name" Value="IMP"></asp:ListItem>
                                <asp:ListItem Text="NOC Number" Value="NOC"></asp:ListItem>
                                <asp:ListItem Text="Product Name" Value="PRD"></asp:ListItem>
                                <asp:ListItem Text="Product HS Code" Value="HSC"></asp:ListItem>
                                <asp:ListItem Text="Sample ID" Value="SMP"></asp:ListItem>
                                <asp:ListItem Text="Source Country" Value="SRC"></asp:ListItem>
                                <asp:ListItem Text="Container ID" Value="CONID"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>&nbsp;
                            <asp:TextBox runat="server" ID="txt_Search" CssClass="textEntry1"></asp:TextBox>
                        </td>
                        <td>&nbsp;
                            <asp:Button runat="server" ID="btn_Search" Width="60px" Text="Find" CssClass="button"
                                OnClick="btn_Search_Click" OnClientClick="return SearchValidate();" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label runat="server" ID="lbl_Result" ForeColor="Black" Font-Bold="True" Font-Names="Tahoma"
                    Font-Size="Smaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label runat="server" ID="lblMsg" ForeColor="Red" Font-Bold="True" Font-Names="Tahoma"
                    Font-Size="Smaller" Text="No Records Founds Matching To Your Query..." Visible="false"></asp:Label>
                <asp:GridView runat="server" Width="100%" PagerSettings-Position="Bottom" EmptyDataText="No Records Founds Matching To Your Query..."
                    EmptyDataRowStyle-HorizontalAlign="Center" PageSize="20" PagerStyle-HorizontalAlign="Right"
                    PagerStyle-CssClass="pgr" ID="grd_Search" AllowPaging="True" AutoGenerateColumns="False"
                    CssClass="mGrid1" OnPageIndexChanging="grd_Search_PageIndexChanging" OnRowDataBound="grd_Search_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label ID="Label8" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="3%" />
                            <ItemStyle HorizontalAlign="Center" Width="3%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Consignment ID">
                            <ItemTemplate>
                                <asp:Label ID="CID" Text='<%# Highlight(Eval("CID").ToString()) %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Exporting Country">
                            <ItemTemplate>
                                <asp:Label ID="CNT" Text='<%# Highlight(Eval("CNT").ToString()) %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Applicant">
                            <ItemTemplate>
                                <asp:Label ID="CHA" Text='<%# Highlight(Eval("APLCNT").ToString()) %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Application Type">
                        <ItemTemplate>
                        <asp:Label ID="AppType" Text='<%# Highlight(Eval("APPTYPE").ToString()) %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Product Details">
                            <ItemTemplate>
                                <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Bill Of Entry">
                                            <ItemTemplate>
                                                <asp:Label ID="BOE" Text='<%# Highlight(Eval("BOE").ToString()) %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Importer">
                                            <ItemTemplate>
                                                <asp:Label ID="IMP" Text='<%# Highlight(Eval("IMP").ToString()) %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Product(s)">
                                            <ItemTemplate>
                                                <asp:Label ID="PRD" Text='<%# Highlight(Eval("PRD").ToString()) %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                      <HeaderStyle HorizontalAlign="Center" Width="35%" />
                                            <ItemStyle HorizontalAlign="left" Width="35%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PNOC Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPNOC" Text='<%# Highlight(Eval("PNOC_STATUS").ToString()) %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="STT" Text='<%# Highlight(Eval("STT").ToString()) %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                             <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="41%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="ConID" Value='<%#Eval("C") %>' />
                                 
                                <asp:LinkButton runat="server" ID="lnk_ViewApps" OnClick="lnk_ViewApps_Click" ForeColor="#3B5998" Font-Bold="true"
                                    Font-Names="tahoma" Font-Size="Small" Text="View Application"></asp:LinkButton>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle HorizontalAlign="Right" CssClass="pgr"></PagerStyle>
                </asp:GridView>

                <asp:GridView runat="server" Width="100%" PagerSettings-Position="Bottom" EmptyDataText="No Records Founds Matching To Your Query..."
                    EmptyDataRowStyle-HorizontalAlign="Center" PageSize="20" PagerStyle-HorizontalAlign="Right"
                    PagerStyle-CssClass="pgr" ID="GridView1" AllowPaging="True" AutoGenerateColumns="False"
                    CssClass="mGrid1"  OnRowDataBound="GridView1_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label ID="Label8" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="3%" />
                            <ItemStyle HorizontalAlign="Center" Width="3%" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Bill Of Entry">
                                            <ItemTemplate>
                                                <asp:Label ID="BOE" Text='<%# Highlight(Eval("BOE").ToString()) %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Importer">
                                            <ItemTemplate>
                                                <asp:Label ID="IMP" Text='<%# Highlight(Eval("IMP").ToString()) %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Exporting Country">
                            <ItemTemplate>
                                <asp:Label ID="CNT" Text='<%# Highlight(Eval("CNT").ToString()) %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Applicant">
                            <ItemTemplate>
                                <asp:Label ID="CHA" Text='<%# Highlight(Eval("APLCNT").ToString()) %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <%--<asp:TemplateField HeaderText="Application Type">
                        <ItemTemplate>
                        <asp:Label ID="AppType" Text='<%# Highlight(Eval("APPTYPE").ToString()) %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>--%>

                        <asp:TemplateField HeaderText="Product Details">
                            <ItemTemplate>
                                <asp:GridView CssClass="mGrid2" runat="server" ID="GridView2" Width="100%" AutoGenerateColumns="false">
                                    <Columns>
                                       
                                       

                                        <asp:TemplateField HeaderText="Product(s)">
                                            <ItemTemplate>
                                                <asp:Label ID="PRD" Text='<%# Highlight(Eval("PRD").ToString()) %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                      <HeaderStyle HorizontalAlign="Center" Width="35%" />
                                            <ItemStyle HorizontalAlign="left" Width="35%" />
                                        </asp:TemplateField>
                                        <%--<asp:TemplateField HeaderText="PNOC Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPNOC" Text='<%# Highlight(Eval("PNOC_STATUS").ToString()) %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="STT" Text='<%# Highlight(Eval("STT").ToString()) %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                             <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="41%" />
                        </asp:TemplateField>

                       <%-- <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="ConID" Value='<%#Eval("C") %>' />
                                 <asp:HiddenField runat="server" ID="hdnBOE" Value='<%#Eval("BOE_NO") %>' />
                                <asp:LinkButton runat="server" ID="lnk_ViewApps" OnClick="lnk_ViewApps_Click" ForeColor="#3B5998" Font-Bold="true"
                                    Font-Names="tahoma" Font-Size="Small" Text="View Application"></asp:LinkButton>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                        </asp:TemplateField>--%>
                    </Columns>
                    <PagerStyle HorizontalAlign="Right" CssClass="pgr"></PagerStyle>
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
    </table>
    <%--</fieldset>--%>
</asp:Content>
