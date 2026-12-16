using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;
using Foxtable.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000D5 RID: 213
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class O\u3000\u3002_\u3002_\u3002\u3000\u3002\u3002 : Form
	{
		// Token: 0x06000B3A RID: 2874 RVA: 0x00050848 File Offset: 0x0004EA48
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OO0.O_oO. != null)
				{
					this.OO0.O_oO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x00050888 File Offset: 0x0004EA88
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_0.0o.(new C1DockingTab());
			this.O_0._O000o.(new C1DockingTabPage());
			this.o_0.0o.(new C1Button());
			this.o__OO.0ooo_.(new C1TextBox());
			this.OoO_o0._oo_.(new Label());
			this.O0OoO.o0O0o_.(new C1Button());
			this.o.oO0oOOO_o.(new C1Button());
			this.o__OO.0ooo_.(new ListBox());
			this.o__OO.0ooo_.(new C1DockingTabPage());
			this.o__OO.0ooo_.(new Label());
			this.O0.000oOOoo_.(new C1TextBox());
			this.O0.000oOOoo_.(new Label());
			this.OoO_o0._oo_.(new C1TextBox());
			this.O_0._O000o.(new C1Button());
			this.o0oO00.o.(new C1Button());
			this.OoO_o0._oo_.(new ListBox());
			this.oO__.o0o_0O.(new C1Button());
			this.o_oO_0OOoo._o.(new C1Button());
			((ISupportInitialize)this.oOO._OooO__.()).BeginInit();
			this.oOO._OooO__.().SuspendLayout();
			this.O__oOO.__Oo_oo.().SuspendLayout();
			this.ooo0OOo._oo.().SuspendLayout();
			base.SuspendLayout();
			this.oOO._OooO__.().Controls.Add(this.O__oOO.__Oo_oo.());
			this.oOO._OooO__.().Controls.Add(this.ooo0OOo._oo.());
			this.oOO._OooO__.().Location = new Point(12, 12);
			this.oOO._OooO__.().Name = "C1DockingTab1";
			this.oOO._OooO__.().Size = new Size(368, 501);
			this.oOO._OooO__.().TabIndex = 0;
			this.oOO._OooO__.().TabsSpacing = 0;
			this.oOO._OooO__.().TabStyle = TabStyleEnum.WindowsXP;
			this.oOO._OooO__.().VisualStyle = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.oOO._OooO__.().VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.O__oOO.__Oo_oo.().Controls.Add(this.O_00O00.0_0.());
			this.O__oOO.__Oo_oo.().Controls.Add(this.o.0OO0O0oO.());
			this.O__oOO.__Oo_oo.().Controls.Add(this.o.0OO0O0oO.());
			this.O__oOO.__Oo_oo.().Controls.Add(this.O._0OO00.());
			this.O__oOO.__Oo_oo.().Controls.Add(this.oOO_oO.O_00OOo.());
			this.O__oOO.__Oo_oo.().Controls.Add(this.O__oOO.__Oo_oo.());
			this.O__oOO.__Oo_oo.().Location = new Point(2, 26);
			this.O__oOO.__Oo_oo.().Name = "C1DockingTabPage1";
			this.O__oOO.__Oo_oo.().Size = new Size(362, 471);
			this.O__oOO.__Oo_oo.().TabIndex = 0;
			this.O__oOO.__Oo_oo.().Text = "引用";
			this.O_00O00.0_0.().Location = new Point(16, 436);
			this.O_00O00.0_0.().Name = "btnSelectFile";
			this.O_00O00.0_0.().Size = new Size(75, 23);
			this.O_00O00.0_0.().TabIndex = 3;
			this.O_00O00.0_0.().Text = "浏览...";
			this.O_00O00.0_0.().UseVisualStyleBackColor = true;
			this.o.0OO0O0oO.().Location = new Point(16, 405);
			this.o.0OO0O0oO.().Name = "txtFile";
			this.o.0OO0O0oO.().Size = new Size(330, 21);
			this.o.0OO0O0oO.().TabIndex = 2;
			this.o.0OO0O0oO.().AutoSize = true;
			this.o.0OO0O0oO.().Location = new Point(16, 383);
			this.o.0OO0O0oO.().Name = "Label3";
			this.o.0OO0O0oO.().Size = new Size(35, 12);
			this.o.0OO0O0oO.().TabIndex = 1;
			this.o.0OO0O0oO.().Text = "引用:";
			this.O._0OO00.().Location = new Point(271, 436);
			this.O._0OO00.().Name = "btnDeleteRefrence";
			this.O._0OO00.().Size = new Size(75, 23);
			this.O._0OO00.().TabIndex = 5;
			this.O._0OO00.().Text = "删除";
			this.O._0OO00.().UseVisualStyleBackColor = true;
			this.oOO_oO.O_00OOo.().Location = new Point(190, 436);
			this.oOO_oO.O_00OOo.().Name = "btnAddRefrence";
			this.oOO_oO.O_00OOo.().Size = new Size(75, 23);
			this.oOO_oO.O_00OOo.().TabIndex = 4;
			this.oOO_oO.O_00OOo.().Text = "添加";
			this.oOO_oO.O_00OOo.().UseVisualStyleBackColor = true;
			this.O__oOO.__Oo_oo.().FormattingEnabled = true;
			this.O__oOO.__Oo_oo.().IntegralHeight = false;
			this.O__oOO.__Oo_oo.().ItemHeight = 12;
			this.O__oOO.__Oo_oo.().Location = new Point(16, 17);
			this.O__oOO.__Oo_oo.().Name = "lstRefrence";
			this.O__oOO.__Oo_oo.().Size = new Size(330, 352);
			this.O__oOO.__Oo_oo.().TabIndex = 0;
			this.ooo0OOo._oo.().Controls.Add(this.O__oOO.__Oo_oo.());
			this.ooo0OOo._oo.().Controls.Add(this.ooo0OOo._oo.());
			this.ooo0OOo._oo.().Controls.Add(this.ooo0OOo._oo.());
			this.ooo0OOo._oo.().Controls.Add(this.O__oOO.__Oo_oo.());
			this.ooo0OOo._oo.().Controls.Add(this.O0OO._.());
			this.ooo0OOo._oo.().Controls.Add(this.O_OO.oO.());
			this.ooo0OOo._oo.().Controls.Add(this.ooo0OOo._oo.());
			this.ooo0OOo._oo.().Location = new Point(2, 26);
			this.ooo0OOo._oo.().Name = "C1DockingTabPage2";
			this.ooo0OOo._oo.().Size = new Size(362, 471);
			this.ooo0OOo._oo.().TabIndex = 1;
			this.ooo0OOo._oo.().Text = "命名空间";
			this.O__oOO.__Oo_oo.().AutoSize = true;
			this.O__oOO.__Oo_oo.().Location = new Point(16, 406);
			this.O__oOO.__Oo_oo.().Name = "Label2";
			this.O__oOO.__Oo_oo.().Size = new Size(59, 12);
			this.O__oOO.__Oo_oo.().TabIndex = 10;
			this.O__oOO.__Oo_oo.().Text = "空间别名:";
			this.ooo0OOo._oo.().Location = new Point(81, 402);
			this.ooo0OOo._oo.().Name = "txtAlias";
			this.ooo0OOo._oo.().Size = new Size(265, 21);
			this.ooo0OOo._oo.().TabIndex = 2;
			this.ooo0OOo._oo.().AutoSize = true;
			this.ooo0OOo._oo.().Location = new Point(16, 373);
			this.ooo0OOo._oo.().Name = "Label1";
			this.ooo0OOo._oo.().Size = new Size(59, 12);
			this.ooo0OOo._oo.().TabIndex = 8;
			this.ooo0OOo._oo.().Text = "命名空间:";
			this.O__oOO.__Oo_oo.().Location = new Point(81, 369);
			this.O__oOO.__Oo_oo.().Name = "txtSpace";
			this.O__oOO.__Oo_oo.().Size = new Size(265, 21);
			this.O__oOO.__Oo_oo.().TabIndex = 1;
			this.O0OO._.().Location = new Point(271, 435);
			this.O0OO._.().Name = "btnDeleteNameSpace";
			this.O0OO._.().Size = new Size(75, 23);
			this.O0OO._.().TabIndex = 4;
			this.O0OO._.().Text = "删除";
			this.O0OO._.().UseVisualStyleBackColor = true;
			this.O_OO.oO.().Location = new Point(190, 435);
			this.O_OO.oO.().Name = "btnAddNameSpace";
			this.O_OO.oO.().Size = new Size(75, 23);
			this.O_OO.oO.().TabIndex = 3;
			this.O_OO.oO.().Text = "添加";
			this.O_OO.oO.().UseVisualStyleBackColor = true;
			this.ooo0OOo._oo.().FormattingEnabled = true;
			this.ooo0OOo._oo.().IntegralHeight = false;
			this.ooo0OOo._oo.().ItemHeight = 12;
			this.ooo0OOo._oo.().Location = new Point(16, 17);
			this.ooo0OOo._oo.().Name = "lstNameSpace";
			this.ooo0OOo._oo.().Size = new Size(330, 337);
			this.ooo0OOo._oo.().TabIndex = 0;
			this.oOO._OooO__.().Location = new Point(220, 527);
			this.oOO._OooO__.().Name = "Button5";
			this.oOO._OooO__.().Size = new Size(75, 23);
			this.oOO._OooO__.().TabIndex = 0;
			this.oOO._OooO__.().Text = "确定";
			this.oOO._OooO__.().UseVisualStyleBackColor = true;
			this.O0.__.().Location = new Point(301, 527);
			this.O0.__.().Name = "Button6";
			this.O0.__.().Size = new Size(75, 23);
			this.O0.__.().TabIndex = 1;
			this.O0.__.().Text = "取消";
			this.O0.__.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(393, 562);
			base.Controls.Add(this.O0.__.());
			base.Controls.Add(this.oOO._OooO__.());
			base.Controls.Add(this.oOO._OooO__.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.....o.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "外部引用";
			((ISupportInitialize)this.oOO._OooO__.()).EndInit();
			this.oOO._OooO__.().ResumeLayout(false);
			this.O__oOO.__Oo_oo.().ResumeLayout(false);
			this.O__oOO.__Oo_oo.().PerformLayout();
			this.ooo0OOo._oo.().ResumeLayout(false);
			this.ooo0OOo._oo.().PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x000512A2 File Offset: 0x0004F4A2
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.oo0o.O.;
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x000512AA File Offset: 0x0004F4AA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.oo0o.O. = A_0;
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x000512B3 File Offset: 0x0004F4B3
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.oo0o.O.;
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x000512BB File Offset: 0x0004F4BB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.oo0o.O. = A_0;
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x000512C4 File Offset: 0x0004F4C4
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O__._o.;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x000512CC File Offset: 0x0004F4CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O__._o. = A_0;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x000512D5 File Offset: 0x0004F4D5
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.OO0.O_oO.;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x000512DD File Offset: 0x0004F4DD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.OO0.O_oO. = A_0;
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x000512E6 File Offset: 0x0004F4E6
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0o.O.;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x000512F0 File Offset: 0x0004F4F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0O.O_oo.);
			C1Button c1Button = this.oo0o.O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo0o.O. = A_0;
			c1Button = this.oo0o.O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00051333 File Offset: 0x0004F533
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__._o.;
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0005133C File Offset: 0x0004F53C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oooo_OO_Oo.o_.);
			C1Button o__._o. = this.O__._o.;
			if (o__._o. != null)
			{
				o__._o..Click -= value;
			}
			this.O__._o. = A_0;
			o__._o. = this.O__._o.;
			if (o__._o. != null)
			{
				o__._o..Click += value;
			}
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0005137F File Offset: 0x0004F57F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0o0o00O0.O.;
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x00051388 File Offset: 0x0004F588
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_.000__0__.);
			C1Button o_0o0o00O0.O. = this.O_0o0o00O0.O.;
			if (o_0o0o00O0.O. != null)
			{
				o_0o0o00O0.O..Click -= value;
			}
			this.O_0o0o00O0.O. = A_0;
			o_0o0o00O0.O. = this.O_0o0o00O0.O.;
			if (o_0o0o00O0.O. != null)
			{
				o_0o0o00O0.O..Click += value;
			}
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x000513CB File Offset: 0x0004F5CB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0.0__O.;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x000513D4 File Offset: 0x0004F5D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOo.0.);
			C1Button c1Button = this.oO0.0__O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO0.0__O. = A_0;
			c1Button = this.oO0.0__O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x00051417 File Offset: 0x0004F617
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.Oo0_.o0_OOo.;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0005141F File Offset: 0x0004F61F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.Oo0_.o0_OOo. = A_0;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x00051428 File Offset: 0x0004F628
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OO0.O_oO.;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x00051430 File Offset: 0x0004F630
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OO0.O_oO. = A_0;
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x00051439 File Offset: 0x0004F639
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO0.O_oO.;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x00051441 File Offset: 0x0004F641
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO0.O_oO. = A_0;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0005144A File Offset: 0x0004F64A
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.00_O.;
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00051454 File Offset: 0x0004F654
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0000o_.Oo_O_o.);
			C1Button o.00_O. = this.O.00_O.;
			if (o.00_O. != null)
			{
				o.00_O..Click -= value;
			}
			this.O.00_O. = A_0;
			o.00_O. = this.O.00_O.;
			if (o.00_O. != null)
			{
				o.00_O..Click += value;
			}
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x00051497 File Offset: 0x0004F697
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo000o.0__Oo.;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x000514A0 File Offset: 0x0004F6A0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0__oOOO00.0.);
			C1Button c1Button = this.oo000o.0__Oo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo000o.0__Oo. = A_0;
			c1Button = this.oo000o.0__Oo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x000514E3 File Offset: 0x0004F6E3
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo0_.o0_OOo.;
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x000514EB File Offset: 0x0004F6EB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo0_.o0_OOo. = A_0;
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x000514F4 File Offset: 0x0004F6F4
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.Oo0_.o0_OOo.;
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x000514FC File Offset: 0x0004F6FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.Oo0_.o0_OOo. = A_0;
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x00051505 File Offset: 0x0004F705
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O_0_.Oo_o.;
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0005150D File Offset: 0x0004F70D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O_0_.Oo_o. = A_0;
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00051516 File Offset: 0x0004F716
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0_.Oo_o.;
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0005151E File Offset: 0x0004F71E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0_.Oo_o. = A_0;
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00051527 File Offset: 0x0004F727
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOOO0.0.;
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00051530 File Offset: 0x0004F730
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O00.O0_OOOoO.);
			C1Button oooo0.0. = this.OOOO0.0.;
			if (oooo0.0. != null)
			{
				oooo0.0..Click -= value;
			}
			this.OOOO0.0. = A_0;
			oooo0.0. = this.OOOO0.0.;
			if (oooo0.0. != null)
			{
				oooo0.0..Click += value;
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00051574 File Offset: 0x0004F774
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num6;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				foreach (string item in SysInfo.referFiles.Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					IL_32:
					num2 = 3;
					this.O__oOO.__Oo_oo.().Items.Add(item);
					IL_47:
					num2 = 4;
				}
				IL_57:
				num2 = 5;
				foreach (string item2 in SysInfo.spaceNames.Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					IL_82:
					num2 = 6;
					this.ooo0OOo._oo.().Items.Add(item2);
					IL_97:
					num2 = 7;
				}
				IL_A7:
				num2 = 8;
				this.O_Ooo0O0._OO. = this.O__oOO.__Oo_oo.().Items.Count;
				IL_BF:
				num2 = 9;
				this.o_o._O0. = this.ooo0OOo._oo.().Items.Count;
				IL_D8:
				num2 = 10;
				DataRow dataRow = this.OO0.O_oO..Rows.Find(new object[]
				{
					"Refrence",
					oooOo.OOoOoO.OO.
				});
				IL_104:
				num2 = 11;
				if (dataRow == null || dataRow.IsNull("Config"))
				{
					goto IL_17A;
				}
				IL_117:
				num2 = 12;
				string[] array3 = dataRow["Config"].ToString().Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_142:
				num2 = 13;
				int num3 = array3.Length - 1;
				for (int k = 0; k <= num3; k++)
				{
					IL_152:
					num2 = 14;
					this.O__oOO.__Oo_oo.().Items.Add(array3[k]);
					IL_16B:
					num2 = 15;
				}
				IL_17A:
				num2 = 16;
				dataRow = this.OO0.O_oO..Rows.Find(new object[]
				{
					"Space",
					oooOo.O_oO.ooO_O.
				});
				IL_1A6:
				num2 = 17;
				if (dataRow == null || dataRow.IsNull("Config"))
				{
					goto IL_21C;
				}
				IL_1B9:
				num2 = 18;
				string[] array4 = dataRow["Config"].ToString().Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_1E4:
				num2 = 19;
				int num4 = array4.Length - 1;
				for (int l = 0; l <= num4; l++)
				{
					IL_1F4:
					num2 = 20;
					this.ooo0OOo._oo.().Items.Add(array4[l]);
					IL_20D:
					num2 = 21;
				}
				IL_21C:
				goto IL_2C6;
				IL_221:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_287:
				goto IL_2BB;
				IL_289:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_299:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_289;
			}
			IL_2BB:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2C6:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0005186C File Offset: 0x0004FA6C
		public O\u3000\u3002_\u3002_\u3002\u3000\u3002\u3002(DataTable A_0)
		{
			base.Load += this.O_.Oo__00O.;
			base.FormClosed += this.oOO._OooO__.;
			this.o_0.0o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.oOO._OooO__.()
			});
			this.OO0.O_oO. = A_0;
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x000518E4 File Offset: 0x0004FAE4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = this.o.0OO0O0oO.().Text.Trim();
			if (Operators.CompareString(text, "", true) > 0)
			{
				try
				{
					foreach (object value in this.O__oOO.__Oo_oo.().Items)
					{
						string right = Conversions.ToString(value);
						if (Operators.CompareString(text, right, true) == 0)
						{
							MessageBox.Show("此文件已经引用！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							return;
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
				if (this.o__OO.0ooo_.(text, true))
				{
					this.O__oOO.__Oo_oo.().Items.Add(text);
				}
			}
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0005199C File Offset: 0x0004FB9C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O__oOO.__Oo_oo.().SelectedIndex >= this.O_Ooo0O0._OO.)
			{
				string file = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + "\\" + this.O__oOO.__Oo_oo.().SelectedItem.ToString();
				c.oo0o__o00O._.().FileSystem.FileExists(file);
				this.O__oOO.__Oo_oo.().Items.RemoveAt(this.O__oOO.__Oo_oo.().SelectedIndex);
				return;
			}
			MessageBox.Show("此为必要的引用，不能删除！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x00051A2C File Offset: 0x0004FC2C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Dll文件|*.Dll";
			openFileDialog.InitialDirectory = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath);
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				if (Operators.CompareString(c.oo0o__o00O._.().FileSystem.GetParentPath(openFileDialog.FileName), c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath), true) != 0)
				{
					c.oo0o__o00O._.().FileSystem.CopyFile(openFileDialog.FileName, c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + "\\" + c.oo0o__o00O._.().FileSystem.GetName(openFileDialog.FileName), true);
				}
				this.o.0OO0O0oO.().Value = c.oo0o__o00O._.().FileSystem.GetName(openFileDialog.FileName);
				if (this.o__OO.0ooo_.(this.o.0OO0O0oO.().Text, true))
				{
					this.oOO_oO.O_00OOo.().PerformClick();
					return;
				}
				c.oo0o__o00O._.().FileSystem.DeleteFile(c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + "\\" + this.o.0OO0O0oO.().Text);
			}
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x00051B62 File Offset: 0x0004FD62
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00051B6C File Offset: 0x0004FD6C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num7;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				DataRow dataRow = this.OO0.O_oO..Rows.Find(new object[]
				{
					"Refrence",
					oooOo.OOoOoO.OO.
				});
				IL_32:
				num2 = 3;
				if (this.O__oOO.__Oo_oo.().Items.Count == this.O_Ooo0O0._OO.)
				{
					goto IL_128;
				}
				IL_4F:
				num2 = 4;
				if (dataRow != null)
				{
					goto IL_9B;
				}
				IL_54:
				num2 = 5;
				dataRow = this.OO0.O_oO..NewRow();
				IL_62:
				num2 = 6;
				dataRow["Name"] = "Refrence";
				IL_74:
				num2 = 7;
				dataRow["Type"] = oooOo.OOoOoO.OO.;
				IL_88:
				num2 = 8;
				this.OO0.O_oO..Rows.Add(dataRow);
				IL_9B:
				num2 = 9;
				string text = "";
				IL_A5:
				num2 = 10;
				int o_Ooo0O0._OO. = this.O_Ooo0O0._OO.;
				int num3 = this.O__oOO.__Oo_oo.().Items.Count - 1;
				for (int i = o_Ooo0O0._OO.; i <= num3; i++)
				{
					IL_C6:
					num2 = 11;
					if (i > this.O_Ooo0O0._OO.)
					{
						IL_D3:
						num2 = 12;
						text += "\r\n";
					}
					IL_E4:
					num2 = 13;
					text += this.O__oOO.__Oo_oo.().Items[i].ToString();
					IL_107:
					num2 = 14;
				}
				IL_116:
				num2 = 15;
				dataRow["Config"] = text;
				goto IL_141;
				IL_128:
				num2 = 17;
				if (dataRow == null)
				{
					goto IL_141;
				}
				IL_12E:
				num2 = 18;
				dataRow["Config"] = "";
				IL_141:
				num2 = 19;
				dataRow = this.OO0.O_oO..Rows.Find(new object[]
				{
					"Space",
					oooOo.O_oO.ooO_O.
				});
				IL_16D:
				num2 = 20;
				if (this.ooo0OOo._oo.().Items.Count == this.o_o._O0.)
				{
					goto IL_269;
				}
				IL_18B:
				num2 = 21;
				if (dataRow != null)
				{
					goto IL_1DC;
				}
				IL_191:
				num2 = 22;
				dataRow = this.OO0.O_oO..NewRow();
				IL_1A0:
				num2 = 23;
				dataRow["Name"] = "Space";
				IL_1B3:
				num2 = 24;
				dataRow["Type"] = oooOo.O_oO.ooO_O.;
				IL_1C8:
				num2 = 25;
				this.OO0.O_oO..Rows.Add(dataRow);
				IL_1DC:
				num2 = 26;
				string text2 = "";
				IL_1E6:
				num2 = 27;
				int num4 = this.o_o._O0.;
				int num5 = this.ooo0OOo._oo.().Items.Count - 1;
				for (int j = num4; j <= num5; j++)
				{
					IL_207:
					num2 = 28;
					if (j > this.o_o._O0.)
					{
						IL_214:
						num2 = 29;
						text2 += "\r\n";
					}
					IL_225:
					num2 = 30;
					text2 += this.ooo0OOo._oo.().Items[j].ToString();
					IL_248:
					num2 = 31;
				}
				IL_257:
				num2 = 32;
				dataRow["Config"] = text2;
				goto IL_282;
				IL_269:
				num2 = 34;
				if (dataRow == null)
				{
					goto IL_282;
				}
				IL_26F:
				num2 = 35;
				dataRow["Config"] = "";
				IL_282:
				num2 = 36;
				base.DialogResult = DialogResult.OK;
				IL_28C:
				goto IL_372;
				IL_291:
				int num6 = num7 + 1;
				num7 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num6);
				IL_333:
				goto IL_367;
				IL_335:
				num7 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_345:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num7 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_335;
			}
			IL_367:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_372:
			if (num7 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00051F10 File Offset: 0x00050110
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = this.O__oOO.__Oo_oo.().Text.Trim();
			string text2 = this.ooo0OOo._oo.().Text.Trim();
			if (Operators.CompareString(text, "", true) != 0)
			{
				if (Operators.CompareString(text2, "", true) == 0)
				{
					MessageBox.Show("必须指定别名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				try
				{
					foreach (object value in this.ooo0OOo._oo.().Items)
					{
						string text3 = Conversions.ToString(value);
						if (Operators.CompareString(text3, text, true) == 0 || text3.StartsWith(text + "(", StringComparison.CurrentCultureIgnoreCase) || text3.EndsWith("(" + text2 + ")", StringComparison.CurrentCultureIgnoreCase))
						{
							MessageBox.Show("此命名空间已经引入，或者别名和现有命名空间冲突！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							return;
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
				text = text + "(" + text2 + ")";
				if (this.o__OO.0ooo_.(text, false))
				{
					this.ooo0OOo._oo.().Items.Add(text);
				}
			}
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0005203C File Offset: 0x0005023C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			ListBox listBox = this.ooo0OOo._oo.();
			if (listBox.SelectedIndex >= this.o_o._O0.)
			{
				listBox.Items.RemoveAt(listBox.SelectedIndex);
			}
			else
			{
				MessageBox.Show("此为必要的命名空间，不能删除！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00052088 File Offset: 0x00050288
		private bool <<EMPTY_NAME>>(string A_0, bool A_1)
		{
			int num;
			bool result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				VBCodeProvider vbcodeProvider = new VBCodeProvider();
				IL_10:
				num2 = 3;
				CompilerParameters compilerParameters = new CompilerParameters();
				IL_19:
				num2 = 4;
				string text = "Public Class User\r\nPrivate sub Test\r\nDim i As Integer = 123\r\nEnd Sub\r\nEnd Class";
				IL_22:
				num2 = 5;
				if (!A_1)
				{
					goto IL_7A;
				}
				IL_27:
				num2 = 6;
				if (A_0.StartsWith("system.", StringComparison.CurrentCultureIgnoreCase))
				{
					goto IL_67;
				}
				IL_37:
				num2 = 7;
				compilerParameters.ReferencedAssemblies.Add(c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + "\\" + A_0);
				goto IL_B2;
				IL_67:
				num2 = 9;
				compilerParameters.ReferencedAssemblies.Add(A_0);
				goto IL_B2;
				IL_7A:
				num2 = 11;
				string[] array = A_0.Split(new char[]
				{
					'(',
					')'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_96:
				num2 = 12;
				text = "Imports " + array[1] + " = " + array[0];
				IL_B2:
				num2 = 13;
				CompilerResults compilerResults = vbcodeProvider.CompileAssemblyFromSource(compilerParameters, new string[]
				{
					text
				});
				IL_CB:
				num2 = 14;
				if (compilerResults.Errors.Count <= 0)
				{
					goto IL_107;
				}
				IL_DD:
				num2 = 15;
				MessageBox.Show(compilerResults.Errors[0].ErrorText, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_100:
				num2 = 16;
				result = false;
				goto IL_10C;
				IL_107:
				num2 = 18;
				result = true;
				IL_10C:
				goto IL_1AA;
				IL_111:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_16B:
				goto IL_19F;
				IL_16D:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_17D:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_16D;
			}
			IL_19F:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1AA:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00052264 File Offset: 0x00050464
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(new object[]
			{
				base.Controls
			});
		}

		// Token: 0x0400043B RID: 1083
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400043C RID: 1084
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x0400043D RID: 1085
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400043E RID: 1086
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400043F RID: 1087
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04000440 RID: 1088
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000441 RID: 1089
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000442 RID: 1090
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000443 RID: 1091
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000444 RID: 1092
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04000445 RID: 1093
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000446 RID: 1094
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000447 RID: 1095
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000448 RID: 1096
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000449 RID: 1097
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400044A RID: 1098
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400044B RID: 1099
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400044C RID: 1100
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400044D RID: 1101
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400044E RID: 1102
		private int <<EMPTY_NAME>>;

		// Token: 0x0400044F RID: 1103
		private int <<EMPTY_NAME>>;

		// Token: 0x04000450 RID: 1104
		private DataTable <<EMPTY_NAME>>;
	}
}
