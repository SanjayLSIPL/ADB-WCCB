<%@ Page Title="WCCB IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master"
    AutoEventWireup="true" CodeFile="ImpProfile.aspx.cs" Inherits="Importer_ImpProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="ScriptProfile" runat="server">
    </asp:ScriptManager>
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset2" class="login">
                                <legend>DGFT Registration Details</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td width="25%" style="border: 1px solid #C0C0C0; height: 25px; font-weight: bold;
                                            text-align: left; padding-left: 5px;" align="left">
                                            <b>DGFT License No</b>
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblDGFTLicences" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>Date Of Issue</b>
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblIssue" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>Valid Upto</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblValid" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>Issued Location</b>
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
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset1" class="login">
                                <legend>Business Details</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td width="25%" style="border: 1px solid #C0C0C0; height: 25px; font-weight: bold;
                                            text-align: left; padding-left: 5px;" align="left">
                                            <b>Company Name </b>&nbsp;
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblCompanyName" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>Address </b>&nbsp;
                                        </td>
                                        <td width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblAddress" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>Telephone</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblTelephone" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>City</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblCity" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>State</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblState" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>PinCode </b>&nbsp;
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblPin" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>Pan Card No.</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblPanCard" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>Email</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblEmail" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>Mobile</b>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblMobile" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>Vat No. </b>&nbsp;
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblVat" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>CST No. </b>&nbsp;
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblCST" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            height: 25px; font-weight: bold; text-align: left; padding-left: 5px;" align="left">
                                            <b>Date of Estd. </b>&nbsp;
                                        </td>
                                        <td width="25%" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                            text-align: left; padding-left: 5px;" align="left">
                                            <asp:Label ID="lblEstd" runat="server"></asp:Label>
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
                                <table width="100%">
                                    <tr>
                                        <td width="100%">
                                            <asp:GridView ID="GV_AuthPerson" CssClass="mGrid1" PagerStyle-CssClass="pgr" runat="server"
                                                AutoGenerateColumns="False" Width="100%" BackColor="White" BorderColor="#DEDFDE"
                                                BorderStyle="None" BorderWidth="1px" CellPadding="4" ForeColor="Black" GridLines="Vertical">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sl. No.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSlno" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblName" runat="server" Text='<%#Bind("Importer_AuthPerson") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Designation">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDesig" runat="server" Text='<%#Bind("Designation") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Email">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEmail" runat="server" Text='<%#Bind("Email") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Mobile">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTelNo" runat="server" Text='<%#Bind("Mobile") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="City">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCity" runat="server" Text='<%#Bind("City") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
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
                                                    <asp:Label ID="lblAuthorized" runat="server" Visible="false" ForeColor="Red"></asp:Label>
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
                                <legend>Import Details for Last 3 Years</legend>
                                <table width="100%">
                                    <tr>
                                        <td width="100%">
                                            <asp:GridView AllowRecordSelection="false" ID="GV_ImportDetails" Width="100%" runat="server"
                                                AllowAddingRecords="false" AutoGenerateColumns="false" AllowColumnResizing="false"
                                                FolderStyle="~/Css/styles/premiere_blue" AllowFiltering="true" AllowGrouping="true"
                                                CallbackMode="true" CssClass="mGrid1" PagerStyle-CssClass="pgr">
                                                <Columns>
                                                    <asp:BoundField HeaderText="Consignment ID" DataField="CID" HeaderStyle-Width="10%" ItemStyle-Width ="10%"
                                                        ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="BOE" DataField="BOE" HeaderStyle-Width="5%" ItemStyle-Width ="5%" ItemStyle-HorizontalAlign="Center" />
                                                    <asp:TemplateField HeaderText="Exporting Country">
                                                        <ItemTemplate>
                                                            <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Applicant" DataField="CHA" HeaderStyle-Width="10%" ItemStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="HSCODE" DataField="HS" HeaderStyle-Width="10%" ItemStyle-Width ="10%" ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Product" DataField="Prd" HeaderStyle-Width="15%" ItemStyle-Width ="15%" ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Date of Import" DataField="BOED" HeaderStyle-Width="10%" ItemStyle-Width ="10%"
                                                        ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Import Type" DataField="ImportType" HeaderStyle-Width="10%" ItemStyle-Width ="10%"
                                                        ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Port of Entry" DataField="PortofEntry" HeaderStyle-Width="10%" ItemStyle-Width ="10%"
                                                        ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Total Qty" DataField="Quantity" HeaderStyle-Width="5%" ItemStyle-Width ="5%"
                                                        ItemStyle-HorizontalAlign="Center" />
                                                    <asp:TemplateField HeaderText="Action">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="lnk_ViewApp" Text="View Application" Font-Size="X-Small" OnClick ="lnk_ViewApp_Click"
                                                                Font-Names="tahoma" ForeColor="#3B5998" OnClientClick="aspnetForm.target ='_blank';" Font-Bold="True"></asp:LinkButton>
                                                                <asp:HiddenField ID="hdnAppId"  runat="server" Value ='<%#Bind("CID") %>' />
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:TemplateField>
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
                                                    <asp:Label ID="lblImporterDetails" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <table width="25%">
                                <tr>
                                    <td width="25%" style="height: 25px;">
                                        <asp:Button ID="BtnHome" runat="server" CssClass="button" Text="Home" OnClick="BtnHome_Click" />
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
