<%@ Page Title="" Language="C#" MasterPageFile="~/HQMaster.master" AutoEventWireup="true" CodeFile="ConsignmentDetails.aspx.cs" Inherits="AO_ConsignmentDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <%-- <script type = "text/javascript">
        function SetContextKey() {
            $find('<%=AutoCompleteExtender1.ClientID%>').set_contextKey($get("<%=drp_Search.ClientID %>").value);
    }

 function Validate() {

            if (document.getElementById('<%=drp_Search.ClientID%>').value != "0" && document.getElementById('<%=txt_Search.ClientID%>').value == "") {
                alert('Please Enter Search Term');

                 return false;
            }

 }

</script>--%>
    <style type="text/css">
        .mGrid {
            font-family: Tahoma;
            font-weight: bold;
            font-size: x-small;
        }

        .AutoExtender {
            font-family: Verdana, Helvetica, sans-serif;
            font-size: .8em;
            font-weight: normal;
            border: solid 1px #006699;
            line-height: 20px;
            padding: 10px;
            background-color: White;
            margin-left: 10px;
            max-height: 180px;
        }

        .AutoExtenderList {
            border-bottom: dotted 1px #006699;
            cursor: pointer;
            color: Maroon;
        }

        .AutoExtenderHighlight {
            color: White;
            background-color: #006699;
            cursor: pointer;
        }

        #divwidth1 {
            width: auto !important;
            height: 180px !important;
            overflow: hidden;
        }

            #divwidth1 div {
                width: auto !important;
            }
    </style>
    <asp:ScriptManager ID="script" runat="server"></asp:ScriptManager>
    <asp:Panel runat="server" ID="panel2" Width="100%" Style="min-height: 500px;" HorizontalAlign="center">
        <%-- <div>
            <table width="100%">

                <tr><td colspan="13" style="text-align:left; color:red"> <strong>Note-</strong> Application(s) current status will only be available in this search if application(s) is processed after 22th August, 2014.</td></tr>
                <tr>
                    <td align="left">
                        <table runat="server" width="100%" cellpadding="3" cellspacing="0"
                            style="margin-top: 15px; ">
                            <tr>
                                <td style="color: #000000; text-align: center; border: 1px solid #C0C0C0;" class="mGrid"><strong>Select Application <br /> Received Date/ NOC Issued Date</strong>
                                </td>
                                <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                    <asp:DropDownList ID="ddlAppType" runat="server" Font-Bold="True"
                                        Font-Names="Trebuchet MS" Font-Size="Smaller">
                                        <asp:ListItem Text="--Select--"></asp:ListItem>
                                        <asp:ListItem Text="Received Date" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="NOC Issued Date" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td style="border: 1px solid #C0C0C0; color: #000000; border-color: #C0C0C0; text-align: center; margin-left: 2px;" class="mGrid"><strong>From Date</strong>
                                </td>
                                <td style="font-weight: bold; text-align: center; border-style: solid solid solid none; border-width: 1px; padding: 3px; border-color: #C0C0C0;">
                                    <asp:TextBox ID="txtAppReceFrmDate" runat="server" Width="80px"></asp:TextBox>
                                    <cc1:CalendarExtender
                                        runat="server" ID="CalendarExtender1"
                                        Format="dd/MM/yyyy" TargetControlID="txtAppReceFrmDate">
                                    </cc1:CalendarExtender>
                                </td>
                                <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; text-align: center; border-style: solid solid solid none; padding-left: 5px;" class="mGrid"><strong>To Date</strong>
                                </td>
                                <td style="font-weight: bold; text-align: center; border-style: solid solid solid none; border-width: 1px; margin-left: 2px; border-color: #C0C0C0;">
                                    <asp:TextBox ID="txtAppReceToDate" runat="server" Width="80px"></asp:TextBox>
                                    <cc1:CalendarExtender
                                        runat="server" ID="CalendarExtender2"
                                        Format="dd/MM/yyyy" TargetControlID="txtAppReceToDate">
                                    </cc1:CalendarExtender>
                                </td>
                                
                                <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; text-align: center; border-style: solid solid solid none; font-family: Tahoma;" class="mGrid"><strong>Port</strong>
                                </td>
                                <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;">
                                    <asp:DropDownList ID="ddlPort" runat="server" Font-Bold="True" AppendDataBoundItems="true"
                                        Font-Names="Trebuchet MS" Font-Size="Smaller" Width="100px">
                                        <asp:ListItem Text="--Select--" Value=""></asp:ListItem>

                                    </asp:DropDownList>
                                </td>
                                <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; border-style: solid solid solid none; font-family: Tahoma;" class="mGrid"><strong>Search Criteria :</strong>
                                    <asp:DropDownList BackColor="#EBEBEB" runat="server" ID="drp_Search" Font-Bold="True"
                                        Font-Names="Trebuchet MS" Font-Size="11px" Width="100px">
                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="Consignment ID" Value="CID"></asp:ListItem>
                                        <asp:ListItem Text="SampleID" Value="SID"></asp:ListItem>
                                          <asp:ListItem Text="Bill Of Entry" Value="BOE"></asp:ListItem>
                                        <asp:ListItem Text="Importer Name" Value="IMP"></asp:ListItem>
                                        <asp:ListItem Text="Source Country" Value="SRC"></asp:ListItem>
                                        <asp:ListItem Text="Product Name" Value="PRD"></asp:ListItem>
                                        <asp:ListItem Text="Product HS Code" Value="HSC"></asp:ListItem>
                                        <asp:ListItem Text="Lab Name" Value="Lab"></asp:ListItem>
                                        <asp:ListItem Text="Custom House Agent" Value="CHA"></asp:ListItem>
                                        <asp:ListItem Text="Inspector" Value="INS"></asp:ListItem>

                                    </asp:DropDownList>
                                   
                                    

                                </td>
                                <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; text-align: center; border-style: solid solid solid none; font-family: Tahoma; font-size: small;">

                                    <asp:TextBox runat="server" ID="txt_Search" onkeyup = "SetContextKey()" Font-Size="Smaller"></asp:TextBox><div id="divwidth1">
                                    <cc1:AutoCompleteExtender ServiceMethod="SearchConsignments"
    MinimumPrefixLength="1"
    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
    TargetControlID="txt_Search" UseContextKey = "true"
    ID="AutoCompleteExtender1" runat="server" FirstRowSelected = "false" CompletionListElementID="divwidth1" CompletionListCssClass="AutoExtender" CompletionListItemCssClass="AutoExtenderList"
    CompletionListHighlightedItemCssClass="AutoExtenderHighlight">
