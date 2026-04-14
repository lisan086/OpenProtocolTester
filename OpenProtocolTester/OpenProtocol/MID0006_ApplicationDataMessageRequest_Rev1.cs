using System;

namespace OpenProtocol
{
	// Token: 0x02000019 RID: 25
	public class MID0006_ApplicationDataMessageRequest_Rev1 : OpMessage
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x00009078 File Offset: 0x00007278
		public MID0006_ApplicationDataMessageRequest_Rev1() : base(6, 1)
		{
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00009088 File Offset: 0x00007288
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x0000909F File Offset: 0x0000729F
		[ParseInfo(1, 4, ParseInfoAttribute.ContentType.Integer)]
		public int RequestedMID { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000090A8 File Offset: 0x000072A8
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x000090BF File Offset: 0x000072BF
		[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
		public int WantedRevision { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x000090C8 File Offset: 0x000072C8
		// (set) Token: 0x060000EA RID: 234 RVA: 0x000090DF File Offset: 0x000072DF
		[ParseInfo(3, 2, ParseInfoAttribute.ContentType.Integer)]
		public int ExtraDataLength { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000090E8 File Offset: 0x000072E8
		// (set) Token: 0x060000EC RID: 236 RVA: 0x000090FF File Offset: 0x000072FF
		[ParseInfo(4, 0, ParseInfoAttribute.ContentType.String, LengthRef = 3)]
		public string ExtraData { get; set; }
	}
}
