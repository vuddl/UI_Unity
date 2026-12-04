# Quy chuẩn UI Unity (uGUI) — v1.0 (10/10/2026)

Nguồn: `Quy_chuan_UI_Unity.docx`. Áp dụng cho mọi project Unity. Mục tiêu: designer chỉnh bố cục trực tiếp trong prefab, UI co giãn đúng trên nhiều màn hình, **code chỉ điều khiển dữ liệu, trạng thái, tương tác**.

Mặc định cho game **ngang** trên PC / điện thoại / iPad. Project dọc hoặc nền tảng khác: chốt lại cấu hình Canvas và bộ tỷ lệ kiểm thử **trước** khi dựng UI.

## 1. Nguyên tắc bắt buộc
- Dùng **uGUI Canvas + RectTransform**. Không dùng IMGUI/NGUI cho screen, popup, HUD.
- Cấu trúc, component, anchor, kích thước, màu, reference **lưu sẵn trong prefab**; prefab xem và sửa được trong Editor.
- Runtime **không** tự tạo cây UI, không AddComponent để chữa thiếu reference, không ghi đè vị trí/kích thước designer đã chỉnh.
- UIManager được instantiate prefab dựng sẵn và quản lý pool (đó là vòng đời view, không phải dựng UI bằng code).
- Ngoại lệ có chủ đích (phải khai báo phạm vi rõ): animation, SafeArea, world indicator, kéo chỉnh HUD, layout component khai báo trong prefab.
- **Không đặt vị trí, kích thước bằng số viết cứng trong code** (vd `anchoredPosition = new Vector2(120, -45)`) chỉ để bố cục. Bố cục nằm trong prefab: anchor, pivot, LayoutGroup.
  - **Được phép** khi chức năng thật sự cần thay đổi vị trí lúc chạy (kéo thả, thanh giá trị, bám theo mục tiêu, hiện cạnh điểm chạm…). Khi đó giá trị phải tính từ dữ liệu/input hoặc từ reference/baseline đọc trong prefab, không dùng hằng số tọa độ; ghi một dòng comment nói vì sao cần.
  - **Không rõ trường hợp có được phép hay không thì hỏi lại người dùng trước khi viết**, không tự quyết.

## 2. Cấu hình Canvas
| Thuộc tính | Mặc định |
|---|---|
| Render Mode | Screen Space Overlay; chỉ dùng Camera khi có nhu cầu cụ thể |
| Canvas Scaler | Scale With Screen Size, Reference Resolution **1920×1080** |
| Screen Match Mode | Match Width Or Height |
| Match (game ngang) | **1** (ưu tiên chiều cao) |

1920×1080 là hệ tọa độ tham chiếu, không phải kích thước cố định cho mọi panel.

**Match theo thiết bị**: chỉ đặt Match theo hướng màn (bảng trên hoặc mục 2b). Thấy cần Match khác cho iPad, tablet hay máy dài thì hỏi người làm trước. Chưa tự viết script đổi Match theo thiết bị; cách đổi sẽ chốt sau.

### 2b. Project màn dọc (Portrait)
Project có `defaultInterfaceOrientation = Portrait` (vd ColorDraw) dùng bảng này thay cho bảng trên:

| Thuộc tính | Màn dọc |
|---|---|
| Reference Resolution | **1080×1920** |
| Screen Match Mode | Match Width Or Height |
| Match (game dọc) | **0** (ưu tiên chiều rộng; máy dài thì dư chiều cao, header/footer neo cạnh) |
| Bộ tỷ lệ kiểm thử | 1080×1920, 1080×2400 (máy dài), 1536×2048 (iPad) |

- Header neo trên, footer/nút chính neo dưới; phần giữa stretch hoặc ScrollRect dọc.
- Vùng banner quảng cáo dưới đáy là phần chừa sẵn của Footer/SafeContent, không để nội dung cuộn bị che.

