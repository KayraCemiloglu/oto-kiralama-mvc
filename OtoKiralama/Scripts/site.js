

$(document).ready(function () {


    $(".sil-btn").click(function () {
        return confirm("Bu kaydı silmek istediğinize emin misiniz?");
    });


    function toplamHesapla() {
        var alis = new Date($("#AlisTarihi").val());
        var teslim = new Date($("#TeslimTarihi").val());
        var gunlukUcret = parseInt($("#gunlukUcret").val());
        var gun = (teslim - alis) / (1000 * 60 * 60 * 24);

        if (gun > 0) {
            $("#toplamUcret").text("Toplam: " + gun + " gün x " + gunlukUcret + " TL = " + (gun * gunlukUcret) + " TL");
            $("#toplamUcret").css("color", "green");
        } else {
            $("#toplamUcret").text("Teslim tarihi alış tarihinden sonra olmalı.");
            $("#toplamUcret").css("color", "red");
        }
    }


    if ($("#gunlukUcret").length > 0) {
        toplamHesapla();
        $("#AlisTarihi, #TeslimTarihi").change(toplamHesapla);
    }

});
