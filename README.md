# MyAppMVC Lab 02

Bài thực hành ASP.NET Core MVC: tạo controller, truyền dữ liệu qua view và cấu hình route.

## Nội dung đã làm

- `AccountController`: danh sách account và trang profile theo `id`.
- `ProductController`: danh sách sản phẩm, lọc theo danh mục bên trái và trang chi tiết theo `id`.
- Model `Account`, `Category`, `Product` theo yêu cầu bài tập.
- Giao diện sử dụng tiếng Việt có dấu.
- Hình sản phẩm đã được tìm, tải về và lưu trong `wwwroot/images/products`.
- Route:
  - `/account`
  - `/ho-so-cua-toi/{id}`
  - `/san-pham`
  - `/san-pham/danh-muc/{categoryId}`
  - `/san-pham/chi-tiet/{id}`

## Nguồn ảnh sản phẩm

Ảnh sản phẩm được tải từ Unsplash và lưu cục bộ trong project:

- Laptop: https://unsplash.com/photos/a-laptop-on-a-table-5lEQb4Na358
- Laptop creator: https://unsplash.com/photos/a-laptop-computer-sitting-on-top-of-a-bed-bM2nm41YaeA
- Bàn phím: https://unsplash.com/photos/a-black-keyboard-with-a-white-background-oK5XA7nop64
- Chuột: https://unsplash.com/photos/mouse-komputer-hitam-Q-jxVqz0wVQ
- Tai nghe: https://unsplash.com/photos/white-headphones-displayed-on-a-stand-with-bokeh-background-EPrIRIEFY88
- Webcam: https://unsplash.com/photos/a-camera-sitting-on-top-of-a-black-box-mk51bARJeKo
- Đồng hồ: https://unsplash.com/photos/a-smart-watch-with-the-time-displayed-on-it-2uv7stai7Ok
- Ba lô: https://unsplash.com/photos/blue-backpack-_H0fjILH5Vw

## Chạy project

```bash
dotnet restore
dotnet run
```

Mở URL hiển thị trong terminal, sau đó vào `/san-pham`.

## Đẩy lên GitHub

```bash
git init
git add .
git commit -m "Hoan thanh lab 02 ASP.NET Core MVC"
git branch -M main
git remote add origin <URL_REPOSITORY_GITHUB_CUA_BAN>
git push -u origin main
```
