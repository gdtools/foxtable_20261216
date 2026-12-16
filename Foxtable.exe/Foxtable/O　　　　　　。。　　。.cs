using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000391 RID: 913
	[DesignerGenerated]
	internal partial class O\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3002 : Form
	{
		// Token: 0x06003BA3 RID: 15267 RVA: 0x001B095A File Offset: 0x001AEB5A
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.o_._00O. != null)
			{
				this.o_._00O..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x001B097C File Offset: 0x001AEB7C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(O\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3002));
			this.o_0oo0o00_0o.o.(new C1ComboBox());
			this.OO_.O_0_.(new C1Button());
			this.O_.o0OoOo.(new C1Button());
			this.o_0oo0o00_0o.o.(new C1Button());
			this.o_OoO0oo_ooO.o.(new Label());
			this.O0O_O_o.___0O0.(new C1TextBox());
			this.o_0oo0o00_0o.o.(new C1DockingTab());
			this.Oo0.o_0.(new C1DockingTabPage());
			this.O0Ooo.oooO_0__.(new GroupBox());
			this.o_0o00.0_.(new C1TextBox());
			this.O0_OoOO._O__oo.(new Label());
			this.O0O_O_o.___0O0.(new Panel());
			this.O0O_O_o.___0O0.(new RadioButton());
			this.OO_.0O00.(new RadioButton());
			this.oO_O.00ooO.(new RadioButton());
			this.Oo.0_OOo.(new C1NumericEdit());
			this.o_0o00.0_.(new RadioButton());
			this.O_OO_0ooo_._o.(new C1Button());
			this.O00_OoO._0.(new RadioButton());
			this.oO_O.00ooO.(new C1TextBox());
			this.Oo0.o_0.(new Label());
			this.O_.o0OoOo.(new C1ComboBox());
			this.O0Ooo.oooO_0__.(new Label());
			this.O0Ooo.oooO_0__.(new C1DockingTabPage());
			this.o.0oo0_O_.(new Label());
			this.OO_.0O00.(new C1TextBox());
			this.O0._oOoo_o0o.(new Label());
			this.o_.___O.(new Label());
			((ISupportInitialize)this.o0o0_O0o_OO.oO.()).BeginInit();
			this.o0o0_O0o_OO.oO.().SuspendLayout();
			this.O_0Oo_O._.().SuspendLayout();
			this.o0o0_O0o_OO.oO.().SuspendLayout();
			this.OoO_O.Oo.().SuspendLayout();
			((ISupportInitialize)this.OO000oOoO.o.()).BeginInit();
			this.OoO_O.Oo.().SuspendLayout();
			base.SuspendLayout();
			this.o__oO0O0.0_.().DropDownStyle = DropDownStyle.DropDownList;
			this.o__oO0O0.0_.().Location = new Point(76, 56);
			this.o__oO0O0.0_.().Name = "cmbSourceTable";
			this.o__oO0O0.0_.().Size = new Size(356, 20);
			this.o__oO0O0.0_.().TabIndex = 1;
			this.OO0o00._oooO__.().Location = new Point(412, 482);
			this.OO0o00._oooO__.().Name = "btnAccept";
			this.OO0o00._oooO__.().Size = new Size(75, 23);
			this.OO0o00._oooO__.().TabIndex = 2;
			this.OO0o00._oooO__.().Text = "确定";
			this.OO0o00._oooO__.().UseVisualStyleBackColor = true;
			this.OOOO0oo0_.O0o.().DialogResult = DialogResult.Cancel;
			this.OOOO0oo0_.O0o.().Location = new Point(493, 482);
			this.OOOO0oo0_.O0o.().Name = "btnCancel";
			this.OOOO0oo0_.O0o.().Size = new Size(75, 23);
			this.OOOO0oo0_.O0o.().TabIndex = 3;
			this.OOOO0oo0_.O0o.().Text = "取消";
			this.OOOO0oo0_.O0o.().UseVisualStyleBackColor = true;
			this.o__oO0O0.0_.().Location = new Point(22, 482);
			this.o__oO0O0.0_.().Name = "btnPreview";
			this.o__oO0O0.0_.().Size = new Size(75, 23);
			this.o__oO0O0.0_.().TabIndex = 1;
			this.o__oO0O0.0_.().Text = "预览";
			this.o__oO0O0.0_.().UseVisualStyleBackColor = true;
			this.O0_.OO.().AutoSize = true;
			this.O0_.OO.().Location = new Point(23, 30);
			this.O0_.OO.().Name = "Label3";
			this.O0_.OO.().Size = new Size(59, 12);
			this.O0_.OO.().TabIndex = 0;
			this.O0_.OO.().Text = "过滤条件:";
			this.OO000oOoO.o.().Location = new Point(25, 51);
			this.OO000oOoO.o.().Multiline = true;
			this.OO000oOoO.o.().Name = "txtFilter";
			this.OO000oOoO.o.().ScrollBars = ScrollBars.Vertical;
			this.OO000oOoO.o.().Size = new Size(490, 168);
			this.OO000oOoO.o.().TabIndex = 1;
			this.o0o0_O0o_OO.oO.().Controls.Add(this.O_0Oo_O._.());
			this.o0o0_O0o_OO.oO.().Controls.Add(this.OoO_O.Oo.());
			this.o0o0_O0o_OO.oO.().Location = new Point(22, 12);
			this.o0o0_O0o_OO.oO.().Name = "C1DockingTab1";
			this.o0o0_O0o_OO.oO.().Size = new Size(546, 455);
			this.o0o0_O0o_OO.oO.().TabIndex = 0;
			this.o0o0_O0o_OO.oO.().TabsSpacing = 0;
			this.o0o0_O0o_OO.oO.().TabStyle = TabStyleEnum.WindowsXP;
			this.o0o0_O0o_OO.oO.().VisualStyle = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.o0o0_O0o_OO.oO.().VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.O_0Oo_O._.().Controls.Add(this.o0o0_O0o_OO.oO.());
			this.O_0Oo_O._.().Controls.Add(this.OOo0.O00OoO.());
			this.O_0Oo_O._.().Controls.Add(this.o0o0_O0o_OO.oO.());
			this.O_0Oo_O._.().Controls.Add(this.oO_Ooo00o.___.());
			this.O_0Oo_O._.().Controls.Add(this.o__oO0O0.0_.());
			this.O_0Oo_O._.().Location = new Point(2, 26);
			this.O_0Oo_O._.().Name = "pageDataSource";
			this.O_0Oo_O._.().Size = new Size(540, 425);
			this.O_0Oo_O._.().TabIndex = 1;
			this.O_0Oo_O._.().Text = "数据源";
			this.o0o0_O0o_OO.oO.().Controls.Add(this.OO.o0OOooO_.());
			this.o0o0_O0o_OO.oO.().Controls.Add(this.o0o0_O0o_OO.oO.());
			this.o0o0_O0o_OO.oO.().Controls.Add(this.OoO_O.Oo.());
			this.o0o0_O0o_OO.oO.().Controls.Add(this.oOo__.o.());
			this.o0o0_O0o_OO.oO.().Controls.Add(this.o0o0_O0o_OO.oO.());
			this.o0o0_O0o_OO.oO.().Controls.Add(this.ooo_OO_Ooo._OO.());
			this.o0o0_O0o_OO.oO.().Controls.Add(this.o00O0_0o_0.0o.());
			this.o0o0_O0o_OO.oO.().Location = new Point(25, 92);
			this.o0o0_O0o_OO.oO.().Name = "GroupBox1";
			this.o0o0_O0o_OO.oO.().Size = new Size(490, 317);
			this.o0o0_O0o_OO.oO.().TabIndex = 26;
			this.o0o0_O0o_OO.oO.().TabStop = false;
			this.o0o0_O0o_OO.oO.().Text = "选项";
			this.OO.o0OOooO_.().Location = new Point(324, 45);
			this.OO.o0OOooO_.().Name = "txtSEQUENCE";
			this.OO.o0OOooO_.().Size = new Size(137, 21);
			this.OO.o0OOooO_.().TabIndex = 39;
			this.o0o0_O0o_OO.oO.().AutoSize = true;
			this.o0o0_O0o_OO.oO.().Location = new Point(324, 24);
			this.o0o0_O0o_OO.oO.().Name = "Label1";
			this.o0o0_O0o_OO.oO.().Size = new Size(83, 12);
			this.o0o0_O0o_OO.oO.().TabIndex = 38;
			this.o0o0_O0o_OO.oO.().Text = "主键序列名称:";
			this.OoO_O.Oo.().Controls.Add(this.O0_.OO.());
			this.OoO_O.Oo.().Controls.Add(this.OO000oOoO.o.());
			this.OoO_O.Oo.().Controls.Add(this.o00O0_0o_0.0o.());
			this.OoO_O.Oo.().Controls.Add(this.OO000oOoO.o.());
			this.OoO_O.Oo.().Location = new Point(9, 24);
			this.OoO_O.Oo.().Name = "Panel1";
			this.OoO_O.Oo.().Size = new Size(290, 80);
			this.OoO_O.Oo.().TabIndex = 37;
			this.O0_.OO.().AutoSize = true;
			this.O0_.OO.().Location = new Point(17, 56);
			this.O0_.OO.().Name = "rdoAllRows";
			this.O0_.OO.().Size = new Size(83, 16);
			this.O0_.OO.().TabIndex = 0;
			this.O0_.OO.().Text = "加载所有行";
			this.O0_.OO.().UseVisualStyleBackColor = true;
			this.OO000oOoO.o.().AutoSize = true;
			this.OO000oOoO.o.().Location = new Point(17, 31);
			this.OO000oOoO.o.().Name = "rdoRowsPercent";
			this.OO000oOoO.o.().Size = new Size(113, 16);
			this.OO000oOoO.o.().TabIndex = 2;
			this.OO000oOoO.o.().Text = "默认加载百分比:";
			this.OO000oOoO.o.().UseVisualStyleBackColor = true;
			this.o00O0_0o_0.0o.().AutoSize = true;
			this.o00O0_0o_0.0o.().Checked = true;
			this.o00O0_0o_0.0o.().Location = new Point(17, 6);
			this.o00O0_0o_0.0o.().Name = "rdoRows";
			this.o00O0_0o_0.0o.().Size = new Size(101, 16);
			this.o00O0_0o_0.0o.().TabIndex = 1;
			this.o00O0_0o_0.0o.().TabStop = true;
			this.o00O0_0o_0.0o.().Text = "默认加载行数:";
			this.o00O0_0o_0.0o.().UseVisualStyleBackColor = true;
			this.OO000oOoO.o.().DataType = typeof(int);
			this.OO000oOoO.o.().ErrorInfo.ShowErrorMessage = false;
			this.OO000oOoO.o.().Location = new Point(158, 29);
			this.OO000oOoO.o.().Name = "txtTop";
			this.OO000oOoO.o.().PostValidation.Intervals.AddRange(new ValueInterval[]
			{
				new ValueInterval(1L, RuntimeHelpers.GetObjectValue(componentResourceManager.GetObject("txtTop.PostValidation.Intervals")), true, true)
			});
			this.OO000oOoO.o.().Size = new Size(114, 21);
			this.OO000oOoO.o.().TabIndex = 0;
			this.OO000oOoO.o.().Tag = null;
			this.OO000oOoO.o.().Value = 10;
			this.oOo__.o.().AutoSize = true;
			this.oOo__.o.().Checked = true;
			this.oOo__.o.().Location = new Point(28, 114);
			this.oOo__.o.().Name = "rdoAllFields";
			this.oOo__.o.().Size = new Size(83, 16);
			this.oOo__.o.().TabIndex = 1;
			this.oOo__.o.().TabStop = true;
			this.oOo__.o.().Text = "包括所有列";
			this.oOo__.o.().UseVisualStyleBackColor = true;
			this.o0o0_O0o_OO.oO.().Enabled = false;
			this.o0o0_O0o_OO.oO.().Location = new Point(386, 107);
			this.o0o0_O0o_OO.oO.().Name = "btnSelectColumns";
			this.o0o0_O0o_OO.oO.().Size = new Size(75, 23);
			this.o0o0_O0o_OO.oO.().TabIndex = 4;
			this.o0o0_O0o_OO.oO.().Text = "选择列";
			this.o0o0_O0o_OO.oO.().UseVisualStyleBackColor = true;
			this.ooo_OO_Ooo._OO.().AutoSize = true;
			this.ooo_OO_Ooo._OO.().Location = new Point(122, 114);
			this.ooo_OO_Ooo._OO.().Name = "rdoInclude";
			this.ooo_OO_Ooo._OO.().Size = new Size(83, 16);
			this.ooo_OO_Ooo._OO.().TabIndex = 2;
			this.ooo_OO_Ooo._OO.().Text = "包括以下列";
			this.ooo_OO_Ooo._OO.().UseVisualStyleBackColor = true;
			this.o00O0_0o_0.0o.().Location = new Point(26, 144);
			this.o00O0_0o_0.0o.().Multiline = true;
			this.o00O0_0o_0.0o.().Name = "txtFields";
			this.o00O0_0o_0.0o.().ReadOnly = true;
			this.o00O0_0o_0.0o.().ScrollBars = ScrollBars.Vertical;
			this.o00O0_0o_0.0o.().Size = new Size(435, 149);
			this.o00O0_0o_0.0o.().TabIndex = 5;
			this.OOo0.O00OoO.().AutoSize = true;
			this.OOo0.O00OoO.().Location = new Point(23, 30);
			this.OOo0.O00OoO.().Name = "Label2";
			this.OOo0.O00OoO.().Size = new Size(47, 12);
			this.OOo0.O00OoO.().TabIndex = 2;
			this.OOo0.O00OoO.().Text = "数据源:";
			this.o0o0_O0o_OO.oO.().DropDownStyle = DropDownStyle.DropDownList;
			this.o0o0_O0o_OO.oO.().Location = new Point(76, 27);
			this.o0o0_O0o_OO.oO.().Name = "cmbDataSource";
			this.o0o0_O0o_OO.oO.().Size = new Size(356, 20);
			this.o0o0_O0o_OO.oO.().TabIndex = 0;
			this.oO_Ooo00o.___.().AutoSize = true;
			this.oO_Ooo00o.___.().Location = new Point(23, 58);
			this.oO_Ooo00o.___.().Name = "Label10";
			this.oO_Ooo00o.___.().Size = new Size(47, 12);
			this.oO_Ooo00o.___.().TabIndex = 20;
			this.oO_Ooo00o.___.().Text = "数据表:";
			this.OoO_O.Oo.().Controls.Add(this.o.ooo0o0O.());
			this.OoO_O.Oo.().Controls.Add(this.ooo_OO_Ooo._OO.());
			this.OoO_O.Oo.().Controls.Add(this.oOo__.o.());
			this.OoO_O.Oo.().Controls.Add(this.OO000oOoO.o.());
			this.OoO_O.Oo.().Controls.Add(this.O0_.OO.());
			this.OoO_O.Oo.().Controls.Add(this.O_0Oo_O._.());
			this.OoO_O.Oo.().Location = new Point(2, 26);
			this.OoO_O.Oo.().Name = "PageFilter";
			this.OoO_O.Oo.().Size = new Size(540, 425);
			this.OoO_O.Oo.().TabIndex = 0;
			this.OoO_O.Oo.().Text = "过滤/排序";
			this.o.ooo0o0O.().Location = new Point(22, 316);
			this.o.ooo0o0O.().Name = "Label11";
			this.o.ooo0o0O.().Size = new Size(493, 50);
			this.o.ooo0o0O.().TabIndex = 4;
			this.o.ooo0o0O.().Text = "提示:直接输入排序的列名称，各列用逗号分割，如果降序排列，列名称后加上DESC，例如： OrderId DESC，表示根据OrderID降序排序";
			this.ooo_OO_Ooo._OO.().Location = new Point(25, 286);
			this.ooo_OO_Ooo._OO.().Name = "txtOrder";
			this.ooo_OO_Ooo._OO.().Size = new Size(490, 21);
			this.ooo_OO_Ooo._OO.().TabIndex = 3;
			this.oOo__.o.().AutoSize = true;
			this.oOo__.o.().Location = new Point(25, 229);
			this.oOo__.o.().Name = "Label12";
			this.oOo__.o.().Size = new Size(473, 12);
			this.oOo__.o.().TabIndex = 10;
			this.oOo__.o.().Text = "提示：过滤条件的语法基本相同，但是函数和数据源的类型有关，具体请参考相关文档。";
			this.O_0Oo_O._.().AutoSize = true;
			this.O_0Oo_O._.().Location = new Point(23, 268);
			this.O_0Oo_O._.().Name = "Label5";
			this.O_0Oo_O._.().Size = new Size(59, 12);
			this.O_0Oo_O._.().TabIndex = 2;
			this.O_0Oo_O._.().Text = "排序规则:";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(590, 515);
			base.Controls.Add(this.o0o0_O0o_OO.oO.());
			base.Controls.Add(this.o__oO0O0.0_.());
			base.Controls.Add(this.OOOO0oo0_.O0o.());
			base.Controls.Add(this.OO0o00._oooO__.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O..Oo...";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "设置外部表";
			((ISupportInitialize)this.o0o0_O0o_OO.oO.()).EndInit();
			this.o0o0_O0o_OO.oO.().ResumeLayout(false);
			this.O_0Oo_O._.().ResumeLayout(false);
			this.O_0Oo_O._.().PerformLayout();
			this.o0o0_O0o_OO.oO.().ResumeLayout(false);
			this.o0o0_O0o_OO.oO.().PerformLayout();
			this.OoO_O.Oo.().ResumeLayout(false);
			this.OoO_O.Oo.().PerformLayout();
			((ISupportInitialize)this.OO000oOoO.o.()).EndInit();
			this.OoO_O.Oo.().ResumeLayout(false);
			this.OoO_O.Oo.().PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x001B19BA File Offset: 0x001AFBBA
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0_._OOO.;
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x001B19C2 File Offset: 0x001AFBC2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O0_._OOO. = A_0;
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x001B19CB File Offset: 0x001AFBCB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_._OOO.;
		}

		// Token: 0x06003BA8 RID: 15272 RVA: 0x001B19D4 File Offset: 0x001AFBD4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooo_o.o.);
			C1Button o0_._OOO. = this.O0_._OOO.;
			if (o0_._OOO. != null)
			{
				o0_._OOO..Click -= value;
			}
			this.O0_._OOO. = A_0;
			o0_._OOO. = this.O0_._OOO.;
			if (o0_._OOO. != null)
			{
				o0_._OOO..Click += value;
			}
		}

		// Token: 0x06003BA9 RID: 15273 RVA: 0x001B1A17 File Offset: 0x001AFC17
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo.0_OOo.;
		}

		// Token: 0x06003BAA RID: 15274 RVA: 0x001B1A1F File Offset: 0x001AFC1F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo.0_OOo. = A_0;
		}

		// Token: 0x06003BAB RID: 15275 RVA: 0x001B1A28 File Offset: 0x001AFC28
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_.___.;
		}

		// Token: 0x06003BAC RID: 15276 RVA: 0x001B1A30 File Offset: 0x001AFC30
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOo.0.);
			C1Button oo_.___. = this.Oo_.___.;
			if (oo_.___. != null)
			{
				oo_.___..Click -= value;
			}
			this.Oo_.___. = A_0;
			oo_.___. = this.Oo_.___.;
			if (oo_.___. != null)
			{
				oo_.___..Click += value;
			}
		}

		// Token: 0x06003BAD RID: 15277 RVA: 0x001B1A73 File Offset: 0x001AFC73
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOOOOoO_.0.;
		}

		// Token: 0x06003BAE RID: 15278 RVA: 0x001B1A7B File Offset: 0x001AFC7B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOOOOoO_.0. = A_0;
		}

		// Token: 0x06003BAF RID: 15279 RVA: 0x001B1A84 File Offset: 0x001AFC84
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O__0__0_O0.ooO.;
		}

		// Token: 0x06003BB0 RID: 15280 RVA: 0x001B1A8C File Offset: 0x001AFC8C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O__0__0_O0.ooO. = A_0;
		}

		// Token: 0x06003BB1 RID: 15281 RVA: 0x001B1A95 File Offset: 0x001AFC95
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.O0_._OOO.;
		}

		// Token: 0x06003BB2 RID: 15282 RVA: 0x001B1A9D File Offset: 0x001AFC9D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.O0_._OOO. = A_0;
		}

		// Token: 0x06003BB3 RID: 15283 RVA: 0x001B1AA6 File Offset: 0x001AFCA6
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O0_._OOO.;
		}

		// Token: 0x06003BB4 RID: 15284 RVA: 0x001B1AAE File Offset: 0x001AFCAE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.O0_._OOO. = A_0;
		}

		// Token: 0x06003BB5 RID: 15285 RVA: 0x001B1AB7 File Offset: 0x001AFCB7
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.OOOOOoO_.0.;
		}

		// Token: 0x06003BB6 RID: 15286 RVA: 0x001B1ABF File Offset: 0x001AFCBF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.OOOOOoO_.0. = A_0;
		}

		// Token: 0x06003BB7 RID: 15287 RVA: 0x001B1AC8 File Offset: 0x001AFCC8
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO_OOo0O__o_.0.;
		}

		// Token: 0x06003BB8 RID: 15288 RVA: 0x001B1AD0 File Offset: 0x001AFCD0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO_OOo0O__o_.0. = A_0;
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x001B1AD9 File Offset: 0x001AFCD9
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.OO_OOo0O__o_.0.;
		}

		// Token: 0x06003BBA RID: 15290 RVA: 0x001B1AE1 File Offset: 0x001AFCE1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.OO_OOo0O__o_.0. = A_0;
		}

		// Token: 0x06003BBB RID: 15291 RVA: 0x001B1AEA File Offset: 0x001AFCEA
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo_0O_.___0.;
		}

		// Token: 0x06003BBC RID: 15292 RVA: 0x001B1AF2 File Offset: 0x001AFCF2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo_0O_.___0. = A_0;
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x001B1AFB File Offset: 0x001AFCFB
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.Oo.0_OOo.;
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x001B1B04 File Offset: 0x001AFD04
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.oo0O.O0.);
			C1ComboBox oo.0_OOo. = this.Oo.0_OOo.;
			if (oo.0_OOo. != null)
			{
				oo.0_OOo..SelectedIndexChanged -= value;
			}
			this.Oo.0_OOo. = A_0;
			oo.0_OOo. = this.Oo.0_OOo.;
			if (oo.0_OOo. != null)
			{
				oo.0_OOo..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06003BBF RID: 15295 RVA: 0x001B1B47 File Offset: 0x001AFD47
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.OOOOOoO_.0.;
		}

		// Token: 0x06003BC0 RID: 15296 RVA: 0x001B1B4F File Offset: 0x001AFD4F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.OOOOOoO_.0. = A_0;
		}

		// Token: 0x06003BC1 RID: 15297 RVA: 0x001B1B58 File Offset: 0x001AFD58
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O__0__0_O0.ooO.;
		}

		// Token: 0x06003BC2 RID: 15298 RVA: 0x001B1B60 File Offset: 0x001AFD60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.O_.o0OoOo.);
			RadioButton o__0__0_O0.ooO. = this.O__0__0_O0.ooO.;
			if (o__0__0_O0.ooO. != null)
			{
				o__0__0_O0.ooO..CheckedChanged -= value;
			}
			this.O__0__0_O0.ooO. = A_0;
			o__0__0_O0.ooO. = this.O__0__0_O0.ooO.;
			if (o__0__0_O0.ooO. != null)
			{
				o__0__0_O0.ooO..CheckedChanged += value;
			}
		}

		// Token: 0x06003BC3 RID: 15299 RVA: 0x001B1BA3 File Offset: 0x001AFDA3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_O0O00O0._0.;
		}

		// Token: 0x06003BC4 RID: 15300 RVA: 0x001B1BAC File Offset: 0x001AFDAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO0o00._oooO__.);
			C1Button c1Button = this.oO_O0O00O0._0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_O0O00O0._0. = A_0;
			c1Button = this.oO_O0O00O0._0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003BC5 RID: 15301 RVA: 0x001B1BEF File Offset: 0x001AFDEF
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O0.o__.;
		}

		// Token: 0x06003BC6 RID: 15302 RVA: 0x001B1BF8 File Offset: 0x001AFDF8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.o_0oo0o00_0o.o.);
			RadioButton o0.o__. = this.O0.o__.;
			if (o0.o__. != null)
			{
				o0.o__..CheckedChanged -= value;
			}
			this.O0.o__. = A_0;
			o0.o__. = this.O0.o__.;
			if (o0.o__. != null)
			{
				o0.o__..CheckedChanged += value;
			}
		}

		// Token: 0x06003BC7 RID: 15303 RVA: 0x001B1C3B File Offset: 0x001AFE3B
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0.o__.;
		}

		// Token: 0x06003BC8 RID: 15304 RVA: 0x001B1C43 File Offset: 0x001AFE43
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O0.o__. = A_0;
		}

		// Token: 0x06003BC9 RID: 15305 RVA: 0x001B1C4C File Offset: 0x001AFE4C
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.oO00OO0.o.;
		}

		// Token: 0x06003BCA RID: 15306 RVA: 0x001B1C54 File Offset: 0x001AFE54
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.oO00OO0.o. = A_0;
		}

		// Token: 0x06003BCB RID: 15307 RVA: 0x001B1C5D File Offset: 0x001AFE5D
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oOO0._Oo_0oO.;
		}

		// Token: 0x06003BCC RID: 15308 RVA: 0x001B1C65 File Offset: 0x001AFE65
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oOO0._Oo_0oO. = A_0;
		}

		// Token: 0x06003BCD RID: 15309 RVA: 0x001B1C6E File Offset: 0x001AFE6E
		[CompilerGenerated]
		internal virtual Panel <<EMPTY_NAME>>()
		{
			return this.O__0__0_O0.ooO.;
		}

		// Token: 0x06003BCE RID: 15310 RVA: 0x001B1C76 File Offset: 0x001AFE76
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Panel A_0)
		{
			this.O__0__0_O0.ooO. = A_0;
		}

		// Token: 0x06003BCF RID: 15311 RVA: 0x001B1C7F File Offset: 0x001AFE7F
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o.OOoO_OO_.;
		}

		// Token: 0x06003BD0 RID: 15312 RVA: 0x001B1C87 File Offset: 0x001AFE87
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o.OOoO_OO_. = A_0;
		}

		// Token: 0x06003BD1 RID: 15313 RVA: 0x001B1C90 File Offset: 0x001AFE90
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.Oo0_00O0o.0O_.;
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x001B1C98 File Offset: 0x001AFE98
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.Oo0_00O0o.0O_. = A_0;
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x001B1CA1 File Offset: 0x001AFEA1
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0O_O.0.;
		}

		// Token: 0x06003BD4 RID: 15316 RVA: 0x001B1CA9 File Offset: 0x001AFEA9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0O_O.0. = A_0;
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x001B1CB2 File Offset: 0x001AFEB2
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOo.Oo_o00_.;
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x001B1CBA File Offset: 0x001AFEBA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOo.Oo_o00_. = A_0;
		}

		// Token: 0x06003BD7 RID: 15319 RVA: 0x001B1CC3 File Offset: 0x001AFEC3
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o.OOoO_OO_.;
		}

		// Token: 0x06003BD8 RID: 15320 RVA: 0x001B1CCB File Offset: 0x001AFECB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o.OOoO_OO_. = A_0;
		}

		// Token: 0x06003BD9 RID: 15321 RVA: 0x001B1CD4 File Offset: 0x001AFED4
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0_Ooo.__0OO.;
		}

		// Token: 0x06003BDA RID: 15322 RVA: 0x001B1CDC File Offset: 0x001AFEDC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o0_Ooo.__0OO. = A_0;
		}

		// Token: 0x06003BDB RID: 15323 RVA: 0x001B1CE5 File Offset: 0x001AFEE5
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.Oo0_00O0o.0O_.;
		}

		// Token: 0x06003BDC RID: 15324 RVA: 0x001B1CED File Offset: 0x001AFEED
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.Oo0_00O0o.0O_. = A_0;
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x001B1CF6 File Offset: 0x001AFEF6
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_oO_o.0.;
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x001B1CFE File Offset: 0x001AFEFE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_oO_o.0. = A_0;
		}

		// Token: 0x06003BDF RID: 15327 RVA: 0x001B1D08 File Offset: 0x001AFF08
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.o0o0_O0o_OO.oO.().ItemsDataSource = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()];
				IL_28:
				num2 = 3;
				this.o0o0_O0o_OO.oO.().ItemsDisplayMember = "Name";
				IL_3A:
				num2 = 4;
				this.o0o0_O0o_OO.oO.().ItemsValueMember = "Name";
				IL_4C:
				num2 = 5;
				if (this.o_._00O..RowState == DataRowState.Detached)
				{
					goto IL_346;
				}
				IL_5F:
				num2 = 6;
				if (this.o_._00O..IsNull("DataSource") || Operators.CompareString(Conversions.ToString(this.o_._00O.["DataSource"]), "", true) <= 0)
				{
					goto IL_141;
				}
				IL_9C:
				num2 = 7;
				IEnumerator enumerator = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()].DefaultView.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRowView dataRowView = (DataRowView)obj;
					IL_CE:
					num2 = 8;
					if (Operators.CompareString(Conversions.ToString(dataRowView["Name"]), Conversions.ToString(this.o_._00O.["DataSource"]), true) == 0)
					{
						IL_FE:
						num2 = 9;
						this.o0o0_O0o_OO.oO.().SelectedItem = RuntimeHelpers.GetObjectValue(dataRowView["Name"]);
					}
					IL_11D:
					num2 = 10;
				}
				IL_129:
				num2 = 11;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_141:
				num2 = 12;
				if (this.o_._00O..IsNull("Property") || Operators.CompareString(Conversions.ToString(this.o_._00O.["Property"]), "", true) <= 0)
				{
					goto IL_291;
				}
				IL_17F:
				num2 = 13;
				OuterTableSetting outerTableSetting = new OuterTableSetting();
				IL_189:
				num2 = 14;
				O__OO0__O.oO_OO0.OOoOO.(outerTableSetting, Conversions.ToString(this.o_._00O.["Property"]), '\v');
				IL_1AA:
				num2 = 15;
				this.o__oO0O0.0_.().SelectedItem = outerTableSetting.SourceTable;
				IL_1BF:
				num2 = 16;
				this.OO000oOoO.o.().Value = outerTableSetting.Top;
				IL_1D9:
				num2 = 17;
				this.ooo_OO_Ooo._OO.().Value = outerTableSetting.Order;
				IL_1EE:
				num2 = 18;
				this.OO000oOoO.o.().Value = outerTableSetting.Filter;
				IL_203:
				num2 = 19;
				this.o00O0_0o_0.0o.().Value = outerTableSetting.Fields;
				IL_218:
				num2 = 20;
				this.ooo_OO_Ooo._OO.().Checked = outerTableSetting.Include;
				IL_22D:
				num2 = 21;
				if (!outerTableSetting.Include)
				{
					goto IL_248;
				}
				IL_239:
				num2 = 22;
				this.o0o0_O0o_OO.oO.().Enabled = true;
				IL_248:
				num2 = 23;
				if (!outerTableSetting.AllRows)
				{
					goto IL_265;
				}
				IL_254:
				num2 = 24;
				this.O0_.OO.().Checked = true;
				goto IL_291;
				IL_265:
				num2 = 26;
				if (!outerTableSetting.Percent)
				{
					goto IL_282;
				}
				IL_271:
				num2 = 27;
				this.OO000oOoO.o.().Checked = true;
				goto IL_291;
				IL_282:
				num2 = 29;
				this.o00O0_0o_0.0o.().Checked = true;
				IL_291:
				num2 = 30;
				this.Text = this.Text + " - " + Conversions.ToString(this.o_._00O.["Name"]);
				IL_2BF:
				num2 = 31;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].Rows.Find(new object[]
				{
					Conversions.ToString(this.o_._00O.["Name"]),
					"SEQUENCE",
					ExtendTablePropertyTypeEnum.SEQUENCE
				});
				IL_310:
				num2 = 32;
				if (dataRow == null)
				{
					goto IL_35F;
				}
				IL_316:
				num2 = 33;
				if (dataRow.IsNull("Property"))
				{
					goto IL_35F;
				}
				IL_326:
				num2 = 34;
				this.OO.o0OOooO_.().Value = dataRow["Property"].ToString();
				goto IL_35F;
				IL_346:
				num2 = 36;
				this.Text += " - 新建";
				IL_35F:
				num2 = 37;
				if (this.o0o0_O0o_OO.oO.().SelectedIndex >= 0)
				{
					goto IL_395;
				}
				IL_370:
				num2 = 38;
				if (this.o0o0_O0o_OO.oO.().Items.Count <= 0)
				{
					goto IL_395;
				}
				IL_386:
				num2 = 39;
				this.o0o0_O0o_OO.oO.().SelectedIndex = 0;
				IL_395:
				goto IL_487;
				IL_39A:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_448:
				goto IL_47C;
				IL_44A:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_45A:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_44A;
			}
			IL_47C:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_487:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003BE0 RID: 15328 RVA: 0x001B21C0 File Offset: 0x001B03C0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0o0_O0o_OO.oO.().SelectedItem == null)
			{
				this.o__oO0O0.0_.().Items.Clear();
				return;
			}
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()].Rows.Find(RuntimeHelpers.GetObjectValue(this.o0o0_O0o_OO.oO.().SelectedItem));
			this.o__oO0O0.0_.().Items.Clear();
			if (!dataRow.IsNull("ConnectionString"))
			{
				try
				{
					string text = o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(dataRow["ConnectionString"]), O00O0_oo_.O.oO__o.(), o0oO0O0_0__.o_o_oOo_O_._.());
					if (text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
					{
						List<string> list = new OO00OOO(text).o_oo0O.0.();
						try
						{
							foreach (string text2 in list)
							{
								if (!O__OO0__O.O0O0.o_..Contains(text2) && !text2.StartsWith("~"))
								{
									this.o__oO0O0.0_.().Items.Add(text2);
								}
							}
							goto IL_2FE;
						}
						finally
						{
							List<string>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
					}
					this.o_._00O. = new OleDbConnection(o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(dataRow["ConnectionString"]), O00O0_oo_.O.oO__o.(), o0oO0O0_0__.o_o_oOo_O_._.()));
					this.o_._00O..Open();
					DataTable dataTable;
					if (O__OO0__O.OO_.0oo00Oo0O_.(this.o_._00O.))
					{
						DbDataAdapter dbDataAdapter = new OleDbDataAdapter("select owner,table_name from all_tables where owner not LIKE '%SYS%'", this.o_._00O.);
						dataTable = new DataTable();
						dbDataAdapter.Fill(dataTable);
						try
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow2 = (DataRow)obj;
								this.o__oO0O0.0_.().Items.Add(string.Concat(new string[]
								{
									"\"",
									dataRow2["OWNER"].ToString(),
									"\".\"",
									dataRow2["TABLE_NAME"].ToString(),
									"\""
								}));
							}
							goto IL_2F3;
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
					dataTable = this.o_._00O..GetSchema("Tables");
					string filterExpression = "[TABLE_TYPE]='TABLE'";
					foreach (DataRow dataRow3 in dataTable.Select(filterExpression))
					{
						string text3 = Conversions.ToString(dataRow3["TABLE_NAME"]);
						if (!dataRow3.IsNull("TABLE_SCHEMA") && Operators.CompareString(dataRow3["TABLE_SCHEMA"].ToString(), "dbo", true) != 0)
						{
							text3 = string.Concat(new string[]
							{
								"[",
								dataRow3["TABLE_SCHEMA"].ToString(),
								"].[",
								text3,
								"]"
							});
						}
						if (!text3.StartsWith("~"))
						{
							this.o__oO0O0.0_.().Items.Add(text3);
						}
					}
					IL_2F3:
					this.o_._00O..Close();
					IL_2FE:;
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
			}
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x001B2534 File Offset: 0x001B0734
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OuterTableSetting outerTableSetting = this.OO000oOoO.o.();
			OleDbConnection oleDbConnection = null;
			if (!string.IsNullOrEmpty(outerTableSetting.SourceTable))
			{
				string text = this.o0o0_O0o_OO.oO.().Text;
				if (O00O0_oo_.O.o0o_.().ContainsKey(text))
				{
					oleDbConnection = O00O0_oo_.O.o0o_.()[text];
					new O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000(oleDbConnection, O__OO0__O.o_o__0._Oo.(outerTableSetting, oleDbConnection), null).ShowDialog();
					return;
				}
				if (O00O0_oo_.oo___O0OO.0.().ContainsKey(text))
				{
					new O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000(oleDbConnection, O__OO0__O.o_o__0._Oo.(outerTableSetting, O00O0_oo_.oo___O0OO.0.()[text].Oo.o00.), O00O0_oo_.oo___O0OO.0.()[text]).ShowDialog();
				}
			}
		}

		// Token: 0x06003BE2 RID: 15330 RVA: 0x001B25CC File Offset: 0x001B07CC
		private OuterTableSetting <<EMPTY_NAME>>()
		{
			return new OuterTableSetting
			{
				SourceTable = Conversions.ToString(this.o__oO0O0.0_.().SelectedItem),
				Filter = this.OO000oOoO.o.().Text.Trim(),
				Top = Conversions.ToInteger(this.OO000oOoO.o.().Value),
				Percent = this.OO000oOoO.o.().Checked,
				Fields = this.o00O0_0o_0.0o.().Text.Trim(),
				Include = this.ooo_OO_Ooo._OO.().Checked,
				Order = this.ooo_OO_Ooo._OO.().Text.Trim(),
				AllFields = this.oOo__.o.().Checked,
				AllRows = this.O0_.OO.().Checked
			};
		}

		// Token: 0x06003BE3 RID: 15331 RVA: 0x001B2690 File Offset: 0x001B0890
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OuterTableSetting outerTableSetting = this.OO000oOoO.o.();
			if (!string.IsNullOrEmpty(outerTableSetting.SourceTable))
			{
				DataTable dataTable = new DataTable();
				HttpClient httpClient = null;
				OleDbConnection oleDbConnection = null;
				string text = this.o0o0_O0o_OO.oO.().Text;
				string text2 = "";
				if (O00O0_oo_.O.o0o_.().ContainsKey(text))
				{
					oleDbConnection = O00O0_oo_.O.o0o_.()[text];
					text2 = O__OO0__O.o_o__0._Oo.(outerTableSetting, oleDbConnection);
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text2, oleDbConnection);
					try
					{
						oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
						goto IL_100;
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
						return;
					}
				}
				if (O00O0_oo_.oo___O0OO.0.().ContainsKey(text))
				{
					text2 = O__OO0__O.o_o__0._Oo.(outerTableSetting, O00O0_oo_.oo___O0OO.0.()[text].Oo.o00.);
					dataTable = O00O0_oo_.oo___O0OO.0.()[text].o.00_0o.(text2, true);
					httpClient = O00O0_oo_.oo___O0OO.0.()[text].o_.O0O_O0o0.();
					httpClient.Select = text2;
					httpClient.FormData["Action"] = 1.ToString();
				}
				IL_100:
				if (dataTable.PrimaryKey.Length == 0)
				{
					MessageBox.Show("要加载的外部数据表没有设置主键，请使用添加外部查询表的命令加载！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return;
				}
				if (this.o_._00O..RowState == DataRowState.Detached)
				{
					string text3 = this.o__oO0O0.0_.().Text.Trim();
					text3 = text3.Replace("\"", "");
					if (text3.IndexOf('.') > 0)
					{
						text3 = text3.Substring(text3.IndexOf('.') + 1);
					}
					text3 = text3.Trim(new char[]
					{
						'['
					}).Trim(new char[]
					{
						']'
					});
					o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002(text3, "");
					o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.oo0OO000OO._.(true);
					if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() != DialogResult.OK)
					{
						return;
					}
					string text4 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
					string text5 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
					this.o_._00O.["Name"] = text4;
					this.o_._00O.["DataSource"] = this.o0o0_O0o_OO.oO.().Text;
					this.o_._00O.["Property"] = O__OO0__O.O.__.(outerTableSetting, false, '\v', false);
					O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Rows.Add(this.o_._00O.);
					OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
					OooOOo.O0o_ooo.o.(oleDbConnection, text2, text4, O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, outerTableSetting.SourceTable, true, O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.User, O00O0_oo_.O_._0o_Oo0.(), 30, null, text, httpClient);
					OO_00oOO.DataTables[text4].Oo0O._.();
					OO_00oOO.DataTables[text4].Caption = text5;
					OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[text4]);
					Main.O0.oOO00..O.0o_Oo0__.(Conversions.ToString(this.o_._00O.["Name"]), true, false);
					Main.O0.oOO00..oO00_.O.().SelectedIndex = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
					if (Operators.CompareString(text5, "", true) > 0 || O00O0_oo_.O__o00o0.Ooo..DevelopByCreater)
					{
						OO_00oOO.DataTables[text4].Developer = OO_00oOO.User.Name;
						OO_00oOO.DataTables[text4].o0O_oO0._.(false);
					}
					O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
				}
				else
				{
					string text6 = Conversions.ToString(this.o_._00O.["Name"]);
					if (OO_00oOO.DataTables.Contains(text6))
					{
						if (!OO_00oOO.DataTables[text6].ooo_oO0O_.o0O.(dataTable).O_.0o_O0Oo0_oo.)
						{
							return;
						}
						this.o_._00O.["DataSource"] = this.o0o0_O0o_OO.oO.().Text;
						this.o_._00O.["Property"] = O__OO0__O.O.__.(outerTableSetting, false, '\v', false);
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
						OooOOoOOo.o__o0__O_0O.0_.(this.o_._00O., OO_00oOO.Tables[text6]);
					}
					else
					{
						this.o_._00O.["DataSource"] = text;
						this.o_._00O.["Property"] = O__OO0__O.O.__.(outerTableSetting, false, '\v', false);
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
						OooOOo.O0o_ooo.o.(oleDbConnection, text2, text6, O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, outerTableSetting.SourceTable, true, O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.User, O00O0_oo_.O_._0o_Oo0.(), 30, null, text, httpClient);
						OO_00oOO.DataTables[text6].Oo0O._.();
						OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[text6]);
						Main.O0.oOO00..O.0o_Oo0__.(Conversions.ToString(this.o_._00O.["Name"]), true, true);
						Main.O0.oOO00..oO00_.O.().SelectedIndex = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
						O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
					}
				}
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].Rows.Find(new object[]
				{
					Conversions.ToString(this.o_._00O.["Name"]),
					"SEQUENCE",
					ExtendTablePropertyTypeEnum.SEQUENCE
				});
				if (Operators.CompareString(this.OO.o0OOooO_.().Text.Trim(), "", true) == 0)
				{
					if (dataRow != null)
					{
						dataRow["Property"] = "";
					}
				}
				else
				{
					if (dataRow == null)
					{
						dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].NewRow();
						dataRow["Table"] = Conversions.ToString(this.o_._00O.["Name"]);
						dataRow["Name"] = "SEQUENCE";
						dataRow["Type"] = ExtendTablePropertyTypeEnum.SEQUENCE;
						O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].Rows.Add(dataRow);
					}
					dataRow["Property"] = this.OO.o0OOooO_.().Text.Trim();
					OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()], true);
				}
				OO_00oOO.DataTables[Conversions.ToString(this.o_._00O.["Name"])].SEQUENCE = this.OO.o0OOooO_.().Text.Trim();
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x06003BE4 RID: 15332 RVA: 0x001B2D24 File Offset: 0x001B0F24
		private void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1)
		{
			if (Operators.CompareString(A_1.Value, A_1.OriginalValue, true) != 0 && !OooOOoOOo.oOoo0.0_O_.(A_1.Value))
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x06003BE5 RID: 15333 RVA: 0x001B2D50 File Offset: 0x001B0F50
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.o__oO0O0.0_.().Text, "", true) == 0)
			{
				MessageBox.Show("请先选择数据表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			OO00OOO a_ = null;
			string text = this.o0o0_O0o_OO.oO.().Text;
			if (O00O0_oo_.O.o0o_.().ContainsKey(text))
			{
				OleDbConnection oleDbConnection = O00O0_oo_.O.o0o_.()[text];
			}
			else if (O00O0_oo_.oo___O0OO.0.().ContainsKey(text))
			{
				a_ = O00O0_oo_.oo___O0OO.0.()[text];
			}
			o\u3000\u3002\u30020\u3000\u3002\u3000 o_u3000_u3002_u30020_u3000_u3002_u = new o\u3000\u3002\u30020\u3000\u3002\u3000(this.o_._00O., a_, this.o__oO0O0.0_.().Text, this.o00O0_0o_0.0o.().Text);
			if (o_u3000_u3002_u30020_u3000_u3002_u.ShowDialog() == DialogResult.OK)
			{
				this.o00O0_0o_0.0o.().Value = o_u3000_u3002_u30020_u3000_u3002_u.O.0OoO0oO.();
			}
		}

		// Token: 0x06003BE6 RID: 15334 RVA: 0x001B2E08 File Offset: 0x001B1008
		public O\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3002(DataRow A_0)
		{
			base.Load += this.o___o_.00O.;
			base.FormClosed += this.O._0Oo0oO.;
			this.OO000oOoO.o.();
			this.o_._00O. = A_0;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.o0o0_O0o_OO.oO.()
			});
		}

		// Token: 0x06003BE7 RID: 15335 RVA: 0x001B2E80 File Offset: 0x001B1080
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oOo__.o.().Checked)
			{
				if (Operators.CompareString(this.o00O0_0o_0.0o.().Text, "", true) > 0)
				{
					this.o00O0_0o_0.0o.().Value = "";
				}
				this.o0o0_O0o_OO.oO.().Enabled = false;
			}
		}

		// Token: 0x06003BE8 RID: 15336 RVA: 0x001B2ECF File Offset: 0x001B10CF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.ooo_OO_Ooo._OO.().Checked)
			{
				this.o0o0_O0o_OO.oO.().Enabled = true;
			}
		}

		// Token: 0x06003BE9 RID: 15337 RVA: 0x001B2EEA File Offset: 0x001B10EA
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001889 RID: 6281
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400188A RID: 6282
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400188B RID: 6283
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400188C RID: 6284
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400188D RID: 6285
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400188E RID: 6286
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400188F RID: 6287
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001890 RID: 6288
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001891 RID: 6289
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001892 RID: 6290
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04001893 RID: 6291
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001894 RID: 6292
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04001895 RID: 6293
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001896 RID: 6294
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001897 RID: 6295
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001898 RID: 6296
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001899 RID: 6297
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400189A RID: 6298
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400189B RID: 6299
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400189C RID: 6300
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x0400189D RID: 6301
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400189E RID: 6302
		[CompilerGenerated]
		private Panel <<EMPTY_NAME>>;

		// Token: 0x0400189F RID: 6303
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040018A0 RID: 6304
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040018A1 RID: 6305
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040018A2 RID: 6306
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040018A3 RID: 6307
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040018A4 RID: 6308
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040018A5 RID: 6309
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040018A6 RID: 6310
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040018A7 RID: 6311
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x040018A8 RID: 6312
		private OO00OOO <<EMPTY_NAME>>;

		// Token: 0x040018A9 RID: 6313
		private DataRow <<EMPTY_NAME>>;
	}
}
