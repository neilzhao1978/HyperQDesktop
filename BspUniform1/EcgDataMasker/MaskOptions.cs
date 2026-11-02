using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace EcgDataMasker
{
    /// <summary>The pieces of information the user can choose to hide.</summary>
    internal enum MaskField
    {
        Name,
        PatientId,
        ExamId,
        BirthDate,
        Age,
        Sex,
        HeightWeight,
        ExamDate,
        Hospital,
        Doctor,
        Device
    }

    internal static class MaskFields
    {
        public static string Caption(MaskField field)
        {
            switch (field)
            {
            case MaskField.Name: return "姓名";
            case MaskField.PatientId: return "患者ID";
            case MaskField.ExamId: return "检查编号";
            case MaskField.BirthDate: return "出生日期";
            case MaskField.Age: return "年龄";
            case MaskField.Sex: return "性别";
            case MaskField.HeightWeight: return "身高、体重";
            case MaskField.ExamDate: return "检查日期";
            case MaskField.Hospital: return "医院名称";
            case MaskField.Doctor: return "医生姓名";
            case MaskField.Device: return "设备序列号";
            default: return field.ToString();
            }
        }

        public static string Hint(MaskField field)
        {
            switch (field)
            {
            case MaskField.Name: return "替换为“前缀+序号”";
            case MaskField.PatientId: return "换成同样长度的随机号码";
            case MaskField.ExamId: return "换成同样长度的随机号码";
            case MaskField.Age: return "运动分析需要年龄";
            case MaskField.Sex: return "改为未知";
            case MaskField.HeightWeight: return "清空";
            case MaskField.ExamDate: return "整体平移，时间间隔不变";
            default: return "清空";
            }
        }

        // Identity is hidden by default; what the analysis needs (age, sex, height,
        // weight, the exam time line) is kept unless the user ticks it.
        public static bool DefaultOn(MaskField field)
        {
            return field != MaskField.Age && field != MaskField.Sex && field != MaskField.HeightWeight && field != MaskField.ExamDate;
        }
    }

    internal sealed class MaskOptions
    {
        public HashSet<MaskField> Fields = new HashSet<MaskField>();
        public string NamePrefix = "受检者";

        public bool Has(MaskField field)
        {
            return Fields.Contains(field);
        }
    }

    /// <summary>
    /// The values of one run: the same patient gets the same replacements in all of their
    /// files (rest and stress XML, the PDF reports), and every date moves by the same number
    /// of days. Nothing here is saved, so a masked file cannot be traced back through it.
    /// </summary>
    internal sealed class MaskSession
    {
        public readonly MaskOptions Options;
        public readonly int DayShift;
        private readonly Dictionary<string, string> _names = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _numbers = new Dictionary<string, string>();
        private readonly List<PatientIdentity> _patients = new List<PatientIdentity>();
        private readonly RandomNumberGenerator _random = RandomNumberGenerator.Create();

        public MaskSession(MaskOptions options)
        {
            Options = options;
            // 1 to 5 years back, so a shifted date never lands in the future.
            DayShift = options.Has(MaskField.ExamDate) ? -(365 + NextInt(4 * 365)) : 0;
        }

        public IReadOnlyList<PatientIdentity> Patients => _patients;

        public void AddPatient(PatientIdentity patient)
        {
            if (patient.IsEmpty)
            {
                return;
            }
            PatientIdentity known = _patients.FirstOrDefault((PatientIdentity p) => p.SamePerson(patient));
            if (known == null)
            {
                _patients.Add(patient);
            }
            else
            {
                known.Merge(patient);
            }
        }

        /// <summary>The replacement for a patient name: prefix plus a number per person.</summary>
        public string MaskedName(string name)
        {
            string key = (name ?? "").Trim();
            if (key.Length == 0)
            {
                return "";
            }
            string masked;
            if (!_names.TryGetValue(key, out masked))
            {
                masked = Options.NamePrefix + (_names.Count + 1).ToString("000", CultureInfo.InvariantCulture);
                _names[key] = masked;
            }
            return masked;
        }

        /// <summary>A random number of the same length, the same for the same original.</summary>
        public string MaskedNumber(string original)
        {
            if (string.IsNullOrEmpty(original))
            {
                return original;
            }
            string masked;
            if (!_numbers.TryGetValue(original, out masked))
            {
                do
                {
                    StringBuilder sb = new StringBuilder(original.Length);
                    foreach (char c in original)
                    {
                        // Digits become random digits, anything else (a letter or a dash) stays.
                        sb.Append(char.IsDigit(c) ? (char)('0' + NextInt(10)) : c);
                    }
                    if (char.IsDigit(sb[0]) && sb[0] == '0' && original[0] != '0')
                    {
                        sb[0] = (char)('1' + NextInt(9));
                    }
                    masked = sb.ToString();
                }
                while (masked == original || _numbers.ContainsValue(masked));
                _numbers[original] = masked;
            }
            return masked;
        }

        public DateTime Shift(DateTime value)
        {
            return value.AddDays(DayShift);
        }

        private int NextInt(int exclusiveMax)
        {
            byte[] bytes = new byte[4];
            _random.GetBytes(bytes);
            return (int)(BitConverter.ToUInt32(bytes, 0) % (uint)exclusiveMax);
        }
    }

    /// <summary>What an ECG file says about its patient, read before anything is replaced.</summary>
    internal sealed class PatientIdentity
    {
        public string Name = "";
        public string PatientId = "";
        public readonly HashSet<string> ExamIds = new HashSet<string>();
        public string BirthDate = "";
        public string Age = "";
        public string Sex = "";
        public string Height = "";
        public string Weight = "";
        public readonly HashSet<string> Hospitals = new HashSet<string>();
        public readonly HashSet<string> Doctors = new HashSet<string>();
        public readonly HashSet<string> Devices = new HashSet<string>();

        public bool IsEmpty => Name.Length == 0 && PatientId.Length == 0;

        public bool SamePerson(PatientIdentity other)
        {
            if (PatientId.Length > 0 && other.PatientId.Length > 0)
            {
                return PatientId == other.PatientId && (Name.Length == 0 || other.Name.Length == 0 || Name == other.Name);
            }
            return Name.Length > 0 && Name == other.Name;
        }

        public void Merge(PatientIdentity other)
        {
            if (Name.Length == 0) Name = other.Name;
            if (PatientId.Length == 0) PatientId = other.PatientId;
            if (BirthDate.Length == 0) BirthDate = other.BirthDate;
            if (Age.Length == 0) Age = other.Age;
            if (Sex.Length == 0) Sex = other.Sex;
            if (Height.Length == 0) Height = other.Height;
            if (Weight.Length == 0) Weight = other.Weight;
            ExamIds.UnionWith(other.ExamIds);
            Hospitals.UnionWith(other.Hospitals);
            Doctors.UnionWith(other.Doctors);
            Devices.UnionWith(other.Devices);
        }
    }
}
