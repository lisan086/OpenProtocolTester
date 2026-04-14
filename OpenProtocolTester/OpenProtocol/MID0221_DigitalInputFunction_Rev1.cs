using System;

namespace OpenProtocol
{
	// Token: 0x0200002D RID: 45
	public class MID0221_DigitalInputFunction_Rev1 : OpMessage
	{
		// Token: 0x06000154 RID: 340 RVA: 0x00009768 File Offset: 0x00007968
		public MID0221_DigitalInputFunction_Rev1() : base(221, 1)
		{
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000977C File Offset: 0x0000797C
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00009793 File Offset: 0x00007993
		[ParseInfo(1, 5, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int DigitalInputFunction { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000979C File Offset: 0x0000799C
		// (set) Token: 0x06000158 RID: 344 RVA: 0x000097B3 File Offset: 0x000079B3
		[ParseInfo(2, 3, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int DigitalInputFunctionStatus { get; set; }
	}
}
