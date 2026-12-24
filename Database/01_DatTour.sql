/* =====================================================================
   HỆ THỐNG QUẢN LÝ ĐẶT TOUR DU LỊCH
   File 1: tạo CSDL DatTour, 13 bảng và dữ liệu mẫu. CHỈ CHẠY MỘT LẦN.
   Chạy xong file này thì chạy tiếp 02_ThuTuc.sql.

   Tài khoản thử (chỉ dùng trên máy phát triển), mật khẩu chung: Tour@123
     admin@tour.test  - Admin
     staff@tour.test  - Nhân viên
     an@tour.test, binh@tour.test, chi@tour.test - Khách hàng
   ===================================================================== */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF DB_ID(N'DatTour') IS NULL CREATE DATABASE DatTour;
GO
USE DatTour;
GO

/* ------------------------- Tài khoản, khách hàng ------------------------- */
CREATE TABLE users (
    user_id        VARCHAR(50)    NOT NULL,
    email          NVARCHAR(150)  NOT NULL,
    password_hash  VARCHAR(100)   NOT NULL,   -- bcrypt, không lưu mật khẩu gốc
    full_name      NVARCHAR(100)  NOT NULL,
    phone          VARCHAR(15)    NULL,
    role           VARCHAR(20)    NOT NULL,
    is_locked      BIT            NOT NULL CONSTRAINT DF_users_is_locked DEFAULT (0),
    created_at     DATETIME       NOT NULL CONSTRAINT DF_users_created_at DEFAULT (GETDATE()),
    CONSTRAINT PK_users PRIMARY KEY (user_id),
    CONSTRAINT UQ_users_email UNIQUE (email),
    CONSTRAINT CK_users_role CHECK (role IN ('Customer', 'Staff', 'Admin'))
);
GO
CREATE TABLE customers (
    customer_id  VARCHAR(50)    NOT NULL,
    user_id      VARCHAR(50)    NOT NULL,
    address      NVARCHAR(250)  NULL,
    created_at   DATETIME       NOT NULL CONSTRAINT DF_customers_created_at DEFAULT (GETDATE()),
    CONSTRAINT PK_customers PRIMARY KEY (customer_id),
    CONSTRAINT UQ_customers_user UNIQUE (user_id),
    CONSTRAINT FK_customers_users FOREIGN KEY (user_id) REFERENCES users (user_id)
);
GO

