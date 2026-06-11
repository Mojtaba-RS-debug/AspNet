//Form
const form = document.getElementById("form");

//Buttons
const btnAdd = document.getElementById("btnAdd");
const btnEdit = document.getElementById("btnEdit");
const btnRefresh = document.getElementById("btnRefresh");
const btnDelete = document.getElementById("btnDelete");
const btnDeleteConfirm = document.getElementById("btnDeleteConfirm");

const goToProduct = document.getElementById("goToProduct");

//Inputs
const id = document.getElementById("id");
const firstName = document.getElementById("firstName");
const lastName = document.getElementById("lastName");
const nationalCode = document.getElementById("nationalCode");
const address = document.getElementById("address");
const city = document.getElementById("city");
const country = document.getElementById("country");
const phone = document.getElementById("phone");

//Validation Messages
const firstNameValidationMessage = document.getElementById("firstNameValidationMessage");
const lastNameValidationMessage = document.getElementById("lastNameValidationMessage");
const nationalCodeValidationMessage = document.getElementById("nationalCodeValidationMessage");
const addressValidationMessage = document.getElementById("addressValidationMessage");
const cityValidationMessage = document.getElementById("cityValidationMessage");
const countryValidationMessage = document.getElementById("countryValidationMessage");
const phoneValidationMessage = document.getElementById("phoneValidationMessage");

//Others
const resultMessage = document.getElementById("resultMessage");
const chkselectAll = document.getElementById("selectAll");
const tbody = document.querySelector("tbody");

//DeleteConfirmModal
const deleteConfirmModal = document.getElementById("deleteConfirmModal");
const deleteConfirmModalBody = document.getElementById("deleteConfirmModalBody");
const inDeleteConfirmModalId = document.getElementById("inDeleteConfirmModalId");





//Functionalties
let selectRowList = [];
let selectCount = 0;
let isEdited = false;
orderDetail = []
localStorage.setItem('isEdited', isEdited);
localStorage.setItem('orderDetail', orderDetail);

//Base URL from fetch request
const baseURL = "https://localhost:7126/Customer";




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

    dto.forEach(function (customer) {

        html += `<tr id="${customer.id}">

                  <!-- Checkbox to select the row -->
                  <td>
                    <input id="selectRow"
                           class="form-check-input"
                           type="checkbox"
                           name="${customer.id}"
                           onClick="SelectRow(this);">
                  </td>

                  <!-- Display firstName -->
                  <td class="ftd">${customer.firstName}</td>

                  <!-- Display lastName -->
                  <td class="ltd">${customer.lastName}</td>

                  <!-- Display nationalCode -->
                  <td class="ntd">${customer.nationalCode}</td>

                  <!-- Display address -->
                  <td class="atd">${customer.address}</td>

                  <!-- Display city -->
                  <td class="citd">${customer.city}</td>

                  <!-- Display country -->
                  <td class="cotd">${customer.country}</td>

                  <!-- Display phone -->
                  <td class="ptd">${customer.phone}</td>

                  <td>
                  <input id=showOrders class="btn btn-outline-primary btn-sm" type="button" value="ShowOrders" onclick="GetCustomerId(event)"  >
                  <input id=btnConfirmDelete class="btn btn-outline-danger btn-sm" type="button" value="Delete" data-bs-toggle="modal" data-bs-target="#deleteConfirmModal"> 
                  </td>
                    

                </tr>`;

        selectCount += 1;
    });
    tbody.innerHTML = html;
}

const Add= async(e) => {

    try {

        e.preventDefault();

        let isValidData = ValidateFormDate();

        if (isValidData) {

        let dto = {
            Id: "",
            FirstName: firstName.value,
            LastName: lastName.value,
            NationalCode: nationalCode.value,
            Address: address.value,
            City: city.value,
            Country: country.value,
            Phone: phone.value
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
                FetchData();
            } else {
                TriggerResultMessage("Operation Failed");
            }

        }

    } catch (e) {
        console.error(e);
    }


}

