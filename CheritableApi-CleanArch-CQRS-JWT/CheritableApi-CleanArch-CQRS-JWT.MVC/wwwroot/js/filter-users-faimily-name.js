// document.addEventListener("DOMContentLoaded", function () {
//     const familySelect = document.getElementById("familyFilter");
//     const resetBtn = document.getElementById("resetBtn");
//     const tableBody = document.getElementById("usersTableBody");



//     // حدث عند تغيير الاختيار من الـ Dropdown
//     familySelect.addEventListener("change", async function () {
//         const familyId = parseInt(this.value);

//         // إذا أعدنا الاختيار لـ "اختر" (فارغ)
//         if (isNaN(familyId)) {
//             resetBtn.classList.add("d-none");
//             // يمكنك إعادة تحميل الصفحة أو إعادة طلب جميع البيانات
//             window.location.reload();
//             return;
//         }

//         // إظهار زر إعادة البيانات
//         resetBtn.classList.remove("d-none");

//         try {
//             // إظهار مؤشر تحكم مؤقت أثناء جلب البيانات
//             tableBody.innerHTML = '<tr><td colspan="17" class="text-center p-4">جاري تحميل البيانات...</td></tr>';

//             // إرسال طلب Fetch للـ Action
//             const response = await fetch('User/GetUsersAfterFamilyFilter/1/' + familyId);

//             if (!response.ok) {
//                 throw new Error("حدث خطأ أثناء جلب البيانات");
//             }

//             const users = await response.json();
//             renderTableRows(users);

//         } catch (error) {
//             console.error(error);
//             tableBody.innerHTML = '<tr><td colspan="17" class="text-center text-danger p-4">تعذر جلب البيانات</td></tr>';
//         }
//     });

//     // دالة بناء وتحديث صفوف الجدول بناءً على الـ JSON القادم
//     function renderTableRows(users) {
//         const tableBody = document.getElementById("usersTableBody");
//         const imagesPath = "/images/members/"; // ضع المسار الموازي لـ FileSettings.ImgaesPath هنا

//         tableBody.innerHTML = ""; // تفريغ الجدول القديم

//         if (!users || users.length === 0) {
//             tableBody.innerHTML = '<tr><td colspan="17" class="text-center p-4">لا يوجد أعضاء ينتمون لهذه العائلة</td></tr>';
//             return;
//         }

//         users.forEach(item => {
//             const tr = document.createElement("tr");
//             tr.className = "table-success";

//             // 1. البيانات الأساسية والصورة
//             let rowContent = `
//             <td>${item.id}</td>
//             <td>${item.memberName}</td>
//             <td>${item.familyName}</td>
//             <td>
//                 <img src="${imagesPath}/${item.image}" alt="${item.image}" style="max-width:90px">
//             </td>
//         `;

//             // 2. عرض السجلات الشهرية الموجودة (MonthlyRecords)
//             const monthlyRecords = item.monthlyRecords || [];
//             monthlyRecords.forEach(mon => {
//                 rowContent += `<td>${mon.amount}</td>`;
//             });

//             // 3. تكملة باقي الأشهر بـ 0.0 حتى نصل لـ 12 شهر
//             // حساب عدد السجلات الخاصة بالعضو بنفس منطق الكود الخاص بك
//             const recordedCount = monthlyRecords.filter(e => e.member === item.memberName).length;
//             const remainingMonths = 12 - recordedCount;

//             for (let i = 0; i < remainingMonths; i++) {
//                 rowContent += `<td>0.0</td>`;
//             }

//             // 4. أزرار التعديل والحذف
//             rowContent += `
//             <td>
//                 <a href="/User/Edit/${item.id}" class="btn btn-warning">تعديل</a>
//                 <a href="/User/Delete/${item.id}" class="btn btn-danger">حذف</a>
//             </td>
//         `;

//             tr.innerHTML = rowContent;
//             tableBody.appendChild(tr);
//         });
//     }
// });
document.addEventListener("DOMContentLoaded", function () {
    const familySelect = document.getElementById("familyFilter");

    familySelect.addEventListener("change", function () {
        const familyId = this.value;

        // توجيه المستخدم دائماً للصفحة رقم 1
        let targetUrl = '/user/1';

        // إذا قام باختيار عائلة معينة، نضيف الـ ID للرابط
        if (familyId) {
            targetUrl += `/${familyId}`; // النتيجة ستكون مثلاً: /user/1/5
        }

        // التحويل إلى اللينك الجديد
        window.location.href = targetUrl;
    });
});
