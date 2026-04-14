using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;

namespace OpenProtocol
{
	// Token: 0x02000059 RID: 89
	internal class ExpandableMtResultParamDataConverter : ExpandableObjectConverter
	{
		// Token: 0x06000275 RID: 629 RVA: 0x0000BE30 File Offset: 0x0000A030
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
		{
			if (destType == typeof(string) && value is MicroTorque.ResultParamData)
			{
				MicroTorque.ResultParamData resultParamData = (MicroTorque.ResultParamData)value;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (resultParamData.StepNo > 0)
					{
						stringBuilder.AppendFormat("S{0} ", resultParamData.StepNo);
					}
					stringBuilder.AppendFormat("{0}: {1} {2}", resultParamData.ParameterId, MicroTorque.ParamValueToString(resultParamData.Value, resultParamData.DataType), MicroTorque.UnitTypeToString(resultParamData.Unit));
					return stringBuilder.ToString();
				}
				catch (Exception ex)
				{
					return ex.Message;
				}
			}
			return base.ConvertTo(context, culture, value, destType);
		}
	}
}
