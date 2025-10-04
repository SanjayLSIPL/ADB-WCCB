<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="ScrutinyListAO.aspx.cs"
    Inherits="ScrutinyListAO" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.7.2/jquery.min.js"></script>
    <script src="../JS/jquery-ui-1.12.1.custom.min.js"></script>
    <script src="../JS/DemoScript.js"></script>
    <link href="../Styles/jquery-ui-1.8.17.custom.css" rel="stylesheet" />
    <script src="../JS/Validations.js" type="text/javascript"></script>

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

        .modal {
            background-color: rgb(59, 89, 152);
            color: white;
            width: auto;
            height: 158px;
            min-height: 0px;
            max-height: none;
        }
    </style>

    <script language="javascript" type="text/javascript">




        $(document).ready(function () {
            // $("#Div2").dialog('destroy');
            $("#Div2").dialog({
                dialogClass: 'DynamicDialogStyle',
                autoOpen: false,
                resizable: false,
                draggable: false,
                modal: true,

                open: function (type, data) {
                    $(this).parent().appendTo("form");
                },

                width: 600,
                height: 200,
                title: "Assign TO"
            });




            $('#<%=lnkRecall.ClientID%>').click(function () {
                debugger;
                var flag = true;
                var drp_Port = $("#<%=drp_Port.ClientID%>").val();
                var InspOfficer = $("#<%=drp_Inspectors.ClientID%>").val();
                var Remark = $("#<%=txtRemark.ClientID%>").val();
                if (drp_Port == "0") {
                    $("#msgPort").text('Please Select Port');
                    flag = false;
                }
                if (InspOfficer == "0") {
                    $("#msgINS").text('Please Select Officer');
                    flag = false;
                }
                if (Remark == "") {
                    $("#msgRemark").text('Please Enter Remark');
                    flag= false;
                }
               
               
                if (flag == false)
                {
                    return false;
                }
                else {
                    $("#dialog").dialog('close')
                    flag = true;
                          return true;
                }



            });
        });

        function RecallApp(value) {

            $("#ui-dialog-title-Div2").text("Recall Application");


            $("#<%=txtRemark.ClientID%>").val("");

            $("#msgRemark").text('');
            $("#Div2").dialog("open");
            var $tr = $(value).closest('tr'); // gets closest parent tr element to the a
            var ConsignmentID = $(value).attr("title")
            $("#<%=hdnConsignmentId.ClientID%>").val(ConsignmentID);

        }



    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Application(s) for Scrutiny</legend>
                    <%-- <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>--%>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">Click Here For Search Options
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
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Consignment ID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchAppID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>

                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold; text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma; font-size: small;">BOE No.
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtBOES" runat="server" MaxLength="7" onkeypress="return isNumberKey(event);"
                                                            Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                                            OnClick="btnSearch_Click" OnClientClick="return Velidate();" />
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
                            ExpandedSize="90" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <div id="trDiv" runat="server" visible="false">
                        <table align="center">
                            <tr>
                                <td>
                                    <asp:Label ID="lblMsg" runat="server" Text="" ForeColor="red"></asp:Label>
                                   <%-- &nbsp;<a href="FreshApps.aspx" id="aa" style="display:none;"> Go To List of All New Application(s) Submitted for NOC</a>--%>

                                </td>
                            </tr>
                        </table>
                    </div>
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No New NOC Application(s) Are Available At This Time."
                        PageSize="10" AllowPaging="True" runat="server" ID="grd_AllNew" Width="100%"
                        OnRowDataBound="grd_AllNew_RowDataBound" AutoGenerateColumns="False" OnPageIndexChanging="grd_AllNew_PageIndexChanging">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true"
                                HeaderText="Consignment ID" SortExpression="AppWithDate">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("AppWithDate") %>'></asp:Label><asp:HiddenField
                                        ID="hdnAppID1" runat="server" Value='<%#Bind("App_ID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Applied By" DataField="CHA" SortExpression="CHA" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>

                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="BHQ Remark">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRemark" Text='<%#Bind("AO_Remark")%>'></asp:Label>

                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Assigned Inspector">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblInspOfficerName" Text='<%#Bind("InspOfficerName")%>'></asp:Label>

                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <%--Added By Nandan Rai date 29/01/2016 for show PADR or NON PADR--%>
                            <asp:TemplateField HeaderText="Type" Visible="false">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Labl_PADR" Text='<%#Bind("PADR") %>' Style="display: none;" />
                                    <asp:Label runat="server" ID="Labl_PADS" Text='<%#Bind("PADS") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <%--End Nandan Rai --%>
                            <asp:TemplateField HeaderText="Product Details">
                                <ItemTemplate>
                                    <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="IMPORTER">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl" runat="server" Text='<%# Bind("IMP") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                <ItemStyle HorizontalAlign="Center" Width="25%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl9" runat="server" Text='<%# Bind("BOE") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE DATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl1" runat="server" Text='<%# Bind("BOED") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="HS CODE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl2" runat="server" Text='<%# Bind("HS") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="DESCRIPTION">
                                                <ItemTemplate>
                                                    &nbsp;
                                                    <asp:Label ID="lbl3" runat="server" Text='<%# Bind("PRD") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="40%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="59%" />
                                <ItemStyle HorizontalAlign="Center" Width="59%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions" Visible="false">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnk_Process" OnClick="lnk_Process_Click" Text="Recall"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Visible="false"></asp:LinkButton>
                                    <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("App_ID")%>' />
                                    <asp:LinkButton runat="server" ID="lnkRecall" OnClick="lnk_Process_Click" Text="Recall"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Visible="true"></asp:LinkButton>
                                    <%--created by nandan rai (22/07/2015)--%>
                                    <%--  <asp:HyperLink ID="lnkRecall" OnClick="lnk_Process_Click" runat="server" Font-Size="X-Small" Font-Underline="false"
                                        Font-Names="tahoma" Style="cursor: pointer;" title='<%# Eval("App_ID") %>'
                                        ForeColor="#3B5998"  Font-Bold="True" >Recall</asp:HyperLink>--%>
                                    <asp:HiddenField ID="Hdncutomeflag" runat="server" Value='<%#Bind("CustomFlag")%>' />
                                    <asp:HiddenField ID="HdnPortID" runat="server" Value='<%#Bind("PortID")%>' />
                                    <asp:HiddenField ID="HdnCFSLocation" runat="server" Value='<%#Bind("CFSLocation")%>' />
                                    <%--end nandan rai--%>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>

                    <table width="90%">
                        <tr>
                            <td>
                                <div>
                                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                                        <ContentTemplate>
                                            <asp:Panel ID="PanelModal" Height="200px" Width="900px" runat="server" Style="cursor: move; color: white; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center; overflow-x: hidden;">
                                                <div style="text-align: right; width: 900px;">
                                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                                        ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                                                </div>


                                                <table width="900px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">

                                                    <tr runat="server">
                                                        <td><b>Port</b>
                                                            &nbsp;<font size="1" color="red">*</font>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList Width="220px" runat="server" AutoPostBack="true" ID="drp_Port" OnSelectedIndexChanged="drp_Port_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                             <span id="msgPort" style="color: red;"></span>
                                                        </td>
                                                        <td><b>Inspector</b>
                                                            &nbsp;<font size="1" color="red">*</font>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList Width="220px" runat="server" ID="drp_Inspectors">
                                                            </asp:DropDownList>
                                                             <span id="msgINS" style="color: red;"></span>

                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="border-style: none;">&nbsp;
                                                        </td>
                                                    </tr>
                                                    <tr>


                                                        <td><b>Remark </b>
                                                            &nbsp;<font size="1" color="red">*</font>
                                                        </td>
                                                        <td>

                                                            <asp:TextBox ID="txtRemark" runat="server" Height="65px" Width="215px" TextMode="MultiLine"></asp:TextBox>
                                                             <span id="msgRemark" style="color: red;"></span>
                                                        </td>
                                                        <td colspan="2"></td>
                                                    </tr>

                                                    <tr>

                                                        <td align="center" colspan="4">



                                                            <asp:Button ID="lnkRecall" runat="server" class="button" Text="Recall" OnClick="lnkRecall_Click" />

                                                            <asp:HiddenField ID="hdnConsignmentId" runat="server" />
                                                           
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


                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

