using System;

namespace OpenProtocol
{
	// Token: 0x0200001F RID: 31
	public class MID0018_SelectParameterSet_Rev1 : OpMessage
	{
		// Token: 0x0600010A RID: 266 RVA: 0x000092D4 File Offset: 0x000074D4
		public MID0018_SelectParameterSet_Rev1() : base(18, 1)
		{
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600010B RID: 267 RVA: 0x000092E4 File Offset: 0x000074E4
		// (set) Token: 0x0600010C RID: 268 RVA: 0x000092FB File Offset: 0x000074FB
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
		public int ParameterSetId { get; set; }
	}
}
