(function () {
  const toggle = document.getElementById('sidebar-toggle');
  const sidebar = document.getElementById('sidebar');
  const search = document.getElementById('search');

  if (toggle && sidebar) {
    toggle.addEventListener('click', () => {
      sidebar.classList.toggle('is-open');
    });

    document.addEventListener('click', (e) => {
      if (!sidebar.contains(e.target) && e.target !== toggle) {
        sidebar.classList.remove('is-open');
      }
    });
  }

  if (search) {
    search.addEventListener('input', () => {
      const query = search.value.trim().toLowerCase();
      document.querySelectorAll('.nav-item').forEach((item) => {
        const link = item.querySelector(':scope > .nav-link, :scope > .nav-group');
        if (!link) return;
        const text = link.textContent?.toLowerCase() ?? '';
        const match = !query || text.includes(query);
        item.classList.toggle('is-hidden', !match && !item.querySelector('.nav-item:not(.is-hidden)'));
        if (query && match) item.classList.remove('is-hidden');
      });
    });
  }

  document.querySelectorAll('pre code').forEach((block) => {
    if (typeof hljs !== 'undefined') {
      hljs.highlightElement(block);
    }
  });
})();
