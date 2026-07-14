using Xunit;
using System.Collections.Generic;
using AutonomousOutreach.Modules;

namespace AutonomousOutreach.Tests
{
    public class ContentAnalyzerTests
    {
        // Case 1: Bài viết có cả sản phẩm mục tiêu và từ khóa nhu cầu thực tế -> Phải nhận diện là Khách hàng tiềm năng (True)
        [Fact]
        public void IsPotentialLead_WithValidProductAndBuyingIntent_ReturnsTrue()
        {
            // Arrange (Chuẩn bị dữ liệu test)
            string postText = "Mình cần tìm chỗ mua kit gundam MG giá hạt dẻ ở HCM ạ, ai biết chỉ giúp với!";

            // Act (Chạy hàm cần test)
            bool result = ContentAnalyzer.IsPotentialLead(postText, out int score, out List<string> matchedKeywords);

            // Assert (Kiểm tra xem kết quả có đúng kỳ vọng không)
            Assert.True(result);
            Assert.True(score >= 5);
            Assert.Contains("Nhu cầu: cần tìm", matchedKeywords); // Đã sửa chuẩn chỉnh ở đây
        }

        // Case 2: Bài viết có sản phẩm nhưng chỉ là chia sẻ ảnh/khoe mô hình, không có nhu cầu mua -> Phải loại bỏ (False)
        [Fact]
        public void IsPotentialLead_WithProductButNoBuyingIntent_ReturnsFalse()
        {
            // Arrange
            string postText = "Hôm nay cuối tuần rảnh rỗi lôi con Gunpla HG Freedom ra chụp vài kiểu ảnh làm kỷ niệm.";

            // Act
            bool result = ContentAnalyzer.IsPotentialLead(postText, out int score, out List<string> matchedKeywords);

            // Assert
            Assert.False(result);
        }

        // Case 3: Bài viết rác hoàn toàn không liên quan gì đến sản phẩm -> Phải loại bỏ ngay lập tức (False)
        [Fact]
        public void IsPotentialLead_WithIrrelevantContent_ReturnsFalse()
        {
            // Arrange
            string postText = "Cần nhượng lại chiếc xe máy Honda Wave Alpha đời 2020 chính chủ giá rẻ.";

            // Act
            bool result = ContentAnalyzer.IsPotentialLead(postText, out int score, out List<string> matchedKeywords);

            // Assert
            Assert.False(result);
        }
    }
}