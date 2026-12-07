# Lịch sử thay đổi

Mọi thay đổi đáng kể của `com.riseon.nativeadmob` được ghi ở đây. Định dạng theo
[Keep a Changelog](https://keepachangelog.com/vi/1.1.0/), đánh số theo
[Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

## [2.1.1] - 2026-12-07

### Sửa

- Người bảo trì chạy kiểm thử preview trên project sạch; test trả lại asset và xóa đúng các thư mục test tự tạo.

## [2.1.0] - 2026-12-06

### Thay đổi

- Developer đóng preview và dùng CTA/AdChoices qua UIDocument khi scene chưa có EventSystem; pack giữ nguyên sprite close và không tạo input module.
- Developer để Canvas game trong dải 0–9999; stack preview/cover mặc định 30000–30004. Developer bấm Create preview settings tại Project Settings > RiseOn > Native AdMob để tạo `Assets/RiseOn/NativeAdMob/Resources/NativeAdMobPreviewSettings.asset`, rồi chỉnh Preview Order; thay đổi áp dụng cho preview mới.
- Developer tự chuyển settings preview cũ ngoài Resources vào vị trí trên nếu đã tạo thủ công; pack không tự di chuyển asset. Developer không cần đổi API quảng cáo.
- Developer xem rating preview bằng sprite đầy/nửa/viền có antialias; các nút close giữ cách vẽ hiện tại.
- Developer dùng in-feed Android/iOS với sao vector thay ký tự font; các renderer native giữ phần tô theo rating và vẽ viền sao trống.
- Developer mở path `Project/RiseOn/NativeAdMob`; nhãn trang vẫn là Native AdMob. API và dữ liệu serialize giữ nguyên.

## [2.0.3] - 2026-12-05

### Sửa

- Developer có thể build desktop/WebGL khi giữ NativeAdMob trong project mà không cần cấu hình SDK Android. Pack ghi một lỗi unsupported khi khởi động mỗi phiên, kể cả khi game chưa gọi API của pack; các lệnh ad và màn che không gọi SDK và không lặp lỗi nền tảng.
- Developer build Android vẫn nhận lỗi khi thiếu cấu hình Google Mobile Ads, không đọc được lựa chọn SDK hoặc chọn Next-Gen; Android/iOS thiếu bootstrap vẫn báo lỗi thật. API và dữ liệu serialize giữ nguyên; developer không cần sửa caller khi nâng cấp.

## [2.0.2] - 2026-12-04

### Sửa

- Người bảo trì đặt `LogMissingPlatform` ở cuối getter `Platform` dưới dạng static local; getter giữ nguyên hai thông báo lỗi và chỉ ghi lỗi một lần khi platform chưa được cài hoặc thiếu interface cover.

## [2.0.1] - 2026-12-03

### Sửa

- Developer build Android có thể bật minify; plugin đóng gói consumer keep rules cho constructor, method JNI, cover và callback interface được Unity gọi theo tên.
- Người bảo trì dùng static local helper cho callback hoàn tất overlay và callback hiển thị in-feed; context được truyền tường minh, giữ thứ tự callback, reload, generation và thread native.
- Người bảo trì đặt đủ 30 helper một owner của màu ARGB, cover, cấu hình và dựng preview vào cuối hàm sử dụng dưới dạng static local; context được truyền tường minh, giữ bố cục, cache sprite và callback preview.
- Người bảo trì dùng const PascalCase và chính tả Mỹ trong preview Editor; giá trị và bố cục preview giữ nguyên.

## [2.0.0] - 2026-12-03

- Developer cài pack theo README với yêu cầu Odin, minimum SDK và ba cách cài registry/Git/local; ví dụ registry được cập nhật cùng version phát hành.

### Sửa

- Người bảo trì dùng cùng revision tooling cho launcher, lint và release; validator kiểm meta/GUID ở gốc plugin `.androidlib`.

### Đồng bộ chung

- Người bảo trì dùng launcher, checklist và workflow lint/release cùng revision UPM có kiểm SHA/digest. Dev chạy `python tools/riseon.py check` theo CONTRIBUTING; repo nguồn giữ tooling ngoài archive package.

- Người dùng tra repository nguồn từ metadata package và cài đúng version của manifest trong ví dụ README. Người bảo trì kiểm bytes C# trong worktree, Git blob và archive trước khi phát hành; version giữ nguyên tới bước phát hành.

### Đổi

- Developer cần Unity 6000.3 trở lên và Odin Inspector để dùng pack; Requirements báo thiếu Odin, các assembly còn lại được gate.
- Developer chỉ build Android/iOS; Android cần Google Mobile Ads Standard SDK. Trang Project Settings > RiseOn > Native AdMob báo lỗi Next-Gen và có nút chọn Standard.
- Developer nhận `AdInfo` qua `OnAdPaid`; constructor là internal. Code bên ngoài đang tự tạo `AdInfo` phải chuyển sang dữ liệu doanh thu riêng của game hoặc nhận kết quả callback, không có shim constructor cũ.
- Maintainer đổi assembly/rootNamespace/namespace `RiseOn.NativeAdMob.iOS` thành `RiseOn.NativeAdMob.IOS`; cập nhật reference dạng tên, IVT và assembly-qualified type names trong consumer. GUID asmdef giữ nguyên nên reference GUID không cần đổi. Các type IOS đều internal và không có field serialize; consumer phải rà custom reflection/type strings và serialized data của chính mình, không có MovedFrom/alias.
- Maintainer dùng `EditorGraphicUtils`, const PascalCase và callback anchor lowerCamelCase; source C# có BOM, CRLF và không newline cuối.
- Developer đọc README con để biết hợp đồng thread, pause, cache và preview; tài liệu mô tả code hiện tại.
- Developer cài package qua registry RiseOn; workflow của repo tạo release asset khi push tag và dùng bộ lọc `**`. Chưa có tag hoặc version mới từ thay đổi này.

### Sửa

- Developer nhận load failure khi SDK trả code 0 trên Android/iOS, với domain/code/message gốc trong chi tiết lỗi.
- Developer không nhận callback in-feed của lần show cũ cho lần show mới sau Hide, Initialize hoặc Dispose.
- Developer giữ orientation của host khi mở overlay Android, gồm landscape; API 26 không yêu cầu orientation cho translucent Activity.
- Developer nhận lỗi bootstrap rõ ràng khi tạo ad mà platform chưa cài đặt.
- Developer đọc summary `BaseAd` để biết callback giữ thread native và phải tự chuyển sang Unity main thread khi cần.
- Maintainer dùng hướng dẫn lấy cây view Android và tên field preview hiện tại trong README core; helper UI chỉ dùng một nơi nằm tại hàm gọi, field preview private static readonly dùng lowerCamelCase và comment dùng chính tả Mỹ.

## [1.0.3] - 2026-09-25

### Sửa

- Assembly nền tảng `RiseOn.NativeAdMob.Android` và `RiseOn.NativeAdMob.iOS`
  bị UnityLinker bỏ khỏi bản build khi pack được cài dạng package, vì không
  assembly nào tham chiếu tới chúng. Bootstrap của nền tảng không bao giờ chạy
  nên không ad nào hiện được. Cả hai giờ khai `[assembly: AlwaysLinkAssembly]`.
  Bản nằm trong `Assets/` không bị, vì Unity không cắt assembly của project.

## [1.0.2] - 2026-09-23

### Thay đổi

- Tổ chức lại thư mục theo bố cục chuẩn của package Unity: `Core/` thành
  `Runtime/`, `Platform/<Nền tảng>` thành `Runtime/Platforms/<Nền tảng>`
  (Android, iOS, Editor). Tên assembly, namespace và GUID không đổi, nên project
  đang dùng không phải sửa gì.
- `LICENSE` đổi tên thành `LICENSE.md` theo bố cục chuẩn của package Unity (nút
  Licenses của Package Manager tìm file này).
- README gốc rút gọn còn giới thiệu, cài đặt và hướng dẫn nhanh; tài liệu chi
  tiết (kiến trúc, luật chung, vận hành) chuyển sang `Runtime/README.md`.

### Thêm

- `CHANGELOG.md`.
- `documentationUrl` trong `package.json`, trỏ tới README của đúng version trên GitHub.

## [1.0.1] - 2026-09-21

### Thay đổi

- `package.json`: thêm `author` "RiseOn", `displayName` đổi thành "Native AdMob".

## [1.0.0] - 2026-09-21

Bản phát hành đầu tiên dưới dạng package UPM.

### Thêm

- `FullScreenAd`, `HalfScreenAd` (collapsible) và `InFeedAd` cho native ad của
  AdMob, cùng hai màn che `FullScreenCover`, `HalfScreenCover`.
- Hiện thực cho Android (Java) và iOS (Obj-C++), bản xem trước trong Editor.
- Giấy phép MIT.