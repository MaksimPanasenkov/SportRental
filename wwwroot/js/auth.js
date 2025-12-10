function showError(message) {
    const errorContainer = document.getElementById("validation-error");
    errorContainer.textContent = message;
    errorContainer.classList.remove("d-none");
}

function markInvalid(...inputs) {
    inputs.forEach(input => input.classList.add("is-invalid"));
}

async function postJson(url, data) {
    return fetch(url, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data)
    });
}


const loginForm = document.getElementById("login-form");

if (loginForm) {
    loginForm.addEventListener("submit", async (e) => {
        e.preventDefault();

        const phone = document.getElementById("phone").value;
        const password = document.getElementById("password").value;

        const response = await postJson("/api/auth/login", { phone, password });

        if (response.ok) {
            const data = await response.json();
            localStorage.setItem("token", data.token);
            localStorage.setItem("username", data.username);
            return (window.location.href = "/");
        }

        markInvalid(
            document.getElementById("phone"),
            document.getElementById("password")
        );

        const errorText =
            response.status === 401 ? await response.text() : "Не удалось выполнить вход";

        showError(errorText);
    });
}


const registerForm = document.getElementById("register-form");

if (registerForm) {
    registerForm.addEventListener("submit", async (e) => {
        e.preventDefault();

        const firstName = document.getElementById("first-name").value.trim();
        const lastName = document.getElementById("last-name").value.trim();
        const phone = document.getElementById("phone").value;
        const password = document.getElementById("password").value;

        const response = await postJson("/api/auth/register", {
            firstName,
            lastName,
            phone,
            password
        });

        if (response.ok) {
            const data = await response.json();
            localStorage.setItem("token", data.token);
            localStorage.setItem("username", data.username);
            return (window.location.href = "/");
        }

        markInvalid(
            document.getElementById("first-name"),
            document.getElementById("last-name"),
            document.getElementById("phone"),
            document.getElementById("password")
        );

        const errorText =
            response.status === 401 ? await response.text() : "Проверьте введённые данные";

        showError(errorText);
    });
}
