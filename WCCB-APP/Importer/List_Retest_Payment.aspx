<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="List_Retest_Payment.aspx.cs" Inherits="CHA_List_Retest_Payment" %>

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
    <table align="center" width="100%" style="border: 0px solid #808080" cellpadding="0"
        cellspacing="0">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset1" class="login" style="margin: 0px;">
                    <legend>List of Application(s) - For Payment (Re-Test Cases)</legend>
                    <asp:UpdatePanel runat="server" ID="pnl" UpdateMode="Always">
                        <ContentTemplate>
                            <br />
                            <asp:GridView AllowRecordSelection="false" ID="grid1" runat="server" CssClass="mGrid1"
                                CallbackMode="true" Serialize="true" FolderStyle="~/css/styles/premiere_blue"
                                AutoGenerateColumns="false" AllowFiltering="true" AllowGrouping="true" EnableRecordHover="true"
                                Width="100%" AllowAddingRecords="false" EmptyDataText="ZERO APPLICATIONS IN THIS CATEGORY AS OF NOW...!!! " EmptyDataRowStyle-HorizontalAlign ="Center" OnRowDataBound="grid1_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="AppDt" HeaderText="Consignment ID" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20%" HeaderStyle-Width="20%" />
                                    <asp:BoundField DataField="IMP" HeaderText="Importer" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="PRD" HeaderText="Product" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-Width="25%" HeaderStyle-Width="25%" />
                                    <asp:BoundField DataField="AMT" HeaderText="Amount (INR)" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" />
                                    <asp:TemplateField HeaderText="Action" runat="server">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("AP")%>' />
                                            <asp:HiddenField ID="hdnBOE" runat="server" Value='<%#Bind("BE")%>' />
                                            <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                            <asp:HiddenField ID="hdnItem" runat="server" Value='<%#Bind("IT")%>' />
                                            <asp:HiddenField ID="hdnAMT" runat="server" Value='<%#Bind("AMT")%>' />
                                                 <asp:HiddenField ID="hdnstatus" runat="server" Value='<%#Bind("Status")%>' />
                                              <asp:HiddenField ID="hdnTransId" runat="server" Value='<%#Bind("TransactionID")%>' />
                                            <asp:HiddenField ID="hdnResponseCode" runat="server" Value='<%#Bind("ResponseCode")%>' />

                                            <asp:LinkButton ID="lnkProcess" OnClick="lnkProcess_Click" runat="server" Font-Size="X-Small"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True">Pay</asp:LinkButton><br />
                                            <asp:LinkButton ID="lnkVerify" runat="server" Text="Verify Payment" CommandName="Verify" Font-Size="X-Small"
                                        Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkProcess_Click"></asp:LinkButton>

                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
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
