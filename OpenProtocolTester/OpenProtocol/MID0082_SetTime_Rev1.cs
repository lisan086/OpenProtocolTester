using System;

namespace OpenProtocol
{
	// Token: 0x0200002C RID: 44
	public class MID0082_SetTime_Rev1 : OpMessage
	{
		// Token: 0x06000151 RID: 337 RVA: 0x00009738 File Offset: 0x00007938
		public MID0082_SetTime_Rev1() : base(82, 1)
		{
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00009748 File Offset: 0x00007948
		// (set) Token: 0x06000153 RID: 339 RVA: 0x0000975F File Offset: 0x0000795F
		[ParseInfo(1, 19, ParseInfoAttribute.ContentType.String)]
		public string Time { get; set; }
	}
}
