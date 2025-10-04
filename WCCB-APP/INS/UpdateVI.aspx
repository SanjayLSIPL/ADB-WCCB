<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="UpdateVI.aspx.cs" MaintainScrollPositionOnPostback="true" Inherits="INS_UpdateVI"
    Title="" %>

<%@ Register Src="~/UserControl/ConsignmentDocLab.ascx" TagPrefix="CC10" TagName="DocControl" %>
<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagPrefix="cc9" TagName="ConsDocs" %>
<%@ Register Src="~/UserControl/CHADetails.ascx" TagPrefix="cc2" TagName="CHAControl" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagPrefix="cc3" TagName="CHAConsignmentControl" %>
<%@ Register Src="~/UserControl/VisualInspectionHistory.ascx" TagName="VIH" TagPrefix="HISTORY" %>
<%@ Register Src="~/UserControl/ChaRepDetails.ascx" TagName="CHAREP" TagPrefix="REP" %>
<%@ Register Src="~/UserControl/ClarificationHist.ascx" TagName="Clarification" TagPrefix="CLAR" %>
<%@ Register Src="~/UserControl/ProducDtlsCFSLocWise.ascx" TagName="ConsignmentPRD" TagPrefix="PRD" %>
<%@ Register Src="~/UserControl/SampDtlCFSLocWise.ascx" TagName="SampleDtls" TagPrefix="Cons" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    
    <script src="../JS/JScript_VI.js" type="text/javascript"></script>

    <script src="../JS/Validations.js" type="text/javascript"></script>
     <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />

      <script src="../JS/Validations.js" type="text/javascript"></script>

       <script type="text/javascript" language="javascript">
           Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
           Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
           function BeginRequestHandler(sender, args) {
               Loader()
           }
           function EndRequestHandler(sender, args) {
               StopProgress();
           }



           function Loader() {
               var modal = $('<div  />');
               modal.addClass("modal");
               modal.attr("id", "modalSending");
               $('body').append(modal);
               var loading = $("#modalSending.loading");
               loading.show();
               var top = '215px';
               var left = '560px';
               loading.css({ top: top, left: left, color: '#ffffff' });
           }
           function StopProgress() {

               $("div.modal").hide();

               var loading = $(".loading");
               loading.hide();
              
           }
        </script>

    <script type="text/javascript">
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_initializeRequest(InitializeRequest);
        prm.add_endRequest(EndRequest);

        function InitializeRequest(sender, args) {
        }

        function EndRequest(sender, args) {
            HidePanel();
            
           
        }
        
