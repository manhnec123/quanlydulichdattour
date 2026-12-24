/* =====================================================================
   File 2: các stored procedure. Chạy sau 01_DatTour.sql.
   Chạy lại bao nhiêu lần cũng được, không mất dữ liệu.

   Quy ước giống bài mẫu: thủ tục ghi dữ liệu kết thúc bằng SELECT '' khi
   thành công, hoặc SELECT câu báo lỗi rồi RETURN khi vi phạm nghiệp vụ.
   ===================================================================== */
USE DatTour;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ------------------------- Tài khoản (mục 2.2) ------------------------- */
CREATE OR ALTER PROCEDURE sp_user_create
(@user_id        VARCHAR(50),
 @email          NVARCHAR(150),
 @password_hash  VARCHAR(100),
 @full_name      NVARCHAR(100),
 @phone          VARCHAR(15),
 @role           VARCHAR(20)
)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM users WHERE email = @email)
    BEGIN
        SELECT N'Email này đã có tài khoản.';
        RETURN;
    END;

    INSERT INTO users (user_id, email, password_hash, full_name, phone, role)
    VALUES (@user_id, @email, @password_hash, @full_name, @phone, @role);

    IF @role = 'Customer'
    BEGIN
        INSERT INTO customers (customer_id, user_id) VALUES (@user_id, @user_id);
    END;
    SELECT '';
END;
GO

-- Trả về cả mật khẩu đã băm để lớp BLL đối chiếu, vì bcrypt không so sánh được trong SQL.
CREATE OR ALTER PROCEDURE sp_user_get_by_email
(@email NVARCHAR(150))
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.user_id, u.email, u.password_hash, u.full_name, u.phone, u.role, u.is_locked, u.created_at, c.address
    FROM users u
    LEFT JOIN customers c ON c.user_id = u.user_id
    WHERE u.email = @email;
END;
GO

CREATE OR ALTER PROCEDURE sp_user_get_by_id
(@user_id VARCHAR(50))
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.user_id, u.email, u.password_hash, u.full_name, u.phone, u.role, u.is_locked, u.created_at, c.address
    FROM users u
    LEFT JOIN customers c ON c.user_id = u.user_id
    WHERE u.user_id = @user_id;
END;
GO

CREATE OR ALTER PROCEDURE sp_user_update_profile
(@user_id    VARCHAR(50),
 @full_name  NVARCHAR(100),
 @phone      VARCHAR(15),
 @address    NVARCHAR(250)
)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE users SET full_name = @full_name, phone = @phone WHERE user_id = @user_id;
    UPDATE customers SET address = @address WHERE user_id = @user_id;
    SELECT '';
END;
GO

CREATE OR ALTER PROCEDURE sp_user_change_password
(@user_id        VARCHAR(50),
 @password_hash  VARCHAR(100)
)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE users SET password_hash = @password_hash WHERE user_id = @user_id;
    SELECT '';
END;
GO

CREATE OR ALTER PROCEDURE sp_user_set_role
(@user_id  VARCHAR(50),
 @role     VARCHAR(20)
)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM users WHERE user_id = @user_id)
    BEGIN
        SELECT N'Không tìm thấy tài khoản.';
        RETURN;
    END;

    UPDATE users SET role = @role WHERE user_id = @user_id;

    IF @role = 'Customer' AND NOT EXISTS (SELECT 1 FROM customers WHERE user_id = @user_id)
    BEGIN
        INSERT INTO customers (customer_id, user_id) VALUES (@user_id, @user_id);
    END;
    SELECT '';
END;
GO

CREATE OR ALTER PROCEDURE sp_user_set_lock
(@user_id    VARCHAR(50),
 @is_locked  BIT
)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM users WHERE user_id = @user_id)
    BEGIN
        SELECT N'Không tìm thấy tài khoản.';
        RETURN;
    END;

    UPDATE users SET is_locked = @is_locked WHERE user_id = @user_id;
    SELECT '';
END;
GO