/* ------------------------- Tour, lịch trình, chuyến ------------------------- */
CREATE TABLE tours (
    tour_id           VARCHAR(50)    NOT NULL,
    tour_code         VARCHAR(20)    NOT NULL,
    tour_name         NVARCHAR(200)  NOT NULL,
    location          NVARCHAR(150)  NOT NULL,
    search_text       VARCHAR(400)   NOT NULL,  -- tên + địa điểm viết thường, bỏ dấu, để tìm kiếm
    description       NVARCHAR(MAX)  NULL,
    duration_days     INT            NOT NULL,
    default_capacity  INT            NOT NULL,
    latitude          DECIMAL(9,6)   NULL,
    longitude         DECIMAL(9,6)   NULL,
    status            VARCHAR(20)    NOT NULL CONSTRAINT DF_tours_status DEFAULT ('Draft'),
    is_template       BIT            NOT NULL CONSTRAINT DF_tours_is_template DEFAULT (0),
    cloned_from_id    VARCHAR(50)    NULL,
    created_by        VARCHAR(50)    NOT NULL,
    created_at        DATETIME       NOT NULL CONSTRAINT DF_tours_created_at DEFAULT (GETDATE()),
    CONSTRAINT PK_tours PRIMARY KEY (tour_id),
    CONSTRAINT UQ_tours_code UNIQUE (tour_code),
    CONSTRAINT FK_tours_cloned_from FOREIGN KEY (cloned_from_id) REFERENCES tours (tour_id),
    CONSTRAINT FK_tours_users FOREIGN KEY (created_by) REFERENCES users (user_id),
    CONSTRAINT CK_tours_duration CHECK (duration_days BETWEEN 1 AND 60),
    CONSTRAINT CK_tours_capacity CHECK (default_capacity > 0),
    CONSTRAINT CK_tours_status CHECK (status IN ('Draft', 'Published', 'Hidden')),
    CONSTRAINT CK_tours_template CHECK (is_template = 0 OR status <> 'Published')
);
GO
CREATE TABLE tour_images (
    image_id    VARCHAR(50)    NOT NULL,
    tour_id     VARCHAR(50)    NOT NULL,
    image_url   NVARCHAR(500)  NOT NULL,
    sort_order  INT            NOT NULL CONSTRAINT DF_tour_images_sort DEFAULT (0),  -- 0 là ảnh bìa
    CONSTRAINT PK_tour_images PRIMARY KEY (image_id),
    CONSTRAINT FK_tour_images_tours FOREIGN KEY (tour_id) REFERENCES tours (tour_id) ON DELETE CASCADE
);
GO
CREATE TABLE itineraries (
    itinerary_id  VARCHAR(50)    NOT NULL,
    tour_id       VARCHAR(50)    NOT NULL,
    day_number    INT            NOT NULL,
    title         NVARCHAR(200)  NOT NULL,
    activities    NVARCHAR(MAX)  NOT NULL,
    place_name    NVARCHAR(150)  NULL,
    latitude      DECIMAL(9,6)   NULL,
    longitude     DECIMAL(9,6)   NULL,
    CONSTRAINT PK_itineraries PRIMARY KEY (itinerary_id),
    CONSTRAINT UQ_itineraries_day UNIQUE (tour_id, day_number),
    CONSTRAINT FK_itineraries_tours FOREIGN KEY (tour_id) REFERENCES tours (tour_id) ON DELETE CASCADE,
    CONSTRAINT CK_itineraries_day CHECK (day_number >= 1)
);
GO
CREATE TABLE departures (
    departure_id  VARCHAR(50)    NOT NULL,
    tour_id       VARCHAR(50)    NOT NULL,
    start_date    DATE           NOT NULL,
    end_date      DATE           NOT NULL,
    capacity      INT            NOT NULL,
    seats_taken   INT            NOT NULL CONSTRAINT DF_departures_seats DEFAULT (0),  -- đang giữ + đã bán
    adult_price   DECIMAL(12,0)  NOT NULL,
    child_price   DECIMAL(12,0)  NOT NULL,
    status        VARCHAR(20)    NOT NULL CONSTRAINT DF_departures_status DEFAULT ('Open'),
    CONSTRAINT PK_departures PRIMARY KEY (departure_id),
    CONSTRAINT UQ_departures_date UNIQUE (tour_id, start_date),
    CONSTRAINT FK_departures_tours FOREIGN KEY (tour_id) REFERENCES tours (tour_id),
    CONSTRAINT CK_departures_dates CHECK (end_date >= start_date),
    CONSTRAINT CK_departures_seats CHECK (seats_taken >= 0 AND seats_taken <= capacity),
    CONSTRAINT CK_departures_price CHECK (adult_price > 0 AND child_price >= 0),
    CONSTRAINT CK_departures_status CHECK (status IN ('Open', 'Closed', 'Cancelled', 'Completed'))
);
GO