## 3. Quy tắc RectTransform / Anchor
Neo 9 điểm cho phần tử cố định theo góc/cạnh; container phủ vùng dùng **stretch**; pivot chọn theo hướng phần tử mở rộng.

| Thành phần | Anchor & co giãn |
|---|---|
| Screen, nền | Stretch 2 chiều, offset = 0 khi phủ toàn parent |
| Header | Stretch ngang, neo trên; chiều cao khai báo trong prefab |
| Footer | Stretch ngang, neo dưới; nằm ngoài vùng cuộn |
| Sidebar | Neo trái, stretch dọc; chiều rộng khai báo rõ |
| Body / Content | Stretch vùng còn lại, chừa header/footer/sidebar |
| Nút góc, thanh trạng thái | Neo đúng góc hoặc giữa cạnh tương ứng |
| Popup nhỏ | Neo giữa; giới hạn kích thước theo vùng hiển thị |
| Popup lớn | Stretch có lề; nội dung dài dùng ScrollRect |
| Tâm ngắm | Anchor & pivot (0.5, 0.5), giữa full Canvas |
| Nội dung cuộn dọc | Stretch ngang, pivot trên; cao theo nội dung |

**Cấm**: container neo 1 điểm, rộng/cao = 0, rồi bố trí con bằng tọa độ toàn màn hình. `sizeDelta = 0` hợp lệ khi đang stretch — luôn kiểm tra anchor + kích thước thực, không chỉ nhìn Width/Height.

**Pivot trùng góc/cạnh với anchor**: chọn anchor trước, rồi đặt pivot cùng góc/cạnh đó (neo dưới-trái → pivot (0,0); trên-phải → (1,1); dưới-giữa → (0.5,0)). Khi đó Pos X/Y chính là lề tới mép màn, và phần tử đổi kích thước chỉ mở rộng ra xa mép, lề giữ nguyên. Pivot (0.5,0.5) cho phần tử neo góc là sai: Pos thành vị trí tâm, lề phải tự tính, nút to ra thì lấn ra mép. Ngoại lệ: phần tử neo giữa (popup nhỏ, tâm ngắm) giữ pivot (0.5,0.5); cần scale từ tâm cho nút neo góc thì animate Visual child pivot giữa (mục 11), không đổi pivot của nút.

**Chọn anchor theo ý đồ của demo, không theo góc đo.** Quy tắc pivot trên chỉ áp cho phần tử bám một mép hoặc góc. Trước khi neo, đo lề hai bên của phần tử trong cha trên demo:
- Lề trái ≈ lề phải (lệch ≤ 2 px) → căn giữa theo trục ngang: anchor x = 0.5, pivot x = 0.5. Tương tự với trục dọc. Icon, chữ, badge nằm giữa nút hay thẻ (ví dụ icon và chữ MAP giữa nút) là trường hợp này: anchor và pivot (0.5, 0.5), Pos là độ lệch so với tâm cha, thường bằng 0.
- Lề một bên nhỏ hơn rõ rệt và giữ cố định khi cha đổi cỡ → neo mép đó, pivot trùng mép.
- Không neo góc trên-trái kèm pivot (0, 1) chỉ vì đo tọa độ từ góc trên-trái của demo.

**Đổi pivot bằng code phải giữ nguyên vị trí.** Inspector tự bù vị trí khi đổi pivot, còn gán `rectTransform.pivot` bằng code thì không, nên object dịch đi (pivot 0.5 → 0 dời ảnh sang trái nửa chiều rộng). Đổi pivot bằng code thì bù lại `anchoredPosition += (pivotMới − pivotCũ) × size`, rồi so lại với `DemoOverlay`.

**Làm tròn giá trị RectTransform**: đặt xong (kéo tay hoặc đo theo demo) thì làm tròn Pos X/Y, Width/Height, Left/Right/Top/Bottom về **số nguyên**; không để số lẻ kiểu `123.4567`. Anchor/pivot giữ số gọn (0, 0.5, 1 hoặc tỷ lệ có chủ đích). Scale giữ **1**, trừ khi animation cần hoặc thu nhỏ cả cụm theo mục 4b.

