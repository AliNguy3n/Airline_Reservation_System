const stepperElement = document.querySelector("#stepper");
const stepper = new CDB.Stepper(stepperElement);

function saveScheduleInfo(
    schedule1,
    schedule2,
    flightName1,
    flightName2,
    from,
    passenger) {
    // Lưu thông tin vào localStorage
    localStorage.setItem('selecteddepartureScheduleId1', schedule1);
    localStorage.setItem('selecteddepartureScheduleId2', schedule2);
    localStorage.setItem('selecteddepartureFlightName1', flightName1);
    localStorage.setItem('selecteddepartureFlightName2', flightName2);
    localStorage.setItem('passengerCounts', passenger);
    localStorage.setItem('selectedreturnScheduleId1', "");
    const spanElement = document.getElementById('step-1-title');
    if (spanElement) {
        spanElement.textContent = flightName1; // Gán giá trị mới
        spanElement.className = 'step-text fs-5';
    }
    // Hiển thị thông báo (tuỳ chọn)
    console.log('Schedule information saved:', schedule1, schedule2);
    loadSeatStatus("seat-status-container", schedule1, from, passenger);
    let scheduleHidenItem1 = document.getElementById('ScheduleIds[0]');
    if (!scheduleHidenItem1) {
        console.log("Not found")
    }
    let scheduleHidenItem2 = document.getElementById("ScheduleIds[1]");
    scheduleHidenItem1.value = schedule1;
    getPassengerInfomation();

}

function saveScheduleReturnInfo(
    schedule1,
    schedule2,
    flightName1,
    flightName2,
    from,
    passenger) {
    // Lưu thông tin vào localStorage

    localStorage.setItem('selectedreturnScheduleId1', schedule1);
    localStorage.setItem('selectedreturnScheduleId2', schedule2);
    localStorage.setItem('selectedreturnFlightName1', flightName1);
    localStorage.setItem('selectedreturnFlightName2', flightName2);
    localStorage.setItem('passengerCounts', passenger);
    console.log("SaveScheduleReturn");
    const spanElement = document.getElementById('step-3-title');
    if (spanElement) {
        spanElement.textContent = flightName1;
        spanElement.className = 'step-text fs-5';
    }
    // Hiển thị thông báo (tuỳ chọn)

    loadSeatStatus("return-seat-status-container", schedule1, from, passenger);
    let scheduleHidenItem1 = document.getElementById('ScheduleIds[3]');
    if (!scheduleHidenItem1) {
        console.log("Not found")
    }
    let scheduleHidenItem2 = document.getElementById("ScheduleIds[4]");
    scheduleHidenItem1.value = schedule1;
    getPassengerInfomation();

}



