const token = localStorage.getItem("token");
const username = localStorage.getItem("username");

const guestElements = document.querySelectorAll(".auth-guest");
const userElements = document.querySelectorAll(".auth-user");
const profileUsername = document.getElementById("profile-username");
const logoutButton = document.getElementById("logout-button");

if (token && username) {
    guestElements.forEach(e => e.classList.add("d-none"));
    userElements.forEach(e => e.classList.remove("d-none"));

    if (profileUsername) {
        profileUsername.textContent = username;
    }

    logoutButton?.addEventListener("click", async function (e) {
        e.preventDefault();
        await fetch("/api/auth/logout", {
            method: "POST",
            credentials: "include"
        });

        localStorage.removeItem("token");
        localStorage.removeItem("username");
        window.location.href = "/";
    });
} else {
    guestElements.forEach(e => e.classList.remove("d-none"));
    userElements.forEach(e => e.classList.add("d-none"));
}