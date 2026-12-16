using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020003CB RID: 971
	[ComVisible(true)]
	public class TabPage : C1DockingTabPage
	{
		// Token: 0x06003F9A RID: 16282 RVA: 0x001D16E8 File Offset: 0x001CF8E8
		public TabPage()
		{
			base.GotFocus += this.TabPage_GotFocus;
		}

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06003F9B RID: 16283 RVA: 0x001D1702 File Offset: 0x001CF902
		// (set) Token: 0x06003F9C RID: 16284 RVA: 0x001D170A File Offset: 0x001CF90A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ImageFile
		{
			get
			{
				return this.Ooo_.o.;
			}
			set
			{
				this.Ooo_.o. = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					base.Image = OO_00oOO.GetImage(value);
					return;
				}
				base.Image = null;
			}
		}

		/// <summary>
		/// 是否显示页面
		/// </summary>
		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06003F9D RID: 16285 RVA: 0x001D1736 File Offset: 0x001CF936
		// (set) Token: 0x06003F9E RID: 16286 RVA: 0x001D173E File Offset: 0x001CF93E
		public new bool Visible
		{
			get
			{
				return base.TabVisible;
			}
			set
			{
				base.TabVisible = value;
			}
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x001D1747 File Offset: 0x001CF947
		private void TabPage_GotFocus(object sender, EventArgs e)
		{
			base.SelectNextControl(this, true, true, true, true);
		}

		/// <summary>
		/// 增加控件
		/// </summary>
		/// <param name="Control">要增加的控件</param>
		// Token: 0x06003FA0 RID: 16288 RVA: 0x001D1758 File Offset: 0x001CF958
		[o_00__("1912")]
		public void AddControl(Control Control)
		{
			base.Controls.Add(Control.BaseControl);
			if (Control.BaseControl is oO0__0Oo0)
			{
				Table o.OoO00OOo0O0o. = ((oO0__0Oo0)Control.BaseControl).o.OoO00OOo0O0o.;
				if (o.OoO00OOo0O0o..TableType != TableTypeEnum.Normal || o.OoO00OOo0O0o..IsCopy)
				{
					o.OoO00OOo0O0o..o0000o0.00_.(true);
				}
			}
			Control.TopMost = true;
		}

		/// <summary>
		/// 删除指定名称的控件
		/// </summary>
		/// <param name="Name">要被删除的控件的名称</param>
		// Token: 0x06003FA1 RID: 16289 RVA: 0x001D17B4 File Offset: 0x001CF9B4
		[o_00__("1912")]
		public void RemoveControl(string Name)
		{
			try
			{
				foreach (object obj in base.Controls)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, Name, true) == 0)
					{
						O_0_OoOoO.O__o0O__oO._.(base.Controls, control);
						break;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			O_0_OoOoO.OO0.Oo.(this);
		}

		/// <summary>
		/// 删除所有控件
		/// </summary>
		// Token: 0x06003FA2 RID: 16290 RVA: 0x001D182C File Offset: 0x001CFA2C
		public void ClearControl()
		{
			for (int i = base.Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = base.Controls[i];
				O_0_OoOoO.O__o0O__oO._.(base.Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(this);
		}

		/// <summary>
		/// 返回一个集合，包括所有顶层子控件
		/// </summary>
		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06003FA3 RID: 16291 RVA: 0x001D1870 File Offset: 0x001CFA70
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this);
			}
		}

		// Token: 0x040019E7 RID: 6631
		private string <<EMPTY_NAME>>;
	}
}
