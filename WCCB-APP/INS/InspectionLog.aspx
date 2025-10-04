<%@ Page  Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="InspectionLog.aspx.cs" Inherits="InspectionOfficer_InspectionLog" Title ="WCCB IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script type="text/javascript" language="JavaScript">
        function printPageContent(printContainer) {
            var DocumentContainer = document.getElementById("ctl00_ContentMainINSIDE_tbl");
            var WindowObject = window.open('', "PrintWindow", "width=1000,height=1200,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);

            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }
    </script>

    <%-- <table width="100%">
        <tr>
            <td style="width: 100%; font-family: Tahoma; font-weight: bold;" align="right">
                <a href="#" onclick="printPageContent()">Print</a>
            </td>
        </tr>
    </table>--%>
    <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px; width: 100%">
        <legend style="margin: 0;">Visual Inspection Log</legend>
        <table align="center" width="100%">
            <tr>
                <td style="width: 70%; font-family: Tahoma; font-weight: bold;" align="right">
                </td>
            </tr>
            <tr>
                <td style="width: 30%; font-family: Tahoma; font-weight: bold; color: #3B5998;" align="right">
                    <a href="#" onclick="printPageContent(ctl00_ContentMainINSIDE_tbl)" style="color: #3B5998;
                        font-weight: bold">Print Log Sheet</a>
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnl1" Width="100%" ScrollBars="Horizontal" runat="server">
            <div id="tbl" runat="server" style="width: 100%">
                <table width="100%">
                    <tr style="font-family: tahoma; font-weight: bold; color: #3B5998;">
                        <td align="left" style="width: 35%;">
                            Name Of Inspecting Officer :&nbsp;<asp:Label runat="server" ID="lbl_Name"></asp:Label>&nbsp;&nbsp;&nbsp;
                        </td>
                        <td align="left" style="width: 65%;">
                            Date :&nbsp;<asp:Label runat="server" ID="lbl_Date"></asp:Label>
                        </td>
                    </tr>
                </table>
                <table id="tblmain" runat="server" width="100%" align="center">
                    <tr>
                        <td align="center" style="width: 100%">
                            <asp:DataList runat="server" ID="dtl_InsLog" OnItemDataBound="dtl_InsLog_ItemDataBound"
                                Width="100%">
                                <HeaderTemplate>
                                    <table width="100%" cellpadding="0" cellspacing="0" style="border-style: solid; border-width: 1px;
                                        margin: 0;">
                                        <tr style="margin: 0; padding: 0;">
                                            <td align="center" style="border-style: solid solid solid solid; width: 3%; font-family: Tahoma;
                                                font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                                font-weight: bold;">
                                                Sr No
                                            </td>
                                             <td align="center" style="border-style: solid solid solid none; width: 3%; font-family: Tahoma;
                                                font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                                font-weight: bold">
                                                Application ID
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 3%; font-family: Tahoma;
                                                font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                                font-weight: bold">
                                                Sample ID
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                                font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                                font-weight: bold">
                                                Applicant Name
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                                font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                                font-weight: bold">
                                                IGM
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                                font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                                font-weight: bold">
                                                BOE No
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 7%; font-family: Tahoma;
                                                font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                                font-weight: bold">
                                                BOE Date
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 7%; font-family: Tahoma;
                                                font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                                font-weight: bold">
                                                CFS Location
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                                font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                                font-weight: bold">
                                                Container IDs
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                                font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                                font-weight: bold">
                                                Product
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                                font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                                font-weight: bold">
                                                Exporting Country
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                                font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                                font-weight: bold">
                                                Country Of Origin
                                            </td>

                                            <td align="center" style="border-style: solid none solid none; width: 5%; font-family: Tahoma;
                                                font-size: smaller; border-width: 1px; background-color: #cccccc; border-color: #000000;
                                                font-weight: bold">
                                                Payment Type
                                            </td>
                                            <td style="border-style: solid; border-width: 1px; width: 39%; border-color: #000000">
                                                <table width="100%" bgcolor="#CCCCCC" cellpadding="0" cellspacing="0">
                                                    <tr>
                                                        <td align="center" colspan="5" style="font-weight: bold; font-family: Tahoma; font-size: smaller;">
                                                            Visual Inspection
                                                        </td>
                                                    </tr>
                                                    <tr style="border-top-style: solid; border-width: 1px; font-family: Tahoma; border-color: #000000">
                                                        <td align="center" style="border-top-width: 1px; font-size: smaller; border-top-style: solid;
                                                            border-top-color: #000000; border-right-width: 1px; border-right-style: solid;
                                                            border-right-color: #000000; font-weight: bold">
                                                            Special
                                                            <br />
                                                            Conditions
                                                        </td>
                                                        <td align="center" style="border-top-width: 1px; font-family: Tahoma; font-size: smaller;
                                                            border-top-style: solid; border-top-color: #000000; border-right-width: 1px;
                                                            border-right-style: solid; border-right-color: #000000; font-weight: bold">
                                                            Damages
                                                        </td>
                                                        <td align="center" style="border-top-width: 1px; font-family: Tahoma; font-size: smaller;
                                                            border-top-style: solid; border-top-color: #000000; border-right-width: 1px;
                                                            border-right-style: solid; border-right-color: #000000; font-weight: bold">
                                                            Labelling
                                                        </td>
                                                        <td align="center" style="border-top-width: 1px; font-family: Tahoma; font-size: smaller;
                                                            border-top-style: solid; border-top-color: #000000; border-right-width: 1px;
                                                            border-right-style: solid; border-right-color: #000000; font-weight: bold">
                                                            Physical
                                                            <br />
                                                            Conditions
                                                        </td>
                                                        <td align="center" style="border-top-width: 1px; font-family: Tahoma; font-size: smaller;
                                                            border-top-style: solid; border-top-color: #000000; font-weight: bold">
                                                            Packing
                                                            <br />
                                                            Type
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                                font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                                font-weight: bold">
                                                Name of Lab
                                            </td>
                                            <td align="center" style="border-style: solid solid solid none; width: 5%; font-family: Tahoma;
                                                font-size: smaller; background-color: #cccccc; border-width: 1px; border-color: #000000;
                                                font-weight: bold">
                                                Remarks
                                            </td>
                                        </tr>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr style="margin: 0; padding: 0;">
                                        <td style="border-style: solid; margin: 0; width: 3%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="lblSlNo" runat="server" Text='<%# Container.ItemIndex + 1 %>'></asp:Label>
                                        </td>
                                         <td style="border-style: solid solid solid none; width: 3%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="lblConsID" Text='<%#Bind("CID")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 3%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="lblSamID" Text='<%#Bind("SAM")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 5%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="Label1" Text='<%#Bind("CHA")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 5%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="Label2" Text='<%#Bind("IGM")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 7%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="Label3" Text='<%#Bind("BOE")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 7%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="Label4" Text='<%#Bind("BOED")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 5%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="Label5" Text='<%#Bind("CFS")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 5%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="Label6" Text='<%#Bind("CONT")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 5%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="Label7" Text='<%#Bind("ITEM")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 5%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="Label8" Text='<%#Bind("COO")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 5%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="Label10" Text='<%#Bind("COPM")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 5%; border-width: 1px; border-color: #000000">
                                            <asp:Label ID="Label9" Text='<%#Bind("PType")%>' runat="server"></asp:Label>
                                        </td>
                                        <td style="width: 30%">
                                            <table width="100%" cellpadding="0" cellspacing="0" style="height: 100px; margin: 0;">
                                                <tr>
                                                    <td style="border-style: solid solid solid none; border-width: 1px; width: 20%; border-color: #000000">
                                                        &nbsp;
                                                    </td>
                                                    <td style="border-style: solid solid solid none; border-width: 1px; width: 20%; border-color: #000000">
                                                        &nbsp;
                                                    </td>
                                                    <td style="border-style: solid solid solid none; border-width: 1px; width: 20%; border-color: #000000">
                                                        &nbsp;
                                                    </td>
                                                    <td style="border-style: solid solid solid none; border-width: 1px; width: 20%; border-color: #000000">
                                                        &nbsp;
                                                    </td>
                                                    <td style="border-style: solid solid solid none; border-width: 1px; width: 20%; border-color: #000000">
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 5%; border-width: 1px; border-color: #000000">
                                            &nbsp;
                                        </td>
                                        <td style="border-style: solid solid solid none; width: 5%; border-width: 1px; border-color: #000000">
                                            &nbsp;
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </table>
                                </FooterTemplate>
                            </asp:DataList>
                        </td>
                    </tr>
                </table>
                <table align="center" id="tblmsg" visible="false" runat="server" border="1">
                    <tr>
                        <td align="center">
                            No record avaible at this time.
                        </td>
                    </tr>
                </table>
            </div>
        </asp:Panel>
    </fieldset>
</asp:Content>
