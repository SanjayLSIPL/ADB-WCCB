<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ViewNotFit.aspx.cs" Inherits="Labs_ViewNotFit" Title="Sample Receipt Detail(s)" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Sample Receipt Detail(s)</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <table width="100%" align="center" class="imagetable" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold;">
                                        &nbsp;&nbsp;Sample ID
                                    </td>
                                    <td style="width: 75%;" align="left" colspan="3">
                                        <asp:Label runat="server" ID="lbl_SampleID"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Mode Of Dispatch
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label runat="server" ID="lbl_ModeTransportation"></asp:Label>
                                        <asp:HiddenField ID="hdnDSDate" runat="server" />
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Sample Description
                                        <%--Item Desc [HS Code]--%>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label runat="server" ID="lbl_Products"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Test(s) To Perform
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Repeater runat="server" ID="rep_TestToPerform">
                                            <ItemTemplate>
                                                <%#DataBinder.Eval(Container,"DataItem.TEST") %><br />
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Lab Code No.
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label ID="lblLabCodeNo" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Sample Conditions
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label ID="lblSC" runat="server"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Remarks on Sample Conditions
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label ID="lblRemSC" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Packing Conditions
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label ID="lblPC" runat="server"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Remarks on Packing Conditions
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label ID="lblRemPC" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Type of Packing
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label ID="lblPackType" runat="server"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;
                                    </td>
                                    <td style="width: 25%;" align="left">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Sample Receipt Date
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label ID="lblSamRCDT" runat="server"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Sample Receipt Time
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label ID="lblSamRCTM" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Expected Analysis Start Date
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label ID="lblExpStDT" runat="server"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Expected Analysis End Date
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:Label ID="lblExpEndDT" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr runat="server" id="rowError" visible="false">
                                    <td align="center" style="width: 100%" colspan="4">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" style="width: 100%" colspan="4">
                                        &nbsp;&nbsp;
                                        <asp:LinkButton runat="server" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                            Font-Bold="True" ID="lnk_ReturnBack" Text="Return Back" OnClick="lnk_ReturnBack_Click"></asp:LinkButton>
                                        &nbsp;&nbsp;
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
