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
	// Token: 0x020000CD RID: 205
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class hy : Form
	{
		// Token: 0x06000938 RID: 2360 RVA: 0x0003FDF7 File Offset: 0x0003DFF7
		public hy()
		{
			base.Load += this.oOo0.O.;
			base.FormClosed += this.O_.__OoO0.;
			this.oO_.__0. = OO_00oOO.MainTable;
			this.O.oOOoo.();
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0003FE34 File Offset: 0x0003E034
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

		// Token: 0x0600093A RID: 2362 RVA: 0x0003FE74 File Offset: 0x0003E074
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

		// Token: 0x0600093B RID: 2363 RVA: 0x00041235 File Offset: 0x0003F435
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oO_.__0.;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0004123D File Offset: 0x0003F43D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oO_.__0. = A_0;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00041246 File Offset: 0x0003F446
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO0o.O_00o_.;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0004124E File Offset: 0x0003F44E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO0o.O_00o_. = A_0;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00041257 File Offset: 0x0003F457
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.oOO_.O.;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0004125F File Offset: 0x0003F45F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.oOO_.O. = A_0;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00041268 File Offset: 0x0003F468
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O00.O.;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00041270 File Offset: 0x0003F470
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O00.O. = A_0;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00041279 File Offset: 0x0003F479
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooo00oo_._.;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00041281 File Offset: 0x0003F481
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooo00oo_._. = A_0;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0004128A File Offset: 0x0003F48A
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o.___Oo0.;
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x00041292 File Offset: 0x0003F492
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o.___Oo0. = A_0;
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0004129B File Offset: 0x0003F49B
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oOO_.O.;
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x000412A4 File Offset: 0x0003F4A4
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

		// Token: 0x06000949 RID: 2377 RVA: 0x000412E7 File Offset: 0x0003F4E7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_.o0Ooo__.;
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x000412EF File Offset: 0x0003F4EF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O_.o0Ooo__. = A_0;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x000412F8 File Offset: 0x0003F4F8
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.O0_o.;
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00041300 File Offset: 0x0003F500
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

		// Token: 0x0600094D RID: 2381 RVA: 0x00041343 File Offset: 0x0003F543
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o.___Oo0.;
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0004134B File Offset: 0x0003F54B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o.___Oo0. = A_0;
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00041354 File Offset: 0x0003F554
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O__.0OO0O.;
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0004135C File Offset: 0x0003F55C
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

		// Token: 0x06000951 RID: 2385 RVA: 0x0004139F File Offset: 0x0003F59F
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.ooo.o0O0o_.;
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x000413A7 File Offset: 0x0003F5A7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.ooo.o0O0o_. = A_0;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x000413B0 File Offset: 0x0003F5B0
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0o_0OOO_.0o.;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x000413B8 File Offset: 0x0003F5B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0o_0OOO_.0o. = A_0;
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x000413C1 File Offset: 0x0003F5C1
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.oO_.__0.;
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x000413CC File Offset: 0x0003F5CC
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

		// Token: 0x06000957 RID: 2391 RVA: 0x00041445 File Offset: 0x0003F645
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.OO0o.O_00o_.;
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0004144D File Offset: 0x0003F64D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.OO0o.O_00o_. = A_0;
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00041458 File Offset: 0x0003F658
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.OO0o.O_00o_.;
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0004146C File Offset: 0x0003F66C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O_.oo__O00o0_.);
				ToolStripMenuItem oo0o.O_00o_. = this.OO0o.O_00o_.;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						if (oo0o.O_00o_. != null)
						{
							num = 1;
							continue;
						}
						goto IL_62;
					case 1:
						oo0o.O_00o_..Click -= value;
						num = 4;
						continue;
					case 2:
						oo0o.O_00o_..Click += value;
						num = 5;
						continue;
					case 3:
						if (oo0o.O_00o_. != null)
						{
							num = 2;
							continue;
						}
						return;
					case 4:
						goto IL_62;
					case 5:
						return;
					}
					break;
					IL_62:
					this.OO0o.O_00o_. = A_0;
					oo0o.O_00o_. = this.OO0o.O_00o_.;
					num = 3;
				}
			}
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00041518 File Offset: 0x0003F718
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O00.O.;
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0004152C File Offset: 0x0003F72C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oOO.o.);
				ToolStripMenuItem o00.O. = this.O00.O.;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_62;
					case 1:
						return;
					case 2:
						o00.O..Click += value;
						num = 1;
						continue;
					case 3:
						o00.O..Click -= value;
						num = 0;
						continue;
					case 4:
						if (o00.O. != null)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						goto IL_62;
					case 5:
						if (o00.O. != null)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
					IL_62:
					this.O00.O. = A_0;
					o00.O. = this.O00.O.;
					num = 5;
				}
			}
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x000415D8 File Offset: 0x0003F7D8
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.oo00__0__o._.;
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x000415EC File Offset: 0x0003F7EC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o0O_._o_O_o.);
				ToolStripMenuItem toolStripMenuItem = this.oo00__0__o._.;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (toolStripMenuItem != null)
						{
							num = 1;
							continue;
						}
						goto IL_5A;
					case 1:
						if (true)
						{
						}
						toolStripMenuItem.Click -= value;
						num = 3;
						continue;
					case 2:
						if (toolStripMenuItem != null)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						goto IL_5A;
					case 4:
						toolStripMenuItem.Click += value;
						num = 5;
						continue;
					case 5:
						return;
					}
					break;
					IL_5A:
					this.oo00__0__o._. = A_0;
					toolStripMenuItem = this.oo00__0__o._.;
					num = 2;
				}
			}
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00041694 File Offset: 0x0003F894
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O_0o_0OOO_.0o.;
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x000416A8 File Offset: 0x0003F8A8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o__0.0_0o.);
				ToolStripMenuItem o_0o_0OOO_.0o. = this.O_0o_0OOO_.0o.;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (o_0o_0OOO_.0o. != null)
						{
							num = 5;
							continue;
						}
						return;
					case 1:
						if (true)
						{
						}
						o_0o_0OOO_.0o..Click -= value;
						num = 4;
						continue;
					case 2:
						if (o_0o_0OOO_.0o. != null)
						{
							num = 1;
							continue;
						}
						goto IL_5A;
					case 3:
						return;
					case 4:
						goto IL_5A;
					case 5:
						o_0o_0OOO_.0o..Click += value;
						num = 3;
						continue;
					}
					break;
					IL_5A:
					this.O_0o_0OOO_.0o. = A_0;
					o_0o_0OOO_.0o. = this.O_0o_0OOO_.0o.;
					num = 0;
				}
			}
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0004174E File Offset: 0x0003F94E
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_O.OO.;
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00041756 File Offset: 0x0003F956
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_O.OO. = A_0;
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0004175F File Offset: 0x0003F95F
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oo00__0__o._.;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00041767 File Offset: 0x0003F967
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oo00__0__o._. = A_0;
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00041770 File Offset: 0x0003F970
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo_0OOoo_0.OO0.;
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00041778 File Offset: 0x0003F978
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

		// Token: 0x06000967 RID: 2407 RVA: 0x000417BB File Offset: 0x0003F9BB
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o__oO_O.o__.;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x000417C3 File Offset: 0x0003F9C3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o__oO_O.o__. = A_0;
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x000417CC File Offset: 0x0003F9CC
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O0.o00ooOoo0O.;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x000417D4 File Offset: 0x0003F9D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O0.o00ooOoo0O. = A_0;
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x000417DD File Offset: 0x0003F9DD
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O_.o0Ooo__.;
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x000417E5 File Offset: 0x0003F9E5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.O_.o0Ooo__. = A_0;
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x000417EE File Offset: 0x0003F9EE
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.oOO_.O.;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x000417F6 File Offset: 0x0003F9F6
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.oOO_.O. = A_0;
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x000417FF File Offset: 0x0003F9FF
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o.___Oo0.;
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00041807 File Offset: 0x0003FA07
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o.___Oo0. = A_0;
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00041810 File Offset: 0x0003FA10
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O00.O.;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00041818 File Offset: 0x0003FA18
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

		// Token: 0x06000973 RID: 2419 RVA: 0x00041878 File Offset: 0x0003FA78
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

		// Token: 0x06000974 RID: 2420 RVA: 0x00041E40 File Offset: 0x00040040
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00041E52 File Offset: 0x00040052
		private string <<EMPTY_NAME>>(string A_0)
		{
			return A_0;
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00041E58 File Offset: 0x00040058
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

		// Token: 0x06000977 RID: 2423 RVA: 0x00042224 File Offset: 0x00040424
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

		// Token: 0x06000978 RID: 2424 RVA: 0x00042298 File Offset: 0x00040498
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

		// Token: 0x06000979 RID: 2425 RVA: 0x000423D0 File Offset: 0x000405D0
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

		// Token: 0x0600097A RID: 2426 RVA: 0x0004243C File Offset: 0x0004063C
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

		// Token: 0x0600097B RID: 2427 RVA: 0x00042494 File Offset: 0x00040694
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

		// Token: 0x0600097C RID: 2428 RVA: 0x000424F0 File Offset: 0x000406F0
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

		// Token: 0x0600097D RID: 2429 RVA: 0x00042541 File Offset: 0x00040741
		private void <<EMPTY_NAME>>(object A_0, ValidateEditEventArgs A_1)
		{
			if (A_1.Col == 3 && Operators.CompareString(this.oO0._OoO_o_o.().Editor.Text, "", true) == 0)
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00042570 File Offset: 0x00040770
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0O.o.().Enabled = this.O0OO__O.OOO.().Checked;
			this.oO0._OoO_o_o.().Enabled = this.o00o0o0O.0.().Checked;
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x000425A0 File Offset: 0x000407A0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0OO__O.OOO.().Enabled = this.o.o__O.().Checked;
			this.O.__00O.().Enabled = this.o.o__O.().Checked;
			if (!this.o.o__O.().Checked)
			{
				this.O0OO__O.OOO.().Checked = false;
			}
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x000425F4 File Offset: 0x000407F4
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

		// Token: 0x06000981 RID: 2433 RVA: 0x00042670 File Offset: 0x00040870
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

		// Token: 0x04000347 RID: 839
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000348 RID: 840
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000349 RID: 841
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400034A RID: 842
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400034B RID: 843
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400034C RID: 844
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400034D RID: 845
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400034E RID: 846
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400034F RID: 847
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000350 RID: 848
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000351 RID: 849
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000352 RID: 850
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000353 RID: 851
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000354 RID: 852
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000355 RID: 853
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04000356 RID: 854
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x04000357 RID: 855
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000358 RID: 856
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000359 RID: 857
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400035A RID: 858
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400035B RID: 859
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400035C RID: 860
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400035D RID: 861
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400035E RID: 862
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400035F RID: 863
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000360 RID: 864
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04000361 RID: 865
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04000362 RID: 866
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04000363 RID: 867
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04000364 RID: 868
		private Table <<EMPTY_NAME>>;
	}
}
