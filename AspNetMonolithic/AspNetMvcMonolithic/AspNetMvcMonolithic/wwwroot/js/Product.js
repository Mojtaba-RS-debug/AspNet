const goToOrder = document.getElementById("goToOrder");





//Others
const chkselectAll = document.getElementById("selectAll");
const tbody = document.querySelector("tbody");
const resultMessage = document.getElementById("resultMessage");


//Functionalties
let selectRowList = []
let selectCount = 0;

//Base URL from fetch request
const baseURL = "https://localhost:7126/Products";


const FetchData = async() => {

    try {

        const response = await fetch(`${baseURL}/GetAll`);

        const dto = await response.json();

        ShowDate(dto);
    } catch (e) {
        console.error(e);
    }

}

const ShowDate = dto =>{

    console.log("Start Loading");

    chkselectAll.checked = false;

    DeSelectAll();

    tbody.innerHTML = "";

    let html = "";

    dto.forEach(function (product) {

        html += `<tr id="${product.id}">

                  <!-- Checkbox to select the row -->
                  <td>
                    <input id="selectRow"
                           class="form-check-input"
                           type="checkbox"
                           name="${product.id}"
                           onClick="SelectRow(this);">
                  </td>

                  <!-- Display code -->
                  <td class="ctd">${product.code}</td>

                  <!-- Display title -->
                  <td class="ttd">${product.title}</td>

                  <!-- Display unitPrice -->
                  <td class="utd">${product.unitPrice}</td>

                  <!-- Display quantity -->
                  <td class="qtd"><input type="number" 
                   class="form-control qty-box" 
                   value="1" 
                   min="1" 
                   style="width: 70px;"></td>

                  <!-- Display quantity -->
                  <td class="dtd">${product.discount}</td>

                  <!-- Display recordDescription -->
                  <td class="rtd">${product.recordDescription}</td>

                  <td>
                  <input class="btn btn-outline-primary btn-sm" type="button" value="Details" data-bs-toggle="modal" data-bs-target="#detailsModal">
                  <input id=btnConfirmDelete class="btn btn-outline-danger btn-sm" type="button" value="Delete" data-bs-toggle="modal" data-bs-target="#deleteConfirmModal"> 
                  </td>
                    

                </tr>`;

        selectCount += 1;
    });
    tbody.innerHTML = html;
}

const DeSelectAll = () => {
    document.querySelectorAll("#selectRow").forEach((checkBox) => {
        if (chkselectAll.checked) {
            if (!selectRowList.includes(checkBox.name)) {
                checkBox.checked = true;
                selectRowList.push(checkBox.name);
            }
        }
        else {
            checkBox.checked = false;
            selectRowList = [];
        }
    })

}

const SelectRow = checkBox => {

    if (checkBox.checked == true) {
        selectRowList.push(checkBox.name);
    } else {
        selectRowList.splice(selectRowList.indexOf(checkBox.name), 1);
    }

    if (selectRowList.length == selectCount) {
        chkselectAll.checked = true;
    } else {
        chkselectAll.checked = false;
    }
}


const GetProductForOrder = event => {

    let getProductForOrderList = [];

    if (selectRowList.length > 0) {

        selectRowList.forEach(id => {

            const row = document.querySelector(`tr[id="${id}"]`);

            const productItem = {
                Id: id,
                Title: row.querySelector(` td.ttd`).innerText,
                UnitPrice: row.querySelector(` td.utd`).innerText,
                Quantity: row.querySelector('td.qtd input').value,
                Discount: row.querySelector(` td.dtd`).innerText
            };

            getProductForOrderList.push(productItem);
        });

        localStorage.setItem('orderDetail', JSON.stringify(getProductForOrderList));


        const haveProduct = localStorage.getItem('haveProduct');
        
        if (haveProduct == "true") {

            window.location.href = '/Order/ShowOrders';
        } else {
            
            window.location.href = '/Order/Index';
        }

        

    } else {
        TriggerResultMessage("Please select Product");
    }

}

const TriggerResultMessage = message => {
    resultMessage.innerText = message;
    resultMessage.style.opacity = "1"; 
    setTimeout(function () {
        resultMessage.style.opacity = "0";
    },3000)
}

//Event Listeners
btnRefresh.addEventListener("click", FetchData);
chkselectAll.addEventListener("click", DeSelectAll);
goToOrder.addEventListener("click", GetProductForOrder);

window.onload = FetchData();
