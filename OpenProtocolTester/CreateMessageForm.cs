using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using OpenProtocol;

namespace OpenProtocolTester
{
	// Token: 0x0200005D RID: 93
	public partial class CreateMessageForm : Form
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000C078 File Offset: 0x0000A278
		// (set) Token: 0x0600027E RID: 638 RVA: 0x0000C08F File Offset: 0x0000A28F
		public OpMessage EditMessage { get; set; }

		// Token: 0x0600027F RID: 639 RVA: 0x0000C098 File Offset: 0x0000A298
		public CreateMessageForm()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000C0B1 File Offset: 0x0000A2B1
		private void CreateMessageForm_Load(object sender, EventArgs e)
		{
			this.propertyGrid1.SelectedObject = this.EditMessage;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000C0C6 File Offset: 0x0000A2C6
		private void btnOk_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000C0D8 File Offset: 0x0000A2D8
		private void btnCancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}
	}
}
