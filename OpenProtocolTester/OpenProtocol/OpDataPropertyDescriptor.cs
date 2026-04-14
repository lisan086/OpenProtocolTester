using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;

namespace OpenProtocol
{
	// Token: 0x02000053 RID: 83
	internal class OpDataPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x0600025E RID: 606 RVA: 0x0000B943 File Offset: 0x00009B43
		public OpDataPropertyDescriptor(OpDataDescriptor component, PropertyInfo propertyInfo, OpParseMetaData parseData) : base(propertyInfo.Name, propertyInfo.GetCustomAttributes().ToArray<Attribute>())
		{
			this.m_component = component;
			this.m_propertyInfo = propertyInfo;
			this.m_parseData = parseData;
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000B974 File Offset: 0x00009B74
		public override AttributeCollection Attributes
		{
			get
			{
				return base.Attributes;
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000B98C File Offset: 0x00009B8C
		public override bool CanResetValue(object component)
		{
			return true;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		public override string Category
		{
			get
			{
				string result;
				if (this.PropertyType == typeof(HeaderData))
				{
					result = "[" + this.m_component.GetType().Name + "]";
				}
				else
				{
					result = "Message data";
				}
				return result;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000B9F8 File Offset: 0x00009BF8
		public override Type ComponentType
		{
			get
			{
				return this.m_component.GetType();
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000BA18 File Offset: 0x00009C18
		public override string Description
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (this.m_parseData != null)
				{
					if (this.m_parseData.ByteLen > 0)
					{
						stringBuilder.Append(string.Format("Bytes: {0} ({1} - {2})\n", this.m_parseData.ByteLen, this.m_parseData.BytePos, this.m_parseData.BytePos + this.m_parseData.ByteLen - 1));
					}
					if (this.m_parseData.ParseException != null)
					{
						stringBuilder.Append("Exception: " + this.m_parseData.ParseException.Message);
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000BAE8 File Offset: 0x00009CE8
		public override string DisplayName
		{
			get
			{
				string result;
				if (this.m_parseData != null && this.m_parseData.ParseException != null)
				{
					result = "* " + base.DisplayName;
				}
				else
				{
					result = base.DisplayName;
				}
				return result;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000BB34 File Offset: 0x00009D34
		public override bool IsReadOnly
		{
			get
			{
				return this.m_parseData != null;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000BB54 File Offset: 0x00009D54
		public override Type PropertyType
		{
			get
			{
				return this.m_propertyInfo.PropertyType;
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000BB74 File Offset: 0x00009D74
		public override object GetValue(object component)
		{
			object result;
			if (this.m_parseData != null && this.m_parseData.ParseException != null)
			{
				result = "Undefined";
			}
			else
			{
				result = this.m_propertyInfo.GetValue(component);
			}
			return result;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000BBB8 File Offset: 0x00009DB8
		public override void ResetValue(object component)
		{
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000BBBB File Offset: 0x00009DBB
		public override void SetValue(object component, object value)
		{
			this.m_propertyInfo.SetValue(component, value);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000BBCC File Offset: 0x00009DCC
		public override bool ShouldSerializeValue(object component)
		{
			return true;
		}

		// Token: 0x04000248 RID: 584
		private PropertyInfo m_propertyInfo;

		// Token: 0x04000249 RID: 585
		private OpParseMetaData m_parseData;

		// Token: 0x0400024A RID: 586
		private OpDataDescriptor m_component;
	}
}