## 4. Layout Group & quyền điều khiển layout
| Nhu cầu | Cách dựng |
|---|---|
| Khối xếp dọc | VerticalLayoutGroup; spacing/padding trên group |
| Lựa chọn ngang | HorizontalLayoutGroup; LayoutElement min/preferred/flexible |
| Ô cùng kích thước | GridLayoutGroup khi cell size đã xác định |
| Nội dung dài | ScrollRect + Mask; ContentSizeFitter chỉ trên trục cần fit |
| Ảnh giữ tỷ lệ | AspectRatioFitter hoặc Preserve Aspect (Fit/Crop) |
| HUD kéo vị trí tự do | RectTransform tự do theo anchor; không để group điều khiển |

- **Mỗi trục chỉ một cơ chế quyết định kích thước** — không để LayoutGroup, ContentSizeFitter và script cùng tranh quyền.
- **Không lồng Layout Group** (group trong group trong group): mỗi lần đổi là rebuild cả chuỗi. Khung ngoài dùng anchor/stretch; chỉ dùng group ở cấp danh sách thật sự xếp hàng. Bắt buộc lồng thì tối đa 2 cấp và có lý do.
- **Item trong ScrollRect** (con của Content có Horizontal/Vertical/Grid LayoutGroup):
  - Mỗi loại item phải có **prefab gốc riêng** (vd `ShopItem.prefab`), view kéo reference prefab đó qua `[SerializeField]`. Không dựng item bằng code, không nhân bản một item đang có trong scene.
  - Item sinh ra bằng **pool trong code**: lấy từ pool khi cần, trả về pool (tắt + reset trạng thái, gỡ listener) khi thừa. Refresh danh sách thì tái dùng item cũ, không `Destroy` rồi `Instantiate` lại toàn bộ.
  - **Đánh giá hiệu năng trước khi chọn kiểu cuộn**, ghi lý do vào view:
    | Tình huống | Chọn |
    |---|---|
    | Số item nhỏ, cố định (≲ 20–30), item nhẹ | ScrollRect thường + LayoutGroup + pool |
    | Nhiều item (≳ 50), không giới hạn hoặc tăng theo dữ liệu (bảng xếp hạng, inventory, shop lớn), hoặc item nặng (nhiều Image/TMP, sub-layout) | **Infinite / recycle scroll** (project có sẵn thì dùng cái của project, vd `LoopScrollRect`), chỉ giữ số item đủ phủ viewport + đệm |
    - Ngưỡng trên chỉ là điểm bắt đầu; quyết định bằng **Profiler trên máy yếu nhất mục tiêu**: thời gian mở màn, spike `Layout.Rebuild`/`Canvas.SendWillRenderCanvases` khi cuộn, bộ nhớ. Không đạt → chuyển sang recycle scroll.
    - Recycle scroll theo đúng yêu cầu của component đó (prefab item, cách đặt LayoutGroup/size); không trộn thêm ContentSizeFitter hay script tự đặt vị trí.
- GridLayoutGroup không tự chia cell vừa chiều rộng → chọn cách chia cột rõ ràng. Nút chia đều hàng → flexible width.
- Phần tử trong group chỉnh bằng LayoutElement và padding/spacing của group. Ẩn nhóm tùy chọn thì bố cục phải thu hồi khoảng trống.

## 4b. Bố cục theo cụm và nhiều tỉ lệ màn hình

Chia màn thành các vùng chức năng trước khi đặt nút. Với mỗi cụm, tạo hoặc dùng lại một GameObject trống có RectTransform bao đúng vùng của cụm. Ví dụ trong HUD, `SafeContent → UpgradeGroup → DamageButton → Icon, Label`. Hai nút nâng cấp còn lại cũng là con trực tiếp của `UpgradeGroup`. Khi dời cụm trong Editor, cả ba nút phải đi cùng nhau và giữ bố cục nội bộ.

