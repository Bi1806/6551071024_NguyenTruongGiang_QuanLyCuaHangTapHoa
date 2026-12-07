ỨNG DỤNG QUẢN LÝ CỬA HÀNG TẠP HÓA

1. Thông tin ứng dụng

Tên ứng dụng: Phần mềm quản lý cửa hàng tạp hóa

Họ và tên: Nguyễn Trường Giang

MSSV: 6551071024

Ngôn ngữ lập trình: C#

Nền tảng: Windows Forms (WinForms)

Hệ quản trị cơ sở dữ liệu: SQL Server

Công nghệ kết nối dữ liệu: Entity Framework Core

2. Mô tả ứng dụng

Ứng dụng quản lý cửa hàng tạp hóa được xây dựng nhằm hỗ trợ chủ cửa hàng quản lý các hoạt động kinh doanh hằng ngày một cách hiệu quả và thuận tiện.

Phần mềm cho phép quản lý thông tin hàng hóa, theo dõi hoạt động nhập hàng, thực hiện bán lẻ, kiểm soát số lượng hàng tồn kho và tìm kiếm sản phẩm nhanh chóng theo mã hàng.

Ngoài ra, hệ thống còn hỗ trợ tự động cập nhật số lượng tồn kho sau mỗi giao dịch bán hàng, đồng thời đưa ra cảnh báo khi hàng hóa sắp hết hoặc gần đến hạn sử dụng. Qua đó giúp cửa hàng hạn chế tình trạng thiếu hàng, tồn đọng hàng hóa và giảm thiểu thất thoát trong quá trình kinh doanh.

3. Các chức năng dự kiến

3.1. Quản lý hàng hóa

Thêm hàng hóa mới vào hệ thống.

Cập nhật thông tin hàng hóa.

Xóa hàng hóa không còn kinh doanh.

Quản lý mã hàng, tên hàng, đơn vị tính, giá nhập, giá bán.

Quản lý danh mục và loại hàng hóa.

3.2. Quản lý nhập hàng

Lập phiếu nhập hàng từ nhà cung cấp.

Thêm các mặt hàng và số lượng cần nhập.

Cập nhật giá nhập hàng.

Tự động tăng số lượng tồn kho sau khi nhập hàng.

Lưu trữ và tra cứu lịch sử nhập hàng.

3.3. Quản lý bán lẻ

Tìm kiếm sản phẩm theo mã hàng.

Thêm sản phẩm vào hóa đơn bán hàng.

Nhập số lượng sản phẩm cần bán.

Tự động tính tổng tiền hóa đơn.

Lưu thông tin giao dịch bán hàng.

Tự động trừ số lượng tồn kho sau khi bán hàng thành công.

Không cho phép bán số lượng vượt quá số lượng tồn kho.

3.4. Quản lý tồn kho

Theo dõi số lượng tồn kho của từng mặt hàng.

Hiển thị số lượng hàng hóa hiện có.

Tự động cập nhật tồn kho khi nhập hàng và bán hàng.

Kiểm tra và phát hiện các mặt hàng sắp hết.

Cảnh báo hàng hóa có số lượng tồn kho dưới mức quy định.

3.5. Tìm kiếm hàng hóa

Tìm kiếm nhanh sản phẩm theo mã hàng.

Tìm kiếm theo tên hàng hóa.

Tra cứu thông tin và giá bán sản phẩm.

Kiểm tra số lượng tồn kho của từng mặt hàng.

3.6. Cảnh báo hàng hóa

Cảnh báo khi số lượng hàng tồn kho sắp hết.

Cảnh báo khi hàng hóa gần đến hạn sử dụng.

Hiển thị danh sách các mặt hàng cần nhập bổ sung.

Hỗ trợ cửa hàng chủ động kiểm soát chất lượng và số lượng hàng hóa.

4. Các nghiệp vụ bắt buộc

Hệ thống cần đảm bảo thực hiện chính xác các nghiệp vụ quan trọng sau:

Tự động trừ tồn kho khi bán hàng: Khi hóa đơn bán hàng được xác nhận thành công, hệ thống tự động giảm số lượng tồn kho tương ứng với số lượng sản phẩm đã bán.

Kiểm tra số lượng tồn kho: Không cho phép bán hàng nếu số lượng bán vượt quá số lượng hàng hóa hiện có trong kho.

Cảnh báo hàng sắp hết: Khi số lượng tồn kho của một mặt hàng thấp hơn hoặc bằng mức tồn kho tối thiểu được thiết lập, hệ thống sẽ hiển thị cảnh báo.

Cảnh báo hàng gần hết hạn: Hệ thống theo dõi hạn sử dụng của từng lô hàng và thông báo khi sản phẩm sắp đến hạn sử dụng để cửa hàng có biện pháp xử lý kịp thời.

5. Mục tiêu của ứng dụng

Tin học hóa quy trình quản lý cửa hàng tạp hóa.

Giảm thiểu sai sót trong quá trình nhập và bán hàng.

Tiết kiệm thời gian quản lý hàng hóa và kiểm kê kho.

Kiểm soát chính xác số lượng hàng tồn kho.

Hỗ trợ phát hiện hàng hóa sắp hết và gần hết hạn sử dụng.

Nâng cao hiệu quả hoạt động kinh doanh của cửa hàng.

6. Công nghệ dự kiến sử dụng

Công nghệ

Mục đích

C#

Ngôn ngữ lập trình chính

Windows Forms

Xây dựng giao diện ứng dụng

SQL Server

Lưu trữ và quản lý dữ liệu

Entity Framework Core

Kết nối và thao tác cơ sở dữ liệu

Visual Studio

Môi trường phát triển

Dự án: Phần mềm quản lý cửa hàng tạp hóa