</cc1:AutoCompleteExtender>
                                </td>

                                
                                <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; text-align: center; border-style: solid solid solid none; font-family: Tahoma;" class="mGrid"> Status</td>
                                <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; text-align: center; border-style: solid solid solid none; font-family: Tahoma;" class="mGrid" >
                                     <asp:DropDownList BackColor="#EBEBEB" runat="server" ID="ddlStatus" Font-Bold="True" AppendDataBoundItems="true"
                                        Font-Names="Trebuchet MS" Font-Size="11px" Width="120px">
                                        <asp:ListItem Text="--Select--" Value="" ></asp:ListItem>
                                        

                                    </asp:DropDownList></td>
                            </tr>



                           
                             <tr>
                                <td colspan="13" style="color:red; text-align:center">
                                  &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td colspan="13" align="center" style="font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                          OnClick="btnSearch_Click" OnClientClick="return Validate()" /> <span style="float:right; margin-right:10px;"> <asp:LinkButton ID="linkExportExcel" Font-Size="Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                        Font-Bold="True" runat="server" Text="Export To Excel" OnClick="linkExportExcel_Click" Visible="false"></asp:LinkButton></span>
                                     <%--<asp:LinkButton ID="btnExport" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                        Font-Bold="True" runat="server" Text="Export To Excel" OnClick="btnExport_Click"></asp:LinkButton>--%>

        <%--</td>
                            </tr>
                             <tr>
                                <td colspan="13" style="color:red; text-align:center">
                                   <asp:Label ID="lblResult"  runat="server" Text="" Visible="false"></asp:Label>
                                </td>
                            </tr>

                        </table>
                    </td>
                </tr>
            </table>
        </div>--%>
        <div style="color: red; text-align: center">
            <asp:Label ID="lblResult" runat="server"></asp:Label>
        </div>
        <br /><div style="color: red; text-align: center">
            <asp:Label ID="LblPendingstatus" runat="server"></asp:Label>
        </div>
        <asp:GridView CssClass="mGrid2" EmptyDataText="No data available in the given search criteria...!"
            runat="server" ID="grd_AllNew" Width="100%"
            OnRowDataBound="grd_AllNew_RowDataBound" AutoGenerateColumns="False">
            <EmptyDataRowStyle HorizontalAlign="Center" />
            <Columns>
                <asp:TemplateField HeaderText="Sr. No">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="2%" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Consignment ID">
                    <ItemTemplate>


                        <%--<asp:LinkButton ID="lnk_View" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                Font-Bold="true" ForeColor="#3B5998" Font-Underline="true"  Text='<%# Eval("C") %>' OnClick="lnk_View_Click"   OnClientClick="aspnetForm.target ='_blank';"></asp:LinkButton>--%>
                        <asp:HyperLink ID="HyperLink" runat="server" NavigateUrl='<%# Eval("C", "ApplicationDetails.aspx?Id={0}") %>'
                            Text='<%# Eval("con") %>' Target="_blank" Font-Underline="true" />
                        <asp:HiddenField ID="hdncon" runat="server" Value='<%# Bind("C") %>' />
                    </ItemTemplate>

                </asp:TemplateField>
                <%-- <asp:TemplateField HeaderText="Date of Application submission">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblCreatedOn" Text='<%#Bind("CreatedOn") %>'></asp:Label>

                    </ItemTemplate>

                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="CHA">
                    <ItemTemplate>
                        &nbsp;
                                                    <asp:Label ID="lblAPLCNT" runat="server" Text='<%# Bind("APLCNT") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Exporting Country">
                    <ItemTemplate>
                        &nbsp;
                                                    <asp:Label ID="lblCountry_Name" runat="server" Text='<%# Bind("Country_Name") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Port">
                    <ItemTemplate>
                        &nbsp;
                                                    <asp:Label ID="lblport_name" runat="server" Text='<%# Bind("port_name") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                </asp:TemplateField>





                <asp:TemplateField HeaderText="Product Details">
                    <ItemTemplate>
                        <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false">
                            <Columns>
                                <asp:TemplateField HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                    HeaderText="Importer">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Importer" runat="server" Text='<%# Bind("IMP") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="BOE">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblBOE" runat="server" Text='<%# Bind("BOE") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Product">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblPRD" runat="server" Text='<%# Bind("PRD") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Quantity">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblqty" runat="server" Text='<%# Bind("qty") %>'></asp:Label>
                                    </ItemTemplate>

                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Invoice Value(INR)">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblInvoiceValue" runat="server" Text='<%# Bind("InvoiceValue") %>'></asp:Label>
                                    </ItemTemplate>

                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="SampleID">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblHSCode" runat="server" Text='<%# Bind("SampleID") %>'></asp:Label>
                                    </ItemTemplate>

                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <%--<asp:TemplateField HeaderText="CHA">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblAPLCNT" runat="server" Text='<%# Bind("APLCNT") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="COO">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblCountry_Name" runat="server" Text='<%# Bind("Country_Name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Lab Name">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblLabName" runat="server" Text='<%# Bind("LabName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Inspector">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblInspOfficerName" runat="server" Text='<%# Bind("InspOfficerName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                </asp:TemplateField>
                                <%-- <asp:TemplateField HeaderText="NOC/NCC status">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblnocStatus" runat="server" Text='<%# Bind("nocStatus") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                </asp:TemplateField>--%>

                                <asp:TemplateField HeaderText="Date of NOC/NCC Issued">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblNOCDate" runat="server" Text='<%# Bind("NOCDate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                </asp:TemplateField>
                                <%-- <asp:TemplateField HeaderText="Port">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblport_name" runat="server" Text='<%# Bind("port_name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                </asp:TemplateField>--%>

                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        &nbsp;
                                                    <asp:Label ID="lblConsignment_Status" runat="server" Text='<%# Bind("Consignment_Status") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                </asp:TemplateField>
                            </Columns>
                            <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        </asp:GridView>
                    </ItemTemplate>

                </asp:TemplateField>

            </Columns>



        </asp:GridView>
    </asp:Panel>

</asp:Content>

