document.addEventListener("DOMContentLoaded", () => {
    const header = document.getElementById("mainHeader");
    const menuBtn = document.getElementById("mobileMenuBtn");
    const mobileNav = document.getElementById("mobileNavigation");

    if (!header) return;

    // Header Background on Scroll
    if (header.classList.contains("home-header")) {
        const updateHeader = () => {
            header.classList.toggle("scrolled", window.scrollY > 50);
        };

        window.addEventListener("scroll", updateHeader, { passive: true });
        updateHeader();
    }

    // Mobile Navigation
    if (!menuBtn || !mobileNav) return;

    const closeMenu = () => {
        mobileNav.classList.remove("open");
        menuBtn.setAttribute("aria-expanded", "false");
    };

    // Toggle Mobile Menu
    menuBtn.addEventListener("click", () => {
        const isOpen = mobileNav.classList.toggle("open");
        menuBtn.setAttribute("aria-expanded", String(isOpen));
    });

    // Close Menu on Link Selection
    mobileNav.querySelectorAll("a").forEach(link => {
        link.addEventListener("click", closeMenu);
    });

    // Close Menu on Outside Click
    document.addEventListener("click", e => {
        if (!header.contains(e.target)) closeMenu();
    });

    // Close Menu on Escape
    document.addEventListener("keydown", e => {
        if (e.key === "Escape") closeMenu();
    });
});