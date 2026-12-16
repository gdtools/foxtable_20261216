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
	// Token: 0x02000183 RID: 387
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class O\u3000O\u3002 : Form
	{
		// Token: 0x06001272 RID: 4722 RVA: 0x0008154C File Offset: 0x0007F74C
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

		// Token: 0x06001273 RID: 4723 RVA: 0x0008158C File Offset: 0x0007F78C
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

		// Token: 0x06001274 RID: 4724 RVA: 0x000817C7 File Offset: 0x0007F9C7
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.O.o_0_o__.;
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x000817CF File Offset: 0x0007F9CF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.O.o_0_o__. = A_0;
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x000817D8 File Offset: 0x0007F9D8
		[CompilerGenerated]
		internal virtual LinkLabel <<EMPTY_NAME>>()
		{
			return this.O.o_0_o__.;
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x000817E0 File Offset: 0x0007F9E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(LinkLabel A_0)
		{
			this.O.o_0_o__. = A_0;
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x000817E9 File Offset: 0x0007F9E9
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o.OOO0__O__o.;
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x000817F4 File Offset: 0x0007F9F4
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

		// Token: 0x0600127A RID: 4730 RVA: 0x00081838 File Offset: 0x0007FA38
		public O\u3000O\u3002()
		{
			base.FormClosed += this.o.OOO0__O__o.;
			this.O.o_0_o__. = new Dictionary<string, ToolStrip>();
			this.O.o_0_o__. = "(default)";
			this.o.OOO0__O__o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x00081890 File Offset: 0x0007FA90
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

		// Token: 0x0600127C RID: 4732 RVA: 0x0008192E File Offset: 0x0007FB2E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o.OOO0__O__o.().ContextMenuStrip = (ContextMenuStrip)this.O.o_0_o__.[this.o.OOO0__O__o.().SelectedItem.ToString()];
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x0008195B File Offset: 0x0007FB5B
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400070A RID: 1802
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400070B RID: 1803
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x0400070C RID: 1804
		[CompilerGenerated]
		private LinkLabel <<EMPTY_NAME>>;

		// Token: 0x0400070D RID: 1805
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400070E RID: 1806
		private Dictionary<string, ToolStrip> <<EMPTY_NAME>>;

		// Token: 0x0400070F RID: 1807
		internal string <<EMPTY_NAME>>;
	}
}
