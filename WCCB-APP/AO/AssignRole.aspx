<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="AssignRole.aspx.cs" Inherits="AO_AssignRole" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

   <%-- <script src="../JS/jquery-1.7.1.min.js"></script>
    <script src="../JS/jquery-ui-1.8.17.custom.min.js"></script>--%>
    <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script type="text/javascript" src="../JS/jquery-ui-1.12.1.custom.min.js"></script>
    <script src="../JS/DemoScript.js"></script>
    <link href="../Styles/jquery-ui-1.8.17.custom.css" rel="stylesheet" />
   
    <link href="../Styles/jquery.switchButton.css" rel="stylesheet" />
    <script src="../JS/jquery.switchButton.js"></script>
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



            $("#dialog").dialog('destroy');
            $("#dialog").dialog({
                dialogClass: 'DynamicDialogStyle',
                autoOpen: false,
                resizable: false,
                draggable: true,
                modal: true,

                open: function (type, data) {
                    $(this).parent().appendTo("form");
                },

                width: 700,
                height: 300,
                title: "Create Role"
            });


            $("#Div1").dialog('destroy');
            $("#Div1").dialog({
                dialogClass: 'DynamicDialogStyle',
                autoOpen: false,
                resizable: false,
                draggable: true,
                modal: true,

                open: function (type, data) {
                    $(this).parent().appendTo("form");
                },

                width: 700,
                height: 238,
                title: "Log Details"
            });




            $('#btnclick').click(function () {

                $("#ctl00_ContentMainINSIDE_txtRemark").val("");
                $("#msg").text('');
                $("#dialog").dialog("open");
                $("#ctl00_ContentMainINSIDE_drp_Inspectors").prop("disabled", false);
                $("#ctl00_ContentMainINSIDE_chklistRole input:checkbox").prop('checked', false);
                
                $("#ui-dialog-title-dialog").text("Create Role");
                $("#ctl00_ContentMainINSIDE_BtnSave").val("Save");
                $("#<%=hdnSavetext.ClientID%>").val("Save");
                $("#ctl00_ContentMainINSIDE_drp_Inspectors").val("0");
                $(".switch-wrapper").switchButton({
                    checked: true
                });

            });

            $('#<%=BtnSave.ClientID%>').click(function () {

               
                debugger;

               
                var count = $("#ctl00_ContentMainINSIDE_chklistRole input:checkbox:checked").length;




            var Inspetor = $("#<%=drp_Inspectors.ClientID%>").val();
            if (Inspetor == '0') {

                $("#msg").text('Please Select Inspector');
                return false;

            }

            else if (count == 0) {

                $("#msg").text('Please Select Role');
                return false;


            }

            else { $("#dialog").dialog('close'); return true; }



        });


        $(".switch-wrapper").switchButton({
            on_label: 'Active',
            off_label: 'Inactive'

        })
        .change(function () {

            debugger;
            var tt = ($(this).prop("checked") ? "Active" : "Inactive")
            $("#<%=hdnStatus.ClientID%>").val(tt);
           

        });

        //chcActive

        $(".switch-wrapper").switchButton({
            width: 100,
            height: 20,
            button_width: 50

        });

        
       

       

    });



        function showDialog(value) {
            debugger;
             
            $("#ctl00_ContentMainINSIDE_drp_Inspectors").prop("disabled", true);
            $("#ctl00_ContentMainINSIDE_chklistRole input:checkbox").prop('checked', false);
            $("#dialog").dialog("open");
            $("#ui-dialog-title-dialog").text("Edit Role");
            $("#<%=hdnSavetext.ClientID%>").val("Update Changes");

            $("#ctl00_ContentMainINSIDE_BtnSave").val("Update Changes");


            var $tr = $(value).closest('tr'); // gets closest parent tr element to the a
            var roles = $tr.find("input[type=hidden]").val();
            var UserId = $(value).attr("title")
            var Status = $tr.find("input[type=text]").val().trim();

            var Remark = $tr.find('span[id$="lblRemark"]').text();
            $("#ctl00_ContentMainINSIDE_txtRemark").val(Remark);


            $("#ctl00_ContentMainINSIDE_drp_Inspectors").val(UserId);
            $("#<%=lblUserID.ClientID%>").val(UserId);

            var splitstring = roles.split(',');

            var selText = ['NOC'];
            var $ctrls = $("#ctl00_ContentMainINSIDE_chklistRole");
            for (var i = 0; i < splitstring.length; i++) {
                $ctrls.find('label:contains("' + splitstring[i] + '")').prev().prop('checked', true);

            }

            if (Status == "Active") {
                $(".switch-wrapper").switchButton({
                    checked: true
                });
            }
            else {
                $(".switch-wrapper").switchButton({
                    checked: false
                });
            }

        }
            function showDetail(value) {

                $("#Div1").dialog("open");
                var $tr = $(value).closest('tr'); // gets closest parent tr element to the a
               
                var UserId = $(value).attr("title")

                $.ajax({
                    type: "POST",
                    url: "AssignRole.aspx/GetDetails",
                    data: JSON.stringify({ UserID: UserId }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (r) {
                       
                        $("#tbl").empty();

                        if (r.d.length > 1)
                        {
                           
                            $("#tbl").append("<tr><td> <b>Name </b></td> <td><b>Roles</b></td> <td> <b>Created By</b>‎</td><td><b>Status‎</b></td><td><b>Remark</b>‎</td><td><b>Date</b>‎</td></tr>");

                            for (var i = 1; i < r.d.length; i++) {

                                $("#tbl").append("<tr><td>" + r.d[i][0] + "</td><td>" + r.d[i][1] + "</td><td>" + r.d[i][2] + "</td><td>" + r.d[i][3] + "</td> <td>" + r.d[i][4] + "</td> <td>" + r.d[i][5] + "</td></tr>");
                            }
                        }

                        else { $("#tbl").append("<tr><td><span style='color:white'>No Details Available</span>‎</td></tr>"); };

                       
                    },
                    failure: function (r) {
                        alert(r.d);
                    },
                    error: function (r) {
                        alert(r.d);
                    }
                });
            }
        

       
   

    </script>





    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Role(s)</legend>
                    <div style="width: 100%;">


                        <asp:Panel runat="server" ID="panel2" Width="100%" HorizontalAlign="center">
                            <div>
                                <table width="100%">
                                    <tr>
                                        <td align="left">
                                            <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                                style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px; height: 68px;">
                                                <tr style="font-weight: bold; text-align: left; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">User Name
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtUserName" CssClass="textEntry1" runat="server" Width="170px"></asp:TextBox>

                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold; text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma; font-size: small;">Status
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtStatus" runat="server"></asp:TextBox>

                                                    </td>
                                                </tr>



                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                                        <div align="center" style="padding: 3px;">
                                                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px" OnClick="btnSearch_Click" />&nbsp;
                                                            <asp:Button ID="btnShowAll" runat="server" Text="Show All" CssClass="button" Width="70px" OnClick="btnShowAll_Click"  />
                                                        </div>







                                                    </td>

                                                </tr>
                                                <tr runat="server" visible="false">
                                                    <td>
                                                        <div align="left" style="padding: 5px;">
                                                            <input type="button" id="btnclick" value="+ Create Role" class="button" /><span>
                                                                <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label></span>
                                                        </div>
                                                    </td>

                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </asp:Panel>


                    </div>

                </fieldset>

                <div id="dialog" style=" background-color: #3B5998; color: white; width: 700px; height: 180px; display:none;">


                    <asp:Panel ID="pnl" runat="server" Style="background-color: #3B5998; color: white; width: 600px; height: 180px;">

                        <table cellpadding="3" cellspacing="3" width="100%">
                            <tr>
                                <td class="bold" style="border: 1px solid #C0C0C0;" align="right">&nbsp; &nbsp; Inspection Officer
                                &nbsp;<font size="1" color="red">*</font>
                                </td>
                                <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;">&nbsp; &nbsp;<asp:DropDownList Width="220px" runat="server" ID="drp_Inspectors">
                                </asp:DropDownList>

                                </td>
                                <td class="bold" style="border-style: solid solid solid none; border-width: 1px; height: 25px; border-color: #C0C0C0;" align="right">&nbsp; &nbsp;Roles &nbsp;<font size="1" color="red">*</font>

                                </td>
                                <td style="border-style: solid solid solid none; vertical-align: middle; border-width: 1px; border-color: #C0C0C0; height: 25px; width: 25%;">&nbsp;&nbsp;
                                <asp:CheckBoxList runat="server" ID="chklistRole">
                                   
                                </asp:CheckBoxList>

                                  
                                </td>
                            </tr>

                            <tr>
                                <td class="bold" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;" align="right">&nbsp; &nbsp; Status &nbsp;<font size="1" color="red">*</font>

                                </td>
                                <td colspan="3" style="border-style: none solid solid none; vertical-align: middle; border-width: 1px; height: 30px; border-color: #C0C0C0;">

                                  
                                    <div class="switch-wrapper">
                                        <input type="checkbox" value="1" id="chcActive" checked>
                                    </div>
                                </td>
                            </tr>
                             <tr>
                                 <td class="bold" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;" align="right">  Remark &nbsp;&nbsp;</td>
                                <td colspan="3" style="border-style: none solid solid none; vertical-align: middle; border-width: 1px; height: 30px; border-color: #C0C0C0;">
                                    <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" Width="265px"></asp:TextBox>
                                </td>

                            </tr>
                            <tr>

                                <td align="center" colspan="4">
                                    <asp:HiddenField ID="hdnStatus" runat="server" />
                                     <asp:HiddenField ID="hdnSavetext" runat="server" />
                                     <asp:HiddenField ID="lblUserID" runat="server" ></asp:HiddenField>
                                    <asp:Button ID="BtnSave" runat="server"  class="button" OnClick="btn_Save_Click" />

                                    <span id="msg" style="color: red;"></span>
                                </td>

                            </tr>
                        </table>


                    </asp:Panel>

                </div>


                   <div id="Div1" style=" display:none; background-color: #3B5998; color: white; width: 700px; height: 180px;">


                 <table align="right" id="tbl" width="90%" cellpadding ="0 "cellspacing="0"  style="text-align:center;" >
                        

                    </table>

                </div>

            </td>
        </tr>

        <tr>

            <td>

                <asp:GridView CssClass="mGrid1" EmptyDataText="No Records Found."
                     runat="server" ID="gridRoles" Width="100%"
                    AutoGenerateColumns="False">
                    <EmptyDataRowStyle HorizontalAlign="Center" />
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>


                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="User">
                            <ItemTemplate>
                                <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("InspOfficerName") %>'></asp:Label>

                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Roles">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblRoles" Text='<%#Bind("Roles") %>' />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="30%" />
                            <ItemStyle HorizontalAlign="Center" Width="30%" />
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="Remark">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblRemark" Text='<%#Bind("Remark") %>' />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="30%" />
                            <ItemStyle HorizontalAlign="Center" Width="30%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Created By">
                            <ItemTemplate>
                                <asp:Label ID="lblAOName" runat="server" Text='<%#Bind("AOName") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server" Text='<%#Bind("Status") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Created On">
                            <ItemTemplate>
                                <asp:Label ID="lblDate" runat="server" Text='<%#Bind("Date") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:HyperLink ID="Hy" runat="server" Font-Size="X-Small" Font-Names="tahoma" Style="cursor: pointer;" title='<%# Eval("UserID") %>' ForeColor="#3B5998" Font-Bold="True" OnClick="showDialog(this);">Edit</asp:HyperLink>
                                <asp:HiddenField ID="hdnId" runat="server" Value='<%# Bind("Roles") %>' />
                                
                                
                                <asp:TextBox ID="TextBox1" runat="server" Text='<%#Bind("Status") %>' style="display:none"></asp:TextBox>
                                ||
                                    <asp:HyperLink ID="lnkDetails" runat="server" Font-Size="X-Small" Font-Names="tahoma" Style="cursor: pointer;" title='<%# Eval("UserID") %>' ForeColor="#3B5998" Font-Bold="True" OnClick="showDetail(this);">View LOG</asp:HyperLink>

                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="14%" />
                            <ItemStyle HorizontalAlign="Center" Width="14%" />
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    <EditRowStyle HorizontalAlign="Center" />
                </asp:GridView>
            </td>
        </tr>
    </table>



</asp:Content>
