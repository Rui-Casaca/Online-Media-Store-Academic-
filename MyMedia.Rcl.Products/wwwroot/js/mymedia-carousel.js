window.myMediaCarousel = {
    scrollBy: (el, delta) => {
        if (!el) return;
        el.scrollBy({ left: delta, behavior: "smooth" });
    },

    enableDrag: (el) => {
        if (!el || el.__mmDragEnabled) return;
        el.__mmDragEnabled = true;

        let isDown = false;
        let dragging = false;

        let startX = 0;
        let startScrollLeft = 0;
        let pointerId = null;
        let threshold = 12;

        const isInteractive = (target) =>
            !!target.closest("button,a,input,textarea,select,label");

        const ignoreStart = (target) =>
            !!target.closest("input,textarea,select,option,label");

        const computeThreshold = (e, target) => {
            // Em botões/cards: exige mais movimento pra virar drag (evita matar clique)
            if (e.pointerType === "touch") return isInteractive(target) ? 10 : 6;
            return isInteractive(target) ? 18 : 12; // mouse
        };

        const onPointerDown = (e) => {
            if (ignoreStart(e.target)) return;
            if (e.button !== undefined && e.button !== 0) return;

            isDown = true;
            dragging = false;

            pointerId = e.pointerId;
            startX = e.clientX;
            startScrollLeft = el.scrollLeft;
            threshold = computeThreshold(e, e.target);
        };

        const onPointerMove = (e) => {
            if (!isDown) return;

            const dx = e.clientX - startX;

            // Só entra em modo drag depois de passar o threshold
            if (!dragging) {
                if (Math.abs(dx) < threshold) return;

                dragging = true;
                try { el.setPointerCapture?.(pointerId); } catch { }
                el.classList.add("mm-dragging");
            }

            // Só previne default quando está realmente a arrastar
            e.preventDefault();
            el.scrollLeft = startScrollLeft - dx;
        };

        const end = () => {
            if (!isDown) return;

            isDown = false;

            if (dragging) {
                dragging = false;

                try { el.releasePointerCapture?.(pointerId); } catch { }
                el.classList.remove("mm-dragging");

                // Bloqueia só o click gerado ao terminar um drag (1 vez)
                const stopClickOnce = (ev) => {
                    ev.preventDefault();
                    ev.stopPropagation();
                    el.removeEventListener("click", stopClickOnce, true);
                };
                el.addEventListener("click", stopClickOnce, true);
            }

            pointerId = null;
        };

        el.addEventListener("pointerdown", onPointerDown);
        el.addEventListener("pointermove", onPointerMove, { passive: false });
        el.addEventListener("pointerup", end);
        el.addEventListener("pointercancel", end);
        el.addEventListener("pointerleave", end);
    }
};
