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
	// Token: 0x020004B7 RID: 1207
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000 : C1RibbonForm
	{
		// Token: 0x06004DDD RID: 19933 RVA: 0x00203204 File Offset: 0x00201404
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

		// Token: 0x06004DDE RID: 19934 RVA: 0x00203244 File Offset: 0x00201444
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

		// Token: 0x06004DDF RID: 19935 RVA: 0x002035E7 File Offset: 0x002017E7
		[CompilerGenerated]
		internal virtual C1Ribbon <<EMPTY_NAME>>()
		{
			return this.o_.000_.;
		}

		// Token: 0x06004DE0 RID: 19936 RVA: 0x002035EF File Offset: 0x002017EF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Ribbon A_0)
		{
			this.o_.000_. = A_0;
		}

		// Token: 0x06004DE1 RID: 19937 RVA: 0x002035F8 File Offset: 0x002017F8
		[CompilerGenerated]
		internal virtual RibbonApplicationMenu <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x06004DE2 RID: 19938 RVA: 0x00203600 File Offset: 0x00201800
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonApplicationMenu A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x06004DE3 RID: 19939 RVA: 0x00203609 File Offset: 0x00201809
		[CompilerGenerated]
		internal virtual RibbonConfigToolBar <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x06004DE4 RID: 19940 RVA: 0x00203611 File Offset: 0x00201811
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonConfigToolBar A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x06004DE5 RID: 19941 RVA: 0x0020361A File Offset: 0x0020181A
		[CompilerGenerated]
		internal virtual RibbonQat <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x06004DE6 RID: 19942 RVA: 0x00203622 File Offset: 0x00201822
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonQat A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x06004DE7 RID: 19943 RVA: 0x0020362B File Offset: 0x0020182B
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.o_.000_.;
		}

		// Token: 0x06004DE8 RID: 19944 RVA: 0x00203633 File Offset: 0x00201833
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.o_.000_. = A_0;
		}

		// Token: 0x06004DE9 RID: 19945 RVA: 0x0020363C File Offset: 0x0020183C
		[CompilerGenerated]
		internal virtual LinkLabel <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x06004DEA RID: 19946 RVA: 0x00203644 File Offset: 0x00201844
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(LinkLabel A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x06004DEB RID: 19947 RVA: 0x0020364D File Offset: 0x0020184D
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o_.000_.;
		}

		// Token: 0x06004DEC RID: 19948 RVA: 0x00203658 File Offset: 0x00201858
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

		// Token: 0x06004DED RID: 19949 RVA: 0x0020369B File Offset: 0x0020189B
		[CompilerGenerated]
		internal virtual C1CommandHolder <<EMPTY_NAME>>()
		{
			return this.o_.000_.;
		}

		// Token: 0x06004DEE RID: 19950 RVA: 0x002036A3 File Offset: 0x002018A3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CommandHolder A_0)
		{
			this.o_.000_. = A_0;
		}

		// Token: 0x06004DEF RID: 19951 RVA: 0x002036AC File Offset: 0x002018AC
		[CompilerGenerated]
		internal virtual RibbonBottomToolBar <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x06004DF0 RID: 19952 RVA: 0x002036B4 File Offset: 0x002018B4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonBottomToolBar A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x06004DF1 RID: 19953 RVA: 0x002036BD File Offset: 0x002018BD
		[CompilerGenerated]
		internal virtual RibbonTopToolBar <<EMPTY_NAME>>()
		{
			return this.OOo00._.;
		}

		// Token: 0x06004DF2 RID: 19954 RVA: 0x002036C5 File Offset: 0x002018C5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonTopToolBar A_0)
		{
			this.OOo00._. = A_0;
		}

		// Token: 0x06004DF3 RID: 19955 RVA: 0x002036D0 File Offset: 0x002018D0
		public O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000()
		{
			base.Load += this.O0O_.O__0o.;
			base.FormClosed += this.O0O_.O__0o.;
			this.OOo00._. = new Dictionary<string, O0_OOOO>();
			this.oO._ooo0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06004DF4 RID: 19956 RVA: 0x00203730 File Offset: 0x00201930
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OOo00._..ContainsKey(this.O0O_.O__0o.().SelectedItem.ToString()))
			{
				this.O0O_.O__0o.().SetC1ContextMenu(this.O0O_.O__0o.(), this.OOo00._.[this.O0O_.O__0o.().SelectedItem.ToString()]);
			}
		}

		// Token: 0x06004DF5 RID: 19957 RVA: 0x00203786 File Offset: 0x00201986
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.WindowState = FormWindowState.Maximized;
			this.O0O_.O__0o.().VisualStyle = Main.O0.oOO00..oOo_Oo.0Oooo.().VisualStyle;
			this.O0O_.O__0o.().HideAppMenuWithTHR = true;
		}

		// Token: 0x06004DF6 RID: 19958 RVA: 0x002037B5 File Offset: 0x002019B5
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04002039 RID: 8249
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400203A RID: 8250
		[CompilerGenerated]
		private C1Ribbon <<EMPTY_NAME>>;

		// Token: 0x0400203B RID: 8251
		[CompilerGenerated]
		private RibbonApplicationMenu <<EMPTY_NAME>>;

		// Token: 0x0400203C RID: 8252
		[CompilerGenerated]
		private RibbonConfigToolBar <<EMPTY_NAME>>;

		// Token: 0x0400203D RID: 8253
		[CompilerGenerated]
		private RibbonQat <<EMPTY_NAME>>;

		// Token: 0x0400203E RID: 8254
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x0400203F RID: 8255
		[CompilerGenerated]
		private LinkLabel <<EMPTY_NAME>>;

		// Token: 0x04002040 RID: 8256
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04002041 RID: 8257
		[CompilerGenerated]
		private C1CommandHolder <<EMPTY_NAME>>;

		// Token: 0x04002042 RID: 8258
		[CompilerGenerated]
		private RibbonBottomToolBar <<EMPTY_NAME>>;

		// Token: 0x04002043 RID: 8259
		[CompilerGenerated]
		private RibbonTopToolBar <<EMPTY_NAME>>;

		// Token: 0x04002044 RID: 8260
		internal Dictionary<string, O0_OOOO> <<EMPTY_NAME>>;
	}
}
