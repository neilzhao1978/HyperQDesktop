using System.Net.Http.Json;
using EcgDongshengWinForms.Models;
using EcgDongshengWinForms.Repositories;
using System.Net.Http;

namespace EcgDongshengWinForms.Services;

public class RegisterStatusService
{
    private readonly InterfaceConfig _config;
    private readonly IPacsRepository _repository;
    private readonly HttpClient _httpClient;

    public RegisterStatusService(InterfaceConfig config, IPacsRepository repository, HttpClient httpClient)
    {
        _config = config;
        _repository = repository;
        _httpClient = httpClient;
    }

    public Task<bool> RegisterAsync(PacsApply apply) => UpdateStatusAsync(apply, "1");
    public Task<bool> CancelRegisterAsync(PacsApply apply) => UpdateStatusAsync(apply, "2");

    private async Task<bool> UpdateStatusAsync(PacsApply apply, string status)
    {
        if (_config.UseMockRepository)
            return await _repository.UpdateRegisterStatusAsync(apply.PhysicalExamNo, apply.ApplyNo, status);

        if (_config.UseHttpRegisterStatus)
            return await UpdateByHttpAsync(apply, status);

        return await _repository.UpdateRegisterStatusAsync(apply.PhysicalExamNo, apply.ApplyNo, status);
    }

    private async Task<bool> UpdateByHttpAsync(PacsApply apply, string status)
    {
        var request = new RegisterStatusRequest
        {
            p0 = apply.PhysicalExamNo,
            p1 = apply.ApplyNo,
            zt = status
        };

        var response = await _httpClient.PostAsJsonAsync(_config.RegisterStatusApiUrl, request);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadAsStringAsync();
        return result.Trim() == "1";
    }
}
