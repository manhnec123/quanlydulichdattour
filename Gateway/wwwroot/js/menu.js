// Danh sách trang của website. Thêm trang mới: thêm một dòng ở đây và tạo file .html tương ứng.
//   roles: vai trò được xem; bỏ trống là ai cũng xem được
//   menu:  có hiện trên menu hay không
//   parent: trang cha, để tô sáng đúng mục trên menu
//   todo:  mục trong kế hoạch sẽ làm trang này; làm xong thì xóa

const STAFF = ["Staff", "Admin"];
const ADMIN = ["Admin"];

export const PAGES = [
  // Khách xem và đặt tour
  { file: "index.html", title: "Tìm tour", menu: true },
  { file: "chi-tiet-tour.html", title: "Chi tiết tour", parent: "index.html" },
  { file: "dat-tour.html", title: "Đặt tour", roles: ["Customer"], parent: "index.html", todo: "5.1" },
  { file: "booking-cua-toi.html", title: "Booking của tôi", roles: ["Customer"], menu: true, todo: "5.2" },
  { file: "ho-so.html", title: "Hồ sơ của tôi", roles: ["Customer", "Staff", "Admin"] },
  { file: "dang-nhap.html", title: "Đăng nhập" },
  { file: "dang-ky.html", title: "Đăng ký" },

  // Khu vực quản trị
  { file: "quan-tri.html", title: "Tổng quan", roles: STAFF, menu: true, group: "" },
  { file: "ql-tour.html", title: "Tour", note: "Thông tin tour, lịch trình, giá và ngày khởi hành", roles: STAFF, menu: true, group: "Vận hành" },
  { file: "ql-tour-sua.html", title: "Soạn tour", roles: STAFF, group: "Vận hành", parent: "ql-tour.html" },
  { file: "ql-booking.html", title: "Booking", note: "Tra cứu và theo dõi các lượt đặt tour", roles: STAFF, menu: true, group: "Vận hành", todo: "5.2" },
  { file: "ql-hoan-tien.html", title: "Hoàn tiền", note: "Các booking đã hủy đang chờ hoàn tiền", roles: STAFF, menu: true, group: "Vận hành", todo: "6.2" },
  { file: "ql-khach-hang.html", title: "Khách hàng", note: "Danh sách khách và lịch sử đặt tour", roles: STAFF, menu: true, group: "Vận hành", todo: "5.2" },
  { file: "ql-danh-gia.html", title: "Đánh giá", note: "Duyệt và phản hồi nhận xét của khách", roles: STAFF, menu: true, group: "Vận hành", todo: "8.2" },
  { file: "bao-cao-khach.html", title: "Số khách", note: "Số khách theo tour và theo thời gian", roles: STAFF, menu: true, group: "Báo cáo", todo: "7.1" },
  { file: "bao-cao-doanh-thu.html", title: "Doanh thu", note: "Doanh thu theo tour, theo thời gian và biểu đồ", roles: ADMIN, menu: true, group: "Báo cáo", todo: "7.2" },
  { file: "tai-khoan.html", title: "Tài khoản", note: "Tạo nhân viên, đổi vai trò, khóa tài khoản", roles: ADMIN, menu: true, group: "Hệ thống" },
  { file: "quy-tac-hoan.html", title: "Quy tắc hoàn tiền", note: "Tỉ lệ hoàn theo số ngày trước khởi hành", roles: ADMIN, menu: true, group: "Hệ thống", todo: "6.1" },
];

export const canView = (page, role) => !page.roles || page.roles.includes(role);

// Trang chủ sau khi đăng nhập
export const homeOf = (role) => (role === "Customer" ? "index.html" : "quan-tri.html");
