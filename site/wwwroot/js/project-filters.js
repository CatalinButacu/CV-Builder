(() => {
  "use strict";

  const list = document.querySelector("[data-project-list]");
  const filters = list.querySelector(".project-filters");
  const type = filters.querySelector("[data-project-type]");
  const technology = filters.querySelector("[data-project-technology]");
  const reset = filters.querySelector("[data-project-reset]");
  const results = list.querySelector(".project-results");
  const projects = Array.from(list.querySelectorAll("[data-kind]"), (card) => ({
    card,
    kind: card.dataset.kind,
    stack: JSON.parse(card.dataset.stack),
  }));

  const update = () => {
    let count = 0;
    for (const { card, kind, stack } of projects) {
      const matches = (!type.value || kind === type.value)
        && (!technology.value || stack.includes(technology.value));
      card.hidden = !matches;
      count += Number(matches);
    }

    if (count === 0) {
      results.textContent = "No projects match these filters.";
    } else {
      results.textContent = count === 1 ? "1 project" : `${count} projects`;
    }
  };

  filters.addEventListener("change", update);
  reset.addEventListener("click", () => {
    type.value = "";
    technology.value = "";
    update();
  });
  window.addEventListener("pageshow", update);
  filters.hidden = false;
})();
