<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="SampleSubmittoLabProcess.aspx.cs" MaintainScrollPositionOnPostback="true"
    Inherits="FSSAI_AO_SampleSubmittoLabProcess" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagPrefix="cc9" TagName="ConsDocs" %>
<%@ Register Src="~/UserControl/CHADetails.ascx" TagPrefix="cc2" TagName="CHAControl" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagPrefix="cc3" TagName="CHAConsignmentControl" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ConsignmentDocLab.ascx" TagPrefix="CC10" TagName="DocControl" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

     <link href="../CSS/validationEngine.jquery.css" rel="stylesheet" type="text/css" />

     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script type="text/javascript" src="../JS/jquery-ui-1.12.1.custom.min.js"></script>

    <script src="../JS/jquery.validationEngine.js" type="text/javascript"></script>

     
    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script>
  <%--  <script src="../JS/DemoScript.js"></script>
    <link href="../Styles/jquery-ui-1.8.17.custom.css" rel="stylesheet" />--%>
 <%--   <script language="javascript" type="text/javascript">

        function fnClickUpdate(sender, e) {
            __doPostBack(sender, e);
        }
    </script>--%>

    <style type="text/css">
        .text
        {
            font-family: Tahoma;
            font-size: small;
            font-weight: bold;
            color: Black;
        }
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
        .style1
        {
            width: 50%;
            height: 39px;
        }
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
    </style>
     <style type="text/css">
        .ButtonStyle {
            border: thin solid #C6C3DE;
            background-color: #ECEBFA;
            margin-left: 5px;
            width: auto;
            height: 25px;
            padding-left: 5px;
            padding-right: 5px;
            font-size: 13px;
            font-weight: bold;
            padding-top: 3px;
            padding-bottom: 3px;
            text-align: center;
            color: #636363;
            border-radius: 5px;
            -webkit-border-radius: 5px;
            -moz-border-radius: 5px;
        }

            .ButtonStyle:hover {
                border-color: #726E96;
                color: #636363;
                cursor: pointer;
            }

        .DynamicDialogStyle {
            background-color: #F7FAFE;
            font-size: small;
        }

        label {
            width: 100px;
        }

        .switch-wrapper {
            display: inline-block;
            position: relative;
            top: 3px;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            $('[id$=btn_Submit]').click(function () {
                debugger;
                var Flag = "D";

                var labelText = $("[Id$=lblconid]").text();
                if (labelText > '0') {
                    if (Flag == 'D') {
                        var val = confirm('PNOC is not generated for this consignment. Do you want to generate PNOC?');
                        if (val == true) {
                           $("[id$='lblUrl']").val('true');
                         }
                        else {
                            Loader();
                            return;
                        }
                    }
                }
                else
                {
                    Loader();
                    return;
                }
            });
        });
       
           
        
        
           

    </script>
    <asp:ScriptManager ID="script" runat="server">
    </asp:ScriptManager>
    <table id="tblMain" runat="server" width="100%" align="center" border="0">
        <tr>
            <td align="left">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Custom House Agent Details</legend>
                    <cc2:CHAControl ID="CHABasic" runat="server" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset2" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment Basic Details</legend>
                    <cc3:CHAConsignmentControl ID="CHAConsignment" runat="server" />
                    <asp:Label ID="lblAppID" runat="server" Visible="false"></asp:Label>
                </fieldset>
            </td>
        </tr>
        <tr id="trAddedBillValue" runat="server">
            <td align="left" height="20" colspan="4">
                <fieldset runat="server" id="Fieldset3" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Sampling Details</legend>
                    <table width="100%">
                        <asp:GridView ID="gvSampleDetails" AutoGenerateColumns="False" CssClass="mGrid1"
                            runat="server" Width="100%" OnDataBound="gvSampleDetails_DataBound">
                            <Columns>
                                <asp:TemplateField HeaderText="Sr No">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                    <ItemStyle HorizontalAlign="Center" Width="4%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sample ID">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblSampeID" Text='<%#Bind("SamID")%>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="24%" />
                                    <ItemStyle HorizontalAlign="Center" Width="24%" />
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Description" DataField="DESC">
                                    <HeaderStyle HorizontalAlign="Center" Width="24%" />
                                    <ItemStyle HorizontalAlign="Center" Width="24%" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="HS Code" DataField="HS">
                                    <HeaderStyle HorizontalAlign="Center" Width="24%" />
                                    <ItemStyle HorizontalAlign="Center" Width="24%" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Container Nos." DataField="Container">
                                    <HeaderStyle HorizontalAlign="Center" Width="24%" />
                                    <ItemStyle HorizontalAlign="Center" Width="24%" />
                                </asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td align="left">
                <table border="0" width="100%">
                    <tr>
                        <td>
                            <fieldset runat="server" id="Fieldset6" style="padding-top: 0px; padding-bottom: 2px;
                                padding-left: 2px; padding-right: 2px;">
                                <legend style="margin: 0;">Consignment Document Detail(s)</legend>
                                <CC10:DocControl runat="server" ID="Docs"></CC10:DocControl>
                            </fieldset>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="left">
                <fieldset runat="server" id="Fieldset5" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Visual Inspection Detail(s)</legend>
                    <table border="0" cellpadding="0" cellspacing="0" width="100%" class="imagetable">
                        <tr>
                            <td align="left" class="labelDisplay" style="width: 25%; font-weight: bold;">
                                Special Condition
                            </td>
                            <td width="25%" align="left" style="width: 25%">
                                <asp:Label ID="lblSC" runat="server"></asp:Label>
                            </td>
                            <td align="left" class="labelDisplay" style="width: 25%; font-weight: bold;">
                                Physical Item Found
                            </td>
                            <td align="left" style="width: 25%">
                                <asp:Label ID="lblPhy" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" class="labelDisplay" style="width: 25%; font-weight: bold;">
                                Damage
                            </td>
                            <td width="25%" align="left" style="width: 25%">
                                <asp:Label ID="lblDamage" runat="server"></asp:Label>
                            </td>
                            <td align="left" class="labelDisplay" style="width: 25%; font-weight: bold;">
                                Labeling
                            </td>
                            <td align="left" style="width: 25%">
                                <asp:Label ID="lblLabeling" runat="server"></asp:Label>
                                <asp:HiddenField ID="hdnHSCode" runat="server" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr id="tr_GVHUAL" runat="server">
            <td style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;
                font-weight: bold">
                List Of Sample(s) For Which Lab Has Assigned
            </td>
        </tr>
        <tr id="tr_GVUAL" runat="server">
            <td>
                <asp:GridView runat="server" ID="GV_UAL" AutoGenerateColumns="False" CssClass="mGrid1"
                    PageSize="10">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Sample ID">
                            <ItemTemplate>
                                <asp:Label ID="lbl_SampleID" runat="server" Text='<%# Bind("SAM") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Product" DataField="PRD">
                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                            <ItemStyle HorizontalAlign="Left" Width="20%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Mode of Transport" DataField="MOT">
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Lab Name" DataField="LN">
                            <HeaderStyle HorizontalAlign="Center" Width="46%" />
                            <ItemStyle HorizontalAlign="Left" Width="46%" />
                        </asp:BoundField>
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
    </table>
    <div id="Maunual_Div" runat="server">
        <table id="Table1" width="100%" runat="server">
            <tr id="tr_LabSec" runat="server">
                <td style="width: 100%;">
                    <fieldset runat="server" id="Fieldset9" style="padding-top: 2px; padding-bottom: 2px;
                        padding-left: 2px; padding-right: 2px;">
                        <legend style="margin: 0;">Analysis & Laboratory Selection</legend>
                        <asp:UpdatePanel runat="server" ID="pnl1" UpdateMode="Always">
                            <ContentTemplate>
                            <asp:Label runat="server" ID="TempLab" Visible="false"></asp:Label>
                                <asp:GridView ID="GV_Lab" runat="server" AllowPaging="True" 
                                    AutoGenerateColumns="False" CssClass="mGrid1" 
                                    EmptyDataText="No Lab assigned for this consignment." 
                                    OnPageIndexChanging="GV_Lab_PageIndexChanging" PageSize="10" Width="100%">
                                    <EmptyDataRowStyle HorizontalAlign="Center" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblsr" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="ConsignmentID" HeaderText="Consignment ID">
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="SID" HeaderText="Sample ID">
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="LabName" HeaderText="Lab Name">
                                            <HeaderStyle HorizontalAlign="Center" Width="42%" />
                                            <ItemStyle HorizontalAlign="Center" Width="42%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="DateofDispatch" HeaderText="Dispatch Date">
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:BoundField>
                                    </Columns>
                                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                    <EditRowStyle HorizontalAlign="Center" />
                                </asp:GridView>
                                <asp:GridView runat="server" ID="grd_Analysis" AutoGenerateColumns="False" CssClass="mGrid1"
                                    OnRowDataBound="grd_Analysis_RowDataBound" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sample ID">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Sam" runat="server" Text='<%# Bind("SAM") %>'></asp:Label>
                                                <asp:HiddenField runat="server" ID="hdn_CID" Value='<%# Bind("CID") %>' />
                                                <%--  <asp:HiddenField runat="server" ID="hdn_Item" Value='<%# Bind("ITEM") %>' />--%>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                            <ItemStyle HorizontalAlign="Center" Width="13%" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Product" DataField="PRD">
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <ItemStyle HorizontalAlign="Left" Width="20%" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Mode Of Dispatch">
                                            <ItemTemplate>
                                                <asp:DropDownList runat="server" Font-Bold="true" ID="drp_Mode">
                                                    <asp:ListItem Selected="True" Text="-Select-" Value="0"></asp:ListItem>
                                                    <%--<asp:ListItem Text="By Hand" Value="1"></asp:ListItem>--%>
                                                    <asp:ListItem Text="By Post" Value="2"></asp:ListItem>
                                                    <asp:ListItem Text="By Courrier" Value="3"></asp:ListItem>
                                                    <asp:ListItem Text="FSSAI Representative" Value="4"></asp:ListItem>
                                                    <asp:ListItem Text="Lab Representative" Value="5"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                            <ItemStyle HorizontalAlign="Left" Width="12%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tests">
                                            <ItemTemplate>
                                                <asp:ListBox runat="server" Width="150px" Font-Bold="true" ID="drp_Tests" SelectionMode="Multiple"></asp:ListBox>
                                                <asp:Label runat="server" ID="lbl_Rad" Visible="false" Text="RADIATION TESTS ONLY"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                            <ItemStyle HorizontalAlign="Center" Width="13%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Lab Name">
                                            <ItemTemplate>
                                                <asp:DropDownList runat="server" Width="200px" Font-Bold="true" 
                                                    ID="drp_LabName" AutoPostBack="true" 
                                                    OnSelectedIndexChanged="drp_LabName_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="18%" />
                                            <ItemStyle HorizontalAlign="Left" Width="18%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remark">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpdwn_Remark" Enabled="false" EmptyText="Select Remark.." Width="200px"
                                                runat="server" Font-Bold="true" Font-Size="8pt" AutoPostBack="true" OnSelectedIndexChanged="drpdwn_Remark_SelectedIndexChanged">
                                                <asp:ListItem Value="0" Text="-Select-" />
                                                <asp:ListItem Value="1" Text="Non Availability of testing facilities" />
                                                <asp:ListItem Value="2" Text="Inability to collects sample by LAB" />
                                                <asp:ListItem Value="3" Text="Others"/>
                                            </asp:DropDownList>
                                            <br />
                                            <%--<asp:RequiredFieldValidator ID="reqField11" runat="server" ControlToValidate="drpdwn_Remark"
                                                ErrorMessage="Select Remark.." InitialValue="0" ValidationGroup="Common"
                                                Width="60%" CssClass="Error"></asp:RequiredFieldValidator>--%>
                                                <asp:TextBox ID="txt_Lab_Remark" runat="server" Visible="false" Enabled="false" TextMode="MultiLine"></asp:TextBox>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="18%" />
                                            <ItemStyle HorizontalAlign="Left" Width="18%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" Visible="false">
                                            <ItemTemplate>
                                                <asp:Button runat="server" ID="btn_Forward" Width="60px" OnClick="btn_Forward_Click"
                                                    Text="SUBMIT" CssClass="button" />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                               
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </fieldset>
                </td>
            </tr>
            <tr id="tr_MsgSec" runat="server">
                <td>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 20%;">
                                &nbsp; &nbsp; End Usage Remarks
                            </td>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 80%;">
                                <asp:TextBox runat="server" ID="txtEndUsesRemarksManu" Width="99%" CssClass="textEntry1"
                                    TextMode="MultiLine" Height="40px"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" Enabled="True"
                                    TargetControlID="txtEndUsesRemarksManu" WatermarkCssClass="watermarked" WatermarkText="Please Enter End usage Remarks...">
                                </cc1:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="height: 15px">
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="border-style: none solid none none; border-width: 1px; height: 30px; border-color: #C0C0C0; width: 20%;">&nbsp; &nbsp; Remarks
                             
                                <asp:HiddenField ID="lblUrl" runat="server" />
                            </td>
                            <td class="bold" style="border-style: none solid none none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 80%;">
                                <asp:TextBox runat="server" ID="txt_Remarks" Width="99%" CssClass="textEntry1" TextMode="MultiLine"
                                    Height="40px"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkTXTCIEMail" runat="server" Enabled="True"
                                    TargetControlID="txt_Remarks" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                </cc1:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #003300;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER1" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="2">
                            <asp:Button runat="server" ID="btn_Submit" Text="FORWARD SAMPLES" CssClass="button"
                                    Width="130px" OnClick="btn_Submit_Click"  />
                              <asp:Button runat="server" ID="Button1" Width="70px" Text="GO BACK" CssClass="button"
                                    OnClick="btn_Cancel_Click" OnClientClick="return ShowSendingProgress('D');" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
    
    <asp:Panel ID="PanelModal" Height="300px" Width="850px" runat="server" Style="cursor: move;
        background-color: #3B5998; display: none; padding-left: 2px; overflow: auto;">
        <table width="100%" cellpadding="2" cellspacing="2">
            <tr>
                <td style="width: 100%;">
                    <div style="text-align: right; width: 850px;">
                        <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                        <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                            ToolTip="Click here to close" OnClick="imgBtnClose_Click" />
                    </div>
                </td>
            </tr>
            <tr id="tr_GV_Lab" runat="server">
                <td style="width: 100%;">
                    <fieldset runat="server" id="Fieldset4" style="padding-top: 0px; padding-bottom: 2px;
                        padding-left: 2px; padding-right: 2px;">
                        <legend style="margin: 0; color:White;"> List of Consignments For Which Lab Is Assigned</legend>
                        <asp:UpdatePanel runat="server" ID="UpdatePanel2" UpdateMode="Always">
                        </asp:UpdatePanel>
                    </fieldset>
                </td>
            </tr>
            <tr id="tr_GV_NLab" runat="server">
                <td style="width: 100%;">
                    <fieldset runat="server" id="Fieldset8" style="padding-top: 0px; padding-bottom: 2px;
                        padding-left: 2px; padding-right: 2px;">
                        <legend style="margin: 0; color: White;">List of Sample(s) For Which System Is Not Able
                            To Find A Suitable Lab</legend>
                        <asp:UpdatePanel runat="server" ID="UpdatePanel3" UpdateMode="Always">
                            <ContentTemplate>
                                <asp:GridView ID="GV_NLab" CssClass="mGrid1" AllowPaging="false" runat="server" Width="100%"
                                    AutoGenerateColumns="False" OnPageIndexChanging="GV_Lab_PageIndexChanging">
                                    <EmptyDataRowStyle HorizontalAlign="Center" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID">
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Sample ID" DataField="SampleID">
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMessage" runat="server" Text="Sorry !!! System is not able to assign a suitable laboratory for the product(s) in this consignment at this time."></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="57%" />
                                            <ItemStyle HorizontalAlign="Center" Width="57%" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                    <EditRowStyle HorizontalAlign="Center" />
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </fieldset>
                </td>
            </tr>
            <tr>
                <td>
                    <center>
                        <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                    </center>
                </td>
            </tr>
            <tr>
                <td>
                    <center>
                        <asp:Button ID="btnProcess" Text="Process" runat="server" Width="75px" CssClass="button"
                            OnClick="btnProcess_click" />
                    </center>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="PanelModal" PopupControlID="PanelModal"
        DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize" BackgroundCssClass="modalBackground"
        Drag="false">
    </cc1:ModalPopupExtender>




    <%-- *********Added by jitendra as on 29/04/2014****************--%>
    <div class="loading" align="center" id="modalSending" style="display: none; color: white; font-size: 15px;">
        <img alt="" src="../Images/LoaderImage.gif" width="100px" /><br />
        <br />
        Please wait ......... 
    </div>
    <asp:Label ID="lblconid" runat="server" style="display: none;"></asp:Label>
   
    

</asp:Content>
