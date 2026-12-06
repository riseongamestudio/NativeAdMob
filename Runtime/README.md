# NativeAdMob: hợp đồng tích hợp

Developer tích hợp pack đọc [README gốc](../README.md) để cài đặt và tạo placement.
Maintainer đọc các quy tắc dưới đây trước khi sửa transport hoặc layout:

- [Android](Platforms/Android/README.md)
- [iOS](Platforms/iOS/README.md)
- [Editor](Platforms/Editor/README.md)

## A11. Tích hợp vào game

Developer phải tự chuyển callback sang player loop trước khi gọi API Unity cần main thread.
Pack giữ thread native: Android giao sự kiện qua một HandlerThread; iOS giữ thread callback; Editor gọi đồng bộ.
Developer phải tính trước dữ liệu cần API Unity và chuyển kết quả vào callback native.

Developer phải gọi `FullScreenCover.Hide()` trên mọi đường kết thúc show, kể cả display failure, từ callback độc lập với player loop.
Màn che full dừng Unity; coroutine, Update và callback đã post về Unity không thể gỡ màn che khi loop đang dừng.
Developer dùng `HalfScreenCover` với tỉ lệ 1 nếu cần màn che toàn màn mà không pause.
Developer bật màn che half trước khi mở ad half để giữ đúng thứ tự window trên cả hai nền tảng.
Developer giữ Canvas game trong dải 0–9999; preview/cover dùng dải native 30000–32767, chỉnh tại trang Native AdMob; xem README Editor.

Developer giữ một `InFeedAd` cho mỗi ad unit, gọi `Initialize` trước khi dùng slot và `Dispose` khi bỏ unit.
Callback `onDisplayed` thuộc đúng lần `Item.Show`; hide, initialize lại và dispose hủy callback đang chờ.
Callback trễ không được hoàn tất lần show mới, và callback chỉ chạy một lần.
Developer không chồng vòng retry lên retry native của pack.

## Quyết định cần giữ khi bảo trì

Maintainer giữ readiness do native công bố và cached count đi cùng completion; paid event bám identity ad, độc lập load generation.
Maintainer giữ code 0 riêng cho load thành công; lỗi SDK code 0 đi qua code -1 và message giữ domain, code, message gốc.
Maintainer giữ generation từ C# qua client, Java/Obj-C++ và callback, chụp giá trị trước khi đưa sự kiện vào queue.
Maintainer giữ callback anchor static readonly và chữ ký JNI/PInvoke đồng bộ ở cả hai đầu.
Maintainer giữ preview tức thời với vài layout đại diện; preview không mô phỏng network, dwell hoặc toàn bộ layout engine.
Maintainer sửa cả ba nền tảng khi đổi luật layout chung và kiểm riêng khác biệt native.
Maintainer giữ ad full-screen bằng Activity/presentation để SDK mediation sở hữu foreground và vòng đời hợp lệ.
Maintainer giữ cache ad trong giới hạn một giờ, không hủy ad ấm chỉ để nạp ad khác và không dùng hạn bốn giờ của AppOpenAd.
Maintainer giữ native AdChoices do SDK vẽ, giữ media có kích thước hợp lệ và không thay asset đăng ký bằng view giả.

## Yêu cầu cài đặt

Developer dùng Unity 6000.3 trở lên và Odin Inspector; mọi assembly của pack cần `ODIN_INSPECTOR`, trừ Requirements báo thiếu Odin.
Pack không gọi API Odin, nhưng các pack RiseOn dùng cùng yêu cầu cài đặt.
Developer dùng ad và màn che trên Android/iOS hoặc preview trong Editor. Developer có thể giữ pack khi build desktop/WebGL; pack ghi một lỗi unsupported lúc khởi động mỗi phiên, và các lệnh ad/cover không hoạt động và không ghi thêm lỗi nền tảng.
Developer chọn Standard Google Mobile Ads SDK cho Android tại Project Settings > RiseOn > Native AdMob.


Maintainer giữ các quyết định layout sau khi sửa engine:

## B6. Layout: tháp ưu tiên và luật chữ

Maintainer chỉ hiển thị layout hợp lệ trong rect được yêu cầu và giữ tháp ưu
tiên: (1) nhiều element nhất → (2) bố cục đẹp → (3) phóng to
element quan trọng.

