using System;
using System.ComponentModel;
using System.Globalization;

namespace OpenProtocol
{
	// Token: 0x02000055 RID: 85
	internal class ExpandableVariableDataConverter : ExpandableObjectConverter
	{
		// Token: 0x0600026D RID: 621 RVA: 0x0000BC4C File Offset: 0x00009E4C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
		{
			object result;
			if (destType == typeof(string) && value is VariableData)
			{
				VariableData variableData = (VariableData)value;
				result = string.Format("PID {0}: '{1}'", variableData.ParameterId, variableData.Value);
			}
			else
			{
				result = base.ConvertTo(context, culture, value, destType);
			}
			return result;
		}
	}
}
