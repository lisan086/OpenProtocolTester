using System;
using System.ComponentModel;
using System.Globalization;

namespace OpenProtocol
{
	// Token: 0x02000054 RID: 84
	internal class ExpandableHeaderDataConverter : ExpandableObjectConverter
	{
		// Token: 0x0600026B RID: 619 RVA: 0x0000BBE0 File Offset: 0x00009DE0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
		{
			object result;
			if (destType == typeof(string) && value is HeaderData)
			{
				HeaderData headerData = (HeaderData)value;
				result = string.Format("Length: {0}", headerData.Length);
			}
			else
			{
				result = base.ConvertTo(context, culture, value, destType);
			}
			return result;
		}
	}
}
