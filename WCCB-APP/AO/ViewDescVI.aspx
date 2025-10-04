<%@ Page Language="C#" MasterPageFile="~/SiteOuter.master" AutoEventWireup="true"
    CodeFile="ViewDescVI.aspx.cs" Inherits="AO_ViewDescVI" Title="" %>

<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagPrefix="cc3" TagName="CHAConsignmentControl" %>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <table width="100%" border="0" cellpadding="0" cellspacing="0">
        <tr runat="server" id="r1" visible="false">
            <td>
                <asp:ScriptManager runat="server" ID="scrpt">
                </asp:ScriptManager>
            </td>
        </tr>
        <tr>
            <td align="left">
                <table runat="server" id="Tbl_cha" width="100%" border="0" cellpadding="0" cellspacing="0">
                    <tr>
                        <td align="left">
                            <fieldset runat="server" id="Fieldset3" style="padding-top: 0px; padding-bottom: 2px;
                                padding-left: 2px; padding-right: 2px;">
                                <legend style="margin: 0;">Consignment Basic Details</legend>
                                <cc3:CHAConsignmentControl ID="CHAConsignment" runat="server" />
                            </fieldset>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <legend>Discrepancy Details</legend>
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px;
                            border-width: 1px; border-color: #C0C0C0; width: 25%;">
                            &nbsp; Discrepancy Detail
                        </td>
                        <td align="left" style="border-style: solid solid none none; height: 25px; border-width: 1px;
                            border-color: #C0C0C0; width: 25%;">
                            &nbsp;
                            <asp:Label runat="server" ID="lbl_DiscDetail"></asp:Label>
                        </td>
                        <td align="left" class="bold" style="width: 25%; height: 25px; border-style: solid solid none none;
                            border-width: 1px; border-color: #C0C0C0;">
                            &nbsp;Special Conditions
                        </td>
                        <td align="left" style="width: 25%; border-style: solid solid none none; height: 25px;
                            border-width: 1px; border-color: #C0C0C0;">
                            &nbsp;
                            <asp:Label runat="server" ID="lbl_SpCondtn"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px;
                            border-width: 1px; border-color: #C0C0C0; width: 25%;">
                            &nbsp;Damages
                        </td>
                        <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px;
                            border-color: #C0C0C0; width: 25%;">
                            &nbsp;
                            <asp:Label runat="server" ID="lbl_Damages"></asp:Label>
                        </td>
                        <td align="left" class="bold" style="width: 25%; height: 25px; border-style: solid solid none none;
                            border-width: 1px; border-color: #C0C0C0;">
                            &nbsp;Physical Condition(s)
                        </td>
                        <td align="left" style="width: 25%; border-style: solid solid none none; height: 25px;
                            border-width: 1px; border-color: #C0C0C0;">
                            &nbsp;
                            <asp:Label runat="server" ID="lbl_PhysCond"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" class="bold" style="border-left: 1px solid #C0C0C0; border-right: 1px solid #C0C0C0;
                            border-top: 1px solid #C0C0C0; border-bottom: 1px none #C0C0C0; height: 24px;
                            width: 25%;">
                            &nbsp;Packing Type
                        </td>
                        <td align="left" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0;
                            border-top: 1px solid #C0C0C0; border-bottom: 1px none #C0C0C0; height: 24px;
                            width: 25%;">
                            &nbsp;
                            <asp:Label runat="server" ID="lbl_PackingType"></asp:Label>
                        </td>
                        <td align="left" class="bold" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0;
                            border-top: 1px solid #C0C0C0; border-bottom: 1px none #C0C0C0; width: 25%; border-style: solid solid solid none;
                            height: 24px;">
                            &nbsp;Packing Condition(s)
                        </td>
                        <td align="left" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0;
                            border-top: 1px solid #C0C0C0; border-bottom: 1px none #C0C0C0; width: 25%; border-style: solid solid solid none;
                            height: 24px;">
                            &nbsp;
                            <asp:Label runat="server" ID="lbl_PackCondtn"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" class="bold" style="border-style: solid; border-width: 1px; height: 25px;
                            border-color: #C0C0C0; width: 25%;">
                            &nbsp;Sample Collection date
                        </td>
                        <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                            height: 25px; border-color: #C0C0C0; width: 25%;">
                            &nbsp;
                            <asp:Label runat="server" ID="lbl_SampColDate"></asp:Label>
                        </td>
                        <td align="left" class="bold" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0;
                            border-top: 1px solid #C0C0C0; border-bottom: 1px none #C0C0C0; width: 25%; border-style: solid solid solid none;
                            height: 24px;">
                        </td>
                        <td align="left" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0;
                            border-top: 1px solid #C0C0C0; border-bottom: 1px none #C0C0C0; width: 25%; border-style: solid solid solid none;
                            height: 24px;">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
