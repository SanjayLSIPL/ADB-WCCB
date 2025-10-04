<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="SampleDetails.aspx.cs" Inherits="INS_SampleDetails" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <link href="../CSS/PrintReceipt.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" language="JavaScript">
        function printPageContent(printContainer) {
            var DocumentContainer = document.getElementById("ctl00_ContentMainINSIDE_printArea");
            var WindowObject = window.open('', "PrintWindow", "width=1000,height=1000,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);
            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }

        function printSeal() {
            var DocumentContainer1 = document.getElementById("divSlip");
            var WindowObject1 = window.open('', "PrintWindow", "width=1000,height=1200,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject1.document.writeln(DocumentContainer1.innerHTML);
            WindowObject1.document.close(); WindowObject1.focus();
            WindowObject1.print(); WindowObject1.close();
        }
    </script>

    <div style="width: 100%;">
        <br />
        <center>
            <asp:LinkButton runat="server" ID="lnk_Print" Font-Size="X-Small" Font-Names="tahoma"
                ForeColor="#3B5998" Font-Bold="True" OnClientClick="printPageContent()">Print Sample IDs</asp:LinkButton>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
             <asp:LinkButton runat="server" ID="lnkUpdate" Font-Size="X-Small" Font-Names="tahoma"
                ForeColor="#3B5998" Font-Bold="True" OnClick="lnkUpdate_Click">Update Manufacturing/Expiry Date on Sample Slips</asp:LinkButton></center>
    </div>
    <div runat="server" id="printArea" style="margin: 0; padding-top: 15px;">
        <fieldset>
            <legend>CHA Representative Details</legend>
            <asp:GridView ID="GVCHARepresentative" runat="server" Width="100%" AutoGenerateColumns="False"
                CssClass="mGrid1">
                <Columns>
                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                        HeaderText="Name" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:Label ID="lblName" Text='<%#Eval("Name") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                        HeaderText="Designation" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:Label ID="lblRepDesignamtion" Text='<%#Eval("Designation") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                        HeaderText="Address" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:Label ID="lblAddress" Text='<%#Eval("Address") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                        HeaderText="Mobile No." ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:Label ID="lblRepMobile" Text='<%#Eval("ContactNos") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                        HeaderText="Photo ID Proof" ItemStyle-Width="200" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:HyperLink ID="hypView" Target="_blank" NavigateUrl='<%#Eval("RepID")%>' runat="server"
                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True">View Photo ID Proof</asp:HyperLink>
                            <asp:HiddenField ID="idProof" Value='<%#Eval("RepID")%>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </fieldset>
        <fieldset runat="server" id="fsScrRmrk">
            <legend>Scrutiny Remark</legend>
               <asp:GridView ID="grdAORmrk" runat="server" Width="100%" AutoGenerateColumns="False"
                CssClass="mGrid1">
                  <Columns><asp:BoundField DataField="AORemarkDate"  HeaderText="Date" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20%"/>
                    <asp:BoundField DataField="AORemark" HeaderText="Remark" ItemStyle-HorizontalAlign="Center"/>
                    </Columns></asp:GridView>
           
            </fieldset>
        <fieldset runat="server" id="sfsf" style="padding-top: 2px; padding-bottom: 2px;
            padding-left: 2px; padding-right: 2px;">
            <legend style="margin: 0;">Sample IDs </legend>
            <asp:DataList ID="dtl_SampleSlipFormat" runat="server" OnItemDataBound="dtl_SampleSlipFormat_ItemDataBound" Width="100%">
                <ItemTemplate>
                    <%-- <br />--%>
                    <table cellpadding="0" cellspacing="0" class="PrintReceipt" width="100%">
                        <tr>
                            <td style="width: 46%;">
                                <table align="center" cellpadding="0" cellspacing="0" style="border: solid 1px  #000000;" width="90%">
                                    <tr>
                                        <td align="center" colspan="4" style="border-bottom-style: solid; border-right-style:solid; border-width: 1px">
                                            <asp:Image ID="SealHead0" runat="server" ImageAlign="Middle" ImageUrl="~/Images/sealHead.gif" Width="100%" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" class="PrintReceipt" colspan="2" style="border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000; padding-left: 2px;">----Laboratory Sample---- </td>
                                        <td class="PrintReceipt" colspan="2" style="border-style: none solid solid none; border-width: 1px; vertical-align: middle;
                                            border-color: #000000; padding-left: 2px;">&nbsp;
                                            <asp:HiddenField ID="hdnSam" runat="server" Value='<%#Bind("SAM")%>' />
                                            <asp:Image ID="img" runat="server" ImageUrl="~/Icons/rad.png" Visible="false" />
                                            <asp:Label ID="lbl" runat="server" Text="CAUTION - RADIATION HAZARD" Visible="false"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">Priority </td>
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%;">&nbsp; </td>
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">Group Item Y/N </td>
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%;">&nbsp;
                                            <asp:Label ID="lbl_Group" runat="server" Text='<%#Bind("GP")%>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            padding-left: 2px;">Sample ID<br />(Sampling Date) </td>
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;">
                                            <asp:Label ID="lbl_Code" runat="server" Text='<%#Bind("SAM")%>'></asp:Label>
                                            <br />(<asp:Label ID="lbldate" runat="server" Text='<%#Bind("SampleDate")%>'></asp:Label>
                                            ) </td>
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Shelf Life(in %) </td>
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;">
                                            <asp:Label ID="Label11" runat="server" Text='<%#Bind("Shelflife")%>'></asp:Label>
                                            &nbsp; </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Name Of The Product </td>
                                        <td class="PrintReceipt" colspan="3" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;">&nbsp;
                                            <asp:Label ID="lbl_Products" runat="server" Text='<%#Bind("PRD")%>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Container ID </td>
                                        <td class="PrintReceipt" colspan="3" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;word-break:break-all;word-wrap:break-word;">&nbsp;
                                            <asp:Label ID="Label1" runat="server" Text='<%#Bind("CNTID")%>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Manufacturing date </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;">&nbsp;<asp:Label ID="Label13" runat="server" Text='<%#Bind("Manfdate")%>'></asp:Label>
                                        </td>
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Expiry Date </td>
                                        <td style="border-style: none none solid none; border-width: 1px; border-color: #000000;">&nbsp;<asp:Label ID="Label15" runat="server" Text='<%#Bind("BBDate")%>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Country Of Origin </td>
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;">&nbsp;
                                            <asp:Label ID="Label5" runat="server" Text='<%#Bind("COU")%>'></asp:Label>
                                        </td>
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Net Weight </td>
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">&nbsp; </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid  none; border-width: 1px;
                                            border-color: #000000;">CFS Location </td>
                                        <td class="PrintReceipt" colspan="3" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">&nbsp;<asp:Label ID="Label7" runat="server" Text='<%#Bind("CFS")%>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">For CHA/Importer </td>
                                        <td class="PrintReceipt" style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">&nbsp; </td>
                                        <td class="PrintReceipt" style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">For Inspecting Officer </td>
                                        <td class="PrintReceipt" style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">&nbsp; </td>
                                    </tr>
                                </table>
                            </td>
                            <td style="width: 5%;"></td>
                            <td style="width: 46%;">
                                <table align="center" border="0" cellpadding="0" cellspacing="0" style="border: 1px solid #000000;" width="90%">
                                    <tr>
                                        <td align="center" colspan="4" style="border-bottom-style: solid; border-width: 1px">
                                            <asp:Image ID="Image1" runat="server" ImageAlign="Middle" ImageUrl="~/Images/sealHead.gif" Width="100%" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" class="PrintReceipt" colspan="2" style="border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000; padding-left: 2px;">Counter Sample For ConsignmentID ::
                                            <asp:Label ID="Label9" runat="server" Text='<%#Bind("CID")%>'></asp:Label>
                                        </td>
                                        <td class="PrintReceipt" colspan="2" style="border-style: none solid solid none; border-width: 1px; vertical-align: middle;
                                            border-color: #000000; padding-left: 2px;">&nbsp;
                                            <asp:HiddenField ID="hdnSam1" runat="server" Value='<%#Bind("SAM")%>' />
                                            <asp:Image ID="img1" runat="server" ImageUrl="~/Icons/rad.png" Visible="false" />
                                            <asp:Label ID="lbl1" runat="server" Text="CAUTION - RADIATION HAZARD" Visible="false"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr class="PrintReceipt" style="height: 25px;">
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">Priority </td>
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%;">&nbsp; </td>
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">Group Item Y/N </td>
                                        <td style="border-style: none none solid none; border-width: 1px; border-color: #000000;
                                            width: 25%;">&nbsp;<asp:Label ID="lbl_Group1" runat="server" Text='<%#Bind("GP")%>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;
                                            padding-left: 2px;">Sample ID<br />(Sampling Date) </td>
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;">
                                            <asp:Label ID="Label2" runat="server" Text='<%#Bind("SAM")%>'></asp:Label>
                                             <br />(<asp:Label ID="Label10" runat="server" Text='<%#Bind("SampleDate")%>'></asp:Label>
                                            ) </td>
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Shelf Life (in %) </td>
                                        <td style="border-style: none none solid none; border-width: 1px; border-color: #000000;">&nbsp;<asp:Label ID="Label12" runat="server" Text='<%#Bind("Shelflife")%>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Name Of The Product </td>
                                        <td class="PrintReceipt" colspan="3" style="border-style: none none solid none; border-width: 1px; border-color: #000000;">&nbsp;
                                            <asp:Label ID="Label3" runat="server" Text='<%#Bind("PRD")%>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Container ID </td>
                                        <td class="PrintReceipt" colspan="3" style="border-style: none none solid none; border-width: 1px; border-color: #000000;word-break:break-all;word-wrap:break-word;">&nbsp;
                                            <asp:Label ID="Label4" runat="server" Text='<%#Bind("CNTID")%>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Manufacturing date </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #000000;">&nbsp;<asp:Label ID="Label14" runat="server" Text='<%#Bind("Manfdate")%>'></asp:Label>
                                        </td>
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Expiry Date </td>
                                        <td style="border-style: none none solid none; border-width: 1px; border-color: #000000;">&nbsp;<asp:Label ID="Label16" runat="server" Text='<%#Bind("BBDate")%>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Country Of Origin </td>
                                        <td class="PrintReceipt" style="border-style: none solid solid none; border-width: 1px; border-color: #000000;">&nbsp;<asp:Label ID="Label6" runat="server" Text='<%#Bind("COU")%>'></asp:Label>
                                        </td>
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid none; border-width: 1px;
                                            border-color: #000000;">Net Weight </td>
                                        <td style="padding-left: 2px; border-style: none none solid none; border-width: 1px;
                                            border-color: #000000;">&nbsp; </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="padding-left: 2px; border-style: none solid solid  none; border-width: 1px;
                                            border-color: #000000;">CFS Location </td>
                                        <td class="PrintReceipt" colspan="3" style="padding-left: 2px; border-style: none none solid none; border-width: 1px;
                                            border-color: #000000;">&nbsp;<asp:Label ID="Label8" runat="server" Text='<%#Bind("CFS")%>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="height: 25px;">
                                        <td class="PrintReceipt" style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">For CHA/Importer </td>
                                        <td style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">&nbsp; </td>
                                        <td class="PrintReceipt" style="border-style: none solid none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">For Inspecting Officer </td>
                                        <td style="border-style: none none none none; border-width: 1px; border-color: #000000;
                                            width: 25%; padding-left: 2px;">&nbsp; </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                        </tr>
                    </table>
                    <div id="divSmpl" runat="server">
                    </div>
                    <%--<asp:Label ID="ltl" runat="server"></asp:Label> --%>
                </ItemTemplate>
            </asp:DataList>
        </fieldset>
    </div>
    <div>
        <center>
            <asp:LinkButton runat="server" ID="LinkPrintSeal" Font-Size="X-Small" Font-Names="tahoma"
                ForeColor="#3B5998" Font-Bold="True" OnClientClick="printSeal()">Print Break Open Slip</asp:LinkButton></center>
        <br />
    </div>
    <fieldset runat="server" id="fieldsetSeal" style="padding-top: 2px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Break Open Seal</legend>
        <div align="center" class="PrintReceipt" id="divSlip" style="width: 100%; height: 300px;">
            <table align="center" width="400px" class="PrintReceipt" cellpadding="0" cellspacing="0"
                style="border: 1px solid #000000; height: 200px; font-size: x-small; font-weight: bold;">
                <tr>
                    <td align="center" colspan="3" style="border-bottom-style: solid; border-width: 1px">
                        <asp:Image runat="server" ID="SealHead" ImageAlign="Middle" ImageUrl="~/Images/sealHead.gif" />
                    </td>
                </tr>
                <tr>
                    <td align="left" style="border-style: none solid none none; vertical-align: top;
                        border-width: 1px; border-color: inherit; width: 100px; height: 100px;">
                        <p>
                            This package was opened and a sample taken by the authorised officer of FSSAI, to
                            have the same analyzed by a notified laboratory.
                            <br />
                            <br />
                            Authorized Officer Seal
                        </p>
                    </td>
                    <td align="left" style="width: 200px; border-style: none solid none none; vertical-align: top;
                        border-width: 1px; border-color: inherit;">
                        <table cellpadding="0" cellspacing="0" width="100%;">
                            <tr>
                                <td align="left" style="height: 25px;">
                                    &nbsp;Location:_______________________________
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="height: 25px;">
                                    &nbsp;Consignment ID:_____________________________
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 25px;">
                                    &nbsp;Signature:_________________________________
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="height: 25px;">
                                    &nbsp;Name Of Officer:____________________________
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="height: 25px;">
                                    &nbsp;Date:_____________Time :___________________
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td align="left" style="width: 100px; vertical-align: top;">
                        This package has been re-sealed in my presence
                        <br />
                        <br />
                        <br />
                        <br />
                        <br />
                        <br />
                        <br />
                        <br />
                        <br />
                        <br />
                        <br />
                        <br />
                        Name & Signature of Authorized Representative of CHA/Importer
                    </td>
                </tr>
            </table>
        </div>
    </fieldset>
    <table align="center" width="100%">
        <tr>
            <td align="center" style="width: 100%; height: 25px;">
                <asp:LinkButton runat="server" ID="lnk_ReturnBack" Text="Return Back" Font-Size="X-Small"
                    Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_ReturnBack_Click"></asp:LinkButton>
            </td>
        </tr>
    </table>
</asp:Content>
