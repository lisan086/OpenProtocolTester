using System;
using System.ComponentModel;
using System.Globalization;

namespace OpenProtocol
{
	// Token: 0x0200005B RID: 91
	internal class ExpandableMtPsetParamDataConverter : ExpandableObjectConverter
	{
		// Token: 0x06000279 RID: 633 RVA: 0x0000BF88 File Offset: 0x0000A188
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
		{
			object result;
			if (destType == typeof(string) && value is MicroTorque.PsetParamData)
			{
				MicroTorque.PsetParamData psetParamData = (MicroTorque.PsetParamData)value;
				result = string.Format("{0}: '{1}'", psetParamData.ParameterId.ToString(), psetParamData.Value);
			}
			else
			{
				result = base.ConvertTo(context, culture, value, destType);
			}
			return result;
		}
	}
}
