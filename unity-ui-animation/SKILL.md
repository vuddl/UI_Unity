---
name: unity-ui-animation
description: Khảo sát UI Unity, nhận bàn giao màn từ unity-ui, đề xuất và ghép animation mở, đóng, chuyển tab, chọn item và hiệu ứng nhấn cho popup, HUD và màn kết quả.
---

# Unity UI Animation

## Tiếp nhận và setup project

Khi được gọi để mở luồng Animation, xác định project hiện tại. Nếu có unity-ui, ưu tiên tìm phiên Animation của skill đó bằng danh sách chat và thông tin bàn giao. Xác minh đường dẫn project và nội dung chat trước khi chọn. Dùng lại phiên phù hợp, kể cả khi người dùng gọi từ một chat khác. Chỉ tạo phiên Animation khi chưa có phiên phù hợp; có thể đổi tên chat hiện tại nếu người dùng chọn cách đó. Khi chuyển chat, chuyển cả yêu cầu và tham chiếu màn, tránh xử lý hai lần. Nếu môi trường thiếu công cụ quản lý chat, tiếp tục trong chat hiện tại và nói rõ.

Đọc một luồng UI thật từ nút mở, bind dữ liệu, show, hide đến lúc đóng hoặc trả về pool. Báo ngắn tên file, class và hàm có thể gắn show/hide/loop. Kiểm tra cách project xử lý input, time scale, backdrop và tween đang chạy.

