using System;

namespace OpenProtocol
{
	// Token: 0x0200002B RID: 43
	public class MID0081_ReadTimeReply_Rev1 : OpMessage
	{
		// Token: 0x0600014E RID: 334 RVA: 0x00009708 File Offset: 0x00007908
		public MID0081_ReadTimeReply_Rev1() : base(81, 1)
		{
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00009718 File Offset: 0x00007918
		// (set) Token: 0x06000150 RID: 336 RVA: 0x0000972F File Offset: 0x0000792F
		[ParseInfo(1, 19, ParseInfoAttribute.ContentType.String)]
		public string Time { get; set; }
	}
}
