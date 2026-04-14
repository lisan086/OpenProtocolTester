using System;

namespace OpenProtocol
{
	// Token: 0x02000018 RID: 24
	public class MID0005_ApplicationAck_Rev1 : OpMessage
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x00009048 File Offset: 0x00007248
		public MID0005_ApplicationAck_Rev1() : base(5, 1)
		{
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00009058 File Offset: 0x00007258
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x0000906F File Offset: 0x0000726F
		[ParseInfo(1, 4, ParseInfoAttribute.ContentType.Integer)]
		public int MID { get; set; }
	}
}
