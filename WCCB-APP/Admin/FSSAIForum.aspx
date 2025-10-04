<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="FSSAIForum.aspx.cs" Inherits="Admin_FSSAIForum" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="scriptMngr1" runat="server">
    </asp:ScriptManager>
    <style type="text/css">
        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
    </style>
    <script type="text/javascript">

        function HideDetails() {
            var panelId = document.getElementById('PnlDtls');
            panelId.style.display = 'none'
            return false;
        }

        function CheckValidation() {
            var drpCat = document.getElementById('<%=DrpCatSearch.ClientID %>');
            var txtThread = document.getElementById('<%=txtThread.ClientID %>');
            if (drpCat.value == "Select" && txtThread.value == "") {
                alert("Please Select Category Type or Enter Thread ");
                return false;
            }
            else {
                return true;
            }

        }
    </script>
    <asp:UpdatePanel ID="updtPnlModal" runat="server">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td>
                        <%--<asp:UpdatePanel ID="updtPnlModal" runat="server">
                    <ContentTemplate>--%>
                        <table width="100%">
                            <tr>
                                <td style="width: 100%;" align="center"><b>Select Category:</b>
                                    <asp:DropDownList ID="DrpCatSearch" runat="server" Width="150px"></asp:DropDownList>
                                    <b>Enter Thread:</b>
                                    <asp:TextBox ID="txtThread" runat="server" MaxLength="100" Width="200px"></asp:TextBox>&nbsp;
                                    <asp:Button ID="BtnSearch" runat="server" OnClientClick="return CheckValidation()" CssClass="button" Text="Search" Width="100px" OnClick="BtnSearch_Click" />
                                    &nbsp;<asp:Button ID="btnSearchAll" runat="server" Text="Show All" CssClass="button" Width="100px" CausesValidation="false" OnClick="btnSearchAll_Click" />
                                </td>

                            </tr>
                            <tr>
                                <td align="right">
                                    <asp:LinkButton ID="linkThread" runat="server" Text="Create New Thread"></asp:LinkButton>
                                </td>
                            </tr>

                        </table>
                        <table width="100%" id="PnlDtls">

                            <tr>
                                <td>
                                    <div>

                                        <asp:Panel ID="PanelModal" Height="450px" Width="800px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                                            <div style="text-align: right; width: 800px;">
                                                <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                                <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                                    ToolTip="Click here to close" CausesValidation="false" OnClick="imgBtnClose_Click" />
                                            </div>

                                            <table width="800px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                                <tr style="height: 25px;">
                                                    <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp; Create New Thread
                                                    <hr style="color: white;" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table width="100%" cellpadding="0" cellspacing="0" width="100%" style="text-align: center;">
                                                            <tr>
                                                                <td></td>
                                                                <td></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 25%; padding-right: 5px; text-align: right; font-weight: bold; color: white;">Category
                                                                </td>
                                                                <td style="width: 70%;">
                                                                    <asp:DropDownList ID="DrpForumCat" runat="server" Width="471px">
                                                                    </asp:DropDownList><br />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2">&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 25%; padding-right: 5px; text-align: right; font-weight: bold; color: white;">Subject
                                                                </td>
                                                                <td style="width: 70%;">
                                                                    <asp:TextBox ID="txtSubject" runat="server" Width="469px" MaxLength="100"></asp:TextBox><br />
                                                                    <asp:RequiredFieldValidator ID="reqSubject" runat="server" CssClass="Error" Display="Dynamic"
                                                                        ControlToValidate="txtSubject" ValidationGroup="Common" Width="469px"
                                                                        ErrorMessage="Enter Subject">                                
                                                                    </asp:RequiredFieldValidator><br />
                                                                    <asp:Label ID="lblErrBOEAttGA" runat="server" ForeColor="Red" CssClass="Error"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2">&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 25%; padding-right: 5px; text-align: right; font-weight: bold; color: white;">Attachment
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
                                                                <td style="width: 25%; text-align: right; font-weight: bold; height: 38px; color: white;">Message
                                                                </td>
                                                                <td style="width: 70%; height: 38px;">
                                                                    <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Width="471px"></asp:TextBox><br />
                                                                    <asp:RequiredFieldValidator ID="ReqRemark" runat="server" CssClass="Error" Display="Dynamic"
                                                                        ControlToValidate="txtRemarks" ValidationGroup="Common" Width="471px"
                                                                        ErrorMessage="Enter Remark">                                
                                                                    </asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2" align="center">
                                                                    <br />
                                                                    <asp:Button ID="btnSave" runat="server" Text="Create Thread" Width="125px" CssClass="button"
                                                                        OnClick="btnSave_Click" ValidationGroup="Common" />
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
                                        </asp:Panel>
                                        <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="linkThread"
                                            PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                                            BackgroundCssClass="modalBackground" Drag="false">
                                        </cc1:ModalPopupExtender>



                                    </div>
                                </td>
                            </tr>
                        </table>                    

                    </td>

                </tr>

            </table>

            <table width="100%" style="text-align: center; padding-left: 20px; padding-right: 20px;">
                <tr>
                    <td align="center">
                        <asp:DataList ID="DtListTopicList" runat="server" Width="100%" OnItemCommand="DtListTopicList_ItemCommand"
                            DataKeyField="TopicId" OnItemDataBound="DtListTopicList_ItemDataBound">
                            <HeaderTemplate>
                                <tr>
                                    <td>
                                        <table width="100%" style="background-color: rgb(239, 239, 239);">
                                            <tr style="height: 30px;">
                                                <td style="width: 8%; text-align: left; padding-left: 10px;">
                                                    <b>SrNo.</b>
                                                </td>
                                                <td style="width: 20%; text-align: left; padding-left: 10px;">
                                                    <b>Category Name</b>
                                                </td>
                                                <td style="width: 42%; text-align: left; padding-left: 10px;">
                                                    <b>Thread</b>
                                                </td>
                                                <td style="width: 30%; text-align: left; padding-left: 10px;">
                                                    <b>Created By</b>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <table width="100%" style="border-bottom: solid 1px gray;">
                                            <tr>
                                                <td style="width: 8%; text-align: left; padding-left: 10px;">
                                                    <%#Container.ItemIndex+1 %>
                                                </td>
                                                <td style="width: 20%; text-align: left; padding-left: 10px;">
                                                    <asp:Label ID="lblCatName" runat="server" Text='<%#Bind("CatName") %>'></asp:Label>
                                                </td>
                                                <td style="width: 42%; text-align: left; padding-left: 10px;">
                                                    <asp:LinkButton ID="linkTopic" runat="server" Text='<%#Bind("Topic") %>'></asp:LinkButton><br />
                                                    <%--<asp:Label ID="lblDesc" runat="server" Text='<%#Bind("Remarks") %>'></asp:Label>--%>
                                                </td>
                                                <td style="width: 30%; text-align: left;">Created By:
                                            <asp:Label ID="lblCreatedBy" runat="server" Text='<%#Bind("CreatedBy") %>'></asp:Label>
                                                    <asp:Label ID="lblForumCreatedOn" runat="server" Text='<%#Bind("CreatedOn") %>'></asp:Label>
                                                    <br />
                                                    Total Replies: 
                                            <asp:LinkButton ID="LinkReply" runat="server" Text='<%#Bind("TotReply") %>'></asp:LinkButton>

                                                    <br />
                                                    Attachment:
                                           <%-- <asp:LinkButton ID="linkAttachmnt" runat="server" Text="View File" PostBackUrl='<%#Bind("FileAttachment") %>'></asp:LinkButton>--%>
                                                    <asp:HyperLink ID="linkAttach" runat="server" Text="View File" Target="_blank" NavigateUrl='<%#Bind("FileAttachment") %>'>
                                                    </asp:HyperLink>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <SeparatorTemplate>
                            </SeparatorTemplate>
                            <FooterTemplate>
                                <asp:Label Visible='<%#bool.Parse((DtListTopicList.Items.Count==0).ToString())%>' runat="server" ID="lblNoRecord" Text="No Thread Found!" Font-Bold="true" ForeColor="SlateBlue" Font-Size="Larger"></asp:Label>
                            </FooterTemplate>
                        </asp:DataList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table width="100%">
                            <tr>
                                <td>
                                    <table cellpadding="0" border="0" id="tblPaging" runat="server">
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblDrpdwn" runat="server" Text="Records Per Page" class="nprint"></asp:Label>&nbsp;<asp:DropDownList
                                                    runat="server" ID="ddlPageSize" AutoPostBack="True" OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged">
                                                    <asp:ListItem Text="10"></asp:ListItem>
                                                    <asp:ListItem>20</asp:ListItem>
                                                </asp:DropDownList>
                                                &nbsp;&nbsp;
                                            </td>
                                            <td align="right">
                                                <asp:LinkButton ID="lbtnFirst" runat="server" CausesValidation="false" OnClick="lbtnFirst_Click"
                                                    CssClass="author">First</asp:LinkButton>
                                                &nbsp;
                                            </td>
                                            <td align="right">
                                                <asp:LinkButton ID="lbtnPrevious" runat="server" CausesValidation="false" OnClick="lbtnPrevious_Click"
                                                    CssClass="author">Previous</asp:LinkButton>&nbsp;&nbsp;
                                            </td>
                                            <td align="center" valign="middle">
                                                <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                                    OnItemDataBound="dlPaging_ItemDataBound" ItemStyle-CssClass="author">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                                            CommandName="Paging" Text='<%# Eval("PageText") %>'></asp:LinkButton>&nbsp;
                                                    </ItemTemplate>
                                                </asp:DataList>
                                            </td>
                                            <td align="left" style="width: 39px">&nbsp;&nbsp;<asp:LinkButton ID="lbtnNext" runat="server" CausesValidation="false"
                                                OnClick="lbtnNext_Click" CssClass="author">Next</asp:LinkButton>
                                            </td>
                                            <td align="left">&nbsp;
                                            <asp:LinkButton ID="lbtnLast" runat="server" CausesValidation="false" OnClick="lbtnLast_Click"
                                                CssClass="author">Last</asp:LinkButton>&nbsp;&nbsp;
                                            <asp:Label ID="lblPageInfo" runat="server" CssClass="author"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td colspan="6" align="center" style="height: 30px" valign="middle"></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>

                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
