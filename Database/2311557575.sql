-- Mây Mơ | Bùi Ngọc Diễm Quỳnh | 2311557575
-- SSMS: kết nối localhost bằng Windows Authentication, chạy toàn bộ tệp một lần.
USE [master];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_ID(N'2311557575') IS NOT NULL
    THROW 50001, N'Database 2311557575 đã tồn tại. Dừng để bảo toàn dữ liệu.', 1;

EXEC(N'CREATE DATABASE [2311557575]');
-- Chỉ chạy lệnh tạo bảng trong CSDL vừa tạo. Không dùng GO giữa kiểm tra và tạo bảng.
EXEC [2311557575].sys.sp_executesql N'
BEGIN TRANSACTION;
CREATE TABLE dbo.Tastes (
    Id int NOT NULL PRIMARY KEY,
    Name nvarchar(50) NOT NULL UNIQUE
);
CREATE TABLE dbo.Drinks (
    Id int NOT NULL PRIMARY KEY,
    TasteId int NOT NULL REFERENCES dbo.Tastes(Id),
    Name nvarchar(100) NOT NULL UNIQUE,
    Description nvarchar(500) NOT NULL,
    Price int NOT NULL CHECK (Price>0),
    Photo varchar(50) NOT NULL,
    Active bit NOT NULL DEFAULT 1
);
CREATE TABLE dbo.Toppings (
    Id int NOT NULL PRIMARY KEY,
    DrinkId int NOT NULL REFERENCES dbo.Drinks(Id),
    Name nvarchar(80) NOT NULL,
    Price int NOT NULL CHECK (Price>0),
    UNIQUE(DrinkId,Name)
);
CREATE TABLE dbo.Customers (
    Id int IDENTITY PRIMARY KEY,
    FullName nvarchar(80) NOT NULL,
    Email nvarchar(254) NOT NULL UNIQUE,
    PasswordHash varchar(200) NOT NULL
);
CREATE TABLE dbo.Orders (
    Id int IDENTITY PRIMARY KEY,
    CustomerId int NOT NULL REFERENCES dbo.Customers(Id),
    CreatedUtc datetime2 NOT NULL,
    RequestId uniqueidentifier NOT NULL,
    Total int NOT NULL CHECK (Total>0),
    UNIQUE(CustomerId, RequestId)
);
CREATE TABLE dbo.OrderLines (
    Id int IDENTITY PRIMARY KEY,
    OrderId int NOT NULL REFERENCES dbo.Orders(Id),
    DrinkId int NOT NULL REFERENCES dbo.Drinks(Id),
    DrinkName nvarchar(100) NOT NULL,
    ToppingName nvarchar(80) NULL,
    UnitPrice int NOT NULL CHECK (UnitPrice>0),
    Quantity int NOT NULL CHECK (Quantity BETWEEN 1 AND 99)
);
CREATE INDEX IX_OrderLines_Order ON dbo.OrderLines(OrderId);
INSERT dbo.Tastes(Id,Name) VALUES (1,N''Hương hoa''),(2,N''Béo dịu''),(3,N''Chua nhẹ'');
INSERT dbo.Drinks(Id,TasteId,Name,Description,Price,Photo) VALUES
(1,1,N''Trà sữa nhài'',N''Trà xanh ướp nhài pha cùng sữa. Hương hoa thoảng ở ngụm đầu, sau đó là vị trà thanh và chút ngọt dịu.'',35000,''mon-1.jpg''),
(2,1,N''Trà sữa ô long hoa hồng'',N''Ô long có hậu vị ấm, hòa cùng sữa và hương hoa hồng nhẹ. Hợp với người thích một ly trà sữa thơm lâu.'',39000,''mon-2.jpg''),
(3,1,N''Trà sữa hoa mộc'',N''Hoa mộc gợi mùi quả chín trên nền trà sữa. Nhấp chậm để cảm nhận chút ngọt ở cuối ngụm.'',38000,''mon-3.jpg''),
(4,1,N''Trà sữa sen'',N''Hương sen nhẹ trên nền trà xanh, thêm sữa để làm dịu vị chát. Một lựa chọn cho buổi chiều thảnh thơi.'',37000,''mon-4.jpg''),
(5,1,N''Trà sữa hoa cúc'',N''Vị thanh của cúc đi cùng trà và sữa, để lại hương hoa dịu. Thử khi bạn muốn một ly ít vị trà đậm.'',36000,''mon-5.jpg''),
(6,1,N''Trà sữa bá tước'',N''Trà đen có hương cam bergamot, thêm sữa để giữ vị đậm mà vẫn êm. Cuối ngụm phảng phất mùi vỏ cam.'',39000,''mon-6.jpg''),
(7,2,N''Trà sữa trân châu trắng'',N''Trà sữa truyền thống với trân châu trắng giòn nhẹ. Mỗi ngụm có vị trà đậm xen chút ngọt của trân châu.'',36000,''mon-7.jpg''),
(8,2,N''Trà sữa vani'',N''Vani thơm ấm, hòa vào sữa và nền hồng trà. Vị tròn và mềm, hợp với người thích hương bánh ngọt.'',37000,''mon-8.jpg''),
(9,2,N''Trà sữa hạnh nhân'',N''Vị hạt hạnh nhân bùi, thơm nhẹ trên nền trà sữa. Món có hạnh nhân, hãy cân nhắc nếu bạn dị ứng hạt.'',40000,''mon-9.jpg''),
(10,2,N''Trà sữa khoai môn'',N''Trà sữa khoai môn có màu tím nhạt và vị bùi đặc trưng. Phần sữa làm hậu vị thêm mềm và mượt.'',39000,''mon-10.jpg''),
(11,2,N''Trà sữa dừa non'',N''Trà sữa với vị dừa non thanh mát, thơm nhẹ và hơi béo. Hương dừa còn lại sau khi vị trà dịu xuống.'',38000,''mon-11.jpg''),
(12,2,N''Trà sữa pudding trứng'',N''Hồng trà sữa kết hợp pudding trứng mềm, béo. Thưởng thức cùng một chút pudding trong mỗi ngụm.'',40000,''mon-12.jpg''),
(13,3,N''Trà sữa dâu'',N''Dâu chua ngọt hòa vào trà sữa, tạo sắc hồng dịu. Vị quả nổi lên trước, sau đó mới đến vị béo của sữa.'',39000,''mon-13.jpg''),
(14,3,N''Trà sữa mơ'',N''Hương mơ chín và vị chua dịu cân bằng phần sữa trong ly. Hợp khi bạn thích trà sữa có chút vị quả.'',38000,''mon-14.jpg''),
(15,3,N''Trà sữa đào'',N''Đào thơm mọng, hòa cùng trà và sữa. Hương đào rõ ở ngụm đầu, hậu vị nhẹ và ngọt.'',38000,''mon-15.jpg''),
(16,3,N''Trà mơ'',N''Trà mơ có vị chua thanh, ngọt nhẹ ở cuối ngụm. Bạn có thể thêm thạch đào để ly trà có thêm chút giòn.'',37000,''mon-16.jpg''),
(17,3,N''Trà vải'',N''Vị vải thơm mát trên nền trà thanh, ngọt nhẹ và có chút chua. Thích hợp khi bạn muốn uống trà trái cây.'',36000,''mon-17.jpg''),
(18,3,N''Trà đào'',N''Trà ủ cùng vị đào chín, thơm dịu và có độ chua vừa phải. Một ly trà trái cây mát nhẹ.'',35000,''mon-18.jpg'');
INSERT dbo.Toppings(Id,DrinkId,Name,Price) VALUES (1,16,N''Thạch đào'',5000);
COMMIT;
SELECT DB_NAME() AS [Database], COUNT(*) AS Drinks, COUNT(DISTINCT TasteId) AS Tastes FROM dbo.Drinks;
';
