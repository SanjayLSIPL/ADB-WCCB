<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Home.aspx.cs" Inherits="Admin_Home" %>

<%@ Register assembly="System.Web.DataVisualization, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" namespace="System.Web.UI.DataVisualization.Charting" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <%-- Here We need to write some js code for load google chart with database data --%>
 <script type="text/javascript" src="../JS/jquery-1.6.min.js"></script>
 <script type="text/javascript" src="https://www.google.com/jsapi"></script>
 
 <script type="text/javascript" >
     var chartData; // globar variable for hold chart data
     google.load("visualization", "1", { packages: ["corechart"] });

     // Here We will fill chartData

     $(document).ready(function () {
         Show();
         Shownc();
         function Show() {
             debugger;
            
             var selectedText = $("#<%=DDL_Month.ClientID%>").find('option').filter(':selected').text()
            
             $.ajax({
                 url: "Home.aspx/GetChartData",



                 data: JSON.stringify({ year: $("#<%=DDL_Year.ClientID%>").val(), month: $("#<%=DDL_Month.ClientID%>").val(), port: $("#<%=DDL_Port.ClientID%>").val(), Monthtext: selectedText }),
                 dataType: "json",
                 type: "Post",
                 contentType: "application/json; chartset=utf-8",
                 success: function (data) {
                     chartData = data.d;
                     $("#<%=lnk_NOCApps.ClientID%>").text(data.d[1][1]);
                     $("#<%=lnk_NoSmpls.ClientID%>").text(data.d[1][2]);
                     $("#<%=lnk_NOC.ClientID%>").text(data.d[1][3]);
                     $("#<%=lnk_RegApps.ClientID%>").text(data.d[1][4]);
                    
                     
                 },
                 error: function () {
                     alert("Error loading data! Please try again.");
                 }
             }).done(function () {
                 // after complete loading data
                 google.setOnLoadCallback(drawChart);
                 drawChart();
             });

             return false;

         }


         function Shownc() {

             var selectedText = $("#<%=DDL_Month.ClientID%>").find('option').filter(':selected').text()
             $.ajax({
                 url: "Home.aspx/GetChartDataNCC",



                 data: JSON.stringify({ year: $("#<%=DDL_Year.ClientID%>").val(), month: $("#<%=DDL_Month.ClientID%>").val(), port: $("#<%=DDL_Port.ClientID%>").val(), Monthtext: selectedText }),
                 dataType: "json",
                 type: "Post",
                 contentType: "application/json; chartset=utf-8",
                 success: function (data) {
                     chartData = data.d;
                     $("#<%=Lnk_RegNOCApps.ClientID%>").text(data.d[1][1]);
                     $("#<%=lnk_RegNoSmpls.ClientID%>").text(data.d[1][2]);
                     $("#<%=Lnk_RegNOC.ClientID%>").text(data.d[1][3]);
                     $("#<%=Lnk_RegRegApps.ClientID%>").text(data.d[1][4]);
                 },
                 error: function () {
                     alert("Error loading data! Please try again.");
                 }
             }).done(function () {
                 // after complete loading data
                 google.setOnLoadCallback(drawChart1);
                 drawChart1();
             });

             return false;

         }
        
         function display() {
             Show();
             Shownc();
         }
      
     });

   
   


     function drawChart() {
         
         
         var data = google.visualization.arrayToDataTable(chartData);

         var options = {
             title: "Approved NOC Application(s) Statistics",
             pointSize: 5
         };

         var columnChart = new google.visualization.ColumnChart(document.getElementById('chart_div'));
         columnChart.draw(data, options);

     }

     function drawChart1() {


         var data = google.visualization.arrayToDataTable(chartData);

         var options = {
             title: "Rejected NOC Application(s) Statistics",
             pointSize: 5
         };

         var columnChart = new google.visualization.ColumnChart(document.getElementById('Div1'));
         columnChart.draw(data, options);

     }

 </script>
    <table align="left" cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td style="vertical-align: top;">
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td style="font-weight: bold; vertical-align: middle; text-align: center; border: 1px solid #C0C0C0;
                            width: 15%;">
                            YEAR
                        </td>
                        <td style="font-weight: bold; border-width: 1px; border-style: solid solid solid none;
                            border-color: #C0C0C0; padding-left: 5px; width: 15%;">
                            <asp:DropDownList ID="DDL_Year" runat="server" Width="100%">
                           
                            </asp:DropDownList>
                        </td>
                        <td style="font-weight: bold; text-align: center; vertical-align: middle; border-style: solid solid solid none;
                            border-width: 1px; border-color: #C0C0C0; width: 15%;">
                            MONTH
                        </td>
                        <td style="font-weight: bold; border-style: solid solid solid none; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px; width: 15%;">
                            <asp:DropDownList ID="DDL_Month" runat="server" Width="100%">
                            </asp:DropDownList>
                        </td>
                        <td style="text-align: center; vertical-align: middle; border-style: solid solid solid none;
                            border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-weight: bold;
                            width: 15%;">
                            PORT
                        </td>
                        <td style="font-weight: bold; border-style: solid solid solid none; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px; width: 15%;">
                            <asp:DropDownList ID="DDL_Port" runat="server" Width="100%">
                            </asp:DropDownList>
                        </td>
                        <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                            width: 15%;" align="center">
                            <asp:Button runat="server" ID="btn_Search" Text="Search" CssClass="button" Width="70%"
                                 OnClientClick="return display()" />
                        </td>
                    </tr>
                </table>
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>APPROVED APPLICATION(S) STATISTICS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="center" style="width: 30%; border-width: 1px; vertical-align: middle;
                                border-color: #808080; height: 100px; vertical-align: middle; color: #404040;
                                border-right-style: solid; border-left-style: solid; border-top-style: solid;">
                                <table width="99%" cellpadding="0" cellspacing="0">
                                   
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp; No. of NOC
                                                Application(s): </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-width: 1px;
                                            border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_NOCApps" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" 
                                                Font-Underline="True" onclick="lnk_NOCApps_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp; No. of Sample(s)
                                                Passed : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-width: 1px;
                                            border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_NoSmpls" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Underline="True" 
                                                Font-Size="X-Large" onclick="lnk_NoSmpls_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;No. of No
                                                Objection Certificate(s) :</span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-width: 1px;
                                            border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_NOC" ForeColor="#3B5998" ToolTip="Click To View"
                                                Font-Bold="True" Font-Names="tahoma" Font-Size="X-Large" 
                                                Font-Underline="True" onclick="lnk_NOC_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                     <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-top-style: solid;
                                            border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp; No. of CHA
                                                Registration Application(s) : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-top-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_RegApps" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnk_RegApps_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="center" style="width: 70%; border-width: 1px; vertical-align: middle;
                                border-color: #808080; height: 100px; vertical-align: middle; color: #404040;
                                border-right-style: solid; border-top-style: solid;">
                                <%--<asp:Chart ID="Chart1" Width="550px" Height="200px" runat="server">
                                    <Titles>
                                        <asp:Title Font="Tahoma, 8.25pt" Text="Approved NOC Application(s) Statistics" Name="Title1">
                                        </asp:Title>
                                    </Titles>
                                    <Series>
                                        <asp:Series Name="Categories" ChartType="Column" Color="59, 89, 152" MarkerColor="94, 38, 18"
                                            MarkerStyle="Circle" ChartArea="ChartArea1" BorderWidth="3">
                                        </asp:Series>
                                    </Series>
                                    <ChartAreas>
                                        <asp:ChartArea Name="ChartArea1">
                                        </asp:ChartArea>
                                    </ChartAreas>
                                </asp:Chart>--%>

                                <div id="chart_div" style="width:90%;height:250px">
    <%-- Here Chart Will Load --%>
