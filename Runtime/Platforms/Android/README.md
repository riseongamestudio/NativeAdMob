# NativeAdMob — Android

Maintainer dùng bridge Java trong `Bridge/NativeAdMob.androidlib` với Google Mobile Ads Standard SDK; Next-Gen bị chặn trước build.
Maintainer biên dịch mọi file Java với source/target 8, Android SDK và đúng các GMA classes.jar mà host resolve; compileOnly tránh đóng gói SDK hai lần.
Maintainer giữ tên Java/proxy trùng tuyệt đối vì AndroidJavaProxy dispatch theo tên.
Maintainer giữ lệnh view trên main Handler và sự kiện C# trên HandlerThread riêng; chụp tham số, kể cả generation, trước khi post.

Maintainer giữ overlay full-screen là Activity, dùng orientation BEHIND để theo host portrait, landscape hoặc auto-rotate.
Maintainer không khai orientation cố định trong manifest và bỏ yêu cầu runtime trên API 26: translucent Activity trên phiên bản này không được yêu cầu orientation.
Maintainer giữ cover full-screen opaque và không đặt noHistory; ad Activity ở trên không được làm cover tự finish.
Developer bật cover half trước ad half vì cả hai dùng APPLICATION_SUB_PANEL; không đổi sang type 1003 để giả lập z-order.

Maintainer giữ native view trong hệ tọa độ px của cửa sổ thật, đọc WindowInsets của chính cửa sổ đó và tránh đoán cutout theo thiết bị.
Maintainer giữ AdChoices ở view SDK, kiểm lại bytecode/cây view khi nâng GMA vì lớp overlay nội bộ của SDK không có hợp đồng ổn định.
Maintainer giữ redirect chỉ được kích hoạt từ touch bắt đầu trên close và chờ cửa sổ mất foreground; SDK báo click chưa chứng minh màn đích đã mở.
Developer xem hợp đồng pause/callback tại [core](../../README.md).

## Chẩn đoán layout trên thiết bị

Maintainer dùng `adb` từ Android SDK của project, thay `<serial>` bằng thiết bị cần kiểm và `<đường-dẫn-local>` bằng nơi lưu kết quả:

```text
adb -s <serial> logcat -v time -s OverlayAd:V InFeedAd:V NativeAd:V
adb -s <serial> shell dumpsys window windows
adb -s <serial> shell uiautomator dump --windows /data/local/tmp/nativeadmob-ui.xml
adb -s <serial> pull /data/local/tmp/nativeadmob-ui.xml <đường-dẫn-local>
```

Maintainer thu log trong lúc tái hiện để đối chiếu `In-feed validation failed:`, lý do `registered assets overlap` / `is clipped` và `In-feed AdChoices:` với bounds px trong cây view.
Maintainer dùng thứ tự và `mFrame` trong kết quả window để xác định in-feed (`APPLICATION_PANEL`) hoặc ad/cover half (`APPLICATION_SUB_PANEL`).
Maintainer tìm text, bounds và `content-desc` của dấu AdChoices trong XML; cấu trúc con do SDK quyết định.
Maintainer dùng cây của mọi window cho in-feed và half; `dumpsys activity top` chỉ thể hiện cây Activity nên không đủ để kiểm các window con.
Maintainer chạy các lệnh đường dẫn thiết bị bằng PowerShell; nếu dùng Git Bash, đặt `MSYS_NO_PATHCONV=1` để giữ nguyên `/data/local/tmp/...`.