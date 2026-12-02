using UnityEngine;
using UnityEngine.UI;

public class Level2StoryManager : MonoBehaviour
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
            storyText.text = "00:00. Điện thoại rung lên từ một số không hiển thị: 'Đừng mở cửa cho ai tối nay, kể cả người thân.'";
            buttonAText.text = "Nhắn lại: Ai đấy?";
            buttonBText.text = "Ra kiểm tra khóa cửa";
        }
        else if (step == 1)
        {
            storyText.text = "Tin nhắn phản hồi ngay: 'Là tao, chính mày của 10 năm sau. Nghe kỹ, thời gian không còn nhiều.'";
            buttonAText.text = "Thử lòng: Hồi nhỏ tao sợ con gì nhất?";
            buttonBText.text = "Chặn số vì nghĩ bị bạn bè trêu";
        }
        else if (step == 2)
        {
            storyText.text = "Cửa chính đã chốt 2 lớp. Đột nhiên ngoài hành lang có tiếng bước chân dừng ngay trước cửa nhà bạn.";
            buttonAText.text = "Nhìn qua lỗ mắt mèo";
            buttonBText.text = "Tắt hết đèn và trốn vào phòng ngủ";
        }
        else if (step == 3)
        {
            storyText.text = "'Con rết màu đỏ năm 7 tuổi. Tin chưa? Bây giờ lấy ngay cuốn sổ tay màu đen dưới gầm giường ra!'";
            buttonAText.text = "Chạy đi tìm cuốn sổ ngay";
            buttonBText.text = "Hỏi: Tại sao lại có kẻ muốn hại tao?";
        }
        else if (step == 4)
        {
            storyText.text = "Bạn vừa định quay đi thì có tiếng gõ cửa nhẹ: 'Mở cửa đi, anh hàng xóm đây, nhà em bị rò rỉ nước.'";
            buttonAText.text = "Hỏi vọng ra: Anh ở phòng nào?";
            buttonBText.text = "Im lặng tuyệt đối, không trả lời";
        }
        else if (step == 5)
        {
            storyText.text = "Qua lỗ mắt mèo, bạn thấy một người mặc áo mưa đen đứng quay lưng lại, tay cầm một chiếc vali kim loại.";
            buttonAText.text = "Chụp ảnh lại qua lỗ mắt mèo";
            buttonBText.text = "Lùi lại, nhắn tin cho số lạ lúc nãy";
        }
        else if (step == 6)
        {
            storyText.text = "Bạn lôi ra cuốn sổ đen chưa từng thấy bao giờ. Trang đầu ghi: 'NẾU ĐỌC ĐƯỢC DÒNG NÀY, HÃY ĐỐT NÓ ĐI.'";
            buttonAText.text = "Lật tiếp trang sau xem nội dung";
            buttonBText.text = "Làm theo lời dặn: Mang đi đốt";
        }
        else if (step == 7)
        {
            storyText.text = "Điện thoại lại sáng lên: 'Đừng tin người ngoài cửa! Hắn đang tìm thứ mà mày vô tình nhặt được chiều nay.'";
            buttonAText.text = "Kiểm tra lại túi áo khoác chiều nay";
            buttonBText.text = "Mở cửa sổ định trèo sang ban công bên cạnh";
        }
        else if (step == 8)
        {
            storyText.text = "Bên ngoài im bặt vài giây rồi vang lên tiếng cạy khóa lách cách! Hắn không phải hàng xóm.";
            buttonAText.text = "Lấy gậy bóng chày đứng nép sau cửa";
            buttonBText.text = "Gọi 113 ngay lập tức";
        }
        else if (step == 9)
        {
            storyText.text = "Tiếng 'tách' của camera khiến người áo mưa quay phắt lại. Đôi mắt hắn phát sáng đỏ rực trong bóng tối!";
            buttonAText.text = "Chạy vào nhà vệ sinh chốt cửa";
            buttonBText.text = "Tìm vũ khí tự vệ trong bếp";
        }
        else if (step == 10)
        {
            storyText.text = "Số lạ nhắn tới: 'Hắn đến từ tổ chức săn lùng kẻ du hành. Trong túi áo mày có một con chip bạc, vứt nó đi!'";
            buttonAText.text = "Lục túi áo tìm con chip";
            buttonBText.text = "Giữ lại vì nghĩ nó rất giá trị";
        }
        else if (step == 11)
        {
            storyText.text = "Trang cuối cuốn sổ vẽ sơ đồ một cỗ máy thời gian kèm chữ ký của chính bạn. Cửa chính bỗng bị phá tung!";
            buttonAText.text = "Cầm sổ chạy lên sân thượng";
            buttonBText.text = "Trốn vào tủ quần áo bí mật";
        }
        else if (step == 12)
        {
            storyText.text = "Trong túi áo có một mảnh kim loại phát sáng xanh. Điện thoại báo pin 1%: 'Ném nó ra ngoài cửa sổ mau!'";
            buttonAText.text = "Ném thẳng mảnh kim loại ra ngoài";
            buttonBText.text = "Nuốt chửng / giấu kỹ vào người";
        }
        else if (step == 13)
        {
            storyText.text = "Cánh cửa gỗ rung chuyển dữ dội trước những cú va đập kinh hoàng. Chỉ còn vài giây nữa là cửa vỡ.";
            buttonAText.text = "Chui qua ô thông gió nhỏ trên cao";
            buttonBText.text = "Đợi cửa mở rồi đánh úp bất ngờ";
        }
        else if (step == 14)
        {
            storyText.text = "Bạn cầm con chip bạc trên tay, đột nhiên ký ức tương lai ùa về: Chính bạn là người chế tạo ra nó!";
            buttonAText.text = "Kích hoạt con chip ngay lập tức";
            buttonBText.text = "Đập nát con chip bằng búa";
        }
        else if (step == 15)
        {
            storyText.text = "【ENDING 1 - NGƯỜI ĐƯỢC CHỌN】\nBạn thoát lên sân thượng vừa lúc trực thăng giải cứu của chính bạn ở tương lai đáp xuống. Hành trình mới bắt đầu!";
            SetRestartButton();
        }
        else if (step == 16)
        {
            storyText.text = "【ENDING 2 - VÒNG LẶP VÔ TẬN】\nKẻ áo mưa tóm được bạn. Trước khi ngất đi, bạn thấy mặt hắn... hắn chính là bạn ở một dòng thời gian khác.";
            SetRestartButton();
        }
        else if (step == 17)
        {
            storyText.text = "【ENDING 3 - BÌNH YÊN TRỞ LẠI】\nVật thể bị phá hủy, kẻ lạ mặt biến mất như làn khói. Sáng hôm sau thức dậy, mọi thứ bình thường như chưa từng có gì xảy ra.";
            SetRestartButton();
        }
        else if (step == 18)
        {
            storyText.text = "【ENDING 4 - BẬC THẦY THỜI GIAN】\nCon chip kích hoạt, không gian bẻ cong. Bạn dịch chuyển thẳng đến năm 2036 và tự tay gửi tin nhắn cảnh báo về quá khứ.";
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