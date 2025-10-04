<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="PrintSampleID.aspx.cs" Inherits="AO_PrintSampleID" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <script type="text/javascript" language="JavaScript">
        function printPageContent(printContainer) {
            var DocumentContainer = document.getElementById("ctl00_ContentMainINSIDE_printArea");
            var WindowObject = window.open('', "PrintWindow", "width=1000,height=1200,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);

            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }
    </script>    

    <fieldset runat="server" id="sfsf" style="padding-top: 2px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Sample IDs</legend>
        <table width="100%">
        <tr>
        <td>
        
        </td>
        </tr>
        </table>
        <div style="width: 100%;">
            <center>
                <asp:LinkButton runat="server" ID="lnk_Print" Font-Bold="True" Font-Names="Tahoma"
                    OnClientClick="printPageContent()" Font-Size="Smaller">Print Sample IDs</asp:LinkButton></center>
        </div>
        <div runat="server" id="printArea" style="margin: 0; padding: 0;">
        <link href="../CSS/PrintReceipt.css" rel="stylesheet" type="text/css" />
            <asp:DataList runat="server" ID="dtl_SampleSlipFormat" Width="100%" OnItemDataBound="dtl_SampleSlipFormat_ItemDataBound">
                <ItemTemplate>
                    <br />
                    <table width="100%" cellpadding="0" cellspacing="0" class="PrintReceipt">
                        <tr>
                            <td style="width: 50%;">
                                <table width="90%" align="center" border="0" cellpadding="0" cellspacing="0" style="border: 1px solid #000000;">
                                    <tr>
                                        <td align="center" colspan="2" style="border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000; padding-left: 2px;" class="PrintReceipt">
                                            ----Laboratory Sample----
                                        </td>
                                        <td colspan="2" style="border-style: none solid solid none; border-width: 1px; vertical-align: middle;
                                            border-color: #000000; padding-left: 2px;" class="PrintReceipt">
                                            &nbsp;
                                            <asp:HiddenField runat="server" ID="hdnSam" Value='<%#Bind("SAM")%>' />
                                            <asp:Image runat="server" ID="img" Visible="false" ImageUrl="~/Icons/rad.png" />
                                            <asp:Label runat="server" ID="lbl" Visible="false" Text="CAUTION - RADIATION HAZARD"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;" class="PrintReceipt">
                                            Priority
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%;" class="PrintReceipt">
                                            &nbsp;
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;" class="PrintReceipt">
                                            Group Item Y/N
                                        </td>
                                        <td style="border-style: none none solid none; border-width: 1px; border-color: #000000;
                                            width: 25%;" class="PrintReceipt">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            padding-left: 2px;" class="PrintReceipt">
                                            Sample ID
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;" class="PrintReceipt">
                                            <asp:Label Text='<%#Bind("SAM")%>' runat="server" ID="lbl_Code"></asp:Label>
                                        </td>
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Shelf Life
                                        </td>
                                        <td style="border-style: none none solid none; border-width: 1px; border-color: #000000;" class="PrintReceipt">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Name Of The Product
                                        </td>
                                        <td colspan="3" style="border-style: none none solid none; border-width: 1px; border-color: #000000;" class="PrintReceipt">
                                            &nbsp;
                                            <asp:Label Text='<%#Bind("PRD")%>' runat="server" ID="lbl_Products"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Container ID
                                        </td>
                                        <td colspan="3" style="border-style: none none solid none; border-width: 1px; border-color: #000000;" class="PrintReceipt">
                                            &nbsp;
                                            <asp:Label Text='<%#Bind("CNTID")%>' runat="server" ID="Label1"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Manufacturing date
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;" class="PrintReceipt">
                                            &nbsp;
                                        </td>
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Expiry Date
                                        </td>
                                        <td style="border-style: none none solid none; border-width: 1px; border-color: #000000;" class="PrintReceipt">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Country Of Origin
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;" class="PrintReceipt">
                                            &nbsp;
                                            <asp:Label Text='<%#Bind("COU")%>' runat="server" ID="Label5"></asp:Label>
                                        </td>
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Net Weight
                                        </td>
                                        <td style="padding-left: 2px; border-style: none none solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="padding-left: 2px; border-style: none solid solid  none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            CFS Location
                                        </td>
                                        <td colspan="3" style="padding-left: 2px; border-style: none none solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            &nbsp;<asp:Label Text='<%#Bind("CFS")%>' runat="server" ID="Label7"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;" >
                                        <td style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;" class="PrintReceipt">
                                            For CHA
                                        </td>
                                        <td style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;" class="PrintReceipt">
                                            &nbsp;
                                        </td>
                                        <td style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;" class="PrintReceipt">
                                            For Inspecting Officer
                                        </td>
                                        <td style="border-style: none none none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;" class="PrintReceipt">
                                            &nbsp;
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td style="width: 50%;">
                                <table width="90%" align="center" border="0" cellpadding="0" cellspacing="0" style="border: 1px solid #000000;">
                                    <tr>
                                        <td align="center" colspan="2" style="border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000; padding-left: 2px;" class="PrintReceipt">
                                            Counter Sample For ConsignmentID ::
                                            <asp:Label Text='<%#Bind("CID")%>' runat="server" ID="Label9"></asp:Label>
                                        </td>
                                        <td colspan="2" style="border-style: none solid solid none; border-width: 1px; vertical-align: middle;
                                            border-color: #000000; padding-left: 2px;" class="PrintReceipt">
                                            &nbsp;
                                            <asp:HiddenField runat="server" ID="hdnSam1" Value='<%#Bind("SAM")%>' />
                                            <asp:Image runat="server" ID="img1" Visible="false" ImageUrl="~/Icons/rad.png" />
                                            <asp:Label runat="server" ID="lbl1" Visible="false" Text="CAUTION - RADIATION HAZARD"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;" class="PrintReceipt">
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">
                                            Priority
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%;" class="PrintReceipt">
                                            &nbsp;
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;" class="PrintReceipt">
                                            Group Item Y/N
                                        </td>
                                        <td style="border-style: none none solid none; border-width: 1px; border-color: #000000;
                                            width: 25%;">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            padding-left: 2px;" class="PrintReceipt">
                                            Sample ID
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;" class="PrintReceipt">
                                            <asp:Label Text='<%#Bind("SAM")%>' runat="server" ID="Label2"></asp:Label>
                                        </td>
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Shelf Life
                                        </td>
                                        <td style="border-style: none none solid none; border-width: 1px; border-color: #000000;">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;" >
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Name Of The Product
                                        </td>
                                        <td colspan="3" style="border-style: none none solid none; border-width: 1px; border-color: #000000;" class="PrintReceipt">
                                            &nbsp;
                                            <asp:Label Text='<%#Bind("PRD")%>' runat="server" ID="Label3"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Container ID
                                        </td>
                                        <td colspan="3" style="border-style: none none solid none; border-width: 1px; border-color: #000000;" class="PrintReceipt">
                                            &nbsp;
                                            <asp:Label Text='<%#Bind("CNTID")%>' runat="server" ID="Label4"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Manufacturing date
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;">
                                            &nbsp;
                                        </td>
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Expiry Date
                                        </td>
                                        <td style="border-style: none none solid none; border-width: 1px; border-color: #000000;">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Country Of Origin
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;" class="PrintReceipt">
                                            &nbsp;<asp:Label Text='<%#Bind("COU")%>' runat="server" ID="Label6"></asp:Label>
                                        </td>
                                        <td style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            Net Weight
                                        </td>
                                        <td style="padding-left: 2px; border-style: none none solid none; border-width: 1px;
                                            border-color: #000000;">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="padding-left: 2px; border-style: none solid solid  none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            CFS Location
                                        </td>
                                        <td colspan="3" style="padding-left: 2px; border-style: none none solid none; border-width: 1px;
                                            border-color: #000000;" class="PrintReceipt">
                                            &nbsp;<asp:Label Text='<%#Bind("CFS")%>' runat="server" ID="Label8"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;" class="PrintReceipt">
                                            For CHA
                                        </td>
                                        <td style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">
                                            &nbsp;
                                        </td>
                                        <td style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;" class="PrintReceipt">
                                            For Inspecting Officer
                                        </td>
                                        <td style="border-style: none none none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">
                                            &nbsp;
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </ItemTemplate>
            </asp:DataList>
        </div>
    </fieldset>
</asp:Content>
