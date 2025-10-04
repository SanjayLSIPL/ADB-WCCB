<%@ Page Title="FOOD IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master"
    AutoEventWireup="true" CodeFile="MultipleDD.aspx.cs" Inherits="CHA_MultipleDD" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="AppDetails" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <link href="../CSS/validationEngine.jquery.css" rel="stylesheet" type="text/css" />

    <script src="../JS/Validations.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate > new Date()) {
                alert("You cannot select a date greater than today!");
                sender._selectedDate = new Date();
                // set the date back to the current date
                sender._textbox.set_Value(sender._selectedDate.format(sender._format))
            }
        }
    </script>

    <asp:ScriptManager ID="script" runat="server">
    </asp:ScriptManager>
    <fieldset runat="server" id="Fieldset2" class="login" style="margin-top: 0;">
        <legend>Payment Through Demand Draft</legend>
        <table width="100%" cellpadding="0" cellspacing="0">
            <tr>
                <td width="100%">
                    <fieldset runat="server" id="Fieldset1" class="login" style="margin-top: 0;">
                        <legend>Consignment Details</legend>
                        <uc:AppDetails ID="AppDetails" runat="server" />
                    </fieldset>
                </td>
            </tr>
            <tr>
                <td width="100%">
                    <fieldset runat="server" id="Fieldset3" class="login" style="margin-top: 0;">
                        <legend>Demand Draft Detail(s)</legend>
                        <table width="100%" cellpadding="0" cellspacing="0">
                            <tr>
                                <td height="25px" align="left" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold;
                                    padding-left: 5px;">
                                    No. of Sample
                                </td>
                                <td height="25px" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                    border-color: #C0C0C0; width: 25%; padding-left: 5px;">
                                    <asp:Label ID="lblSample" runat="server"></asp:Label>
                                </td>
                                <td height="25px" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                    border-color: #C0C0C0; width: 25%; padding-left: 5px; font-weight: bold;">
                                    Total Amount (INR)
                                </td>
                                <td height="25px" align="left" style="border-style: solid solid solid none; border-width: 1px;
                                    border-color: #C0C0C0; width: 25%; padding-left: 5px;">
                                    <asp:Label ID="lblGross" runat="server"></asp:Label>&nbsp;<asp:Image runat="server"
                                        ID="Img_R" ImageUrl="../Images/R.jpg" AlternateText="Img" Width="12" Height="12" />
                                    <asp:Label ID="lblNetAmount" Visible="false" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="TR_Clrfction" runat="server" visible="false">
                                <td height="25px" align="left" style="border-style: none solid solid solid; border-width: 1px;
                                    border-color: #C0C0C0; width: 25%; padding-left: 5px; font-weight: bold;">
                                    Clarification Remarks
                                </td>
                                <td colspan="3" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                    width: 75%; padding-left: 5px;">
                                    <asp:Label ID="lblClerfctionRmrks" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" width="100%">
                                    <asp:UpdatePanel ID="UpdatePanel6" runat="server" RenderMode="Inline" >
                                        <ContentTemplate>
                                            <asp:GridView runat="server" ID="GV_Payment" AutoGenerateColumns="false" CssClass="mGrid1"
                                                ShowFooter="true" Visible="true" OnRowDataBound="GV_Payment_RowDataBound" Width="100%">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sr No">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="3%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                        HeaderText="DD Amount (INR)" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_Amount" Text='<%#Eval("Amount") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Label ID="lblService" Visible="false" Text="0" runat="server"></asp:Label>
                                                            <asp:TextBox CssClass="textEntry1" ID="txt_Amount" MaxLength="8" AutoPostBack="false"
                                                                Height="20px" ToolTip="Please enter here the DD Amount" runat="server" Font-Bold="true" Width="100PX"
                                                                Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                                            <span style="color: Red; font-size: x-small;">*</span>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txt_Amount"
                                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="For Ex: 1234567">
                                                            </cc1:TextBoxWatermarkExtender>
                                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal2" runat="server"
                                                                ControlToValidate="txt_Amount" ErrorMessage="Please enter DD Amount" Display="Dynamic"
                                                                CssClass="Error"></asp:RequiredFieldValidator>
                                                            <asp:RegularExpressionValidator ID="RegExpVal2" ValidationGroup="RCMCBank" runat="server"
                                                                ControlToValidate="txt_Amount" ErrorMessage="Please enter valid DD amount not start with<br> zero Or Not all zero's."
                                                                Display="Dynamic" ValidationExpression="[1-9][0-9]{0,8}" CssClass="Error"></asp:RegularExpressionValidator>
                                                        </FooterTemplate>
                                                        <FooterStyle HorizontalAlign="Center" Width="8%"/>
                                                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="8%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                        HeaderText="DD in Favour of" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_DDFavour" Text="Authorized Officer, FSSAI" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Label ID="lbl_DDFavour" Text="Authorized Officer, FSSAI" runat="server"></asp:Label>
                                                        </FooterTemplate>
                                                        <FooterStyle HorizontalAlign="Center" Width="15%" />
                                                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                        HeaderText="DD Number" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_DDNmbr" Text='<%#Eval("DraftNo") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:TextBox CssClass="textEntry1" ID="txt_DDNmbr" MaxLength="6" AutoPostBack="false"
                                                                Height="20px" ToolTip="Please enter here the DD Number" runat="server" Font-Bold="true" Width="100px"
                                                                Font-Size="8pt" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                                            &nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                                            <asp:Label ID="lblDuplicateDD" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtenderDD" runat="server" TargetControlID="txt_DDNmbr"
                                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="For Ex: 654321">
                                                            </cc1:TextBoxWatermarkExtender>
                                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal3" runat="server"
                                                                ControlToValidate="txt_DDNmbr" ErrorMessage="Please enter DD Amount" Display="Dynamic"
                                                                CssClass="Error"></asp:RequiredFieldValidator>
                                                            <asp:RegularExpressionValidator ID="RegExpVal3" ValidationGroup="RCMCBank" runat="server"
                                                                ControlToValidate="txt_DDNmbr" ErrorMessage="DD Number Field should only have Numbers</br> or Not all Zero's."
                                                                Display="Dynamic" ValidationExpression="^0*[1-9]\d*$" CssClass="Error"></asp:RegularExpressionValidator>
                                                        </FooterTemplate>
                                                       
                                                        <FooterStyle HorizontalAlign="Center" Width="10%" />
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                        HeaderText="Issue Date" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_Date" Text='<%#Eval("DDIssueDate") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:TextBox ID="txtDDDate" runat="server" MaxLength="10" onkeypress="return false;" Width="100px"
                                                                onpaste="return false;" onkeydown="return false;"></asp:TextBox>
                                                            &nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                                            <%--  <asp:Image ID="img_Cal" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />--%>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtDDDate"
                                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="DD/MM/YYYY">
                                                            </cc1:TextBoxWatermarkExtender>
                                                            <cc1:CalendarExtender ID="cal" runat="server" Format="dd/MM/yyyy" PopupButtonID="txtDDDate"
                                                                TargetControlID="txtDDDate" OnClientDateSelectionChanged="checkDate">
                                                            </cc1:CalendarExtender>
                                                            <asp:RequiredFieldValidator ID="RFVDDD" runat="server" Display="Dynamic" ErrorMessage="Please Enter Issue Date"
                                                                ValidationGroup="RCMCBank" ControlToValidate="txtDDDate" CssClass="Error"></asp:RequiredFieldValidator>
                                                        </FooterTemplate>
                                                        <FooterStyle HorizontalAlign="Center" Width="10%" />
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                        HeaderText="Issue Bank" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_Bank" Text='<%#Eval("DDIssueBank") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:TextBox CssClass="textEntry1" ID="txt_Bank" MaxLength="50" AutoPostBack="false"
                                                                Height="20px" ToolTip="Please enter here the Bank Name" runat="server" Font-Bold="true"
                                                                Font-Size="8pt" Width="150px"></asp:TextBox>
                                                            &nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txt_Bank"
                                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="For Ex. State Bank Of India">
                                                            </cc1:TextBoxWatermarkExtender>
                                                            <br />
                                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal4" runat="server"
                                                                ControlToValidate="txt_Bank" ErrorMessage="Please enter Bank Name" Display="Dynamic"
                                                                CssClass="Error"></asp:RequiredFieldValidator>
                                                            <asp:RegularExpressionValidator ID="RegExpVal4" ValidationGroup="RCMCBank" runat="server"
                                                                ControlToValidate="txt_Bank" ErrorMessage="Issue Bank Field should only have alphabets"
                                                                Display="Dynamic" ValidationExpression="[a-zA-Z\s]*" CssClass="Error"></asp:RegularExpressionValidator>
                                                        </FooterTemplate>
                                                        <FooterStyle HorizontalAlign="Center" Width="15%" />
                                                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                        HeaderText="Branch Name" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_Branch" Text='<%#Eval("DDBankBranch") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:TextBox CssClass="textEntry1" ID="txt_Branch" MaxLength="50" AutoPostBack="false"
                                                                Height="20px" ToolTip="Please enter here the Branch Name" runat="server" Font-Bold="true"
                                                                Font-Size="8pt" Width="150px"></asp:TextBox>
                                                            &nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txt_Branch"
                                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="For Ex. SBI Delhi">
                                                            </cc1:TextBoxWatermarkExtender>
                                                            <br />
                                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVal5" runat="server"
                                                                ControlToValidate="txt_Branch" ErrorMessage="Please enter Branch Name" Display="Dynamic"
                                                                CssClass="Error"></asp:RequiredFieldValidator>
                                                            <asp:RegularExpressionValidator ID="RegExpVal5" ValidationGroup="RCMCBank" runat="server"
                                                                ControlToValidate="txt_Branch" ErrorMessage="Branch Field should only have alphabets"
                                                                Display="Dynamic" ValidationExpression="[a-zA-Z\s]*" CssClass="Error"></asp:RegularExpressionValidator>
                                                        </FooterTemplate>
                                                        <FooterStyle HorizontalAlign="Center" Width="15%" />
                                                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="DD Scan Copy">
                                                        <ItemTemplate>
                                                            <asp:HyperLink ID="hypDDView" runat="server" Target="_blank" Font-Size="X-Small"
                                                                ToolTip="Click here to view DD" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                                Text="View" NavigateUrl='<%# Eval("DDName")%>'></asp:HyperLink>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:FileUpload ID="inpFileDDscaCopy" runat="server" Width="180px" title="File size should not Exceed than 3 MB" /><br />
                                                            &nbsp;<span style="color: Red; font-size: x-small;">*</span>
                                                            <asp:RequiredFieldValidator ID="ReqFieldVal55" runat="server" ValidationGroup="RCMCBank"
                                                                ControlToValidate="inpFileDDscaCopy" ErrorMessage="Please upload DD copy" Display="Dynamic"
                                                                CssClass="Error"></asp:RequiredFieldValidator><br />
                                                            <asp:RegularExpressionValidator Display="Dynamic" ID="revd001" runat="server" ControlToValidate="inpFileDDscaCopy"
                                                                ValidationGroup="RCMCBank" ErrorMessage="File type not supported, Only pdf and jpg files can be uploaded."
                                                                ValidationExpression="[a-zA-Z\\].*(.pdf|.PDF|.jpg|JPG)$"></asp:RegularExpressionValidator>
                                                        </FooterTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                        <FooterStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="Action">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnk_delete" runat="server" Text="Delete" CommandName="Delete"
                                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                                OnClick="lnk_delete_Click"></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Button ID="btn_AddDD" ValidationGroup="RCMCBank" runat="server" OnClick="btn_AddDD_Click"
                                                                Text=" Add " CssClass="button" />
                                                        </FooterTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                        <FooterStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="GV_Payment" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                </td>
            </tr>
            <tr>
                <td width="100%">
                    <table width="100%">
                        <tr>
                            <td height="25px" align="center" width="100%">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #006400;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <asp:Button ID="BtnSubmit" runat="server" Text="Submit" CssClass="button" Enabled="false"
                                    ValidationGroup="Submit" Width="10%" OnClick="BtnSubmit_Click" />
                                &nbsp;
                                <asp:Button ID="BtnUpdate" runat="server" Text="Update" CssClass="button" Visible="false"
                                    ValidationGroup="Submit" Width="10%" OnClick="BtnUpdate_Click" />
                                &nbsp;
                                <asp:Button ID="Btn_GoBack" CssClass="button" runat="server" Text=" Go Back " Visible="false"
                                    Width="10%" />
                                &nbsp;
                                <asp:Button ID="BtnCancel" CssClass="button" runat="server" Text="Cancel" Width="10%"
                                    OnClick="BtnCancel_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>
