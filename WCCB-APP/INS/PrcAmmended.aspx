<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="PrcAmmended.aspx.cs" Inherits="AO_PrcAmmended" MaintainScrollPositionOnPostback="true"
    Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="CD" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD"
    TagPrefix="PRD" %>
<%@ Register Src="~/UserControl/Scrutiny.ascx" TagName="SCRPRD" TagPrefix="SCR" %>
<%@ Register Src="~/UserControl/CHADetails.ascx" TagName="chadetails" TagPrefix="cha" %>
<%@ Register Src="~/UserControl/ChaRepDetails.ascx" TagName="CHAREP" TagPrefix="REP" %>
<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagName="ConsignmentDocs" TagPrefix="CDocs" %>
<%@ Register Src="~/UserControl/ClarificationHist.ascx" TagName="Clarification" TagPrefix="CLAR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
  
 <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script type="text/javascript" src="../JS/jquery-ui-1.12.1.custom.min.js"></script>

    <script src="../JS/jquery.validationEngine.js" type="text/javascript"></script>

    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script>  

    <style type="text/css">
        .blinkytext {
            font-family: Arial, Helvetica, sans-serif;
            font-size: 1.2em;
            text-decoration: blink;
            font-style: normal;
            font-weight: bold;
        }

        .QuickLinksFlyoutPopup {
            background-color: white;
            border: solid 1px silver;
            padding: 0px;
        }

        .list {
            font-family: Verdana;
            font-size: 8pt;
            color: Black;
            font-weight: bold;
            text-decoration: none;
            padding: 0px;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }

        .style1 {
            height: 18px;
        }
    </style>

    <script type="text/javascript" language="javascript">





        function checkSample(txtbox) {
            if (txtbox.value == "0") {
                alert('Number of Samples Can not be 0');
                txtbox.value = "1";
            }
        }

        function AlertClearification(thisValue) {
            if (thisValue.value == "3") {
                if (confirm('If one product send to clarification, Whole application will send for clarification automatically.Do you want to process?') == true) {
                    setTimeout('__doPostBack(\'drp_ScrStatus\',\'\')', 0)
                }
                else {

                    thisValue.value = "0";
                    return false;
                }
            }
            else {
                setTimeout('__doPostBack(\'drp_ScrStatus\',\'\')', 0)
            }
        }
        //*************Added By Jitendra as on 01.03.2016********************************//

        window.onload = function () {
            debugger;
            //Get total no. of CheckBoxes in side the GridView.
            TotalChkBx = parseInt('<%= this.grd_Scrutiny.Rows.Count %>');
           //Get total no. of checked CheckBoxes in side the GridView.
            Counter = 0;
          // var GridVwHeaderChckbox = document.getElementById("<%=grd_Scrutiny.ClientID %>");
           // document.getElementById("<%=hdnChkSelectAll.ClientID %>").value = '1';
                  //  for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                      //  GridVwHeaderChckbox.rows[i].cells[6].getElementsByTagName("Select")[0].disabled = false;
                      //  GridVwHeaderChckbox.rows[i].cells[8].getElementsByTagName("textarea")[0].disabled = false;
                     // if (GridVwHeaderChckbox.rows[i].cells[10].getElementsByTagName("INPUT")[0].value == "N") {
                            //GridVwHeaderChckbox.rows[i].cells[4].getElementsByTagName("Select")[0][1].selected = true;
                           // GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].checked = true;
                           // GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("INPUT")[0].value = '0';
                           // GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("INPUT")[0].disabled = true;
                           // GridVwHeaderChckbox.rows[i].cells[6].getElementsByTagName("Select")[0][2].selected = true;
                           // GridVwHeaderChckbox.rows[i].cells[6].getElementsByTagName("Select")[0].disabled = true;
                        //}
                    //}
                 }
        //********************************End***********************************************//

        function SelectheaderCheckboxes(headerchk) {
                debugger
                var GridVwHeaderChckbox = document.getElementById("<%=grd_Scrutiny.ClientID %>");
                if (headerchk.checked) {
                    document.getElementById("<%=hdnChkSelectAll.ClientID %>").value = '1';
                    for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                        GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = headerchk.checked;
                        //GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].disabled = true;
                        GridVwHeaderChckbox.rows[i].cells[4].getElementsByTagName("Select")[0][1].selected = true;
                        GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[0].checked = true;
                        GridVwHeaderChckbox.rows[i].cells[6].getElementsByTagName("INPUT")[0].checked = true;
                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].checked = false;

                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[0].disabled = false;
                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].disabled = false;
                       // GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("Select")[0].disabled = false;
                       // GridVwHeaderChckbox.rows[i].cells[6].getElementsByTagName("Select")[0].disabled = false;
                        GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("Select")[0].disabled = false;
                        GridVwHeaderChckbox.rows[i].cells[8].getElementsByTagName("INPUT")[0].value = '1';
                       GridVwHeaderChckbox.rows[i].cells[8].getElementsByTagName("INPUT")[0].disabled = false;
                       GridVwHeaderChckbox.rows[i].cells[9].getElementsByTagName("textarea")[0].disabled = false;
                        //***********Added By jitendra as on 16.02.2016***************************************************//
                        // if (GridVwHeaderChckbox.rows[i].cells[9].getElementsByTagName("INPUT")[0].value == "N") {
                        //  GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("INPUT")[0].value = '0';
                        // GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].checked = true;
                        // GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("INPUT")[0].disabled = true;
                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].disabled = true;
                        // }
                        //**************************End*********************************************************************//

                    }
                }
                else {
                    document.getElementById("<%=hdnChkSelectAll.ClientID %>").value = '0';
                    for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                        GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = headerchk.checked;
                        // GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].disabled = true;
                        GridVwHeaderChckbox.rows[i].cells[4].getElementsByTagName("Select")[0][0].selected = true;
                        GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[0].checked = true;
                        GridVwHeaderChckbox.rows[i].cells[6].getElementsByTagName("INPUT")[0].checked = true;
                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].checked = true;

                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[0].disabled = false;
                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].disabled = false;

                        GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("Select")[0].disabled = true;
                        GridVwHeaderChckbox.rows[i].cells[8].getElementsByTagName("INPUT")[0].value = '';
                        GridVwHeaderChckbox.rows[i].cells[8].getElementsByTagName("INPUT")[0].disabled = true;
                        GridVwHeaderChckbox.rows[i].cells[9].getElementsByTagName("textarea")[0].disabled = false;
                    }
                }
            }
        // For item Grid 

        function SelectheaderItemCheckboxes(headerchk) {
            debugger
            var GridVwHeaderChckbox = document.getElementById("<%=grdItem.ClientID %>");
            if (headerchk.checked) {
                document.getElementById("<%=hdnChkSelectAllItems.ClientID %>").value = '1';
                    for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                        GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = headerchk.checked;
                        //GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].disabled = true;
                    }
                }
                else {
                    document.getElementById("<%=hdnChkSelectAllItems.ClientID %>").value = '0';
                    for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                        GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = headerchk.checked;
                        //GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].disabled = true;

                    }
                }
        }
        //
        // For Show Item Grid
        function CheckAll() {
          
            var intIndex = 0;
            var rowCount = document.getElementById("<%=chkEditInfo.ClientID %>").getElementsByTagName("input").length;
            var ChkValue = document.getElementById("<%=chkEditInfo.ClientID %>");
            alert(rowCount);
             var checkBoxArray = elementRef.getElementsByTagName('input');
             var checkBoxSelectedItems1 = new Array();
             for (intIndex = 0; intIndex < rowCount; intIndex++) {
                 
                 var checkBoxRef = checkBoxArray[i].value;
                 alert(checkBoxRef);
                 if (ChkValue[intIndex].checked) {

                     checkBoxSelectedItems1.push(ChkValue[intIndex].value);
                     //alert('jitendra');
                 }
                 //if (document.getElementById('checkAll').checked == true)
                 //{
                 //    alert('jitendara');
                 //}

             }
         }


        //

        //************************Added By Jitendra as on 01.03.2016********************************//
       // function ChildCheckandUncheck(chkBxSelect, drp_ScrStatus, rbtn_SampleReq, drp_SampleType, txt_NoOfSamples, txt_Clarification, hdnFIPS_Reco) {
        function ChildCheckandUncheck(chkBxSelect, drp_ScrStatus, phy_SampleReq, rbtn_SampleReq, drp_SampleType, txt_NoOfSamples, txt_Clarification) {

            debugger
            //var chkBxSelect1 = document.getElementById(chkBxSelect);
            var radio = rbtn_SampleReq.getElementsByTagName("input");
            var Phyradio = phy_SampleReq.getElementsByTagName("input");
            if (chkBxSelect.checked == false) {

                drp_ScrStatus.options[0].selected = true;

                rbtn_SampleReq.disabled = false;
                phy_SampleReq.disabled = false;

                //drp_SampleType.options[0].selected = true;
                drp_SampleType.disabled = true;
                //txt_Clarification.disabled = false;
                txt_NoOfSamples.value = "";
                txt_NoOfSamples.disabled = false;
                txt_Clarification.prop('disabled', true);
                //txt_Clarification.value = "";


            }
            else if (chkBxSelect.checked) {
                var radio = rbtn_SampleReq.getElementsByTagName("input");
                var Phyradio = phy_SampleReq.getElementsByTagName("input");

                drp_ScrStatus.options[1].selected = true;
                //drp_ScrStatus.disabled = false;

                //rbtn_SampleReq.firstChild.checked = true;
                // var radio = rbtn_SampleReq.getElementsByTagName("input");

                // radio[0].checked = true;
                //radio[1].checked = false;
                //Phyradio[0].checked = true;
                // Phyradio[1].checked = false;
                rbtn_SampleReq.disabled = false;
                phy_SampleReq.disabled = false;
                //drp_SampleType.options[0].selected = true;
                drp_SampleType.disabled = false;

                //txt_NoOfSamples.value = "1";
                txt_NoOfSamples.disabled = false;

                //txt_Clarification.value = "";
                // txt_Clarification.disabled = false;
                //***********Added By jitendra as on 16.02.2016**************//

                //if (hdnFIPS_Reco.value == "N")
                // {
                //     txt_NoOfSamples.value = "0";
                //     radio[0].checked = false;
                //     radio[1].checked = true;
                //     txt_NoOfSamples.disabled = true;

                // }
                //***********************End**********************************//

            }
        }
        //*********************************End*******************************************************//

        $(document).ready(function () {
            /* Get the checkboxes values based on the class attached to each check box */
            $("#buttonClass").click(function () {
                getValueUsingClass();
            });

            /* Get the checkboxes values based on the parent div id */
            $("#buttonParent").click(function () {
                getValueUsingParentTag();
            });
        });

        function getValueUsingClass() {
            /* declare an checkbox array */
            var chkArray = [];

            /* look for all checkboes that have a class 'chk' attached to it and check if it was checked */
            $(".chk:checked").each(function () {
                chkArray.push($(this).val());
            });

            /* we join the array separated by the comma */
            var selected;
            selected = chkArray.join(',') + ",";

            /* check if there is selected checkboxes, by default the length is 1 as it contains one single comma */
            if (selected.length > 1) {
                alert("You have selected " + selected);
            } else {
                alert("Please at least one of the checkbox");
            }
        }

        function getValueUsingParentTag() {
            var chkArray = [];

            /* look for all checkboes that have a parent id called 'checkboxlist' attached to it and check if it was checked */
            $("#checkboxlist input:checked").each(function () {
                chkArray.push($(this).val());
            });

            /* we join the array separated by the comma */
            var selected;
            selected = chkArray.join(',') + ",";

            /* check if there is selected checkboxes, by default the length is 1 as it contains one single comma */
            if (selected.length > 1) {
                alert("You have selected " + selected);
            } else {
                alert("Please at least one of the checkbox");
            }
        }

    </script>
       <%--//**********  Added By nandan Rai date (29/01/2016)*************--%>
    <script type="text/javascript">
        $(document).ready(function () {
            var PADR = '<%=Session["LPADR"]%>';
            $('[Id$=LblPADRMSG]').hide();
            if (PADR == 'PADR') {
                $('[Id$=LblPADRMSG]').show();
                $('[Id$=LblPADRMSG]').text('Application for PADS');
                $('[Id$=Fieldset5]').hide();
            }
 $('[Id$=txt_NoOfSamples]').keyup(function (evt) {
                debugger;
                var tr = $(this).closest('tr');
                var noof = tr.find($('[Id$=txt_NoOfSamples]')).val();
                var isvalid;
                isvalid = isNum(evt)
                if (isvalid == false) {
                    tr.find($('[Id$=txt_NoOfSamples]')).val("");
                }

            });
            function isNum(evt) {

                var charCode = (evt.which) ? evt.which : event.keyCode
                  if ((charCode >= 48 && charCode <= 57) || (charCode >= 96 && charCode <= 105))
                    return true;

                return false;
            }
        });

    </script>
      <%--//**********  End nandan Rai*************--%>
    <%-- <asp:ScriptManager ID="scrtmgt" runat="server"></asp:ScriptManager>--%>
  <%-- <asp:UpdatePanel ID="updmain" runat="server" UpdateMode="Conditional">
        <ContentTemplate>--%>
    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
         <tr>
            <td class="auto-style1">
                <center>
                    <br />
                      <!--Created by nandan rai(29/01/2016) for PADR MASG-->
                     <asp:Label ID="LblPADRMSG" runat="server" Font-Bold="true" ForeColor="#ff5050"></asp:Label>
                    <br />
               
                    </center>
            </td>
        </tr>  <!--end Created by nandan rai-->
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="fldset_CHADetails" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Custom House Agent's Details</legend>
                    <cha:chadetails runat="server" ID="CHA" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Basic Consignment Details</legend>
                    <CD:ConsignmentDetails ID="ConD" runat="server" />
                    <asp:HiddenField ID="hdnConsignID" runat="server" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment Product(s) Details </legend>
                    <PRD:ConsignmentPRD runat="server" ID="prd" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment Document Details </legend>
                    <CDocs:ConsignmentDocs runat="server" ID="Cdocs" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset5" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">CHA's Representative For Sampling Details </legend>
                    <REP:CHAREP runat="server" ID="CHAREP" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset6" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Clarification History</legend>
                    <CLAR:Clarification runat="server" ID="ghg" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <%-- <fieldset runat="server" id="Fieldset7" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Scrutiny Options</legend>
                    <SCR:SCRPRD runat="server" ID="scrutiny" />
                </fieldset>--%>
                <fieldset runat="server" id="Fieldset56" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Scrutinization Options</legend>
                    <%-- <asp:UpdatePanel runat="server" ID="uppnl" UpdateMode="Always">
                        <ContentTemplate>--%>
                    <%--  <asp:GridView runat="server" ID="grd_Scrutiny" Width="100%" CssClass="mGrid1" AutoGenerateColumns="False">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label ID="SRNO" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                            <asp:HiddenField runat="server" ID="hdn_HS" Value='<%#Bind("HS")%>' />
                                            <asp:HiddenField runat="server" ID="hdn_ITEM" Value='<%#Bind("ITM")%>' />
                                            <asp:HiddenField runat="server" ID="hdn_Prd" Value='<%#Bind("PRD")%>' />                                          
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="HS Code" DataField="HS">
                                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                        <ItemStyle HorizontalAlign="Center" Width="8%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Product" DataField="PRD">
                                        <HeaderStyle Width="18%" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Scrutiny Status">
                                        <ItemTemplate>
                                            <asp:DropDownList Font-Bold="true" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drp_ScrStatus_IndexChanged"
                                                ID="drp_ScrStatus">
                                                <asp:ListItem Selected="True" Text="-Select-" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="Accept" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Reject" Value="2"></asp:ListItem>                                              
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sample Required ?">
                                        <ItemTemplate>
                                            <asp:RadioButtonList RepeatDirection="Horizontal" OnSelectedIndexChanged="rbtn_SampleReq_IndexChanged"
                                                AutoPostBack="true" Enabled="false" Font-Bold="true" runat="server" ID="rbtn_SampleReq">
                                                <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="No" Selected="True" Value="0"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sample Type">
                                        <ItemTemplate>
                                            <asp:DropDownList Font-Bold="true" ToolTip="In case if you wish to collect a radiation sample, Please select the 'Normal & Radiation Both' option from the list, An additional radiation sample will be added to the existing normal samples and the user will be charged accordingly."
                                                runat="server" Enabled="false" ID="drp_SampleType">
                                                <asp:ListItem Text="Normal Samples Only" Selected="True" Value="1"></asp:ListItem>                                              
                                                <asp:ListItem Text="Normal & Radiation Both" Value="3"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Number Of Samples">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" Enabled="false" Width="40px" MaxLength="2" ID="txt_NoOfSamples"></asp:TextBox>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remarks">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txt_Clarification" MaxLength="1000" Enabled="false"
                                                TextMode="MultiLine"></asp:TextBox>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="105px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Containers To Be Grounded">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Cont" runat="server" Text='<%# Bind("CNTRIDS") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>--%>
                    <asp:GridView Width="100%" CssClass="mGrid1" PagerStyle-CssClass="pgr" ForeColor="Black"
                        Font-Bold="false" AllowPaging="True" PageSize="5" EmptyDataText="No Data..."
                        AutoGenerateColumns="False" runat="server" ID="grd_NewCon" OnRowDataBound="grd_NewCon_RowDataBound">
                        <PagerSettings FirstPageText="First" LastPageText="Last" Position="Bottom" />
                        <Columns>
                            <asp:TemplateField HeaderText="SR NO" HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="HScode" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderText="HSCode">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Description" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderText="Description">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Risk Food Item" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblriskfood" runat="server" Text='<%#Eval("RiskFoodItem")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Temperature Controled" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbltempcontrol" runat="server" Text='<%#Eval("TemperatureControled")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Biologocal Hazard" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblbiologicalhzrd" runat="server" Text='<%#Eval("BiologicalHazard")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Comsumption Frequency" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblconsumptionfrequnc" runat="server" Text='<%#Eval("ComsumptionFrequency")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Current Food/Importer/Port(India)" HeaderStyle-ForeColor="White"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblPortIndia" runat="server" Text='<%#Eval("SamePort_InIndia")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Current Food item (Other Imprter)" HeaderStyle-ForeColor="White"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblSameOtherimporter" runat="server" Text='<%#Eval("CurrentFoodItemsame/OtherImporter")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Current Importer for current food(Test Result)" HeaderStyle-ForeColor="White"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblsamerestresult" runat="server" Text='<%#Eval("Fail_Test_Currentimp_food")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Other importer for current food(source Country)" HeaderStyle-ForeColor="White"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblsamerestresult" runat="server" Text='<%#Eval("Fail_Test_Otherimp_food")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Prohibited Alert" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblProhibited" runat="server" Text='<%#Eval("PhohibitedAlert")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Inspection Alert" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblInspection" runat="server" Text='<%#Eval("InspectionAlert")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <asp:GridView runat="server" ID="grd_Scrutiny" OnRowDataBound="grd_Scrutiny_RowDataBound"
                        Width="100%" CssClass="mGrid1" AutoGenerateColumns="False">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="SRNO" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                    <asp:HiddenField runat="server" ID="hdn_HS" Value='<%#Bind("HS")%>' />
                                    <asp:HiddenField runat="server" ID="hdn_ITEM" Value='<%#Bind("ITEM")%>' />
                                    <asp:HiddenField runat="server" ID="hdn_Prd1" Value='<%#Bind("PRD1")%>' />
                                    <asp:HiddenField runat="server" ID="hdn_INVOICE_SR_NO" Value='<%#Bind("INVOICE_SR_NO")%>' />
                                     <%--**************Added By Jitendra as on 02.03.2016****************--%>  
                                    <asp:HiddenField runat="server" ID="Hdn_Iecode" Value='<%#Bind("IECODE")%>' />                                 
                                     <asp:HiddenField runat="server" ID="hdnManf" Value='<%#Bind("Manf")%>' />
                                     <asp:HiddenField runat="server" ID="hdnCoO" Value='<%#Bind("CoO")%>' />
                               <%--*****************Added By Jitendra as on 09.03.2016***************************************************--%>
                                      <asp:HiddenField  ID="hdnFIPS_Reco" runat="server" />
                                     <asp:HiddenField  ID="hdnSlotNo" runat="server"  />
                                     <asp:HiddenField  ID="hdnRepetitionNo" runat="server" />
                                     <asp:HiddenField  ID="hdnSeqNo" runat="server" />
                                    <asp:HiddenField  ID="hdnType" runat="server" />
                                    <asp:HiddenField  ID="Hdn_AlertMsg" runat="server"/>
                                    <%--*****************End***************************************************--%>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Select">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkBxSelect" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkBxHeader" onclick="javascript:SelectheaderCheckboxes(this)" runat="server" />
                                    <%-- Select All--%>
                                </HeaderTemplate>
                            </asp:TemplateField>

                            <asp:BoundField HeaderText="HS Code" DataField="HS">
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" Width="8%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Product" DataField="PRD1">
                                <HeaderStyle Width="15%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Scrutiny Status">
                                <ItemTemplate>
                                    <asp:DropDownList Font-Bold="true" runat="server" Width="80px" AutoPostBack="true" onchange="return AlertClearification(this);"
                                        OnSelectedIndexChanged="drp_ScrStatus_IndexChanged" ID="drp_ScrStatus">
                                        <asp:ListItem Selected="True" Text="-Select-" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="Accept" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Reject" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Send For Clarification" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="Not In Scope" Value="4"></asp:ListItem>
                                       <%-- <asp:ListItem Text="Similar Product" Value="5" ></asp:ListItem>--%>
                                         
                                    </asp:DropDownList>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="Physical Examination Required ?">
                                <ItemTemplate>
                                    <asp:RadioButtonList RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="phy_SampleReq_IndexChanged"
                                        Font-Bold="true" runat="server" ID="phy_SampleReq">
                                        <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="No" Value="0" Enabled="true"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sealed Sample Required ?">
                                <ItemTemplate>
                                    <asp:RadioButtonList RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbtn_SampleReq_IndexChanged"
                                        Font-Bold="true" runat="server" ID="rbtn_SampleReq">
                                        <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="No" Value="0" Enabled="true"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sample Type">
                                <ItemTemplate>
                                    <asp:DropDownList Font-Bold="true" ToolTip="In case if you wish to collect a radiation sample, Please select the BOTH option from the list, An additional radiation sample will be added to the existing normal samples and the user will be charged accordingly."
                                        runat="server" Enabled="false"  ID="drp_SampleType">
                                        <asp:ListItem Text="Normal Samples Only" Selected="True" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Normal & Radiation Both" Value="3"></asp:ListItem>
                                        <%--******************Added By Jitendra as on 02.03.2016***************--%>
                                       <%-- <asp:ListItem Text="-NA-" Value="4"></asp:ListItem>--%>
                                       <%-- **********************End**************************************--%>
                                    </asp:DropDownList>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Number Of Samples">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" Enabled="false" Width="40px" MaxLength="2" ID="txt_NoOfSamples"></asp:TextBox>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="txt_Clarification" MaxLength="1000" Enabled="false"
                                        TextMode="MultiLine"></asp:TextBox>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="16%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Containers To Be Grounded">
                                <ItemTemplate>
                                    <asp:DropDownList ID="drpContainer" runat="server" Width="100px">
                                    </asp:DropDownList>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="10%" Visible="false" ItemStyle-Width="10%" HeaderText="FIPS Recommendation / Alert">
                                <ItemTemplate>
                                    <asp:LinkButton ID="Lnkscorecard" runat="server" 
                                        ToolTip="Click to see details" OnClick="Lnkscorecard_Click" Font-Bold="True"
                                        Font-Names="TAHOMA" Font-Size="7pt" ForeColor="#36648B"></asp:LinkButton>
                             
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Shelf Life Remaining(%)" Visible="false">
                                <ItemTemplate>
                               
                                     <asp:Label ID="lblShelfLife" runat="server" Text='<%# Bind("ShelfLife") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Food Category" Visible="false">
                                <ItemTemplate>
                                    <asp:DropDownList Font-Bold="true" ToolTip="Please choose Food Category."
                                        runat="server" Enabled="True" ID="drp_FoodCategory">
                                        <asp:ListItem Text="Normal " Selected="True" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Infant Nutrition" Value="2"></asp:ListItem>
                                         <asp:ListItem Text="Infant Milk " Value="3"></asp:ListItem>
                                         <asp:ListItem Text="Infant Formula" Value="4"></asp:ListItem>
                                         <asp:ListItem Text="Milk Cereal Based Complementary" Value="5"></asp:ListItem>
                                         <asp:ListItem Text="Processed Cereal Based Complementary" Value="6"></asp:ListItem>
                                         <asp:ListItem Text="Packaged Drinking Water And Mineral Water" Value="7"></asp:ListItem>                                        
                                    </asp:DropDownList>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                     <asp:HiddenField ID="hdnChkSelectAll" runat="server" Value="0" />
                    <%-- </ContentTemplate>
                    </asp:UpdatePanel>--%>
                    <table><tr><td valign="middle"><span style="font-weight:bold;">Remark:&nbsp;&nbsp;&nbsp;&nbsp;</span> <asp:TextBox ID="txtAORmrk" runat="server" TextMode="MultiLine" Width="500" Height="50"></asp:TextBox></td><td><asp:CheckBox ID="chkRmrkInsp" runat="server" ForeColor="Black" Text="Visible to TO" Font-Bold="true" Font-Size="X-Small" Visible="false"></asp:CheckBox><br /><asp:CheckBox ID="chkRmrkLab" runat="server" ForeColor="Black" Text="Visible to Lab" Font-Bold="true" Font-Size="X-Small" Visible="false"></asp:CheckBox></td></tr></table><br />
 <span style="font-size: xx-small; color: Black; font-weight: bold; font-family: Tahoma;">**Number of samples field accepts numeric values only and remarks are alphanumeric.<br />
                        ***In case if you need any clarification from the applicant regarding this NOC application, select the  option "Send For Clarification" grid above in Scrutiny Status column. .  </span>
                </fieldset>
            </td>
        </tr>
              <tr id="treditInfo" runat="server" visible="false">
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Select Information For Which Clarification is Required</legend>
                  <%--  <asp:UpdatePanel ID="upd123" runat="server">
                        <ContentTemplate>--%>

                    <asp:CheckBoxList ID="chkEditInfo" runat="server"  RepeatDirection="Horizontal" ForeColor="Black" Width="100%" CellPadding="3" 
                        CellSpacing="3" RepeatColumns="5" OnSelectedIndexChanged="chkEditInfo_SelectedIndexChanged" AutoPostBack="true"></asp:CheckBoxList>
              
                     <%--   </ContentTemplate>
                    </asp:UpdatePanel>--%>
                            </fieldset>
            </td>
        </tr>

        <tr id="trItems" runat="server" visible="false">
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset7" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Select Item(s) For Which Clarification is Required</legend>
                    <asp:GridView runat="server" ID="grdItem" Width="100%" CssClass="mGrid1" AutoGenerateColumns="False" EnableModelValidation="True">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="SRNO" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                    <asp:HiddenField runat="server" ID="hdn_HS" Value='<%#Bind("HS")%>' />
                                    <asp:HiddenField runat="server" ID="hdn_ITEM" Value='<%#Bind("ITEM")%>' />
                                    <%-- <asp:HiddenField runat="server" ID="hdnCFSLoc" Value='<%#Bind("CFSLocation") %>' />--%>
                                    <%-- <asp:HiddenField runat="server" ID="hdn_BOE" Value='<%#Bind("BOE")%>' />--%>
                                    <%--  <asp:HiddenField runat="server" ID="hdn_Prd1" Value='<%#Bind("PRD1")%>' />--%>
                                    <asp:HiddenField runat="server" ID="Hdn_Iecode" Value='<%#Bind("IECODE")%>' />
                                    <%--<asp:HiddenField runat="server" ID="HdnSorceCountry" Value='<%#Bind("sourcecountry")%>' />--%>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Select">
                                <ItemTemplate>
                                     <asp:CheckBox ID="chkBxSelectItems" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                                <HeaderTemplate>
                                     <asp:CheckBox ID="chkBxHeaderItems"  onclick="javascript:SelectheaderItemCheckboxes(this)" runat="server" />
                                    <%-- Select All--%>
                                </HeaderTemplate>
                            </asp:TemplateField>

                            <asp:BoundField HeaderText="Bill of Entry" DataField="BillofEntry">
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" Width="8%" />
                            </asp:BoundField>
                            
                            <asp:BoundField HeaderText="Importer Name" DataField="ImporterName">
                                <HeaderStyle HorizontalAlign="Center" Width="28%" />
                                <ItemStyle HorizontalAlign="Center" Width="28%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Item Description" DataField="ItemDesc">
                                <HeaderStyle Width="15%" />
                            <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                              <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation">
                                <HeaderStyle Width="15%" />
                            <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                        </Columns>
                    </asp:GridView>
                     <asp:HiddenField ID="hdnChkSelectAllItems" runat="server" Value="0" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="SC" visible="false" style="border: 1px solid #006600; background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300;">
                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td>
                <center>
                    <asp:Button runat="server" ID="btn_Clarification" Visible="false" Text="SEND APPLICATION FOR CLARIFICATION"
                        ToolTip="In case if you need any clarification from the applicant regarding this NOC application, Click here without choosing scrutiny status for any of the products in this application."
                        Width="240px" CssClass="button" OnClick="btn_Clarification_Click" />
                    &nbsp; &nbsp;
                    <asp:Button runat="server" ID="btn_Submit" Text="SUBMIT APPLICATION" Width="140px"
                        CssClass="button" OnClick="btn_Submit_Click" OnClientClick="return ShowSendingProgress('D');" />
                    &nbsp; &nbsp;
                    <asp:Button runat="server" ID="btn_Cancel" Text="CANCEL" Width="60px" CssClass="button"
                        OnClick="btn_Cancel_Click" OnClientClick="return ShowSendingProgress('D');" />
                </center>
            </td>
        </tr>
        <%--  <tr>
            <td style="width: 100%;">
                <center>
                    <asp:LinkButton runat="server" ID="lnk_GoBack" Font-Bold="true" Font-Size="X-Small"
                        Text="Go Back"></asp:LinkButton></center>
            </td>
        </tr>--%>
    </table>
 
    <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelModal" Height="450px" Width="800px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                        <div style="text-align: right; width: 800px;">
                            <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                            <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                        </div>
                        <table width="800px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                            <tr style="height: 25px;">
                                <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;<asp:Label ID="lblPrrecord" runat="server"></asp:Label><hr />
                                </td>
                            </tr>
                            <tr style="height: 25px;">
                                <td style="text-align: left; font-size: small; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;<asp:Label ID="lblFIPSImp" runat="server"></asp:Label><hr />
                                </td>
                            </tr>
                            <tr style="height: 25px;">
                                <td style="text-align: left; font-size: small; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;<asp:Label ID="lblFIPSPrd" runat="server"></asp:Label><hr />
                                </td>
                            </tr>
                                 <tr style="height: 25px;">
                                <td style="text-align: left; font-size: small; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;<asp:Label ID="lblFIPSCoO" runat="server"></asp:Label><hr />
                                </td>
                            </tr>
    
                            <tr>
                                <td>
                                    <asp:GridView runat="server" ID="GVtestresult" CssClass="mGrid1" AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label ID="SRNO" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ConsignmentID">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblconid" Text='<%#Bind("ConsignmentID")%>' Width="200px"
                                                        MaxLength="2"></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="FIPS Recommendation *">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblRiskid" Text='<%#Bind("FR")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="105px" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Test Result">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblTestresult" Text='<%#Bind("TestResult")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="105px" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                  
                        </table>
                    </asp:Panel>
                            <%--<asp:Panel ID="PanelModal" Height="600px" Width="990px" runat="server" Style="cursor: move; background-color: #FFFFFF; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                                <div style="text-align: right; width: 970px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" OnClick="imgBtnClose_Click"
                                        ImageUrl="~/Images/error.png" ToolTip="Click here to close" />
                                </div>
                                <table width="970px" border="1" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                             <tr>
                                        <td>
                                            <table width="100%" cellpadding="0" cellspacing="0" class="imagetable">
                                                <tr>
                                                    <td style="border-style: solid none none none; border-width: 1px; width: 100%; border-color: #838B8B">
                                                        <table width="100%">
                                                            <tr>
                                                                <td bgcolor="#3B5998" align="center" valign="middle" class="dtbl" style="width: 100%; color: white; font-weight: bold">
                                                                    <asp:Label ID="lblScore" runat="server">FOOD PRIORITIZATION SCORE CARD</asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <table width="100%">
                                                                        <tr>
                                                                            <td align="left">&nbsp;&nbsp;Consignment Id
                                                                            </td>
                                                                            <td align="left">
                                                                                <asp:Label ID="lblConsId" runat="server" Text="Label"></asp:Label>
                                                                            </td>
                                                                            <td align="left">Importer Name
                                                                            </td>
                                                                            <td align="left">
                                                                                <asp:Label ID="lblImporter" runat="server" Text="Label"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left">&nbsp;&nbsp;Sourced From
                                                                            </td>
                                                                            <td align="left">
                                                                                <asp:Label ID="lblSrcCntry" runat="server" Text="Label"></asp:Label>
                                                                            </td>
                                                                            <td align="left">IE Code
                                                                            </td>
                                                                            <td align="left">
                                                                                <asp:Label ID="lblIecode" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left">&nbsp;&nbsp;Date of Application
                                                                            </td>
                                                                            <td align="left">
                                                                                <asp:Label ID="lblAppliedOn" runat="server"></asp:Label>
                                                                            </td>
                                                                            <td></td>
                                                                            <td align="left">&nbsp;
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 100%; border-width: 1px; vertical-align: top; border-right-style: solid; border-bottom-style: solid; border-left-style: solid;">
                                                                    <asp:Panel ID="Panel1" runat="server" Style="cursor: move; background-color: #DDDDDD; border: solid 1px Gray; color: Black; display: none; overflow: auto;">
                                                                        <table class="label" style="padding: 5px;">
                                                                            <tr>
                                                                                <td>
                                                                                    <center>
                                                                                        <b style="font-size: small">
                                                                                            <asp:Label ID="lbldescription" runat="server"></asp:Label></b>
                                                                                    </center>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    <center>
                                                                                        <asp:Label ID="lblmessage" runat="server" Text=""></asp:Label>
                                                                                    </center>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                            <tr style="border-right-style: solid; border-bottom-style: solid; border-left-style: solid;">
                                                                <td>
                                                                    <table cellspacing="0" cellpadding="0" border="1" style="border-color: Black;" width="100%">
                                                                        <tr>
                                                                            <td width="300"></td>
                                                                            <td width="300" align="left">
                                                                                <b>Description</b>
                                                                                <td width="300" align="left">
                                                                                    <b>Possible Values</b>
                                                                                </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td width="300">
                                                                                <b>IRM</b>
                                                                            </td>
                                                                            <td colspan="2">
                                                                                <table cellspacing="5" cellpadding="5" width="100%" border="1">
                                                                                    <tr>
                                                                                        <td align="left" width="50%">Indicate whether the food item lies under the food category or not.
                                                                                        </td>
                                                                                        <td align="left">R- RISK FOOD ITEM<br />
                                                                                            N- NORMAL FOOD ITEM
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left">Indicate whether the food item lies under the the temperature cotroled category
                                                                                            or not.
                                                                                        </td>
                                                                                        <td align="left">Z- TEMPERATURE CONTROLED FOOD ITEM<br />
                                                                                            N- NOT TEMPERATURE CONTROLED FOOD ITEM
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left">Indicate food item falls under the biological hazards or not(Possibility of food
                                                                                            item failling a Biological Test)
                                                                                        </td>
                                                                                        <td align="left">Y- YES<br />
                                                                                            N- NO
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left">Indicate the cumsuption frequency of the food item.
                                                                                        </td>
                                                                                        <td align="left">H- HIGH<br />
                                                                                            M- MEDIUM<br />
                                                                                            L- LOW
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td width="300" style="height: 144px">
                                                                                <b>FREQUENCY</b>
                                                                            </td>
                                                                            <td colspan="2">
                                                                                <table cellspacing="5" cellpadding="5" border="1">
                                                                                    <tr>
                                                                                        <td align="left" width="50%">Indicate Nth consignment imported by current importer for current food item at current
                                                                                            port location (Indicate Nth consignment imported by current importer for current
                                                                                            food item in India) <b>in last 6 month</b>
                                                                                        </td>
                                                                                        <td style="height: 13px" align="left">1(1) Indicates this is the first consigment of the importer importing the food item
                                                                                            in current location and also first cosignment being imported into&nbsp; India&nbsp;
                                                                                            for the first time.
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left">Indicate Nth consignment imported by current importer for current food item from
                                                                                            current export country in India (Indicate Nth consignment including other importers
                                                                                            for current food item from current export country in India) <b>in last 6 month.</b>
                                                                                        </td>
                                                                                        <td align="left">1(1) Indicates this is the first consigment of the importer importing the food item
                                                                                            from the export country and is the first consignment being imported from the exported
                                                                                            country for the first time.
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td width="300">
                                                                                <b>CRM</b>
                                                                            </td>
                                                                            <td colspan="2">
                                                                                <table cellspacing="5" cellpadding="5" border="1">
                                                                                    <tr>
                                                                                        <td width="50%" align="left">Indicate no. of consignment fails for current importer for current food item across
                                                                                            INDIA from current export country <b>in last 6 month</b>.
                                                                                        </td>
                                                                                        <td style="height: 13px" align="left">0- No Failures for last six months.
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" style="width: 400px">Indicate no. of consignment fails for other importers for current food item across
                                                                                            INDIA from current export country <b>in last 6 month</b>.
                                                                                        </td>
                                                                                        <td align="left">0- No Failures for last six months.
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td width="300">
                                                                                <b>ALERT</b>
                                                                            </td>
                                                                            <td colspan="2">
                                                                                <table width="100%" cellspacing="10" cellpadding="5" border="1">
                                                                                    <tr>
                                                                                        <td align="left" width="50%" style="height: 125px">PROHIBITED
                                                                                        </td>
                                                                                        <td align="left" width="50%" style="height: 125px">0- NOT PROHIBITED<br />
                                                                                            1- PROHIBITED PRODUCT<br />
                                                                                            2- PROHIBITED COUNTRY<br />
                                                                                            3- PRODUCT PROHIBITED FOR CURRENT COUNTRY<br />
                                                                                            4- PROHIBITED PRODUCT AND PROHIBITED COUNTRY
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left">INSPECTION MANADATORY
                                                                                        </td>
                                                                                        <td align="left">0- NO INSPECTION REQUIRED<br />
                                                                                            1- INSPECTION REQUIRED FOR CURRENT FOOD ITEM<br />
                                                                                            2- INSPECTION REQUIRED FOR CURRENT COUNTRY<br />
                                                                                            3- INSPECTION REQUIRED FOR CURRENT FOOD ITEM FROM CURRENT COUNTRY.
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                 </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>--%>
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
    <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:Panel ID="PanelClarify" Height="350px" Width="500px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                        <div style="text-align: right; width: 500px;">
                            <asp:Button ID="hdTargetControlClarify" runat="server" Style="display: none" />
                            <asp:ImageButton ID="imgBtnClarify" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                ToolTip="Click here to close" OnClick="imgBtnClarify_Click" CausesValidation="false" />
                        </div>
                        <table width="500px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                            <tr style="height: 25px;">
                                <td style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp; Scrutiny Clarification Request Details<hr />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <br />
                                    <br />
                                    <br />
                                    <table width="100%" cellpadding="0" cellspacing="0" border="0px" style="font-family: 'Trebuchet MS'; color: #FFFFFF; font-weight: bold;">
                                        <tr>
                                            <td align="left" style="width: 50%; padding-left: 50px;">Scrutiny Status
                                            </td>
                                            <td align="left" style="width: 50%;">Sent For Clarification
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left" style="width: 50%; padding-left: 50px;">
                                                <br />
                                                Remark(s)&nbsp;<font size="1" color="red">*</font>
                                            </td>
                                            <td align="left" style="width: 50%;">
                                                <br />
                                                <asp:TextBox runat="server" ID="txt_SCRRemarks" TextMode="MultiLine" MaxLength="500"
                                                    Width="200px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" align="center">
                                                <br />
                                                <br />
                                                <asp:Label runat="server" ID="lbl_ClarMessage" Font-Names="tahoma" Font-Size="9pt"
                                                    Font-Bold="True"></asp:Label><br />
                                                <br />
                                                <asp:Button runat="server" ID="btn_PopClarification" OnClick="btn_PopClarification_Click"
                                                    Text="SUBMIT" Width="70px" CssClass="button" />
                                                &nbsp; &nbsp;<asp:Button runat="server" ID="btn_ClarCancel" OnClick="btn_ClarCancel_Click"
                                                    Text="CANCEL" Width="70px" CssClass="button" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <cc1:ModalPopupExtender ID="MPECLR1" runat="server" TargetControlID="hdTargetControlClarify"
                        PopupControlID="PanelClarify" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                        BackgroundCssClass="modalBackground" Drag="false">
                    </cc1:ModalPopupExtender>
                </div>
            </td>
        </tr>
    </table>

    


               <div class="loading" align="center" id="modalSending" style="display: none; color:white; font-size:15px;">
             <img alt="" src="../Images/LoaderImage.gif" width="100px" /><br /><br />
             Please wait ... 
    </div> 
</asp:Content>
