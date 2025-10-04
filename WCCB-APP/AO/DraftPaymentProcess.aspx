<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="DraftPaymentProcess.aspx.cs" Inherits="AO_DraftPaymentProcess" Title="Demand Draft Detail(s)" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Demand Draft Detail(s) </legend>
        <table width="100%" class="imagetable">
            <tr>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Application ID
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblApp" runat="server"></asp:Label>
                </td>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;No. of Sample
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblSample" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Total Amount (INR)
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblGross" runat="server"></asp:Label>&nbsp; &nbsp;<asp:Label
                        ID="lblService" runat="server" Visible="false"></asp:Label>&nbsp; &nbsp;<asp:Label
                            ID="lblNetAmount" runat="server" Visible="false"></asp:Label>
                </td>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Demand Draft in Favour of
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblFavour" runat="server" Text="Authorized Officer, FSSAI"
                        Font-Bold="true" Font-Size="10pt"></asp:Label>
                </td>
            </tr>
            <tr runat="server" id="tr_DDN">
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Demand Draft Number
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblDDNo" runat="server"></asp:Label>
                </td>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Issue Date
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblIssueDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr runat="server" id="tr_IB">
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Issuing Bank
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblBank" runat="server"></asp:Label>
                </td>
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;Branch Name
                </td>
                <td style="width: 25%;">
                    &nbsp; &nbsp;<asp:Label ID="lblBranch" runat="server"></asp:Label>
                </td>
            </tr>
            
             <tr runat="server" id="tr_DDScan">
                <td style="width: 25%;" class="bold">
                    &nbsp; &nbsp; &nbsp;DD Scan Copy
                </td>
                <td style="width: 75%;" colspan ="3">
                    &nbsp; &nbsp; <asp:HyperLink ID="hypDDViews" runat="server" Target="_blank" Font-Size="X-Small" ToolTip="Click here to view DD"
                                       Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Text="View"></asp:HyperLink>
                </td>
              
            </tr>
            <tr>
                <td align="center" colspan="4">
                    <asp:GridView runat="server" ID="GV_Payment" AutoGenerateColumns="false" CssClass="mGrid1"
                        ShowFooter="true" Visible="true" onrowdatabound="GV_Payment_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                HeaderText="DD Amount" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Amount" Text='<%#Eval("Amount") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="140px" />
                                <ItemStyle HorizontalAlign="Center" Width="140px" />
                            </asp:TemplateField>
                            <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                HeaderText="DD in Favour of" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_DDFavour" Text="Authorized Officer, FSSAI" runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="100px" />
                                <ItemStyle HorizontalAlign="Center" Width="100px" />
                            </asp:TemplateField>
                            <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                HeaderText="DD Number" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_DDNmbr" Text='<%#Eval("DraftNo") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="140px" />
                                <ItemStyle HorizontalAlign="Center" Width="140px" />
                            </asp:TemplateField>
                            <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                HeaderText="Issue Date" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Date" Text='<%#Eval("DDIssueDate") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="120px" />
                                <ItemStyle HorizontalAlign="Center" Width="120px" />
                            </asp:TemplateField>
                            <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                HeaderText="Issue Bank" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Bank" Text='<%#Eval("DDIssueBank") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                HeaderText="Branch Name" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Branch" Text='<%#Eval("DDBankBranch") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                HeaderText="DD Scan Copy" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                   <asp:HyperLink ID="hypDDView" runat="server" Target="_blank" Font-Size="X-Small" ToolTip="Click here to view DD"
                                       Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Text="View" NavigateUrl='<%# Eval("DDName")%>'></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td class="bold">
                    &nbsp; &nbsp; &nbsp; Remarks
                </td>
                <td colspan="3">
                    <asp:TextBox ID="txtRemark" runat="server" CssClass="textEntry1" TextMode="MultiLine"
                        Width="537px" Height="30px" ToolTip="Please Enter Remarks"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtRemark"
                        ErrorMessage="Please Enter Remark" runat="server" Display="Dynamic" ValidationGroup="Submit"></asp:RequiredFieldValidator>
                    <br />
                    <asp:Label ID="lblErrmsg" runat="server" Font-Size="10pt" ForeColor="Red"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                            background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                            font-weight: bold; color: #CC0066;">
                            <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                        </div>
                    </div>
                    <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                            background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                            font-weight: bold; color: #003300;">
                            <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:Button ID="BtnApprove" runat="server" Text="Approve" ValidationGroup="Submit" 
                        CssClass="button" OnClick="BtnApprove_Click" Width="80px" ToolTip="Click To Approve Demand Draft Payment." />
                    &nbsp;<asp:Button ID="Btn_Clairify" runat="server" Text="Clarification" ValidationGroup="Submit" Visible="false"
                        CssClass="button" Width="80px" OnClick="Btn_Clairify_Click" ToolTip="Click Clarification To Clarify Demand Draft Payment Details." />
                    &nbsp;<asp:Button ID="BtnReject" runat="server" Text="Reject" ValidationGroup="Submit"
                        CssClass="button" OnClick="BtnReject_Click" Width="80px" ToolTip="Click Reject To Reject Demand Draft Payment" />
                    &nbsp;<asp:Button ID="BtnCancel" runat="server" Text="Back" OnClick="BtnCancel_Click"
                        CssClass="button" Width="80px" ToolTip="Click Cancel To Return Home" />
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>