CREATE OR ALTER PROCEDURE sp_user_search
(@page_index  INT,
 @page_size   INT,
 @keyword     NVARCHAR(150),
 @role        VARCHAR(20)
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.user_id, u.email, u.full_name, u.phone, u.role, u.is_locked, u.created_at,
           COUNT_BIG(*) OVER () AS RecordCount
    FROM users u
    WHERE (@keyword = '' OR u.full_name LIKE N'%' + @keyword + N'%' OR u.email LIKE N'%' + @keyword + N'%')
      AND (@role = '' OR u.role = @role)
    ORDER BY u.created_at, u.user_id
    OFFSET (@page_index - 1) * @page_size ROWS FETCH NEXT @page_size ROWS ONLY;
END;
GO

/* ------------------------- Quản lý tour (mục 3.1) ------------------------- */
CREATE OR ALTER PROCEDURE sp_tour_search
(@page_index  INT,
 @page_size   INT,
 @keyword     VARCHAR(200),   -- đã viết thường, bỏ dấu
 @status      VARCHAR(20),
 @is_template BIT             -- NULL là lấy cả tour thường và tour mẫu
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.tour_id, t.tour_code, t.tour_name, t.location, t.duration_days, t.default_capacity,
           t.status, t.is_template, t.created_at,
           (SELECT MIN(i.image_url) FROM tour_images i WHERE i.tour_id = t.tour_id AND i.sort_order = 0) AS cover_url,
           (SELECT COUNT(*) FROM departures d
            WHERE d.tour_id = t.tour_id AND d.status = 'Open' AND d.start_date > CAST(GETDATE() AS DATE)) AS open_departures,
           COUNT_BIG(*) OVER () AS RecordCount
    FROM tours t
    WHERE (@keyword = '' OR t.search_text LIKE '%' + @keyword + '%' OR LOWER(t.tour_code) LIKE '%' + @keyword + '%')
      AND (@status = '' OR t.status = @status)
      AND (@is_template IS NULL OR t.is_template = @is_template)
    ORDER BY t.created_at DESC, t.tour_code
    OFFSET (@page_index - 1) * @page_size ROWS FETCH NEXT @page_size ROWS ONLY;
END;
GO

CREATE OR ALTER PROCEDURE sp_tour_get_by_id
(@tour_id VARCHAR(50))
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.tour_id, t.tour_code, t.tour_name, t.location, t.description, t.duration_days, t.default_capacity,
           t.latitude, t.longitude, t.status, t.is_template, t.cloned_from_id, t.created_at,
           (SELECT i.image_id, i.image_url, i.sort_order
            FROM tour_images i
            WHERE i.tour_id = t.tour_id
            ORDER BY i.sort_order
            FOR JSON PATH) AS listjson_images,
           (SELECT l.itinerary_id, l.day_number, l.title, l.activities, l.place_name, l.latitude, l.longitude
            FROM itineraries l
            WHERE l.tour_id = t.tour_id
            ORDER BY l.day_number
            FOR JSON PATH) AS listjson_itineraries
    FROM tours t
    WHERE t.tour_id = @tour_id;
END;
GO

CREATE OR ALTER PROCEDURE sp_tour_create
(@tour_id           VARCHAR(50),
 @tour_code         VARCHAR(20),
 @tour_name         NVARCHAR(200),
 @location          NVARCHAR(150),
 @search_text       VARCHAR(400),
 @description       NVARCHAR(MAX),
 @duration_days     INT,
 @default_capacity  INT,
 @latitude          DECIMAL(9,6),
 @longitude         DECIMAL(9,6),
 @is_template       BIT,
 @created_by        VARCHAR(50),
 @listjson_images   NVARCHAR(MAX)
)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tours WHERE tour_code = @tour_code)
    BEGIN
        SELECT N'Mã tour này đã được dùng.';
        RETURN;
    END;

    INSERT INTO tours (tour_id, tour_code, tour_name, location, search_text, description, duration_days,
                       default_capacity, latitude, longitude, status, is_template, created_by)
    VALUES (@tour_id, @tour_code, @tour_name, @location, @search_text, @description, @duration_days,
            @default_capacity, @latitude, @longitude, 'Draft', @is_template, @created_by);

    INSERT INTO tour_images (image_id, tour_id, image_url, sort_order)
    SELECT j.image_id, @tour_id, j.image_url, j.sort_order
    FROM OPENJSON(@listjson_images) WITH (image_id VARCHAR(50), image_url NVARCHAR(500), sort_order INT) AS j;
    SELECT '';
END;
GO

CREATE OR ALTER PROCEDURE sp_tour_update
(@tour_id           VARCHAR(50),
 @tour_code         VARCHAR(20),
 @tour_name         NVARCHAR(200),
 @location          NVARCHAR(150),
 @search_text       VARCHAR(400),
 @description       NVARCHAR(MAX),
 @duration_days     INT,
 @default_capacity  INT,
 @latitude          DECIMAL(9,6),
 @longitude         DECIMAL(9,6),
 @is_template       BIT,
 @listjson_images   NVARCHAR(MAX)
)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM tours WHERE tour_id = @tour_id)
    BEGIN
        SELECT N'Không tìm thấy tour.';
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM tours WHERE tour_code = @tour_code AND tour_id <> @tour_id)
    BEGIN
        SELECT N'Mã tour này đã được dùng.';
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM departures WHERE tour_id = @tour_id)
       AND EXISTS (SELECT 1 FROM tours WHERE tour_id = @tour_id AND duration_days <> @duration_days)
    BEGIN
        SELECT N'Tour đã có chuyến khởi hành nên không đổi được số ngày.';
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM itineraries WHERE tour_id = @tour_id AND day_number > @duration_days)
    BEGIN
        SELECT N'Lịch trình đang dài hơn số ngày mới. Hãy xóa bớt ngày trong lịch trình trước.';
        RETURN;
    END;
    IF @is_template = 1 AND (EXISTS (SELECT 1 FROM departures WHERE tour_id = @tour_id)
                             OR EXISTS (SELECT 1 FROM tours WHERE tour_id = @tour_id AND status = 'Published'))
    BEGIN
        SELECT N'Tour đang mở bán hoặc đã có chuyến khởi hành nên không chuyển thành tour mẫu được.';
        RETURN;
    END;

    UPDATE tours
    SET tour_code = @tour_code, tour_name = @tour_name, location = @location, search_text = @search_text,
        description = @description, duration_days = @duration_days, default_capacity = @default_capacity,
        latitude = @latitude, longitude = @longitude, is_template = @is_template
    WHERE tour_id = @tour_id;

    DELETE FROM tour_images WHERE tour_id = @tour_id;
    INSERT INTO tour_images (image_id, tour_id, image_url, sort_order)
    SELECT j.image_id, @tour_id, j.image_url, j.sort_order
    FROM OPENJSON(@listjson_images) WITH (image_id VARCHAR(50), image_url NVARCHAR(500), sort_order INT) AS j;
    SELECT '';
