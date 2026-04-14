using System;

namespace OpenProtocol
{
	// Token: 0x02000009 RID: 9
	internal class OpParseMetaData
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00006AF4 File Offset: 0x00004CF4
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00006B0B File Offset: 0x00004D0B
		public ParseInfoAttribute Attribute { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00006B14 File Offset: 0x00004D14
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00006B2B File Offset: 0x00004D2B
		public int BytePos { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00006B34 File Offset: 0x00004D34
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00006B4B File Offset: 0x00004D4B
		public int ByteLen { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00006B54 File Offset: 0x00004D54
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00006B6B File Offset: 0x00004D6B
		public Exception ParseException { get; set; }
	}
}
