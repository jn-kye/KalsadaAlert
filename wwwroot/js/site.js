// Enhance all .ka-select elements with smooth custom dropdown menus (no OS select popup or focus glow)
document.addEventListener("DOMContentLoaded", function () {
    const selects = document.querySelectorAll("select.ka-select");
    if (!selects.length) return;

    function closeAll(except) {
        document.querySelectorAll(".ka-dd.open").forEach(dd => {
            if (dd !== except) dd.classList.remove("open");
        });
    }

    selects.forEach(select => {
        const wrap = document.createElement("div");
        wrap.className = "ka-dd";
        if (select.style.width) {
            wrap.style.width = select.style.width;
        }

        const trigger = document.createElement("button");
        trigger.type = "button";
        trigger.className = "ka-dd-trigger";
        trigger.setAttribute("aria-haspopup", "listbox");
        trigger.setAttribute("aria-expanded", "false");

        const labelSpan = document.createElement("span");
        labelSpan.className = "text-truncate";
        const currentOpt = select.options[select.selectedIndex];
        labelSpan.textContent = currentOpt ? currentOpt.text : "";

        const chevron = document.createElement("span");
        chevron.className = "ka-dd-chevron";
        chevron.innerHTML = '<svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="6 9 12 15 18 9"/></svg>';

        trigger.appendChild(labelSpan);
        trigger.appendChild(chevron);

        const menu = document.createElement("div");
        menu.className = "ka-dd-menu";
        menu.setAttribute("role", "listbox");

        Array.from(select.options).forEach((opt, idx) => {
            const item = document.createElement("button");
            item.type = "button";
            item.className = "ka-dd-option" + (idx === select.selectedIndex ? " selected" : "");
            item.textContent = opt.text;
            item.dataset.value = opt.value;

            item.addEventListener("click", () => {
                select.value = opt.value;
                select.dispatchEvent(new Event("change", { bubbles: true }));
                labelSpan.textContent = opt.text;
                menu.querySelectorAll(".ka-dd-option").forEach(o => o.classList.remove("selected"));
                item.classList.add("selected");
                wrap.classList.remove("open");
                trigger.setAttribute("aria-expanded", "false");
            });

            menu.appendChild(item);
        });

        trigger.addEventListener("click", (e) => {
            e.stopPropagation();
            const isOpen = wrap.classList.toggle("open");
            trigger.setAttribute("aria-expanded", isOpen ? "true" : "false");
            if (isOpen) closeAll(wrap);
        });

        select.classList.add("d-none");
        select.parentNode.insertBefore(wrap, select);
        wrap.appendChild(select);
        wrap.appendChild(trigger);
        wrap.appendChild(menu);
    });

    document.addEventListener("click", () => closeAll(null));
    document.addEventListener("keydown", (e) => {
        if (e.key === "Escape") closeAll(null);
    });
});
