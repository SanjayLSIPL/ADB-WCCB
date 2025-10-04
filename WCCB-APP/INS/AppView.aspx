<%@ Page Title="WCCB IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteOuter.master" AutoEventWireup="true"
    CodeFile="AppView.aspx.cs" Inherits="CHA_Module_AppView" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD"
    TagPrefix="PRD" %>
<%@ Register TagName="CHA" Src="~/UserControl/CHADetails.ascx" TagPrefix="CHA" %>
<%@ Register TagName="CHACon" Src="~/UserControl/ConsignmentDetails.ascx" TagPrefix="CHACon" %>
<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagName="ConsignmentDocs" TagPrefix="CDocs" %>
<%--<%@ Register Assembly="obout_Grid_NET" Namespace="Obout.Grid" TagPrefix="cc1" %>--%>
<%@ Register Src="~/UserControl/PNOC.ascx" TagName="PNOC" TagPrefix="PNC" %>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <table width="100%" align="center" cellpadding="5" cellspacing="5">
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="0" style="margin-top: 10px">
                    <tr>
                        <td align="center" style="width: 100%; background-color: #3B5998; color: #E5E5E5; height: 20px;">NOC Application - Processing History (View)
                        </td>
                    </tr>
                    <tr id="TrBusiness" runat="server">
                        <td>
                            <fieldset runat="server" id="Fieldset1" class="login">
                                <legend>CHA Details</legend>
                                <CHA:CHA runat="server" ID="CHA_Details" />
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="TrConsignment" runat="server">
                        <td>
                            <fieldset runat="server" id="Fieldset2" class="login">
                                <legend>Consignment Detail(s)</legend>
                                <CHACon:CHACon runat="server" ID="CHA_Con_Details" />
                            </fieldset>
                        </td>
                    </tr>

                    <tr>
                        <td style="width: 100%;">
                            <fieldset runat="server" id="Fieldset15" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                                <legend style="margin: 0;">Consignment Document Details </legend>
                                <cdocs:consignmentdocs runat="server" id="Cdocs" />
                            </fieldset>
                        </td>
                    </tr>

                    <tr id="trAddedBillHeadBA" runat="server">
                        <td colspan="4" align="left">
                            <fieldset runat="server" id="Fieldset3" class="login">
                                <legend>Importer Vs Bill of Entries</legend>
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <asp:GridView ID="gvProductsBA" runat="server" AutoGenerateColumns="False" Width="100%"
                                                CssClass="mGrid2" PagerStyle-CssClass="pgr">
                                                <PagerStyle CssClass="pgr"></PagerStyle>
                                                <Columns>
                                                    <asp:BoundField HeaderText="Importer" DataField="Importer">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="BOE" DataField="BillofEntry">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="BOE Date" DataField="Dateofimport">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Import Type" DataField="ImportType">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Total Qty" DataField="TotalQty">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Product" DataField="ItemDesc" Visible="false">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Container Numbers" DataField="NoofContainer">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <AlternatingRowStyle CssClass="alt1" />
                                            </asp:GridView>
                                            <br />
                                            <div align="center" style="width: 100%;">
                                                <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                    <asp:Label ID="lblNotAvail" runat="server" Text="No Record Available" Visible="False"></asp:Label>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="trAddedBillHeadGA" runat="server">
                        <td align="left" colspan="4">
                            <fieldset runat="server" id="Fieldset4" class="login">
                                <legend>Products Detail(s)</legend>
                                <table width="100%">
                                    <tr>
                                        <td>
                                             <PRD:ConsignmentPRD runat="server" ID="prd" />
                                        </td>
                                        <td align="center" runat="server" visible="false">
                                            <%--<cc1:Grid AllowAddingRecords="false" AllowRecordSelection="false" Width="100%" runat="server"
                    ID="gvProductsGA" ShowFooter="false" AutoGenerateColumns="false" AllowColumnResizing="true"
                    AllowGrouping="false" FolderStyle="~/css/styles/premiere_blue">
                    <Columns>
                        <cc1:Column ID="Column9" Wrap="true" Align="center" HeaderAlign="center" Width="350"
                            DataField="Prd" HeaderText="Product Desc[Item Desc.]" />
                        <cc1:Column ID="Column10" Wrap="true" Align="center" HeaderAlign="center" Width="300px"
                            DataField="ItemDesc" HeaderText="Item Desc. As on Packing List" />
                        <cc1:Column ID="Column11" Wrap="true" Align="center" HeaderAlign="center" Width="200px"
                            DataField="ManDet" HeaderText="Manufacturer/Additional Details" />
                        <cc1:Column ID="Column12" Wrap="true" Align="center" HeaderAlign="center" Width="100px"
                            DataField="TotalQty" HeaderText="Total Qty" />
                        <cc1:Column ID="Column13" Wrap="true" Align="center" HeaderAlign="center" Width="100px"
                            DataField="NoofContainer" HeaderText="Container Numbers" />
                        <cc1:Column ID="Column14" Wrap="true" Align="center" HeaderAlign="center" Width="200px"
                            DataField="CFSLocation" HeaderText="CFS Location" />
                    </Columns>
                </cc1:Grid>--%>
                                            <asp:GridView ID="gvProductsGA" runat="server" AutoGenerateColumns="False" CssClass="mGrid2"
                                                PagerStyle-CssClass="pgr" Width="100%">
                                                <PagerStyle CssClass="pgr" />
                                                <Columns>
                                                    <asp:BoundField DataField="HS" HeaderText="HSCODE">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Prd" HeaderText="Product">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ManDet" HeaderText=" Manufacturer/Additional Details">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="TotalQty" HeaderText="Total Qty">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="NoofContainer" HeaderText="Container Numbers">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CFSLocation" HeaderText="CFS Location">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <AlternatingRowStyle CssClass="alt1" />
                                            </asp:GridView>
                                            <br />
                                            <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label ID="lblProductNot" runat="server" Text="No Records Found..!"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="Tr_Scrutiny" runat="server">
                        <td>
                            <fieldset runat="server" id="Fieldset5" class="login">
                                <legend>Scrutiny By Authorized Officer</legend>
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <asp:GridView ID="gvSampleUpdate" runat="server" AutoGenerateColumns="False" Width="100%"
                                                CssClass="mGrid2" PagerStyle-CssClass="pgr">
                                                <PagerStyle CssClass="pgr"></PagerStyle>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="HSCODE" HeaderStyle-Width="10%">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblHS" runat="server" Text='<%#Bind("HS")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Product" HeaderStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPrd" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Status" HeaderStyle-Width="10%">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblStatus" runat="server" Text='<%#Bind("Status")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                       <asp:TemplateField HeaderText="BoE Scrutiny Status (PADS)" HeaderStyle-Width="10%">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblStatus" runat="server" Text='<%#Bind("BSTTS")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Remark(s)" HeaderStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSamRemark" runat="server" Text='<%#Bind("Remark")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="No. of Sample" HeaderStyle-Width="10%">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSample" runat="server" Text='<%#Bind("Sample")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Containers Numbers To Be Grounded For Inspection"
                                                        HeaderStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblContainers" runat="server" Text='<%#Bind("Containers")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <br />
                                            <div align="center" runat="server" id="Div2" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label ID="lblScrutiny" runat="server" Text="No Scrutiny By Authorized Officer..!"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="TrPayment" runat="server">
                        <td>
                            <fieldset runat="server" id="Fieldset6" class="login">
                                <legend>Payment Detail(s)</legend>
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <%--<cc1:Grid AllowAddingRecords="false" AllowRecordSelection="false" runat="server"
                    ID="GV_Payment" ShowFooter="false" AutoGenerateColumns="false" Width="100%" AllowColumnResizing="true"
                    AllowGrouping="false" FolderStyle="~/css/styles/premiere_blue">
                    <Columns>
                        <cc1:Column ID="Column20" DataField="AppID" HeaderText="Application ID" Wrap="true"
                            Align="center" HeaderAlign="center" Width="15%" />
                        <cc1:Column ID="Column21" DataField="DateofPay" HeaderText="Date of Payment" Wrap="true"
                            Align="center" HeaderAlign="center" Width="14%" />
                        <cc1:Column ID="Column22" DataField="Transact" HeaderText="Transaction ID" Wrap="true"
                            Align="center" HeaderAlign="center" Width="14%" />
                        <cc1:Column ID="Column23" DataField="Sample" HeaderText="No. of Sample" Wrap="true"
                            Align="center" HeaderAlign="left" Width="14%" />
                        <cc1:Column ID="Column24" DataField="NetAmt" HeaderText="Gross Amount" Wrap="true"
                            Align="center" HeaderAlign="center" Width="14%" />
                        <cc1:Column ID="Column25" DataField="SerTax" HeaderText="Service Tax(10.30%)" Wrap="true"
                            Align="center" HeaderAlign="center" Width="14%" />
                        <cc1:Column ID="Column26" DataField="GrossPay" HeaderText="Net Amount" Wrap="true"
                            Align="center" HeaderAlign="left" Width="14%" />
                    </Columns>
                </cc1:Grid>--%>
                                            <asp:GridView ID="GV_Payment" runat="server" AutoGenerateColumns="False" CssClass="mGrid2"
                                                PagerStyle-CssClass="pgr" Width="100%">
                                                <PagerStyle CssClass="pgr" />
                                                <Columns>
                                                    <asp:BoundField DataField="AppID" HeaderText="Application ID">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="DateofPay" HeaderText="Date of Payment">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Transact" HeaderText="Transaction ID">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Sample" HeaderText="No. of Sample">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="NetAmt" HeaderText="Gross Amount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="SerTax" HeaderText="Service Tax(10.30%)">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="GrossPay" HeaderText="Net Amount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <AlternatingRowStyle CssClass="alt1" />
                                            </asp:GridView>
                                            <br />
                                            <div align="center" runat="server" id="Div3" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label ID="lblPaymentNot" runat="server" Text="No Payment Details Found..!"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="TrInspector" runat="server">
                        <td>
                            <fieldset runat="server" id="Fieldset7" class="login">
                                <legend>Inspector Detail(s)</legend>
                                <table width="100%" class="imagetable">
                                    <tr>
                                        <td align="left" height="20" style="width: 25%; font-weight: bold;">Inspection Officer
                                        </td>
                                        <td align="left">
                                            <asp:Label ID="lblInsOfficer" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr class="row2">
                                        <td align="left" height="20" style="width: 25%; font-weight: bold;">Appointment Date
                                        </td>
                                        <td align="left">
                                            <asp:Label ID="lblAppointed" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" height="20" style="width: 25%; font-weight: bold;">Appointment Time From
                                        </td>
                                        <td align="left">
                                            <asp:Label ID="lblAppointmentTime" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr class="row2">
                                        <td align="left" height="20" style="width: 25%; font-weight: bold;">&nbsp;Appointment Time To
                                        </td>
                                        <td align="left">
                                            <asp:Label ID="lblAppointmentTimeTo" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="TrSample" runat="server">
                        <td>
                            <fieldset runat="server" id="Fieldset8" class="login">
                                <legend>Sampling Detail(s)</legend>
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <%--<cc1:Grid AllowAddingRecords="false" AllowRecordSelection="false" runat="server"
                    ID="GV_SampleData" ShowFooter="false" AutoGenerateColumns="false" Width="100%"
                    AllowColumnResizing="true" AllowGrouping="false" FolderStyle="~/css/styles/premiere_blue">
                    <Columns>
                        <cc1:Column ID="Column27" Width="24%" DataField="AppID" HeaderText="Application ID"
                            Wrap="true" Align="center" HeaderAlign="center" />
                        <cc1:Column ID="Column28" Width="24%" DataField="AppDate" HeaderText="Application Date"
                            Wrap="true" Align="center" HeaderAlign="center" />
                        <cc1:Column ID="Column29" Width="25%" DataField="SampleID" HeaderText="Sample ID"
                            Wrap="true" Align="center" HeaderAlign="center" />
                        <cc1:Column ID="Column30" Width="25%" DataField="Product" HeaderText="Product Desc.[Item Desc.]"
                            Wrap="true" Align="center" HeaderAlign="center" />
                    </Columns>
                </cc1:Grid>--%>
                                            <asp:GridView ID="GV_SampleData" runat="server" AutoGenerateColumns="False" CssClass="mGrid2"
                                                PagerStyle-CssClass="pgr" Width="100%">
                                                <PagerStyle CssClass="pgr" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Application ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAppNum" Text='<%#Eval("AppID") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle />
                                                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Application Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDate" Text='<%#Eval("AppDate") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Sample ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSampleID" Text='<%#Eval("SampleID") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Product Desc.[Item Desc.]">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPrd" runat="server" Text='<%#Eval("Product") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                    </asp:TemplateField>
                                                </Columns>
                                                <AlternatingRowStyle CssClass="alt1" />
                                            </asp:GridView>
                                            <br />
                                            <div align="center" runat="server" id="Div4" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label ID="lblSampleData" runat="server" Text="No Sample Details Found..!"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="tr_HSND" runat="server">
                        <td align="left">
                            <fieldset runat="server" id="Fieldset9" class="login">
                                <legend>Sampling Not Done</legend>
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <%--<cc1:Grid AllowAddingRecords="false" AllowRecordSelection="false" ID="grdSamplingNotDone"
                    Width="100%" ShowFooter="false" AutoGenerateColumns="false" AllowColumnResizing="false"
                    AllowFiltering="false" AllowGrouping="false" FolderStyle="~/css/styles/premiere_blue"
                    runat="server">
                    <columns>
                        <cc1:Column DataField="Date1" Width="10%" Align="center" HeaderAlign="center" HeaderText="Date" />
                        <cc1:Column DataField="Remark" Width="90%" Wrap="true" Align="center" HeaderAlign="center"
                            HeaderText="Remarks" />
                    </columns>
                </cc1:Grid>--%>
                                            <asp:GridView ID="grdSamplingNotDone" runat="server" AutoGenerateColumns="False"
                                                CssClass="mGrid2" PagerStyle-CssClass="pgr" Width="100%">
                                                <PagerStyle CssClass="pgr" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDate" Text='<%#Eval("Date1") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Remarks">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRemark" Text='<%#Eval("Remark") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="TrVisual" runat="server">
                        <td>
                            <fieldset runat="server" id="Fieldset10" class="login">
                                <legend>Visual Inspection Detail(s)</legend>
                                <table runat="server" id="tblEntry" width="100%" class="imagetable">
                                    <tr visible="false" align="left">
                                        <td style="width: 25%; font-weight: bold;">Consignment ID
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label runat="server" ID="lbl_ConsignmentID"></asp:Label>
                                        </td>
                                        <td style="width: 26%"></td>
                                        <td></td>
                                    </tr>
                                    <tr align="left" class="row2">
                                        <td style="width: 25%; font-weight: bold;">Special Conditions
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblSpecialCondition" runat="server"></asp:Label>
                                        </td>
                                        <td style="width: 25%; font-weight: bold;">Remarks About Special Conditions(If Any)
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblSpecialConditionRemark" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr align="left">
                                        <td style="width: 25%; font-weight: bold;">Damages
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblDamages" runat="server"></asp:Label>
                                        </td>
                                        <td style="width: 26%; font-weight: bold;">Remarks About Damages(If Any)
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblDamagesRemarks" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr align="left" class="row2">
                                        <td style="width: 25%; font-weight: bold;">Labeling
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblLabeling" runat="server"></asp:Label>
                                        </td>
                                        <td style="width: 26%; font-weight: bold;">Remarks About Labeling(If Any)
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblLabelingRemarks" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr align="left">
                                        <td style="width: 25%; font-weight: bold;">Physical Item(s) Found
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblPhysical" runat="server"></asp:Label>
                                        </td>
                                        <td style="width: 26%; font-weight: bold;">Remarks About Physical Items(If Any)
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblPhysicalRemark" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr align="left">
                                        <td style="width: 25%; font-weight: bold;">Packing Type
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblPackType" runat="server"></asp:Label>
                                        </td>
                                        <td style="width: 26%; font-weight: bold;">Packing Conditions
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblPackCond" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr align="left">
                                        <td style="width: 25%; font-weight: bold;">Sample Collection Date
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblSampDate" runat="server"></asp:Label>
                                        </td>
                                        <td style="width: 26%; font-weight: bold;">Sample Collection Time
                                        </td>
                                        <td style="width: 25%">
                                            <asp:Label ID="lblSampTime" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr align="left">
                                        <td style="width: 25%; font-weight: bold;">Remarks
                                        </td>
                                        <td colspan="3">
                                            <asp:Label ID="lblInspRemark" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="TrSampleSubmit" runat="server">
                        <td>
                            <fieldset runat="server" id="Fieldset11" class="login">
                                <legend>Sample Dispatch Detail(s)</legend>
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <%--<cc1:Grid AllowAddingRecords="false" AllowRecordSelection="false" runat="server"
                    ID="GV_Sample" ShowFooter="false" AutoGenerateColumns="false" Width="98%" AllowColumnResizing="true"
                    AllowGrouping="false" FolderStyle="~/css/styles/premiere_blue">
                    <columns>
                        <cc1:Column ID="Column33" DataField="SamID" HeaderText="Sample ID" Wrap="true" Align="center"
                            HeaderAlign="center" Width="12%" />
                        <cc1:Column ID="Column34" DataField="Prd" HeaderText="Product Desc.[Item Desc.]"
                            Wrap="true" Align="center" HeaderAlign="center" Width="20%" />
                        <cc1:Column ID="Column35" DataField="Lab" HeaderText="Laboratory" Wrap="true" Align="center"
                            HeaderAlign="center" Width="14%" />
                        <cc1:Column ID="Column36" DataField="Transport" HeaderText="Mode of Dispatch" Wrap="true"
                            Align="left" HeaderAlign="left" Width="10%" />
                        <cc1:Column ID="Column31" DataField="DDate" HeaderText="Date of Dispatch" Wrap="true"
                            Align="left" HeaderAlign="left" Width="10%" />
                        <cc1:Column ID="Column37" DataField="Test" HeaderText="Test To Perform" Wrap="true"
                            Align="center" HeaderAlign="center" Width="15%" />
                        <cc1:Column ID="Column62" DataField="REM" HeaderText="Remarks By AO/Inspection Officer"
                            Wrap="true" Align="center" HeaderAlign="center" Width="25%" />
                    </columns>
                </cc1:Grid>--%>
                                            <asp:GridView ID="GV_Sample" Width="100%" runat="server" PageSize="20" AutoGenerateColumns="False"
                                                CssClass="mGrid2" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt1"
                                                EmptyDataText="No Application(s) Found...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Application ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAppNum" Text='<%#Eval("AppID") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle />
                                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Date of Dispatch">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDate" Text='<%#Eval("DDate") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Sample ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSampleID" Text='<%#Eval("SamID") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Description">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPrd" runat="server" Text='<%#Eval("DESC") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="HSCode">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblHSCode" runat="server" Text='<%#Eval("HS") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Laboratory">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblLab" runat="server" Text='<%#Eval("Lab") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Mode of Dispatch">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTrans" runat="server" Text='<%#Eval("Transport") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Test To Perform">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTest" runat="server" Text='<%#Eval("Test") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="16%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="16%" />
                                                    </asp:TemplateField>
                                                </Columns>
                                                <PagerStyle CssClass="pgr"></PagerStyle>
                                                <AlternatingRowStyle CssClass="alt1"></AlternatingRowStyle>
                                            </asp:GridView>
                                            <br />
                                            <div align="center" runat="server" id="Div5" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label ID="lblSampleSubmittolab" runat="server" Visible="false" Text="No Sample Submit To Laboratory Found..!"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="TrAcknowledge" runat="server">
                        <td>
                            <fieldset runat="server" id="Fieldset12" class="login">
                                <legend>Sample Acknowledgement By Laboratory</legend>
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <%--<cc1:Grid AllowAddingRecords="false" AllowRecordSelection="false" runat="server"
                    ID="GV_SampleLaboratory" ShowFooter="false" AutoGenerateColumns="false" Width="98%"
                    AllowColumnResizing="true" AllowGrouping="false" FolderStyle="~/css/styles/premiere_blue">
                    <columns>
                        <cc1:Column ID="Column38" DataField="AppID" HeaderText="Application ID" Wrap="true"
                            Align="center" HeaderAlign="center" Width="12%" />
                        <cc1:Column ID="Column39" DataField="Sample" HeaderText="Sample ID" Wrap="true" Align="center"
                            HeaderAlign="center" Width="13%px" />
                        <cc1:Column ID="Column40" DataField="Lab" HeaderText="Laboratory" Wrap="true" Align="center"
                            HeaderAlign="center" Width="20%" />
                        <cc1:Column ID="Column41" DataField="Date" HeaderText="Sample Receipt Date" Wrap="true"
                            Align="center" HeaderAlign="center" Width="10%" />
                        <cc1:Column ID="Column42" DataField="Transport" HeaderText="Mode of Dispatch" Wrap="true"
                            Align="center" HeaderAlign="center" Width="10%" />
                        <cc1:Column ID="Column43" DataField="TypePacking" HeaderText="Type of Packing" Wrap="true"
                            Align="center" HeaderAlign="center" Width="10%" />
                        <cc1:Column ID="Column44" DataField="SampleCondition" HeaderText="Sample Condition"
                            Wrap="true" Align="center" HeaderAlign="center" Width="10%" />
                        <cc1:Column ID="Column45" DataField="Packing" HeaderText="Packing Condition" Wrap="true"
                            Align="center" HeaderAlign="center" Width="15%" />
                        <cc1:Column ID="Column46" DataField="Test" HeaderText="Test to Perform" Wrap="true"
                            Align="center" HeaderAlign="center" Width="15%" />
                    </columns>
                </cc1:Grid>--%>
                                            <asp:GridView ID="GV_SampleLaboratory" runat="server" AutoGenerateColumns="False"
                                                CssClass="mGrid2" PagerStyle-CssClass="pgr" Width="100%">
                                                <PagerStyle CssClass="pgr" />
                                                <Columns>
                                                    <asp:BoundField DataField="AppID" HeaderText="Application ID" Visible="false">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Sample" HeaderText="Sample ID">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Lab" HeaderText="Laboratory">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Date" HeaderText="Sample Receipt Date">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Transport" HeaderText="Mode of Dispatch">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="TypePacking" HeaderText="Type of Packing">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="SampleCondition" HeaderText="Sample Condition">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Packing" HeaderText="Packing Condition">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Test" HeaderText="Test to Perform">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <AlternatingRowStyle CssClass="alt1" />
                                            </asp:GridView>
                                            <br />
                                            <div align="center" runat="server" id="Div6" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label ID="lblSampleSubmitted" runat="server" Text="No Sample Acknowledgement By Laboratory..!"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="TrLab" runat="server">
                        <td align="left">
                            <fieldset runat="server" id="Fieldset13" class="login">
                                <legend>Laboratory Result Detail(s)</legend>
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <%--<cc1:Grid AllowAddingRecords="false" AllowRecordSelection="false" runat="server"
                    ID="GV_Result" ShowFooter="false" AutoGenerateColumns="false" Width="100%" AllowColumnResizing="true"
                    AllowGrouping="false" FolderStyle="~/css/styles/premiere_blue">
                    <columns>
                        <cc1:Column ID="Column47" DataField="AppID" HeaderText="Application ID" Wrap="true"
                            Align="center" HeaderAlign="center" Width="13%" />
                        <cc1:Column ID="Column48" DataField="Sample" HeaderText="Sample ID" Wrap="true" Align="center"
                            HeaderAlign="center" Width="12%" />
                        <cc1:Column ID="Column49" DataField="Lab" HeaderText="Laboratory" Wrap="true" Align="center"
                            HeaderAlign="center" Width="12%" />
                        <cc1:Column ID="Column50" DataField="Date" HeaderText="Sample Receipt Date" Wrap="true"
                            Align="center" HeaderAlign="center" Width="8%" />
                        <cc1:Column ID="Column51" DataField="Labcode" HeaderText="Lab Code" Wrap="true" Align="center"
                            HeaderAlign="center" Width="10%" />
                        <cc1:Column ID="Column52" DataField="StartDate" HeaderText="Analysis Start Date"
                            Wrap="true" Align="center" HeaderAlign="center" Width="8%" />
                        <cc1:Column ID="Column53" DataField="EndDate" HeaderText="Analysis End Date" Wrap="true"
                            Align="center" HeaderAlign="center" Width="8%" />
                        <cc1:Column ID="Column54" DataField="Result" HeaderText="Result" Wrap="true" Align="center"
                            HeaderAlign="center" Width="10%" />
                        <cc1:Column ID="Column55" DataField="Remark" HeaderText="Remark(s)" Wrap="true" Align="center"
                            HeaderAlign="center" Width="25%" />
                    </columns>
                </cc1:Grid>--%>
                                            <asp:GridView ID="GV_Result" runat="server" AutoGenerateColumns="False" CssClass="mGrid2"
                                                PagerStyle-CssClass="pgr" Width="100%">
                                                <PagerStyle CssClass="pgr" />
                                                <Columns>
                                                    <asp:BoundField DataField="AppID" HeaderText="Application ID" Visible="false">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Sample" HeaderText="Sample ID">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Lab" HeaderText="Laboratory">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Date" HeaderText="Sample Receipt Date">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Labcode" HeaderText="Lab Code">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="StartDate" HeaderText="Analysis Start Date">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="EndDate" HeaderText="Analysis End Date">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Result" HeaderText="Result">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Remark" HeaderText="Remark(s)">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <AlternatingRowStyle CssClass="alt1" />
                                            </asp:GridView>
                                            <br />
                                            <div align="center" runat="server" id="Div7" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label ID="lblResult" runat="server" Text="No Result For Any Sample..!"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>


            <td style="width: 100%;" id="tdPNOC" runat="server">
                <fieldset runat="server" id="Fieldset16" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">PNOC Details</legend>
                    <PNC:PNOC runat="server" id="pnoc" />

                </fieldset>
            </td>
        </tr>
                    <tr id="Tr_Noc" runat="server">
                        <td align="left">
                            <fieldset runat="server" id="Fieldset14" class="login">
                                <legend>No Objection Certificate(NOC) Detail(s)</legend>
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <%--<cc1:Grid AllowAddingRecords="false" AllowRecordSelection="false" runat="server"
                    ID="GV_NOC" ShowFooter="false" AutoGenerateColumns="false" Width="99%" AllowColumnResizing="true"
                    AllowGrouping="false" FolderStyle="~/css/styles/premiere_blue">
                    <columns>
                        <cc1:Column ID="Column56" ParseHTML="true" DataField="Importer" HeaderText="Importer" Width="15%"
                            Wrap="true" Align="center" HeaderAlign="center" />
                        <cc1:Column ID="Column57" DataField="BillEntry" HeaderText="Bill Of Entry" Width="10%"
                            Wrap="true" Align="center" HeaderAlign="center" />
                        <cc1:Column ID="Column58" DataField="Date" HeaderText="Bill of Entry Date" Width="10%"
                            Wrap="true" Align="center" HeaderAlign="center" />
                        <cc1:Column ID="Column59" DataField="Prd" HeaderText="Product Desc.[Item Desc.]"  Width="29%" Wrap="true" Align="center" HeaderAlign="center" />
                        <cc1:Column ID="Column60" DataField="Status" HeaderText="NOC Status" Width="10%"
                            Wrap="true" Align="center" HeaderAlign="center" />
                        <cc1:Column ID="Column61" DataField="Remark" HeaderText="Remark(s)" Width="25%" Wrap="true"
                            Align="center" HeaderAlign="center" />
                    </columns>
                </cc1:Grid>--%>
                                            <asp:GridView ID="GV_NOC" runat="server" AutoGenerateColumns="False" CssClass="mGrid2"
                                                PagerStyle-CssClass="pgr" Width="100%">
                                                <PagerStyle CssClass="pgr" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Importer">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAppNum" Text='<%#Eval("Importer") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Bill Of Entry">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblBill" Text='<%#Eval("BillEntry") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Bill of Entry Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDate" Text='<%#Eval("Date") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Product Desc.[Item Desc.]">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblProduct" Text='<%#Eval("Prd") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="NOC Status">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNOC" Text='<%#Eval("Status") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Remark(s)">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRemark" Text='<%#Eval("Remark") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                                <AlternatingRowStyle CssClass="alt1" />
                                            </asp:GridView>
                                            <br />
                                            <div align="center" runat="server" id="Div8" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <asp:Label ID="lblNOC" runat="server" Text="No NOC Issued to Custom House Agent(CHA) Till Now..!"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table align="center" width="20%">
                                <tr>
                                    <td>
                                        <a href="javascript:history.go(-1)" name="GoHome" id="GoHome">
                                            <asp:Label ID="Img1" runat="server" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                Font-Bold="True" Text="Go Home" Visible="false" />
                                        </a>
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
