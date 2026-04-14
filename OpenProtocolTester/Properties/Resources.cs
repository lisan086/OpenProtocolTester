using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace OpenProtocolTester.Properties
{
	// Token: 0x0200005F RID: 95
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x06000288 RID: 648 RVA: 0x0000C5D7 File Offset: 0x0000A7D7
		internal Resources()
		{
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000C5E4 File Offset: 0x0000A7E4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("OpenProtocolTester.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000C630 File Offset: 0x0000A830
		// (set) Token: 0x0600028B RID: 651 RVA: 0x0000C647 File Offset: 0x0000A847
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x04000255 RID: 597
		private static ResourceManager resourceMan;

		// Token: 0x04000256 RID: 598
		private static CultureInfo resourceCulture;
	}
}
