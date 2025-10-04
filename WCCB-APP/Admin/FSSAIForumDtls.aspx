<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="FSSAIForumDtls.aspx.cs" Inherits="Admin_FSSAIForumDtls" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" style="padding-left: 20px; padding-right: 20px;">
        <tr>
            <td>
                <table width="100%" style="background-color: rgb(239, 239, 239);">
                    <tr style="height: 50px;">
                        <td style="width: 60%;">
                            <%-- <b>Category->Thread : </b>
                             <asp:Label ID="lblTopic" runat="server" ></asp:Label>
                            --%>
                            <b>
                                <asp:Label ID="lblCategory" runat="server"></asp:Label>->
                             <asp:LinkButton ID="LinkTopic" runat="server" OnClick="LinkTopic_Click"></asp:LinkButton>
                                <asp:HiddenField ID="hdnCatId" runat="server" />
                            </b>
                            <br />
                            <b>Details : </b>
                            <asp:Label ID="lblTopicComment" runat="server"></asp:Label>
                        </td>
                        <td style="width: 35%;">
                            <b>Created By :</b>
                            <asp:Label ID="lblCreatedBy" runat="server"></asp:Label><br />
                            <b>Created On :</b>
                            <asp:Label ID="lblCreatedOn" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
                <br />
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%" style="">
                    <tr>
                        <td align="center">
                            <asp:GridView ID="GridForumDtl" CssClass="mGrid1" Width="100%"
                                EmptyDataText="No Reply Found!" runat="server" AutoGenerateColumns="false"
                                OnRowCommand="GridForumDtl_RowCommand" OnRowDataBound="GridForumDtl_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Replied By">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCommentBy" runat="server" Text='<%#Bind("UpdateBy") %>'></asp:Label>
                                            <asp:HiddenField ID="hdnTranId" runat="server" Value='<%#Bind("TranId") %>' />
                                        </ItemTemplate>
                                        <ItemStyle Width="10%" />
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Message">
                                        <ItemTemplate>
                                            <asp:Label ID="lblComments" runat="server" Text='<%#Bind("Remarks") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="52%" />
                                        <HeaderStyle Width="52%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Attached File">
                                        <ItemTemplate>
                                            <asp:HyperLink ID="linkAttach" runat="server" Text="View File" Target="_blank" NavigateUrl='<%#Bind("FileAttachment") %>'>
                                            </asp:HyperLink>
                                        </ItemTemplate>
                                        <ItemStyle Width="15%" />
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Replied On">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRepliedDt" runat="server" Text='<%#Bind("UpdateDt") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="15%" />
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Delete Details">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnDelete" Text="Delete" runat="server" CommandName="DeleteRow" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td>
                            <br />
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                        <td colspan="2">&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 25%; padding-right: 5px; text-align: right; font-weight: bold;">Attachment
                        </td>
                        <td style="width: 70%;">
                            <asp:FileUpload ID="FileAttachmnt" runat="server" Width="467px" /><br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 25%; padding-right: 5px; text-align: right; font-weight: bold; height: 38px;">Message
                        </td>
                        <td style="width: 70%; height: 38px;">
                            <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Width="471px"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="ReqRemark" runat="server" CssClass="Error" Display="Dynamic"
                                ControlToValidate="txtRemarks" ValidationGroup="Common" ErrorMessage="Enter Remark">                                
                            </asp:RequiredFieldValidator><br />
                            <asp:Label ID="lblErrBOEAttGA" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="center">
                            <asp:Button ID="btnSave" runat="server" Text="Reply" Width="125px" CssClass="button"
                                OnClick="btnSave_Click" ValidationGroup="Common" />&nbsp;
                            <asp:Button ID="btnCancel" runat="server" Text="Back" Width="125px" CssClass="button" PostBackUrl="~/Admin/FSSAIForum.aspx" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="center">
                            <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