END;
GO

-- Mở bán hoặc ẩn tour. Muốn mở bán phải đủ lịch trình từng ngày và có chuyến sắp khởi hành.
CREATE OR ALTER PROCEDURE sp_tour_set_status
(@tour_id  VARCHAR(50),
 @status   VARCHAR(20)
)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM tours WHERE tour_id = @tour_id)
    BEGIN
        SELECT N'Không tìm thấy tour.';
        RETURN;
    END;
    IF @status = 'Published'
    BEGIN
        IF EXISTS (SELECT 1 FROM tours WHERE tour_id = @tour_id AND is_template = 1)
        BEGIN
            SELECT N'Tour mẫu không mở bán được. Hãy nhân bản thành tour mới.';
            RETURN;
        END;
        IF EXISTS (SELECT 1 FROM tours t WHERE t.tour_id = @tour_id
                   AND t.duration_days <> (SELECT COUNT(*) FROM itineraries i WHERE i.tour_id = t.tour_id))
        BEGIN
            SELECT N'Chưa mở bán được: lịch trình chưa đủ số ngày của tour.';
            RETURN;
        END;
        IF NOT EXISTS (SELECT 1 FROM departures
                       WHERE tour_id = @tour_id AND status = 'Open' AND start_date > CAST(GETDATE() AS DATE))
        BEGIN
            SELECT N'Chưa mở bán được: tour chưa có chuyến nào sắp khởi hành.';
            RETURN;
        END;
    END;

    UPDATE tours SET status = @status WHERE tour_id = @tour_id;
    SELECT '';
