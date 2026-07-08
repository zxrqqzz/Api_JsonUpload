
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace JsonUploadApi
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        //private readonly HttpClient _httpClient = new();

        //protected override async void OnStartup(StartupEventArgs e)
        //{
        //    base.OnStartup(e);

        //    try
        //    {
        //        // 1. 准备要上传的数据
        //        var data = new
        //        {
        //            Id = 123,
        //            Name = "测试数据",
        //            Timestamp = DateTime.Now,
        //            Items = new[] { "A", "B", "C" }
        //        };

        //        // 2. 序列化为 JSON
        //        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

        //        // 3. 构造 HTTP 请求
        //        var content = new StringContent(json, Encoding.UTF8, "application/json");

        //        // 4. 发送 POST 请求（请修改为您的本地接口地址）
        //        string url = "http://localhost:5000/api/upload"; // 示例地址
        //        HttpResponseMessage response = await _httpClient.PostAsync(url, content);

        //        // 5. 读取响应
        //        string responseBody = await response.Content.ReadAsStringAsync();

        //        // 6. 记录日志
        //        string log = $"""
        //        [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]
        //        状态码: {(int)response.StatusCode} {response.StatusCode}
        //        响应内容: {responseBody}
        //        ------------------------------
        //        """;
        //        File.AppendAllText("upload_log.txt", log);

        //        // 可选：将发送的 JSON 也记录下来（调试用）
        //        // File.AppendAllText("upload_log.txt", $"发送的 JSON:\n{json}\n");
        //    }
        //    catch (Exception ex)
        //    {
        //        string errorLog = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 错误: {ex.Message}\n";
        //        File.AppendAllText("upload_log.txt", errorLog);
        //    }
        //    finally
        //    {
        //        _httpClient.Dispose();
        //        // 执行完成后退出程序
        //        Environment.Exit(0);
        //    }
        //}
    }

}