Neo cụm theo màn hình hoặc vùng cha. Căn các nút theo mép, tâm, padding và khoảng cách bên trong cụm. Dùng anchor, pivot, stretch và layout khai báo trong prefab để phân bổ phần diện tích tăng giảm. Không dùng script đặt lại vị trí các cụm hoặc nút theo độ dài màn hình. Các chuyển động phục vụ tương tác ở mục 1 vẫn áp dụng.

Lấy 1080×1920 cho game dọc hoặc 1920×1080 cho game ngang làm mốc. Giữ tương quan kích thước, thứ tự và độ nổi bật giữa các cụm khi đổi tỉ lệ. Khoảng trống có thể co giãn theo vùng. Kiểm tra ở Game View theo mục 15.

**Chọn cơ chế cho từng cụm** trước khi dựng, ghi lựa chọn vào báo cáo:

| Nội dung của cụm | Dùng |
|---|---|
| Số phần tử cố định, bố cục riêng (header, cụm nút HUD, thẻ thông tin) | Anchor và pivot trong cụm |
| Các phần tử cùng loại xếp hàng, số lượng ít và cố định (2 thẻ gói, 3 tab) | Horizontal / Vertical / Grid LayoutGroup với spacing cố định |
| Số phần tử theo dữ liệu, có thể vượt vùng hiển thị (shop, inventory, xếp hạng) | ScrollRect + pool (mục 4); không thu nhỏ để nhét vừa |
| Một ảnh cần giữ tỉ lệ khi vùng cha đổi | AspectRatioFitter hoặc Preserve Aspect |

**Thu nhỏ cả cụm khi không vừa màn.** Cụm nội dung cố định phải hiện đủ (ví dụ hai thẻ gói Gems cạnh nhau) mà màn ngắn không còn đủ chỗ thì thu nhỏ đều cả cụm bằng một hệ số duy nhất trên `localScale` của GameObject cụm:
- Cùng một hệ số cho cả hai trục. Thẻ, icon, chữ, viền, padding và khoảng cách giữa các thẻ nhỏ đi cùng tỉ lệ, nên tương quan giữa các thành phần giữ nguyên. Không chỉnh riêng kích thước con, spacing hay cỡ chữ để ép vừa.
- Hệ số = min(1, vùng còn trống ÷ kích thước thiết kế của cụm), đo theo cả hai trục. Kích thước thiết kế đọc từ RectTransform trong prefab, không viết cứng. Chỉ thu nhỏ, không phóng to quá 1.
- Không mất nội dung: mọi chữ vẫn đọc được, không cắt, không chồng lên cụm khác. Hệ số cần xuống dưới khoảng 0.8 hoặc chữ nhỏ quá mức đọc được thì dừng và hỏi người làm (đổi bố cục, chuyển sang ScrollRect, hay chấp nhận).
- Tính khi màn bật và khi kích thước màn hoặc safe area đổi, không chạy trong `Update`. Ưu tiên component có sẵn của project; chưa có thì hỏi trước khi viết. Đây là ngoại lệ duy nhất cho quy tắc scale = 1 ngoài animation, và animation phải đặt trên Visual child để không ghi đè hệ số này.
- Cụm danh sách theo dữ liệu thì không thu nhỏ; dùng ScrollRect.

## 5. Phân lớp & vòng đời UIManager
UIManager khởi tạo ở Startup, `DontDestroyOnLoad`, **duy nhất 1 instance**; scene sau không tạo thêm manager hay EventSystem trùng.

| Lớp | Trách nhiệm |
|---|---|
| Screens | Điều hướng màn chính, quản lý screen đang active |
| HUD | Module chung + module riêng từng mode |
| Popups | Stack popup, modal, focus, Back, chặn input |
| Notifications | Hàng đợi, số lượng đồng thời, thời gian hiển thị, pool |
| WorldIndicators | Nhãn nhân vật, damage; chiếu tọa độ hoặc world canvas |
| Overlays | Loading, fade, transition; thứ tự hiển thị quy định |