async function loadSeatStatus(containerId, scheduleId, from, passenger) {
    const container = document.getElementById(containerId);

    if (!container) {
        console.error(`Container with id "${containerId}" not found.`);
        return;
    }

    try {
        // Gọi API
        const response = await fetch(`/FlightBooking/GetSeatsStatus/${scheduleId}`);
        if (!response.ok) throw new Error('Failed to fetch seat status');

        const seatStatuses = await response.json();

        // Kiểm tra nếu container chứa phần tử 'seat-status-container' trước khi tạo các nút
        let seatStatusContainer = document.getElementById(containerId);
        if (!seatStatusContainer) {
            // Nếu không có, tạo mới phần tử seat-status-container
            seatStatusContainer = document.createElement('div');
            seatStatusContainer.id = containerId; // Đảm bảo container có id
            container.appendChild(seatStatusContainer); // Thêm nó vào container chính
        } else {
            // Loại bỏ tất cả các phần tử con cũ của seatStatusContainer
            while (seatStatusContainer.firstChild) {
                seatStatusContainer.removeChild(seatStatusContainer.firstChild);
            }
        }
        // Xóa text holder
        if (container.querySelector('h4')) {
            container.removeChild(container.querySelector('h4'));
        }
        const imageBackground = document.createElement('img');
        imageBackground.src = 'https://imagestorage00.blob.core.windows.net/storageimage/imgSeatMap.png';
        imageBackground.style.width = '100%';
        imageBackground.style.opacity = '50%';
        container.appendChild(imageBackground);

        // Bật selector
        for (let i = 1; i <= passenger; i++) {
            const selectElement = document.getElementById(`form-seat-${from}-for-passenger${i}`);
            if (selectElement) {
                selectElement.disabled = false; // Kích hoạt lại select
            }
        }

        const selectedSeats = document.querySelectorAll(`.btn-check:checked[data-from="${from}"]`);
        const selectedCount = selectedSeats.length;


        // Giới hạn số lượng checkbox được chọn theo passenger
        const passengerLimit = passenger + 1;

        // Hiển thị danh sách ghế
        if (seatStatuses.length > 0) {
            // Lặp qua danh sách ghế và tạo các nút bấm
            seatStatuses.forEach(seat => {
                const top = 16 + (seat.sRows - 1) * 3; // Tính toán top dựa trên sRows
                let left = 33; // Mặc định là A

                // Cập nhật left dựa trên giá trị của sColumns
                switch (seat.sColumns) {
                    case 'A':
                        left = 31;
                        break;
                    case 'B':
                        left = 37;
                        break;
                    case 'C':
                        left = 43;
                        break;
                    case 'D':
                        left = 52;
                        break;
                    case 'E':
                        left = 58;
                        break;
                    case 'F':
                        left = 64;
                        break;
                    default:
                        left = 31; // Giá trị mặc định
                }

                // Tạo phần tử checkbox và label
                const checkbox = document.createElement('input');
                checkbox.type = 'checkbox';
                checkbox.classList.add('btn-check');
                checkbox.style.position = 'absolute';
                checkbox.style.top = `${top}%`;
                checkbox.style.left = `${left}%`;
                checkbox.id = `${from}-btncheck${seat.sRows}${seat.sColumns}`;
                checkbox.setAttribute('data-from', from);
                checkbox.autocomplete = 'off';
                if (seat.ticketId != null) {
                    checkbox.disabled = true;
                }
                checkbox.addEventListener('click', function () {
                    const seatValue = `${seat.sRows}${seat.sColumns}`;

                    if (checkbox.checked) {
                        const selectedSeats = document.querySelectorAll(`.btn-check:checked[data-from="${from}"]`);
                        if (selectedSeats.length < passengerLimit) {
                            onSelectSeat(from, seatValue, selectedSeats.length, seat.seatId);
                        } else {
                            checkbox.checked = false;
                            alert(`You can only select up to ${passenger} seats.`);
                        }
                    } else {
                        onRemoveSeat(from, seatValue);
                    }
                });

                const label = document.createElement('label');

                label.style.position = 'absolute';
                label.style.top = `${top}%`;
                label.style.left = `${left}%`;
                label.setAttribute('for', checkbox.id);
                label.textContent = `${seat.sRows}${seat.sColumns}`;
                if (seat.ticketId != null) {
                    label.classList.add('btn', 'btn-outline-danger', 'p-0', 'p-md-1', 'p-lg-2');
                } else {
                    label.classList.add('btn', 'btn-outline-primary', 'p-0', 'p-md-1', 'p-lg-2');
                }
                // Thêm checkbox và label vào container
                seatStatusContainer.appendChild(checkbox);
                seatStatusContainer.appendChild(label);

            });
        } else {
            seatStatusContainer.innerHTML = '<p>No seats available for this schedule.</p>';
        }
    } catch (error) {
        console.error(error);
        container.innerHTML = '<h4 class="text-danger">Error loading seat status. Please try again.</h4>';
    }

}


function onSelectSeat(from, seatValue, passenger, seatId) {

    var inputitem = document.getElementById(`form-seat-${from}-for-passenger${passenger}`);
    localStorage.setItem(`selected${from}Schedule1-Passenger${passenger}`, seatValue);
    localStorage.setItem(`Schedule1-${from}-Passenger${passenger}-SeatId`, seatId);

    if (inputitem) {
        inputitem.value = seatValue;
        inputitem.setAttribute('value', seatValue);
    }
}

function onRemoveSeat(from, inputValue) {

    var inputitem = document.querySelector(`input[value="${inputValue}"]`);

    if (inputitem) {
        inputitem.value = '';
        inputitem.removeAttribute('value');
    } else {
        console.warn('No input field found with the specified value.');
    }
}

function savePassengerInfo(passengerCount) {
    const passengers = [];

    for (let i = 1; i <= passengerCount; i++) {
        const baggage = document.querySelector(`select[aria-describedby='PassengerBaggage${i}']`)?.value || "0";
        const meal = document.querySelector(`input[name='PassengerDinner${i}']:checked`)?.value || "No meal selected";
        const lounge = document.querySelector(`input[name='PassengerLounge${i}']:checked`)?.value || "No Lounge selected";
        const seat = localStorage.getItem(`selecteddepartureSchedule1-Passenger${i}`);
        const seatId = localStorage.getItem(`Schedule1-departure-Passenger${i}-SeatId`)
        const tempreturnseat = localStorage.getItem(`selectedreturnSchedule1-Passenger${i}`);
        const tempreturnseatId = localStorage.getItem(`Schedule1-return-Passenger${i}-SeatId`)

        if (tempreturnseatId) {
            passengers.push({
                passenger: i,
                baggage: baggage,
                meal: meal,
                lounge: lounge,
                departureseat: seat,
                departureseatId: seatId,
                returnseat: tempreturnseat,
                returnseatId: tempreturnseatId
            });
        } else {
            passengers.push({
                passenger: i,
                baggage: baggage,
                meal: meal,
                lounge: lounge,
                departureseat: seat,
                departureseatId: seatId,
            });
        }
    }

    // Lưu thông tin vào localStorage
    localStorage.setItem(`passengerInfo`, JSON.stringify(passengers));
    console.log(`Passenger information for saved:`, passengers);
    getPassengerInfomation();
}

