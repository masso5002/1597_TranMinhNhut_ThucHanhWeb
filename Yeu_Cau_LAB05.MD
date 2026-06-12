# YÊU CẦU BÀI TẬP: PHÁT TRIỂN GIỎ HÀNG, ĐẶT HÀNG, THANH TOÁN
## ĐỀ BÀI: HIỆN THỰC HÓA CÁC MODULE VÀ MÀN HÌNH CHỨC NĂNG

### I. MỤC TIÊU BÀI TẬP
* Vận dụng kiến thức Lập trình Web (Frontend & Backend) để hiện thực hóa giao diện và logic từ tài liệu đặc tả.
* Rèn luyện kỹ năng thiết kế cơ sở dữ liệu, xử lý luồng nghiệp vụ (Workflow).
* Tuân thủ nghiêm ngặt các nguyên tắc thiết kế trải nghiệm người dùng (UX) và tối ưu hóa giao diện (UI) dựa trên thiết kế mẫu tại đường dẫn: https://stitch.withgoogle.com/projects/12490199863648272891

---

### II. MÔ TẢ CHI TIẾT YÊU CẦU CHỨC NĂNG

Sinh viên thực hiện phân tích và lập trình hoàn chỉnh một trong các phân hệ (Module) chức năng dưới đây:

#### MODULE 1: TRẢI NGHIỆM MUA SẮM (Dành cho Khách hàng)
* **Màn hình Giỏ hàng:**
    * Hiển thị danh sách sản phẩm đã thêm bao gồm: Tên sản phẩm, hình ảnh minh họa, giá đơn lẻ, số lượng và tổng giá theo từng sản phẩm.
    * **Tính năng:** Cho phép người dùng điều chỉnh tăng/giảm số lượng sản phẩm trực tiếp (cập nhật lại tổng giá tiền theo thời gian thực), xóa sản phẩm khỏi giỏ hàng.
    * Tích hợp chức năng Mã khuyến mãi (Coupon/Voucher): Có ô nhập mã và nút áp dụng giảm giá trực tiếp vào tổng hóa đơn.
    * Hiển thị bảng Tóm tắt đơn hàng rõ ràng, bao gồm: Tổng tiền hàng, Phí vận chuyển, Giảm giá (nếu có), và Tổng số tiền cần thanh toán.
    * **Tính năng Bán chéo (Cross-selling):** Thiết kế khu vực hiển thị các sản phẩm gợi ý kèm theo tiêu đề *"Có thể bạn cũng thích"*.
* **Màn hình Thanh toán (Checkout):**
    * Xây dựng quy trình thanh toán trên một trang tinh gọn (One-page checkout).
    * Biểu mẫu (Form) thu thập thông tin vận chuyển chi tiết: Họ tên, Số điện thoại, Địa chỉ nhận hàng (Yêu cầu phân cấp lựa chọn: Tỉnh/Thành phố
--> Quận/Huyện
--> Phường/Xã).
    * Tích hợp đa dạng các phương thức thanh toán phổ biến: Thẻ tín dụng/Thẻ ghi nợ, Ví điện tử, Chuyển khoản ngân hàng.

#### MODULE 2: SAU KHI MUA HÀNG (Dành cho Khách hàng)
* **Màn hình Lịch sử mua hàng:**
    * Khu vực dành riêng để khách hàng dễ dàng xem lại toàn bộ danh sách các đơn hàng cũ đã từng đặt.
    * Hiển thị thông tin điểm thưởng tích lũy và định danh Hạng thành viên hiện tại của khách hàng (Ví dụ: *Hạng Thành viên Vàng*).
    * **Tính năng:** Tích hợp nút "Đặt lại" (Re-order) nhanh chóng ngay cạnh các mặt hàng yêu thích cũ để người dùng thêm nhanh lại vào giỏ hàng mà không cần tìm kiếm lại từ đầu.
