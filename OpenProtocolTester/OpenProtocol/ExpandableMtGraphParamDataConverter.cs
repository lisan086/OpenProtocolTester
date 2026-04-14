using System;
using System.ComponentModel;
using System.Globalization;

namespace OpenProtocol
{
	// Token: 0x0200005A RID: 90
	internal class ExpandableMtGraphParamDataConverter : ExpandableObjectConverter
	{
		// Token: 0x06000277 RID: 631 RVA: 0x0000BF10 File Offset: 0x0000A110
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
		{
			object result;
			if (destType == typeof(string) && value is MicroTorque.GraphParamData)
			{
				MicroTorque.GraphParamData graphParamData = (MicroTorque.GraphParamData)value;
				result = string.Format("{0}: '{1}'", graphParamData.ParameterId.ToString(), graphParamData.Value);
			}
			else
			{
				result = base.ConvertTo(context, culture, value, destType);
			}
			return result;
		}
	}
}
