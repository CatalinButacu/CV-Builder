// Hero carousel: one slide every 15 seconds, dots as tabs.
// It stops while the mouse is over it, while a control in it has keyboard focus,
// while the visitor has paused it, and always when the system asks for reduced motion.
(() => {
  "use strict";

  const root = document.querySelector(".showcase");

  if (!root) {
    return;
  }

  const tabs = Array.from(root.querySelectorAll("[role=tab]"));
  const panels = Array.from(root.querySelectorAll("[role=tabpanel]"));
  const dots = root.querySelector(".dots");
  const pauseButton = root.querySelector(".pause");
  const counter = root.querySelector(".range");
  const interval = Number(root.dataset.interval) || 15000;
  const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");

  if (tabs.length < 2 || tabs.length !== panels.length) {
    return;
  }

  let current = 0;
  let elapsed = 0;
  let lastTick = performance.now();
  let isPausedByVisitor = false;
  let isHovered = false;

  const pad = (value) => String(value).padStart(2, "0");

  const hasKeyboardFocus = () => {
    const active = document.activeElement;
    return root.contains(active) && active.matches(":focus-visible");
  };

  const isRunning = () =>
    !isPausedByVisitor &&
    !isHovered &&
    !reducedMotion.matches &&
    !document.hidden &&
    !hasKeyboardFocus();

  const paint = () => {
    root.style.setProperty(
      "--showcase-progress",
      String(Math.min(elapsed / interval, 1)),
    );
    root.classList.toggle("is-running", isRunning());
  };

  const show = (index, moveFocus) => {
    current = (index + tabs.length) % tabs.length;

    tabs.forEach((tab, position) => {
      const isActive = position === current;
      tab.setAttribute("aria-selected", String(isActive));
      tab.tabIndex = isActive ? 0 : -1;
      panels[position].hidden = false;
      panels[position].inert = !isActive;
      panels[position].classList.toggle("is-active", isActive);
    });

    counter.textContent = pad(current + 1) + " / " + pad(tabs.length);
    elapsed = 0;
    paint();

    if (moveFocus) {
      tabs[current].focus();
    }
  };

  const tick = (now) => {
    const delta = Math.min(now - lastTick, 100);
    lastTick = now;

    if (isRunning()) {
      elapsed += delta;
    }

    if (elapsed >= interval) {
      show(current + 1, false);
    }

    paint();
    requestAnimationFrame(tick);
  };

  const keyTargets = {
    ArrowRight: () => current + 1,
    ArrowLeft: () => current - 1,
    Home: () => 0,
    End: () => tabs.length - 1,
  };

  tabs.forEach((tab, position) => {
    tab.addEventListener("click", () => show(position, false));
  });

  dots.addEventListener("keydown", (event) => {
    const target = keyTargets[event.key];

    if (!target) {
      return;
    }

    event.preventDefault();
    show(target(), true);
  });

  pauseButton.addEventListener("click", () => {
    isPausedByVisitor = !isPausedByVisitor;
    pauseButton.setAttribute("aria-pressed", String(isPausedByVisitor));
    pauseButton.textContent = isPausedByVisitor ? "Play" : "Pause";
    paint();
  });

  root.addEventListener("mouseenter", () => {
    isHovered = true;
  });
  root.addEventListener("mouseleave", () => {
    isHovered = false;
  });

  const syncReducedMotion = () => {
    pauseButton.hidden = reducedMotion.matches;
    paint();
  };

  reducedMotion.addEventListener("change", syncReducedMotion);

  dots.hidden = false;
  root.classList.add("is-live");
  syncReducedMotion();
  show(0, false);
  requestAnimationFrame(tick);
})();
