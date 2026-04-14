using System;
using System.ComponentModel;

namespace OpenProtocol
{
	// Token: 0x02000011 RID: 17
	[TypeConverter(typeof(ExpandableVariableDataConverter))]
	public class VariableData : OpDataDescriptor
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00008B98 File Offset: 0x00006D98
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00008BAF File Offset: 0x00006DAF
		[ParseInfo(1, 5, ParseInfoAttribute.ContentType.Integer)]
		public int ParameterId { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00008BB8 File Offset: 0x00006DB8
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00008BCF File Offset: 0x00006DCF
		[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
		public int Length { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00008BD8 File Offset: 0x00006DD8
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00008BEF File Offset: 0x00006DEF
		[ParseInfo(3, 2, ParseInfoAttribute.ContentType.Integer)]
		public string DataType { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00008BF8 File Offset: 0x00006DF8
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00008C0F File Offset: 0x00006E0F
		[ParseInfo(4, 3, ParseInfoAttribute.ContentType.Integer)]
		public int Unit { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00008C18 File Offset: 0x00006E18
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00008C2F File Offset: 0x00006E2F
		[ParseInfo(5, 4, ParseInfoAttribute.ContentType.Integer)]
		public int StepNo { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00008C38 File Offset: 0x00006E38
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00008C4F File Offset: 0x00006E4F
		[ParseInfo(6, 0, ParseInfoAttribute.ContentType.String, LengthRef = 2)]
		public string Value { get; set; }
	}
}
