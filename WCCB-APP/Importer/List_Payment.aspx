<%@ Page Title="FOOD IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master"
    AutoEventWireup="true" CodeFile="List_Payment.aspx.cs" Inherits="Importer_List_Payment" %>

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
                    <legend>List of Application(s) - For Payment</legend>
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
                                </ItemTemplate>
                                <ItemStyle />
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderText="Importer" ItemStyle-Width="6%">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Importer" runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Product Details" ItemStyle-Width="60%">
                                <ItemTemplate>
                                    <asp:GridView ID="gvSampleDetails" AutoGenerateColumns="false" CssClass="mGrid2"
                                        runat="server" Width="100%">
                                        <Columns>
                                            <%--<asp:BoundField HeaderText="BOE" DataField="BillofEntry" ItemStyle-Width="20%" ItemStyle-HorizontalAlign="Center" />--%>
                                           <%-- <asp:BoundField HeaderText="PRODUCT" DataField="Prd" ItemStyle-Width="60%" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField HeaderText="HSCODE" DataField="HS" ItemStyle-Width="20%" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Normal Sample" DataField="NS" ItemStyle-Width="20%" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Radiation Sample" DataField="RS" ItemStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Normal Cost" DataField="NCOST" ItemStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Radiation Cost" DataField="RCOST" ItemStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Total Cost" DataField="Total" ItemStyle-Width="20%" ItemStyle-HorizontalAlign="Center" />
                                             <asp:BoundField HeaderText="Service Tax" DataField="TaxFee" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />--%>
                                             <asp:BoundField HeaderText="PRODUCT" DataField="Prd" ItemStyle-Width="30%" HeaderStyle-Width ="30%" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField HeaderText="HSCODE" DataField="HS" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Normal Sample" DataField="NS" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Radiation Sample" DataField="RS" ItemStyle-Width="10%" HeaderStyle-Width ="10%"
                                                ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Normal Cost (INR)" DataField="NCOST" ItemStyle-Width="10%" HeaderStyle-Width ="10%"
                                                ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Radiation Cost (INR)" DataField="RCOST" ItemStyle-Width="10%" HeaderStyle-Width ="10%"
                                                ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Total Cost (INR)" DataField="Total" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Service Tax" DataField="TaxFee" ItemStyle-Width="10%" HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />
                                        </Columns>
                                    </asp:GridView>
                                    <asp:HiddenField ID="hdnTotSample" runat="server" />
                                    <asp:HiddenField ID="hdn_Noofsmpls" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Visual Inspection Fee (INR)" ItemStyle-Width="8%">
                                <ItemTemplate>
                                    <asp:Label ID="lblAmountVI" runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Amount (INR)" ItemStyle-Width="8%">
                                <ItemTemplate>
                                    <asp:Label ID="lblAmount" runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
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
                                    <%--**********************Added By Jitendra  as on 29.01.2016*******************---%>
                                      <asp:HiddenField ID="hdnPADR" runat="server" Value='<%#Bind("PADR")%>' />
                                     <asp:HiddenField ID="HdnPort" runat="server" Value='<%#Bind("PortofEntry")%>' />
                                    <asp:HiddenField ID="hdnPADR_Status" runat="server" Value='<%#Bind("PADR_Status")%>' />
                                         <asp:LinkButton ID="lnkEnterBOE" runat="server" Text="Enter BoE" CommandName="Process" Font-Size="X-Small"
                                        Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkProcess_Click" Font-Underline="false"></asp:LinkButton>
                                    <asp:Label ID="lblBoEBrk" runat="server">||</asp:Label><br />
                                  <%--*****************************end********************************** --%>
                                    <asp:LinkButton ID="lnkProcess" runat="server" Text="Pay" CommandName="Process" Font-Size="X-Small"
                                        Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkProcess_Click"></asp:LinkButton>
                                    <asp:Label ID="lblBrk" runat="server">||</asp:Label><br />
                                       <asp:LinkButton ID="lnkVerify" runat="server" Text="Verify Payment" CommandName="Verify" Font-Size="X-Small"
                                        Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkProcess_Click"></asp:LinkButton>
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
                                 <asp:Label runat="server" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="Small"  Text="Use GST For Payment(Optional)"></asp:Label>
                                    
                                <%--<asp:CheckBox ID="chkGST" runat="server" Text="Use GST for payment"   onclick="ShowHideGSTDiv(this)"
                                    Font-Size="XX-Small" Font-Names="tahoma" ForeColor="#3B5998" ></asp:CheckBox>--%>
                                 <br />
                               
                                
                                <div id ="GSTDiv" >
                                    <table  border="0" cellpadding="0" cellspacing="0" style="background-color: White;">
                                         <tr>                                             
                                             <td>FSSAI HQ Delhi GST Number</td>
                                             <td><asp:TextBox ID="TxtDelhi" Text="07AAAGF0023K1ZV"  runat="server"  ReadOnly="true" ></asp:TextBox></td>                                             
                                        
                                        </tr>
                                        <tr>                                             
                                             <td>FSSAI Mumbai GST Number</td>
                                             <td><asp:TextBox ID="txtMumbai" Text="27AAAGF0023K12T"  runat="server"  ReadOnly="true" ></asp:TextBox></td>                                             
                                        
                                        </tr>
                                         <tr>                                             
                                             <td> FSSAI Chennai & Tuticorin GST Number</td>
                                             <td><asp:TextBox ID="TextBox1" Text="33AAAGF0023KIZ0"  runat="server"  ReadOnly="true" ></asp:TextBox></td>                                             
                                        
                                        </tr>
                                         <tr>                                             
                                             <td>FSSAI Cochin GST Number</td>
                                             <td><asp:TextBox ID="TextBox2" Text="32AAAGF0023KIZ2"  runat="server"  ReadOnly="true" ></asp:TextBox></td>                                             
                                        
                                        </tr>

                                         <tr>                                             
                                             <td>FSSAI Kolkata GST Number</td>
                                             <td><asp:TextBox ID="TextBox3" Text="19AAAGF0023K1ZQ"  runat="server"  ReadOnly="true" ></asp:TextBox></td>                                             
                                        
                                        </tr>

                                        <tr>
                                             <td>GSTIN</td>
                                             <td><asp:TextBox ID="txtGSTNumber"  runat="server" MaxLength="15" ></asp:TextBox></td>
                                          
                                        </tr>
                                        <tr>
                                            <td>GST Holder Name</td>
                                             <td><asp:TextBox ID="txtGSTHolderName" runat="server"></asp:TextBox></td>
                                            
                                        </tr>
                                         <tr>
                                            <td>GST Holder Address</td>
                                             <td><asp:TextBox ID="txtAddress" runat="server"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            
                                             <td> <asp:label runat="server" style="font-size:xx-small" Text="NOTE: GSTIN cannot be updated once process is completed" ></asp:label> </td>
                                        </tr>
                                        
                                        

                                    </table>
                                </div>
                                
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
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Visible="true"></asp:LinkButton>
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
