using System;

namespace OpenProtocol
{
	// Token: 0x02000033 RID: 51
	public class MID1201_OperationResultOverallData_Rev1 : OpMessage
	{
		// Token: 0x06000186 RID: 390 RVA: 0x00009AA0 File Offset: 0x00007CA0
		public MID1201_OperationResultOverallData_Rev1() : base(1201, 1)
		{
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00009AB4 File Offset: 0x00007CB4
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00009ACB File Offset: 0x00007CCB
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
		public int TotalNoOfMessages { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00009AD4 File Offset: 0x00007CD4
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00009AEB File Offset: 0x00007CEB
		[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
		public int MessageNo { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00009AF4 File Offset: 0x00007CF4
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00009B0B File Offset: 0x00007D0B
		[ParseInfo(3, 10, ParseInfoAttribute.ContentType.Integer)]
		public int ResultDataId { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00009B14 File Offset: 0x00007D14
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00009B2B File Offset: 0x00007D2B
		[ParseInfo(4, 19, ParseInfoAttribute.ContentType.String)]
		public string Time { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00009B34 File Offset: 0x00007D34
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00009B4B File Offset: 0x00007D4B
		[ParseInfo(5, 1, ParseInfoAttribute.ContentType.Integer)]
		public int ResultStatus { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00009B54 File Offset: 0x00007D54
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00009B6B File Offset: 0x00007D6B
		[ParseInfo(6, 2, ParseInfoAttribute.ContentType.Integer)]
		public int OperationType { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00009B74 File Offset: 0x00007D74
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00009B8B File Offset: 0x00007D8B
		[ParseInfo(7, 3, ParseInfoAttribute.ContentType.Integer)]
		public int ObjectCount { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00009B94 File Offset: 0x00007D94
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00009BAB File Offset: 0x00007DAB
		[ParseInfo(8, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 7)]
		public ObjectData[] ObjectList { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00009BB4 File Offset: 0x00007DB4
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00009BCB File Offset: 0x00007DCB
		[ParseInfo(9, 3, ParseInfoAttribute.ContentType.Integer)]
		public string DataFieldCount { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00009BD4 File Offset: 0x00007DD4
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00009BEB File Offset: 0x00007DEB
		[ParseInfo(10, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 9)]
		public VariableData[] DataFields { get; set; }
	}
}
