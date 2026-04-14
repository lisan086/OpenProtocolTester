namespace OpenProtocolTester
{
	// Token: 0x02000004 RID: 4
	public partial class FormLog : global::System.Windows.Forms.Form
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00005E04 File Offset: 0x00004004
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00005E3C File Offset: 0x0000403C
		private void InitializeComponent()
		{
			this.txtLog = new global::System.Windows.Forms.TextBox();
			this.btnClear = new global::System.Windows.Forms.Button();
			this.listViewLog = new global::System.Windows.Forms.ListView();
			this.Seq = new global::System.Windows.Forms.ColumnHeader();
			this.Time = new global::System.Windows.Forms.ColumnHeader();
			this.Direction = new global::System.Windows.Forms.ColumnHeader();
			this.Length = new global::System.Windows.Forms.ColumnHeader();
			this.Mid = new global::System.Windows.Forms.ColumnHeader();
			this.Rev = new global::System.Windows.Forms.ColumnHeader();
			this.Content = new global::System.Windows.Forms.ColumnHeader();
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.pgDetails = new global::System.Windows.Forms.PropertyGrid();
			this.flowLayoutPanel1 = new global::System.Windows.Forms.FlowLayoutPanel();
			this.btnTest = new global::System.Windows.Forms.Button();
			this.chkLogKeepAlive = new global::System.Windows.Forms.CheckBox();
			this.btnSaveMessage = new global::System.Windows.Forms.Button();
			this.rtHexView = new global::System.Windows.Forms.RichTextBox();
			this.saveFileDialog = new global::System.Windows.Forms.SaveFileDialog();
			this.tableLayoutPanel1.SuspendLayout();
			this.flowLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.txtLog.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txtLog.Location = new global::System.Drawing.Point(707, 446);
			this.txtLog.Multiline = true;
			this.txtLog.Name = "txtLog";
			this.txtLog.ReadOnly = true;
			this.txtLog.Size = new global::System.Drawing.Size(394, 184);
			this.txtLog.TabIndex = 0;
			this.btnClear.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnClear.Location = new global::System.Drawing.Point(1026, 636);
			this.btnClear.Name = "btnClear";
			this.btnClear.Size = new global::System.Drawing.Size(75, 23);
			this.btnClear.TabIndex = 1;
			this.btnClear.Text = "Clear";
			this.btnClear.UseVisualStyleBackColor = true;
			this.btnClear.Click += new global::System.EventHandler(this.btnClear_Click);
			this.listViewLog.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.listViewLog.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[]
			{
				this.Seq,
				this.Time,
				this.Direction,
				this.Length,
				this.Mid,
				this.Rev,
				this.Content
			});
			this.listViewLog.FullRowSelect = true;
			this.listViewLog.GridLines = true;
			this.listViewLog.HideSelection = false;
			this.listViewLog.Location = new global::System.Drawing.Point(3, 3);
			this.listViewLog.MultiSelect = false;
			this.listViewLog.Name = "listViewLog";
			this.listViewLog.Size = new global::System.Drawing.Size(698, 437);
			this.listViewLog.TabIndex = 2;
			this.listViewLog.UseCompatibleStateImageBehavior = false;
			this.listViewLog.View = global::System.Windows.Forms.View.Details;
			this.listViewLog.SelectedIndexChanged += new global::System.EventHandler(this.listViewLog_SelectedIndexChanged);
			this.Seq.Text = "Seq";
			this.Seq.Width = 40;
			this.Time.Text = "Time";
			this.Time.Width = 80;
			this.Direction.Text = "Direction";
			this.Length.Text = "Length";
			this.Length.Width = 45;
			this.Mid.Text = "MID";
			this.Mid.Width = 40;
			this.Rev.Text = "Rev";
			this.Rev.Width = 40;
			this.Content.Text = "Content";
			this.Content.Width = 365;
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Absolute, 400f));
			this.tableLayoutPanel1.Controls.Add(this.pgDetails, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.listViewLog, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.btnClear, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.flowLayoutPanel1, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtLog, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.rtHexView, 0, 1);
			this.tableLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new global::System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 3;
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Percent, 70f));
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Percent, 30f));
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Absolute, 28f));
			this.tableLayoutPanel1.Size = new global::System.Drawing.Size(1104, 662);
			this.tableLayoutPanel1.TabIndex = 3;
			this.pgDetails.CategoryForeColor = global::System.Drawing.SystemColors.InactiveCaptionText;
			this.pgDetails.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pgDetails.Location = new global::System.Drawing.Point(707, 3);
			this.pgDetails.Name = "pgDetails";
			this.pgDetails.PropertySort = global::System.Windows.Forms.PropertySort.Categorized;
			this.pgDetails.Size = new global::System.Drawing.Size(394, 437);
			this.pgDetails.TabIndex = 3;
			this.pgDetails.SelectedGridItemChanged += new global::System.Windows.Forms.SelectedGridItemChangedEventHandler(this.pgDetails_SelectedGridItemChanged);
			this.pgDetails.SelectedObjectsChanged += new global::System.EventHandler(this.pgDetails_SelectedObjectsChanged);
			this.flowLayoutPanel1.Controls.Add(this.btnTest);
			this.flowLayoutPanel1.Controls.Add(this.chkLogKeepAlive);
			this.flowLayoutPanel1.Controls.Add(this.btnSaveMessage);
			this.flowLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.flowLayoutPanel1.Location = new global::System.Drawing.Point(0, 633);
			this.flowLayoutPanel1.Margin = new global::System.Windows.Forms.Padding(0);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Size = new global::System.Drawing.Size(704, 29);
			this.flowLayoutPanel1.TabIndex = 4;
			this.btnTest.Location = new global::System.Drawing.Point(3, 3);
			this.btnTest.Name = "btnTest";
			this.btnTest.Size = new global::System.Drawing.Size(75, 23);
			this.btnTest.TabIndex = 0;
			this.btnTest.Text = "Test";
			this.btnTest.UseVisualStyleBackColor = true;
			this.btnTest.Visible = false;
			this.btnTest.Click += new global::System.EventHandler(this.btnTest_Click);
			this.chkLogKeepAlive.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.chkLogKeepAlive.AutoSize = true;
			this.chkLogKeepAlive.Location = new global::System.Drawing.Point(84, 6);
			this.chkLogKeepAlive.Name = "chkLogKeepAlive";
			this.chkLogKeepAlive.Size = new global::System.Drawing.Size(96, 17);
			this.chkLogKeepAlive.TabIndex = 1;
			this.chkLogKeepAlive.Text = "Log keep alive";
			this.chkLogKeepAlive.UseVisualStyleBackColor = true;
			this.btnSaveMessage.Enabled = false;
			this.btnSaveMessage.Location = new global::System.Drawing.Point(186, 3);
			this.btnSaveMessage.Name = "btnSaveMessage";
			this.btnSaveMessage.Size = new global::System.Drawing.Size(99, 23);
			this.btnSaveMessage.TabIndex = 2;
			this.btnSaveMessage.Text = "Save Message";
			this.btnSaveMessage.UseVisualStyleBackColor = true;
			this.btnSaveMessage.Click += new global::System.EventHandler(this.btnSaveMessage_Click);
			this.rtHexView.DetectUrls = false;
			this.rtHexView.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.rtHexView.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.rtHexView.Location = new global::System.Drawing.Point(3, 446);
			this.rtHexView.Name = "rtHexView";
			this.rtHexView.ReadOnly = true;
			this.rtHexView.ScrollBars = global::System.Windows.Forms.RichTextBoxScrollBars.Vertical;
			this.rtHexView.Size = new global::System.Drawing.Size(698, 184);
			this.rtHexView.TabIndex = 5;
			this.rtHexView.Text = "";
			this.saveFileDialog.DefaultExt = "bin";
			this.saveFileDialog.Filter = "Binary file|*.bin";
			this.saveFileDialog.Title = "Save message to file";
			this.saveFileDialog.FileOk += new global::System.ComponentModel.CancelEventHandler(this.saveFileDialog_FileOk);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1104, 662);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Location = new global::System.Drawing.Point(550, 0);
			base.Name = "FormLog";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Message Log";
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.FormLog_FormClosing);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			this.flowLayoutPanel1.ResumeLayout(false);
			this.flowLayoutPanel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000041 RID: 65
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000042 RID: 66
		private global::System.Windows.Forms.TextBox txtLog;

		// Token: 0x04000043 RID: 67
		private global::System.Windows.Forms.Button btnClear;

		// Token: 0x04000044 RID: 68
		private global::System.Windows.Forms.ListView listViewLog;

		// Token: 0x04000045 RID: 69
		private global::System.Windows.Forms.ColumnHeader Direction;

		// Token: 0x04000046 RID: 70
		private global::System.Windows.Forms.ColumnHeader Length;

		// Token: 0x04000047 RID: 71
		private global::System.Windows.Forms.ColumnHeader Mid;

		// Token: 0x04000048 RID: 72
		private global::System.Windows.Forms.ColumnHeader Rev;

		// Token: 0x04000049 RID: 73
		private global::System.Windows.Forms.ColumnHeader Time;

		// Token: 0x0400004A RID: 74
		private global::System.Windows.Forms.ColumnHeader Content;

		// Token: 0x0400004B RID: 75
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		// Token: 0x0400004C RID: 76
		private global::System.Windows.Forms.PropertyGrid pgDetails;

		// Token: 0x0400004D RID: 77
		private global::System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;

		// Token: 0x0400004E RID: 78
		private global::System.Windows.Forms.Button btnTest;

		// Token: 0x0400004F RID: 79
		private global::System.Windows.Forms.CheckBox chkLogKeepAlive;

		// Token: 0x04000050 RID: 80
		private global::System.Windows.Forms.RichTextBox rtHexView;

		// Token: 0x04000051 RID: 81
		private global::System.Windows.Forms.ColumnHeader Seq;

		// Token: 0x04000052 RID: 82
		private global::System.Windows.Forms.Button btnSaveMessage;

		// Token: 0x04000053 RID: 83
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog;
	}
}
