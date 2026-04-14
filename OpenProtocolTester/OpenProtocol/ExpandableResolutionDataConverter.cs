using System;
using System.ComponentModel;
using System.Globalization;

namespace OpenProtocol
{
	// Token: 0x02000056 RID: 86
	internal class ExpandableResolutionDataConverter : ExpandableObjectConverter
	{
		// Token: 0x0600026F RID: 623 RVA: 0x0000BCC0 File Offset: 0x00009EC0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
		{
			object result;
			if (destType == typeof(string) && value is VariableData)
			{
				ResolutionData resolutionData = (ResolutionData)value;
				result = string.Format("Index {0}..{1}, Time: '{2}'", resolutionData.FirstIndex, resolutionData.LastIndex, resolutionData.TimeValue);
			}
			else
			{
				result = base.ConvertTo(context, culture, value, destType);
			}
			return result;
		}
	}
}
