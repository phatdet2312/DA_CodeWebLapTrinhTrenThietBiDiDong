//services/MQTT/IMqttDieuKhienService.cs

namespace WebsiteSmartHealthHome.Services.MQTT
{
    public interface IMqttDieuKhienService
    {
        Task GuiLenhThietBiAsync(int maCT, string lenh, int? giaTri = null);
        Task DamBaoKetNoiAsync();
        Task YeuCauBaoCaoTrangThaiAsync (int maPhong);

    }
}