</script>

    <style type="text/css">



        .ajax__calendar_container {
            position: absolute!important;
            z-index: 100003 !important;
            background-color: white!important;
        }
    </style>

    
    <script language="javascript" type="text/javascript">

        function fnClickUpdate(sender, e) {
            __doPostBack(sender, e);
        }
        function SampleCollectionValidate() {
            var TargetBaseControl1 = document.getElementById('<%= this.GrdPrdChecklist.ClientID %>');
            var TargetChildControl1 = "chkBxSelect";
            //Get all the control of the type INPUT in the base control.
            var Inputs1 = TargetBaseControl1.getElementsByTagName("input");
            var textArea1 = TargetBaseControl1.getElementsByTagName("textarea");
            var drpDisc = TargetBaseControl1.getElementsByTagName("select");


            var SmplclDate = document.getElementById("ctl00_ContentMainINSIDE_txt_SampleColDt").value;
            var samplCodDt = document.getElementById("ctl00_ContentMainINSIDE_txt_SampleColDt");
            var hdnAppSFileDate = document.getElementById("ctl00_ContentMainINSIDE_hdnAppSfileDate").value;
            //alert(SmplclDate);
            //if (SmplclDate == "") {
            //    alert("Please enter Sample Collection Date.");
            //    samplCodDt.focus();
            //    return false;
            //}
            //else {
                var date = SmplclDate.substring(0, 2);
                var month = SmplclDate.substring(3, 5);
                var year = SmplclDate.substring(6, 10);


                var date1 = hdnAppSFileDate.substring(0, 2);
                var month1 = hdnAppSFileDate.substring(3, 5);
                var year1 = hdnAppSFileDate.substring(6, 10);

                var myDate = new Date(year, month - 1, date);
                var AppFileDate = new Date(year1, month1 - 1, date1);

                var today = new Date();
                var dd = today.getDate();
                var mm = today.getMonth(); //January is 0!
                var yyyy = today.getFullYear();

                if (dd < 10) {
                    dd = '0' + dd
                }

                if (mm < 10) {
                    mm = '0' + mm
                }
                var TodayDate = new Date(yyyy, mm, dd);
            //    //today = mm+'/'+dd+'/'+yyyy;
            //    //alert('TodayDate' + TodayDate);
            //    // alert(myDate + "---------" + AppFileDate);
            //    //Get The Currenct Date JS---var today = new Date();
            //    if (myDate < AppFileDate) {
            //        alert("Sample Collection Date Can't be Less than Application Submission Date.");
            //        SmplclDate.value = "";
            //        return false;
            //    }
            //    else if (TodayDate < myDate) {
            //        alert("Sample Collection Date Can't be Later than Current Date.");
            //        SmplclDate.value = "";
            //        return false;
            //    }
            //    else {
            //        var chkVerifyShelfLife = document.getElementById("ctl00_ContentMainINSIDE_chkVerifyShelfLife");
            //        if (chkVerifyShelfLife.checked == false) {
            //            alert("Please confirm that you have verified shelf life");
            //            chkVerifyShelfLife.focus();
            //            return false;
            //        }
            //        else
            //            return true;
            //   // }
            //}
        }

        function CheckCfsLoc() {

            var txtCfsLocRmk = document.getElementById("ctl00_ContentMainINSIDE_txt_RemarkNOTVisited");
            if (txtCfsLocRmk.value == "Enter Reason(s) For Not Visting The CFS Location For Sample Collection" || txtCfsLocRmk.value=="") {
                alert("Please Provide Reason(s) For Not Visting The CFS Location For Sample Collection");
                txtCfsLocRmk.focus();
                return false;
            }
        }

        function CheckContainer() {

            var drpSampRson = document.getElementById("ctl00_ContentMainINSIDE_drpdwn_ReasonsSmpl");
            if (drpSampRson.value == "1") {
                alert("Select Reason For Not Inspecting The Container(s) Associated With The Consignment");
                drpSampRson.focus();
                return false;
            }
            else if (drpSampRson.value == "6") {
                var txtRsnCnt = document.getElementById("ctl00_ContentMainINSIDE_txt_OthersNOT_INS");
                if (txtRsnCnt.value == "Enter Reason(s) For Not Inspecting The Container(s)") {
                    alert("Pleas Enter Reason(s) For Not Inspecting The Container(s)");
                    txtRsnCnt.focus();
                    return false;
                }

            }

        }
        function CheckSmplCollection() {
            var drpSamp = document.getElementById("ctl00_ContentMainINSIDE_drp_SampleNotCollected");
            if (drpSamp.value == "1") {
                alert("Please Select the  Reason for not  Collecting the Samples");
                drpSamp.focus();
                return false;
            }
            else if (drpSamp.value == "3") {
                var txtRectDefect = document.getElementById("ctl00_ContentMainINSIDE_txt_DetNonRec");
                if (txtRectDefect.value == "Enter Details Of Non Rectifiable Defect(s)") {
                    alert("Please Enter Details of Non Rectifiable Defect(s)");
                    txtRectDefect.focus();
                    return false;
                }
            }
            else if (drpSamp.value == "4" || drpSamp.value == "5") {
                var txtRsnforNotColSamp = document.getElementById("ctl00_ContentMainINSIDE_txt_Other");
                if (txtRsnforNotColSamp.value == "Enter Reason For Not Collecting The Samples") {
                    alert("Please Enter Reason For Not Collecting The Samples. ");
                    txtRsnforNotColSamp.focus();
                    return false;
                }
            }
        }

        //for Produt checklist
        var TotalChkBx;
        var Counter;

        window.onload = function() {
            //Get total no. of CheckBoxes in side the GridView.
            TotalChkBx = parseInt('<%= this.GrdPrdChecklist.Rows.Count %>');

            //Get total no. of checked CheckBoxes in side the GridView.
            Counter = 0;
        }

        function HeaderClick(CheckBox) {

            //Get target base & child control.
            var TargetBaseControl = document.getElementById('<%= this.GrdPrdChecklist.ClientID %>');
            var TargetChildControl = "chkBxSelect";

            //Get all the control of the type INPUT in the base control.
            var Inputs = TargetBaseControl.getElementsByTagName("input");
            var textArea = TargetBaseControl.getElementsByTagName("textarea");
            var drpDisc = TargetBaseControl.getElementsByTagName("select"); ; ;
            //Checked/Unchecked all the checkBoxes in side the GridView.
            for (var n = 0; n < Inputs.length; ++n)
                if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf(TargetChildControl, 0) >= 0) {
                Inputs[n].checked = CheckBox.checked;
            }

            for (var t = 0; t < textArea.length; ++t) {
                if (textArea[t].type == 'textarea' && Inputs[t].checked == true) {
                    textArea[t].disabled = true;
                    //drpDisc[t].disabled = true;
                    textArea[t].value = "";
                    CheckElement(drpDisc[t]);
                    textArea[t].style.backgroundColor = "#FFFFFF";
                }
                else {
                    textArea[t].disabled = false;
                    UnCheckElement(drpDisc[t]);

                }

            }

            //Reset Counter
            Counter = CheckBox.checked ? TotalChkBx : 0;
        }

        function ChildClick(CheckBox, HCheckBox, textArea, drpDisc) {
            //get target control.
            var HeaderCheckBox = document.getElementById(HCheckBox);
            //Modifiy Counter;
            if (CheckBox.checked && Counter < TotalChkBx) {
                Counter++;
                textArea.disabled = true;
                //drpDisc.disabled = true;
                textArea.value = "";
                textArea.style.backgroundColor = "#FFFFFF";
                CheckElement(drpDisc);
            }
            else if (Counter > 0) {
                Counter--;
                textArea.disabled = false;
                UnCheckElement(drpDisc);
            }
            //Change state of the header CheckBox.
            if (Counter < TotalChkBx)
                HeaderCheckBox.checked = false;
            else if (Counter == TotalChkBx)
                HeaderCheckBox.checked = true;
        }

        function CheckElement(drpDisc) {
            if (drpDisc.length > 0) {
                drpDisc.remove(0);
                drpDisc.remove(0);
                drpDisc.remove(0);
                drpDisc.remove(0);
            }
            var optn = document.createElement("option");
            var optn1 = document.createElement("option");
            var optn2 = document.createElement("option");
            optn.text = "No Discrepancy";
            optn.value = "-1";
            optn1.text = "Rectifiable Discrepancy Veg, Non-Veg Logo";
            optn1.value = "3";
            optn2.text = "Rectifiable Discrepancy Name and Address of Importer";
            optn2.value = "4";
            drpDisc.options.add(optn);
            drpDisc.options.add(optn1);
            drpDisc.options.add(optn2);

        }
        function UnCheckElement(drpDisc) {
            if (drpDisc.length > 0) {
                drpDisc.remove(0);
                drpDisc.remove(0);
                drpDisc.remove(0);
                drpDisc.remove(0);
            }
            var optn1 = document.createElement("option");
            var optn2 = document.createElement("option");
            var optn3 = document.createElement("option");
            var optn4 = document.createElement("option");
            optn1.text = "Product(s) Shelf Life Less Than 60%.";
            optn1.value = "1";
            optn2.text = "Non Rectifiable Defect(s)";
            optn2.value = "2";
            optn3.text = "Rectifiable Discrepancy Veg, Non-Veg Logo";
            optn3.value = "3";
            optn4.text = "Rectifiable Discrepancy Name and Address of Importer";
            optn4.value = "4";
            drpDisc.options.add(optn1);
            drpDisc.options.add(optn2);
            drpDisc.options.add(optn3);
            drpDisc.options.add(optn4);

        }

        function ChangeDrp(drpDisc, chkSelect, textArea) {
            if (chkSelect.checked && drpDisc.value != -1) {
                textArea.disabled = false;
            }
            else if (chkSelect.checked && drpDisc.value == -1) {
                textArea.disabled = true;
            }

        }

    </script>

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
    </style>
    <asp:HiddenField ID="hdnAppSfileDate" runat="server" />\
     <asp:ScriptManager ID="script" runat="server"></asp:ScriptManager>

