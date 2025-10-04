<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="UpdateBOEforPADS(FIPS).aspx.cs" Inherits="CHA_List_Payment" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <%-- <script type="text/javascript" src="../JS/jquery-1.6.min.js"></script>--%>
   <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
   

    <style>
        .modalBackground
        {
            background-color: White;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
    </style>
    <table align="center" width="100%" style="border: 0px solid #808080" onload="Hide()">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <tr>
            <td align="left">
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>List of Application(s) - For BOE Update(FIPS)</legend>
                    <asp:HiddenField ID="Cost" runat="server" />
                    <asp:HiddenField ID="Tax" runat="server" />
                    <asp:GridView ID="GV_Payment" Width="100%" runat="server" PageSize="20" AutoGenerateColumns="False"
                        CssClass="mGrid1" PagerStyle-CssClass="pgr" AllowPaging="true" EmptyDataText="No Application(s) Found..."
                        OnRowDataBound="GV_Payment_RowDataBound" OnPageIndexChanging="GV_Payment_PageIndexChanging">
                        <EmptyDataRowStyle HorizontalAlign="Center" Font-Bold="false" Font-Size="Smaller"
                            Font-Names="Tahoma" ForeColor="Red" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID" ItemStyle-Width="10%">
                                <ItemTemplate>
                                    <asp:Label ID="lblAppID" Text='<%#Eval("AppIDWithDate") %>' runat="server"></asp:Label>
                                    <asp:Label ID="lblAppNum" Text='<%#Eval("ConsignmentID") %>' runat="server" Visible="false"></asp:Label>
                                    <asp:HiddenField ID="hdnSTax" runat ="server"  />
                                     <%--Added By Nandan Rai date(14/03/2016) --%>
                                    <%--<asp:HiddenField ID="HdnChkStatus" runat="server" Value='<%#Eval("CHKLST_STATUS") %>' /> --%>
                                    <%--<asp:HiddenField ID="HdnCorrection_Status" runat="server" Value='<%#Eval("Correction_Status") %>' /> --%>
                                    <%--End Nandan Rai --%>
                                </ItemTemplate>
                                <ItemStyle />
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>                          
                            <asp:TemplateField HeaderText="Product Details" ItemStyle-Width="60%">
                                <ItemTemplate>
                                    <asp:GridView ID="gvSampleDetails" AutoGenerateColumns="false" CssClass="mGrid2"
                                        runat="server" Width="100%">
                                        <Columns>
                                            <%--<asp:BoundField HeaderText="BOE" DataField="BillofEntry" ItemStyle-Width="20%" ItemStyle-HorizontalAlign="Center" />--%>
                                            <asp:BoundField HeaderText="PRODUCT" DataField="Prd" ItemStyle-Width="30%" HeaderStyle-Width ="30%" ItemStyle-HorizontalAlign="Left" />
                                             <asp:BoundField HeaderText="Importer Name" DataField="ImporterName" ItemStyle-Width="30%" HeaderStyle-Width ="30%" ItemStyle-HorizontalAlign="Left" />
                                           
                                        </Columns>
                                    </asp:GridView>
                                    
                                    <asp:HiddenField ID="hdnTotSample" runat="server" />
                                    <asp:HiddenField ID="hdn_Noofsmpls" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                          
                            <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="Action" ItemStyle-Width="8%">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("ConsignmentID")%>' />
                                    <asp:HiddenField ID="AppType" runat="server" Value='<%#Bind("ApplicationType")%>' />
                                    <asp:HiddenField ID="hdnAOflagPay" runat="server" Value='<%#Bind("AOApproval")%>' />
                                    <asp:HiddenField ID="hdn_by" runat="server" Value='<%#Bind("Createdby")%>' />
                                      <asp:HiddenField ID="hdnstatus" runat="server" Value='<%#Bind("Status")%>' />
                                    <asp:HiddenField ID="hdnTransId" runat="server" Value='<%#Bind("TransactionID")%>' />
                                     <asp:HiddenField ID="hdnResponseCode" runat="server" Value='<%#Bind("ResponseCode")%>' />
                                    <asp:HiddenField ID="hdnPADR" runat="server" Value='<%#Bind("PADR")%>' />
                                     <asp:HiddenField ID="HdnPort" runat="server" Value='<%#Bind("PortofEntry")%>' />
                                    <asp:HiddenField ID="hdnPADR_Status" runat="server" Value='<%#Bind("PADR_Status")%>' />
                                    <asp:LinkButton ID="lnkEnterBOE" runat="server" Text="Enter BoE" CommandName="Process" Font-Size="X-Small"
                                        Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkProcess_Click" Font-Underline="false"></asp:LinkButton>
                                    
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
   
</asp:Content>
