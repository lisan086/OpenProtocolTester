using System;

namespace OpenProtocol
{
	// Token: 0x02000027 RID: 39
	public class MID0041_ToolDataReply_Rev5 : OpMessage
	{
		// Token: 0x06000120 RID: 288 RVA: 0x0000942E File Offset: 0x0000762E
		public MID0041_ToolDataReply_Rev5() : base(41, 5)
		{
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000943C File Offset: 0x0000763C
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00009453 File Offset: 0x00007653
		[ParseInfo(1, 16, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string ToolSerialNumber { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000945C File Offset: 0x0000765C
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00009473 File Offset: 0x00007673
		[ParseInfo(2, 12, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int NumberOfTightenings { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000947C File Offset: 0x0000767C
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00009493 File Offset: 0x00007693
		[ParseInfo(3, 21, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string LastCalibrationDate { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000949C File Offset: 0x0000769C
		// (set) Token: 0x06000128 RID: 296 RVA: 0x000094B3 File Offset: 0x000076B3
		[ParseInfo(4, 12, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string ControllerSerialNumber { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000129 RID: 297 RVA: 0x000094BC File Offset: 0x000076BC
		// (set) Token: 0x0600012A RID: 298 RVA: 0x000094D3 File Offset: 0x000076D3
		[ParseInfo(5, 8, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int CalibrationValue { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600012B RID: 299 RVA: 0x000094DC File Offset: 0x000076DC
		// (set) Token: 0x0600012C RID: 300 RVA: 0x000094F3 File Offset: 0x000076F3
		[ParseInfo(6, 21, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string LastServiceDate { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000094FC File Offset: 0x000076FC
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00009513 File Offset: 0x00007713
		[ParseInfo(7, 12, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int TighteningsSinceService { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000951C File Offset: 0x0000771C
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00009533 File Offset: 0x00007733
		[ParseInfo(8, 4, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int ToolType { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000953C File Offset: 0x0000773C
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00009553 File Offset: 0x00007753
		[ParseInfo(9, 4, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int MotorSize { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000955C File Offset: 0x0000775C
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00009573 File Offset: 0x00007773
		[ParseInfo(10, 5, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string OpenEndData { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000957C File Offset: 0x0000777C
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00009593 File Offset: 0x00007793
		[ParseInfo(11, 21, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string ControllerSoftwareVersion { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000959C File Offset: 0x0000779C
		// (set) Token: 0x06000138 RID: 312 RVA: 0x000095B3 File Offset: 0x000077B3
		[ParseInfo(12, 8, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int ToolMaxTorque { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000139 RID: 313 RVA: 0x000095BC File Offset: 0x000077BC
		// (set) Token: 0x0600013A RID: 314 RVA: 0x000095D3 File Offset: 0x000077D3
		[ParseInfo(13, 8, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int GearRatio { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600013B RID: 315 RVA: 0x000095DC File Offset: 0x000077DC
		// (set) Token: 0x0600013C RID: 316 RVA: 0x000095F3 File Offset: 0x000077F3
		[ParseInfo(14, 8, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int ToolFullSpeed { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600013D RID: 317 RVA: 0x000095FC File Offset: 0x000077FC
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00009613 File Offset: 0x00007813
		[ParseInfo(15, 4, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public int PrimaryTool { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600013F RID: 319 RVA: 0x0000961C File Offset: 0x0000781C
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00009633 File Offset: 0x00007833
		[ParseInfo(16, 14, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string ToolModel { get; set; }
	}
}
