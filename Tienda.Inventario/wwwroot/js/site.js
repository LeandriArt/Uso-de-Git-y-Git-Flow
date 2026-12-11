(() => {
 const search = document.getElementById('product-search');
 const filter = document.getElementById('stock-filter');
 if (!search || !filter) return;
 const rows = Array.from(document.querySelectorAll('[data-product-row]'));
 const normalize = value => value.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLocaleLowerCase('es');
 function update() {
  const query = normalize(search.value.trim()); let count = 0;
  rows.forEach(row => {
   const text = row.querySelector('[data-product-name]').textContent + ' ' + row.querySelector('[data-product-description]').textContent;
   const visible = normalize(text).includes(query) && (filter.value === 'all' || filter.value === row.dataset.stock);
   row.hidden = !visible; if (visible) count++;
  });
  document.getElementById('no-results').hidden = count !== 0;
  document.getElementById('result-count').textContent = `${count} de ${rows.length} productos`;
 }
 search.addEventListener('input', update); filter.addEventListener('change', update);
 document.getElementById('clear-filters').addEventListener('click', () => { search.value = ''; filter.value = 'all'; update(); search.focus(); });
})();
