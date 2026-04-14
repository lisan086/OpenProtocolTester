using System;

namespace OpenProtocolTester
{
	// Token: 0x02000050 RID: 80
	internal class OPT_Mid900TraceDataMessage
	{
		// Token: 0x04000242 RID: 578
		public uint m_Identifier;

		// Token: 0x04000243 RID: 579
		public string m_TimeStamp;

		// Token: 0x04000244 RID: 580
		public float m_Coefficient;

		// Token: 0x04000245 RID: 581
		public OPT_TraceType m_Type;

		// Token: 0x04000246 RID: 582
		public OPT_Unit m_Unit;

		// Token: 0x04000247 RID: 583
		public float[] m_Samples;
	}
}
