//services/MQTT/MqttDieuKhienService.cs

using MQTTnet.Client;
using MQTTnet;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR;

namespace WebsiteSmartHealthHome.Services.MQTT
{
    public class MqttDieuKhienService : IMqttDieuKhienService, IDisposable
    {
        private readonly IMqttClient _mqttClient;
        private readonly MqttClientOptions _options;
        private readonly IServiceProvider _serviceProvider;
        private readonly IHubContext<ThietBiHub> _hubContext;

        private bool _isConnecting = false;
        private bool _daSubscribe = false;
        public MqttDieuKhienService(IServiceProvider serviceProvider, IHubContext<ThietBiHub> hubContext)
        {
            _serviceProvider = serviceProvider;
            _hubContext = hubContext;
            var factory = new MqttFactory();
            _mqttClient = factory.CreateMqttClient(); // ← ĐÚNG VỚI 4.x

            _options = new MqttClientOptionsBuilder()
                //.WithTcpServer("localhost", 1883)
                .WithTcpServer("test.mosquitto.org", 1883) //broker.emqx.io, broker.hivemq.com, mqtt.eclipseprojects.io
                .WithClientId("WebHomeConnect_Server_" + Guid.NewGuid().ToString("N")[..8])
                .WithCleanStart(false)
                .Build();

            // NHẬN TIN TỪ THIẾT BỊ → CẬP NHẬT CSDL
            _mqttClient.ApplicationMessageReceivedAsync += async e =>
            {
                await DamBaoKetNoiAsync();
                try
                {
                   
                    var topic = e.ApplicationMessage.Topic;
                    var payload = System.Text.Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);

                    Console.WriteLine($"[MQTT] NHẬN TỪ THIẾT BỊ: {topic} -> {payload}");

                    if (topic.EndsWith("/trangthai"))
                    {
                        var parts = topic.Split('/');
                        if (parts.Length >= 3)
                        {
                          
                            var deviceId = parts[2]; // homeconnect/thietbi/ESP32_xxx/trangthai
                            await CapNhatTrangThaiTuThietBi(deviceId, payload);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[MQTT] Lỗi xử lý tin nhắn: {ex.Message}");
                }

                await Task.CompletedTask;
            };

            // Kết nối + tự động reconnect
            _mqttClient.ConnectedAsync += async e =>
            {
                Console.WriteLine("[MQTT] ĐÃ KẾT NỐI THÀNH CÔNG TỚI broker!");
                await Task.CompletedTask;
            };

            _mqttClient.DisconnectedAsync += async e =>
            {
                Console.WriteLine("[MQTT] Mất kết nối! Đang thử lại sau 3s...");

                if (!_isConnecting)
                {
                    await Task.Delay(3000);
                    try
                    {
                        await DamBaoKetNoiAsync();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[MQTT] Lỗi reconnect: {ex.Message}");
                    }
                    _isConnecting = false;
                }
            };


        }

        public async Task DamBaoKetNoiAsync()
        {
            if (_mqttClient.IsConnected) return;
            if (_isConnecting) return;

            _isConnecting = true;
            try
            {
                await _mqttClient.ConnectAsync(_options);
                Console.WriteLine("[MQTT] Kết nối lại thành công!");
                //  SUBSCRIBE  ĐỂ NHẬN TRẠNG THÁI TỪ TẤT CẢ THIẾT BỊ
                if (!_daSubscribe)
                {
                    await _mqttClient.SubscribeAsync("homeconnect/thietbi/+/trangthai");
                    Console.WriteLine("[MQTT] Đã subscribe homeconnect/thietbi/+/trangthai");
                    _daSubscribe = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MQTT] Lỗi kết nối: {ex.Message}");
            }
            finally
            {
                _isConnecting = false;
            }
        }

        // GỬI LỆNH "BÁO CÁO TRẠNG THÁI" TỚI TẤT CẢ THIẾT BỊ TRONG PHÒNG
        public async Task YeuCauBaoCaoTrangThaiAsync(int maPhong)

        {
            using var scope = _serviceProvider.CreateScope();
            var _ctThietBiRepository = scope.ServiceProvider.GetRequiredService<ICT_ThietBiRepository>();
            var dsThietBi = await _ctThietBiRepository.LayThietBiTheoPhongAsync(maPhong);
            foreach (var tb in dsThietBi)
            {
                if (!string.IsNullOrEmpty(tb.DeviceId))
                {
                    var topic = $"homeconnect/thietbi/{tb.DeviceId}/lenh";
                    var lenh = "{\"lenh\":\"BAOCAO\"}";

                    var message = new MqttApplicationMessageBuilder()
                        .WithTopic(topic)
                        .WithPayload(lenh)
                        .Build();

                    if (_mqttClient.IsConnected)
                    {
                        await _mqttClient.PublishAsync(message);
                        Console.WriteLine($"[MQTT] Gửi yêu cầu báo cáo: {topic}");
                    }
                }
            }
        }

        // NHẬN TRẢ LỜI TỪ THIẾT BỊ → CẬP NHẬT CSDL
        private async Task CapNhatTrangThaiTuThietBi(string deviceId, string payload)
        {
            // TẠO SCOPE MỚI ĐỂ LẤY REPO + CONTEXT MỚI
            using var scope = _serviceProvider.CreateScope();
            var _ctThietBiRepository = scope.ServiceProvider.GetRequiredService<ICT_ThietBiRepository>();

            var tb = await _ctThietBiRepository.LayThietBiTheoDeviceIdAsync(deviceId);
            if (tb == null) return;

            try
            {
                var json = System.Text.Json.JsonSerializer.Deserialize<JsonElement>(payload);

                // Cập nhật từ JSON (chỉ cập nhật nếu có property tương ứng)
                if (json.TryGetProperty("trangThai", out var tt))
                    tb.TrangThai = tt.GetBoolean();

                if (json.TryGetProperty("nhietDo", out var nd))
                    tb.NhietDo = nd.GetInt32();

                if (json.TryGetProperty("amLuong", out var al))
                    tb.AmLuong = al.GetInt32();

                if (json.TryGetProperty("doMoRem", out var dmr))
                    tb.DoMoRem = dmr.GetInt32();

                tb.ThoiGianThayDoi = DateTime.Now;
                tb.ThoigianOnlineCuoi = DateTime.Now;
                // Lưu vào CSDL
                await _ctThietBiRepository.CapNhatAsync(tb);


                // Gửi SignalR realtime nếu có thay đổi và có MaPhong
                if (tb.MaPhong != 0) // MaPhong là int, mặc định 0 nếu không có → kiểm tra != 0 là an toàn
                {
                    var updateData = new
                    {
                        maCT = tb.MaCT,
                        trangThai = tb.TrangThai,
                        nhietDo = tb.NhietDo,
                        amLuong = tb.AmLuong,
                        doMoRem = tb.DoMoRem
                    };

                    await _hubContext.Clients
                        .Group($"Phong_{tb.MaPhong}")
                        .SendAsync("CapNhatThietBi", updateData);

                    Console.WriteLine($"[MQTT + SignalR] ĐÃ GỬI REALTIME CHO PHÒNG {tb.MaPhong}: {tb.TenThietBi}");
                }

                Console.WriteLine($"[MQTT] ĐÃ CẬP NHẬT CSDL: {tb.TenThietBi} - TrangThai: {tb.TrangThai}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MQTT] Lỗi parse JSON trạng thái: {ex.Message}");
            }
        }


        public async Task GuiLenhThietBiAsync(int maCT, string lenh, int? giaTri = null)
        {
            using var scope = _serviceProvider.CreateScope();
            var _ctThietBiRepository = scope.ServiceProvider.GetRequiredService<ICT_ThietBiRepository>();
            var thietBi = await _ctThietBiRepository.GetByIdAsync(maCT);
            if (thietBi == null || string.IsNullOrEmpty(thietBi.DeviceId))
            {
                Console.WriteLine($"[MQTT] Không gửi được: Thiết bị MaCT={maCT} chưa có DeviceId");
                return;
            }
            await DamBaoKetNoiAsync();

            var topic = $"homeconnect/thietbi/{thietBi.DeviceId}/lenh";

            var payload = new
            {
                lenh,
                giaTri,
                thoiGian = DateTime.Now.ToString("o")
            };

            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(System.Text.Json.JsonSerializer.Serialize(payload))
                .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();

            try
            {
                await _mqttClient.PublishAsync(message);
                Console.WriteLine($"[MQTT] ĐÃ GỬI THÀNH CÔNG: {topic} → {lenh} {giaTri}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MQTT] LỖI GỬI LỆNH: {ex.Message}");
            }
        }

        public void Dispose()
        {
            try { _mqttClient?.DisconnectAsync().GetAwaiter().GetResult(); }
            catch { }
        }
    }
}