<div class="loading" align="center" id="modalSending" style="display: none; color:white; font-size:15px;">
             <img alt="" src="../Images/LoaderImage.gif" width="100px"  /><br />
             Please wait... 
    </div> 
    <asp:UpdatePanel ID="mainpnl" runat="server">
        <ContentTemplate>
    <div runat="server" id="div_CFSVisitedYN">
        <table width="100%" border="0" cellpadding="0" cellspacing="0">
            <tr runat="server" id="r1" visible="false">
                <td>
                  
                </td>
            </tr>
            <tr>
                <td align="left">
                    <table runat="server" id="Tbl_cha" width="100%" border="0" cellpadding="0" cellspacing="0">
                        <tr>
                            <td align="left">
                                <fieldset runat="server" id="Fieldset2" style="padding-top: 0px; padding-bottom: 2px;
                                    padding-left: 2px; padding-right: 2px;">
                                    <legend style="margin: 0;">Custom House Agent Details</legend>
                                    <cc2:CHAControl ID="CHABasic" runat="server" />
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td align="left">
                                <fieldset runat="server" id="Fieldset3" style="padding-top: 0px; padding-bottom: 2px;
                                    padding-left: 2px; padding-right: 2px;">
                                    <legend style="margin: 0;">Consignment Basic Details</legend>
                                    <cc3:CHAConsignmentControl ID="CHAConsignment" runat="server" />
                                </fieldset>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="left">
                    <table border="0" runat="server" id="Tbl_ConD" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td style="width: 100%;">
                                <fieldset runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px;
                                    padding-left: 2px; padding-right: 2px;">
                                    <legend style="margin: 0;">Consignment Product(s) Details </legend>
                                    <PRD:ConsignmentPRD runat="server" ID="prd" />
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td align="left">
                                <fieldset runat="server" id="Fieldset12" style="padding-top: 0px; padding-bottom: 2px;
                                    padding-left: 2px; padding-right: 2px;">
                                    <legend style="margin: 0;">Sampling Details</legend>
                                    <table border="0" runat="server" id="Table1" cellpadding="0" cellspacing="0" width="100%">
                                        <tr id="trAddedBillHead" runat="server">
                                            <td align="left">
                                            </td>
                                        </tr>
                                        <tr id="trAddedBillValue" runat="server">
                                            <td align="right" height="20">
                                                <%--<asp:GridView ID="gvSampleDetails" runat="server" Width="100%" AllowPaging="false"
                                                    PageSize="200" ShowFooter="false" AutoGenerateColumns="false" CssClass="mGrid1">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr No">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                                            <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="SamID" ItemStyle-Width="24%" HeaderStyle-Width="24%" ItemStyle-HorizontalAlign="center"
                                                            HeaderStyle-HorizontalAlign="center" HeaderText="Sample ID" />
                                                        <asp:BoundField DataField="DESC" ItemStyle-Width="24%" HeaderStyle-Width="24%" ItemStyle-Wrap="true"
                                                            ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="center" HeaderText="Description" />
                                                        <asp:BoundField DataField="HS" ItemStyle-Width="23%" HeaderStyle-Width="23%" ItemStyle-Wrap="true"
                                                            ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="center" HeaderText="HS Code" />
                                                        <asp:BoundField DataField="Container" ItemStyle-HorizontalAlign="center" ItemStyle-Width="24%"
                                                            HeaderStyle-Width="24%" HeaderStyle-HorizontalAlign="center" HeaderText="Container Number(s)" />
                                                    </Columns>
                                                </asp:GridView>--%>
                                                <Cons:SampleDtls ID="SampDtl1" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td align="left">
                                <table border="0" runat="server" id="Table3" cellpadding="0" cellspacing="0" width="100%">
                                    <tr id="tr2" runat="server">
                                        <td align="left" height="20">
                                            <fieldset runat="server" id="Fieldset5" style="padding-top: 0px; padding-bottom: 2px;
                                                padding-left: 2px; padding-right: 2px;">
                                                <legend style="margin: 0;">Consignment Documents Details</legend>
                                                <cc9:ConsDocs ID="CHAConsignmentControl1" runat="server" />
                                            </fieldset>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                         <tr>
                            <td align="left">
                        <!--For AO Remark-->
                            
                           <fieldset runat="server" id="fsScrRmrk">
            <legend>Scrutiny Remark</legend>
               <asp:GridView ID="grdAORmrk" runat="server" Width="100%" AutoGenerateColumns="False"
                CssClass="mGrid1">
                  <Columns><asp:BoundField DataField="AORemarkDate"  HeaderText="Date" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20%"/>
                    <asp:BoundField DataField="AORemark" HeaderText="Remark" ItemStyle-HorizontalAlign="Center"/>
                    </Columns></asp:GridView>
           
            </fieldset>
                                </td>
                        </tr>
                        <tr>
                            <td id="td_visualIns" runat="server" style="width: 100%; padding-top: 0px; padding-bottom: 2px;
                                padding-left: 2px; padding-right: 2px; margin: 0; font-size: large; font-family: Trebuchet MS;
                                color: Black">
                                Visual Inspection Detail(s)
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
            padding-left: 2px; padding-right: 2px;">
            <%--<legend style="margin: 0;">Visual Inspection Detail(s)</legend>--%>
            <asp:UpdatePanel ID="UpdatePanel" runat="server">
                <ContentTemplate>
                    <asp:Panel ID="pnl" runat="server" >
                    <table class="text" width="100%" cellpadding="0" cellspacing="0" style="border: 1px solid #808080">
                        <tr id="row_CFSVisitedYN" runat="server">
                            <td align="left" style="border-width: 1px; border-color: #808080; width: 70%; border-bottom-style: solid;">
                                &nbsp;&nbsp;Did You Visit The CFS Location For This Consignment ?
                            </td>
                            <td align="center" style="border-style: none none solid solid; border-width: 1px;
                                border-color: #808080; width: 30%;">
                                <input type="radio" value="Y" id="CFSVisitedY" name="CFSVisited" onclick="Javascript:check1Y();" />Yes
                                <asp:HiddenField ID="CFSNVY" runat="server" />
                                &nbsp;&nbsp;
                                <input type="radio" value="N" id="CFSVisitedN" name="CFSVisited" onclick="Javascript:check1N();" />No
                                <asp:HiddenField ID="CFSNVN" runat="server" />
                            </td>
                        </tr>
                        <tr id="row_SamplingD" runat="server">
                            <td align="left" style="border-width: 1px; border-color: #808080; width: 70%; border-bottom-style: solid;">
                                &nbsp;&nbsp;Did You Inspect The Container(s) Associated With The Consignment In
                                Question ?
                            </td>
                            <td align="center" style="border-style: none none solid solid; border-width: 1px;
                                border-color: #808080;">
                                <input type="radio" value="Y" id="SamplingY" name="Sampling" onclick="Javascript:check3Y();" />Yes
                                &nbsp;&nbsp;
                                <input type="radio" value="N" id="SamplingN" name="Sampling" onclick="Javascript:check2N();" />No
                            </td>
                        </tr>
                        <%-- <tr id="row_SamplingD1">
                            <td align="left" style="border-width: 1px; border-color: #808080; width: 70%; border-bottom-style: solid;">
                                &nbsp;&nbsp;Did You Collect The Sample(s) For This Consignment ?
                            </td>
                            <td align="center" style="border-style: none none solid solid; border-width: 1px;
                                border-color: #808080; width: 30%;">
                                <input type="radio" value="Y" id="SampleCollectedY" name="SampleCollected" onclick="Javascript:check3Y();" />Yes
                                &nbsp;&nbsp;
                                <input type="radio" value="N" id="SampleCollectedN" name="SampleCollected" onclick="Javascript:check3N();" />No
                            </td>
                        </tr>--%>
                        <tr id="row_CFSNOTVisted">
                            <td colspan="2">
                                <table cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td style="border-right: 1px solid #808080; border-bottom: 1px solid #808080; border-left-color: #808080;
                                            border-left-width: 1px; border-top-color: #808080; border-top-width: 1px;" class="style1">
                                            &nbsp;&nbsp;Please Provide Reason(s) For Not Visting The CFS Location For Sample
                                            Collection.
                                        </td>
                                        <td style="border-bottom: 1px solid #808080; border-left-color: #808080; border-left-width: 1px;
                                            border-right-color: #808080; border-right-width: 1px; border-top-color: #808080;
                                            border-top-width: 1px;" class="style1">
                                            <asp:TextBox runat="server" Width="100%" TextMode="MultiLine" ID="txt_RemarkNOTVisited"></asp:TextBox>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txt_RemarkNOTVisited"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Reason(s) For Not Visting The CFS Location For Sample Collection">
                                            </cc1:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="2">
                                            <asp:Button Text="Submit" Width="70px" runat="server" ID="btn_Submit_CFS_NotVisited"
                                                CssClass="button" OnClick="btn_Submit_CFS_NotVisited_Click" OnClientClick="return CheckCfsLoc();" />
                                            &nbsp;&nbsp;
                                            <asp:Button runat="server" ID="CFS_NotVisited" Text="Cancel" CssClass="button" Width="70px"
                                                OnClick="CFS_NotVisited_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr id="row_SMPLNOT_Col">
                            <td colspan="2">
                                <table cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td style="border-width: 1px; border-color: #808080; width: 50%; border-bottom-style: solid;
                                            border-right-style: solid;">
                                            &nbsp;&nbsp; Select Reason For Not Inspecting The Container(s) Associated With The
                                            <br />
                                            &nbsp;&nbsp;&nbsp;Consignment In Question.
                                        </td>
                                        <td style="border-width: 1px; border-color: #808080; width: 50%; border-bottom-style: solid;">
                                            <asp:DropDownList ID="drpdwn_ReasonsSmpl" runat="server" onchange="javascript:displayHideText1('ctl00_ContentMainINSIDE_drpdwn_ReasonsSmpl','ctl00_ContentMainINSIDE_txt_OthersNOT_INS');">
                                                <asp:ListItem Selected="True" Text="-Select-" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Container(s) was/were NOT Grounded." Value="2"></asp:ListItem>
                                                <asp:ListItem Text="Container could NOT be located." Value="3"></asp:ListItem>
                                                <asp:ListItem Text="Custom House Agent/Representative/Importer Was NOT Available at CFS location"
                                                    Value="4"></asp:ListItem>
                                                <asp:ListItem Text="Consignment was not available in examination area (For Airport)"
                                                    Value="5"></asp:ListItem>
                                                <asp:ListItem Text="Other" Value="6"></asp:ListItem>
                                            </asp:DropDownList>
                                            <br />
                                            <div id="divtext1" runat="server" style="display: none;">
                                                <asp:TextBox Width="99%" runat="server" ID="txt_OthersNOT_INS" TextMode="MultiLine"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_OthersNOT_INS"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Reason(s) For Not Inspecting The Container(s)">
                                                </cc1:TextBoxWatermarkExtender>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="2">
                                            <asp:Button Text="Submit" Width="70px" runat="server" ID="btn_Submit_SMPLNOT_Col"
                                                CssClass="button" OnClick="btn_Submit_SMPLNOT_Col_Click" OnClientClick="return CheckContainer();" />
                                            &nbsp;&nbsp;
                                            <asp:Button runat="server" ID="SMPLNOT_Col" Text="Cancel" CssClass="button" Width="70px"
                                                OnClick="SMPLNOT_Col_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr id="Tr1">
                            <td colspan="2">
                                <table cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td style="border-width: 1px; border-color: #808080; width: 50%; border-bottom-style: solid;
                                            border-right-style: solid;">
                                            &nbsp;&nbsp;Please Select Reason(s) For NOT Collecting The Samples.
                                        </td>
                                        <td style="border-width: 1px; border-color: #808080; width: 50%; border-bottom-style: solid;">
                                            <asp:DropDownList ID="drp_SampleNotCollected" runat="server" onchange="javascript:displayHideText2('ctl00_ContentMainINSIDE_drp_SampleNotCollected','ctl00_ContentMainINSIDE_txt_RemSampleNotDone');">
                                                <asp:ListItem Selected="True" Text="-Select-" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Product(s) Shelf Life Less Than 60%." Value="2"></asp:ListItem>
                                                <asp:ListItem Text="Non Rectifiable Defect(s)." Value="3"></asp:ListItem>
                                                <asp:ListItem Text="Rectifiable Discrepancy Observed." Value="5"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr id="tr1_NonRect">
                                        <td style="border-width: 1px; border-color: #808080; width: 50%; border-bottom-style: solid;
                                            border-right-style: solid;">
                                            &nbsp;&nbsp;Please Enter Details Of Defects.
                                        </td>
                                        <td style="border-bottom: 1px solid #808080; border-left-color: #808080; border-left-width: 1px;
                                            border-right-color: #808080; border-right-width: 1px; border-top-color: #808080;
                                            border-top-width: 1px;" class="style1">
                                            <asp:TextBox runat="server" ID="txt_DetNonRec" TextMode="MultiLine" Width="100%"></asp:TextBox>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server" TargetControlID="txt_DetNonRec"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Details Of Non Rectifiable Defect(s)">
                                            </cc1:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr id="tr_Rectfiable">
                                        <td style="border-width: 1px; border-color: #808080; width: 50%; border-bottom-style: solid;
                                            border-right-style: solid;">
                                            &nbsp;&nbsp;Select the Discrepancy Type &nbsp;<font color="red" size="1">*</font>
                                        </td>
                                        <td style="border-bottom: 1px solid #808080; border-left-color: #808080; border-left-width: 1px;
                                            border-right-color: #808080; border-right-width: 1px; border-top-color: #808080;
                                            border-top-width: 1px;" class="style1">
                                            <asp:ListBox ID="lstRectWOSam" Font-Size="X-Small" Font-Bold="true" Font-Names="tahoma"
                                                runat="server" SelectionMode="Multiple">
                                                <asp:ListItem Selected="True">Veg, Non-Veg Logo</asp:ListItem>
                                                <asp:ListItem>Name and Address of Importer</asp:ListItem>
                                            </asp:ListBox>
                                        </td>
                                    </tr>
                                    <tr id="tr1_Other">
                                        <td style="border-width: 1px; border-color: #808080; width: 50%; border-bottom-style: solid;
                                            border-right-style: solid;">
                                            &nbsp;&nbsp;Please Enter Reason For Not Collecting The Samples.
                                        </td>
                                        <td style="border-bottom: 1px solid #808080; border-left-color: #808080; border-left-width: 1px;
                                            border-right-color: #808080; border-right-width: 1px; border-top-color: #808080;
                                            border-top-width: 1px;" class="style1">
                                            <asp:TextBox runat="server" ID="txt_Other" TextMode="MultiLine" Width="100%"></asp:TextBox>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server" TargetControlID="txt_Other"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Reason For Not Collecting The Samples">
                                            </cc1:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <%--<tr id="tr1_RejRec">
                                        <td valign="top" style="border-width: 1px; border-color: #808080; width: 50%; border-bottom-style: solid;
                                            border-right-style: solid;">
                                            &nbsp;&nbsp;Do You Want To Recommend Rejection Of NOC For This Consignment ?
                                        </td>
                                        <td valign="top" style="border-width: 1px; border-color: #808080; width: 50%; border-bottom-style: solid;">
                                            <asp:DropDownList ID="drp_RejRecomm" runat="server" Style="width: 100px;" onchange="javascript:displayHideText3('ctl00_ContentMainINSIDE_drp_RejRecomm','ctl00_ContentMainINSIDE_txt_RemSampleNotDone');">
                                                <asp:ListItem Selected="True" Text="No" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Yes" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                            <br />
                                        </td>
                                    </tr>--%>
                                    <%--<tr id="tr1_Rej">
                                        <td style="border-width: 1px; border-color: #808080; width: 50%; border-bottom-style: solid;
                                            border-right-style: solid;">
                                            &nbsp;&nbsp;Please Enter Reason/Remarks For Rejection Recommendation.
                                        </td>
                                        <td style="border-bottom: 1px solid #808080; border-left-color: #808080; border-left-width: 1px;
                                            border-right-color: #808080; border-right-width: 1px; border-top-color: #808080;
                                            border-top-width: 1px;" class="style1">
                                            <div id="divtext2" runat="server" style="display: none;">
                                                <asp:TextBox runat="server" TextMode="MultiLine" Width="99%" ID="txt_RemSampleNotDone"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_RemSampleNotDone"
                                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Reason/Remarks For Rejection Recommendation.">
                                                </cc1:TextBoxWatermarkExtender>
                                            </div>
                                        </td>
                                    </tr>--%>
                                    <tr>
                                        <td align="center" colspan="2">
                                            <asp:Button Text="Submit" Width="70px" runat="server" ID="btn_Submit_RejRec" CssClass="button"
                                                OnClick="btn_Submit_RejRec_Click" OnClientClick="return CheckSmplCollection();" />
                                            &nbsp;&nbsp;
                                            <asp:Button runat="server" ID="RejRec" Text="Cancel" CssClass="button" Width="70px"
                                                OnClick="RejRec_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <%--<tr id="TextRect"> 
                         
                            <td style="border-bottom-style: solid; border-width: 1px; border-color: #808080">
                                &nbsp;&nbsp;Any Rectifiable Discrepancy Observed ?
                            </td>
                             
                            <td style="border-bottom-style: solid; border-left-style: solid; border-width: 1px;
                                border-color: #808080; padding-left: 20px;">
                                <asp:DropDownList ID="drp_RectDiscObserved" runat="server" Style="width: 150px;"
                                    onchange="javascript:displayHideText4();">
                                  <asp:ListItem Selected="True" Text="-Select-" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="3"></asp:ListItem>--%>
                        <%-- <asp:ListItem Selected="True" Text="-Select-" Value="1"></asp:ListItem>
                                    <asp:ListItem Selected="True" Text="No" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:TextBox runat="server" TextMode="MultiLine" Width="99%" ID="txt_Disc"></asp:TextBox>
                              <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txt_Disc"
                                    WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Details Of Discrepancies Observed.">
                                </cc1:TextBoxWatermarkExtender>
                            </td>
                        </tr>--%>
                        <tr id="trListDisc">
                            <td style="border-bottom-style: solid; border-width: 1px; border-color: #808080">
                                &nbsp;&nbsp;Select the Discrepancy Type &nbsp;<font size="1" color="red">*</font>
                            </td>
                            <td style="border-bottom-style: solid; border-left-style: solid; border-width: 1px;
                                border-color: #808080; padding-left: 20px;">
                                <asp:ListBox ID="txt_Disc" Font-Size="X-Small" Font-Bold="true" Font-Names="tahoma"
                                    runat="server" SelectionMode="Multiple">
                                    <asp:ListItem Selected="True">Veg, Non-Veg Logo</asp:ListItem>
                                    <asp:ListItem>Name and Address of Importer</asp:ListItem>
                                </asp:ListBox>
                            </td>
                        </tr>
                        </asp:Panel>
                    <asp:UpdatePanel ID="pnlupdate" runat="server">

                        <ContentTemplate>
                    <asp:Panel ID="pnl1" runat="server" Width="100%">
                        <tr id="TrProductDtls">
                            <td colspan="2">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>

                                        <td>
                                            <span style="color: red;">Note: In case of Rejection, discrepancy proof is Mandatory.</span></td>
                                    </tr>
                                    <tr>

                                        <td>
                                            <asp:GridView Width="100%" runat="server" ID="GrdPrdChecklist" AutoGenerateColumns="False"
                                                CssClass="mGrid1" OnRowCreated="GrdPrdChecklist_RowCreated" OnRowDataBound="GrdPrdChecklist_RowDataBound"
                                                DataKeyNames="ItemCode">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sr No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Select">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkBxSelect" runat="server" OnCheckedChanged="chkBxSelect_CheckedChanged" AutoPostBack="true" />
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkBxHeader" AutoPostBack="true" OnCheckedChanged="chkboxSelectAll_CheckedChanged" runat="server" />
                                                            Sample Collected
                                                        </HeaderTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Products Description">
                                                       <ItemTemplate>
                                                           <asp:Label ID="lblPrd" Text='<%#Eval("PRD")%>' runat="server"></asp:Label>
                                                       </ItemTemplate>
                                                       <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                   </asp:TemplateField>

                                                          <asp:TemplateField HeaderText="Sample ID">
                                                       <ItemTemplate>
                                                           <asp:Label ID="lblsampleid" Text='<%#Eval("SMPLID")%>' runat="server"></asp:Label>
                                                       </ItemTemplate>
                                                       <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                   </asp:TemplateField>

                                                    <asp:BoundField HeaderText="Container IDs" DataField="CNT">
                                                        <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="13%" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText="Discrepancy">
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="DrpDiscrepancy" runat="server" Width="200px">
                                                                <asp:ListItem Text="Product(s) Shelf Life Less Than 60%." Value="1"></asp:ListItem>
                                                                <asp:ListItem Text="Non Rectifiable Defect(s)." Value="2"></asp:ListItem>
                                                                <asp:ListItem Text="Rectifiable Discrepancy Veg, Non-Veg Logo" Value="3"></asp:ListItem>
                                                                <asp:ListItem Text="Rectifiable Discrepancy Name and Address of Importer" Value="4"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Remarks">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtComment" runat="server" Width="200px" MaxLength="200" TextMode="MultiLine"></asp:TextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="20%" />
                                                    </asp:TemplateField>

