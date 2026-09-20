using System.Xml.Linq;
using ZoeHisConnector.Interop.Models;

namespace ZoeHisConnector.Interop.Services;

/// <summary>
/// 诊疗项目字典服务（GetClinicItemDict）—— 扁平 XML，不走 HL7。
/// </summary>
public class DictionaryService : InteropServiceBase
{
    public DictionaryService(IInteropTransport transport, InteropOptions options)
        : base(transport, options)
    {
    }

    /// <summary>按项目名称模糊查询诊疗项目字典。itemName 必填。</summary>
    public async Task<IReadOnlyList<ClinicItem>> GetClinicItemDictAsync(
        ClinicItemQuery query,
        CancellationToken cancellationToken = default)
    {
        var orgCode = string.IsNullOrWhiteSpace(query.OrgCode) ? Options.OrgCode : query.OrgCode;

        // 字段顺序照智业实施给的样例：orgCode / itemCode / itemName，三个都可为空。
        var body = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("root",
                new XElement("orgCode", orgCode ?? string.Empty),
                new XElement("itemCode", query.ItemCode ?? string.Empty),
                new XElement("itemName", query.ItemName ?? string.Empty)));

        var response = await SendAsync(InteropActions.GetClinicItemDict, body, cancellationToken)
            .ConfigureAwait(false);

        var root = InteropMessage.ParseResponse(InteropActions.GetClinicItemDict, response);

        return root.FindAll("returnContent")
            .Select(e => new ClinicItem
            {
                ItemCode = e.Text("itemCode"),
                ClassCode = e.Text("classCode"),
                ItemName = e.Text("itemName"),
                ItemSpec = e.Text("itemSpec"),
                ItemSpecUnit = e.Text("itemSpecUnit"),
                ItemPrice = e.Text("itemPrice"),
                UnitName = e.Text("unitName"),
                SpellCode = e.Text("spellCode"),
                // 说明书里结束标签误写为 </wbzxCodee>，实现方可能照抄，两种都认。
                WbzxCode = FirstNonEmpty(e.Text("wbzxCode"), e.Text("wbzxCodee"))
            })
            .ToList();
    }

    private static string FirstNonEmpty(params string[] values) =>
        values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v)) ?? string.Empty;
}
