using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 分组框
	/// </summary>
	// Token: 0x0200052A RID: 1322
	[ComVisible(true)]
	public class GroupBox : Control
	{
		// Token: 0x06005821 RID: 22561 RVA: 0x0025E3FA File Offset: 0x0025C5FA
		public GroupBox(GroupBox A_0) : base(A_0, ControlTypeEnum.GroupBox)
		{
			this.oO_o0oO0O.oO. = A_0;
		}

		/// <summary>
		/// 标题
		/// </summary>
		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x06005822 RID: 22562 RVA: 0x0025E40C File Offset: 0x0025C60C
		// (set) Token: 0x06005823 RID: 22563 RVA: 0x0025E419 File Offset: 0x0025C619
		public string Text
		{
			get
			{
				return this.oO_o0oO0O.oO..Text;
			}
			set
			{
				this.oO_o0oO0O.oO..Text = value;
			}
		}

		/// <summary>
		/// 增加控件
		/// </summary>
		/// <param name="Control">要增加的控件</param>
		// Token: 0x06005824 RID: 22564 RVA: 0x0025E428 File Offset: 0x0025C628
		[o_00__("1912")]
		public void AddControl(Control Control)
		{
			this.oO_o0oO0O.oO..Controls.Add(Control.BaseControl);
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
		// Token: 0x06005825 RID: 22565 RVA: 0x0025E48C File Offset: 0x0025C68C
		[o_00__("1912")]
		public void RemoveControl(string Name)
		{
			try
			{
				foreach (object obj in this.oO_o0oO0O.oO..Controls)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, Name, true) == 0)
					{
						O_0_OoOoO.O__o0O__oO._.(this.oO_o0oO0O.oO..Controls, control);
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
			O_0_OoOoO.OO0.Oo.(this.oO_o0oO0O.oO.);
		}

		/// <summary>
		/// 删除所有控件
		/// </summary>
		// Token: 0x06005826 RID: 22566 RVA: 0x0025E514 File Offset: 0x0025C714
		public void ClearControl()
		{
			for (int i = this.oO_o0oO0O.oO..Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = this.oO_o0oO0O.oO..Controls[i];
				O_0_OoOoO.O__o0O__oO._.(this.oO_o0oO0O.oO..Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(this.oO_o0oO0O.oO.);
		}

		/// <summary>
		/// 返回一个集合，包括所有顶层子控件
		/// </summary>
		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x06005827 RID: 22567 RVA: 0x0025E56C File Offset: 0x0025C76C
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this.oO_o0oO0O.oO.);
			}
		}

		// Token: 0x04002309 RID: 8969
		private GroupBox <<EMPTY_NAME>>;
	}
}
