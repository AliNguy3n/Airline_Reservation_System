const toggler = document.querySelector(".btn");

toggler.addEventListener("click", function () {
    document.querySelector("#sidebar").classList.toggle("collapsed");
});

$(document).ready(function () {
    const sidebarLinks = $('.sidebar-link');

    const currentUrl = window.location.pathname;
    sidebarLinks.each(function () {
        if ($(this).data('url') === currentUrl || $(this).attr('href') === currentUrl) {
            $(this).addClass('active');
        }
    });

    // -------------------------------------------------------------- Add and Remove Active ---------------------------------------------
    $('.sidebar-link').on('click', function (e) {
        e.preventDefault();
        $('.sidebar-link').removeClass('active');
        $(this).addClass('active')

        const url = $(this).data('url');

        if (url) {
            localStorage.setItem('activeSidebarLink', url);
            window.location.href = url;
        }
    });

    // -------------------------------------------------------------- Open Modal --------------------------------------------------------
    bindAjaxModal();

    // -------------------------------------------------------------- Delete --------------------------------------------------------
    $(document).on('click', '.bin-button', function (e) {
        e.preventDefault();

        const id = $(this).data('id');
        const type = $(this).data('type');

        console.log("Delete type:", type);

        let deleteUrl, rowSelector, successMessage, errorMessage, redirectUrl;

        switch (type) {
            case 'schedule':
                deleteUrl = `/Admin/DeleteSchedule/${id}`;
                rowSelector = `#schedule-row-${id}`;
                successMessage = "Schedule deleted successfully.";
                errorMessage = "Failed to delete the schedule.";
                redirectUrl = '/Admin/Schedule';
                break;

            case 'aircraft':
                deleteUrl = `/Admin/DeleteAircraft/${id}`;
                rowSelector = `#aircraft-row-${id}`;
                successMessage = "Aircraft deleted successfully.";
                errorMessage = "Failed to delete the aircraft.";
                redirectUrl = '/Admin/Aircraft';
                break;

            case 'airport':
                deleteUrl = `/Admin/DeleteAirport/${id}`;
                rowSelector = `#airport-row-${id}`;
                successMessage = "Airport deleted successfully.";
                errorMessage = "Failed to delete the airport.";
                redirectUrl = '/Admin/Airport'; 
                break;

            case 'flight':
                deleteUrl = `/Admin/DeleteFlight/${id}`;
                rowSelector = `#flight-row-${id}`;
                successMessage = "Flight deleted successfully.";
                errorMessage = "Failed to delete the flight.";
                redirectUrl = '/Admin/Flight'; 
                break;

            case 'seats':
                deleteUrl = `/Admin/DeleteSeat/${id}`;
                rowSelector = `#seat-row-${id}`;
                successMessage = "Seat deleted successfully.";
                errorMessage = "Failed to delete the seat.";
                redirectUrl = '/Admin/Seats';
                break;

            default:
                console.error("Unknown delete type:", type);
                return;
        }
        const isConfirmed = confirm("Are you sure you want to delete this item?");
        if (isConfirmed) {
            sendDeleteRequest(deleteUrl, rowSelector, successMessage, errorMessage, redirectUrl);

        }
        else {
            alert("Delete action was cancelled by the user.");
        }

        // Gọi hàm xóa chung
    });
});

function bindAjaxModal() {
    var PlaceHolderElement = $('#PlaceHolderHere');
    $('button[data-toggle="ajax-modal"]').off('click').on('click', function (event) {
        var url = $(this).data('url');
        $.get(url).done(function (data) {
            PlaceHolderElement.html(data);
            PlaceHolderElement.find('.modal').modal('show');
        });
    });
}

function sendDeleteRequest(deleteUrl, rowSelector, successMessage, errorMessage, redirectUrl) {
    $.ajax({
        url: deleteUrl,
        type: 'POST', 
        success: function (response) {
            if (response.success) {
                alert(successMessage);
                if (rowSelector) {
                    $(rowSelector).remove();
                }
                console.log("Redirecting to:", redirectUrl || '/Admin/Index');
                window.location.href = redirectUrl || '/Admin/Index'
            } else {
                alert(response.message || errorMessage);
            }
        },
        error: function (xhr, status, error) {
            console.error("Error: ", error);
            alert("An error occurred while processing your request.");
        }
    });
}