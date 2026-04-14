using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;

namespace OpenProtocol
{
	// Token: 0x0200000A RID: 10
	public static class OpMessageFactory
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00006BEC File Offset: 0x00004DEC
		public static OpMessageFactory.OpMessageTableEntry GetMessageTableEntry(OpMessageFactory.OpenProtocolType opType, int mid, int revision)
		{
			OpMessageFactory.OpMessageTableEntry result = null;
			revision = Math.Max(revision, 1);
			switch (opType)
			{
			case OpMessageFactory.OpenProtocolType.Generic:
				result = Array.Find<OpMessageFactory.OpMessageTableEntry>(OpMessageFactory.GenericMessageTable, (OpMessageFactory.OpMessageTableEntry x) => x.MID == mid && x.Revision == revision);
				break;
			case OpMessageFactory.OpenProtocolType.MicroTorque:
				result = Array.Find<OpMessageFactory.OpMessageTableEntry>(MicroTorque.MessageTable, (OpMessageFactory.OpMessageTableEntry x) => x.MID == mid && x.Revision == revision);
				break;
			}
			return result;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00006C84 File Offset: 0x00004E84
		public static byte[] EncodeMessage(OpMessage message)
		{
			byte[] array = new byte[10000];
			int num = OpMessageFactory.EncodeProperties(message, ref array, 0);
			if (num > 0)
			{
				array[num] = 0;
				Array.Resize<byte>(ref array, num + 1);
			}
			else
			{
				num = Math.Abs(num);
				Array.Resize<byte>(ref array, num);
			}
			Encoding.ASCII.GetBytes(num.ToString().PadLeft(4, '0'), 0, 4, array, 0);
			return array;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00006CFC File Offset: 0x00004EFC
		public static OpMessage DecodeMessage(byte[] dataBuf, Type messageType, out int parsedBytes)
		{
			object obj = Activator.CreateInstance(messageType);
			parsedBytes = OpMessageFactory.DecodeProperties(dataBuf, 0, ref obj);
			return (OpMessage)obj;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00006D28 File Offset: 0x00004F28
		public static OpMessage DecodeMessage(byte[] dataBuf, Type messageType)
		{
			int num;
			return OpMessageFactory.DecodeMessage(dataBuf, messageType, out num);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00006D44 File Offset: 0x00004F44
		private static int EncodePropertyValue(object value, ParseInfoAttribute parseInfo, ref byte[] dataBuf, int bytePos)
		{
			int i = parseInfo.Length;
			string text;
			if (parseInfo.Content == ParseInfoAttribute.ContentType.ParameterizedInteger || parseInfo.Content == ParseInfoAttribute.ContentType.ParameterizedString)
			{
				text = string.Format("{0:D2}", parseInfo.FieldId);
			}
			else
			{
				text = string.Empty;
			}
			if (value == null)
			{
				value = string.Empty;
			}
			string text2;
			if (value.GetType() == typeof(string))
			{
				text2 = (string)value;
			}
			else if (value.GetType() == typeof(int))
			{
				text2 = ((int)value).ToString();
			}
			else
			{
				if (!value.GetType().IsEnum || (parseInfo.Content != ParseInfoAttribute.ContentType.Integer && parseInfo.Content != ParseInfoAttribute.ContentType.ParameterizedInteger))
				{
					throw new InvalidOperationException("Invalid property type: " + value.GetType());
				}
				int num = (int)Convert.ChangeType(value, typeof(int));
				text2 = ((int)value).ToString();
			}
			if (i > 0)
			{
				if (text2.Length > 0 && (parseInfo.Content == ParseInfoAttribute.ContentType.Integer || parseInfo.Content == ParseInfoAttribute.ContentType.ParameterizedInteger))
				{
					text2 = text2.PadLeft(i - text.Length, '0');
				}
				else
				{
					text2 = text2.PadRight(i - text.Length);
				}
			}
			byte[] bytes = Encoding.UTF8.GetBytes(text + text2);
			if (i <= 0)
			{
				i = bytes.Length;
			}
			if (i < bytes.Length)
			{
				if ((bytes[i] & 192) == 128)
				{
					while (i > 0)
					{
						if ((bytes[--i] & 192) != 128)
						{
							break;
						}
					}
				}
			}
			Array.Copy(bytes, 0, dataBuf, bytePos, i);
			return i;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000700C File Offset: 0x0000520C
		private static int EncodeProperties(object container, ref byte[] dataBuf, int index)
		{
			List<OpParseMetaData> list = new List<OpParseMetaData>();
			int num = index;
			int num2 = -1;
			bool flag = false;
			int result;
			if (container == null)
			{
				result = num;
			}
			else
			{
				IEnumerable<PropertyInfo> enumerable = container.GetType().GetProperties().OrderBy(delegate(PropertyInfo pi)
				{
					Attribute customAttribute = pi.GetCustomAttribute(typeof(ParseInfoAttribute));
					return (customAttribute != null) ? ((ParseInfoAttribute)customAttribute).FieldId : -1;
				});
				foreach (PropertyInfo propertyInfo in enumerable)
				{
					ParseInfoAttribute attrib = (ParseInfoAttribute)propertyInfo.GetCustomAttribute(typeof(ParseInfoAttribute));
					if (attrib != null)
					{
						Debug.Assert(attrib.FieldId > num2, "Attribute FieldId out of order.");
						object value = propertyInfo.GetValue(container);
						if (attrib.Content == ParseInfoAttribute.ContentType.Binary)
						{
							if (!flag)
							{
								Debug.Assert(index == 0, "Binary part only allowed in base message");
								dataBuf[num++] = 0;
								flag = true;
							}
							if (!propertyInfo.PropertyType.IsArray || !propertyInfo.PropertyType.GetElementType().IsPrimitive)
							{
								throw new InvalidOperationException(string.Format("Invalid property type '{0}' specified for binary property '{1}'", propertyInfo.PropertyType, propertyInfo.Name));
							}
						}
						else if (flag)
						{
							throw new InvalidOperationException(string.Format("Encountered non-binary property '{0}' after binary property", propertyInfo.Name));
						}
						if (propertyInfo.PropertyType.IsArray)
						{
							Array array = (Array)value;
							int num3 = 0;
							if (array != null)
							{
								num3 = array.Length;
								if (attrib.Content == ParseInfoAttribute.ContentType.Message)
								{
									foreach (object obj in array)
									{
										num = OpMessageFactory.EncodeProperties(obj, ref dataBuf, num);
									}
								}
								else
								{
									Debug.Assert(attrib.Length > 0);
									Debug.Assert(attrib.Content == ParseInfoAttribute.ContentType.Integer || attrib.Content == ParseInfoAttribute.ContentType.String || attrib.Content == ParseInfoAttribute.ContentType.Binary);
									if (flag)
									{
										Buffer.BlockCopy(array, 0, dataBuf, num, attrib.Length * array.Length);
										num += attrib.Length * array.Length;
									}
									else
									{
										foreach (object obj in array)
										{
											int num4 = OpMessageFactory.EncodePropertyValue(obj, attrib, ref dataBuf, num);
											num += num4;
										}
									}
								}
							}
							if (attrib.RepeatCountRef > 0 && attrib.RepeatCountRef < attrib.FieldId)
							{
								OpParseMetaData opParseMetaData = list.Find((OpParseMetaData x) => x.Attribute.FieldId == attrib.RepeatCountRef);
								Debug.Assert(opParseMetaData != null && opParseMetaData.Attribute.Content == ParseInfoAttribute.ContentType.Integer && opParseMetaData.Attribute.Length > 0);
								string s = num3.ToString().PadLeft(opParseMetaData.ByteLen, '0');
								Encoding.ASCII.GetBytes(s, 0, opParseMetaData.ByteLen, dataBuf, opParseMetaData.BytePos);
							}
						}
						else if (attrib.Content == ParseInfoAttribute.ContentType.Message)
						{
							num = OpMessageFactory.EncodeProperties(value, ref dataBuf, num);
						}
						else
						{
							int num4 = OpMessageFactory.EncodePropertyValue(value, attrib, ref dataBuf, num);
							if (attrib.Content == ParseInfoAttribute.ContentType.Integer)
							{
								list.Add(new OpParseMetaData
								{
									Attribute = attrib,
									BytePos = num,
									ByteLen = num4
								});
							}
							if (attrib.LengthRef > 0 && attrib.LengthRef < attrib.FieldId)
							{
								OpParseMetaData opParseMetaData = list.Find((OpParseMetaData x) => x.Attribute.FieldId == attrib.LengthRef);
								Debug.Assert(opParseMetaData != null && opParseMetaData.Attribute.Content == ParseInfoAttribute.ContentType.Integer && opParseMetaData.Attribute.Length > 0);
								string s2 = num4.ToString().PadLeft(opParseMetaData.ByteLen, '0');
								Encoding.ASCII.GetBytes(s2, 0, opParseMetaData.ByteLen, dataBuf, opParseMetaData.BytePos);
							}
							num += num4;
						}
						num2 = attrib.FieldId;
					}
				}
				result = (flag ? (-num) : num);
			}
			return result;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000075C4 File Offset: 0x000057C4
		private static object DecodePropertyValue(string fieldData, int bytePos, ParseInfoAttribute.ContentType contentType, Type propertyType, string propertyName)
		{
			object result;
			if (contentType == ParseInfoAttribute.ContentType.Integer || contentType == ParseInfoAttribute.ContentType.ParameterizedInteger)
			{
				int num;
				if (int.TryParse(fieldData, out num))
				{
					if (propertyType == typeof(int))
					{
						result = num;
					}
					else if (propertyType == typeof(string))
					{
						result = num.ToString();
					}
					else
					{
						if (!propertyType.IsEnum)
						{
							throw new InvalidOperationException(string.Format("Invalid type of property '{0}'", propertyName));
						}
						result = Enum.ToObject(propertyType, num);
					}
				}
				else
				{
					if (fieldData.Trim().Length != 0)
					{
						throw new FormatException(string.Format("Unable to parse integer at index {0} for property '{1}', got '{2}'", bytePos, propertyName, fieldData));
					}
					if (!(propertyType == typeof(string)))
					{
						throw new FormatException(string.Format("Encountered unspecified integer at index {0} for property '{1}'.", bytePos, propertyName));
					}
					result = string.Empty;
				}
			}
			else
			{
				if (contentType != ParseInfoAttribute.ContentType.String && contentType != ParseInfoAttribute.ContentType.ParameterizedString)
				{
					throw new InvalidOperationException(string.Format("Invalid content type '{0}' of property '{1}'", contentType, propertyName));
				}
				if (!(propertyType == typeof(string)))
				{
					throw new InvalidOperationException(string.Format("Invalid type of property '{0}'", propertyName));
				}
				result = fieldData.Trim();
			}
			return result;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000077D8 File Offset: 0x000059D8
		private static int DecodeProperties(byte[] dataBuf, int index, ref object message)
		{
			List<OpParseMetaData> list = new List<OpParseMetaData>();
			int num = index;
			int num2 = -1;
			bool flag = false;
			int result;
			if (message == null)
			{
				result = num;
			}
			else
			{
				IEnumerable<PropertyInfo> enumerable = message.GetType().GetProperties().OrderBy(delegate(PropertyInfo pi)
				{
					Attribute customAttribute = pi.GetCustomAttribute(typeof(ParseInfoAttribute));
					return (customAttribute != null) ? ((ParseInfoAttribute)customAttribute).FieldId : -1;
				});
				foreach (PropertyInfo propertyInfo in enumerable)
				{
					ParseInfoAttribute attrib = (ParseInfoAttribute)propertyInfo.GetCustomAttribute(typeof(ParseInfoAttribute));
					if (attrib != null)
					{
						Debug.Assert(attrib.FieldId > num2, "Attribute FieldId out of order");
						object obj = propertyInfo.GetValue(message);
						if (attrib.Content == ParseInfoAttribute.ContentType.Binary)
						{
							if (!flag)
							{
								Debug.Assert(index == 0, "Binary part only allowed in base message");
								if (dataBuf[num++] != 0)
								{
									throw new InvalidOperationException("Expected NUL character separating non-binary and binary part(s)");
								}
								flag = true;
							}
							if (!propertyInfo.PropertyType.IsArray || !propertyInfo.PropertyType.GetElementType().IsPrimitive)
							{
								throw new InvalidOperationException(string.Format("Invalid property type '{0}' specified for binary property '{1}'", propertyInfo.PropertyType, propertyInfo.Name));
							}
						}
						else if (flag)
						{
							throw new InvalidOperationException(string.Format("Encountered non-binary property '{0}' after binary property", propertyInfo.Name));
						}
						if (propertyInfo.PropertyType.IsArray)
						{
							int num3;
							try
							{
								OpParseMetaData opParseMetaData = list.Find((OpParseMetaData x) => x.Attribute.FieldId == attrib.RepeatCountRef);
								Debug.Assert(opParseMetaData != null && opParseMetaData.Attribute.Length > 0 && opParseMetaData.Attribute.Content == ParseInfoAttribute.ContentType.Integer);
								num3 = int.Parse(Encoding.ASCII.GetString(dataBuf, opParseMetaData.BytePos, opParseMetaData.ByteLen));
							}
							catch (Exception)
							{
								num3 = 0;
							}
							Type elementType = propertyInfo.PropertyType.GetElementType();
							Array array = Array.CreateInstance(elementType, num3);
							if (attrib.Content == ParseInfoAttribute.ContentType.Message)
							{
								for (int i = 0; i < num3; i++)
								{
									obj = Activator.CreateInstance(elementType);
									num = OpMessageFactory.DecodeProperties(dataBuf, num, ref obj);
									array.SetValue(obj, i);
								}
							}
							else
							{
								Debug.Assert(attrib.Length > 0);
								Debug.Assert(attrib.Content == ParseInfoAttribute.ContentType.Integer || attrib.Content == ParseInfoAttribute.ContentType.String || attrib.Content == ParseInfoAttribute.ContentType.Binary);
								Exception ex = null;
								if (dataBuf.Length < num + attrib.Length * num3)
								{
									throw new IndexOutOfRangeException(string.Format("Insufficient data to decode property '{0}' at index {1}", propertyInfo.Name, num));
								}
								if (flag)
								{
									Buffer.BlockCopy(dataBuf, num, array, 0, attrib.Length * num3);
									num += attrib.Length * num3;
								}
								else
								{
									for (int i = 0; i < num3; i++)
									{
										string @string = Encoding.UTF8.GetString(dataBuf, num, attrib.Length);
										try
										{
											array.SetValue(OpMessageFactory.DecodePropertyValue(@string, num, attrib.Content, elementType, propertyInfo.Name), i);
										}
										catch (FormatException ex2)
										{
											if (ex == null)
											{
												ex = ex2;
											}
										}
										num += attrib.Length;
									}
								}
								list.Add(new OpParseMetaData
								{
									Attribute = attrib,
									BytePos = num - attrib.Length * num3,
									ByteLen = attrib.Length * num3,
									ParseException = ex
								});
							}
							propertyInfo.SetValue(message, array);
						}
						else if (attrib.Content == ParseInfoAttribute.ContentType.Message)
						{
							if (obj == null)
							{
								obj = Activator.CreateInstance(propertyInfo.PropertyType);
							}
							num = OpMessageFactory.DecodeProperties(dataBuf, num, ref obj);
							propertyInfo.SetValue(message, obj);
						}
						else
						{
							int num4 = attrib.Length;
							if (num4 <= 0)
							{
								if (attrib.LengthRef == 0)
								{
									num4 = dataBuf.Length - num - 1;
								}
								else
								{
									try
									{
										OpParseMetaData opParseMetaData = list.Find((OpParseMetaData x) => x.Attribute.FieldId == attrib.LengthRef);
										Debug.Assert(opParseMetaData != null && opParseMetaData.Attribute.Length > 0 && opParseMetaData.Attribute.Content == ParseInfoAttribute.ContentType.Integer, "Referenced length field must be an Integer with specified length");
										num4 = int.Parse(Encoding.ASCII.GetString(dataBuf, opParseMetaData.BytePos, opParseMetaData.ByteLen));
									}
									catch (Exception)
									{
										num4 = 0;
									}
								}
							}
							if (dataBuf.Length < num + num4)
							{
								throw new IndexOutOfRangeException(string.Format("Insufficient data to decode property '{0}' at index {1}", propertyInfo.Name, num));
							}
							string @string;
							if (attrib.Content == ParseInfoAttribute.ContentType.ParameterizedInteger || attrib.Content == ParseInfoAttribute.ContentType.ParameterizedString)
							{
								int num5 = int.Parse(Encoding.ASCII.GetString(dataBuf, num, 2));
								if (num5 != attrib.FieldId)
								{
									throw new FormatException(string.Format("Expected param ID {0} at index {1} for property '{2}', got '{3}'", new object[]
									{
										attrib.FieldId,
										num,
										propertyInfo.Name,
										num5
									}));
								}
								@string = Encoding.UTF8.GetString(dataBuf, num + 2, num4 - 2);
							}
							else
							{
								@string = Encoding.UTF8.GetString(dataBuf, num, num4);
							}
							Exception parseException = null;
							try
							{
								propertyInfo.SetValue(message, OpMessageFactory.DecodePropertyValue(@string, num, attrib.Content, propertyInfo.PropertyType, propertyInfo.Name));
							}
							catch (FormatException ex2)
							{
								parseException = ex2;
							}
							list.Add(new OpParseMetaData
							{
								Attribute = attrib,
								BytePos = num,
								ByteLen = num4,
								ParseException = parseException
							});
							num += num4;
						}
						num2 = attrib.FieldId;
					}
				}
				if (message is OpDataDescriptor)
				{
					OpDataDescriptor opDataDescriptor = (OpDataDescriptor)message;
					opDataDescriptor.DataBuffer = dataBuf;
					opDataDescriptor.ParseData = list.ToArray();
				}
				result = num;
			}
			return result;
		}

		// Token: 0x04000069 RID: 105
		public static readonly OpMessageFactory.OpMessageTableEntry[] GenericMessageTable = new OpMessageFactory.OpMessageTableEntry[]
		{
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 1,
				Revision = 6,
				MessageType = typeof(MID0001_CommunicationStart_Rev6)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 2,
				Revision = 6,
				MessageType = typeof(MID0002_CommunicationStartAck_Rev6)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 3,
				Revision = 1,
				MessageType = typeof(MID0003_CommunicationStop_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 4,
				Revision = 1,
				MessageType = typeof(MID0004_ApplicationNack_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 5,
				Revision = 1,
				MessageType = typeof(MID0005_ApplicationAck_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 6,
				Revision = 1,
				MessageType = typeof(MID0006_ApplicationDataMessageRequest_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 8,
				Revision = 1,
				MessageType = typeof(MID0008_ApplicationDataMessageSubscribe_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 9,
				Revision = 1,
				MessageType = typeof(MID0009_ApplicationDataMessageUnsubscribe_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 10,
				Revision = 1,
				MessageType = typeof(MID0010_ParameterSetIdRequest_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 11,
				Revision = 1,
				MessageType = typeof(MID0011_ParameterSetIdReply_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 15,
				Revision = 1,
				MessageType = typeof(MID0015_ParameterSetSelected_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 18,
				Revision = 1,
				MessageType = typeof(MID0018_SelectParameterSet_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 30,
				Revision = 1,
				MessageType = typeof(MID0030_JobIdRequest_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 30,
				Revision = 2,
				MessageType = typeof(MID0030_JobIdRequest_Rev2)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 31,
				Revision = 1,
				MessageType = typeof(MID0031_JobIdReply_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 31,
				Revision = 2,
				MessageType = typeof(MID0031_JobIdReply_Rev2)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 38,
				Revision = 1,
				MessageType = typeof(MID0038_SelectJob_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 40,
				Revision = 5,
				MessageType = typeof(MID0040_ToolDataRequest_Rev5)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 41,
				Revision = 5,
				MessageType = typeof(MID0041_ToolDataReply_Rev5)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 76,
				Revision = 2,
				MessageType = typeof(MID0076_AlarmStatus_Rev2)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 78,
				Revision = 1,
				MessageType = typeof(MID0078_AcknowledgeAlarm_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 80,
				Revision = 1,
				MessageType = typeof(MID0080_ReadTimeRequest_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 81,
				Revision = 1,
				MessageType = typeof(MID0081_ReadTimeReply_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 82,
				Revision = 1,
				MessageType = typeof(MID0082_SetTime_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 150,
				Revision = 1,
				MessageType = typeof(MID0150_IdentifierDownloadRequest_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 221,
				Revision = 1,
				MessageType = typeof(MID0221_DigitalInputFunction_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 224,
				Revision = 1,
				MessageType = typeof(MID0224_SetDigitalInputFunction_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 225,
				Revision = 1,
				MessageType = typeof(MID0225_ResetDigitalInputFunction_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 900,
				Revision = 1,
				MessageType = typeof(MID0900_TraceCurveData_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 901,
				Revision = 1,
				MessageType = typeof(MID0901_TracePlotParameters_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 1201,
				Revision = 1,
				MessageType = typeof(MID1201_OperationResultOverallData_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 1202,
				Revision = 1,
				MessageType = typeof(MID1202_OperationResultObjectData_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 2500,
				Revision = 1,
				MessageType = typeof(MID2500_TighteningProgramDownload_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 2501,
				Revision = 1,
				MessageType = typeof(MID2501_TighteningProgramUpload_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 9999,
				Revision = 1,
				MessageType = typeof(MID9999_KeepAlive_Rev1)
			}
		};

		// Token: 0x0200000B RID: 11
		public enum OpenProtocolType
		{
			// Token: 0x0400006D RID: 109
			Generic,
			// Token: 0x0400006E RID: 110
			MicroTorque
		}

		// Token: 0x0200000C RID: 12
		public class OpMessageTableEntry : IComparable<OpMessageFactory.OpMessageTableEntry>
		{
			// Token: 0x06000063 RID: 99 RVA: 0x00008668 File Offset: 0x00006868
			public int CompareTo(OpMessageFactory.OpMessageTableEntry other)
			{
				int result;
				if (other == null)
				{
					result = 1;
				}
				else if (this.MID == other.MID && this.Revision == other.Revision)
				{
					result = 0;
				}
				else if (this.MID > other.MID || (this.MID == other.MID && this.Revision > other.Revision))
				{
					result = 1;
				}
				else
				{
					result = -1;
				}
				return result;
			}

			// Token: 0x06000064 RID: 100 RVA: 0x000086F4 File Offset: 0x000068F4
			public override string ToString()
			{
				return this.MessageType.Name;
			}

			// Token: 0x0400006F RID: 111
			public int MID;

			// Token: 0x04000070 RID: 112
			public int Revision;

			// Token: 0x04000071 RID: 113
			public Type MessageType;
		}
	}
}
