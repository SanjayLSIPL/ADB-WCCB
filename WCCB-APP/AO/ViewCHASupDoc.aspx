<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="ViewCHASupDoc.aspx.cs" Inherits="AO_ViewCHASupDoc" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">

    <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>

    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script>

    <script type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate < new Date().setHours(0, 0, 0, 0)) {
                alert("You can not assign Past  Date !");
                sender._selectedDate = new Date();
                // set the date back to the current date
                sender._textbox.set_Value(sender._selectedDate.format(sender._format))

            }
            var dt = new Date();
            dt.setDate(dt.getDate() + 7);

            if (sender._selectedDate > dt) {
                alert("You can not assign this  Date !");
                sender._selectedDate = new Date();
                // set the date back to the current date
                sender._textbox.set_Value(sender._selectedDate.format(sender._format))

            }
        }
    </script>
     <cc1:ToolkitScriptManager ID="scripmanager" runat="server"></cc1:ToolkitScriptManager>
    <fieldset runat="server" id="fld" class="login">
        <legend>Supporting Document(s) </legend>
    <asp:GridView ID="GVDoclist" runat="server" Width="100%" AutoGenerateColumns="False"
                        CssClass="mGrid1" OnRowDataBound="GVDoclist_RowDataBound" 
                        DataKeyNames="DocID" EmptyDataText="No Document(s) Uploaded" EmptyDataRowStyle-HorizontalAlign="Center">


                        <Columns>
                            <asp:TemplateField HeaderText="ConsignmentID">
                                <ItemTemplate>

                                    <asp:Label ID="ConsignmentID" Text='<%#Eval("ConsignmentID") %>' runat="server"></asp:Label>
                                </ItemTemplate>

                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CFSLocation">
                                <ItemTemplate>

                                    <asp:Label ID="CFSLocation" Text='<%#Eval("CFSLocation") %>' runat="server"></asp:Label>
                                </ItemTemplate>

                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Document Name">
                                <ItemTemplate>

                                    <asp:Label ID="DocName" Text='<%#Eval("DocName") %>' runat="server"></asp:Label>
                                </ItemTemplate>

                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>




                            <asp:TemplateField HeaderText="Document">
                                <ItemTemplate>

                                    <asp:HiddenField ID="hdnDocumentPath" runat="server" Value='<%#Eval("DocumentPath") %>' />
                                    <asp:HiddenField ID="DocID" runat="server" Value='<%#Eval("DocID") %>' />
                                    <asp:HyperLink ID="lnkFile" runat="server" Target="_blank" Text="View Document" Font-Size="X-Small" ForeColor="#3B5998" Font-Bold="true" Font-Names="tahoma"></asp:HyperLink>
                                </ItemTemplate>



                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                                <FooterStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                           
                        </Columns>
                        <RowStyle Wrap="true" />
                    </asp:GridView>

        </fieldset>

    <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;"><asp:RadioButtonList ID="rdlActionList"  runat="server" RepeatDirection="Horizontal" Height="20px" Width="420px" OnSelectedIndexChanged="rdlActionList_SelectedIndexChanged" AutoPostBack="True">
                                    <asp:ListItem Text="RE-ASSIGN INSPECTOR" Value="1"  Selected="True"></asp:ListItem>
                                     <asp:ListItem Text="SEEK CLARIFICATION" Value="2"></asp:ListItem>
                                    
                                </asp:RadioButtonList></legend>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr  runat="server" id="TrAssDate">
                            <td class="bold" style="border: 1px solid #C0C0C0; width: 25%; height: 25px;">
                                &nbsp; &nbsp; Inspection Officer
                                &nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp; &nbsp;<asp:DropDownList Width="150px" runat="server" ID="drp_Inspectors">
                                </asp:DropDownList>
                                <br />
                                &nbsp; &nbsp
                            </td>
                            <td class="bold" style="border-style: solid solid solid none; border-width: 1px;
                                height: 25px; border-color: #C0C0C0; width: 25%;">
                                &nbsp; &nbsp; Appointment Date &nbsp;<font size="1" color="red">*</font>
                               
                            </td>
                            <td style="border-style: solid solid solid none; vertical-align: middle; border-width: 1px;
                                border-color: #C0C0C0; height: 25px; width: 25%;">
                                &nbsp;&nbsp;
                                <asp:TextBox runat="server" CssClass="validate[disable_past_dates]" onkeypress="return false;" onpaste="return false;" onkeyup="return false;" onkeydown="return false;"
                                    Width="180px" ID="txt_AppntDT"></asp:TextBox><br />
                                &nbsp;&nbsp;
                             
                                <cc1:CalendarExtender runat="server" ID="cal" Format="dd/MM/yyyy" TargetControlID="txt_AppntDT" OnClientDateSelectionChanged="checkDate">
                                   
                                </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr  runat="server" id="TrApptime">
                            <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                height: 25px; border-color: #C0C0C0; width: 25%;">
                                &nbsp; &nbsp; Appointment Time From &nbsp;<font size="1" color="red">*</font>
                               
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp;
                                <asp:DropDownList Width="50px" ID="drpHHFrom" runat="server">
                                    <asp:ListItem Text="01" Value="01"></asp:ListItem>
                                    <asp:ListItem Text="02" Value="02"></asp:ListItem>
                                    <asp:ListItem Text="03" Value="03"></asp:ListItem>
                                    <asp:ListItem Text="04" Value="04"></asp:ListItem>
                                    <asp:ListItem Text="05" Value="05"></asp:ListItem>
                                    <asp:ListItem Text="06" Value="06"></asp:ListItem>
                                    <asp:ListItem Text="07" Value="07"></asp:ListItem>
                                    <asp:ListItem Text="08" Value="08"></asp:ListItem>
                                    <asp:ListItem Text="09" Value="09"></asp:ListItem>
                                    <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                    <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                    <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList Width="50px" ID="drpMMfrom" runat="server">
                                    <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                    <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                    <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                    <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList Width="50px" ID="drpAPfrom" runat="server">
                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp; &nbsp; Appointment Time To &nbsp;<font size="1" color="red">*</font>
                               
                            </td>
                            <td style="width: 25%; border-style: none solid solid none; height: 25px; border-width: 1px;
                                border-color: #C0C0C0;">
                                &nbsp;
                                <asp:DropDownList Width="50px" ID="drpHHto" runat="server">
                                    <asp:ListItem Text="01" Value="01"></asp:ListItem>
                                    <asp:ListItem Text="02" Value="02"></asp:ListItem>
                                    <asp:ListItem Text="03" Value="03"></asp:ListItem>
                                    <asp:ListItem Text="04" Value="04"></asp:ListItem>
                                    <asp:ListItem Text="05" Value="05"></asp:ListItem>
                                    <asp:ListItem Text="06" Value="06"></asp:ListItem>
                                    <asp:ListItem Text="07" Value="07"></asp:ListItem>
                                    <asp:ListItem Text="08" Value="08"></asp:ListItem>
                                    <asp:ListItem Text="09" Value="09"></asp:ListItem>
                                    <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                    <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                    <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList Width="50px" ID="drpMMto" runat="server">
                                    <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                    <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                    <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                    <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList Width="50px" ID="drpAPto" runat="server">
                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr runat="server" id="TrAssRemark">
                            <td class="bold" style="width: 25%; border-style: none solid solid solid; height: 30px;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp; &nbsp; Remarks &nbsp;<font size="1" color="red">*</font>
                               
                            </td>
                            <td colspan="3" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0;">
                                <asp:TextBox runat="server" ID="txt_Remarks" Width="99%" TextMode="MultiLine" Height="25px"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkTXTCIEMail" runat="server" Enabled="True"
                                    TargetControlID="txt_Remarks" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                </cc1:TextBoxWatermarkExtender>
                               
                            </td>
                        </tr>

                         <tr runat="server" id="TrClrs" visible="false">
                            <td class="bold" style="width: 25%; border-style: none solid solid solid; height: 30px;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp; &nbsp; Remarks &nbsp;<font size="1" color="red">*</font>
                               
                            </td>
                            <td colspan="3" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0;">
                                <asp:TextBox runat="server" ID="txtClrRemark" Width="99%" TextMode="MultiLine" Height="25px" ></asp:TextBox>
                                
                               
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #003300;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" style="border-style: none solid solid solid; height: 25px;
                                border-width: 1px; border-color: #C0C0C0">
                                <asp:Button runat="server" ID="btn_Submit" Width="60px" CssClass="button" Text="ASSIGN"
                                    OnClick="btn_Submit_Click"  OnClientClick="return ShowSendingProgress('D');"  />
                                   &nbsp;&nbsp;
                                                                <asp:Button runat="server" ID="btnClr" Width="138px" CssClass="button" Text="Sent for Clarification"
                                    OnClick="btn_Clarification_Click" Visible="false"/>
                                
                                &nbsp;&nbsp;<asp:Button runat="server" ID="Btnback" Width="60px" CssClass="button" Text="Back"  OnClick="Btnback_Click"
                                    />
                                
                            </td>
                        </tr>
                    </table>
                </fieldset>
</asp:Content>

