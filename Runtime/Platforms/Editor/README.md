# NativeAdMob — Editor

Developer dùng Play Mode để xem vài layout đại diện ngay khi gọi Show; preview không giả lập network, dwell, retry hoặc lịch xoay quảng cáo.
Maintainer giữ layout đại diện overlay xếp chồng và in-feed media-top/scrim; kiểm layout native bằng thiết bị.
Maintainer giữ các giá trị layout dùng chung đồng nhất với Android/iOS, gồm padding, tier, icon, media, bo góc và badge.

Maintainer giữ assembly preview là runtime với `includePlatforms: []` và constraints `ODIN_INSPECTOR`, `UNITY_EDITOR`.
Unity không cho AddComponent các component preview nếu đổi assembly thành editor-only.
Maintainer giữ Android và IOS assembly compile trong Editor, nhưng chỉ bootstrap preview cài platform khi Play Mode chạy trong Editor.

Developer đặt Canvas của game dưới sorting order -4 (ví dụ -5).
Maintainer giữ thứ tự FullScreenAd (short.MaxValue), FullScreenCover (-1), HalfScreenAd (-2), HalfScreenCover (-3), InFeedAd (-4).
Maintainer kiểm lại order stub của SDK khi nâng SDK; pack không sửa Canvas của game.
Developer không dùng timeScale 0 trong Editor làm bằng chứng cho khả năng Hide khi Unity native đã pause.
Maintainer giữ pause đếm holder và trả scale cũ khi holder cuối nhả, kể cả preview bị hủy.
