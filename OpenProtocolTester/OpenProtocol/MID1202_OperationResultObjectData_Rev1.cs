using System;

namespace OpenProtocol
{
	// Token: 0x02000034 RID: 52
	public class MID1202_OperationResultObjectData_Rev1 : OpMessage
	{
		// Token: 0x0600019B RID: 411 RVA: 0x00009BF4 File Offset: 0x00007DF4
		public MID1202_OperationResultObjectData_Rev1() : base(1202, 1)
		{
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00009C08 File Offset: 0x00007E08
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00009C1F File Offset: 0x00007E1F
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
		public int TotalNoOfMessages { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00009C28 File Offset: 0x00007E28
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00009C3F File Offset: 0x00007E3F
		[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
		public int MessageNo { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00009C48 File Offset: 0x00007E48
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00009C5F File Offset: 0x00007E5F
		[ParseInfo(3, 10, ParseInfoAttribute.ContentType.String)]
		public string ResultDataId { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00009C68 File Offset: 0x00007E68
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x00009C7F File Offset: 0x00007E7F
		[ParseInfo(4, 4, ParseInfoAttribute.ContentType.String)]
		public string ObjectId { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00009C88 File Offset: 0x00007E88
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00009C9F File Offset: 0x00007E9F
		[ParseInfo(5, 3, ParseInfoAttribute.ContentType.Integer)]
		public string DataFieldCount { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00009CA8 File Offset: 0x00007EA8
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00009CBF File Offset: 0x00007EBF
		[ParseInfo(6, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 5)]
		public VariableData[] DataFields { get; set; }
	}
}
