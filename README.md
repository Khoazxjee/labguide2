# MyAppMVC Lab 02

Bài thực hành ASP.NET Core MVC: tạo controller, truyền dữ liệu qua view và cấu hình route.

## Nội dung đã làm

- `AccountController`: danh sách account và trang profile theo `id`.
- `ProductController`: danh sách sản phẩm, lọc theo danh mục bên trái và trang chi tiết theo `id`.
- Model `Account`, `Category`, `Product` theo yêu cầu bài tập.
- Route:
  - `/account`
  - `/ho-so-cua-toi/{id}`
  - `/san-pham`
  - `/san-pham/danh-muc/{categoryId}`
  - `/san-pham/chi-tiet/{id}`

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
