using ZoeHisConnector.Models;
using ZoeHisConnector.Repositories;

namespace ZoeHisConnector.Services;

/// <summary>
/// 登记 / 取消登记状态回传，走仓储（互联互通模式下即 CheckStatusInfoUpdate）。
/// </summary>
public class RegisterStatusService
{
    private readonly IPacsRepository _repository;

    public RegisterStatusService(IPacsRepository repository)
    {
        _repository = repository;
    }

    public Task<bool> RegisterAsync(PacsApply apply) => UpdateStatusAsync(apply, "1");
    public Task<bool> CancelRegisterAsync(PacsApply apply) => UpdateStatusAsync(apply, "2");

    private Task<bool> UpdateStatusAsync(PacsApply apply, string status) =>
        _repository.UpdateRegisterStatusAsync(apply.PhysicalExamNo, apply.ApplyNo, status);
}
