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
    card.style.background = "#FFFFFF";
    card.style.setProperty("border-color", "#E5E7EB", "important");

    const messageEl = card.querySelector(".notification-message");
    if (messageEl) {
        messageEl.classList.remove("fw-bold", "fw-semibold");
    }

    const viewBtn = card.querySelector(".notif-view-btn");
    if (viewBtn) {
        viewBtn.classList.remove("ka-btn-red");
        viewBtn.classList.add("ka-btn-quiet", "ka-btn-quiet-red");
    }

    const newBadge = card.querySelector(".unread-indicator");
    if (newBadge) {
        newBadge.remove();
    }

    formEl.remove();

    const unreadLeft = document.querySelectorAll('.notification-item[data-is-read="false"]').length;
    const inboxLabel = document.getElementById("inboxUnreadLabel");
    if (inboxLabel) {
        if (unreadLeft > 0) {
            inboxLabel.textContent = `${unreadLeft} unread`;
            inboxLabel.classList.remove("d-none");
        } else {
            inboxLabel.classList.add("d-none");
        }
    }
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

function parseCompactAlert(message) {
    // Converts "Critical Hazard Verified within 120m: Open Manhole" -> "Open Manhole · 120m away"
    const match = /within\s+(\d+m):\s*(.+)$/i.exec(message || "");
    if (match) {
        return `${match[2]} · ${match[1]} away`;
    }
    return message || "Critical hazard nearby";
}

function showAlertToast(alertData) {
    if (!alertData || !alertData.id) return;

    const storageKey = "kaShownAlertToasts";
    let shown = [];
    try {
        shown = JSON.parse(sessionStorage.getItem(storageKey) || "[]");
    } catch {
        shown = [];
    }

    if (shown.includes(alertData.id)) return;
    shown.push(alertData.id);
    sessionStorage.setItem(storageKey, JSON.stringify(shown.slice(-20)));

    const toast = document.createElement("div");
    toast.className = "ka-alert-toast";
    toast.setAttribute("role", "status");

    const linkWrap = document.createElement("a");
    linkWrap.href = `/Alerts/Open/${encodeURIComponent(alertData.id)}`;
    linkWrap.className = "ka-alert-toast-body";

    const tag = document.createElement("div");
    tag.className = "ka-alert-toast-tag";
    tag.textContent = "Critical Alert!";

    const text = document.createElement("div");
    text.className = "ka-alert-toast-text";
    text.textContent = parseCompactAlert(alertData.message);

    linkWrap.appendChild(tag);
    linkWrap.appendChild(text);

    const closeBtn = document.createElement("button");
    closeBtn.type = "button";
    closeBtn.className = "ka-alert-toast-close";
    closeBtn.setAttribute("aria-label", "Dismiss alert");
    closeBtn.innerHTML = "&times;";

    function dismiss() {
        toast.classList.remove("show");
        setTimeout(() => toast.remove(), 220);
    }

    closeBtn.addEventListener("click", (e) => {
        e.stopPropagation();
        dismiss();
    });

    toast.appendChild(linkWrap);
    toast.appendChild(closeBtn);
    document.body.appendChild(toast);

    requestAnimationFrame(() => toast.classList.add("show"));
    setTimeout(dismiss, 8000);
}

async function checkLatestUnreadToast() {
    if (window.location.pathname.toLowerCase().startsWith("/alerts")) return;
    if (!document.getElementById("unread-alerts-badge")) return;

    try {
        const res = await fetch("/Alerts/LatestUnread", {
            headers: { "X-Requested-With": "XMLHttpRequest" }
        });
        if (!res.ok) return;
        const data = await res.json();
        if (data && data.hasAlert) {
            showAlertToast(data);
        }
    } catch {
    }
}

document.addEventListener("DOMContentLoaded", () => {
    hydrateRelativeTimestamps();
    refreshUnreadAlertBadge();
    checkLatestUnreadToast();
    document.addEventListener("submit", handleMarkAsReadSubmit);
});