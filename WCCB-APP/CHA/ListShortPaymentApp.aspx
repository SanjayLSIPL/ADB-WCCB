<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListShortPaymentApp.aspx.cs" Inherits="CHA_ListShortPaymentApp" MasterPageFile="~/SiteInner.master"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script language="javascript" type="text/javascript">
        function ShowMyModalPopup(customerid) {
            var modal = document.getElementById("ctl00_ContentPlaceHolderMain_MPE1");
            modal.show();
        }

        function Hide() {
            var A = document.getElementById("ctl00$ContentPlaceHolderMain$MPE1");
            A.style.display = 'none';
        }

        function fnClickUpdate(sender, e) {
            __doPostBack(sender, e);
        }

    </script>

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
                    <legend>List of Application(s) - For Short Payment</legend>
                    <asp:HiddenField ID="Cost" runat="server" />
                    <asp:HiddenField ID="Tax" runat="server" />
                    <asp:GridView ID="GV_Payment" Width="100%" runat="server" PageSize="20" AutoGenerateColumns="False"
                        CssClass="mGrid1" PagerStyle-CssClass="pgr" AllowPaging="true" EmptyDataText="No Application(s) Found..."
                        OnRowDataBound="GV_Payment_RowDataBound" OnPageIndexChanging="GV_Payment_PageIndexChanging">
                        <EmptyDataRowStyle HorizontalAlign="Center" Font-Bold="false" Font-Size="Smaller"
                            Font-Names="Tahoma" ForeColor="Red" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No" ItemStyle-VerticalAlign="Top">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center"  />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Location" DataField="Location" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top"/>

                            
                                                   
                            <asp:TemplateField HeaderText="Sample Details" ItemStyle-Width="70%">
                                <ItemTemplate>
                                    <asp:GridView ID="gvSampleDetails" AutoGenerateColumns="false" CssClass="mGrid2"
                                        runat="server" Width="100%">
                                        <Columns>
                                            <%--<asp:BoundField HeaderText="BOE" DataField="BillofEntry" ItemStyle-Width="20%" ItemStyle-HorizontalAlign="Center" />--%>
                                          <%--  <asp:BoundField HeaderText="PRODUCT" DataField="Prd" ItemStyle-Width="30%" HeaderStyle-Width ="30%" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField HeaderText="HSCODE" DataField="HS" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />--%>
                                     <%--       <asp:TemplateField HeaderText="Consignment ID" ItemStyle-Width="10%">
                                        <ItemTemplate>
                                           
                                            <asp:Label ID="lblAppNum" Text='<%#Eval("ConsignmentID") %>' runat="server" Visible="false"></asp:Label>
                                            <asp:HiddenField ID="hdnSTax" runat ="server"  />
                                        </ItemTemplate>
                                        <ItemStyle />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>--%>
                                            <asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />
  
                                            <asp:BoundField HeaderText="Sample ID" DataField="SAMPLEID" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />

                                            <asp:BoundField HeaderText="Sample Type" DataField="SAMPLETYPE" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />
                                            
                                            <asp:BoundField HeaderText="Short Payment(INR)" DataField="ShortPayment" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Port" DataField="Port" ItemStyle-Width="30%" HeaderStyle-Width ="30%" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField HeaderText="Payment Date" DataField="PaymentDate" ItemStyle-Width="10%" HeaderStyle-Width ="30%" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField HeaderText="Lab Analysis End Date" DataField="AEDATE" ItemStyle-Width="10%" HeaderStyle-Width ="30%" ItemStyle-HorizontalAlign="Left" />

<%--                                            <asp:BoundField HeaderText="Service Tax" DataField="TaxFee" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />--%>
                                        </Columns>
                                    </asp:GridView>
                                    
                                    <%--<asp:HiddenField ID="hdnTotSample" runat="server" />
                                    <asp:HiddenField ID="hdn_Noofsmpls" runat="server" />--%>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Amount (INR)" ItemStyle-Width="8%" ItemStyle-VerticalAlign="Top">
                                <ItemTemplate>
                                    <asp:Label ID="lblAmount" runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="Action" ItemStyle-Width="8%" ItemStyle-VerticalAlign="Top">
                                <ItemTemplate>
                                   <%-- <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("ConsignmentID")%>' />--%>
                                     <asp:HiddenField ID="hdnLocation" runat="server" Value='<%#Bind("Location")%>' />
                                   <%-- <asp:HiddenField ID="AppType" runat="server" Value='<%#Bind("ApplicationType")%>' />
                                    <asp:HiddenField ID="hdnAOflagPay" runat="server" Value='<%#Bind("AOApproval")%>' />
                                    <asp:HiddenField ID="hdn_by" runat="server" Value='<%#Bind("Createdby")%>' />--%>
                                     <%-- <asp:HiddenField ID="hdnstatus" runat="server" Value='<%#Bind("Status")%>' />
                                    <asp:HiddenField ID="hdnTransId" runat="server" Value='<%#Bind("TransactionID")%>' />
                                     <asp:HiddenField ID="hdnResponseCode" runat="server" Value='<%#Bind("ResponseCode")%>' />--%>
                                    <asp:HiddenField ID="hdnMTxnID" runat="server"  />
                                    <asp:LinkButton ID="lnkProcess" runat="server" Text="Pay" CommandName="Process" Font-Size="X-Small"
                                        Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkProcess_Click"></asp:LinkButton><br />
                                    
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
    <table>
        <tr>
            <td>
                <asp:Panel ID="PanelModal" runat="server" Style="cursor: move; background-color: #3B5998;
                    border: solid 1px Gray; color: Black; display: none;">
                    <table width="300px" border="0" cellpadding="0" cellspacing="0" style="background-color: White;">
                        <tr>
                            <td style="background-color: #3B5998; color: White; font-weight: bold;">
                                Select Payment Mode
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <br />
                                <asp:LinkButton ID="HypOnline" runat="server" Text="Pay Online" OnClick="HypOnline_Click"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <br />
                                <asp:LinkButton ID="HypDemand" runat="server" Text="Pay Via Demand Draft" OnClick="HypDemand_Click"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Visible="false"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <br />
                                &nbsp;<asp:Button ID="BtnClose" runat="server" Text="Close" CssClass="button" OnClick="BtnClose_Click">
                                </asp:Button>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="PanelModal" PopupControlID="PanelModal"
                    DropShadow="false" Animations="" RepositionMode="RepositionOnWindowResize" BackgroundCssClass="modalBackground"
                    Drag="false">
                </cc1:ModalPopupExtender>
            </td>
        </tr>
    </table>
</asp:Content>

