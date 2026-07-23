document.addEventListener("DOMContentLoaded", function () {
    const themeBtn = document.getElementById("themeToggleBtn");
    const themeIcon = document.getElementById("themeIcon");
    const themeText = document.getElementById("themeText");
    const htmlElement = document.documentElement;

    // دالة لتحديث أيقونة ونش الزر بناءً على الوضع الحالي
    function updateButtonUI(theme) {
        if (theme === "dark") {
            themeIcon.className = "bi bi-sun-fill text-warning";
            themeText.textContent = "الوضع المضيء";
        } else {
            themeIcon.className = "bi bi-moon-stars-fill text-dark";
            themeText.textContent = "الوضع الداكن";
        }
    }

    // ضبط الشكل النهائي للزر عند تحميل الصفحة بناءً على الثيم المطبق
    const currentTheme = htmlElement.getAttribute("data-bs-theme") || "light";
    updateButtonUI(currentTheme);

    // حدث الضغط على الزر
    themeBtn.addEventListener("click", function () {
        const activeTheme = htmlElement.getAttribute("data-bs-theme");
        const newTheme = activeTheme === "dark" ? "light" : "dark";

        // 1. تطبيق الثيم الجديد على الـ HTML
        htmlElement.setAttribute("data-bs-theme", newTheme);

        // 2. حفظ الثيم في الـ localStorage
        localStorage.setItem("appTheme", newTheme);

        // 3. تحديث واجهة الزر
        updateButtonUI(newTheme);
    });
});