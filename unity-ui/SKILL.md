---
name: unity-ui
description: Quy chuẩn và quy trình dựng / ghép UI Unity uGUI theo ảnh demo (Canvas, prefab, screen, popup, HUD, UIManager, script UI). Dùng khi tạo, sửa, ghép hoặc review UI trong project Unity có Assets/ và ProjectSettings/, nhất là khi ghép màn theo ảnh demo, cắt 9-slice, căn chữ TMP, tạo prefab tái dùng, danh sách cuộn. Gõ /unity-ui để mở phiên tổng UI_Skill cùng ba phiên Ghép UI, Nối logic, Animation. Animation dùng skill unity-ui-animation đi kèm trong cùng bộ.
---

# Unity UI: chuẩn dựng + ghép theo demo

Dùng cho mọi project Unity uGUI, với Claude Code, Codex hay agent khác. Tài liệu trong `references/`:

| File | Đọc khi |
|---|---|
| `references/ui-standard.md` | Luôn đọc trước khi dựng, sửa hoặc review UI: Canvas, anchor, LayoutGroup, bố cục theo cụm và nhiều tỉ lệ màn hình, UIManager, checklist bàn giao (mục 15). |
| `references/assembly-guide.md` | Khi ghép màn theo ảnh demo: đo khớp pixel, sprite và 9-slice, font, prefab, danh sách cuộn, quy trình an toàn, animation show/hide (mục 10). |
| `references/session-flow.md` | Khi người dùng gõ `/unity-ui`, hoặc phiên này được giao vai Ghép UI, Nối logic, Animation: mở phiên, chia việc, báo cáo, lượt dùng Unity, cách làm ở Codex. |
| `tools/UIOverlay/` | Tùy chọn: tool Editor chụp Game View ở ba tỉ lệ và chồng ảnh demo; cách dùng ở mục 4 `assembly-guide.md`. |
| `references/example-as92.md` | Chỉ để tham khảo cách áp dụng vào một project thật; không phải quy tắc. |

## Khi người dùng gõ /unity-ui

Chat chưa có vai: trở thành **UI_Skill** và mở luồng theo `references/session-flow.md`. Chat đã có vai (được giao trong brief hoặc người dùng ghi kèm lệnh): làm đúng vai đó, không mở thêm phiên.

## Bốn quy tắc cứng

1. **Không để ảnh bẹp, méo.** Ảnh Simple giữ đúng tỉ lệ sprite. Chỉ cắt 9-slice tại đoạn kéo giãn được theo trục tương ứng. Giữ trọn các góc đặc biệt trong ô góc cố định. Ảnh Sliced phải có khung ≥ tổng border ÷ PPUM. Ảnh có gradient: không cắt 9-slice xuyên gradient (mục 4 `assembly-guide.md`).
2. **Không chắc thì hỏi người làm trước**, đưa ra 2–3 phương án kèm khuyến nghị. Ví dụ những chỗ phải hỏi: layout hoặc chức năng đặc biệt, cơ chế cuộn lạ, nút thừa/thiếu so với demo, logic khôi phục hay viết mới.
3. **Khớp demo sát nhất có thể**: đo từ ảnh demo, không ước lượng bằng mắt.
4. **Reference đầy đủ, kéo sẵn trong prefab.** Màn mới hay màn ghép lại đều không tìm object bằng tên và không tự tạo thêm lúc chạy. Chi tiết ở mục 8 `ui-standard.md`.

## Trình tự làm việc

1. Đọc `references/ui-standard.md` (và `assembly-guide.md` nếu ghép theo demo).
2. Đọc mọi ảnh demo. Quét sprite của bộ UI. Tìm màn đã có cùng cấu trúc để tái dùng.
3. Hỏi những điểm chưa rõ trước khi dựng. Chưa chốt loại chữ và cách làm outline/shadow thì hỏi theo mục 2b, chưa chốt safe area thì theo mục 2c `session-flow.md`.
4. Chia màn thành các vùng, bọc mỗi cụm nút trong một GameObject trống có RectTransform bao vùng của cụm. Neo cụm theo vùng cha và căn từng nút theo cụm. Dựng hoặc ghép theo checklist của `assembly-guide.md`, từng bước nhỏ, mỗi bước lưu một lần.
5. Kiểm tra:
   - So với demo đặt trong prefab (`DemoOverlay`, mục 4 `assembly-guide.md`), lưu prefab với `DemoOverlay` inactive.
   - Kiểm tra Game View ở ba tỉ lệ chuẩn, ngắn và dài theo chiều game. Ghi các kích thước đã thử và chỗ còn lệch.
   - Rà soát ảnh méo.
   - Không mất script hay reference. Không field bắt buộc nào bị trống, không còn chỗ tìm bằng tên.
   - Không còn object thừa.
   - Safe area đúng mục 2c `session-flow.md`.
   - Đi hết checklist mục 15 của `ui-standard.md`.
6. Animation show/hide: dùng skill `unity-ui-animation` (là một phần của bộ này, nằm cạnh `unity-ui` tại `../unity-ui-animation/SKILL.md`; trong luồng nhiều phiên do phiên Animation làm). Không hỏi cài. Hỏi người làm muốn animation thế nào và đề xuất 2–3 phương án kèm khuyến nghị trước khi làm (mục 10 `assembly-guide.md`).
7. Báo lại: đã làm gì, chỗ còn lệch và lý do, câu hỏi còn mở.
8. Khi người làm chốt UI: gửi danh sách prefab còn `DemoOverlay` để họ tự xoá (mục 9 `assembly-guide.md`).

## Ràng buộc chung

- Không sửa `.prefab`, `.unity`, `.asset` bằng công cụ text. Chỉ sửa qua Unity Editor API hoặc Unity MCP.
- Người dùng đang mở prefab và còn thay đổi chưa lưu: chờ họ lưu rồi mới sửa.
- Logic màn (script, nối dữ liệu) tách khỏi việc ghép layout. Ghi lại danh sách object và reference mới cho người nối logic.
- Không commit nếu chưa được yêu cầu.
