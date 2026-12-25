document.addEventListener("DOMContentLoaded", () => {
    const cursor = document.getElementById("custom-cursor");
    const cursorImg = document.getElementById("cursor-img");

    if (!cursor || !cursorImg) return;

    document.addEventListener("mousemove", (e) => {
        cursor.style.left = e.clientX + "px";
        cursor.style.top = e.clientY + "px";
        const isInteractive = e.target.closest(".sound-zone, button, a");

        if (isInteractive) {
            if (!cursor.classList.contains("pulse-active")) {
                cursorImg.src = "designDetails/cursor2.ico";
                cursor.classList.add("pulse-active");
            }
        } else {
            if (cursor.classList.contains("pulse-active")) {
                cursorImg.src = "designDetails/cursor.ico";
                cursor.classList.remove("pulse-active");
            }
        }
    });
});