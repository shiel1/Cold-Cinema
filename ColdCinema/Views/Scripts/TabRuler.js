// Function to show the selected tab
function showTab(tabName) {
    const sectionContainer = document.getElementById('SectionsContainer');

    if (tabName === 'movies') {
        sectionContainer.style.transform = 'translateX(0%)';
    } else if (tabName === 'actors') {
        sectionContainer.style.transform = 'translateX(-50%)';
    }

    const buttons = document.querySelectorAll('.tab-button');
    buttons.forEach(button => {
        button.classList.remove('active');
    });

    document.querySelector(`.tab-button[onclick="showTab('${tabName}')"]`).classList.add('active');
}

// Ensure the right section is visible on load
document.addEventListener('DOMContentLoaded', () => {
    showTab('movies');
});