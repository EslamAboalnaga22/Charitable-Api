document.addEventListener('DOMContentLoaded', function () {
    var coverInput = document.getElementById('photo');
    var coverPerview = document.querySelector('.cover-preview')

    if (coverInput && coverPerview) {
        coverInput.addEventListener('change', function () {
            if (this.files && this.files[0]) {

                coverPerview.src = window.URL.createObjectURL(this.files[0])
                coverPerview.classList.remove('d-none')
            }
        })
    }
})