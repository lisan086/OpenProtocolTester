using System;
using System.ComponentModel;
using System.Globalization;

namespace OpenProtocol
{
	// Token: 0x02000057 RID: 87
	internal class ExpandableObjectDataConverter : ExpandableObjectConverter
	{
		// Token: 0x06000271 RID: 625 RVA: 0x0000BD40 File Offset: 0x00009F40
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
		{
			object result;
			if (destType == typeof(string) && value is ObjectData)
			{
				ObjectData objectData = (ObjectData)value;
				result = string.Format("OID {0}: '{1}'", objectData.ObjectId, objectData.ObjectStatus);
			}
			else
			{
				result = base.ConvertTo(context, culture, value, destType);
			}
			return result;
		}
	}
}
