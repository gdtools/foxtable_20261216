using System;
using System.Collections;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 面板
	/// </summary>
	// Token: 0x02000531 RID: 1329
	[ComVisible(true)]
	public class Panel : Control
	{
		// Token: 0x060058AC RID: 22700 RVA: 0x0025F56A File Offset: 0x0025D76A
		public Panel(Panel A_0) : base(A_0, ControlTypeEnum.Panel)
		{
			this.O0__o00_0_.0_. = A_0;
		}

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x060058AD RID: 22701 RVA: 0x0025F57C File Offset: 0x0025D77C
		// (set) Token: 0x060058AE RID: 22702 RVA: 0x0025F589 File Offset: 0x0025D789
		[o_00__("1915")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O0__o00_0_.0_..BorderStyle;
			}
			set
			{
				this.O0__o00_0_.0_..BorderStyle = value;
			}
		}

		/// <summary>
		/// 当面板中的控件位置或大小超出面板范围时，是否自动出现滚动条
		/// </summary>
		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x060058AF RID: 22703 RVA: 0x0025F597 File Offset: 0x0025D797
		// (set) Token: 0x060058B0 RID: 22704 RVA: 0x0025F5A4 File Offset: 0x0025D7A4
		public bool AutoScroll
		{
			get
			{
				return this.O0__o00_0_.0_..AutoScroll;
			}
			set
			{
				this.O0__o00_0_.0_..AutoScroll = value;
			}
		}

		/// <summary>
		/// 返回或设置滚动条位置
		/// </summary>
		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x060058B1 RID: 22705 RVA: 0x0025F5B2 File Offset: 0x0025D7B2
		// (set) Token: 0x060058B2 RID: 22706 RVA: 0x0025F5BF File Offset: 0x0025D7BF
		[o_00__("2398")]
		public Point ScrollPosition
		{
			get
			{
				return this.O0__o00_0_.0_..AutoScrollPosition;
			}
			set
			{
				this.O0__o00_0_.0_..AutoScrollPosition = value;
			}
		}

		/// <summary>
		/// 扩展尺寸
		/// </summary>
		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x060058B3 RID: 22707 RVA: 0x0025F5CD File Offset: 0x0025D7CD
		// (set) Token: 0x060058B4 RID: 22708 RVA: 0x0025F5DA File Offset: 0x0025D7DA
		[o_00__("0811")]
		public Size ExtendSize
		{
			get
			{
				return this.O0__o00_0_.0_..AutoScrollMinSize;
			}
			set
			{
				this.O0__o00_0_.0_..AutoScrollMinSize = value;
			}
		}

		/// <summary>
		/// 增加控件
		/// </summary>
		/// <param name="Control">要增加的控件</param>
		// Token: 0x060058B5 RID: 22709 RVA: 0x0025F5E8 File Offset: 0x0025D7E8
		[o_00__("1912")]
		public void AddControl(Control Control)
		{
			this.O0__o00_0_.0_..Controls.Add(Control.BaseControl);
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
		// Token: 0x060058B6 RID: 22710 RVA: 0x0025F64C File Offset: 0x0025D84C
		[o_00__("1912")]
		public void RemoveControl(string Name)
		{
			try
			{
				foreach (object obj in this.O0__o00_0_.0_..Controls)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, Name, true) == 0)
					{
						O_0_OoOoO.O__o0O__oO._.(this.O0__o00_0_.0_..Controls, control);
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
			O_0_OoOoO.OO0.Oo.(this.O0__o00_0_.0_.);
		}

		/// <summary>
		/// 删除所有控件
		/// </summary>
		// Token: 0x060058B7 RID: 22711 RVA: 0x0025F6D4 File Offset: 0x0025D8D4
		public void ClearControl()
		{
			for (int i = this.O0__o00_0_.0_..Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = this.O0__o00_0_.0_..Controls[i];
				O_0_OoOoO.O__o0O__oO._.(this.O0__o00_0_.0_..Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(this.O0__o00_0_.0_.);
		}

		/// <summary>
		/// 返回一个集合，包括所有顶层子控件
		/// </summary>
		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x060058B8 RID: 22712 RVA: 0x0025F72C File Offset: 0x0025D92C
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this.O0__o00_0_.0_.);
			}
		}

		// Token: 0x04002312 RID: 8978
		private Panel <<EMPTY_NAME>>;
	}
}