END;
GO

-- Chỉ xóa được tour chưa có ai đặt. Ảnh và lịch trình xóa theo tour.
CREATE OR ALTER PROCEDURE sp_tour_delete
(@tour_id VARCHAR(50))
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM tours WHERE tour_id = @tour_id)
    BEGIN
        SELECT N'Không tìm thấy tour.';
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM bookings b JOIN departures d ON d.departure_id = b.departure_id WHERE d.tour_id = @tour_id)
    BEGIN
        SELECT N'Tour đã có người đặt nên không xóa được. Bạn có thể ẩn tour.';
        RETURN;
    END;

    UPDATE tours SET cloned_from_id = NULL WHERE cloned_from_id = @tour_id;
    DELETE FROM departures WHERE tour_id = @tour_id;
    DELETE FROM tours WHERE tour_id = @tour_id;
    SELECT '';
END;
GO
/* ------------------------- Lịch trình (mục 3.2) ------------------------- */
-- Lưu lại toàn bộ lịch trình của tour. Ngày được đánh số từ 1 theo thứ tự gửi lên.
CREATE OR ALTER PROCEDURE sp_itinerary_save
(@tour_id               VARCHAR(50),
 @total_days            INT,
 @listjson_itineraries  NVARCHAR(MAX)
)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM tours WHERE tour_id = @tour_id)
    BEGIN
        SELECT N'Không tìm thấy tour.';
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM tours WHERE tour_id = @tour_id AND duration_days < @total_days)
    BEGIN
        SELECT N'Lịch trình dài hơn số ngày của tour.';
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM tours WHERE tour_id = @tour_id AND status = 'Published' AND duration_days <> @total_days)
    BEGIN
        SELECT N'Tour đang mở bán nên lịch trình phải đủ số ngày. Hãy ẩn tour trước nếu muốn soạn dở.';
        RETURN;
    END;

    DELETE FROM itineraries WHERE tour_id = @tour_id;
    INSERT INTO itineraries (itinerary_id, tour_id, day_number, title, activities, place_name, latitude, longitude)
    SELECT j.itinerary_id, @tour_id, j.day_number, j.title, j.activities, j.place_name, j.latitude, j.longitude
    FROM OPENJSON(@listjson_itineraries) WITH (itinerary_id VARCHAR(50), day_number INT, title NVARCHAR(200),
         activities NVARCHAR(MAX), place_name NVARCHAR(150), latitude DECIMAL(9,6), longitude DECIMAL(9,6)) AS j;
    SELECT '';
END;
GO

/* ------------------------- Chuyến khởi hành và giá (mục 3.3) ------------------------- */
CREATE OR ALTER PROCEDURE sp_departure_get_by_tour
(@tour_id VARCHAR(50))
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.departure_id, d.tour_id, d.start_date, d.end_date, d.capacity, d.seats_taken,
           d.capacity - d.seats_taken AS seats_left, d.adult_price, d.child_price, d.status
    FROM departures d
    WHERE d.tour_id = @tour_id
    ORDER BY d.start_date DESC;
END;
GO

-- Ngày về tự tính từ ngày đi và số ngày của tour.
CREATE OR ALTER PROCEDURE sp_departure_create
(@departure_id  VARCHAR(50),
 @tour_id       VARCHAR(50),
 @start_date    DATE,
 @capacity      INT,
 @adult_price   DECIMAL(12,0),
 @child_price   DECIMAL(12,0)
)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM tours WHERE tour_id = @tour_id AND is_template = 0)
    BEGIN
        SELECT N'Không tìm thấy tour, hoặc đây là tour mẫu nên không có chuyến.';
        RETURN;
    END;
    IF @start_date <= CAST(GETDATE() AS DATE)
    BEGIN
        SELECT N'Ngày đi phải sau ngày hôm nay.';
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM departures WHERE tour_id = @tour_id AND start_date = @start_date)
    BEGIN
        SELECT N'Tour đã có chuyến đi ngày này.';
        RETURN;
    END;

    INSERT INTO departures (departure_id, tour_id, start_date, end_date, capacity, adult_price, child_price)
    SELECT @departure_id, t.tour_id, @start_date, DATEADD(DAY, t.duration_days - 1, @start_date), @capacity, @adult_price, @child_price
    FROM tours t
    WHERE t.tour_id = @tour_id;
    SELECT '';
