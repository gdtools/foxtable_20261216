using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;
using C1.Win.C1Ribbon;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004C9 RID: 1225
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000 : C1RibbonForm
	{
		// Token: 0x0600509A RID: 20634 RVA: 0x0023A3F4 File Offset: 0x002385F4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OOo00._. != null)
				{
					this.OOo00._..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600509B RID: 20635 RVA: 0x0023A434 File Offset: 0x00238634
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO._ooo0.(new C1Ribbon());
			this.o_.000_.(new RibbonApplicationMenu());
			this.o_.000_.(new RibbonConfigToolBar());
			this.o_.000_.(new RibbonQat());
			this.o_.000_.(new RibbonTopToolBar());
			this.o_.000_.(new RibbonBottomToolBar());
			this.oO._ooo0.(new GroupBox());
			this.o_.000_.(new LinkLabel());
			this.oO._ooo0.(new C1ComboBox());
			this.oO._ooo0.(new C1CommandHolder());
			((ISupportInitialize)this.O0O_.O__0o.()).BeginInit();
			this.O0O_.O__0o.().SuspendLayout();
			((ISupportInitialize)this.O0O_.O__0o.()).BeginInit();
			base.SuspendLayout();
			this.O0O_.O__0o.().ApplicationMenuHolder = this.oO._ooo0.();
			this.O0O_.O__0o.().BottomToolBarHolder = this.oO._ooo0.();
			this.O0O_.O__0o.().ConfigToolBarHolder = this.oO._ooo0.();
			this.O0O_.O__0o.().Location = new Point(0, 0);
			this.O0O_.O__0o.().Name = "C1Ribbon1";
			this.O0O_.O__0o.().QatHolder = this.oO._ooo0.();
			this.O0O_.O__0o.().Size = new Size(669, 47);
			this.O0O_.O__0o.().TopToolBarHolder = this.oO._ooo0.();
			this.oO._ooo0.().Name = "RibbonApplicationMenu1";
			this.oO._ooo0.().Name = "RibbonConfigToolBar1";
			this.oO._ooo0.().Name = "RibbonQat1";
			this.oO._ooo0.().Name = "RibbonTopToolBar1";
			this.oO._ooo0.().Name = "RibbonBottomToolBar1";
			this.O0O_.O__0o.().Anchor = AnchorStyles.None;
			this.O0O_.O__0o.().Controls.Add(this.O0O_.O__0o.());
			this.O0O_.O__0o.().Controls.Add(this.O0O_.O__0o.());
			this.O0O_.O__0o.().Location = new Point(200, 164);
			this.O0O_.O__0o.().Name = "GroupBox1";
			this.O0O_.O__0o.().Size = new Size(269, 159);
			this.O0O_.O__0o.().TabIndex = 2;
			this.O0O_.O__0o.().TabStop = false;
			this.O0O_.O__0o.().Text = "快捷菜单测试";
			this.O0O_.O__0o.().AutoSize = true;
			this.O0O_.O__0o.().Location = new Point(54, 86);
			this.O0O_.O__0o.().Name = "LinkLabel1";
			this.O0O_.O__0o.().Size = new Size(161, 12);
			this.O0O_.O__0o.().TabIndex = 1;
			this.O0O_.O__0o.().TabStop = true;
			this.O0O_.O__0o.().Text = "右击此处测试选定的快捷菜单";
			this.O0O_.O__0o.().DropDownStyle = DropDownStyle.DropDownList;
			this.O0O_.O__0o.().Location = new Point(52, 30);
			this.O0O_.O__0o.().Name = "ContextMenuList";
			this.O0O_.O__0o.().Size = new Size(165, 20);
			this.O0O_.O__0o.().TabIndex = 0;
			this.O0O_.O__0o.().Owner = this;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(669, 487);
			base.Controls.Add(this.O0O_.O__0o.());
			base.Controls.Add(this.O0O_.O__0o.());
			base.Name = "OOo....o";
			base.ShowInTaskbar = false;
			this.Text = "frmRebbionPreview";
			base.VisualStyleHolder = C1.Win.C1Ribbon.VisualStyle.Windows7;
			((ISupportInitialize)this.O0O_.O__0o.()).EndInit();
			this.O0O_.O__0o.().ResumeLayout(false);
			this.O0O_.O__0o.().PerformLayout();
			((ISupportInitialize)this.O0O_.O__0o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600509C RID: 20636 RVA: 0x0023A7D7 File Offset: 0x002389D7
		[CompilerGenerated]
		internal virtual C1Ribbon <<EMPTY_NAME>>()
		{
			return this.o_.000_.;
		}

		// Token: 0x0600509D RID: 20637 RVA: 0x0023A7DF File Offset: 0x002389DF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Ribbon A_0)
		{
			this.o_.000_. = A_0;
		}

		// Token: 0x0600509E RID: 20638 RVA: 0x0023A7E8 File Offset: 0x002389E8
		[CompilerGenerated]
		internal virtual RibbonApplicationMenu <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x0600509F RID: 20639 RVA: 0x0023A7F0 File Offset: 0x002389F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonApplicationMenu A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x060050A0 RID: 20640 RVA: 0x0023A7F9 File Offset: 0x002389F9
		[CompilerGenerated]
		internal virtual RibbonConfigToolBar <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x060050A1 RID: 20641 RVA: 0x0023A801 File Offset: 0x00238A01
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonConfigToolBar A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x060050A2 RID: 20642 RVA: 0x0023A80A File Offset: 0x00238A0A
		[CompilerGenerated]
		internal virtual RibbonQat <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x060050A3 RID: 20643 RVA: 0x0023A812 File Offset: 0x00238A12
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonQat A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x060050A4 RID: 20644 RVA: 0x0023A81B File Offset: 0x00238A1B
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.o_.000_.;
		}

		// Token: 0x060050A5 RID: 20645 RVA: 0x0023A823 File Offset: 0x00238A23
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.o_.000_. = A_0;
		}

		// Token: 0x060050A6 RID: 20646 RVA: 0x0023A82C File Offset: 0x00238A2C
		[CompilerGenerated]
		internal virtual LinkLabel <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x060050A7 RID: 20647 RVA: 0x0023A834 File Offset: 0x00238A34
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(LinkLabel A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x060050A8 RID: 20648 RVA: 0x0023A83D File Offset: 0x00238A3D
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o_.000_.;
		}

		// Token: 0x060050A9 RID: 20649 RVA: 0x0023A848 File Offset: 0x00238A48
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.Oo.O_O_.);
			C1ComboBox c1ComboBox = this.o_.000_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o_.000_. = A_0;
			c1ComboBox = this.o_.000_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x060050AA RID: 20650 RVA: 0x0023A88B File Offset: 0x00238A8B
		[CompilerGenerated]
		internal virtual C1CommandHolder <<EMPTY_NAME>>()
		{
			return this.o_.000_.;
		}

		// Token: 0x060050AB RID: 20651 RVA: 0x0023A893 File Offset: 0x00238A93
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CommandHolder A_0)
		{
			this.o_.000_. = A_0;
		}

		// Token: 0x060050AC RID: 20652 RVA: 0x0023A89C File Offset: 0x00238A9C
		[CompilerGenerated]
		internal virtual RibbonBottomToolBar <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x060050AD RID: 20653 RVA: 0x0023A8A4 File Offset: 0x00238AA4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonBottomToolBar A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x060050AE RID: 20654 RVA: 0x0023A8AD File Offset: 0x00238AAD
		[CompilerGenerated]
		internal virtual RibbonTopToolBar <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x060050AF RID: 20655 RVA: 0x0023A8B5 File Offset: 0x00238AB5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonTopToolBar A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x060050B0 RID: 20656 RVA: 0x0023A8C0 File Offset: 0x00238AC0
		public O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000()
		{
			base.Load += this.O0O_.O__0o.;
			base.FormClosed += this.O0O_.O__0o.;
			this.OOo00._. = new Dictionary<string, O0_OOOO>();
			this.oO._ooo0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060050B1 RID: 20657 RVA: 0x0023A920 File Offset: 0x00238B20
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OOo00._..ContainsKey(this.O0O_.O__0o.().SelectedItem.ToString()))
			{
				this.O0O_.O__0o.().SetC1ContextMenu(this.O0O_.O__0o.(), this.OOo00._.[this.O0O_.O__0o.().SelectedItem.ToString()]);
			}
		}

		// Token: 0x060050B2 RID: 20658 RVA: 0x0023A976 File Offset: 0x00238B76
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.WindowState = FormWindowState.Maximized;
			this.O0O_.O__0o.().VisualStyle = Main.O0.oOO00..oOo_Oo.0Oooo.().VisualStyle;
			this.O0O_.O__0o.().HideAppMenuWithTHR = true;
		}

		// Token: 0x060050B3 RID: 20659 RVA: 0x0023A9A5 File Offset: 0x00238BA5
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04002129 RID: 8489
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400212A RID: 8490
		[CompilerGenerated]
		private C1Ribbon <<EMPTY_NAME>>;

		// Token: 0x0400212B RID: 8491
		[CompilerGenerated]
		private RibbonApplicationMenu <<EMPTY_NAME>>;

		// Token: 0x0400212C RID: 8492
		[CompilerGenerated]
		private RibbonConfigToolBar <<EMPTY_NAME>>;

		// Token: 0x0400212D RID: 8493
		[CompilerGenerated]
		private RibbonQat <<EMPTY_NAME>>;

		// Token: 0x0400212E RID: 8494
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x0400212F RID: 8495
		[CompilerGenerated]
		private LinkLabel <<EMPTY_NAME>>;

		// Token: 0x04002130 RID: 8496
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04002131 RID: 8497
		[CompilerGenerated]
		private C1CommandHolder <<EMPTY_NAME>>;

		// Token: 0x04002132 RID: 8498
		[CompilerGenerated]
		private RibbonBottomToolBar <<EMPTY_NAME>>;

		// Token: 0x04002133 RID: 8499
		[CompilerGenerated]
		private RibbonTopToolBar <<EMPTY_NAME>>;

		// Token: 0x04002134 RID: 8500
		internal Dictionary<string, O0_OOOO> <<EMPTY_NAME>>;
	}
}
