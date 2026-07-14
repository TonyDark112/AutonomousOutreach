using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace AutonomousOutreach.Modules
{
    public class FacebookDiscovery
    {
        public static async Task<List<string>> ScanGroupPostsAsync(IPage page, string groupUrl, int scrollTimes)
        {
            Console.WriteLine($"\n[Discovery] Đang phân tích dữ liệu trực tiếp tại nhóm...");
            
            // Đợi 4 giây để nội dung sau khi anh bấm vào kịp hiển thị đầy đủ
            await page.WaitForTimeoutAsync(4000);

            Console.WriteLine($"[Discovery] Bắt đầu cuộn trang {scrollTimes} lần để ép tải thêm bài viết...");
            for (int i = 1; i <= scrollTimes; i++)
            {
                try
                {
                    // Cuộn xuống một khoảng bằng kích thước màn hình nuôi feed
                    await page.EvaluateAsync("window.scrollBy(0, window.innerHeight * 1.5);");
                    Console.WriteLine($"[Discovery] Đã cuộn lần {i}/{scrollTimes}...");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Discovery] Cảnh báo cuộn: {ex.Message}");
                }
                await page.WaitForTimeoutAsync(2500); // Chờ 2.5 giây cho Facebook nạp bài mới
            }

            List<string> postTexts = new List<string>();

            // 🌟 BỘ LỌC TOÀN DIỆN MỚI (Bao quát tất cả các kiểu hiển thị nội dung bài đăng của Meta)
            var selectors = new[] {
                "div[data-ad-comet-preview='x_msg']",
                "div[dir='auto']",
                "span[lang]"
            };

            Console.WriteLine("[Discovery] Đang bóc tách sâu cấu trúc văn bản...");

            foreach (var selector in selectors)
            {
                var elements = await page.QuerySelectorAllAsync(selector);
                foreach (var element in elements)
                {
                    try
                    {
                        string text = await element.InnerTextAsync();
                        // Tiêu chuẩn bài viết: Lớn hơn 25 ký tự, không chứa các từ hệ thống vụn vặt
                        if (!string.IsNullOrWhiteSpace(text) && text.Length > 25)
                        {
                            string cleanText = text.Trim();
                            if (!postTexts.Contains(cleanText) && !cleanText.StartsWith("Thích") && !cleanText.StartsWith("Bình luận"))
                            {
                                postTexts.Add(cleanText);
                            }
                        }
                    }
                    catch { continue; }
                }
            }
            
            Console.WriteLine($"[Discovery] Thu thập thành công {postTexts.Count} phân đoạn văn bản hợp lệ.");
            return postTexts;
        }
    }
}