Kiểm tra thư viện animation trước khi đề xuất: tween (DOTween, PrimeTween…), hiệu ứng UI (UIEffect, UIFX), hạt UI (UIParticle), Spine, Timeline. Dùng thư viện project đã có và đừng thêm thư viện thứ hai cùng chức năng. Thiếu thì hỏi người dùng có muốn cài không, nêu tên, nguồn và lý do. Khi chưa có tween, đề xuất [DOTween](https://dotween.demigiant.com/) bản miễn phí; hiệu ứng UI và hạt chỉ đề xuất khi màn cần. Bản trả phí hoặc cần đăng nhập Asset Store thì để người dùng tự nhập. Cài xong, biên dịch sạch rồi mới dùng. Người dùng không cài thì làm bằng coroutine hoặc Animator sẵn có.

Ở lần setup đầu, đọc cả gameplay và UI. Báo cho người dùng **style nhận diện, dấu hiệu, nhịp chuyển động và hiệu ứng nền đề xuất**. Hỏi họ chỉnh hoặc chốt trước khi áp dụng. Giữ quyết định trong phiên Animation cho các màn tiếp theo.

- Hiện thực: ưu tiên fade, quãng trượt ngắn và giảm tốc tự nhiên.
- Cartoon: có thể lấy đà, vượt đích và nảy lại; điều chỉnh biên độ theo nhịp chơi.
- Pixel: ưu tiên cạnh sắc, có thể dùng pixel reveal hoặc lóe viền. Chữ xáo ngẫu nhiên tùy nội dung và style.
- Anime / gacha hiện đại: nhanh, sắc, giảm tốc gắt; điểm nhấn bằng vệt sáng quét và cú dập ngắn (logo, tag, dấu nhận); hạn chế nảy.
- **Mọi chuyển động phải hợp style UI.** Đọc art (khung, nút, font, nhân vật) để xác định style trước khi đề xuất; không mang kiểu chuyển động của style này sang style khác (vd nảy mềm cartoon cho UI gacha).
- Dim là mặc định đề xuất. Với pixel hoặc blur, tận dụng backdrop có sẵn. Trên mobile ưu tiên render nền ở độ phân giải thấp; nếu cảnh đứng yên, tái sử dụng ảnh chụp. UI có thể bắt đầu hiện khi pixel hóa đạt khoảng một nửa đến hai phần ba.

Báo phiên đã sẵn sàng nhận màn. Khi phối hợp cùng unity-ui, chuyển màn sau khi ghép UI xong, hoặc sau khi nối xong logic nếu có bước đó. Gói bàn giao gồm project, prefab/script, điểm mở/đóng, sự kiện đã nối và ý đồ hiệu ứng. Nếu công cụ gửi chat khả dụng, gửi vào phiên đã xác minh; chỉ xác nhận bàn giao khi gửi thành công. Skill này cũng nhận yêu cầu trực tiếp.

## Đọc màn và đề xuất

**Nhịp đồng bộ, không có thời gian chết.** Không có quy định ngắn hay dài cố định; điều bắt buộc là các thành phần **tương quan với nhau**:

- Lấy nhịp show chuẩn của game (popup/màn chính) làm **T**. Mọi khối trong màn và các màn cùng game dùng chung nhịp đó; không để phần này nhanh, phần kia chậm.
- Chia màn thành **khối** (header, danh sách, nút điều hướng…). Hiệu ứng con **lồng trong cửa sổ thời gian của khối cha**, bắt đầu khi cha đang chạy, không chờ cha xong.
- Stagger gọn: chỉ các phần tử đang nhìn thấy, tổng lệch nhỏ so với T, cả danh sách xong ≈ cùng lúc với khối cha. Hàng nhiều ô thì cả hàng là một đơn vị.
- Không để màn đứng chờ, không nối đuôi chuỗi dài. Ví dụ sai: popup chứa slider item mở xong rồi từng item mới trượt dần ra.
- Trạng thái có sẵn (đã nhận, khoá, tối) hiện luôn khi show; chỉ diễn khi trạng thái **đổi** (bấm nhận, lên cấp).
- Khoảnh khắc chính (quay thưởng, mở rương, nhận quà) được phép dài hơn T vì người chơi đang chờ nó.

Ví dụ timeline màn Battle Pass (header, list hàng thưởng, nút):

```
t:            0 ──────── 0.5T ──────── T
Header        ████████████████████████   trượt xuống + fade (tiền tệ, tab đi chung)
  Nhân vật    ██████████████████████     trượt từ trái, cùng easing
  Logo           ░░░░████████            dập, chạm đúng lúc header vào chỗ
  Thanh tiến độ         ░░██████████████ fill + đếm số, xong đúng T
  Tag GET!               ░░░██████████   rơi + punch nhẹ, xong đúng T
List          ████████████████████████   hàng trượt lên + fade
  Hàng 1/2/3  ██ lệch 0.1T mỗi hàng, hàng cuối xong ≈ T
  Đường tiến độ ████████████████         mọc tới mốc hiện tại, ◆ bật ở cuối
Nút Back/FIND ████████████████████████   chỉ fade theo list
```

Báo đã nhận tên màn. Đọc hierarchy, prefab và script; đối chiếu Game View hoặc ảnh tham chiếu để nhận diện hình dạng thực. Với content trống ở prefab, kiểm tra nơi sinh và bố trí item lúc chạy. Nhận grid qua các hàng/cột nhìn thấy, kể cả khi đặt tay.

Trước khi ghép, nêu theo từng vùng thật của màn: tên cụm, sự kiện kích hoạt, hướng chuyển động, nhịp bắt đầu và điểm nhấn. Nếu có yêu cầu chờ hoặc duyệt, dừng đúng mốc người dùng chỉ định. Với cảnh đặc biệt có diễn biến riêng, lấy mô tả, ảnh hoặc video tham chiếu từ người dùng. AI tự chọn nhịp trang trí và chi tiết chuyển động theo ý đồ đã có.

- Cụm phụ có thể trượt từ hướng neo kèm fade. Nội dung chính có nhịp riêng theo ý nghĩa, chẳng hạn tiêu đề dậm đúng lúc xác nhận chiến thắng.
- Grid dày có thể hiện so le theo hàng; danh sách dọc theo thứ tự đọc; dải ngang theo chiều đọc. Một biến thể cho thẻ nổi bật là scale 0.5, lóe sáng, bật lên 1.1 rồi hạ về 1 đồng thời lớp sáng tan và hình thật hiện rõ.
- Icon và thông tin đi theo cặp. Số lượng hoặc mô tả chỉ bắt đầu hiện cùng lúc hoặc sau khi icon bắt đầu hiện. Khi đếm số và tween thanh tiến độ, đồng bộ nhịp và giá trị cuối. Chọn hiển thị trực tiếp nếu dễ đọc hơn.
- Khi đổi tab, nội dung cũ/mới trượt theo chiều thao tác. Khi đổi lựa chọn, tập trung phản hồi ở ô được chọn và phần chi tiết thay đổi.
- Dùng nhún, lóe hoặc beam đúng thời điểm chạm nếu hợp game. Loop chỉ thêm theo mục "Loop và nút nổi bật". Phối hợp nhịp kết với màn kế tiếp để tránh hụt hình.

## Mẫu đề xuất cho một màn

Dùng cả khi người dùng chỉ hỏi "màn này bạn đề xuất gì". Đề xuất xong thì dừng, **chưa được trả lời thì không sửa code, prefab hay asset**.

**Chuẩn bị (chỉ đọc):** script và animation đang có của màn, prefab, texture FX và particle trong project, component nút dùng chung. Không chắc về hình hay tỉ lệ file nào thì nói rõ là chưa mở xem.

**Trình bày** ngắn gọn theo thứ tự sau, bỏ mục không hợp:

1. **Đánh giá:** màn xuất hiện lúc nào, ở lâu hay thoáng qua, có cần gây ấn tượng không, người chơi đang làm gì (đọc, chọn, chờ).
2. **Đang có gì:** animation hiện tại và nhận xét. Phần tốt thì đề xuất **giữ**, chỉ bổ sung chỗ thiếu; không đề nghị làm lại từ đầu khi không cần.
3. **Show**, **Hide** (hoặc hiệu ứng khi chọn/xác nhận): vùng, hướng, thời lượng, nhịp, điểm nhấn.
4. **Loop** lúc chờ: nút hoặc hình nào, mẫu nào, biên độ, chu kỳ, lệch pha giữa các phần tử, khi nào dừng. Nêu cả phần **cố ý không loop** và lý do (đang đọc chữ, tốn vẽ lại, nút khoá).
5. **Nhấn nút:** chỉ khi thiếu phản hồi; dùng component chung.
6. **FX / particle:** chỉ khi hợp, kèm tên file, vị trí, lúc xuất hiện, chạy một lần hay lặp. Hỏi duyệt riêng.
7. **Khuyến nghị:** một câu chọn phương án nên làm, và rủi ro đáng chú ý (xung đột với tween khác, dừng khi chọn, vẽ lại mỗi frame).

**Lấy câu trả lời:** show, hide, loop và FX hỏi riêng (Làm như đề xuất / Chỉnh sửa / Không làm). Không có hộp lựa chọn, hoặc người dùng muốn nhanh, thì nhận một tin như: `1 đề xuất; 2 đề xuất; 3 sửa "chỉ thẻ giữa"; 4 không; 5 glow có, hạt không`. Câu nào thiếu thì chỉ hỏi câu đó.

**Trước khi làm:** gửi bảng tổng của mọi màn (màn, show, hide, loop, FX, component và file dùng) để người dùng duyệt lần cuối, rồi làm một lượt.

Ví dụ loop tốt: ba thẻ chọn có tia sáng alpha 0.52 → 0.72, mỗi thẻ lệch pha 0,3 giây, dừng khi bấm chọn. Ví dụ không nên: nhún scale cả thẻ khi người chơi đang đọc.

## Hỏi và chốt từng màn

Khi nhận nhiều màn, bắt đầu sau khi logic của tất cả các màn đã nối xong. Một màn lẻ dùng cùng quy trình với một lượt hỏi.

1. Chụp lại từng màn trong Game View, soạn đề xuất show và hide riêng cho mỗi màn, rồi báo người dùng là bắt đầu phần animation.
2. Đi lần lượt từng màn: cho xem ảnh chụp và đề xuất theo "Mẫu đề xuất cho một màn". Hỏi **show**, **hide** tách riêng, và **loop** nếu màn có đề xuất loop; mỗi câu có ba lựa chọn:
   - **Làm như đề xuất**: ghi nhận đề xuất.
   - **Chỉnh sửa**: đóng hộp hỏi và chờ người dùng mô tả trong khung chat. Nhắc lại ý đã hiểu trong một câu rồi đi tiếp.
   - **Không làm**: giữ nguyên phần đó.
3. Có đủ câu trả lời của màn hiện tại mới sang màn kế tiếp. Hỏi hết các màn, gửi bảng tổng để duyệt lần cuối, rồi mới ghép để Unity chỉ bận một đợt.

Nếu môi trường không có hộp lựa chọn, hỏi bằng tin nhắn với đúng ba lựa chọn đó. Nếu có phiên điều phối (ví dụ UI_Skill của unity-ui), xin lượt dùng Unity ở đó trước khi vào Play, biên dịch hoặc sửa prefab; xong thì trả lượt. Báo về phiên đó khi bắt đầu, khi hỏi xong và khi hoàn tất, kể cả khi người dùng chat trực tiếp tại đây.

## Loop và nút nổi bật

Không loop tràn lan. Quét luồng game rồi đánh giá từng màn:

- **Ở lâu:** main, sảnh, HUD, shop, màn chờ, màn kết quả.
- **Cần gây ấn tượng:** mở game, thắng, nhận thưởng, lên cấp, ưu đãi.
- **Nút chức năng chính:** Play, Buy, Claim, xem quảng cáo (Ads), tiếp tục, và tính năng đang muốn người chơi thấy.

Chỉ đề xuất loop cho nút hoặc hình ở các chỗ trên, thường 1–2 nút mỗi màn (tối đa 3). Nút phụ, nút đóng, popup mở ngắn: không loop. Nút khoá, hết hàng hoặc không bấm được: tắt loop.

AI tự đề xuất kiểu hợp style, hoặc chọn từ mẫu mặc định:

| Mẫu | Dùng cho |
|---|---|
| Nhún scale 1 → 1.05 → 1, nghỉ giữa các nhịp | Play, Claim, nút chính |
| Lóe sáng quét ngang | Buy, ưu đãi, thẻ nổi bật |
| Sáng mờ dần (glow/alpha) | Nút Ads, viền đang chọn |
| Rung icon nhẹ theo nhịp | Quà, rương, icon mời bấm |
| Trôi nổi lên xuống | Logo, nhân vật, vật phẩm trưng bày |
| **Chấm notif đỏ** nhún hoặc nhấp nháy | Mục có việc mới. Điều kiện hiện do logic quyết, animation chỉ diễn khi nó đang bật |

Hỏi loop **cùng lượt với show và hide của màn** (Làm như đề xuất / Chỉnh sửa / Không làm), nêu rõ nút nào, mẫu nào, vì sao.

**Nguồn cho hiệu ứng sáng.** Trước khi đề xuất lóe, glow hay tia, tìm trong project texture và prefab FX có sẵn: glow, beam, shine, spark, ray, flare, halo, star, blink; shader UI; prefab particle. Thứ tự chọn:

1. **Texture có sẵn** trong project, hợp style (pixel dùng ảnh pixel): đặt Image phía sau hoặc trên nút, animate alpha, scale, xoay, hoặc quét ngang trong mask. Giữ đúng tỉ lệ, tắt raycast.
2. **Particle** khi cần hạt bay, lấp lánh, nổ thưởng: dùng UI particle project đã có và prefab FX sẵn có. Giới hạn số hạt và vùng phủ, dừng khi màn ẩn. Project chưa có UI particle thì hỏi trước khi cài.
3. **Không có sẵn:** đề xuất shader hoặc tween màu, hoặc xin ảnh FX từ người làm. Không tự vẽ ảnh mới khi chưa được đồng ý.

**Hợp mới hỏi, và phải được duyệt trước.** FX hoặc particle chỉ đưa ra khi hợp style và vai trò của màn; không hợp thì bỏ qua, không hỏi cho có. Đã đưa ra thì hỏi thành câu riêng, tách khỏi show, hide, loop: dùng **texture FX** nào, **particle** nào, ở nút hay vùng nào, vì sao, có tốn hiệu năng không. Ba lựa chọn vẫn là Làm như đề xuất / Chỉnh sửa / Không làm. Chưa được duyệt thì không thêm FX, không thêm particle, và tween thường vẫn làm bình thường.

Trong đề xuất, ghi rõ tên file texture hoặc prefab sẽ dùng để người dùng duyệt. Ưu tiên additive hoặc alpha theo shader sẵn có, không tạo material mới cho từng nút.

**Chỉ một component dùng chung cho animation nút.**

- Tìm component sẵn có của project trước (component nút nhún, nhấn, pulse) và mở rộng nó. Chưa có thì tạo đúng một component, không tạo class riêng cho từng nút hay từng mẫu.
- Một field chọn mẫu, thêm vài tham số cần thiết (biên độ, thời lượng, khoảng nghỉ). Nút khác nhau chỉ khác giá trị trong Inspector.
- Code của màn bật, tắt hoặc đổi mẫu qua vài hàm ngắn (ví dụ `Play`, `Stop`, `SetPreset`). Không chép code tween vào từng màn, không thêm manager, interface hay config cho việc này.
- Nhấn và loop nằm cùng component: khi đang nhấn thì loop dừng, nhả ra chạy lại, không chồng tween.
- Dừng và trả baseline khi tắt object; không chạy khi màn bị che hoặc tắt. Chọn unscaled hay scaled theo màn.
- Không kéo chữ có filter chụp texture vào loop scale nếu phải bật cập nhật theo transform (tốn vẽ lại mỗi frame): nhún phần nền, icon, hoặc cả nút khi chữ không cần cập nhật.

## Ghép và kiểm tra

Tách trình diễn vào component hoặc lớp animation riêng theo kiến trúc hiện có. Logic nghiệp vụ sở hữu dữ liệu, phần thưởng và lựa chọn; tween chỉ đọc giá trị đích và điều khiển hình hiển thị. Dùng sự kiện và điểm hoàn tất show/hide sẵn có. Giữ callback điều hướng đúng một lần, kể cả khi tween bị ngắt. Với UI trong lúc pause, dùng thời gian unscaled.

Filter UI chụp hình chữ vào texture (như UIFX FilterStack) có thể giữ bản chụp lúc scale gần 0 và làm chữ mờ. Khi phóng từ 0, bật cập nhật theo transform của filter đó hoặc bắt đầu từ scale lớn hơn 0; kiểm tra lại chữ sau khi tween kết thúc.

Khôi phục trạng thái hiển thị khi mở lại, dọn tween/loop và tránh lấy transform đang dở làm vị trí gốc. Kiểm tra qua luồng thật: mở, đóng, mở lại, đổi nhanh và đóng giữa chừng. Đối chiếu kết quả gameplay khi hiệu ứng chạy hết và khi bị bỏ qua. Báo rõ phần đã quan sát trong Play Mode và phần mới kiểm tra bằng code.

Tự kiểm tra trước khi bàn giao: chuyển động hợp style UI; mọi khối chung nhịp T, hiệu ứng con lồng trong khối cha, không có khoảng màn đứng chờ.
