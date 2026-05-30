var deleteButton = null;
function showDeleteModal(btn) {
    if (deleteButton != null) return true;

    deleteButton = btn;

    const modal = document.getElementById("deleteModal");
    modal.style.display = "flex"; // make it visible first
    setTimeout(() => modal.classList.add("show"), 10); // trigger fade-in after reflow

    return false; // prevent immediate postback
}

function confirmDelete() {
    deleteButton.click();
    closeModal();
}

function cancelDelete() {
    closeModal();
}

function closeModal() {
    const modal = document.getElementById("deleteModal");
    modal.classList.remove("show"); // start fade-out

    // wait for CSS transition to complete before hiding
    setTimeout(() => {
        modal.style.display = "none";
        deleteButton = null;
    }, 400); // match this to your CSS transition duration
}

// Close modal on click outside
window.onclick = function (event) {
    const modal = document.getElementById("deleteModal");
    if (event.target === modal) {
        deleteButton = null;
        closeModal();
    }
};