/* ------------------------- Đặt tour, đánh giá ------------------------- */
CREATE TABLE refund_policies (
    policy_id        VARCHAR(50)  NOT NULL,
    min_days_before  INT          NOT NULL,   -- áp dụng khi còn từ ngần này ngày trở lên
    refund_percent   INT          NOT NULL,
    CONSTRAINT PK_refund_policies PRIMARY KEY (policy_id),
    CONSTRAINT UQ_refund_policies_days UNIQUE (min_days_before),
    CONSTRAINT CK_refund_policies_days CHECK (min_days_before >= 0),
    CONSTRAINT CK_refund_policies_percent CHECK (refund_percent BETWEEN 0 AND 100)
);
GO
CREATE TABLE bookings (
    booking_id       VARCHAR(50)    NOT NULL,
    booking_code     VARCHAR(20)    NOT NULL,
    customer_id      VARCHAR(50)    NOT NULL,
    departure_id     VARCHAR(50)    NOT NULL,
    adults           INT            NOT NULL,
    children         INT            NOT NULL CONSTRAINT DF_bookings_children DEFAULT (0),
    infants          INT            NOT NULL CONSTRAINT DF_bookings_infants DEFAULT (0),  -- dưới 2 tuổi, không tính chỗ
    adult_price      DECIMAL(12,0)  NOT NULL,   -- đơn giá chụp lại lúc đặt
    child_price      DECIMAL(12,0)  NOT NULL,
    total_amount     AS (CAST(adults * adult_price + children * child_price AS DECIMAL(18,0))) PERSISTED,
    contact_name     NVARCHAR(100)  NOT NULL,
    contact_phone    VARCHAR(15)    NOT NULL,
    contact_email    NVARCHAR(150)  NOT NULL,
    note             NVARCHAR(500)  NULL,
    status           VARCHAR(20)    NOT NULL CONSTRAINT DF_bookings_status DEFAULT ('PendingPayment'),
    hold_expires_at  DATETIME       NOT NULL,
    paid_at          DATETIME       NULL,
    cancelled_at     DATETIME       NULL,
    cancel_reason    NVARCHAR(500)  NULL,
    refund_percent   INT            NULL,
    refund_amount    DECIMAL(18,0)  NULL,
    created_at       DATETIME       NOT NULL CONSTRAINT DF_bookings_created_at DEFAULT (GETDATE()),
    CONSTRAINT PK_bookings PRIMARY KEY (booking_id),
    CONSTRAINT UQ_bookings_code UNIQUE (booking_code),
    CONSTRAINT FK_bookings_customers FOREIGN KEY (customer_id) REFERENCES customers (customer_id),
    CONSTRAINT FK_bookings_departures FOREIGN KEY (departure_id) REFERENCES departures (departure_id),
    CONSTRAINT CK_bookings_people CHECK (adults >= 1 AND children >= 0 AND infants >= 0),
    CONSTRAINT CK_bookings_refund CHECK (refund_percent BETWEEN 0 AND 100 AND refund_amount >= 0),
    CONSTRAINT CK_bookings_status CHECK (status IN
        ('PendingPayment', 'Paid', 'Completed', 'Expired', 'RefundPending', 'Cancelled'))
);
CREATE INDEX IX_bookings_customer ON bookings (customer_id, created_at);
CREATE INDEX IX_bookings_status ON bookings (status, hold_expires_at);
CREATE INDEX IX_bookings_departure ON bookings (departure_id, status);
GO
CREATE TABLE booking_status_history (
    history_id   INT IDENTITY(1,1) NOT NULL,
    booking_id   VARCHAR(50)    NOT NULL,
    from_status  VARCHAR(20)    NULL,
    to_status    VARCHAR(20)    NOT NULL,
    changed_by   VARCHAR(50)    NULL,          -- NULL là hệ thống tự chuyển
    note         NVARCHAR(300)  NULL,
    changed_at   DATETIME       NOT NULL CONSTRAINT DF_booking_status_history_at DEFAULT (GETDATE()),
    CONSTRAINT PK_booking_status_history PRIMARY KEY (history_id),
    CONSTRAINT FK_booking_status_history_bookings FOREIGN KEY (booking_id) REFERENCES bookings (booking_id),
    CONSTRAINT FK_booking_status_history_users FOREIGN KEY (changed_by) REFERENCES users (user_id)
);
GO
CREATE TABLE reviews (
    review_id   VARCHAR(50)     NOT NULL,
    booking_id  VARCHAR(50)     NOT NULL,
    rating      INT             NOT NULL,
    comment     NVARCHAR(1000)  NULL,
    status      VARCHAR(20)     NOT NULL CONSTRAINT DF_reviews_status DEFAULT ('Pending'),
    reply       NVARCHAR(1000)  NULL,
    replied_by  VARCHAR(50)     NULL,
    replied_at  DATETIME        NULL,
    created_at  DATETIME        NOT NULL CONSTRAINT DF_reviews_created_at DEFAULT (GETDATE()),
    CONSTRAINT PK_reviews PRIMARY KEY (review_id),
    CONSTRAINT UQ_reviews_booking UNIQUE (booking_id),
    CONSTRAINT FK_reviews_bookings FOREIGN KEY (booking_id) REFERENCES bookings (booking_id),
    CONSTRAINT FK_reviews_users FOREIGN KEY (replied_by) REFERENCES users (user_id),
    CONSTRAINT CK_reviews_rating CHECK (rating BETWEEN 1 AND 5),
    CONSTRAINT CK_reviews_status CHECK (status IN ('Pending', 'Approved', 'Hidden'))
);
GO

