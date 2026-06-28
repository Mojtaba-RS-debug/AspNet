//Form
const form = document.getElementById("form");

const btnAdd = document.getElementById("btnAdd");

//Inputs
const id = document.getElementById("id");
const seller = document.getElementById("seller");
const buyer = document.getElementById("buyer");

//Validation Messages
const sellerValidationMessage = document.getElementById("sellerValidationMessage");
const buyerValidationMessage = document.getElementById("buyerValidationMessage");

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
                    Seller: seller.value,
                    ShipAddress: buyer.value,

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
    seller.classList.remove("is-invalid", "is-valid");
    buyer.classList.remove("is-invalid", "is-valid");

    seller.value = "";
    buyer.value = "";

    sellerValidationMessage.innerText = "";
    buyerValidationMessage.innerText = "";
}

const ValidateFormDate = () => {
    let isValidDate = true;

    if (seller.value === "") {

        sellerValidationMessage.innerText = "OrderCode is requaired";
        seller.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        seller.classList.add("is-valid");
    }

    if (buyer.value === "") {

        buyerValidationMessage.innerText = "ShipName is requaired";
        buyer.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        buyer.classList.add("is-valid");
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

