const loginForm = document.getElementById("login-form");
if (loginForm) {
    loginForm.addEventListener("submit", async function (e) {
        e.preventDefault();

        const phoneInput = document.getElementById("phone");
        const passwordInput = document.getElementById("password");
        let phone = phoneInput.value;
        let password = passwordInput.value;

        let response = await fetch("/api/auth/login", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ phone, password })
        });

        if (response.ok) {
            let data = await response.json();
            localStorage.setItem("token", data.token);
            localStorage.setItem("username", data.username);
            window.location.href = "/";
        } else {
            phoneInput.classList.add('is-invalid');
            passwordInput.classList.add('is-invalid');
        }
    });
}

const registerForm = document.getElementById("register-form");
if (registerForm) {
    registerForm.addEventListener("submit", async function (e) {
        e.preventDefault();

        const firstName = document.getElementById("first-name").value.trim();
        const lastName = document.getElementById("last-name").value.trim();
        let phone = document.getElementById("phone").value.trim();
        let password = document.getElementById("password").value.trim();

        let response = await fetch("/api/auth/register", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ firstName, lastName, phone, password })
        });

        if (response.ok) {
            const data = await response.json();
            localStorage.setItem("token", data.token);
            localStorage.setItem("username", data.firstName);
            window.location.href = "/";
        } else {
            alert("Ошибка регистрации: " + await response.text());
        }
    });
}