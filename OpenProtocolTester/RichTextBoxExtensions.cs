using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Token: 0x0200005E RID: 94
public static class RichTextBoxExtensions
{
	// Token: 0x06000285 RID: 645
	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

	// Token: 0x06000286 RID: 646 RVA: 0x0000C560 File Offset: 0x0000A760
	public static IntPtr BeginUpdate(this RichTextBox rtb)
	{
		RichTextBoxExtensions.SendMessage(rtb.Handle, 11, IntPtr.Zero, IntPtr.Zero);
		return RichTextBoxExtensions.SendMessage(rtb.Handle, 1093, IntPtr.Zero, IntPtr.Zero);
	}

	// Token: 0x06000287 RID: 647 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
	public static void EndUpdate(this RichTextBox rtb, IntPtr oldEventMask)
	{
		RichTextBoxExtensions.SendMessage(rtb.Handle, 11, (IntPtr)1, IntPtr.Zero);
		RichTextBoxExtensions.SendMessage(rtb.Handle, 1093, IntPtr.Zero, oldEventMask);
	}

	// Token: 0x04000252 RID: 594
	private const int WM_USER = 1024;

	// Token: 0x04000253 RID: 595
	private const int EM_SETEVENTMASK = 1093;

	// Token: 0x04000254 RID: 596
	private const int WM_SETREDRAW = 11;
}
