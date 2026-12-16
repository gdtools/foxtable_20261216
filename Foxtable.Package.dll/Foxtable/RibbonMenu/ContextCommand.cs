using System;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Command;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000028 RID: 40
	[ComVisible(true)]
	public class ContextCommand
	{
		// Token: 0x06000138 RID: 312 RVA: 0x00003B2D File Offset: 0x00001D2D
		public ContextCommand(C1CommandLink A_0)
		{
			this.O0o.oOo. = A_0;
			this.o_Oo0.Oo_00. = A_0.Command;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00003B48 File Offset: 0x00001D48
		public ContextCommand(C1Command A_0)
		{
			this.o_Oo0.Oo_00. = A_0;
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00003B57 File Offset: 0x00001D57
		public string Name
		{
			get
			{
				return this.o_Oo0.Oo_00..Name;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00003B64 File Offset: 0x00001D64
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00003B71 File Offset: 0x00001D71
		public string Text
		{
			get
			{
				return this.o_Oo0.Oo_00..Text;
			}
			set
			{
				this.o_Oo0.Oo_00..Text = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00003B7F File Offset: 0x00001D7F
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00003B8C File Offset: 0x00001D8C
		public string ToolTip
		{
			get
			{
				return this.o_Oo0.Oo_00..ToolTipText;
			}
			set
			{
				this.o_Oo0.Oo_00..ToolTipText = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00003B9A File Offset: 0x00001D9A
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00003BA7 File Offset: 0x00001DA7
		public bool Enabled
		{
			get
			{
				return this.o_Oo0.Oo_00..Enabled;
			}
			set
			{
				this.o_Oo0.Oo_00..Enabled = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00003BB5 File Offset: 0x00001DB5
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00003BC2 File Offset: 0x00001DC2
		public Image Image
		{
			get
			{
				return this.o_Oo0.Oo_00..Image;
			}
			set
			{
				this.o_Oo0.Oo_00..Image = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00003BD0 File Offset: 0x00001DD0
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00003BDD File Offset: 0x00001DDD
		public bool Visible
		{
			get
			{
				return this.o_Oo0.Oo_00..Visible;
			}
			set
			{
				this.o_Oo0.Oo_00..Visible = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00003BEB File Offset: 0x00001DEB
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00003BF8 File Offset: 0x00001DF8
		public bool Checked
		{
			get
			{
				return this.o_Oo0.Oo_00..Checked;
			}
			set
			{
				this.o_Oo0.Oo_00..Checked = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00003C06 File Offset: 0x00001E06
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00003C13 File Offset: 0x00001E13
		public bool CheckAutoToggle
		{
			get
			{
				return this.o_Oo0.Oo_00..CheckAutoToggle;
			}
			set
			{
				this.o_Oo0.Oo_00..CheckAutoToggle = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00003C24 File Offset: 0x00001E24
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00003C46 File Offset: 0x00001E46
		public bool Delimiter
		{
			get
			{
				bool delimiter;
				if (this.O0o.oOo. != null)
				{
					delimiter = this.O0o.oOo..Delimiter;
				}
				return delimiter;
			}
			set
			{
				if (this.O0o.oOo. != null)
				{
					this.O0o.oOo..Delimiter = value;
				}
			}
		}

		// Token: 0x04000041 RID: 65
		internal C1CommandLink <<EMPTY_NAME>>;

		// Token: 0x04000042 RID: 66
		private C1Command <<EMPTY_NAME>>;
	}
}
