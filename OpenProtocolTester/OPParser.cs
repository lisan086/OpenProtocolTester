using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using OpenProtocol;

namespace OpenProtocolTester
{
	// Token: 0x02000051 RID: 81
	internal static class OPParser
	{
		// Token: 0x06000247 RID: 583 RVA: 0x0000ADE8 File Offset: 0x00008FE8
		public static bool ParseOPMessage(string str, out int length, out int mid, out int revision, out string unused, out string data)
		{
			length = (mid = (revision = 0));
			string text;
			data = (text = "");
			unused = text;
			bool result;
			if (str.Length < 20)
			{
				result = false;
			}
			else if (!int.TryParse(str.Substring(0, 4), out length))
			{
				result = false;
			}
			else if (!int.TryParse(str.Substring(4, 4), out mid))
			{
				result = false;
			}
			else if (!int.TryParse(str.Substring(8, 3), out revision))
			{
				result = false;
			}
			else
			{
				unused = str.Substring(11, 8);
				data = str.Substring(20);
				result = true;
			}
			return result;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000AE84 File Offset: 0x00009084
		public static bool ParseMID900_TraceCurveData(string message, OPT_Mid900TraceDataMessage parsedMessage, out int numSamples)
		{
			numSamples = 0;
			bool result;
			if (!uint.TryParse(message.Substring(0, 10), out parsedMessage.m_Identifier))
			{
				result = false;
			}
			else
			{
				parsedMessage.m_TimeStamp = message.Substring(10, 19);
				int num;
				if (message.Substring(29, 3) != "001")
				{
					result = false;
				}
				else if (!int.TryParse(message.Substring(32, 5), out num))
				{
					result = false;
				}
				else if (num != 2214)
				{
					result = false;
				}
				else if (!int.TryParse(message.Substring(37, 3), out num))
				{
					result = false;
				}
				else if (num != 12)
				{
					result = false;
				}
				else
				{
					string text = message.Substring(49, 12);
					parsedMessage.m_Coefficient = 1f;
					if (!int.TryParse(message.Substring(61, 2), out num))
					{
						result = false;
					}
					else
					{
						parsedMessage.m_Type = (OPT_TraceType)num;
						if (!int.TryParse(message.Substring(65, 3), out num))
						{
							result = false;
						}
						else
						{
							parsedMessage.m_Unit = (OPT_Unit)num;
							if (!int.TryParse(message.Substring(74, 5), out numSamples))
							{
								result = false;
							}
							else
							{
								parsedMessage.m_Samples = null;
								result = true;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000AFB4 File Offset: 0x000091B4
		public static void BuildOPHeader(StringBuilder strBuilder, int length, int mid, int revision)
		{
			strBuilder.Append(length.ToString().PadLeft(4, '0'));
			strBuilder.Append(mid.ToString().PadLeft(4, '0'));
			strBuilder.Append(revision.ToString().PadLeft(3, '0'));
			strBuilder.Append("000000000");
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000B010 File Offset: 0x00009210
		public static string BuildMID0001_ApplicationStart(int revision)
		{
			StringBuilder stringBuilder = new StringBuilder(20);
			OPParser.BuildOPHeader(stringBuilder, 20, 1, revision);
			Debug.Assert(stringBuilder.ToString().Length == 20);
			return stringBuilder.ToString();
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000B050 File Offset: 0x00009250
		public static string BuildMID0003_ApplicationStop(int revision)
		{
			StringBuilder stringBuilder = new StringBuilder(20);
			OPParser.BuildOPHeader(stringBuilder, 20, 3, revision);
			Debug.Assert(stringBuilder.ToString().Length == 20);
			return stringBuilder.ToString();
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000B090 File Offset: 0x00009290
		public static string BuildMID0006_ApplicationDataRequest(int revision, int requestedMid, int requestedRevision, int PSETnum)
		{
			StringBuilder stringBuilder = new StringBuilder(20);
			OPParser.BuildOPHeader(stringBuilder, 36, 6, revision);
			stringBuilder.Append(requestedMid.ToString().PadLeft(4, '0'));
			stringBuilder.Append(requestedRevision.ToString().PadLeft(3, '0'));
			stringBuilder.Append("07");
			stringBuilder.Append(PSETnum.ToString().PadLeft(4, '0'));
			stringBuilder.Append("301");
			Debug.Assert(stringBuilder.ToString().Length == 36);
			return stringBuilder.ToString();
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000B12C File Offset: 0x0000932C
		public static string BuildMID0008_ApplicationSubscribe(int revision, OPT_MID subscriptionMid, int subscriptionRevision, int arg1)
		{
			if (subscriptionMid <= OPT_MID.Alarm)
			{
				if (subscriptionMid == OPT_MID.PSETSelected || subscriptionMid == OPT_MID.JobInformation || subscriptionMid == OPT_MID.Alarm)
				{
					StringBuilder stringBuilder = new StringBuilder(29);
					OPParser.BuildOPHeader(stringBuilder, 29, 8, revision);
					StringBuilder stringBuilder2 = stringBuilder;
					int num = (int)subscriptionMid;
					stringBuilder2.Append(num.ToString().PadLeft(4, '0'));
					stringBuilder.Append(subscriptionRevision.ToString().PadLeft(3, '0'));
					stringBuilder.Append("00");
					Debug.Assert(stringBuilder.ToString().Length == 29);
					return stringBuilder.ToString();
				}
			}
			else if (subscriptionMid <= OPT_MID.DigitalInData)
			{
				if (subscriptionMid == OPT_MID.RelayFunction || subscriptionMid == OPT_MID.DigitalInData)
				{
					StringBuilder stringBuilder = new StringBuilder(32);
					OPParser.BuildOPHeader(stringBuilder, 32, 8, revision);
					StringBuilder stringBuilder3 = stringBuilder;
					int num = (int)subscriptionMid;
					stringBuilder3.Append(num.ToString().PadLeft(4, '0'));
					stringBuilder.Append(subscriptionRevision.ToString().PadLeft(3, '0'));
					stringBuilder.Append(3.ToString().PadLeft(2, '0'));
					stringBuilder.Append(arg1.ToString().PadLeft(3, '0'));
					Debug.Assert(stringBuilder.ToString().Length == 32);
					return stringBuilder.ToString();
				}
			}
			else
			{
				if (subscriptionMid == OPT_MID.TraceCurveData)
				{
					StringBuilder stringBuilder = new StringBuilder(60);
					OPParser.BuildOPHeader(stringBuilder, 60, 8, revision);
					StringBuilder stringBuilder4 = stringBuilder;
					int num = (int)subscriptionMid;
					stringBuilder4.Append(num.ToString().PadLeft(4, '0'));
					stringBuilder.Append(subscriptionRevision.ToString().PadLeft(3, '0'));
					stringBuilder.Append(31.ToString().PadLeft(2, '0'));
					stringBuilder.Append('0');
					stringBuilder.Append("0000000000000000000");
					stringBuilder.Append("0000000000");
					stringBuilder.Append("0");
					Debug.Assert(stringBuilder.ToString().Length == 60);
					return stringBuilder.ToString();
				}
				if (subscriptionMid == OPT_MID.OperationResultOverallData)
				{
					StringBuilder stringBuilder = new StringBuilder(60);
					OPParser.BuildOPHeader(stringBuilder, 60, 8, revision);
					StringBuilder stringBuilder5 = stringBuilder;
					int num = (int)subscriptionMid;
					stringBuilder5.Append(num.ToString().PadLeft(4, '0'));
					stringBuilder.Append(subscriptionRevision.ToString().PadLeft(3, '0'));
					stringBuilder.Append(31.ToString().PadLeft(2, '0'));
					stringBuilder.Append('1');
					stringBuilder.Append("0000000000000000000");
					stringBuilder.Append("0000000000");
					stringBuilder.Append("0");
					Debug.Assert(stringBuilder.ToString().Length == 60);
					return stringBuilder.ToString();
				}
			}
			return "";
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000B3EC File Offset: 0x000095EC
		public static string BuildMID0009_ApplicationUnsubscribe(int revision, OPT_MID unsubscriptionMid, int arg1)
		{
			string result;
			if (unsubscriptionMid != OPT_MID.DigitalInData)
			{
				StringBuilder stringBuilder = new StringBuilder(29);
				OPParser.BuildOPHeader(stringBuilder, 29, 9, revision);
				StringBuilder stringBuilder2 = stringBuilder;
				int num = (int)unsubscriptionMid;
				stringBuilder2.Append(num.ToString().PadLeft(4, '0'));
				stringBuilder.Append("001");
				stringBuilder.Append("00");
				Debug.Assert(stringBuilder.ToString().Length == 29);
				result = stringBuilder.ToString();
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(29);
				OPParser.BuildOPHeader(stringBuilder, 29, 9, revision);
				StringBuilder stringBuilder3 = stringBuilder;
				int num = (int)unsubscriptionMid;
				stringBuilder3.Append(num.ToString().PadLeft(4, '0'));
				stringBuilder.Append("001");
				stringBuilder.Append(3.ToString().PadLeft(2, '0'));
				stringBuilder.Append(arg1.ToString().PadLeft(3, '0'));
				Debug.Assert(stringBuilder.ToString().Length == 29);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000B4F4 File Offset: 0x000096F4
		public static string BuildMID0010_DownloadPSETList(int revision)
		{
			StringBuilder stringBuilder = new StringBuilder(20);
			OPParser.BuildOPHeader(stringBuilder, 20, 10, revision);
			Debug.Assert(stringBuilder.ToString().Length == 20);
			return stringBuilder.ToString();
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000B538 File Offset: 0x00009738
		public static byte[] BuildMID0018_SelectPSET(int revision, int psetNumber)
		{
			return OpMessageFactory.EncodeMessage(new MID0018_SelectParameterSet_Rev1
			{
				ParameterSetId = psetNumber
			});
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000B560 File Offset: 0x00009760
		public static string BuildMID0030_DownloadJobList(int revision)
		{
			StringBuilder stringBuilder = new StringBuilder(20);
			OPParser.BuildOPHeader(stringBuilder, 20, 30, revision);
			Debug.Assert(stringBuilder.ToString().Length == 20);
			return stringBuilder.ToString();
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000B5A4 File Offset: 0x000097A4
		public static string BuildMID0038_SelectJob(int revision, int jobNumber)
		{
			StringBuilder stringBuilder = new StringBuilder(24);
			OPParser.BuildOPHeader(stringBuilder, 24, 38, revision);
			stringBuilder.Append(jobNumber.ToString().PadLeft(4, '0'));
			Debug.Assert(stringBuilder.ToString().Length == 24);
			return stringBuilder.ToString();
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000B5FC File Offset: 0x000097FC
		public static string BuildMID0040_ToolDataRequest(int revision)
		{
			StringBuilder stringBuilder = new StringBuilder(20);
			OPParser.BuildOPHeader(stringBuilder, 20, 40, revision);
			Debug.Assert(stringBuilder.ToString().Length == 20);
			return stringBuilder.ToString();
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000B640 File Offset: 0x00009840
		public static string BuildMID0078_AchnowledgeAlarmOnController(int revision)
		{
			StringBuilder stringBuilder = new StringBuilder(20);
			OPParser.BuildOPHeader(stringBuilder, 20, 78, revision);
			Debug.Assert(stringBuilder.ToString().Length == 20);
			return stringBuilder.ToString();
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000B684 File Offset: 0x00009884
		public static string BuildMID0080_ReadTimeRequest(int revision)
		{
			StringBuilder stringBuilder = new StringBuilder(20);
			OPParser.BuildOPHeader(stringBuilder, 20, 80, revision);
			Debug.Assert(stringBuilder.ToString().Length == 20);
			return stringBuilder.ToString();
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000B6C8 File Offset: 0x000098C8
		public static string BuildMID0082_SetTime(int revision, string time)
		{
			StringBuilder stringBuilder = new StringBuilder(39);
			OPParser.BuildOPHeader(stringBuilder, 39, 82, revision);
			stringBuilder.Append(time);
			Debug.Assert(stringBuilder.ToString().Length == 39);
			return stringBuilder.ToString();
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000B714 File Offset: 0x00009914
		public static string BuildMID0150_IdentifierDownloadRequest(int revision, string identifier)
		{
			int num = 20 + identifier.Length;
			StringBuilder stringBuilder = new StringBuilder(num);
			OPParser.BuildOPHeader(stringBuilder, num, 150, revision);
			stringBuilder.Append(identifier);
			Debug.Assert(stringBuilder.ToString().Length == num);
			return stringBuilder.ToString();
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000B768 File Offset: 0x00009968
		public static string BuildMID0157_ResetAllIdentifiers(int revision)
		{
			int num = 20;
			StringBuilder stringBuilder = new StringBuilder(num);
			OPParser.BuildOPHeader(stringBuilder, num, 157, revision);
			Debug.Assert(stringBuilder.ToString().Length == num);
			return stringBuilder.ToString();
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000B7AC File Offset: 0x000099AC
		public static string BuildMID0224_SetDigitalInput(int revision, int inputFunction)
		{
			StringBuilder stringBuilder = new StringBuilder(23);
			OPParser.BuildOPHeader(stringBuilder, 23, 224, revision);
			stringBuilder.Append(inputFunction.ToString().PadLeft(3, '0'));
			Debug.Assert(stringBuilder.ToString().Length == 23);
			return stringBuilder.ToString();
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000B808 File Offset: 0x00009A08
		public static string BuildMID0225_ResetDigitalInput(int revision, int inputFunction)
		{
			StringBuilder stringBuilder = new StringBuilder(23);
			OPParser.BuildOPHeader(stringBuilder, 23, 225, revision);
			stringBuilder.Append(inputFunction.ToString().PadLeft(3, '0'));
			Debug.Assert(stringBuilder.ToString().Length == 23);
			return stringBuilder.ToString();
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000B864 File Offset: 0x00009A64
		public static string BuildMID2500_PSETUpload(int revision, FileStream fileStream)
		{
			int num = 20 + (int)fileStream.Length;
			byte[] array = new byte[fileStream.Length];
			StringBuilder stringBuilder = new StringBuilder(num);
			OPParser.BuildOPHeader(stringBuilder, num, 2500, revision);
			fileStream.Read(array, 0, (int)fileStream.Length);
			stringBuilder.Append(Encoding.UTF8.GetString(array, 0, array.Length));
			Debug.Assert(stringBuilder.ToString().Length == num);
			return stringBuilder.ToString();
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000B8E4 File Offset: 0x00009AE4
		public static string BuildMID9999_KeepAlive(int revision)
		{
			StringBuilder stringBuilder = new StringBuilder(20);
			OPParser.BuildOPHeader(stringBuilder, 20, 9999, revision);
			Debug.Assert(stringBuilder.ToString().Length == 20);
			return stringBuilder.ToString();
		}
	}
}
