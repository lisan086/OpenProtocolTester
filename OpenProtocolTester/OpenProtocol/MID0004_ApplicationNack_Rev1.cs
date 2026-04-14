using System;

namespace OpenProtocol
{
	// Token: 0x02000017 RID: 23
	public class MID0004_ApplicationNack_Rev1 : OpMessage
	{
		// Token: 0x060000DC RID: 220 RVA: 0x00008FF9 File Offset: 0x000071F9
		public MID0004_ApplicationNack_Rev1() : base(4, 1)
		{
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00009008 File Offset: 0x00007208
		// (set) Token: 0x060000DE RID: 222 RVA: 0x0000901F File Offset: 0x0000721F
		[ParseInfo(1, 4, ParseInfoAttribute.ContentType.Integer)]
		public int MID { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00009028 File Offset: 0x00007228
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x0000903F File Offset: 0x0000723F
		[ParseInfo(2, 2, ParseInfoAttribute.ContentType.Integer)]
		public int ErrorCode { get; set; }
	}
}