/* ------------------------- Thanh toán, hóa đơn, hoàn tiền ------------------------- */
CREATE TABLE payments (
    payment_id       VARCHAR(50)    NOT NULL,
    booking_id       VARCHAR(50)    NOT NULL,
    txn_ref          VARCHAR(40)    NOT NULL,   -- mã mình gửi sang cổng
    amount           DECIMAL(18,0)  NOT NULL,
    provider         VARCHAR(20)    NOT NULL,
    provider_txn_no  VARCHAR(50)    NULL,       -- mã cổng trả về
    status           VARCHAR(20)    NOT NULL CONSTRAINT DF_payments_status DEFAULT ('Pending'),
    raw_response     NVARCHAR(MAX)  NULL,
    created_at       DATETIME       NOT NULL CONSTRAINT DF_payments_created_at DEFAULT (GETDATE()),
    paid_at          DATETIME       NULL,
    CONSTRAINT PK_payments PRIMARY KEY (payment_id),
    CONSTRAINT UQ_payments_txn_ref UNIQUE (txn_ref),
    CONSTRAINT FK_payments_bookings FOREIGN KEY (booking_id) REFERENCES bookings (booking_id),
    CONSTRAINT CK_payments_amount CHECK (amount > 0),
    CONSTRAINT CK_payments_status CHECK (status IN ('Pending', 'Success', 'Failed'))
);
CREATE UNIQUE INDEX UX_payments_provider_txn ON payments (provider, provider_txn_no) WHERE provider_txn_no IS NOT NULL;
GO
CREATE TABLE invoices (
    invoice_id       VARCHAR(50)    NOT NULL,
    invoice_no       VARCHAR(20)    NOT NULL,
    booking_id       VARCHAR(50)    NOT NULL,
    payment_id       VARCHAR(50)    NOT NULL,
    amount           DECIMAL(18,0)  NOT NULL,
    refunded_amount  DECIMAL(18,0)  NOT NULL CONSTRAINT DF_invoices_refunded DEFAULT (0),
    status           VARCHAR(20)    NOT NULL CONSTRAINT DF_invoices_status DEFAULT ('Paid'),
    issued_at        DATETIME       NOT NULL CONSTRAINT DF_invoices_issued_at DEFAULT (GETDATE()),
    CONSTRAINT PK_invoices PRIMARY KEY (invoice_id),
    CONSTRAINT UQ_invoices_no UNIQUE (invoice_no),
    CONSTRAINT UQ_invoices_booking UNIQUE (booking_id),
    CONSTRAINT UQ_invoices_payment UNIQUE (payment_id),
    CONSTRAINT FK_invoices_bookings FOREIGN KEY (booking_id) REFERENCES bookings (booking_id),
    CONSTRAINT FK_invoices_payments FOREIGN KEY (payment_id) REFERENCES payments (payment_id),
    CONSTRAINT CK_invoices_amount CHECK (amount > 0 AND refunded_amount >= 0 AND refunded_amount <= amount),
    CONSTRAINT CK_invoices_status CHECK (status IN ('Paid', 'PartiallyRefunded', 'Refunded'))
);
GO
CREATE TABLE refunds (
    refund_id       VARCHAR(50)    NOT NULL,
    payment_id      VARCHAR(50)    NOT NULL,
    refund_percent  INT            NOT NULL,
    amount          DECIMAL(18,0)  NOT NULL,
    reason          NVARCHAR(500)  NULL,
    status          VARCHAR(20)    NOT NULL CONSTRAINT DF_refunds_status DEFAULT ('Pending'),
    processed_by    VARCHAR(50)    NULL,
    created_at      DATETIME       NOT NULL CONSTRAINT DF_refunds_created_at DEFAULT (GETDATE()),
    processed_at    DATETIME       NULL,
    CONSTRAINT PK_refunds PRIMARY KEY (refund_id),
    CONSTRAINT UQ_refunds_payment UNIQUE (payment_id),
    CONSTRAINT FK_refunds_payments FOREIGN KEY (payment_id) REFERENCES payments (payment_id),
    CONSTRAINT FK_refunds_users FOREIGN KEY (processed_by) REFERENCES users (user_id),
    CONSTRAINT CK_refunds_percent CHECK (refund_percent BETWEEN 1 AND 100),
    CONSTRAINT CK_refunds_amount CHECK (amount > 0),
    CONSTRAINT CK_refunds_status CHECK (status IN ('Pending', 'Success', 'Failed'))
);
GO