- **Chữ: trọn hoặc một dòng cuộn, không bao giờ cắt.** Thứ tự nhượng bộ:
  **nguyên vẹn > cỡ chữ > cuộn.** In-feed: `TEXT_LADDER_MODES` / `TEXT_LADDER_SCALES` —
  wrapped 1.0/0.85/0.7 → cuộn dòng phụ 0.8/0.65 → wrapped 0.55 → cuộn phụ
  0.5 → cuộn cả headline 0.8/0.65/0.5; nấc cuộn luôn nhỏ hơn cỡ wrapped đã
  thất bại; `NudgeCutTextsWhole` trước mỗi nấc. Overlay rail: trần scale theo
  **bề rộng** rail (160dp→0, 400dp→1), thêm dòng (headline ≤4, body ≤6), hạ
  scale 3 nấc 0.34, rồi mới marquee; `MARQUEE_TEXT_SHRINK` 0.8.
- **Điểm in-feed** (`EvaluatePlan`): di chuyển 1 000 000/px · trống 100/px ·
  lệch tier 1 000 · mỗi chữ cuộn 3 000 · media phải 500 · scrim 6 000 · diện
  tích media −30/% · mỗi element −10 000. Cuộn là giá giữ một element, không
  bao giờ thắng element bị bỏ.
- **Tier là thang cỡ chữ, không phải cỡ ô**. Scorer được leo ROOMY
  cho ô 96dp → **mọi spacing tier phát ra bị chặn theo cạnh ngắn ô**
  (`CellSpacingCapPx` = clamp(shortSide×0.02, 1dp, 5dp); CTA padding ≤
  shortSide×0.035; scrim pad = clamp(shortSide×0.015, 1dp, 4dp)).
- **Asset rỗng không chiếm chỗ**; creative thiếu asset → **ẩn,
  nhường chỗ**, không loại ad. Validator chỉ chặn vì chính sách (chữ cắt, media
  dưới sàn, đè nhau).
- **Sàn 72dp** (`MIN_ICON_ROW_TEXT_WIDTH_DP`): headline cạnh icon phải còn
  ≥72dp chữ, không thì icon đứng riêng, chữ full width. **Một neo mỗi khối**: icon đứng riêng thì chữ căn giữa dưới nó; icon cạnh thì lề trái.
- **Icon ngồi hàng nút lấy chiều cao nút** (`min(iconTier, ctaHeight)`).
- Box lấy cỡ từ ô/ad, chữ từ box: CTA = clamp(shortSide×0.18, 24dp, 36dp),
  badge = clamp(shortSide×0.10, 15px, 18dp); tỉ lệ chữ 0.45 / 0.55. Ngưỡng
  viết dp; vài sàn px có chủ ý (15, 19, 256).
- Cả rect click được; latch chống double-click nhả theo visibility (in-feed,
  half) / focus (full).
- Maintainer lập kế hoạch né trong `onMeasure` theo kích thước thật và giữ khóa idempotent khi yêu cầu layout lại; không để vòng measure → mutate → layout chạy mãi.

## B7. Media: sàn chính sách và template

- **Asset chính luôn qua `MediaView`/`GADMediaView`.** `setImageView()` là
  AdMob từ chối request với mã 3. Ảnh fallback là `ImageView` **con** của
  MediaView.
- **120dp chỉ cho creative có video**; ảnh: thang 56/88/120dp, sàn **48dp**
  (`MediaPolicyFloorPx`). Video không vừa → layout **không media** (không video
  nhỏ, không ảnh tĩnh trong MediaView, không scrim). Ô 96dp trên máy thật
  **không bao giờ hiện video**.
- **Không cắm view vào TRONG MediaView**: con của nó thuộc SDK,
  không sống qua bind. Ambient là anh em đứng sau.
- **Nền đen MediaView là chủ đích**; band letterbox bằng màu panel,
  đen chỉ cho video.
- **Media trái**; `MEDIA_RIGHT` phạt 500, không thắng hoà.
- **Scrim là phương án cuối** (penalty 6 000): ảnh FIT + ambient crop-phủ dim
  55% sau, **một** veil `#B3000000` phủ toàn ô, khối chữ neo đáy. Ambient chỉ
  cho scrim. `IsAllowedScrimOverlay` cho chữ trong khối scrim đè
  media.
- **Video không bao giờ làm nền**.
- **Không hardcode ratio fallback**: không báo → nguyên dải trống lớn nhất đã
  qua sàn; có báo → box đúng cỡ, nở tới giới hạn thật, slack chia đôi
  khi đo layout. `DEFAULT_MEDIA_ASPECT_RATIO` chỉ để thăm dò.
