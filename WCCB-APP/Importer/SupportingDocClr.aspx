<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="SupportingDocClr.aspx.cs" Inherits="Importer_SupportingDocClr" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
    <fieldset runat="server" id="fld" class="login">
        <legend>Upload Supporting Document(s) </legend>
        <table width="100%" cellpadding="0" cellspacing="0">

            <tr>

                <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;"><b>Select Supporting Document</b></td>
                <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                    <asp:DropDownList ID="ddlDocName" runat="server">
                        <asp:ListItem Text="--Select--"></asp:ListItem>
                        <asp:ListItem Text="seal cutting documents"></asp:ListItem>
                        <asp:ListItem Text="weighment certificates"></asp:ListItem>
                        <asp:ListItem Text="file (container ) status document"></asp:ListItem>
                        <asp:ListItem Text="shipping line confirmation letter"></asp:ListItem>
                        <asp:ListItem Text="others"></asp:ListItem>

                    </asp:DropDownList>

                </td>
                <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                    <asp:FileUpload ID="FileUploadDoc" runat="server" />
                </td>
                <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="button" OnClick="btnSave_Click" Width="65px" Height="27px" /></td>
            </tr>


            <tr height="30px">

                <td colspan="4"><b></b></td>



            </tr>
            <tr>
                <td colspan="4">
                   <center><asp:Label ID="lblMsg" runat="server" Text="" ForeColor="Red"></asp:Label></center> 
                </td>

            </tr>
            <tr>

                <td colspan="4">
                    <asp:GridView ID="GVDoclist" runat="server" Width="100%" AutoGenerateColumns="False"
                        CssClass="mGrid1" OnRowDataBound="GVDoclist_RowDataBound" OnRowCommand="GVDoclist_RowCommand" OnRowDeleting="GVDoclist_RowDeleting"
                        DataKeyNames="ID" EmptyDataText="No Document(s) Uploaded" EmptyDataRowStyle-HorizontalAlign="Center">


                        <Columns>
                            <asp:TemplateField HeaderText="ConsignmentID">
                                <ItemTemplate>

                                    <asp:Label ID="ConsignmentID" Text='<%#Eval("ConsignmentID") %>' runat="server"></asp:Label>
                                </ItemTemplate>

                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CFSLocation">
                                <ItemTemplate>

                                    <asp:Label ID="CFSLocation" Text='<%#Eval("CFSLocation") %>' runat="server"></asp:Label>
                                </ItemTemplate>

                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Document Name">
                                <ItemTemplate>

                                    <asp:Label ID="DocName" Text='<%#Eval("DocumentName") %>' runat="server"></asp:Label>
                                </ItemTemplate>

                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>




                            <asp:TemplateField HeaderText="Document">
                                <ItemTemplate>

                                    <asp:HiddenField ID="hdnDocumentPath" runat="server" Value='<%#Eval("DocumentPath") %>' />
                                    <asp:HiddenField ID="DocID" runat="server" Value='<%#Eval("ID") %>' />
                                    <asp:HyperLink ID="lnkFile" runat="server" Target="_blank" Text="View Document" Font-Size="X-Small" ForeColor="#3B5998" Font-Bold="true" Font-Names="tahoma"></asp:HyperLink>
                                </ItemTemplate>



                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>

                                    <asp:LinkButton ID="btnDelete" Text="Delete" runat="server" CommandName="Delete" ToolTip="Delete This Document" OnClientClick="return confirm('Are you sure you want to Delete?')"  />
                                </ItemTemplate>


                                <HeaderStyle Width="10%" HorizontalAlign="Center" />
                                <ItemStyle Width="10%" HorizontalAlign="Center" />
                                <FooterStyle Width="10%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <RowStyle Wrap="true" />
                    </asp:GridView>
                </td>

            </tr>

            <tr height="30px">

                <td colspan="4"><b></b></td>



            </tr>
            <tr>

                <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;"><b>Remark </b></td>
                <td colspan="3" style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                    <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" Width="770px"></asp:TextBox></td>
            </tr>
            <tr>

                <td colspan="4"></td>
            </tr>
            <tr height="30px">

                <td colspan="4"><b></b></td>



            </tr>
            <tr>

                <td colspan="4">
                    <center>
                        <asp:Button ID="BtnSubmit" runat="server" Text="Submit" CssClass="button" Width="77px" Height="31px" OnClick="Btn_Submit" /> &nbsp;<asp:Button ID="btnBack" runat="server" Text="Back" CssClass="button" Width="77px" Height="31px" OnClick="Btn_Back" /></center>
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>