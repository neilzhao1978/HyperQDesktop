using System.Collections.Generic;

namespace BspUniform1.AcdAnalysis
{
    public sealed class RestPositiveLeadReader
        : LeadReaderBase<RestExcelReportImporter.RestImportResult>
    {
        public override string Name => "RestPositiveLeadReader";
        protected override string RowName => "一级关注";
        protected override IList<DataItem> GetDataItems(RestExcelReportImporter.RestImportResult input)
            => input?.DataItems;
    }

    public sealed class StressPositiveLeadReader
        : LeadReaderBase<StressExcelReportImporter.StressImportResult>
    {
        public override string Name => "StressPositiveLeadReader";
        protected override string RowName => "阳性导联";
        protected override IList<DataItem> GetDataItems(StressExcelReportImporter.StressImportResult input)
            => input?.DataItems;
    }

    public sealed class RestSignificatedLeadReader
        : LeadReaderBase<RestExcelReportImporter.RestImportResult>
    {
        public override string Name => "RestSignificatedLeadReader";
        protected override string RowName => "二级关注";
        protected override IList<DataItem> GetDataItems(RestExcelReportImporter.RestImportResult input)
            => input?.DataItems;
    }

    public sealed class StressSignificatedLeadReader
        : LeadReaderBase<StressExcelReportImporter.StressImportResult>
    {
        public override string Name => "StressSignificatedLeadReader";
        protected override string RowName => "临界导联";
        protected override IList<DataItem> GetDataItems(StressExcelReportImporter.StressImportResult input)
            => input?.DataItems;
    }
}