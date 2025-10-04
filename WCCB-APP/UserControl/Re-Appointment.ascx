<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Re-Appointment.ascx.cs" Inherits="UserControl_Re_Appointment" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />

<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.7.2/jquery.min.js"></script>
<style type="text/css">
        .selectedCell {
           
            display:none;
        }

        .unselectedCell {
            display:block;
        }


          /*.selectedCell {
            background-color: lightblue;
        }

        .unselectedCell {
            background-color: white;
        }*/
    </style>
<script type="text/javascript">
    function ReAppointment() {
        $(document).ready(function () {
            $('[Id$=BtnUpdate]').click(function () {
                debugger;
                var approved;
                $('[Id$=GvResign] tr').not(':first').each(function () {
                    var Approval = $(this).find('.Approv').text();
                    if (Approval == "YES") {
                        approved = Approval;

                    }
                    else if (Approval == "NO") {
                        approved = Approval;


                    }

                });
                if (approved != "YES" && approved != "NO") {
                 
                    alert('Re-appointment is already open for this consignment.');
                    $('[Id$=BtnUpdate]').prop('clicked', false);
                    return false;
                }

            });

            $('.Reappoinment').click(function () {
                debugger;
                var row = $(this).closest('tr');
                var approva = row.find('.Approv').text();
                if(approva=='N/A')
                {
                    alert('Re-appointment is already open for this consignment.');
                    $('.Reappoinment').prop('clicked', false);
                    return false;
                }

            });

           
        });
    }
</script>

<table id="tblMain" runat="server" width="100%" align="center" border="0">
   
    <tr>
        <td style="width: 100%;">

            <table width="100%" cellpadding="0" cellspacing="0">


                <tr>
                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px; height: 25px; border-color: #C0C0C0;">&nbsp;<br />


                        <asp:GridView ID="GvResign" runat="server" AutoGenerateColumns="false" CssClass="mGrid1" EmptyDataText="No Record Found......" OnRowDataBound="GvResign_RowDataBound">
                            <Columns>
                                <asp:TemplateField HeaderText="ConsignmentID">
                                    <ItemTemplate>
                                        <asp:Label ID="LblConsignmentID" runat="server" Text='<%#Eval("ConsignmentID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="CreatedBy">
                                    <ItemTemplate>
                                        <asp:Label ID="LblCreatedBy" runat="server" Text='<%#Eval("CreatedBy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="InspectionDate">
                                    <ItemTemplate>
                                        <asp:Label ID="LblInspectionDate" runat="server" Text='<%#Eval("InspectionDate","{0:dd/MM/yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="CreatedOn">
                                    <ItemTemplate>
                                        <asp:Label ID="LblCreatedOn" runat="server" Text='<%#Eval("CreatedOn") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ApprovalReq">
                                    <ItemTemplate>
                                        <asp:Label ID="LblApprovalReq" runat="server" Text='<%#Eval("ApprovalReq") %>' CssClass="Approv"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="InspFlag">
                                    <ItemTemplate>
                                        <asp:Label ID="LblInspFlag" runat="server" Text='<%#Eval("InspFlag") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="IsProcessedByAO">
                                    <ItemTemplate>
                                        <asp:Label ID="LblIsProcessedByAO" runat="server" Text='<%#Eval("IsProcessedByAO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="CFS Location">
                                    <ItemTemplate>
                                        <asp:Label ID="LblcsfLocation" runat="server" Text='<%#Eval("CFSLocation") %>'></asp:Label>
                                        <asp:HiddenField ID="hdcfsLocation" runat="server" Value='<%#Eval("CfsLoc")%>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="BtnReassign" runat="server" Text="Unblock Re-appoinment" ToolTip="Unblock Re-Appointment" Font-Bold="true"
                                            Font-Names="tahoma" Font-Size="Small" OnClick="BtnReassign_Click" CssClass="Reappoinment" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                    </td>
                </tr>
                <tr Style="display:none;">
                    <td align="Center" style="width: 25%; border-style: none solid solid none; border-width: 1px; height: 25px; border-color: #C0C0C0;">
                        <asp:Button runat="server" ID="BtnUpdate" Text="Update" OnClick="BtnUpdate_Click" CssClass="button" Width="70px" ToolTip="Update Re-Appointment" Style="display:none;"/>

                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
