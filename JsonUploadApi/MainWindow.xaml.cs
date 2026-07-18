using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using JsonUploadApi.Models;

namespace JsonUploadApi
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly HttpClient _httpClient = new();
        public MainWindow()
        {
            InitializeComponent();
            //_httpClient.Timeout = TimeSpan.FromMilliseconds(1); // 1毫秒超时
            AppendLog("程序已启动，等待操作...");
        }

        private async void UploadButton_Click(object sender, RoutedEventArgs e)
        {
            // 禁用按钮，防止重复点击
            UploadButton.IsEnabled = false;
            AppendLog("⏳ 正在准备数据...");

            try
            {
                // 1. 构造要上传的数据（示例）
                var data = new UploadData
                {
                    Name = "张三",
                    Age = 25,
                    Email = "zhangsan@example.com"
                };

                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                AppendLog($"📦 待发送 JSON：{json}");

                // 2. 发送 HTTP 请求
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                string url = "https://httpbin.org/post"; // ⚠️ 请改为实际接口地址
                //string url = "http://localhost:5000/api/upload";

                AppendLog($"🚀 正在上传至：{url} ...");
                HttpResponseMessage response = await _httpClient.PostAsync(url, content);

                // 3. 读取响应
                string responseBody = await response.Content.ReadAsStringAsync();

                // 4. 显示状态和返回值
                AppendLog($"✅ 状态码：{(int)response.StatusCode} {response.StatusCode}");
                AppendLog($"📨 响应内容：{responseBody}");
            }
            // ① 捕获网络相关异常（DNS、连接拒绝等）
            catch (HttpRequestException ex)
            {
                AppendLog($"❌ 网络请求失败：{ex.Message}");
                AppendLog($"💡 请检查网络连接或目标地址是否可达。");
            }
            // ② 捕获超时异常（HttpClient.Timeout 触发）
            catch (TaskCanceledException ex)
            {
                AppendLog($"❌ 请求超时：{ex.Message}");
                AppendLog($"💡 可能服务器响应缓慢，请稍后重试或调整超时设置。");
            }
            // ③ 捕获 JSON 序列化异常（数据格式错误）
            catch (JsonException ex)
            {
                AppendLog($"❌ JSON 序列化失败：{ex.Message}");
                AppendLog($"💡 请检查数据类型是否符合序列化要求。");
            }
            // ④ 捕获参数为 null 的异常（编程错误）
            catch (ArgumentNullException ex)
            {
                AppendLog($"❌ 参数无效：{ex.Message}");
                AppendLog($"💡 请检查 URL 或请求内容是否为空。");
            }
            catch (Exception ex)
            {
                AppendLog($"❌ 上传失败：{ex.Message}");
            }
            finally
            {
                UploadButton.IsEnabled = true;
                AppendLog("—————————— 操作结束 ——————————");
            }
        }

        /// <summary>
        /// 向日志文本框追加内容（自动换行）
        /// </summary>
        private void AppendLog(string message)
        {
            // 添加时间戳
            string timestamped = $"[{DateTime.Now:HH:mm:ss}] {message}";
            // 由于我们处于 UI 线程（按钮点击事件在 UI 线程，await 之后的回调也在 UI 线程），
            // 所以可以直接操作控件，但为了安全性，仍然使用 Dispatcher。
            Dispatcher.Invoke(() =>
            {
                LogTextBox.AppendText(timestamped + Environment.NewLine);
                LogTextBox.ScrollToEnd(); // 自动滚动到最新
            });
        }

        // 应用程序退出时释放资源（可选）
        protected override void OnClosed(EventArgs e)
        {
            _httpClient.Dispose();
            base.OnClosed(e);
        }
    }
}