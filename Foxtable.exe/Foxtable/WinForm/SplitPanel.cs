using System;
using System.Collections;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000537 RID: 1335
	[o_00__("1918")]
	[ComVisible(true)]
	public class SplitPanel : Control
	{
		// Token: 0x0600595B RID: 22875 RVA: 0x00260476 File Offset: 0x0025E676
		public SplitPanel(SplitterPanel A_0) : base(A_0, ControlTypeEnum.Panel)
		{
			this.ooO_O0oo.oO. = A_0;
		}

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x0600595C RID: 22876 RVA: 0x00260488 File Offset: 0x0025E688
		// (set) Token: 0x0600595D RID: 22877 RVA: 0x00260495 File Offset: 0x0025E695
		public BorderStyle BorderStyle
		{
			get
			{
				return this.ooO_O0oo.oO..BorderStyle;
			}
			set
			{
				this.ooO_O0oo.oO..BorderStyle = value;
			}
		}

		/// <summary>
		/// 是否自动出现滚动条
		/// </summary>
		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x0600595E RID: 22878 RVA: 0x002604A3 File Offset: 0x0025E6A3
		// (set) Token: 0x0600595F RID: 22879 RVA: 0x002604B0 File Offset: 0x0025E6B0
		public bool AutoScroll
		{
			get
			{
				return this.ooO_O0oo.oO..AutoScroll;
			}
			set
			{
				this.ooO_O0oo.oO..AutoScroll = value;
			}
		}

		/// <summary>
		/// 设置分区的扩展尺寸
		/// </summary>
		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x06005960 RID: 22880 RVA: 0x002604BE File Offset: 0x0025E6BE
		// (set) Token: 0x06005961 RID: 22881 RVA: 0x002604CB File Offset: 0x0025E6CB
		public Size ExtendSize
		{
			get
			{
				return this.ooO_O0oo.oO..AutoScrollMinSize;
			}
			set
			{
				this.ooO_O0oo.oO..AutoScrollMinSize = value;
			}
		}

		/// <summary>
		/// 是否隐藏此分区
		/// </summary>
		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x06005962 RID: 22882 RVA: 0x002604DC File Offset: 0x0025E6DC
		// (set) Token: 0x06005963 RID: 22883 RVA: 0x0026051C File Offset: 0x0025E71C
		public bool Collapsed
		{
			get
			{
				SplitContainer splitContainer = (SplitContainer)this.ooO_O0oo.oO..Parent;
				bool result;
				if (this.ooO_O0oo.oO. == splitContainer.Panel1)
				{
					result = splitContainer.Panel1Collapsed;
				}
				else
				{
					result = splitContainer.Panel2Collapsed;
				}
				return result;
			}
			set
			{
				SplitContainer splitContainer = (SplitContainer)this.ooO_O0oo.oO..Parent;
				if (this.ooO_O0oo.oO. == splitContainer.Panel1)
				{
					splitContainer.Panel1Collapsed = value;
					return;
				}
				splitContainer.Panel2Collapsed = value;
			}
		}

		/// <summary>
		/// 增加控件
		/// </summary>
		/// <param name="Control">要增加的控件</param>
		// Token: 0x06005964 RID: 22884 RVA: 0x00260558 File Offset: 0x0025E758
		[o_00__("1912")]
		public void AddControl(Control Control)
		{
			this.ooO_O0oo.oO..Controls.Add(Control.BaseControl);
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
		// Token: 0x06005965 RID: 22885 RVA: 0x002605BC File Offset: 0x0025E7BC
		[o_00__("1912")]
		public void RemoveControl(string Name)
		{
			try
			{
				foreach (object obj in this.ooO_O0oo.oO..Controls)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, Name, true) == 0)
					{
						O_0_OoOoO.O__o0O__oO._.(this.ooO_O0oo.oO..Controls, control);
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
			O_0_OoOoO.OO0.Oo.(this.ooO_O0oo.oO.);
		}

		/// <summary>
		/// 删除所有控件
		/// </summary>
		// Token: 0x06005966 RID: 22886 RVA: 0x00260644 File Offset: 0x0025E844
		public void ClearControl()
		{
			for (int i = this.ooO_O0oo.oO..Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = this.ooO_O0oo.oO..Controls[i];
				O_0_OoOoO.O__o0O__oO._.(this.ooO_O0oo.oO..Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(this.ooO_O0oo.oO.);
		}

		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x06005967 RID: 22887 RVA: 0x0026069C File Offset: 0x0025E89C
		internal new SplitterPanel BaseControl
		{
			get
			{
				return this.ooO_O0oo.oO.;
			}
		}

		/// <summary>
		/// 返回一个集合，包括所有顶层子控件
		/// </summary>
		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x06005968 RID: 22888 RVA: 0x002606A4 File Offset: 0x0025E8A4
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this.ooO_O0oo.oO.);
			}
		}

		// Token: 0x0400232E RID: 9006
		private SplitterPanel <<EMPTY_NAME>>;
	}
}
