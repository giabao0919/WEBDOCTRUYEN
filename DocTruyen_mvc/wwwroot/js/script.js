// Removed Fake Database
// 2. Hàm Tiện Ích Thông Báo (Toast)
function showToast(message, type = 'success') {
    const container = document.getElementById('toast-container');
    if (!container) {
        alert(message);
        return;
    }
    const toast = document.createElement('div');
    const bgColor = type === 'success' ? 'bg-green-500' : 'bg-red-500';
    toast.className = `${bgColor} text-white px-6 py-3 rounded-2xl shadow-2xl flex items-center space-x-3 transform transition-all duration-500 translate-x-full opacity-0 pointer-events-auto fixed top-5 right-5 z-[100]`;
    toast.innerHTML = `<span class="font-bold">${type === 'success' ? '✅' : '❌'}</span><span class="font-medium text-sm">${message}</span>`;
    container.appendChild(toast);
    
    setTimeout(() => toast.classList.remove('translate-x-full', 'opacity-0'), 100);
    setTimeout(() => {
        toast.classList.add('translate-x-full', 'opacity-0');
        setTimeout(() => toast.remove(), 500);
    }, 3000);
}

// 2a. Helper để inject JWT vào fetch requests
function getFetchOptions(options = {}) {
    const token = localStorage.getItem('authToken');
    if (token) {
        options.headers = options.headers || {};
        options.headers['Authorization'] = `Bearer ${token}`;
    }
    return options;
}

// 3. Cookie & Token helpers
function getCookie(name) {
    const value = `; ${document.cookie}`;
    const parts = value.split(`; ${name}=`);
    if (parts.length === 2) return parts.pop().split(';').shift();
    return null;
}

function setAuthCookie(token) {
    if (!token) return;
    document.cookie = `authToken=${token}; path=/; SameSite=Lax; Secure`;
}

function clearAuthCookie() {
    document.cookie = 'authToken=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/; Secure';
}

function parseJwt(token) {
    try {
        const base64Url = token.split('.')[1];
        const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
        const jsonPayload = decodeURIComponent(atob(base64).split('').map(c => '%'+('00' + c.charCodeAt(0).toString(16)).slice(-2)).join(''));
        return JSON.parse(jsonPayload);
    } catch {
        return null;
    }
}

function syncLoginState() {
    const localToken = localStorage.getItem('authToken');
    const cookieToken = getCookie('authToken');

    if (localToken && !cookieToken) {
        setAuthCookie(localToken);
        fetch('/Auth/SetTokenCookie', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ token: localToken })
        }).catch(() => {
            // ignore
        });
    }

    if (!localToken && cookieToken) {
        localStorage.setItem('authToken', cookieToken);
    }
}

// 3. Hàm Đăng xuất
async function doLogout() {
    localStorage.removeItem('authToken');
    localStorage.removeItem('authAcc');
    clearAuthCookie();

    // Tell server to clear cookie if possible
    try {
        await fetch('/Auth/Logout', { method: 'POST' });
    } catch {
        // ignore network errors
    }

    window.location.href = "/Auth/Login";
}

// Alias for compatibility
function logout() {
    doLogout();
}

// Sync token state on every page load
window.addEventListener('DOMContentLoaded', syncLoginState);

// 4. Hàm Hiển thị Lịch sử Đọc
function showHistory() {
    const authToken = localStorage.getItem('authToken');
    if (!authToken) {
        showToast('Vui lòng đăng nhập để xem lịch sử đọc', 'error');
        window.location.href = "/Auth/Login";
        return;
    }
    window.location.href = "/Home/LichSu";
}

// 5. Hàm Hiển thị Theo dõi
function showFollowed() {
    const authToken = localStorage.getItem('authToken');
    if (!authToken) {
        showToast('Vui lòng đăng nhập để xem danh sách theo dõi', 'error');
        window.location.href = "/Auth/Login";
        return;
    }
    window.location.href = "/Home/TheoDoi";
}

// 6. Hàm Scroll Slider
function scrollSlider(direction) {
    const slider = document.getElementById('slider');
    if (slider) {
        slider.scrollBy({
            left: direction,
            behavior: 'smooth'
        });
    }
}

// 7. Back to Top Button
document.addEventListener('DOMContentLoaded', function() {
    const backToTopBtn = document.getElementById('backToTop');

    if (backToTopBtn) {
        // Show/hide button based on scroll position
        window.addEventListener('scroll', function() {
            if (window.pageYOffset > 300) {
                backToTopBtn.classList.remove('opacity-0');
                backToTopBtn.classList.add('opacity-100');
            } else {
                backToTopBtn.classList.remove('opacity-100');
                backToTopBtn.classList.add('opacity-0');
            }
        });
    }
});

// 7. Hàm Toggle Dark Mode
function toggleDarkMode() {
    const body = document.body;
    const isDark = body.classList.toggle('dark-mode');
    localStorage.setItem('darkMode', isDark);
    showToast(isDark ? 'Đã bật chế độ tối' : 'Đã tắt chế độ tối', 'success');
}