<%--                                                   <asp:TemplateField HeaderText="Discrepancy Proof">--%>
                                                   <asp:TemplateField HeaderText="Visual Inspection report with label's photograph (Discrepancy proof in case of non rectifiable defects)">  <%--added by mansi on 19.07.2018--%>
                                                       
                                    <ItemTemplate>
                                        <asp:UpdatePanel ID="upategrd" runat="server">
                                            <ContentTemplate>
                                        <asp:LinkButton ID="hypDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" Visible="false" OnClick="hypDoc_Click">View</asp:LinkButton>
                                        <asp:HiddenField ID="hdnDocFile" runat="server"></asp:HiddenField>
                                    <asp:LinkButton ID="lnk_DeleteFile" runat="server" Text="||Remove" Font-Size="X-Small"
                                        Visible="false" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_DeleteFile_Click"
                                       ></asp:LinkButton><br />
                                     <input id="inpFile" runat="server" type="file" size="25" title="File size should not Exceed than 3 MB" /> <asp:Button ID="btnAttach"  Font-Size="10px" runat="server" CssClass="button" Text="Attach" OnClick="btnAttach_Click"
                                        Width="40px" ToolTip="File size should not Exceed than 8 MB" />
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="btnAttach" />
                                            </Triggers>
                                            </asp:UpdatePanel>
                                    </ItemTemplate>
                                    

                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                    <FooterStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr id="TextAll">
                            <td colspan="2">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="border-style: solid solid solid none; border-width: 1px; border-color: #808080;
                                            width: 25%;">
                                            &nbsp;&nbsp;Special Conditions
                                        </td>
                                        <td style="border-style: solid solid solid none; border-width: 1px; border-color: #808080;
                                            width: 25%;">
                                            &nbsp;
                                            <asp:DropDownList ID="drp_SpclCond" runat="server" Style="width: 140px;">
                                                <asp:ListItem Selected="True" Text="None" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Frozen" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="Specific Temprature" Value="3"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td style="border-style: solid solid solid none; border-width: 1px; border-color: #808080;
                                            width: 25%;">
                                            &nbsp;&nbsp;Remark(s) On Special Conditions
                                        </td>
                                        <td style="border-style: solid none solid none; border-width: 1px; border-color: #808080;
                                            width: 25%;">
                                            &nbsp;<asp:TextBox runat="server" TextMode="MultiLine" Width="240px" ID="txt_RemSpclCond"></asp:TextBox><cc1:TextBoxWatermarkExtender
                                                ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txt_RemSpclCond"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Details Of Special Conditions.">
                                            </cc1:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-color: #808080;
                                            width: 25%;">
                                            &nbsp;&nbsp;Damages
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;
                                            <asp:DropDownList ID="drp_Dmgs" runat="server" Style="width: 140px;">
                                                <asp:ListItem Selected="True" Text="No" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Yes" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Remark(s) On Damages
                                        </td>
                                        <td style="width: 25%; border-style: none none solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;<asp:TextBox runat="server" TextMode="MultiLine" Width="240px" ID="txt_RemDamages"></asp:TextBox><cc1:TextBoxWatermarkExtender
                                                ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txt_RemDamages"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Remark(s) On Damages.">
                                            </cc1:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Labelling
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;
                                            <asp:DropDownList ID="drp_Labelling" runat="server" Style="width: 140px;">
                                                <asp:ListItem Selected="True" Text="Complied" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Not Complied" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="Not Applicable" Value="3"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Remark(s) On Labelling
                                        </td>
                                        <td style="width: 25%; border-style: none none solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;<asp:TextBox runat="server" TextMode="MultiLine" Width="240px" ID="txt_RemLabel"></asp:TextBox><cc1:TextBoxWatermarkExtender
                                                ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txt_RemLabel"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Remark(s) On Labelling.">
                                            </cc1:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Physical Condition(s)
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;
                                            <asp:DropDownList ID="drp_Physical" runat="server" Style="width: 140px;">
                                                <asp:ListItem Selected="True" Text="Satisfactory" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Not Satisfactory" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Remark(s) On Physical
                                        </td>
                                        <td style="width: 25%; border-style: none none solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;<asp:TextBox runat="server" TextMode="MultiLine" Width="240px" ID="txt_RemPhy"></asp:TextBox><cc1:TextBoxWatermarkExtender
                                                ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txt_RemPhy" WatermarkCssClass="TextWatermarkCss"
                                                WatermarkText="Enter Remark(s) On Physical Condition.">
                                            </cc1:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Packing Type
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;
                                            <asp:DropDownList ID="drp_PackType" runat="server" Style="width: 140px;">
                                                <asp:ListItem Selected="True" Text="Loose" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Retail Pack" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="Bulk Pack" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="wholesale package" Value="4"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Remark(s) On Packing Type
                                        </td>
                                        <td style="width: 25%; border-style: none none solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;<asp:TextBox runat="server" TextMode="MultiLine" Width="240px" ID="txt_RemPackType"></asp:TextBox><cc1:TextBoxWatermarkExtender
                                                ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txt_RemPackType"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Remark(s) On Packing Type">
                                            </cc1:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Packing Condition(s)
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;
                                            <asp:DropDownList ID="drp_Pack" runat="server" Style="width: 140px;">
                                                <asp:ListItem Selected="True" Text="Not Damaged" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Damaged" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Remark(s) On Packing Condition(s)
                                        </td>
                                        <td style="width: 25%; border-style: none none solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;<asp:TextBox runat="server" TextMode="MultiLine" Width="240px" ID="txt_RemPackCond"></asp:TextBox><cc1:TextBoxWatermarkExtender
                                                ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txt_RemPackCond"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Remark(s) On Packing Condition(s)">
                                            </cc1:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Container Number(s)
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;
                                            <asp:ListBox ID="List_Container" runat="server" SelectionMode="Multiple" Style="width: 140px;"
                                                Height="40px"></asp:ListBox>
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Remark(s) On Container(s) Condition
                                        </td>
                                        <td style="width: 25%; border-style: none none solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;<asp:TextBox runat="server" TextMode="MultiLine" Width="240px" ID="txtContainerRmrks"></asp:TextBox><cc1:TextBoxWatermarkExtender
                                                ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtContainerRmrks"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="Enter Remark(s) On On Container's Condition(s)">
                                            </cc1:TextBoxWatermarkExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            Container Number(s) If Not Grounded
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;
                                            <asp:TextBox ID="txtNotGrndContainer" MaxLength="200" runat="server" Width="140px"
                                                TextMode="MultiLine"></asp:TextBox>
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                        </td>
                                        <td style="width: 25%; border-style: none none solid none; border-width: 1px; border-color: #808080;">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Sample Collection date&nbsp;<%--<font size="1" color="red">*(dd/MM/yyyy)</font>--%></td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;<asp:TextBox runat="server" ID="txt_SampleColDt" Style="width: 140px;"
                                            onPaste="return false;"> </asp:TextBox>
                                            
                                            <cc1:CalendarExtender
                                                runat="server"  ID="CalendarExtender1"
                                                Format="dd/MM/yyyy" TargetControlID="txt_SampleColDt">
                                            </cc1:CalendarExtender>
                                          
                                         

                         
                                        </td>
                                        <td style="width: 25%; border-style: none solid solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;&nbsp;Sample Collection Time&nbsp;<%--<font size="1" color="red">*</font>--%></td>
                                        <td style="width: 25%; border-style: none none solid none; border-width: 1px; border-color: #808080;">
                                            &nbsp;
                                            <asp:DropDownList ID="drpTimeHR" runat="server">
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
                                                <asp:ListItem Text="11" Selected="True" Value="11"></asp:ListItem>
                                                <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:DropDownList ID="drpTimeMM" runat="server">
                                                <asp:ListItem Selected="True" Text="00" Value="00"></asp:ListItem>
                                                <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                                <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                                <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:DropDownList ID="drpTimeAP" runat="server">
                                                <asp:ListItem Selected="True" Text="AM" Value="AM"></asp:ListItem>
                                                <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <%-- <tr id="Labradio_On" runat="server">
                                        <td colspan="2" style="border-bottom-style: solid; border-right-style: solid; border-width: 1px;
                                            border-color: #808080">
                                            &nbsp;&nbsp;Do You Want To Forward Sample(s) To Laboratory As Well ?
                                        </td>
                                        <td colspan="2" style="border-bottom-style: solid; border-width: 1px; border-color: #808080">
                                            <input type="radio" value="Y" id="FwdLabY" name="Lab" onclick="Javascript:displayHideTextLabY();" />Yes
                                            &nbsp;&nbsp;
                                            <input type="radio" value="N" id="FwdLabN" name="Lab" onclick="Javascript:displayHideTextLabN();" />No
                                           
                                        </td>
                                    </tr>--%>
                                     <tr><td colspan="4">&nbsp;&nbsp;&nbsp;</td></tr>
                                                            <%-- <tr><td colspan="4">&nbsp;&nbsp;&nbsp;<asp:CheckBox runat="server" ID="chkVerifyShelfLife" Text=" I have Verified the system results on shelf life" Font-Size="9pt" Font-Bold="true" ForeColor="Red"/></td></tr>--%>
                                </table>
                            </td>
                        </tr>
                        <%--  </ContentTemplate>
                                    </asp:UpdatePanel>--%>
                        <tr id="tr_ErrorUpdateVI" runat="server" visible="false">
                            <td colspan="2" align="center">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ErrorSampleClctrionDate" Font-Names="tahoma" Font-Bold="True"
                                            Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr id="tr_SubmitVI" runat="server">
                            <td colspan="2" align="center">
                                <asp:Button runat="server" ID="btn_SubmitVI" Text="Submit" CssClass="button" Width="70px"
                                    OnClick="btn_SubmitVI_Click"  OnClientClick="return SampleCollectionValidate();" />&nbsp;&nbsp;
                                <asp:Button runat="server" ID="btn_CancelVI" Text="Cancel" CssClass="button" Width="70px"
                                    OnClick="btn_CancelVI_Click" />
                            </td>
                        </tr>
                        </asp:Panel>
                            
                            </ContentTemplate>
                       
                    </asp:UpdatePanel>
                    </table>
                    </td> </tr> </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </fieldset>
    </div>
         
    
    <table id="TblMsg" runat="server" width="100%">
        <tr>
            <td colspan="2" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="Div1_Succ" visible="false" style="border: 1px solid #006600;
                        background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #003300;">
                        <asp:Label runat="server" ID="lbl_Suc" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="2" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="Div_ER" visible="false" style="border: 1px solid #FF3399;
                        background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_Err" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
        <tr id="tr_BackAll" runat="server" visible="false">
            <td colspan="2" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0"
                align="center">
                 <asp:Button ID="btnPNOC" Text="Generate PNOC" runat="server" CssClass="button" Width="105px"
                    OnClick="btnPNOC_Click" />&nbsp;
                <asp:Button ID="btnBack" Text="Back" runat="server" CssClass="button" Width="75px"
                    OnClick="btnBack_click" />
            </td>
        </tr>
    </table>
              </ContentTemplate>
        </asp:UpdatePanel>
</asp:Content>
