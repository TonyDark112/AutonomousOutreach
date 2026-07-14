using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright;
using AutonomousOutreach.Modules;

class Program
{
    // 🌟 ĐIỀN THÔNG TIN SUPABASE CỦA ANH VÀO ĐÂY:
    private static readonly string SupabaseUrl = "https://vyeemwqmhecuuojfghgm.supabase.co";
    private static readonly string SupabaseKey = "sb_publishable_Zfs3xXFtKTiFXxRO4Xjlig_prnmxoJH";

    static async Task Main(string[] args)
    {
        Console.WriteLine("[System] Khởi động hệ thống Autonomous Outreach...");

        // Khởi tạo Client kết nối tới Supabase Cloud
        var supabaseOptions = new Supabase.SupabaseOptions { AutoConnectRealtime = true };
        var supabaseClient = new Supabase.Client(SupabaseUrl, SupabaseKey, supabaseOptions);
        await supabaseClient.InitializeAsync();

        using var playwright = await Playwright.CreateAsync();
        string userDataDir = Path.Combine(Directory.GetCurrentDirectory(), "User_Data");
        string chromePath = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
        
        if (!File.Exists(chromePath))
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            chromePath = Path.Combine(localAppData, @"Google\Chrome\Application\chrome.exe");
        }

        var context = await playwright.Chromium.LaunchPersistentContextAsync(userDataDir, new BrowserTypeLaunchPersistentContextOptions
        {
            ExecutablePath = chromePath, 
            Headless = false, 
            Args = new[] { 
                "--disable-blink-features=AutomationControlled", 
                "--no-sandbox",
                "--disable-infobars"
            },
            ViewportSize = new ViewportSize { Width = 1280, Height = 720 }
        });

        context.SetDefaultTimeout(0); 
        var page = context.Pages[0];
        page.SetDefaultTimeout(0); 

        Console.WriteLine("[System] Đang mở Facebook...");
        await page.GotoAsync("https://www.facebook.com");
        await page.WaitForTimeoutAsync(5000);

        var checkHomeInitial = await page.QuerySelectorAsync("a[aria-label='Trang chủ']") != null 
                             || await page.QuerySelectorAsync("input[placeholder*='Tìm kiếm trên Facebook']") != null;

        if (!checkHomeInitial)
        {
            Console.WriteLine("\n==================================================================");
            Console.WriteLine("[System] 🚨 HỆ THỐNG ĐANG ĐỢI ANH ĐĂNG NHẬP LẠI TRÊN CHROME THẬT!");
            Console.WriteLine("==================================================================\n");
            
            while (true)
            {
                try
                {
                    await page.WaitForTimeoutAsync(3000);
                    var checkHomeLoop = await page.QuerySelectorAsync("a[aria-label='Trang chủ']") != null 
                                      || await page.QuerySelectorAsync("input[placeholder*='Tìm kiếm']") != null;
                    
                    if (checkHomeLoop)
                    {
                        Console.WriteLine("[System] 🎉 Đăng nhập thành công!");
                        break; 
                    }
                }
                catch { continue; }
            }
        }
        else
        {
            Console.WriteLine("[System] 🎉 Tự động nhận diện Session cũ thành công.");
        }

        await page.WaitForTimeoutAsync(3000);

        Console.WriteLine("\n==================================================================");
        Console.WriteLine("[System] ĐỂ TRÁNH FACEBOOK CHẶN LINK:");
        Console.WriteLine("[System] >>> Hãy dùng chuột bấm vào MỘT GROUP CÔNG KHAI bất kỳ trên trình duyệt...");
        Console.WriteLine("==================================================================\n");

        string groupUrlHopLe = "";
        while (true)
        {
            await page.WaitForTimeoutAsync(3000);
            string currentUrl = page.Url;

            if (currentUrl.Contains("/groups/") && !currentUrl.Contains("/feed"))
            {
                groupUrlHopLe = currentUrl;
                Console.WriteLine($"[System] 🎉 Đã phát hiện anh vừa truy cập vào nhóm: {groupUrlHopLe}");
                break;
            }
        }

        int soLanCuonTrang = 3;
        var matches = await FacebookDiscovery.ScanGroupPostsAsync(page, groupUrlHopLe, soLanCuonTrang);

        Console.WriteLine("\n==================================================================");
        Console.WriteLine("[System] ĐANG PHÂN TÍCH VÀ ĐẨY DỮ LIỆU LÊN CLOUD SUPABASE...");
        Console.WriteLine("==================================================================\n");

        int totalLeads = 0;

        foreach (var post in matches)
        {
            if (ContentAnalyzer.IsPotentialLead(post, out int score, out List<string> keywords))
            {
                totalLeads++;
                
                // Khởi tạo object theo Model dữ liệu
                var newLead = new LeadModel
                {
                    Score = score,
                    Keywords = string.Join(" | ", keywords),
                    Content = post
                };

                try
                {
                    // Lệnh đẩy thẳng bản ghi lên bảng trên Supabase Cloud thông qua API
                    await supabaseClient.From<LeadModel>().Insert(newLead);
                    Console.WriteLine($"☁️ [Cloud DB] Đã đồng bộ thành công khách hàng tiềm năng #{totalLeads} ({score}đ) lên Supabase.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ [Cloud DB Error] Không thể đẩy dữ liệu lên: {ex.Message}");
                }
            }
        }

        Console.WriteLine($"\n[System] Chiến dịch hoàn tất. Đã đẩy {totalLeads} data lên hệ thống đám mây.");
        Console.WriteLine("[System] Đóng trình duyệt.");
        await context.CloseAsync();
    }
}