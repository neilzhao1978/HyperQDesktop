using System;

namespace HyperQAnalysis.TestMetaDataParsers
{
	// Token: 0x0200003A RID: 58
	public class MetaData
	{
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600032D RID: 813 RVA: 0x00021A85 File Offset: 0x0001FC85
		// (set) Token: 0x0600032E RID: 814 RVA: 0x00021A8D File Offset: 0x0001FC8D
		public int Id { get; set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600032F RID: 815 RVA: 0x00021A96 File Offset: 0x0001FC96
		// (set) Token: 0x06000330 RID: 816 RVA: 0x00021A9E File Offset: 0x0001FC9E
		public string FirstName { get; set; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000331 RID: 817 RVA: 0x00021AA7 File Offset: 0x0001FCA7
		// (set) Token: 0x06000332 RID: 818 RVA: 0x00021AAF File Offset: 0x0001FCAF
		public string LastName { get; set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00021AB8 File Offset: 0x0001FCB8
		// (set) Token: 0x06000334 RID: 820 RVA: 0x00021AC0 File Offset: 0x0001FCC0
		public MetaData.GenderType Gender { get; set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000335 RID: 821 RVA: 0x00021AC9 File Offset: 0x0001FCC9
		// (set) Token: 0x06000336 RID: 822 RVA: 0x00021AD1 File Offset: 0x0001FCD1
		public int Height { get; set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000337 RID: 823 RVA: 0x00021ADA File Offset: 0x0001FCDA
		// (set) Token: 0x06000338 RID: 824 RVA: 0x00021AE2 File Offset: 0x0001FCE2
		public int Weight { get; set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00021AEB File Offset: 0x0001FCEB
		// (set) Token: 0x0600033A RID: 826 RVA: 0x00021AF3 File Offset: 0x0001FCF3
		public int Age { get; set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600033B RID: 827 RVA: 0x00021AFC File Offset: 0x0001FCFC
		// (set) Token: 0x0600033C RID: 828 RVA: 0x00021B04 File Offset: 0x0001FD04
		public MetaData.TestProtocolType TestProtocol { get; set; }

		// Token: 0x02000077 RID: 119
		public enum TestProtocolType
		{
			// Token: 0x0400036F RID: 879
			Regular,
			// Token: 0x04000370 RID: 880
			Stress
		}

		// Token: 0x02000078 RID: 120
		public enum GenderType
		{
			// Token: 0x04000372 RID: 882
			Male,
			// Token: 0x04000373 RID: 883
			Female,
			// Token: 0x04000374 RID: 884
			Unknown
		}
	}
}
