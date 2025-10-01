document.addEventListener('DOMContentLoaded', () => {
    updateCartCount();

    const modal = document.getElementById('detailsModal');

    modal.addEventListener('show.bs.modal', function (event) {
        const button = event.relatedTarget;
        const bikeId = button.getAttribute('data-id');

        fetch(`/Catalog/GetBikeDetails/${bikeId}`)
            .then(response => response.text())
            .then(html => {
                const modalBodyContent = document.getElementById('modalBodyContent');
                modalBodyContent.innerHTML = html;

                initRentalPriceCalculator(modalBodyContent);

                const addToCartBtn = modalBodyContent.querySelector("#addToCartBtn");
                if (addToCartBtn) {
                    addToCartBtn.addEventListener("click", function () {
                        const rentalDate = modalBodyContent.querySelector("#rentalDate").value;
                        const startTime = modalBodyContent.querySelector("#startTime").value;
                        const duration = modalBodyContent.querySelector("#duration").value;

                        let durationHours = 1;
                        if (duration.includes("день")) {
                            durationHours = 24;
                        } else {
                            durationHours = parseInt(duration);
                        }

                        fetch("/Cart/AddToCart", {
                            method: "POST",
                            headers: {
                                "Content-Type": "application/json"
                            },
                            body: JSON.stringify({
                                equipmentId: bikeId,
                                rentalDate: rentalDate,
                                startTime: startTime + ":00",
                                durationHours: durationHours
                            })
                        })
                        .then(response => {
                            if (response.ok) {
                                showSuccessToast();
                                updateCartCount();
                            } else {
                                alert("Ошибка при добавлении.");
                            }
                        })
                        .catch(error => {
                            console.error("Ошибка при запросе:", error);
                            alert("Ошибка при выполнении запроса.");
                        });
                    });
                }
            });
    });
});

function initRentalPriceCalculator(modalContent) {
    const priceElement = modalContent.querySelector("[data-price]");
    const durationSelect = modalContent.querySelector("#duration");
    const totalPriceSpan = modalContent.querySelector("#totalPrice");

    if (!priceElement || !durationSelect || !totalPriceSpan) return;

    const pricePerDay = parseFloat(priceElement.dataset.price);
    const pricePerHour = pricePerDay / 24;

    function calculateTotal() {
        const duration = durationSelect.value;
        let hours = 0;

        if (duration.includes("час")) {
            hours = parseInt(duration);
        } else if (duration.includes("день")) {
            hours = 24;
        }

        const total = Math.round(hours * pricePerHour);
        totalPriceSpan.textContent = `${total} ₽`;
    }

    durationSelect.addEventListener("change", calculateTotal);
    calculateTotal();
}

function updateCartCount() {
    fetch("/Cart/GetCount")
        .then(response => response.json())
        .then(data => {
            const cartCountSpan = document.getElementById("cartCount");
            if (cartCountSpan) {
                cartCountSpan.textContent = data.count;
            }
        });
}

function showSuccessToast() {
    const toastElement = document.getElementById('toastSuccess');
    const toast = new bootstrap.Toast(toastElement);
    toast.show();
}