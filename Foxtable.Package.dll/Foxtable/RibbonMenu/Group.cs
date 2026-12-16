using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200001E RID: 30
	[o_00__("1088")]
	[ComVisible(true)]
	public class Group
	{
		// Token: 0x060000EC RID: 236 RVA: 0x00003515 File Offset: 0x00001715
		internal Group(RibbonGroup A_0)
		{
			this.ooO0O0o.O. = A_0;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00003524 File Offset: 0x00001724
		public Group(string A_0)
		{
			this.ooO0O0o.O. = new RibbonGroup();
			this.ooO0O0o.O..ID = A_0;
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00003543 File Offset: 0x00001743
		public string Name
		{
			get
			{
				return this.ooO0O0o.O..ID;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00003550 File Offset: 0x00001750
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000355D File Offset: 0x0000175D
		public string Text
		{
			get
			{
				return this.ooO0O0o.O..Text;
			}
			set
			{
				this.ooO0O0o.O..Text = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0000356B File Offset: 0x0000176B
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00003578 File Offset: 0x00001778
		public bool Enabled
		{
			get
			{
				return this.ooO0O0o.O..Enabled;
			}
			set
			{
				this.ooO0O0o.O..Enabled = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00003586 File Offset: 0x00001786
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00003593 File Offset: 0x00001793
		public Image Image
		{
			get
			{
				return this.ooO0O0o.O..Image;
			}
			set
			{
				this.ooO0O0o.O..Image = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000035A1 File Offset: 0x000017A1
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000035AE File Offset: 0x000017AE
		public string ToolTip
		{
			get
			{
				return this.ooO0O0o.O..ToolTip;
			}
			set
			{
				this.ooO0O0o.O..ToolTip = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000035BC File Offset: 0x000017BC
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000035C9 File Offset: 0x000017C9
		public bool Visible
		{
			get
			{
				return this.ooO0O0o.O..Visible;
			}
			set
			{
				this.ooO0O0o.O..Visible = value;
			}
		}

		// Token: 0x1700006F RID: 111
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object this[string Name]
		{
			get
			{
				return this.Items[Name];
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000FA RID: 250 RVA: 0x000035E5 File Offset: 0x000017E5
		public RibbonItemCollection Items
		{
			get
			{
				if (this.ooO0O0o.O. == null)
				{
					this.ooO0O0o.O. = new RibbonItemCollection(this.ooO0O0o.O..Items);
				}
				return this.ooO0O0o.O.;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0000360B File Offset: 0x0000180B
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00003618 File Offset: 0x00001818
		public bool HasLauncherButton
		{
			get
			{
				return this.ooO0O0o.O..HasLauncherButton;
			}
			set
			{
				this.ooO0O0o.O..HasLauncherButton = value;
			}
		}

		// Token: 0x0400002C RID: 44
		internal RibbonGroup <<EMPTY_NAME>>;

		// Token: 0x0400002D RID: 45
		private RibbonItemCollection <<EMPTY_NAME>>;
	}
}
