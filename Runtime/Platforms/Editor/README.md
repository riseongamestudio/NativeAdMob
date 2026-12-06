# NativeAdMob — Editor

Developer dùng Play Mode để xem vài layout đại diện ngay khi gọi Show; preview không giả lập network, dwell, retry hoặc lịch xoay quảng cáo.
Maintainer giữ layout đại diện overlay xếp chồng và in-feed media-top/scrim; kiểm layout native bằng thiết bị.
Maintainer giữ các giá trị layout dùng chung đồng nhất với Android/iOS, gồm padding, tier, icon, media, bo góc và badge.

Maintainer giữ assembly preview là runtime với `includePlatforms: []` và constraints `ODIN_INSPECTOR`, `UNITY_EDITOR`.
Unity không cho AddComponent các component preview nếu đổi assembly thành editor-only.
Maintainer giữ Android và IOS assembly compile trong Editor, nhưng chỉ bootstrap preview cài platform khi Play Mode chạy trong Editor.

Developer tương tác với close, CTA, media, icon và AdChoices qua UIDocument; phần vẽ vẫn dùng uGUI, giữ sprite close và rating. Pack không tạo EventSystem hoặc input module.
Developer để Canvas game trong dải 0–9999; preview mặc định xếp InFeedAd 30000, HalfScreenCover 30001, HalfScreenAd 30002, FullScreenCover 30003, FullScreenAd 30004. Mỗi UIDocument nhận input cao hơn canvas tương ứng 0.5.
Developer chỉnh Preview Order tại Project Settings > RiseOn > Native AdMob. Developer bấm Create preview settings để tạo `Assets/RiseOn/NativeAdMob/Resources/NativeAdMobPreviewSettings.asset`; mở trang không tạo asset. Preview Order giới hạn 30000–32762 để cả stack và input nằm trong dải native; preview mới đọc giá trị đã lưu.
Developer giữ quyền sở hữu Canvas game; pack không đổi Canvas game hoặc prefab stub vendor. Stack này sắp các view NativeAdMob sở hữu. Developer dùng preview overlay NativeAdMob để kiểm cover/ad của pack; preview fullscreen SDK khác cần do integration SDK đó xếp vào cùng dải native, trên cover.
Developer không dùng timeScale 0 trong Editor làm bằng chứng cho khả năng Hide khi Unity native đã pause.
Maintainer giữ pause đếm holder và trả scale cũ khi holder cuối nhả, kể cả preview bị hủy.

Developer phối hợp với Ads Core đặt Editor Sorting Order của Ads ít nhất bằng Preview Order + 4 để preview mediation do Ads sở hữu đứng trên FullScreenCover NativeAdMob; developer không sửa Canvas game hoặc prefab vendor. Developer gọi trực tiếp SDK vendor kiểm stub của SDK riêng: NativeAdMob không điều phối hoặc thay đổi stub ngoài pack.
