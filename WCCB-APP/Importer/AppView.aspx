<%@ Page Title="" Language="C#" MasterPageFile="~/SiteOuter.master" AutoEventWireup="true"
    CodeFile="AppView.aspx.cs" Inherits="CHA_Module_AppView" %>

<%@ Register TagName="CHA" Src="~/UserControl/CHADetails.ascx" TagPrefix="CHA" %>
<%@ Register TagName="CHACon" Src="~/UserControl/ConsignmentDetails.ascx" TagPrefix="CHACon" %>
<%@ Register TagName="IMP" Src="~/UserControl/ImporterDet.ascx" TagPrefix="IMPDetails" %>
<%@ Register TagName="VIH" Src="~/UserControl/VisualInspectionHistory.ascx" TagPrefix="VI" %>
<%@ Register TagName="VID" Src="~/UserControl/VisualInspectionDetails.ascx" TagPrefix="VD" %>
<%--<%@ Register Assembly="obout_Grid_NET" Namespace="Obout.Grid" TagPrefix="cc1" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <script type="text/javascript" language="JavaScript">
        function printPageContent(printContainer) {
            var DocumentContainer = document.getElementById("ctl00_MainContent_DIVPrintArea");
            var WindowObject = window.open('', "PrintWindow", "width=1000px,height=1000px,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);

            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }
    </script>

    <table width="100%" align="center" cellpadding="5" cellspacing="5">
        <tr>
            <td id="td1" runat="server" align="right" visible="false">
                <a href="#" onclick="printPageContent(ctl00_MainContent_DIVPrintArea)" style="color: #3B5998;
                    font-size: x-small; font-family: Tahoma; font-weight: bold">Print Application</a>
            </td>
        </tr>
        <tr>
            <td>
                <div id="DIVPrintArea" runat="server">
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td align="left">
                                <legend>NOC Application - Processing History (View)</legend>
                            </td>
                        </tr>
                        <tr id="TrCHA" runat="server">
                            <td>
                                <fieldset runat="server" id="Fieldset1" class="login">
                                    <legend>Custom House Agent's Details</legend>
                                    <CHA:CHA runat="server" ID="CHA_Details" />
                                </fieldset>
                            </td>
                        </tr>
                        <tr id="TrImp" runat="server">
                            <td>
                                <fieldset runat="server" id="Fieldset15" class="login">
                                    <legend>Importer's Details</legend>
                                    <IMPDetails:IMP runat="server" ID="IMP_Details" />
                                </fieldset>
                            </td>
                        </tr>
                        <tr id="TrConsignment" runat="server">
                            <td align="left">
                                <fieldset runat="server" id="Fieldset2" class="login">
                                    <legend>Consignment Details</legend>
                                    <CHACon:CHACon runat="server" ID="CHA_Con_Details" />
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
                                                    <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399;
                                                        height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                                        font-weight: bold; color: #CC0066;">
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
                                            <td align="center">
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
                                                <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399;
                                                    height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #CC0066;">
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
                                                        <asp:TemplateField HeaderText="Status" HeaderStyle-Width="20%">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblStatus" runat="server" Text='<%#Bind("Status")%>'></asp:Label>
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
                                                <div align="center" runat="server" id="Div2" visible="false" style="border: 1px solid #FF3399;
                                                    height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #CC0066;">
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
                                                        <asp:BoundField DataField="NetAmt" HeaderText="Gross Amount (INR)">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="SerTax" HeaderText="Service Tax" Visible="false">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="GrossPay" HeaderText="Net Amount (INR)" Visible="false">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                    </Columns>
                                                    <AlternatingRowStyle CssClass="alt1" />
                                                </asp:GridView>
                                                <br />
                                                <div align="center" runat="server" id="Div3" visible="false" style="border: 1px solid #FF3399;
                                                    height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #CC0066;">
                                                    <asp:Label ID="lblPaymentNot" runat="server" Text="No Payment Details Found..!"></asp:Label>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                        <%--<tr id="TrSample" runat="server">
                        <td>
                            <fieldset runat="server" id="Fieldset8" class="login">
                                <legend>Sampling Detail(s)</legend>
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            
                                            <asp:GridView ID="GV_SampleData" runat="server" AutoGenerateColumns="False" CssClass="mGrid2"
                                                PagerStyle-CssClass="pgr" Width="100%">
                                                <PagerStyle CssClass="pgr" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Application ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAppNum" Text='<%#Eval("AppID") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Application Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDate" Text='<%#Eval("AppDate") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Sample ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSampleID" Text='<%#Eval("SampleID") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Product Desc.[Item Desc.]">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPrd" runat="server" Text='<%#Eval("Product") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                                <AlternatingRowStyle CssClass="alt1" />
                                            </asp:GridView>
                                            <br />
                                            <div align="center" runat="server" id="Div4" visible="false" style="border: 1px solid #FF3399;
                                                height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                                font-weight: bold; color: #CC0066;">
                                                <asp:Label ID="lblSampleData" runat="server" Text="No Sample Details Found..!"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>--%>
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
                                                        <asp:TemplateField HeaderText="HS Code">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblHS" Text='<%#Eval("HS") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle />
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Products">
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
                                                <div align="center" runat="server" id="Div8" visible="false" style="border: 1px solid #FF3399;
                                                    height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #CC0066;">
                                                    <asp:Label ID="lblNOC" runat="server" Text="No NOC Issued to Custom House Agent(CHA) Till Now..!"></asp:Label>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                        <%--<tr visible ="false">
                        <td>
                            <table align="center" width="100%">
                                <tr>
                                    <td align="center">
                                        <a href="javascript:history.go(-1)" name="GoHome" id="GoHome" visible ="false">
                                            <asp:Label ID="Img1" runat="server" Text="Go Home" Font-Bold="True" Font-Names="tahoma"
                                                ForeColor="#3B5998" Font-Size="X-Small" />
                                        </a>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>--%>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td style="text-align: center;">
                <asp:LinkButton ID="LinkPrint" OnClientClick="printPageContent()" runat="server"
                    Text="Print"></asp:LinkButton>
            </td>
        </tr>
    </table>
</asp:Content>
