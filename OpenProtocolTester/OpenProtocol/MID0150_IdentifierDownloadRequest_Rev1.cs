using System;

namespace OpenProtocol
{
	// Token: 0x0200002F RID: 47
	public class MID0150_IdentifierDownloadRequest_Rev1 : OpMessage
	{
		// Token: 0x0600015C RID: 348 RVA: 0x000097F0 File Offset: 0x000079F0
		public MID0150_IdentifierDownloadRequest_Rev1() : base(150, 1)
		{
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00009804 File Offset: 0x00007A04
		// (set) Token: 0x0600015E RID: 350 RVA: 0x0000981B File Offset: 0x00007A1B
		[ParseInfo(1, 0, ParseInfoAttribute.ContentType.String)]
		public string IdentifierData { get; set; }
	}
}
