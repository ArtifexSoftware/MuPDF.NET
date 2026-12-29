/* Keep the left nav from jumping or sliding when a page is selected. */
(function () {
  var KEY = "mupdfnet-docs-sidebar-scroll";
  var restoring = false;

  function sidebar() {
    return document.querySelector(".sidebar-scroll");
  }

  function savedTop() {
    try {
      var saved = sessionStorage.getItem(KEY);
      if (saved === null) return null;
      var top = parseInt(saved, 10);
      return isNaN(top) ? null : top;
    } catch (e) {
      return null;
    }
  }

  function save() {
    if (restoring) return;
    var el = sidebar();
    if (!el) return;
    try {
      sessionStorage.setItem(KEY, String(el.scrollTop));
    } catch (e) {}
  }

  function apply(el, top) {
    el.style.scrollBehavior = "auto";
    if (typeof el.scrollTo === "function") {
      el.scrollTo({ top: top, behavior: "instant" });
    } else {
      el.scrollTop = top;
    }
  }

  function restore() {
    if (restoring) return;
    var el = sidebar();
    if (!el) return;
    var target = savedTop();
    if (target === null) return;

    restoring = true;
    apply(el, target);

    function stop() {
      restoring = false;
      el.removeEventListener("wheel", stop);
      el.removeEventListener("pointerdown", stop);
      el.removeEventListener("touchstart", stop);
    }
    el.addEventListener("wheel", stop, { passive: true, once: true });
    el.addEventListener("pointerdown", stop, { passive: true, once: true });
    el.addEventListener("touchstart", stop, { passive: true, once: true });

    var frames = 0;
    (function hold() {
      if (!restoring) return;
      if (el.scrollTop !== target) {
        apply(el, target);
      }
      frames += 1;
      if (frames < 90) {
        requestAnimationFrame(hold);
      } else {
        restoring = false;
      }
    })();
  }

  function start() {
    var el = sidebar();
    if (el) {
      el.style.scrollBehavior = "auto";
      el.addEventListener("scroll", save, { passive: true });
      el.addEventListener("click", function (e) {
        var link = e.target.closest && e.target.closest('a[href="#"]');
        if (link) {
          e.preventDefault();
        }
      });
    }
    restore();
  }

  window.addEventListener("pageshow", restore);
  window.addEventListener("pagehide", save);
  window.addEventListener("beforeunload", save);

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", start);
  } else {
    start();
  }
})();