END;
GO

-- Đổi giá không ảnh hưởng booking cũ, vì booking đã lưu đơn giá lúc đặt.
CREATE OR ALTER PROCEDURE sp_departure_update
(@departure_id  VARCHAR(50),
 @start_date    DATE,
 @capacity      INT,
 @adult_price   DECIMAL(12,0),
 @child_price   DECIMAL(12,0)
)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM departures
                   WHERE departure_id = @departure_id AND status IN ('Open', 'Closed') AND start_date > CAST(GETDATE() AS DATE))
    BEGIN
        SELECT N'Không tìm thấy chuyến, hoặc chuyến đã khởi hành hay đã hủy nên không sửa được.';
        RETURN;
    END;
    IF @start_date <= CAST(GETDATE() AS DATE)
    BEGIN
        SELECT N'Ngày đi phải sau ngày hôm nay.';
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM departures WHERE departure_id = @departure_id AND start_date <> @start_date)
       AND EXISTS (SELECT 1 FROM bookings WHERE departure_id = @departure_id)
    BEGIN
        SELECT N'Chuyến đã có người đặt nên không đổi được ngày đi.';
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM departures d JOIN departures o ON o.tour_id = d.tour_id AND o.departure_id <> d.departure_id
               WHERE d.departure_id = @departure_id AND o.start_date = @start_date)
    BEGIN
        SELECT N'Tour đã có chuyến đi ngày này.';
        RETURN;
    END;

    -- Kiểm tra số chỗ ngay trong câu UPDATE, phòng khi có người vừa đặt thêm
    UPDATE departures
    SET start_date = @start_date,
        end_date = DATEADD(DAY, (SELECT t.duration_days - 1 FROM tours t WHERE t.tour_id = departures.tour_id), @start_date),
        capacity = @capacity, adult_price = @adult_price, child_price = @child_price
    WHERE departure_id = @departure_id AND seats_taken <= @capacity;
    IF @@ROWCOUNT = 0
    BEGIN
        SELECT N'Số chỗ mới ít hơn số chỗ đã có người đặt.';
        RETURN;
    END;
    SELECT '';
END;
GO

-- Open: nhận khách. Closed: tạm ngừng nhận khách, booking đã có vẫn giữ nguyên.
CREATE OR ALTER PROCEDURE sp_departure_set_status
(@departure_id  VARCHAR(50),
 @status        VARCHAR(20)
)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM departures
                   WHERE departure_id = @departure_id AND status IN ('Open', 'Closed') AND start_date > CAST(GETDATE() AS DATE))
    BEGIN
        SELECT N'Không tìm thấy chuyến, hoặc chuyến đã khởi hành hay đã hủy nên không đổi được.';
        RETURN;
    END;

    UPDATE departures SET status = @status WHERE departure_id = @departure_id;
    SELECT '';
END;
GO

CREATE OR ALTER PROCEDURE sp_departure_delete
(@departure_id VARCHAR(50))
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM bookings WHERE departure_id = @departure_id)
    BEGIN
        SELECT N'Chuyến đã có người đặt nên không xóa được. Bạn có thể ngừng nhận khách.';
        RETURN;
    END;

    DELETE FROM departures WHERE departure_id = @departure_id;
    IF @@ROWCOUNT = 0
    BEGIN
        SELECT N'Không tìm thấy chuyến.';
        RETURN;
    END;
    SELECT '';
END;
GO

/* ------------------------- Trang khách (mục 4.1, 4.2, 4.4) ------------------------- */
DROP PROCEDURE IF EXISTS sp_tour_get_open;   -- bản cũ, đã thay bằng sp_tour_search_public
GO

