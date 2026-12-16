using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000027 RID: 39
	[ComVisible(true)]
	public class ContextMenu
	{
		// Token: 0x06000131 RID: 305 RVA: 0x00003AA1 File Offset: 0x00001CA1
		public ContextMenu(C1ContextMenu A_0)
		{
			this.OO._0. = new C1ContextMenu();
			this.OO._0. = A_0;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00003ABB File Offset: 0x00001CBB
		public string Name
		{
			get
			{
				return this.OO._0..Name;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00003AC8 File Offset: 0x00001CC8
		internal C1ContextMenu BaseMenu
		{
			get
			{
				return this.OO._0.;
			}
		}

		// Token: 0x17000091 RID: 145
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object this[string Name]
		{
			get
			{
				return this.Items[Name];
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00003ADE File Offset: 0x00001CDE
		public ContextCommandCollection Items
		{
			get
			{
				if (this.OO._0. == null)
				{
					this.OO._0. = new ContextCommandCollection(this.OO._0..CommandLinks);
				}
				return this.OO._0.;
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00003B04 File Offset: 0x00001D04
		internal void Show(System.Windows.Forms.Control control, Point Point)
		{
			this.OO._0..ShowContextMenu(control, Point);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00003B13 File Offset: 0x00001D13
		public void Show(Foxtable.WinForm.Control control, int x, int y)
		{
			this.OO._0..ShowContextMenu(control.BaseControl, new Point(x, y));
		}

		// Token: 0x0400003F RID: 63
		private C1ContextMenu <<EMPTY_NAME>>;

		// Token: 0x04000040 RID: 64
		private ContextCommandCollection <<EMPTY_NAME>>;
	}
}
