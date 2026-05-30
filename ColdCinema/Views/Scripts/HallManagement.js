let hallCounter = 0;
const maxHalls = 20;
const hallsContainer = document.getElementById("hallsContainer");
const gridStates = new Map(); // key: uuid, value: gridData array
const uuidToDisplayIndex = new Map(); // maps uuid to rolling index (used in rendering)

// Generate unique IDs for internal tracking
function generateUUID() {
    return 'hall-' + Math.random().toString(36).substr(2, 9);
}

function createHallLayout(uuid = generateUUID()) {
    const hallDiv = document.createElement("div");
    hallDiv.className = "hall-layout";
    hallDiv.dataset.uuid = uuid;

    hallsContainer.appendChild(hallDiv);
    gridStates.set(uuid, null); // Will be initialized in initializeHallGrid
    reindexHalls(); // Updates display index and rebinds everything
}

// Remove hall by its rolling index
function removeHall(displayIndex) {
    const hallDivs = Array.from(hallsContainer.children);
    const hallDiv = hallDivs[displayIndex];
    if (hallDiv) {
        const uuid = hallDiv.dataset.uuid;
        gridStates.delete(uuid);
        hallsContainer.removeChild(hallDiv);
        reindexHalls();
    }
}

// Reassign rolling display numbers and rebind all halls
function reindexHalls() {
    uuidToDisplayIndex.clear();
    const hallDivs = Array.from(hallsContainer.children);

    hallDivs.forEach((div, i) => {
        const uuid = div.dataset.uuid;
        uuidToDisplayIndex.set(uuid, i);

        // Reset the content
        div.innerHTML = '';

        // HEADER
        const titleDiv = document.createElement("div");
        titleDiv.className = "hall-title";
        titleDiv.innerHTML = `Hall ${i + 1} <button type='button'>Remove Hall</button>`;
        titleDiv.querySelector("button").addEventListener("click", () => removeHall(i));
        div.appendChild(titleDiv);


        // CONTROLS
        const controlsDiv = document.createElement("div");
        controlsDiv.className = "controls";
        controlsDiv.innerHTML = `
            <div class="controlGroup">
                <button type="button">Add Row</button>
                <button type="button">Remove Row</button>
            </div>
            <div class="controlGroup">
                <button type="button">Add Column</button>
                <button type="button">Remove Column</button>
            </div>
            <div class="controlGroup">
                <button type="button">Select All</button>
                <button type="button">Deselect All</button>
            </div>
        `;
        div.appendChild(controlsDiv);

        // SEAT GRID
        const seatGrid = document.createElement("div");
        seatGrid.id = `seat-grid-${uuid}`;
        seatGrid.classList.add("seat-grid-class");
        div.appendChild(seatGrid);

        // ERROR MESSAGE
        const errorDiv = document.createElement("div");
        errorDiv.id = `error-message-${uuid}`;
        errorDiv.className = "error-msg";
        div.appendChild(errorDiv);

        // HIDDEN FIELD FOR POSTBACK
        const hiddenField = document.createElement("input");
        hiddenField.type = "hidden";
        hiddenField.id = `seatGridHtml-${i}`; // rolling index!
        hiddenField.name = `seatGridHtml-${i}`;
        div.appendChild(hiddenField);

        // Init the hall’s logic
        initializeHallGrid(uuid, i, seatGrid.id, errorDiv.id, hiddenField.id);

    });

    document.getElementById("hallsCount").value = hallDivs.length;
    hallCounter = hallDivs.length;
}

