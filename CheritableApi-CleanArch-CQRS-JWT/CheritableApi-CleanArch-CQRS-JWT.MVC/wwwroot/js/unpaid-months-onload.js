document.addEventListener('DOMContentLoaded', function () {
    const MemberId = document.getElementById("MemberId").value;

    fetch("/MonthlyRecord/GetMemberMonthes/" + MemberId)
        .then(response => {
            if (!response.ok) {
                console.log("error");
            }

            return response.json();
        })
        .then(result => {
            const MonthDDL = document.getElementById("Month");
            //MonthDDL.innerHTML = "";

            result.forEach(mon => {
                console.log(mon);

                MonthDDL.innerHTML += `<option value="${mon.id}">${mon.name}</option>`;
            })
        })
})