* **Màn hình Chi tiết đơn hàng:**
    * Chế độ xem thông tin chi tiết toàn diện của một đơn hàng cụ thể bao gồm hóa đơn chi tiết và các tùy chọn hỗ trợ người dùng.
    * **Yêu cầu bắt buộc:** Xây dựng dòng thời gian trạng thái giao hàng (Timeline) trực quan hiển thị theo thời gian thực với các mốc quy chuẩn: `Đã xác nhận`
--> `Đã gửi hàng`
--> `Đang vận chuyển`
--> `Đã giao`.

#### MODULE 3: VẬN HÀNH CHO NGƯỜI BÁN (Dành cho Quản trị viên/Seller)
* **Màn hình Quản lý đơn hàng (Order Management Dashboard):**
    * Xây dựng một Dashboard quản trị mạnh mẽ giúp người bán theo dõi và lọc nhanh các giao dịch của khách hàng.
    * Hệ thống bộ lọc thông minh dựa theo các trạng thái đơn hàng: *Đã giao, Đã gửi, Đang xử lý, Đã hủy*.
    * **Tính năng mở rộng:** Hỗ trợ tính năng xuất dữ liệu hàng loạt (Export data ra định dạng Excel/CSV) và cho phép người bán cập nhật trạng thái đơn hàng trực tiếp trên hệ thống.
* **Màn hình Dashboard doanh thu:**
    * Bộ phân tích cấp cao hiển thị các chỉ số hiệu suất kinh doanh chính (KPI) bao gồm: *Tổng doanh thu, Tổng đơn hàng, Giá trị đơn hàng trung bình (AOV)* và *Tỷ lệ chuyển đổi*.
    * **Yêu cầu bắt buộc:** Sử dụng các thư viện đồ họa (Chart.js, Highcharts, Recharts...) để vẽ biểu đồ xu hướng doanh thu trực quan.
    * Hiển thị danh sách/bảng xếp hạng các sản phẩm bán chạy nhất (Top-selling products).

---

### III. TIÊU CHÍ ĐÁNH GIÁ (RUBRIC CHI TIẾT)

| STT | Tiêu chí đánh giá | Trọng số | Yêu cầu kỹ thuật đạt chuẩn |
| :--- | :--- | :--- | :--- |
| **1** | **Giao diện & UI/UX** | **30%** | Giao diện hiện đại, sạch sẽ, bám sát các nguyên tắc thiết kế. Đáp ứng tốt khả năng hiển thị tương thích trên các thiết bị di động và máy tính (Responsive Design). |
| **2** | **Xử lý Logic & Tính năng** | **40%** | Các chức năng vận hành đúng luồng nghiệp vụ, không gặp lỗi hệ thống (Bug). Việc tính toán dòng tiền, áp mã giảm giá, cập nhật trạng thái timeline và hiển thị biểu đồ phải chính xác $100\%$. |
| **3** | **Quản lý dữ liệu** | **20%** | Thiết kế cấu trúc cơ sở dữ liệu tối ưu, chuẩn hóa. Thực hiện ràng buộc dữ liệu đầu vào (Validation) nghiêm ngặt cho tất cả các biểu mẫu nhập liệu để phòng chống lỗi bảo mật cơ bản. |
| **4** | **Đóng gói sản phẩm** | **10%** | Mã nguồn sạch (Clean code), cấu trúc thư mục phân tách tường minh, có ghi chú (Comment) đầy đủ. Đính kèm file hướng dẫn cài đặt và triển khai hệ thống chi tiết (`README.md`). |

---

### IV. HƯỚNG DẪN NỘP BÀI VÀ QUY ĐỊNH
1. **Quản lý mã nguồn:** Sinh viên bắt buộc phải đẩy toàn bộ mã nguồn lên hệ thống quản lý mã nguồn **GitHub / GitLab**
2. **Cơ sở dữ liệu:** Nộp kèm tệp cấu hình migration hoặc tệp kịch bản khởi tạo cơ sở dữ liệu (`.sql`).