Đây là lớp trách nhiệm, không bắt buộc mỗi lớp một Canvas. Chỉ tách Canvas khi thứ tự render / tần suất cập nhật đòi hỏi **và đã đo chi phí**. Overlay chuyển cảnh trên cùng; popup modal phải che và chặn đúng các lớp dưới.

**Đặt `sortingOrder` rõ ràng**: mỗi Canvas (gốc và sub-canvas có Override Sorting) khai báo `sortingOrder` cố định theo lớp, không dựa vào thứ tự hierarchy hay thứ tự instantiate. Gợi ý dải: Screens 0, HUD 100, Popups 200, Notifications 300, Overlays 1000; popup chồng nhau tăng dần trong dải của lớp.

## 6. Cây prefab chuẩn
```
Screen/Popup
├─ Background            (full Canvas)
└─ SafeContent
   ├─ Header
   ├─ Body
   │  ├─ Navigation
   │  └─ Content | ScrollView
   └─ Footer
```
- Nút Back, Close, Save, Play để **ngoài vùng cuộn** khi cần luôn truy cập.
- HUD chia module: `SharedHUD`, `<Mode>HUD` (vd DeathmatchHUD, TeamHUD, ZombieHUD…). Chỉ bật module của mode hiện tại; không gom mọi mode vào một view lớn với điều kiện chồng chéo.

## 7. SafeArea & tâm ngắm
- Background, hiệu ứng phủ màn hình, tâm ngắm dùng **toàn Canvas**. Chỉ nội dung cần tránh tai thỏ/vùng hệ thống mới vào SafeContent. Không lồng nhiều lớp SafeArea.
- Tâm ngắm **ngoài SafeContent** để luôn ở tâm màn hình, kể cả SafeArea bất đối xứng.
- SafeArea chỉ cập nhật khi kích thước màn hình hoặc safe rect đổi; không tự đổi reference resolution (vd về 1280×720).

## 8. Reference & dữ liệu
- View giữ **serialized reference** tới Text, Image, Button, RectTransform cần dùng. Thiếu reference → log lỗi có ngữ cảnh để sửa prefab; **không âm thầm tạo UI thay thế**.
- **Không tìm object bằng tên.** Áp dụng cho màn mới và cả màn cũ khi ghép lại, trong script logic lẫn animation:
  - Cấm `transform.Find`, `GameObject.Find`, tìm theo tag, so `name`, và cả `GetChild(i)` hay `GetComponentInChildren` để dò một phần tử cố định.
  - Mọi phần tử cần dùng là field `[SerializeField] private`, kéo sẵn trong prefab, đúng object và đúng kiểu component. Danh sách cố định dùng mảng serialized đúng thứ tự.
  - Lớp C# thường dùng chung (motion, helper) nhận reference từ view qua tham số, hoặc từ một component giữ reference gắn sẵn trong prefab.
- **Không tự tạo thêm lúc chạy** để bù phần thiếu: không `new GameObject`, không `AddComponent`, không dựng UI bằng code. Thiếu thì thêm vào prefab rồi kéo reference. Item danh sách và view do UIManager hoặc pool sinh từ prefab đã kéo sẵn vẫn được phép.
- Màn cũ đang tìm bằng tên mà được ghép lại: đổi sang reference luôn trong lần đó. Phiên Ghép UI báo Nối logic và Animation danh sách field cần thêm.
- Gameplay cập nhật model/data store → Presenter/View nhận Action/event (máu, đạn, điểm, inventory, trạng thái trận…).
- Subscribe/unsubscribe **đối xứng**; khi mở view, đồng bộ snapshot hiện tại trước khi nhận cập nhật tiếp.

