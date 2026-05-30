function validateNoSingleSeatGap() {
    const rows = new Set();
    document.querySelectorAll('.seat.paymentCandidate').forEach(seat => {
        rows.add(parseInt(seat.dataset.row));
    });

    for (let row of rows) {
        const allSeats = Array.from(document.querySelectorAll(`.seat[data-row="${row}"]`));
        // Remove only .empty and .takenSeat from validation (but keep them in position for context)
        const filteredSeats = allSeats.sort((a, b) => parseInt(a.dataset.col) - parseInt(b.dataset.col));

        const statusLine = filteredSeats.map(seat => {
            if (seat.classList.contains('empty') || seat.classList.contains('takenSeat')) return 'W'; // wall
            if (seat.classList.contains('paymentCandidate')) return 'S'; // selected
            return 'O'; // open
        });

        for (let i = 0; i < statusLine.length; i++) {
            const current = statusLine[i];
            const prev = statusLine[i - 1];
            const next = statusLine[i + 1];

            // Rule 1: Single open seat between selected seats
            if (current === 'O' && prev === 'S' && next === 'S') return false;

            // Rule 2: Single open seat at edge
            if (i === 0 && current === 'O' && next === 'S') return false;
            if (i === statusLine.length - 1 && current === 'O' && prev === 'S') return false;

            // Rule 3: Single open seat between selected and wall (either side)
            if (current === 'O') {
                if (prev === 'S' && next === 'W') return false;
                if (next === 'S' && prev === 'W') return false;
            }
        }
    }

    return true;
}


function throwValidation() {
    if (validateNoSingleSeatGap())
        return true;
    alert("Please avoid leaving single empty seats. Adjust your selection!");
    return false;
}


document.addEventListener('DOMContentLoaded', function () {
    initReceipt();
    const seats = document.querySelectorAll('.seat:not(.empty):not(.takenSeat)');
    const selectedSeats = [];

    seats.forEach(seat => {
        seat.addEventListener('click', function () {
            const row = parseInt(seat.dataset.row);
            const col = parseInt(seat.dataset.col);
            const type = getSeatType(seat);

            // Toggle the 'paymentCandidate' class
            seat.classList.toggle('paymentCandidate');

            if (seat.classList.contains('paymentCandidate')) {
                selectedSeats.push({ row, col, type, element: seat });
            } else {
                const index = selectedSeats.findIndex(s => s.row === row && s.col === col);
                if (index !== -1) {
                    selectedSeats.splice(index, 1);
                }
            }

            initReceipt();
            updateReceipt(selectedSeats);
        });
    });

    function getSeatType(seat) {
        if (seat.classList.contains("premium-selected")) return "premium";
        if (seat.classList.contains("special-selected")) return "special";
        return "standard";
    }

    function updateReceipt(selectedSeats) {
        const ticketPrice = 58.50;
        const websiteFee = 8.00;
        const premiumAddon = 10.00;

        // Group selected seats by row
        const grouped = {};
        selectedSeats.forEach(seat => {
            if (!grouped[seat.row]) grouped[seat.row] = [];
            grouped[seat.row].push(seat);
        });

        // Sort rows
        const sortedRowKeys = Object.keys(grouped).map(Number).sort((a, b) => a - b);

        let rowsSeatsText = '';
        let premiumCount = 0;

        sortedRowKeys.forEach(row => {
            // Get all seat elements in this row (selected and not selected)
            const fullRow = Array.from(document.querySelectorAll(`.seat[data-row="${row}"]`));
            const visualSeats = fullRow.filter(s => !s.classList.contains('empty'));
            const seatIndexMap = new Map();

            visualSeats.sort((a, b) => parseInt(a.dataset.col) - parseInt(b.dataset.col));
            visualSeats.forEach((seat, index) => {
                seatIndexMap.set(`${row}-${seat.dataset.col}`, index + 1); // index + 1 => Seat number
            });

            const seatsInRow = grouped[row].sort((a, b) => a.col - b.col);

            const seatNumbers = seatsInRow.map(s => {
                if (s.type === "premium") premiumCount++;
                const seatNumber = seatIndexMap.get(`${s.row}-${s.col}`);
                return seatNumber !== undefined ? seatNumber : '?';
            });

            if (seatNumbers.length > 0) {
                rowsSeatsText += `Row ${row}, Seats ${seatNumbers.join(', ')}<br>`;
            }
        });

        const totalSeats = selectedSeats.length;
        const totalTicketPrice = (ticketPrice * totalSeats) + (premiumAddon * premiumCount);
        const tax = totalTicketPrice * 0.17;
        const totalPrice = totalTicketPrice + websiteFee + tax;

        // Update labels
        document.getElementById('ticketCount').innerText = totalSeats + " Tickets";
        document.getElementById('rowsSeatsBlock').innerHTML = rowsSeatsText;
        document.getElementById('singleTicketMultiply').innerText = totalSeats + " x 58.50₪";
        document.getElementById('premiumFeeTicketMultiply').innerText = premiumCount + " x 10.00₪";
        document.getElementById('totalTicketPrice').innerText = totalTicketPrice.toFixed(2) + "₪";
        document.getElementById('calculatedTax').innerText = tax.toFixed(2) + "₪";
        document.getElementById('totalPrice').innerText = totalPrice.toFixed(2) + "₪";
        document.getElementById('totalPriceHiddenField').value = totalPrice;

        // Store just seatIDs in JSON
        const hiddenField = document.getElementById('selectedSeatsAsJson');
        if (hiddenField) {
            const seatIDs = selectedSeats
                .map(s => s.element.dataset.seatid)
                .filter(id => !!id); // filter out undefined/null
            hiddenField.value = JSON.stringify(seatIDs);
        }
    }
});


function initReceipt() {
    document.getElementById('ticketCount').innerText = "0 Tickets";
    document.getElementById('rowsSeatsBlock').innerHTML = "No Selected Seats";
    document.getElementById('singleTicketMultiply').innerText = "0 x 58.50₪";
    document.getElementById('premiumFeeTicketMultiply').innerText = "0 x 10.00₪";
    document.getElementById('totalTicketPrice').innerText = "0₪";
    document.getElementById('calculatedTax').innerText = "0₪";
    document.getElementById('totalPrice').innerText = "0₪";
}


function selectPayment(el) {
    const radios = document.querySelectorAll('input[name="selectedMethod"]');
    radios.forEach(r => r.checked = false); // uncheck all
    el.querySelector('input[type="radio"]').checked = true;

    // store in hidden field
    document.getElementById('hfSelectedMethodID').value = el.dataset.methodid;

    // optional: highlight selected
    document.querySelectorAll('.payment-method').forEach(div => div.classList.remove('selected'));
    el.classList.add('selected');
}