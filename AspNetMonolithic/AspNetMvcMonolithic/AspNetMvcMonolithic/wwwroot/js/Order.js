//Form
const form = document.getElementById("form");

const btnAdd = document.getElementById("btnAdd");

//Inputs
const id = document.getElementById("id");
const orderCode = document.getElementById("orderCode");
const shipName = document.getElementById("shipName");
const shipAddress = document.getElementById("shipAddress");
const shipCity = document.getElementById("shipCity");
const shipCountry = document.getElementById("shipCountry");
const shipTel = document.getElementById("shipTel");

//Validation Messages
const orderCodeValidationMessage = document.getElementById("orderCodeValidationMessage");
const shipNameValidationMessage = document.getElementById("shipNameValidationMessage");
const shipAddressValidationMessage = document.getElementById("shipAddressValidationMessage");
const shipCityValidationMessage = document.getElementById("shipCityValidationMessage");
const shipCountryValidationMessage = document.getElementById("shipCountryValidationMessage");
const shipTelValidationMessage = document.getElementById("shipTelValidationMessage");

//Others
const resultMessage = document.getElementById("resultMessage");
const tbody = document.querySelector("tbody");
const TotalPrice = document.getElementById("TotalPrice");


const baseURL = "https://localhost:7126/Order";
let orderDetail = JSON.parse(localStorage.getItem('orderDetail'));
let postPriceList = [];

const ShowProducts = async () => {

    console.log("Start Loading");

    tbody.innerHTML = "";

    let html = "";
    try {

        orderDetail.forEach(function (detail) {

            html += `<tr id="${detail.Id}">

                  <!-- Display title -->
                  <td class="ttd">${detail.Title}</td>

                  <!-- Display unitPrice -->
                  <td class="utd">${detail.UnitPrice}</td>

                  <!-- Display quantity -->
                  <td class="qtd">${detail.Quantity}</td>

                  <!-- Display quantity -->
                  <td class="dtd">${detail.Discount}</td>
                  
                  <td
                    <button class="delete-btn" onclick="DeleteProduct('${detail.Id}')">
                        ❌
                    </button>
                  </td>
                    
                </tr>`;

            let postprice = { UnitPrice: detail.UnitPrice, Quantity: detail.Quantity, Discount: detail.Discount }
            postPriceList.push(postprice);
        });
        tbody.innerHTML = html;

        const response = await fetch(`${baseURL}/GetTotalPrice`, {

            method: "POST",
            headers: {
                "Content-Type": "application/json",
                Accept: "application/json"
            },
            body: JSON.stringify({ OrderDetailViewModel: postPriceList })

        });
        const data = await response.json();

        TotalPrice.innerText = data.total;

    } catch (e) {
        console.log(e);
    }

}

const Add = async (e) => {

    try {

        if (orderDetail.length > 0) {

            
            let isValidData = ValidateFormDate();

            if (isValidData) {

                const customerId = localStorage.getItem('customerId');

                let detail = orderDetail.map(item => {
                    return {
                        ProductId: item.Id,
                        UnitPrice: item.UnitPrice,
                        Quantity: item.Quantity,
                        Discount: item.Discount
                    };
                });

                let dto = {
                    Id: "",
                    CustomerId: customerId,
                    OrderCode: orderCode.value,
                    ShipName: shipName.value,
                    ShipAddress: shipAddress.value,
                    ShipCity: shipCity.value,
                    ShipCountry: shipCountry.value,
                    ShipTel: shipTel.value,

                    OrderDetaillist: detail

                }
                const response = await fetch(`${baseURL}/Post`, {

                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        Accept: "application/json"
                    },
                    body: JSON.stringify(dto)

                });
                if (response.ok) {
                    TriggerResultMessage("Operation Successful");

                    window.location.href = '/Customer/Index';
                } else {
                    TriggerResultMessage("Operation Failed");
                }

            }

        } else {
            window.location.href = '/Products/Index';
        }

    } catch (e) {
        console.error(e);
    }


}

const DeleteProduct = id => {

    orderDetail = orderDetail.filter(x => x.Id != id);

    localStorage.setItem('orderDetail', JSON.stringify(orderDetail));

    ShowProducts();
}

const RefreshForm = () => {
    orderCode.classList.remove("is-invalid", "is-valid");
    shipName.classList.remove("is-invalid", "is-valid");
    shipAddress.classList.remove("is-invalid", "is-valid");
    shipCity.classList.remove("is-invalid", "is-valid");
    shipCountry.classList.remove("is-invalid", "is-valid");
    shipTel.classList.remove("is-invalid", "is-valid");

    orderCode.value = "";
    shipName.value = "";
    shipAddress.value = "";
    shipCity.value = "";
    shipCountry.value = "";
    shipTel.value = "";

    orderCodeValidationMessage.innerText = "";
    shipNameValidationMessage.innerText = "";
    shipAddressValidationMessage.innerText = "";
    shipCityValidationMessage.innerText = "";
    shipCountryValidationMessage.innerText = "";
    shipTelValidationMessage.innerText = "";
}

const ValidateFormDate = () => {
    let isValidDate = true;

    if (orderCode.value === "") {

        orderCodeValidationMessage.innerText = "OrderCode is requaired";
        orderCode.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        orderCode.classList.add("is-valid");
    }

    if (shipName.value === "") {

        shipNameValidationMessage.innerText = "ShipName is requaired";
        shipName.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        shipName.classList.add("is-valid");
    }

    if (shipAddress.value === "") {

        shipAddressValidationMessage.innerText = "ShipAddress is requaired";
        shipAddress.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        shipAddress.classList.add("is-valid");
    }

    if (shipCity.value === "") {

        shipCityValidationMessage.innerText = "ShipCity is requaired";
        shipCity.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        shipCity.classList.add("is-valid");
    }

    if (shipCountry.value === "") {

        shipCountryValidationMessage.innerText = "ShipCountry is requaired";
        shipCountry.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        shipCountry.classList.add("is-valid");
    }

    if (shipTel.value === "") {

        shipTelValidationMessage.innerText = "ShipTel is requaired";
        shipTel.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        shipTel.classList.add("is-valid");
    }
    return isValidDate;
}

const TriggerResultMessage = message => {
    resultMessage.innerText = message;
    resultMessage.style.opacity = "1";
    setTimeout(function () {
        resultMessage.style.opacity = "0";
    }, 3000)
}

//Event Listeners
btnAdd.addEventListener("click", Add);
btnRefresh.addEventListener("click", RefreshForm);

window.onload = ShowProducts;

