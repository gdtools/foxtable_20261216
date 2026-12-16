using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 导航栏页面
	/// </summary>
	// Token: 0x020003C8 RID: 968
	[ComVisible(true)]
	[o_00__("0877")]
	public class NavPage : C1NavBarPanel
	{
		/// <summary>
		/// 页面标题
		/// </summary>
		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06003F79 RID: 16249 RVA: 0x001D1294 File Offset: 0x001CF494
		// (set) Token: 0x06003F7A RID: 16250 RVA: 0x001D12A1 File Offset: 0x001CF4A1
		[o_00__("0880")]
		public string HeaderText
		{
			get
			{
				return base.Button.PanelHeader;
			}
			set
			{
				base.Button.PanelHeader = value;
			}
		}

		/// <summary>
		/// 按钮标题
		/// </summary>
		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06003F7B RID: 16251 RVA: 0x001D12AF File Offset: 0x001CF4AF
		// (set) Token: 0x06003F7C RID: 16252 RVA: 0x001D12BC File Offset: 0x001CF4BC
		public string ButtonText
		{
			get
			{
				return base.Button.Text;
			}
			set
			{
				base.Button.Text = value;
			}
		}

		/// <summary>
		/// 页面的按钮图标文件
		/// </summary>
		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06003F7D RID: 16253 RVA: 0x001D12CA File Offset: 0x001CF4CA
		// (set) Token: 0x06003F7E RID: 16254 RVA: 0x001D12D2 File Offset: 0x001CF4D2
		[o_00__("0881")]
		public string ButtonImageFile
		{
			get
			{
				return this.O0__o00_0_.0_.;
			}
			set
			{
				this.O0__o00_0_.0_. = value;
				base.Button.Image = OO_00oOO.GetImage(value);
			}
		}

		/// <summary>
		/// 页面的按钮小图标文件
		/// </summary>
		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06003F7F RID: 16255 RVA: 0x001D12EC File Offset: 0x001CF4EC
		// (set) Token: 0x06003F80 RID: 16256 RVA: 0x001D12F4 File Offset: 0x001CF4F4
		public string ButtonSmallImageFile
		{
			get
			{
				return this.Oo00O0_OO._0.;
			}
			set
			{
				this.Oo00O0_OO._0. = value;
				base.Button.SmallImage = OO_00oOO.GetImage(value);
			}
		}

		/// <summary>
		/// 页面是否可见
		/// </summary>
		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06003F81 RID: 16257 RVA: 0x001D130E File Offset: 0x001CF50E
		// (set) Token: 0x06003F82 RID: 16258 RVA: 0x001D1316 File Offset: 0x001CF516
		public new bool Visible
		{
			get
			{
				return base.PanelVisible;
			}
			set
			{
				base.PanelVisible = value;
			}
		}

		/// <summary>
		/// 增加控件
		/// </summary>
		/// <param name="Control">要增加的控件</param>
		// Token: 0x06003F83 RID: 16259 RVA: 0x001D1320 File Offset: 0x001CF520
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
		// Token: 0x06003F84 RID: 16260 RVA: 0x001D137C File Offset: 0x001CF57C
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
		// Token: 0x06003F85 RID: 16261 RVA: 0x001D13F4 File Offset: 0x001CF5F4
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
		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06003F86 RID: 16262 RVA: 0x001D1438 File Offset: 0x001CF638
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this);
			}
		}

		// Token: 0x040019E1 RID: 6625
		private string <<EMPTY_NAME>>;

		// Token: 0x040019E2 RID: 6626
		private string <<EMPTY_NAME>>;
	}
}
