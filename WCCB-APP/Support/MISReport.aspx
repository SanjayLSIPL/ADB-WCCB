<%@ Page Title="" Language="C#" MasterPageFile="~/HQMaster.master" AutoEventWireup="true" CodeFile="MISReport.aspx.cs" Inherits="Support_MISReport"  %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
     <script src="../JS/jquery-1.6.min.js" type="text/javascript"></script>

    <script src="../JS/jquery.validationEngine.js" type="text/javascript"></script>

     <script src="../Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>
    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script> 
    <script src="../JS/ScrollableGridPlugin.js"></script>
    <script src="../JS/jquery-1.4.1.min.js"></script>
    <script type="text/javascript">
        function showHide()
        {
            var rb = document.getElementById('ctl00_ContentMainINSIDE_rdlstCFS');
            var inputs = rb.getElementsByTagName('input');
            for (var i = 0; i < inputs.length; i++) {
                if (inputs[i].checked) {
                    if (inputs[i].value == '0') {
                        //document.getElementById('ctl00_ContentMainINSIDE_txtCFS').style.visibility = 'hidden';
                        document.getElementById('ctl00_ContentMainINSIDE_txtCFS').style.display = 'none';
                    }
                    if (inputs[i].value == '1') {
                        //document.getElementById('ctl00_ContentMainINSIDE_txtCFS').style.visibility = 'visible';
                        document.getElementById('ctl00_ContentMainINSIDE_txtCFS').style.display = 'block';
                    }
                    if (inputs[i].value == '2') {
                        //document.getElementById('ctl00_ContentMainINSIDE_txtCFS').style.visibility = 'visible';
                        document.getElementById('ctl00_ContentMainINSIDE_txtCFS').style.display = 'block';
                    }
                }
            }
         
        }
    </script>
    <script type="text/javascript">
        function GetVal() {
            
            var sel = document.getElementById('ctl00_ContentMainINSIDE_lst_HSCode');
           
            if (document.getElementById('ctl00_ContentMainINSIDE_txtHSCode').value == "") {
                document.getElementById('ctl00_ContentMainINSIDE_txtHSCode').value = sel.options[sel.selectedIndex].text;
              
            }
            else {
               
                    var txtval = document.getElementById('ctl00_ContentMainINSIDE_txtHSCode').value;
                    document.getElementById('ctl00_ContentMainINSIDE_txtHSCode').value = txtval + ',' + sel.options[sel.selectedIndex].text;
                
            }
         }


</script>
    <script type = "text/javascript">
        $(document).ready(function () {
            $('#<%=grd_Report.ClientID %>').Scrollable({
            ScrollHeight: 300,
            Width: 467
        });
    });
    </script>
    <script>
        function ValidateControl() {
           
            var e = document.getElementById("<%=drpdwn_RptType.ClientID %>");
            var val = e.options[e.selectedIndex].value;
            if (val == '0') {
                alert('Please select Report type.');
                return false;
            }
            else {
                ShowSendingProgress('D');
                return true;
            }
        }
    </script>
    <asp:ScriptManager runat="server" ID="scrmng">
    </asp:ScriptManager>
    <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Miscellaneous Report </legend>
