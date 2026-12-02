# NativeAdMob — iOS

Maintainer dùng namespace và assembly `RiseOn.NativeAdMob.IOS`; tên platform Unity và thư mục native vẫn là iOS.
Maintainer đổi ABI đồng thời trong `RONativeAdBridge.h`, `.mm`, `NativeAdBridge.cs` và client; thứ tự/thể loại tham số phải khớp.
Maintainer giữ callback static với MonoPInvokeCallback, anchor static readonly, bool marshal I1 và chuỗi UTF-8 chỉ sống trong callback.
Maintainer không gọi handle sau Release vì Release cân bằng retain của Create.
Maintainer chuyển px sang point đúng một lần tại bridge và giữ mọi thao tác view trên main thread.
Developer tự chuyển callback native sang player loop nếu cần API Unity; pack không marshal callback.

Maintainer giữ cover là subview của Unity root để không chen một UIWindow hoặc presentation mới vào vòng đời SDK.
Developer bật cover half trước ad half để giữ thứ tự subviews; ad full-screen dùng presentation riêng.
Maintainer giữ hai yêu cầu pause có tên của cover full/ad full và guard khi SDK khác xóa cờ UnityPause.
Developer phải gỡ cover full bằng callback độc lập player loop, kể cả show failure; xem [core](../../README.md).

Maintainer giữ media view có tỉ lệ thật, AdChoices thuộc SDK và kiểm lại lớp overlay SDK khi nâng phiên bản native.
Maintainer giữ cờ CompileFlags `-fobjc-exceptions` trong meta của file dùng @try khi build IL2CPP với ngoại lệ tắt.
Maintainer cần Xcode/iOS SDK để compile/link Obj-C++ và kiểm trên thiết bị; kiểm ABI tĩnh trên Windows không thay thế bước đó.
