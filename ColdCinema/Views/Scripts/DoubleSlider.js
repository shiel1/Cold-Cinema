document.addEventListener("DOMContentLoaded", function () {
    const minSlider = document.getElementById("min-slider");
    const maxSlider = document.getElementById("max-slider");
    const minValueDisplay = document.getElementById("min-value");
    const maxValueDisplay = document.getElementById("max-value");
    const noPreferenceCheckbox = document.getElementById("no-preference");

    // Update the displayed values of the sliders
    function updateSliderValues() {
        minValueDisplay.textContent = `${minSlider.value} minutes`;
        maxValueDisplay.textContent = `${maxSlider.value} minutes`;
    }

    // Ensure that the two sliders don't overlap
    function handleSliderUpdate() {
        if (parseInt(minSlider.value) >= parseInt(maxSlider.value)) {
            // Keep a minimum gap of 10
            minSlider.value = parseInt(maxSlider.value) - 5;
            maxSlider.value = parseInt(minSlider.value) + 5;
        }
        if (parseInt(minSlider.value) == 240) minSlider.value = 230;
        updateSliderValues();
    }

    // Disable or enable the sliders based on the checkbox
    noPreferenceCheckbox.addEventListener("change", function () {
        const isDisabled = noPreferenceCheckbox.checked;
        minSlider.disabled = isDisabled;
        maxSlider.disabled = isDisabled;

        if (isDisabled) {
            minSlider.classList.add("disabled");
            maxSlider.classList.add("disabled");
        } else {
            minSlider.classList.remove("disabled");
            maxSlider.classList.remove("disabled");
        }
    });

    // Event listeners for slider updates
    minSlider.addEventListener("input", handleSliderUpdate);
    maxSlider.addEventListener("input", handleSliderUpdate);

    // Initial setup
    updateSliderValues();
});