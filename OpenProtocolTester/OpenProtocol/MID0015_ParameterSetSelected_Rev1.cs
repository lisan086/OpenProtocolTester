using System;

namespace OpenProtocol
{
	// Token: 0x0200001E RID: 30
	public class MID0015_ParameterSetSelected_Rev1 : OpMessage
	{
		// Token: 0x06000105 RID: 261 RVA: 0x00009284 File Offset: 0x00007484
		public MID0015_ParameterSetSelected_Rev1() : base(15, 1)
		{
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00009294 File Offset: 0x00007494
		// (set) Token: 0x06000107 RID: 263 RVA: 0x000092AB File Offset: 0x000074AB
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
		public int PsetId { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000092B4 File Offset: 0x000074B4
		// (set) Token: 0x06000109 RID: 265 RVA: 0x000092CB File Offset: 0x000074CB
		[ParseInfo(2, 19, ParseInfoAttribute.ContentType.String)]
		public string PsetLastChanged { get; set; }
	}
}
