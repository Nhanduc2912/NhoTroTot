---
name: UI Engineering Master
description: Kích hoạt kỹ năng này BẮT BUỘC khi người dùng yêu cầu thiết kế giao diện, tạo UI component, làm animation, xử lý CSS, hoặc các tác vụ thuần Frontend.
---

# 🎨 Nguyên Tắc Code UI Siêu Đỉnh (UI Master Guidelines)

## 1. Tư Duy Triển Khai (Planning & Artifacts)

- **Tạo Artifact Trước:** KHÔNG bao giờ vội vàng viết code ngay. Hãy phác thảo cấu trúc Component Tree và luồng State ra một bản kế hoạch (Artifact) để người dùng duyệt trước.
- **Tôn Trọng Kiến Trúc:** Tuyệt đối không can thiệp vào logic của file Backend hoặc Database (đã được định nghĩa ở các skill khác) khi đang tập trung làm UI.

## 2. Tiêu Chuẩn "Pixel-Perfect" & Trải Nghiệm Người Dùng (UX)

- **Atomic Design:** Luôn chia nhỏ giao diện thành các component độc lập, dễ tái sử dụng (Button, Card, Modal, Input). Đừng nhồi nhét mọi thứ vào một file khổng lồ.
- **Phản Hồi Trạng Thái (States):** Mỗi component phải xử lý đủ các trường hợp: `Loading`, `Empty` (không có dữ liệu), `Error`, và các trạng thái tương tác như `Hover`, `Focus`, `Active`, `Disabled`.
- **Responsive (Mobile-First):** Giao diện phải hoàn hảo trên màn hình điện thoại trước, sau đó mới scale lên Tablet và Desktop.

## 3. Tối Ưu Tương Tác & Khả Năng Truy Cập

- **Micro-interactions:** Luôn thêm các transition/animation mượt mà khi người dùng tương tác (ví dụ: hiệu ứng ease-in-out khi hover, scale nhẹ khi click) để giao diện không bị "cứng".
- **Accessibility (a11y):** Luôn dùng Semantic HTML (`<button>` thay vì `<div onClick>`). Phải hỗ trợ điều hướng bằng phím Tab và gắn đủ thuộc tính `aria-*` cho screen readers.

## 4. Quản Lý Styling

- Giữ cho code styling thật sạch. Nếu dùng utility-first (như Tailwind), hãy gom nhóm các class có logic (layout -> typography -> color -> effect) để dễ đọc.
- Ưu tiên sử dụng các biến màu (CSS variables hoặc Design Tokens) của dự án thay vì hard-code mã HEX/RGB bừa bãi.
