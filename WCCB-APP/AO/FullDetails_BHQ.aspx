<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="FullDetails_BHQ.aspx.cs" Inherits="InspectionOfficer_FullDetails" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Src="~/UserControl/CHADetails.ascx" TagPrefix="cc2" TagName="CHAControl" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagPrefix="cc3" TagName="CHAConsignmentControl" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <%--<asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="pnlContent">
        <ProgressTemplate>
            <div id="IMGDIV" align="center" valign="middle" runat="server" style="opacity: 80;
                filter: alpha(opacity=90); position: fixed; left: 0%; top: 0%; visibility: visible;
                vertical-align: middle; border-style: inset; border-color: black; background-color: #c8d1d4;
                height: 100%; width: 100%;">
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
                <br />
                <table align="center" valign="middle" border="0">
                    <tr>
                        <td align="center">
                            <asp:Image ID="Image1" runat="server" BorderStyle="None" ImageUrl="~/Images/LOAD.gif" /><br />
                        </td>
                    </tr>
                </table>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>--%>
    <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Visual Inspected Application Details</legend>
        <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
            <ContentTemplate>
                <table width="100%" border="0" cellpadding="0" cellspacing="0">
                    <tr runat="server" id="r1" visible="false">
                        <td>
                            <asp:ScriptManager runat="server" ID="scrpt">
                            </asp:ScriptManager>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <fieldset runat="server" id="Fieldset2" style="padding-top: 0px; padding-bottom: 2px;
                                padding-left: 2px; padding-right: 2px;">
                                <legend style="margin: 0;">Custom House Agent Details</legend>
                                <cc2:CHAControl ID="CHABasic" runat="server" />
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <table border="0" runat="server" id="Tbl_ConD" cellpadding="0" cellspacing="0" width="100%">
                                <tr>
                                    <td align="left">
                                        <fieldset runat="server" id="Fieldset3" style="padding-top: 0px; padding-bottom: 2px;
                                            padding-left: 2px; padding-right: 2px;">
                                            <legend style="margin: 0;">Consignment Basic Details</legend>
                                            <cc3:CHAConsignmentControl ID="CHAConsignment" runat="server" />
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        <fieldset runat="server" id="Fieldset4" style="padding-top: 0px; padding-bottom: 2px;
                                            padding-left: 2px; padding-right: 2px;">
                                            <legend style="margin: 0;">Sampling Details</legend>
                                            <table border="0" runat="server" id="Table1" cellpadding="0" cellspacing="0" width="100%">
                                                <tr id="trAddedBillHead" runat="server">
                                                    <td align="left">
                                                    </td>
                                                </tr>
                                                <tr id="trAddedBillValue" runat="server">
                                                    <td align="center" style="width: 100%" height="20">
                                                        <asp:GridView ID="gvSampleDetails" Width="100%"  AutoGenerateColumns="false"
                                                            runat="server" CssClass="mGrid1" OnDataBound="gvSampleDetails_DataBound" PagerStyle-HorizontalAlign="Right">
                                                            <Columns>
                                                                <asp:BoundField DataField="SampleID" ItemStyle-Width="20%" ItemStyle-HorizontalAlign="center"
                                                                    HeaderStyle-HorizontalAlign="center" HeaderText="Sample ID" HeaderStyle-Width="20%" />
                                                                <asp:BoundField DataField="BillofEntry" ItemStyle-Width="20%" ItemStyle-HorizontalAlign="center"
                                                                    HeaderStyle-HorizontalAlign="center" HeaderText="Bill of Entry" HeaderStyle-Width="20%" />
                                                                <asp:BoundField DataField="PRD" ItemStyle-HorizontalAlign="center" ItemStyle-Width="20%"
                                                                    HeaderStyle-HorizontalAlign="center" HeaderText="Product Details" HeaderStyle-Width="20%" />
                                                              <%--  <asp:BoundField DataField="HS" ItemStyle-HorizontalAlign="center" ItemStyle-Width="20%"
                                                                    HeaderStyle-HorizontalAlign="center" HeaderText="HS Code" HeaderStyle-Width="20%" />
                                                                <asp:BoundField DataField="NoofSample" ItemStyle-HorizontalAlign="center" ItemStyle-Width="20%"
                                                                    HeaderStyle-HorizontalAlign="center" HeaderText="No. of Sample" HeaderStyle-Width="20%" />--%>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 78px">
                            <fieldset runat="server" id="Fieldset5" style="padding-top: 0px; padding-bottom: 2px;
                                padding-left: 2px; padding-right: 2px;">
                                <legend style="margin: 0;">Visual Inspection Detail(s)</legend>
                                <table runat="server" id="tblEntry" width="100%" border="0" align="left" cellpadding="5"
                                    cellspacing="0" class="imagetable">
                                    <tr visible="false" align="left">
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Consignment ID
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lbl_ConsignmentID"></asp:Label>
                                        </td>
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                        </td>
                                        <td style="width: 25%;" align="left">
                                        </td>
                                    </tr>
                                    <tr align="left">
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Special Conditions
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lbl_SpclCond"></asp:Label>
                                        </td>
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Remarks About Special Conditions(If Any)
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lbl_RemarkSpclCond"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr align="left">
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Damages
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lbl_Damages"></asp:Label>
                                        </td>
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Remarks About Damages(If Any)
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lbl_RemarksDam"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr align="left">
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Labeling
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lbl_Labeling"></asp:Label>
                                        </td>
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Remarks About Labeling(If Any)
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lbl_RemarkLabel"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr align="left">
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Physical Item(s) Found
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lbl_PhysicalItem"></asp:Label>
                                        </td>
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Remarks About Physical Items(If Any)
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lbl_RemarkPhysical"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr align="left">
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Packing Type
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lblPackingType"></asp:Label>
                                        </td>
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Remarks About  Packing Type(If Any)
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lblPackingType_Remarks"></asp:Label>
                                        </td>
                                    </tr>

                                     <tr align="left">
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Packing Condition(s)
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lblPackingConditions"></asp:Label>
                                        </td>
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Remarks About  Packing Condition(s)(If Any)
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lblPackingConditions_Remarks"></asp:Label>
                                        </td>
                                    </tr>

                                       <tr align="left">
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Container Number(s)
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lblContainers"></asp:Label>
                                        </td>
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Remarks About  Container Number(s)(If Any)
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lblContainers_Remarks"></asp:Label>
                                        </td>
                                    </tr>
                                      <tr align="left">
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Container Number(s) if Not Grounded
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lblContainernoNG"></asp:Label>
                                        </td>
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            
                                        </td>
                                    </tr>
                                    <tr align="left">
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Sample Collection date
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lblSampleCollectiondate"></asp:Label>
                                        </td>
                                        <td style="width: 25%; font-weight: bold;" align="left">
                                            Sample Collection Time
                                        </td>
                                        <td style="width: 25%;" align="left">
                                            <asp:Label runat="server" ID="lblSampleCollectionTime"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <fieldset runat="server" id="Fieldset6" style="padding-top: 0px; padding-bottom: 2px;
                                padding-left: 2px; padding-right: 2px;">
                                <legend style="margin: 0;">Remarks</legend>
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <asp:Label runat="server" ID="lbl_Remarks"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:LinkButton runat="server" ID="lnk_Home" Text="Go Back" Font-Size="X-Small" Font-Names="tahoma"
                                Font-Underline="true" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_Home_Click"></asp:LinkButton>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
</asp:Content>
