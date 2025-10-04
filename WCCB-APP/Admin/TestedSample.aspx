<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="TestedSample.aspx.cs" Inherits="Admin_TestedSample" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script type="text/javascript">
        function printDetails() {
            var DocumentContainer = document.getElementById("DivPrintDetails");
            var WindowObject = window.open('', "PrintWindow", "width=1000,height=200,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);
            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }

    </script>

    <style type="text/css">
        .tdRight {
            text-align: center;
            width: 25%;
            font-weight: bold;
        }

        .tdLeft {
            text-align: left;
            width: 25%;
        }

        .tabBorder {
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
                        <table width="100%" class="tabBorder">
                            <tr>
                                <td class="tdRight">Port Name
                                </td>
                                <td class="tdLeft">
                                    <asp:DropDownList ID="drpRegion" runat="server" Width="200px" AutoPostBack="True"
                                        OnSelectedIndexChanged="drpRegion_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </td>
                                <td class="tdRight">Labs
                                </td>
                                <td class="tdLeft">
                                    <asp:DropDownList ID="drpLabs" runat="server" Width="220px">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                        <table width="100%" class="tabBorder">
                            <tr>
                                <td class="tdRight">Period From
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtFromDt" runat="server" Width="150px" onkeypress="return false;"
                                        onPaste="return false"></asp:TextBox>
                                    <cc:CalendarExtender ID="CalExtFromDt" runat="server" TargetControlID="txtFromDt"
                                        PopupButtonID="txtFromDt" Format="dd/MM/yyyy">
                                    </cc:CalendarExtender>
                                </td>
                                <td class="tdRight">Period To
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
                                <td class="tdRight">Bill Of Entry
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="TxtBOE" runat="server" Width="150px"></asp:TextBox>
                                </td>
                                <td class="tdRight"></td>
                                <td class="tdLeft"></td>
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
                                                <td class="tdLeft" style="padding-left: 20px;">
                                                    <b>Port</b>
                                                </td>
                                                <td class="tdRight" style="text-align: left;">
                                                    <asp:Label ID="lblPort" runat="server"></asp:Label>
                                                </td>
                                                <td class="tdLeft" style="padding-left: 20px;">
                                                    <b>Laboratory</b>
                                                </td>
                                                <td class="tdRight" style="text-align: left;">
                                                    <asp:Label ID="lblLabs" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="tdLeft" style="padding-left: 20px;">
                                                    <b>Period</b>
                                                </td>
                                                <td class="tdRight" style="text-align: left;">
                                                    <asp:Label ID="lblDate" runat="server"></asp:Label>
                                                </td>
                                                <td class="tdLeft" style="padding-left: 20px;">
                                                    <b>Mode of Payment</b>
                                                </td>
                                                <td class="tdRight" style="text-align: left;">
                                                    <asp:Label ID="lblPmt" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="tdLeft" style="padding-left: 20px;">
                                                    <b>Bill Of Entry</b>
                                                </td>
                                                <td class="tdRight" style="text-align: left;">
                                                    <asp:Label ID="LblBOE" runat="server"></asp:Label>
                                                </td>
                                                <td class="tdLeft" style="padding-left: 20px;"></td>
                                                <td class="tdRight" style="text-align: left;"></td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 40%; font-weight: bold;">Report Generation Date :
                                                    <asp:Label ID="LblRptGenerateDt" runat="server"></asp:Label>
                                                </td>
                                                <td style="width: 60%; text-align: right;">
                                                    <asp:LinkButton ID="linkExportExcel" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                        Font-Bold="True" runat="server" Text="Export To Excel" OnClick="linkExportExcel_Click"></asp:LinkButton>
                                                    ||
                                                    <asp:LinkButton runat="server" ID="LinkPrint" Font-Size="X-Small" Font-Names="tahoma"
                                                        ForeColor="#3B5998" Font-Bold="True" OnClientClick="printDetails()">PRINT</asp:LinkButton></center>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                            <table width="100%" id="tabDisplay">
                                <tr>
                                    <td>
                                        <asp:DataList ID="DatalistDetials" runat="server" Width="100%" OnItemDataBound="DatalistDetials_ItemDataBound">
                                            <HeaderTemplate>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td>
                                                            <table width="100%">
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="labNm" runat="server" Font-Bold="true" Text='<%#Bind("LabName") %>'
                                                                            Width="100%" BackColor="ActiveBorder"></asp:Label>
                                                                        <asp:HiddenField ID="hdnLabId" runat="server" Value='<%#Bind("LabID") %>' />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:GridView ID="GVDetails" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                                                Width="100%" EmptyDataText="No sample tested for the given Period" EmptyDataRowStyle-HorizontalAlign="Center"
                                                                OnRowDataBound="GVDetails_RowDataBound" ShowFooter="true">
                                                                <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Sr No">
                                                                        <ItemTemplate>
                                                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                                                        <ItemStyle HorizontalAlign="Center" Width="2%" />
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
                                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Mode of Payment">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblPmtType" runat="server" Text='<%#Bind("PaymentType") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Bank Name">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblBank" runat="server" Text='<%#Bind("Bank") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                                        <FooterStyle HorizontalAlign="Right" />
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
                                                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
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
                                                                    <%--  <asp:TemplateField HeaderText="Sample Id(s)">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblSampleId" runat="server" Text='<%#Bind("SampleId") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        <asp:Label ID="LblTotalSample" runat="server"></asp:Label>
                                                                    </FooterTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>--%>
                                                                    <asp:TemplateField HeaderText="Sample  Detail(s)">
                                                                        <ItemTemplate>
                                                                            <asp:GridView ID="gridSampDtl" runat="server" CssClass="mGrid1" AutoGenerateColumns="false"
                                                                                Width="100%">
                                                                                <Columns>
                                                                                    <asp:TemplateField HeaderText="Sample Id">
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblSampleId" runat="server" Text='<%#Bind("SampleID") %>'></asp:Label>
                                                                                        </ItemTemplate>
                                                                                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                                                        <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField HeaderText="Product">
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblProduct" runat="server" Text='<%#Bind("ProductDesc") %>'></asp:Label>
                                                                                        </ItemTemplate>
                                                                                        <HeaderStyle HorizontalAlign="Center" Width="40%" />
                                                                                        <ItemStyle HorizontalAlign="Center" Width="40%" />
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField HeaderText="Sample Receipt Date [Result Date]">
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblSampDate" runat="server" Text='<%#Bind("RctptDt") %>'></asp:Label>
                                                                                        </ItemTemplate>
                                                                                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                                                        <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField HeaderText="BOE">
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="LblBOE" runat="server" Text='<%#Bind("BillofEntry") %>'></asp:Label>
                                                                                        </ItemTemplate>
                                                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField HeaderText="Result">
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblResult" runat="server" Text='<%#Bind("TestResult") %>'></asp:Label>
                                                                                        </ItemTemplate>
                                                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                                    </asp:TemplateField>
                                                                                </Columns>
                                                                            </asp:GridView>
                                                                        </ItemTemplate>
                                                                        <FooterTemplate>
                                                                            Total No of Sample(s) :
                                                                            <asp:Label ID="LblTotalSample" runat="server"></asp:Label>
                                                                        </FooterTemplate>
                                                                        <HeaderStyle HorizontalAlign="Center" Width="50%" />
                                                                        <ItemStyle HorizontalAlign="Center" Width="50%" Font-Size="11px" />
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                                            </asp:GridView>
                                                        </td>
                                                    </tr>
                                                    <%--<tr>
                                                    <td>
                                                        <table width="100%" id="TabSumDetails">
                                                            <tr>
                                                                <td>
                                                                    Number of Sample(s):<asp:Label ID="lblTotSample" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    Total Amount:
                                                                    <asp:Label ID="lblTotAmt" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>--%>
                                                </table>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label Visible='<%#bool.Parse((DatalistDetials.Items.Count==0).ToString())%>'
                                                    runat="server" Width="100%" ID="lblNoRecord" Text="No Record Found!"></asp:Label>
                                            </FooterTemplate>
                                            <FooterStyle HorizontalAlign="Center" Font-Bold="true" BackColor="ActiveCaption" />
                                        </asp:DataList>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </td>
                </tr>
            </table>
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
