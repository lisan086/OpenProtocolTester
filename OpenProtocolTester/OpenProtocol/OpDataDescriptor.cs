using System;
using System.ComponentModel;
using System.Reflection;

namespace OpenProtocol
{
	// Token: 0x0200000D RID: 13
	public abstract class OpDataDescriptor : ICustomTypeDescriptor
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000871C File Offset: 0x0000691C
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00008733 File Offset: 0x00006933
		internal OpParseMetaData[] ParseData { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000068 RID: 104 RVA: 0x0000873C File Offset: 0x0000693C
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00008753 File Offset: 0x00006953
		internal byte[] DataBuffer { get; set; }

		// Token: 0x0600006A RID: 106 RVA: 0x00008788 File Offset: 0x00006988
		internal OpParseMetaData GetParseDataByFieldId(int fieldId)
		{
			OpParseMetaData result;
			if (this.ParseData != null)
			{
				result = Array.Find<OpParseMetaData>(this.ParseData, (OpParseMetaData x) => x.Attribute.FieldId == fieldId);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000087DC File Offset: 0x000069DC
		public string GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000087F8 File Offset: 0x000069F8
		public AttributeCollection GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00008814 File Offset: 0x00006A14
		public string GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00008830 File Offset: 0x00006A30
		public TypeConverter GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000884C File Offset: 0x00006A4C
		public EventDescriptor GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00008868 File Offset: 0x00006A68
		public PropertyDescriptor GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00008884 File Offset: 0x00006A84
		public object GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000088A0 File Offset: 0x00006AA0
		public EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000088BC File Offset: 0x00006ABC
		public EventDescriptorCollection GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000088D8 File Offset: 0x00006AD8
		public object GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000088EC File Offset: 0x00006AEC
		public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			return this.GetProperties();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00008904 File Offset: 0x00006B04
		public PropertyDescriptorCollection GetProperties()
		{
			PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
			foreach (PropertyInfo propertyInfo in base.GetType().GetProperties())
			{
				ParseInfoAttribute parseInfoAttribute = (ParseInfoAttribute)propertyInfo.GetCustomAttribute(typeof(ParseInfoAttribute));
				if (parseInfoAttribute != null)
				{
					OpParseMetaData parseDataByFieldId = this.GetParseDataByFieldId(parseInfoAttribute.FieldId);
					OpDataPropertyDescriptor value = new OpDataPropertyDescriptor(this, propertyInfo, parseDataByFieldId);
					propertyDescriptorCollection.Add(value);
				}
				else
				{
					propertyDescriptorCollection.Add(TypeDescriptor.GetProperties(propertyInfo.DeclaringType)[propertyInfo.Name]);
				}
			}
			return propertyDescriptorCollection;
		}
	}
}
