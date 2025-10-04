<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="CHA_Profile.aspx.cs" Inherits="CHA_Module_CHA_Profile" Title ="WCCB IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="ScriptProfile" runat="server">
    </asp:ScriptManager>
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td style="text-align:right;margin:0 0 0 0; padding-right:5px; padding-top:10px;">
    <asp:LinkButton ID="lnk_NewApplication" runat="server" Text="Update Profile"
                                    Font-Size="10pt" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_NewApplication_Click"></asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="left">
                            <fieldset runat="server" id="Fieldset2" class="login">
                                <legend>Custom House Agent(CHA) Details</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td width="25%" style="border-style: solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>CHA License No:</b>
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblDGFTLicences" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>Date Of Issue:</b>
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblIssue" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>Valid Upto:</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblValid" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>Issued Location:</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblLocation" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="left">
                            <fieldset runat="server" id="Fieldset1" class="login">
                                <legend>Business Details</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td width="25%" style="border: 1px solid #C0C0C0; height: 25px; font-weight: bold;
                                            text-align: left; padding-left: 5px;" align="right">
                                            <b>CHA/Company Name :</b>
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblCompanyName" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            &nbsp;
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>Office Address :</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblAddress" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>City :</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblCity" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>State :</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblState" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>PinCode :</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblPin" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>Email :</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblEmail" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>Pan Card No. :</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblPanCard" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>Vat No. :</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblVat" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>CST No. :</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblCST" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr runat="server" visible="false">
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>Scanned Copy of CHA License :</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left" colspan="3">
                                            <asp:FileUpload ID="FlpChaLicences" runat="server" ToolTip="Click on the browse button to upload a scanned copy of your license"
                                                CssClass="button" />
                                            <asp:Button ID="BtnAttached" runat="server" ValidationGroup="CHA2" Text="Attach"
                                                CssClass="button" OnClick="BtnAttached_Click" />
                                            <asp:HyperLink ID="HypView" runat="server" Text="View CHA License" Visible="False"
                                                ForeColor="Blue" Font-Underline="true" Target="_blank"></asp:HyperLink>
                                            <br />
                                            <asp:RegularExpressionValidator ID="revd" runat="server" ControlToValidate="FlpChaLicences"
                                                ErrorMessage="File type not supported, Only doc,docx,xls,xlsx,pdf and txt files can be uploaded."
                                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                ValidationGroup="CHA2" CssClass="Error"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>
                                    <tr runat="server" visible="false">
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="right">
                                            <b>Scanned Copy of Photo ID Proof :</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left" colspan="3">
                                            <asp:FileUpload ID="FlpIDProof" runat="server" ToolTip="Click on the browse button to upload a scanned copy of your license"
                                                CssClass="button" />
                                            <asp:Button ID="BtnAttachedID" runat="server" Text="Attach" ValidationGroup="CHA1"
                                                CssClass="button" OnClick="BtnAttachedID_Click" />
                                            <asp:HyperLink ID="hypViewID" runat="server" Text="View ID Proof" Visible="False"
                                                ForeColor="Blue" Font-Underline="true" Target="_blank"></asp:HyperLink>
                                            <br />
                                            <asp:RegularExpressionValidator ID="revd55" runat="server" ControlToValidate="FlpIDProof"
                                                Display="Dynamic" ErrorMessage="<br/>File type not supported, Only pdf,gif,png,jpg and jpeg files can be uploaded."
                                                ValidationExpression="[a-zA-Z\\].*(.gif|.GIF|.png|.PNG|.jpg|.JPG |.jpeg|.JPEG|.pdf|.PDF)$"
                                                ValidationGroup="CHA1" CssClass="Error"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4" align="right">
                                            <asp:LinkButton ID="lnk_EditBusibess" runat="server" Text="Edit Busibess Details"
                                                Font-Bold="true" Font-Names="Tahoma" ForeColor="#3B5998" Font-Underline="true"
                                                Font-Size="X-Small" Visible="false"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="left">
                            <fieldset runat="server" id="Fieldset3" class="login">
                                <legend>Details of Authorized Persons</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td width="100%">
                                            <asp:GridView ID="GV_CHAAuthPerson" Width="100%" runat="server" AllowAddingRecords="false"
                                                CssClass="mGrid1" AutoGenerateColumns="false" AllowColumnResizing="false" BackColor="White"
                                                BorderColor="#DEDFDE" AllowFiltering="true" AllowGrouping="true" BorderStyle="Solid"
                                                BorderWidth="2px" CellPadding="4" ForeColor="Black" GridLines="Vertical" EmptyDataText="No Authorized Person for this Custom House Agent(CHA)">
                                                <Columns>
                                                    <asp:BoundField HeaderText="Name" DataField="CHA_AuthPerson" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Designation" DataField="Designation" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Email" DataField="Email" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Mobile" DataField="Mobile" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="City" DataField="City" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" align="center">
                                            <div align="center" style="width: 100%;">
                                                <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399;
                                                    height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #CC0066;">
                                                    <asp:Label ID="lblCHAAuthorized" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="left">
                            <fieldset runat="server" id="Fieldset4" class="login">
                                <legend>List of Importers Being Represented by You</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td width="100%">
                                            <asp:GridView ID="GV_ImportersDetalsOFCHA" FolderStyle="~/Css/styles/premiere_blue"
                                                runat="server" AllowAddingRecords="false" AutoGenerateColumns="False" Width="100%"
                                                BackColor="White" BorderColor="#DEDFDE" AllowFiltering="true" AllowGrouping="true"
                                                CssClass="mGrid1" BorderStyle="Solid" BorderWidth="2px" CellPadding="4" ForeColor="Black"
                                                GridLines="Vertical" EmptyDataText="There No Importer(s) For this Coustom House Agent(CHA)">
                                                <Columns>
                                                    <asp:BoundField HeaderText="DGFT license No" DataField="IECode" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Name" DataField="ImporterName" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Email" DataField="Email" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Mobile" DataField="Mobile" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="City" DataField="City" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" align="center">
                                            <div align="center" style="width: 100%;">
                                                <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399;
                                                    height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #CC0066;">
                                                    <asp:Label ID="lblCHAImporter" runat="server" Visible="False" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="left">
                            <fieldset runat="server" id="Fieldset5" class="login">
                                <legend>Import Details for Last 3 Years</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td width="100%">
                                            <asp:GridView ID="GV_CHADetails" runat="server" AutoGenerateColumns="False" Width="100%"
                                                FolderStyle="~/Css/styles/premiere_blue" BackColor="White" BorderColor="#DEDFDE"
                                                BorderStyle="Solid" BorderWidth="2px" AllowAddingRecords="false" AllowFiltering="true"
                                                CssClass="mGrid1" AllowGrouping="true" CellPadding="4" ForeColor="Black" GridLines="Vertical"
                                                EmptyDataText="No Import Details For this Custom House Agent (CHA)" AllowPaging="true"
                                                PageSize="5" OnPageIndexChanging="GV_CHADetails_PageIndexChanging">
                                                <Columns>
                                                    <asp:BoundField HeaderText="Consignment ID" DataField="APPID" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Importer" DataField="IMP" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Date of Import" DataField="Dateofimport" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="BOE" DataField="BillofEntry" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Import Type" DataField="ImportType" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Port of Entry" DataField="PortofEntry" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="HSCODE" DataField="HS" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Product" DataField="Prd" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Total Qty" DataField="TotalQty" ItemStyle-HorizontalAlign="Center">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText="Exporting Country">
                                                        <ItemTemplate>
                                                            <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                                                    </asp:TemplateField>
                                                </Columns>
                                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" align="center">
                                            <div align="center" style="width: 100%;">
                                                <div align="center" runat="server" id="Div2" visible="false" style="border: 1px solid #FF3399;
                                                    height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #CC0066;">
                                                    <asp:Label ID="lblCHADetails" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="left">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <table width="25%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td width="25%" style="height: 25px;">
                                        <asp:Button ID="BtnHome" runat="server" Text="Home" OnClick="BtnHome_Click" CssClass="button"
                                            Width="40%" />
                                    </td>
                                </tr>
                             
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
