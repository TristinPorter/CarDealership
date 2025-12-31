console.log("Scripts Loaded!");

// Check if stylesheet is loaded
function isStylesheetLoaded(href) {
    return Array.from(document.styleSheets).some(sheet => sheet.href && sheet.href.includes(href));
}

if (isStylesheetLoaded("site.Stock.less")) {
    console.log("Styles are loaded!");
} else {
    console.log("Styles are NOT loaded!");
}

// Animations
const cards = document.querySelectorAll('.Card');

function handleScroll() {
    console.log('Scroll event detected');
    cards.forEach(card => {
        const rect = card.getBoundingClientRect();
        if (rect.top < 0 && rect.bottom > 0) {
            card.classList.add('scrolled');
        } else {
            card.classList.remove('scrolled');
        }
    });
}

window.addEventListener('scroll', handleScroll);

// Filtering logic for multiple brands, including hiding labels when rows are empty
document.addEventListener("DOMContentLoaded", () => {
    const applyFiltersButton = document.getElementById("apply-filters");

    if (applyFiltersButton) {
        applyFiltersButton.addEventListener("click", async function () {
            const make = document.getElementById("make").value;
            const model = document.getElementById("model").value;
            const year = document.getElementById("year").value;
            const minPrice = document.getElementById("min-price").value;
            const maxPrice = document.getElementById("max-price").value;

            const query = new URLSearchParams({
                make: make || "",
                model: model || "",
                year: year || "",
                minPrice: minPrice || "",
                maxPrice: maxPrice || ""
            });

            try {
                const response = await fetch(`/Stock?handler=FilteredCars&${query.toString()}`);
                const filteredCars = await response.json();

                document.querySelectorAll(".cards-wrapper").forEach(wrapper => {
                    const brandTitle = wrapper.previousElementSibling; // Target the <h2> brand label
                    const cardsList = wrapper.querySelector(".cards");

                    // Clear brand's existing listings
                    cardsList.innerHTML = "";

                    // Filter and update cars for each brand section
                    const brandCars = filteredCars.filter(car => car.make === brandTitle.textContent.trim());
                    
                    if (brandCars.length === 0) {
                        // If no cars left in this section, hide the label and wrapper
                        brandTitle.style.display = "none";
                        wrapper.style.display = "none";
                    } else {
                        // Show the label and wrapper if there are cars
                        brandTitle.style.display = "block";
                        wrapper.style.display = "block";

                        brandCars.forEach(car => {
                            const cardItem = document.createElement("li");
                            cardItem.innerHTML = `
                                <a href="/Inventory/${car.model}">
                                    <img src="Assets/CarPhoto/${car.model}.jpg" alt="${car.make} ${car.model}" />
                                    <div class="car-info">
                                        <p>${car.make} ${car.model} (${car.year})</p>
                                        <p>$${car.price}</p>
                                    </div>
                                </a>
                            `;
                            cardsList.appendChild(cardItem);
                        });
                    }
                });
            } catch (error) {
                console.error("Error fetching filtered cars:", error);
            }
        });
    } else {
        console.error("Button with ID 'apply-filters' not found.");
    }
});

// Interactive Eraser Canvas
document.addEventListener("DOMContentLoaded", () => {
    const canvas = document.getElementById('eraserCanvas');
    const ctx = canvas.getContext('2d');
    const targetSection = document.getElementById('targetSection');

    function resizeCanvas() {
        canvas.width = targetSection.offsetWidth;
        canvas.height = targetSection.offsetHeight;
        drawCanvas();
    }

    function drawCanvas() {
        ctx.fillStyle = 'black';
        ctx.fillRect(0, 0, canvas.width, canvas.height);

        ctx.fillStyle = 'white';
        ctx.font = 'bold 36px Arial';
        ctx.textAlign = 'center';
        ctx.textBaseline = 'middle';
        ctx.fillText('Truck Of The Week', canvas.width / 2, canvas.height / 2);
    }

    drawCanvas();

    targetSection.addEventListener('mousemove', (e) => {
        const rect = targetSection.getBoundingClientRect();
        const x = e.clientX - rect.left;
        const y = e.clientY - rect.top;
        const radius = 50;

        ctx.globalCompositeOperation = 'destination-out';
        ctx.beginPath();
        ctx.arc(x, y, radius, 0, Math.PI * 2);
        ctx.fill();
    });

    window.addEventListener('resize', resizeCanvas);
    resizeCanvas();
});

// Random Image Selector
document.addEventListener("DOMContentLoaded", () => {
    const images = [
        '/Assets/CarPhoto/Sierra 1500 Denali.jpg',
        '/Assets/CarPhoto/Canyon AT4.jpg',
        '/Assets/CarPhoto/F-150 Lighting.jpg',
        '/Assets/CarPhoto/Cyberbeast.jpg'
    ];

    const randomIndex = Math.floor(Math.random() * images.length);
    const imgElement = document.getElementById('randomImage');

    imgElement.src = images[randomIndex];
});
