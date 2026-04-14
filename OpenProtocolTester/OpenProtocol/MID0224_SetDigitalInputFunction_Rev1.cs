using System;

namespace OpenProtocol
{
	// Token: 0x0200002E RID: 46
	public class MID0224_SetDigitalInputFunction_Rev1 : OpMessage
	{
		// Token: 0x06000159 RID: 345 RVA: 0x000097BC File Offset: 0x000079BC
		public MID0224_SetDigitalInputFunction_Rev1() : base(224, 1)
		{
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600015A RID: 346 RVA: 0x000097D0 File Offset: 0x000079D0
		// (set) Token: 0x0600015B RID: 347 RVA: 0x000097E7 File Offset: 0x000079E7
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
		public int DigitalInputFunction { get; set; }
	}
}
