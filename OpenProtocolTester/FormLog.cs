using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using OpenProtocol;

namespace OpenProtocolTester
{
	// Token: 0x02000004 RID: 4
	public partial class FormLog : Form
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00005380 File Offset: 0x00003580
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00005397 File Offset: 0x00003597
		public int NextSequenceNo { get; set; }

		// Token: 0x0600002B RID: 43 RVA: 0x000053A0 File Offset: 0x000035A0
		public FormLog()
		{
			this.InitializeComponent();
			this.NextSequenceNo = 1;
			this.EnableDoubleBuffer(this.pgDetails);
			this.EnableDoubleBuffer(this.listViewLog);
			this.EnableDoubleBuffer(this.rtHexView);
			this.EnableDoubleBuffer(this.txtLog);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00005400 File Offset: 0x00003600
		private void EnableDoubleBuffer(Control control)
		{
			Type type = control.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			if (property != null)
			{
				property.SetValue(control, true, null);
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00005442 File Offset: 0x00003642
		private void btnClear_Click(object sender, EventArgs e)
		{
			this.listViewLog.Items.Clear();
			this.txtLog.Clear();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00005464 File Offset: 0x00003664
		public void LogSend(string text)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			byte[] array = new byte[bytes.Length + 1];
			Array.Copy(bytes, array, bytes.Length);
			array[bytes.Length] = 0;
			this.LogEntry("Send", array);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000054A8 File Offset: 0x000036A8
		private void LogEntry(string direction, byte[] messageData)
		{
			if (this.listViewLog.InvokeRequired)
			{
				this.listViewLog.Invoke(new Action<string, byte[]>(this.LogEntry), new object[]
				{
					direction,
					messageData
				});
			}
			else
			{
				int nextSequenceNo = this.NextSequenceNo;
				ListViewItem listViewItem = new ListViewItem(nextSequenceNo.ToString());
				try
				{
					OpMessage opMessage = OpMessageFactory.DecodeMessage(messageData, typeof(OpMessage));
					if (opMessage.Header.MID == 9999 && !this.chkLogKeepAlive.Checked)
					{
						return;
					}
					listViewItem.Tag = opMessage;
					try
					{
						OpMessageFactory.OpMessageTableEntry messageTableEntry = OpMessageFactory.GetMessageTableEntry(OpMessageFactory.OpenProtocolType.MicroTorque, opMessage.Header.MID, opMessage.Header.Revision);
						if (messageTableEntry != null)
						{
							int num;
							opMessage = OpMessageFactory.DecodeMessage(messageData, messageTableEntry.MessageType, out num);
							if (opMessage.Header.Length != num)
							{
								listViewItem.BackColor = Color.Orange;
								this.txtLog.AppendText(string.Format("[Warning] Seq {0}: Parsed byte count doesn't match length specified in header.\n", nextSequenceNo));
							}
							if (messageData.Length == num + 1 && messageData[num] == 0)
							{
								num++;
							}
							if (num < messageData.Length)
							{
								listViewItem.BackColor = Color.Orange;
								this.txtLog.AppendText(string.Format("[Warning] Seq {0}: Message contains {1} trailing byte(s).\n", nextSequenceNo, messageData.Length - num));
							}
							listViewItem.Tag = opMessage;
						}
						else
						{
							listViewItem.BackColor = Color.LightGray;
							this.txtLog.AppendText(string.Format("[Warning] Seq {0}: Unknown MID or revision.\n", nextSequenceNo));
						}
					}
					catch (Exception ex)
					{
						this.txtLog.AppendText(string.Format("[Error] Seq {0}: {1}\n", nextSequenceNo, ex.Message));
						listViewItem.BackColor = Color.Orange;
					}
					finally
					{
						this.NextSequenceNo++;
						listViewItem.SubItems.AddRange(new string[]
						{
							DateTime.Now.ToString("H:mm:ss.fff"),
							direction,
							opMessage.Header.Length.ToString(),
							opMessage.Header.MID.ToString(),
							opMessage.Header.Revision.ToString(),
							opMessage.ToString()
						});
					}
				}
				catch (Exception ex)
				{
					this.txtLog.AppendText(string.Format("[Error] Seq {0}: {1}.\n", nextSequenceNo, ex.Message));
					this.NextSequenceNo++;
					listViewItem.SubItems.AddRange(new string[]
					{
						DateTime.Now.ToString("H:mm:ss.fff"),
						direction,
						"ERROR",
						"ERROR",
						"ERROR",
						"-"
					});
					listViewItem.BackColor = Color.Red;
					listViewItem.Tag = null;
				}
				this.listViewLog.Items.Add(listViewItem);
				listViewItem.EnsureVisible();
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00005854 File Offset: 0x00003A54
		public void LogSend(byte[] messageData)
		{
			this.LogEntry("Send", messageData);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00005864 File Offset: 0x00003A64
		public void LogReceive(byte[] messageData)
		{
			this.LogEntry("Receive", messageData);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00005874 File Offset: 0x00003A74
		private void listViewLog_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.listViewLog.SelectedItems.Count == 0)
			{
				this.pgDetails.SelectedObject = null;
				this.btnSaveMessage.Enabled = false;
			}
			else
			{
				this.pgDetails.SelectedObject = this.listViewLog.SelectedItems[0].Tag;
				this.btnSaveMessage.Enabled = true;
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000058E8 File Offset: 0x00003AE8
		private void btnTest_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000058EC File Offset: 0x00003AEC
		private void pgDetails_SelectedGridItemChanged(object sender, SelectedGridItemChangedEventArgs e)
		{
			OpMessage opMessage = this.pgDetails.SelectedObject as OpMessage;
			this.rtHexView.SelectAll();
			this.rtHexView.SelectionBackColor = this.rtHexView.BackColor;
			if (opMessage != null && e.NewSelection != null && e.NewSelection.PropertyDescriptor != null)
			{
				string description = e.NewSelection.PropertyDescriptor.Description;
				if (description.Contains("Bytes:"))
				{
					Color selectionBackColor = description.Contains("Exception") ? Color.LightGray : Color.LightGreen;
					Match match = Regex.Match(description, "Bytes: \\d+ \\((\\d+) - (\\d+)\\)");
					if (match.Groups.Count == 3)
					{
						int num = int.Parse(match.Groups[1].Value);
						int num2 = int.Parse(match.Groups[2].Value);
						int num3 = num / 16;
						int num4 = num2 / 16;
						for (int i = num3; i <= num4; i++)
						{
							int firstCharIndexFromLine = this.rtHexView.GetFirstCharIndexFromLine(i);
							int num5 = 6;
							int num6 = 47;
							int num7 = i * 16;
							int num8 = num7 + 15;
							if (num > num7)
							{
								num5 += (num - num7) * 3;
								num6 -= (num - num7) * 3;
							}
							if (num2 < num8)
							{
								num6 -= (num8 - num2) * 3;
							}
							this.rtHexView.Select(firstCharIndexFromLine + num5, num6);
							this.rtHexView.SelectionBackColor = selectionBackColor;
							num5 = (num5 - 6) / 3 + 48 + 7;
							num6 = (num6 + 1) / 3;
							this.rtHexView.Select(firstCharIndexFromLine + num5, num6);
							this.rtHexView.SelectionBackColor = selectionBackColor;
						}
						int lineFromCharIndex = this.rtHexView.GetLineFromCharIndex(this.rtHexView.GetCharIndexFromPosition(new Point(0, 0)));
						int lineFromCharIndex2 = this.rtHexView.GetLineFromCharIndex(this.rtHexView.GetCharIndexFromPosition(new Point(0, this.rtHexView.Size.Height)));
						if (num3 < lineFromCharIndex || num4 >= lineFromCharIndex2)
						{
							this.rtHexView.SelectionStart = this.rtHexView.GetFirstCharIndexFromLine(num3);
							this.rtHexView.ScrollToCaret();
						}
					}
				}
			}
			this.rtHexView.DeselectAll();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00005B7C File Offset: 0x00003D7C
		private void pgDetails_SelectedObjectsChanged(object sender, EventArgs e)
		{
			OpMessage opMessage = this.pgDetails.SelectedObject as OpMessage;
			if (opMessage != null && opMessage.DataBuffer != null)
			{
				byte[] dataBuffer = opMessage.DataBuffer;
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < dataBuffer.Length; i += 16)
				{
					int num = Math.Min(16, dataBuffer.Length - i);
					stringBuilder.AppendFormat("{0:X4} ", i);
					for (int j = 0; j < num; j++)
					{
						stringBuilder.AppendFormat(" {0:X2}", dataBuffer[i + j]);
					}
					if (num < 16)
					{
						stringBuilder.Append(string.Empty.PadLeft((16 - num) * 3));
					}
					stringBuilder.Append("  ");
					for (int j = 0; j < num; j++)
					{
						byte b = dataBuffer[i + j];
						stringBuilder.Append((char)((b >= 32 && b < 127) ? b : 32));
					}
					stringBuilder.AppendLine();
				}
				IntPtr oldEventMask = this.rtHexView.BeginUpdate();
				this.rtHexView.Clear();
				this.rtHexView.Text = stringBuilder.ToString();
				for (int k = 0; k < this.rtHexView.Lines.Length; k++)
				{
					int firstCharIndexFromLine = this.rtHexView.GetFirstCharIndexFromLine(k);
					this.rtHexView.Select(firstCharIndexFromLine, 4);
					this.rtHexView.SelectionColor = Color.Blue;
				}
				this.rtHexView.DeselectAll();
				this.rtHexView.EndUpdate(oldEventMask);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00005D3C File Offset: 0x00003F3C
		private void btnSaveMessage_Click(object sender, EventArgs e)
		{
			if (this.listViewLog.SelectedItems[0].Tag is OpMessage)
			{
				this.saveFileDialog.ShowDialog();
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00005D80 File Offset: 0x00003F80
		private void saveFileDialog_FileOk(object sender, CancelEventArgs e)
		{
			try
			{
				OpMessage opMessage = (OpMessage)this.listViewLog.SelectedItems[0].Tag;
				byte[] dataBuffer = opMessage.DataBuffer;
				FileStream fileStream = File.Open(this.saveFileDialog.FileName, FileMode.Create);
				fileStream.Write(dataBuffer, 20, dataBuffer.Length - 21);
				fileStream.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00005E00 File Offset: 0x00004000
		private void FormLog_FormClosing(object sender, FormClosingEventArgs e)
		{
		}
	}
}
