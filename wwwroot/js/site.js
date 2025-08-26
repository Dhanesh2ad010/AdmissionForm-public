// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
    $(document).ready(function() {
            // Elements
            const sidebar = $('.sidebar');
            const sidebarToggle = $('#sidebarToggle');
            const mobileMenuToggle = $('#mobileMenuToggle');
            const sidebarOverlay = $('#sidebarOverlay');
            const mainContent = $('.main-content');
            
            // Desktop toggle functionality
            sidebarToggle.on('click', function() {
                sidebar.toggleClass('sidebar-collapsed');
                mainContent.toggleClass('sidebar-collapsed');
            });
            
            // Mobile toggle functionality
            mobileMenuToggle.on('click', function() {
                sidebar.toggleClass('active');
                sidebarOverlay.toggleClass('active');
            });
            
            // Close sidebar when clicking overlay
            sidebarOverlay.on('click', function() {
                sidebar.removeClass('active');
                sidebarOverlay.removeClass('active');
            });
            
            // Auto-close sidebar on mobile when resizing to desktop
            $(window).resize(function() {
                if ($(window).width() > 991.98) {
                    sidebar.removeClass('active');
                    sidebarOverlay.removeClass('active');
                }
            });
    });


