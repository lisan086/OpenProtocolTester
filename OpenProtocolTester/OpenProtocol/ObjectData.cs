using System;
using System.ComponentModel;

namespace OpenProtocol
{
	// Token: 0x02000010 RID: 16
	[TypeConverter(typeof(ExpandableObjectDataConverter))]
	public class ObjectData : OpDataDescriptor
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00008B50 File Offset: 0x00006D50
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00008B67 File Offset: 0x00006D67
		[ParseInfo(1, 4, ParseInfoAttribute.ContentType.Integer)]
		public int ObjectId { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00008B70 File Offset: 0x00006D70
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00008B87 File Offset: 0x00006D87
		[ParseInfo(2, 1, ParseInfoAttribute.ContentType.Integer)]
		public int ObjectStatus { get; set; }
	}
}
