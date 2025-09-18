

//Author: AliNguy3n
// Phương thức ẩn/hiện trường input Return Date của View HomeAirlne.index  
function initializeToggleReturnDate() {

    const oneWay = document.getElementById("one_way");
    const roundTrip = document.getElementById("roundtrip");
    const returnDate = document.getElementById("return-date-container");

    // Hàm xử lý bật/tắt Return Date
    function toggleReturnDate() {
        if (oneWay.checked) {
            returnDate.hidden = true;
            returnDate.value = "";
        } else {
            returnDate.hidden = false;
        }
    }

    // Gắn sự kiện change cho cả hai radio button
    oneWay.addEventListener("change", toggleReturnDate);
    roundTrip.addEventListener("change", toggleReturnDate);


    toggleReturnDate();
}

//Author: AliNguy3n
// Phương thức tạo pleoholder cho các hình ảnh nếu tải thất bại

//function replaceWithPlaceholder(img) {
//    const placeholder = document.createElement('div');
//    placeholder.className = 'placeholder bg-secondary w-auto h-100';
//    placeholder.style.width = '60px'; 
//    img.parentNode.replaceChild(placeholder, img);
//    console.log("replaceWith")
//}

//Author: AliNguy3n
//Phương thức lắng nghe sự kiện của input field From và To:
//Chức năng giúp vô hiệu một điểm đến nếu nó trùng với điểm xuất phát và ngược lại
// Hàm xử lý danh sách điểm đến (arrival)
function updateArrivalOptions(departureValue, listAirport) {
    const arrivalSelect = document.getElementById("arrival");
    arrivalSelect.innerHTML = "";

    // Thêm tùy chọn trống
    const emptyOption = document.createElement("option");
    emptyOption.value = "";
    emptyOption.textContent = "-- Select arrival --";
    arrivalSelect.appendChild(emptyOption);

    // Lặp qua danh sách và thêm các tùy chọn không trùng với điểm xuất phát
    listAirport.forEach(airport => {
        if (airport !== departureValue) {
            const option = document.createElement("option");
            option.value = airport;
            option.textContent = airport;
            arrivalSelect.appendChild(option);
        }
    });
}

// Hàm cập nhật danh sách điểm xuất phát (departure) loại bỏ điểm đến (arrival đã chọn)
function updateDepartureOptions(arrivalValue, listAirport) {
    const departureSelect = document.getElementById("departure");
    departureSelect.innerHTML = "";

    // Thêm tùy chọn trống
    const emptyOption = document.createElement("option");
    emptyOption.value = "";
    emptyOption.textContent = "-- Select departure --";
    departureSelect.appendChild(emptyOption);

    // Lặp qua danh sách và thêm các tùy chọn không trùng với điểm đến
    listAirport.forEach(airport => {
        if (airport !== arrivalValue) {
            const option = document.createElement("option");
            option.value = airport;
            option.textContent = airport;
            departureSelect.appendChild(option);
        }
    });
}


// Hàm khởi tạo sự kiện lắng nghe
function initializeAirportListeners(listDeparture, listArrival) {
    const departureSelect = document.getElementById("departure");
    const arrivalSelect = document.getElementById("arrival");

    // Đặt giá trị mặc định ban đầu là trống
    departureSelect.innerHTML = `<option value="">-- Select Departure --</option>`;
    arrivalSelect.innerHTML = `<option value="">-- Select Arrival --</option>`;

    // Hiển thị danh sách khi người dùng focus vào trường departure
    departureSelect.addEventListener("focus", () => {
        updateDepartureOptions(arrivalSelect.value, listDeparture);
    });

    // Hiển thị danh sách khi người dùng focus vào trường arrival
    arrivalSelect.addEventListener("focus", () => {
        updateArrivalOptions(departureSelect.value, listArrival);
    });

    // Đồng bộ khi giá trị thay đổi
    //departureSelect.addEventListener("change", () => {
    //    updateArrivalOptions(departureSelect.value, listDeparture);
    //});

    //arrivalSelect.addEventListener("change", () => {
    //    updateDepartureOptions(arrivalSelect.value, listArrival);
    //});

}

function replaceWithPlaceholder(img) {
    const placeholder = document.createElement('div');
    placeholder.className = 'placeholder bg-secondary w-auto h-100';
    placeholder.style.width = '60px';
    img.parentNode.replaceChild(placeholder, img);
    console.log("replaceWith")
}