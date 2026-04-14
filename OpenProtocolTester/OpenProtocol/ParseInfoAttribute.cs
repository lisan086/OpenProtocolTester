using System;

namespace OpenProtocol
{
	// Token: 0x02000006 RID: 6
	public class ParseInfoAttribute : Attribute
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00006A28 File Offset: 0x00004C28
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00006A3F File Offset: 0x00004C3F
		public int FieldId { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00006A48 File Offset: 0x00004C48
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00006A5F File Offset: 0x00004C5F
		public int Length { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00006A68 File Offset: 0x00004C68
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00006A7F File Offset: 0x00004C7F
		public ParseInfoAttribute.ContentType Content { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00006A88 File Offset: 0x00004C88
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00006A9F File Offset: 0x00004C9F
		public int LengthRef { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00006AA8 File Offset: 0x00004CA8
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00006ABF File Offset: 0x00004CBF
		public int RepeatCountRef { get; set; }

		// Token: 0x0600004D RID: 77 RVA: 0x00006AC8 File Offset: 0x00004CC8
		public ParseInfoAttribute(int fieldId, int length, ParseInfoAttribute.ContentType content)
		{
			this.FieldId = fieldId;
			this.Length = length;
			this.Content = content;
		}

		// Token: 0x02000007 RID: 7
		public enum ContentType
		{
			// Token: 0x0400005F RID: 95
			Integer,
			// Token: 0x04000060 RID: 96
			String,
			// Token: 0x04000061 RID: 97
			ParameterizedInteger,
			// Token: 0x04000062 RID: 98
			ParameterizedString,
			// Token: 0x04000063 RID: 99
			Message,
			// Token: 0x04000064 RID: 100
			Binary
		}
	}
}
