namespace OpenProtocolTester
{
	// Token: 0x02000002 RID: 2
	public partial class Form1 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00003028 File Offset: 0x00001228
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003060 File Offset: 0x00001260
		private void InitializeComponent()
		{
			this.btn_Connect = new global::System.Windows.Forms.Button();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtPort = new global::System.Windows.Forms.TextBox();
			this.txtIPAddress = new global::System.Windows.Forms.TextBox();
			this.btn_Disconnect = new global::System.Windows.Forms.Button();
			this.btnPSETSelect = new global::System.Windows.Forms.Button();
			this.gbPset = new global::System.Windows.Forms.GroupBox();
			this.numDownloadPset = new global::System.Windows.Forms.NumericUpDown();
			this.numUploadPset = new global::System.Windows.Forms.NumericUpDown();
			this.numSelPset = new global::System.Windows.Forms.NumericUpDown();
			this.btnDownloadPSETList = new global::System.Windows.Forms.Button();
			this.btnPSETDownload = new global::System.Windows.Forms.Button();
			this.btnPSETUpload = new global::System.Windows.Forms.Button();
			this.btnDigIOSetInput = new global::System.Windows.Forms.Button();
			this.gbDigIO = new global::System.Windows.Forms.GroupBox();
			this.cbResetInputFunc = new global::System.Windows.Forms.ComboBox();
			this.cbSetInputFunc = new global::System.Windows.Forms.ComboBox();
			this.btnDigIOResetInput = new global::System.Windows.Forms.Button();
			this.gbSubscriptions = new global::System.Windows.Forms.GroupBox();
			this.cbUnsubscribeMID = new global::System.Windows.Forms.ComboBox();
			this.cbSubscribeMID = new global::System.Windows.Forms.ComboBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtUnsubscribeExtraParam1 = new global::System.Windows.Forms.TextBox();
			this.txtSubscribeExtraParam1 = new global::System.Windows.Forms.TextBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtSubscribeRevision = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.listViewSubscriptions = new global::System.Windows.Forms.ListView();
			this.MIDSubscriptions = new global::System.Windows.Forms.ColumnHeader();
			this.txtUnsubscribeMID = new global::System.Windows.Forms.TextBox();
			this.btnUnsubscribe = new global::System.Windows.Forms.Button();
			this.txtSubscribeMID = new global::System.Windows.Forms.TextBox();
			this.btnSubscribe = new global::System.Windows.Forms.Button();
			this.gbBseq = new global::System.Windows.Forms.GroupBox();
			this.btnDownLoadJobList = new global::System.Windows.Forms.Button();
			this.txtJobSelect = new global::System.Windows.Forms.TextBox();
			this.btnJobSelect = new global::System.Windows.Forms.Button();
			this.gbTool = new global::System.Windows.Forms.GroupBox();
			this.btnDLToolInfo = new global::System.Windows.Forms.Button();
			this.gbMisc = new global::System.Windows.Forms.GroupBox();
			this.btnResetAllIdentifiers = new global::System.Windows.Forms.Button();
			this.txtSendCustomIdentifier = new global::System.Windows.Forms.TextBox();
			this.btnSendCustomIdentifier = new global::System.Windows.Forms.Button();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtSetTime = new global::System.Windows.Forms.TextBox();
			this.btnSetTime = new global::System.Windows.Forms.Button();
			this.btnGetTime = new global::System.Windows.Forms.Button();
			this.btnACKLastEvent = new global::System.Windows.Forms.Button();
			this.gbCustom = new global::System.Windows.Forms.GroupBox();
			this.btnBuildMessage = new global::System.Windows.Forms.Button();
			this.cbMessageTypes = new global::System.Windows.Forms.ComboBox();
			this.openPSETFileDialog = new global::System.Windows.Forms.OpenFileDialog();
			this.groupBox1.SuspendLayout();
			this.gbPset.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numDownloadPset).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.numUploadPset).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.numSelPset).BeginInit();
			this.gbDigIO.SuspendLayout();
			this.gbSubscriptions.SuspendLayout();
			this.gbBseq.SuspendLayout();
			this.gbTool.SuspendLayout();
			this.gbMisc.SuspendLayout();
			this.gbCustom.SuspendLayout();
			base.SuspendLayout();
			this.btn_Connect.Location = new global::System.Drawing.Point(171, 17);
			this.btn_Connect.Name = "btn_Connect";
			this.btn_Connect.Size = new global::System.Drawing.Size(75, 23);
			this.btn_Connect.TabIndex = 0;
			this.btn_Connect.Text = "Connect";
			this.btn_Connect.UseVisualStyleBackColor = true;
			this.btn_Connect.Click += new global::System.EventHandler(this.btn_Connect_Click);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.txtPort);
			this.groupBox1.Controls.Add(this.txtIPAddress);
			this.groupBox1.Controls.Add(this.btn_Disconnect);
			this.groupBox1.Controls.Add(this.btn_Connect);
			this.groupBox1.Location = new global::System.Drawing.Point(13, 13);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(252, 90);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Connection";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(6, 48);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(26, 13);
			this.label2.TabIndex = 5;
			this.label2.Text = "Port";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(6, 22);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(57, 13);
			this.label1.TabIndex = 4;
			this.label1.Text = "IP address";
			this.txtPort.Location = new global::System.Drawing.Point(67, 45);
			this.txtPort.Name = "txtPort";
			this.txtPort.Size = new global::System.Drawing.Size(86, 20);
			this.txtPort.TabIndex = 3;
			this.txtPort.Text = "4545";
			this.txtIPAddress.Location = new global::System.Drawing.Point(67, 19);
			this.txtIPAddress.Name = "txtIPAddress";
			this.txtIPAddress.Size = new global::System.Drawing.Size(86, 20);
			this.txtIPAddress.TabIndex = 2;
			this.txtIPAddress.Text = "192.168.0.2";
			this.btn_Disconnect.Enabled = false;
			this.btn_Disconnect.Location = new global::System.Drawing.Point(171, 43);
			this.btn_Disconnect.Name = "btn_Disconnect";
			this.btn_Disconnect.Size = new global::System.Drawing.Size(75, 23);
			this.btn_Disconnect.TabIndex = 1;
			this.btn_Disconnect.Text = "Disconnect";
			this.btn_Disconnect.UseVisualStyleBackColor = true;
			this.btn_Disconnect.Click += new global::System.EventHandler(this.btn_Disconnect_Click);
			this.btnPSETSelect.Location = new global::System.Drawing.Point(6, 19);
			this.btnPSETSelect.Name = "btnPSETSelect";
			this.btnPSETSelect.Size = new global::System.Drawing.Size(108, 23);
			this.btnPSETSelect.TabIndex = 2;
			this.btnPSETSelect.Text = "Select";
			this.btnPSETSelect.UseVisualStyleBackColor = true;
			this.btnPSETSelect.Click += new global::System.EventHandler(this.btnPSETSelect_Click);
			this.gbPset.Controls.Add(this.numDownloadPset);
			this.gbPset.Controls.Add(this.numUploadPset);
			this.gbPset.Controls.Add(this.numSelPset);
			this.gbPset.Controls.Add(this.btnDownloadPSETList);
			this.gbPset.Controls.Add(this.btnPSETDownload);
			this.gbPset.Controls.Add(this.btnPSETUpload);
			this.gbPset.Controls.Add(this.btnPSETSelect);
			this.gbPset.Enabled = false;
			this.gbPset.Location = new global::System.Drawing.Point(13, 109);
			this.gbPset.Name = "gbPset";
			this.gbPset.Size = new global::System.Drawing.Size(252, 144);
			this.gbPset.TabIndex = 3;
			this.gbPset.TabStop = false;
			this.gbPset.Text = "Pset";
			this.numDownloadPset.Location = new global::System.Drawing.Point(131, 77);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.numDownloadPset;
			int[] array = new int[4];
			array[0] = 250;
			numericUpDown.Maximum = new decimal(array);
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.numDownloadPset;
			array = new int[4];
			array[0] = 1;
			numericUpDown2.Minimum = new decimal(array);
			this.numDownloadPset.Name = "numDownloadPset";
			this.numDownloadPset.Size = new global::System.Drawing.Size(67, 20);
			this.numDownloadPset.TabIndex = 11;
			global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.numDownloadPset;
			array = new int[4];
			array[0] = 1;
			numericUpDown3.Value = new decimal(array);
			this.numUploadPset.Location = new global::System.Drawing.Point(131, 48);
			global::System.Windows.Forms.NumericUpDown numericUpDown4 = this.numUploadPset;
			array = new int[4];
			array[0] = 250;
			numericUpDown4.Maximum = new decimal(array);
			global::System.Windows.Forms.NumericUpDown numericUpDown5 = this.numUploadPset;
			array = new int[4];
			array[0] = 1;
			numericUpDown5.Minimum = new decimal(array);
			this.numUploadPset.Name = "numUploadPset";
			this.numUploadPset.Size = new global::System.Drawing.Size(67, 20);
			this.numUploadPset.TabIndex = 10;
			global::System.Windows.Forms.NumericUpDown numericUpDown6 = this.numUploadPset;
			array = new int[4];
			array[0] = 1;
			numericUpDown6.Value = new decimal(array);
			this.numSelPset.Location = new global::System.Drawing.Point(131, 19);
			global::System.Windows.Forms.NumericUpDown numericUpDown7 = this.numSelPset;
			array = new int[4];
			array[0] = 250;
			numericUpDown7.Maximum = new decimal(array);
			global::System.Windows.Forms.NumericUpDown numericUpDown8 = this.numSelPset;
			array = new int[4];
			array[0] = 1;
			numericUpDown8.Minimum = new decimal(array);
			this.numSelPset.Name = "numSelPset";
			this.numSelPset.Size = new global::System.Drawing.Size(67, 20);
			this.numSelPset.TabIndex = 9;
			global::System.Windows.Forms.NumericUpDown numericUpDown9 = this.numSelPset;
			array = new int[4];
			array[0] = 1;
			numericUpDown9.Value = new decimal(array);
			this.btnDownloadPSETList.Location = new global::System.Drawing.Point(7, 106);
			this.btnDownloadPSETList.Name = "btnDownloadPSETList";
			this.btnDownloadPSETList.Size = new global::System.Drawing.Size(107, 23);
			this.btnDownloadPSETList.TabIndex = 8;
			this.btnDownloadPSETList.Text = "DL Pset List";
			this.btnDownloadPSETList.UseVisualStyleBackColor = true;
			this.btnDownloadPSETList.Click += new global::System.EventHandler(this.btn_DownloadPSETList_Click);
			this.btnPSETDownload.Location = new global::System.Drawing.Point(6, 77);
			this.btnPSETDownload.Name = "btnPSETDownload";
			this.btnPSETDownload.Size = new global::System.Drawing.Size(108, 23);
			this.btnPSETDownload.TabIndex = 6;
			this.btnPSETDownload.Text = "DL from CTRL";
			this.btnPSETDownload.UseVisualStyleBackColor = true;
			this.btnPSETDownload.Click += new global::System.EventHandler(this.btnPSETDownload_Click);
			this.btnPSETUpload.Location = new global::System.Drawing.Point(6, 48);
			this.btnPSETUpload.Name = "btnPSETUpload";
			this.btnPSETUpload.Size = new global::System.Drawing.Size(108, 23);
			this.btnPSETUpload.TabIndex = 4;
			this.btnPSETUpload.Text = "Upload to CTRL";
			this.btnPSETUpload.UseVisualStyleBackColor = true;
			this.btnPSETUpload.Click += new global::System.EventHandler(this.btnPSETUpload_Click);
			this.btnDigIOSetInput.Location = new global::System.Drawing.Point(6, 19);
			this.btnDigIOSetInput.Name = "btnDigIOSetInput";
			this.btnDigIOSetInput.Size = new global::System.Drawing.Size(75, 23);
			this.btnDigIOSetInput.TabIndex = 4;
			this.btnDigIOSetInput.Text = "Set Digital In";
			this.btnDigIOSetInput.UseVisualStyleBackColor = true;
			this.btnDigIOSetInput.Click += new global::System.EventHandler(this.btnDigIOSetInput_Click);
			this.gbDigIO.Controls.Add(this.cbResetInputFunc);
			this.gbDigIO.Controls.Add(this.cbSetInputFunc);
			this.gbDigIO.Controls.Add(this.btnDigIOResetInput);
			this.gbDigIO.Controls.Add(this.btnDigIOSetInput);
			this.gbDigIO.Enabled = false;
			this.gbDigIO.Location = new global::System.Drawing.Point(13, 259);
			this.gbDigIO.Name = "gbDigIO";
			this.gbDigIO.Size = new global::System.Drawing.Size(252, 79);
			this.gbDigIO.TabIndex = 5;
			this.gbDigIO.TabStop = false;
			this.gbDigIO.Text = "Digital I/O";
			this.cbResetInputFunc.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbResetInputFunc.FormattingEnabled = true;
			this.cbResetInputFunc.Location = new global::System.Drawing.Point(89, 50);
			this.cbResetInputFunc.Name = "cbResetInputFunc";
			this.cbResetInputFunc.Size = new global::System.Drawing.Size(157, 21);
			this.cbResetInputFunc.TabIndex = 9;
			this.cbSetInputFunc.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbSetInputFunc.FormattingEnabled = true;
			this.cbSetInputFunc.Location = new global::System.Drawing.Point(89, 21);
			this.cbSetInputFunc.Name = "cbSetInputFunc";
			this.cbSetInputFunc.Size = new global::System.Drawing.Size(157, 21);
			this.cbSetInputFunc.TabIndex = 8;
			this.btnDigIOResetInput.Location = new global::System.Drawing.Point(6, 48);
			this.btnDigIOResetInput.Name = "btnDigIOResetInput";
			this.btnDigIOResetInput.Size = new global::System.Drawing.Size(75, 23);
			this.btnDigIOResetInput.TabIndex = 6;
			this.btnDigIOResetInput.Text = "Reset Digital In";
			this.btnDigIOResetInput.UseVisualStyleBackColor = true;
			this.btnDigIOResetInput.Click += new global::System.EventHandler(this.btnDigIOResetInput_Click);
			this.gbSubscriptions.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.gbSubscriptions.Controls.Add(this.cbUnsubscribeMID);
			this.gbSubscriptions.Controls.Add(this.cbSubscribeMID);
			this.gbSubscriptions.Controls.Add(this.label8);
			this.gbSubscriptions.Controls.Add(this.label7);
			this.gbSubscriptions.Controls.Add(this.txtUnsubscribeExtraParam1);
			this.gbSubscriptions.Controls.Add(this.txtSubscribeExtraParam1);
			this.gbSubscriptions.Controls.Add(this.label5);
			this.gbSubscriptions.Controls.Add(this.label4);
			this.gbSubscriptions.Controls.Add(this.txtSubscribeRevision);
			this.gbSubscriptions.Controls.Add(this.label3);
			this.gbSubscriptions.Controls.Add(this.listViewSubscriptions);
			this.gbSubscriptions.Controls.Add(this.txtUnsubscribeMID);
			this.gbSubscriptions.Controls.Add(this.btnUnsubscribe);
			this.gbSubscriptions.Controls.Add(this.txtSubscribeMID);
			this.gbSubscriptions.Controls.Add(this.btnSubscribe);
			this.gbSubscriptions.Enabled = false;
			this.gbSubscriptions.Location = new global::System.Drawing.Point(13, 344);
			this.gbSubscriptions.Name = "gbSubscriptions";
			this.gbSubscriptions.Size = new global::System.Drawing.Size(252, 297);
			this.gbSubscriptions.TabIndex = 6;
			this.gbSubscriptions.TabStop = false;
			this.gbSubscriptions.Text = "Subscriptions";
			this.cbUnsubscribeMID.FormattingEnabled = true;
			this.cbUnsubscribeMID.Items.AddRange(new object[]
			{
				"PSET Selected",
				"Job Information",
				"Alarm",
				"Relay Function",
				"Digital Input Function",
				"Trace Data",
				"Tightening Result"
			});
			this.cbUnsubscribeMID.Location = new global::System.Drawing.Point(171, 112);
			this.cbUnsubscribeMID.Name = "cbUnsubscribeMID";
			this.cbUnsubscribeMID.Size = new global::System.Drawing.Size(75, 21);
			this.cbUnsubscribeMID.TabIndex = 19;
			this.cbUnsubscribeMID.SelectedIndexChanged += new global::System.EventHandler(this.cbUnsubscribeMID_SelectedIndexChanged);
			this.cbSubscribeMID.FormattingEnabled = true;
			this.cbSubscribeMID.Items.AddRange(new object[]
			{
				"PSET Selected",
				"Job Information",
				"Alarm",
				"Relay Function",
				"Digital Input Function",
				"Trace Data",
				"Tightening Result"
			});
			this.cbSubscribeMID.Location = new global::System.Drawing.Point(173, 18);
			this.cbSubscribeMID.Name = "cbSubscribeMID";
			this.cbSubscribeMID.Size = new global::System.Drawing.Size(73, 21);
			this.cbSubscribeMID.TabIndex = 11;
			this.cbSubscribeMID.SelectedIndexChanged += new global::System.EventHandler(this.cbSubscribeMID_SelectedIndexChanged);
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(52, 142);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(82, 13);
			this.label8.TabIndex = 18;
			this.label8.Text = "Extra Parameter";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(52, 74);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(82, 13);
			this.label7.TabIndex = 17;
			this.label7.Text = "Extra Parameter";
			this.txtUnsubscribeExtraParam1.Location = new global::System.Drawing.Point(137, 139);
			this.txtUnsubscribeExtraParam1.Name = "txtUnsubscribeExtraParam1";
			this.txtUnsubscribeExtraParam1.Size = new global::System.Drawing.Size(109, 20);
			this.txtUnsubscribeExtraParam1.TabIndex = 16;
			this.txtUnsubscribeExtraParam1.Text = "1";
			this.txtSubscribeExtraParam1.Location = new global::System.Drawing.Point(137, 71);
			this.txtSubscribeExtraParam1.Name = "txtSubscribeExtraParam1";
			this.txtSubscribeExtraParam1.Size = new global::System.Drawing.Size(109, 20);
			this.txtSubscribeExtraParam1.TabIndex = 15;
			this.txtSubscribeExtraParam1.Text = "1";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(104, 116);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(27, 13);
			this.label5.TabIndex = 14;
			this.label5.Text = "MID";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(86, 48);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(48, 13);
			this.label4.TabIndex = 13;
			this.label4.Text = "Revision";
			this.txtSubscribeRevision.Location = new global::System.Drawing.Point(137, 45);
			this.txtSubscribeRevision.Name = "txtSubscribeRevision";
			this.txtSubscribeRevision.Size = new global::System.Drawing.Size(109, 20);
			this.txtSubscribeRevision.TabIndex = 12;
			this.txtSubscribeRevision.Text = "1";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(107, 22);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(27, 13);
			this.label3.TabIndex = 11;
			this.label3.Text = "MID";
			this.listViewSubscriptions.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.listViewSubscriptions.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[]
			{
				this.MIDSubscriptions
			});
			this.listViewSubscriptions.Location = new global::System.Drawing.Point(7, 166);
			this.listViewSubscriptions.Name = "listViewSubscriptions";
			this.listViewSubscriptions.Size = new global::System.Drawing.Size(239, 125);
			this.listViewSubscriptions.TabIndex = 10;
			this.listViewSubscriptions.UseCompatibleStateImageBehavior = false;
			this.listViewSubscriptions.View = global::System.Windows.Forms.View.Details;
			this.MIDSubscriptions.Text = "Active Subscriptions";
			this.MIDSubscriptions.Width = 220;
			this.txtUnsubscribeMID.Location = new global::System.Drawing.Point(137, 113);
			this.txtUnsubscribeMID.Name = "txtUnsubscribeMID";
			this.txtUnsubscribeMID.Size = new global::System.Drawing.Size(30, 20);
			this.txtUnsubscribeMID.TabIndex = 9;
			this.txtUnsubscribeMID.Text = "1201";
			this.btnUnsubscribe.Location = new global::System.Drawing.Point(6, 113);
			this.btnUnsubscribe.Name = "btnUnsubscribe";
			this.btnUnsubscribe.Size = new global::System.Drawing.Size(75, 23);
			this.btnUnsubscribe.TabIndex = 8;
			this.btnUnsubscribe.Text = "Unsubscribe";
			this.btnUnsubscribe.UseVisualStyleBackColor = true;
			this.btnUnsubscribe.Click += new global::System.EventHandler(this.btnUnsubscribe_Click);
			this.txtSubscribeMID.Location = new global::System.Drawing.Point(137, 19);
			this.txtSubscribeMID.Name = "txtSubscribeMID";
			this.txtSubscribeMID.Size = new global::System.Drawing.Size(30, 20);
			this.txtSubscribeMID.TabIndex = 7;
			this.txtSubscribeMID.Text = "1201";
			this.btnSubscribe.Location = new global::System.Drawing.Point(6, 19);
			this.btnSubscribe.Name = "btnSubscribe";
			this.btnSubscribe.Size = new global::System.Drawing.Size(75, 23);
			this.btnSubscribe.TabIndex = 6;
			this.btnSubscribe.Text = "Subscribe";
			this.btnSubscribe.UseVisualStyleBackColor = true;
			this.btnSubscribe.Click += new global::System.EventHandler(this.btnSubscribe_Click);
			this.gbBseq.Controls.Add(this.btnDownLoadJobList);
			this.gbBseq.Controls.Add(this.txtJobSelect);
			this.gbBseq.Controls.Add(this.btnJobSelect);
			this.gbBseq.Enabled = false;
			this.gbBseq.Location = new global::System.Drawing.Point(279, 109);
			this.gbBseq.Name = "gbBseq";
			this.gbBseq.Size = new global::System.Drawing.Size(240, 86);
			this.gbBseq.TabIndex = 9;
			this.gbBseq.TabStop = false;
			this.gbBseq.Text = "Batch sequence";
			this.btnDownLoadJobList.Location = new global::System.Drawing.Point(7, 48);
			this.btnDownLoadJobList.Name = "btnDownLoadJobList";
			this.btnDownLoadJobList.Size = new global::System.Drawing.Size(107, 23);
			this.btnDownLoadJobList.TabIndex = 8;
			this.btnDownLoadJobList.Text = "DL Bseq List";
			this.btnDownLoadJobList.UseVisualStyleBackColor = true;
			this.btnDownLoadJobList.Click += new global::System.EventHandler(this.btnDownLoadJobList_Click);
			this.txtJobSelect.Location = new global::System.Drawing.Point(131, 19);
			this.txtJobSelect.Name = "txtJobSelect";
			this.txtJobSelect.Size = new global::System.Drawing.Size(100, 20);
			this.txtJobSelect.TabIndex = 3;
			this.txtJobSelect.Text = "1";
			this.btnJobSelect.Location = new global::System.Drawing.Point(6, 19);
			this.btnJobSelect.Name = "btnJobSelect";
			this.btnJobSelect.Size = new global::System.Drawing.Size(108, 23);
			this.btnJobSelect.TabIndex = 2;
			this.btnJobSelect.Text = "Select";
			this.btnJobSelect.UseVisualStyleBackColor = true;
			this.btnJobSelect.Click += new global::System.EventHandler(this.btnJobSelect_Click);
			this.gbTool.Controls.Add(this.btnDLToolInfo);
			this.gbTool.Enabled = false;
			this.gbTool.Location = new global::System.Drawing.Point(279, 265);
			this.gbTool.Name = "gbTool";
			this.gbTool.Size = new global::System.Drawing.Size(240, 65);
			this.gbTool.TabIndex = 10;
			this.gbTool.TabStop = false;
			this.gbTool.Text = "Tool";
			this.btnDLToolInfo.Location = new global::System.Drawing.Point(6, 19);
			this.btnDLToolInfo.Name = "btnDLToolInfo";
			this.btnDLToolInfo.Size = new global::System.Drawing.Size(108, 23);
			this.btnDLToolInfo.TabIndex = 2;
			this.btnDLToolInfo.Text = "DL Tool Info";
			this.btnDLToolInfo.UseVisualStyleBackColor = true;
			this.btnDLToolInfo.Click += new global::System.EventHandler(this.btnDLToolInfo_Click);
			this.gbMisc.Controls.Add(this.btnResetAllIdentifiers);
			this.gbMisc.Controls.Add(this.txtSendCustomIdentifier);
			this.gbMisc.Controls.Add(this.btnSendCustomIdentifier);
			this.gbMisc.Controls.Add(this.label6);
			this.gbMisc.Controls.Add(this.txtSetTime);
			this.gbMisc.Controls.Add(this.btnSetTime);
			this.gbMisc.Controls.Add(this.btnGetTime);
			this.gbMisc.Controls.Add(this.btnACKLastEvent);
			this.gbMisc.Enabled = false;
			this.gbMisc.Location = new global::System.Drawing.Point(279, 353);
			this.gbMisc.Name = "gbMisc";
			this.gbMisc.Size = new global::System.Drawing.Size(240, 232);
			this.gbMisc.TabIndex = 11;
			this.gbMisc.TabStop = false;
			this.gbMisc.Text = "Misc";
			this.btnResetAllIdentifiers.Location = new global::System.Drawing.Point(7, 199);
			this.btnResetAllIdentifiers.Name = "btnResetAllIdentifiers";
			this.btnResetAllIdentifiers.Size = new global::System.Drawing.Size(128, 23);
			this.btnResetAllIdentifiers.TabIndex = 13;
			this.btnResetAllIdentifiers.Text = "Reset All Identifiers";
			this.btnResetAllIdentifiers.UseVisualStyleBackColor = true;
			this.btnResetAllIdentifiers.Click += new global::System.EventHandler(this.btnResetAllIdentifiers_Click);
			this.txtSendCustomIdentifier.Location = new global::System.Drawing.Point(7, 176);
			this.txtSendCustomIdentifier.Name = "txtSendCustomIdentifier";
			this.txtSendCustomIdentifier.Size = new global::System.Drawing.Size(224, 20);
			this.txtSendCustomIdentifier.TabIndex = 12;
			this.btnSendCustomIdentifier.Location = new global::System.Drawing.Point(7, 147);
			this.btnSendCustomIdentifier.Name = "btnSendCustomIdentifier";
			this.btnSendCustomIdentifier.Size = new global::System.Drawing.Size(128, 23);
			this.btnSendCustomIdentifier.TabIndex = 11;
			this.btnSendCustomIdentifier.Text = "Send Custom Identifier";
			this.btnSendCustomIdentifier.UseVisualStyleBackColor = true;
			this.btnSendCustomIdentifier.Click += new global::System.EventHandler(this.btnSendCustomIdentifier_Click);
			this.label6.AutoSize = true;
			this.label6.ForeColor = global::System.Drawing.Color.DarkGray;
			this.label6.Location = new global::System.Drawing.Point(93, 103);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(138, 13);
			this.label6.TabIndex = 10;
			this.label6.Text = "(YYYY-MM-DD:HH:MM:SS)";
			this.txtSetTime.Location = new global::System.Drawing.Point(131, 79);
			this.txtSetTime.Name = "txtSetTime";
			this.txtSetTime.Size = new global::System.Drawing.Size(100, 20);
			this.txtSetTime.TabIndex = 9;
			this.btnSetTime.Location = new global::System.Drawing.Point(7, 77);
			this.btnSetTime.Name = "btnSetTime";
			this.btnSetTime.Size = new global::System.Drawing.Size(108, 23);
			this.btnSetTime.TabIndex = 4;
			this.btnSetTime.Text = "Set Time";
			this.btnSetTime.UseVisualStyleBackColor = true;
			this.btnSetTime.Click += new global::System.EventHandler(this.btnSetTime_Click);
			this.btnGetTime.Location = new global::System.Drawing.Point(7, 48);
			this.btnGetTime.Name = "btnGetTime";
			this.btnGetTime.Size = new global::System.Drawing.Size(108, 23);
			this.btnGetTime.TabIndex = 3;
			this.btnGetTime.Text = "Get Time";
			this.btnGetTime.UseVisualStyleBackColor = true;
			this.btnGetTime.Click += new global::System.EventHandler(this.btnGetTime_Click);
			this.btnACKLastEvent.Location = new global::System.Drawing.Point(6, 19);
			this.btnACKLastEvent.Name = "btnACKLastEvent";
			this.btnACKLastEvent.Size = new global::System.Drawing.Size(108, 23);
			this.btnACKLastEvent.TabIndex = 2;
			this.btnACKLastEvent.Text = "ACK Last Event";
			this.btnACKLastEvent.UseVisualStyleBackColor = true;
			this.btnACKLastEvent.Click += new global::System.EventHandler(this.btnACKLastEvent_Click);
			this.gbCustom.Controls.Add(this.btnBuildMessage);
			this.gbCustom.Controls.Add(this.cbMessageTypes);
			this.gbCustom.Enabled = false;
			this.gbCustom.Location = new global::System.Drawing.Point(279, 18);
			this.gbCustom.Name = "gbCustom";
			this.gbCustom.Size = new global::System.Drawing.Size(240, 85);
			this.gbCustom.TabIndex = 12;
			this.gbCustom.TabStop = false;
			this.gbCustom.Text = "Custom message";
			this.btnBuildMessage.Location = new global::System.Drawing.Point(156, 46);
			this.btnBuildMessage.Name = "btnBuildMessage";
			this.btnBuildMessage.Size = new global::System.Drawing.Size(75, 23);
			this.btnBuildMessage.TabIndex = 1;
			this.btnBuildMessage.Text = "Create";
			this.btnBuildMessage.UseVisualStyleBackColor = true;
			this.btnBuildMessage.Click += new global::System.EventHandler(this.btnBuildMessage_Click);
			this.cbMessageTypes.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbMessageTypes.FormattingEnabled = true;
			this.cbMessageTypes.Location = new global::System.Drawing.Point(7, 19);
			this.cbMessageTypes.Name = "cbMessageTypes";
			this.cbMessageTypes.Size = new global::System.Drawing.Size(224, 21);
			this.cbMessageTypes.TabIndex = 0;
			this.openPSETFileDialog.DefaultExt = "pst";
			this.openPSETFileDialog.FileName = "Select a PSET file";
			this.openPSETFileDialog.Title = "Select a PSET file";
			this.openPSETFileDialog.FileOk += new global::System.ComponentModel.CancelEventHandler(this.openPSETFileDialog_FileOk);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(524, 653);
			base.Controls.Add(this.gbCustom);
			base.Controls.Add(this.gbMisc);
			base.Controls.Add(this.gbTool);
			base.Controls.Add(this.gbBseq);
			base.Controls.Add(this.gbSubscriptions);
			base.Controls.Add(this.gbDigIO);
			base.Controls.Add(this.gbPset);
			base.Controls.Add(this.groupBox1);
			base.Name = "Form1";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Open Protocol Tester";
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
			base.Load += new global::System.EventHandler(this.Form1_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.gbPset.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.numDownloadPset).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.numUploadPset).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.numSelPset).EndInit();
			this.gbDigIO.ResumeLayout(false);
			this.gbSubscriptions.ResumeLayout(false);
			this.gbSubscriptions.PerformLayout();
			this.gbBseq.ResumeLayout(false);
			this.gbBseq.PerformLayout();
			this.gbTool.ResumeLayout(false);
			this.gbMisc.ResumeLayout(false);
			this.gbMisc.PerformLayout();
			this.gbCustom.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000006 RID: 6
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000007 RID: 7
		private global::System.Windows.Forms.Button btn_Connect;

		// Token: 0x04000008 RID: 8
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000009 RID: 9
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400000A RID: 10
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400000B RID: 11
		private global::System.Windows.Forms.TextBox txtPort;

		// Token: 0x0400000C RID: 12
		private global::System.Windows.Forms.TextBox txtIPAddress;

		// Token: 0x0400000D RID: 13
		private global::System.Windows.Forms.Button btn_Disconnect;

		// Token: 0x0400000E RID: 14
		private global::System.Windows.Forms.Button btnPSETSelect;

		// Token: 0x0400000F RID: 15
		private global::System.Windows.Forms.GroupBox gbPset;

		// Token: 0x04000010 RID: 16
		private global::System.Windows.Forms.Button btnPSETDownload;

		// Token: 0x04000011 RID: 17
		private global::System.Windows.Forms.Button btnPSETUpload;

		// Token: 0x04000012 RID: 18
		private global::System.Windows.Forms.Button btnDigIOSetInput;

		// Token: 0x04000013 RID: 19
		private global::System.Windows.Forms.GroupBox gbDigIO;

		// Token: 0x04000014 RID: 20
		private global::System.Windows.Forms.GroupBox gbSubscriptions;

		// Token: 0x04000015 RID: 21
		private global::System.Windows.Forms.TextBox txtUnsubscribeMID;

		// Token: 0x04000016 RID: 22
		private global::System.Windows.Forms.Button btnUnsubscribe;

		// Token: 0x04000017 RID: 23
		private global::System.Windows.Forms.TextBox txtSubscribeMID;

		// Token: 0x04000018 RID: 24
		private global::System.Windows.Forms.Button btnSubscribe;

		// Token: 0x04000019 RID: 25
		private global::System.Windows.Forms.ListView listViewSubscriptions;

		// Token: 0x0400001A RID: 26
		private global::System.Windows.Forms.ColumnHeader MIDSubscriptions;

		// Token: 0x0400001B RID: 27
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400001C RID: 28
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400001D RID: 29
		private global::System.Windows.Forms.TextBox txtSubscribeRevision;

		// Token: 0x0400001E RID: 30
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400001F RID: 31
		private global::System.Windows.Forms.Button btnDownloadPSETList;

		// Token: 0x04000020 RID: 32
		private global::System.Windows.Forms.GroupBox gbBseq;

		// Token: 0x04000021 RID: 33
		private global::System.Windows.Forms.Button btnDownLoadJobList;

		// Token: 0x04000022 RID: 34
		private global::System.Windows.Forms.TextBox txtJobSelect;

		// Token: 0x04000023 RID: 35
		private global::System.Windows.Forms.Button btnJobSelect;

		// Token: 0x04000024 RID: 36
		private global::System.Windows.Forms.GroupBox gbTool;

		// Token: 0x04000025 RID: 37
		private global::System.Windows.Forms.Button btnDLToolInfo;

		// Token: 0x04000026 RID: 38
		private global::System.Windows.Forms.GroupBox gbMisc;

		// Token: 0x04000027 RID: 39
		private global::System.Windows.Forms.TextBox txtSetTime;

		// Token: 0x04000028 RID: 40
		private global::System.Windows.Forms.Button btnSetTime;

		// Token: 0x04000029 RID: 41
		private global::System.Windows.Forms.Button btnGetTime;

		// Token: 0x0400002A RID: 42
		private global::System.Windows.Forms.Button btnACKLastEvent;

		// Token: 0x0400002B RID: 43
		private global::System.Windows.Forms.Button btnDigIOResetInput;

		// Token: 0x0400002C RID: 44
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400002D RID: 45
		private global::System.Windows.Forms.Label label8;

		// Token: 0x0400002E RID: 46
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400002F RID: 47
		private global::System.Windows.Forms.TextBox txtUnsubscribeExtraParam1;

		// Token: 0x04000030 RID: 48
		private global::System.Windows.Forms.TextBox txtSubscribeExtraParam1;

		// Token: 0x04000031 RID: 49
		private global::System.Windows.Forms.ComboBox cbSubscribeMID;

		// Token: 0x04000032 RID: 50
		private global::System.Windows.Forms.ComboBox cbUnsubscribeMID;

		// Token: 0x04000033 RID: 51
		private global::System.Windows.Forms.GroupBox gbCustom;

		// Token: 0x04000034 RID: 52
		private global::System.Windows.Forms.Button btnBuildMessage;

		// Token: 0x04000035 RID: 53
		private global::System.Windows.Forms.ComboBox cbMessageTypes;

		// Token: 0x04000036 RID: 54
		private global::System.Windows.Forms.TextBox txtSendCustomIdentifier;

		// Token: 0x04000037 RID: 55
		private global::System.Windows.Forms.Button btnSendCustomIdentifier;

		// Token: 0x04000038 RID: 56
		private global::System.Windows.Forms.Button btnResetAllIdentifiers;

		// Token: 0x04000039 RID: 57
		private global::System.Windows.Forms.OpenFileDialog openPSETFileDialog;

		// Token: 0x0400003A RID: 58
		private global::System.Windows.Forms.NumericUpDown numSelPset;

		// Token: 0x0400003B RID: 59
		private global::System.Windows.Forms.NumericUpDown numDownloadPset;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.NumericUpDown numUploadPset;

		// Token: 0x0400003D RID: 61
		private global::System.Windows.Forms.ComboBox cbResetInputFunc;

		// Token: 0x0400003E RID: 62
		private global::System.Windows.Forms.ComboBox cbSetInputFunc;
	}
}
