$(document).ready(function () {

    BulkMethodCall();

    var prm = Sys.WebForms.PageRequestManager.getInstance();
    prm.add_endRequest(function () {
        BulkMethodCall();

    });
    function BulkMethodCall() {
        //Change Date format as dd/MMM/yyyy            
        $(".Changedate").each(function () {
            var data = $(this).text();
            $(this).text(data.replace(/-/g, "/"));
        });

        //this code handles the F5/Ctrl+F5/Ctrl+R
        document.onkeydown = checkKeycode
        function checkKeycode(e) {
            var keycode;
            if (window.event)
                keycode = window.event.keyCode;
            else if (e)
                keycode = e.which;

            var BrowserOne = window.navigator.userAgent;
            //alert(BrowserOne);

            var ThisIE = BrowserOne.indexOf(".NET CLR");
            //alert(ThisIE);
            var ThisChrome = BrowserOne.indexOf("Chrome");
            //alert(ThisChrome);
            var ThisFirefox = BrowserOne.indexOf("Firefox");
            //alert(ThisFirefox);

            // Mozilla firefox
            if (parseInt(ThisChrome) > 0 || parseInt(ThisFirefox) > 0) {
                if (keycode == 116 || (e.ctrlKey && keycode == 82)) {
                    if (e.preventDefault) {
                        e.preventDefault();
                        e.stopPropagation();
                    }
                }
            }
                // IE
            else if (parseInt(ThisIE) > 0) {

                if (keycode == 116 || (window.event.ctrlKey && keycode == 82)) {
                    if (e.preventDefault) {
                        e.preventDefault();
                        e.stopPropagation();
                    }
                    window.event.returnValue = false;
                    window.event.keyCode = 0;
                    window.status = "Refresh is disabled";
                }
            }
        }

        //block the right click
        $(document).bind('contextmenu', function (e) {
            e.preventDefault();
        });
        //till here

        $(":text").attr("autocomplete", "off");
        $("textarea").attr("autocomplete", "off");

        $.datepicker.setDefaults({
            dateFormat: 'dd/M/yy'
            , changeYear: true
            , changeMonth: true
            , onSelect: ValidateDateSelection
        });
        $("#ctl00_ContentMainINSIDE_txtAlertFrom").datepicker({ maxDate: 0 });
        $("#ctl00_ContentMainINSIDE_txtAlertTo").datepicker({ minDate: 0 });
        GetGoogleJqueryDates();
    }
    function GetGoogleJqueryDates() {
        $('.GoogleJqueryDate').attr('onkeyup', 'return false;')
        $('.GoogleJqueryDate').attr('onkeydown', 'return false;')
        $('.GoogleJqueryDate').attr('onkeyPaste', 'return false;')
        $('.GoogleJqueryDate').attr('placeholder', 'dd/MM/yyyy');
       
    }
});

function GetMonthValue(monthname) {
    var monthvalue;
    switch (monthname) {
        case "Jan": monthvalue = 1; break;
        case "Feb": monthvalue = 2; break;
        case "Mar": monthvalue = 3; break;
        case "Apr": monthvalue = 4; break;
        case "May": monthvalue = 5; break;
        case "Jun": monthvalue = 6; break;
        case "Jul": monthvalue = 7; break;
        case "Aug": monthvalue = 8; break;
        case "Sep": monthvalue = 9; break;
        case "Oct": monthvalue = 10; break;
        case "Nov": monthvalue = 11; break;
        case "Dec": monthvalue = 12; break;
    }
    return monthvalue;
}

function ValidateDateSelection(date, inst) {
    if (inst.id == "ctl00_ContentMainINSIDE_txtAlertFrom") {
        $('#ctl00_ContentMainINSIDE_txtAlertTo').val("");
    }
    else if (inst.id == "ctl00_ContentMainINSIDE_txtAlertTo") {
        var FromCreationDate = $('#ctl00_ContentMainINSIDE_txtAlertFrom').val();
        if (FromCreationDate != "") {
            var dt1 = parseInt(FromCreationDate.substring(0, 2), 10);
            var mon1 = FromCreationDate.substring(3, 6);
            var yr1 = parseInt(FromCreationDate.substring(7, 11), 10);
            var NewFromCreationDate = new Date(yr1, GetMonthValue(mon1) - 1, dt1);

            var dt2 = parseInt(date.substring(0, 2), 10);
            var mon2 = date.substring(3, 6);
            var yr2 = parseInt(date.substring(7, 11), 10);
            var NewToCreationDate = new Date(yr2, GetMonthValue(mon2) - 1, dt2);

            if (NewToCreationDate < NewFromCreationDate) {
                alert('Alert To date can not be earlier then Alert From date!');
                $(this).val("");
            }
        }
    }
}