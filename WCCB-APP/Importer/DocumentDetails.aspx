<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="DocumentDetails.aspx.cs" Inherits="Importer_DocumentDetails" Title="AQCS IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="script1" runat="server">
    </asp:ScriptManager>
  <%--  <asp:UpdatePanel ID="UpdatePnlDoc" runat="server">
        <ContentTemplate>--%>
            <fieldset>
                <legend>Document Details</legend>
                <table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
                    <tr>
                        <td style="margin-left: 5px;" align="left">
                            <asp:GridView ID="gridDocDetails" runat="server" Width="100%" CssClass="mGrid1" AutoGenerateColumns="false"
                                OnRowDataBound="gridDocDetails_RowDataBound" EmptyDataText="No Documents Found"
                                EmptyDataRowStyle-HorizontalAlign="Center" PageSize="10" AllowPaging="true" PagerStyle-CssClass="pgr"
                                OnPageIndexChanging="gridDocDetails_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl.No." ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Document Id" Visible="false" DataField="DCID" ItemStyle-Width="20%"
                                        ItemStyle-HorizontalAlign="Center" />
                                    <asp:TemplateField HeaderText="Document Name" ItemStyle-Width="30%" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDocNm" runat="server" Text='<%#Bind("DocName") %>'></asp:Label>
                                        </ItemTemplate>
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
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center" ItemStyle-ForeColor="Black"
                                        ItemStyle-Width="20%">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="hypDoc" runat="server" Text='View Document'  Font-Size="X-Small" 
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="hypDoc_Click1"></asp:LinkButton>
                                            <asp:HiddenField ID="hidFldDoc" runat="server" Value='<%#Bind("docforView") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </fieldset>
        <%--</ContentTemplate>
  
    </asp:UpdatePanel>--%>
    <asp:Panel ID="PanelModal" runat="server">
    <fieldset>
        <legend>Upload New
            <asp:Label ID="lblFileMsg" runat="server"></asp:Label>
        </legend>
        <table width="100%" cellpadding="0" cellspacing="0" style="padding-bottom: 10px;">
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
                   <%-- <input type="file" id="inpFileDoc" runat="server" Width="350px" title="Select" onkeypress="return false;" />--%>
                     <input id="inpFileDoc" title="File size should not Exceed than 8 MB" runat="server"
                                                                type="file" size="45" onkeypress="return false;" onpaste="return false;" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="inpFileDoc" validationgroup="FileDo"
                        ErrorMessage="Select File to upload" CssClass="Error"></asp:RequiredFieldValidator>&nbsp<br />
                    <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="inpFileDoc" validationgroup="FileDo"
                        ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                        ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                        CssClass="Error"></asp:RegularExpressionValidator>&nbsp
                </td>
                <%--  <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
                    border-color: #C0C0C0; text-align: left; padding-left: 5px; padding-bottom: 5px;">
                    <asp:Label ID="lblErrMsg" runat="server" ForeColor="Red"></asp:Label>
                </td>--%>
            </tr>
        </table>
        <table width="100%">
            <tr>
                <td colspan="3" style="text-align: center;">
                    <asp:Button ID="btnAdd" runat="server" Text="Upload file and save" Width="200px"
                        CssClass="button" OnClick="btnAdd_Click" validationgroup="FileDo"/>&nbsp;
                    <input type="button" onclick="window.location.href='DocBrief.aspx'" style="width: 150px;"
                        class="button" value="Go Back" />
                </td>
            </tr>
        </table>
    </fieldset>
        </asp:Panel>
</asp:Content>
