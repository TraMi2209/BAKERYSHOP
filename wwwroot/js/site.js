// =============================================
// site.js – Bakery Shop Global Scripts
// =============================================

(function () {
    'use strict';

    // -------------------------------------------
    // 1. FALLING CAKE EFFECT
    // -------------------------------------------
    const CAKE_ICONS = ['🍰', '🧁', '🍩', '🍪', '🍬'];
    const MAX_CAKES = 15;          // Giới hạn phần tử trên DOM
    const SPAWN_INTERVAL = 600;    // ms giữa mỗi lần tạo
    let activeCakes = 0;

    function createFallingCake() {
        if (activeCakes >= MAX_CAKES) return;

        const el = document.createElement('div');
        el.className = 'falling-cake';
        el.textContent = CAKE_ICONS[Math.floor(Math.random() * CAKE_ICONS.length)];

        // Vị trí ngẫu nhiên theo trục X
        el.style.left = Math.random() * (window.innerWidth - 30) + 'px';

        // Thời gian rơi ngẫu nhiên 5-9s
        const fallDuration = 5 + Math.random() * 4;
        // Thời gian lắc lư ngẫu nhiên 2-4s
        const swayDuration = 2 + Math.random() * 2;

        el.style.animationDuration = fallDuration + 's, ' + swayDuration + 's';

        // Kích thước ngẫu nhiên 22-36px
        el.style.fontSize = (22 + Math.random() * 14) + 'px';

        document.body.appendChild(el);
        activeCakes++;

        // Tự dọn khi animation kết thúc
        el.addEventListener('animationend', function handler(e) {
            // Chỉ xử lý khi animation "cakeFall" kết thúc
            if (e.animationName === 'cakeFall') {
                el.removeEventListener('animationend', handler);
                el.remove();
                activeCakes--;
            }
        });
    }

    // Bắt đầu tạo bánh rơi
    setInterval(createFallingCake, SPAWN_INTERVAL);

    // -------------------------------------------
    // 2. BACK TO TOP BUTTON
    // -------------------------------------------
    const btnBackToTop = document.getElementById('btn-back-to-top');

    if (btnBackToTop) {
        btnBackToTop.addEventListener('click', function () {
            window.scrollTo({ top: 0, behavior: 'smooth' });
        });
    }

    // -------------------------------------------
    // 3. NAVBAR SCROLL EFFECT + BACK-TO-TOP TOGGLE
    // -------------------------------------------
    let lastScrollY = 0;
    let ticking = false;

    function onScroll() {
        lastScrollY = window.scrollY;
        if (!ticking) {
            requestAnimationFrame(function () {
                // Show/hide back-to-top
                if (btnBackToTop) {
                    btnBackToTop.style.display = lastScrollY > 200 ? 'block' : 'none';
                }

                // Navbar shrink effect
                const navbar = document.querySelector('.navbar');
                if (navbar) {
                    if (lastScrollY > 80) {
                        navbar.classList.add('scrolled');
                    } else {
                        navbar.classList.remove('scrolled');
                    }
                }

                ticking = false;
            });
            ticking = true;
        }
    }

    window.addEventListener('scroll', onScroll, { passive: true });

    // -------------------------------------------
    // 4. DOM CONTENT LOADED
    // -------------------------------------------
    document.addEventListener('DOMContentLoaded', function () {

        // 4a. Active Menu Highlight
        var currentPath = location.pathname;
        document.querySelectorAll('#mainNav .nav-link').forEach(function (item) {
            var href = item.getAttribute('href');
            if (href && currentPath.includes(href)) {
                var prev = document.querySelector('.nav-link.active');
                if (prev) prev.classList.remove('active');
                item.classList.add('active');
                item.classList.add('text-danger');
            }
        });

        // 4b. Scroll Reveal Animation (IntersectionObserver)
        var revealElements = document.querySelectorAll('.reveal, .reveal-left, .reveal-right, .product-card-stagger');
        if (revealElements.length > 0) {
            var revealObserver = new IntersectionObserver(function (entries) {
                entries.forEach(function (entry) {
                    if (entry.isIntersecting) {
                        entry.target.classList.add('revealed');
                        revealObserver.unobserve(entry.target);
                    }
                });
            }, {
                threshold: 0.1,
                rootMargin: '0px 0px -50px 0px'
            });

            revealElements.forEach(function (el) {
                revealObserver.observe(el);
            });
        }

        // 4c. Counter Animation
        var counterElements = document.querySelectorAll('.counter-number[data-target]');
        if (counterElements.length > 0) {
            var counterObserver = new IntersectionObserver(function (entries) {
                entries.forEach(function (entry) {
                    if (entry.isIntersecting) {
                        var el = entry.target;
                        var target = parseInt(el.getAttribute('data-target'));
                        var duration = 2000;
                        var step = target / (duration / 16);
                        var current = 0;

                        var updateCounter = function () {
                            current += step;
                            if (current < target) {
                                el.textContent = Math.ceil(current) + '+';
                                requestAnimationFrame(updateCounter);
                            } else {
                                el.textContent = target + '+';
                            }
                        };
                        updateCounter();
                        counterObserver.unobserve(el);
                    }
                });
            }, { threshold: 0.5 });

            counterElements.forEach(function (el) {
                counterObserver.observe(el);
            });
        }

        // 4d. Toast Auto-dismiss
        var toastElList = [].slice.call(document.querySelectorAll('.toast'));
        toastElList.forEach(function (toastEl) {
            if (typeof bootstrap !== 'undefined' && bootstrap.Toast) {
                new bootstrap.Toast(toastEl, { delay: 3000 });
            }
        });
    });

    // -------------------------------------------
    // 5. GLOBAL JS INTEROP FUNCTIONS
    // -------------------------------------------
    window.showToast = function(message) {
        if (typeof Swal !== 'undefined') {
            var Toast = Swal.mixin({ toast: true, position: 'top-end', showConfirmButton: false, timer: 3000 });
            Toast.fire({ icon: 'success', title: message, color: '#c5a059' });
        }
    };

    window.showLoginWarning = function(returnUrl) {
        if (typeof Swal !== 'undefined') {
            Swal.fire({ 
                title: 'Bạn chưa đăng nhập', 
                text: 'Vui lòng đăng nhập để tiếp tục mua sắm!', 
                icon: 'warning', 
                showCancelButton: true, 
                confirmButtonColor: '#c5a059', 
                cancelButtonColor: '#6c757d', 
                confirmButtonText: 'Đăng nhập ngay', 
                cancelButtonText: 'Để sau' 
            }).then((result) => { 
                if (result.isConfirmed) { 
                    window.location.href = '/Account/Login?returnUrl=' + encodeURIComponent(returnUrl); 
                } 
            });
        }
    };

})();

