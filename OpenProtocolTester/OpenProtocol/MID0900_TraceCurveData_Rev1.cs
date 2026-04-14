using System;

namespace OpenProtocol
{
	// Token: 0x02000031 RID: 49
	public class MID0900_TraceCurveData_Rev1 : OpMessage
	{
		// Token: 0x06000162 RID: 354 RVA: 0x00009858 File Offset: 0x00007A58
		public MID0900_TraceCurveData_Rev1() : base(900, 1)
		{
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000986C File Offset: 0x00007A6C
		// (set) Token: 0x06000164 RID: 356 RVA: 0x00009883 File Offset: 0x00007A83
		[ParseInfo(1, 10, ParseInfoAttribute.ContentType.Integer)]
		public int ResultDataId { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0000988C File Offset: 0x00007A8C
		// (set) Token: 0x06000166 RID: 358 RVA: 0x000098A3 File Offset: 0x00007AA3
		[ParseInfo(2, 19, ParseInfoAttribute.ContentType.String)]
		public string TimeStamp { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000167 RID: 359 RVA: 0x000098AC File Offset: 0x00007AAC
		// (set) Token: 0x06000168 RID: 360 RVA: 0x000098C3 File Offset: 0x00007AC3
		[ParseInfo(3, 3, ParseInfoAttribute.ContentType.Integer)]
		public int DataFieldCount { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000098CC File Offset: 0x00007ACC
		// (set) Token: 0x0600016A RID: 362 RVA: 0x000098E3 File Offset: 0x00007AE3
		[ParseInfo(4, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 3)]
		public VariableData[] DataFields { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600016B RID: 363 RVA: 0x000098EC File Offset: 0x00007AEC
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00009903 File Offset: 0x00007B03
		[ParseInfo(5, 2, ParseInfoAttribute.ContentType.Integer)]
		public int TraceType { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000990C File Offset: 0x00007B0C
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00009923 File Offset: 0x00007B23
		[ParseInfo(6, 2, ParseInfoAttribute.ContentType.Integer)]
		public int TransducerId { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000992C File Offset: 0x00007B2C
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00009943 File Offset: 0x00007B43
		[ParseInfo(7, 3, ParseInfoAttribute.ContentType.Integer)]
		public int Unit { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0000994C File Offset: 0x00007B4C
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00009963 File Offset: 0x00007B63
		[ParseInfo(8, 3, ParseInfoAttribute.ContentType.Integer)]
		public int ParameterFieldCount { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000173 RID: 371 RVA: 0x0000996C File Offset: 0x00007B6C
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00009983 File Offset: 0x00007B83
		[ParseInfo(9, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 8)]
		public VariableData[] ParameterFields { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0000998C File Offset: 0x00007B8C
		// (set) Token: 0x06000176 RID: 374 RVA: 0x000099A3 File Offset: 0x00007BA3
		[ParseInfo(10, 3, ParseInfoAttribute.ContentType.Integer)]
		public int ResolutionFieldCount { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000177 RID: 375 RVA: 0x000099AC File Offset: 0x00007BAC
		// (set) Token: 0x06000178 RID: 376 RVA: 0x000099C3 File Offset: 0x00007BC3
		[ParseInfo(11, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 10)]
		public ResolutionData[] ResolutionFields { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000179 RID: 377 RVA: 0x000099CC File Offset: 0x00007BCC
		// (set) Token: 0x0600017A RID: 378 RVA: 0x000099E3 File Offset: 0x00007BE3
		[ParseInfo(12, 5, ParseInfoAttribute.ContentType.Integer)]
		public int SampleCount { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600017B RID: 379 RVA: 0x000099EC File Offset: 0x00007BEC
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00009A03 File Offset: 0x00007C03
		[ParseInfo(13, 2, ParseInfoAttribute.ContentType.Binary, RepeatCountRef = 12)]
		public short[] Samples { get; set; }
	}
}
