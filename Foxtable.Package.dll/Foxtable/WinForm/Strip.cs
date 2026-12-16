using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x0200016E RID: 366
	[o_00__("3119")]
	[ComVisible(true)]
	public class Strip
	{
		// Token: 0x0600111D RID: 4381 RVA: 0x0006B0F4 File Offset: 0x000692F4
		internal Strip(ToolStrip A_0, Form A_1)
		{
			this.ooO_O0oo.oO. = A_0;
			this.ooO_O0oo.oO. = A_1;
			this.ooO_O0oo.oO. = new StripItemCollection(A_0.Items, this.ooO_O0oo.oO.);
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x0006B121 File Offset: 0x00069321
		public string Name
		{
			get
			{
				return this.ooO_O0oo.oO..Name;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x0600111F RID: 4383 RVA: 0x0006B12E File Offset: 0x0006932E
		// (set) Token: 0x06001120 RID: 4384 RVA: 0x0006B13B File Offset: 0x0006933B
		public bool Visible
		{
			get
			{
				return this.ooO_O0oo.oO..Visible;
			}
			set
			{
				this.ooO_O0oo.oO..Visible = value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001121 RID: 4385 RVA: 0x0006B149 File Offset: 0x00069349
		// (set) Token: 0x06001122 RID: 4386 RVA: 0x0006B156 File Offset: 0x00069356
		public bool Enabled
		{
			get
			{
				return this.ooO_O0oo.oO..Enabled;
			}
			set
			{
				this.ooO_O0oo.oO..Enabled = value;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001123 RID: 4387 RVA: 0x0006B164 File Offset: 0x00069364
		public StripItemCollection Items
		{
			get
			{
				return this.ooO_O0oo.oO.;
			}
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x0006B16C File Offset: 0x0006936C
		public void StopRedraw()
		{
			this.ooO_O0oo.oO..SuspendLayout();
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x0006B179 File Offset: 0x00069379
		public void ResumeRedraw()
		{
			this.ooO_O0oo.oO..ResumeLayout();
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x0006B186 File Offset: 0x00069386
		public object BaseControl
		{
			get
			{
				return this.ooO_O0oo.oO.;
			}
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0006B18E File Offset: 0x0006938E
		public void Show()
		{
			if (this.BaseControl is ContextMenuStrip)
			{
				((ContextMenuStrip)this.BaseControl).Show(Cursor.Position);
			}
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0006B1B4 File Offset: 0x000693B4
		public void Close()
		{
			if (this.ooO_O0oo.oO. is ContextMenuStrip)
			{
				((ContextMenuStrip)this.ooO_O0oo.oO.).Close();
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06001129 RID: 4393 RVA: 0x0006B1D3 File Offset: 0x000693D3
		// (set) Token: 0x0600112A RID: 4394 RVA: 0x0006B1E5 File Offset: 0x000693E5
		[o_00__("3305")]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.ooO_O0oo.oO.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.ooO_O0oo.oO.
				});
			}
		}

		// Token: 0x0400067C RID: 1660
		private ToolStrip <<EMPTY_NAME>>;

		// Token: 0x0400067D RID: 1661
		private StripItemCollection <<EMPTY_NAME>>;

		// Token: 0x0400067E RID: 1662
		internal Form <<EMPTY_NAME>>;
	}
}
