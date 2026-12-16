using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000DD RID: 221
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class ev : Form
	{
		// Token: 0x06000AA7 RID: 2727 RVA: 0x0005854B File Offset: 0x0005674B
		public ev()
		{
			base.Load += this.O.OO_OOOO.;
			base.FormClosed += this.O.OOo_O_.;
			this.oO00.oO00. = OO_00oOO.MainTable;
			this.Oo0.oO00O0o.();
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00058588 File Offset: 0x00056788
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oO00.oO00. != null)
				{
					this.oO00.oO00..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x000585C8 File Offset: 0x000567C8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO00.oO00. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ev));
			this.o0.0O_0O00Oo_O.(new C1CheckBox());
			this.Oo0.oO00O0o.(new C1Button());
			this.oOo.O0_0O0_oO.(new C1Button());
			this.O0O_.OO___oo.(new C1CheckBox());
			this.O__.0O0_0o_.(new C1CheckBox());
			this.OoO_._.(new C1TextBox());
			this.OOO00o0_oOO.0.(new Label());
			this.oOoo0.0.(new ContextMenuStrip(this.oO00.oO00.));
			this.O_OO0.OOo0.(new ToolStripMenuItem());
			this.o0.0O_0O00Oo_O.(new ToolStripMenuItem());
			this.Oo.O_0o00oOoO.(new ToolStripMenuItem());
			this.o000O0o_.Oo_o.(new ToolStripMenuItem());
			this.o_O.0_oOo.(new Label());
			this.o_0.o_0__00.(new C1TextBox());
			this.oOoo0.0.(new C1CheckBox());
			this.OoO_._.(new C1FlexGrid());
			this.oOoOo_OO_0.o_.(new C1TextBox());
			this.o000O0o_.Oo_o.(new RadioButton());
			this.O_OO0.OOo0.(new RadioButton());
			this.o.oO_Oo.(new C1TextBox());
			this.oOoo0.0.(new C1ComboBox());
			this.O_OO0.OOo0.(new Label());
			this.O0__0O.0.(new C1ComboBox());
			this.o000O0o_.Oo_o.(new Label());
			this.o00_O.__.(new C1TextBox());
			this.Oo.O_0o00oOoO.(new Label());
			this.O0__0O.0.(new C1CheckBox());
			this.Oo0.oO00O0o.(new C1DockingTab());
			this.oOo.O0_0O0_oO.(new C1DockingTabPage());
			this.Oo0.oO00O0o.(new C1DockingTabPage());
			this.O0__0O.0.(new C1FlexGrid());
			((ISupportInitialize)this.oo.0O_o0oO.()).BeginInit();
			((ISupportInitialize)this.O.OOo_O_.()).BeginInit();
			((ISupportInitialize)this.Oo_oOoO.0o.()).BeginInit();
			((ISupportInitialize)this.O0Oo0.oOO_.()).BeginInit();
			((ISupportInitialize)this.O.o0o_ooO.()).BeginInit();
			((ISupportInitialize)this.OO.00o_.()).BeginInit();
			this.oo.0O_o0oO.().SuspendLayout();
			((ISupportInitialize)this.oo_0.0_o00___.()).BeginInit();
			((ISupportInitialize)this.O__O.0oO__.()).BeginInit();
			((ISupportInitialize)this.OO.00o_.()).BeginInit();
			((ISupportInitialize)this.o00o0o_o.00.()).BeginInit();
			((ISupportInitialize)this.Oooo0Oo_O.o_O.()).BeginInit();
			((ISupportInitialize)this.O.o0o_ooO.()).BeginInit();
			((ISupportInitialize)this.oo.0O_o0oO.()).BeginInit();
			((ISupportInitialize)this.oO_o0._.()).BeginInit();
			((ISupportInitialize)this.O.0o00oooo.()).BeginInit();
			((ISupportInitialize)this.O.OOo_O_.()).BeginInit();
			this.O.OOo_O_.().SuspendLayout();
			this.Oo_oOoO.0o.().SuspendLayout();
			this.oo.0O_o0oO.().SuspendLayout();
			((ISupportInitialize)this.O0oooO.oO00O.()).BeginInit();
			base.SuspendLayout();
			this.oo.0O_o0oO.().AutoSize = true;
			this.oo.0O_o0oO.().BorderStyle = BorderStyle.None;
			this.oo.0O_o0oO.().Checked = true;
			this.oo.0O_o0oO.().CheckState = CheckState.Checked;
			this.oo.0O_o0oO.().Location = new Point(17, 15);
			this.oo.0O_o0oO.().Margin = new Padding(3, 1, 3, 1);
			this.oo.0O_o0oO.().Name = "chkShowTree";
			this.oo.0O_o0oO.().Size = new Size(84, 16);
			this.oo.0O_o0oO.().TabIndex = 8;
			this.oo.0O_o0oO.().Text = "显示折叠树";
			this.oo.0O_o0oO.().UseVisualStyleBackColor = true;
			this.oo.0O_o0oO.().Value = true;
			this.O.OOo_O_.().DialogResult = DialogResult.Cancel;
			this.O.OOo_O_.().Location = new Point(328, 464);
			this.O.OOo_O_.().Margin = new Padding(3, 1, 3, 1);
			this.O.OOo_O_.().Name = "btnCancel";
			this.O.OOo_O_.().Size = new Size(75, 23);
			this.O.OOo_O_.().TabIndex = 13;
			this.O.OOo_O_.().Text = "取消";
			this.O.OOo_O_.().UseVisualStyleBackColor = true;
			this.Oo_oOoO.0o.().Location = new Point(232, 464);
			this.Oo_oOoO.0o.().Margin = new Padding(3, 1, 3, 1);
			this.Oo_oOoO.0o.().Name = "Button1";
			this.Oo_oOoO.0o.().Size = new Size(75, 23);
			this.Oo_oOoO.0o.().TabIndex = 12;
			this.Oo_oOoO.0o.().Text = "统计";
			this.Oo_oOoO.0o.().UseVisualStyleBackColor = true;
			this.O0Oo0.oOO_.().AutoSize = true;
			this.O0Oo0.oOO_.().BorderStyle = BorderStyle.None;
			this.O0Oo0.oOO_.().Location = new Point(212, 15);
			this.O0Oo0.oOO_.().Margin = new Padding(3, 1, 3, 1);
			this.O0Oo0.oOO_.().Name = "chkOnlyGroups";
			this.O0Oo0.oOO_.().Size = new Size(96, 16);
			this.O0Oo0.oOO_.().TabIndex = 6;
			this.O0Oo0.oOO_.().Text = "仅保留分组行";
			this.O0Oo0.oOO_.().UseVisualStyleBackColor = true;
			this.O0Oo0.oOO_.().Value = false;
			this.O.o0o_ooO.().AutoSize = true;
			this.O.o0o_ooO.().BorderStyle = BorderStyle.None;
			this.O.o0o_ooO.().Location = new Point(212, 41);
			this.O.o0o_ooO.().Margin = new Padding(3, 1, 3, 1);
			this.O.o0o_ooO.().Name = "chkPreserveTolevel";
			this.O.o0o_ooO.().Size = new Size(60, 16);
			this.O.o0o_ooO.().TabIndex = 39;
			this.O.o0o_ooO.().Text = "保留前";
			this.O.o0o_ooO.().UseVisualStyleBackColor = true;
			this.O.o0o_ooO.().Value = false;
			this.OO.00o_.().DataType = typeof(int);
			this.OO.00o_.().Enabled = false;
			this.OO.00o_.().Location = new Point(276, 40);
			this.OO.00o_.().Margin = new Padding(3, 1, 3, 1);
			this.OO.00o_.().Name = "txtPreserveTolevel";
			this.OO.00o_.().Size = new Size(29, 19);
			this.OO.00o_.().TabIndex = 7;
			this.OO.00o_.().Tag = null;
			this.OO.00o_.().TextAlign = HorizontalAlignment.Center;
			this.OO.00o_.().Value = 0;
			this.o_Oo_.00oo_000.().AutoSize = true;
			this.o_Oo_.00oo_000.().Location = new Point(312, 43);
			this.o_Oo_.00oo_000.().Name = "Label1";
			this.o_Oo_.00oo_000.().Size = new Size(41, 12);
			this.o_Oo_.00oo_000.().TabIndex = 41;
			this.o_Oo_.00oo_000.().Text = "级的行";
			this.oo.0O_o0oO.().Items.AddRange(new ToolStripItem[]
			{
				this.ooO_.00_OoOo.(),
				this.O0Oo0.oOO_.(),
				this.O0oooO.oO00O.(),
				this.o_Oo_.00oo_000.()
			});
			this.oo.0O_o0oO.().Name = "ContextMenuStrip1";
			this.oo.0O_o0oO.().Size = new Size(101, 92);
			this.ooO_.00_OoOo.().Name = "InsertMenuItem";
			this.ooO_.00_OoOo.().Size = new Size(100, 22);
			this.ooO_.00_OoOo.().Text = "插入";
			this.O0Oo0.oOO_.().Name = "DeleteMenuItem";
			this.O0Oo0.oOO_.().Size = new Size(100, 22);
			this.O0Oo0.oOO_.().Text = "删除";
			this.O0oooO.oO00O.().Name = "MoveUpMenuItem";
			this.O0oooO.oO00O.().Size = new Size(100, 22);
			this.O0oooO.oO00O.().Text = "上移";
			this.o_Oo_.00oo_000.().Name = "MoveDownMenuItem";
			this.o_Oo_.00oo_000.().Size = new Size(100, 22);
			this.o_Oo_.00oo_000.().Text = "下移";
			this.O0oooO.oO00O.().AutoSize = true;
			this.O0oooO.oO00O.().Location = new Point(134, 43);
			this.O0oooO.oO00O.().Margin = new Padding(2, 0, 2, 0);
			this.O0oooO.oO00O.().Name = "Label5";
			this.O0oooO.oO00O.().Size = new Size(17, 12);
			this.O0oooO.oO00O.().TabIndex = 45;
			this.O0oooO.oO00O.().Text = "级";
			this.oo_0.0_o00___.().DataType = typeof(int);
			this.oo_0.0_o00___.().Location = new Point(101, 40);
			this.oo_0.0_o00___.().Name = "txtExpandLevel";
			this.oo_0.0_o00___.().Size = new Size(29, 19);
			this.oo_0.0_o00___.().TabIndex = 10;
			this.oo_0.0_o00___.().Tag = null;
			this.oo_0.0_o00___.().Value = 0;
			this.O__O.0oO__.().AutoSize = true;
			this.O__O.0oO__.().BorderStyle = BorderStyle.None;
			this.O__O.0oO__.().Checked = true;
			this.O__O.0oO__.().CheckState = CheckState.Checked;
			this.O__O.0oO__.().Location = new Point(17, 41);
			this.O__O.0oO__.().Margin = new Padding(2, 1, 2, 1);
			this.O__O.0oO__.().Name = "chkAutoExpand";
			this.O__O.0oO__.().Size = new Size(84, 16);
			this.O__O.0oO__.().TabIndex = 9;
			this.O__O.0oO__.().Text = "默认展开到";
			this.O__O.0oO__.().UseVisualStyleBackColor = true;
			this.O__O.0oO__.().Value = true;
			this.OO.00o_.().AllowDelete = true;
			this.OO.00o_.().AllowDragging = AllowDraggingEnum.None;
			this.OO.00o_.().AllowMergingFixed = AllowMergingEnum.None;
			this.OO.00o_.().AllowSorting = AllowSortingEnum.None;
			this.OO.00o_.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.OO.00o_.().ColumnInfo = componentResourceManager.GetString("TotalGrid.ColumnInfo");
			this.OO.00o_.().ExtendLastCol = true;
			this.OO.00o_.().HighLight = HighLightEnum.WithFocus;
			this.OO.00o_.().Location = new Point(21, 88);
			this.OO.00o_.().Margin = new Padding(3, 2, 3, 2);
			this.OO.00o_.().Name = "TotalGrid";
			this.OO.00o_.().Rows.Count = 1;
			this.OO.00o_.().Rows.DefaultSize = 19;
			this.OO.00o_.().SelectionMode = SelectionModeEnum.Row;
			this.OO.00o_.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.OO.00o_.().Size = new Size(594, 199);
			this.OO.00o_.().TabIndex = 5;
			this.o00o0o_o.00.().Enabled = false;
			this.o00o0o_o.00.().Location = new Point(295, 54);
			this.o00o0o_o.00.().Margin = new Padding(2, 1, 2, 1);
			this.o00o0o_o.00.().Name = "txtLengths";
			this.o00o0o_o.00.().Size = new Size(180, 19);
			this.o00o0o_o.00.().TabIndex = 4;
			this.o00o0o_o.00.().Tag = null;
			this.o00o0o_o.00.().Value = "";
			this.OO.00o_.().AutoSize = true;
			this.OO.00o_.().Location = new Point(216, 55);
			this.OO.00o_.().Margin = new Padding(2, 1, 2, 1);
			this.OO.00o_.().Name = "rdoLens";
			this.OO.00o_.().Size = new Size(77, 16);
			this.OO.00o_.().TabIndex = 55;
			this.OO.00o_.().TabStop = true;
			this.OO.00o_.().Text = "长度分割:";
			this.OO.00o_.().UseVisualStyleBackColor = true;
			this.O0oooO.oO00O.().AutoSize = true;
			this.O0oooO.oO00O.().Checked = true;
			this.O0oooO.oO00O.().Location = new Point(21, 55);
			this.O0oooO.oO00O.().Margin = new Padding(2, 1, 2, 1);
			this.O0oooO.oO00O.().Name = "raoSep";
			this.O0oooO.oO00O.().Size = new Size(77, 16);
			this.O0oooO.oO00O.().TabIndex = 54;
			this.O0oooO.oO00O.().TabStop = true;
			this.O0oooO.oO00O.().Text = "符号分割:";
			this.O0oooO.oO00O.().UseVisualStyleBackColor = true;
			this.Oooo0Oo_O.o_O.().Location = new Point(100, 54);
			this.Oooo0Oo_O.o_O.().Margin = new Padding(2, 1, 2, 1);
			this.Oooo0Oo_O.o_O.().Name = "txtSeparator";
			this.Oooo0Oo_O.o_O.().Size = new Size(96, 19);
			this.Oooo0Oo_O.o_O.().TabIndex = 3;
			this.Oooo0Oo_O.o_O.().Tag = null;
			this.Oooo0Oo_O.o_O.().Value = "\\";
			this.O.o0o_ooO.().AllowSpinLoop = false;
			this.O.o0o_ooO.().Cursor = Cursors.Arrow;
			this.O.o0o_ooO.().DropDownStyle = DropDownStyle.DropDownList;
			this.O.o0o_ooO.().GapHeight = 0;
			this.O.o0o_ooO.().ImagePadding = new Padding(0);
			this.O.o0o_ooO.().ItemsDisplayMember = "";
			this.O.o0o_ooO.().ItemsValueMember = "";
			this.O.o0o_ooO.().Location = new Point(270, 19);
			this.O.o0o_ooO.().Margin = new Padding(3, 1, 3, 1);
			this.O.o0o_ooO.().Name = "cmbPathCol";
			this.O.o0o_ooO.().Size = new Size(130, 19);
			this.O.o0o_ooO.().TabIndex = 1;
			this.O.o0o_ooO.().Tag = "1";
			this.Oo.____Oo.().AutoSize = true;
			this.Oo.____Oo.().Location = new Point(214, 22);
			this.Oo.____Oo.().Name = "Label3";
			this.Oo.____Oo.().Size = new Size(47, 12);
			this.Oo.____Oo.().TabIndex = 60;
			this.Oo.____Oo.().Text = "层级列:";
			this.oo.0O_o0oO.().AllowSpinLoop = false;
			this.oo.0O_o0oO.().Cursor = Cursors.Arrow;
			this.oo.0O_o0oO.().DropDownStyle = DropDownStyle.DropDownList;
			this.oo.0O_o0oO.().GapHeight = 0;
			this.oo.0O_o0oO.().ImagePadding = new Padding(0);
			this.oo.0O_o0oO.().ItemsDisplayMember = "";
			this.oo.0O_o0oO.().ItemsValueMember = "";
			this.oo.0O_o0oO.().Location = new Point(475, 19);
			this.oo.0O_o0oO.().Margin = new Padding(3, 1, 3, 1);
			this.oo.0O_o0oO.().Name = "cmbKeyCol";
			this.oo.0O_o0oO.().Size = new Size(140, 19);
			this.oo.0O_o0oO.().TabIndex = 2;
			this.oo.0O_o0oO.().Tag = null;
			this.oo0_O_.__o.().AutoSize = true;
			this.oo0_O_.__o.().Location = new Point(419, 22);
			this.oo0_O_.__o.().Name = "Label2";
			this.oo0_O_.__o.().Size = new Size(47, 12);
			this.oo0_O_.__o.().TabIndex = 58;
			this.oo0_O_.__o.().Text = "名称列:";
			this.oO_o0._.().Location = new Point(63, 19);
			this.oO_o0._.().Margin = new Padding(3, 1, 3, 1);
			this.oO_o0._.().Name = "txtName";
			this.oO_o0._.().Size = new Size(133, 19);
			this.oO_o0._.().TabIndex = 0;
			this.oO_o0._.().Tag = null;
			this.ooO_.00_OoOo.().AutoSize = true;
			this.ooO_.00_OoOo.().Location = new Point(19, 22);
			this.ooO_.00_OoOo.().Name = "Label16";
			this.ooO_.00_OoOo.().Size = new Size(35, 12);
			this.ooO_.00_OoOo.().TabIndex = 61;
			this.ooO_.00_OoOo.().Text = "表名:";
			this.O.0o00oooo.().AutoSize = true;
			this.O.0o00oooo.().BorderStyle = BorderStyle.None;
			this.O.0o00oooo.().Location = new Point(17, 67);
			this.O.0o00oooo.().Margin = new Padding(3, 1, 3, 1);
			this.O.0o00oooo.().Name = "chkShowTreeInPathCol";
			this.O.0o00oooo.().Size = new Size(132, 16);
			this.O.0o00oooo.().TabIndex = 62;
			this.O.0o00oooo.().Text = "在层级列显示折叠树";
			this.O.0o00oooo.().UseVisualStyleBackColor = true;
			this.O.0o00oooo.().Value = false;
			this.O.OOo_O_.().Controls.Add(this.Oo_oOoO.0o.());
			this.O.OOo_O_.().Controls.Add(this.oo.0O_o0oO.());
			this.O.OOo_O_.().Location = new Point(21, 305);
			this.O.OOo_O_.().Name = "C1DockingTab1";
			this.O.OOo_O_.().Size = new Size(594, 134);
			this.O.OOo_O_.().TabIndex = 63;
			this.O.OOo_O_.().TabsSpacing = 5;
			this.Oo_oOoO.0o.().Controls.Add(this.oo.0O_o0oO.());
			this.Oo_oOoO.0o.().Controls.Add(this.O0Oo0.oOO_.());
			this.Oo_oOoO.0o.().Controls.Add(this.O.0o00oooo.());
			this.Oo_oOoO.0o.().Controls.Add(this.O.o0o_ooO.());
			this.Oo_oOoO.0o.().Controls.Add(this.OO.00o_.());
			this.Oo_oOoO.0o.().Controls.Add(this.o_Oo_.00oo_000.());
			this.Oo_oOoO.0o.().Controls.Add(this.O__O.0oO__.());
			this.Oo_oOoO.0o.().Controls.Add(this.oo_0.0_o00___.());
			this.Oo_oOoO.0o.().Controls.Add(this.O0oooO.oO00O.());
			this.Oo_oOoO.0o.().Location = new Point(1, 25);
			this.Oo_oOoO.0o.().Name = "C1DockingTabPage1";
			this.Oo_oOoO.0o.().Size = new Size(592, 108);
			this.Oo_oOoO.0o.().TabIndex = 0;
			this.Oo_oOoO.0o.().Text = "选项";
			this.oo.0O_o0oO.().Controls.Add(this.O0oooO.oO00O.());
			this.oo.0O_o0oO.().Location = new Point(1, 25);
			this.oo.0O_o0oO.().Name = "C1DockingTabPage2";
			this.oo.0O_o0oO.().Size = new Size(592, 108);
			this.oo.0O_o0oO.().TabIndex = 1;
			this.oo.0O_o0oO.().Text = "附加列";
			this.O0oooO.oO00O.().AllowDelete = true;
			this.O0oooO.oO00O.().AllowDragging = AllowDraggingEnum.None;
			this.O0oooO.oO00O.().AllowSorting = AllowSortingEnum.None;
			this.O0oooO.oO00O.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.O0oooO.oO00O.().ColumnInfo = componentResourceManager.GetString("grdAdditions.ColumnInfo");
			this.O0oooO.oO00O.().Dock = DockStyle.Fill;
			this.O0oooO.oO00O.().ExtendLastCol = true;
			this.O0oooO.oO00O.().HighLight = HighLightEnum.WithFocus;
			this.O0oooO.oO00O.().Location = new Point(0, 0);
			this.O0oooO.oO00O.().Name = "grdAdditions";
			this.O0oooO.oO00O.().Rows.Count = 1;
			this.O0oooO.oO00O.().Rows.DefaultSize = 21;
			this.O0oooO.oO00O.().SelectionMode = SelectionModeEnum.Row;
			this.O0oooO.oO00O.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.O0oooO.oO00O.().Size = new Size(592, 108);
			this.O0oooO.oO00O.().TabIndex = 17;
			this.O0oooO.oO00O.().VisualStyle = C1.Win.C1FlexGrid.VisualStyle.Custom;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(634, 503);
			base.Controls.Add(this.O.OOo_O_.());
			base.Controls.Add(this.O.o0o_ooO.());
			base.Controls.Add(this.Oo.____Oo.());
			base.Controls.Add(this.oo.0O_o0oO.());
			base.Controls.Add(this.oo0_O_.__o.());
			base.Controls.Add(this.oO_o0._.());
			base.Controls.Add(this.ooO_.00_OoOo.());
			base.Controls.Add(this.o00o0o_o.00.());
			base.Controls.Add(this.OO.00o_.());
			base.Controls.Add(this.O0oooO.oO00O.());
			base.Controls.Add(this.Oooo0Oo_O.o_O.());
			base.Controls.Add(this.OO.00o_.());
			base.Controls.Add(this.O.OOo_O_.());
			base.Controls.Add(this.Oo_oOoO.0o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(3, 1, 3, 1);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.new";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "层级数据分组统计";
			((ISupportInitialize)this.oo.0O_o0oO.()).EndInit();
			((ISupportInitialize)this.O.OOo_O_.()).EndInit();
			((ISupportInitialize)this.Oo_oOoO.0o.()).EndInit();
			((ISupportInitialize)this.O0Oo0.oOO_.()).EndInit();
			((ISupportInitialize)this.O.o0o_ooO.()).EndInit();
			((ISupportInitialize)this.OO.00o_.()).EndInit();
			this.oo.0O_o0oO.().ResumeLayout(false);
			((ISupportInitialize)this.oo_0.0_o00___.()).EndInit();
			((ISupportInitialize)this.O__O.0oO__.()).EndInit();
			((ISupportInitialize)this.OO.00o_.()).EndInit();
			((ISupportInitialize)this.o00o0o_o.00.()).EndInit();
			((ISupportInitialize)this.Oooo0Oo_O.o_O.()).EndInit();
			((ISupportInitialize)this.O.o0o_ooO.()).EndInit();
			((ISupportInitialize)this.oo.0O_o0oO.()).EndInit();
			((ISupportInitialize)this.oO_o0._.()).EndInit();
			((ISupportInitialize)this.O.0o00oooo.()).EndInit();
			((ISupportInitialize)this.O.OOo_O_.()).EndInit();
			this.O.OOo_O_.().ResumeLayout(false);
			this.Oo_oOoO.0o.().ResumeLayout(false);
			this.Oo_oOoO.0o.().PerformLayout();
			this.oo.0O_o0oO.().ResumeLayout(false);
			((ISupportInitialize)this.O0oooO.oO00O.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00059B74 File Offset: 0x00057D74
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O0O.oOoOo00_.;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00059B7C File Offset: 0x00057D7C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.Oo_oOoO.0o.);
			C1CheckBox o0O.oOoOo00_. = this.O0O.oOoOo00_.;
			if (o0O.oOoOo00_. != null)
			{
				o0O.oOoOo00_..CheckedChanged -= value;
			}
			this.O0O.oOoOo00_. = A_0;
			o0O.oOoOo00_. = this.O0O.oOoOo00_.;
			if (o0O.oOoOo00_. != null)
			{
				o0O.oOoOo00_..CheckedChanged += value;
			}
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00059BBF File Offset: 0x00057DBF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OoO_._.;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00059BC7 File Offset: 0x00057DC7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OoO_._. = A_0;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00059BD0 File Offset: 0x00057DD0
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o00.___0_O0Oo.;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00059BD8 File Offset: 0x00057DD8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO0.o__0oO__o0.);
			C1Button c1Button = this.o00.___0_O0Oo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o00.___0_O0Oo. = A_0;
			c1Button = this.o00.___0_O0Oo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00059C1B File Offset: 0x00057E1B
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o00.___0_O0Oo.;
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00059C23 File Offset: 0x00057E23
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o00.___0_O0Oo. = A_0;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00059C2C File Offset: 0x00057E2C
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O00_oooO.00oO.;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00059C34 File Offset: 0x00057E34
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.o_.O0O_O_oO_0.);
			C1CheckBox o00_oooO.00oO. = this.O00_oooO.00oO.;
			if (o00_oooO.00oO. != null)
			{
				o00_oooO.00oO..CheckedChanged -= value;
			}
			this.O00_oooO.00oO. = A_0;
			o00_oooO.00oO. = this.O00_oooO.00oO.;
			if (o00_oooO.00oO. != null)
			{
				o00_oooO.00oO..CheckedChanged += value;
			}
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00059C77 File Offset: 0x00057E77
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oOo_._.;
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00059C7F File Offset: 0x00057E7F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oOo_._. = A_0;
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00059C88 File Offset: 0x00057E88
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0o._o_OooooO.;
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00059C90 File Offset: 0x00057E90
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0o._o_OooooO. = A_0;
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00059C99 File Offset: 0x00057E99
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.O_0o._o_OooooO.;
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00059CA1 File Offset: 0x00057EA1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.O_0o._o_OooooO. = A_0;
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00059CAC File Offset: 0x00057EAC
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O_0o._o_OooooO.;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00059CC0 File Offset: 0x00057EC0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.OOo._oo_O.);
				ToolStripMenuItem o_0o._o_OooooO. = this.O_0o._o_OooooO.;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_62;
					case 1:
						if (o_0o._o_OooooO. != null)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						o_0o._o_OooooO..Click -= value;
						num = 0;
						continue;
					case 3:
						o_0o._o_OooooO..Click += value;
						num = 5;
						continue;
					case 4:
						if (true)
						{
						}
						if (o_0o._o_OooooO. != null)
						{
							num = 2;
							continue;
						}
						goto IL_62;
					case 5:
						return;
					}
					break;
					IL_62:
					this.O_0o._o_OooooO. = A_0;
					o_0o._o_OooooO. = this.O_0o._o_OooooO.;
					num = 1;
				}
			}
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00059D6C File Offset: 0x00057F6C
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O0.0_.;
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00059D80 File Offset: 0x00057F80
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.OOoOo0o0__0o._.);
				ToolStripMenuItem o0.0_. = this.O0.0_.;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						o0.0_..Click -= value;
						num = 3;
						continue;
					case 2:
						if (o0.0_. != null)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						goto IL_62;
					case 4:
						o0.0_..Click += value;
						num = 0;
						continue;
					case 5:
						if (o0.0_. != null)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						goto IL_62;
					}
					break;
					IL_62:
					this.O0.0_. = A_0;
					o0.0_. = this.O0.0_.;
					num = 2;
				}
			}
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00059E2C File Offset: 0x0005802C
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.OOO_0oOo.0.;
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00059E40 File Offset: 0x00058040
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.OO0_.00oo0_o.);
				ToolStripMenuItem ooo_0oOo.0. = this.OOO_0oOo.0.;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						ooo_0oOo.0..Click += value;
						num = 2;
						continue;
					case 1:
						goto IL_5A;
					case 2:
						return;
					case 3:
						if (ooo_0oOo.0. != null)
						{
							num = 5;
							continue;
						}
						goto IL_5A;
					case 4:
						if (ooo_0oOo.0. != null)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						if (true)
						{
						}
						ooo_0oOo.0..Click -= value;
						num = 1;
						continue;
					}
					break;
					IL_5A:
					this.OOO_0oOo.0. = A_0;
					ooo_0oOo.0. = this.OOO_0oOo.0.;
					num = 4;
				}
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00059EE8 File Offset: 0x000580E8
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.Oo__0.O0O.;
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00059EFC File Offset: 0x000580FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.OO000oooo.o0.);
				ToolStripMenuItem oo__0.O0O. = this.Oo__0.O0O.;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						oo__0.O0O..Click -= value;
						num = 4;
						continue;
					case 1:
						if (oo__0.O0O. != null)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						oo__0.O0O..Click += value;
						num = 5;
						continue;
					case 3:
						if (oo__0.O0O. != null)
						{
							num = 0;
							continue;
						}
						goto IL_5A;
					case 4:
						goto IL_5A;
					case 5:
						return;
					}
					break;
					IL_5A:
					this.Oo__0.O0O. = A_0;
					oo__0.O0O. = this.Oo__0.O0O.;
					num = 1;
				}
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00059FA2 File Offset: 0x000581A2
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0.0_.;
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00059FAA File Offset: 0x000581AA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0.0_. = A_0;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00059FB3 File Offset: 0x000581B3
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0O0_0.0000.;
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00059FBB File Offset: 0x000581BB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o0O0_0.0000. = A_0;
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00059FC4 File Offset: 0x000581C4
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oo.o0OO.;
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00059FCC File Offset: 0x000581CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.o_.O0O_O_oO_0.);
			C1CheckBox c1CheckBox = this.oo.o0OO.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged -= value;
			}
			this.oo.o0OO. = A_0;
			c1CheckBox = this.oo.o0OO.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged += value;
			}
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0005A00F File Offset: 0x0005820F
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.oOo_._.;
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0005A018 File Offset: 0x00058218
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.o00_O.__.);
			RowColEventHandler value2 = new RowColEventHandler(this.o_0.o_0__00.);
			ValidateEditEventHandler value3 = new ValidateEditEventHandler(this.OoO_._.);
			C1FlexGrid c1FlexGrid = this.oOo_._.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.BeforeEdit -= value;
				c1FlexGrid.AfterEdit -= value2;
				c1FlexGrid.ValidateEdit -= value3;
			}
			this.oOo_._. = A_0;
			c1FlexGrid = this.oOo_._.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.BeforeEdit += value;
				c1FlexGrid.AfterEdit += value2;
				c1FlexGrid.ValidateEdit += value3;
			}
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0005A091 File Offset: 0x00058291
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OOO_0oOo.0.;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0005A099 File Offset: 0x00058299
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OOO_0oOo.0. = A_0;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0005A0A2 File Offset: 0x000582A2
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oOo_._.;
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0005A0AC File Offset: 0x000582AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.Oo0.oO00O0o.);
			RadioButton radioButton = this.oOo_._.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.oOo_._. = A_0;
			radioButton = this.oOo_._.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0005A0EF File Offset: 0x000582EF
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0O0_0.0000.;
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0005A0F8 File Offset: 0x000582F8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.Oo0.oO00O0o.);
			RadioButton radioButton = this.o0O0_0.0000.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.o0O0_0.0000. = A_0;
			radioButton = this.o0O0_0.0000.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0005A13B File Offset: 0x0005833B
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.Oo__0.O0O.;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0005A143 File Offset: 0x00058343
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.Oo__0.O0O. = A_0;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0005A14C File Offset: 0x0005834C
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_0o._o_OooooO.;
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0005A154 File Offset: 0x00058354
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O_0o._o_OooooO. = A_0;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0005A15D File Offset: 0x0005835D
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.0OO.;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0005A165 File Offset: 0x00058365
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.0OO. = A_0;
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0005A16E File Offset: 0x0005836E
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o00.___0_O0Oo.;
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0005A176 File Offset: 0x00058376
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o00.___0_O0Oo. = A_0;
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0005A17F File Offset: 0x0005837F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_O0O_.o_O.;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0005A187 File Offset: 0x00058387
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_O0O_.o_O. = A_0;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0005A190 File Offset: 0x00058390
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.ooo.O_0.;
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0005A198 File Offset: 0x00058398
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.ooo.O_0. = A_0;
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0005A1A1 File Offset: 0x000583A1
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oooo__.oo00.;
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0005A1A9 File Offset: 0x000583A9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oooo__.oo00. = A_0;
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0005A1B2 File Offset: 0x000583B2
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.ooO_0_.Oo00.;
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0005A1BA File Offset: 0x000583BA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.ooO_0_.Oo00. = A_0;
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0005A1C3 File Offset: 0x000583C3
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O0O.oOoOo00_.;
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0005A1CB File Offset: 0x000583CB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.O0O.oOoOo00_. = A_0;
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0005A1D4 File Offset: 0x000583D4
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O0O.oOoOo00_.;
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0005A1DC File Offset: 0x000583DC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O0O.oOoOo00_. = A_0;
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0005A1E5 File Offset: 0x000583E5
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o00.___0_O0Oo.;
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0005A1ED File Offset: 0x000583ED
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o00.___0_O0Oo. = A_0;
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0005A1F6 File Offset: 0x000583F6
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O0.0_.;
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0005A200 File Offset: 0x00058400
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.Oooo0Oo_O.o_O.);
			RowColEventHandler value2 = new RowColEventHandler(this.OO.00o_.);
			C1FlexGrid o0.0_. = this.O0.0_.;
			if (o0.0_. != null)
			{
				o0.0_..AfterEdit -= value;
				o0.0_..BeforeEdit -= value2;
			}
			this.O0.0_. = A_0;
			o0.0_. = this.O0.0_.;
			if (o0.0_. != null)
			{
				o0.0_..AfterEdit += value;
				o0.0_..BeforeEdit += value2;
			}
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0005A260 File Offset: 0x00058460
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO00.oO00. = OO_00oOO.MainTable;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.O.OOo_O_.()
			});
			if (Operators.CompareString(this.oO00.oO00..O_O0.OO_0Oo0O_..TableName, "", true) > 0)
			{
				this.oO_o0._.().Value = this.oO00.oO00..O_O0.OO_0Oo0O_..TableName;
			}
			else
			{
				this.oO_o0._.().Value = OooOOoOOo.O.o__.("统计表");
			}
			this.oo.0O_o0oO.().Checked = this.oO00.oO00..O_O0.OO_0Oo0O_..GridTree;
			this.O0Oo0.oOO_.().Checked = this.oO00.oO00..O_O0.OO_0Oo0O_..OnlyGroupRows;
			if (this.oo.0O_o0oO.().Checked)
			{
				this.O.0o00oooo.().Checked = this.oO00.oO00..O_O0.OO_0Oo0O_..ShowTreeInPathCol;
			}
			if (this.oO00.oO00..O_O0.OO_0Oo0O_..ExpandTo > -1 && this.oo.0O_o0oO.().Checked)
			{
				this.oo_0.0_o00___.().Value = this.oO00.oO00..O_O0.OO_0Oo0O_..ExpandTo;
				this.O__O.0oO__.().Checked = true;
			}
			if (this.oO00.oO00..O_O0.OO_0Oo0O_..PreserveTo > -1)
			{
				this.OO.00o_.().Value = this.oO00.oO00..O_O0.OO_0Oo0O_..PreserveTo;
				this.O.o0o_ooO.().Checked = true;
			}
			if (this.oO00.oO00..O_O0.OO_0Oo0O_..Totals.Count > 0)
			{
				try
				{
					foreach (O0o_0 o0o_ in this.oO00.oO00..O_O0.OO_0Oo0O_..Totals)
					{
						if (o0o_.O_._0o0oo_Oo.() == AggregateType.Count)
						{
							this.OO.00o_.().AddItem(new object[]
							{
								"记录数\t",
								(int)o0o_.O_._0o0oo_Oo.(),
								(int)o0o_.O_._0o0oo_Oo.(),
								o0o_.O_O0o._O.()
							});
						}
						else if (this.oO00.oO00..DataTable.BaseTable.Columns.Contains(o0o_.O_._0o0oo_Oo.()))
						{
							this.OO.00o_.().AddItem(new object[]
							{
								o0o_.O_._0o0oo_Oo.(),
								(int)o0o_.O_._0o0oo_Oo.(),
								(int)o0o_.O_._0o0oo_Oo.(),
								o0o_.O_O0o._O.()
							});
						}
					}
				}
				finally
				{
					List<O0o_0>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			if (Operators.CompareString(Conversions.ToString(this.oO00.oO00..o0OO0_O.oo.), "", true) > 0)
			{
				this.Oooo0Oo_O.o_O.().Value = this.oO00.oO00..o0OO0_O.oo.;
			}
			if (Operators.CompareString(this.oO00.oO00..Ooo_.0., "", true) > 0)
			{
				this.o00o0o_o.00.().Value = this.oO00.oO00..Ooo_.0.;
				this.OO.00o_.().Checked = true;
			}
			string text = "";
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					text = text + "|" + dataTable.Name;
				}
			}
			finally
			{
				IEnumerator<DataTable> enumerator2;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
			}
			this.O0oooO.oO00O.().Cols[0].ComboList = text.Trim(new char[]
			{
				'|'
			});
			try
			{
				foreach (o0_0_0oO o0_0_0oO in this.oO00.oO00..O_O0.OO_0Oo0O_..Additions)
				{
					this.O0oooO.oO00O.().AddItem(new object[]
					{
						o0_0_0oO.o__O_0.O_OOo.().Name,
						o0_0_0oO.oo0oO0.__00O.(),
						o0_0_0oO.oOoo.0O_.(),
						o0_0_0oO.oOoO_oO.O.()
					});
				}
			}
			finally
			{
				IEnumerator<o0_0_0oO> enumerator3;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
			}
			this.O0oooO.oO00O.().AllowAddNew = true;
			string text2 = "";
			this.oo.0O_o0oO.().Items.Add("");
			try
			{
				foreach (DataCol dataCol in this.oO00.oO00..DataTable.DataCols)
				{
					if (dataCol.IsString)
					{
						this.O.o0o_ooO.().Items.Add(dataCol.Name);
						this.oo.0O_o0oO.().Items.Add(dataCol.Name);
						if (Operators.CompareString(this.oO00.oO00..ooo.0O_oo., dataCol.Name, true) == 0)
						{
							this.O.o0o_ooO.().SelectedIndex = this.O.o0o_ooO.().Items.Count - 1;
						}
						if (Operators.CompareString(this.oO00.oO00..oo.oOO_0., dataCol.Name, true) == 0)
						{
							this.oo.0O_o0oO.().SelectedIndex = this.oo.0O_o0oO.().Items.Count - 1;
						}
					}
					else if (dataCol.IsNumeric)
					{
						text2 = text2 + dataCol.Name + "|";
					}
				}
			}
			finally
			{
				IEnumerator<DataCol> enumerator4;
				if (enumerator4 != null)
				{
					enumerator4.Dispose();
				}
			}
			text2 += "记录数\t";
			this.OO.00o_.().Cols[0].ComboList = text2;
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary.Add(0, "累计值");
			dictionary.Add(1, "最大值");
			dictionary.Add(2, "最小值");
			dictionary.Add(3, "平均值");
			dictionary.Add(4, "记录数");
			this.OO.00o_.().Cols[1].DataMap = dictionary;
			dictionary = new Dictionary<int, string>();
			dictionary.Add(0, "本级");
			dictionary.Add(1, "下级");
			dictionary.Add(2, "全部");
			this.OO.00o_.().Cols[2].DataMap = dictionary;
			this.OO.00o_.().Col = 0;
			this.OO.00o_.().ContextMenuStrip = this.oo.0O_o0oO.();
			this.OO.00o_.().AllowAddNew = true;
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0005A898 File Offset: 0x00058A98
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0005A8AA File Offset: 0x00058AAA
		private string <<EMPTY_NAME>>(string A_0)
		{
			return A_0;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0005A8B0 File Offset: 0x00058AB0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			LayersGroupTableBuilder layersGroupTableBuilder = new LayersGroupTableBuilder(this.oO_o0._.().Text.Trim(), OO_00oOO.MainTable.DataTable);
			layersGroupTableBuilder.Filter = OO_00oOO.MainTable.Filter;
			if (this.O.o0o_ooO.().SelectedItem != null)
			{
				layersGroupTableBuilder.PathCol = this.O.o0o_ooO.().SelectedItem.ToString();
				if (this.oo.0O_o0oO.().SelectedItem != null)
				{
					layersGroupTableBuilder.NameCol = this.oo.0O_o0oO.().SelectedItem.ToString();
				}
				layersGroupTableBuilder.Filter = this.oO00.oO00..Filter;
				layersGroupTableBuilder.GridTree = this.oo.0O_o0oO.().Checked;
				layersGroupTableBuilder.OnlyGroupRows = this.O0Oo0.oOO_.().Checked;
				if (layersGroupTableBuilder.GridTree)
				{
					layersGroupTableBuilder.ShowTreeInPathCol = this.O.0o00oooo.().Checked;
					if (this.O__O.0oO__.().Checked)
					{
						layersGroupTableBuilder.ExpandTo = Conversions.ToInteger(this.oo_0.0_o00___.().Value);
					}
				}
				if (this.O.o0o_ooO.().Checked)
				{
					layersGroupTableBuilder.PreserveTo = Conversions.ToInteger(this.OO.00o_.().Value);
				}
				if (this.O0oooO.oO00O.().Checked && Operators.CompareString(this.Oooo0Oo_O.o_O.().Text, "", true) > 0)
				{
					layersGroupTableBuilder.Separator = Conversions.ToString(this.Oooo0Oo_O.o_O.().Text[0]);
				}
				else
				{
					if (!this.OO.00o_.().Checked || Operators.CompareString(this.o00o0o_o.00.().Text, "", true) <= 0)
					{
						return;
					}
					string[] array = Regex.Split(this.o00o0o_o.00.().Text, "[^\\d]+");
					List<object> list = new List<object>();
					if (array.Length > 0)
					{
						int num = array.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							int num2;
							if (int.TryParse(array[i], out num2))
							{
								list.Add(num2);
							}
						}
						if (list.Count == array.Length)
						{
							layersGroupTableBuilder.lengths = list.ToArray();
						}
						else
						{
							MessageBox.Show("请正确输入用逗号分割的长度，例如:1,3,2");
						}
					}
				}
				int num3 = this.OO.00o_.().Rows.Count - 2;
				for (int j = 1; j <= num3; j++)
				{
					if (this.OO.00o_.().GetData(j, 0) == null || this.OO.00o_.().GetData(j, 1) == null || this.OO.00o_.().GetData(j, 2) == null || this.OO.00o_.().GetData(j, 3) == null)
					{
						return;
					}
					string column = this.OO.00o_.(this.OO.00o_.().GetData(j, 0).ToString());
					AggregateType aggregateType = (AggregateType)Conversions.ToInteger(this.OO.00o_.().GetData(j, 1));
					AggregateRange aggregateRange = (AggregateRange)Conversions.ToInteger(this.OO.00o_.().GetData(j, 2));
					string newName = this.OO.00o_.().GetData(j, 3).ToString();
					if (aggregateType == AggregateType.Count)
					{
						layersGroupTableBuilder.AddTotal(true, newName, aggregateRange);
					}
					else
					{
						layersGroupTableBuilder.AddTotal(column, newName, aggregateRange, aggregateType);
					}
				}
				string[] array2 = new string[4];
				int num4 = this.O0oooO.oO00O.().Rows.Count - 1;
				for (int k = 1; k <= num4; k++)
				{
					array2[0] = this.O0oooO.oO00O.().GetDataDisplay(k, 0);
					array2[1] = this.O0oooO.oO00O.().GetDataDisplay(k, 1);
					array2[2] = this.O0oooO.oO00O.().GetDataDisplay(k, 2);
					array2[3] = this.O0oooO.oO00O.().GetDataDisplay(k, 3);
					if (Operators.CompareString(array2[0], "", true) > 0 && Operators.CompareString(array2[1], "", true) > 0 && Operators.CompareString(array2[2], "", true) > 0 && Operators.CompareString(array2[3], "", true) > 0 && OO_00oOO.DataTables.Contains(array2[0]) && OO_00oOO.DataTables[array2[0]].BaseTable.Columns.Contains(array2[1]) && OO_00oOO.DataTables[array2[0]].BaseTable.Columns.Contains(array2[2]))
					{
						layersGroupTableBuilder.Additions.Add(OO_00oOO.DataTables[array2[0]], array2[1], array2[2], array2[3]);
					}
				}
				if (layersGroupTableBuilder.Totals.Count > 0 && layersGroupTableBuilder.Build() != null)
				{
					this.oO00.oO00..O_O0.OO_0Oo0O_. = new InlineGroupTableBuilder();
					this.oO00.oO00..O_O0.OO_0Oo0O_. = layersGroupTableBuilder;
					this.oO00.oO00..ooo.0O_oo. = layersGroupTableBuilder.PathCol;
					this.oO00.oO00..oo.oOO_0. = layersGroupTableBuilder.NameCol;
					this.oO00.oO00..o0OO0_O.oo. = layersGroupTableBuilder.Separator2;
					this.oO00.oO00..Ooo_.0. = this.o00o0o_o.00.().Text;
					this.oO00.oO00..NeedSaveSetting = true;
					this.oO00.oO00..O.O0_00o.(true);
					base.DialogResult = DialogResult.OK;
					OO_00oOO.MainTable = OO_00oOO.Tables[layersGroupTableBuilder.TableName];
				}
			}
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0005AD90 File Offset: 0x00058F90
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row > 0 && A_1.Col > 0)
			{
				if (this.OO.00o_.().GetData(A_1.Row, 0) == null)
				{
					A_1.Cancel = true;
					return;
				}
				string left = this.OO.00o_.().GetData(A_1.Row, 0).ToString();
				if (A_1.Col == 1 && Operators.CompareString(left, "记录数\t", true) == 0)
				{
					A_1.Cancel = true;
				}
			}
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0005AE04 File Offset: 0x00059004
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (this.OO.00o_.().Col == 0 && this.OO.00o_.().GetData(A_1.Row, 0) != null)
			{
				string text = this.OO.00o_.().GetData(A_1.Row, 0).ToString();
				if (Operators.CompareString(text, "记录数\t", true) == 0)
				{
					this.OO.00o_.()[A_1.Row, 1] = 4;
				}
				else
				{
					this.OO.00o_.()[A_1.Row, 1] = 0;
				}
				text = text.Trim();
				string text2 = text;
				int num = 1;
				for (;;)
				{
					bool flag = false;
					int num2 = this.OO.00o_.().Rows.Count - 2;
					for (int i = 1; i <= num2; i++)
					{
						if (this.OO.00o_.().GetData(i, 3) != null && Operators.CompareString(this.OO.00o_.().GetData(i, 3).ToString(), text2, true) == 0)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						break;
					}
					text2 = text + Conversions.ToString(num);
					num++;
					if (num > 1000)
					{
						goto IL_113;
					}
				}
				this.OO.00o_.()[A_1.Row, 3] = text2;
				IL_113:
				this.OO.00o_.()[A_1.Row, 2] = 2;
			}
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0005AF3C File Offset: 0x0005913C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.ActiveControl is C1FlexGrid)
			{
				C1FlexGrid c1FlexGrid = (C1FlexGrid)base.ActiveControl;
				int topRow = c1FlexGrid.Selection.TopRow;
				int bottomRow = c1FlexGrid.Selection.BottomRow;
				int num = topRow;
				while (num <= bottomRow && num != c1FlexGrid.Rows.Count - 1)
				{
					c1FlexGrid.Rows.Remove(num);
					num++;
				}
			}
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0005AFA8 File Offset: 0x000591A8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.ActiveControl is C1FlexGrid)
			{
				C1FlexGrid c1FlexGrid = (C1FlexGrid)base.ActiveControl;
				if (c1FlexGrid.Row > c1FlexGrid.Rows.Fixed)
				{
					c1FlexGrid.Rows[c1FlexGrid.Row].Move(c1FlexGrid.Row - 1);
				}
			}
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0005B000 File Offset: 0x00059200
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.ActiveControl is C1FlexGrid)
			{
				C1FlexGrid c1FlexGrid = (C1FlexGrid)base.ActiveControl;
				if (c1FlexGrid.Row < c1FlexGrid.Rows.Count - 2)
				{
					c1FlexGrid.Rows[c1FlexGrid.Row].Move(c1FlexGrid.Row + 1);
				}
			}
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0005B05C File Offset: 0x0005925C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.ActiveControl is C1FlexGrid)
			{
				C1FlexGrid c1FlexGrid = (C1FlexGrid)base.ActiveControl;
				int num = Math.Max(c1FlexGrid.Row, c1FlexGrid.Rows.Fixed);
				c1FlexGrid.Rows.Insert(num);
				c1FlexGrid.Row = num;
			}
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0005B0AD File Offset: 0x000592AD
		private void <<EMPTY_NAME>>(object A_0, ValidateEditEventArgs A_1)
		{
			if (A_1.Col == 3 && Operators.CompareString(this.OO.00o_.().Editor.Text, "", true) == 0)
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0005B0DC File Offset: 0x000592DC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo_0.0_o00___.().Enabled = this.O__O.0oO__.().Checked;
			this.OO.00o_.().Enabled = this.O.o0o_ooO.().Checked;
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0005B10C File Offset: 0x0005930C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O__O.0oO__.().Enabled = this.oo.0O_o0oO.().Checked;
			this.O.0o00oooo.().Enabled = this.oo.0O_o0oO.().Checked;
			if (!this.oo.0O_o0oO.().Checked)
			{
				this.O__O.0oO__.().Checked = false;
			}
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0005B15E File Offset: 0x0005935E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o00o0o_o.00.().Enabled = this.OO.00o_.().Checked;
			this.Oooo0Oo_O.o_O.().Enabled = this.O0oooO.oO00O.().Checked;
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0005B18C File Offset: 0x0005938C
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Col == 0)
			{
				int num = this.O0oooO.oO00O.().Cols.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					this.O0oooO.oO00O.().SetData(A_1.Row, i, null);
				}
				return;
			}
			if (A_1.Col == 2)
			{
				string dataDisplay = this.O0oooO.oO00O.().GetDataDisplay(A_1.Row, 2);
				this.O0oooO.oO00O.().SetData(A_1.Row, 3, dataDisplay);
			}
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0005B208 File Offset: 0x00059408
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row > 0 && (A_1.Col == 1 || A_1.Col == 2))
			{
				string dataDisplay = this.O0oooO.oO00O.().GetDataDisplay(A_1.Row, 0);
				string text = "";
				if (OO_00oOO.DataTables.Contains(dataDisplay))
				{
					try
					{
						foreach (DataCol dataCol in OO_00oOO.DataTables[dataDisplay].DataCols)
						{
							text = text + "|" + dataCol.Name;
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
				}
				this.O0oooO.oO00O.().Cols[1].ComboList = text.Trim(new char[]
				{
					'|'
				});
				this.O0oooO.oO00O.().Cols[2].ComboList = text.Trim(new char[]
				{
					'|'
				});
			}
		}

		// Token: 0x040003EC RID: 1004
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040003ED RID: 1005
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040003EE RID: 1006
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040003EF RID: 1007
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040003F0 RID: 1008
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040003F1 RID: 1009
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040003F2 RID: 1010
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040003F3 RID: 1011
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040003F4 RID: 1012
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x040003F5 RID: 1013
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040003F6 RID: 1014
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040003F7 RID: 1015
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040003F8 RID: 1016
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040003F9 RID: 1017
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040003FA RID: 1018
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040003FB RID: 1019
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040003FC RID: 1020
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040003FD RID: 1021
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040003FE RID: 1022
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040003FF RID: 1023
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000400 RID: 1024
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000401 RID: 1025
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000402 RID: 1026
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000403 RID: 1027
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000404 RID: 1028
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000405 RID: 1029
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000406 RID: 1030
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000407 RID: 1031
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000408 RID: 1032
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04000409 RID: 1033
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400040A RID: 1034
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400040B RID: 1035
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400040C RID: 1036
		private Table <<EMPTY_NAME>>;
	}
}
