// Runs before the page paints, so a saved light theme never flashes dark.
try {
  const theme = localStorage.getItem('sinahm-theme');
  document.documentElement.dataset.theme = theme === 'light' ? 'light' : 'dark';
} catch {
  // Storage may be unavailable; the stylesheet supplies the default theme.
}
