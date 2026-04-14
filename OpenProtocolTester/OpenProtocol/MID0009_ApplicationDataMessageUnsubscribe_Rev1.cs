using System;

namespace OpenProtocol
{
	// Token: 0x0200001B RID: 27
	public class MID0009_ApplicationDataMessageUnsubscribe_Rev1 : OpMessage
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00009198 File Offset: 0x00007398
		public MID0009_ApplicationDataMessageUnsubscribe_Rev1() : base(9, 1)
		{
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000091A8 File Offset: 0x000073A8
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000091BF File Offset: 0x000073BF
		[ParseInfo(1, 4, ParseInfoAttribute.ContentType.Integer)]
		public int UnsubscriptionMID { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000091C8 File Offset: 0x000073C8
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000091DF File Offset: 0x000073DF
		[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
		public int ExtraDataRevision { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000091E8 File Offset: 0x000073E8
		// (set) Token: 0x060000FC RID: 252 RVA: 0x000091FF File Offset: 0x000073FF
		[ParseInfo(3, 2, ParseInfoAttribute.ContentType.Integer)]
		public int ExtraDataLength { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00009208 File Offset: 0x00007408
		// (set) Token: 0x060000FE RID: 254 RVA: 0x0000921F File Offset: 0x0000741F
		[ParseInfo(4, 0, ParseInfoAttribute.ContentType.String, LengthRef = 3)]
		public string ExtraData { get; set; }
	}
}
