const API_BASE_URL = "https://localhost:7228/api/Api"; // Đổi port tương ứng với API của bạn

document.addEventListener("DOMContentLoaded", function () {
    loadMenus();
    loadProducts(); // Load tất cả sản phẩm ban đầu
});

// 1. Tải danh sách Menu & Categories
function loadMenus() {
    fetch(`${API_BASE_URL}/menus-with-categories`)
        .then(res => res.json())
        .then(data => {
            let menuContainer = document.getElementById('mainNavbar');
            if (!menuContainer) return;

            if (!data || data.length ===  0) {
                menuContainer.innerHTML = '<li class="nav-item"><span class="nav-link text-muted">Chưa có Menu nào</span></li>';
                return;
            }

            let menuHtml = '';
            data.forEach( menu => {
                // Lấy tên Menu (hỗ trợ cả chữ hoa/chữ thường từ JSON API)
                let name = menu.name || menu.Name || 'Menu';
                let categories = menu.categories || menu.Categories || [];

                menuHtml += `
                <li class="nav-item dropdown">
                    <a class="nav-link dropdown-toggle fw-bold text-dark" href="javascript:void(0)" role="button">
                        ${name}
                    </a>
                    <ul class="dropdown-menu shadow-sm">`;

                if (categories.length > 0) {
                    categories.forEach(cat => {
                        let catName = cat.name || cat.Name;
                        let catId = cat.id || cat.Id;
                        menuHtml += `<li><a class="dropdown-item" href="javascript:void(0)" onclick="loadProducts(${catId})">${catName}</a></li>`;
                    });
                } else {
                    menuHtml += `<li><span class="dropdown-item text-muted">(Trống)</span></li>`;
                }

                menuHtml += `</ul></li>`;
            });

            menuContainer.innerHTML = menuHtml;
        })
        .catch(err => {
            console.error("Lỗi Menu:", err);
            let menuContainer = document.getElementById('mainNavbar');
            if (menuContainer) {
                menuContainer.innerHTML = '<li class="nav-item"><span class="nav-link text-danger">Không tải được Menu</span></li>';
            }
        });
}
// 2. Load Danh sách sản phẩm (Theo Category hoặc Theo Tìm Kiếm)
function loadProducts(categoryId = null, query = '') {
    let url = `${API_BASE_URL}/products?`;
    if (categoryId) url += `categoryId=${categoryId}&`;
    if (query) url += `query=${encodeURIComponent(query)}`;

    fetch(url)
        .then(res => res.json())
        .then(products => {
            let html = '';
            if (products.length === 0) {
                html = '<div class="col-12 text-center py-5"><h4>Không tìm thấy sản phẩm phù hợp.</h4></div>';
            } else {
                products.forEach(p => {
                    html += `
                    <div class="col-md-3 mb-4">
                        <div class="product-card">
                            <div class="product-img-container">
                                <!-- Khung ảnh trượt ngang -->
                                <div class="product-img-wrapper">
                                    <img src="${p.mainImageUrl}" alt="${p.name}">
                                    <img src="${p.hoverImageUrl}" alt="${p.name}">
                                </div>
                                <!-- Icon Con Mắt trên ảnh thứ 2 -->
                                <div class="eye-overlay">
                                    <div class="eye-btn" onclick="openProductModal(${p.id})">
                                        <i class="fa-solid fa-eye"></i>
                                    </div>
                                </div>
                            </div>
                            <div class="p-3 text-center">
                                <h6 class="text-truncate">${p.name}</h6>
                                <p class="text-danger fw-bold mb-0">${p.price.toLocaleString('vi-VN')} đ</p>
                            </div>
                        </div>
                    </div>`;
                });
            }
            document.getElementById('productGrid').innerHTML = html;
        });
}

// 3. Xử lý Live Search khi nhập chữ vào ô Tìm kiếm
let searchTimeout;
function onSearchChange() {
    clearTimeout(searchTimeout);
    searchTimeout = setTimeout(() => {
        const query = document.getElementById('searchInput').value;
        loadProducts(null, query);
    }, 300); // Chờ 300ms sau khi ngừng gõ phím mới gọi API
}

// 4. Mở Modal hiển thị thông tin Chi tiết Sản phẩm khi nhấn vào Con Mắt
function openProductModal(productId) {
    fetch(`${API_BASE_URL}/products/${productId}`)
        .then(res => res.json())
        .then(p => {
            document.getElementById('modalProductName').innerText = p.name;
            document.getElementById('modalProductPrice').innerText = p.price.toLocaleString('vi-VN') + ' đ';
            document.getElementById('modalProductDesc').innerText = p.description || 'Chưa có mô tả chi tiết.';
            document.getElementById('modalProductImg').src = p.hoverImageUrl || p.mainImageUrl;

            // Hiển thị Bootstrap Modal
            var myModal = new bootstrap.Modal(document.getElementById('productDetailModal'));
            myModal.show();
        });
}