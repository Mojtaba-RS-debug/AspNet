//Form
const form = document.getElementById("form");

//Buttons
const btnAdd = document.getElementById("btnAdd");
const btnEdit = document.getElementById("btnEdit");
const btnRefresh = document.getElementById("btnRefresh");
const btnDelete = document.getElementById("btnDelete");
const btnDeleteConfirm = document.getElementById("btnDeleteConfirm");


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
const chkselectAll = document.getElementById("selectAll");
const tbody = document.querySelector("tbody");
const productEditTable = document.getElementById("productEditTable");

//DeleteConfirmModal
const deleteConfirmModal = document.getElementById("deleteConfirmModal");
const deleteConfirmModalBody = document.getElementById("deleteConfirmModalBody");
const inDeleteConfirmModalId = document.getElementById("inDeleteConfirmModalId");





//Functionalties
let selectRowList = [];
let selectCount = 0;
let isEdited = localStorage.getItem('isEdited');

//Base URL from fetch request
const baseURL = "https://localhost:7126/Order";

//GetCustomerId
let customerId = localStorage.getItem('customerId');


const FetchData = async() => {

    try {

        const response = await fetch(`${baseURL}/GetAll/${customerId}`);

        const dto = await response.json();

        ShowDate(dto);
    } catch (e) {
        console.error(e);
    }

}

const ShowDate = async (dto) =>{

    console.log("Start Loading");

    chkselectAll.checked = false;

    DeSelectAll();

    tbody.innerHTML = "";

    let html = "";

    dto.forEach(function (order) {

        html += `<tr id="${order.id}">

                  <!-- Checkbox to select the row -->
                  <td>
                    <input id="selectRow"
                           class="form-check-input"
                           type="checkbox"
                           name="${order.id}"
                           onClick="SelectRow(this);">
                  </td>

                  <!-- Display OrderCode -->
                  <td class="octd">${order.orderCode}</td>

                  <!-- Display OrderDate -->
                  <td class="odtd">${order.orderDate}</td>

                  <!-- Display ShipName -->
                  <td class="sntd">${order.shipName}</td>

                  <!-- Display ShipAddress -->
                  <td class="satd">${order.shipAddress}</td>

                  <!-- Display ShipCity -->
                  <td class="scitd">${order.shipCity}</td>

                  <!-- Display ShipCountry -->
                  <td class="scotd">${order.shipCountry}</td>

                  <!-- Display ShipTel -->
                  <td class="sttd">${order.shipTel}</td>

                  <td>
                  <input id=btnConfirmDelete class="btn btn-outline-danger btn-sm" type="button" value="Delete" data-bs-toggle="modal" data-bs-target="#deleteConfirmModal"> 
                  </td>
                  </tr>`;

            html += `
                  <tr class="detail-header" >
                      <th></th>
                      <th>ProductName</th>
                      <th>UnitPrice</th>
                      <th>Quantity</th>
                      <th>Discount</th>
                  </tr>`;

        order.orderDetaillist.forEach(function (detail) {
            html += `
                    <tr class="detail-row" style="font-size: 0.85em;">
                        <td></td> <!-- ستون خالی -->
                        <td>${detail.title}</td>
                        <td>${detail.unitPrice}</td>
                        <td>${detail.quantity}</td>
                        <td>${detail.discount}</td>
                    </tr>`;

        });

        html += `<!--TotalPrice-->
                 <div>
                     <h4> TotalPrice: 
                         <h3>
                             <div id="TotalPrice-${order.id}"></div>
                         </h3>
                     </h4>
                 </div>`;

        html += `
                  <tr class="separator-row">
                        <td colspan="9"></td>
                  </tr>`;

        selectCount += 1;



    });
    tbody.innerHTML = html;



    for (const order of dto) {

        let postPriceList = order.orderDetaillist.map(d => ({
            UnitPrice: d.unitPrice,
            Quantity: d.quantity,
            Discount: d.discount
        }));

        const response = await fetch(`${baseURL}/GetTotalPrice`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                OrderDetailViewModel: postPriceList
            })
        });

        const data = await response.json();

        const el = document.getElementById(`TotalPrice-${order.id}`);
        if (el) {
            el.innerText = data.total;
        }
    }
    

    if (isEdited == "true") {
        ShowProductEdit();
    }
}

const Add= async(e) => {

    window.location.href = '/Products/Index';
}

