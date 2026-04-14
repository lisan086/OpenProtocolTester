namespace OpenProtocolTester
{
	// Token: 0x0200005D RID: 93
	public partial class CreateMessageForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000283 RID: 643 RVA: 0x0000C0EC File Offset: 0x0000A2EC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000C124 File Offset: 0x0000A324
		private void InitializeComponent()
		{
			this.propertyGrid1 = new global::System.Windows.Forms.PropertyGrid();
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.btnOk = new global::System.Windows.Forms.Button();
			this.tableLayoutPanel1.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.propertyGrid1.CategoryForeColor = global::System.Drawing.SystemColors.InactiveCaptionText;
			this.tableLayoutPanel1.SetColumnSpan(this.propertyGrid1, 2);
			this.propertyGrid1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.propertyGrid1.Location = new global::System.Drawing.Point(3, 3);
			this.propertyGrid1.Name = "propertyGrid1";
			this.propertyGrid1.Size = new global::System.Drawing.Size(328, 393);
			this.propertyGrid1.TabIndex = 0;
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.Controls.Add(this.propertyGrid1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 1);
			this.tableLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new global::System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Absolute, 29f));
			this.tableLayoutPanel1.Size = new global::System.Drawing.Size(334, 428);
			this.tableLayoutPanel1.TabIndex = 1;
			this.panel1.Controls.Add(this.btnCancel);
			this.panel1.Controls.Add(this.btnOk);
			this.panel1.Location = new global::System.Drawing.Point(167, 399);
			this.panel1.Margin = new global::System.Windows.Forms.Padding(0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(167, 29);
			this.panel1.TabIndex = 1;
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new global::System.Drawing.Point(8, 3);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new global::System.Drawing.Size(75, 23);
			this.btnCancel.TabIndex = 1;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.btnOk.Location = new global::System.Drawing.Point(89, 3);
			this.btnOk.Name = "btnOk";
			this.btnOk.Size = new global::System.Drawing.Size(75, 23);
			this.btnOk.TabIndex = 0;
			this.btnOk.Text = "Send";
			this.btnOk.UseVisualStyleBackColor = true;
			this.btnOk.Click += new global::System.EventHandler(this.btnOk_Click);
			base.AcceptButton = this.btnOk;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.btnCancel;
			base.ClientSize = new global::System.Drawing.Size(334, 428);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Name = "CreateMessageForm";
			this.Text = "Create message";
			base.Load += new global::System.EventHandler(this.CreateMessageForm_Load);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400024B RID: 587
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400024C RID: 588
		private global::System.Windows.Forms.PropertyGrid propertyGrid1;

		// Token: 0x0400024D RID: 589
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		// Token: 0x0400024E RID: 590
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400024F RID: 591
		private global::System.Windows.Forms.Button btnOk;

		// Token: 0x04000250 RID: 592
		private global::System.Windows.Forms.Button btnCancel;
	}
}
