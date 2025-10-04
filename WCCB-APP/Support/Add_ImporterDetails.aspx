<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Add_ImporterDetails.aspx.cs" MaintainScrollPositionOnPostback="true" Inherits="Admin_Add_ImporterDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <script type="text/javascript" src="../JS/jquery-1.6.min.js"></script>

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
            top: 60%;
            z-index: 1020;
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
    <script type="text/javascript">

        var specialKeys = new Array();
        specialKeys.push(8); //Backspace
        function IsNumeric(e) {
            var keyCode = e.which ? e.which : e.keyCode
            var ret = ((keyCode >= 48 && keyCode <= 57) || specialKeys.indexOf(keyCode) != -1);
            //document.getElementById("error").style.display = ret ? "none" : "inline";
            return ret;
        }
        $(document).ready(function () {

            $(function () {
                debugger;
                modalPosition();
                $(window).resize(function () {
                    modalPosition();
                });
                $('[Id$=btnbutton]').click(function () {
                    var iecodelenth = $('[Id$=txtiecode]').val();
                    if ($('[Id$=txtiecode]').val() != "") {
                        if (iecodelenth.length != 10) {
                            alert('Please enter 10 digits IECODE');
                            return false;
                        }
                    }
                 
                  
                    
                    //txtcompanyName
                });
                $('.edit').click(function (e) {
                    debugger;
                    $('.modal, .modal-backdrop').fadeIn('fast');
                    var tr = $(this).closest('tr');
                    var state = tr.find('.State_Name').text();
                    var stalenth = state.length;

                    $('[Id$=HdnIec]').val(tr.find('.IECODE').text());
                    $('[Id$=Txtcompany]').val(tr.find('.ComapnyName').text());
                    $('[Id$=txtAdd]').val(tr.find('.ImpAddress').text());
                    $('[Id$=txtPinNo]').val(tr.find('.PinNo').text());
                    $('[Id$=txtCity]').val(tr.find('.City').text());
                    if (state != "") {
                        if (stalenth == 2) {
                            $('[Id$=ddlstateName]').val(tr.find('.State_Name').text());
                        }
                        else {
                            $('[Id$=ddlstateName]').find('option:selected').text(state);
                        }
                    }
                    $('[Id$=TxtPhoneNo]').val(tr.find('.TelePhone').text());
                    $('[Id$=TxtMobileNo]').val(tr.find('.Mobile').text());
                    $('[Id$=TxtE_mail]').val(tr.find('.Email').text());

                    e.preventDefault();

                });
                $('.close-modal').click(function (e) {
                    $('.modal, .modal-backdrop').fadeOut('fast');
                });
                $('[Id$=btn_submi]').click(function () {
                    debugger;

                    
                    var filter = /^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/;
                    var valvalue = $('[Id$=TxtE_mail]').val();
                    if ($('[Id$=Txtcompany]').val() == "") {
                        $('[Id$=btn_submi]').prop('clicked', false);
                        $('[Id$=errorid]').text('Enter Company Name.');
                        return false;
                    }
                    if (valvalue != "") {
                        if (filter.test(valvalue)) {
                            $('[Id$=errorid]').hide();
                            return true;
                        }
                    

                    else {
                        $('[Id$=btn_submi]').prop('clicked', false);
                        $('[Id$=errorid]').text('Invalid Emailid');
                        $('[Id$=errorid]').show();
                        return false;
                        }
                    }
                    else
                    {
                        $('[Id$=errorid]').hide();
                    }

                });

                $('[Id$=Btncancelimp]').click(function () {
                    $('[Id$=txtiecode]').val("");
                    $('[Id$=txtcompanyName]').val("");
                    $('[Id$=txtaddress]').val("");
                    $('[Id$=TxtPin]').val("");
                    $('[Id$=txtCityName]').val("");
                    $('[Id$=ddlState]').val('0')
                    $('[Id$=txtPhone]').val("");
                    $('[Id$=txtMobile]').val("");
                    $('[Id$=txtEmailID]').val("");
                });

                $('[Id$=Btncancel]').click(function () {
                    $('[Id$=HdnIec]').val("");
                    $('[Id$=Txtcompany]').val("");
                    $('[Id$=txtAdd]').val("");
                    $('[Id$=txtPinNo]').val("");
                    $('[Id$=txtCity]').val("");
                    $('[Id$=ddlstateName]').val('0')
                    $('[Id$=TxtPhoneNo]').val("");
                    $('[Id$=TxtMobileNo]').val("");
                    $('[Id$=TxtE_mail]').val("");
                });
            });
            function modalPosition() {
                var width = $('.modal').width();
                var pageWidth = $(window).width();
                var x = (pageWidth / 2) - (width / 2);
                $('.modal').css({ left: x + "px" });
            }

            $('[Id$=txtiecode]').blur(function () {
                debugger;
                var Iecode = $('[Id$=txtiecode]').val();
                $.ajax({
                    url: "Add_ImporterDetails.aspx/getIecode",
                    data: JSON.stringify({ Iecode: Iecode }),
                    dataType: "json",
                    type: "Post",
                    contentType: "application/json; chartset=utf-8",
                    success: function (data) {
                        var datadone = data.d;
                        if (datadone == "1") {
                            alert("This IECODE already exits.");
                            $('[Id$=txtiecode]').val("");
                        }
                    },
                    error: function () {
                        alert("Error loading data! Please try again.");
                    }
                })
            });

        });
    </script>
    <table width="100%">
        <tr>
            <td colspan="1">
                <fieldset style="margin: 0;" runat="server" id="Fieldset2" class="login">
                    <legend>Search Importer</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr align="right">
                            <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;">IECODE NO.
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">
                                <asp:TextBox ID="TxtSearchIecode" runat="server"  MaxLength="10" Width="264px">
                                </asp:TextBox>
                            </td>
                        </tr>
                        <tr align="right">
                            <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;">Company Name.
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">
                                <asp:TextBox ID="TxtSearchComapanyname" runat="server"   Width="264px">
                                </asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" style="font-family: tahoma; font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">

                                <asp:Button ID="BtnSearch" runat="server" Text="Search Importer" CausesValidation="false" Width="100px" CssClass="button" OnClick="BtnSearch_Click" />
                                <asp:Button ID="BtnSearchCancel" runat="server" Text="Cancel" CausesValidation="false" Width="100px" CssClass="button" OnClick="BtnSearchCancel_Click"/>
                            </td>
                        </tr>
                    </table>
                </fieldset>

            </td>
        </tr>
        <tr>
            <td colspan="2">
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>ADD IMPORTER</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr align="right">
                            <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;">IECODE NO. <span style="color: Red; font-size: x-small;">*</span>
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">
                                <asp:TextBox ID="txtiecode" runat="server" onkeypress="return IsNumeric(event);" ondrop="return false;" onpaste="return false;" MaxLength="10" Width="264px">
                                </asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter IECODE Code"
                                    ControlToValidate="txtiecode" Display="None" ValidationGroup="CreateNew"></asp:RequiredFieldValidator><br />
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px; width: 25%;">Company Name <span style="color: Red; font-size: x-small;">*</span></td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">
                                <asp:TextBox ID="txtcompanyName" runat="server" Width="264px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Company Name"
                                    ControlToValidate="txtcompanyName" Display="None" ValidationGroup="CreateNew"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">Address
                            </td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                <asp:TextBox ID="txtaddress" runat="server" Width="263px" TextMode="MultiLine"> </asp:TextBox>

                            </td>






                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">Pin No</td>
                            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                <asp:TextBox ID="TxtPin" runat="server" Width="260px" MaxLength="6" onkeypress="return IsNumeric(event);" ondrop="return false;" onpaste="return false;"></asp:TextBox>
                                <%--  <asp:RequiredFieldValidator ValidationGroup="CreateNew" ID="RFAO08" runat="server"
                                    ErrorMessage="Select Port Name" Display="None" ControlToValidate="ddlPort" InitialValue="0"></asp:RequiredFieldValidator>--%>
                            </td>

                        </tr>
        </tr>
        <tr align="right">
            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">City
            </td>
            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                <asp:TextBox ID="txtCityName" runat="server" Width="260px"> </asp:TextBox>

            </td>
            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">State
            </td>
            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                <%-- <asp:TextBox ID="txtstate" runat="server" Width="260px"> </asp:TextBox>--%>
                <asp:DropDownList ID="ddlState" runat="server">
                </asp:DropDownList>
            </td>
        </tr>
        <tr align="right">
            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">Phone
            </td>
            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                <asp:TextBox ID="txtPhone" runat="server" Width="260px" onkeypress="return IsNumeric(event);" ondrop="return false;" onpaste="return false;"
                    MaxLength="12"></asp:TextBox>

            </td>
            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">Mobile
            </td>
            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                <asp:TextBox ID="txtMobile" runat="server" Width="260px" MaxLength="10" onkeypress="return IsNumeric(event);" ondrop="return false;" onpaste="return false;"></asp:TextBox>

            </td>
        </tr>
        <tr align="right">
            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; font-weight: bold; font-family: tahoma; text-align: left; padding-left: 5px;">E-mail ID
            </td>
            <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                <asp:TextBox ID="txtEmailID" runat="server" Width="260px"> </asp:TextBox>
                <asp:RegularExpressionValidator ID="RegEmail" ValidationGroup="CreateNew" runat="server"
                    ControlToValidate="txtEmailID" ErrorMessage="Email-ID not in correct format."
                    Display="None" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
            </td>
            <td id="Td1" runat="server" colspan="2" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0">&nbsp;
            </td>
        </tr>

        <tr>
            <td colspan="4" align="center" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; font-family: tahoma; font-weight: bold; text-align: center">
                <div align="center" runat="server" id="DIV_ER" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                    <asp:Label ID="lbl_Error" runat="server" Width="500px"></asp:Label>
                </div>
                <div align="center" style="width: 100%;">
                    <span id="error" style="color: Red; display: none">* Input digits (0 - 9)</span>
                </div>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="DIV_SC" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="4" align="center" style="font-family: tahoma; font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" HeaderText="The following field(s) are required: -"
                    ValidationGroup="CreateNew" ShowMessageBox="true" ShowSummary="false" />
                <asp:Button ID="btnbutton" runat="server" CssClass="button" Text="Create Importer" ValidationGroup="CreateNew"
                    Width="100px" OnClick="btnbutton_Click"></asp:Button>
                &nbsp;<asp:Button ID="Btncancelimp" Text="Cancel" runat="server" CssClass="button" Width="100px" />
            </td>
        </tr>
    </table>
    </fieldset>
            </td>
        </tr>
    </table>
    <table width="100%">
        <tr>
            <td colspan="2">&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <fieldset style="margin: 0;" runat="server" id="Fieldset1" class="login">
                    <legend>LIST OF IMPORTERS REGISTERED</legend>
                    <table width="100%">
                        <tr>
                            <td colspan="2" align="center">

                                <asp:GridView ID="GVUsersAvailable" runat="server" AutoGenerateColumns="false"
                                    Height="105px" CssClass="mGrid1" PagerStyle-CssClass="pgr" EmptyDataText="No Record Found....."
                                    Width="100%" PageSize="10" AllowPaging="true" Font-Size="Smaller" OnPageIndexChanging="GVUsersAvailable_PageIndexChanging">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IEC No.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIECno" runat="server" Text='<%#Eval("IECODE") %>' CssClass="IECODE"> </asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Company Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcompanyname" runat="server" Text='<%#Eval("ComapnyName") %>' CssClass="ComapnyName"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Address">
                                            <ItemTemplate>
                                                <asp:Label ID="lblImpAdd" runat="server" Text='<%#Eval("ImpAddress") %>' CssClass="ImpAddress"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Pin No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPIN" runat="server" Text='<%#Eval("PIN") %>' CssClass="PinNo"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="City">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCity" runat="server" Text='<%#Eval("City") %>' CssClass="City"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="State">
                                            <ItemTemplate>
                                                <asp:Label ID="lblstate" runat="server" Text='<%#Eval("State_Name") %>' CssClass="State_Name"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Mobile">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMobile" runat="server" Text='<%#Eval("Mobile") %>' CssClass="Mobile"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Phone No.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTelephone" runat="server" Text='<%#Eval("TelePhone") %>' CssClass="TelePhone"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Email ID">
                                            <ItemTemplate>
                                                <asp:Label ID="lblimpemailid" runat="server" Text='<%#Eval("Email") %>' CssClass="Email"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkEdit"  runat="server" Text="Edit" 
                                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Small" CssClass="edit"></asp:LinkButton>
                                                <%-- &nbsp; | &nbsp;
                                                <asp:LinkButton ID="lnkBtnDlt" CommandName="Delete" runat="server" Text="Delete" CommandArgument='<%#Eval("IECODE") %>'
                                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Small"></asp:LinkButton>--%>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle HorizontalAlign="Right" />
                                </asp:GridView>
                                <asp:Label ID="lblGVMessage" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>

    <%--  <asp:Button ID="btn_open" runat="server" Text="Open Login page" CssClass="openModal" />--%>
    <div class="modal">
        <div class="modal-header">
            <p class="close-modal">Update Importer</p>
            <%--<h3 class="close-modal"> <a class="close-modal" href="#">&times;</a></h3>--%>
        </div>
        <div class="modal-body">

            <table width="100px">
                <tr align="right">
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">Company Name</td>
                    <td align="left" style="font-weight: bold; font-family: tahoma; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;" colspan="2">
                        <asp:TextBox ID="Txtcompany" runat="server"></asp:TextBox>
                        <asp:HiddenField ID="HdnIec" runat="server" />
                    </td>
                </tr>
                <tr align="right">
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">Address</td>
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">
                        <asp:TextBox ID="txtAdd" runat="server" TextMode="MultiLine"></asp:TextBox>
                    </td>
                </tr>
                <tr align="right">
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">Pin No</td>
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">
                        <asp:TextBox ID="txtPinNo" runat="server" onkeypress="return IsNumeric(event);" ondrop="return false;" onpaste="return false;" MaxLength="6"></asp:TextBox>
                    </td>
                </tr>
                <tr align="right">
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">City</td>
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">
                        <asp:TextBox ID="txtCity" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr align="right">
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">State</td>
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">
                        <asp:DropDownList ID="ddlstateName" runat="server"></asp:DropDownList>
                    </td>
                </tr>
                <tr align="right">
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">Phone No</td>
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">
                        <asp:TextBox ID="TxtPhoneNo" runat="server" onkeypress="return IsNumeric(event);" ondrop="return false;" onpaste="return false;" MaxLength="12"></asp:TextBox>
                    </td>
                </tr>
                <tr align="right">
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">Mobile</td>
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">
                        <asp:TextBox ID="TxtMobileNo" runat="server" onkeypress="return IsNumeric(event);" ondrop="return false;" onpaste="return false;" MaxLength="10"></asp:TextBox>
                    </td>
                </tr>
                <tr align="right">
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">E-mail ID</td>
                    <td style="border: 1px solid #C0C0C0; font-family: tahoma; font-weight: bold; text-align: left; padding-left: 5px; width: 25%;" colspan="2">
                        <asp:TextBox ID="TxtE_mail" runat="server"></asp:TextBox>

                    </td>
                </tr>

            </table>

        </div>
        <div class="modal-footer" style="text-align: center;">
            <asp:Button ID="btn_submi" runat="server" Text="Update" OnClick="btn_submi_Click" CssClass="button" />
            &nbsp;
         <asp:Button ID="Btncancel" runat="server" Text="Cancel" CssClass="button" />
            <asp:Button ID="btn_close" runat="server" Text="OK" CssClass="modalOK close-modal" Style="display: none;" /><br />
            <span id="errorid" style="color: Red;"></span>

        </div>
    </div>
    <div class="modal-backdrop"></div>



</asp:Content>
