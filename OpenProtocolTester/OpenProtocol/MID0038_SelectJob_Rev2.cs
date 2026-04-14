using System;

namespace OpenProtocol
{
	// Token: 0x02000025 RID: 37
	public class MID0038_SelectJob_Rev2 : OpMessage
	{
		// Token: 0x0600011C RID: 284 RVA: 0x000093F0 File Offset: 0x000075F0
		public MID0038_SelectJob_Rev2() : base(38, 2)
		{
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00009400 File Offset: 0x00007600
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00009417 File Offset: 0x00007617
		[ParseInfo(1, 4, ParseInfoAttribute.ContentType.Integer)]
		public int JobId { get; set; }
	}
}