const Edit = async () => {
    try {

        let isValidData = ValidateFormDate();

        if (isValidData) {

            const customerId = localStorage.getItem('customerId');
            let orderDetail = JSON.parse(localStorage.getItem('orderDetail'));

            if (isEdited == "true") {

                let detail = orderDetail.map(item => {
                    return {
                        ProductId: item.Id,
                        UnitPrice: item.UnitPrice,
                        Quantity: item.Quantity,
                        Discount: item.Discount
                    };
                });

                let dto = {
                    Id: id.value,
                    CustomerId: customerId,
                    OrderCode: orderCode.value,
                    ShipName: shipName.value,
                    ShipAddress: shipAddress.value,
                    ShipCity: shipCity.value,
                    ShipCountry: shipCountry.value,
                    ShipTel: shipTel.value,

                    OrderDetaillist: detail

                }

                const response = await fetch(`${baseURL}/Put/${id.value}`, {

                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        Accept: "application/json"
                    },
                    body: JSON.stringify(dto)

                });

                if (response.ok) {
                    isEdited = false;
                    localStorage.setItem('isEdited', isEdited);
                    TriggerResultMessage("Operation Successful");
                    FetchData();
                } else {
                    TriggerResultMessage("Operation Failed");
                }

            }

        }

    } catch (e) {
        console.log(e);
    }

}



    const DeleteSelected = async () => {
    
    for (const deleteSelectRow of selectRowList) {
        try {
            const response = await fetch(`${baseURL}/Delete/${deleteSelectRow}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    Accept: "application/json"
                },
                body: JSON.stringify({ Id: deleteSelectRow })
            });

            if (response.ok) {
                TriggerResultMessage("Operation Successful");
                await FetchData(); 
            } else {
                TriggerResultMessage("Operation Failed");
            }
        } catch (e) {
            console.error(e);
            TriggerResultMessage("Operation Failed");
        }
    }

};

const Delete = async() => {
    try {

        let id = inDeleteConfirmModalId.value;

        const response = await fetch(`${baseURL}/Delete/${id}`, {

            method: "POST",
            headers: {
                "Content-Type": "application/json",
                Accept: "application/json"
            },
            body: JSON.stringify({ Id: id })

        });

        if (response.ok) {
            TriggerResultMessage("Operation Successful");
            FetchData();
        } else {
            TriggerResultMessage("Operation Failed");
        }

    } catch (e) {
        console.log(e);
    }

        
}

const ConfirmDelete = event => {

    let ClickButtom = event.relatedTarget;

    if (ClickButtom.id == "btnConfirmDelete") {
        let id = ClickButtom.parentNode.parentNode.id;
        inDeleteConfirmModalId.value = id;
        PassDetailToDelete(id);
        btnDeleteConfirm.addEventListener("click", Delete);
    }
    else {
       
        if (selectRowList.length == 1) {
            PassDetailToDelete(selectRowList[0]);
            
        } else {
            deleteConfirmModalBody.innerHTML = `Your are deleting <strong>${selectRowList.length} records</strong> , Are you sure ? `;
        }
        btnDeleteConfirm.addEventListener("click", DeleteSelected);
    }
    
}

const PassDetailToDelete = id => {
    const row = document.querySelector(`tr[id="${id}"]`);

    let orderCode = row.querySelector(`td.octd`).innerText;
    let shipName = row.querySelector(`td.sntd`).innerText;
    let shipAddress = row.querySelector(`td.satd`).innerText;
    let shipCity = row.querySelector(`td.scitd`).innerText;
    let shipCountry = row.querySelector(`td.scotd`).innerText;
    let shipTel = row.querySelector(`td.sttd`).innerText;

    deleteConfirmModalBody.innerHTML = `You are deleting :<br><strong>OrderCode : ${orderCode}<br>ShipName : ${shipName}<br>ShipAddress : ${shipAddress}<br>ShipCity : ${shipCity}<br>ShipCountry : ${shipCountry}<br>ShipTel : ${shipTel}</strong><br>Are you sure ?`;
}


const ProductEdit = () => {
    isEdited = true;
    localStorage.setItem('isEdited', isEdited);
    localStorage.setItem('selectRowList', JSON.stringify(selectRowList));
    window.location.href = '/Products/Index';
}

const ShowProductEdit = () => {

    try {
        let html = "";

        productEditTable.innerHTML = html;

        html += `<thead  class="table-dark">
                          <tr>
                              <th>
                                  Title
                              </th>
                              <th>
                                  UnitPrice
                              </th>
                              <th>
                                  Quantity
                              </th>
                              <th>
                                  Discount
                              </th>
                          
                          </tr>
                    </thead>
                    <tbody>`;
        productEditTable.innerHTML += html;


        let orderDetail = JSON.parse(localStorage.getItem('orderDetail'));

            html = "";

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
                                
                            </tr>`;
            });

        html += `</tbody><button class="edit-btn"  onclick="ProductEdit()">
                         EditProduct
                 </button>`;

        productEditTable.innerHTML += html;


        RefreshForm();
        selectRowList =JSON.parse(localStorage.getItem('selectRowList'));
  
        const row = document.querySelector(`tr[id="${selectRowList[0]}"]`);

        id.value = selectRowList[0];
        orderCode.value = row.querySelector(`td.octd`).innerText;
        shipName.value = row.querySelector(`td.sntd`).innerText;
        shipAddress.value = row.querySelector(`td.satd`).innerText;
        shipCity.value = row.querySelector(`td.scitd`).innerText;
        shipCountry.value = row.querySelector(`td.scotd`).innerText;
        shipTel.value = row.querySelector(`td.sttd`).innerText;

        btnEdit.disabled = false;
        btnAdd.disabled = true;

        document.querySelectorAll("#selectRow").forEach((checkBox) => {
            if (checkBox.name == selectRowList[0]) {
                checkBox.checked = true;
            }
        });

    } catch (e) {
        console.log(e);
    }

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
    if (chkselectAll.checked) {
        btnAdd.disabled = true;
        btnEdit.disabled = true;
        btnDelete.disabled = false;
        let html = "";
        productEditTable.innerHTML = html;
        RefreshForm();

    } else {
        btnAdd.disabled = false;
        btnEdit.disabled = true;
        btnDelete.disabled = true;
        let html = "";
        productEditTable.innerHTML = html;
        RefreshForm();
    }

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

        orderCodeValidationMessage.innerText = "FirstName is requaired";
        orderCode.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        orderCode.classList.add("is-valid");
    }

    if (shipName.value === "") {

        shipNameValidationMessage.innerText = "LastName is requaired";
        shipName.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        shipName.classList.add("is-valid");
    }

    if (shipAddress.value === "") {

        shipAddressValidationMessage.innerText = "NationalCode is requaired";
        shipAddress.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        shipAddress.classList.add("is-valid");
    }
    if (shipCity.value === "") {

        shipCityValidationMessage.innerText = "Address is requaired";
        shipCity.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        shipCity.classList.add("is-valid");
    }
    if (shipCountry.value === "") {

        shipCountryValidationMessage.innerText = "City is requaired";
        shipCountry.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        shipCountry.classList.add("is-valid");
    }
    if (shipTel.value === "") {

        shipTelValidationMessage.innerText = "Country is requaired";
        shipTel.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        shipTel.classList.add("is-valid");
    }
    return isValidDate;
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

    if (selectRowList.length >= 1) {
        btnAdd.disabled = true;
        btnDelete.disabled = false;
    } else {
        btnAdd.disabled = false;
        btnDelete.disabled = true;
    }
    if (selectRowList.length == 1) {
        btnEdit.disabled = true;
        RefreshForm();
        const row = document.querySelector(`tr[id="${selectRowList[0]}"]`);

        id.value = selectRowList[0];
        orderCode.value = row.querySelector(`td.octd`).innerText;
        shipName.value = row.querySelector(`td.sntd`).innerText;
        shipAddress.value = row.querySelector(`td.satd`).innerText;
        shipCity.value = row.querySelector(`td.scitd`).innerText;
        shipCountry.value = row.querySelector(`td.scotd`).innerText;
        shipTel.value = row.querySelector(`td.sttd`).innerText;

        try {

            let html = "";

            productEditTable.innerHTML = html;

            html += `<thead  class="table-dark">
                          <tr>
                              <th>
                                  Title
                              </th>
                              <th>
                                  UnitPrice
                              </th>
                              <th>
                                  Quantity
                              </th>
                              <th>
                                  Discount
                              </th>
                          
                          </tr>
                    </thead>`;

            html += `<button class="edit-btn"  onclick="ProductEdit()">
                         EditProduct
                    </button>`;

            productEditTable.innerHTML = html; 

        } catch (e) {
            console.log(e);
        }
        
    } else {
        btnEdit.disabled = true;
        productEditTable.innerHTML = "";
        RefreshForm(true);
    }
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
btnRefresh.addEventListener("click", FetchData); 
deleteConfirmModal.addEventListener("show.bs.modal", ConfirmDelete);
btnEdit.addEventListener("click", Edit);
chkselectAll.addEventListener("click", DeSelectAll);

window.onload = FetchData();

if (isEdited == "true") {
    window.onload = ShowProductEdit();
}
