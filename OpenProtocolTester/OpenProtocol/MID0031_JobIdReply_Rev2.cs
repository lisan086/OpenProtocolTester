using System;

namespace OpenProtocol
{
	// Token: 0x02000023 RID: 35
	public class MID0031_JobIdReply_Rev2 : OpMessage
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00009370 File Offset: 0x00007570
		public MID0031_JobIdReply_Rev2() : base(31, 2)
		{
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00009380 File Offset: 0x00007580
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00009397 File Offset: 0x00007597
		[ParseInfo(1, 4, ParseInfoAttribute.ContentType.Integer)]
		public int JobCount { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000093A0 File Offset: 0x000075A0
		// (set) Token: 0x06000118 RID: 280 RVA: 0x000093B7 File Offset: 0x000075B7
		[ParseInfo(2, 4, ParseInfoAttribute.ContentType.Integer, RepeatCountRef = 1)]
		public int[] JobIdList { get; set; }
	}
}