<%--        <asp:UpdatePanel ID="UPD" runat="server">
            <ContentTemplate>--%>

        <table width="100%" class="imagetable1">
            <tr>
                <td class="bold" style="width: 40%;" align="right" colspan="2">&nbsp;</td>
                <td style="width: 60%;" align="left" colspan="4">&nbsp;
                    </td>
            </tr>
            <tr>
                
                <td class="bold" style="width: 20%;" align="right" colspan="2">Select Report Type&nbsp;<%--<asp:Image runat="server" ID="Image5" ImageUrl="~/Icons/Q3.png"
                        AlternateText="image" ToolTip="Please select a laboratory name for which you want to generate the report, This selection is mandatory if you want to generate the report for a specific laboratory." />--%></td>
                <td style="width: 20%; vertical-align:top;" align="left">
                    <asp:UpdatePanel ID="upd" runat="server">
                        <ContentTemplate>
                                <asp:DropDownList ID="drpdwn_RptType" Width="200px" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpdwn_RptType_SelectedIndexChanged">
                    </asp:DropDownList>
                     <asp:HiddenField ID="hdn_DtType" runat="server" />
                               </ContentTemplate>
                    </asp:UpdatePanel>
                    
                </td>
                <td class="bold" style="width: 10%;" align="right" >
                   <%-- Select Date Type&nbsp;--%>

                </td>
                <td style="width: 30%;" align="left">&nbsp;
                      <asp:DropDownList ID="drpdwn_DtType" Width="200px" runat="server" Enabled="False" Visible="false">
                      </asp:DropDownList>
                   
                    <asp:HiddenField ID="hdnFrmDt" runat="server" />
                    <asp:HiddenField ID="hdnToDt" runat="server" />
                </td>
                <td style="width: 20%;" align="left">&nbsp;
                     
                </td>
                 
            </tr>
            <tr>
                <td class="bold" style="width: 20%;" align="right" colspan="2">From Date&nbsp;<%--<asp:Image runat="server" ID="Image5" ImageUrl="~/Icons/Q3.png"
                        AlternateText="image" ToolTip="Please select a laboratory name for which you want to generate the report, This selection is mandatory if you want to generate the report for a specific laboratory." />--%></td>
                <td style="width: 20%;" align="left">&nbsp;
                                      <asp:TextBox ID="txtFromDate" onkeypress="return false;" runat="server" Width="200px"></asp:TextBox>
                    <asp:Image ID="Image2" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                    <cc1:CalendarExtender ID="cld_From" runat="server" PopupButtonID="Image2" Format="dd/MM/yyyy"
                        TargetControlID="txtFromDate">
                    </cc1:CalendarExtender>
                    <br />
                    <span id="spnfrmdt" runat="server" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                        <asp:Label ID="lblfrmdt" runat="server"></asp:Label></span>
                </td>
                <td class="bold" style="width: 10%;" align="right">To Date&nbsp;</td>
                <td style="width: 30%;" align="left">&nbsp;
                  <asp:TextBox ID="txtToDate" onkeypress="return false;" runat="server" Width="200px"></asp:TextBox>
                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Click Here For Calender" />
                    <cc1:CalendarExtender ID="cld_To" runat="server" PopupButtonID="Image1" Format="dd/MM/yyyy"
                        TargetControlID="txtToDate">
                    </cc1:CalendarExtender>
                    <br />
                    <span id="spnTodt" runat="server" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                        <asp:Label ID="lblTodt" runat="server"></asp:Label></span>
                </td>
                <td style="width: 20%;" align="left">&nbsp;
                     
                </td>
            </tr>

            <tr>
                <td class="bold" style="width: 20%; height: 78px;" align="right" colspan="2">
                    Select Port&nbsp;</td>
                <td style="width: 20%; height: 78px;" align="left">&nbsp;
                    <asp:ListBox ID="lst_Port" Width="200px" runat="server" SelectionMode="Multiple">
                    </asp:ListBox>
                <br />
               </td>
                <td class="bold" style="width: 10%; height: 78px;" align="right">
                    Enter HSCode&nbsp;</td>
                <td style="width: 30%; height: 78px;" align="left">&nbsp;
                 <%-- <asp:DropDownList ID="drpdwn_HSCode" Width="200px" runat="server">
                      </asp:DropDownList>-- OnClick="GetVal()--%>
                    <asp:ListBox ID="lst_HSCode" runat="server" Width="200px" SelectionMode="Multiple" AutoPostBack="false" OnSelectedIndexChanged="lst_HSCode_SelectedIndexChanged"
                       ></asp:ListBox>
                <br />
                </td>
                <td style="width: 20%; height: 78px;" align="left">&nbsp;
                     
                </td>
            </tr>
              
            <tr>
                      
                <td class="bold" style="width: 20%; height: 15px;" align="right" colspan="2">
                   CFS&nbsp;
                </td>
           
                <td style="width: 12%; height: 15px;" align="left">
                    <%-- onchange="showHide();"--%>
              <asp:UpdatePanel ID="updCFS" runat="server" UpdateMode="Conditional" >
                        <ContentTemplate>
                 <asp:RadioButtonList ID="rdlstCFS" runat="server" RepeatDirection="Horizontal" Width="150px" AutoPostBack="true" OnSelectedIndexChanged="rdlstCFS_SelectedIndexChanged"
                   >
                     <asp:ListItem Text="All" Value="0" Selected="True" ></asp:ListItem>
                    <asp:ListItem Text="Like" Value="1" ></asp:ListItem>
                     <asp:ListItem Text="Unlike" Value="2" ></asp:ListItem>
                </asp:RadioButtonList>
                   <asp:TextBox ID="txtCFS" runat="server"></asp:TextBox><br />
                  <span id="SpnCFS" runat="server" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                   <asp:Label ID="lblCFS" runat="server"></asp:Label></span> 
                </ContentTemplate>
                <Triggers>
                <asp:AsyncPostBackTrigger  ControlID="rdlstCFS"   />
                <asp:PostBackTrigger  ControlID="txtCFS"   />
                
                </Triggers>
                </asp:UpdatePanel>
                </td>
 
                       <td class="bold"   style="height: 15px;" align="left">
                           &nbsp;
                           Enter Product&nbsp;
                           </td>
             
                       <td   style="width: 60%; height: 15px;" align="left">
                          <asp:TextBox ID="txtPrd"  runat="server" Width="200px"></asp:TextBox>
                
                           <asp:TextBox ID="txtHSCode" runat="server" TextMode="MultiLine" Width="302px" Visible="false" ></asp:TextBox>
                       </td>
                   </tr>

            <tr id="trnoc" runat="server" visible="false">
                <td class="bold" style="width: 20%; height: 15px;" align="right" colspan="2">
                   NOC / NCC Issued&nbsp;
                </td>
                <td style="width: 20%; height: 15px;" align="left">&nbsp;
                    <asp:CheckBox ID="chkNOC" runat="server" Text=" Yes"/>
                <asp:RadioButtonList ID="rdlstNOC" runat="server" RepeatDirection="Horizontal" Width="120px" Visible="false">
                    <asp:ListItem Text="Yes" Value="1" ></asp:ListItem>
                     <asp:ListItem Text="No" Value="2" Selected="True"></asp:ListItem>
                </asp:RadioButtonList>
                </td>
                  <td  colspan="2"   style="width: 60%; height: 15px;" align="left">
                    
                       
               </td>
             
            </tr>
            <tr>
                <td align="center" colspan="2">&nbsp;</td>
                <td style="width: 60%;" align="left" colspan="4">&nbsp;
                
                </td>
            </tr>
            <tr>
                <td align="center">&nbsp;
                    
                </td>
                <td align="center"><strong>Total Records&nbsp;:</strong>
                    <asp:Label ID="lblTotalRecord" runat="server" Text="" style="font-weight: 700"></asp:Label>

                </td>
                <td style="width: 60%;" align="left" colspan="4">&nbsp;
                    <asp:Button ID="btn_Search" Text="Generate Report" Width="120px" CssClass="button"
                        runat="server" 
                        OnClick="btn_Search_Click" OnClientClick="return ValidateControl();"></asp:Button>
                    <asp:Button ID="lnk_Export" runat="server" CssClass="button" OnClick="lnk_PDF_Click" Text="Export To Excel"
                         ToolTip="Click to export the report to an PDF file." Visible="false" Width="100px"/>
                </td>
            </tr>
            <tr>
                <td align="left" style="width: 40%; font-size: x-small; font-weight: bold;" colspan="2">
                    <%--<div runat="server" id="msgCol" visible="false">
                        Search Results from date
                        <asp:Label runat="server" ID="lbl_FRMDT" Font-Bold="True"></asp:Label>
                        To date
                        <asp:Label Font-Bold="True" runat="server" ID="lbl_TODT"></asp:Label>
                        and Lab name
                        <asp:Label runat="server" Font-Bold="True" ID="lbl_LabName"></asp:Label>
                    </div>--%>
                </td>
                <td align="right" style="width: 60%;" colspan="4">
                    <asp:Button runat="server" ID="lnk_Export1" Text="Export To PDF" ToolTip="Click to export the report to an PDF file."
                        Visible="false" CssClass="button" Width="100px"></asp:Button>&nbsp;&nbsp;
                    <%--<asp:LinkButton runat="server" ID="lnk_Export1" Text="Export To PDF" OnClick="lnk_Export1_Click"></asp:LinkButton>&nbsp;&nbsp;--%>
                </td>
            </tr>
            
        </table>
        
        <asp:Panel ID="pnlgrd" runat="server" Width="1250" ScrollBars="Horizontal" >
            <div id="divexport" runat="server" aria-disabled="False">

            <asp:GridView runat="server" CssClass="mGrid1" AutoGenerateColumns="true"
                ID="grd_Report" EmptyDataText="No Result(s) Found...!!!" AllowPaging="True"
                OnPageIndexChanging="grd_Report_PageIndexChanging" PageSize="20">
                <EmptyDataRowStyle Font-Bold="True" />
            </asp:GridView>
                                </div>
      </asp:Panel>
<%--                 </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger  ControlID="lnk_Export"/>
               
            </Triggers>
        </asp:UpdatePanel>--%>
    </fieldset>
                              <div class="loading" align="center" id="modalSending" style="display: none; color:white; font-size:15px;">
             <img alt="" src="../Images/LoaderImage.gif" width="100px" /><br /><br />
             Please wait ... 
     </div>
 


</asp:Content>

