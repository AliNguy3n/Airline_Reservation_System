function loginHandle(event) {
    event.preventDefault();
    var loginModal = new bootstrap.Modal(document.getElementById('loginModal'));
    loginModal.show();
}