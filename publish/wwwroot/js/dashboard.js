document.addEventListener('DOMContentLoaded', function() {
    // Sidebar toggle functionality
    const btnToggle = document.querySelector('.btn-toggle');
    const sidebar = document.querySelector('.sidebar');
    const mainContent = document.querySelector('.main-content');

    if (btnToggle) {
        btnToggle.addEventListener('click', function() {
            sidebar.classList.toggle('active');
        });
    }

    // Close sidebar when clicking outside on mobile
    document.addEventListener('click', function(event) {
        if (window.innerWidth <= 768) {
            if (!sidebar.contains(event.target) && !btnToggle.contains(event.target)) {
                sidebar.classList.remove('active');
            }
        }
    });

    // Submenu toggle functionality
    const menuItems = document.querySelectorAll('.has-submenu');
    
    menuItems.forEach(item => {
        const link = item.querySelector('.menu-link');
        const submenu = item.querySelector('.submenu');
        
        if (link && submenu) {
            link.addEventListener('click', function(e) {
                e.preventDefault();
                
                // Close other submenus
                menuItems.forEach(otherItem => {
                    if (otherItem !== item) {
                        otherItem.classList.remove('active');
                        const otherSubmenu = otherItem.querySelector('.submenu');
                        if (otherSubmenu) {
                            otherSubmenu.style.maxHeight = '0px';
                        }
                    }
                });
                
                // Toggle current submenu
                item.classList.toggle('active');
                if (item.classList.contains('active')) {
                    submenu.style.maxHeight = submenu.scrollHeight + 'px';
                } else {
                    submenu.style.maxHeight = '0px';
                }
            });
        }
    });

    // Active menu item handling
    const currentPath = window.location.pathname;
    const menuLinks = document.querySelectorAll('.menu-link');
    
    menuLinks.forEach(link => {
        const href = link.getAttribute('href');
        if (href && currentPath.includes(href)) {
            link.classList.add('active');
            const parent = link.closest('.has-submenu');
            if (parent) {
                parent.classList.add('active');
                const submenu = parent.querySelector('.submenu');
                if (submenu) {
                    submenu.style.maxHeight = submenu.scrollHeight + 'px';
                }
            }
        }
    });

    // Search functionality
    const searchInput = document.querySelector('.search-box input');
    if (searchInput) {
        searchInput.addEventListener('input', function(e) {
            const searchTerm = e.target.value.toLowerCase();
            const menuItems = document.querySelectorAll('.menu-link span');
            
            menuItems.forEach(item => {
                const text = item.textContent.toLowerCase();
                const menuItem = item.closest('.menu-item');
                
                if (text.includes(searchTerm)) {
                    menuItem.style.display = '';
                } else {
                    menuItem.style.display = 'none';
                }
            });
        });
    }

    // Notification badge animation
    const notificationBadge = document.querySelector('.action-btn .badge');
    if (notificationBadge) {
        notificationBadge.addEventListener('click', function() {
            this.classList.add('animate__animated', 'animate__bounce');
            setTimeout(() => {
                this.classList.remove('animate__animated', 'animate__bounce');
            }, 1000);
        });
    }
}); 