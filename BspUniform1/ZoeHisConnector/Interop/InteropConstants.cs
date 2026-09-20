namespace ZoeHisConnector.Interop;

/// <summary>
/// 互联互通接口的服务名（action / serverName）。
/// 集成平台只暴露一个 CallInterface 方法，靠 action 区分业务，见说明书 v2.4 第 2.2 节。
/// </summary>
public static class InteropActions
{
    public const string GetClinicItemDict = "GetClinicItemDict";

    public const string OrganizationInfoQuery = "OrganizationInfoQuery";
    public const string ProviderInfoQuery = "ProviderInfoQuery";

    public const string CheckAppInfoAdd = "CheckAppInfoAdd";
    public const string CheckAppInfoUpdate = "CheckAppInfoUpdate";
    public const string CheckAppInfoQuery = "CheckAppInfoQuery";

    public const string CheckAppointStatusInfoAdd = "CheckAppointStatusInfoAdd";
    public const string CheckAppointStatusInfoUpdate = "CheckAppointStatusInfoUpdate";
    public const string CheckAppointStatusInfoQuery = "CheckAppointStatusInfoQuery";

    public const string CheckStatusInfoUpdate = "CheckStatusInfoUpdate";
    public const string CheckStatusInfoQuery = "CheckStatusInfoQuery";

    public const string SendRisReport = "SendRisReport";
    public const string SendUisReport = "SendUisReport";
    public const string SendEssReport = "SendEssReport";
    public const string SendEcgReport = "SendEcgReport";

    public const string SendRisCriticalValue = "SendRisCriticalValue";
    public const string SendUisCriticalValue = "SendUisCriticalValue";
    public const string SendEssCriticalValue = "SendEssCriticalValue";
    public const string SendEcgCriticalValue = "SendEcgCriticalValue";

    public const string ResponseRisCriticalValue = "ResponseRisCriticalValue";
    public const string ResponseUisCriticalValue = "ResponseUisCriticalValue";
    public const string ResponseEssCriticalValue = "ResponseEssCriticalValue";
    public const string ResponseEcgCriticalValue = "ResponseEcgCriticalValue";
}

/// <summary>
/// HL7 v3 报文中使用的 OID（id/@root、code/@codeSystem）。
/// </summary>
public static class Hl7Oids
{
    public const string MessageId = "2.16.156.10011.2.5.1.1";
    public const string InteractionId = "2.16.156.10011.2.5.1.2";
    public const string DeviceId = "2.16.156.10011.2.5.1.3";
    public const string PatientId = "2.16.156.10011.2.5.1.4";
    public const string DomainId = "2.16.156.10011.2.5.1.5";
    public const string EncounterTimes = "2.16.156.10011.2.5.1.8";
    public const string EncounterNo = "2.16.156.10011.2.5.1.9";
    public const string DiagnosisCategory = "2.16.156.10011.2.5.1.10";
    public const string AppointSortNo = "2.16.156.10011.2.5.1.11";
    public const string ExamStatusCodeSystem = "2.16.156.10011.2.5.1.12";

    public const string IdCardNo = "2.16.156.10011.1.3";
    public const string ProviderNo = "2.16.156.10011.1.4";
    public const string OutpatientNo = "2.16.156.10011.1.11";
    public const string InpatientNo = "2.16.156.10011.1.12";
    public const string InsuranceCardNo = "2.16.156.10011.1.15";
    public const string ApplyNo = "2.16.156.10011.1.24";
    public const string DeptCode = "2.16.156.10011.1.26";
    public const string OrderId = "2.16.156.10011.1.28";

    public const string IdTypeCodeSystem = "2.16.156.10011.2.3.1.1";
    public const string ProviderTitleCodeSystem = "2.16.156.10011.2.3.1.209";
    public const string PatientTypeCodeSystem = "2.16.156.10011.2.3.1.271";
    public const string ExamMethodCodeSystem = "2.16.156.10011.2.3.2.47";
    public const string OrgCategoryCodeSystem = "2.16.156.10011.2.3.2.62";
    public const string GenderCodeSystem = "2.16.156.10011.2.3.3.4";
    public const string DiseaseCodeSystem = "2.16.156.10011.2.3.3.11";
}

/// <summary>
/// 检查类别代码（subjectClass），见说明书 v2.4 第 3.7 节。
/// </summary>
public static class SubjectClass
{
    public const string Ultrasound = "020201";
    public const string Radiology = "020202";
    public const string NuclearMedicine = "020203";
    public const string Endoscopy = "020204";
    public const string Pathology = "020205";
    /// <summary>心电检查 —— ZoeHisConnector 默认使用。</summary>
    public const string Ecg = "020206";
    public const string Eeg = "020207";
    public const string Emg = "020208";
    public const string GastroMotility = "020209";
    public const string PulmonaryFunction = "020210";
    public const string SleepMonitoring = "020211";
    public const string RoutinePathology = "020212";
    public const string RapidPathology = "020213";
    public const string LiquidBasedCytology = "020214";
    public const string Cytology = "020215";
    public const string PathologyConsultation = "020216";
    public const string Other = "020299";
}

/// <summary>就诊类型：1 门诊、2 住院、3 体检。</summary>
public static class VisitType
{
    public const string Outpatient = "1";
    public const string Inpatient = "2";
    public const string PhysicalExam = "3";
}

/// <summary>
/// 报告接口的性别代码：0 男、1 女、8 未定、9 未知。
/// 注意与东昇接口的 xb（1 男 / 2 女）不同，切勿混用。
/// </summary>
public static class ReportGender
{
    public const string Male = "0";
    public const string Female = "1";
    public const string Undetermined = "8";
    public const string Unknown = "9";

    /// <summary>把东昇接口的性别代码（1 男 / 2 女）转换为本规范代码。</summary>
    public static string FromDongshengCode(string? dongshengCode) => dongshengCode?.Trim() switch
    {
        "1" => Male,
        "2" => Female,
        _ => Unknown
    };
}