function initializeHallGrid(uuid, displayIndex, gridId, errorId, hiddenFieldId) {
    const minRows = 4, minCols = 5, maxRows = 15, maxCols = 20;
    let gridData = gridStates.get(uuid) || Array.from({ length: minRows }, () => Array(minCols).fill("selected"));
    const seatGrid = document.getElementById(gridId);
    const errorDiv = document.getElementById(errorId);
    const hiddenField = document.getElementById(hiddenFieldId);

    function renderGrid() {
        seatGrid.innerHTML = "";
        gridStates.set(uuid, gridData);

        gridData.forEach((row, rowIndex) => {
            const rowDiv = document.createElement("div");
            rowDiv.className = "seat-row";
            row.forEach((state, colIndex) => {
                const seat = document.createElement("div");
                seat.className = `seat ${state}`;
                seat.dataset.row = rowIndex;
                seat.dataset.col = colIndex;
                seat.addEventListener("click", () => onSeatClick(rowIndex, colIndex));
                rowDiv.appendChild(seat);
            });
            seatGrid.appendChild(rowDiv);
        });

        hiddenField.value = seatGrid.innerHTML;
        validateGrid();
    }

    function onSeatClick(row, col) {
        const states = ["empty", "selected", "premium-selected", "special-selected"];
        const current = gridData[row][col];
        const next = states[(states.indexOf(current) + 1) % states.length];
        gridData[row][col] = next;
        renderGrid();
    }

    function validateGrid() {
        const err = validateEmptySpaces();
        errorDiv.textContent = err;
    }

    function validateEmptySpaces() {
        for (let r = 0; r < gridData.length; r++) {
            for (let c = 0; c < gridData[r].length; c++) {
                if (gridData[r][c] === "empty") {
                    if (
                        (r > 0 && gridData[r - 1][c] === "empty") ||
                        (r < gridData.length - 1 && gridData[r + 1][c] === "empty") ||
                        (c > 0 && gridData[r][c - 1] === "empty") ||
                        (c < gridData[r].length - 1 && gridData[r][c + 1] === "empty")
                    ) {
                        continue;
                    }
                    return "Empty spaces should not be isolated.";
                }
            }
        }

        for (let col = 0; col < gridData[0].length; col++) {
            let selected = [];
            for (let row = 0; row < gridData.length; row++) {
                if (gridData[row][col] !== "empty") selected.push(row);
            }
            if (selected.length) {
                for (let i = selected[0]; i <= selected[selected.length - 1]; i++) {
                    if (!selected.includes(i)) {
                        return `Selected seats in column ${col + 1} should be contiguous.`;
                    }
                }
            }
        }
        return "";
    }

    // Get all buttons inside the controls div regardless of their nesting
    const controlButtons = seatGrid.parentElement.querySelectorAll(".controls button");

    controlButtons[0].addEventListener("click", () => {
        if (gridData.length < maxRows) {
            gridData.push(Array(gridData[0].length).fill("selected"));
            renderGrid();
        }
    });

    controlButtons[1].addEventListener("click", () => {
        if (gridData.length > minRows) {
            gridData.pop();
            renderGrid();
        }
    });

    controlButtons[2].addEventListener("click", () => {
        if (gridData[0].length < maxCols) {
            gridData.forEach(row => row.push("selected"));
            renderGrid();
        }
    });

    controlButtons[3].addEventListener("click", () => {
        if (gridData[0].length > minCols) {
            gridData.forEach(row => row.pop());
            renderGrid();
        }
    });

    controlButtons[4].addEventListener("click", () => {
        gridData.forEach((row, r) => row.forEach((_, c) => gridData[r][c] = "selected"));
        renderGrid();
    });

    controlButtons[5].addEventListener("click", () => {
        gridData.forEach((row, r) => row.forEach((_, c) => gridData[r][c] = "empty"));
        renderGrid();
    });

    renderGrid();
}

// ADD HALL button
document.getElementById("addHallBtn")?.addEventListener("click", () => {
    if (hallsContainer.children.length < maxHalls) {
        createHallLayout();
    } else {
        alert("Maximum hall limit reached.");
    }
});

// EXCLUSIVE HALL button
document.getElementById("addExclusiveHallBtn")?.addEventListener("click", () => {
    if (hallsContainer.children.length === 0) {
        createHallLayout();
    } else {
        alert("Add one hall at a time.");
    }
});