- Band MEDIA_TOP in-feed nuốt height thừa (min = plan size để validator đo
  không đổi).
- Overlay side-media: aspect < 0.85 **nghiêm ngặt**, panel ≤
  1.3×W, share ≤ 0.56, cột media cao đúng aspect, rail ≥ 120dp.

## B8. Layout side-media: biến thể đẹp không bao giờ được chật hơn bản gốc

Creative dọc + panel đủ thấp → media cột trái, mọi thứ vào rail phải —
**MEDIA_LEFT thuần**. Media để thừa height → CTA (và có thể body) rơi xuống
dưới — **MEDIA_LEFT có element ở dưới**. Biến thể thứ hai sinh ra để làm đẹp
biến thể thứ nhất, nên:

> Ad nào bày vừa ở bản thuần thì phải bày vừa ở bản có element ở dưới.

Có element ở dưới thì media bỏ tràn mép trái, bắt đầu cùng mép với mọi element
— mép đó **cắt từ ngân sách cũ, không cộng thêm**:

```
x = (khe media ↔ rail) + (padding phải panel) = 2 × SideRailPadding(railOuterPlain)
share = x / 3   (px nguyên, Android)
dư 1 → khe media↔rail;  dư 2 → mép trái + mép phải (cặp cân)
lòng rail = W − media − x   (cả hai bản, đúng từng pixel)
```

Nên `ConfigureResponsiveSideRail` nhận cùng đầu vào → cùng kết quả;
`railScaleCap` đọc bề rộng cột **bản thuần**. Maintainer cần lưu ý: trong
`sideRow` media width cố định, rail mang weight — padding-left cho `sideRow`
mà không cắt từ ngân sách là trừ thẳng vào rail. Android
`OverlayAdContentView` nhánh `if (sideMediaLayout)` (`sidePaddingBudget`,
`sideRowLeftInsetPx`, `railGap`, `sideRowRightPadding`); iOS
`ROOverlayAdContentView.mm` nhánh `if (_sideMediaLayout)`. Mọi thứ đo từ mép
media cộng mép trái đó; badge Ad trong side-media **né media**, bám mép phải
media, control trái đứng cạnh. Maintainer đối chiếu tổng padding trái, khe và
padding phải với ngân sách `x` khi kiểm cây view.

## B9. Padding ngang: một hằng số, ba nền tảng

`5dp`: hai mép panel, margin element dưới, **trần** padding rail (thật =
`max(2, min(5, railOuterWidth×3%))`). Ba mép của side-media có element dưới
**không** lấy hằng này (B8).

| Nơi | Hằng số |
|---|---|
| Android | `OverlayAdContentView.HORIZONTAL_PADDING_DP` |
| iOS | `kROHorizontalPadding` |
| Editor | `EditorAd.ContentHorizontalPaddingDp` |

Ô in-feed: **padding 0** — chỉ còn thụt góc bo (B11) và dải badge khi phần tử
trên cùng là chữ.

## B10. Overlay: sân media và né control

Một câu: **media mọc từ stack lên, theo aspect (có báo; không báo =
nguyên sân), trong sân cố định: hai bên không vượt lề 5dp đồng bộ; trần = mép trên panel; vươn vào dải control thì hai cột
close/timer là tường. Nở tới tường đầu tiên; slack chỉ khi bị chặn ngang, chia
đôi căn giữa.**

- Bốn ứng viên: len khe hàng control trên / dưới hàng control trên /
  len khe giữa hai control bám mép ngay dưới badge / dưới control mép. Chọn
  media to nhất; control **di chuyển theo**; badge được đè, close/timer phải
  né. Maintainer giữ nhánh `layoutUnrenderable` của Android và nhánh
  last-resort của iOS khi không ứng viên nào chứa được sàn media. Half chạy
  cùng maximizer.
- **Chỉ tường nhìn thấy**; ứng viên control-mép bắt đầu `top = 0`.
- **Cả hai vị trí close/timer là vật cản** dù nút nào đang hiện;
  **không buffer**. Khoảng trống là [trái..phải] thật, căn giữa trong khoảng.
- **Thang co chrome chạy cho cả hai format**; bộ sàn gọn là mặc
  định của stacked-avoid nhưng **không xoá padding ngăn hàng**; icon đã bị tiêu thì settle không nở lại.
