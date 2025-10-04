<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ResultUpdate.aspx.cs" MaintainScrollPositionOnPostback="true" Inherits="Labs_ResultUpdate"
    Title="Laboratory Result Detail(s)" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script language="jscript" src="../JS/Validations.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        function ShowMyModalPopup(customerid) {
            var modal = document.getElementById("ctl00_ContentMainINSIDE_MPE1");
            modal.show();
        }

        function Hide() {
            var A = document.getElementById("ctl00$ContentMainINSIDE$MPE1");
            A.style.display = 'none';
        }

        function fnClickUpdate(sender, e) {
            __doPostBack(sender, e);
        }
        function CheckText() {

        }
    </script>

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
        .style1
        {
            height: 18px;
        }
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Laboratory Result Detail(s)</legend>
       
                <table width="100%" cellpadding="0" cellspacing="0" class="imagetable" id="tbl_Main"
                    runat="server">
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Sample ID
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:Label runat="server" ID="lbl_SampleID"></asp:Label>
                        </td>
                        <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Lab ID
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:Label runat="server" ID="lbl_LabID"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Sample Receipt Date
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:Label runat="server" ID="lbl_SampleReceiptDT"></asp:Label>
                        </td>
                        <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Mode Of Dispatch
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:Label runat="server" ID="lbl_ModeTransportation"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Type of Packing
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:Label runat="server" ID="lbl_TypePacking"></asp:Label>
                        </td>
                        <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Packing Condition
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:Label runat="server" ID="lbl_PackingCondition"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Sample Condition
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:Label runat="server" ID="lbl_SampleCond"></asp:Label>
                        </td>
                        <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Lab Code No.
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:Label runat="server" ID="lbl_LabCode"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Documents Attached :
                        </td>
                        <td style="width: 75%;" align="left" colspan="3">
                            <asp:GridView runat="server" ID="GV_Docs" ShowFooter="false" ShowHeader="false" AutoGenerateColumns="false"
                                BorderStyle="None" OnRowDataBound="GV_Docs_RowDataBound" GridLines="None" EmptyDataText="No Documents has beeen forwarded with this sample..!!!">
                                <EmptyDataRowStyle HorizontalAlign="Left" />
                                <Columns>
                                    <asp:TemplateField ItemStyle-BorderStyle="None" FooterStyle-BorderStyle="None" ControlStyle-BorderStyle="None"
                                        HeaderStyle-BorderStyle="None">
                                        <ItemTemplate>
                                            <asp:HyperLink ID="hyp_Docs" Target="_blank" Font-Size="X-Small" Font-Names="tahoma"
                                                ForeColor="#3B5998" Font-Bold="True" runat="server" Text='<%# Bind("Doc_Name") %>'></asp:HyperLink>
                                            <asp:HiddenField ID="Hdn_Docs" runat="server" Value='<%# Bind("DOC_ID")%>' />
                                        </ItemTemplate>
                                        <ControlStyle BorderStyle="None"></ControlStyle>
                                        <FooterStyle BorderStyle="None"></FooterStyle>
                                        <HeaderStyle BorderStyle="None"></HeaderStyle>
                                        <ItemStyle BorderStyle="None"></ItemStyle>
                                    </asp:TemplateField>
                                </Columns>
                                <FooterStyle BorderStyle="None" />
                                <HeaderStyle BorderStyle="None" />
                                <AlternatingRowStyle BorderStyle="None" />
                            </asp:GridView>
                            &nbsp;
                        </td>
                    </tr>
                       <tr>
                        <td align="left" style="width: 25%; font-weight: bold" colspan="2">
                            &nbsp;Food Analyst/Authorised Signatory  <span style="color: Red">*</span>
                        </td>
                        <td style="width: 25%;" align="left" colspan="2">
                           <asp:DropDownList ID="ddl_foodAnalyst" runat="server" Width="150px"></asp:DropDownList>
                             &nbsp;<span style="font-size:small";><a href="Lab_Employee.aspx">Click Here</a> to add Food Analyst/Authorised Signatory</span>  <br />
                                  <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator6" Display="Dynamic"
                                            ValidationGroup="gp1" ControlToValidate="ddl_foodAnalyst" InitialValue="0"
                                            CssClass="Error" ErrorMessage=" Select Food Analyst/Lab Incharge"></asp:RequiredFieldValidator>
                         </td>
                      <%--  <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Food Analyst Designation
                        </td>
                        <td style="width: 25%;" align="left">
                           <<asp:TextBox ID="txt_FoodAnDesignation" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddl_FoodAnDesignation" runat="server"></asp:DropDownList>
                        </td>--%>
                    </tr>
                    <tr>
                        <td id="Col_Diff" runat="server" align="left" style="width: 50%; font-weight: bold;
                            font-size: x-small;" colspan="2">
                            <marquee behavior="alternate" scrollamount="2">
                                              This Sample is pending since&nbsp;
                                             <asp:Label runat="server" ID="lbl_Diff"></asp:Label>&nbsp;day(s).</marquee>
                        </td>
                        <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Sample Description
                            <%--Product(s)--%>
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:Label runat="server" ID="lbl_Products"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold">
                            Expected Analysis Start Date
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:Label ID="lblExpStartDate" runat="server"></asp:Label>&nbsp;
                        </td>
                        <td align="left" style="width: 25%; font-weight: bold">
                            Expected Analysis End Date
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:Label ID="lblExpEndDate" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table width="100%">
                                <tr>
                                    <td align="left" style="width: 23.6%; font-weight: bold">
                                        Actual Analysis Start Date &nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 28%;" align="left">
                                        <asp:TextBox ID="txt_AnaStartDT" onkeypress="return false;" onPaste="return false"
                                            runat="server" Width="99%" OnTextChanged="txt_AnaStartDT_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        <asp:Label ID="lblAnaStartDt" runat="server" Visible="false" Text="Actual Analysis Start date should be Equal or greater than Sample Receipt Date"
                                            CssClass="Error"></asp:Label>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="WatermarkExtender3"
                                            runat="server" TargetControlID="txt_AnaStartDT" WatermarkText="Enter Analysis Start Date">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender1" OnClientDateSelectionChanged="checkDategreater"
                                            runat="server" Format="dd/MM/yyyy" TargetControlID="txt_AnaStartDT" PopupButtonID="img1">
                                        </cc1:CalendarExtender>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" Display="Dynamic"
                                            ValidationGroup="gp1" ControlToValidate="txt_AnaStartDT" CssClass="Error" ErrorMessage="Date Required"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" style="width: 24.8%; font-weight: bold">
                                        &nbsp;Actual Analysis End Date &nbsp;<span style="color: Red">*</span>
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        <asp:TextBox runat="server" ID="txt_AnaEndDT" onkeypress="return false;" Width="99%"
                                            onPaste="return false" OnTextChanged="txt_AnaEndDT_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        <asp:Label ID="lblAnaEndDt" runat="server" Visible="false" Text="Actual Analysis End date should be Equal or greater than Actual Analysis Start Date"
                                            CssClass="Error"></asp:Label>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                            runat="server" TargetControlID="txt_AnaEndDT" WatermarkText="Enter Analysis End Date">
                                        </cc1:TextBoxWatermarkExtender>
                                        <cc1:CalendarExtender ID="CalendarExtender2" OnClientDateSelectionChanged="checkDategreater"
                                            runat="server" Format="dd/MM/yyyy" TargetControlID="txt_AnaEndDT" PopupButtonID="img2">
                                        </cc1:CalendarExtender>
                                        <br />
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" Display="Dynamic"
                                            ValidationGroup="gp1" ControlToValidate="txt_AnaEndDT" CssClass="Error" ErrorMessage="Date Required"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold">
                            &nbsp;Remarks/Opinion&nbsp;<span style="color: Red">*</span>
                        </td>
                        <td style="width: 25%;" align="left">
                            <asp:TextBox ID="txt_Remarks" MaxLength="900" TextMode="MultiLine" Width="99%" ToolTip="Please enter remarks here, Maximum 300 characters"
                                runat="server"></asp:TextBox>
                                                  <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender5"
                                runat="server" TargetControlID="txt_Remarks" WatermarkText="Enter Remarks">
                            </cc1:TextBoxWatermarkExtender>
                             <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" Display="Dynamic"
                              ValidationGroup="gp1" ControlToValidate="txt_Remarks" CssClass="Error" ErrorMessage="Enter the Remarks"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <%--<tr>
                <td align="left" style="width: 25%; font-weight: bold">
                    &nbsp;Attach Test Report &nbsp;<span style="color: Red">*</span>
                </td>
                <td style="width: 25%;" align="left">
                    <asp:FileUpload runat="server" ID="fileupload" Width="200px" Height="25px" />
                    <asp:Button runat="server" ID="btn_Upload" CssClass="button" Width="75px" ValidationGroup="gp2"
                        Text="Attach" OnClick="btn_Upload_Click" />
                    <asp:HyperLink runat="server" Text="View Report" Font-Size="X-Small" Font-Names="tahoma"
                        ForeColor="#3B5998" Font-Bold="True" ID="hypDoc" Visible="false"></asp:HyperLink>&nbsp;&nbsp;
                    <asp:LinkButton runat="server" ID="lnk_DeleteFile" Visible="false" Text="Remove File"
                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                        OnClick="lnk_DeleteFile_Click"></asp:LinkButton><br />
                    <asp:RegularExpressionValidator runat="server" ID="revd" ControlToValidate="fileupload"
                        Font-Size="X-Small" ErrorMessage="File type not supported, Only doc,xls,pdf and txt files can be uploaded."
                        ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"></asp:RegularExpressionValidator>
                </td>
                <td align="left" style="width: 25%; font-weight: bold">
                    &nbsp;&nbsp;Report Date &nbsp;<span style="color: Red">*</span>
                </td>
                <td style="width: 25%;" align="left">
                    <asp:TextBox ID="txt_ResultDeclarationDT" Width="99%" onkeypress="return false;"
                        onPaste="return false" runat="server"></asp:TextBox>
                    <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                        runat="server" TargetControlID="txt_ResultDeclarationDT" WatermarkText="Enter Report Date">
                    </cc1:TextBoxWatermarkExtender>
                    <cc1:CalendarExtender ID="CalendarExtender3" OnClientDateSelectionChanged="checkDategreater"
                        runat="server" Format="dd/MM/yyyy" TargetControlID="txt_ResultDeclarationDT"
                        PopupButtonID="img3">
                    </cc1:CalendarExtender>
                    <br />
                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" Display="Dynamic"
                        ValidationGroup="gp1" ControlToValidate="txt_ResultDeclarationDT" CssClass="Error"
                        ErrorMessage="Date Required"></asp:RequiredFieldValidator>
                </td>
            </tr>--%>
                    <tr>
                        <td colspan="4" style="font-weight: bold; font-size: x-small;">
                            <marquee scrollamount="3" style="color: Red; font-family: Tahoma" behavior="alternate">
    Please DO NOT  enter any special characters such as µ , ° (degree) they might cause an error and your data will not be saved. 
    </marquee>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="border-style: solid none none none; border-width: 1px; border-color: #838B8B">
                            <asp:GridView ID="GVLabPFA" runat="server" Width="100%" AutoGenerateColumns="False"
                                ShowFooter="True" CssClass="mGrid1" PagerStyle-CssClass="pgr" OnRowDataBound="GVLabPFA_RowDataBound"
                                OnRowCommand="GVLabPFA_RowCommand" OnRowEditing="GVLabPFA_RowEditing" DataKeyNames="UnId"
                                OnRowCancelingEdit="GVLabPFA_RowCancelingEdit" OnRowUpdating="GVLabPFA_RowUpdating">
                                <Columns>
                                    <asp:TemplateField HeaderText="Parameter Tested">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_PmTest" runat="server" Visible="false">0</asp:Label>
                                            <asp:Label ID="lbl_PmTest1" Text='<%#Eval("ParamTested") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtParameter" runat="server" Width="100px" Text='<%#Eval("ParamTested") %>'></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="ReqValParam" ErrorMessage="Required Field" runat="server"
                                                ControlToValidate="txtParameter" Display="Dynamic" ValidationGroup="EditItem">
                                            </asp:RequiredFieldValidator>
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtParamTested" runat="server"></asp:TextBox>
                                            <br />
                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldValparam" runat="server"
                                                ControlToValidate="txtParamTested" ErrorMessage="Required Field" Display="Dynamic"></asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                        <ItemStyle Width="20%" HorizontalAlign="Center" />
                                        <FooterStyle Width="20%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="FSS/DGCHS Value">
                                        <ItemTemplate>
                                            <asp:Label ID="labeEmailid" runat="server" Visible="false">0</asp:Label>
                                            <asp:Label ID="lblName" Text='<%#Eval("PFAValue") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtFssVal" runat="server" Width="100px" Text='<%#Eval("PFAValue") %>'>
                                            </asp:TextBox>
                                            <asp:RequiredFieldValidator ID="ReqFssVal" ErrorMessage="Required Field" runat="server"
                                                ControlToValidate="txtFssVal" Display="Dynamic" ValidationGroup="EditItem">
                                            </asp:RequiredFieldValidator>
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtPFAVAlue1" runat="server" Width="100px"></asp:TextBox>
                                            <br />
                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVarterl122" runat="server"
                                                ControlToValidate="txtPFAVAlue1" ErrorMessage="Required Field" Display="Dynamic"></asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <HeaderStyle Width="15%" HorizontalAlign="Center" />
                                        <ItemStyle Width="15%" HorizontalAlign="Center" />
                                        <FooterStyle Width="15%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Method">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMethod" Text='<%#Eval("Method") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEditMethod" runat="server" Width="100px" Text='<%#Eval("Method") %>'></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="ReqEditMethod" ErrorMessage="Required Field" runat="server"
                                                ControlToValidate="txtEditMethod" Display="Dynamic" ValidationGroup="EditItem">
                                            </asp:RequiredFieldValidator>
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtMethod" runat="server"></asp:TextBox>
                                            <br />
                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVarterl1" runat="server"
                                                ControlToValidate="txtMethod" ErrorMessage="Required Field" Display="Dynamic"></asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                        <ItemStyle Width="20%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Result Value">
                                        <ItemTemplate>
                                            <asp:Label ID="label5" runat="server" Visible="false">0</asp:Label>
                                            <asp:Label ID="lblCity" Text='<%#Eval("Result") %>' runat="server" Width="60px"></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEditResult" Width="100px" runat="server" Text='<%#Eval("Result") %>'></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="ReqEditResult" ErrorMessage="Required Field" runat="server"
                                                ControlToValidate="txtEditResult" Display="Dynamic" ValidationGroup="EditItem">
                                            </asp:RequiredFieldValidator>
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtResult1" runat="server"></asp:TextBox>
                                            <br />
                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFiel456dVal1" runat="server"
                                                ControlToValidate="txtResult1" ErrorMessage="Required Field" Display="Dynamic"></asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <HeaderStyle Width="10%" HorizontalAlign="Center" />
                                        <ItemStyle Width="10%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remarks">
                                        <ItemTemplate>
                                            <asp:Label ID="label4" runat="server" Visible="false">0</asp:Label>
                                            <asp:Label ID="lblDesignamtion" Text='<%#Eval("Remark") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEditRmk" Width="100px" runat="server" Text='<%#Eval("Remark") %>'></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="ReqEditRmk" ErrorMessage="Required Field" runat="server"
                                                ControlToValidate="txtEditRmk" Display="Dynamic" ValidationGroup="EditItem">
                                            </asp:RequiredFieldValidator>
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine"></asp:TextBox>
                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldremarks" runat="server"
                                                ControlToValidate="txtRemark" ErrorMessage="Required Field" Display="Dynamic"></asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                        <ItemStyle Width="20%" HorizontalAlign="Center" />
                                        <FooterStyle Width="20%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Text="Delete" ForeColor="#3B5998" Font-Size="X-Small" Font-Bold="True"
                                                OnClientClick="return confirm('Are you sure you want to Delete?')" CommandArgument='<%#Eval("SamID")%>'></asp:LinkButton>||
                                            <asp:LinkButton ID="btnEdit" Text="Edit" runat="server" CommandName="Edit" ForeColor="#3B5998" Font-Size="X-Small"  Font-Bold="True" />
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:LinkButton ID="btnUpdate" Text="Update" runat="server" CommandName="Update" ForeColor="#3B5998" Font-Size="X-Small" Font-Bold="True"
                                                ValidationGroup="EditItem" />||
                                            <asp:LinkButton ID="btnCancel" Text="Cancel" runat="server" CommandName="Cancel" ForeColor="#3B5998" Font-Size="X-Small" Font-Bold="True"/>
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:Button ID="btnAOpersonAdd" ValidationGroup="RCMCBank" Width="80px" runat="server" CssClass="button" Text="Add"
                                                OnClick="btnAOpersonAdd_Click" />
                                        </FooterTemplate>
                                        <HeaderStyle Width="25%" HorizontalAlign="Center" />
                                        <ItemStyle Width="25%" HorizontalAlign="Center" />
                                        <FooterStyle Width="25%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle Wrap="true" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
                <table width="100%" align="center" border="0">
                    <tr>
                        <td>
                            <table id="tblMsg" runat="server" visible="false" width="100%">
                                <tr>
                                    <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="ER_DIV" visible="false" style="border: 1px solid #FF3399;
                                                background-color: #FFCCFF; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                font-weight: bold; color: #CC0066;">
                                                <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                            </div>
                                        </div>
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                                background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                font-weight: bold; color: #006400;">
                                                <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label><br />
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="font-weight: bold;" align="center">
                            <%--<asp:Button runat="server" ID="btn_ResultAnalysis" Text="Analyze Result" CssClass="button"
                    Width="170px" OnClick="btn_ResultAnalysis_Click" />--%>
                            &nbsp;Analysis Result &nbsp;<span style="color: Red">*</span> &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:DropDownList
                                ID="drpdwn_Result" runat="server" Width="20%">
                                <asp:ListItem Selected="True" Value="0" Text="-Select-"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Pass"></asp:ListItem>
                                <asp:ListItem Value="2" Text="Fail"></asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator5" Display="Dynamic"
                                ValidationGroup="gp1" ControlToValidate="drpdwn_Result" InitialValue="0" CssClass="Error"
                                ErrorMessage="Please select test result ."></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 100%">
                            <asp:Button runat="server" ID="btn_Submit" ValidationGroup="gp1" Text="Preview and Submit" CssClass="button"
                                OnClick="btn_Submit_Click" />
                            &nbsp;&nbsp;<asp:Button runat="server" ID="btn_Cancel" Text="Cancel" CssClass="button"
                                OnClick="btn_Cancel_Click" Width="80px" />
                        </td>
                    </tr>
                </table>
          
    </fieldset>
    <%--OPEN Altaf 13-12-2012--%>
    <%--<fieldset runat="server" id="Fieldset2" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend runat="server" id="legend" style="margin: 0;"></legend>
        <asp:DataList runat="server" ID="dtlst1" Width="100%" OnItemDataBound="dtlst1_ItemDataBound">
            <ItemTemplate>
                <div style="width: 100%; background-color: #3B5998; height: 25px; vertical-align: middle;">
                    &nbsp;&nbsp;
                    <asp:Label runat="server" ID="lbl_Heading" ForeColor="WhiteSmoke" Text='<%#Bind("TestSubCategoryName") %>'
                        Font-Bold="True" Font-Size="Smaller" Font-Names="Tahoma"></asp:Label>
                    <asp:Label runat="server" ID="lbl_TestCat" Text='<%#Bind("TestSubCategoryName") %>'
                        Visible="false"></asp:Label>
                </div>
                <asp:GridView CssClass="mGridP" Width="99%" AutoGenerateColumns="False" PageSize="1000"
                    runat="server" ID="grd_TestParameters" EmptyDataText="No Chemical Test Parameter(s) Are Available For This Product Category!">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label ID="lblSr" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false" HeaderText="Parameter Category">
                            <ItemTemplate>
                                <asp:Label ID="lblTestSubCat" Text='<%#Bind("TestSubCategoryName") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Parameter Name">
                            <ItemTemplate>
                                &nbsp;<asp:Label ID="lblTestParam" Text='<%#Bind("TestParametersName") %>' runat="server"></asp:Label><asp:HiddenField
                                    ID="hdnDiscipline" runat="server" Value='<%#Bind("Discipline")%>' />
                                <asp:HiddenField ID="hdnTestSubCatCode" runat="server" Value='<%#Bind("TestSubCategoryCode")%>' />
                                <asp:HiddenField ID="hdnTestParamCode" runat="server" Value='<%#Bind("TestParamCode")%>' />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="21%" />
                            <ItemStyle HorizontalAlign="Left" Width="21%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Standard Value">
                            <ItemTemplate>
                                &nbsp;<asp:Label ID="lblStandardVal" Text='<%#Bind("StandardValue") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Method">
                            <ItemTemplate>
                                &nbsp;<asp:Label ID="lblTestMethod" Text='<%#Bind("TestMethod") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Result Value">
                            <ItemTemplate>
                                &nbsp;<asp:TextBox ID="txtResultValue" runat="server" onkeypress="return isNumKey(event);"></asp:TextBox><cc1:TextBoxWatermarkExtender
                                    WatermarkCssClass="TextWatermarkCss" ID="WatermarkExtender1" runat="server" TargetControlID="txtResultValue"
                                    WatermarkText="Enter Result Value">
                                </cc1:TextBoxWatermarkExtender>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Remark">
                            <ItemTemplate>
                                &nbsp;<asp:TextBox ID="txtRemark" runat="server"></asp:TextBox><cc1:TextBoxWatermarkExtender
                                    WatermarkCssClass="TextWatermarkCss" ID="WatermarkExtender2" runat="server" TargetControlID="txtRemark"
                                    WatermarkText="Enter Remark">
                                </cc1:TextBoxWatermarkExtender>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle CssClass="pgr" />
                </asp:GridView>
            </ItemTemplate>
        </asp:DataList>
    </fieldset>
    
    <fieldset runat="server" id="Fieldset11" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend runat="server" id="legend1" style="margin: 0;"></legend>
        <asp:DataList runat="server" ID="dtlst11" Width="100%" OnItemDataBound="dtlst11_ItemDataBound">
            <ItemTemplate>
                <div style="width: 100%; background-color: #3B5998; height: 25px; vertical-align: middle;">
                    &nbsp;&nbsp;
                    <asp:Label runat="server" ID="lbl_Heading1" ForeColor="WhiteSmoke" Text='<%#Bind("TestSubCategoryName") %>'
                        Font-Bold="True" Font-Size="Smaller" Font-Names="Tahoma"></asp:Label>
                    <asp:Label runat="server" ID="lbl_TestCat1" Text='<%#Bind("TestSubCategoryName") %>'
                        Visible="false"></asp:Label>
                </div>
                <asp:GridView CssClass="mGridP" Width="99%" AutoGenerateColumns="False" PageSize="1000"
                    runat="server" ID="grd_TestParameters1" EmptyDataText="No Biological Test Parameter(s) Are Available For This Product Category!">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label ID="lblSr1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false" HeaderText="Parameter Category">
                            <ItemTemplate>
                                <asp:Label ID="lblTestSubCat1" Text='<%#Bind("TestSubCategoryName") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Parameter Name">
                            <ItemTemplate>
                                &nbsp;<asp:Label ID="lblTestParam1" Text='<%#Bind("TestParametersName") %>' runat="server"></asp:Label><asp:HiddenField
                                    ID="hdnDiscipline1" runat="server" Value='<%#Bind("Discipline")%>' />
                                <asp:HiddenField ID="hdnTestSubCatCode1" runat="server" Value='<%#Bind("TestSubCategoryCode")%>' />
                                <asp:HiddenField ID="hdnTestParamCode1" runat="server" Value='<%#Bind("TestParamCode")%>' />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="21%" />
                            <ItemStyle HorizontalAlign="Left" Width="21%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Standard Value">
                            <ItemTemplate>
                                &nbsp;<asp:Label ID="lblStandardVal1" Text='<%#Bind("StandardValue") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Method">
                            <ItemTemplate>
                                &nbsp;<asp:Label ID="lblTestMethod1" Text='<%#Bind("TestMethod") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Result Value">
                            <ItemTemplate>
                                &nbsp;<asp:TextBox ID="txtResultValue1" runat="server"></asp:TextBox>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Remark">
                            <ItemTemplate>
                                &nbsp;<asp:TextBox ID="txtRemark1" runat="server"></asp:TextBox>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle CssClass="pgr" />
                </asp:GridView>
            </ItemTemplate>
        </asp:DataList>
    </fieldset>--%>
    <%--CLOSE Altaf 13-12-2012--%>
    <%-- To preview before final submit of the details. --%>
    <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:Panel ID="PanelModal" Height="600px" Width="900px" runat="server" Style="cursor: move;
                        background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto;
                        text-align: center;">
                        <div id="lablingRag" style="background-color: #3B5998; color: White;">
                            <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                                padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0; color :White;">Laboratory Result Detail(s)</legend>
    
                <table width="100%" cellpadding="0" cellspacing="0" class="imagetable" id="Table1"
                    runat="server">
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold; color :White ;">
                            &nbsp;Sample ID
                            
                        </td>
                        <td style="width: 25%;color :White ;" align="left" >
                            <asp:Label runat="server" ID="lblSampIdPrvw"></asp:Label>
                              <asp:HiddenField id="hdnpopup" runat ="server" ></asp:HiddenField>
                        </td>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            &nbsp;Lab ID
                        </td>
                        <td style="width: 25%;color :White ;" align="left">
                            <asp:Label runat="server" ID="lblLabIdPrvw"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            &nbsp;Sample Receipt Date
                        </td>
                        <td style="width: 25%;color :White;" align="left">
                            <asp:Label runat="server" ID="lblSmplRecDatePrvw"></asp:Label>
                        </td>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            &nbsp;Mode Of Dispatch
                        </td>
                        <td style="width: 25%;color :White;" align="left">
                            <asp:Label runat="server" ID="lblModPrvw"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            &nbsp;Type of Packing
                        </td>
                        <td style="width: 25%;color :White;" align="left">
                            <asp:Label runat="server" ID="lblTypeofpckPrvw"></asp:Label>
                        </td>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            &nbsp;Packing Condition
                        </td>
                        <td style="width: 25%;color :White;" align="left">
                            <asp:Label runat="server" ID="lblPckConPrvw"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            &nbsp;Sample Condition
                        </td>
                        <td style="width: 25%;color :White;" align="left">
                            <asp:Label runat="server" ID="lblSmplConPrvw"></asp:Label>
                        </td>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            &nbsp;Lab Code No.
                        </td>
                        <td style="width: 25%;color :White;" align="left">
                            <asp:Label runat="server" ID="lblLabCdeNo"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            &nbsp;Documents Attached :
                        </td>
                        <td style="width: 75%;" align="left" colspan="3">
                            <asp:GridView runat="server" ID="GV_DocAttachedPreview" ShowFooter="false" ShowHeader="false" AutoGenerateColumns="false"
                                BorderStyle="None"   OnRowDataBound="GV_Docs_RowDataBound" GridLines="None" EmptyDataText="No Documents has beeen forwarded with this sample..!!!">
                                <EmptyDataRowStyle HorizontalAlign="Left" />
                                <Columns>
                                    <asp:TemplateField ItemStyle-BorderStyle="None" FooterStyle-BorderStyle="None" ControlStyle-BorderStyle="None"
                                        HeaderStyle-BorderStyle="None">
                                        <ItemTemplate>
                                            <asp:HyperLink ID="hyp_Docs" Target="_blank" Font-Size="X-Small" Font-Names="tahoma"
                                                ForeColor="#3B5998" Font-Bold="True" runat="server" Text='<%# Bind("Doc_Name") %>'></asp:HyperLink>
                                            <asp:HiddenField ID="Hdn_Docs" runat="server" Value='<%# Bind("DOC_ID")%>' />
                                        </ItemTemplate>
                                        <HeaderStyle BorderStyle="None"></HeaderStyle>
                                        <ItemStyle BorderStyle="None" BackColor ="White"></ItemStyle>
                                    </asp:TemplateField>
                                </Columns>
                                <FooterStyle BorderStyle="None" />
                                <HeaderStyle BorderStyle="None" />
                                <AlternatingRowStyle BorderStyle="None" />
                                
                            </asp:GridView>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            &nbsp;Sample Description
                            <%--Product(s)--%>
                        </td>
                        <td style="width: 75%;color :White;" align="left" colspan="3">
                            <asp:Label runat="server" ID="lblSmplDescPrvw"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            Expected Analysis Start Date
                        </td>
                        <td style="width: 25%;color :White;" align="left">
                            <asp:Label ID="lblExpanSDatePrw" runat="server"></asp:Label>&nbsp;
                        </td>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            Expected Analysis End Date
                        </td>
                        <td style="width: 25%;color :White;" align="left">
                            <asp:Label ID="lblExpanEndDatePrw" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>  
                    <td align="left" style="width: 25%; font-weight: bold;color :White;">
                                        Actual Analysis Start Date &nbsp;
                                    </td>
                                    <td style="width: 25%;color :White;" align="left">
                                    <asp:Label ID ="lblAnalysisStartDate" runat ="server" ></asp:Label>                                       
                                        
                                    </td>
                                    <td align="left" style="width: 25%; font-weight: bold;color :White;">
                                        &nbsp;Actual Analysis End Date &nbsp;
                                    </td>
                                    <td style="width: 25%;color :White;" align="left">
                                         <asp:Label ID ="lblAnalysisEndDate" runat ="server" ></asp:Label>   
                                    </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 25%; font-weight: bold;color :White;">
                            &nbsp;Remarks (If Any)
                        </td>
                        <td style="width: 75%;color :White;" align="left" colspan ="3">
                        <asp:Label ID ="lblFinalRemarks" runat ="server" ></asp:Label>  
                            
                        </td>
                    </tr>
                   <tr>
                        <td colspan="4" style="border-style: solid none none none; border-width: 1px; border-color: #838B8B">
                            <asp:GridView ID="Gv_TestPrmPreview" runat="server" Width="100%" AutoGenerateColumns="False"
                               CssClass="mGrid1" PagerStyle-CssClass="pgr">
                                <Columns>
                                    <asp:TemplateField HeaderText="Parameter Tested">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_PmTest1" Text='<%#Eval("ParamTested") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                       <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                        <ItemStyle Width="20%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="FSS/DGCHS Value">
                                        <ItemTemplate>
                                            <asp:Label ID="lblName" Text='<%#Eval("PFAValue") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" HorizontalAlign="Center" />
                                        <ItemStyle Width="15%" HorizontalAlign="Center" />                                      
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Method">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMethod" Text='<%#Eval("Method") %>' runat="server"></asp:Label>
                                        </ItemTemplate>                                       
                                        <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                        <ItemStyle Width="20%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Result Value">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCity" Text='<%#Eval("Result") %>' runat="server" Width="60px"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" HorizontalAlign="Center" />
                                        <ItemStyle Width="10%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remarks">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDesignamtion" Text='<%#Eval("Remark") %>' runat="server"></asp:Label>
                                        </ItemTemplate>                                        
                                        <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                        <ItemStyle Width="20%" HorizontalAlign="Center" />                                       
                                    </asp:TemplateField>                                   
                                </Columns>
                              
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
                <table width="100%" align="center" border="0">
                    <tr>
                        <td style="font-weight: bold; width:50%; color :White;" align ="right" >
                             &nbsp;Analysis Result: &nbsp;&nbsp;&nbsp;
                        </td>
                        <td style="font-weight: bold; width:50%" align ="left">
                            <asp:Label ID="lblAnalysisResult" runat ="server" Font-Size="Medium" Font-Bold ="true" ></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 100%" colspan ="2">
                                                    <asp:Button runat="server" ID="btn_Finalsubmit" ValidationGroup="gp1" Text="Submit" CssClass="button"
                                OnClick="btn_Finalsubmit_Click" Width="80px" />
                            &nbsp;&nbsp;<asp:Button runat="server" ID="btn_FinalCancel" Text="Cancel" CssClass="button"
                                OnClick="btn_FinalCancel_Click" Width="80px" />
                        </td>
                    </tr>
                </table>           
    </fieldset>
                        </div>
                    </asp:Panel>
                    <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="hdnpopup" PopupControlID="PanelModal"
                        DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize" BackgroundCssClass="modalBackground"
                        Drag="false">
                    </cc1:ModalPopupExtender>
                </div>
            </td>
        </tr>
        <asp:HiddenField ID="hdnBoE" runat="server" />
        <asp:HiddenField ID="hdnItem" runat="server" />
         <asp:HiddenField ID="hdnAOID" runat="server" />
        <asp:HiddenField ID="hdnCID" runat="server" />
         <asp:HiddenField ID="hdnCFS" runat="server" />
        <asp:HiddenField ID="hdnCustom" runat="server" />
        <asp:HiddenField ID="hdnBoEDate" runat="server" />
         <asp:HiddenField ID="hdniecode" runat="server" />
    </table>
</asp:Content>
