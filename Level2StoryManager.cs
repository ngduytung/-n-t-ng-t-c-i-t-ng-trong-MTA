using UnityEngine;
using UnityEngine.UI;

public class StoryManager : MonoBehaviour
{
    public Text storyText;
    public Text buttonAText;
    public Text buttonBText;
    public Button buttonA;
    public Button buttonB;
    public Image sceneImage;
    public Sprite[] stepSprites;
    public GameObject introPanel;

    private int step = 0;

    void Start()
    {
        if (introPanel != null)
        {
            introPanel.SetActive(true);
        }

        ShowStep();
    }

    public void StartLevel()
    {
        if (introPanel != null)
        {
            introPanel.SetActive(false);
        }
    }

    public void ChooseA()
    {
        if (step == 0) step = 1;
        else if (step == 1) step = 3;
        else if (step == 2) step = 5;
        else if (step == 3) step = 6;
        else if (step == 4) step = 8;
        else if (step == 5) step = 9;
        else if (step == 6) step = 11;
        else if (step == 7) step = 12;
        else if (step == 8) step = 11;
        else if (step == 9) step = 13;
        else if (step == 10) step = 14;
        else if (step == 11) step = 15;
        else if (step == 12) step = 16;
        else if (step == 13) step = 17;
        else if (step == 14) step = 18;
        else if (step >= 15) step = 0;

        ShowStep();
    }

    public void ChooseB()
    {
        if (step == 0) step = 2;
        else if (step == 1) step = 4;
        else if (step == 2) step = 4;
        else if (step == 3) step = 7;
        else if (step == 4) step = 7;
        else if (step == 5) step = 10;
        else if (step == 6) step = 12;
        else if (step == 7) step = 16;
        else if (step == 8) step = 14;
        else if (step == 9) step = 14;
        else if (step == 10) step = 18;
        else if (step == 11) step = 16;
        else if (step == 12) step = 17;
        else if (step == 13) step = 15;
        else if (step == 14) step = 17;
        else if (step >= 15) step = 0;

        ShowStep();
    }

