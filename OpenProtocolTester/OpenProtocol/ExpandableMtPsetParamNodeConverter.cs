using System;
using System.ComponentModel;
using System.Globalization;

namespace OpenProtocol
{
	// Token: 0x0200005C RID: 92
	internal class ExpandableMtPsetParamNodeConverter : ExpandableObjectConverter
	{
		// Token: 0x0600027B RID: 635 RVA: 0x0000C000 File Offset: 0x0000A200
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
		{
			object result;
			if (destType == typeof(string) && value is MicroTorque.PsetParamNode)
			{
				MicroTorque.PsetParamNode psetParamNode = (MicroTorque.PsetParamNode)value;
				result = string.Format("Fields: {0}, Children: {1}", psetParamNode.DataFieldCount, psetParamNode.ChildCount);
			}
			else
			{
				result = base.ConvertTo(context, culture, value, destType);
			}
			return result;
		}
	}
}
