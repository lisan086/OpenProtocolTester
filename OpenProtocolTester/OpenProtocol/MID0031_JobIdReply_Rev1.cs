using System;

namespace OpenProtocol
{
	// Token: 0x02000022 RID: 34
	public class MID0031_JobIdReply_Rev1 : OpMessage
	{
		// Token: 0x0600010F RID: 271 RVA: 0x00009320 File Offset: 0x00007520
		public MID0031_JobIdReply_Rev1() : base(31, 1)
		{
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00009330 File Offset: 0x00007530
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00009347 File Offset: 0x00007547
		[ParseInfo(1, 2, ParseInfoAttribute.ContentType.Integer)]
		public int JobCount { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00009350 File Offset: 0x00007550
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00009367 File Offset: 0x00007567
		[ParseInfo(2, 2, ParseInfoAttribute.ContentType.Integer, RepeatCountRef = 1)]
		public int[] JobIdList { get; set; }
	}
}
