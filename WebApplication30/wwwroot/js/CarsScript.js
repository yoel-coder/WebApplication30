$(() => {
    
    $("input").on('input',function () {
        ensureFormValidity();
    })

    $("#cartype").on('change',function() {
        ensureFormValidity();
    })
    $("#cartype").on('change', function () {
        const choice = ($("#cartype").val());
        if (choice == 1) {
            $("#has-leather-seats").prop('checked', true);
            $("#has-leather-seats").prop('disabled', true);
            $("form").append("<input type = 'hidden' name ='LeatherSeats' value='true' id='hidden-chk'/> ");
        }
        else {
            $("#has-leather-seats").prop('disabled', false);
            $("#hidden-chk").remove();
        }

    })

    function ensureFormValidity() {
        const make = $("#make").val().trim();
        const model = $("#model").val().trim();
        const year = $("#year").val().trim();
        const price = $("#price").val().trim();
        const carType = $("#cartype").val();
        const isMakeValid= Boolean(make)
        const isModellValid = Boolean(model)
        const isPriceValid = Boolean(price) && !isNaN(price) && price > 0;
        const isYearValid = Boolean(year) && !isNaN(year) && year > 0;
        const valid = isMakeValid && isModellValid && isYearValid && isPriceValid &&carType >-1;
        $("#submit-button").prop('disabled',!valid)
    }




})