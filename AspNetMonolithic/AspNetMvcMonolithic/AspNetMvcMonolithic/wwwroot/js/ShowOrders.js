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
const seller = document.getElementById("seller");
const buyer = document.getElementById("buyer");

//Validation Messages
const sellerValidationMessage = document.getElementById("sellerValidationMessage");
const buyerValidationMessage = document.getElementById("buyerValidationMessage");

//Others
const resultMessage = document.getElementById("resultMessage");
const chkselectAll = document.getElementById("selectAll");
const tbody = document.querySelector("tbody");
const productEditTable = document.getElementById("productEditTable");
const TotalPrice = document.getElementById("TotalPrice");

//DeleteConfirmModal
const deleteConfirmModal = document.getElementById("deleteConfirmModal");
const deleteConfirmModalBody = document.getElementById("deleteConfirmModalBody");
const inDeleteConfirmModalId = document.getElementById("inDeleteConfirmModalId");





//Functionalties
let selectRowList = [];
let selectCount = 0;
let postPriceList = [];
let html = "";
let haveProduct = localStorage.getItem('haveProduct');

//Base URL from fetch request
const baseURL = "https://localhost:7126/Order";

//GetCustomerId
let customerId = localStorage.getItem('customerId');


const FetchData = async() => {

    try {
        const response = await fetch(`${baseURL}/GetByCustomerId`, {
            method: "POST",
            headers: {
            "Content-Type": "application/json"
        },
            body: JSON.stringify({
                CustomerId: customerId
            })
        });

        const dto = await response.json();

        ShowDate(dto);
    } catch (e) {
        console.error(e);
    }

}

const ShowDate = async (dto) =>{

    console.log("Start Loading");

    chkselectAll.checked = false;

    postPriceList = [];

    DeSelectAll();

    tbody.innerHTML = "";

    html = "";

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

                  <!-- Display Seller -->
                  <td class="std">${order.seller}</td>

                  <!-- Display Buyer -->
                  <td class="btd">${order.buyer}</td>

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

        order.getOrderDetailDtos.forEach(function (detail) {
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

        let postPriceList = order.getOrderDetailDtos.map(d => ({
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

    html = "";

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

    html += `
            
    <button class="edit-btn"  onclick="AddProduct()">
                         AddProduct
                    </button><br>`;

    productEditTable.innerHTML = html; 

    html = "";

    TotalPrice.innerHTML=html
    
    if (haveProduct == "true") {
        ShowProduct();
    }
}

const Add = async (e) => {


    let isValidData = ValidateFormDate();

    if (isValidData) {

        const customerId = localStorage.getItem('customerId');
        const orderDetail = JSON.parse(localStorage.getItem('orderDetail'));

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
            Buyer: buyer.value,

            PostOrderDetailDtos: detail

        }
        console.log(dto);
        const response = await fetch(`${baseURL}/Post`, {

            method: "POST",
            headers: {
                "Content-Type": "application/json",
                Accept: "application/json"
            },
            body: JSON.stringify(dto)

        });
        if (response.ok) {
            haveProduct = false;
            localStorage.setItem('haveProduct', haveProduct);
            TriggerResultMessage("Operation Successful");
            FetchData();

        } else {
            TriggerResultMessage("Operation Failed");
        }

    }

}

const Edit = async () => {
    try {

        let isValidData = ValidateFormDate();

        if (isValidData) {

            const customerId = localStorage.getItem('customerId');
            let orderDetail = JSON.parse(localStorage.getItem('orderDetail'));

            if (haveProduct == "true") {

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
                    Seller: seller.value,
                    Buyer: buyer.value,

                    PutOrderDetailDtos: detail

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
                    haveProduct = false;
                    localStorage.setItem('haveProduct', haveProduct);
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

    let seller = row.querySelector(`td.std`).innerText;
    let buyer = row.querySelector(`td.btd`).innerText;

    deleteConfirmModalBody.innerHTML = `You are deleting :<br><strong>Seller : ${seller}<br>Buyer : ${buyer}</strong><br>Are you sure ?`;
}


const AddProduct = () => {
    haveProduct = true;
    localStorage.setItem('haveProduct', haveProduct);
    localStorage.setItem('selectRowList', JSON.stringify(selectRowList));
    window.location.href = '/Products/Index';
}

const ShowProduct = async () => {

        html = "";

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

                let postprice = { UnitPrice: detail.UnitPrice, Quantity: detail.Quantity, Discount: detail.Discount }
                postPriceList.push(postprice);
            });

    html += `
            <button class="edit-btn"  onclick="AddProduct()">
                         EditProduct
                 </button><br>`;

    productEditTable.innerHTML += html;

    const response = await fetch(`${baseURL}/GetTotalPrice`, {

        method: "POST",
        headers: {
            "Content-Type": "application/json",
            Accept: "application/json"
        },
        body: JSON.stringify({ OrderDetailViewModel: postPriceList })

    });
    const data = await response.json();
    console.log(data.total);
    TotalPrice.innerText = data.total;

    RefreshForm();


    if (selectRowList.length == 1) {

            selectRowList = JSON.parse(localStorage.getItem('selectRowList'));

            const row = document.querySelector(`tr[id="${selectRowList[0]}"]`);

            id.value = selectRowList[0];
            seller.value = row.querySelector(`td.std`).innerText;
            buyer.value = row.querySelector(`td.btd`).innerText;

            btnEdit.disabled = false;
            btnAdd.disabled = true;

            document.querySelectorAll("#selectRow").forEach((checkBox) => {
                if (checkBox.name == selectRowList[0]) {
                    checkBox.checked = true;
                }
            });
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
        html = "";
        productEditTable.innerHTML = html;
        RefreshForm();

    } else {
        btnAdd.disabled = false;
        btnEdit.disabled = true;
        btnDelete.disabled = true;
        html = "";
        productEditTable.innerHTML = html;
        RefreshForm();
    }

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
        html = "";
        productEditTable.innerHTML = html; 
    } else {
        btnAdd.disabled = false;
        btnDelete.disabled = true;
    }
    if (selectRowList.length == 1) {
        btnEdit.disabled = true;
        RefreshForm();
        const row = document.querySelector(`tr[id="${selectRowList[0]}"]`);

        id.value = selectRowList[0];
        seller.value = row.querySelector(`td.std`).innerText;
        buyer.value = row.querySelector(`td.btd`).innerText;

            html = "";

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

        html += `<button class="edit-btn"  onclick="AddProduct()">
                         AddProduct
                    </button>`;

            productEditTable.innerHTML = html; 
        
    }else{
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
console.log(haveProduct);
if (haveProduct == "true") {
    window.onload = FetchData();
    window.onload = ShowProduct();
} else {
    window.onload = FetchData();
}




