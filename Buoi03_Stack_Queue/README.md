# Buổi 03 – Stack và Queue

Họ tên: Quách Văn Bằng · MSV: 10125039

## Bài đã làm

Bài 1, 2, 3, 4, 5, 6 (đủ 6 bài). Cả 6 bài nằm trong một project, mỗi bài là một hàm (`Bai1()` … `Bai6()`) trong `Program.cs`.

| Bài | Nội dung                                                   | Cấu trúc dữ liệu       |
| --- | ---------------------------------------------------------- | ---------------------- |
| 1   | Kiểm tra ngoặc hợp lệ `( ) [ ] { }`                        | `Stack<char>`          |
| 2   | Lịch sử duyệt web (Back / Forward)                         | 2 × `Stack<string>`    |
| 3   | Call Stack lời gọi hàm (tên hàm, tham số, địa chỉ quay về) | `Stack<FunctionFrame>` |
| 4   | Hệ thống hàng đợi in tài liệu                              | `Queue<string>`        |
| 5   | Truyền dữ liệu qua mạng (xử lý gói tin theo thứ tự đến)    | `Queue<DataPacket>`    |
| 6   | Hàng đợi khách hàng tại quầy dịch vụ (lấy số thứ tự)       | `Queue<Customer>`      |

## Cách chạy

```
dotnet run --project Buoi03_Stack_Queue
```

Chương trình chạy lần lượt Bài 1 → Bài 6. Bài 1 chỉ nhập một biểu thức; từ Bài 2 trở đi mỗi bài có menu, nhập `0` để thoát sang bài kế tiếp.

## Kết quả chạy

