using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000DA RID: 218
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class hy : Form
	{
		// Token: 0x06000A36 RID: 2614 RVA: 0x000549D9 File Offset: 0x00052BD9
		public hy()
		{
			base.Load += this.oOo0.O.;
			base.FormClosed += this.O_.__OoO0.;
			this.oO_.__0. = OO_00oOO.MainTable;
			this.O.oOOoo.();
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00054A18 File Offset: 0x00052C18
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oO_.__0. != null)
				{
					this.oO_.__0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00054A58 File Offset: 0x00052C58
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO_.__0. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(hy));
			this.O_.o0Ooo__.(new C1TextBox());
			this.oo0O_0O.OO0.(new Label());
			this.oOO_.0__oo0_.(new C1ComboBox());
			this.o_o.o_O_O_.(new Label());
			this.oO_O0.o.(new Label());
			this.o_0_.o00.(new C1ComboBox());
			this.O_.0_0O.(new C1CheckBox());
			this.O.oOOoo.(new C1Button());
			this.oo_OO.0oo_.(new C1Button());
			this.oOo_.00___ooo.(new C1CheckBox());
			this.O.__o__.(new C1CheckBox());
			this.oOooOoo00.0Oo.(new C1TextBox());
			this.o.O_O0.(new Label());
			this.O_.o0Ooo__.(new C1FlexGrid());
			this.o_0_.o00.(new ContextMenuStrip(this.oO_.__0.));
			this.oO_O0.o.(new ToolStripMenuItem());
			this.o.O_O0.(new ToolStripMenuItem());
			this.oo0O_0O.OO0.(new ToolStripMenuItem());
			this.o_o.o_O_O_.(new ToolStripMenuItem());
			this.O_oo0o.oO.(new Label());
			this.O.O0_o.(new C1TextBox());
			this.o_0_.o00.(new C1CheckBox());
			this.oOO_OOOO.o__o.(new C1CheckBox());
			this.oOO_.0__oo0_.(new C1CheckBox());
			this.O.oOOoo.(new C1DockingTab());
			this.oo_OO.0oo_.(new C1DockingTabPage());
			this.o_0_.o00.(new C1DockingTabPage());
			this.oO_O0.o.(new C1FlexGrid());
			((ISupportInitialize)this.Oo0O0.o.()).BeginInit();
			((ISupportInitialize)this.o.o__O.()).BeginInit();
			((ISupportInitialize)this.o0o_0.00_.()).BeginInit();
			((ISupportInitialize)this.o.o__O.()).BeginInit();
			((ISupportInitialize)this.O.oo__00000O00.()).BeginInit();
			((ISupportInitialize)this.o0o0.OO_Ooo00.()).BeginInit();
			((ISupportInitialize)this.OO.OooOo00o.()).BeginInit();
			((ISupportInitialize)this.o00o0o0O.0.()).BeginInit();
			((ISupportInitialize)this.oO0._OoO_o_o.()).BeginInit();
			((ISupportInitialize)this.oO0._OoO_o_o.()).BeginInit();
			this.o.o__O.().SuspendLayout();
			((ISupportInitialize)this.O0O.o.()).BeginInit();
			((ISupportInitialize)this.O0OO__O.OOO.()).BeginInit();
			((ISupportInitialize)this.o0o0.OO_Ooo00.()).BeginInit();
			((ISupportInitialize)this.O.__00O.()).BeginInit();
			((ISupportInitialize)this.O.oo__00000O00.()).BeginInit();
			this.O.oo__00000O00.().SuspendLayout();
			this.o0o0.OO_Ooo00.().SuspendLayout();
			this.O.oo__00000O00.().SuspendLayout();
			((ISupportInitialize)this.o0o_0.00_.()).BeginInit();
			base.SuspendLayout();
			this.Oo0O0.o.().Location = new Point(65, 24);
			this.Oo0O0.o.().Margin = new Padding(3, 1, 3, 1);
			this.Oo0O0.o.().Name = "txtName";
			this.Oo0O0.o.().Size = new Size(138, 19);
			this.Oo0O0.o.().TabIndex = 0;
			this.Oo0O0.o.().Tag = null;
			this.o.o__O.().AutoSize = true;
			this.o.o__O.().Location = new Point(21, 27);
			this.o.o__O.().Name = "Label16";
			this.o.o__O.().Size = new Size(35, 12);
			this.o.o__O.().TabIndex = 15;
			this.o.o__O.().Text = "表名:";
			this.o.o__O.().AllowSpinLoop = false;
			this.o.o__O.().Cursor = Cursors.Arrow;
			this.o.o__O.().DropDownStyle = DropDownStyle.DropDownList;
			this.o.o__O.().GapHeight = 0;
			this.o.o__O.().ImagePadding = new Padding(0);
			this.o.o__O.().ItemsDisplayMember = "";
			this.o.o__O.().ItemsValueMember = "";
			this.o.o__O.().Location = new Point(462, 24);
			this.o.o__O.().Margin = new Padding(3, 1, 3, 1);
			this.o.o__O.().Name = "cmbKeyCol";
			this.o.o__O.().Size = new Size(155, 19);
			this.o.o__O.().TabIndex = 2;
			this.o.o__O.().Tag = null;
			this.Oo0O0.o.().AutoSize = true;
			this.Oo0O0.o.().Location = new Point(421, 27);
			this.Oo0O0.o.().Name = "Label2";
			this.Oo0O0.o.().Size = new Size(35, 12);
			this.Oo0O0.o.().TabIndex = 2;
			this.Oo0O0.o.().Text = "子列:";
			this.O_.o0o_OoOo_O0.().AutoSize = true;
			this.O_.o0o_OoOo_O0.().Location = new Point(216, 27);
			this.O_.o0o_OoOo_O0.().Name = "Label3";
			this.O_.o0o_OoOo_O0.().Size = new Size(35, 12);
			this.O_.o0o_OoOo_O0.().TabIndex = 4;
			this.O_.o0o_OoOo_O0.().Text = "父列:";
			this.o0o_0.00_.().AllowSpinLoop = false;
			this.o0o_0.00_.().Cursor = Cursors.Arrow;
			this.o0o_0.00_.().DropDownStyle = DropDownStyle.DropDownList;
			this.o0o_0.00_.().GapHeight = 0;
			this.o0o_0.00_.().ImagePadding = new Padding(0);
			this.o0o_0.00_.().ItemsDisplayMember = "";
			this.o0o_0.00_.().ItemsValueMember = "";
			this.o0o_0.00_.().Location = new Point(257, 24);
			this.o0o_0.00_.().Margin = new Padding(3, 1, 3, 1);
			this.o0o_0.00_.().Name = "cmbParentCol";
			this.o0o_0.00_.().Size = new Size(155, 19);
			this.o0o_0.00_.().TabIndex = 1;
			this.o0o_0.00_.().Tag = "1";
			this.o.o__O.().AutoSize = true;
			this.o.o__O.().BorderStyle = BorderStyle.None;
			this.o.o__O.().Checked = true;
			this.o.o__O.().CheckState = CheckState.Checked;
			this.o.o__O.().Location = new Point(26, 19);
			this.o.o__O.().Margin = new Padding(3, 1, 3, 1);
			this.o.o__O.().Name = "chkShowTree";
			this.o.o__O.().Size = new Size(84, 16);
			this.o.o__O.().TabIndex = 4;
			this.o.o__O.().Text = "显示折叠树";
			this.o.o__O.().UseVisualStyleBackColor = true;
			this.o.o__O.().Value = true;
			this.O.oo__00000O00.().DialogResult = DialogResult.Cancel;
			this.O.oo__00000O00.().Location = new Point(330, 425);
			this.O.oo__00000O00.().Margin = new Padding(3, 1, 3, 1);
			this.O.oo__00000O00.().Name = "btnCancel";
			this.O.oo__00000O00.().Size = new Size(75, 23);
			this.O.oo__00000O00.().TabIndex = 13;
			this.O.oo__00000O00.().Text = "取消";
			this.O.oo__00000O00.().UseVisualStyleBackColor = true;
			this.o0o0.OO_Ooo00.().Location = new Point(234, 425);
			this.o0o0.OO_Ooo00.().Margin = new Padding(3, 1, 3, 1);
			this.o0o0.OO_Ooo00.().Name = "Button1";
			this.o0o0.OO_Ooo00.().Size = new Size(75, 23);
			this.o0o0.OO_Ooo00.().TabIndex = 12;
			this.o0o0.OO_Ooo00.().Text = "统计";
			this.o0o0.OO_Ooo00.().UseVisualStyleBackColor = true;
			this.OO.OooOo00o.().AutoSize = true;
			this.OO.OooOo00o.().BorderStyle = BorderStyle.None;
			this.OO.OooOo00o.().Location = new Point(231, 46);
			this.OO.OooOo00o.().Margin = new Padding(3, 1, 3, 1);
			this.OO.OooOo00o.().Name = "chkOnlyGroups";
			this.OO.OooOo00o.().Size = new Size(96, 16);
			this.OO.OooOo00o.().TabIndex = 9;
			this.OO.OooOo00o.().Text = "仅保留分组行";
			this.OO.OooOo00o.().UseVisualStyleBackColor = true;
			this.OO.OooOo00o.().Value = false;
			this.o00o0o0O.0.().AutoSize = true;
			this.o00o0o0O.0.().BorderStyle = BorderStyle.None;
			this.o00o0o0O.0.().Location = new Point(231, 73);
			this.o00o0o0O.0.().Margin = new Padding(3, 1, 3, 1);
			this.o00o0o0O.0.().Name = "chkPreserveTolevel";
			this.o00o0o0O.0.().Size = new Size(60, 16);
			this.o00o0o0O.0.().TabIndex = 10;
			this.o00o0o0O.0.().Text = "保留前";
			this.o00o0o0O.0.().UseVisualStyleBackColor = true;
			this.o00o0o0O.0.().Value = false;
			this.oO0._OoO_o_o.().DataType = typeof(int);
			this.oO0._OoO_o_o.().Enabled = false;
			this.oO0._OoO_o_o.().Location = new Point(295, 72);
			this.oO0._OoO_o_o.().Margin = new Padding(3, 1, 3, 1);
			this.oO0._OoO_o_o.().Name = "txtPreserveTolevel";
			this.oO0._OoO_o_o.().Size = new Size(29, 19);
			this.oO0._OoO_o_o.().TabIndex = 11;
			this.oO0._OoO_o_o.().Tag = null;
			this.oO0._OoO_o_o.().TextAlign = HorizontalAlignment.Center;
			this.oO0._OoO_o_o.().Value = 0;
			this.oOo_oO._0O0__0.().AutoSize = true;
			this.oOo_oO._0O0__0.().Location = new Point(331, 73);
			this.oOo_oO._0O0__0.().Name = "Label1";
			this.oOo_oO._0O0__0.().Size = new Size(41, 12);
			this.oOo_oO._0O0__0.().TabIndex = 41;
			this.oOo_oO._0O0__0.().Text = "级的行";
			this.oO0._OoO_o_o.().AllowDelete = true;
			this.oO0._OoO_o_o.().AllowDragging = AllowDraggingEnum.None;
			this.oO0._OoO_o_o.().AllowMergingFixed = AllowMergingEnum.None;
			this.oO0._OoO_o_o.().AllowSorting = AllowSortingEnum.None;
			this.oO0._OoO_o_o.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.oO0._OoO_o_o.().ColumnInfo = componentResourceManager.GetString("TotalGrid.ColumnInfo");
			this.oO0._OoO_o_o.().ExtendLastCol = true;
			this.oO0._OoO_o_o.().HighLight = HighLightEnum.WithFocus;
			this.oO0._OoO_o_o.().Location = new Point(23, 61);
			this.oO0._OoO_o_o.().Margin = new Padding(3, 2, 3, 2);
			this.oO0._OoO_o_o.().Name = "TotalGrid";
			this.oO0._OoO_o_o.().Rows.Count = 1;
			this.oO0._OoO_o_o.().Rows.DefaultSize = 19;
			this.oO0._OoO_o_o.().SelectionMode = SelectionModeEnum.Row;
			this.oO0._OoO_o_o.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.oO0._OoO_o_o.().Size = new Size(594, 194);
			this.oO0._OoO_o_o.().TabIndex = 3;
			this.o.o__O.().Items.AddRange(new ToolStripItem[]
			{
				this.O0_0.OoO0o0o0.(),
				this.oo.__o.(),
				this.O0O.o.(),
				this.oO0._OoO_o_o.()
			});
			this.o.o__O.().Name = "ContextMenuStrip1";
			this.o.o__O.().Size = new Size(101, 92);
			this.O0_0.OoO0o0o0.().Name = "InsertMenuItem";
			this.O0_0.OoO0o0o0.().Size = new Size(100, 22);
			this.O0_0.OoO0o0o0.().Text = "插入";
			this.oo.__o.().Name = "DeleteMenuItem";
			this.oo.__o.().Size = new Size(100, 22);
			this.oo.__o.().Text = "删除";
			this.O0O.o.().Name = "MoveUpMenuItem";
			this.O0O.o.().Size = new Size(100, 22);
			this.O0O.o.().Text = "上移";
			this.oO0._OoO_o_o.().Name = "MoveDownMenuItem";
			this.oO0._OoO_o_o.().Size = new Size(100, 22);
			this.oO0._OoO_o_o.().Text = "下移";
			this.O0O.o.().AutoSize = true;
			this.O0O.o.().Location = new Point(143, 46);
			this.O0O.o.().Margin = new Padding(2, 0, 2, 0);
			this.O0O.o.().Name = "Label5";
			this.O0O.o.().Size = new Size(17, 12);
			this.O0O.o.().TabIndex = 45;
			this.O0O.o.().Text = "级";
			this.O0O.o.().DataType = typeof(int);
			this.O0O.o.().Location = new Point(110, 45);
			this.O0O.o.().Name = "txtExpandLevel";
			this.O0O.o.().Size = new Size(29, 19);
			this.O0O.o.().TabIndex = 6;
			this.O0O.o.().Tag = null;
			this.O0O.o.().Value = 0;
			this.O0OO__O.OOO.().AutoSize = true;
			this.O0OO__O.OOO.().BorderStyle = BorderStyle.None;
			this.O0OO__O.OOO.().Checked = true;
			this.O0OO__O.OOO.().CheckState = CheckState.Checked;
			this.O0OO__O.OOO.().Location = new Point(26, 46);
			this.O0OO__O.OOO.().Margin = new Padding(2, 1, 2, 1);
			this.O0OO__O.OOO.().Name = "chkAutoExpand";
			this.O0OO__O.OOO.().Size = new Size(84, 16);
			this.O0OO__O.OOO.().TabIndex = 5;
			this.O0OO__O.OOO.().Text = "默认展开到";
			this.O0OO__O.OOO.().UseVisualStyleBackColor = true;
			this.O0OO__O.OOO.().Value = true;
			this.o0o0.OO_Ooo00.().AutoSize = true;
			this.o0o0.OO_Ooo00.().BorderStyle = BorderStyle.None;
			this.o0o0.OO_Ooo00.().Location = new Point(231, 19);
			this.o0o0.OO_Ooo00.().Margin = new Padding(3, 1, 3, 1);
			this.o0o0.OO_Ooo00.().Name = "chkIncludeParentCol";
			this.o0o0.OO_Ooo00.().Size = new Size(84, 16);
			this.o0o0.OO_Ooo00.().TabIndex = 8;
			this.o0o0.OO_Ooo00.().Text = "包括父健列";
			this.o0o0.OO_Ooo00.().UseVisualStyleBackColor = true;
			this.o0o0.OO_Ooo00.().Value = false;
			this.O.__00O.().AutoSize = true;
			this.O.__00O.().BorderStyle = BorderStyle.None;
			this.O.__00O.().Location = new Point(26, 73);
			this.O.__00O.().Margin = new Padding(3, 1, 3, 1);
			this.O.__00O.().Name = "chkShowTreeInParentCol";
			this.O.__00O.().Size = new Size(132, 16);
			this.O.__00O.().TabIndex = 7;
			this.O.__00O.().Text = "在父健列显示折叠树";
			this.O.__00O.().UseVisualStyleBackColor = true;
			this.O.__00O.().Value = false;
			this.O.oo__00000O00.().Controls.Add(this.o0o0.OO_Ooo00.());
			this.O.oo__00000O00.().Controls.Add(this.O.oo__00000O00.());
			this.O.oo__00000O00.().Location = new Point(23, 270);
			this.O.oo__00000O00.().Name = "C1DockingTab1";
			this.O.oo__00000O00.().Size = new Size(594, 134);
			this.O.oo__00000O00.().TabIndex = 46;
			this.O.oo__00000O00.().TabsSpacing = 5;
			this.o0o0.OO_Ooo00.().Controls.Add(this.o.o__O.());
			this.o0o0.OO_Ooo00.().Controls.Add(this.OO.OooOo00o.());
			this.o0o0.OO_Ooo00.().Controls.Add(this.O.__00O.());
			this.o0o0.OO_Ooo00.().Controls.Add(this.o00o0o0O.0.());
			this.o0o0.OO_Ooo00.().Controls.Add(this.o0o0.OO_Ooo00.());
			this.o0o0.OO_Ooo00.().Controls.Add(this.oO0._OoO_o_o.());
			this.o0o0.OO_Ooo00.().Controls.Add(this.O0O.o.());
			this.o0o0.OO_Ooo00.().Controls.Add(this.oOo_oO._0O0__0.());
			this.o0o0.OO_Ooo00.().Controls.Add(this.O0O.o.());
			this.o0o0.OO_Ooo00.().Controls.Add(this.O0OO__O.OOO.());
			this.o0o0.OO_Ooo00.().Location = new Point(1, 25);
			this.o0o0.OO_Ooo00.().Name = "C1DockingTabPage1";
			this.o0o0.OO_Ooo00.().Size = new Size(592, 108);
			this.o0o0.OO_Ooo00.().TabIndex = 0;
			this.o0o0.OO_Ooo00.().Text = "选项";
			this.O.oo__00000O00.().Controls.Add(this.o0o_0.00_.());
			this.O.oo__00000O00.().Location = new Point(1, 25);
			this.O.oo__00000O00.().Name = "C1DockingTabPage2";
			this.O.oo__00000O00.().Size = new Size(592, 108);
			this.O.oo__00000O00.().TabIndex = 1;
			this.O.oo__00000O00.().Text = "附加列";
			this.o0o_0.00_.().AllowDelete = true;
			this.o0o_0.00_.().AllowDragging = AllowDraggingEnum.None;
			this.o0o_0.00_.().AllowSorting = AllowSortingEnum.None;
			this.o0o_0.00_.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.o0o_0.00_.().ColumnInfo = componentResourceManager.GetString("grdAdditions.ColumnInfo");
			this.o0o_0.00_.().Dock = DockStyle.Fill;
			this.o0o_0.00_.().ExtendLastCol = true;
			this.o0o_0.00_.().HighLight = HighLightEnum.WithFocus;
			this.o0o_0.00_.().Location = new Point(0, 0);
			this.o0o_0.00_.().Name = "grdAdditions";
			this.o0o_0.00_.().Rows.Count = 1;
			this.o0o_0.00_.().Rows.DefaultSize = 21;
			this.o0o_0.00_.().SelectionMode = SelectionModeEnum.Row;
			this.o0o_0.00_.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.o0o_0.00_.().Size = new Size(592, 108);
			this.o0o_0.00_.().TabIndex = 17;
			this.o0o_0.00_.().VisualStyle = C1.Win.C1FlexGrid.VisualStyle.Custom;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(638, 460);
			base.Controls.Add(this.O.oo__00000O00.());
			base.Controls.Add(this.oO0._OoO_o_o.());
			base.Controls.Add(this.O.oo__00000O00.());
			base.Controls.Add(this.o0o0.OO_Ooo00.());
			base.Controls.Add(this.o0o_0.00_.());
			base.Controls.Add(this.O_.o0o_OoOo_O0.());
			base.Controls.Add(this.o.o__O.());
			base.Controls.Add(this.Oo0O0.o.());
			base.Controls.Add(this.Oo0O0.o.());
			base.Controls.Add(this.o.o__O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(3, 1, 3, 1);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.o.o0..0.";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "内联分组统计";
			((ISupportInitialize)this.Oo0O0.o.()).EndInit();
			((ISupportInitialize)this.o.o__O.()).EndInit();
			((ISupportInitialize)this.o0o_0.00_.()).EndInit();
			((ISupportInitialize)this.o.o__O.()).EndInit();
			((ISupportInitialize)this.O.oo__00000O00.()).EndInit();
			((ISupportInitialize)this.o0o0.OO_Ooo00.()).EndInit();
			((ISupportInitialize)this.OO.OooOo00o.()).EndInit();
			((ISupportInitialize)this.o00o0o0O.0.()).EndInit();
			((ISupportInitialize)this.oO0._OoO_o_o.()).EndInit();
			((ISupportInitialize)this.oO0._OoO_o_o.()).EndInit();
			this.o.o__O.().ResumeLayout(false);
			((ISupportInitialize)this.O0O.o.()).EndInit();
			((ISupportInitialize)this.O0OO__O.OOO.()).EndInit();
			((ISupportInitialize)this.o0o0.OO_Ooo00.()).EndInit();
			((ISupportInitialize)this.O.__00O.()).EndInit();
			((ISupportInitialize)this.O.oo__00000O00.()).EndInit();
			this.O.oo__00000O00.().ResumeLayout(false);
			this.o0o0.OO_Ooo00.().ResumeLayout(false);
			this.o0o0.OO_Ooo00.().PerformLayout();
			this.O.oo__00000O00.().ResumeLayout(false);
			((ISupportInitialize)this.o0o_0.00_.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00055E19 File Offset: 0x00054019
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oO_.__0.;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00055E21 File Offset: 0x00054021
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oO_.__0. = A_0;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00055E2A File Offset: 0x0005402A
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO0o.O_00o_.;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00055E32 File Offset: 0x00054032
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO0o.O_00o_. = A_0;
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00055E3B File Offset: 0x0005403B
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.oOO_.O.;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00055E43 File Offset: 0x00054043
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.oOO_.O. = A_0;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00055E4C File Offset: 0x0005404C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O00.O.;
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00055E54 File Offset: 0x00054054
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O00.O. = A_0;
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00055E5D File Offset: 0x0005405D
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooo00oo_._.;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00055E65 File Offset: 0x00054065
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooo00oo_._. = A_0;
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00055E6E File Offset: 0x0005406E
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o.___Oo0.;
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00055E76 File Offset: 0x00054076
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o.___Oo0. = A_0;
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00055E7F File Offset: 0x0005407F
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oOO_.O.;
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00055E88 File Offset: 0x00054088
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.O_.__OoO0.);
			C1CheckBox c1CheckBox = this.oOO_.O.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged -= value;
			}
			this.oOO_.O. = A_0;
			c1CheckBox = this.oOO_.O.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged += value;
			}
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00055ECB File Offset: 0x000540CB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_.o0Ooo__.;
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00055ED3 File Offset: 0x000540D3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O_.o0Ooo__. = A_0;
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00055EDC File Offset: 0x000540DC
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.O0_o.;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00055EE4 File Offset: 0x000540E4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOo.oO_0Ooo.);
			C1Button o.O0_o. = this.O.O0_o.;
			if (o.O0_o. != null)
			{
				o.O0_o..Click -= value;
			}
			this.O.O0_o. = A_0;
			o.O0_o. = this.O.O0_o.;
			if (o.O0_o. != null)
			{
				o.O0_o..Click += value;
			}
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00055F27 File Offset: 0x00054127
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o.___Oo0.;
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00055F2F File Offset: 0x0005412F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o.___Oo0. = A_0;
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00055F38 File Offset: 0x00054138
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O__.0OO0O.;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x00055F40 File Offset: 0x00054140
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.oo.oo0_O_Ooo.);
			C1CheckBox o__.0OO0O. = this.O__.0OO0O.;
			if (o__.0OO0O. != null)
			{
				o__.0OO0O..CheckedChanged -= value;
			}
			this.O__.0OO0O. = A_0;
			o__.0OO0O. = this.O__.0OO0O.;
			if (o__.0OO0O. != null)
			{
				o__.0OO0O..CheckedChanged += value;
			}
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00055F83 File Offset: 0x00054183
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.ooo.o0O0o_.;
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x00055F8B File Offset: 0x0005418B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.ooo.o0O0o_. = A_0;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00055F94 File Offset: 0x00054194
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0o_0OOO_.0o.;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00055F9C File Offset: 0x0005419C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0o_0OOO_.0o. = A_0;
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x00055FA5 File Offset: 0x000541A5
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.oO_.__0.;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00055FB0 File Offset: 0x000541B0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.Oo_0O0_o_O._.);
			RowColEventHandler value2 = new RowColEventHandler(this.oOooOoo00.0Oo.);
			ValidateEditEventHandler value3 = new ValidateEditEventHandler(this.O_.o0Ooo__.);
			C1FlexGrid c1FlexGrid = this.oO_.__0.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.BeforeEdit -= value;
				c1FlexGrid.AfterEdit -= value2;
				c1FlexGrid.ValidateEdit -= value3;
			}
			this.oO_.__0. = A_0;
			c1FlexGrid = this.oO_.__0.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.BeforeEdit += value;
				c1FlexGrid.AfterEdit += value2;
				c1FlexGrid.ValidateEdit += value3;
			}
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00056029 File Offset: 0x00054229
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.OO0o.O_00o_.;
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00056031 File Offset: 0x00054231
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.OO0o.O_00o_. = A_0;
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0005603C File Offset: 0x0005423C
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.OO0o.O_00o_.;
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00056050 File Offset: 0x00054250
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O_.oo__O00o0_.);
				ToolStripMenuItem oo0o.O_00o_. = this.OO0o.O_00o_.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_62;
					case 1:
						if (true)
						{
						}
						if (oo0o.O_00o_. != null)
						{
							num = 4;
							continue;
						}
						goto IL_62;
					case 2:
						if (oo0o.O_00o_. != null)
						{
							num = 5;
							continue;
						}
						return;
					case 3:
						return;
					case 4:
						oo0o.O_00o_..Click -= value;
						num = 0;
						continue;
					case 5:
						oo0o.O_00o_..Click += value;
						num = 3;
						continue;
					}
					break;
					IL_62:
					this.OO0o.O_00o_. = A_0;
					oo0o.O_00o_. = this.OO0o.O_00o_.;
					num = 2;
				}
			}
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x000560FC File Offset: 0x000542FC
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O00.O.;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00056110 File Offset: 0x00054310
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oOO.o.);
				ToolStripMenuItem o00.O. = this.O00.O.;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (o00.O. != null)
						{
							num = 4;
							continue;
						}
						return;
					case 2:
						goto IL_62;
					case 3:
						o00.O..Click -= value;
						num = 2;
						continue;
					case 4:
						o00.O..Click += value;
						num = 0;
						continue;
					case 5:
						if (o00.O. != null)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						goto IL_62;
					}
					break;
					IL_62:
					this.O00.O. = A_0;
					o00.O. = this.O00.O.;
					num = 1;
				}
			}
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x000561BC File Offset: 0x000543BC
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.oo00__0__o._.;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x000561D0 File Offset: 0x000543D0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o0O_._o_O_o.);
				ToolStripMenuItem toolStripMenuItem = this.oo00__0__o._.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						return;
					case 1:
						if (toolStripMenuItem != null)
						{
							num = 2;
							continue;
						}
						goto IL_5A;
					case 2:
						if (true)
						{
						}
						toolStripMenuItem.Click -= value;
						num = 4;
						continue;
					case 3:
						return;
					case 4:
						goto IL_5A;
					case 5:
						toolStripMenuItem.Click += value;
						num = 3;
						continue;
					}
					break;
					IL_5A:
					this.oo00__0__o._. = A_0;
					toolStripMenuItem = this.oo00__0__o._.;
					num = 0;
				}
			}
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00056278 File Offset: 0x00054478
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O_0o_0OOO_.0o.;
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x0005628C File Offset: 0x0005448C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o__0.0_0o.);
				ToolStripMenuItem o_0o_0OOO_.0o. = this.O_0o_0OOO_.0o.;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						o_0o_0OOO_.0o..Click -= value;
						num = 4;
						continue;
					case 1:
						o_0o_0OOO_.0o..Click += value;
						num = 2;
						continue;
					case 2:
						return;
					case 3:
						if (o_0o_0OOO_.0o. != null)
						{
							num = 1;
							continue;
						}
						return;
					case 4:
						goto IL_5A;
					case 5:
						if (o_0o_0OOO_.0o. != null)
						{
							num = 0;
							continue;
						}
						goto IL_5A;
					}
					break;
					IL_5A:
					this.O_0o_0OOO_.0o. = A_0;
					o_0o_0OOO_.0o. = this.O_0o_0OOO_.0o.;
					num = 3;
				}
			}
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00056332 File Offset: 0x00054532
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_O.OO.;
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x0005633A File Offset: 0x0005453A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_O.OO. = A_0;
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00056343 File Offset: 0x00054543
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oo00__0__o._.;
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0005634B File Offset: 0x0005454B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oo00__0__o._. = A_0;
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00056354 File Offset: 0x00054554
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo_0OOoo_0.OO0.;
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x0005635C File Offset: 0x0005455C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.oo.oo0_O_Ooo.);
			C1CheckBox oo_0OOoo_0.OO0. = this.Oo_0OOoo_0.OO0.;
			if (oo_0OOoo_0.OO0. != null)
			{
				oo_0OOoo_0.OO0..CheckedChanged -= value;
			}
			this.Oo_0OOoo_0.OO0. = A_0;
			oo_0OOoo_0.OO0. = this.Oo_0OOoo_0.OO0.;
			if (oo_0OOoo_0.OO0. != null)
			{
				oo_0OOoo_0.OO0..CheckedChanged += value;
			}
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0005639F File Offset: 0x0005459F
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o__oO_O.o__.;
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x000563A7 File Offset: 0x000545A7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o__oO_O.o__. = A_0;
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x000563B0 File Offset: 0x000545B0
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O0.o00ooOoo0O.;
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x000563B8 File Offset: 0x000545B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O0.o00ooOoo0O. = A_0;
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x000563C1 File Offset: 0x000545C1
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O_.o0Ooo__.;
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x000563C9 File Offset: 0x000545C9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.O_.o0Ooo__. = A_0;
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x000563D2 File Offset: 0x000545D2
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.oOO_.O.;
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x000563DA File Offset: 0x000545DA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.oOO_.O. = A_0;
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x000563E3 File Offset: 0x000545E3
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o.___Oo0.;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x000563EB File Offset: 0x000545EB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o.___Oo0. = A_0;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x000563F4 File Offset: 0x000545F4
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O00.O.;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x000563FC File Offset: 0x000545FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.oo_OO.0oo_.);
			RowColEventHandler value2 = new RowColEventHandler(this.O.oOOoo.);
			C1FlexGrid o00.O. = this.O00.O.;
			if (o00.O. != null)
			{
				o00.O..AfterEdit -= value;
				o00.O..BeforeEdit -= value2;
			}
			this.O00.O. = A_0;
			o00.O. = this.O00.O.;
			if (o00.O. != null)
			{
				o00.O..AfterEdit += value;
				o00.O..BeforeEdit += value2;
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0005645C File Offset: 0x0005465C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO_.__0. = OO_00oOO.MainTable;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.O.oo__00000O00.()
			});
			if (Operators.CompareString(this.oO_.__0..O_O0.OO_0Oo0O_..TableName, "", true) > 0)
			{
				this.Oo0O0.o.().Value = this.oO_.__0..O_O0.OO_0Oo0O_..TableName;
			}
			else
			{
				this.Oo0O0.o.().Value = OooOOoOOo.O.o__.("统计表");
			}
			this.o.o__O.().Checked = this.oO_.__0..O_O0.OO_0Oo0O_..GridTree;
			this.OO.OooOo00o.().Checked = this.oO_.__0..O_O0.OO_0Oo0O_..OnlyGroupRows;
			this.o0o0.OO_Ooo00.().Checked = this.oO_.__0..O_O0.OO_0Oo0O_..IncludeParentCol;
			if (this.o.o__O.().Checked)
			{
				this.O.__00O.().Checked = this.oO_.__0..O_O0.OO_0Oo0O_..ShowTreeInParentCol;
			}
			if (this.oO_.__0..O_O0.OO_0Oo0O_..ExpandTo > -1 && this.o.o__O.().Checked)
			{
				this.O0O.o.().Value = this.oO_.__0..O_O0.OO_0Oo0O_..ExpandTo;
				this.O0OO__O.OOO.().Checked = true;
			}
			if (this.oO_.__0..O_O0.OO_0Oo0O_..PreserveTo > -1)
			{
				this.oO0._OoO_o_o.().Value = this.oO_.__0..O_O0.OO_0Oo0O_..PreserveTo;
				this.o00o0o0O.0.().Checked = true;
			}
			if (this.oO_.__0..O_O0.OO_0Oo0O_..Totals.Count > 0)
			{
				try
				{
					foreach (O0o_0 o0o_ in this.oO_.__0..O_O0.OO_0Oo0O_..Totals)
					{
						if (o0o_.O_._0o0oo_Oo.() == AggregateType.Count)
						{
							this.oO0._OoO_o_o.().AddItem(new object[]
							{
								"记录数\t",
								(int)o0o_.O_._0o0oo_Oo.(),
								(int)o0o_.O_._0o0oo_Oo.(),
								o0o_.O_O0o._O.()
							});
						}
						else if (this.oO_.__0..DataTable.BaseTable.Columns.Contains(o0o_.O_._0o0oo_Oo.()))
						{
							this.oO0._OoO_o_o.().AddItem(new object[]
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
			this.o0o_0.00_.().Cols[0].ComboList = text.Trim(new char[]
			{
				'|'
			});
			try
			{
				foreach (o0_0_0oO o0_0_0oO in this.oO_.__0..O_O0.OO_0Oo0O_..Additions)
				{
					this.o0o_0.00_.().AddItem(new object[]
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
			this.o0o_0.00_.().AllowAddNew = true;
			string text2 = "";
			try
			{
				foreach (DataCol dataCol in this.oO_.__0..DataTable.DataCols)
				{
					if (dataCol.IsString)
					{
						this.o0o_0.00_.().Items.Add(dataCol.Name);
						this.o.o__O.().Items.Add(dataCol.Name);
						if (Operators.CompareString(this.oO_.__0..O0._00ooO0oo0., dataCol.Name, true) == 0)
						{
							this.o0o_0.00_.().SelectedIndex = this.o0o_0.00_.().Items.Count - 1;
						}
						if (Operators.CompareString(this.oO_.__0..oO__.o0., dataCol.Name, true) == 0)
						{
							this.o.o__O.().SelectedIndex = this.o.o__O.().Items.Count - 1;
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
			this.oO0._OoO_o_o.().Cols[0].ComboList = text2;
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary.Add(0, "累计值");
			dictionary.Add(1, "最大值");
			dictionary.Add(2, "最小值");
			dictionary.Add(3, "平均值");
			dictionary.Add(4, "记录数");
			this.oO0._OoO_o_o.().Cols[1].DataMap = dictionary;
			dictionary = new Dictionary<int, string>();
			dictionary.Add(0, "本级");
			dictionary.Add(1, "下级");
			dictionary.Add(2, "全部");
			this.oO0._OoO_o_o.().Cols[2].DataMap = dictionary;
			this.oO0._OoO_o_o.().Col = 0;
			this.oO0._OoO_o_o.().ContextMenuStrip = this.o.o__O.();
			this.oO0._OoO_o_o.().AllowAddNew = true;
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00056A24 File Offset: 0x00054C24
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00056A36 File Offset: 0x00054C36
		private string <<EMPTY_NAME>>(string A_0)
		{
			return A_0;
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00056A3C File Offset: 0x00054C3C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			InlineGroupTableBuilder inlineGroupTableBuilder = new InlineGroupTableBuilder(this.Oo0O0.o.().Text.Trim(), OO_00oOO.MainTable.DataTable);
			inlineGroupTableBuilder.Filter = OO_00oOO.MainTable.Filter;
			if (this.o0o_0.00_.().SelectedItem != null && this.o.o__O.().SelectedItem != null)
			{
				inlineGroupTableBuilder.ParentCol = this.o0o_0.00_.().SelectedItem.ToString();
				inlineGroupTableBuilder.ChildCol = this.o.o__O.().SelectedItem.ToString();
				inlineGroupTableBuilder.Filter = this.oO_.__0..Filter;
				inlineGroupTableBuilder.GridTree = this.o.o__O.().Checked;
				inlineGroupTableBuilder.OnlyGroupRows = this.OO.OooOo00o.().Checked;
				inlineGroupTableBuilder.IncludeParentCol = this.o0o0.OO_Ooo00.().Checked;
				if (inlineGroupTableBuilder.GridTree)
				{
					inlineGroupTableBuilder.ShowTreeInParentCol = this.O.__00O.().Checked;
					if (this.O0OO__O.OOO.().Checked)
					{
						inlineGroupTableBuilder.ExpandTo = Conversions.ToInteger(this.O0O.o.().Value);
					}
				}
				if (this.o00o0o0O.0.().Checked)
				{
					inlineGroupTableBuilder.PreserveTo = Conversions.ToInteger(this.oO0._OoO_o_o.().Value);
				}
				int num = this.oO0._OoO_o_o.().Rows.Count - 2;
				for (int i = 1; i <= num; i++)
				{
					if (this.oO0._OoO_o_o.().GetData(i, 0) == null || this.oO0._OoO_o_o.().GetData(i, 1) == null || this.oO0._OoO_o_o.().GetData(i, 2) == null || this.oO0._OoO_o_o.().GetData(i, 3) == null)
					{
						return;
					}
					string column = this.oO0._OoO_o_o.(this.oO0._OoO_o_o.().GetData(i, 0).ToString());
					AggregateType aggregateType = (AggregateType)Conversions.ToInteger(this.oO0._OoO_o_o.().GetData(i, 1));
					AggregateRange aggregateRange = (AggregateRange)Conversions.ToInteger(this.oO0._OoO_o_o.().GetData(i, 2));
					string newName = this.oO0._OoO_o_o.().GetData(i, 3).ToString();
					if (aggregateType == AggregateType.Count)
					{
						inlineGroupTableBuilder.AddTotal(true, newName, aggregateRange);
					}
					else
					{
						inlineGroupTableBuilder.AddTotal(column, newName, aggregateRange, aggregateType);
					}
				}
				string[] array = new string[4];
				int num2 = this.o0o_0.00_.().Rows.Count - 1;
				for (int j = 1; j <= num2; j++)
				{
					array[0] = this.o0o_0.00_.().GetDataDisplay(j, 0);
					array[1] = this.o0o_0.00_.().GetDataDisplay(j, 1);
					array[2] = this.o0o_0.00_.().GetDataDisplay(j, 2);
					array[3] = this.o0o_0.00_.().GetDataDisplay(j, 3);
					if (Operators.CompareString(array[0], "", true) > 0 && Operators.CompareString(array[1], "", true) > 0 && Operators.CompareString(array[2], "", true) > 0 && Operators.CompareString(array[3], "", true) > 0 && OO_00oOO.DataTables.Contains(array[0]) && OO_00oOO.DataTables[array[0]].BaseTable.Columns.Contains(array[1]) && OO_00oOO.DataTables[array[0]].BaseTable.Columns.Contains(array[2]))
					{
						inlineGroupTableBuilder.Additions.Add(OO_00oOO.DataTables[array[0]], array[1], array[2], array[3]);
					}
				}
				if (inlineGroupTableBuilder.Totals.Count > 0 && inlineGroupTableBuilder.Build() != null)
				{
					this.oO_.__0..O_O0.OO_0Oo0O_. = new LayersGroupTableBuilder();
					this.oO_.__0..O_O0.OO_0Oo0O_. = inlineGroupTableBuilder;
					this.oO_.__0..O0._00ooO0oo0. = inlineGroupTableBuilder.ParentCol;
					this.oO_.__0..oO__.o0. = inlineGroupTableBuilder.ChildCol;
					this.oO_.__0..NeedSaveSetting = true;
					this.oO_.__0..O.O0_00o.(true);
					base.DialogResult = DialogResult.OK;
					OO_00oOO.MainTable = OO_00oOO.Tables[inlineGroupTableBuilder.TableName];
				}
			}
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00056E08 File Offset: 0x00055008
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row > 0 && A_1.Col > 0)
			{
				if (this.oO0._OoO_o_o.().GetData(A_1.Row, 0) == null)
				{
					A_1.Cancel = true;
					return;
				}
				string left = this.oO0._OoO_o_o.().GetData(A_1.Row, 0).ToString();
				if (A_1.Col == 1 && Operators.CompareString(left, "记录数\t", true) == 0)
				{
					A_1.Cancel = true;
				}
			}
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00056E7C File Offset: 0x0005507C
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (this.oO0._OoO_o_o.().Col == 0 && this.oO0._OoO_o_o.().GetData(A_1.Row, 0) != null)
			{
				string text = this.oO0._OoO_o_o.().GetData(A_1.Row, 0).ToString();
				if (Operators.CompareString(text, "记录数\t", true) == 0)
				{
					this.oO0._OoO_o_o.()[A_1.Row, 1] = 4;
				}
				else
				{
					this.oO0._OoO_o_o.()[A_1.Row, 1] = 0;
				}
				text = text.Trim();
				string text2 = text;
				int num = 1;
				for (;;)
				{
					bool flag = false;
					int num2 = this.oO0._OoO_o_o.().Rows.Count - 2;
					for (int i = 1; i <= num2; i++)
					{
						if (this.oO0._OoO_o_o.().GetData(i, 3) != null && Operators.CompareString(this.oO0._OoO_o_o.().GetData(i, 3).ToString(), text2, true) == 0)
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
				this.oO0._OoO_o_o.()[A_1.Row, 3] = text2;
				IL_113:
				this.oO0._OoO_o_o.()[A_1.Row, 2] = 2;
			}
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00056FB4 File Offset: 0x000551B4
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

		// Token: 0x06000A78 RID: 2680 RVA: 0x00057020 File Offset: 0x00055220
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

		// Token: 0x06000A79 RID: 2681 RVA: 0x00057078 File Offset: 0x00055278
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

		// Token: 0x06000A7A RID: 2682 RVA: 0x000570D4 File Offset: 0x000552D4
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

		// Token: 0x06000A7B RID: 2683 RVA: 0x00057125 File Offset: 0x00055325
		private void <<EMPTY_NAME>>(object A_0, ValidateEditEventArgs A_1)
		{
			if (A_1.Col == 3 && Operators.CompareString(this.oO0._OoO_o_o.().Editor.Text, "", true) == 0)
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00057154 File Offset: 0x00055354
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0O.o.().Enabled = this.O0OO__O.OOO.().Checked;
			this.oO0._OoO_o_o.().Enabled = this.o00o0o0O.0.().Checked;
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x00057184 File Offset: 0x00055384
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0OO__O.OOO.().Enabled = this.o.o__O.().Checked;
			this.O.__00O.().Enabled = this.o.o__O.().Checked;
			if (!this.o.o__O.().Checked)
			{
				this.O0OO__O.OOO.().Checked = false;
			}
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x000571D8 File Offset: 0x000553D8
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Col == 0)
			{
				int num = this.o0o_0.00_.().Cols.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					this.o0o_0.00_.().SetData(A_1.Row, i, null);
				}
				return;
			}
			if (A_1.Col == 2)
			{
				string dataDisplay = this.o0o_0.00_.().GetDataDisplay(A_1.Row, 2);
				this.o0o_0.00_.().SetData(A_1.Row, 3, dataDisplay);
			}
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00057254 File Offset: 0x00055454
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row > 0 && (A_1.Col == 1 || A_1.Col == 2))
			{
				string dataDisplay = this.o0o_0.00_.().GetDataDisplay(A_1.Row, 0);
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
				this.o0o_0.00_.().Cols[1].ComboList = text.Trim(new char[]
				{
					'|'
				});
				this.o0o_0.00_.().Cols[2].ComboList = text.Trim(new char[]
				{
					'|'
				});
			}
		}

		// Token: 0x040003BB RID: 955
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040003BC RID: 956
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040003BD RID: 957
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040003BE RID: 958
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040003BF RID: 959
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040003C0 RID: 960
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040003C1 RID: 961
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040003C2 RID: 962
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040003C3 RID: 963
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040003C4 RID: 964
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040003C5 RID: 965
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040003C6 RID: 966
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040003C7 RID: 967
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040003C8 RID: 968
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040003C9 RID: 969
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040003CA RID: 970
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x040003CB RID: 971
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040003CC RID: 972
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040003CD RID: 973
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040003CE RID: 974
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040003CF RID: 975
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040003D0 RID: 976
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040003D1 RID: 977
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040003D2 RID: 978
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040003D3 RID: 979
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040003D4 RID: 980
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x040003D5 RID: 981
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040003D6 RID: 982
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040003D7 RID: 983
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040003D8 RID: 984
		private Table <<EMPTY_NAME>>;
	}
}
