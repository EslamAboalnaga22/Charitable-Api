const searchInput = document.getElementById('searchDropdownInput')
const resultDropdown = document.getElementById('searchResultsDropdown')
let timeout = null;
const tableBody = document.getElementById('tableBody');
const btnReset = document.getElementById('resetBtn');

console.log(searchInput);
console.log(resultDropdown);

searchInput.addEventListener('input', function () {

    const searchValue = this.value;
    console.log(searchValue);

    if (searchValue.length === 0) {
        resultDropdown.classList.add('d-none');
        resultDropdown.innerHTML = ''
        
        return;
    }

    timeout = setTimeout(() => {
        fetch('/MonthlyRecord/GetMemberWithLetters?letters=' + searchValue)
            .then(response => response.json())
            .then(data => {
                resultDropdown.innerHTML = '';
                console.log(data);

                if (data.length > 0) {
                    resultDropdown.classList.remove('d-none');

                    const item = document.createElement('button');

                    data.forEach(name => {
                        item.type = 'button';
                        item.className = 'list-group-item list-group-item-action text-end';
                        item.innerText = name;
                        console.log(item);


                        item.addEventListener('click', function () {
                            console.log(item.textContent);
                            searchInput.value = name;
                            resultDropdown.classList.add('d-none');
                            tableBody.classList.add('d-none');
                            btnReset.classList.remove('d-none');

                            updateTable(name)
                        })
                    })

                    resultDropdown.appendChild(item);

                }
                else {
                    resultDropdown.classList.remove('d-none');

                    resultDropdown.innerHTML = `<div class="list-group-item text-muted text-center">لا توجد نتائج تبدأ بهذا الحرف</div>`;
                }
            })
            .catch(error => console.error('Error fetching data:', error));
    }, 300)
})


// when click in any place in page , remove dropdownlist
document.addEventListener('click', function (e) {
    if (e.target !== searchInput && e.target !== resultDropdown) {
        resultDropdown.classList.add('d-none');
    }
})


// when click reset button , reset all members
btnReset.addEventListener('click', function (e) {
    searchInput.value = '';
    this.classList.add('d-none');
})



// return the member who choosen in dropdown list
function updateTable(name) {
    fetch('/MonthlyRecord/GetMemberAfterFilter?name=' + name)
        .then(response => response.json())
        .then(data => {
            tableBody.innerHTML = '';

            if (data.length === 0) {
                tableBody.innerHTML = `<tr><td colspan="6" class="text-center text-muted">لا توجد بيانات مطابقة</td></tr>`;
                return;
            }

            tableBody.classList.remove('d-none')

            data.forEach(item => {
                const tr = document.createElement('tr');
                tr.className = 'table-success';

                const tdId = document.createElement('td');
                tdId.innerText = item.id; // تأكد من حالة الأحرف (غالباً تبدأ بحرف صغير في JSON)

                const tdMember = document.createElement('td');
                tdMember.innerText = item.member;

                const tdMonth = document.createElement('td');
                tdMonth.innerText = item.month;

                const tdYear = document.createElement('td');
                tdYear.innerText = item.year;

                const tdAmount = document.createElement('td');
                tdAmount.innerText = item.amount;


                const tdActions = document.createElement('td');

                // زر الـ Edit
                const btnEdit = document.createElement('a');
                btnEdit.href = `/MonthlyRecord/Edit/${item.id}`; 
                btnEdit.className = 'btn btn-warning btn-sm me-1'; 
                btnEdit.innerText = 'تعديل';

                // زر الـ Delete
                const btnDelete = document.createElement('a');
                btnDelete.href = `/MonthlyRecord/Delete/${item.id}`;
                btnDelete.className = 'btn btn-danger btn-sm';
                btnDelete.innerText = 'حذف';

                tdActions.appendChild(btnEdit);
                tdActions.appendChild(btnDelete);


                tr.appendChild(tdId);
                tr.appendChild(tdMember);
                tr.appendChild(tdMonth);
                tr.appendChild(tdYear);
                tr.appendChild(tdAmount);
                tr.appendChild(tdActions);

                tableBody.appendChild(tr);
            });
        })
}