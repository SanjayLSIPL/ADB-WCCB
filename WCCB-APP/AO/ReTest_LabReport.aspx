<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="ReTest_LabReport.aspx.cs" Inherits="AO_ReTest_LabReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">

     <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Commodity Importer Detail(s)</legend>
                    <table width="100%" class="imagetable">
                        <tr>
                            <td style="width: 25%; font-weight: bold">
                                Vessel Name
                            </td>
                            <td style="width: 25%;">
                                <asp:Label runat="server" ID="lbl_VesselName"></asp:Label>
                            </td>
                            <td style="width: 25%; font-weight: bold">
                                CHA Name
                            </td>
                            <td style="width: 25%;">
                                <asp:Label runat="server" ID="lbl_ChaName"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 25%; font-weight: bold">
                                Importer IE Code
                            </td>
                            <td style="width: 25%;">
                                <asp:Label runat="server" ID="lbl_IECode"></asp:Label>
                            </td>
                            <td style="width: 25%; font-weight: bold">
                                Importer Name
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lbl_ImporterName"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 25%; font-weight: bold">
                                Application Number
                            </td>
                            <td style="width: 25%;">
                                <asp:Label runat="server" ID="lbl_AppNo"></asp:Label>
                            </td>
                            <td style="width: 25%; font-weight: bold">
                                Application Date
                            </td>
                            <td style="width: 25%;">
                                <asp:Label runat="server" ID="lbl_AppDT"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 25%; font-weight: bold">
                                Bill of Entry
                            </td>
                            <td style="width: 25%;">
                                <asp:Label runat="server" ID="lbl_BOE"></asp:Label>
                            </td>
                            <td style="width: 25%; font-weight: bold">
                                Bill of Entry Date
                            </td>
                            <td style="width: 25%;">
                                <asp:Label runat="server" ID="lbl_BOEDate"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 25%; font-weight: bold">
                                Import Type
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblImpType" runat="server"></asp:Label>
                            </td>
                            <td colspan="2" style="width: 50%; font-weight: bold">
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Inspector Detail(s)</legend>
                    <table width="100%" class="imagetable">
                        <tr>
                            <td style="width: 25%; font-weight: bold">
                                Inspection Officer
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblInsOfficer" runat="server"></asp:Label>
                            </td>
                            <td style="width: 25%; font-weight: bold">
                                Appointment Date
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblAppointed" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 25%; font-weight: bold">
                                Appointment Time From
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblAppointmentTime" runat="server"></asp:Label>
                            </td>
                            <td style="width: 25%; font-weight: bold">
                                Appointment Time To
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblAppointmentTimeTo" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Visual Inspection Detail(s)</legend>
                    <table id="TVisualVal" runat="server" width="100%" class="imagetable">
                        <tr>
                            <td style="width: 25%; font-weight: bold">
                                Special Conditions
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblSpecialCondition" runat="server"></asp:Label>
                            </td>
                            <td style="width: 25%; font-weight: bold">
                                Remarks About Special Conditions(If Any)
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblSpecialConditionRemark" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 25%; font-weight: bold">
                                Damages
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblDamages" runat="server"></asp:Label>
                            </td>
                            <td style="width: 25%; font-weight: bold">
                                Remarks About Damages(If Any)
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblDamagesRemarks" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 25%; font-weight: bold">
                                Labeling
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblLabeling" runat="server"></asp:Label>
                            </td>
                            <td style="width: 25%; font-weight: bold">
                                Remarks About Labeling(If Any)
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblLabelingRemarks" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 25%; font-weight: bold">
                                Physical Item(s) Found
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblPhysical" runat="server"></asp:Label>
                            </td>
                            <td style="width: 25%; font-weight: bold">
                                Remarks About Physical Items(If Any)
                            </td>
                            <td style="width: 25%;">
                                <asp:Label ID="lblPhysicalRemark" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Laboratory Result Detail(s)</legend>
                    <table width="100%" class="imagetable" id="TLab" runat="server">
                        <tr>
                            <td style="width: 100%">
                                <asp:GridView Width="100%" CssClass="mGrid2" ID="gvDetails" runat="server" AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:BoundField HeaderText="Item Desc/HS Code" DataField="Prd" HeaderStyle-Width="15%"
                                            ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="IGM Number" DataField="IGM" HeaderStyle-Width="15%" ItemStyle-Width="15%"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Import Purpose" DataField="Purpose" HeaderStyle-Width="15%"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15%" />
                                        <asp:BoundField HeaderText="Mode" DataField="Mode" HeaderStyle-Width="15%" ItemStyle-Width="15%"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Description" DataField="ConsDesc" HeaderStyle-Width="15%"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15%" />
                                        <asp:BoundField HeaderText="Exporting Country" DataField="SrcCntry" HeaderStyle-Width="15%"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15%" />
                                        <asp:BoundField HeaderText="Transit Country" DataField="TrnCntry" HeaderStyle-Width="10%"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:GridView ID="GV_Result" Width="100%" CssClass="mGrid2" runat="server" AutoGenerateColumns="false"
                                    OnRowDataBound="GV_Result_RowDataBound">
                                    <Columns>
                                        <asp:BoundField HeaderText="Sample ID" DataField="Sample" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Laboratory" DataField="lab" HeaderStyle-Width="13%" ItemStyle-Width="13%"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Sample Receipt Date" DataField="Date" HeaderStyle-Width="13%"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="13%" />
                                        <asp:BoundField HeaderText="Lab Code" DataField="LabCode" HeaderStyle-Width="10%"
                                            ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Analysis Start Date" DataField="StartDate" HeaderStyle-Width="13%"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="13%" />
                                        <asp:BoundField HeaderText="Analysis End Date" DataField="EndDate" HeaderStyle-Width="13%"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="13%" />
                                        <asp:BoundField HeaderText="Test Result" DataField="Result" HeaderStyle-Width="13%"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="13%" />
                                        <asp:TemplateField HeaderText="Report">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("Report") %>' />
                                                <asp:HiddenField ID="hdnSam" runat="server" Value='<%#Bind("Sample") %>' />
                                                
                                                <asp:HyperLink ID="hyp_ViewApp" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                    Font-Bold="True" Target="_blank" Text="View Report" runat="server"></asp:HyperLink><br />
                                                <asp:HyperLink ID="hyp_Param" Visible="false" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                    Font-Bold="True" Target="_blank" Text="View Parameter" runat="server"></asp:HyperLink>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="15" />
                                            <ItemStyle HorizontalAlign="Center" Width="15" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
 <tr> <td style="text-align:center; font-size:18px; font-weight:bold;"><a style="font-size:18px; font-weight:bold;"  href="ReTest_ListIssuedNOC.aspx">Back</a></td></tr>

                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

