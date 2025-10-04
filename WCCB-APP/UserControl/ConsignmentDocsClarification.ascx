<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConsignmentDocsClarification.ascx.cs"
    Inherits="UserControl_ConsignmentDocs" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td>
            <asp:HiddenField runat="server" ID="Hdn_RefNo" Value="" Visible="false" />
            <asp:GridView ID="GV_Document" runat="server" Width="100%" CssClass="mGrid1" AutoGenerateColumns="False"
                                                OnDataBound="GV_Document_DataBound" OnRowDataBound="GV_Document_RowDataBound">
                                                <Columns>
                                                    <asp:BoundField HeaderText="ID" DataField="DocID" HeaderStyle-Width="5%" ItemStyle-HorizontalAlign="Center" />

                                                    <%-- <asp:BoundField HeaderText="Documents" DataField="DocName" />--%>
                                                    <asp:TemplateField HeaderText="Documents">
                                                        <ItemTemplate>
                                                           
                                                            <asp:Label ID="lblDocName" runat="server" Text='<%#Bind("DocName") %>' CssClass="Cname"></asp:Label>
                                                            <asp:Label runat="server" ID="lbl_Type" Font-Bold="true" Font-Names="tahoma" Font-Size="4.5pt"></asp:Label>
                                                            <asp:Label ID="lblCompMsg" runat="server" Width="2px" Visible="false" Style="font-weight: bold; color: Red;"
                                                                Text="*"></asp:Label>
                                                            <br />
                                                            <%-- <asp:HyperLink ID="hypComDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                            Visible="false" ForeColor="#3B5998" Font-Bold="True" Target="_blank">Select Documnet from Briefcase</asp:HyperLink>--%>
                                                            <asp:LinkButton ID="lnkComDoc" Font-Size="X-Small" Font-Names="tahoma" Visible="false"
                                                                ForeColor="#3B5998" Font-Bold="True" runat="server"  >Select Documnet from Briefcase</asp:LinkButton>
                                                            <asp:HyperLink ID="HypDocFormate" runat="server" Font-Size="10px" Font-Names="tahoma"
                                                                Visible="false" ForeColor="#3B5998" Font-Bold="True" Target="_blank">(click here to download format)</asp:HyperLink>
                                                            <asp:HiddenField ID="hdnDocUrl" runat="server" Value='<%#Bind("DocPath")%>'></asp:HiddenField>
                                                        </ItemTemplate>
                                                        <ItemStyle Width="25%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="View" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="hypDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                ForeColor="#3B5998" Font-Bold="True" OnClick="hypDoc_Click1">View Document</asp:LinkButton>
                                                            <%--<div visible="false">--%>
                                                            <asp:LinkButton ID="lnk_removeFile" runat="server" Text="Remove File" Visible="false"
                                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                                OnClick="lnk_removeFile_Click" OnClientClick="javascript:return GetAlert()"></asp:LinkButton>
                                                            <%--  <asp:HyperLink ID="hypComDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                                Visible="false" ForeColor="#3B5998" Font-Bold="True" Target="_blank">Select Documnet from Briefcase</asp:HyperLink>--%>
                                                            <%--  </div>--%>
                                                            <asp:Label ID="lblDoc" runat="server">Document Not Uploaded</asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Attachment(s)">
                                                        <ItemTemplate>
                                                            <input id="inpFile" title="File size should not Exceed than 8 MB" runat="server"
                                                                type="file" size="45" onkeypress="return false;" onpaste="return false;" />&nbsp;
                                                                        <asp:Button CssClass="button" ID="btnAttach" runat="server" Text="Attach" Width="70px"
                                                                            OnClick="btnAttach1_Click" ToolTip=" File size should not Exceed than 8 MB" /><br />
                                                            <asp:RegularExpressionValidator Display="Dynamic" ID="revd0" runat="server" ControlToValidate="inpFile"
                                                                ErrorMessage="File type not supported, Only doc, docx, xls, xlsx, pdf and txt files can be uploaded."
                                                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                                ValidationGroup="gp2" CssClass="Error"></asp:RegularExpressionValidator>
                                                            <asp:Label ID="lblErrDocument" runat="server" ForeColor="Red" CssClass="Error" Visible="false"></asp:Label>
                                                            <asp:RequiredFieldValidator ID="rfvinpFileBOE" runat="server" ControlToValidate="inpFile"
                                                                CssClass="Error" Display="Dynamic" ErrorMessage="Please select file."
                                                                ValidationGroup="gp2"></asp:RequiredFieldValidator>
                                                            <%--Added by nandan rai date (16/01/2016) for add astric--%>
                                                            <asp:Label ID="Lbl_DocIdC" runat="server" Text='<%#Bind("DocID")%>' CssClass="Docid" Style="display: none;"></asp:Label>
                                                            <%--End Nandan --%>
                                                            <asp:HiddenField ID="hdnDocID" runat="server" Value='<%#Bind("DocID")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnConsignmentID" runat="server" Value='<%#Bind("ConsignmentID")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnDocName" runat="server" Value='<%#Bind("DocName")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnDocFile" runat="server" Value='<%#Bind("DocFile")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnUpFlag" runat="server" Value='<%#Bind("UPLOADFlag")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnCommonDoc" runat="server" Value='<%#Bind("CommonDocument")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnTempDoc" runat="server" Value='<%#Bind("tempDoc")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnTotComDoc" runat="server" Value='<%#Bind("TotComDoc")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnComDocFile" runat="server" Value='<%#Bind("comDocFile")%>'></asp:HiddenField>
                                                             <asp:HiddenField ID="hdnURL" runat="server" Value='<%#Bind("URL")%>'></asp:HiddenField>
                                                            <asp:HiddenField ID="hdnFileUploadDt" runat="server" Value='<%#Bind("UploadedOn") %>'></asp:HiddenField>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                     <asp:BoundField HeaderText="ID" DataField="ConsignmentID" HeaderStyle-Width="5%" ItemStyle-HorizontalAlign="Center" />
                                                   
                                                    
                                                </Columns>
                                            </asp:GridView>
        </td>
    </tr>
    <tr>
        <td colspan="4" align="center">
            <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                <asp:Label ID="lblAppMsg" runat="server" Width="100%"></asp:Label>
            </div>
        </td>
    </tr>
</table>
