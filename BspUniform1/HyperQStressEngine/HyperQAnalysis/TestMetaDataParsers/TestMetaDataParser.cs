using System;
using System.Xml;
using CommonUtils;
using Persistence.DataObj;

namespace HyperQAnalysis.TestMetaDataParsers
{
	// Token: 0x0200003D RID: 61
	 abstract class TestMetaDataParser
	{
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000353 RID: 851 RVA: 0x000241EB File Offset: 0x000223EB
		// (set) Token: 0x06000354 RID: 852 RVA: 0x000241F3 File Offset: 0x000223F3
		public DeviceType Type { get; protected set; }

		// Token: 0x06000355 RID: 853 RVA: 0x000241FC File Offset: 0x000223FC
		protected TestMetaDataParser(string patientFilename, ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo)
		{
			this._testInfo = testInfo;
			this._patientInfo = patientInfo;
			this._clinicInfo = clinicInfo;
			this.MetaDataFilename = patientFilename;
		}

		// Token: 0x06000356 RID: 854
		public abstract bool Parse(bool isSavedTest);

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000357 RID: 855 RVA: 0x00024224 File Offset: 0x00022424
		// (set) Token: 0x06000358 RID: 856 RVA: 0x0002422C File Offset: 0x0002242C
		public int StartTimeInFile { get; protected set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00024235 File Offset: 0x00022435
		// (set) Token: 0x0600035A RID: 858 RVA: 0x0002423D File Offset: 0x0002243D
		public string MetaDataFilename { get; protected set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00024246 File Offset: 0x00022446
		// (set) Token: 0x0600035C RID: 860 RVA: 0x0002424E File Offset: 0x0002244E
		public string EcgDataFile { get; protected set; }

		// Token: 0x04000269 RID: 617
		protected XmlTextReader _textReader;

		// Token: 0x0400026A RID: 618
		protected AnalysisTestInfo _testInfo;

		// Token: 0x0400026B RID: 619
		protected PatientInfo _patientInfo;

		// Token: 0x0400026C RID: 620
		protected ClinicInfo _clinicInfo;
	}
}
