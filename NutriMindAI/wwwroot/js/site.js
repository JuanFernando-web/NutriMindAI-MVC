// NutriMind AI - interacciones básicas de la interfaz

// Menú lateral rápido (dashboard)
document.addEventListener('click', function (e) {
    const menu = document.querySelector('.side-menu');
    if (!menu) return;
    if (menu.classList.contains('open') && !menu.contains(e.target) && !e.target.closest('.icon-btn')) {
        menu.classList.remove('open');
    }
});

// Pestañas de Mi Perfil (Objetivos / Notificaciones / Seguridad)
document.addEventListener('DOMContentLoaded', function () {
    const tabButtons = document.querySelectorAll('.tab-btn');
    tabButtons.forEach(function (btn) {
        btn.addEventListener('click', function (e) {
            e.preventDefault();
            const target = btn.getAttribute('data-tab');

            document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
            document.querySelectorAll('.tab-panel').forEach(p => p.classList.remove('active'));

            btn.classList.add('active');
            const panel = document.getElementById('tab-' + target);
            if (panel) panel.classList.add('active');
        });
    });
});
