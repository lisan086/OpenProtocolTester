using System;

namespace OpenProtocol
{
	// Token: 0x0200000F RID: 15
	public class OpMessage : OpDataDescriptor
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00008AE4 File Offset: 0x00006CE4
		public OpMessage()
		{
			this.Header = new HeaderData();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00008AFC File Offset: 0x00006CFC
		public OpMessage(int mid, int revision)
		{
			this.Header = new HeaderData
			{
				MID = mid,
				Revision = revision
			};
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00008B30 File Offset: 0x00006D30
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00008B47 File Offset: 0x00006D47
		[ParseInfo(0, 20, ParseInfoAttribute.ContentType.Message)]
		public HeaderData Header { get; set; }
	}
}
