<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Retest_NOCEntry.aspx.cs" Inherits="AO_Retest_NOCEntry" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" align="center" cellpadding="3" cellspacing="3">
        <tr>
            <td style="width: 100%">
                <fieldset runat="server" id="Fieldset2" class="login" align="center">
                    <legend>Commodity Importer Detail(s)</legend>
                    <table width="100%" class="imagetable">
                        <tr>
                            <td align="left" style="width: 25%;" class="bold">
                                Container Nos
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_VesselName" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; height: 25px; font-weight: bold;">
                                Custom House Agent Name
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_ChaName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="width: 25%; font-weight: bold;">
                                IE Code
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_IECode" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Importer Name
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_ImporterName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Consignment ID
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_AppNo" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Applied On Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_AppDT" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Bill Of Entry No
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_BOE" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Bill Of Entry Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_BOEDate" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Import Type
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblImpType" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%;">
                            </td>
                            <td align="left" style="width: 25%;">
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <%-- <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>Inspector Assigned Details(s)</legend>
                    <table width="100%" class="imagetable">
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Inspection Officer
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblInsOfficer" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; height: 25px; font-weight: bold;">
                                Inspection Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointed" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Inspection Time From
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointmentTime" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Inspection Time To
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointmentTimeTo" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset runat="server" id="Fieldset3" class="login">
                    <legend>Visual Inspection Detail(s)</legend>
                    <table width="100%" class="imagetable">
                        <tr visible="false" align="left">
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Consignment ID
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label runat="server" ID="lbl_ConsignmentID"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%;" colspan="2">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Special Conditions
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblSpecialCondition" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Remarks About Special Conditions
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblSpecialConditionRemark" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Damages
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblDamages" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Remarks About Damages
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblDamagesRemarks" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Labeling
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblLabeling" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Remarks About Labeling
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblLabelingRemarks" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Physical Item(s) Found
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblPhysical" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Remarks About Physical Items
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblPhysicalRemark" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>--%>
                <fieldset runat="server" id="Fieldset4" class="login">
                    <legend>Laboratory Result Detail(s)</legend>
                    <table width="100%">
                        <tr>
                            <td align="center" style="width: 100%; height: 25px;">
                                <asp:GridView Width="100%" ID="gvDetails" CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                                    EmptyDataText="No Application(s) Found...">
                                    <Columns>
                                        <asp:BoundField HeaderText="Product" DataField="Prd" />
                                        <asp:BoundField HeaderText="IGM Number" DataField="IGM" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                        <asp:BoundField HeaderText="Import Purpose" DataField="Purpose" HeaderStyle-Width="10%"
                                            ItemStyle-Width="10%" />
                                        <asp:BoundField HeaderText="Mode" DataField="Mode" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                        <asp:BoundField HeaderText="Consignment Description" DataField="ConsDesc" HeaderStyle-Width="14%"
                                            ItemStyle-Width="17%" />
                                        <asp:BoundField HeaderText="Exporting Country" DataField="SrcCntry" HeaderStyle-Width="14%"
                                            ItemStyle-Width="14%" />
                                        <asp:BoundField HeaderText="Transit Country" DataField="TrnCntry" HeaderStyle-Width="14%"
                                            ItemStyle-Width="14%" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="width: 100%; height: 50px;">
                                <asp:GridView Width="100%" ID="GV_Result" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                    EmptyDataText="No Application(s) Found...">
                                    <Columns>
                                        <asp:BoundField HeaderText="Sample ID" DataField="Sample" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Laboratory" DataField="lab" HeaderStyle-Width="12%" ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Sample Receipt Date" DataField="Date" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Lab Code" DataField="LabCode" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Analysis Start Date" DataField="StartDate" HeaderStyle-Width="12%"
                                            ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Analysis End Date" DataField="EndDate" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Test Result" DataField="Result" HeaderStyle-Width="12%"
                                            ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Test Report">
                                            <ItemTemplate>
                                                <%--<asp:Label ID="Label1" runat="server" Text='<%# Bind("Remark") %>'></asp:Label>--%>
                                                <asp:HyperLink runat="server" ID="lnkrep" Text="View Report" Font-Bold="true" Font-Size="X-Small"
                                                    Font-Names="tahoma" Target="_blank" NavigateUrl='<%# Bind("Report") %>'></asp:HyperLink>
                                                <br />
                                                <asp:HyperLink runat="server" ID="HyperLink1" Text="View Parameters" Font-Bold="true"
                                                    Font-Size="X-Small" Font-Names="tahoma" Target="_blank" NavigateUrl='<%# Bind("Para") %>'></asp:HyperLink>
                                            </ItemTemplate>
                                            <HeaderStyle Width="12%" />
                                            <ItemStyle Width="12%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%">
                <fieldset>
                    <legend>No Objection Confirmation</legend>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr align="left">
                            <td>
                                <p>
                                </p>
                                <p style="font-family: Tahoma; color: Black;">
                                    The above mentioned food consignment was sampled under sample no(s): <strong>
                                        <asp:Label runat="server" ID="lbl_SamplNos"></asp:Label></strong> by Authorised
                                    Officer of FSSAI. The Sample (s) was/were analysed by&nbsp; <strong>NABL Accredited
                                        Laboratory</strong>&nbsp;, and the report(s) was/were received by this organization
                                    on: <strong>
                                        <asp:Label ID="lblDate" runat="server"></asp:Label>
                                    </strong>
                                </p>
                                <p style="font-family: Tahoma; color: Black;">
                                    This office has No Objection if this consignment is released from this port as the
                                    result(s) of the analysis shows the samples(s) conform to the specifications prescribed
                                    under the Food Safety and Standards Act,2006 and Regulations made thereunder.
                                </p>
                                <br />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%">
                <fieldset>
                    <legend>Remarks</legend>
                    <%--<table width="100%">
                        <tr>
                            <td>--%>
                    <asp:TextBox CssClass="textEntry" runat="server" ID="txt_Remarks" Width="100%" Height="30px"
                        TextMode="MultiLine"></asp:TextBox>
                    <%-- </td>
                        </tr>
                    </table>--%>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Button runat="server" CssClass="button" Width="80px" ID="btn_Approve" Text="Approve"
                    OnClientClick="return confirm('Are you sure you want to Approve this NOC?')"
                    OnClick="btn_Approve_Click" />
                &nbsp; &nbsp;
                <asp:Button ID="btn_Reject" CssClass="button" Width="80px" runat="server" Text="Reject"
                    OnClientClick="return confirm('Are you sure you want to Reject NOC?')" OnClick="btn_Reject_Click" />
                &nbsp; &nbsp;
                <asp:Button ID="btn_Cancel" CssClass="button" Width="80px" runat="server" Text="Cancel"
                    OnClick="btn_Cancel_Click" />
            </td>
        </tr>
    </table>
</asp:Content>
