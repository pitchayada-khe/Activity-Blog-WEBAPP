document.addEventListener('DOMContentLoaded', function () {
    var isSuccess = document.getElementById('registerSuccessFlag');
    if (isSuccess && isSuccess.value === "true") {
        document.getElementById('modalRegisterSuccess').style.display = 'block';
    }
});