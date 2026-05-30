var ctx = document.getElementById('ratingBarChart');
ctx.width = 600;  // Set the width to 600px
ctx.height = 360; // Set the height to 360px

Chart.defaults.color = '#fff';

var ratingBarChart = new Chart(ctx.getContext('2d'), {
    type: 'bar',
    data: {
        labels: ['1', '2', '3', '4', '5', '6', '7', '8', '9', '10'], // Labels for 1 to 10
        datasets: [{
            label: 'Count',
            data: ratingCounts, // The array from C# representing counts of each rating
            backgroundColor: 'rgba(255, 255, 255, 0.12)',
            borderColor: 'rgba(255, 255, 255, 0.85)',
            borderWidth: 2.5
        }]
    },
    options: {
        scales: {
            x: {
                title: {
                    display: true,
                    text: 'Stars',
                    font: {
                        size: 20,
                        family: 'Arial',
                        weight: 'bold',
                        color: 'rgba(255, 255, 255, 1)'
                    }
                },
                ticks: {
                    font: {
                        size: 18,
                        family: 'Arial',
                        weight: 'bold',
                        color: 'rgba(255, 255, 255, 1)'
                    },
                    callback: function (value) {
                        // Format the label as "number star icon"
                        const starIcon = '★';
                        return `${value + 1} ${starIcon}`; // Return the number and star icon together
                    }
                },

                grid: {
                    drawOnChartArea: false,
                    drawTicks: false
                }
            },
            y: {
                beginAtZero: true,
                title: {
                    display: true,
                    text: 'Amount',
                    font: {
                        size: 20,
                        family: 'Arial',
                        weight: 'bold',
                        color: 'rgba(255, 255, 255, 1)'
                    }
                },
                ticks: {
                    stepSize: 1, // Ensure grid lines are drawn only at integer intervals
                    callback: function (value) {
                        return Number.isInteger(value) ? value : '';
                    },
                    font: {
                        size: 18,
                        family: 'Arial',
                        weight: 'bold',
                        color: 'rgba(255, 255, 255, 1)'
                    }
                },
                grid: {
                    color: 'rgba(255, 255, 255, 0.55)',
                    lineWidth: 0.8,
                    drawOnChartArea: true,
                    drawTicks: false
                }
            }
        },
        plugins: {
            title: {
                display: true,
                text: 'Ratings Destribution By Stars',
                font: {
                    size: 26,
                    family: 'Arial',
                    weight: 'bold',
                    color: 'rgba(255, 255, 255, 1)'
                },
                padding: {
                    top: 10,
                    bottom: 15
                }
            },
            legend: {
                display: false
            }
        },
        responsive: true,
        maintainAspectRatio: false,
    }
});

function passColorsToStatistics(dominantColor) {
    ratingBarChart.data.datasets[0].backgroundColor = adjustOpacity(dominantColor, 0.12);
    ratingBarChart.data.datasets[0].borderColor = adjustOpacity(dominantColor, 0.85);
    ratingBarChart.update();
}




function adjustOpacity(hexColor, opacity) {
    // Remove the '#' from the hex color if it's there
    hexColor = hexColor.replace('#', '');

    // Extract the RGB components from the hex value
    let r = parseInt(hexColor.substring(0, 2), 16);
    let g = parseInt(hexColor.substring(2, 4), 16);
    let b = parseInt(hexColor.substring(4, 6), 16);

    // Return the rgba string with the desired opacity
    return `rgba(${r}, ${g}, ${b}, ${opacity})`;
}


$(document).ready(function () {
    $('#statsGraph').hide();

    // Toggle statistics graph div when openGraph div is clicked
    $('#openGraph').click(function () {
        $('#statsGraph').stop().fadeToggle(400);  // Use fadeToggle to fade in/out
    });
});