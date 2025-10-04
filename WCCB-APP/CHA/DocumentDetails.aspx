<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="DocumentDetails.aspx.cs" Inherits="CHA_DocumentDetails" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/Validations.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript"></script>

    <asp:ScriptManager ID="script1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePnlFile" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Search Document</legend>
                <table width="100%">
                    <tr>
                        <td style="width: 35%; text-align: right; padding-right: 5px;">
                            <span style="font-weight: bold;">Enter IECODE</span>
                        </td>
                        <td style="width: 73%;">
                            <asp:TextBox ID="txtIECodeSearch" runat="server" Width="150px" MaxLength="10" onkeypress="return isNumberKey(event);"></asp:TextBox>&nbsp;
                            <asp:Button ID="btnSearchIECode" runat="server" Text="Search" CssClass="button" Width="120px"
                                OnClick="btnSearchIECode_Click" ValidationGroup="VgSearch" />&nbsp;
                            <asp:Button ID="btnSearchAll" runat="server" Text="Show All" CssClass="button" Width="130px"
                                OnClick="btnSearchAll_Click" CausesValidation="false" />
                                <asp:RequiredFieldValidator ID="reqIECodeSearch" runat="server" ValidationGroup="VgSearch" Display="Dynamic"
                                ControlToValidate="txtIECodeSearch" ErrorMessage="Enter IECODE." Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                </table>
            </fieldset>
            <fieldset>
                <legend>Document Details</legend>
                <table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
                    <tr>
                        <td style="margin-left: 5px;" align="left">
                            <asp:GridView ID="gridDocDetails" runat="server" Width="100%" CssClass="mGrid1" AutoGenerateColumns="false"
                                OnRowDataBound="gridDocDetails_RowDataBound" EmptyDataText="No Documents Found"
                                PageSize="10" AllowPaging="true" PagerStyle-CssClass="pgr" EmptyDataRowStyle-HorizontalAlign="Center"
                                OnPageIndexChanging="gridDocDetails_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl.No." ItemStyle-HorizontalAlign="Center" ItemStyle-Width="10%">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:BoundField  HeaderText="Document Id" DataField="DCID" ItemStyle-Width="20%"  ItemStyle-HorizontalAlign="Center"/>--%>
                                    <asp:TemplateField HeaderText="Document Name" ItemStyle-Width="30%">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDocNm" runat="server" Text='<%#Bind("DocName") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            Upload New Document
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Importer">
                                        <ItemTemplate>
                                            <asp:Label ID="lblImp" runat="server" Text='<%#Bind("IMP") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Uploaded On" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20%">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUploadDt" runat="server" Text='<%#Bind("UploadedOn") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Button ID="btnAdd" runat="server" Text="Upload" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center" ItemStyle-ForeColor="Black"
                                        ItemStyle-Width="20%">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="hypDoc" runat="server" Text='View Document' Font-Size="X-Small"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="hypDoc_Click"></asp:LinkButton>
                                            <asp:HiddenField ID="hidFldDoc" runat="server" Value='<%#Bind("docforView") %>' />
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:FileUpload ID="fileUpNew" runat="server" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
    <fieldset>
        <legend>Upload New
            <asp:Label ID="lblFileMsg" runat="server"></asp:Label>
        </legend>
        <asp:UpdatePanel ID="UpdtPanelIEcode" runat="server">
            <ContentTemplate>
                <table width="100%" cellpadding="0" cellspacing="0" style="padding-bottom: 10px;">
                    <tr>
                        <td align="left" height="20" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold;
                            text-align: left; padding-left: 5px; border-bottom-style: none;" width="25%">
                            Enter IE Code
                        </td>
                        <td align="left" style="border-style: solid solid none none; border-width: 1px; border-color: #C0C0C0;
                            text-align: left; padding-left: 5px; padding-bottom: 5px;" width="25%">
                            <asp:TextBox CssClass="textEntry1" runat="server" ID="txtIECODEGA" Width="99%" AutoPostBack="true"
                                AutoCompleteType="None" OnTextChanged="txtIECODEGA_TextChanged" EmptyText="Select IE code"
                                MaxLength="10" Font-Bold="true" Font-Size="8pt" onkeypress="return isNumberKey(event);" /><br />
                            <asp:RequiredFieldValidator ID="reqIECode" runat="server" ValidationGroup="gp2" Display="Dynamic"
                                ControlToValidate="txtIECODEGA" ErrorMessage="Enter IECODE." Width="60%" CssClass="Error"></asp:RequiredFieldValidator>
                            <%--<asp:Label ID="lblErrIECGA" runat="server" Text="Enter IECODE" Visible="false" Width="60%"
                        CssClass="Error"></asp:Label>--%>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" EnableCaching="true"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListCssClass="autocomplete_completionListElement" CompletionInterval="10"
                                MinimumPrefixLength="1" ServiceMethod="GetCompletionListIECODE" ServicePath="hlocalhost:60626/FICS-WCF/AutoComplete.asmx"
                                BehaviorID="AutoCompleteEx1" TargetControlID="txtIECODEGA">
                            </cc1:AutoCompleteExtender>
                        </td>
                        <td align="left" style="border-style: solid solid none none; border-width: 1px; border-color: #C0C0C0;
                            width: 25%; font-weight: bold; text-align: left; padding-left: 5px;" width="25%">
                            Importer Name
                        </td>
                        <td width="25%" align="left" style="border-style: solid solid none none; border-width: 1px;
                            border-color: #C0C0C0; text-align: left; padding-left: 5px; padding-bottom: 5px;">
                            <asp:Label ID="lblImpName" runat="server" Font-Bold="true" Font-Size="X-Small"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" height="20" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold;
                            text-align: left; padding-left: 5px; border-bottom-style: none;" width="25%">
                            Document Valid From
                        </td>
                        <td align="left" style="border-style: solid solid none none; border-width: 1px; border-color: #C0C0C0;
                            text-align: left; padding-left: 5px; padding-bottom: 5px;" width="25%">
                            <asp:TextBox ID="txtValidFrom" runat="server" onkeypress="return false;" onpaste="return false;"
                                onkeydown="return false;" Width="88%" MaxLength="10"></asp:TextBox>
                            <asp:Image ID="img_Cal" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                            <cc1:CalendarExtender ID="Calendar3" Format="dd/MM/yyyy" TargetControlID="txtValidFrom"
                                PopupButtonID="img_Cal" runat="server">
                            </cc1:CalendarExtender>
                        </td>
                        <td align="left" style="border-style: solid solid none none; border-width: 1px; border-color: #C0C0C0;
                            width: 25%; font-weight: bold; text-align: left; padding-left: 5px;" width="25%">
                            Document Valid Till <br /><font color="red" size="1" >(This field is not mandatory for the IMPORT LICENSE (DGFT))</font>
                        </td>
                        <td width="25%" align="left" style="border-style: solid solid none none; border-width: 1px;
                            border-color: #C0C0C0; text-align: left; padding-left: 5px; padding-bottom: 5px;">
                            <asp:TextBox ID="txtValidTill" runat="server" onkeypress="return false;" onpaste="return false;"
                                onkeydown="return false;" Width="88%" MaxLength="10"></asp:TextBox>
                            <asp:Image ID="img1_cal" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                            <cc1:CalendarExtender ID="CalendarExtender1" Format="dd/MM/yyyy" TargetControlID="txtValidTill"
                                PopupButtonID="img1_Cal" runat="server">
                            </cc1:CalendarExtender>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" height="20" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold;
                            text-align: left; padding-left: 5px; padding-bottom: 5px;" width="25%">
                            Attach Document
                        </td>
                        <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                            border-color: #C0C0C0; text-align: left; padding-left: 5px; padding-bottom: 5px;"
                            width="25%" colspan="3">
                            <asp:FileUpload ID="inpFileDoc" runat="server" Width="350px" title="Select" onkeypress="return false;" />
                            <asp:Label ID="lblFileMsgUpload" runat="server" ForeColor="Red" Visible="false"></asp:Label>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="inpFileDoc"
                                ErrorMessage="Select File to upload" CssClass="Error" Display="Dynamic" ValidationGroup="gp2"></asp:RequiredFieldValidator>&nbsp<br />
                            <asp:RegularExpressionValidator ValidationGroup="gp2" ID="revd" runat="server" ControlToValidate="inpFileDoc"
                                Display="Dynamic" ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                CssClass="Error"></asp:RegularExpressionValidator>&nbsp
                        </td>
                    </tr>
                </table>
                <table width="100%">
                    <tr>
                        <td style="text-align: center; width: 95%;">
                            <div align="center" runat="server" id="DivER" visible="false" style="border: 1px solid #FF3399;
                                background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                font-weight: bold; color: #CC0066; width: 100%">
                            </div>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <table width="100%">
            <tr>
                <td colspan="3" style="text-align: center;">
                    <asp:Button ID="btnAdd" ValidationGroup="gp2" runat="server" Text="Upload file and save"
                        Width="200px" CssClass="button" OnClick="btnAdd_Click" />&nbsp;
                    <input type="button" onclick="window.location.href='DocBrief.aspx'" style="width: 150px;"
                        class="button" value="Go Back" />
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>
