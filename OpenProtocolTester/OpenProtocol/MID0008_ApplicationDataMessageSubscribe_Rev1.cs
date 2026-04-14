using System;

namespace OpenProtocol
{
	// Token: 0x0200001A RID: 26
	public class MID0008_ApplicationDataMessageSubscribe_Rev1 : OpMessage
	{
		// Token: 0x060000ED RID: 237 RVA: 0x00009108 File Offset: 0x00007308
		public MID0008_ApplicationDataMessageSubscribe_Rev1() : base(8, 1)
		{
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00009118 File Offset: 0x00007318
		// (set) Token: 0x060000EF RID: 239 RVA: 0x0000912F File Offset: 0x0000732F
		[ParseInfo(1, 4, ParseInfoAttribute.ContentType.Integer)]
		public int SubscriptionMID { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00009138 File Offset: 0x00007338
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x0000914F File Offset: 0x0000734F
		[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
		public int WantedRevision { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00009158 File Offset: 0x00007358
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x0000916F File Offset: 0x0000736F
		[ParseInfo(3, 2, ParseInfoAttribute.ContentType.Integer)]
		public int ExtraDataLength { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00009178 File Offset: 0x00007378
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x0000918F File Offset: 0x0000738F
		[ParseInfo(4, 0, ParseInfoAttribute.ContentType.String, LengthRef = 3)]
		public string ExtraData { get; set; }
	}
}