-- Chỉ tính các chuyến đang nhận khách, chưa khởi hành và khớp điều kiện lọc.
CREATE OR ALTER PROCEDURE sp_tour_search_public
(@page_index  INT,
 @page_size   INT,
 @keyword     VARCHAR(200),    -- đã viết thường, bỏ dấu
 @price_from  DECIMAL(12,0),
 @price_to    DECIMAL(12,0),
 @start_from  DATE,
 @sort        VARCHAR(20)      -- price_asc, price_desc; khác thì theo ngày đi gần nhất
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.tour_id, t.tour_name, t.location, t.duration_days,
           (SELECT MIN(i.image_url) FROM tour_images i WHERE i.tour_id = t.tour_id AND i.sort_order = 0) AS cover_url,
           MIN(d.adult_price) AS price_from,
           MIN(d.start_date) AS next_start_date,
           SUM(d.capacity - d.seats_taken) AS seats_left,
           COUNT_BIG(*) OVER () AS RecordCount
    FROM tours t
    JOIN departures d ON d.tour_id = t.tour_id
    WHERE t.status = 'Published' AND t.is_template = 0
      AND d.status = 'Open' AND d.start_date > CAST(GETDATE() AS DATE)
      AND (@keyword = '' OR t.search_text LIKE '%' + @keyword + '%')
      AND (@price_from IS NULL OR d.adult_price >= @price_from)
      AND (@price_to IS NULL OR d.adult_price <= @price_to)
      AND (@start_from IS NULL OR d.start_date >= @start_from)
    GROUP BY t.tour_id, t.tour_name, t.location, t.duration_days
    ORDER BY CASE WHEN @sort = 'price_asc' THEN MIN(d.adult_price) END,
             CASE WHEN @sort = 'price_desc' THEN MIN(d.adult_price) END DESC,
             MIN(d.start_date), t.tour_name
    OFFSET (@page_index - 1) * @page_size ROWS FETCH NEXT @page_size ROWS ONLY;
END;
GO

-- Trang chi tiết cho khách: chỉ tour đang mở bán, chuyến còn nhận khách và đánh giá đã duyệt.
CREATE OR ALTER PROCEDURE sp_tour_get_public
(@tour_id VARCHAR(50))
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.tour_id, t.tour_name, t.location, t.description, t.duration_days, t.latitude, t.longitude,
           (SELECT AVG(CAST(r.rating AS DECIMAL(4,2)))
            FROM reviews r JOIN bookings b ON b.booking_id = r.booking_id JOIN departures d ON d.departure_id = b.departure_id
            WHERE d.tour_id = t.tour_id AND r.status = 'Approved') AS average_rating,
           (SELECT COUNT(*)
            FROM reviews r JOIN bookings b ON b.booking_id = r.booking_id JOIN departures d ON d.departure_id = b.departure_id
            WHERE d.tour_id = t.tour_id AND r.status = 'Approved') AS review_count,
           (SELECT i.image_url
            FROM tour_images i
            WHERE i.tour_id = t.tour_id
            ORDER BY i.sort_order
            FOR JSON PATH) AS listjson_images,
           (SELECT l.day_number, l.title, l.activities, l.place_name, l.latitude, l.longitude
            FROM itineraries l
            WHERE l.tour_id = t.tour_id
            ORDER BY l.day_number
            FOR JSON PATH) AS listjson_itineraries,
           (SELECT d.departure_id, d.start_date, d.end_date, d.adult_price, d.child_price, d.capacity - d.seats_taken AS seats_left
            FROM departures d
            WHERE d.tour_id = t.tour_id AND d.status = 'Open' AND d.start_date > CAST(GETDATE() AS DATE)
            ORDER BY d.start_date
            FOR JSON PATH) AS listjson_departures,
           (SELECT u.full_name, r.rating, r.comment, r.reply, r.created_at
            FROM reviews r
            JOIN bookings b ON b.booking_id = r.booking_id
            JOIN departures d ON d.departure_id = b.departure_id
            JOIN customers c ON c.customer_id = b.customer_id
            JOIN users u ON u.user_id = c.user_id
            WHERE d.tour_id = t.tour_id AND r.status = 'Approved'
            ORDER BY r.created_at DESC
            OFFSET 0 ROWS FETCH NEXT 20 ROWS ONLY
            FOR JSON PATH) AS listjson_reviews
    FROM tours t
    WHERE t.tour_id = @tour_id AND t.status = 'Published' AND t.is_template = 0;
END;
GO
PRINT N'Đã tạo xong các thủ tục.';
GO
