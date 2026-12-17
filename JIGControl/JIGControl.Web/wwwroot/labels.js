// JIG sticker print page (/stickers/print): label size, margins and columns from the toolbar (saved in this browser).
// Labels are grouped into rows of N columns (multi-column label stock); one row = one printed page,
// page size = N x label width + gaps by label height. QR as large as the label allows, long text shrunk to fit.
(function () {
    const KEY = "jig-label-settings";
    const defaults = { w: 50, h: 25, mt: 2, mr: 2, mb: 2, ml: 2, cols: 1, gap: 2 };
    const fields = ["w", "h", "mt", "mr", "mb", "ml", "cols", "gap"];
    const PRINT_WIDTH = 106; // RING 4012PLM+ print width in mm

    function load() {
        try { return Object.assign({}, defaults, JSON.parse(localStorage.getItem(KEY) || "{}")); }
        catch { return Object.assign({}, defaults); }
    }
    function save(s) {
        try { localStorage.setItem(KEY, JSON.stringify(s)); } catch { /* private mode: just don't remember */ }
    }

    // Put the labels into rows of `cols` (in the original order); the last row may be partly empty.
    function arrange(cols) {
        const sheet = document.querySelector(".label-sheet");
        if (!sheet) return;
        const labels = Array.from(sheet.querySelectorAll(".label"));
        sheet.replaceChildren();
        for (let i = 0; i < labels.length; i += cols) {
            const row = document.createElement("div");
            row.className = "label-row";
            labels.slice(i, i + cols).forEach(l => row.appendChild(l));
            sheet.appendChild(row);
        }
    }

    function apply(s) {
        const cols = Math.min(4, Math.max(1, Math.round(s.cols) || 1));
        const gap = Math.max(0, s.gap || 0);
        const pw = Math.round((cols * s.w + (cols - 1) * gap) * 100) / 100;

        const iw = Math.max(1, s.w - s.ml - s.mr), ih = Math.max(1, s.h - s.mt - s.mb);
        const qr = Math.min(ih, iw * 0.45);                       // square QR: label height, at most 45% of the width
        const fc = Math.max(5, Math.min(14, ih * 0.5));           // control no in pt, scales with the label
        const fn = Math.max(4.5, fc * 0.62);                      // part code / name in pt
        const root = document.documentElement.style;
        root.setProperty("--lw", s.w + "mm"); root.setProperty("--lh", s.h + "mm");
        root.setProperty("--mt", s.mt + "mm"); root.setProperty("--mr", s.mr + "mm");
        root.setProperty("--mb", s.mb + "mm"); root.setProperty("--ml", s.ml + "mm");
        root.setProperty("--qr", qr + "mm"); root.setProperty("--fc", fc + "pt"); root.setProperty("--fn", fn + "pt");
        root.setProperty("--pw", pw + "mm"); root.setProperty("--cg", gap + "mm");

        let page = document.getElementById("label-page-size");
        if (!page) { page = document.createElement("style"); page.id = "label-page-size"; document.head.appendChild(page); }
        page.textContent = "@page { size: " + pw + "mm " + s.h + "mm; margin: 0; }";

        const info = document.getElementById("lbl-page");
        if (info) {
            info.textContent = pw + " × " + s.h + " mm" + (cols > 1 ? " (" + cols + " labels across)" : "")
                + (pw > PRINT_WIDTH ? " — wider than the printer's " + PRINT_WIDTH + " mm!" : "");
        }

        arrange(cols);
        fit();
    }

    // Shrink single-line text (control no, part code) until it fits; data-min is the smallest size in pt.
    function fit() {
        document.querySelectorAll(".label .fit").forEach(el => {
            el.style.fontSize = "";
            let size = parseFloat(getComputedStyle(el).fontSize) * 0.75; // px -> pt
            const min = parseFloat(el.dataset.min || "4");
            while (el.scrollWidth > el.clientWidth + 0.5 && size > min) {
                size = Math.max(min, size - 0.25);
                el.style.fontSize = size + "pt";
            }
        });
    }

    // Printing profiles: named sets of sizes (e.g. "2-column 50x25"), kept in this browser.
    // The current settings remember which profile they came from (s.profile).
    const PKEY = "jig-label-profiles";
    function loadProfiles() {
        try { const p = JSON.parse(localStorage.getItem(PKEY) || "{}"); return p && typeof p === "object" ? p : {}; }
        catch { return {}; }
    }
    function saveProfiles(p) {
        try { localStorage.setItem(PKEY, JSON.stringify(p)); return true; } catch { return false; }
    }
    const pick = src => Object.fromEntries(fields.map(f => [f, src[f] ?? defaults[f]]));
    const same = (a, b) => fields.every(f => Number(a[f]) === Number(b[f]));

    const s = load();
    let profiles = loadProfiles();
    if (s.profile && !profiles[s.profile]) delete s.profile;
    const select = document.getElementById("lbl-profile");
    const delBtn = document.getElementById("lbl-delete");

    function renderProfiles() {
        if (!select) return;
        const names = Object.keys(profiles).sort((a, b) => a.localeCompare(b));
        select.replaceChildren(new Option(names.length ? "(unsaved)" : "(no profiles yet)", ""));
        names.forEach(n => {
            const changed = n === s.profile && !same(s, profiles[n]);
            select.appendChild(new Option(n + (changed ? " (changed)" : ""), n));
        });
        select.value = s.profile || "";
        if (delBtn) delBtn.disabled = !s.profile;
    }

    function showInputs() {
        fields.forEach(f => { const i = document.getElementById("lbl-" + f); if (i) i.value = s[f]; });
    }

    fields.forEach(f => {
        const input = document.getElementById("lbl-" + f);
        if (!input) return;
        const changed = () => {
            const v = parseFloat(input.value);
            if (isNaN(v)) return;
            s[f] = v;
            save(s);
            apply(s);
            renderProfiles();
        };
        input.addEventListener("input", changed);
        input.addEventListener("change", changed);
    });

    select?.addEventListener("change", () => {
        const name = select.value;
        if (name && profiles[name]) Object.assign(s, pick(profiles[name]), { profile: name });
        else delete s.profile;
        save(s);
        showInputs();
        apply(s);
        renderProfiles();
    });

    document.getElementById("lbl-save")?.addEventListener("click", () => {
        let name = (window.prompt("Save these sticker sizes as profile:", s.profile || (s.cols > 1 ? s.cols + "-column " : "") + s.w + " x " + s.h + " mm") || "").trim();
        if (!name) return;
        if (profiles[name] && name !== s.profile && !window.confirm('Replace the profile "' + name + '"?')) return;
        profiles = loadProfiles();
        profiles[name] = pick(s);
        if (!saveProfiles(profiles)) { window.alert("This browser can't save profiles (private window?)."); return; }
        s.profile = name;
        save(s);
        renderProfiles();
    });

    delBtn?.addEventListener("click", () => {
        if (!s.profile || !window.confirm('Delete the profile "' + s.profile + '"?')) return;
        profiles = loadProfiles();
        delete profiles[s.profile];
        saveProfiles(profiles);
        delete s.profile;
        save(s);
        renderProfiles();
    });

    showInputs();
    renderProfiles();
    document.getElementById("lbl-print")?.addEventListener("click", () => { fit(); window.print(); });

    apply(s);
    if (document.fonts && document.fonts.ready) document.fonts.ready.then(fit);
})();
