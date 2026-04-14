using System;

namespace OpenProtocol
{
	// Token: 0x02000015 RID: 21
	public class MID0002_CommunicationStartAck_Rev6 : OpMessage
	{
		// Token: 0x060000BA RID: 186 RVA: 0x00008DDD File Offset: 0x00006FDD
		public MID0002_CommunicationStartAck_Rev6() : base(2, 6)
		{
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00008DEC File Offset: 0x00006FEC
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00008E03 File Offset: 0x00007003
		[ParseInfo(1, 6, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public string CellId { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00008E0C File Offset: 0x0000700C
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00008E23 File Offset: 0x00007023
		[ParseInfo(2, 4, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public string ChannelId { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00008E2C File Offset: 0x0000702C
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00008E43 File Offset: 0x00007043
		[ParseInfo(3, 27, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string ControllerName { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00008E4C File Offset: 0x0000704C
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00008E63 File Offset: 0x00007063
		[ParseInfo(4, 5, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string SupplierCode { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00008E6C File Offset: 0x0000706C
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00008E83 File Offset: 0x00007083
		[ParseInfo(5, 21, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string OpenProtocolVer { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00008E8C File Offset: 0x0000708C
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00008EA3 File Offset: 0x000070A3
		[ParseInfo(6, 21, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string ControllerSoftwareVer { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00008EAC File Offset: 0x000070AC
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00008EC3 File Offset: 0x000070C3
		[ParseInfo(7, 21, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string ToolSoftwareVer { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00008ECC File Offset: 0x000070CC
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00008EE3 File Offset: 0x000070E3
		[ParseInfo(8, 26, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string RBUType { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00008EEC File Offset: 0x000070EC
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00008F03 File Offset: 0x00007103
		[ParseInfo(9, 12, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string ControllerSerialNumber { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00008F0C File Offset: 0x0000710C
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00008F23 File Offset: 0x00007123
		[ParseInfo(10, 5, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public string SystemType { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00008F2C File Offset: 0x0000712C
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00008F43 File Offset: 0x00007143
		[ParseInfo(11, 5, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public string SystemSubtype { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00008F4C File Offset: 0x0000714C
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00008F63 File Offset: 0x00007163
		[ParseInfo(12, 3, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public string SequenceNumberSupport { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00008F6C File Offset: 0x0000716C
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00008F83 File Offset: 0x00007183
		[ParseInfo(13, 3, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public string LinkingHandlingSupport { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00008F8C File Offset: 0x0000718C
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00008FA3 File Offset: 0x000071A3
		[ParseInfo(14, 12, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public string StationId { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00008FAC File Offset: 0x000071AC
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00008FC3 File Offset: 0x000071C3
		[ParseInfo(15, 27, ParseInfoAttribute.ContentType.ParameterizedString)]
		public string StationName { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00008FCC File Offset: 0x000071CC
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00008FE3 File Offset: 0x000071E3
		[ParseInfo(16, 3, ParseInfoAttribute.ContentType.ParameterizedInteger)]
		public string ClientId { get; set; }
	}
}