## 9. Text & hình ảnh
- Text của nút stretch trong vùng nút có padding; không giữ width cũ của label khi đổi kích thước nút.
- Quy định font, cỡ chữ, alignment, wrap, overflow. Auto size chỉ trong khoảng dễ đọc; không thu chữ quá nhỏ để che lỗi bố cục.
- Ảnh giữ tỷ lệ gốc: Fit (thấy đủ) hoặc Crop có kiểm soát; không kéo méo.
- Tên map, trạng thái khóa, Coming Soon là các vùng riêng; map mở được xếp trước theo mode; lớp khóa tối vẫn thấy ảnh nền.
- Bảng điểm: cột độ rộng nhất quán (tên, vai trò, kill, death). Khi mở bảng tổng kết, ẩn thanh thông tin trận trùng lặp phía trên.

## 10. Input & mobile multitouch
- Joystick, Aim, Fire, vùng vuốt camera **quản lý pointerId riêng**; một ngón không chiếm input của ngón khác. Aim giữ theo pointer down, kết thúc khi pointer up hoặc cancel.
- Khi đóng view, mất focus hoặc mở modal chặn gameplay → giải phóng trạng thái đang giữ, đưa input về zero.
- Vùng trang trí **không nhận raycast** (Raycast Target = off).
- Popup khai báo rõ có chặn gameplay, camera, nút bên dưới hay không.

## 11. Animation & feeling UI
- Screen, popup, thông báo có animation vào/ra và phản hồi chọn. UI cần chạy khi pause dùng **unscaled time**.
- Animation lưu và khôi phục **baseline từ prefab**; không dùng kích thước hardcode làm điểm kết thúc.
- Ưu tiên animate **CanvasGroup** hoặc một **Visual child** bên trong container. Không animate anchoredPosition/size do LayoutGroup điều khiển.
- Bị ngắt hoặc mở/đóng liên tục: alpha, scale, interactable, blocksRaycasts phải về trạng thái hợp lệ.
- Text đếm ngược chỉ pulse khi số đổi. Thông báo/damage có vòng đời rõ, không reset tween mỗi frame. Hiệu ứng không che tâm ngắm, không làm sai vùng chạm.

## 12. Hiệu năng & code
- **Ẩn UI bằng `SetActive(false)` hoặc CanvasGroup** (alpha 0 + `interactable`/`blocksRaycasts` = false), **không chỉ đặt alpha = 0** của Image/Text: phần tử vẫn render, vẫn nhận raycast. Ẩn lâu → tắt object; ẩn/hiện thường xuyên hoặc đang fade → CanvasGroup (tắt luôn `Canvas` con nếu có để khỏi rebuild).
- Chỉ update mỗi frame cho hành vi liên tục thật (tween, chiếu world indicator). Timer chỉ đổi text khi số giây đổi.
- Cache reference; tránh `Find`, `GetComponent` lặp, nối chuỗi, rebuild layout không cần thiết trong `Update`.
- Pool damage text và notification; giới hạn số lượng hiển thị, trả về pool khi xong.
- Code tách hàm rõ, thụt lề nhất quán, không nhồi nhiều lệnh một dòng. Debug Game tách tab, có cấu hình ẩn khỏi bản release.
- Tool dựng/migrate prefab nằm trong **Editor**, chạy có chủ đích, **không tự ghi đè prefab đã chỉnh tay**.

## 13. Quy trình cho project mới
1. Chốt orientation, thiết bị mục tiêu, reference resolution, chính sách Match (project dọc cấu hình riêng).
2. Dựng Startup, UIManager, EventSystem, phân lớp UI; khai báo luồng screen, stack popup, input blocking.
3. Dựng **một screen mẫu** có header, sidebar, scroll content, footer; kiểm tra co giãn trước khi nhân rộng.
4. Lưu prefab, bind reference; tách module HUD theo mode; nối data store bằng event/Action.
5. Thêm animation, xử lý cancel, pause, scene change; đo hiệu năng trên thiết bị mục tiêu.
6. Chỉ chuyển các màn còn lại khi screen mẫu đạt nghiệm thu và designer sửa prefab độc lập được.

