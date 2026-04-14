using System;
using System.ComponentModel;

namespace OpenProtocol
{
	// Token: 0x02000012 RID: 18
	[TypeConverter(typeof(ExpandableVariableDataConverter))]
	public class ResolutionData : OpDataDescriptor
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00008C60 File Offset: 0x00006E60
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00008C77 File Offset: 0x00006E77
		[ParseInfo(1, 5, ParseInfoAttribute.ContentType.Integer)]
		public int FirstIndex { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00008C80 File Offset: 0x00006E80
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00008C97 File Offset: 0x00006E97
		[ParseInfo(2, 5, ParseInfoAttribute.ContentType.Integer)]
		public int LastIndex { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00008CA0 File Offset: 0x00006EA0
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00008CB7 File Offset: 0x00006EB7
		[ParseInfo(3, 3, ParseInfoAttribute.ContentType.Integer)]
		public string Length { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00008CC0 File Offset: 0x00006EC0
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00008CD7 File Offset: 0x00006ED7
		[ParseInfo(4, 2, ParseInfoAttribute.ContentType.Integer)]
		public int DataType { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00008CE0 File Offset: 0x00006EE0
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00008CF7 File Offset: 0x00006EF7
		[ParseInfo(5, 3, ParseInfoAttribute.ContentType.Integer)]
		public int Unit { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00008D00 File Offset: 0x00006F00
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00008D17 File Offset: 0x00006F17
		[ParseInfo(6, 0, ParseInfoAttribute.ContentType.String, LengthRef = 3)]
		public string TimeValue { get; set; }
	}
}
