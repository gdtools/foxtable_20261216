using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000176 RID: 374
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class O\u3000O\u3002 : Form
	{
		// Token: 0x0600116C RID: 4460 RVA: 0x0006C118 File Offset: 0x0006A318
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O.o_0_o__. != null)
				{
					this.O.o_0_o__..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x0006C158 File Offset: 0x0006A358
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o.OOO0__O__o.(new GroupBox());
			this.o.OOO0__O__o.(new LinkLabel());
			this.o.OOO0__O__o.(new C1ComboBox());
			this.o.OOO0__O__o.().SuspendLayout();
			base.SuspendLayout();
			this.o.OOO0__O__o.().Anchor = AnchorStyles.None;
			this.o.OOO0__O__o.().Controls.Add(this.o.OOO0__O__o.());
			this.o.OOO0__O__o.().Controls.Add(this.o.OOO0__O__o.());
			this.o.OOO0__O__o.().Location = new Point(183, 149);
			this.o.OOO0__O__o.().Name = "GroupBox1";
			this.o.OOO0__O__o.().Size = new Size(269, 99);
			this.o.OOO0__O__o.().TabIndex = 3;
			this.o.OOO0__O__o.().TabStop = false;
			this.o.OOO0__O__o.().Text = "快捷菜单测试";
			this.o.OOO0__O__o.().AutoSize = true;
			this.o.OOO0__O__o.().Location = new Point(54, 67);
			this.o.OOO0__O__o.().Name = "LinkLabel1";
			this.o.OOO0__O__o.().Size = new Size(161, 12);
			this.o.OOO0__O__o.().TabIndex = 1;
			this.o.OOO0__O__o.().TabStop = true;
			this.o.OOO0__O__o.().Text = "右击此处测试选定的快捷菜单";
			this.o.OOO0__O__o.().DropDownStyle = DropDownStyle.DropDownList;
			this.o.OOO0__O__o.().Location = new Point(52, 27);
			this.o.OOO0__O__o.().Name = "ContextMenuList";
			this.o.OOO0__O__o.().Size = new Size(165, 20);
			this.o.OOO0__O__o.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(635, 435);
			base.Controls.Add(this.o.OOO0__O__o.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o..o.O.0";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "窗口菜单预览";
			this.o.OOO0__O__o.().ResumeLayout(false);
			this.o.OOO0__O__o.().PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0006C393 File Offset: 0x0006A593
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.O.o_0_o__.;
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x0006C39B File Offset: 0x0006A59B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.O.o_0_o__. = A_0;
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x0006C3A4 File Offset: 0x0006A5A4
		[CompilerGenerated]
		internal virtual LinkLabel <<EMPTY_NAME>>()
		{
			return this.O.o_0_o__.;
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x0006C3AC File Offset: 0x0006A5AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(LinkLabel A_0)
		{
			this.O.o_0_o__. = A_0;
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x0006C3B5 File Offset: 0x0006A5B5
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o.OOO0__O__o.;
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x0006C3C0 File Offset: 0x0006A5C0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O__oO0__O._O.);
			C1ComboBox c1ComboBox = this.o.OOO0__O__o.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o.OOO0__O__o. = A_0;
			c1ComboBox = this.o.OOO0__O__o.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x0006C404 File Offset: 0x0006A604
		public O\u3000O\u3002()
		{
			base.FormClosed += this.o.OOO0__O__o.;
			this.O.o_0_o__. = new Dictionary<string, ToolStrip>();
			this.O.o_0_o__. = "(default)";
			this.o.OOO0__O__o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x0006C45C File Offset: 0x0006A65C
		internal void <<EMPTY_NAME>>(string A_0)
		{
			o_oOOO0__0 o_oOOO0__ = new o_oOOO0__0(A_0, null);
			o_oOOO0__.ooO0.o. = this.O.o_0_o__.;
			o_oOOO0__.O0._Oo__OOO.();
			this.O.o_0_o__. = o_oOOO0__.O0._Oo__OOO.;
			List<string> list = new List<string>();
			list.AddRange(this.O.o_0_o__..Keys);
			for (int i = list.Count - 1; i >= 0; i += -1)
			{
				ToolStrip toolStrip = this.O.o_0_o__.[list[i]];
				if (toolStrip is ContextMenuStrip)
				{
					this.o.OOO0__O__o.().Items.Add(list[i]);
				}
				else
				{
					base.Controls.Add(toolStrip);
				}
			}
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x0006C4FA File Offset: 0x0006A6FA
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o.OOO0__O__o.().ContextMenuStrip = (ContextMenuStrip)this.O.o_0_o__.[this.o.OOO0__O__o.().SelectedItem.ToString()];
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x0006C527 File Offset: 0x0006A727
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000696 RID: 1686
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000697 RID: 1687
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04000698 RID: 1688
		[CompilerGenerated]
		private LinkLabel <<EMPTY_NAME>>;

		// Token: 0x04000699 RID: 1689
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400069A RID: 1690
		private Dictionary<string, ToolStrip> <<EMPTY_NAME>>;

		// Token: 0x0400069B RID: 1691
		internal string <<EMPTY_NAME>>;
	}
}
