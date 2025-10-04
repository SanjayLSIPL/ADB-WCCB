<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="NCC.aspx.cs" Inherits="AO_NCC" Title="" %>

<%@ Register Src="~/UserControl/SampDtlCFSLocWise.ascx" TagName="Samp" TagPrefix="UCDtl" %>
<%@ Register Src="~/UserControl/ProducDtlsCFSLocWise.ascx" TagName="Prd" TagPrefix="UCDtl" %>
<%@ Register Src="~/UserControl/RejRecommClarification.ascx" TagName="clr" TagPrefix="clrrej" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <%--<script type="text/javascript" src="../JS/jquery.js"></script>--%>
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    <script type="text/javascript">

        $(document).ready(function () {
           

           
            $("#<%=btnSeekClar.ClientID%>").hide();
            $("#<%=btnAssign.ClientID%>").hide();

            var rbvalue = $("input[@name=<%=rdlActionList.UniqueID%>]:radio:checked").val();

            if (rbvalue == "1") {
                $(".trAssignInsp").show();
                $("#<%=btnAssign.ClientID%>").show();
                $("#<%=btnSeekClar.ClientID%>").hide();
                $("#<%=btn_Approve.ClientID%>").hide();
            }

            if (rbvalue == "2") {

                $(".trAssignInsp").hide();
                $(".trAssignInsp").hide();
                $("#<%=txt_Remarks.ClientID%>").focus();
               $("#<%=btnSeekClar.ClientID%>").show();
                $("#<%=btnAssign.ClientID%>").hide();
                $("#<%=btn_Approve.ClientID%>").hide();
            }

            if (rbvalue == "3") {

                $(".trAssignInsp").hide();
                $(".trAssignInsp").hide();
                $("#<%=txt_Remarks.ClientID%>").focus();
                $("#<%=btn_Approve.ClientID%>").show();
                $("#<%=btnSeekClar.ClientID%>").hide();
                $("#<%=btnAssign.ClientID%>").hide();
             }

        
            $("#<%=rdlActionList.ClientID%>").change(function () {
                var rbvalue = $("input[@name=<%=rdlActionList.UniqueID%>]:radio:checked").val();

                if (rbvalue == "1") 
                {
                   
                    $(".trAssignInsp").show();
                    $(".trAssignInsp").show();
                    $("#<%=txt_Remarks.ClientID%>").focus();
                    $("#<%=btn_Approve.ClientID%>").hide();
                    $("#<%=btnSeekClar.ClientID%>").hide();
                    $("#<%=btnAssign.ClientID%>").show();
                }

                if (rbvalue == "2")
                {
                   

                    $(".trAssignInsp").hide();
                    $(".trAssignInsp").hide();
                    $("#<%=txt_Remarks.ClientID%>").focus();
                    $("#<%=btn_Approve.ClientID%>").hide();
                    $("#<%=btnSeekClar.ClientID%>").show();
                    $("#<%=btnAssign.ClientID%>").hide();
                }

                if (rbvalue == "3") {


                    $(".trAssignInsp").hide();
                    $(".trAssignInsp").hide();
                    $("#<%=txt_Remarks.ClientID%>").focus();
                    $("#<%=btn_Approve.ClientID%>").show();
                    $("#<%=btnSeekClar.ClientID%>").hide();
                    $("#<%=btnAssign.ClientID%>").hide();
                }
           });
      });
        

        
    </script>

    <script type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate < new Date()) {
                alert("You can not assign Past  Date !");
                sender._selectedDate = new Date();
                // set the date back to the current date
                sender._textbox.set_Value(sender._selectedDate.format(sender._format))

            }
            var dt = new Date();
            dt.setDate(dt.getDate() + 5);

            if (sender._selectedDate > dt) {
                alert("You can not assign this  Date !");
                sender._selectedDate = new Date();
                // set the date back to the current date
                sender._textbox.set_Value(sender._selectedDate.format(sender._format))

            }
        }
    </script>
     <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
    
    <table width="100%">
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset2" class="login" align="center">
                    <legend>Commodity Importer Detail(s)</legend>
                    <table width="100%" class="imagetable">
                        <tr>
                            <td align="left" style="width: 25%;" class="bold">
                                Container Nos
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_VesselName" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; height: 25px; font-weight: bold;">
                                Custom House Agent Name
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_ChaName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="width: 25%; font-weight: bold;">
                                IE Code
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_IECode" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Importer Name
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_ImporterName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Consignment ID
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_AppNo" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Applied On Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_AppDT" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Bill Of Entry No
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_BOE" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Bill Of Entry Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_BOEDate" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Import Type
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblImpType" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%;"><asp:HiddenField runat="server" ID="hdnCustom" />
                            </td>
                            <td align="left" style="width: 25%;">
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>Inspector Assigned Details</legend>
                    <table width="100%" class="imagetable">
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Inspection Officer
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblInsOfficer" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; height: 25px; font-weight: bold;">
                                Inspection Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointed" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Inspection Time From
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointmentTime" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Inspection Time To
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointmentTimeTo" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset>
                    <legend>Proudct Details</legend>
                    <table width="100%">
                        <tr>
                            <td>
                                <%-- <UCDtl:Prd ID="PrdDtl" runat="server" />--%>
                                <asp:GridView Width="100%" runat="server" ID="grd_Products" AutoGenerateColumns="False"
                                    CssClass="mGrid1">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Products Description" DataField="PRD">
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <ItemStyle HorizontalAlign="Left" Width="20%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Manufacturer" DataField="MNF">
                                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                            <ItemStyle HorizontalAlign="Center" Width="12%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Exporter" DataField="ExpDtl">
                                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                            <ItemStyle HorizontalAlign="Center" Width="12%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Quantity" DataField="QT">
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Units" DataField="UNIT">
                                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Invoice Value" DataField="INV">
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Container IDs" DataField="CNT">
                                            <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                            <ItemStyle HorizontalAlign="Center" Width="13%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="CFS Location" DataField="CFS">
                                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                            <ItemStyle HorizontalAlign="Center" Width="12%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="No. of Packages" DataField="PKGN">
                                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                            <ItemStyle HorizontalAlign="Center" Width="12%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Type of Package" DataField="PKGT">
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Country of Origin" DataField="COPM">
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset>
                    <legend>Sample Details</legend>
                    <table width="100%">
                        <tr>
                            <td>
                                <%--<UCDtl:Samp ID="SampDtl" runat="server" />--%>
                                <asp:GridView ID="gvSampleDetails" runat="server" Width="100%" AllowPaging="false"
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
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <%-- <fieldset id="fieldNOC" runat="server">
                    <legend>No Objection Confirmation</legend>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr align="left">
                            <td>
                                <p>
                                </p>
                                <p style="font-family: Tahoma; color: Black;">
                                    The above mentioned food consignment was sampled under sample no(s): <strong>
                                        <asp:Label runat="server" ID="lbl_SamplNos"></asp:Label></strong> by Authorised
                                    Officer of FSSAI.
                                
                                </p>
                                <p style="font-family: Tahoma; color: Black;">
                                    This office has No Objection if this consignment is released from this port as the
                                    result(s) of the analysis shows the samples(s) conform to the specifications prescribed
                                    under the Food Safety and Standards Act,2006 and Regulations made thereunder.
                                </p>
                                <br />
                            </td>
                        </tr>
                    </table>
                </fieldset>--%>
                <fieldset>
                    <legend>Rejection Recommendation Details</legend>
                    <table width="100%">
                        <tr>
                            <td>
                                <asp:GridView Width="100%" ID="gridRejRecommDtls" runat="server" CssClass="mGrid1"
                                    AutoGenerateColumns="False">
                                    <Columns>
                                        <asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID" />
                                        <asp:BoundField HeaderText="Inspection Date" DataField="InspDt" />
                                        <asp:BoundField HeaderText="Inspector Name" DataField="InspOfficerName" />
                                        <asp:BoundField HeaderText="Discrepancy" DataField="RsnSmplNotCollcted" />
                                        <asp:BoundField HeaderText="Inspector Remarks" DataField="DefectDetails" />
                                        <asp:BoundField HeaderText="Recommendation" DataField="Rejection" />
                                        <asp:BoundField HeaderText="Remark on Recommendation" DataField="RmrkForRecommendation" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>

                    <fieldset>
                    <legend>Rejection Recommendation Clarification</legend>
                    <table width="100%">
                        <tr>
                            <td>
                              <clrrej:clr ID="clrrej" runat="server" />
                            </td>
                        </tr>
                    </table>
                </fieldset>

                 <fieldset>

                    
                    <legend><span style="font-size:15px; font-weight:bold;">GENERATE NCC/Reassign Inspector/Send for Clarification </span></legend>
                    <table width="100%">
                        <tr>
                            <td>
                                <asp:RadioButtonList ID="rdlActionList" runat="server"  Font-Bold="true" RepeatDirection="Horizontal" Height="29px" Width="50%">
                                     <asp:ListItem Text="GENERATE NCC" Selected="True" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="RE-ASSIGN INSPECTOR" Value="1"></asp:ListItem>
                                     <asp:ListItem Text="SEEK CLARIFICATION" Value="2"></asp:ListItem>
                                    
                                </asp:RadioButtonList>
                               
                            </td>
                        </tr>
                    </table>
                          
                </fieldset>
                <fieldset>
                   
                    
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr class="trAssignInsp" style="display:none">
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
                                <asp:TextBox runat="server" ValidationGroup="Submit" CssClass="validate[disable_past_dates]" onkeypress="return false;"
                                    Width="180px" ID="txt_AppntDT"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="reqAppntDt" CssClass="Error" ErrorMessage="Enter Appointment Date"
                                    runat="server" ControlToValidate="txt_AppntDT" Display="Dynamic" ValidationGroup="Submit">
                                </asp:RequiredFieldValidator>
                                <cc1:CalendarExtender runat="server" ID="cal" Format="dd/MM/yyyy" TargetControlID="txt_AppntDT" OnClientDateSelectionChanged="checkDate">
                                   
                                </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr  class="trAssignInsp"  style="display:none">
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
                       
                    </table>


                </fieldset>
                <table width="100%">
                    <tr>
                        <td align="center">
                            <asp:Button runat="server" CssClass="button" Width="150px" ID="btn_Approve" Text="Generate NCC"
                                OnClick="btn_Approve_Click" OnClientClick="return confirm('Are you sure you want to Generate NCC')" />
                            <asp:Button ID="btnAssign" runat="server" Text="RE-ASSIGN INSPECTOR" CssClass="button" OnClick="btnAssign_Click" ValidationGroup="Submit"/>
                              <asp:Button ID="btnSeekClar" runat="server" Text="SEEK CLARIFICATION" CssClass="button" OnClick="btnSeekClar_Click"/>
                            &nbsp; &nbsp;
                            <asp:Button ID="btn_Cancel" CssClass="button" Width="80px" runat="server" OnClick="btn_Cancel_Click"
                                Text="Back" />
                        </td>
                    </tr>
                </table>
                <table width="100%" id="tabMsg" runat="server" visible="false">
                    <tr>
                        <td style="text-align: center; color:red;">
                            <b>NCC Certificate for Consignment ID
                                <asp:Label ID="lblConsIdMsg" runat="server"></asp:Label>
                                and CFS Location
                                <asp:Label ID="lblCFSLocMsg" runat="server"></asp:Label>
                                Generated Successfully
                                <asp:LinkButton ID="linkProcess" runat="server" Text="Click Here To See Details"
                                    OnClick="linkProcess_Click" Font-Bold="true"></asp:LinkButton></b>
                        </td>
                    </tr>
                </table>
                
            </td>
        </tr>
    </table>
                               
</asp:Content>
