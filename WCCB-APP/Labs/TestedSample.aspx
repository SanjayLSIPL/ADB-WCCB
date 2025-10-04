<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="TestedSample.aspx.cs" Inherits="Admin_TestedSample" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script type="text/javascript">
        function printDetails() {
            var DocumentContainer = document.getElementById("DivPrintDetails");
            var WindowObject = window.open('', "PrintWindow", "width=1000,height=1000,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);
            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }

    </script>

    <style type="text/css">
        .tdRight
        {
            text-align: center;
            width: 25%;
            font-weight: bold;
        }
        .tdLeft
        {
            text-align: left;
            width: 25%;
        }
        .tabBorder
        {
            width: 100%;
            border: solid 1px black;
        }
    </style>
    <asp:ScriptManager ID="ScriptSample" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdtPnlDetails" runat="server">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td>
                        <table width="100%" class="tabBorder" align="center">
                            <tr>
                                <td class="tdRight" align="center">
                                    Laboratory :
                                    <asp:DropDownList ID="drpLabs" runat="server" Width="220px" Enabled="false">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                        <table width="100%" class="tabBorder">
                            <tr>
                                <td class="tdRight">
                                    Period From
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtFromDt" runat="server" Width="150px" onkeypress="return false;"
                                        onPaste="return false"></asp:TextBox>
                                    <cc:CalendarExtender ID="CalExtFromDt" runat="server" TargetControlID="txtFromDt"
                                        PopupButtonID="txtFromDt" Format="dd/MM/yyyy">
                                    </cc:CalendarExtender>
                                </td>
                                <td class="tdRight">
                                    Period To
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtToDt" runat="server" Width="150px" onkeypress="return false;"
                                        onPaste="return false"></asp:TextBox>
                                    <cc:CalendarExtender ID="CalExtToDt" runat="server" TargetControlID="txtToDt" PopupButtonID="txtToDt"
                                        Format="dd/MM/yyyy">
                                    </cc:CalendarExtender>
                                </td>
                            </tr>
                        </table>
                        <table width="100%" class="tabBorder">
                            <tr>
                                <td class="tdRight">
                                   Port Location
                                </td>
                                <td class="tdLeft">
                                    <%--<asp:TextBox ID="TxtBOE" runat="server" Width="150px"></asp:TextBox>--%>
                                    <asp:DropDownList ID="drpPort" runat="server" Width="150px"></asp:DropDownList>
                                </td>
                                <td class="tdRight">
                                </td>
                                <td class="tdLeft">
                                </td>
                            </tr>
                        </table>
                        <table width="100%" class="tabBorder" align="center">
                            <tr>
                                <td style="text-align: right;" width="40%">
                                    <b>Mode of Payment :</b>
                                </td>
                                <td style="text-align: left;" width="60%">
                                    <asp:RadioButtonList ID="radPmtList" Font-Bold="true" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="DD and Online" Value="1" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="DD" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="Online" Value="2"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                        </table>
                        <table width="100%" class="tabBorder" align="center">
                            <tr>
                                <td align="center">
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" Width="150px" CssClass="button"
                                        OnClick="btnSearch_Click" />&nbsp;
                                    <asp:Button ID="btnShowAll" runat="server" Text="Show All" Width="150px" CssClass="button"
                                        OnClick="btnShowAll_Click" />
                                </td>
                            </tr>
                        </table>
                        <div id="DivPrintDetails">
                            <table id="tabSearchDetails" width="100%">
                                <tr>
                                    <td align="center">
                                        <table width="100%">
                                            <tr>
                                                <td style="padding-left: 20px; width:10%">
                                                    <b>Period</b>
                                                </td>
                                                <td  style="text-align: left; width:20%">
                                                    <asp:Label ID="lblDate" runat="server"></asp:Label>
                                                </td>
                                                <td  style="padding-left: 20px; width:15%">
                                                    <b>Mode of Payment</b>
                                                </td>
                                                <td  style="text-align: left; width:10%">
                                                    <asp:Label ID="lblPmt" runat="server"></asp:Label>
                                                </td>
                                                <td style="width:15%;"><b>Port Location</b></td>
                                                <td style="width:20%;">
                                                    <asp:Label ID="LblPort" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 40%; font-weight: bold;">
                                                    Report Generation Date :
                                                    <asp:Label ID="LblRptGenerateDt" runat="server"></asp:Label>
                                                </td>
                                                <td style="width: 60%; text-align: right;">
                                                    <asp:LinkButton ID="linkExportExcel" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                        Font-Bold="True" runat="server" Text="Export To Excel" OnClick="linkExportExcel_Click"></asp:LinkButton>
                                                    ||
                                                    <asp:LinkButton runat="server" ID="LinkPrint" Font-Size="X-Small" Font-Names="tahoma"
                                                        ForeColor="#3B5998" Font-Bold="True" OnClientClick="printDetails()">PRINT</asp:LinkButton>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                            <table width="100%" id="tabDisplay">
                                <tr>
                                    <td>
                                        <%-- <asp:DataList ID="DatalistDetials" runat="server" Width="100%" OnItemDataBound="DatalistDetials_ItemDataBound">
                                        <HeaderTemplate>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table width="100%">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="labNm" runat="server" Font-Bold="true" Text='<%#Bind("LabName") %>'></asp:Label>
                                                       <asp:HiddenField ID="hdnLabId" runat="server" Value='<%#Bind("LabID") %>' /
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="GVDetails" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                                            Width="100%" EmptyDataText="No Records Available." EmptyDataRowStyle-HorizontalAlign="Center"
                                                            OnRowDataBound="GVDetails_RowDataBound" ShowFooter="true">
                                                            <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Sr No">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Consignment Id">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblConsId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Importer">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblApplicant" runat="server" Text='<%#Bind("ComapnyName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="14%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="14%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="DD No(s) /Transaction Id">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDDNo" runat="server" Text='<%#Bind("DDOrTranId") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Amount">
                                                                    <ItemTemplate>
                                                                        <asp:HiddenField ID="hdnSampleNo" runat="server" Value='<%#Bind("Sample") %>' />
                                                                        <asp:Label ID="lblAmt" runat="server" Text='<%#Bind("NetAmount") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        <asp:Label ID="LblTotalAmount" runat="server"></asp:Label>
                                                                    </FooterTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="9%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="9%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Payment Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPmtDt" runat="server" Text='<%#Bind("PaymentDt")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Payment Type">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPmtType" runat="server" Text='<%#Bind("PaymentType") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Sample Id(s)">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblSampleId" runat="server" Text='<%#Bind("SampleId") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        <asp:Label ID="LblTotalSample" runat="server"></asp:Label>
                                                                    </FooterTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Sample Receipt Details">
                                                                    <ItemTemplate>
                                                                        <asp:GridView ID="gridSampDtl" runat="server" CssClass="mGrid1" AutoGenerateColumns="false">
                                                                            <Columns>
                                                                                <asp:TemplateField HeaderText="Product">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblProduct" runat="server" Text='<%#Bind("ProductDesc") %>'></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <HeaderStyle HorizontalAlign="Center" Width="70%" />
                                                                                    <ItemStyle HorizontalAlign="Center" Width="70%" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Sample Receipt Date">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblSampDate" runat="server" Text='<%#Bind("RctptDt") %>'></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                                                    <ItemStyle HorizontalAlign="Center" Width="30%" />
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="28%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="28%" Font-Size="11px" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                                        </asp:GridView>
                                                        
                                                          
                                                    </td>
                                                </tr>
                                               
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label Visible='<%#bool.Parse((DatalistDetials.Items.Count==0).ToString())%>'
                                                runat="server" ID="lblNoRecord" Text="No Record Found!"></asp:Label>
                                        </FooterTemplate>
                                    </asp:DataList>--%>
                                        <asp:GridView ID="GVDetails" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                            Width="100%" EmptyDataText="No sample tested for the given Period" EmptyDataRowStyle-HorizontalAlign="Center"
                                            OnRowDataBound="GVDetails_RowDataBound" ShowFooter="true">
                                            <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr No">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                        <asp:HiddenField ID="hdnConsId" runat="server" Value='<%#Bind("ConsignmentID") %>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                                </asp:TemplateField>
                                                <%-- <asp:TemplateField HeaderText="Consignment Id">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblConsId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                                </asp:TemplateField>--%>
                                                <%-- <asp:TemplateField HeaderText="Importer">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblApplicant" runat="server" Text='<%#Bind("ComapnyName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="Mode of Payment">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPmtType" runat="server" Text='<%#Bind("PaymentType") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="DD No(s) / Transaction Id">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDDNo" runat="server" Text='<%#Bind("DDOrTranId") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Payment Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPmtDt" runat="server" Text='<%#Bind("PaymentDt")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="LblAmtText" Text="Total Amount :" runat="server"></asp:Label>
                                                    </FooterTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Amount">
                                                    <ItemTemplate>
                                                        <asp:HiddenField ID="hdnSampleNo" runat="server" Value='<%#Bind("Sample") %>' />
                                                        <asp:Label ID="lblAmt" runat="server" Text='<%#Bind("NetAmount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="LblTotalAmount" runat="server"></asp:Label>
                                                    </FooterTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                    <ItemStyle HorizontalAlign="Right" Width="5%" />
                                                    <FooterStyle HorizontalAlign="Right" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Sample  Detail(s)">
                                                    <ItemTemplate>
                                                        <asp:GridView ID="gridSampDtl" runat="server" CssClass="mGrid1" AutoGenerateColumns="false"
                                                            Width="100%">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Sample Id">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblSampleId" runat="server" Text='<%#Bind("SampleID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="29%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="29%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Product">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblProduct" runat="server" Text='<%#Bind("ProductDesc") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="45%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="45%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Sample Receipt Date [Result Date]">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblSampDate" runat="server" Text='<%#Bind("RctptDt") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                                </asp:TemplateField>
                                                               <%-- <asp:TemplateField HeaderText="BOE">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="LblBOE" runat="server" Text='<%#Bind("BillofEntry") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>--%>
                                                                <asp:TemplateField HeaderText="Result">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblResult" runat="server" Text='<%#Bind("TestResult") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        Total No of Sample(s) :
                                                        <asp:Label ID="LblTotalSample" runat="server"></asp:Label>
                                                    </FooterTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="60%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="60%" Font-Size="11px" />
                                                </asp:TemplateField>
                                            </Columns>
                                            <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                        </asp:GridView>
                        </div>
                    </td>
                </tr>
            </table>
            </td> </tr> </table>
            <asp:UpdateProgress ID="PageProgressIndicator" runat="server">
                <ProgressTemplate>
                    <div style="height: 400px; width: 400px; position: fixed; left: 450px; top: 350px;">
                        <img src="../Images/ajax-loader.gif" alt="Loading" height="200px" width="200px" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="linkExportExcel" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