## 14. Chỉnh nhanh trong Editor
| Muốn chỉnh | Chỉnh tại |
|---|---|
| Lề, khoảng cách cả nhóm | Padding, spacing của LayoutGroup |
| Rộng/cao ô trong group | LayoutElement (min, preferred, flexible) |
| Nút HUD độc lập | Anchor, pivot, anchoredPosition, size của RectTransform |
| Nội dung dài bị tràn | Viewport, ScrollRect, Content — không kéo footer xuống |
| Text đè nhau | Vùng label, wrap, overflow, bề rộng cột; thử chuỗi dài |
| Hiệu ứng popup | Visual child + CanvasGroup; giữ container layout ổn định |

## 15. Checklist trước khi bàn giao
- [ ] Chụp Game View ở cùng trạng thái trên màn chuẩn, ngắn và dài. Game dọc thử 1080×1920, 1536×2048 và 1080×2400. Game ngang thử 1920×1080, 2048×1536 và 2400×1080. Kiểm tra tương quan giữa các cụm, mọi nút cần hiện còn đủ trong vùng hiển thị, không cắt hoặc chồng lấn ngoài thiết kế. Thử SafeArea bất đối xứng.
- [ ] Tâm ngắm đúng tâm; không chữ đè, ảnh méo, nút vượt khung.
- [ ] Pivot trùng góc/cạnh với anchor (trừ phần tử neo giữa). Phần tử nằm giữa cha trên demo (icon, chữ trong nút) dùng anchor và pivot (0.5, 0.5).
- [ ] Giá trị RectTransform đã làm tròn về số nguyên, scale = 1 (trừ animation và hệ số thu cụm ở mục 4b).
- [ ] `DemoOverlay` (nếu có) inactive khi lưu, không chặn raycast. Khi chốt UI đã gửi danh sách prefab còn `DemoOverlay` cho người làm xoá.
- [ ] Mỗi cụm đã chọn đúng cơ chế (anchor, LayoutGroup, ScrollRect). Cụm thu nhỏ giữ nguyên tỉ lệ nội bộ, chữ còn đọc được, không mất nội dung.
- [ ] Thử nội dung rỗng, dài, nhiều hàng; header/footer không bị cuộn mất.
- [ ] Đổi tab/mode không để lại khoảng trống hoặc HUD mode cũ.
- [ ] Thử mở/đóng nhanh, pause, Back, chuyển scene, nhiều ngón cùng lúc.
- [ ] Chỉnh vị trí/kích thước trong prefab không bị runtime ghi đè (ngoài ngoại lệ đã khai báo).
- [ ] Không có tọa độ/kích thước viết cứng trong code chỉ để bố cục; chỗ đổi vị trí theo chức năng có comment lý do.
- [ ] Mỗi cụm nút có khung cha đúng vùng. Nút căn trong khung đó và giữ đúng bố cục khi vào Play.
- [ ] Mọi field bắt buộc đã kéo reference đúng object; script của màn (logic và animation) không tìm bằng tên, không tự tạo object hay component lúc chạy.
- [ ] Không manager, EventSystem, listener, object UI bị nhân đôi sau nhiều lần mở.
- [ ] Item ScrollRect có prefab gốc, sinh bằng pool; đã đo và ghi lý do chọn scroll thường hay infinite scroll.
- [ ] Canvas có `sortingOrder` rõ ràng theo lớp; không lồng Layout Group thừa; không ẩn UI chỉ bằng alpha.
- [ ] Không lỗi compile/runtime; đã kiểm tra hình ảnh thực tế và chi phí cập nhật UI.

> Compile thành công chỉ xác nhận code hợp lệ. Nghiệm thu UI cần kiểm tra trực quan + tương tác; test trong Editor không thay thế test cảm ứng và hiệu năng trên thiết bị thật.
