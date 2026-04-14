using System;

namespace OpenProtocol
{
	// Token: 0x02000028 RID: 40
	public class MID0076_AlarmStatus_Rev2 : OpMessage
	{
		// Token: 0x06000141 RID: 321 RVA: 0x0000963C File Offset: 0x0000783C
		public MID0076_AlarmStatus_Rev2() : base(76, 2)
		{
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000142 RID: 322 RVA: 0x0000964C File Offset: 0x0000784C
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00009663 File Offset: 0x00007863
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int AlarmStatus { get; set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000144 RID: 324 RVA: 0x0000966C File Offset: 0x0000786C
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00009683 File Offset: 0x00007883
		[ParseInfo(2, 7, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string ErrorCode { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000146 RID: 326 RVA: 0x0000968C File Offset: 0x0000788C
		// (set) Token: 0x06000147 RID: 327 RVA: 0x000096A3 File Offset: 0x000078A3
		[ParseInfo(3, 3, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int ControllerReadyStatus { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000148 RID: 328 RVA: 0x000096AC File Offset: 0x000078AC
		// (set) Token: 0x06000149 RID: 329 RVA: 0x000096C3 File Offset: 0x000078C3
		[ParseInfo(4, 3, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int ToolReadyStatus { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600014A RID: 330 RVA: 0x000096CC File Offset: 0x000078CC
		// (set) Token: 0x0600014B RID: 331 RVA: 0x000096E3 File Offset: 0x000078E3
		[ParseInfo(5, 21, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string Time { get; set; }
	}
}
