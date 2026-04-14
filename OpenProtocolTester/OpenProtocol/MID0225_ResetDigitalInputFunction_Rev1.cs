using System;

namespace OpenProtocol
{
	// Token: 0x02000030 RID: 48
	public class MID0225_ResetDigitalInputFunction_Rev1 : OpMessage
	{
		// Token: 0x0600015F RID: 351 RVA: 0x00009824 File Offset: 0x00007A24
		public MID0225_ResetDigitalInputFunction_Rev1() : base(225, 1)
		{
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00009838 File Offset: 0x00007A38
		// (set) Token: 0x06000161 RID: 353 RVA: 0x0000984F File Offset: 0x00007A4F
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
		public int DigitalInputFunction { get; set; }
	}
}
