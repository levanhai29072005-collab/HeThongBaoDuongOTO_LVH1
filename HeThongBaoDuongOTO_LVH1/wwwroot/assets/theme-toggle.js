/**
 * AutoCare - Theme Toggle Controller
 * Hiệu ứng chuyển đổi Light / Night (Sáng / Tối) với animation mượt mà
 */

(function () {
    const THEME_STORAGE_KEY = 'autocare_theme';
    const THEME_LIGHT = 'light';
    const THEME_DARK = 'dark';

    // 1. Kiểm tra trạng thái theme đã lưu từ trước (hoặc mặc định light)
    function layThemeHienTai() {
        const savedTheme = localStorage.getItem(THEME_STORAGE_KEY);
        if (savedTheme === THEME_DARK || savedTheme === THEME_LIGHT) {
            return savedTheme;
        }
        // Kiểm tra cài đặt hệ thống (OS prefers dark)
        if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
            return THEME_DARK;
        }
        return THEME_LIGHT;
    }

    // 2. Áp dụng theme lên document
    function apDungTheme(theme, kichHoatAnimation = false) {
        const html = document.documentElement;

        if (kichHoatAnimation) {
            html.classList.add('theme-transitioning');
            setTimeout(() => {
                html.classList.remove('theme-transitioning');
            }, 450);
        }

        if (theme === THEME_DARK) {
            html.classList.add('dark');
        } else {
            html.classList.remove('dark');
        }

        // Cập nhật tất cả các nút switch trên trang
        const switchButtons = document.querySelectorAll('.theme-switch-btn');
        switchButtons.forEach(btn => {
            if (theme === THEME_DARK) {
                btn.classList.add('is-dark');
                btn.setAttribute('aria-checked', 'true');
                btn.setAttribute('title', 'Chuyển giao diện sáng');
            } else {
                btn.classList.remove('is-dark');
                btn.setAttribute('aria-checked', 'false');
                btn.setAttribute('title', 'Chuyển giao diện tối');
            }

            // Kích hoạt ripple effect
            if (kichHoatAnimation) {
                btn.classList.remove('is-animating');
                void btn.offsetWidth; // Force reflow
                btn.classList.add('is-animating');
                setTimeout(() => btn.classList.remove('is-animating'), 500);
            }

            // Cập nhật tooltip text
            const tooltip = btn.parentElement.querySelector('.theme-switch__tooltip');
            if (tooltip) {
                tooltip.textContent = theme === THEME_DARK ? 'Chuyển giao diện sáng' : 'Chuyển giao diện tối';
            }
        });

        // Bắn Custom Event cho các component khác nếu cần lắng nghe
        window.dispatchEvent(new CustomEvent('themeChanged', {
            detail: { theme: theme, isDark: theme === THEME_DARK }
        }));
    }

    // 3. Hàm chuyển đổi theme khi người dùng bấm
    window.toggleTheme = function () {
        const hienTai = document.documentElement.classList.contains('dark') ? THEME_DARK : THEME_LIGHT;
        const themeMoi = hienTai === THEME_DARK ? THEME_LIGHT : THEME_DARK;
        localStorage.setItem(THEME_STORAGE_KEY, themeMoi);
        apDungTheme(themeMoi, true);
    };

    // 4. Áp dụng ngay lập tức trước khi render để chống chớp trắng màn hình (FOUC)
    const initialTheme = layThemeHienTai();
    if (initialTheme === THEME_DARK) {
        document.documentElement.classList.add('dark');
    }

    // 5. Khởi tạo khi DOM sẵn sàng
    function khoiTaoTheme() {
        apDungTheme(layThemeHienTai(), false);

        // Gắn sự kiện click cho các nút switch có trên trang
        document.querySelectorAll('.theme-switch-btn').forEach(btn => {
            btn.removeEventListener('click', window.toggleTheme);
            btn.addEventListener('click', window.toggleTheme);
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', khoiTaoTheme);
    } else {
        khoiTaoTheme();
    }
})();
