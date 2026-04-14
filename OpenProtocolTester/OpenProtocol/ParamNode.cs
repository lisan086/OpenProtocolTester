using System;
using System.ComponentModel;

namespace OpenProtocol
{
	// Token: 0x02000013 RID: 19
	[TypeConverter(typeof(ExpandableParamNodeConverter))]
	public class ParamNode : OpDataDescriptor
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00008D28 File Offset: 0x00006F28
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00008D3F File Offset: 0x00006F3F
		[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
		public int NodeType { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00008D48 File Offset: 0x00006F48
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00008D5F File Offset: 0x00006F5F
		[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
		public int DataFieldCount { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00008D68 File Offset: 0x00006F68
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00008D7F File Offset: 0x00006F7F
		[ParseInfo(3, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 2)]
		public VariableData[] DataFields { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00008D88 File Offset: 0x00006F88
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00008D9F File Offset: 0x00006F9F
		[ParseInfo(4, 2, ParseInfoAttribute.ContentType.Integer)]
		public int ChildCount { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00008DA8 File Offset: 0x00006FA8
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00008DBF File Offset: 0x00006FBF
		[ParseInfo(5, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 4)]
		public ParamNode[] Children { get; set; }
	}
}
