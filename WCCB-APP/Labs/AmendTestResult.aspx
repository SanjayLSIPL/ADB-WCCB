<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="AmendTestResult.aspx.cs" MaintainScrollPositionOnPostback="true" Inherits="Labs_AmendTestResult"
    Title="" %>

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

        function GetAlert() {
            var txtRmk = document.getElementById('<%=txtLabRmk.ClientID %>');
            if (txtRmk.value == '') {


            }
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
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <table style="width: 100%;" cellpadding="0" cellspacing="0">
        <tr>
            <td>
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
                            &nbsp;Food Analyst/Lab Incharge&nbsp;<span style="color: Red">*</span>
                        </td>
                        <td style="width: 25%;" align="left" colspan="2">
                           <asp:DropDownList ID="ddl_foodAnalyst" runat="server" Width="180px"></asp:DropDownList><br />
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
                                <%--<marquee behavior="alternate" scrollamount="2">
                                              This Sample is pending since&nbsp;
                                             <asp:Label runat="server" ID="lbl_Diff"></asp:Label>&nbsp;day(s).</marquee>--%>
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
                            <td align="left" style="width: 25%; font-weight: bold">
                                Actual Analysis Start Date &nbsp;<span style="color: Red">*</span>
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:TextBox ID="txt_AnaStartDT" onkeypress="return false;" onPaste="return false"
                                    runat="server" Width="99%"></asp:TextBox>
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
                            <td align="left" style="width: 25%; font-weight: bold">
                                &nbsp;Actual Analysis End Date &nbsp;<span style="color: Red">*</span>
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:TextBox runat="server" ID="txt_AnaEndDT" onkeypress="return false;" Width="99%"
                                    onPaste="return false"></asp:TextBox>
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
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold">
                                &nbsp;Remarks (If Any) &nbsp;<span style="color: Red">*</span>
                            </td>
                            <td style="width: 25%;" align="left">
                                <asp:TextBox ID="txt_Remarks" TextMode="MultiLine" Width="99%" ToolTip="Please Enter the Remarks."
                                    runat="server"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender5"
                                    runat="server" TargetControlID="txt_Remarks" WatermarkText="Enter Remarks">
                                </cc1:TextBoxWatermarkExtender>
                                 <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator4" Display="Dynamic"
                                    ValidationGroup="gp1" ControlToValidate="txt_Remarks" CssClass="Error" ErrorMessage="Enter the Remarks"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="font-weight: bold; font-size: x-small;">
                                <marquee scrollamount="3" style="color: Red; font-family: Tahoma" behavior="alternate">
    Please DO NOT  enter any special characters such as µ , ° (degree) they might cause an error and your data will not be saved. 
    </marquee>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <%--OPEN Altaf 13-12-2012--%>
                <table width="100%">
                    <tr>
                        <td colspan="4" style="border-style: solid none none none; border-width: 1px; border-color: #838B8B">
                            <asp:GridView ID="GVLabPFA" runat="server" Width="100%" AutoGenerateColumns="False"
                                ShowFooter="True" CssClass="mGrid1" PagerStyle-CssClass="pgr" OnRowDataBound="GVLabPFA_RowDataBound"
                                OnRowCommand="GVLabPFA_RowCommand" OnRowEditing="GVLabPFA_RowEditing" DataKeyNames="UnId"
                                OnRowCancelingEdit="GVLabPFA_RowCancelingEdit" 
                                onrowupdating="GVLabPFA_RowUpdating">
                                <Columns>
                                    <asp:TemplateField HeaderText="Parameter Tested">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_PmTest" runat="server" Visible="false">0</asp:Label>
                                            <asp:Label ID="lbl_PmTest1" Text='<%#Eval("ParamTested") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtParameter" runat="server" Text='<%#Eval("ParamTested") %>'></asp:TextBox>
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
                                            <asp:TextBox ID="txtFssVal" runat="server" Text='<%#Eval("PFAValue") %>'>
                                            </asp:TextBox>
                                            <asp:RequiredFieldValidator ID="ReqFssVal" ErrorMessage="Required Field" runat="server"
                                                ControlToValidate="txtFssVal" Display="Dynamic" ValidationGroup="EditItem">
                                            </asp:RequiredFieldValidator>
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtPFAVAlue1" runat="server"></asp:TextBox>
                                            <br />
                                            <asp:RequiredFieldValidator ValidationGroup="RCMCBank" ID="ReqFieldVarterl122" runat="server"
                                                ControlToValidate="txtPFAVAlue1" ErrorMessage="Required Field" Display="Dynamic"></asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                        <ItemStyle Width="20%" HorizontalAlign="Center" />
                                        <FooterStyle Width="20%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Method">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMethod" Text='<%#Eval("Method") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEditMethod" runat="server" Text='<%#Eval("Method") %>'></asp:TextBox>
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
                                        <FooterStyle Width="20%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Result Value">
                                        <ItemTemplate>
                                            <asp:Label ID="label5" runat="server" Visible="false">0</asp:Label>
                                            <asp:Label ID="lblCity" Text='<%#Eval("Result") %>' runat="server" Width="60px"></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEditResult" runat="server" Text='<%#Eval("Result") %>'></asp:TextBox>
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
                                        <FooterStyle Width="10%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remarks">
                                        <ItemTemplate>
                                            <asp:Label ID="label4" runat="server" Visible="false">0</asp:Label>
                                            <asp:Label ID="lblDesignamtion" Text='<%#Eval("Remark") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEditRmk" runat="server" Text='<%#Eval("Remark") %>'></asp:TextBox>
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
                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Text="Delete"
                                                OnClientClick="return confirm('Are you sure you want to Delete?')" CommandArgument='<%#Eval("SamID")%>'></asp:LinkButton>||
                                            <asp:LinkButton ID="btnEdit" Text="Edit" runat="server" CommandName="Edit" />
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:LinkButton ID="btnUpdate" Text="Update" runat="server" CommandName="Update"
                                                ValidationGroup="EditItem" />||
                                            <asp:LinkButton ID="btnCancel" Text="Cancel" runat="server" CommandName="Cancel" />
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:Button ID="btnAOpersonAdd" ValidationGroup="RCMCBank" runat="server" Text="Add"
                                                Width="80px" OnClick="btnAOpersonAdd_Click" />
                                        </FooterTemplate>
                                        <HeaderStyle Width="10%" HorizontalAlign="Center" />
                                        <ItemStyle Width="10%" HorizontalAlign="Center" />
                                        <FooterStyle Width="10%" HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle Wrap="true" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
                <%--CLOSE Altaf 13-12-2012--%>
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
                    <%--<tr id="trAnalysis" runat="server">
                        <td style="font-weight: bold;" align="center">
                            <asp:Button runat="server" ID="btn_ResultAnalysis" Text="Analyze Result" CssClass="button"
                                Width="170px" OnClick="btn_ResultAnalysis_Click" />
                        </td>
                    </tr>--%>
                    <tr id="trSubmit" runat="server">
                        <td align="center" style="width: 100%">
                            <asp:Button runat="server" ID="btn_Submit" ValidationGroup="gp1" Text="Submit" CssClass="button"
                                OnClick="btn_Submit_Click" Width="80px" />
                            &nbsp;&nbsp;<asp:Button runat="server" ID="btn_Cancel" Text="Cancel" CssClass="button"
                                OnClick="btn_Cancel_Click" Width="80px" />
                        </td>
                    </tr>
                </table>
                <table width="100%" id="tabReport" runat="server" visible="false">
                    <tr>
                        <td>
                            <fieldset>
                                <legend>Update Analysis Details</legend>
                                <table width="100%">
                                    <tr runat="server" id="TR_OLDR" visible="false">
                                        <td style="width: 20%; color: Black; font-weight: bold;">
                                            Previous Test Report
                                        </td>
                                        <td style="width: 80%;">
                                            <asp:HyperLink ID="hypPreTestRpt" Target="_blank" runat="server" Text="View" 
                                                Font-Bold="true" Font-Underline="true"></asp:HyperLink>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 20%; color: Black; font-weight: bold;">
                                            Generate New Test Report
                                        </td>
                                        <td style="width: 80%;">
                                            <asp:LinkButton ID="lnkGenRpt" runat="server" Text="HTML VERSION" Font-Underline="true" 
                                                OnClick="lnkGenRpt_Click" Font-Bold="true" OnClientClick="document.forms[0].target = '_blank';"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 30%; color: Black; font-weight: bold;">
                                            Upload New Test Report
                                        </td>
                                        <td>
                                            <asp:FileUpload ID="fileRpt" runat="server" Width="250px" />
                                            <asp:Button ID="btnUpldRpt" runat="server" Text="Upload" CssClass="button" Width="100px"
                                                OnClientClick="document.forms[0].target = '_self';" OnClick="btnUpldRpt_Click"
                                                ValidationGroup="gpRpt1" />
                                            <asp:HyperLink ID="hypViewNRpt" runat="server" Text="View" Target="_blank" Font-Underline="true"
                                                Font-Bold="true" Visible="false"></asp:HyperLink>
                                            <asp:LinkButton ID="lnkRemovePDF" Font-Underline="true" Visible="false" runat="server"
                                                OnClientClick="document.forms[0].target = '_self';" Text="DELETE PDF" Font-Size="X-Small"
                                                ForeColor="#3B5998" Font-Bold="true" Font-Names="tahoma" OnClick="lnkRemovePDF_Click"></asp:LinkButton>
                                            <asp:RequiredFieldValidator ID="reqfldReport" runat="server" ValidationGroup="gpRpt1"
                                                ErrorMessage="Select File to Upload" ControlToValidate="fileRpt">
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator Display="Dynamic" ID="regRpt" runat="server" ControlToValidate="fileRpt"
                                                ErrorMessage="File type not supported, Only pdf files can be uploaded." ValidationExpression="^.*\.(pdf|PDF)$"
                                                ValidationGroup="gpRpt1"></asp:RegularExpressionValidator>
                                           <asp:Label id="lblErrAtt" runat="server" Visible="false" CssClass="Error"></asp:Label>
                                            <asp
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 30%; color: Black; font-weight: bold;">
                                            Remark By Lab &nbsp;<span style="color: Red">*</span>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtLabRmk" runat="server" Width="250px" TextMode="MultiLine"></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" Display="Dynamic"
                                                ValidationGroup="labGp" ControlToValidate="txtLabRmk" CssClass="Error" ErrorMessage="Remark Required"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="text-align: center;">
                                            <asp:Button ID="btnSubAnalysisDtl" runat="server" Text="Submit" CssClass="button"
                                                Width="80px" ValidationGroup="labGp" OnClick="btnSubAnalysisDtl_Click" />
                                        </td>
                                    </tr>
                                         <tr>
                                        <td colspan="2" style="text-align: center;">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <table width="100%" id="tabRptMsg" runat="server" visible="false" style="border: 1px solid #FF3399;
                                                text-align: center; background-color: #FFCCFF; width: 100%; height: 20px; font-family: Tahoma;
                                                font-size: smaller; font-weight: bold; color: #CC0066;">
                                                <tr>
                                                    <td>
                                                        Please Upload New Test Report
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
