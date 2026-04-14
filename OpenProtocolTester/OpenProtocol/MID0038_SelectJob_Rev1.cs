using System;

namespace OpenProtocol
{
	// Token: 0x02000024 RID: 36
	public class MID0038_SelectJob_Rev1 : OpMessage
	{
		// Token: 0x06000119 RID: 281 RVA: 0x000093C0 File Offset: 0x000075C0
		public MID0038_SelectJob_Rev1() : base(38, 1)
		{
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000093D0 File Offset: 0x000075D0
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000093E7 File Offset: 0x000075E7
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
		public int JobId { get; set; }
	}
}
