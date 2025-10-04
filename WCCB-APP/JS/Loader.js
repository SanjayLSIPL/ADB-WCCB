function ShowSendingProgress(Flag) {
    if (Flag == 'A') {
        var val = confirm('Are you sure you want to Approve this NOC?');
        if (val == true) {

            Loader();
            return;
        }
        else { return false; }

    }
    if (Flag == 'R') {
        var val = confirm('Are you sure you want to Reject NOC?');
        if (val == true) {
            var txtRemark = document.getElementById('ctl00_ContentMainINSIDE_txt_Remarks');
            if (txtRemark.value == '') {
                alert('Please enter the  remarks for Reject NOC');
                txtRemark.focus();
                return false;
            }
            else {
                Loader();
                return;
            }


        }
        else { return false; }

    }
    if (Flag == 'AC') {
        var val = confirm('Are you sure you want to Accept this Item?');
        if (val == true) {
            var txtRemark = document.getElementById('ctl00_ContentMainINSIDE_txt_Remarks');
            if (txtRemark.value == '') {
                alert('Please enter the  remarks for Accept this Item');
                txtRemark.focus();
                return false;
            }
            else {
                Loader();
                return;
            }


        }
        else { return false; }

    }
    if (Flag == 'F') {
        var val = confirm('Are you sure you want to Forword to TO?');
        if (val == true) {

            return;
        }
        else { return false; }

    }
    if (Flag == 'N') {
       Loader();
      }
     if (Flag == 'D') {
       Loader();
      }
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
