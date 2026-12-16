using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000D9 RID: 217
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u30020\u3000\u3002\u3000\u3000 : Form
	{
		// Token: 0x06000C04 RID: 3076 RVA: 0x000571B0 File Offset: 0x000553B0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O.0_O0oO. != null)
				{
					this.O.0_O0oO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x000571F0 File Offset: 0x000553F0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_0_0.ooOO.(new C1Button());
			this.O0O.O_.(new C1Button());
			this.O0o.oo0__0o_o_.(new Label());
			this.O.O0000.(new Label());
			this.O.0__o.(new C1ComboBox());
			this.Oo0oo.0_.(new C1ComboBox());
			this.Oooo_0_.o.(new C1TextBox());
			this.O0._o000.(new RadioButton());
			this.o.O_OOOOo0.(new RadioButton());
			this.Oo00OO.oO0o.(new Label());
			this.o.O_OOOOo0.(new C1ComboBox());
			this.ooO0O0.O000.(new C1TextBox());
			this.O0O_Oo0.O_.(new Label());
			this.o.00_O_O.(new C1TextBox());
			this.O.O0000.(new C1CheckBox());
			this.O0O._o0o0OO0O.(new C1CheckBox());
			this.Oo00OO.oO0o.(new C1CheckBox());
			this.O0o.oo0__0o_o_.(new C1CheckBox());
			this.OOOo.__O.(new Label());
			this.o.O_OOOOo0.(new Label());
			this.O0._o000.(new C1ComboBox());
			this.oo_0.0o0O_OO.(new C1CheckBox());
			this.Oo0oo.0_.(new Label());
			this.O0_O__o._.(new C1ComboBox());
			this.OOOo.__O.(new C1CheckBox());
			((ISupportInitialize)this.O._OO_oO.()).BeginInit();
			((ISupportInitialize)this.o.o00_Oo.()).BeginInit();
			((ISupportInitialize)this.o_oOO00O._o.()).BeginInit();
			((ISupportInitialize)this.O.0oO.()).BeginInit();
			((ISupportInitialize)this.o.0OOO__0_Oo.()).BeginInit();
			((ISupportInitialize)this.O00_.OO_.()).BeginInit();
			((ISupportInitialize)this.o_oOO00O._o.()).BeginInit();
			((ISupportInitialize)this.o_0_0.ooOO.()).BeginInit();
			((ISupportInitialize)this.OOO0oOO_O.0OO.()).BeginInit();
			((ISupportInitialize)this.o00._O0__00.()).BeginInit();
			((ISupportInitialize)this.oo0Oo_oOo.0.()).BeginInit();
			((ISupportInitialize)this.o_ooo00o0_0.0o.()).BeginInit();
			((ISupportInitialize)this.O.oO_0.()).BeginInit();
			((ISupportInitialize)this.OooO_0O.Ooo.()).BeginInit();
			((ISupportInitialize)this.o__.__O0oo0o.()).BeginInit();
			((ISupportInitialize)this.Oo.O00.()).BeginInit();
			base.SuspendLayout();
			this.O._OO_oO.().DialogResult = DialogResult.Cancel;
			this.O._OO_oO.().ImageAlign = ContentAlignment.MiddleLeft;
			this.O._OO_oO.().Location = new Point(187, 358);
			this.O._OO_oO.().Name = "btnCancel";
			this.O._OO_oO.().Size = new Size(75, 23);
			this.O._OO_oO.().TabIndex = 15;
			this.O._OO_oO.().Text = "取消";
			this.O._OO_oO.().UseVisualStyleBackColor = true;
			this.o.o00_Oo.().ImageAlign = ContentAlignment.MiddleLeft;
			this.o.o00_Oo.().Location = new Point(96, 358);
			this.o.o00_Oo.().Name = "btnOK";
			this.o.o00_Oo.().Size = new Size(75, 23);
			this.o.o00_Oo.().TabIndex = 14;
			this.o.o00_Oo.().Text = "确定";
			this.o.o00_Oo.().UseVisualStyleBackColor = true;
			this.oo0Oo_oOo.0.().AutoSize = true;
			this.oo0Oo_oOo.0.().Location = new Point(25, 126);
			this.oo0Oo_oOo.0.().Margin = new Padding(2, 0, 2, 0);
			this.oo0Oo_oOo.0.().Name = "Label3";
			this.oo0Oo_oOo.0.().Size = new Size(47, 12);
			this.oo0Oo_oOo.0.().TabIndex = 14;
			this.oo0Oo_oOo.0.().Text = "名称列:";
			this.o_ooo00o0_0.0o.().AutoSize = true;
			this.o_ooo00o0_0.0o.().Location = new Point(25, 23);
			this.o_ooo00o0_0.0o.().Margin = new Padding(2, 0, 2, 0);
			this.o_ooo00o0_0.0o.().Name = "Label1";
			this.o_ooo00o0_0.0o.().Size = new Size(47, 12);
			this.o_ooo00o0_0.0o.().TabIndex = 12;
			this.o_ooo00o0_0.0o.().Text = "层级列:";
			this.o_oOO00O._o.().AllowSpinLoop = false;
			this.o_oOO00O._o.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.o_oOO00O._o.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.o_oOO00O._o.().Cursor = Cursors.Arrow;
			this.o_oOO00O._o.().DropDownStyle = DropDownStyle.DropDownList;
			this.o_oOO00O._o.().GapHeight = 0;
			this.o_oOO00O._o.().ImagePadding = new Padding(0);
			this.o_oOO00O._o.().ItemsDisplayMember = "";
			this.o_oOO00O._o.().ItemsValueMember = "";
			this.o_oOO00O._o.().Location = new Point(87, 123);
			this.o_oOO00O._o.().Name = "lstCaptionCols";
			this.o_oOO00O._o.().Size = new Size(239, 19);
			this.o_oOO00O._o.().TabIndex = 3;
			this.o_oOO00O._o.().Tag = null;
			this.O.0oO.().AllowSpinLoop = false;
			this.O.0oO.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.O.0oO.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.O.0oO.().Cursor = Cursors.Arrow;
			this.O.0oO.().DropDownStyle = DropDownStyle.DropDownList;
			this.O.0oO.().GapHeight = 0;
			this.O.0oO.().ImagePadding = new Padding(0);
			this.O.0oO.().ItemsDisplayMember = "";
			this.O.0oO.().ItemsValueMember = "";
			this.O.0oO.().Location = new Point(87, 21);
			this.O.0oO.().Name = "lstPathCols";
			this.O.0oO.().Size = new Size(239, 19);
			this.O.0oO.().TabIndex = 0;
			this.O.0oO.().Tag = null;
			this.o.0OOO__0_Oo.().Location = new Point(111, 53);
			this.o.0OOO__0_Oo.().Margin = new Padding(2, 1, 2, 1);
			this.o.0OOO__0_Oo.().Name = "txtSeparator";
			this.o.0OOO__0_Oo.().Size = new Size(117, 19);
			this.o.0OOO__0_Oo.().TabIndex = 1;
			this.o.0OOO__0_Oo.().Tag = null;
			this.o.0OOO__0_Oo.().Value = "\\";
			this.o__.__O0oo0o.().AutoSize = true;
			this.o__.__O0oo0o.().Checked = true;
			this.o__.__O0oo0o.().Location = new Point(25, 53);
			this.o__.__O0oo0o.().Margin = new Padding(2, 1, 2, 1);
			this.o__.__O0oo0o.().Name = "raoSep";
			this.o__.__O0oo0o.().Size = new Size(77, 16);
			this.o__.__O0oo0o.().TabIndex = 19;
			this.o__.__O0oo0o.().TabStop = true;
			this.o__.__O0oo0o.().Text = "符号分割:";
			this.o__.__O0oo0o.().UseVisualStyleBackColor = true;
			this.o_oOO00O._o.().AutoSize = true;
			this.o_oOO00O._o.().Location = new Point(25, 85);
			this.o_oOO00O._o.().Margin = new Padding(2, 1, 2, 1);
			this.o_oOO00O._o.().Name = "rdoLens";
			this.o_oOO00O._o.().Size = new Size(77, 16);
			this.o_oOO00O._o.().TabIndex = 20;
			this.o_oOO00O._o.().TabStop = true;
			this.o_oOO00O._o.().Text = "长度分割:";
			this.o_oOO00O._o.().UseVisualStyleBackColor = true;
			this.Oo.O00.().AutoSize = true;
			this.Oo.O00.().Location = new Point(25, 157);
			this.Oo.O00.().Margin = new Padding(2, 0, 2, 0);
			this.Oo.O00.().Name = "Label2";
			this.Oo.O00.().Size = new Size(47, 12);
			this.Oo.O00.().TabIndex = 22;
			this.Oo.O00.().Text = "数值列:";
			this.O00_.OO_.().AllowSpinLoop = false;
			this.O00_.OO_.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.O00_.OO_.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.O00_.OO_.().Cursor = Cursors.Arrow;
			this.O00_.OO_.().DropDownStyle = DropDownStyle.DropDownList;
			this.O00_.OO_.().GapHeight = 0;
			this.O00_.OO_.().ImagePadding = new Padding(0);
			this.O00_.OO_.().ItemsDisplayMember = "";
			this.O00_.OO_.().ItemsValueMember = "";
			this.O00_.OO_.().Location = new Point(87, 155);
			this.O00_.OO_.().Name = "lstValueCols";
			this.O00_.OO_.().Size = new Size(239, 19);
			this.O00_.OO_.().TabIndex = 4;
			this.O00_.OO_.().Tag = null;
			this.o_oOO00O._o.().Enabled = false;
			this.o_oOO00O._o.().Location = new Point(111, 84);
			this.o_oOO00O._o.().Margin = new Padding(2, 1, 2, 1);
			this.o_oOO00O._o.().Name = "txtLengths";
			this.o_oOO00O._o.().Size = new Size(117, 19);
			this.o_oOO00O._o.().TabIndex = 2;
			this.o_oOO00O._o.().Tag = null;
			this.o_oOO00O._o.().Value = "";
			this.oo_o0_oo_OO._.().AutoSize = true;
			this.oo_o0_oo_OO._.().Location = new Point(205, 313);
			this.oo_o0_oo_OO._.().Margin = new Padding(2, 0, 2, 0);
			this.oo_o0_oo_OO._.().Name = "Label5";
			this.oo_o0_oo_OO._.().Size = new Size(17, 12);
			this.oo_o0_oo_OO._.().TabIndex = 29;
			this.oo_o0_oo_OO._.().Text = "级";
			this.o_0_0.ooOO.().DataType = typeof(int);
			this.o_0_0.ooOO.().Enabled = false;
			this.o_0_0.ooOO.().Location = new Point(172, 310);
			this.o_0_0.ooOO.().Name = "txtLevel";
			this.o_0_0.ooOO.().Size = new Size(29, 19);
			this.o_0_0.ooOO.().TabIndex = 12;
			this.o_0_0.ooOO.().Tag = null;
			this.o_0_0.ooOO.().Value = 0;
			this.OOO0oOO_O.0OO.().AutoSize = true;
			this.OOO0oOO_O.0OO.().BorderStyle = BorderStyle.None;
			this.OOO0oOO_O.0OO.().Location = new Point(87, 285);
			this.OOO0oOO_O.0OO.().Margin = new Padding(2, 1, 2, 1);
			this.OOO0oOO_O.0OO.().Name = "chkShowGridTree";
			this.OOO0oOO_O.0OO.().Size = new Size(84, 16);
			this.OOO0oOO_O.0OO.().TabIndex = 9;
			this.OOO0oOO_O.0OO.().Text = "显示折叠树";
			this.OOO0oOO_O.0OO.().UseVisualStyleBackColor = true;
			this.OOO0oOO_O.0OO.().Value = null;
			this.o00._O0__00.().AutoSize = true;
			this.o00._O0__00.().BorderStyle = BorderStyle.None;
			this.o00._O0__00.().Enabled = false;
			this.o00._O0__00.().Location = new Point(87, 311);
			this.o00._O0__00.().Margin = new Padding(2, 1, 2, 1);
			this.o00._O0__00.().Name = "chkAutoFold";
			this.o00._O0__00.().Size = new Size(90, 16);
			this.o00._O0__00.().TabIndex = 11;
			this.o00._O0__00.().Text = "默认展开到:";
			this.o00._O0__00.().UseVisualStyleBackColor = true;
			this.o00._O0__00.().Value = null;
			this.oo0Oo_oOo.0.().AutoSize = true;
			this.oo0Oo_oOo.0.().BorderStyle = BorderStyle.None;
			this.oo0Oo_oOo.0.().Location = new Point(218, 257);
			this.oo0Oo_oOo.0.().Margin = new Padding(2, 1, 2, 1);
			this.oo0Oo_oOo.0.().Name = "chkAutoSum";
			this.oo0Oo_oOo.0.().Size = new Size(108, 16);
			this.oo0Oo_oOo.0.().TabIndex = 8;
			this.oo0Oo_oOo.0.().Text = "汇总子目录数据";
			this.oo0Oo_oOo.0.().UseVisualStyleBackColor = true;
			this.oo0Oo_oOo.0.().Value = null;
			this.o_ooo00o0_0.0o.().AutoSize = true;
			this.o_ooo00o0_0.0o.().BorderStyle = BorderStyle.None;
			this.o_ooo00o0_0.0o.().Checked = true;
			this.o_ooo00o0_0.0o.().CheckState = CheckState.Checked;
			this.o_ooo00o0_0.0o.().Location = new Point(87, 257);
			this.o_ooo00o0_0.0o.().Margin = new Padding(2, 1, 2, 1);
			this.o_ooo00o0_0.0o.().Name = "chkIncludeSub";
			this.o_ooo00o0_0.0o.().Size = new Size(108, 16);
			this.o_ooo00o0_0.0o.().TabIndex = 7;
			this.o_ooo00o0_0.0o.().Text = "显示子目录内容";
			this.o_ooo00o0_0.0o.().UseVisualStyleBackColor = true;
			this.o_ooo00o0_0.0o.().Value = true;
			this.OooO_0O.Ooo.().AutoSize = true;
			this.OooO_0O.Ooo.().Location = new Point(37, 259);
			this.OooO_0O.Ooo.().Margin = new Padding(2, 0, 2, 0);
			this.OooO_0O.Ooo.().Name = "Label4";
			this.OooO_0O.Ooo.().Size = new Size(35, 12);
			this.OooO_0O.Ooo.().TabIndex = 30;
			this.OooO_0O.Ooo.().Text = "选项:";
			this.O.0oO.().AutoSize = true;
			this.O.0oO.().Location = new Point(25, 190);
			this.O.0oO.().Margin = new Padding(2, 0, 2, 0);
			this.O.0oO.().Name = "Label6";
			this.O.0oO.().Size = new Size(47, 12);
			this.O.0oO.().TabIndex = 32;
			this.O.0oO.().Text = "排序列:";
			this.O.oO_0.().AllowSpinLoop = false;
			this.O.oO_0.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.O.oO_0.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.O.oO_0.().Cursor = Cursors.Arrow;
			this.O.oO_0.().DropDownStyle = DropDownStyle.DropDownList;
			this.O.oO_0.().GapHeight = 0;
			this.O.oO_0.().ImagePadding = new Padding(0);
			this.O.oO_0.().ItemsDisplayMember = "";
			this.O.oO_0.().ItemsValueMember = "";
			this.O.oO_0.().Location = new Point(87, 187);
			this.O.oO_0.().Name = "lstSortCols";
			this.O.oO_0.().Size = new Size(239, 19);
			this.O.oO_0.().TabIndex = 5;
			this.O.oO_0.().Tag = null;
			this.OooO_0O.Ooo.().AutoSize = true;
			this.OooO_0O.Ooo.().BorderStyle = BorderStyle.None;
			this.OooO_0O.Ooo.().Enabled = false;
			this.OooO_0O.Ooo.().Location = new Point(278, 311);
			this.OooO_0O.Ooo.().Margin = new Padding(2, 1, 2, 1);
			this.OooO_0O.Ooo.().Name = "chkdesc";
			this.OooO_0O.Ooo.().Size = new Size(48, 16);
			this.OooO_0O.Ooo.().TabIndex = 13;
			this.OooO_0O.Ooo.().Text = "降序";
			this.OooO_0O.Ooo.().UseVisualStyleBackColor = true;
			this.OooO_0O.Ooo.().Value = null;
			this.Oo.oOo0Oo.().AutoSize = true;
			this.Oo.oOo0Oo.().Location = new Point(25, 222);
			this.Oo.oOo0Oo.().Margin = new Padding(2, 0, 2, 0);
			this.Oo.oOo0Oo.().Name = "Label8";
			this.Oo.oOo0Oo.().Size = new Size(47, 12);
			this.Oo.oOo0Oo.().TabIndex = 38;
			this.Oo.oOo0Oo.().Text = "树类型:";
			this.o__.__O0oo0o.().AllowSpinLoop = false;
			this.o__.__O0oo0o.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.o__.__O0oo0o.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.o__.__O0oo0o.().Cursor = Cursors.Arrow;
			this.o__.__O0oo0o.().DropDownStyle = DropDownStyle.DropDownList;
			this.o__.__O0oo0o.().GapHeight = 0;
			this.o__.__O0oo0o.().ImagePadding = new Padding(0);
			this.o__.__O0oo0o.().ItemsDisplayMember = "";
			this.o__.__O0oo0o.().ItemsValueMember = "";
			this.o__.__O0oo0o.().Location = new Point(87, 219);
			this.o__.__O0oo0o.().Name = "lstTreeType";
			this.o__.__O0oo0o.().Size = new Size(239, 19);
			this.o__.__O0oo0o.().TabIndex = 6;
			this.o__.__O0oo0o.().Tag = null;
			this.Oo.O00.().AutoSize = true;
			this.Oo.O00.().BorderStyle = BorderStyle.None;
			this.Oo.O00.().Enabled = false;
			this.Oo.O00.().Location = new Point(254, 285);
			this.Oo.O00.().Margin = new Padding(2, 1, 2, 1);
			this.Oo.O00.().Name = "chkMergeTotal";
			this.Oo.O00.().Size = new Size(72, 16);
			this.Oo.O00.().TabIndex = 10;
			this.Oo.O00.().Text = "合并汇总";
			this.Oo.O00.().UseVisualStyleBackColor = true;
			this.Oo.O00.().Value = null;
			base.AcceptButton = this.o.o00_Oo.();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.O._OO_oO.();
			base.ClientSize = new Size(351, 396);
			base.Controls.Add(this.Oo.O00.());
			base.Controls.Add(this.Oo.oOo0Oo.());
			base.Controls.Add(this.o__.__O0oo0o.());
			base.Controls.Add(this.OooO_0O.Ooo.());
			base.Controls.Add(this.O.0oO.());
			base.Controls.Add(this.O.oO_0.());
			base.Controls.Add(this.o_0_0.ooOO.());
			base.Controls.Add(this.OooO_0O.Ooo.());
			base.Controls.Add(this.oo_o0_oo_OO._.());
			base.Controls.Add(this.OOO0oOO_O.0OO.());
			base.Controls.Add(this.o00._O0__00.());
			base.Controls.Add(this.oo0Oo_oOo.0.());
			base.Controls.Add(this.o_ooo00o0_0.0o.());
			base.Controls.Add(this.o_oOO00O._o.());
			base.Controls.Add(this.Oo.O00.());
			base.Controls.Add(this.O00_.OO_.());
			base.Controls.Add(this.o_oOO00O._o.());
			base.Controls.Add(this.o__.__O0oo0o.());
			base.Controls.Add(this.o.0OOO__0_Oo.());
			base.Controls.Add(this.O._OO_oO.());
			base.Controls.Add(this.o.o00_Oo.());
			base.Controls.Add(this.oo0Oo_oOo.0.());
			base.Controls.Add(this.o_ooo00o0_0.0o.());
			base.Controls.Add(this.o_oOO00O._o.());
			base.Controls.Add(this.O.0oO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(2, 1, 2, 1);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oO.....OO";
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "设置层级筛选树";
			((ISupportInitialize)this.O._OO_oO.()).EndInit();
			((ISupportInitialize)this.o.o00_Oo.()).EndInit();
			((ISupportInitialize)this.o_oOO00O._o.()).EndInit();
			((ISupportInitialize)this.O.0oO.()).EndInit();
			((ISupportInitialize)this.o.0OOO__0_Oo.()).EndInit();
			((ISupportInitialize)this.O00_.OO_.()).EndInit();
			((ISupportInitialize)this.o_oOO00O._o.()).EndInit();
			((ISupportInitialize)this.o_0_0.ooOO.()).EndInit();
			((ISupportInitialize)this.OOO0oOO_O.0OO.()).EndInit();
			((ISupportInitialize)this.o00._O0__00.()).EndInit();
			((ISupportInitialize)this.oo0Oo_oOo.0.()).EndInit();
			((ISupportInitialize)this.o_ooo00o0_0.0o.()).EndInit();
			((ISupportInitialize)this.O.oO_0.()).EndInit();
			((ISupportInitialize)this.OooO_0O.Ooo.()).EndInit();
			((ISupportInitialize)this.o__.__O0oo0o.()).EndInit();
			((ISupportInitialize)this.Oo.O00.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x000585AC File Offset: 0x000567AC
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oooo_0_.o.;
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x000585B4 File Offset: 0x000567B4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oooo_0_.o. = A_0;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x000585BD File Offset: 0x000567BD
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.00_O_O.;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x000585C8 File Offset: 0x000567C8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOoO_.0.);
			C1Button c1Button = this.o.00_O_O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.00_O_O. = A_0;
			c1Button = this.o.00_O_O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0005860B File Offset: 0x0005680B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.o_o0_O.;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00058613 File Offset: 0x00056813
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.o_o0_O. = A_0;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0005861C File Offset: 0x0005681C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o00O.O00_O00_.;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00058624 File Offset: 0x00056824
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o00O.O00_O00_. = A_0;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0005862D File Offset: 0x0005682D
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o.o_o0_O.;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00058635 File Offset: 0x00056835
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o.o_o0_O. = A_0;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0005863E File Offset: 0x0005683E
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o00O.O00_O00_.;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00058646 File Offset: 0x00056846
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o00O.O00_O00_. = A_0;
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0005864F File Offset: 0x0005684F
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O.0_O0oO.;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00058657 File Offset: 0x00056857
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O.0_O0oO. = A_0;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00058660 File Offset: 0x00056860
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O.0_O0oO.;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00058668 File Offset: 0x00056868
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.O0oo.O_.);
			RadioButton o.0_O0oO. = this.O.0_O0oO.;
			if (o.0_O0oO. != null)
			{
				o.0_O0oO..CheckedChanged -= value;
			}
			this.O.0_O0oO. = A_0;
			o.0_O0oO. = this.O.0_O0oO.;
			if (o.0_O0oO. != null)
			{
				o.0_O0oO..CheckedChanged += value;
			}
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x000586AB File Offset: 0x000568AB
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O__0.O.;
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x000586B4 File Offset: 0x000568B4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.O0oo.O_.);
			RadioButton o__0.O. = this.O__0.O.;
			if (o__0.O. != null)
			{
				o__0.O..CheckedChanged -= value;
			}
			this.O__0.O. = A_0;
			o__0.O. = this.O__0.O.;
			if (o__0.O. != null)
			{
				o__0.O..CheckedChanged += value;
			}
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x000586F7 File Offset: 0x000568F7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_OO_0o.OO.;
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x000586FF File Offset: 0x000568FF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_OO_0o.OO. = A_0;
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x00058708 File Offset: 0x00056908
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OOOoO._.;
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x00058710 File Offset: 0x00056910
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.OOOoO._. = A_0;
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x00058719 File Offset: 0x00056919
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O__0.O.;
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x00058721 File Offset: 0x00056921
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O__0.O. = A_0;
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0005872A File Offset: 0x0005692A
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_00.o.;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00058732 File Offset: 0x00056932
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_00.o. = A_0;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0005873B File Offset: 0x0005693B
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OOOoO._.;
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00058743 File Offset: 0x00056943
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OOOoO._. = A_0;
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0005874C File Offset: 0x0005694C
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o.o_o0_O.;
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00058754 File Offset: 0x00056954
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.OO0.O_0OO.);
			C1CheckBox c1CheckBox = this.o.o_o0_O.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged -= value;
			}
			this.o.o_o0_O. = A_0;
			c1CheckBox = this.o.o_o0_O.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged += value;
			}
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x00058797 File Offset: 0x00056997
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o.00_O_O.;
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x000587A0 File Offset: 0x000569A0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.OO0.O_0OO.);
			C1CheckBox c1CheckBox = this.o.00_O_O.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged -= value;
			}
			this.o.00_O_O. = A_0;
			c1CheckBox = this.o.00_O_O.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged += value;
			}
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x000587E3 File Offset: 0x000569E3
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.ooO0O0.O000.;
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x000587EC File Offset: 0x000569EC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.O._OO_oO.);
			C1CheckBox c1CheckBox = this.ooO0O0.O000.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged -= value;
			}
			this.ooO0O0.O000. = A_0;
			c1CheckBox = this.ooO0O0.O000.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged += value;
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0005882F File Offset: 0x00056A2F
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O.00oo.;
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x00058837 File Offset: 0x00056A37
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O.00oo. = A_0;
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x00058840 File Offset: 0x00056A40
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo0O_0o.OoOo.;
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x00058848 File Offset: 0x00056A48
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo0O_0o.OoOo. = A_0;
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x00058851 File Offset: 0x00056A51
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oOO0O._O.;
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x00058859 File Offset: 0x00056A59
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oOO0O._O. = A_0;
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00058862 File Offset: 0x00056A62
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0o00.o_o.;
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0005886C File Offset: 0x00056A6C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O0O.O_.);
			C1ComboBox o0o00.o_o. = this.O0o00.o_o.;
			if (o0o00.o_o. != null)
			{
				o0o00.o_o..SelectedIndexChanged -= value;
			}
			this.O0o00.o_o. = A_0;
			o0o00.o_o. = this.O0o00.o_o.;
			if (o0o00.o_o. != null)
			{
				o0o00.o_o..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x000588AF File Offset: 0x00056AAF
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O.Oo_.;
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x000588B7 File Offset: 0x00056AB7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O.Oo_. = A_0;
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x000588C0 File Offset: 0x00056AC0
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_.0O0.;
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x000588C8 File Offset: 0x00056AC8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_.0O0. = A_0;
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x000588D1 File Offset: 0x00056AD1
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OO_0_Oo00.__.;
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x000588DC File Offset: 0x00056ADC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.o.0OOO__0_Oo.);
			C1ComboBox oo_0_Oo00.__. = this.OO_0_Oo00.__.;
			if (oo_0_Oo00.__. != null)
			{
				oo_0_Oo00.__..SelectedIndexChanged -= value;
			}
			this.OO_0_Oo00.__. = A_0;
			oo_0_Oo00.__. = this.OO_0_Oo00.__.;
			if (oo_0_Oo00.__. != null)
			{
				oo_0_Oo00.__..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x0005891F File Offset: 0x00056B1F
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o0oO_.oO0O_o.;
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00058927 File Offset: 0x00056B27
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o0oO_.oO0O_o. = A_0;
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00058930 File Offset: 0x00056B30
		public O\u3000\u3002\u30020\u3000\u3002\u3000\u3000(Table A_0, OO_OOo_00 A_1)
		{
			base.Load += this.OoO0.0.;
			base.FormClosed += this.o.o00_Oo.;
			this.O.0_O0oO. = new Dictionary<string, string>();
			this.o.0OOO__0_Oo.();
			this.oo__O.0. = A_0;
			this.oo__O.0. = A_1;
			this.o__.__O0oo0o.().DataType = typeof(TreeTypeEnum);
			this.o__.__O0oo0o.().ItemsDataSource = Enum.GetValues(typeof(TreeTypeEnum));
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x000589B8 File Offset: 0x00056BB8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o_oOO00O._o.().Items.Add("");
			this.O00_.OO_.().Items.Add("");
			this.O.oO_0.().Items.Add("");
			try
			{
				foreach (DataCol dataCol in this.oo__O.0..DataTable.DataCols)
				{
					string left = "";
					if (Operators.CompareString(dataCol.Caption, "", true) > 0 && !this.O.0_O0oO..ContainsKey(dataCol.Caption))
					{
						left = dataCol.Caption;
						this.O.0_O0oO..Add(dataCol.Caption, dataCol.Name);
						this.O.oO_0.().Items.Add(dataCol.Caption);
					}
					else
					{
						this.O.oO_0.().Items.Add(dataCol.Name);
					}
					if (Operators.CompareString(this.oo__O.0..O_o.__., dataCol.Name, true) == 0)
					{
						this.O.oO_0.().SelectedIndex = this.O.oO_0.().Items.Count - 1;
						this.OooO_0O.Ooo.().Checked = this.oo__O.0..O_OOo_O.0_.;
					}
					if (dataCol.IsString)
					{
						if (Operators.CompareString(left, "", true) > 0)
						{
							this.O.0oO.().Items.Add(dataCol.Caption);
							this.o_oOO00O._o.().Items.Add(dataCol.Caption);
						}
						else
						{
							this.O.0oO.().Items.Add(dataCol.Name);
							this.o_oOO00O._o.().Items.Add(dataCol.Name);
						}
						if (Operators.CompareString(this.oo__O.0..ooo.0O_oo., dataCol.Name, true) == 0)
						{
							this.O.0oO.().SelectedIndex = this.O.0oO.().Items.Count - 1;
						}
						if (Operators.CompareString(this.oo__O.0..oo.oOO_0., dataCol.Name, true) == 0)
						{
							this.o_oOO00O._o.().SelectedIndex = this.o_oOO00O._o.().Items.Count - 1;
						}
					}
					else if (dataCol.IsNumeric)
					{
						if (Operators.CompareString(left, "", true) > 0)
						{
							this.O00_.OO_.().Items.Add(dataCol.Caption);
						}
						else
						{
							this.O00_.OO_.().Items.Add(dataCol.Name);
						}
						if (Operators.CompareString(this.oo__O.0..ooOoO.ooo., dataCol.Name, true) == 0)
						{
							this.O00_.OO_.().SelectedIndex = this.O00_.OO_.().Items.Count - 1;
						}
					}
				}
			}
			finally
			{
				IEnumerator<DataCol> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			if (Operators.CompareString(Conversions.ToString(this.oo__O.0..o0OO0_O.oo.), "", true) > 0)
			{
				this.o.0OOO__0_Oo.().Value = this.oo__O.0..o0OO0_O.oo.;
			}
			if (Operators.CompareString(this.oo__O.0..Ooo_.0., "", true) > 0)
			{
				this.o_oOO00O._o.().Value = this.oo__O.0..Ooo_.0.;
				this.o_oOO00O._o.().Checked = true;
			}
			this.o_ooo00o0_0.0o.().Checked = this.oo__O.0..O__Ooo.O.;
			this.oo0Oo_oOo.0.().Checked = this.oo__O.0..O.00o00.;
			this.Oo.O00.().Checked = this.oo__O.0..O00.oOO.;
			this.OOO0oOO_O.0OO.().Checked = this.oo__O.0..Oo0O.O__.;
			this.o_0_0.ooOO.().Value = this.oo__O.0..oOo_000O_.o0_.;
			this.o00._O0__00.().Checked = (this.OOO0oOO_O.0OO.().Checked && this.oo__O.0..oOo_000O_.o0_. >= 0);
			if (this.oo__O.0. == OO_OOo_00.O.O_oO__00_OO.)
			{
				this.o__.__O0oo0o.().SelectedItem = TreeTypeEnum.BOM;
				return;
			}
			if (this.oo__O.0..oo.000.)
			{
				this.o__.__O0oo0o.().SelectedItem = TreeTypeEnum.项目;
				return;
			}
			this.o__.__O0oo0o.().SelectedItem = TreeTypeEnum.普通;
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00058DFC File Offset: 0x00056FFC
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x00058E10 File Offset: 0x00057010
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string left = null;
			if (this.O.0oO.().SelectedIndex >= 0)
			{
				left = this.O0O.O_.(this.O.0oO.().SelectedItem.ToString());
			}
			bool flag;
			if (this.o__.__O0oo0o.().Checked)
			{
				if (Operators.CompareString(this.o.0OOO__0_Oo.().Text, "", true) > 0 && Operators.CompareString(left, "", true) > 0)
				{
					flag = true;
				}
			}
			else if (Operators.CompareString(this.o_oOO00O._o.().Text, "", true) > 0)
			{
				string[] array = Regex.Split(this.o_oOO00O._o.().Text, "[^\\d]+");
				List<int> list = new List<int>();
				if (array.Length > 0)
				{
					int num = array.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						int item;
						if (int.TryParse(array[i], out item))
						{
							list.Add(item);
						}
					}
					if (list.Count == array.Length)
					{
						flag = true;
					}
					else
					{
						MessageBox.Show("请正确输入用逗号分割的长度，例如:1,3,2");
					}
				}
			}
			if (flag)
			{
				OO_00oOO.LockBaseMainForm();
				this.O._OO_oO.();
				this.O0O.O_.();
				this.oo__O.0..OpenLayersTree();
				base.DialogResult = DialogResult.OK;
				this.oo__O.0..NeedSaveSetting = true;
				this.oo__O.0..O.O0_00o.(true);
				OO_00oOO.UnlockBaseMainForm();
			}
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00058F4C File Offset: 0x0005714C
		private void <<EMPTY_NAME>>()
		{
			this.oo__O.0..ooo.0O_oo. = "";
			this.oo__O.0..o0OO0_O.oo. = '\0';
			this.oo__O.0..Ooo_.0. = "";
			this.oo__O.0..oo.oOO_0. = "";
			this.oo__O.0..ooOoO.ooo. = "";
			this.oo__O.0..O__Ooo.O. = false;
			this.oo__O.0..O00.oOO. = true;
			this.oo__O.0..O.00o00. = false;
			this.oo__O.0..Oo0O.O__. = false;
			this.oo__O.0..oOo_000O_.o0_. = -1;
			this.oo__O.0..O_o.__. = "";
			this.oo__O.0..O_OOo_O.0_. = false;
			this.oo__O.0..oo.000. = true;
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0005900C File Offset: 0x0005720C
		private void <<EMPTY_NAME>>()
		{
			this.oo__O.0..ooo.0O_oo. = this.O0O.O_.(this.O.0oO.().SelectedItem.ToString());
			if (this.o__.__O0oo0o.().Checked)
			{
				this.oo__O.0..o0OO0_O.oo. = this.o.0OOO__0_Oo.().Text[0];
			}
			else
			{
				this.oo__O.0..Ooo_.0. = this.o_oOO00O._o.().Text;
			}
			if (this.o_oOO00O._o.().SelectedIndex > 0)
			{
				this.oo__O.0..oo.oOO_0. = this.O0O.O_.(this.o_oOO00O._o.().SelectedItem.ToString());
			}
			if (this.O00_.OO_.().SelectedIndex > 0)
			{
				this.oo__O.0..ooOoO.ooo. = this.O0O.O_.(this.O00_.OO_.().SelectedItem.ToString());
			}
			if (this.O.oO_0.().SelectedIndex > 0)
			{
				this.oo__O.0..O_o.__. = this.O0O.O_.(this.O.oO_0.().SelectedItem.ToString());
				this.oo__O.0..O_OOo_O.0_. = this.OooO_0O.Ooo.().Checked;
			}
			else
			{
				this.oo__O.0..O_OOo_O.0_. = false;
			}
			this.oo__O.0..O__Ooo.O. = this.o_ooo00o0_0.0o.().Checked;
			this.oo__O.0..O00.oOO. = this.Oo.O00.().Checked;
			this.oo__O.0..O.00o00. = (this.oo0Oo_oOo.0.().Checked && this.oo__O.0. == OO_OOo_00.Oo.Oo0O_O_o_O.);
			this.oo__O.0..Oo0O.O__. = this.OOO0oOO_O.0OO.().Checked;
			if (Conversions.ToInteger(this.o__.__O0oo0o.().Value) == 0)
			{
				this.oo__O.0..O__oO.00_o. = OO_OOo_00.O.O_oO__00_OO.;
				this.oo__O.0..oo.000. = true;
			}
			else
			{
				this.oo__O.0..O__oO.00_o. = OO_OOo_00.Oo.Oo0O_O_o_O.;
				this.oo__O.0..oo.000. = (Conversions.ToInteger(this.o__.__O0oo0o.().Value) == 1);
			}
			if (this.o00._O0__00.().Checked && this.o_0_0.ooOO.().Value != null)
			{
				this.oo__O.0..oOo_000O_.o0_. = Conversions.ToInteger(this.o_0_0.ooOO.().Value);
				return;
			}
			this.oo__O.0..oOo_000O_.o0_. = -1;
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0005922C File Offset: 0x0005742C
		private string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (this.O.0_O0oO..ContainsKey(A_0))
			{
				result = this.O.0_O0oO.[A_0];
			}
			else
			{
				result = A_0;
			}
			return result;
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x00059259 File Offset: 0x00057459
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o00._O0__00.().Enabled = this.OOO0oOO_O.0OO.().Checked;
			this.o_0_0.ooOO.().Enabled = this.o00._O0__00.().Checked;
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x00059287 File Offset: 0x00057487
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_oOO00O._o.().Enabled = this.o_oOO00O._o.().Checked;
			this.o.0OOO__0_Oo.().Enabled = this.o__.__O0oo0o.().Checked;
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x000592B8 File Offset: 0x000574B8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Conversions.ToInteger(this.o__.__O0oo0o.().Value) == 0)
			{
				this.oo0Oo_oOo.0.().Enabled = false;
				this.oo0Oo_oOo.0.().Checked = false;
				this.Oo.O00.().Enabled = false;
				this.Oo.O00.().Checked = false;
				return;
			}
			this.oo0Oo_oOo.0.().Enabled = true;
			this.Oo.O00.().Enabled = true;
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x00059320 File Offset: 0x00057520
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.Oo.O00.().Enabled = this.oo0Oo_oOo.0.().Checked;
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x00059338 File Offset: 0x00057538
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OooO_0O.Ooo.().Enabled = (this.O.oO_0.().SelectedIndex > 0);
		}

		// Token: 0x04000498 RID: 1176
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000499 RID: 1177
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400049A RID: 1178
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400049B RID: 1179
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400049C RID: 1180
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400049D RID: 1181
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400049E RID: 1182
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400049F RID: 1183
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040004A0 RID: 1184
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040004A1 RID: 1185
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040004A2 RID: 1186
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040004A3 RID: 1187
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040004A4 RID: 1188
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040004A5 RID: 1189
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040004A6 RID: 1190
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040004A7 RID: 1191
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040004A8 RID: 1192
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040004A9 RID: 1193
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040004AA RID: 1194
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040004AB RID: 1195
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040004AC RID: 1196
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040004AD RID: 1197
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040004AE RID: 1198
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040004AF RID: 1199
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040004B0 RID: 1200
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040004B1 RID: 1201
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040004B2 RID: 1202
		private Table <<EMPTY_NAME>>;

		// Token: 0x040004B3 RID: 1203
		private OO_OOo_00 <<EMPTY_NAME>>;

		// Token: 0x040004B4 RID: 1204
		private Dictionary<string, string> <<EMPTY_NAME>>;
	}
}
