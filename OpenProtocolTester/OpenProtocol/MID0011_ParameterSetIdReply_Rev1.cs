using System;

namespace OpenProtocol
{
	// Token: 0x0200001D RID: 29
	public class MID0011_ParameterSetIdReply_Rev1 : OpMessage
	{
		// Token: 0x06000100 RID: 256 RVA: 0x00009236 File Offset: 0x00007436
		public MID0011_ParameterSetIdReply_Rev1() : base(11, 1)
		{
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00009244 File Offset: 0x00007444
		// (set) Token: 0x06000102 RID: 258 RVA: 0x0000925B File Offset: 0x0000745B
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
		public int PsetCount { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00009264 File Offset: 0x00007464
		// (set) Token: 0x06000104 RID: 260 RVA: 0x0000927B File Offset: 0x0000747B
		[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer, RepeatCountRef = 1)]
		public int[] PsetIdList { get; set; }
	}
}
