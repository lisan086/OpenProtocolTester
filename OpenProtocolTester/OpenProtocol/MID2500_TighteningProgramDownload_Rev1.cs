using System;

namespace OpenProtocol
{
	// Token: 0x02000035 RID: 53
	public class MID2500_TighteningProgramDownload_Rev1 : OpMessage
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x00009CC8 File Offset: 0x00007EC8
		public MID2500_TighteningProgramDownload_Rev1() : base(2500, 1)
		{
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00009CDC File Offset: 0x00007EDC
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00009CF3 File Offset: 0x00007EF3
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
		public int NodeType { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00009CFC File Offset: 0x00007EFC
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00009D13 File Offset: 0x00007F13
		[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
		public int DataFieldCount { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00009D1C File Offset: 0x00007F1C
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00009D33 File Offset: 0x00007F33
		[ParseInfo(3, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 2)]
		public VariableData[] DataFields { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00009D3C File Offset: 0x00007F3C
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00009D53 File Offset: 0x00007F53
		[ParseInfo(4, 2, ParseInfoAttribute.ContentType.Integer)]
		public int ChildCount { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00009D5C File Offset: 0x00007F5C
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00009D73 File Offset: 0x00007F73
		[ParseInfo(5, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 4)]
		public ParamNode[] Children { get; set; }
	}
}
