using System;

namespace OpenProtocol
{
	// Token: 0x02000036 RID: 54
	public class MID2501_TighteningProgramUpload_Rev1 : OpMessage
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x00009D7C File Offset: 0x00007F7C
		public MID2501_TighteningProgramUpload_Rev1() : base(2501, 1)
		{
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00009D90 File Offset: 0x00007F90
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00009DA7 File Offset: 0x00007FA7
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
		public int NodeType { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00009DB0 File Offset: 0x00007FB0
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00009DC7 File Offset: 0x00007FC7
		[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
		public int DataFieldCount { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00009DD0 File Offset: 0x00007FD0
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x00009DE7 File Offset: 0x00007FE7
		[ParseInfo(3, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 2)]
		public VariableData[] DataFields { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00009DF0 File Offset: 0x00007FF0
		// (set) Token: 0x060001BB RID: 443 RVA: 0x00009E07 File Offset: 0x00008007
		[ParseInfo(4, 2, ParseInfoAttribute.ContentType.Integer)]
		public int ChildCount { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00009E10 File Offset: 0x00008010
		// (set) Token: 0x060001BD RID: 445 RVA: 0x00009E27 File Offset: 0x00008027
		[ParseInfo(5, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 4)]
		public ParamNode[] Children { get; set; }
	}
}
