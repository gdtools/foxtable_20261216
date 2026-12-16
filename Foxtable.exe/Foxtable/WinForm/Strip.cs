using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x0200017B RID: 379
	[ComVisible(true)]
	[o_00__("3119")]
	public class Strip
	{
		// Token: 0x06001223 RID: 4643 RVA: 0x00080528 File Offset: 0x0007E728
		internal Strip(ToolStrip A_0, Form A_1)
		{
			this.ooO_O0oo.oO. = A_0;
			this.ooO_O0oo.oO. = A_1;
			this.ooO_O0oo.oO. = new StripItemCollection(A_0.Items, this.ooO_O0oo.oO.);
		}

		/// <summary>
		/// 菜单名称
		/// </summary>
		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06001224 RID: 4644 RVA: 0x00080555 File Offset: 0x0007E755
		public string Name
		{
			get
			{
				return this.ooO_O0oo.oO..Name;
			}
		}

		/// <summary>
		/// 是否可见
		/// </summary>
		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x00080562 File Offset: 0x0007E762
		// (set) Token: 0x06001226 RID: 4646 RVA: 0x0008056F File Offset: 0x0007E76F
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

		/// <summary>
		/// 是否可用
		/// </summary>
		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001227 RID: 4647 RVA: 0x0008057D File Offset: 0x0007E77D
		// (set) Token: 0x06001228 RID: 4648 RVA: 0x0008058A File Offset: 0x0007E78A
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

		/// <summary>
		/// 一个集合，包括此菜单的所有菜单项目。
		/// </summary>
		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x00080598 File Offset: 0x0007E798
		public StripItemCollection Items
		{
			get
			{
				return this.ooO_O0oo.oO.;
			}
		}

		/// <summary>
		/// 停止绘制菜单
		/// </summary>
		// Token: 0x0600122A RID: 4650 RVA: 0x000805A0 File Offset: 0x0007E7A0
		public void StopRedraw()
		{
			this.ooO_O0oo.oO..SuspendLayout();
		}

		/// <summary>
		/// 恢复绘制菜单
		/// </summary>
		// Token: 0x0600122B RID: 4651 RVA: 0x000805AD File Offset: 0x0007E7AD
		public void ResumeRedraw()
		{
			this.ooO_O0oo.oO..ResumeLayout();
		}

		/// <summary>
		/// 返回底层控件
		/// </summary>
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x0600122C RID: 4652 RVA: 0x000805BA File Offset: 0x0007E7BA
		public object BaseControl
		{
			get
			{
				return this.ooO_O0oo.oO.;
			}
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x000805C2 File Offset: 0x0007E7C2
		public void Show()
		{
			if (this.BaseControl is ContextMenuStrip)
			{
				((ContextMenuStrip)this.BaseControl).Show(Cursor.Position);
			}
		}

		/// <summary>
		/// 关闭菜单，仅对快捷菜单有效
		/// </summary>
		// Token: 0x0600122E RID: 4654 RVA: 0x000805E8 File Offset: 0x0007E7E8
		public void Close()
		{
			if (this.ooO_O0oo.oO. is ContextMenuStrip)
			{
				((ContextMenuStrip)this.ooO_O0oo.oO.).Close();
			}
		}

		/// <summary>
		/// 菜单样式
		/// </summary>
		// Token: 0x1700039A RID: 922
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x00080607 File Offset: 0x0007E807
		// (set) Token: 0x06001230 RID: 4656 RVA: 0x00080619 File Offset: 0x0007E819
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

		// Token: 0x040006F0 RID: 1776
		private ToolStrip <<EMPTY_NAME>>;

		// Token: 0x040006F1 RID: 1777
		private StripItemCollection <<EMPTY_NAME>>;

		// Token: 0x040006F2 RID: 1778
		internal Form <<EMPTY_NAME>>;
	}
}
