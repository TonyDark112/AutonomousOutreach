using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AutonomousOutreach.Modules
{
    public class ContentAnalyzer
    {
        // Bộ từ khóa định hướng nhu cầu mua sắm/tìm kiếm liên quan đến sản phẩm
        private static readonly List<string> BuyingKeywords = new List<string>
        {
            "tìm mua", "xin chỗ mua", "địa chỉ uy tín", "order", "giá bao nhiêu", 
            "cần tìm", "hỏi chỗ", "pass lại", "bán lại", "có nên mua", "review"
        };

        // Bộ từ khóa sản phẩm mục tiêu (Ví dụ: Gunpla, mô hình...)
        private static readonly List<string> TargetProducts = new List<string>
        {
            "gundam", "gunpla", "kit", "mô hình", "bandai", "mg", "hg", "rg", "sd", "pg"
        };

        public static bool IsPotentialLead(string postText, out int score, out List<string> matchedKeywords)
        {
            score = 0;
            matchedKeywords = new List<string>();
            
            if (string.IsNullOrWhiteSpace(postText)) return false;

            string lowerText = postText.ToLower();

            // 1. Kiểm tra xem bài viết có chứa từ khóa sản phẩm không
            bool hasProduct = false;
            foreach (var product in TargetProducts)
            {
                if (lowerText.Contains(product))
                {
                    hasProduct = true;
                    matchedKeywords.Add($"Sản phẩm: {product}");
                    score += 2; // Cộng 2 điểm cho mỗi từ khóa sản phẩm xuất hiện
                }
            }

            // Nếu bài viết hoàn toàn không nhắc gì tới sản phẩm mục tiêu -> Loại luôn
            if (!hasProduct) return false;

            // 2. Kiểm tra xem bài viết có chứa từ khóa hành vi mua hàng không
            foreach (var keyword in BuyingKeywords)
            {
                if (lowerText.Contains(keyword))
                {
                    matchedKeywords.Add($"Nhu cầu: {keyword}");
                    score += 5; // Từ khóa nhu cầu có trọng số điểm cao hơn
                }
            }

            // Bài viết được coi là khách hàng tiềm năng (Lead) nếu tổng điểm đạt từ 5 điểm trở lên
            return score >= 5;
        }
    }
}