/* =========================== DỮ LIỆU MẪU =========================== */
INSERT INTO users (user_id, email, password_hash, full_name, phone, role) VALUES
('U01', N'admin@tour.test', '$2a$11$vgbisYLvUdmWz5CuMWM5NeC.Byj.inFA.9CdQIo17Dvl.rE6EU0WK', N'Quản trị viên', '0900000001', 'Admin'),
('U02', N'staff@tour.test', '$2a$11$vgbisYLvUdmWz5CuMWM5NeC.Byj.inFA.9CdQIo17Dvl.rE6EU0WK', N'Nhân viên điều hành', '0900000002', 'Staff'),
('U03', N'an@tour.test', '$2a$11$vgbisYLvUdmWz5CuMWM5NeC.Byj.inFA.9CdQIo17Dvl.rE6EU0WK', N'Khách An', '0900000003', 'Customer'),
('U04', N'binh@tour.test', '$2a$11$vgbisYLvUdmWz5CuMWM5NeC.Byj.inFA.9CdQIo17Dvl.rE6EU0WK', N'Khách Bình', '0900000004', 'Customer'),
('U05', N'chi@tour.test', '$2a$11$vgbisYLvUdmWz5CuMWM5NeC.Byj.inFA.9CdQIo17Dvl.rE6EU0WK', N'Khách Chi', '0900000005', 'Customer');
INSERT INTO customers (customer_id, user_id, address) VALUES
('U03', 'U03', N'Hưng Yên'), ('U04', 'U04', N'Hà Nội'), ('U05', 'U05', N'Hải Dương');
GO
INSERT INTO tours (tour_id, tour_code, tour_name, location, search_text, description, duration_days, default_capacity, latitude, longitude, status, is_template, created_by) VALUES
('T01', 'DN-HA-4N', N'Đà Nẵng - Hội An 4 ngày', N'Đà Nẵng', 'da nang - hoi an 4 ngay da nang', N'Biển Mỹ Khê, Bà Nà và phố cổ Hội An.', 4, 20, 16.054400, 108.202200, 'Published', 0, 'U02'),
('T02', 'HL-2N', N'Du thuyền Hạ Long 2 ngày', N'Quảng Ninh', 'du thuyen ha long 2 ngay quang ninh', N'Ngủ đêm trên vịnh, thăm hang động và chèo kayak.', 2, 15, 20.910100, 107.183900, 'Published', 0, 'U02'),
('T03', 'SP-3N', N'Sa Pa - Fansipan 3 ngày', N'Lào Cai', 'sa pa - fansipan 3 ngay lao cai', N'Bản Cát Cát, cáp treo Fansipan và chợ Sa Pa.', 3, 18, 22.336400, 103.843800, 'Published', 0, 'U02'),
('T04', 'PQ-4N', N'Phú Quốc nghỉ dưỡng 4 ngày', N'Phú Quốc', 'phu quoc nghi duong 4 ngay phu quoc', N'Bãi Sao, tour đảo phía nam và ngắm hoàng hôn.', 4, 25, 10.289900, 103.984000, 'Published', 0, 'U02'),
('T05', 'MAU-BIEN-3N', N'Mẫu tour biển 3 ngày', N'Chưa chọn', 'mau tour bien 3 ngay chua chon', N'Khung lịch trình để nhân bản cho các tour biển.', 3, 20, NULL, NULL, 'Draft', 1, 'U02');
GO
INSERT INTO tour_images (image_id, tour_id, image_url, sort_order) VALUES
('A01', 'T01', N'/images/tours/da-nang.jpg', 0),
('A02', 'T02', N'/images/tours/ha-long.jpg', 0),
('A03', 'T03', N'/images/tours/sa-pa.jpg', 0),
('A04', 'T04', N'/images/tours/phu-quoc.jpg', 0);
GO
INSERT INTO itineraries (itinerary_id, tour_id, day_number, title, activities, place_name, latitude, longitude) VALUES
('L11', 'T01', 1, N'Đón khách, biển Mỹ Khê', N'Đón tại sân bay, nhận phòng, tắm biển, ăn tối hải sản.', N'Biển Mỹ Khê', 16.061000, 108.246000),
('L12', 'T01', 2, N'Bà Nà Hills', N'Đi cáp treo, tham quan Cầu Vàng, ăn trưa buffet.', N'Bà Nà Hills', 15.995000, 107.996000),
('L13', 'T01', 3, N'Phố cổ Hội An', N'Tham quan phố cổ, chùa Cầu, thả đèn hoa đăng.', N'Phố cổ Hội An', 15.880100, 108.338000),
('L14', 'T01', 4, N'Mua sắm, tiễn khách', N'Chợ Hàn, ra sân bay.', N'Chợ Hàn', 16.068000, 108.224000),
('L21', 'T02', 1, N'Lên du thuyền', N'Nhận phòng, thăm hang Sửng Sốt, chèo kayak.', N'Vịnh Hạ Long', 20.910100, 107.183900),
('L22', 'T02', 2, N'Ngắm bình minh, về bến', N'Tập thái cực quyền, ăn trưa, trả phòng.', N'Cảng tàu Tuần Châu', 20.930000, 106.990000),
('L31', 'T03', 1, N'Hà Nội - Sa Pa', N'Di chuyển bằng xe giường nằm, dạo thị trấn.', N'Thị trấn Sa Pa', 22.336400, 103.843800),
('L32', 'T03', 2, N'Chinh phục Fansipan', N'Đi cáp treo, tham quan đỉnh Fansipan.', N'Đỉnh Fansipan', 22.303300, 103.775000),
('L33', 'T03', 3, N'Bản Cát Cát, về Hà Nội', N'Thăm bản, mua đặc sản, lên xe về.', N'Bản Cát Cát', 22.329000, 103.832000),
('L41', 'T04', 1, N'Đón khách, chợ đêm', N'Đón tại sân bay, nhận phòng, dạo chợ đêm.', N'Dương Đông', 10.217000, 103.959000),
('L42', 'T04', 2, N'Tour đảo phía nam', N'Đi cano, lặn ngắm san hô, ăn trưa trên đảo.', N'Quần đảo An Thới', 9.980000, 104.010000),
('L43', 'T04', 3, N'Bãi Sao', N'Tắm biển, thăm nhà thùng nước mắm, ngắm hoàng hôn.', N'Bãi Sao', 10.057000, 104.037000),
('L44', 'T04', 4, N'Tự do, tiễn khách', N'Mua đặc sản, ra sân bay.', N'Sân bay Phú Quốc', 10.170000, 103.993000),
('L51', 'T05', 1, N'Đón khách, nhận phòng', N'Đón khách, nhận phòng, tắm biển.', NULL, NULL, NULL),
('L52', 'T05', 2, N'Tham quan điểm chính', N'Đi điểm tham quan chính của tour.', NULL, NULL, NULL),
('L53', 'T05', 3, N'Tự do, tiễn khách', N'Mua sắm, trả phòng, tiễn khách.', NULL, NULL, NULL);
GO
-- Chuyến D04 chỉ còn đúng 1 chỗ, dùng để thử hai người cùng đặt chỗ cuối.
INSERT INTO departures (departure_id, tour_id, start_date, end_date, capacity, seats_taken, adult_price, child_price, status) VALUES
('D01', 'T01', '20261201', '20261204', 20, 3, 3000000, 2000000, 'Completed'),
('D02', 'T01', '20270120', '20270123', 20, 2, 3000000, 2000000, 'Open'),
('D03', 'T02', '20270110', '20270111', 15, 0, 1800000, 1200000, 'Open'),
('D04', 'T03', '20270205', '20270207', 2, 1, 2500000, 1700000, 'Open'),
('D05', 'T04', '20270115', '20270118', 25, 0, 4500000, 3200000, 'Open'),
('D06', 'T02', '20261212', '20261213', 15, 2, 1800000, 1200000, 'Completed');
GO
INSERT INTO refund_policies (policy_id, min_days_before, refund_percent) VALUES
('P01', 15, 90),
('P02', 7, 50),
('P03', 3, 30),
('P04', 0, 0);
GO
INSERT INTO bookings (booking_id, booking_code, customer_id, departure_id, adults, children, adult_price, child_price, contact_name, contact_phone, contact_email, status, hold_expires_at, paid_at, cancelled_at, cancel_reason, refund_percent, refund_amount, created_at) VALUES
('B01', 'BK20261115001', 'U03', 'D01', 2, 1, 3000000, 2000000, N'Khách An', '0900000003', N'an@tour.test', 'Completed', '2026-11-15T09:15:00', '2026-11-15T09:05:00', NULL, NULL, NULL, NULL, '2026-11-15T09:00:00'),
('B02', 'BK20261201001', 'U04', 'D06', 2, 0, 1800000, 1200000, N'Khách Bình', '0900000004', N'binh@tour.test', 'Completed', '2026-12-01T10:15:00', '2026-12-01T10:04:00', NULL, NULL, NULL, NULL, '2026-12-01T10:00:00'),
('B03', 'BK20261210001', 'U04', 'D03', 2, 1, 1800000, 1200000, N'Khách Bình', '0900000004', N'binh@tour.test', 'Cancelled', '2026-12-10T08:45:00', '2026-12-10T08:36:00', '2026-12-20T09:00:00', N'Trùng lịch công tác', 90, 4320000, '2026-12-10T08:30:00'),
('B04', 'BK20261218001', 'U05', 'D02', 1, 1, 3000000, 2000000, N'Khách Chi', '0900000005', N'chi@tour.test', 'Expired', '2026-12-18T14:15:00', NULL, NULL, NULL, NULL, NULL, '2026-12-18T14:00:00'),
('B05', 'BK20261220001', 'U03', 'D02', 2, 0, 3000000, 2000000, N'Khách An', '0900000003', N'an@tour.test', 'Paid', '2026-12-20T11:15:00', '2026-12-20T11:03:00', NULL, NULL, NULL, NULL, '2026-12-20T11:00:00'),
('B06', 'BK20261222001', 'U05', 'D05', 1, 0, 4500000, 3200000, N'Khách Chi', '0900000005', N'chi@tour.test', 'RefundPending', '2026-12-22T15:15:00', '2026-12-22T15:06:00', '2026-12-23T10:00:00', N'Thay đổi kế hoạch', 90, 4050000, '2026-12-22T15:00:00'),
('B07', 'BK20261224001', 'U05', 'D04', 1, 0, 2500000, 1700000, N'Khách Chi', '0900000005', N'chi@tour.test', 'PendingPayment', DATEADD(MINUTE, 15, GETDATE()), NULL, NULL, NULL, NULL, NULL, GETDATE());
GO
INSERT INTO booking_status_history (booking_id, from_status, to_status, changed_by, note, changed_at) VALUES
('B01', NULL, 'PendingPayment', 'U03', NULL, '2026-11-15T09:00:00'),
('B01', 'PendingPayment', 'Paid', NULL, NULL, '2026-11-15T09:05:00'),
('B01', 'Paid', 'Completed', NULL, N'Tour kết thúc', '2026-12-05T00:00:00'),
('B02', NULL, 'PendingPayment', 'U04', NULL, '2026-12-01T10:00:00'),
('B02', 'PendingPayment', 'Paid', NULL, NULL, '2026-12-01T10:04:00'),
('B02', 'Paid', 'Completed', NULL, N'Tour kết thúc', '2026-12-14T00:00:00'),
('B03', NULL, 'PendingPayment', 'U04', NULL, '2026-12-10T08:30:00'),
('B03', 'PendingPayment', 'Paid', NULL, NULL, '2026-12-10T08:36:00'),
('B03', 'Paid', 'RefundPending', 'U04', N'Hủy trước 21 ngày, hoàn 90%', '2026-12-20T09:00:00'),
('B03', 'RefundPending', 'Cancelled', 'U02', N'Đã hoàn tiền', '2026-12-21T09:00:00'),
('B04', NULL, 'PendingPayment', 'U05', NULL, '2026-12-18T14:00:00'),
('B04', 'PendingPayment', 'Expired', NULL, N'Quá 15 phút', '2026-12-18T14:15:00'),
('B05', NULL, 'PendingPayment', 'U03', NULL, '2026-12-20T11:00:00'),
('B05', 'PendingPayment', 'Paid', NULL, NULL, '2026-12-20T11:03:00'),
('B06', NULL, 'PendingPayment', 'U05', NULL, '2026-12-22T15:00:00'),
('B06', 'PendingPayment', 'Paid', NULL, NULL, '2026-12-22T15:06:00'),
('B06', 'Paid', 'RefundPending', 'U05', N'Hủy trước 23 ngày, hoàn 90%', '2026-12-23T10:00:00'),
('B07', NULL, 'PendingPayment', 'U05', NULL, GETDATE());
GO
INSERT INTO reviews (review_id, booking_id, rating, comment, status, reply, replied_by, replied_at, created_at) VALUES
('R01', 'B01', 5, N'[Dữ liệu mẫu] Lịch trình hợp lý, hướng dẫn viên nhiệt tình.', 'Approved', N'[Dữ liệu mẫu] Cảm ơn bạn đã đồng hành cùng chúng tôi.', 'U02', '2026-12-06T09:00:00', '2026-12-05T16:00:00'),
('R02', 'B02', 4, N'[Dữ liệu mẫu] Du thuyền đẹp, bữa tối hơi muộn.', 'Pending', NULL, NULL, NULL, '2026-12-15T17:00:00');
GO
INSERT INTO payments (payment_id, booking_id, txn_ref, amount, provider, provider_txn_no, status, created_at, paid_at) VALUES
('TT01', 'B01', 'BK20261115001-1', 8000000, 'Sandbox', 'SBX0001', 'Success', '2026-11-15T09:01:00', '2026-11-15T09:05:00'),
('TT02', 'B02', 'BK20261201001-1', 3600000, 'Sandbox', 'SBX0002', 'Success', '2026-12-01T10:01:00', '2026-12-01T10:04:00'),
('TT03', 'B03', 'BK20261210001-1', 4800000, 'Sandbox', 'SBX0003', 'Success', '2026-12-10T08:31:00', '2026-12-10T08:36:00'),
('TT04', 'B04', 'BK20261218001-1', 5000000, 'Sandbox', NULL, 'Failed', '2026-12-18T14:02:00', NULL),
('TT05', 'B05', 'BK20261220001-1', 6000000, 'Sandbox', 'SBX0005', 'Success', '2026-12-20T11:01:00', '2026-12-20T11:03:00'),
('TT06', 'B06', 'BK20261222001-1', 4500000, 'Sandbox', 'SBX0006', 'Success', '2026-12-22T15:01:00', '2026-12-22T15:06:00');
GO
INSERT INTO invoices (invoice_id, invoice_no, booking_id, payment_id, amount, refunded_amount, status, issued_at) VALUES
('HD01', 'HD20261115001', 'B01', 'TT01', 8000000, 0, 'Paid', '2026-11-15T09:05:00'),
('HD02', 'HD20261201001', 'B02', 'TT02', 3600000, 0, 'Paid', '2026-12-01T10:04:00'),
('HD03', 'HD20261210001', 'B03', 'TT03', 4800000, 4320000, 'PartiallyRefunded', '2026-12-10T08:36:00'),
('HD04', 'HD20261220001', 'B05', 'TT05', 6000000, 0, 'Paid', '2026-12-20T11:03:00'),
('HD05', 'HD20261222001', 'B06', 'TT06', 4500000, 0, 'Paid', '2026-12-22T15:06:00');
GO
INSERT INTO refunds (refund_id, payment_id, refund_percent, amount, reason, status, processed_by, created_at, processed_at) VALUES
('H01', 'TT03', 90, 4320000, N'Trùng lịch công tác', 'Success', 'U02', '2026-12-20T09:00:00', '2026-12-21T09:00:00'),
('H02', 'TT06', 90, 4050000, N'Thay đổi kế hoạch', 'Pending', NULL, '2026-12-23T10:00:00', NULL);
GO
PRINT N'Đã tạo xong CSDL DatTour với 13 bảng và dữ liệu mẫu. Chạy tiếp 02_ThuTuc.sql.';
GO
