using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using OpenProtocol;
using OpenProtocolTester.Properties;

namespace OpenProtocolTester
{
	// Token: 0x02000002 RID: 2
	public partial class Form1 : Form
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public Form1()
		{
			this.InitializeComponent();
			this.Text = "Open Protocol Tester " + Application.ProductVersion;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020AA File Offset: 0x000002AA
		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			this.m_IsClosing = true;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020B4 File Offset: 0x000002B4
		private void ListenerThread(object arg)
		{
			Form1 form = arg as Form1;
			while (this.m_NetworkWrapper != null)
			{
				try
				{
					byte[] array = this.m_NetworkWrapper.ReadMessage();
					OpMessage opMessage = OpMessageFactory.DecodeMessage(array, typeof(OpMessage));
					if (opMessage != null)
					{
						int num = opMessage.Header.Length - array.Length;
						if (num > 0)
						{
							byte[] array2 = this.m_NetworkWrapper.ReadBinary(num);
							Array.Resize<byte>(ref array, array.Length + array2.Length);
							Array.Copy(array2, 0, array, array.Length - array2.Length, array2.Length);
						}
					}
					this.m_Log.LogReceive(array);
				}
				catch (IOException)
				{
					this.Disconnect();
					break;
				}
				if (!form.m_IsClosing)
				{
					continue;
				}
				return;
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000021B0 File Offset: 0x000003B0
		private void OnKeepAlive(NetworkWrapper networkWrapper)
		{
			if (networkWrapper != null && networkWrapper.IsConnected())
			{
				byte[] array = OpMessageFactory.EncodeMessage(new OpMessage(9999, 1));
				this.m_Log.LogSend(array);
				try
				{
					networkWrapper.Write(array);
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002214 File Offset: 0x00000414
		private void Disconnect()
		{
			if (this.m_NetworkWrapper != null)
			{
				string text = OPParser.BuildMID0003_ApplicationStop(1);
				try
				{
					this.m_NetworkWrapper.Write(text);
					if (this.m_Log != null && !this.m_Log.IsDisposed)
					{
						this.m_Log.LogSend(text);
					}
				}
				catch (IOException)
				{
				}
				finally
				{
					this.m_NetworkWrapper.Close();
				}
			}
			this.m_NetworkWrapper = null;
			if (this.btn_Connect.InvokeRequired)
			{
				this.btn_Connect.BeginInvoke(new Action(this.Disconnect));
			}
			else
			{
				this.btn_Connect.Enabled = true;
				this.btn_Disconnect.Enabled = false;
				this.listViewSubscriptions.Items.Clear();
				this.Text = "Open Protocol Tester " + Application.ProductVersion;
				this.gbPset.Enabled = false;
				this.gbBseq.Enabled = false;
				this.gbDigIO.Enabled = false;
				this.gbMisc.Enabled = false;
				this.gbTool.Enabled = false;
				this.gbSubscriptions.Enabled = false;
				this.gbCustom.Enabled = false;
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000237C File Offset: 0x0000057C
		private void btn_Connect_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.m_NetworkWrapper == null || !this.m_NetworkWrapper.IsConnected())
				{
					int port;
					if (!int.TryParse(this.txtPort.Text, out port))
					{
						MessageBox.Show("Port must be a number.");
					}
					else
					{
						this.m_NetworkWrapper = new NetworkWrapper();
						this.m_NetworkWrapper.Connect(this.txtIPAddress.Text, port, 2000);
						this.m_ListenerThread = new Thread(new ParameterizedThreadStart(this.ListenerThread));
						this.m_ListenerThread.Start(this);
						this.Text = "Connected to " + this.txtIPAddress.Text + ":" + this.txtPort.Text;
						this.btn_Connect.Enabled = false;
						this.btn_Disconnect.Enabled = true;
						string message = OPParser.BuildMID0001_ApplicationStart(6);
						this.SendMessage(message);
						if (this.m_KeepAliveTimer == null)
						{
							this.m_KeepAliveTimer = new System.Windows.Forms.Timer();
							this.m_KeepAliveTimer.Interval = 7000;
							this.m_KeepAliveTimer.Tick += this.M_KeepAliveTimer_Tick;
							this.m_KeepAliveTimer.Start();
						}
						NetworkWrapper networkWrapper = this.m_NetworkWrapper;
						this.gbPset.Enabled = true;
						this.gbBseq.Enabled = true;
						this.gbDigIO.Enabled = true;
						this.gbMisc.Enabled = true;
						this.gbTool.Enabled = true;
						this.gbSubscriptions.Enabled = true;
						this.gbCustom.Enabled = true;
						Settings.Default.TargetIp = this.txtIPAddress.Text;
						Settings.Default.Save();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002580 File Offset: 0x00000780
		private void M_KeepAliveTimer_Tick(object sender, EventArgs e)
		{
			this.OnKeepAlive(this.m_NetworkWrapper);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002590 File Offset: 0x00000790
		private void btn_Disconnect_Click(object sender, EventArgs e)
		{
			this.Disconnect();
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000259C File Offset: 0x0000079C
		private void btnPSETSelect_Click(object sender, EventArgs e)
		{
			int psetNumber = (int)this.numSelPset.Value;
			byte[] message = OPParser.BuildMID0018_SelectPSET(1, psetNumber);
			this.SendMessage(message);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000025CC File Offset: 0x000007CC
		private void btnDigIOSetInput_Click(object sender, EventArgs e)
		{
			int id = ((Form1.InputFuncItem)this.cbSetInputFunc.SelectedItem).Id;
			string message = OPParser.BuildMID0224_SetDigitalInput(1, id);
			this.SendMessage(message);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002600 File Offset: 0x00000800
		private void btnSubscribe_Click(object sender, EventArgs e)
		{
			int num;
			int subscriptionRevision;
			int arg;
			if (!int.TryParse(this.txtSubscribeMID.Text, out num))
			{
				MessageBox.Show("MID number must be a number.");
				this.txtSubscribeMID.Focus();
			}
			else if (!int.TryParse(this.txtSubscribeRevision.Text, out subscriptionRevision))
			{
				MessageBox.Show("Revision must be a number.");
				this.txtSubscribeRevision.Focus();
			}
			else if (!int.TryParse(this.txtSubscribeExtraParam1.Text, out arg))
			{
				MessageBox.Show("Extra parameter must be a number.");
				this.txtSubscribeExtraParam1.Focus();
			}
			else
			{
				string text = OPParser.BuildMID0008_ApplicationSubscribe(1, (OPT_MID)num, subscriptionRevision, arg);
				if (text.Length == 0)
				{
					MessageBox.Show("Subscription for MID " + num + " is not supported at this time.");
					this.txtSubscribeMID.Focus();
				}
				else
				{
					this.SendMessage(text);
					ListViewItem value = new ListViewItem(num.ToString());
					this.listViewSubscriptions.Items.Add(value);
				}
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000271C File Offset: 0x0000091C
		private void btnUnsubscribe_Click(object sender, EventArgs e)
		{
			int num;
			int arg;
			if (!int.TryParse(this.txtUnsubscribeMID.Text, out num))
			{
				MessageBox.Show("MID number must be a number.");
				this.txtUnsubscribeMID.Focus();
			}
			else if (!int.TryParse(this.txtUnsubscribeExtraParam1.Text, out arg))
			{
				MessageBox.Show("Extra parameter must be a number.");
				this.txtUnsubscribeExtraParam1.Focus();
			}
			else
			{
				string text = OPParser.BuildMID0009_ApplicationUnsubscribe(1, (OPT_MID)num, arg);
				if (text.Length == 0)
				{
					MessageBox.Show("Subscription for MID " + num + " is not supported at this time.");
					this.txtSubscribeMID.Focus();
				}
				else
				{
					this.SendMessage(text);
					foreach (object obj in this.listViewSubscriptions.Items)
					{
						ListViewItem listViewItem = (ListViewItem)obj;
						if (listViewItem.Text == num.ToString())
						{
							this.listViewSubscriptions.Items.Remove(listViewItem);
						}
					}
				}
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002874 File Offset: 0x00000A74
		private void btnPSETDownload_Click(object sender, EventArgs e)
		{
			int psetnum = (int)this.numDownloadPset.Value;
			string message = OPParser.BuildMID0006_ApplicationDataRequest(1, 2501, 1, psetnum);
			this.SendMessage(message);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000028AC File Offset: 0x00000AAC
		private void btn_DownloadPSETList_Click(object sender, EventArgs e)
		{
			string message = OPParser.BuildMID0010_DownloadPSETList(1);
			this.SendMessage(message);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000028CC File Offset: 0x00000ACC
		private void btnDownLoadJobList_Click(object sender, EventArgs e)
		{
			string message = OPParser.BuildMID0030_DownloadJobList(2);
			this.SendMessage(message);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000028EC File Offset: 0x00000AEC
		private void btnJobSelect_Click(object sender, EventArgs e)
		{
			int jobNumber;
			if (!int.TryParse(this.txtJobSelect.Text, out jobNumber))
			{
				MessageBox.Show("Job number must be a number.");
				this.txtJobSelect.Focus();
			}
			else
			{
				string message = OPParser.BuildMID0038_SelectJob(2, jobNumber);
				this.SendMessage(message);
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000293C File Offset: 0x00000B3C
		private void btnDLToolInfo_Click(object sender, EventArgs e)
		{
			string message = OPParser.BuildMID0040_ToolDataRequest(5);
			this.SendMessage(message);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000295C File Offset: 0x00000B5C
		private void btnACKLastEvent_Click(object sender, EventArgs e)
		{
			string message = OPParser.BuildMID0078_AchnowledgeAlarmOnController(1);
			this.SendMessage(message);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000297C File Offset: 0x00000B7C
		private void btnGetTime_Click(object sender, EventArgs e)
		{
			string message = OPParser.BuildMID0080_ReadTimeRequest(1);
			this.SendMessage(message);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000299C File Offset: 0x00000B9C
		private void btnSetTime_Click(object sender, EventArgs e)
		{
			if (this.txtSetTime.Text.Length != 19)
			{
				MessageBox.Show("Time must be in the format YYYY-MM-DD:HH:MM:SS");
				this.txtSetTime.Focus();
			}
			else
			{
				string message = OPParser.BuildMID0082_SetTime(1, this.txtSetTime.Text);
				this.SendMessage(message);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000029F8 File Offset: 0x00000BF8
		private void btnDigIOResetInput_Click(object sender, EventArgs e)
		{
			int id = ((Form1.InputFuncItem)this.cbResetInputFunc.SelectedItem).Id;
			string message = OPParser.BuildMID0225_ResetDigitalInput(1, id);
			this.SendMessage(message);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002A2C File Offset: 0x00000C2C
		private void cbSubscribeMID_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (this.cbSubscribeMID.SelectedIndex)
			{
			case 0:
				this.txtSubscribeMID.Text = "15";
				this.txtSubscribeRevision.Text = "1";
				break;
			case 1:
				this.txtSubscribeMID.Text = "35";
				this.txtSubscribeRevision.Text = "1";
				break;
			case 2:
				this.txtSubscribeMID.Text = "71";
				this.txtSubscribeRevision.Text = "1";
				break;
			case 3:
				this.txtSubscribeMID.Text = "217";
				this.txtSubscribeRevision.Text = "1";
				break;
			case 4:
				this.txtSubscribeMID.Text = "221";
				this.txtSubscribeRevision.Text = "1";
				break;
			case 5:
				this.txtSubscribeMID.Text = "900";
				this.txtSubscribeRevision.Text = "1";
				break;
			case 6:
				this.txtSubscribeMID.Text = "1201";
				this.txtSubscribeRevision.Text = "1";
				break;
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002B74 File Offset: 0x00000D74
		private void cbUnsubscribeMID_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (this.cbUnsubscribeMID.SelectedIndex)
			{
			case 0:
				this.txtUnsubscribeMID.Text = "15";
				break;
			case 1:
				this.txtUnsubscribeMID.Text = "35";
				break;
			case 2:
				this.txtUnsubscribeMID.Text = "71";
				break;
			case 3:
				this.txtUnsubscribeMID.Text = "217";
				break;
			case 4:
				this.txtUnsubscribeMID.Text = "221";
				break;
			case 5:
				this.txtUnsubscribeMID.Text = "900";
				break;
			case 6:
				this.txtUnsubscribeMID.Text = "1201";
				break;
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002C3C File Offset: 0x00000E3C
		private void Form1_Load(object sender, EventArgs e)
		{
			this.txtIPAddress.Text = Settings.Default.TargetIp;
			foreach (OpMessageFactory.OpMessageTableEntry item in MicroTorque.MessageTable)
			{
				this.cbMessageTypes.Items.Add(item);
			}
			foreach (object obj in Enum.GetValues(typeof(MicroTorque.InputFunctions)))
			{
				MicroTorque.InputFunctions inputFunctions = (MicroTorque.InputFunctions)obj;
				this.cbSetInputFunc.Items.Add(new Form1.InputFuncItem
				{
					Id = (int)inputFunctions,
					Name = inputFunctions.ToString()
				});
				this.cbResetInputFunc.Items.Add(new Form1.InputFuncItem
				{
					Id = (int)inputFunctions,
					Name = inputFunctions.ToString()
				});
			}
			this.cbSetInputFunc.SelectedIndex = 0;
			this.cbResetInputFunc.SelectedIndex = 0;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002D80 File Offset: 0x00000F80
		private void btnBuildMessage_Click(object sender, EventArgs e)
		{
			OpMessageFactory.OpMessageTableEntry opMessageTableEntry = this.cbMessageTypes.SelectedItem as OpMessageFactory.OpMessageTableEntry;
			if (opMessageTableEntry != null)
			{
				OpMessage editMessage = (OpMessage)Activator.CreateInstance(opMessageTableEntry.MessageType);
				CreateMessageForm createMessageForm = new CreateMessageForm
				{
					EditMessage = editMessage
				};
				if (createMessageForm.ShowDialog() == DialogResult.OK)
				{
					try
					{
						this.SendMessage(OpMessageFactory.EncodeMessage(createMessageForm.EditMessage));
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message, "Exception");
					}
				}
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002E20 File Offset: 0x00001020
		private void SendMessage(byte[] message)
		{
			if (this.m_Log == null || this.m_Log.IsDisposed)
			{
				this.m_Log = new FormLog();
			}
			this.m_Log.Show();
			try
			{
				this.m_NetworkWrapper.Write(message);
				this.m_Log.LogSend(message);
			}
			catch (Exception)
			{
				this.Disconnect();
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002EA0 File Offset: 0x000010A0
		private void SendMessage(string message)
		{
			if (this.m_Log == null || this.m_Log.IsDisposed)
			{
				this.m_Log = new FormLog();
			}
			if (!this.m_Log.Visible)
			{
				this.m_Log.Show();
			}
			try
			{
				this.m_NetworkWrapper.Write(message);
				this.m_Log.LogSend(message);
			}
			catch (Exception)
			{
				this.Disconnect();
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002F30 File Offset: 0x00001130
		private void btnSendCustomIdentifier_Click(object sender, EventArgs e)
		{
			string message = OPParser.BuildMID0150_IdentifierDownloadRequest(1, this.txtSendCustomIdentifier.Text);
			this.SendMessage(message);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002F58 File Offset: 0x00001158
		private void btnResetAllIdentifiers_Click(object sender, EventArgs e)
		{
			string message = OPParser.BuildMID0157_ResetAllIdentifiers(1);
			this.SendMessage(message);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002F75 File Offset: 0x00001175
		private void btnPSETUpload_Click(object sender, EventArgs e)
		{
			this.openPSETFileDialog.ShowDialog();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002F84 File Offset: 0x00001184
		private void openPSETFileDialog_FileOk(object sender, CancelEventArgs e)
		{
			try
			{
				FileStream fileStream = File.Open(this.openPSETFileDialog.FileName, FileMode.Open);
				string message = OPParser.BuildMID2500_PSETUpload((int)this.numUploadPset.Value, fileStream);
				this.SendMessage(message);
				fileStream.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002FF0 File Offset: 0x000011F0
		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.m_NetworkWrapper != null && this.m_NetworkWrapper.IsConnected())
			{
				this.Disconnect();
			}
		}

		// Token: 0x04000001 RID: 1
		private NetworkWrapper m_NetworkWrapper = null;

		// Token: 0x04000002 RID: 2
		private FormLog m_Log = new FormLog();

		// Token: 0x04000003 RID: 3
		private Thread m_ListenerThread = null;

		// Token: 0x04000004 RID: 4
		private System.Windows.Forms.Timer m_KeepAliveTimer;

		// Token: 0x04000005 RID: 5
		private bool m_IsClosing = false;

		// Token: 0x02000003 RID: 3
		public class InputFuncItem
		{
			// Token: 0x17000001 RID: 1
			// (get) Token: 0x06000023 RID: 35 RVA: 0x00005308 File Offset: 0x00003508
			// (set) Token: 0x06000024 RID: 36 RVA: 0x0000531F File Offset: 0x0000351F
			public int Id { get; set; }

			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000025 RID: 37 RVA: 0x00005328 File Offset: 0x00003528
			// (set) Token: 0x06000026 RID: 38 RVA: 0x0000533F File Offset: 0x0000353F
			public string Name { get; set; }

			// Token: 0x06000027 RID: 39 RVA: 0x00005348 File Offset: 0x00003548
			public override string ToString()
			{
				return string.Format("{0} ({1})", this.Name, this.Id);
			}
		}
	}
}