const Edit = async() =>{
    try {

        let isValidData = ValidateFormDate();

        if (isValidData) {
        let dto = {
            Id: id.value,
            FirstName: firstName.value,
            LastName: lastName.value,
            NationalCode: nationalCode.value,
            Address: address.value,
            City: city.value,
            Country: country.value,
            Phone: phone.value
        };

            const response = await fetch(`${baseURL}/Put/${id.value}`, {

                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    Accept: "application/json"
                },
                body: JSON.stringify(dto)

            });

            if (response.ok) {
                TriggerResultMessage("Operation Successful");
                FetchData();
            } else {
                TriggerResultMessage("Operation Failed");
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

const PassDetailToDelete = id =>{

    let firstName = document.querySelector(`tr[id="${id}"] td[class="ftd"]`).innerText;
    let lastName = document.querySelector(`tr[id="${id}"] td[class="ltd"]`).innerText;
    let nationalCode = document.querySelector(`tr[id="${id}"] td[class="ntd"]`).innerText;
    let address = document.querySelector(`tr[id="${id}"] td[class="atd"]`).innerText;
    let city = document.querySelector(`tr[id="${id}"] td[class="citd"]`).innerText;
    let country = document.querySelector(`tr[id="${id}"] td[class="cotd"]`).innerText;
    let phone = document.querySelector(`tr[id="${id}"] td[class="ptd"]`).innerText;

    deleteConfirmModalBody.innerHTML = `You are deleting :<br><strong>FirstName : ${firstName}<br>LastName : ${lastName}<br>NationalCode : ${nationalCode}<br>Address : ${address}<br>City : ${city}<br>Country : ${country}<br>Phone : ${phone}</strong><br>Are you sure ?`;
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
        RefreshForm();

    } else {
        btnAdd.disabled = false;
        btnEdit.disabled = true;
        btnDelete.disabled = true;
        RefreshForm();
    }

}

const RefreshForm = () => {
    firstName.classList.remove("is-invalid", "is-valid");
    lastName.classList.remove("is-invalid", "is-valid");
    nationalCode.classList.remove("is-invalid", "is-valid");
    address.classList.remove("is-invalid", "is-valid");
    city.classList.remove("is-invalid", "is-valid");
    country.classList.remove("is-invalid", "is-valid");
    phone.classList.remove("is-invalid", "is-valid");

    firstName.value = "";
    lastName.value = "";
    nationalCode.value = "";
    address.value = "";
    city.value = "";
    country.value = "";
    phone.value = "";

    firstNameValidationMessage.innerText = "";
    lastNameValidationMessage.innerText = "";
    nationalCodeValidationMessage.innerText = "";
    addressValidationMessage.innerText = "";
    cityValidationMessage.innerText = "";
    countryValidationMessage.innerText = "";
    phoneValidationMessage.innerText = "";
}

const ValidateFormDate = () => {
    let isValidDate = true;

    if (firstName.value === "") {

        firstNameValidationMessage.innerText = "FirstName is requaired";
        firstName.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        firstName.classList.add("is-valid");
    }

    if (lastName.value === "") {

        lastNameValidationMessage.innerText = "LastName is requaired";
        lastName.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        lastName.classList.add("is-valid");
    }

    if (nationalCode.value === "") {

        nationalCodeValidationMessage.innerText = "NationalCode is requaired";
        nationalCode.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        nationalCode.classList.add("is-valid");
    }
    if (address.value === "") {

        addressValidationMessage.innerText = "Address is requaired";
        address.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        address.classList.add("is-valid");
    }
    if (city.value === "") {

        cityValidationMessage.innerText = "City is requaired";
        city.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        city.classList.add("is-valid");
    }
    if (country.value === "") {

        countryValidationMessage.innerText = "Country is requaired";
        country.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        country.classList.add("is-valid");
    }
    if (phone.value === "") {

        phoneValidationMessage.innerText = "Phone is requaired";
        phone.classList.add("is-invalid");
        isValidDate = false;
    }
    else {
        phone.classList.add("is-valid");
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
        btnEdit.disabled = false;
        RefreshForm();
        const row = document.querySelector(`tr[id="${selectRowList[0]}"]`);

        id.value = selectRowList[0];
        firstName.value = row.querySelector(`td.ftd`).innerText;
        lastName.value = row.querySelector(`td.ltd`).innerText;
        nationalCode.value = row.querySelector(`td.ntd`).innerText;
        address.value = row.querySelector(`td.atd`).innerText;
        city.value = row.querySelector(`td.citd`).innerText;
        country.value = row.querySelector(`td.cotd`).innerText;
        phone.value = row.querySelector(`td.ptd`).innerText;
    } else {
        btnEdit.disabled = true;
        RefreshForm(true);
    }
}

const GetCustomerId = event => {

    let ClickButtom = event.target;

    if (ClickButtom.id == "showOrders") {
        let id = ClickButtom.parentNode.parentNode.id;

        localStorage.setItem('customerId', id);

        window.location.href = '/Order/ShowOrders';

    } else {

        if (selectRowList.length == 1) {

            localStorage.setItem('customerId', selectRowList[0]);

            window.location.href = '/Products/Index';

        } else {
            TriggerResultMessage("Please select just one customer");
        }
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
form.addEventListener("submit", Add);
btnRefresh.addEventListener("click", FetchData);
btnEdit.addEventListener("click", Edit);
deleteConfirmModal.addEventListener("show.bs.modal", ConfirmDelete);
chkselectAll.addEventListener("click", DeSelectAll);
goToProduct.addEventListener("click", GetCustomerId);

window.onload = FetchData();
