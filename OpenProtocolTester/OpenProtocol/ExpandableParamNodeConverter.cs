using System;
using System.ComponentModel;
using System.Globalization;

namespace OpenProtocol
{
	// Token: 0x02000058 RID: 88
	internal class ExpandableParamNodeConverter : ExpandableObjectConverter
	{
		// Token: 0x06000273 RID: 627 RVA: 0x0000BDB8 File Offset: 0x00009FB8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
		{
			object result;
			if (destType == typeof(string) && value is ParamNode)
			{
				ParamNode paramNode = (ParamNode)value;
				result = string.Format("Fields: {0}, Children: {1}", paramNode.DataFieldCount, paramNode.ChildCount);
			}
			else
			{
				result = base.ConvertTo(context, culture, value, destType);
			}
			return result;
		}
	}
}
