CREATE DATABASE ProductStoreDb;
GO
USE ProductStoreDb
GO

-- Bảng Menu chính (Văn phòng phẩm, Dụng cụ học tập...)
CREATE TABLE Menus 
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
)
GO
-- Bảng Categories (Thuộc Menu nào)
CREATE TABLE Categories 
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    MenuId INT FOREIGN KEY REFERENCES Menus(Id)
)
GO
-- Bảng Products
CREATE TABLE Products 
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    Description NVARCHAR(MAX),
    MainImageUrl NVARCHAR(500) NOT NULL,    -- Hình ảnh mặc định
    HoverImageUrl NVARCHAR(500) NOT NULL,   -- Hình ảnh khi rê chuột vào (có icon mắt)
    CategoryId INT FOREIGN KEY REFERENCES Categories(Id)
)
GO
-- 1. CHÈN DỮ LIỆU MENUS
INSERT INTO Menus (Name) VALUES 
(N'BÚT VIẾT'),
(N'VĂN PHÒNG PHẨM'),
(N'DỤNG CỤ HỌC TẬP'),
(N'MỸ THUẬT');
GO

-- 2. CHÈN DỮ LIỆU CATEGORIES
-- Category thuộc Menu 1 (Bút viết)
INSERT INTO Categories (Name, MenuId) VALUES 
(N'Bút lông bảng – lông dầu', 1),
(N'Bút bi – Bút gel', 1),
(N'Bút dạ quang', 1);
GO
-- Category thuộc Menu 2 (Văn phòng phẩm)
INSERT INTO Categories (Name, MenuId) VALUES 
(N'Máy tính tay văn phòng', 2),
(N'File bìa hồ sơ', 2),
(N'Băng keo – Dụng cụ cắt', 2);
GO
-- Category thuộc Menu 3 (Dụng cụ học tập)
INSERT INTO Categories (Name, MenuId) VALUES 
(N'Tập, Sổ & Nhãn vở', 3),
(N'Thước – Compa – Phấn', 3);

-- Category thuộc Menu 4 (Mỹ thuật)
INSERT INTO Categories (Name, MenuId) VALUES 
(N'Acrylic Marker – Bút sơn', 4),
(N'Bút chì màu & Màu sáp', 4);
GO

-- 3. CHÈN DỮ LIỆU PRODUCTS (Có chứa 2 link ảnh để test hiệu ứng trượt ngang)
-- CategoryId 1: Bút lông bảng – lông dầu
INSERT INTO Products (Name, Price, Description, MainImageUrl, HoverImageUrl, CategoryId) VALUES
(
    N'Bút 12/24/36 màu Acrylic Markers Thiên Long Colokit', 
    34000, 
    N'Bút màu Acrylic cao cấp, mực ra đều, màu sắc tươi sáng, sử dụng tốt trên nhiều chất liệu như giấy, vải, nhựa, thuỷ tinh.',
    N'https://picsum.photos/id/1060/400/400', 
    N'https://picsum.photos/id/1062/400/400', 
    1
),
(
    N'Bộ 48 màu bút marker gốc cồn Ohuhu Honolulu B hai đầu', 
    795000, 
    N'Bút marker gốc cồn chuyên nghiệp dành cho thiết kế, vẽ truyện tranh. Hai đầu linh hoạt (đầu cọ và đầu đục).',
    N'https://picsum.photos/id/1025/400/400', 
    N'https://picsum.photos/id/1084/400/400', 
    1
),
(
    N'Bộ Bút Hai Đầu 12/24/48 Màu Acrylic Markers Thiên Long', 
    51000, 
    N'Thiết kế hai đầu thông minh, không chứa chất độc hại, an toàn tuyệt đối cho trẻ em khi sử dụng.',
    N'https://picsum.photos/id/1069/400/400', 
    N'https://picsum.photos/id/1074/400/400', 
    1
);

-- CategoryId 4: Máy tính tay văn phòng
INSERT INTO Products (Name, Price, Description, MainImageUrl, HoverImageUrl, CategoryId) VALUES
(
    N'Máy tính cầm tay văn phòng Thiên Long Flexoffice', 
    185000, 
    N'Màn hình hiển thị lớn 12 chữ số, phím bấm êm ái, nguồn năng lượng kép (pin và năng lượng mặt trời).',
    N'https://picsum.photos/id/20/400/400', 
    N'https://picsum.photos/id/26/400/400', 
    4
);

-- CategoryId 9: Acrylic Marker – Bút sơn
INSERT INTO Products (Name, Price, Description, MainImageUrl, HoverImageUrl, CategoryId) VALUES
(
    N'Bộ Bút 14/28 Màu Acrylic Markers Chuyên Nghiệp', 
    55250, 
    N'Khả năng chống nước tốt sau khi khô, độ bám dính cao, màu khô nhanh không lem.',
    N'https://picsum.photos/id/250/400/400', 
    N'https://picsum.photos/id/251/400/400', 
    9
),
(
    N'Bộ Bút 48/60 Màu Cao Cấp Thiên Long Colokit', 
    229500, 
    N'Bộ màu vẽ chuyên nghiệp với nhiều tông màu đa dạng, có hộp đựng tiện lợi mang đi học hoặc đi làm.',
    N'https://picsum.photos/id/319/400/400', 
    N'https://picsum.photos/id/325/400/400', 
    9
);
GO