```
=== Bài 1: Kiểm tra ngoặc hợp lệ (Stack) ===
Nhập biểu thức: {[a + b] * (c - d)}
Biểu thức có cặp ngoặc hợp lệ.

=== Bài 2: Lịch sử duyệt web Back/Forward (Stack) ===

Trang hiện tại: Trang chủ
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Thoát
Chọn: 1
Nhập địa chỉ trang mới: google.com

Trang hiện tại: google.com
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Thoát
Chọn: 1
Nhập địa chỉ trang mới: facebook.com

Trang hiện tại: facebook.com
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Thoát
Chọn: 1
Nhập địa chỉ trang mới: youtube.com

Trang hiện tại: youtube.com
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Thoát
Chọn: 2

Trang hiện tại: facebook.com
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Thoát
Chọn: 2

Trang hiện tại: google.com
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Thoát
Chọn: 3

Trang hiện tại: facebook.com
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Thoát
Chọn: 4
Back: google.com -> Trang chủ
Forward: youtube.com

Trang hiện tại: facebook.com
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Thoát
Chọn: 1
Nhập địa chỉ trang mới: utehy.edu.vn

Trang hiện tại: utehy.edu.vn
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Thoát
Chọn: 3
Không còn trang tiếp theo.

Trang hiện tại: utehy.edu.vn
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Thoát
Chọn: 0

=== Bài 3: Call Stack lời gọi hàm (Stack) ===

1. Gọi hàm  2. Kết thúc hàm  3. Xem Stack  0. Thoát
Chọn: 1
Tên hàm: Main
Tham số:
Địa chỉ quay về: Hệ điều hành
Đã gọi hàm Main.

1. Gọi hàm  2. Kết thúc hàm  3. Xem Stack  0. Thoát
Chọn: 1
Tên hàm: GiaiThua
Tham số: n=3
Địa chỉ quay về: Main
Đã gọi hàm GiaiThua.

1. Gọi hàm  2. Kết thúc hàm  3. Xem Stack  0. Thoát
Chọn: 1
Tên hàm: GiaiThua
Tham số: n=2
Địa chỉ quay về: GiaiThua(n=3)
Đã gọi hàm GiaiThua.

1. Gọi hàm  2. Kết thúc hàm  3. Xem Stack  0. Thoát
Chọn: 3
Call Stack (trên cùng trước):
GiaiThua(n=2) -> GiaiThua(n=3)
GiaiThua(n=3) -> Main
Main() -> Hệ điều hành

1. Gọi hàm  2. Kết thúc hàm  3. Xem Stack  0. Thoát
Chọn: 2
Kết thúc GiaiThua; quay về GiaiThua(n=3).

1. Gọi hàm  2. Kết thúc hàm  3. Xem Stack  0. Thoát
Chọn: 2
Kết thúc GiaiThua; quay về Main.

1. Gọi hàm  2. Kết thúc hàm  3. Xem Stack  0. Thoát
Chọn: 2
Kết thúc Main; quay về Hệ điều hành.

1. Gọi hàm  2. Kết thúc hàm  3. Xem Stack  0. Thoát
Chọn: 2
Call Stack đang rỗng.

1. Gọi hàm  2. Kết thúc hàm  3. Xem Stack  0. Thoát
Chọn: 3
Call Stack đang rỗng.

1. Gọi hàm  2. Kết thúc hàm  3. Xem Stack  0. Thoát
Chọn: 0

=== Bài 4: Hệ thống hàng đợi in (Queue) ===

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 1
Tên tài liệu: BaoCao.docx
Đã thêm tài liệu vào hàng đợi.

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 1
Tên tài liệu: BaiTap.pdf
Đã thêm tài liệu vào hàng đợi.

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 1
Tên tài liệu: HoaDon.xlsx
Đã thêm tài liệu vào hàng đợi.

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 3
Thứ tự in: BaoCao.docx -> BaiTap.pdf -> HoaDon.xlsx

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Đang in: BaoCao.docx

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Đang in: BaiTap.pdf

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 3
Thứ tự in: HoaDon.xlsx

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Đang in: HoaDon.xlsx

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Không có tài liệu chờ in.

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 0

=== Bài 5: Truyền dữ liệu qua mạng (Queue) ===

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 1
Nội dung gói tin: Xin chào
Đã thêm gói #1 vào hàng đợi.

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 1
Nội dung gói tin: Dữ liệu phần 2
Đã thêm gói #2 vào hàng đợi.

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 1
Nội dung gói tin: Dữ liệu phần 3
Đã thêm gói #3 vào hàng đợi.

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 3
Các gói đang chờ: #1 -> #2 -> #3

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Đã xử lý gói #1: Xin chào

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Đã xử lý gói #2: Dữ liệu phần 2

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 3
Các gói đang chờ: #3

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Đã xử lý gói #3: Dữ liệu phần 3

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Không có gói tin chờ xử lý.

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 0

=== Bài 6: Hàng đợi khách hàng (Queue) ===

1. Khách đến  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 1
Tên khách hàng: Nguyễn Văn A
Loại dịch vụ: Mở tài khoản
Đã lấy số 1.

1. Khách đến  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 1
Tên khách hàng: Trần Thị B
Loại dịch vụ: Gửi tiền
Đã lấy số 2.

1. Khách đến  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 1
Tên khách hàng: Lê Văn C
Loại dịch vụ: Rút tiền
Đã lấy số 3.

1. Khách đến  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 3
Số 1: Nguyễn Văn A - Mở tài khoản
Số 2: Trần Thị B - Gửi tiền
Số 3: Lê Văn C - Rút tiền

1. Khách đến  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Đang phục vụ số 1: Nguyễn Văn A (Mở tài khoản).

1. Khách đến  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Đang phục vụ số 2: Trần Thị B (Gửi tiền).

1. Khách đến  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 3
Số 3: Lê Văn C - Rút tiền

1. Khách đến  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Đang phục vụ số 3: Lê Văn C (Rút tiền).

1. Khách đến  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 2
Hiện không có khách đang chờ.

1. Khách đến  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Thoát
Chọn: 0
```

## Kiểm thử thêm Bài 1

| Biểu thức       | Kết quả      |
| --------------- | ------------ |
| `((a + b) * c)` | Hợp lệ       |
| `(a + b]`       | Không hợp lệ |
| `((a + b)`      | Không hợp lệ |
| `)(`            | Không hợp lệ |
| `a + b`         | Hợp lệ       |
