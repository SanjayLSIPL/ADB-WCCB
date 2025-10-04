<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="DraftApplications.aspx.cs" Inherits="CHA_DraftApplications" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
      <script type="text/javascript" src="../JS/jquery-ui-1.12.1.custom.min.js"></script>
    <link href="../CSS/JqueryAlert.css" rel="stylesheet" />
<script type="text/javascript">
    function ShowPopup(message) {
        $(function () {
            $("#dialog").html(message);
            $("#dialog").dialog({
                title: "Incomplete Applications",
                buttons: {
                    Close: function () {
                        $(this).dialog('close');
                    }
                },
                modal: true
            });
        });
    };
</script>

    <%--Created by Nandan rai date 12/01/2016 for redirect page and show poup qury--%>
 
     <script type="text/javascript">
         function show() {
             $(document).ready(function () {
                
                 debugger;
                 $('[Id$=gvApplications]').hide();
                 $('.modal, .modal-backdrop').fadeIn('fast');
                 $('[Id$=RdnWPADR]').click(function () {
                     $(location).attr('href', 'NewApplication.aspx');
                 });
                 $('[Id$=RbnPADR]').click(function () {
                     alert('For PADS, BOE details is not required but if PADS is accepted then BOE details will required to be updated before payment.')
                     $(location).attr('href', 'NewApplicationPADR.aspx');
                 });

                 $('[Id$=btn_Close]').click(function () {
                     debugger;
                     $(location).attr('href', 'ChaHome.aspx');
                 });
             });
         }



    </script>
       <script type="text/javascript">
           function PADS_POPUP() {
               alert('For PADS, BOE details is not required but if PADS is accepted then BOE details will required to be updated before payment.');
           }

    </script>

    <style type="text/css">
        .modal-backdrop {
            background-color: rgba(0, 0, 0, 0.61);
            position: absolute;
            top: 0;
            bottom: 0;
            left: 0;
            right: 0;
            display: none;
            height: 1027px;
        }

        .modal {
            width: 500px;
            position: absolute;
            height:137px;
            top: 41%;
            z-index: 1020;
            text-align:center;
            background-color: #FFF;
            border-radius: 6px;
            display: none;
        }

        .modal-header {
            background-color: #333;
            color: white;
            border-top-right-radius: 5px;
            border-top-left-radius: 5px;
        }

            .modal-header h3 {
                margin: 0;
                padding: 0 10px 0 10px;
                line-height: 40px;
            }

                .modal-header h3 .close-modal {
                    float: right;
                    text-decoration: none;
                    color: #FFF;
                }

        .modal-footer {
            background-color: #F1F1F1;
            padding: 0 10px 0 10px;
            line-height: 40px;
            text-align: right;
            border-bottom-right-radius: 5px;
            border-bottom-left-radius: 5px;
            border-top: solid 1px #CCC;
        }

        .modal-body {
            padding: 0 10px 0 10px;
        }
    </style>
    <div class="modal-backdrop"></div>

    <div class="modal" style="margin-left:20%; display:none;">
        <div class="modal-header">
            <p class="close-modal">NOC Application</p>
            <%--<h3 class="close-modal"> <a class="close-modal" href="#">&times;</a></h3>--%>
        </div>
        <div class="modal-body">
            <table width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="text-align:left;">
                        <strong style="color:black;">Select Application Type</strong><br /><br />
                    </td>
                </tr>
                <tr style="background-color: #3B5998; vertical-align: middle; color: #ffffff; font: bold;">
                    <td style="text-align: left; font-family: Calibri; font-weight: bold;" class="auto-style2">
                        <asp:RadioButton ID="RbnPADR" Text=" PADS (Pre-Arrival Document Scrunity for Consignment)" runat="server" /><br/><br/>
                    
                        <asp:RadioButton ID="RdnWPADR" Checked="true" Text=" Regular (Filling NOC Application Post Scrunity of Consignment)" runat="server" />
                        <asp:Label ID="lblcheck" runat="server" Style="display:none;"></asp:Label>
                       
                    </td>

                </tr>
            </table>
        </div><br />
     <div class="modal-footer" style="text-align: center;">
            <asp:Button ID="btn_Close" runat="server" Text="Close" Width="52px" CssClass="button" OnClick="btn_Close_Click" />
            &nbsp;
       
            <span id="errorid" style="color: Red;"></span>

        </div>
    </div>
    <%--End Nandan Rai--%>
<div id="dialog" style="display: none;">
    