</div>
                            </td>
                        </tr>
                       
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top;">
                <fieldset style="margin: 0;" runat="server" id="Fieldset1" class="login">
                    <legend>REJECTED APPLICATION(S) STATISTICS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="center" style="width: 30%; border-width: 1px; vertical-align: middle;
                                border-color: #808080; height: 100px; vertical-align: middle; color: #404040;
                                border-right-style: solid; border-left-style: solid; border-top-style: solid;">
                                <table width="99%" cellpadding="0" cellspacing="0">
                                    
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp; No. of NOC
                                                Application(s): </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-width: 1px;
                                            border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="Lnk_RegNOCApps" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" 
                                                Font-Underline="True" onclick="Lnk_RegNOCApps_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp; No. of Sample(s)
                                                Failed : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-width: 1px;
                                            border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_RegNoSmpls" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Underline="True" 
                                                Font-Size="X-Large" onclick="lnk_RegNoSmpls_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;No. of No
                                                Objection Certificate(s) :</span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-width: 1px;
                                            border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="Lnk_RegNOC" ForeColor="#3B5998" ToolTip="Click To View"
                                                Font-Bold="True" Font-Names="tahoma" Font-Size="X-Large" 
                                                Font-Underline="True" onclick="Lnk_RegNOC_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-top-style: solid;
                                            border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp; No. of CHA
                                                Registration Application(s) : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 25%; border-top-style: solid;
                                            border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="Lnk_RegRegApps" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" 
                                                Font-Underline="True" onclick="Lnk_RegRegApps_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="center" style="width: 70%; border-width: 1px; vertical-align: middle;
                                border-color: #808080; height: 100px; vertical-align: middle; color: #404040;
                                border-right-style: solid; border-top-style: solid;">
                               <%-- <asp:Chart ID="Chart2" Width="550px" Height="200px" runat="server">
                                    <Titles>
                                        <asp:Title Font="Tahoma, 8.25pt" Text="Rejected NOC Application(s) Statistics" Name="Title1">
                                        </asp:Title>
                                    </Titles>
                                    <Series>
                                        <asp:Series Name="Categories" ChartType="Column" Color="59, 89, 152" MarkerColor="94, 38, 18"
                                            MarkerStyle="Circle" ChartArea="ChartArea1" BorderWidth="3">
                                        </asp:Series>
                                    </Series>
                                    <ChartAreas>
                                        <asp:ChartArea Name="ChartArea1">
                                        </asp:ChartArea>
                                    </ChartAreas>
                                </asp:Chart>--%>

                                  <div id="Div1" style="width:90%;height:250px">
    <%-- Here Chart Will Load --%>
</div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="border-style: solid none none none; padding-left: 3px; border-width: 1px;
                                border-color: #808080; vertical-align: top;">
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