- Margin media tính từ mép padding cột → trừ `paddingLeft`.
- Half: **một resolver chiều cao** (`ResolveHalfScreenPanelHeight`), cover
  dùng chung; panel đo chiều cao **nhận được**.
- Panel thấp **tôn trọng ratio**: media → icon-hero → ticker (< 120dp) → nới
  tới 48dp khi ticker cũng không vừa. Stacked half né dải control trước, co
  CTA 44→36, icon 36→28, padding; chỉ đè media khi thật sự không vừa.
- Maintainer kiểm `layoutUnrenderable` khi creative không vừa panel, kể cả
  full-screen; control box là 30dp và close vẽ hai nét.
- Maintainer chẩn đoán ad **đang hiện** bằng [cây view và log Android](Platforms/Android/README.md#chẩn-đoán-layout-trên-thiết-bị), đối chiếu panel, box, top, interval và slack trong mã tránh control.

## B11. Bo góc ô in-feed

`InFeedAd.Settings.RoundCornerPx` là mặc định; **bán kính thật đi theo rect
qua `Initialize(sizePx, roundCornerPx)` → `ConfigureSlot`** (unit ấm từ khởi
động, ô đo sau). Kẹp ở nửa cạnh ngắn. Hình học: `d = ceil(r × (1 − 1/√2))`
(`CornerInsetForRadius` / `kROCornerInsetRatio` / `EditorAd.inFeedCornerInsetRatio`).

- Layout thường: **nội dung thụt vào chạm khít góc bo** — cột ngoài tiêu khoản
  thụt làm padding; engine đo media theo `ContentWidth/Height`.
- Scrim: **ảnh nền phủ hết ô và bị cung cắt** (`clipToOutline` /
  `clipsToBounds`), cột ngoài không thụt, khối chữ tự lùi.
- **Thụt là SÀN, không cộng**: `scrimPad = max(padding ô, cornerInset)`; badge
  `edgeInset = max(CONTENT_EDGE_INSET_PX, cornerInset)`.
- Badge trên root, tự mang thụt, mọi template kể cả scrim.
- Màu trong suốt vẫn clip.
- Developer đổi bán kính từ đơn vị canvas sang px trước khi truyền cho pack.

## B12. Badge Ad và AdChoices

- Maintainer giữ nhãn attribution đúng `Ad`, luôn hiện cùng quảng cáo.
- Maintainer giữ AdChoices do SDK vẽ và click; `ADCHOICES_TOP_RIGHT` chọn góc, không điều khiển khoảng thụt.
- Maintainer giữ padding NativeAdView và margin bù của nội dung Android khi chỉnh AdChoices in-feed; setAdChoicesView không bảo đảm dời dấu SDK.
- Maintainer giữ chỉnh constraint của GADNativeAdAttributionView trên iOS khi inset in-feed, bỏ qua frame của view do Auto Layout quản.
- Maintainer kiểm log `In-feed AdChoices` và cây view khi nâng GMA; cấu trúc lớp overlay nội bộ SDK không có hợp đồng ổn định.
- Developer kiểm riêng AdChoices overlay trên thiết bị; Editor chỉ vẽ glyph đại diện 15dp.

## B13. Slot in-feed: xoay vòng, dwell, watchdog

Xoay theo **số lần xuất hiện**; `DWELL_REFRESH_INTERVAL_MS` 30s chỉ cho slot
không bao giờ ẩn.

- **Liếc không phải lượt**: `MIN_DWELL_MS` 4s trước khi hide được
  xoay; `MIN_SWAP_INTERVAL_MS` 3s giãn đổi.
- **Xoay trong lúc ẩn**, sau khi frame commit hide (post từ frame callback).
- **Foreground là resume, không phải rotation**: chỉ present slot
  trống; đọc tuổi ad bằng elapsed real time ở đây.
- Activity nền: window không vẽ → chờ foreground, không coi là lỗi.
- Watchdog 1s: materializing kẹt (`MATERIALIZING_ENTRY_TIMEOUT_MS` 20s, lưới
  cuối); active không bao giờ visible (`ACTIVE_ENTRY_VISIBILITY_TIMEOUT_MS` 3s,
  chỉ khi có Show đang chờ — prefetch lúc feed ẩn không được vứt).
- Hẹn giờ hết hạn arm **tại nơi entry ra đời**.
- Show khi chưa sẵn sàng → re-arm delay hiện tại, không tính hỏng; slot hỏng
  display liên tục đi qua backoff.