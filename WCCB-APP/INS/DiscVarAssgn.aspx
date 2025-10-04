<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="DiscVarAssgn.aspx.cs" Inherits="INS_DiscVarAssgn" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .QuickLinksFlyoutPopup
        {
            background-color: white;
            border: solid 1px silver;
            padding: 0px;
        }
        .list
        {
            font-family: Verdana;
            font-size: 8pt;
            color: Black;
            font-weight: bold;
            text-decoration: none;
            padding: 0px;
        }
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <fieldset>
        <legend>List of NOC Applications for which Discrepancy Verification is Required</legend>
        <table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
            <tr>
                <td style="margin-left: 5px;" align="left">
                    <asp:ScriptManager ID="scriptMngr1" runat="server">
                    </asp:ScriptManager>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                            Click Here For Search Options
                                            <asp:Label ID="Label1" runat="server"></asp:Label>
                                        </td>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="right">
                                            <asp:Image ID="Image1" runat="server" Height="20px" Width="21px" AlternateText="(Show Details...)" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </asp:Panel>
                        <asp:Panel runat="server" ID="panel2" Width="100%" HorizontalAlign="center">
                            <div>
                                <table width="100%">
                                    <%--<tr valign="top">--%>
                                    <tr>
                                        <td align="left">
                                            <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                                style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                                <tr>
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                                                        Consignment ID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchAppID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                            runat="server" TargetControlID="txtSrchAppID" WatermarkText="ICA2013020000XXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        &nbsp;CFS Location
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtCfsLocation" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                            runat="server" TargetControlID="txtCfsLocation" WatermarkText="CFS Location">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid;
                                                        border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma;
                                                        font-size: small;">
                                                        Verification From Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtVerFromDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                            onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtVerFromDate"
                                                            PopupButtonID="txtVerFromDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                            runat="server" TargetControlID="txtVerFromDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Verification To Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtVerToDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                                            onPaste="return false"></asp:TextBox>
                                                        <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                        <cc1:CalendarExtender ID="CalToDate" runat="server" TargetControlID="txtVerToDate"
                                                            PopupButtonID="txtVerToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                            runat="server" TargetControlID="txtVerToDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0">
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                                            OnClick="btnSearch_Click" />
                                                        <asp:Button ID="btnViewAll" runat="server" Text="Show All" CssClass="button" Width="70px"
                                                            OnClick="btnViewAll_Click" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </asp:Panel>
                        <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
                            ExpandedSize="110" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView ID="gridDiscApplication" runat="server" Width="100%" CssClass="mGrid1"
                        AutoGenerateColumns="false" EmptyDataText="No Discreapancy Application found"
                        EmptyDataRowStyle-HorizontalAlign="Center" OnDataBound="gridDiscApplication_DataBound">
                        <%--OnRowDataBound="gridAcknowledgeAppointmnt_RowDataBound"--%>
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No" Visible="false" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="4%">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%-- ConsignmentID,AOComments,Discprepancy,Inspe.ctor,VerificationDate,VerificationTime--%>
                            <asp:TemplateField HeaderText="Consignment ID" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--  <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("Country_Name") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                    <asp:HiddenField ID="hdnAppointDt" runat="server" Value='<%#Bind("AppointmentDtCheck") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>--%>
                            <%--<asp:BoundField HeaderText="Importer" DataField="ComapnyName" />--%>
                            <%-- <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation" />--%>
                            <asp:BoundField HeaderText="Discrepancy" DataField="Discprepancy" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Comments By AO" DataField="AOComments" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Verification Date" DataField="VerificationDate" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Verification Time" DataField="VerificationTime" ItemStyle-HorizontalAlign="Center" />
                            <asp:TemplateField HeaderText="CFS Location" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblCFS" runat="server" Text='<%#Bind("CFS") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="linkProcess" runat="server" OnClick="linkProcess_Click" Text="Process"
                                        Font-Underline="true" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                        Font-Bold="True" CausesValidation="false"></asp:LinkButton>
                                    <asp:HiddenField ID="hdnAppIDM" runat="server" Value='<%#Bind("ConsignmentID") %>' />
                                    <asp:HiddenField ID="hdnCFS" runat="server" Value='<%#Bind("CFS") %>' />
                                    <asp:HiddenField ID="hdnItemCode" runat="server" Value='<%#Bind("ItemCode") %>' />
                                    
                                    <%--  <asp:LinkButton ID="linkNewAppntmnt" runat="server" OnClick="linkNewAppntmnt_Click"
                                        Text="Request New Appointment" Font-Underline="true" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" CausesValidation="false"></asp:LinkButton>--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
    <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelModal" Height="450px" Width="800px" runat="server" Style="cursor: move;
                                background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto;
                                text-align: center;">
                                <div style="text-align: right; width: 800px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                        ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                                </div>
                                <table width="800px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                    <tr style="height: 25px;">
                                        <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998;
                                            color: White">
                                            &nbsp;&nbsp;&nbsp;Update Discrepancy Verification Details<hr />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0px" class="imagetable">
                                                <tr>
                                                    <%--  <td colspan="4" style="border-style: solid none none none; border-width: 1px; width: 100%;
                                                        border-color: #838B8B">
                                                        <asp:HiddenField ID="hdnRefNo" runat="server" />
                                                    </td>--%>
                                                    <td colspan="2" style="border-style: none;">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: left; font-size: medium; font-weight: bold; background-color: #3B5998;
                                                        color: White; border-style: none;">
                                                        Consignment ID
                                                    </td>
                                                    <td style="border-style: none; width: 50%; font-size: medium; font-weight: bold;
                                                        background-color: #3B5998; color: White; text-align: left; padding-left: 50px;">
                                                        <asp:Label ID="lblConsignmentID" runat="server" Width="300px"></asp:Label>
                                                    </td>
                                                </tr>
                                                 <tr>
                                                    <td style="width: 50%; text-align: left; font-size: medium; font-weight: bold; background-color: #3B5998;
                                                        color: White; border-style: none;">
                                                       CFS Location
                                                    </td>
                                                    <td style="border-style: none; width: 50%; font-size: medium; font-weight: bold;
                                                        background-color: #3B5998; color: White; text-align: left; padding-left: 50px;">
                                                        <asp:Label ID="lblCFSLoc" runat="server" Width="300px"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: left; font-size: medium; font-weight: bold; background-color: #3B5998;
                                                        color: White; border-style: none;">
                                                        Is Discrepancy Closed&nbsp;<font size="1" color="red">*</font></span>
                                                    </td>
                                                    <td style="border-style: none; width: 50%">
                                                        <asp:DropDownList ID="drpDiscreapancy" runat="server" Width="300px">
                                                            <asp:ListItem Value="0" Selected="True" Text="Select Discrepancy Status"></asp:ListItem>
                                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                                        </asp:DropDownList><br />
                                                         <asp:RequiredFieldValidator ID="reqDisc" runat="server" ControlToValidate="drpDiscreapancy"
                                                        Display="Dynamic" ErrorMessage="Select Discrepancy Status" InitialValue="0"  ValidationGroup="Common"
                                                        Width="100%" CssClass="Error"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: left; font-size: medium; font-weight: bold; background-color: #3B5998;
                                                        color: White; border-style: none;">
                                                        Remark on Discrepancy Rectification&nbsp;<font size="1"color="red">*</font></span>
                                                    </td>
                                                    <td style="border-style: none; width: 50%">
                                                        <asp:TextBox ID="txtRectifiation" runat="server" TextMode="MultiLine" Width="300px"></asp:TextBox><br />
                                                          <asp:RequiredFieldValidator ID="reqRectification" runat="server" ControlToValidate="txtRectifiation"
                                                        Display="Dynamic" ErrorMessage="Enter Discrepancy Rectification Remark"   ValidationGroup="Common"
                                                        Width="100%" CssClass="Error"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%; text-align: left; font-size: medium; font-weight: bold; background-color: #3B5998;
                                                        color: White; border-style: none;">
                                                        Remarks on Verification&nbsp;<font size="1" color="red">*</font></span>
                                                    </td>
                                                    <td style="border-style: none; width: 50%">
                                                        <asp:TextBox ID="txtVerification" runat="server" TextMode="MultiLine" Width="300px"></asp:TextBox><br />
                                                          <asp:RequiredFieldValidator ID="reqVerification" runat="server" ControlToValidate="txtVerification"
                                                        Display="Dynamic" ErrorMessage="Enter Discrepancy Verification Remark"   ValidationGroup="Common"
                                                        Width="100%" CssClass="Error"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="text-align: center; border-style: none;">
                                                        <asp:HiddenField ID="hdnConsignmentId" runat="server" />
                                                        <asp:Button ID="btnSubmit" ValidationGroup="Common" runat="server" Text="Submit" Width="100px" OnClick="btnSubmit_Click"
                                                            CssClass="button" />
                                                        <asp:Button ID="btnCancel" CausesValidation="false" runat="server" Text="Cancel" Width="100px" OnClick="btnCancel_Click"
                                                            CssClass="button" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="border-style: none; text-align: center;">
                                                        <div align="center" runat="server" id="divMsg" visible="false" style="background-color: #66FF66;
                                                            width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold;
                                                            color: #003300; border-style: none;">
                                                            New Request Sent
                                                        </div>
                                                        <asp:Label ID="lblMessage" runat="server" Text="Date Required" Visible="false"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="hdTargetControl"
                                PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                                BackgroundCssClass="modalBackground" Drag="false">
                            </cc1:ModalPopupExtender>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>
