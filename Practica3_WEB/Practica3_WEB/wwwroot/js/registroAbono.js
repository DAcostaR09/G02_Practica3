$(function () {

    $("#IdCompra").on("change", function () {
        var id = $(this).val();

        $("#SaldoAnterior").val("").attr("placeholder", "");
        $("#Monto").rules("remove", "max");

        if (!id)
            return;

        $.ajax({
            method: "GET",
            url: "/Compra/ConsultarSaldoCompra",
            data: { id: id },
            dataType: "json",
            success: function (data) {
                if ($("#IdCompra").val() !== id)
                    return;

                $("#SaldoAnterior").val(data.saldo.toFixed(2));
                $("#Monto").rules("add", {
                    max: data.saldo,
                    messages: { max: "El abono no puede ser mayor al saldo anterior" }
                });

                if ($("#Monto").val())
                    $("#Monto").valid();
            },
            error: function () {
                $("#SaldoAnterior").attr("placeholder", "No se pudo consultar el saldo");
            }
        });
    });

    if ($("#IdCompra").val())
        $("#IdCompra").trigger("change");

});
