<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Search.aspx.cs" Inherits="CUSTOMS_Search" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <div style="background-color:#3B5998; text-align:right;visibility:hidden;">
        <asp:LinkButton ID="lnkBtnLogout" runat="server" Text="Logout" Font-Bold="true" ForeColor="White" OnClick="lnkBtnLogout_Click"></asp:LinkButton>&nbsp;&nbsp;
    </div>

     <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.7.2/jquery.min.js"></script>
    <script src="../JS/Validations.js" type="text/javascript"></script>
   
    <script type="text/javascript">
        $(document).ready(function () {
            $('[Id$=btn_Find]').click(function () {
                if ($('[Id$=txt_BOE]').val() != "" && $('[Id$=txtnocno]').val() != "" && $('[Id$=Txt_PNOC]').val() != "") {
                    alert('Please search with only one criteria.');
                    $('[Id$=txt_BOE]').val("");
                    $('[Id$=txtnocno]').val("");
                    $('[Id$=Txt_PNOC]').val("");
                    return false;
                }
                else if ($('[Id$=txt_BOE]').val() != "" && $('[Id$=txtnocno]').val() != "") {
                    alert('Please search with only one criteria.');
                    $('[Id$=txt_BOE]').val("");
                    $('[Id$=txtnocno]').val("");

                    return false;
                }
                else if ($('[Id$=txtnocno]').val() != "" && $('[Id$=Txt_PNOC]').val() != "") {
                    alert('Please search with only one criteria.');

                    $('[Id$=txtnocno]').val("");
                    $('[Id$=Txt_PNOC]').val("");
                    return false;
                }
                else if ($('[Id$=txt_BOE]').val() != "" && $('[Id$=Txt_PNOC]').val() != "") {
                    alert('Please search with only one criteria.');
                    $('[Id$=txt_BOE]').val("");

                    $('[Id$=Txt_PNOC]').val("");
                    return false;
                }
            });
        });
    </script>

    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Search For NOC/NCC Status</legend>
                 <%--   <table width="100%">
                        <tr>
                            <td align="right" class="bold">Bill Of Entry Number
                            </td>
                            <td align="left">
                                <asp:TextBox MaxLength="7" ToolTip="Seven digits numeric value only." onkeypress="return isNumberKey(event);"
                                    runat="server" ID="txt_BOE"></asp:TextBox>
                            </td>

                            <td>OR
                            </td>

                            <td align="right" class="bold">NOC/NCC Number
                            </td>
                            <td align="left">
                                <asp:TextBox ToolTip="Enter Noc Number" runat="server" ID="txtnocno"></asp:TextBox>
                                &nbsp;
                                                            <asp:Button runat="server" ID="btn_Find" OnClick="btn_Find_Click" OnClientClick="aspnetForm.target ='_self';"
                                                                Text="Search" Width="60px" CssClass="button" />
                                &nbsp;
                                <asp:Button runat="server" ID="btnsearchall" Text="Show All" Width="60px"
                                    CssClass="button" OnClick="btnsearchall_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="6">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                    </table>--%>
                      <table width="100%">
                        <tr>
                            <td align="right" class="bold">Bill Of Entry Number
                            </td>
                            <td align="left">
                                <asp:TextBox MaxLength="7" ToolTip="Seven digits numeric value only." onkeypress="return isNumberKey(event);"
                                    runat="server" ID="txt_BOE"></asp:TextBox>
                            </td>

                            <td>OR
                            </td>

                            <td align="right" class="bold">NOC/NCC Number
                            </td>
                            <td align="left">
                                <asp:TextBox ToolTip="Enter Noc Number" runat="server" ID="txtnocno"></asp:TextBox>
                               
                                                          


                            </td>
                            <td>OR
                            </td>
                            <td align="right" class="bold">PNOC Number</td>
                            <td  align="left">

                                <asp:TextBox  runat="server" ID="Txt_PNOC"></asp:TextBox>

                            </td>
                        </tr>
                       <%-- <tr>
                            <td align="right" class="bold">PNOC NUMBER:</td>
                            <td colspan="4" align="left">

                                <asp:TextBox  runat="server" ID="Txt_PNOC"></asp:TextBox>

                            </td>
                        </tr>--%>
                        <tr>
                            <td align="center" colspan="8">
                                  <asp:Button runat="server" ID="btn_Find" OnClick="btn_Find_Click" OnClientClick="aspnetForm.target ='_self';"
                                                                Text="Search" Width="60px" CssClass="button" />
                                &nbsp;<asp:Button runat="server" ID="btnsearchall" Text="Show All" Width="60px"
                                    CssClass="button" OnClick="btnsearchall_Click" />
                            </td>
                        </tr>

                        <tr>
                            <td colspan="8">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                    </table>
                    <div style="background-color:#3B5998; text-align:center; font-weight:bold;" id="trRecordCount">
                             <asp:Label ID="LblRcount" runat="server" ForeColor="White"></asp:Label>
                    </div>
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No Records Found....." AllowPaging="True"
                        PageSize="20" runat="server" ID="grd_ListNOCApps" Width="100%" AutoGenerateColumns="False"
                        OnRowDataBound="grd_ListNOCApps_RowDataBound" OnPageIndexChanging="grd_ListNOCApps_PageIndexChanging">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Consignment ID" DataField="CID">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:BoundField>
                           <asp:BoundField HeaderText="CFS Location" DataField="CFSLOC">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Importer" DataField="IMP">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle Width="13%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Applicant (CHA/IMPORTER)" DataField="aplcnt">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle Width="13%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="BOE" HeaderText="Bill Of Entry">
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="BOEDT" HeaderText="BOE Date">
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="PRD" HeaderText="Product" />
                              <%--Added By Nandan Rai date (14/04/2016)--%>
                            <asp:TemplateField HeaderText="PNOC Number">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PNOCNo" runat="server" Text='<%# Bind("PNOCNo") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <%--END NANDAN RAI--%>
                            <asp:TemplateField HeaderText="NOC/NCC Number">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_nocno" runat="server" Text='<%# Bind("NOCNo") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Status"  Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Status" runat="server" Text='<%# Bind("STT") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:LinkButton Font-Bold="true" Font-Size="X-Small" Text="View NOC/NCC" Font-Names="tahoma" ForeColor="Blue"
                                        runat="server" ID="lnk_NOC" OnClick="lnk_NOC_Click" OnClientClick="aspnetForm.target ='_blank';"></asp:LinkButton><br />
                                    <%--Added  By Nandan Rai date(14/04/2016)--%>
                                     <asp:LinkButton Font-Bold="true" Font-Size="X-Small" Text="View PNOC" Font-Names="tahoma" ForeColor="Blue"
                                        runat="server" ID="lnk_PNOC" OnClick="lnk_PNOC_Click" OnClientClick="aspnetForm.target ='_blank';"></asp:LinkButton>
                                    <%--END Nandan Rai--%>
                                    <%--<asp:HyperLink runat="server" Visible="false" Font-Bold="true" Font-Size="X-Small"
                                        Font-Names="tahoma" ID="lnk_Report" Target="_blank" Text="View Report" NavigateUrl='<%# Bind("REPORT") %>'></asp:HyperLink>--%>
                                    <%--<asp:HiddenField runat="server" ID="hdn_Report" Value='<%# Bind("REPORT") %>' />--%>
                                    <asp:HiddenField runat="server" ID="hdn_CID" Value='<%# Bind("CID") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_BOE" Value='<%# Bind("BOE") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_Item" Value='<%# Bind("ITEMcode") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_HS" Value='<%# Bind("HSCode") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_NOCStatus" Value='<%# Bind("NOCStatus") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="9%" VerticalAlign="Middle" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