    void ShowStep()
    {
        buttonB.gameObject.SetActive(true);

        if (step == 0)
        {
            storyText.text = "00:30. Chuyến tàu cuối cùng rời ga trong màn sương dày. Loa phát thanh rè lên: 'Toa số 4 không có hành khách, tuyệt đối không bước qua.'";
            buttonAText.text = "Ngồi yên ở toa số 3 và quan sát";
            buttonBText.text = "Đi sang toa số 4 tìm chỗ trống";
        }
        else if (step == 1)
        {
            storyText.text = "Đèn trên trần nhấp nháy. Người đàn ông ngồi đối diện bỗng quay sang cười nhạt: 'Cậu cũng thấy bóng người đứng ngoài kính à?'";
            buttonAText.text = "Nhìn ra cửa sổ kiểm tra";
            buttonBText.text = "Đeo tai nghe, giả vờ ngủ";
        }
        else if (step == 2)
        {
            storyText.text = "Cửa nối toa số 4 tự mở ra. Không có ai bên trong, chỉ có một chiếc ô đen ướt sũng đặt ngay giữa ghế.";
            buttonAText.text = "Cầm chiếc ô lên xem thử";
            buttonBText.text = "Lùi lại, đóng sập cửa nối toa";
        }
        else if (step == 3)
        {
            storyText.text = "Ngoài cửa sổ là đường hầm tối đen, nhưng có một khuôn mặt trắng bệch áp sát kính đang chạy song song cùng tốc độ tàu.";
            buttonAText.text = "Kéo rèm che kín cửa sổ ngay";
            buttonBText.text = "Chụp ảnh khuôn mặt đó bằng điện thoại";
        }
        else if (step == 4)
        {
            storyText.text = "Tiếng kìm bấm vé vang lên lách cách ở cuối toa. Người soát vé đội mũ che kín mặt dừng lại trước ghế của bạn.";
            buttonAText.text = "Đưa vé cho người soát vé kiểm tra";
            buttonBText.text = "Hỏi: Tàu này dừng ở ga nào tiếp theo?";
        }
        else if (step == 5)
        {
            storyText.text = "Khi mở chiếc ô đen, một tờ giấy cũ rơi ra ghi dòng chữ: 'Kẻ cầm ô sẽ phải xuống ở ga Ma.'";
            buttonAText.text = "Vứt ngay chiếc ô xuống sàn";
            buttonBText.text = "Giữ chiếc ô để che mưa khi xuống tàu";
        }
        else if (step == 6)
        {
            storyText.text = "Vừa kéo rèm xong, bạn nghe tiếng gõ nhẹ 'cốc... cốc...' ngay trên tấm rèm vải mỏng.";
            buttonAText.text = "Chuyển sang toa đầu tàu tìm nhân viên";
            buttonBText.text = "Bấm nút gọi khẩn cấp trên vách toa";
        }
        else if (step == 7)
        {
            storyText.text = "Trên màn hình điện thoại, ảnh chụp hiện ra một bàn tay đang đặt lên vai bạn — dù xung quanh chẳng có ai.";
            buttonAText.text = "Quay đầu nhìn thẳng ra sau lưng";
            buttonBText.text = "Bật đèn flash chiếu khắp sàn toa";
        }
        else if (step == 8)
        {
            storyText.text = "Người soát vé không bấm vé mà xé đôi tờ vé của bạn: 'Vé của cậu hết hạn từ 3 năm trước rồi.'";
            buttonAText.text = "Tranh cãi, đòi gặp trưởng tàu";
            buttonBText.text = "Im lặng, rút điện thoại quay lại";
        }
        else if (step == 9)
        {
            storyText.text = "Tàu bỗng phanh gấp giữa đường hầm. Đèn toàn bộ các toa vụt tắt, chỉ còn ánh sáng đỏ từ bảng báo ga.";
            buttonAText.text = "Lần theo tay vịn tiến về phía trước";
            buttonBText.text = "Ngồi thụp xuống, giữ chặt balo";
        }
        else if (step == 10)
        {
            storyText.text = "Cửa toa số 4 bật mở, gió lạnh thổi ùa vào mang theo mùi bùn đất ẩm mốc như dưới lòng đất.";
            buttonAText.text = "Bám chặt thành ghế, không nhúc nhích";
            buttonBText.text = "Đứng dậy bước về phía cửa thoát hiểm";
        }
        else if (step == 11)
        {
            storyText.text = "Bảng điện tử hiển thị dòng chữ đỏ: 'GA TIẾP THEO: KHÔNG CÓ LỐI RA.' Cửa tàu bắt đầu mở khi tàu chưa dừng hẳn.";
            buttonAText.text = "Nhảy xuống sân ga ngay lúc này";
            buttonBText.text = "Chạy ngược về toa cuối bám chặt cửa";
        }
        else if (step == 12)
        {
            storyText.text = "Ánh đèn flash soi trúng một hàng dấu chân ướt dẫn thẳng tới chỗ bạn đang đứng.";
            buttonAText.text = "Dùng gậy cứu hỏa trên vách tự vệ";
            buttonBText.text = "Chui xuống gầm hàng ghế đối diện";
        }
        else if (step == 13)
        {
            storyText.text = "Trong bóng tối, một giọng nói thì thầm sát tai: 'Cậu thay thế chỗ của ta ở toa này nhé.'";
            buttonAText.text = "Đẩy mạnh kẻ lạ mặt rồi chạy đi";
            buttonBText.text = "Hỏi lại: Ta phải làm gì để rời đi?";
        }
        else if (step == 14)
        {
            storyText.text = "Đồng hồ trên điện thoại nhảy về đúng 00:30. Tàu rung chuyển mạnh như đang lao ngược về điểm xuất phát.";
            buttonAText.text = "Kéo phanh hãm khẩn cấp trên tường";
            buttonBText.text = "Giữ chặt tay vịn chờ tàu dừng";
        }
        else if (step == 15)
        {
            storyText.text = "【ENDING 1 - BÌNH MINH TRÊN SÂN GA】\nBạn nhảy xuống kịp lúc tàu lao vào bóng tối. Khi trời sáng, ga tàu vắng vẻ nhưng vé của bạn lại nằm ngay trên ghế đá.";
            SetRestartButton();
        }
        else if (step == 16)
        {
            storyText.text = "【ENDING 2 - HÀNH KHÁCH VĨNH VIỄN】\nTàu dừng lại ở một sân ga lạ hoắc. Khi bước xuống, bạn thấy chính mình đang ngồi trên ghế nhìn qua cửa kính.";
            SetRestartButton();
        }
        else if (step == 17)
        {
            storyText.text = "【ENDING 3 - NGƯỜI SOÁT VÉ MỚI】\nCánh cửa đóng sập sau lưng. Sáng hôm sau, chuyến tàu đêm vẫn chạy đều đặn, và trên tay bạn xuất hiện chiếc kìm bấm vé.";
            SetRestartButton();
        }
        else if (step == 18)
        {
            storyText.text = "【ENDING 4 - CHUYẾN TÀU 00:30】\nTàu quay trở lại ga cũ đúng 00:30. Cửa mở ra, một hành khách mới bước lên... và bạn ngồi ở góc khuất mỉm cười.";
            SetRestartButton();
        }

        UpdateSprite();
    }

    void UpdateSprite()
    {
        if (sceneImage == null || stepSprites == null || stepSprites.Length == 0) return;

        if (step < stepSprites.Length && stepSprites[step] != null)
        {
            sceneImage.gameObject.SetActive(true);
            sceneImage.sprite = stepSprites[step];
        }
        else
        {
            sceneImage.gameObject.SetActive(false);
        }
    }

    void SetRestartButton()
    {
        buttonAText.text = "Chơi lại từ đầu";
        buttonB.gameObject.SetActive(false);
    }
}