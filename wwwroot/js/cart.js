function showRedToast(message) {
    const toastElement = document.getElementById('toastRed');
    const toastMessage = document.getElementById('toastRedMessage');

    toastMessage.textContent = message;

    const toast = new bootstrap.Toast(toastElement);
    toast.show();
}

document.getElementById("checkout-button").addEventListener("click", async function () {
            try {
                const response = await fetch("/Cart/Checkout", {
                    method: "POST",
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? ''
                    }
                });

                if (response.status === 401) {
                    showRedToast("Необходима авторизация!");
                    return;
                }

                if (response.ok) {
                    window.location.href = "/Account/Profile";
                } else {
                    const message = await response.text();
                    showRedToast(message || "Ошибка при оформлении заказа.");
                }
            } catch (err) {
                console.error(err);
                showRedToast("Произошла ошибка при отправке запроса.");
            }
        });