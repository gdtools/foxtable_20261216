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
	// Token: 0x020003F2 RID: 1010
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class o\u3002\u3000\u3000O : Form
	{
		// Token: 0x06003F93 RID: 16275 RVA: 0x001BA4CC File Offset: 0x001B86CC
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

		// Token: 0x06003F94 RID: 16276 RVA: 0x001BA50C File Offset: 0x001B870C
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

		// Token: 0x06003F95 RID: 16277 RVA: 0x001BB2C8 File Offset: 0x001B94C8
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_.0o00O_o.;
		}

		// Token: 0x06003F96 RID: 16278 RVA: 0x001BB2D0 File Offset: 0x001B94D0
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

		// Token: 0x06003F97 RID: 16279 RVA: 0x001BB313 File Offset: 0x001B9513
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o__oO00.___0_0.;
		}

		// Token: 0x06003F98 RID: 16280 RVA: 0x001BB31B File Offset: 0x001B951B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o__oO00.___0_0. = A_0;
		}

		// Token: 0x06003F99 RID: 16281 RVA: 0x001BB324 File Offset: 0x001B9524
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.O_.0o00O_o.;
		}

		// Token: 0x06003F9A RID: 16282 RVA: 0x001BB32C File Offset: 0x001B952C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.O_.0o00O_o. = A_0;
		}

		// Token: 0x06003F9B RID: 16283 RVA: 0x001BB335 File Offset: 0x001B9535
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO_.O0_.;
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x001BB33D File Offset: 0x001B953D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO_.O0_. = A_0;
		}

		// Token: 0x06003F9D RID: 16285 RVA: 0x001BB346 File Offset: 0x001B9546
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_.0o00O_o.;
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x001BB34E File Offset: 0x001B954E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O_.0o00O_o. = A_0;
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x001BB357 File Offset: 0x001B9557
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooo_O.O.;
		}

		// Token: 0x06003FA0 RID: 16288 RVA: 0x001BB35F File Offset: 0x001B955F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooo_O.O. = A_0;
		}

		// Token: 0x06003FA1 RID: 16289 RVA: 0x001BB368 File Offset: 0x001B9568
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o__oO00.___0_0.;
		}

		// Token: 0x06003FA2 RID: 16290 RVA: 0x001BB370 File Offset: 0x001B9570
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

		// Token: 0x06003FA3 RID: 16291 RVA: 0x001BB3B3 File Offset: 0x001B95B3
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.o__oO00.___0_0.;
		}

		// Token: 0x06003FA4 RID: 16292 RVA: 0x001BB3BB File Offset: 0x001B95BB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.o__oO00.___0_0. = A_0;
		}

		// Token: 0x06003FA5 RID: 16293 RVA: 0x001BB3C4 File Offset: 0x001B95C4
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o._OoOoO.;
		}

		// Token: 0x06003FA6 RID: 16294 RVA: 0x001BB3CC File Offset: 0x001B95CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o._OoOoO. = A_0;
		}

		// Token: 0x06003FA7 RID: 16295 RVA: 0x001BB3D5 File Offset: 0x001B95D5
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o00.0O0o.;
		}

		// Token: 0x06003FA8 RID: 16296 RVA: 0x001BB3DD File Offset: 0x001B95DD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o00.0O0o. = A_0;
		}

		// Token: 0x06003FA9 RID: 16297 RVA: 0x001BB3E6 File Offset: 0x001B95E6
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0oo0_.OOoo.;
		}

		// Token: 0x06003FAA RID: 16298 RVA: 0x001BB3EE File Offset: 0x001B95EE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O0oo0_.OOoo. = A_0;
		}

		// Token: 0x06003FAB RID: 16299 RVA: 0x001BB3F7 File Offset: 0x001B95F7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_0_.oO0o.;
		}

		// Token: 0x06003FAC RID: 16300 RVA: 0x001BB3FF File Offset: 0x001B95FF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_0_.oO0o. = A_0;
		}

		// Token: 0x06003FAD RID: 16301 RVA: 0x001BB408 File Offset: 0x001B9608
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_oO_0Oo.0Ooo.;
		}

		// Token: 0x06003FAE RID: 16302 RVA: 0x001BB410 File Offset: 0x001B9610
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_oO_0Oo.0Ooo. = A_0;
		}

		// Token: 0x06003FAF RID: 16303 RVA: 0x001BB419 File Offset: 0x001B9619
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O00oO__oo.0O0o.;
		}

		// Token: 0x06003FB0 RID: 16304 RVA: 0x001BB421 File Offset: 0x001B9621
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O00oO__oo.0O0o. = A_0;
		}

		// Token: 0x06003FB1 RID: 16305 RVA: 0x001BB42A File Offset: 0x001B962A
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O.0o0O00.;
		}

		// Token: 0x06003FB2 RID: 16306 RVA: 0x001BB432 File Offset: 0x001B9632
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O.0o0O00. = A_0;
		}

		// Token: 0x06003FB3 RID: 16307 RVA: 0x001BB43B File Offset: 0x001B963B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_0.oOO.;
		}

		// Token: 0x06003FB4 RID: 16308 RVA: 0x001BB443 File Offset: 0x001B9643
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_0.oOO. = A_0;
		}

		// Token: 0x06003FB5 RID: 16309 RVA: 0x001BB44C File Offset: 0x001B964C
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.O00.__O.;
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x001BB454 File Offset: 0x001B9654
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.O00.__O. = A_0;
		}

		// Token: 0x06003FB7 RID: 16311 RVA: 0x001BB45D File Offset: 0x001B965D
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o._OoOoO.;
		}

		// Token: 0x06003FB8 RID: 16312 RVA: 0x001BB465 File Offset: 0x001B9665
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o._OoOoO. = A_0;
		}

		// Token: 0x06003FB9 RID: 16313 RVA: 0x001BB46E File Offset: 0x001B966E
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.ooo_O.O.;
		}

		// Token: 0x06003FBA RID: 16314 RVA: 0x001BB476 File Offset: 0x001B9676
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.ooo_O.O. = A_0;
		}

		// Token: 0x06003FBB RID: 16315 RVA: 0x001BB47F File Offset: 0x001B967F
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.o.__0OO.;
		}

		// Token: 0x06003FBC RID: 16316 RVA: 0x001BB487 File Offset: 0x001B9687
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.o.__0OO. = A_0;
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x001BB490 File Offset: 0x001B9690
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OO0O0.Oo.;
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x001BB498 File Offset: 0x001B9698
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OO0O0.Oo. = A_0;
		}

		// Token: 0x06003FBF RID: 16319 RVA: 0x001BB4A1 File Offset: 0x001B96A1
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO__0__O.0O0.;
		}

		// Token: 0x06003FC0 RID: 16320 RVA: 0x001BB4A9 File Offset: 0x001B96A9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO__0__O.0O0. = A_0;
		}

		// Token: 0x06003FC1 RID: 16321 RVA: 0x001BB4B2 File Offset: 0x001B96B2
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oooO0.0.;
		}

		// Token: 0x06003FC2 RID: 16322 RVA: 0x001BB4BA File Offset: 0x001B96BA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oooO0.0. = A_0;
		}

		// Token: 0x06003FC3 RID: 16323 RVA: 0x001BB4C3 File Offset: 0x001B96C3
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo00ooO.0_o0.;
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x001BB4CB File Offset: 0x001B96CB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo00ooO.0_o0. = A_0;
		}

		// Token: 0x06003FC5 RID: 16325 RVA: 0x001BB4D4 File Offset: 0x001B96D4
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.0_00o.;
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x001BB4DC File Offset: 0x001B96DC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.0_00o. = A_0;
		}

		// Token: 0x06003FC7 RID: 16327 RVA: 0x001BB4E5 File Offset: 0x001B96E5
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O00.__O.;
		}

		// Token: 0x06003FC8 RID: 16328 RVA: 0x001BB4F0 File Offset: 0x001B96F0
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

		// Token: 0x06003FC9 RID: 16329 RVA: 0x001BB534 File Offset: 0x001B9734
		public o\u3002\u3000\u3000O(PrintPageProperty A_0)
		{
			base.Load += this.O___oO.00.;
			base.FormClosed += this.o_.__Oo.;
			this.o._OoOoO. = new PrinterSettings();
			this.O._Oo_0O_OOoo.();
			this.o._OoOoO. = A_0;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x001BB598 File Offset: 0x001B9798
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

		// Token: 0x06003FCB RID: 16331 RVA: 0x001BB754 File Offset: 0x001B9954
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

		// Token: 0x06003FCC RID: 16332 RVA: 0x001BB838 File Offset: 0x001B9A38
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

		// Token: 0x06003FCD RID: 16333 RVA: 0x001BBA6C File Offset: 0x001B9C6C
		private void <<EMPTY_NAME>>(PaperSize A_0)
		{
			if (A_0.Kind != PaperKind.Custom)
			{
				this.o0_.ooO_.().Value = Math.Round((double)A_0.Width * 0.254, 2).ToString();
				this.o0.OooO0_o.().Value = Math.Round((double)A_0.Height * 0.254, 2).ToString();
			}
		}

		// Token: 0x06003FCE RID: 16334 RVA: 0x001BBAD8 File Offset: 0x001B9CD8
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

		// Token: 0x06003FCF RID: 16335 RVA: 0x001BBDAC File Offset: 0x001B9FAC
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001A4F RID: 6735
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001A50 RID: 6736
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001A51 RID: 6737
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001A52 RID: 6738
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001A53 RID: 6739
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001A54 RID: 6740
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001A55 RID: 6741
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001A56 RID: 6742
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001A57 RID: 6743
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001A58 RID: 6744
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001A59 RID: 6745
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001A5A RID: 6746
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001A5B RID: 6747
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001A5C RID: 6748
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001A5D RID: 6749
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001A5E RID: 6750
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001A5F RID: 6751
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001A60 RID: 6752
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001A61 RID: 6753
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001A62 RID: 6754
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001A63 RID: 6755
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001A64 RID: 6756
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001A65 RID: 6757
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001A66 RID: 6758
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001A67 RID: 6759
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001A68 RID: 6760
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001A69 RID: 6761
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001A6A RID: 6762
		private PrintPageProperty <<EMPTY_NAME>>;

		// Token: 0x04001A6B RID: 6763
		private PrinterSettings <<EMPTY_NAME>>;
	}
}
