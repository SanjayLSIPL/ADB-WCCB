<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ImportingProduct.aspx.cs" Inherits="Admin_ImportingProduct" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
   
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .tdLeft
        {
            text-align: left;
            padding-left: 1%;
            width: 24%;
        }
        .tdRight
        {
            text-align: right;
            padding-right: 1%;
            width: 24%;
        }
        .tabBorder
        {
            width: 100%;
            border: solid 1px black;
            border-right: none;
            border-left: none;
        }
    </style>

    <style>

        #tbimp2 td {
            border:1px solid;
        }

          #tbimp td {
            border:1px solid;
        }
    </style>

       <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript" src="https://www.google.com/jsapi"></script>
    <script type="text/javascript">
        google.load("visualization", "1", { packages: ["corechart"] });
        google.setOnLoadCallback(drawChart);
        google.setOnLoadCallback(drawChart1);
        function drawChart() {
            var options = {
                title: 'Quantity'
            };


            //3D Pie Chart

            options.is3D = true;

            $.ajax({
                type: "POST",
                url: "ImportingProduct.aspx/GetChartData",
                data: '{}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (r) {

                    for (var i = 1; i < r.d.length; i++) {

                        $("#tbimp").append("<tr><td>" + r.d[i][0] + "</td><td>" + r.d[i][1] + "</td></tr>");
                    }
                    var data = google.visualization.arrayToDataTable(r.d);
                    var chart = new google.visualization.PieChart($("#chart")[0]);

                    chart.draw(data, options);
                },
                failure: function (r) {
                    alert(r.d);
                },
                error: function (r) {
                    alert(r.d);
                }
            });
        }
        function drawChart1() {
            var options = {
                title: 'Values'
            };


            //3D Pie Chart

            options.is3D = true;

            $.ajax({
                type: "POST",
                url: "ImportingProduct.aspx/GetChartDataIM",
                data: '{}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (r) {
                    for (var i = 1; i < r.d.length; i++) {

                        $("#tbimp2").append("<tr><td>" + r.d[i][0] + "</td><td>" + r.d[i][1] + "</td></tr>");
                    }
                    var data = google.visualization.arrayToDataTable(r.d);

                    var chart = new google.visualization.PieChart($("#Div1")[0]);
                    chart.draw(data, options);
                },
                failure: function (r) {
                    alert(r.d);
                },
                error: function (r) {
                    alert(r.d);
                }
            });
        }



        function SearchImporter() {



            drawChartIM();
            drawChartIMnew();
            return false;
        }
        function drawChartIM() {


            var options = {
                title: 'Quantity'
            };


            //3D Pie Chart

            options.is3D = true;
            var frmdt = $("#<%=txtFromDt.ClientID%>").val();
            var tomdt = $("#<%=txtToDt.ClientID%>").val();
            $.ajax({
                type: "POST",
                url: "ImportingProduct.aspx/GetChartDatanew",
                data: JSON.stringify({ port: $("#<%=drpPort.ClientID%>").val(), frdate: frmdt, todate: tomdt, unit: $("#<%=drpUnit.ClientID%>").val(), top: $("#<%=drpTop.ClientID%>").val() }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (r) {

                    $("#tbimp").empty();
                    $("#tbimp").append("<tr><td> Description </td><td> Total Quantity‎ ‎</td></tr>");
                    for (var i = 1; i < r.d.length; i++) {

                        $("#tbimp").append("<tr><td>" + r.d[i][0] + "</td><td>" + r.d[i][1] + "</td></tr>");
                    }
                    var data = google.visualization.arrayToDataTable(r.d);

                    var chart = new google.visualization.PieChart($("#chart")[0]);
                    chart.draw(data, options);
                },
                failure: function (r) {
                    alert(r.d);
                },
                error: function (r) {
                    alert(r.d);
                }
            });
        }

        function drawChartIMnew() {


            var options = {
                title: 'Values'
            };

            var frmdt = $("#<%=txtFromDt.ClientID%>").val();
            var tomdt = $("#<%=txtToDt.ClientID%>").val();
            //3D Pie Chart

            options.is3D = true;

            $.ajax({
                type: "POST",
                url: "ImportingProduct.aspx/GetChartDataIMNew",
                data: JSON.stringify({ port: $("#<%=drpPort.ClientID%>").val(), frdate: frmdt, todate: tomdt, unit: $("#<%=drpUnit.ClientID%>").val(), top: $("#<%=drpTop.ClientID%>").val() }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (r) {

                    $("#tbimp2").empty();
                    $("#tbimp2").append("<tr><td> Description </td><td> Total Value‎ ‎(‎INR‎)</td></tr>");
                    for (var i = 1; i < r.d.length; i++) {

                        $("#tbimp2").append("<tr><td>" + r.d[i][0] + "</td><td>" + r.d[i][1] + "</td></tr>");

                    }
                    var data = google.visualization.arrayToDataTable(r.d);

                    var chart = new google.visualization.PieChart($("#Div1")[0]);
                    chart.draw(data, options);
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
    <asp:ScriptManager ID="ScriptPortSts" runat="server">
    </asp:ScriptManager>
   
            <asp:Panel runat="server" ID="panel1" Style="cursor: pointer;">
                <div style="font-weight: bold;">
                    <table width="100%" cellpadding="0" cellspacing="0">
                            <tr>
            <td align="center" width="100%" colspan="2" style="color: #E5E5E5; background-color: #3B5998;
                font-weight: bold; font-size: large;">
                Top Products Imported
            </td>
        </tr>
                        <tr>
                            <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                Click Here For Search Options
                                <asp:Label ID="Label3" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="color: #E5E5E5; background-color: #3B5998;" align="right">
                                <asp:Image ID="Image1" runat="server" Height="20px" Width="21px" AlternateText="(Show Details...)" />
                            </td>
                        </tr>
                    </table>
                </div>
            </asp:Panel>
            <asp:Panel runat="server" ID="panel2" Width="100%" HorizontalAlign="center">
                <table width="100%" style="border: solid 1px black; color: black;">
                    <tr>
                        <td style="text-align: center;">
                            <b>Search Criteria</b>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table class="tabBorder">
                                <tr>
                                    <td class="tdRight">
                                        Port Name
                                    </td>
                                    <td class="tdLeft">
                                        <asp:DropDownList ID="drpPort" runat="server" Width="180px" DataTextField="port_name"
                                            DataValueField="port_id">
                                        </asp:DropDownList>
                                    </td>
                                    <td class="tdRight">
                                        Units
                                    </td>
                                    <td class="tdLeft">
                                        <asp:DropDownList ID="drpUnit" runat="server" Width="180px">
                                            <asp:ListItem Text="MT" Value="MTs"></asp:ListItem>
                                            <asp:ListItem Text="KG" Value="Kgs"></asp:ListItem>
                                            <asp:ListItem Text="Litres" Value="Lts"></asp:ListItem>
                                            <asp:ListItem Text="Number" Value="Numbers"></asp:ListItem>
                                            <asp:ListItem Text="Box" Value="Box"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdRight">
                                        Top
                                    </td>
                                    <td class="tdLeft" colspan="3">
                                         <asp:DropDownList ID="drpTop" runat="server" Width="180px">
                                            <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="10" Value="10"></asp:ListItem>                                            
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table class="tabBorder" id="tabDate" style="border-top: none;">
                                <tr>
                                    <td class="tdRight">
                                        NOC Issue Date From
                                    </td>
                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtFromDt" runat="server" Width="177px" onkeypress="return false;"
                                            onPaste="return false"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtFromDt"
                                            PopupButtonID="txtFromDt" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                    </td>
                                    <td class="tdRight">
                                        NOC Issue Date To
                                    </td>
                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtToDt" runat="server" Width="177px" onkeypress="return false;"
                                            onPaste="return false"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtToDt"
                                            PopupButtonID="txtToDt" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="150px"
                               OnClientClick="return SearchImporter()" />&nbsp;&nbsp;
                            <asp:Button ID="btnSearchAll" runat="server" Text="Show All" CssClass="button" Width="150px"
                                OnClick="btnSearchAll_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
                ExpandedSize="180" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                CollapsedImage="~/Images/Expndmage2.png">
            </cc1:CollapsiblePanelExtender>
            <table width="100%" style="text-align: center;">

                <tr>
            <td>
                <div id="chart" style="width: 486px; height: 300px; float: left; font-size: 5px;">
                </div>
                <div id="Div1" style="width: 486px; height: 300px; float: left">
                </div>
            </td>
        </tr>
                <tr>
                     <td>
                <div id="Div2" style="width: 486px; height: 300px; float: left; background-color: white; color: #3B5998; margin-right:4px;">
                    <table id="tbimp" width="90%" cellpadding ="0 "cellspacing="0" >
                        <tr>
                            <td style="  font: bold;  font-size: 17px;">Description</td>
                            <td style="  font: bold;  font-size: 17px;">Total Quantity‎</td>
                        </tr>

                    </table>
                </div>
                <div id="Div3" style="width: 486px; height: 300px; float:right;  background-color: white; color: #3B5998; text-align:center;  ">
                    <table align="right" id="tbimp2" width="90%" cellpadding ="0 "cellspacing="0"  style="text-align:center;" >
                        <tr>
                            <td style=" font: bold;  font-size: 17px;">Description</td>
                            <td style=" font: bold;  font-size: 17px;">Total Value ‎(‎INR‎)‎</td>
                        </tr>

                    </table>
                </div>
            </td>
                </tr>
            </table>
           
       
        
</asp:Content>
