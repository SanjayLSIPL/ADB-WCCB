<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Samplesnotfitforanalysis.aspx.cs" Inherits="AO_Samplesnotfitforanalysis"
    Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
        input {
            margin-top: 0px !important;
        }
        
    </style>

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
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Sample(s) - Not Fit For Analysis</legend>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                            Click Here For Search Options
                                            <asp:Label ID="Label3" runat="server" Text=""></asp:Label>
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
                                    <tr>
                                        <td align="left">
                                            <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                                style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                                <tr style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                                    border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                                                        Consignment ID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtConsignmentID" CssClass="textEntry1" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                            runat="server" TargetControlID="txtConsignmentID" WatermarkText="ICA20110600XXXXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        HS Code
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtHSCode" runat="server"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                            runat="server" TargetControlID="txtHSCode" WatermarkText="010511XX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="color: #000000; font-weight: bold; font-size: small; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        Applied By
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtAppliedBy" runat="server" CssClass="textEntry1" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                            runat="server" TargetControlID="txtAppliedBy" WatermarkText="Company Name">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        Inspector Name
                                                    </td>
                                                    <td style="font-weight: bold; color: #000000; font-size: small; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        <asp:TextBox ID="txtInspName" CssClass="textEntry1" runat="server" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                            runat="server" TargetControlID="txtInspName" WatermarkText="Inspector Name">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="color: #000000; font-weight: bold; font-size: small; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        Bill of Entry
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="TxtBOE" runat="server" CssClass="textEntry1" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender5"
                                                            runat="server" TargetControlID="TxtBOE" WatermarkText="Bill of Entry">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                       
                                                    </td>
                                                    <td style="font-weight: bold; color: #000000; font-size: small; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        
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
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label3" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView ID="GV_Sample" CssClass="mGrid1" AutoGenerateColumns="False" AllowPaging="true"
                        PageSize="10" PagerSettings-Mode="Numeric" runat="server" OnRowDataBound="GV_Sample_RowDataBound"
                        AllowSorting="True" OnSorting="GV_Sample_Sorting" EmptyDataText="No Application found in this Bin." OnPageIndexChanging="GV_Sample_PageIndexChanging" >
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ConsignmentID [Date]" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="AppDt">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAppDt" Text='<%#Bind("AppDt")%>'></asp:Label>
                                    <%--<asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("AppDt")%>' />--%>
                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("consignmentID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Applicant" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="CHA">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCHA" Text='<%#Bind("CHA")%>'></asp:Label>
                                     <asp:HiddenField ID="HdnCFSLocation" runat="server" Value='<%#Bind("CFSLocation")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="CFS" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="VI">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCFSLocation" Text='<%#Bind("CFSLocation")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                             <%--<asp:TemplateField HeaderText="Visual Inspection By" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="VI">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblVI" Text='<%#Bind("VI")%>'></asp:Label>
                                     <asp:HiddenField ID="hdninspectorid" runat="server" Value='<%#Bind("InspOfficerID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>
                            
                            <asp:TemplateField HeaderText="Sampling Details">
                                <ItemTemplate>
                                    <asp:GridView ID="GV_SampleDetails" runat="server" AutoGenerateColumns="False" CssClass="mGrid2"
                                        EmptyDataText="No Application(s) Found..." OnRowDataBound="GV_SampleDetails_RowDataBound">
                                        <Columns>
                                             <asp:TemplateField HeaderText="Select" >
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="chk_Select" ToolTip="Select Checkbox "/>
                                     <asp:HiddenField ID="hdnConsignmentid" runat="server" Value='<%#Bind("AppID") %>' />
                                     <asp:HiddenField ID="hdnItemcode" runat="server" Value='<%#Bind("ItemCode") %>' />
                                     <asp:HiddenField ID="hdncfs" runat="server" Value='<%#Bind("CFSLocation") %>' />
                                     <asp:HiddenField ID="hdnLabID" runat="server" Value='<%#Bind("LABID") %>' />
                                     <asp:HiddenField ID="hdnSecSample" runat="server" Value='<%#Bind("SecSample") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                                             <asp:BoundField HeaderText="Product" DataField="Prd" ItemStyle-Width="35%" />
                                            <asp:BoundField HeaderText="Sample ID" DataField="SamID" ItemStyle-Width="35%" />
                                           
                                            <asp:BoundField HeaderText="Importer" DataField="Importer" ItemStyle-Width="45%" />
                                         
                                            <asp:TemplateField HeaderText="Container Number" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="VI">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblcon" Text='<%#Bind("Container")%>'></asp:Label>
                                   
                                </ItemTemplate>
                               
                            </asp:TemplateField>

                                             <asp:TemplateField HeaderText="Actions">
                                                 <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="lnk_Process" OnClick="lnk_Process_Click" Text="Generate NCC"
                                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClientClick="aspnetForm.target ='_self'" ToolTip="Generate NCC for this Sample" ></asp:LinkButton><br />
                                                    <asp:Label ID="lbl" runat="server" Text="||"></asp:Label>
                                                   <br /><asp:LinkButton runat="server" ID="LinkButton1" OnClick="lnk_ForwardSam_Click" Text="Forward Second Sample"
                                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" ToolTip="Forward Second Sample to Lab" OnClientClick="aspnetForm.target ='_self'" ></asp:LinkButton>
                                                   
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="6%" />
                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="6%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="35%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                           
                           
                           <%-- <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkAction" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" Text="View Application" OnClientClick="aspnetForm.target ='_blank';" OnClick="lnkAction_Click"></asp:LinkButton><br />
                                    <asp:LinkButton runat="server" ID="lnk_deadApp" OnClick="lnk_deadApp_Click" Text="Mark as Inactive."
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        OnClientClick="return confirm('Are you sure to mark this application as dead application?'),aspnetForm.target ='_self';"></asp:LinkButton>
                                    <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("ConsignmentID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>--%>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
                <fieldset id="fieldset" runat="server" >

                      <asp:Panel ID="pnl" runat="server">
                    <legend > <span style="font-size:15px; font-weight:bold;">Reassign Inspector </span><span style="color:red;">(Select at least one application to process)</span></legend><br />
                   
                          <br />
                     <table cellpadding="0" cellspacing="0" width="100%">
                        <tr class="trAssignInsp" >
                            <td class="bold" style="border: 1px solid #C0C0C0; width: 25%; height: 25px;">
                                &nbsp; &nbsp; Inspection Officer
                                &nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                height: 25px; width: 25%;">
                                &nbsp; &nbsp;<asp:DropDownList Width="150px" ValidationGroup="Submit" runat="server" ID="drp_Inspectors">
                                </asp:DropDownList >
                                <br />
                                &nbsp; &nbsp;<asp:RequiredFieldValidator ID="reqInspector" InitialValue="-Select-"
                                    Display="Dynamic" ErrorMessage="Select Inspector" runat="server" ControlToValidate="drp_Inspectors"
                                    CssClass="Error" ValidationGroup="Submit">                                
                                </asp:RequiredFieldValidator></td>
                            <td class="bold" style="border-style: solid solid solid none; border-width: 1px;
                                height: 25px; border-color: #C0C0C0; width: 25%;">
                                &nbsp; &nbsp; Appointment Date &nbsp;<font size="1" color="red">*</font>
                               
                            </td>
                            <td style="border-style: solid solid solid none; vertical-align: middle; border-width: 1px;
                                border-color: #C0C0C0; height: 25px; width: 25%;">
                                &nbsp;&nbsp;
                                <asp:TextBox runat="server" ValidationGroup="Submit" CssClass="validate[disable_past_dates]" onkeypress="return false;" onkeyup="return false;" onkeydown="return false;" onpaste="return false;"
                                    Width="180px" ID="txt_AppntDT"></asp:TextBox>
                                &nbsp;&nbsp;
                                <asp:RequiredFieldValidator ID="reqAppntDt" CssClass="Error" ErrorMessage="Enter Appointment Date"
                                    runat="server" ControlToValidate="txt_AppntDT" Display="Dynamic" ValidationGroup="Submit">
                                </asp:RequiredFieldValidator>
                                <cc1:CalendarExtender runat="server" ID="cal" Format="dd/MM/yyyy" TargetControlID="txt_AppntDT"
                                    OnClientDateSelectionChanged="checkDate">
                                </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr  class="trAssignInsp" >
                            <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                height: 25px; border-color: #C0C0C0; width: 25%;">
                                &nbsp; &nbsp; Appointment Time From &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image1" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Select inspection 'FROM' time, This selection is mandatory." />--%>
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
                                <%--<asp:Image runat="server" ID="Image3" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Select Inspection 'TO' time, This selection is mandatory." />--%>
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
                        <tr>
                            <td class="bold" style="width: 25%; border-style: none solid solid solid; height: 30px;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp; &nbsp; Remarks &nbsp;<font size="1" color="red">*</font>
                               
                            </td>
                            <td colspan="3" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0;">
                                <asp:TextBox CssClass="textEntry" runat="server" ID="txt_Remarks" Width="100%" Height="30px"
                                    TextMode="MultiLine"></asp:TextBox>
                               
                                <asp:RequiredFieldValidator ValidationGroup="Submit" ID="RequiredFieldValidator1" CssClass="Error" runat="server"
                                    ErrorMessage="Remark Required" ControlToValidate="txt_Remarks" Display="Dynamic">
                                </asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="border-color: #C0C0C0">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="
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
                       
                    </table>

                      <table width="100%">
                    <tr>
                        <td align="center">
                            
                            <asp:Button ID="btnAssign" runat="server" Text="RE-ASSIGN INSPECTOR" CssClass="button" ValidationGroup="Submit" OnClick="btnAssign_Click"/>
                             
                            &nbsp; &nbsp;
                            
                        </td>
                    </tr>
                </table>
                     </asp:Panel> 
                     
                     
                     
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
