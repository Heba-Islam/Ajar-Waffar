// Ajar & Wafar — Admin Dashboard JS

const LANG_KEY = 'aw_lang';
const THEME_KEY = 'aw_theme';

// ===== THEME =====
function toggleTheme() {
    const html = document.documentElement;
    const sw = document.getElementById('theme-sw');
    const isDark = html.getAttribute('data-theme') === 'dark';
    const next = isDark ? 'light' : 'dark';

    html.setAttribute('data-theme', next);
    sw.classList.toggle('on', next === 'dark');
    localStorage.setItem(THEME_KEY, next);
}

function initTheme() {
    const saved = localStorage.getItem(THEME_KEY) || 'dark';
    document.documentElement.setAttribute('data-theme', saved);
    const sw = document.getElementById('theme-sw');
    if (sw) sw.classList.toggle('on', saved === 'dark');
}

// ===== LANGUAGE =====
function setLang(lang) {
    localStorage.setItem(LANG_KEY, lang);

    // Update buttons
    document.getElementById('btn-ar')?.classList.toggle('active', lang === 'ar');
    document.getElementById('btn-en')?.classList.toggle('active', lang === 'en');

    // Update dir
    document.documentElement.setAttribute('dir', lang === 'ar' ? 'rtl' : 'ltr');
    document.documentElement.setAttribute('lang', lang);

    // Swap all data-ar / data-en elements
    document.querySelectorAll('[data-ar][data-en]').forEach(el => {
        const translation = el.getAttribute('data-' + lang);

        // التحقق إذا كان العنصر عبارة عن حقل إدخال (input) أو نص طويل (textarea)
        if (el.tagName === 'INPUT' || el.tagName === 'TEXTAREA') {
            el.placeholder = translation; // تحديث الـ placeholder
        } else {
            el.textContent = translation; // تحديث النص العادي
        }
    });
}

function initLang() {
    const saved = localStorage.getItem(LANG_KEY) || 'ar';
    setLang(saved);
}

function logout() {
    fetch('/Admin/Logout', {
        method: 'POST',
        headers: {
            'RequestVerificationToken': document.cookie
                .split('; ')
                .find(row => row.startsWith('XSRF-TOKEN='))
                ?.split('=')[1] ?? ''
        }
    }).then(() => {
        window.location.href = '/Admin/Login';
    });
}


// ===== INIT =====
document.addEventListener('DOMContentLoaded', () => {
    initTheme();
    initLang();
});