</div>
    
    <table width="100%" cellpadding="1" cellspacing="1">
        <tr>
            <td style="height: 25px;">
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>List of Draft Application(s)</legend>
                     <!---Created by nandan rai(29/07/2015)-->
                      <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">Click Here For Search Options
                                            <asp:Label ID="Label3" runat="server"></asp:Label>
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
                                                <tr>
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Bill of Entry:
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                      
                                                        <asp:TextBox ID="txtBoe" CssClass="TextWatermarkCss" runat="server" Width="170px" Placeholder="669XXXX" Font-Italic="true"></asp:TextBox>
                                                             
                                                    </td>
                                                    </tr>
                                                <tr>
                                                    
                                                    <td colspan="4" style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">
                                                       <center>
                                                         <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="button" ToolTip="Search" style="width:70px;" OnClick="BtnSearch_Click" />
                                                         <asp:Button ID="BtnShowAll" runat="server" Text="Show All" CssClass="button" ToolTip="Show All" style="width:70px;" OnClick="BtnShowAll_Click"/>
                                                           </center>
                                                    </td>
                                                </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                          </asp:Panel>
                       <cc1:collapsiblepanelextender id="cpe" runat="Server" targetcontrolid="panel2" collapsedsize="0"
                            expandedsize="85" collapsed="True" expandcontrolid="panel1" collapsecontrolid="panel1"
                            autocollapse="False" autoexpand="False" textlabelid="Label3" collapsedtext="(Show Details...)"
                            expandedtext="(Hide Details...)" imagecontrolid="Image1" expandedimage="~/Images/Expndmage1.png"
                            collapsedimage="~/Images/Expndmage2.png">
                        </cc1:collapsiblepanelextender>
                      <!---end nandan rai(29/07/2015)-->
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="right">
                                <asp:LinkButton ID="lnk_NewApplication" runat="server" Text="File New Application"
                                    Font-Size="10pt" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_NewApplication_Click" Visible="true"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:GridView ID="gvApplications" PageSize="10" AllowPaging="True" runat="server"
                                    PagerStyle-CssClass="pgr" AutoGenerateColumns="false" CssClass="mGrid1" EmptyDataText="No Application(s) Found..."
                                    OnRowDataBound="gvApplications_RowDataBound" OnPageIndexChanging="gvApplications_PageIndexChanging" Width="100%">
                                    <RowStyle />
                                    <AlternatingRowStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                                          
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Reference ID">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_RID" runat="server" Text='<%#Bind("RID")%>'></asp:Label>
                                                <asp:HiddenField ID="hdn_RID" runat="server" Value='<%#Bind("RID") %>' />
                                                 <asp:HiddenField ID="hdnCustom" runat="server" Value='<%#Bind("CustomFlag") %>' />
                                                 <asp:HiddenField ID="HdnPADR" runat="server" Value='<%#Eval("PADR") %>' /><%-- // Added by nandan rai date 18012016 --%>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center"  Width ="10%"/>
                                            <HeaderStyle HorizontalAlign="Center"  Width ="10%"/>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Exporting Country">
                                            <ItemTemplate>
                                                <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                                        </asp:TemplateField>
                                         <%-- Modifie by Nandan Rai date(06/02/2016) for add PADS--%>
                                        <asp:TemplateField HeaderText="Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_PADS" runat="server" Text='<%#Bind("PADS")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                                        </asp:TemplateField>
                                        <%--End Nandan Rai--%>
                                        <asp:TemplateField HeaderText="Product Details">
                                            <ItemTemplate>
                                                <asp:GridView ID="gvAppDetails" runat="server" AutoGenerateColumns="false" CssClass="mGrid2">
                                                    <Columns>
                                                        <asp:BoundField DataField="IMP" HeaderText="IMPORTER" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="BOE" HeaderText="BOE" HeaderStyle-Width="20%" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="HS" HeaderText="HSCODE" HeaderStyle-Width="20%" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="Prd" HeaderText="PRODUCT" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" />
                                                    </Columns>
                                                </asp:GridView>
                                            </ItemTemplate>
                                             <HeaderStyle HorizontalAlign="Center" Width="65%" />
                                            <ItemStyle HorizontalAlign="Center" Width="65%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkProcess" runat="server" OnClick="lnkProcess_Click" Text="Process"
                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                               &nbsp; || &nbsp;
                                                <asp:LinkButton ID="lnk_Delete" runat="server" Text="Discard" OnClick="lnk_Delete_Click"
                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClientClick="return confirm('Are you sure you want to delete this Application?');"></asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width ="14%" />
                                            <HeaderStyle HorizontalAlign="Center" Width ="14%" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                </asp:GridView>


                                
                                
                                
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
    <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelModal" Height="200px" Width="500px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                                <div style="text-align: right; width: 500px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                        ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                                </div>
                                <table width="100%" cellpadding="0" cellspacing="0" id="trApp" runat="server">
                                    <tr >
                                        <td style="text-align: left; padding-left: 5px;">
                                            <strong style="color: white;">Select Application Type</strong><br />
                                            <br />
                                        </td>
                                    </tr>
                                    <tr style="background-color: #3B5998; vertical-align: middle; color: #ffffff; font: bold;">
                                        <td style="text-align: left; font-family: Calibri; font-weight: bold; padding-left: 5px" class="auto-style2">
                                            <asp:RadioButton ID="RadioButton1" Text=" PADS (Pre-Arrival Document Scrunity for Consignment)" runat="server" OnCheckedChanged="RadioButton1_OnCheckedChanged" AutoPostBack="true" /><br />
                                            <br />

                                            <asp:RadioButton ID="RadioButton2" Text=" Regular (Filling NOC Application Post Scrunity of Consignment)" runat="server" OnCheckedChanged="RadioButton2_OnCheckedChanged" AutoPostBack="true" />
                                            <asp:Label ID="Label1" runat="server" Style="display: none;"></asp:Label>

                                        </td>

                                    </tr>
                                     </table>
                                     <table width="100%" cellpadding="0" cellspacing="0"  id="trSP" runat="server">
                                     <tr>
                                    <td style="vertical-align: top; margin: 0; color: #ffffff; font-size:12pt" align="center">
                                        Due to hike in Service Tax from 12.36% to 14%, you have to make extra payment for the samples that were tested post the hike.<br /> <br />
                                        Click <asp:HyperLink ID="hypSP" runat="server" Text="here" NavigateUrl="~/CHA/ListShortPaymentApp.aspx"  ForeColor="#ff0000" CssClass="blink" Font-Bold="true" Font-Size="12pt"  ></asp:HyperLink> to make payment <br />
                                        <span style="font-size:9pt;color:#FFF">(Please do not pay online if you have made payments already with DD)</span></td></tr>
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
