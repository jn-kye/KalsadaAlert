function formatRelativeTime(isoString) {
    const date = new Date(isoString);
    if (Number.isNaN(date.getTime())) return "";

    const diffSeconds = Math.max(0, Math.floor((Date.now() - date.getTime()) / 1000));
    if (diffSeconds < 60) return "Just now";

    const diffMinutes = Math.floor(diffSeconds / 60);
    if (diffMinutes < 60) return `${diffMinutes}m ago`;

    const diffHours = Math.floor(diffMinutes / 60);
    if (diffHours < 24) return `${diffHours}h ago`;

    const diffDays = Math.floor(diffHours / 24);
    if (diffDays < 7) return `${diffDays}d ago`;

    return date.toLocaleDateString();
}

function hydrateRelativeTimestamps() {
    document.querySelectorAll(".relative-time[data-timestamp]").forEach((el) => {
        const formatted = formatRelativeTime(el.dataset.timestamp);
        if (formatted) {
            el.textContent = formatted;
            el.title = new Date(el.dataset.timestamp).toLocaleString();
        }
    });
}

function setUnreadAlertBadgeCount(count) {
    const badge = document.getElementById("unread-alerts-badge");
    if (!badge) return;

    const safeCount = Math.max(0, Number(count) || 0);
    badge.textContent = String(safeCount);
    badge.classList.toggle("d-none", safeCount === 0);
}

async function refreshUnreadAlertBadge() {
    const badge = document.getElementById("unread-alerts-badge");
    if (!badge) return;

    try {
        const response = await fetch("/Alerts/UnreadCount", {
            headers: { "X-Requested-With": "XMLHttpRequest" }
        });
        if (!response.ok) return;

        const data = await response.json();
        const count = typeof data === "number" ? data : (data.count ?? 0);
        setUnreadAlertBadgeCount(count);
    } catch {
    }
}

function markCardAsReadInDom(formEl) {
    const card = formEl.closest(".notification-item");
    if (!card) return;

    card.dataset.isRead = "true";
    card.classList.remove("bg-light", "border-start", "border-4", "border-danger");
    card.classList.add("bg-white");

    const messageEl = card.querySelector(".notification-message");
    if (messageEl) {
        messageEl.classList.remove("fw-semibold");
    }

    const newBadge = card.querySelector(".unread-indicator");
    if (newBadge) {
        newBadge.remove();
    }

    formEl.remove();
}

async function handleMarkAsReadSubmit(event) {
    const form = event.target.closest(".mark-read-form");
    if (!form) return;

    event.preventDefault();

    const submitBtn = form.querySelector('button[type="submit"]');
    if (submitBtn) submitBtn.disabled = true;

    const formData = new FormData(form);
    const headers = { "X-Requested-With": "XMLHttpRequest" };
    const token = formData.get("__RequestVerificationToken");
    if (token) {
        headers["RequestVerificationToken"] = String(token);
    }

    try {
        const response = await fetch(form.action, {
            method: form.method || "POST",
            body: formData,
            headers
        });

        if (!response.ok) {
            if (submitBtn) submitBtn.disabled = false;
            form.submit();
            return;
        }

        markCardAsReadInDom(form);
        await refreshUnreadAlertBadge();
    } catch {
        if (submitBtn) submitBtn.disabled = false;
        form.submit();
    }
}

document.addEventListener("DOMContentLoaded", () => {
    hydrateRelativeTimestamps();
    refreshUnreadAlertBadge();
    document.addEventListener("submit", handleMarkAsReadSubmit);
});