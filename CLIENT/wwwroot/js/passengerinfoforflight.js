
async function getPassengerInfomation() {
    // Lấy giá trị từ localStorage
    const flightDepartureScheduleId1 = localStorage.getItem('selecteddepartureScheduleId1');
    const flightDepartureScheduleId2 = localStorage.getItem('selecteddepartureScheduleId2');
    const flightReturnScheduleId1 = localStorage.getItem('selectedreturnScheduleId1');
    const flightReturnScheduleId2 = localStorage.getItem('selectedreturnScheduleId2');

    const hidenInputDepartureSchedule1 = document.getElementById("ScheduleIds[0]");
    const hidenInputDepartureSchedule2 = document.getElementById("ScheduleIds[1]");
    const hidenInputReturnSchedule1 = document.getElementById("ScheduleIds[2]");
    const hidenInputReturnSchedule2 = document.getElementById("ScheduleIds[3]");

    if (hidenInputDepartureSchedule1) {
        hidenInputDepartureSchedule1.value = flightDepartureScheduleId1;
    }

    if (!flightDepartureScheduleId1) {
        throw new Error('SelectedDepartureScheduleId1 is not set in localStorage');
    }

    if (flightReturnScheduleId1) {
        if (hidenInputDepartureSchedule1) {
            hidenInputReturnSchedule1.value = flightReturnScheduleId1;
            getFlightInfo('departureflightInfoFinal-Container', flightDepartureScheduleId1, 'Departure Flight Infomation');
            getFlightInfo('returnflightInfoFinal-Container', flightReturnScheduleId1, 'Return Flight Infomation');

            getOptionInfo('departureflightOptionFinal-Container', 'departure');
            //getOptionInfo('returnflightOptionFinal-Container','return');
        }
    }
    else {
        getFlightInfo('departureflightInfoFinal-Container', flightDepartureScheduleId1, ' Departure Flight Infomation');
        getOptionInfo('departureflightOptionFinal-Container', 'departure');
    }


}

async function getFlightInfo(container, scheduleId, tagContent) {

    const response = await fetch(`/FlightBooking/GetFlightInfo/${scheduleId}`);
    if (!response.ok) throw new Error('Failed to fetch flight info');

    let flightInfoparse = await response.json();
    const flightInfo = flightInfoparse[0];
    const infoContainer = document.getElementById(container);


    console.log(flightInfo); // Debug dữ liệu từ API

    // Clear the container before appending new data
    //infoContainer.innerHTML = "";
    const h5tag = document.createElement('h4')
    h5tag.setAttribute('class', 'mb-3 text-secondary');
    h5tag.textContent = tagContent;
    h5tag.innerHTML = `${tagContent} <i class="fa-solid fa-plane-departure"></i>`;
    
    const divcontainer = document.createElement('div');
    divcontainer.setAttribute('class', 'row flex-grow-1 p-0 m-0 border border-1 mt-4 ctborder-8');
    divcontainer.style.borderRadius = '12px';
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
    infoContainer.appendChild(h5tag);
    divcontainer.appendChild(table);
    infoContainer.appendChild(divcontainer);
}

function getOptionInfo(container, from) {
    // Lấy dữ liệu từ localStorage
    const optionInfoJSON = localStorage.getItem(`passengerInfo`);
    if (!optionInfoJSON) {
        console.error("No passenger info found in localStorage");
        return;
    }

    // Parse JSON string thành đối tượng JavaScript
    const optionInfo = JSON.parse(optionInfoJSON);

    const optionContainer = document.getElementById(container);
    if (!optionContainer) {
        console.error("Container not found");
        return;
    }


    optionContainer.innerHTML = "";

    // Create a table element
    const table = document.createElement('table');
    table.setAttribute('class', 'table table-borderless table-hover table-sm mb-0');
    
    // Create the table header
    const thead = document.createElement('thead');
    const headerRow = document.createElement('tr');

    // Populate header row with property names
    if (optionInfo.length > 0) {
        Object.keys(optionInfo[0]).forEach(key => {
            if (!(key === "departureseatId" || key === "returnseatId")) {
                const th = document.createElement('th');
                th.textContent = key.toUpperCase();
                th.className = 'ps-3 py-2';
                headerRow.appendChild(th);
            }
        });
    }
    thead.appendChild(headerRow);
    table.appendChild(thead);

    // Create the table body
    const tbody = document.createElement('tbody');

    // Populate rows with passenger data
    optionInfo.forEach(passenger => {
        const row = document.createElement('tr');

        // Lặp qua từng key-value của passenger
        Object.entries(passenger).forEach(([key, value]) => {
            if (!(key === "departureseatId" || key === "returnseatId")) { // Bỏ qua "departureseatId"
                const td = document.createElement('td');
                td.textContent = value !== null && value !== undefined ? value : 'N/A';
                td.className = 'ps-3 py-2';
                row.appendChild(td);
            }
        });

        tbody.appendChild(row);
    });

    table.appendChild(tbody);

    // Append the table to the container
    optionContainer.appendChild(table);

    for (let i = 0; i < optionInfo.length; i++) {
        console.log('optionInfo:' + optionInfo[i])
        let baggageElement = document.getElementById(`Passengers[${i}].Baggage`);
        let mealElement = document.getElementById(`Passengers[${i}].Meal`);
        let loungeElement = document.getElementById(`Passengers[${i}].Lounge`);
        let departureseatElement = document.getElementById(`Passengers[${i}].DepartureSeat`);
        let returnseatElement = document.getElementById(`Passengers[${i}].ReturnSeat`);
        baggageElement.value = optionInfo[i].baggage;
        mealElement.value = optionInfo[i].meal;
        loungeElement.value = optionInfo[i].lounge;
        departureseatElement.value = optionInfo[i].departureseatId;
        returnseatElement.value = optionInfo[i].returnseatId;
    }
}

document.addEventListener('DOMContentLoaded', function () {
    getPassengerInfomation();
});