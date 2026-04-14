using System;

namespace OpenProtocol
{
	// Token: 0x02000032 RID: 50
	public class MID0901_TracePlotParameters_Rev1 : OpMessage
	{
		// Token: 0x0600017D RID: 381 RVA: 0x00009A0C File Offset: 0x00007C0C
		public MID0901_TracePlotParameters_Rev1() : base(901, 1)
		{
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00009A20 File Offset: 0x00007C20
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00009A37 File Offset: 0x00007C37
		[ParseInfo(1, 10, ParseInfoAttribute.ContentType.Integer)]
		public int ResultDataId { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00009A40 File Offset: 0x00007C40
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00009A57 File Offset: 0x00007C57
		[ParseInfo(2, 19, ParseInfoAttribute.ContentType.String)]
		public string TimeStamp { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00009A60 File Offset: 0x00007C60
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00009A77 File Offset: 0x00007C77
		[ParseInfo(3, 3, ParseInfoAttribute.ContentType.Integer)]
		public int DataFieldCount { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00009A80 File Offset: 0x00007C80
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00009A97 File Offset: 0x00007C97
		[ParseInfo(4, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 3)]
		public VariableData[] DataFields { get; set; }
	}
}
