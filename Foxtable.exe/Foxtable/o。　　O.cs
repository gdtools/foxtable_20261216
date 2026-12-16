using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000402 RID: 1026
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class o\u3002\u3000\u3000O : Form
	{
		// Token: 0x06004218 RID: 16920 RVA: 0x001E6E6C File Offset: 0x001E506C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o._OoOoO. != null)
				{
					this.o._OoOoO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06004219 RID: 16921 RVA: 0x001E6EAC File Offset: 0x001E50AC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O._Oo_0O_OOoo.(new C1Button());
			this.O.OO00o__.(new C1Button());
			this.oOo0ooO._.(new GroupBox());
			this.O.0ooOo.(new Label());
			this.O0_O.0_o.(new C1ComboBox());
			this.o.__Oo_0.(new Label());
			this.O.OO00o__.(new C1ComboBox());
			this.o.0O0O.(new Label());
			this.O._Oo_0O_OOoo.(new C1ComboBox());
			this.OOOO.0O0OooOO0.(new GroupBox());
			this.o_.OO.(new C1TextBox());
			this.OOOO.0O0OooOO0.(new Label());
			this.O.O0oOOoo_O__0.(new C1TextBox());
			this.o_.OO.(new Label());
			this.O.0ooOo.(new C1TextBox());
			this.o.O0_.(new Label());
			this.OOO0Oo__0.0.(new C1TextBox());
			this.oo__.o0o00oo_.(new Label());
			this.oo_O0O_0.o_oOo.(new GroupBox());
			this.oOoOOO.O0o_O.(new RadioButton());
			this.OOO0Oo__0.0.(new RadioButton());
			this.O.OO00o__.(new GroupBox());
			this.oOoOOO.O0o_O.(new C1TextBox());
			this.oOo0ooO._.(new Label());
			this.o0Ooo_00o.0_.(new C1TextBox());
			this.OOO00_0o._0oO.(new Label());
			this.O00.0o0ooo0_.().SuspendLayout();
			this.O_oooO.O0O__.().SuspendLayout();
			this.o_0o_O.0.().SuspendLayout();
			this.Oo0o0o_.0_O.().SuspendLayout();
			base.SuspendLayout();
			this.o_.__Oo.().Location = new Point(114, 328);
			this.o_.__Oo.().Name = "btnOK";
			this.o_.__Oo.().Size = new Size(75, 23);
			this.o_.__Oo.().TabIndex = 8;
			this.o_.__Oo.().Text = "确定";
			this.o_.__Oo.().UseVisualStyleBackColor = true;
			this.o_.O_OOoo0_o_.().DialogResult = DialogResult.Cancel;
			this.o_.O_OOoo0_o_.().Location = new Point(195, 328);
			this.o_.O_OOoo0_o_.().Name = "Button2";
			this.o_.O_OOoo0_o_.().Size = new Size(75, 23);
			this.o_.O_OOoo0_o_.().TabIndex = 9;
			this.o_.O_OOoo0_o_.().Text = "取消";
			this.o_.O_OOoo0_o_.().UseVisualStyleBackColor = true;
			this.O00.0o0ooo0_.().Controls.Add(this.O0_oO0OO._.());
			this.O00.0o0ooo0_.().Controls.Add(this.o_0o_O.0.());
			this.O00.0o0ooo0_.().Controls.Add(this.O_o.oOo00.());
			this.O00.0o0ooo0_.().Controls.Add(this.O_oooO.O0O__.());
			this.O00.0o0ooo0_.().Controls.Add(this.o0o0O.O_0Oo0_O.());
			this.O00.0o0ooo0_.().Controls.Add(this.oOoO00Oo0.o0.());
			this.O00.0o0ooo0_.().Location = new Point(16, 12);
			this.O00.0o0ooo0_.().Name = "GroupBox8";
			this.O00.0o0ooo0_.().Size = new Size(353, 112);
			this.O00.0o0ooo0_.().TabIndex = 10;
			this.O00.0o0ooo0_.().TabStop = false;
			this.O00.0o0ooo0_.().Text = "纸张";
			this.O0_oO0OO._.().AutoSize = true;
			this.O0_oO0OO._.().Location = new Point(19, 24);
			this.O0_oO0OO._.().Name = "Label9";
			this.O0_oO0OO._.().Size = new Size(47, 12);
			this.O0_oO0OO._.().TabIndex = 6;
			this.O0_oO0OO._.().Text = "打印机:";
			this.o_0o_O.0.().DropDownStyle = DropDownStyle.DropDownList;
			this.o_0o_O.0.().Location = new Point(72, 20);
			this.o_0o_O.0.().Name = "cmbPrinters";
			this.o_0o_O.0.().Size = new Size(245, 20);
			this.o_0o_O.0.().TabIndex = 0;
			this.O_o.oOo00.().AutoSize = true;
			this.O_o.oOo00.().Location = new Point(19, 53);
			this.O_o.oOo00.().Name = "Label1";
			this.O_o.oOo00.().Size = new Size(47, 12);
			this.O_o.oOo00.().TabIndex = 4;
			this.O_o.oOo00.().Text = "进纸盒:";
			this.O_oooO.O0O__.().DropDownStyle = DropDownStyle.DropDownList;
			this.O_oooO.O0O__.().Location = new Point(72, 49);
			this.O_oooO.O0O__.().Name = "cmbPaperSource";
			this.O_oooO.O0O__.().Size = new Size(245, 20);
			this.O_oooO.O0O__.().TabIndex = 1;
			this.o0o0O.O_0Oo0_O.().AutoSize = true;
			this.o0o0O.O_0Oo0_O.().Location = new Point(19, 82);
			this.o0o0O.O_0Oo0_O.().Name = "Label2";
			this.o0o0O.O_0Oo0_O.().Size = new Size(47, 12);
			this.o0o0O.O_0Oo0_O.().TabIndex = 2;
			this.o0o0O.O_0Oo0_O.().Text = "纸  张:";
			this.oOoO00Oo0.o0.().DropDownStyle = DropDownStyle.DropDownList;
			this.oOoO00Oo0.o0.().Location = new Point(72, 78);
			this.oOoO00Oo0.o0.().Name = "cmbPaperSize";
			this.oOoO00Oo0.o0.().Size = new Size(245, 20);
			this.oOoO00Oo0.o0.().TabIndex = 2;
			this.O_oooO.O0O__.().Controls.Add(this.oOO0OO0.O.());
			this.O_oooO.O0O__.().Controls.Add(this.oO.o0_Oo.());
			this.O_oooO.O0O__.().Controls.Add(this.OOOO000oO.O_00.());
			this.O_oooO.O0O__.().Controls.Add(this.o0ooo_O.__.());
			this.O_oooO.O0O__.().Controls.Add(this.O._Oo_0O_OOoo.());
			this.O_oooO.O0O__.().Controls.Add(this.oOO0OO0.O.());
			this.O_oooO.O0O__.().Controls.Add(this.O0_oO0OO._.());
			this.O_oooO.O0O__.().Controls.Add(this.o0.OooO0_o.());
			this.O_oooO.O0O__.().Location = new Point(136, 222);
			this.O_oooO.O0O__.().Name = "GroupBox3";
			this.O_oooO.O0O__.().Size = new Size(233, 86);
			this.O_oooO.O0O__.().TabIndex = 13;
			this.O_oooO.O0O__.().TabStop = false;
			this.O_oooO.O0O__.().Text = "页边距(毫米)";
			this.oOO0OO0.O.().Location = new Point(145, 50);
			this.oOO0OO0.O.().Name = "txtBottomMargin";
			this.oOO0OO0.O.().Size = new Size(52, 21);
			this.oOO0OO0.O.().TabIndex = 3;
			this.oO.o0_Oo.().AutoSize = true;
			this.oO.o0_Oo.().Location = new Point(116, 54);
			this.oO.o0_Oo.().Name = "Label7";
			this.oO.o0_Oo.().Size = new Size(23, 12);
			this.oO.o0_Oo.().TabIndex = 6;
			this.oO.o0_Oo.().Text = "下:";
			this.OOOO000oO.O_00.().Location = new Point(50, 50);
			this.OOOO000oO.O_00.().Name = "txtTopMargin";
			this.OOOO000oO.O_00.().Size = new Size(52, 21);
			this.OOOO000oO.O_00.().TabIndex = 2;
			this.o0ooo_O.__.().AutoSize = true;
			this.o0ooo_O.__.().Location = new Point(21, 54);
			this.o0ooo_O.__.().Name = "Label8";
			this.o0ooo_O.__.().Size = new Size(23, 12);
			this.o0ooo_O.__.().TabIndex = 4;
			this.o0ooo_O.__.().Text = "上:";
			this.O._Oo_0O_OOoo.().Location = new Point(145, 23);
			this.O._Oo_0O_OOoo.().Name = "txtRightMargin";
			this.O._Oo_0O_OOoo.().Size = new Size(52, 21);
			this.O._Oo_0O_OOoo.().TabIndex = 1;
			this.oOO0OO0.O.().AutoSize = true;
			this.oOO0OO0.O.().Location = new Point(116, 27);
			this.oOO0OO0.O.().Name = "Label6";
			this.oOO0OO0.O.().Size = new Size(23, 12);
			this.oOO0OO0.O.().TabIndex = 2;
			this.oOO0OO0.O.().Text = "右:";
			this.O0_oO0OO._.().Location = new Point(50, 23);
			this.O0_oO0OO._.().Name = "txtLeftMargin";
			this.O0_oO0OO._.().Size = new Size(52, 21);
			this.O0_oO0OO._.().TabIndex = 0;
			this.o0.OooO0_o.().AutoSize = true;
			this.o0.OooO0_o.().Location = new Point(21, 27);
			this.o0.OooO0_o.().Name = "Label5";
			this.o0.OooO0_o.().Size = new Size(23, 12);
			this.o0.OooO0_o.().TabIndex = 0;
			this.o0.OooO0_o.().Text = "左:";
			this.o_0o_O.0.().Controls.Add(this.O0_o._OO__.());
			this.o_0o_O.0.().Controls.Add(this.oOO0OO0.O.());
			this.o_0o_O.0.().Location = new Point(16, 222);
			this.o_0o_O.0.().Name = "GroupBox2";
			this.o_0o_O.0.().Size = new Size(100, 86);
			this.o_0o_O.0.().TabIndex = 12;
			this.o_0o_O.0.().TabStop = false;
			this.o_0o_O.0.().Text = "方向";
			this.O0_o._OO__.().AutoSize = true;
			this.O0_o._OO__.().Location = new Point(19, 50);
			this.O0_o._OO__.().Name = "rdoLandScape";
			this.O0_o._OO__.().Size = new Size(47, 16);
			this.O0_o._OO__.().TabIndex = 1;
			this.O0_o._OO__.().Text = "横向";
			this.O0_o._OO__.().UseVisualStyleBackColor = true;
			this.oOO0OO0.O.().AutoSize = true;
			this.oOO0OO0.O.().Checked = true;
			this.oOO0OO0.O.().Location = new Point(19, 21);
			this.oOO0OO0.O.().Name = "RadioButton1";
			this.oOO0OO0.O.().Size = new Size(47, 16);
			this.oOO0OO0.O.().TabIndex = 0;
			this.oOO0OO0.O.().TabStop = true;
			this.oOO0OO0.O.().Text = "纵向";
			this.oOO0OO0.O.().UseVisualStyleBackColor = true;
			this.Oo0o0o_.0_O.().Controls.Add(this.o0.OooO0_o.());
			this.Oo0o0o_.0_O.().Controls.Add(this.o_0o_O.0.());
			this.Oo0o0o_.0_O.().Controls.Add(this.o0_.ooO_.());
			this.Oo0o0o_.0_O.().Controls.Add(this.OoO00o.o0O.());
			this.Oo0o0o_.0_O.().Location = new Point(16, 144);
			this.Oo0o0o_.0_O.().Name = "GroupBox1";
			this.Oo0o0o_.0_O.().Size = new Size(353, 59);
			this.Oo0o0o_.0_O.().TabIndex = 11;
			this.Oo0o0o_.0_O.().TabStop = false;
			this.Oo0o0o_.0_O.().Text = "自定义尺寸(毫米)";
			this.o0.OooO0_o.().Location = new Point(231, 24);
			this.o0.OooO0_o.().Name = "txtPaperHeight";
			this.o0.OooO0_o.().ReadOnly = true;
			this.o0.OooO0_o.().Size = new Size(100, 21);
			this.o0.OooO0_o.().TabIndex = 1;
			this.o_0o_O.0.().AutoSize = true;
			this.o_0o_O.0.().Location = new Point(189, 28);
			this.o_0o_O.0.().Name = "Label4";
			this.o_0o_O.0.().Size = new Size(35, 12);
			this.o_0o_O.0.().TabIndex = 2;
			this.o_0o_O.0.().Text = "高度:";
			this.o0_.ooO_.().Location = new Point(56, 24);
			this.o0_.ooO_.().Name = "txtPaperWidth";
			this.o0_.ooO_.().ReadOnly = true;
			this.o0_.ooO_.().Size = new Size(100, 21);
			this.o0_.ooO_.().TabIndex = 0;
			this.OoO00o.o0O.().AutoSize = true;
			this.OoO00o.o0O.().Location = new Point(15, 28);
			this.OoO00o.o0O.().Name = "Label3";
			this.OoO00o.o0O.().Size = new Size(35, 12);
			this.OoO00o.o0O.().TabIndex = 0;
			this.OoO00o.o0O.().Text = "宽度:";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(384, 363);
			base.Controls.Add(this.O00.0o0ooo0_.());
			base.Controls.Add(this.O_oooO.O0O__.());
			base.Controls.Add(this.o_0o_O.0.());
			base.Controls.Add(this.Oo0o0o_.0_O.());
			base.Controls.Add(this.o_.O_OOoo0_o_.());
			base.Controls.Add(this.o_.__Oo.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o...00..";
			base.ShowIcon = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = "页面设置";
			this.O00.0o0ooo0_.().ResumeLayout(false);
			this.O00.0o0ooo0_.().PerformLayout();
			this.O_oooO.O0O__.().ResumeLayout(false);
			this.O_oooO.O0O__.().PerformLayout();
			this.o_0o_O.0.().ResumeLayout(false);
			this.o_0o_O.0.().PerformLayout();
			this.Oo0o0o_.0_O.().ResumeLayout(false);
			this.Oo0o0o_.0_O.().PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0600421A RID: 16922 RVA: 0x001E7C68 File Offset: 0x001E5E68
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_.0o00O_o.;
		}

		// Token: 0x0600421B RID: 16923 RVA: 0x001E7C70 File Offset: 0x001E5E70
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_.O_OOoo0_o_.);
			C1Button o_.0o00O_o. = this.O_.0o00O_o.;
			if (o_.0o00O_o. != null)
			{
				o_.0o00O_o..Click -= value;
			}
			this.O_.0o00O_o. = A_0;
			o_.0o00O_o. = this.O_.0o00O_o.;
			if (o_.0o00O_o. != null)
			{
				o_.0o00O_o..Click += value;
			}
		}

		// Token: 0x0600421C RID: 16924 RVA: 0x001E7CB3 File Offset: 0x001E5EB3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o__oO00.___0_0.;
		}

		// Token: 0x0600421D RID: 16925 RVA: 0x001E7CBB File Offset: 0x001E5EBB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o__oO00.___0_0. = A_0;
		}

		// Token: 0x0600421E RID: 16926 RVA: 0x001E7CC4 File Offset: 0x001E5EC4
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.O_.0o00O_o.;
		}

		// Token: 0x0600421F RID: 16927 RVA: 0x001E7CCC File Offset: 0x001E5ECC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.O_.0o00O_o. = A_0;
		}

		// Token: 0x06004220 RID: 16928 RVA: 0x001E7CD5 File Offset: 0x001E5ED5
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO_.O0_.;
		}

		// Token: 0x06004221 RID: 16929 RVA: 0x001E7CDD File Offset: 0x001E5EDD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO_.O0_. = A_0;
		}

		// Token: 0x06004222 RID: 16930 RVA: 0x001E7CE6 File Offset: 0x001E5EE6
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_.0o00O_o.;
		}

		// Token: 0x06004223 RID: 16931 RVA: 0x001E7CEE File Offset: 0x001E5EEE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O_.0o00O_o. = A_0;
		}

		// Token: 0x06004224 RID: 16932 RVA: 0x001E7CF7 File Offset: 0x001E5EF7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooo_O.O.;
		}

		// Token: 0x06004225 RID: 16933 RVA: 0x001E7CFF File Offset: 0x001E5EFF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooo_O.O. = A_0;
		}

		// Token: 0x06004226 RID: 16934 RVA: 0x001E7D08 File Offset: 0x001E5F08
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o__oO00.___0_0.;
		}

		// Token: 0x06004227 RID: 16935 RVA: 0x001E7D10 File Offset: 0x001E5F10
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.oOoO00Oo0.o0.);
			C1ComboBox c1ComboBox = this.o__oO00.___0_0.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o__oO00.___0_0. = A_0;
			c1ComboBox = this.o__oO00.___0_0.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06004228 RID: 16936 RVA: 0x001E7D53 File Offset: 0x001E5F53
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.o__oO00.___0_0.;
		}

		// Token: 0x06004229 RID: 16937 RVA: 0x001E7D5B File Offset: 0x001E5F5B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.o__oO00.___0_0. = A_0;
		}

		// Token: 0x0600422A RID: 16938 RVA: 0x001E7D64 File Offset: 0x001E5F64
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o._OoOoO.;
		}

		// Token: 0x0600422B RID: 16939 RVA: 0x001E7D6C File Offset: 0x001E5F6C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o._OoOoO. = A_0;
		}

		// Token: 0x0600422C RID: 16940 RVA: 0x001E7D75 File Offset: 0x001E5F75
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o00.0O0o.;
		}

		// Token: 0x0600422D RID: 16941 RVA: 0x001E7D7D File Offset: 0x001E5F7D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o00.0O0o. = A_0;
		}

		// Token: 0x0600422E RID: 16942 RVA: 0x001E7D86 File Offset: 0x001E5F86
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0oo0_.OOoo.;
		}

		// Token: 0x0600422F RID: 16943 RVA: 0x001E7D8E File Offset: 0x001E5F8E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O0oo0_.OOoo. = A_0;
		}

		// Token: 0x06004230 RID: 16944 RVA: 0x001E7D97 File Offset: 0x001E5F97
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_0_.oO0o.;
		}

		// Token: 0x06004231 RID: 16945 RVA: 0x001E7D9F File Offset: 0x001E5F9F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_0_.oO0o. = A_0;
		}

		// Token: 0x06004232 RID: 16946 RVA: 0x001E7DA8 File Offset: 0x001E5FA8
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_oO_0Oo.0Ooo.;
		}

		// Token: 0x06004233 RID: 16947 RVA: 0x001E7DB0 File Offset: 0x001E5FB0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_oO_0Oo.0Ooo. = A_0;
		}

		// Token: 0x06004234 RID: 16948 RVA: 0x001E7DB9 File Offset: 0x001E5FB9
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O00oO__oo.0O0o.;
		}

		// Token: 0x06004235 RID: 16949 RVA: 0x001E7DC1 File Offset: 0x001E5FC1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O00oO__oo.0O0o. = A_0;
		}

		// Token: 0x06004236 RID: 16950 RVA: 0x001E7DCA File Offset: 0x001E5FCA
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O.0o0O00.;
		}

		// Token: 0x06004237 RID: 16951 RVA: 0x001E7DD2 File Offset: 0x001E5FD2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O.0o0O00. = A_0;
		}

		// Token: 0x06004238 RID: 16952 RVA: 0x001E7DDB File Offset: 0x001E5FDB
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_0.oOO.;
		}

		// Token: 0x06004239 RID: 16953 RVA: 0x001E7DE3 File Offset: 0x001E5FE3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_0.oOO. = A_0;
		}

		// Token: 0x0600423A RID: 16954 RVA: 0x001E7DEC File Offset: 0x001E5FEC
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.O00.__O.;
		}

		// Token: 0x0600423B RID: 16955 RVA: 0x001E7DF4 File Offset: 0x001E5FF4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.O00.__O. = A_0;
		}

		// Token: 0x0600423C RID: 16956 RVA: 0x001E7DFD File Offset: 0x001E5FFD
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o._OoOoO.;
		}

		// Token: 0x0600423D RID: 16957 RVA: 0x001E7E05 File Offset: 0x001E6005
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o._OoOoO. = A_0;
		}

		// Token: 0x0600423E RID: 16958 RVA: 0x001E7E0E File Offset: 0x001E600E
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.ooo_O.O.;
		}

		// Token: 0x0600423F RID: 16959 RVA: 0x001E7E16 File Offset: 0x001E6016
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.ooo_O.O. = A_0;
		}

		// Token: 0x06004240 RID: 16960 RVA: 0x001E7E1F File Offset: 0x001E601F
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.o.__0OO.;
		}

		// Token: 0x06004241 RID: 16961 RVA: 0x001E7E27 File Offset: 0x001E6027
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.o.__0OO. = A_0;
		}

		// Token: 0x06004242 RID: 16962 RVA: 0x001E7E30 File Offset: 0x001E6030
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OO0O0.Oo.;
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x001E7E38 File Offset: 0x001E6038
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OO0O0.Oo. = A_0;
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x001E7E41 File Offset: 0x001E6041
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO__0__O.0O0.;
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x001E7E49 File Offset: 0x001E6049
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO__0__O.0O0. = A_0;
		}

		// Token: 0x06004246 RID: 16966 RVA: 0x001E7E52 File Offset: 0x001E6052
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oooO0.0.;
		}

		// Token: 0x06004247 RID: 16967 RVA: 0x001E7E5A File Offset: 0x001E605A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oooO0.0. = A_0;
		}

		// Token: 0x06004248 RID: 16968 RVA: 0x001E7E63 File Offset: 0x001E6063
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo00ooO.0_o0.;
		}

		// Token: 0x06004249 RID: 16969 RVA: 0x001E7E6B File Offset: 0x001E606B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo00ooO.0_o0. = A_0;
		}

		// Token: 0x0600424A RID: 16970 RVA: 0x001E7E74 File Offset: 0x001E6074
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.0_00o.;
		}

		// Token: 0x0600424B RID: 16971 RVA: 0x001E7E7C File Offset: 0x001E607C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.0_00o. = A_0;
		}

		// Token: 0x0600424C RID: 16972 RVA: 0x001E7E85 File Offset: 0x001E6085
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O00.__O.;
		}

		// Token: 0x0600424D RID: 16973 RVA: 0x001E7E90 File Offset: 0x001E6090
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.o_.__Oo.);
			C1ComboBox o00.__O. = this.O00.__O.;
			if (o00.__O. != null)
			{
				o00.__O..SelectedIndexChanged -= value;
			}
			this.O00.__O. = A_0;
			o00.__O. = this.O00.__O.;
			if (o00.__O. != null)
			{
				o00.__O..SelectedIndexChanged += value;
			}
		}

		// Token: 0x0600424E RID: 16974 RVA: 0x001E7ED4 File Offset: 0x001E60D4
		public o\u3002\u3000\u3000O(PrintPageProperty A_0)
		{
			base.Load += this.O___oO.00.;
			base.FormClosed += this.o_.__Oo.;
			this.o._OoOoO. = new PrinterSettings();
			this.O._Oo_0O_OOoo.();
			this.o._OoOoO. = A_0;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600424F RID: 16975 RVA: 0x001E7F38 File Offset: 0x001E6138
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				foreach (string text in OO_00oOO.InstalledPrinters)
				{
					this.o_0o_O.0.().Items.Add(text);
					if (Operators.CompareString(text, this.o._OoOoO..PrinterName, true) == 0)
					{
						this.o_0o_O.0.().SelectedIndex = this.o_0o_O.0.().Items.Count - 1;
					}
				}
			}
			finally
			{
				List<string>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			if (this.o_0o_O.0.().SelectedIndex == -1)
			{
				int num = this.o_0o_O.0.().Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (Operators.CompareString(this.o_0o_O.0.().Items[i].ToString(), this.o._OoOoO..PrinterName, true) == 0)
					{
						this.o_0o_O.0.().SelectedIndex = i;
					}
				}
			}
			PrintPageProperty printPageProperty = this.o._OoOoO.;
			this.o0_.ooO_.().ReadOnly = (this.o._OoOoO..PaperKind > PaperKind.Custom);
			this.o0.OooO0_o.().ReadOnly = (this.o._OoOoO..PaperKind > PaperKind.Custom);
			this.O0_oO0OO._.().Value = this.o._OoOoO..LeftMargin.ToString();
			this.O._Oo_0O_OOoo.().Value = this.o._OoOoO..RightMargin.ToString();
			this.OOOO000oO.O_00.().Value = this.o._OoOoO..TopMargin.ToString();
			this.oOO0OO0.O.().Value = this.o._OoOoO..BottomMargin.ToString();
			this.O0_o._OO__.().Checked = printPageProperty.Landscape;
		}

		// Token: 0x06004250 RID: 16976 RVA: 0x001E80F4 File Offset: 0x001E62F4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				foreach (object obj in this.o._OoOoO..PaperSizes)
				{
					PaperSize paperSize = (PaperSize)obj;
					if (Operators.CompareString(paperSize.PaperName, this.oOoO00Oo0.o0.().SelectedItem.ToString(), true) == 0)
					{
						this.O_.0o00O_o.(paperSize);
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
			this.o0.OooO0_o.().ReadOnly = (this.oOoO00Oo0.o0.().SelectedIndex != this.oOoO00Oo0.o0.().Items.Count - 1 || Operators.CompareString(this.oOoO00Oo0.o0.().SelectedItem.ToString(), "自定义", true) != 0);
			this.o0_.ooO_.().ReadOnly = this.o0.OooO0_o.().ReadOnly;
		}

		// Token: 0x06004251 RID: 16977 RVA: 0x001E81D8 File Offset: 0x001E63D8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o._OoOoO..PrinterName = this.o_0o_O.0.().SelectedItem.ToString();
			if (this.oOoO00Oo0.o0.().SelectedIndex == this.oOoO00Oo0.o0.().Items.Count - 1)
			{
				this.o._OoOoO..PaperKind = PaperKind.Custom;
				if (this.o._OoOoO..PaperKind == PaperKind.Custom)
				{
					this.o._OoOoO..Width = Convert.ToDouble(Conversion.Val(this.o0_.ooO_.().Text));
					this.o._OoOoO..Height = Convert.ToDouble(Conversion.Val(this.o0.OooO0_o.().Text));
				}
			}
			else
			{
				try
				{
					foreach (object obj in this.o._OoOoO..PaperSizes)
					{
						PaperSize paperSize = (PaperSize)obj;
						if (Operators.CompareString(paperSize.PaperName, this.oOoO00Oo0.o0.().SelectedItem.ToString(), true) == 0)
						{
							this.o._OoOoO..PaperKind = paperSize.Kind;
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
			}
			if (this.O_oooO.O0O__.().SelectedItem != null)
			{
				try
				{
					foreach (object obj2 in this.o._OoOoO..PaperSources)
					{
						PaperSource paperSource = (PaperSource)obj2;
						if (Operators.CompareString(paperSource.SourceName, this.O_oooO.O0O__.().SelectedItem.ToString(), true) == 0)
						{
							this.o._OoOoO..PaperSourceKind = paperSource.Kind;
						}
					}
				}
				finally
				{
					IEnumerator enumerator2;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
			}
			PrintPageProperty printPageProperty = this.o._OoOoO.;
			printPageProperty.LeftMargin = Convert.ToDouble(Conversion.Val(this.O0_oO0OO._.().Text));
			printPageProperty.RightMargin = Convert.ToDouble(Conversion.Val(this.O._Oo_0O_OOoo.().Text));
			printPageProperty.TopMargin = Convert.ToDouble(Conversion.Val(this.OOOO000oO.O_00.().Text));
			printPageProperty.BottomMargin = Convert.ToDouble(Conversion.Val(this.oOO0OO0.O.().Text));
			printPageProperty.Landscape = this.O0_o._OO__.().Checked;
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06004252 RID: 16978 RVA: 0x001E840C File Offset: 0x001E660C
		private void <<EMPTY_NAME>>(PaperSize A_0)
		{
			if (A_0.Kind != PaperKind.Custom)
			{
				this.o0_.ooO_.().Value = Math.Round((double)A_0.Width * 0.254, 2).ToString();
				this.o0.OooO0_o.().Value = Math.Round((double)A_0.Height * 0.254, 2).ToString();
			}
		}

		// Token: 0x06004253 RID: 16979 RVA: 0x001E8478 File Offset: 0x001E6678
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o._OoOoO..PrinterName = this.o_0o_O.0.().SelectedItem.ToString();
			this.oOoO00Oo0.o0.().Items.Clear();
			this.O_oooO.O0O__.().Items.Clear();
			try
			{
				foreach (object obj in this.o._OoOoO..PaperSizes)
				{
					PaperSize paperSize = (PaperSize)obj;
					this.oOoO00Oo0.o0.().Items.Add(paperSize.PaperName);
					if (paperSize.Kind == this.o._OoOoO..PaperKind)
					{
						this.oOoO00Oo0.o0.().SelectedIndex = this.oOoO00Oo0.o0.().Items.Count - 1;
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
			this.oOoO00Oo0.o0.().Items.Add("自定义");
			if (this.o._OoOoO..PaperKind == PaperKind.Custom)
			{
				this.oOoO00Oo0.o0.().SelectedIndex = this.oOoO00Oo0.o0.().Items.Count - 1;
				this.o0_.ooO_.().Value = this.o._OoOoO..Width.ToString();
				this.o0.OooO0_o.().Value = this.o._OoOoO..Height.ToString();
			}
			try
			{
				foreach (object obj2 in this.o._OoOoO..PaperSources)
				{
					PaperSource paperSource = (PaperSource)obj2;
					this.O_oooO.O0O__.().Items.Add(paperSource.SourceName);
					if (paperSource.Kind == this.o._OoOoO..PaperSourceKind)
					{
						this.O_oooO.O0O__.().SelectedIndex = this.O_oooO.O0O__.().Items.Count - 1;
					}
				}
			}
			finally
			{
				IEnumerator enumerator2;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			if (this.O_oooO.O0O__.().SelectedIndex == -1)
			{
				int num = this.O_oooO.O0O__.().Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (Operators.CompareString(this.O_oooO.O0O__.().Items[i].ToString(), this.o._OoOoO..DefaultPageSettings.PaperSource.SourceName, true) == 0)
					{
						this.O_oooO.O0O__.().SelectedIndex = i;
					}
				}
			}
			if (this.oOoO00Oo0.o0.().SelectedIndex == -1)
			{
				int num2 = this.oOoO00Oo0.o0.().Items.Count - 1;
				for (int j = 0; j <= num2; j++)
				{
					if (Operators.CompareString(this.oOoO00Oo0.o0.().Items[j].ToString(), this.o._OoOoO..DefaultPageSettings.PaperSize.PaperName, true) == 0)
					{
						this.oOoO00Oo0.o0.().SelectedIndex = j;
					}
				}
			}
		}

		// Token: 0x06004254 RID: 16980 RVA: 0x001E874C File Offset: 0x001E694C
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001B23 RID: 6947
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001B24 RID: 6948
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001B25 RID: 6949
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001B26 RID: 6950
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001B27 RID: 6951
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001B28 RID: 6952
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001B29 RID: 6953
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001B2A RID: 6954
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001B2B RID: 6955
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001B2C RID: 6956
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001B2D RID: 6957
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001B2E RID: 6958
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001B2F RID: 6959
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001B30 RID: 6960
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001B31 RID: 6961
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001B32 RID: 6962
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001B33 RID: 6963
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001B34 RID: 6964
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001B35 RID: 6965
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001B36 RID: 6966
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001B37 RID: 6967
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001B38 RID: 6968
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001B39 RID: 6969
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001B3A RID: 6970
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001B3B RID: 6971
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001B3C RID: 6972
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001B3D RID: 6973
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001B3E RID: 6974
		private PrintPageProperty <<EMPTY_NAME>>;

		// Token: 0x04001B3F RID: 6975
		private PrinterSettings <<EMPTY_NAME>>;
	}
}
