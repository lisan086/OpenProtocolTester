using System;
using System.ComponentModel;

namespace OpenProtocol
{
	// Token: 0x0200000E RID: 14
	[TypeConverter(typeof(ExpandableHeaderDataConverter))]
	public class HeaderData : OpDataDescriptor
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000089BC File Offset: 0x00006BBC
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000089D3 File Offset: 0x00006BD3
		[ParseInfo(1, 4, ParseInfoAttribute.ContentType.Integer)]
		public virtual int Length { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000089DC File Offset: 0x00006BDC
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000089F3 File Offset: 0x00006BF3
		[ParseInfo(2, 4, ParseInfoAttribute.ContentType.Integer)]
		public int MID { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000089FC File Offset: 0x00006BFC
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00008A13 File Offset: 0x00006C13
		[ParseInfo(3, 3, ParseInfoAttribute.ContentType.Integer)]
		public int Revision { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00008A1C File Offset: 0x00006C1C
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00008A33 File Offset: 0x00006C33
		[ParseInfo(4, 1, ParseInfoAttribute.ContentType.Integer)]
		public int NoAckFlag { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00008A3C File Offset: 0x00006C3C
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00008A53 File Offset: 0x00006C53
		[ParseInfo(5, 2, ParseInfoAttribute.ContentType.Integer)]
		public string StationId { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00008A5C File Offset: 0x00006C5C
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00008A73 File Offset: 0x00006C73
		[ParseInfo(6, 2, ParseInfoAttribute.ContentType.Integer)]
		public string SpindleId { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00008A7C File Offset: 0x00006C7C
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00008A93 File Offset: 0x00006C93
		[ParseInfo(7, 2, ParseInfoAttribute.ContentType.Integer)]
		public string SequenceNo { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00008A9C File Offset: 0x00006C9C
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00008AB3 File Offset: 0x00006CB3
		[ParseInfo(8, 1, ParseInfoAttribute.ContentType.Integer)]
		public string MessageParts { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00008ABC File Offset: 0x00006CBC
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00008AD3 File Offset: 0x00006CD3
		[ParseInfo(9, 1, ParseInfoAttribute.ContentType.Integer)]
		public string MessagePartNo { get; set; }
	}
}
