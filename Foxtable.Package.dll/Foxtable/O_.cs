using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using C1.Win.C1Input;
using C1.Win.Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000D6 RID: 214
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class O_\u3000 : Form
	{
		// Token: 0x06000B6B RID: 2923 RVA: 0x00052280 File Offset: 0x00050480
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.ooOO.o__Oo0O_. != null)
				{
					this.ooOO.o__Oo0O_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x000522C0 File Offset: 0x000504C0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o._000O0o_0__0.(new C1Button());
			this.O_._o.(new C1Button());
			this.oO0.O0O__.(new Label());
			this.OooO0O0_._.(new Label());
			this.Oo.__Oo0O0o.(new C1ComboBox());
			this.O00o___.o.(new C1ComboBox());
			this.oo._Oo_oo_0.(new RadioButton());
			this.o__.oo0o.(new RadioButton());
			this.o_O._0Ooo.(new Label());
			this.o__.oo0o.(new Panel());
			this.O.oO0o_O00o.(new Panel());
			this.oo._oo0O.(new C1TextBox());
			this.o0.00O.(new RadioButton());
			this.oo._oo0O.(new RadioButton());
			this.o_o_0____0_0.o.(new C1TextBox());
			this.o.O0Oo.(new Label());
			this.O_._o.(new C1ComboBox());
			this.OO_OO0.OO___o.(new Label());
			this.o_0__0o.0oo_0.(new C1TextBox());
			this.OO_o.O_O.(new Label());
			this.o_O._0Ooo.(new C1ComboBox());
			this.o0.00O.(new Label());
			this.O.oO0o_O00o.(new RadioButton());
			this.o._000O0o_0__0.(new C1MultiSelect());
			this.O.oo_OOO_.(new Label());
			this.Oooo.0o0.(new C1ComboBox());
			this.OO_0O_._o0_0_O.(new Label());
			this.o._000O0o_0__0.(new C1CheckBox());
			this.O0o00_o.o_.(new Label());
			this.OO_OO0.OO___o.(new C1MultiSelect());
			this.O_._o.(new C1CheckBox());
			((ISupportInitialize)this.OoOO._O00.()).BeginInit();
			((ISupportInitialize)this.OoOO._O_0o.()).BeginInit();
			((ISupportInitialize)this.O00o.__0.()).BeginInit();
			((ISupportInitialize)this.o0O__0Oo._0.()).BeginInit();
			this.oo_O0.o.().SuspendLayout();
			this.O._o_0.().SuspendLayout();
			((ISupportInitialize)this.O__O.0O__0_O.()).BeginInit();
			((ISupportInitialize)this.O0._o00o.()).BeginInit();
			((ISupportInitialize)this.o___O.oO.()).BeginInit();
			((ISupportInitialize)this.oOo0o.oOO.()).BeginInit();
			((ISupportInitialize)this.o.oo__oO.()).BeginInit();
			((ISupportInitialize)this.O0o__O.Ooo0oo.()).BeginInit();
			((ISupportInitialize)this.OoOO._O00.()).BeginInit();
			((ISupportInitialize)this.OoOO._O_0o.()).BeginInit();
			base.SuspendLayout();
			this.OoOO._O00.().DialogResult = DialogResult.Cancel;
			this.OoOO._O00.().ImageAlign = ContentAlignment.MiddleLeft;
			this.OoOO._O00.().Location = new Point(252, 389);
			this.OoOO._O00.().Margin = new Padding(4, 4, 4, 4);
			this.OoOO._O00.().Name = "btnCancel";
			this.OoOO._O00.().Size = new Size(100, 29);
			this.OoOO._O00.().TabIndex = 9;
			this.OoOO._O00.().Text = "取消";
			this.OoOO._O00.().UseVisualStyleBackColor = true;
			this.OoOO._O_0o.().ImageAlign = ContentAlignment.MiddleLeft;
			this.OoOO._O_0o.().Location = new Point(129, 389);
			this.OoOO._O_0o.().Margin = new Padding(4, 4, 4, 4);
			this.OoOO._O_0o.().Name = "btnOK";
			this.OoOO._O_0o.().Size = new Size(100, 29);
			this.OoOO._O_0o.().TabIndex = 8;
			this.OoOO._O_0o.().Text = "确定";
			this.OoOO._O_0o.().UseVisualStyleBackColor = true;
			this.o._o__0_O.().AutoSize = true;
			this.o._o__0_O.().Location = new Point(33, 48);
			this.o._o__0_O.().Name = "Label2";
			this.o._o__0_O.().Size = new Size(45, 15);
			this.o._o__0_O.().TabIndex = 19;
			this.o._o__0_O.().Text = "子列:";
			this.o___O.oO.().AutoSize = true;
			this.o___O.oO.().Location = new Point(33, 5);
			this.o___O.oO.().Name = "Label1";
			this.o___O.oO.().Size = new Size(45, 15);
			this.o___O.oO.().TabIndex = 17;
			this.o___O.oO.().Text = "父列:";
			this.O00o.__0.().AllowSpinLoop = false;
			this.O00o.__0.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.O00o.__0.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.O00o.__0.().Cursor = Cursors.Arrow;
			this.O00o.__0.().DropDownStyle = DropDownStyle.DropDownList;
			this.O00o.__0.().GapHeight = 0;
			this.O00o.__0.().ImagePadding = new Padding(0);
			this.O00o.__0.().ItemsDisplayMember = "";
			this.O00o.__0.().ItemsValueMember = "";
			this.O00o.__0.().Location = new Point(108, 44);
			this.O00o.__0.().Margin = new Padding(4, 4, 4, 4);
			this.O00o.__0.().Name = "cmbChildCol";
			this.O00o.__0.().Size = new Size(321, 23);
			this.O00o.__0.().TabIndex = 1;
			this.O00o.__0.().Tag = null;
			this.o0O__0Oo._0.().AllowSpinLoop = false;
			this.o0O__0Oo._0.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.o0O__0Oo._0.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.o0O__0Oo._0.().Cursor = Cursors.Arrow;
			this.o0O__0Oo._0.().DropDownStyle = DropDownStyle.DropDownList;
			this.o0O__0Oo._0.().GapHeight = 0;
			this.o0O__0Oo._0.().ImagePadding = new Padding(0);
			this.o0O__0Oo._0.().ItemsDisplayMember = "";
			this.o0O__0Oo._0.().ItemsValueMember = "";
			this.o0O__0Oo._0.().Location = new Point(108, 1);
			this.o0O__0Oo._0.().Margin = new Padding(4, 4, 4, 4);
			this.o0O__0Oo._0.().Name = "cmbParentCol";
			this.o0O__0Oo._0.().Size = new Size(321, 23);
			this.o0O__0Oo._0.().TabIndex = 0;
			this.o0O__0Oo._0.().Tag = null;
			this.oOo0o.oOO.().AutoSize = true;
			this.oOo0o.oOO.().Checked = true;
			this.oOo0o.oOO.().Location = new Point(151, 30);
			this.oOo0o.oOO.().Margin = new Padding(3, 1, 3, 1);
			this.oOo0o.oOO.().Name = "rdoInline";
			this.oOo0o.oOO.().Size = new Size(73, 19);
			this.oOo0o.oOO.().TabIndex = 0;
			this.oOo0o.oOO.().TabStop = true;
			this.oOo0o.oOO.().Text = "内联型";
			this.oOo0o.oOO.().UseVisualStyleBackColor = true;
			this.O0._o00o.().AutoSize = true;
			this.O0._o00o.().Location = new Point(251, 30);
			this.O0._o00o.().Margin = new Padding(3, 1, 3, 1);
			this.O0._o00o.().Name = "rdoLayers";
			this.O0._o00o.().Size = new Size(73, 19);
			this.O0._o00o.().TabIndex = 1;
			this.O0._o00o.().Text = "层级型";
			this.O0._o00o.().UseVisualStyleBackColor = true;
			this.o0Oo._00.().AutoSize = true;
			this.o0Oo._00.().Location = new Point(33, 31);
			this.o0Oo._00.().Name = "Label3";
			this.o0Oo._00.().Size = new Size(90, 15);
			this.o0Oo._00.().TabIndex = 24;
			this.o0Oo._00.().Text = "折叠表类型:";
			this.oo_O0.o.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.oo_O0.o.().Controls.Add(this.o___O.oO.());
			this.oo_O0.o.().Controls.Add(this.o0O__0Oo._0.());
			this.oo_O0.o.().Controls.Add(this.O00o.__0.());
			this.oo_O0.o.().Controls.Add(this.o._o__0_O.());
			this.oo_O0.o.().Location = new Point(0, 104);
			this.oo_O0.o.().Margin = new Padding(3, 1, 3, 1);
			this.oo_O0.o.().Name = "Panel1";
			this.oo_O0.o.().Size = new Size(465, 71);
			this.oo_O0.o.().TabIndex = 3;
			this.O._o_0.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.O._o_0.().Controls.Add(this.O__O.0O__0_O.());
			this.O._o_0.().Controls.Add(this.O__O.0O__0_O.());
			this.O._o_0.().Controls.Add(this.OO_o.o_ooo0.());
			this.O._o_0.().Controls.Add(this.O0._o00o.());
			this.O._o_0.().Controls.Add(this.O._o_0.());
			this.O._o_0.().Controls.Add(this.o___O.oO.());
			this.O._o_0.().Location = new Point(12, 104);
			this.O._o_0.().Margin = new Padding(3, 1, 3, 1);
			this.O._o_0.().Name = "Panel2";
			this.O._o_0.().Size = new Size(465, 104);
			this.O._o_0.().TabIndex = 4;
			this.O._o_0.().Visible = false;
			this.O__O.0O__0_O.().Location = new Point(135, 76);
			this.O__O.0O__0_O.().Margin = new Padding(3, 1, 3, 1);
			this.O__O.0O__0_O.().Name = "txtLengths";
			this.O__O.0O__0_O.().Size = new Size(160, 23);
			this.O__O.0O__0_O.().TabIndex = 2;
			this.O__O.0O__0_O.().Tag = null;
			this.O__O.0O__0_O.().Value = "";
			this.O__O.0O__0_O.().AutoSize = true;
			this.O__O.0O__0_O.().Location = new Point(28, 78);
			this.O__O.0O__0_O.().Margin = new Padding(3, 1, 3, 1);
			this.O__O.0O__0_O.().Name = "rdoLens";
			this.O__O.0O__0_O.().Size = new Size(96, 19);
			this.O__O.0O__0_O.().TabIndex = 25;
			this.O__O.0O__0_O.().TabStop = true;
			this.O__O.0O__0_O.().Text = "长度分割:";
			this.O__O.0O__0_O.().UseVisualStyleBackColor = true;
			this.OO_o.o_ooo0.().AutoSize = true;
			this.OO_o.o_ooo0.().Checked = true;
			this.OO_o.o_ooo0.().Location = new Point(28, 40);
			this.OO_o.o_ooo0.().Margin = new Padding(3, 1, 3, 1);
			this.OO_o.o_ooo0.().Name = "raoSep";
			this.OO_o.o_ooo0.().Size = new Size(96, 19);
			this.OO_o.o_ooo0.().TabIndex = 0;
			this.OO_o.o_ooo0.().TabStop = true;
			this.OO_o.o_ooo0.().Text = "符号分割:";
			this.OO_o.o_ooo0.().UseVisualStyleBackColor = true;
			this.O0._o00o.().Font = new Font("微软雅黑", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.O0._o00o.().Location = new Point(135, 39);
			this.O0._o00o.().Margin = new Padding(3, 1, 3, 1);
			this.O0._o00o.().Name = "txtSeparator";
			this.O0._o00o.().Size = new Size(160, 25);
			this.O0._o00o.().TabIndex = 1;
			this.O0._o00o.().Tag = null;
			this.O0._o00o.().Value = "\\";
			this.O._o_0.().AutoSize = true;
			this.O._o_0.().Location = new Point(21, 5);
			this.O._o_0.().Name = "Label4";
			this.O._o_0.().Size = new Size(60, 15);
			this.O._o_0.().TabIndex = 22;
			this.O._o_0.().Text = "层级列:";
			this.o___O.oO.().AllowSpinLoop = false;
			this.o___O.oO.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.o___O.oO.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.o___O.oO.().Cursor = Cursors.Arrow;
			this.o___O.oO.().DropDownStyle = DropDownStyle.DropDownList;
			this.o___O.oO.().GapHeight = 0;
			this.o___O.oO.().ImagePadding = new Padding(0);
			this.o___O.oO.().ItemsDisplayMember = "";
			this.o___O.oO.().ItemsValueMember = "";
			this.o___O.oO.().Location = new Point(96, 0);
			this.o___O.oO.().Margin = new Padding(4, 4, 4, 4);
			this.o___O.oO.().Name = "cmbPathCol";
			this.o___O.oO.().Size = new Size(321, 23);
			this.o___O.oO.().TabIndex = 0;
			this.o___O.oO.().Tag = null;
			this.O00__O.oOo.().AutoSize = true;
			this.O00__O.oOo.().Location = new Point(215, 69);
			this.O00__O.oOo.().Name = "Label5";
			this.O00__O.oOo.().Size = new Size(22, 15);
			this.O00__O.oOo.().TabIndex = 29;
			this.O00__O.oOo.().Text = "级";
			this.oOo0o.oOO.().DataType = typeof(int);
			this.oOo0o.oOO.().Location = new Point(151, 66);
			this.oOo0o.oOO.().Margin = new Padding(4, 4, 4, 4);
			this.oOo0o.oOO.().Name = "txtLevel";
			this.oOo0o.oOO.().Size = new Size(57, 23);
			this.oOo0o.oOO.().TabIndex = 3;
			this.oOo0o.oOO.().Tag = null;
			this.oOo0o.oOO.().TextAlign = HorizontalAlignment.Center;
			this.oOo0o.oOO.().Value = 0;
			this.OO00_._.().AutoSize = true;
			this.OO00_._.().Location = new Point(33, 70);
			this.OO00_._.().Name = "Label6";
			this.OO00_._.().Size = new Size(90, 15);
			this.OO00_._.().TabIndex = 30;
			this.OO00_._.().Text = "默认展开到:";
			this.o.oo__oO.().AllowSpinLoop = false;
			this.o.oo__oO.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.o.oo__oO.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.o.oo__oO.().Cursor = Cursors.Arrow;
			this.o.oo__oO.().DropDownStyle = DropDownStyle.DropDownList;
			this.o.oo__oO.().GapHeight = 0;
			this.o.oo__oO.().ImagePadding = new Padding(0);
			this.o.oo__oO.().ItemsDisplayMember = "";
			this.o.oo__oO.().ItemsValueMember = "";
			this.o.oo__oO.().Location = new Point(108, 190);
			this.o.oo__oO.().Margin = new Padding(4, 4, 4, 4);
			this.o.oo__oO.().Name = "cmbTreeCol";
			this.o.oo__oO.().Size = new Size(321, 23);
			this.o.oo__oO.().TabIndex = 7;
			this.o.oo__oO.().Tag = null;
			this.O.0_0_OoO000.().AutoSize = true;
			this.O.0_0_OoO000.().Location = new Point(33, 194);
			this.O.0_0_OoO000.().Name = "lblTree";
			this.O.0_0_OoO000.().Size = new Size(60, 15);
			this.O.0_0_OoO000.().TabIndex = 21;
			this.O.0_0_OoO000.().Text = "树位置:";
			this.ooo__O.o_oO.().AutoSize = true;
			this.ooo__O.o_oO.().Location = new Point(351, 30);
			this.ooo__O.o_oO.().Margin = new Padding(3, 1, 3, 1);
			this.ooo__O.o_oO.().Name = "rdoGroup";
			this.ooo__O.o_oO.().Size = new Size(73, 19);
			this.ooo__O.o_oO.().TabIndex = 2;
			this.ooo__O.o_oO.().Text = "分组型";
			this.ooo__O.o_oO.().UseVisualStyleBackColor = true;
			this.o.oo__oO.().Font = new Font("微软雅黑", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.o.oo__oO.().Location = new Point(108, 112);
			this.o.oo__oO.().Margin = new Padding(4, 4, 4, 4);
			this.o.oo__oO.().Name = "cmbGroups";
			this.o.oo__oO.().Size = new Size(321, 35);
			this.o.oo__oO.().Styles.CheckList.Font = new Font("微软雅黑", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.o.oo__oO.().TabIndex = 32;
			this.o.oo__oO.().Visible = false;
			this.oo_O0.o.().AutoSize = true;
			this.oo_O0.o.().Location = new Point(33, 122);
			this.oo_O0.o.().Margin = new Padding(4, 0, 4, 0);
			this.oo_O0.o.().Name = "lblGroup";
			this.oo_O0.o.().Size = new Size(60, 15);
			this.oo_O0.o.().TabIndex = 33;
			this.oo_O0.o.().Text = "分组列:";
			this.oo_O0.o.().Visible = false;
			this.O0o__O.Ooo0oo.().AllowSpinLoop = false;
			this.O0o__O.Ooo0oo.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.O0o__O.Ooo0oo.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.O0o__O.Ooo0oo.().Cursor = Cursors.Arrow;
			this.O0o__O.Ooo0oo.().DropDownStyle = DropDownStyle.DropDownList;
			this.O0o__O.Ooo0oo.().GapHeight = 0;
			this.O0o__O.Ooo0oo.().ImagePadding = new Padding(0);
			this.O0o__O.Ooo0oo.().ItemsDisplayMember = "";
			this.O0o__O.Ooo0oo.().ItemsValueMember = "";
			this.O0o__O.Ooo0oo.().Location = new Point(108, 231);
			this.O0o__O.Ooo0oo.().Margin = new Padding(4, 4, 4, 4);
			this.O0o__O.Ooo0oo.().Name = "cmbSortCols";
			this.O0o__O.Ooo0oo.().Size = new Size(321, 23);
			this.O0o__O.Ooo0oo.().TabIndex = 34;
			this.O0o__O.Ooo0oo.().Tag = null;
			this.OO_o.o_ooo0.().AutoSize = true;
			this.OO_o.o_ooo0.().Location = new Point(33, 236);
			this.OO_o.o_ooo0.().Name = "lblSort";
			this.OO_o.o_ooo0.().Size = new Size(60, 15);
			this.OO_o.o_ooo0.().TabIndex = 35;
			this.OO_o.o_ooo0.().Text = "排序列:";
			this.OoOO._O00.().BorderStyle = BorderStyle.None;
			this.OoOO._O00.().Location = new Point(365, 62);
			this.OoOO._O00.().Margin = new Padding(4, 4, 4, 4);
			this.OoOO._O00.().Name = "chkSortDesc";
			this.OoOO._O00.().Size = new Size(73, 30);
			this.OoOO._O00.().TabIndex = 5;
			this.OoOO._O00.().Text = "降序";
			this.OoOO._O00.().UseVisualStyleBackColor = true;
			this.OoOO._O00.().Value = null;
			this.o00.Ooo.().AutoSize = true;
			this.o00.Ooo.().Location = new Point(33, 285);
			this.o00.Ooo.().Margin = new Padding(4, 0, 4, 0);
			this.o00.Ooo.().Name = "lblValueCols";
			this.o00.Ooo.().Size = new Size(60, 15);
			this.o00.Ooo.().TabIndex = 38;
			this.o00.Ooo.().Text = "统计列:";
			this.O00o.__0.().Font = new Font("微软雅黑", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.O00o.__0.().Location = new Point(108, 275);
			this.O00o.__0.().Margin = new Padding(4, 4, 4, 4);
			this.O00o.__0.().Name = "cmbValueCols";
			this.O00o.__0.().Size = new Size(321, 35);
			this.O00o.__0.().Styles.CheckList.Font = new Font("微软雅黑", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.O00o.__0.().TabIndex = 37;
			this.OoOO._O_0o.().BorderStyle = BorderStyle.None;
			this.OoOO._O_0o.().Location = new Point(282, 62);
			this.OoOO._O_0o.().Margin = new Padding(4);
			this.OoOO._O_0o.().Name = "chkStyle";
			this.OoOO._O_0o.().Size = new Size(73, 30);
			this.OoOO._O_0o.().TabIndex = 4;
			this.OoOO._O_0o.().Text = "样式";
			this.OoOO._O_0o.().UseVisualStyleBackColor = true;
			this.OoOO._O_0o.().Value = null;
			base.AutoScaleDimensions = new SizeF(8f, 15f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(471, 436);
			base.Controls.Add(this.OoOO._O_0o.());
			base.Controls.Add(this.o00.Ooo.());
			base.Controls.Add(this.O00o.__0.());
			base.Controls.Add(this.OoOO._O00.());
			base.Controls.Add(this.O0o__O.Ooo0oo.());
			base.Controls.Add(this.OO_o.o_ooo0.());
			base.Controls.Add(this.oo_O0.o.());
			base.Controls.Add(this.o.oo__oO.());
			base.Controls.Add(this.ooo__O.o_oO.());
			base.Controls.Add(this.o.oo__oO.());
			base.Controls.Add(this.O.0_0_OoO000.());
			base.Controls.Add(this.OO00_._.());
			base.Controls.Add(this.O00__O.oOo.());
			base.Controls.Add(this.oOo0o.oOO.());
			base.Controls.Add(this.o0Oo._00.());
			base.Controls.Add(this.O0._o00o.());
			base.Controls.Add(this.oOo0o.oOO.());
			base.Controls.Add(this.OoOO._O00.());
			base.Controls.Add(this.OoOO._O_0o.());
			base.Controls.Add(this.oo_O0.o.());
			base.Controls.Add(this.O._o_0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(4, 4, 4, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oO...0..";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "设置折叠模式";
			((ISupportInitialize)this.OoOO._O00.()).EndInit();
			((ISupportInitialize)this.OoOO._O_0o.()).EndInit();
			((ISupportInitialize)this.O00o.__0.()).EndInit();
			((ISupportInitialize)this.o0O__0Oo._0.()).EndInit();
			this.oo_O0.o.().ResumeLayout(false);
			this.oo_O0.o.().PerformLayout();
			this.O._o_0.().ResumeLayout(false);
			this.O._o_0.().PerformLayout();
			((ISupportInitialize)this.O__O.0O__0_O.()).EndInit();
			((ISupportInitialize)this.O0._o00o.()).EndInit();
			((ISupportInitialize)this.o___O.oO.()).EndInit();
			((ISupportInitialize)this.oOo0o.oOO.()).EndInit();
			((ISupportInitialize)this.o.oo__oO.()).EndInit();
			((ISupportInitialize)this.O0o__O.Ooo0oo.()).EndInit();
			((ISupportInitialize)this.OoOO._O00.()).EndInit();
			((ISupportInitialize)this.OoOO._O_0o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x000539B4 File Offset: 0x00051BB4
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_o_0____0_0.o.;
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x000539BC File Offset: 0x00051BBC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o_o_0____0_0.o. = A_0;
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x000539C5 File Offset: 0x00051BC5
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0__0o.0oo_0.;
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x000539D0 File Offset: 0x00051BD0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOO._O_0o.);
			C1Button c1Button = this.o_0__0o.0oo_0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_0__0o.0oo_0. = A_0;
			c1Button = this.o_0__0o.0oo_0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00053A13 File Offset: 0x00051C13
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0Oo_O0.__.;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00053A1B File Offset: 0x00051C1B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0Oo_O0.__. = A_0;
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x00053A24 File Offset: 0x00051C24
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO0.o_O0o00.;
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x00053A2C File Offset: 0x00051C2C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO0.o_O0o00. = A_0;
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x00053A35 File Offset: 0x00051C35
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o_o_0____0_0.o.;
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x00053A3D File Offset: 0x00051C3D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o_o_0____0_0.o. = A_0;
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x00053A46 File Offset: 0x00051C46
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o_0__0o.0oo_0.;
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00053A4E File Offset: 0x00051C4E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o_0__0o.0oo_0. = A_0;
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x00053A57 File Offset: 0x00051C57
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o__o.oo00o.;
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x00053A60 File Offset: 0x00051C60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.Oooo.0o0.);
			RadioButton radioButton = this.o__o.oo00o.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.o__o.oo00o. = A_0;
			radioButton = this.o__o.oo00o.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x00053AA3 File Offset: 0x00051CA3
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oo0_0OOoO.o0.;
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x00053AAC File Offset: 0x00051CAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.Oooo.0o0.);
			RadioButton radioButton = this.oo0_0OOoO.o0.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.oo0_0OOoO.o0. = A_0;
			radioButton = this.oo0_0OOoO.o0.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00053AEF File Offset: 0x00051CEF
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_O_._Oo00.;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00053AF7 File Offset: 0x00051CF7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_O_._Oo00. = A_0;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00053B00 File Offset: 0x00051D00
		[CompilerGenerated]
		internal virtual Panel <<EMPTY_NAME>>()
		{
			return this.o__o.oo00o.;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00053B08 File Offset: 0x00051D08
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Panel A_0)
		{
			this.o__o.oo00o. = A_0;
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00053B11 File Offset: 0x00051D11
		[CompilerGenerated]
		internal virtual Panel <<EMPTY_NAME>>()
		{
			return this.oo0_0OOoO.o0.;
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x00053B19 File Offset: 0x00051D19
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Panel A_0)
		{
			this.oo0_0OOoO.o0. = A_0;
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x00053B22 File Offset: 0x00051D22
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.ooOO.o__Oo0O_.;
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x00053B2A File Offset: 0x00051D2A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.ooOO.o__Oo0O_. = A_0;
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x00053B33 File Offset: 0x00051D33
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o___._0.;
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00053B3C File Offset: 0x00051D3C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.O__O.0O__0_O.);
			RadioButton radioButton = this.o___._0.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.o___._0. = A_0;
			radioButton = this.o___._0.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x00053B7F File Offset: 0x00051D7F
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO.0_OO0o__O.;
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x00053B88 File Offset: 0x00051D88
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.O__O.0O__0_O.);
			RadioButton radioButton = this.oO.0_OO0o__O.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.oO.0_OO0o__O. = A_0;
			radioButton = this.oO.0_OO0o__O.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00053BCB File Offset: 0x00051DCB
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O.o0o_O_O_.;
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x00053BD3 File Offset: 0x00051DD3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O.o0o_O_O_. = A_0;
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x00053BDC File Offset: 0x00051DDC
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.o_oo0O0.;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00053BE4 File Offset: 0x00051DE4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.o_oo0O0. = A_0;
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x00053BED File Offset: 0x00051DED
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_o0.oo.;
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x00053BF5 File Offset: 0x00051DF5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O_o0.oo. = A_0;
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x00053BFE File Offset: 0x00051DFE
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO0Ooo.0O.;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00053C06 File Offset: 0x00051E06
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO0Ooo.0O. = A_0;
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00053C0F File Offset: 0x00051E0F
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_o_.0Oooo_.;
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00053C17 File Offset: 0x00051E17
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_o_.0Oooo_. = A_0;
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00053C20 File Offset: 0x00051E20
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o00oO00.o0o.;
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00053C28 File Offset: 0x00051E28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o00oO00.o0o. = A_0;
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00053C31 File Offset: 0x00051E31
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O.o_oo0O0.;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00053C39 File Offset: 0x00051E39
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O.o_oo0O0. = A_0;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00053C42 File Offset: 0x00051E42
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0.OoooO_OO.;
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00053C4A File Offset: 0x00051E4A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0.OoooO_OO. = A_0;
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00053C53 File Offset: 0x00051E53
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.ooooO._.;
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00053C5B File Offset: 0x00051E5B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.ooooO._. = A_0;
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x00053C64 File Offset: 0x00051E64
		[CompilerGenerated]
		internal virtual C1MultiSelect <<EMPTY_NAME>>()
		{
			return this.o_o_0____0_0.o.;
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x00053C6C File Offset: 0x00051E6C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1MultiSelect A_0)
		{
			this.o_o_0____0_0.o. = A_0;
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00053C75 File Offset: 0x00051E75
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_0.o0.;
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00053C7D File Offset: 0x00051E7D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_0.o0. = A_0;
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00053C86 File Offset: 0x00051E86
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OO0Ooo.0O.;
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00053C8E File Offset: 0x00051E8E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.OO0Ooo.0O. = A_0;
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00053C97 File Offset: 0x00051E97
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo.OO_.;
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00053C9F File Offset: 0x00051E9F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo.OO_. = A_0;
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00053CA8 File Offset: 0x00051EA8
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o_o_0____0_0.o.;
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00053CB0 File Offset: 0x00051EB0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o_o_0____0_0.o. = A_0;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00053CB9 File Offset: 0x00051EB9
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0__0O.O_0o.;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00053CC1 File Offset: 0x00051EC1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0__0O.O_0o. = A_0;
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00053CCA File Offset: 0x00051ECA
		[CompilerGenerated]
		internal virtual C1MultiSelect <<EMPTY_NAME>>()
		{
			return this.OO0.o_O0o00.;
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00053CD2 File Offset: 0x00051ED2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1MultiSelect A_0)
		{
			this.OO0.o_O0o00. = A_0;
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00053CDB File Offset: 0x00051EDB
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o_0__0o.0oo_0.;
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00053CE3 File Offset: 0x00051EE3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o_0__0o.0oo_0. = A_0;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x00053CEC File Offset: 0x00051EEC
		public O_\u3000(Table A_0)
		{
			base.Load += this.OoOO._O00.;
			base.FormClosed += this.OoOO._O_0o.;
			this.ooOO.o__Oo0O_. = new Dictionary<string, string>();
			this.ooOO.o__Oo0O_. = OO_00oOO.MainTable;
			this.O0._o00o.();
			this.ooOO.o__Oo0O_. = A_0;
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00053D48 File Offset: 0x00051F48
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo_O0.o.().Visible = this.oOo0o.oOO.().Checked;
			this.O._o_0.().Visible = this.O0._o00o.().Checked;
			this.O.0_0_OoO000.().Visible = !this.ooo__O.o_oO.().Checked;
			this.o.oo__oO.().Visible = !this.ooo__O.o_oO.().Checked;
			this.oo_O0.o.().Visible = this.ooo__O.o_oO.().Checked;
			this.o.oo__oO.().Visible = this.ooo__O.o_oO.().Checked;
			this.OoOO._O_0o.().Visible = !this.ooo__O.o_oO.().Checked;
			if (this.ooo__O.o_oO.().Checked)
			{
				this.o00.Ooo.().Top = 140;
				this.O00o.__0.().Top = 132;
				this.OO_o.o_ooo0.().Top = 178;
				this.O0o__O.Ooo0oo.().Top = 174;
				return;
			}
			if (this.oOo0o.oOO.().Checked)
			{
				this.O.0_0_OoO000.().Top = 155;
				this.o.oo__oO.().Top = 152;
				this.OO_o.o_ooo0.().Top = 189;
				this.O0o__O.Ooo0oo.().Top = 185;
				this.o00.Ooo.().Top = 226;
				this.O00o.__0.().Top = 218;
				return;
			}
			if (this.O0._o00o.().Checked)
			{
				this.O.0_0_OoO000.().Top = 179;
				this.o.oo__oO.().Top = 176;
				this.OO_o.o_ooo0.().Top = 213;
				this.O0o__O.Ooo0oo.().Top = 209;
				this.o00.Ooo.().Top = 250;
				this.O00o.__0.().Top = 242;
			}
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00053F21 File Offset: 0x00052121
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0._o00o.().Enabled = this.OO_o.o_ooo0.().Checked;
			this.O__O.0O__0_O.().Enabled = !this.OO_o.o_ooo0.().Checked;
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00053F54 File Offset: 0x00052154
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooOO.o__Oo0O_. = OO_00oOO.MainTable;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oOo0o.oOO.().Value = this.ooOO.o__Oo0O_..o_O_00_OO_.0O.;
			this.O__O.0O__0_O.().Value = this.ooOO.o__Oo0O_..OO0_0o.0_OO.;
			this.O0._o00o.().Value = this.ooOO.o__Oo0O_..Ooo.0o.;
			this.OoOO._O00.().Checked = this.ooOO.o__Oo0O_..O.O__O.;
			this.OoOO._O_0o.().Checked = this.ooOO.o__Oo0O_..oo.00_oo00_o.;
			this.o.oo__oO.().Items.Add("");
			this.O0o__O.Ooo0oo.().Items.Add("");
			try
			{
				foreach (DataCol dataCol in this.ooOO.o__Oo0O_..DataTable.DataCols)
				{
					string left = "";
					if (Operators.CompareString(dataCol.Caption, "", true) > 0 && !this.ooOO.o__Oo0O_..ContainsKey(dataCol.Caption))
					{
						left = dataCol.Caption;
						this.ooOO.o__Oo0O_..Add(dataCol.Caption, dataCol.Name);
					}
					C1ComboBox[] array = new C1ComboBox[]
					{
						this.o0O__0Oo._0.(),
						this.O00o.__0.(),
						this.o___O.oO.(),
						this.o.oo__oO.(),
						this.O0o__O.Ooo0oo.()
					};
					string[] array2 = new string[]
					{
						this.ooOO.o__Oo0O_..o0_00O.00oo.,
						this.ooOO.o__Oo0O_..O__oOO_.0o_.,
						this.ooOO.o__Oo0O_..o0o.00_00.,
						this.ooOO.o__Oo0O_..OO_oo__._O0_.,
						this.ooOO.o__Oo0O_..Oo_._O_0OOoO.
					};
					int num = array.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						if ((array[i] != this.ooOO.o__Oo0O_..o0o.00_00. || dataCol.DataType == typeof(string)) && (array[i] == this.O0o__O.Ooo0oo.() || array[i] == this.o.oo__oO.() || O__OO0__O.oO_OO0.OOoOO.(dataCol.BaseColumn.DataType)))
						{
							C1ComboBox c1ComboBox = array[i];
							if (Operators.CompareString(left, "", true) > 0)
							{
								c1ComboBox.Items.Add(dataCol.Caption);
							}
							else
							{
								c1ComboBox.Items.Add(dataCol.Name);
							}
							if (Operators.CompareString(array2[i], dataCol.Name, true) == 0)
							{
								c1ComboBox.SelectedIndex = c1ComboBox.Items.Count - 1;
							}
						}
					}
					if (dataCol.IsString || dataCol.IsNumeric)
					{
						C1CheckListItem c1CheckListItem = new C1CheckListItem();
						if (Operators.CompareString(left, "", true) > 0)
						{
							c1CheckListItem.Value = dataCol.Caption;
						}
						else
						{
							c1CheckListItem.Value = dataCol.Name;
						}
						if (O__OO0__O.oO_OO0.OOoOO.(dataCol.DataType))
						{
							this.o.oo__oO.().Items.Add(c1CheckListItem);
						}
						if (dataCol.IsNumeric)
						{
							C1CheckListItem item = new C1CheckListItem(RuntimeHelpers.GetObjectValue(c1CheckListItem.Value));
							this.O00o.__0.().Items.Add(item);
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
			if (Operators.CompareString(this.ooOO.o__Oo0O_..o0o.00_00., "", true) > 0)
			{
				this.O0._o00o.().Checked = true;
				if (Operators.CompareString(this.ooOO.o__Oo0O_..Ooo.0o., "", true) == 0 && Operators.CompareString(this.ooOO.o__Oo0O_..OO0_0o.0_OO., "", true) > 0)
				{
					this.O__O.0O__0_O.().Checked = true;
				}
			}
			if (Operators.CompareString(this.ooOO.o__Oo0O_..oO_OO0.o., "", true) > 0)
			{
				this.ooo__O.o_oO.().Checked = true;
				List<string> list = new List<string>();
				list.AddRange(this.ooOO.o__Oo0O_..oO_OO0.o..Split(new char[]
				{
					','
				}));
				try
				{
					foreach (C1CheckListItem c1CheckListItem2 in this.o.oo__oO.().Items)
					{
						if (list.Contains(this.O0._o00o.(c1CheckListItem2.Value.ToString())))
						{
							c1CheckListItem2.Selected = true;
						}
					}
				}
				finally
				{
					IEnumerator<C1CheckListItem> enumerator2;
					if (enumerator2 != null)
					{
						enumerator2.Dispose();
					}
				}
			}
			if (Operators.CompareString(this.ooOO.o__Oo0O_..Oo_.0_oO_Oo_00., "", true) > 0)
			{
				List<string> list2 = new List<string>();
				list2.AddRange(this.ooOO.o__Oo0O_..Oo_.0_oO_Oo_00..Split(new char[]
				{
					','
				}));
				try
				{
					foreach (C1CheckListItem c1CheckListItem3 in this.O00o.__0.().Items)
					{
						if (list2.Contains(this.O0._o00o.(c1CheckListItem3.Value.ToString())))
						{
							c1CheckListItem3.Selected = true;
						}
					}
				}
				finally
				{
					IEnumerator<C1CheckListItem> enumerator3;
					if (enumerator3 != null)
					{
						enumerator3.Dispose();
					}
				}
			}
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00054480 File Offset: 0x00052680
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00054494 File Offset: 0x00052694
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num = -1;
			string text = "";
			string oo_._O_0OOoO. = "";
			if (this.o.oo__oO.().SelectedIndex > 0)
			{
				text = this.O0._o00o.(this.o.oo__oO.().SelectedItem.ToString());
			}
			if (this.O0o__O.Ooo0oo.().SelectedIndex > 0)
			{
				oo_._O_0OOoO. = this.O0._o00o.(this.O0o__O.Ooo0oo.().SelectedItem.ToString());
			}
			if (this.oOo0o.oOO.().Value != null)
			{
				num = Conversions.ToInteger(this.oOo0o.oOO.().Value);
			}
			this.ooOO.o__Oo0O_..o0_00O.00oo. = null;
			this.ooOO.o__Oo0O_..O__oOO_.0o_. = null;
			this.ooOO.o__Oo0O_..o0o.00_00. = null;
			this.ooOO.o__Oo0O_..OO_oo__._O0_. = text;
			this.ooOO.o__Oo0O_..Oo_._O_0OOoO. = oo_._O_0OOoO.;
			this.ooOO.o__Oo0O_..Ooo.0o. = null;
			this.ooOO.o__Oo0O_..OO0_0o.0_OO. = null;
			this.ooOO.o__Oo0O_..o_O_00_OO_.0O. = num;
			this.ooOO.o__Oo0O_..oO_OO0.o. = null;
			this.ooOO.o__Oo0O_..Oo_.0_oO_Oo_00. = null;
			this.ooOO.o__Oo0O_..O.O__O. = this.OoOO._O00.().Checked;
			this.ooOO.o__Oo0O_..oo.00_oo00_o. = this.OoOO._O_0o.().Checked;
			List<string> list = new List<string>();
			try
			{
				foreach (C1CheckListItem c1CheckListItem in this.O00o.__0.().SelectedItems)
				{
					list.Add(this.O0._o00o.(c1CheckListItem.Value.ToString()));
				}
			}
			finally
			{
				IEnumerator<C1CheckListItem> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			string text2 = string.Join(",", list);
			if (this.oOo0o.oOO.().Checked)
			{
				if (this.o0O__0Oo._0.().SelectedIndex > -1 && this.O00o.__0.().SelectedIndex > -1)
				{
					string text3 = this.O0._o00o.(this.o0O__0Oo._0.().SelectedItem.ToString());
					string text4 = this.O0._o00o.(this.O00o.__0.().SelectedItem.ToString());
					this.ooOO.o__Oo0O_..o0_00O.00oo. = text3;
					this.ooOO.o__Oo0O_..O__oOO_.0o_. = text4;
					this.ooOO.o__Oo0O_..Oo_.0_oO_Oo_00. = text2;
					this.ooOO.o__Oo0O_..o_0_OO0o.OO.(text3, text4, text, text2, num);
					this.ooOO.o__Oo0O_..o._O0_.(num);
					base.DialogResult = DialogResult.OK;
					return;
				}
			}
			else if (this.O0._o00o.().Checked && this.o___O.oO.().SelectedIndex > -1)
			{
				string text5 = this.O0._o00o.(this.o___O.oO.().SelectedItem.ToString());
				this.ooOO.o__Oo0O_..o0o.00_00. = text5;
				if (this.OO_o.o_ooo0.().Checked)
				{
					if (Operators.CompareString(this.O0._o00o.().Text, "", true) > 0)
					{
						char c = this.O0._o00o.().Text[0];
						this.ooOO.o__Oo0O_..Ooo.0o. = Conversions.ToString(c);
						this.ooOO.o__Oo0O_..Oo_.0_oO_Oo_00. = text2;
						this.ooOO.o__Oo0O_..oo00O.o.(text5, text, c, text2, num);
						this.ooOO.o__Oo0O_..o._O0_.(num);
						base.DialogResult = DialogResult.OK;
						return;
					}
				}
				else if (this.O0._o00o.().Checked && Operators.CompareString(this.O__O.0O__0_O.().Text, "", true) > 0)
				{
					string[] array = Regex.Split(this.O__O.0O__0_O.().Text, "[^\\d]+");
					int[] array2 = new int[array.Length - 1 + 1];
					if (array.Length > 0)
					{
						int num2 = array.Length - 1;
						for (int i = 0; i <= num2; i++)
						{
							int num3;
							if (!int.TryParse(array[i], out num3))
							{
								return;
							}
							array2[i] = num3;
						}
					}
					if (array2.Length > 0 && array2.Length == array.Length)
					{
						this.ooOO.o__Oo0O_..OO0_0o.0_OO. = string.Join<int>(",", array2);
						this.ooOO.o__Oo0O_..Oo_.0_oO_Oo_00. = text2;
						this.ooOO.o__Oo0O_..o_0_OO0o.OO.(text5, text, array2, text2, num);
						this.ooOO.o__Oo0O_..o._O0_.(num);
						base.DialogResult = DialogResult.OK;
						return;
					}
				}
			}
			else if (this.ooo__O.o_oO.().Checked & this.o.oo__oO.().SelectedItems.Count > 0)
			{
				List<string> list2 = new List<string>();
				try
				{
					foreach (C1CheckListItem c1CheckListItem2 in this.o.oo__oO.().SelectedItems)
					{
						list2.Add(c1CheckListItem2.Value.ToString());
					}
				}
				finally
				{
					IEnumerator<C1CheckListItem> enumerator2;
					if (enumerator2 != null)
					{
						enumerator2.Dispose();
					}
				}
				base.DialogResult = DialogResult.OK;
				Application.DoEvents();
				this.ooOO.o__Oo0O_..o_0_OO0o.OO.(list2.ToArray(), text2, this.ooOO.o__Oo0O_..Oo_._O_0OOoO., this.ooOO.o__Oo0O_..O.O__O., num);
				this.ooOO.o__Oo0O_..oO_OO0.o. = string.Join(",", list2);
				this.ooOO.o__Oo0O_..Oo_.0_oO_Oo_00. = text2;
				this.ooOO.o__Oo0O_..NeedSaveSetting = true;
				this.ooOO.o__Oo0O_..O.O0_00o.(true);
			}
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x00054980 File Offset: 0x00052B80
		private string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (this.ooOO.o__Oo0O_..ContainsKey(A_0))
			{
				result = this.ooOO.o__Oo0O_.[A_0];
			}
			else
			{
				result = A_0;
			}
			return result;
		}

		// Token: 0x04000451 RID: 1105
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000452 RID: 1106
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000453 RID: 1107
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000454 RID: 1108
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000455 RID: 1109
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000456 RID: 1110
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000457 RID: 1111
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000458 RID: 1112
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000459 RID: 1113
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400045A RID: 1114
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400045B RID: 1115
		[CompilerGenerated]
		private Panel <<EMPTY_NAME>>;

		// Token: 0x0400045C RID: 1116
		[CompilerGenerated]
		private Panel <<EMPTY_NAME>>;

		// Token: 0x0400045D RID: 1117
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400045E RID: 1118
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400045F RID: 1119
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000460 RID: 1120
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000461 RID: 1121
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000462 RID: 1122
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000463 RID: 1123
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000464 RID: 1124
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000465 RID: 1125
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000466 RID: 1126
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000467 RID: 1127
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000468 RID: 1128
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000469 RID: 1129
		[CompilerGenerated]
		private C1MultiSelect <<EMPTY_NAME>>;

		// Token: 0x0400046A RID: 1130
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400046B RID: 1131
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400046C RID: 1132
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400046D RID: 1133
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400046E RID: 1134
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400046F RID: 1135
		[CompilerGenerated]
		private C1MultiSelect <<EMPTY_NAME>>;

		// Token: 0x04000470 RID: 1136
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000471 RID: 1137
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04000472 RID: 1138
		private Table <<EMPTY_NAME>>;
	}
}