async function getPassengerInfomation() {
    // Lấy giá trị từ localStorage
    const flightDepartureScheduleId1 = localStorage.getItem('selecteddepartureScheduleId1');

    if (!flightDepartureScheduleId1) {
        throw new Error('SelectedDepartureScheduleId1 is not set in localStorage');
    }
    getFlightInfo(flightDepartureScheduleId1);
    getOptionInfo();
}

async function getFlightInfo(scheduleId) {


    const response = await fetch(`/FlightBooking/GetFlightInfo/${scheduleId}`);
    if (!response.ok) throw new Error('Failed to fetch flight info');

    let flightInfoparse = await response.json();
    const flightInfo = flightInfoparse[0];
    const infoContainer = document.getElementById('flightInfoFinal-Container');

    console.log(flightInfo); // Debug dữ liệu từ API

    // Clear the container before appending new data
    infoContainer.innerHTML = "";

    // Create a table element
    const table = document.createElement('table');
    table.setAttribute('class', 'table table-borderless table-hover table-sm mb-0');

    // Create the table header
    const thead = document.createElement('thead');
    const headerRow = document.createElement('tr');

    // Populate header row with property names
    Object.keys(flightInfo).forEach(key => {
        const th = document.createElement('th');
        th.textContent = key.toLocaleUpperCase();
        th.className = 'ps-3 py-2'
        headerRow.appendChild(th);
    });
    thead.appendChild(headerRow);
    table.appendChild(thead);

    // Create the table body
    const tbody = document.createElement('tbody');
    const dataRow = document.createElement('tr');

    // Populate data row with values
    Object.values(flightInfo).forEach(value => {
        const td = document.createElement('td');
        td.className = 'ps-3 py-2'

        td.textContent = value !== null && value !== undefined ? value : 'N/A';
        dataRow.appendChild(td);
    });
    tbody.appendChild(dataRow);
    table.appendChild(tbody);

    // Append the table to the container
    infoContainer.appendChild(table);
}

function getOptionInfo() {
    // Lấy dữ liệu từ localStorage
    const optionInfoJSON = localStorage.getItem("passengerInfo");
    if (!optionInfoJSON) {
        console.error("No passenger info found in localStorage");
        return;
    }

    // Parse JSON string thành đối tượng JavaScript
    const optionInfo = JSON.parse(optionInfoJSON);

    const infoContainer = document.getElementById('flightOptionFinal-Container');
    if (!infoContainer) {
        console.error("Container not found");
        return;
    }

    // Clear the container before appending new data
    infoContainer.innerHTML = "";

    // Create a table element
    const table = document.createElement('table');
    table.setAttribute('class', 'table table-borderless table-hover table-sm mb-0');

    // Create the table header
    const thead = document.createElement('thead');
    const headerRow = document.createElement('tr');

    // Populate header row with property names
    if (optionInfo.length > 0) {
        Object.keys(optionInfo[0]).forEach(key => {
            const th = document.createElement('th');
            th.textContent = key.toUpperCase();
            th.className = 'ps-3 py-2';
            headerRow.appendChild(th);
        });
    }
    thead.appendChild(headerRow);
    table.appendChild(thead);

    // Create the table body
    const tbody = document.createElement('tbody');

    // Populate rows with passenger data
    optionInfo.forEach(passenger => {
        const row = document.createElement('tr');

        Object.values(passenger).forEach(value => {
            const td = document.createElement('td');
            td.textContent = value !== null && value !== undefined ? value : 'N/A';
            td.className = 'ps-3 py-2';
            row.appendChild(td);
        });

        tbody.appendChild(row);
    });

    table.appendChild(tbody);

    // Append the table to the container
    infoContainer.appendChild(table);

    for (let i = 0; i < optionInfo.length; i++) {
        console.log('optionInfo:' + optionInfo.length)
        let baggageElement = document.getElementById(`Passengers[${i}].Baggage`);
        let mealElement = document.getElementById(`Passengers[${i}].Meal`);
        let loungeElement = document.getElementById(`Passengers[${i}].Lounge`);

        baggageElement.value = optionInfo[i].baggage;
        mealElement.value = optionInfo[i].meal;
        loungeElement.value = optionInfo[i].lounge;
    }
}


function showToast(flight) {

    var toastBody = document.querySelector('#liveToast .toast-body');


    toastBody.textContent = `You have selected flight ${flight} for your trip.`;


    var toastLiveExample = document.getElementById('liveToast');
    var toast = new bootstrap.Toast(toastLiveExample);
    toast.show();
}