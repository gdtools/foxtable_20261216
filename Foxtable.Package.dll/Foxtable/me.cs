using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000344 RID: 836
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class me : Form
	{
		// Token: 0x0600323B RID: 12859 RVA: 0x001466C0 File Offset: 0x001448C0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O00.Oo. != null)
				{
					this.O00.Oo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600323C RID: 12860 RVA: 0x00146700 File Offset: 0x00144900
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O00.Oo. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(me));
			this.OO_OO0_o.o.(new C1Button());
			this.oOoo.o0_0.(new C1FlexGrid());
			this.o._Ooo_O0o00O_.(new ContextMenuStrip(this.O00.Oo.));
			this.OO_._0.(new ToolStripMenuItem());
			this.O.OOo00o__o.(new ToolStripMenuItem());
			this.O__oO0OO_O_._O.(new ToolStripMenuItem());
			this.oOoo.o0_0.(new ToolStripMenuItem());
			this.Oo_00oO.o00_o0.(new C1Button());
			this.O0.__0_.(new C1Button());
			this.oO.O0_o_OO.(new C1Button());
			this.OO.O00O00.(new C1Button());
			this.ooOo.0_.(new C1TextBox());
			this.oOoo.o0_0.(new Label());
			this.o0oO__0oO.0O.(new C1TextBox());
			this.O__oO0OO_O_._O.(new Label());
			this.oo._0ooO_.(new C1Button());
			this.oOoo.o0_0.(new C1TextBox());
			this.O.OOo00o__o.(new Label());
			this.OO_._0.(new Label());
			this.o.00_0_00_O_o.(new Label());
			this.o_0O.O.(new C1FlexGrid());
			this.oO_o0.Oo__o__O.(new Label());
			this.oOOOo.o.(new C1FlexGrid());
			this.OO__.OOoo0__.(new C1CheckBox());
			this.o.0Ooo0.(new C1CheckBox());
			this.OooOOO_oo.o0.(new C1CheckBox());
			this.o._Ooo_O0o00O_.(new GroupBox());
			this.OO.O00O00.(new C1CheckBox());
			this.OO00o_._Oo00__.(new C1CheckBox());
			this.oooO_0__O.0O00.(new C1CheckBox());
			this.OO.Oo.(new C1CheckBox());
			this.O000O_._OO.(new Label());
			this.O_.oo0oO.(new C1TextBox());
			this.o._Ooo_O0o00O_.(new C1NumericEdit());
			this.oOOOo.o.(new C1TextBox());
			this.Oo_.__OO0_.(new Label());
			this.o00.o0o.(new Label());
			this.o._0OOo.(new C1CheckBox());
			this.o_oo00._.(new C1CheckBox());
			((ISupportInitialize)this.Oo.o_o.()).BeginInit();
			((ISupportInitialize)this.oo___.OOo_.()).BeginInit();
			this.oo.OO0Oo__0_O.().SuspendLayout();
			((ISupportInitialize)this.o0__.o_.()).BeginInit();
			((ISupportInitialize)this.oO__0_._0_.()).BeginInit();
			((ISupportInitialize)this.O00_o0Oo___O._.()).BeginInit();
			((ISupportInitialize)this.oOo.0_o0oOoO.()).BeginInit();
			((ISupportInitialize)this.OOoo___.ooO0.()).BeginInit();
			((ISupportInitialize)this.O_0.0O000o0ooo.()).BeginInit();
			((ISupportInitialize)this.O_00_O.__oo.()).BeginInit();
			((ISupportInitialize)this.oO_0_0_.O.()).BeginInit();
			((ISupportInitialize)this.O0OoO._O_.()).BeginInit();
			((ISupportInitialize)this.oO_0_0_.O.()).BeginInit();
			((ISupportInitialize)this.O0OoO._O_.()).BeginInit();
			((ISupportInitialize)this.o_o0_00.OO0.()).BeginInit();
			((ISupportInitialize)this.o0o_00OO_.ooo.()).BeginInit();
			this.oo.OO0Oo__0_O.().SuspendLayout();
			((ISupportInitialize)this.O_00_O.__oo.()).BeginInit();
			((ISupportInitialize)this.O_oO0_.o.()).BeginInit();
			((ISupportInitialize)this.o00o00.Oo0_0_o.()).BeginInit();
			((ISupportInitialize)this.oO__0_._0_.()).BeginInit();
			((ISupportInitialize)this.Oo.o0O.()).BeginInit();
			((ISupportInitialize)this.oo.OO0Oo__0_O.()).BeginInit();
			((ISupportInitialize)this.oo___.OOo_.()).BeginInit();
			((ISupportInitialize)this.Oo.o_o.()).BeginInit();
			((ISupportInitialize)this.oOooO.o.()).BeginInit();
			base.SuspendLayout();
			this.Oo.o_o.().Location = new Point(19, 607);
			this.Oo.o_o.().Margin = new Padding(4, 3, 4, 3);
			this.Oo.o_o.().Name = "btnSave";
			this.Oo.o_o.().Size = new Size(100, 28);
			this.Oo.o_o.().TabIndex = 9;
			this.Oo.o_o.().Text = "保存设置";
			this.Oo.o_o.().UseVisualStyleBackColor = true;
			this.oo___.OOo_.().AllowDelete = true;
			this.oo___.OOo_.().AllowDragging = AllowDraggingEnum.None;
			this.oo___.OOo_.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.oo___.OOo_.().ColumnInfo = componentResourceManager.GetString("TotalGrid.ColumnInfo");
			this.oo___.OOo_.().ContextMenuStrip = this.oo.OO0Oo__0_O.();
			this.oo___.OOo_.().ExtendLastCol = true;
			this.oo___.OOo_.().HighLight = HighLightEnum.WithFocus;
			this.oo___.OOo_.().Location = new Point(21, 345);
			this.oo___.OOo_.().Margin = new Padding(4, 3, 4, 3);
			this.oo___.OOo_.().Name = "TotalGrid";
			this.oo___.OOo_.().Rows.Count = 1;
			this.oo___.OOo_.().Rows.DefaultSize = 19;
			this.oo___.OOo_.().SelectionMode = SelectionModeEnum.Row;
			this.oo___.OOo_.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.oo___.OOo_.().Size = new Size(743, 97);
			this.oo___.OOo_.().TabIndex = 4;
			this.oo.OO0Oo__0_O.().ImageScalingSize = new Size(20, 20);
			this.oo.OO0Oo__0_O.().Items.AddRange(new ToolStripItem[]
			{
				this.OO_O00.00.(),
				this.O0OoO._O_.(),
				this.oo___.OOo_.(),
				this.oO_0_0_.O.()
			});
			this.oo.OO0Oo__0_O.().Name = "ContextMenuStrip1";
			this.oo.OO0Oo__0_O.().Size = new Size(109, 100);
			this.OO_O00.00.().Name = "InsertMenuItem";
			this.OO_O00.00.().Size = new Size(108, 24);
			this.OO_O00.00.().Text = "插入";
			this.O0OoO._O_.().Name = "DeleteMenuItem";
			this.O0OoO._O_.().Size = new Size(108, 24);
			this.O0OoO._O_.().Text = "删除";
			this.oo___.OOo_.().Name = "MoveUpMenuItem";
			this.oo___.OOo_.().Size = new Size(108, 24);
			this.oo___.OOo_.().Text = "上移";
			this.oO_0_0_.O.().Name = "MoveDownMenuItem";
			this.oO_0_0_.O.().Size = new Size(108, 24);
			this.oO_0_0_.O.().Text = "下移";
			this.o0__.o_.().CausesValidation = false;
			this.o0__.o_.().DialogResult = DialogResult.Cancel;
			this.o0__.o_.().Location = new Point(663, 607);
			this.o0__.o_.().Margin = new Padding(4, 3, 4, 3);
			this.o0__.o_.().Name = "btnCancel";
			this.o0__.o_.().Size = new Size(100, 28);
			this.o0__.o_.().TabIndex = 12;
			this.o0__.o_.().Text = "取消";
			this.o0__.o_.().UseVisualStyleBackColor = true;
			this.oO__0_._0_.().Location = new Point(126, 607);
			this.oO__0_._0_.().Margin = new Padding(4, 3, 4, 3);
			this.oO__0_._0_.().Name = "btnList";
			this.oO__0_._0_.().Size = new Size(100, 28);
			this.oO__0_._0_.().TabIndex = 10;
			this.oO__0_._0_.().Text = "设置管理";
			this.oO__0_._0_.().UseVisualStyleBackColor = true;
			this.O00_o0Oo___O._.().Location = new Point(555, 607);
			this.O00_o0Oo___O._.().Margin = new Padding(4, 3, 4, 3);
			this.O00_o0Oo___O._.().Name = "btnOk";
			this.O00_o0Oo___O._.().Size = new Size(100, 28);
			this.O00_o0Oo___O._.().TabIndex = 11;
			this.O00_o0Oo___O._.().Text = "确定";
			this.O00_o0Oo___O._.().UseVisualStyleBackColor = true;
			this.oOo.0_o0oOoO.().Location = new Point(235, 607);
			this.oOo.0_o0oOoO.().Margin = new Padding(4, 3, 4, 3);
			this.oOo.0_o0oOoO.().Name = "btnViewCode";
			this.oOo.0_o0oOoO.().Size = new Size(100, 28);
			this.oOo.0_o0oOoO.().TabIndex = 8;
			this.oOo.0_o0oOoO.().Text = "查看代码";
			this.oOo.0_o0oOoO.().UseVisualStyleBackColor = true;
			this.OOoo___.ooO0.().Location = new Point(301, 15);
			this.OOoo___.ooO0.().Margin = new Padding(4, 3, 4, 3);
			this.OOoo___.ooO0.().Name = "txtCaption";
			this.OOoo___.ooO0.().Size = new Size(461, 23);
			this.OOoo___.ooO0.().TabIndex = 1;
			this.OOoo___.ooO0.().Tag = null;
			this.O0_o.oOOo__.().AutoSize = true;
			this.O0_o.oOOo__.().Location = new Point(247, 20);
			this.O0_o.oOOo__.().Margin = new Padding(4, 0, 4, 0);
			this.O0_o.oOOo__.().Name = "Label5";
			this.O0_o.oOOo__.().Size = new Size(45, 15);
			this.O0_o.oOOo__.().TabIndex = 25;
			this.O0_o.oOOo__.().Text = "标题:";
			this.O_0.0O000o0ooo.().Location = new Point(75, 15);
			this.O_0.0O000o0ooo.().Margin = new Padding(4, 3, 4, 3);
			this.O_0.0O000o0ooo.().Name = "txtName";
			this.O_0.0O000o0ooo.().Size = new Size(133, 23);
			this.O_0.0O000o0ooo.().TabIndex = 0;
			this.O_0.0O000o0ooo.().Tag = null;
			this.o_.0oO0_0__0oO.().AutoSize = true;
			this.o_.0oO0_0__0oO.().Location = new Point(19, 20);
			this.o_.0oO0_0__0oO.().Margin = new Padding(4, 0, 4, 0);
			this.o_.0oO0_0__0oO.().Name = "Label4";
			this.o_.0oO0_0__0oO.().Size = new Size(45, 15);
			this.o_.0oO0_0__0oO.().TabIndex = 23;
			this.o_.0oO0_0__0oO.().Text = "表名:";
			this.O_00_O.__oo.().Location = new Point(715, 569);
			this.O_00_O.__oo.().Margin = new Padding(4, 3, 4, 3);
			this.O_00_O.__oo.().Name = "btnEditExpression";
			this.O_00_O.__oo.().Size = new Size(48, 28);
			this.O_00_O.__oo.().TabIndex = 7;
			this.O_00_O.__oo.().Text = "...";
			this.O_00_O.__oo.().UseVisualStyleBackColor = true;
			this.oO_0_0_.O.().Location = new Point(73, 572);
			this.oO_0_0_.O.().Margin = new Padding(4, 3, 4, 3);
			this.oO_0_0_.O.().Name = "txtFilter";
			this.oO_0_0_.O.().Size = new Size(638, 23);
			this.oO_0_0_.O.().TabIndex = 6;
			this.oO_0_0_.O.().Tag = null;
			this.O.0oooooo.().AutoSize = true;
			this.O.0oooooo.().Location = new Point(19, 576);
			this.O.0oooooo.().Margin = new Padding(4, 0, 4, 0);
			this.O.0oooooo.().Name = "Label3";
			this.O.0oooooo.().Size = new Size(45, 15);
			this.O.0oooooo.().TabIndex = 20;
			this.O.0oooooo.().Text = "条件:";
			this.oO._ooO.().AutoSize = true;
			this.oO._ooO.().Location = new Point(19, 321);
			this.oO._ooO.().Margin = new Padding(4, 0, 4, 0);
			this.oO._ooO.().Name = "Label2";
			this.oO._ooO.().Size = new Size(90, 15);
			this.oO._ooO.().TabIndex = 19;
			this.oO._ooO.().Text = "选择统计列:";
			this.o_000O.0oO_.().AutoSize = true;
			this.o_000O.0oO_.().Location = new Point(19, 60);
			this.o_000O.0oO_.().Margin = new Padding(4, 0, 4, 0);
			this.o_000O.0oO_.().Name = "Label1";
			this.o_000O.0oO_.().Size = new Size(120, 15);
			this.o_000O.0oO_.().TabIndex = 18;
			this.o_000O.0oO_.().Text = "选择水平分组列:";
			this.O0OoO._O_.().AllowDelete = true;
			this.O0OoO._O_.().AllowDragging = AllowDraggingEnum.None;
			this.O0OoO._O_.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.O0OoO._O_.().ColumnInfo = componentResourceManager.GetString("HGroupGrid.ColumnInfo");
			this.O0OoO._O_.().ContextMenuStrip = this.oo.OO0Oo__0_O.();
			this.O0OoO._O_.().ExtendLastCol = true;
			this.O0OoO._O_.().HighLight = HighLightEnum.WithFocus;
			this.O0OoO._O_.().Location = new Point(19, 85);
			this.O0OoO._O_.().Margin = new Padding(4, 3, 4, 3);
			this.O0OoO._O_.().Name = "HGroupGrid";
			this.O0OoO._O_.().Rows.Count = 1;
			this.O0OoO._O_.().Rows.DefaultSize = 19;
			this.O0OoO._O_.().SelectionMode = SelectionModeEnum.Row;
			this.O0OoO._O_.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.O0OoO._O_.().Size = new Size(743, 97);
			this.O0OoO._O_.().TabIndex = 2;
			this.O_oO_O0._.().AutoSize = true;
			this.O_oO_O0._.().Location = new Point(19, 191);
			this.O_oO_O0._.().Margin = new Padding(4, 0, 4, 0);
			this.O_oO_O0._.().Name = "Label10";
			this.O_oO_O0._.().Size = new Size(120, 15);
			this.O_oO_O0._.().TabIndex = 34;
			this.O_oO_O0._.().Text = "选择垂直分组列:";
			this.oO_0_0_.O.().AllowDelete = true;
			this.oO_0_0_.O.().AllowDragging = AllowDraggingEnum.None;
			this.oO_0_0_.O.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.oO_0_0_.O.().ColumnInfo = componentResourceManager.GetString("VGroupGrid.ColumnInfo");
			this.oO_0_0_.O.().ContextMenuStrip = this.oo.OO0Oo__0_O.();
			this.oO_0_0_.O.().ExtendLastCol = true;
			this.oO_0_0_.O.().HighLight = HighLightEnum.WithFocus;
			this.oO_0_0_.O.().Location = new Point(19, 215);
			this.oO_0_0_.O.().Margin = new Padding(4, 3, 4, 3);
			this.oO_0_0_.O.().Name = "VGroupGrid";
			this.oO_0_0_.O.().Rows.Count = 1;
			this.oO_0_0_.O.().Rows.DefaultSize = 19;
			this.oO_0_0_.O.().SelectionMode = SelectionModeEnum.Row;
			this.oO_0_0_.O.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.oO_0_0_.O.().Size = new Size(743, 97);
			this.oO_0_0_.O.().TabIndex = 3;
			this.O0OoO._O_.().AutoSize = true;
			this.O0OoO._O_.().BorderStyle = BorderStyle.None;
			this.O0OoO._O_.().Location = new Point(27, 25);
			this.O0OoO._O_.().Margin = new Padding(4, 3, 4, 3);
			this.O0OoO._O_.().Name = "chkOrderByTotal";
			this.O0OoO._O_.().Size = new Size(224, 19);
			this.O0OoO._O_.().TabIndex = 0;
			this.O0OoO._O_.().Text = "同一统计列的数据排列在一起";
			this.O0OoO._O_.().UseVisualStyleBackColor = true;
			this.O0OoO._O_.().Value = null;
			this.o_o0_00.OO0.().AutoSize = true;
			this.o_o0_00.OO0.().BorderStyle = BorderStyle.None;
			this.o_o0_00.OO0.().Location = new Point(27, 52);
			this.o_o0_00.OO0.().Margin = new Padding(4, 3, 4, 3);
			this.o_o0_00.OO0.().Name = "chkHorizontalTotal";
			this.o_o0_00.OO0.().Size = new Size(149, 19);
			this.o_o0_00.OO0.().TabIndex = 1;
			this.o_o0_00.OO0.().Text = "水平方向自动汇总";
			this.o_o0_00.OO0.().UseVisualStyleBackColor = true;
			this.o_o0_00.OO0.().Value = null;
			this.o0o_00OO_.ooo.().AutoSize = true;
			this.o0o_00OO_.ooo.().BorderStyle = BorderStyle.None;
			this.o0o_00OO_.ooo.().Location = new Point(27, 80);
			this.o0o_00OO_.ooo.().Margin = new Padding(4, 3, 4, 3);
			this.o0o_00OO_.ooo.().Name = "chkVerticalTotal";
			this.o0o_00OO_.ooo.().Size = new Size(149, 19);
			this.o0o_00OO_.ooo.().TabIndex = 2;
			this.o0o_00OO_.ooo.().Text = "垂直方向自动汇总";
			this.o0o_00OO_.ooo.().UseVisualStyleBackColor = true;
			this.o0o_00OO_.ooo.().Value = null;
			this.oo.OO0Oo__0_O.().Controls.Add(this.O_00_O.__oo.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.O_oO0_.o.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.o00o00.Oo0_0_o.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.oO__0_._0_.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.OO_O00.00.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.Oo.o0O.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.oo.OO0Oo__0_O.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.oo___.OOo_.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.OO_OOo.o.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.O0Oo0O.OO.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.Oo.o_o.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.oOooO.o.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.o_o0_00.OO0.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.O0OoO._O_.());
			this.oo.OO0Oo__0_O.().Controls.Add(this.o0o_00OO_.ooo.());
			this.oo.OO0Oo__0_O.().Location = new Point(19, 451);
			this.oo.OO0Oo__0_O.().Margin = new Padding(4, 3, 4, 3);
			this.oo.OO0Oo__0_O.().Name = "GroupBox1";
			this.oo.OO0Oo__0_O.().Padding = new Padding(4, 3, 4, 3);
			this.oo.OO0Oo__0_O.().Size = new Size(741, 112);
			this.oo.OO0Oo__0_O.().TabIndex = 5;
			this.oo.OO0Oo__0_O.().TabStop = false;
			this.oo.OO0Oo__0_O.().Text = "选项";
			this.O_00_O.__oo.().AutoSize = true;
			this.O_00_O.__oo.().BorderStyle = BorderStyle.None;
			this.O_00_O.__oo.().Location = new Point(381, 82);
			this.O_00_O.__oo.().Margin = new Padding(4, 3, 4, 3);
			this.O_00_O.__oo.().Name = "ChkCircleGrowth";
			this.O_00_O.__oo.().Size = new Size(89, 19);
			this.O_00_O.__oo.().TabIndex = 47;
			this.O_00_O.__oo.().Text = "生成环比";
			this.O_00_O.__oo.().UseVisualStyleBackColor = true;
			this.O_00_O.__oo.().Value = null;
			this.O_oO0_.o.().AutoSize = true;
			this.O_oO0_.o.().BorderStyle = BorderStyle.None;
			this.O_oO0_.o.().Location = new Point(275, 82);
			this.O_oO0_.o.().Margin = new Padding(4, 3, 4, 3);
			this.O_oO0_.o.().Name = "chkSameGrowth";
			this.O_oO0_.o.().Size = new Size(89, 19);
			this.O_oO0_.o.().TabIndex = 46;
			this.O_oO0_.o.().Text = "生成同比";
			this.O_oO0_.o.().UseVisualStyleBackColor = true;
			this.O_oO0_.o.().Value = null;
			this.o00o00.Oo0_0_o.().AutoSize = true;
			this.o00o00.Oo0_0_o.().BorderStyle = BorderStyle.None;
			this.o00o00.Oo0_0_o.().Location = new Point(573, 52);
			this.o00o00.Oo0_0_o.().Margin = new Padding(4, 3, 4, 3);
			this.o00o00.Oo0_0_o.().Name = "chkSubtotal";
			this.o00o00.Oo0_0_o.().Size = new Size(149, 19);
			this.o00o00.Oo0_0_o.().TabIndex = 45;
			this.o00o00.Oo0_0_o.().Text = "自动生成汇总模式";
			this.o00o00.Oo0_0_o.().UseVisualStyleBackColor = true;
			this.o00o00.Oo0_0_o.().Value = null;
			this.oO__0_._0_.().AutoSize = true;
			this.oO__0_._0_.().BorderStyle = BorderStyle.None;
			this.oO__0_._0_.().Location = new Point(573, 82);
			this.oO__0_._0_.().Margin = new Padding(4, 3, 4, 3);
			this.oO__0_._0_.().Name = "chkFromServer";
			this.oO__0_._0_.().Size = new Size(149, 19);
			this.oO__0_._0_.().TabIndex = 44;
			this.oO__0_._0_.().Text = "直接统计后台数据";
			this.oO__0_._0_.().UseVisualStyleBackColor = true;
			this.oO__0_._0_.().Value = null;
			this.OO_O00.00.().AutoSize = true;
			this.OO_O00.00.().Location = new Point(573, 27);
			this.OO_O00.00.().Margin = new Padding(4, 0, 4, 0);
			this.OO_O00.00.().Name = "Label8";
			this.OO_O00.00.().Size = new Size(75, 15);
			this.OO_O00.00.().TabIndex = 43;
			this.OO_O00.00.().Text = "小数位数:";
			this.Oo.o0O.().Location = new Point(432, 50);
			this.Oo.o0O.().Margin = new Padding(4, 3, 4, 3);
			this.Oo.o0O.().Name = "txtHorizontalProportionCaption";
			this.Oo.o0O.().Size = new Size(92, 23);
			this.Oo.o0O.().TabIndex = 6;
			this.Oo.o0O.().Tag = null;
			this.oo.OO0Oo__0_O.().DataType = typeof(int);
			this.oo.OO0Oo__0_O.().ImagePadding = new Padding(0);
			this.oo.OO0Oo__0_O.().Location = new Point(660, 22);
			this.oo.OO0Oo__0_O.().Margin = new Padding(4, 3, 4, 3);
			this.oo.OO0Oo__0_O.().Name = "Decimals";
			this.oo.OO0Oo__0_O.().Size = new Size(68, 23);
			this.oo.OO0Oo__0_O.().TabIndex = 42;
			this.oo.OO0Oo__0_O.().Tag = null;
			this.oo.OO0Oo__0_O.().Value = 4;
			this.oo.OO0Oo__0_O.().VisibleButtons = DropDownControlButtonFlags.UpDown;
			this.oo___.OOo_.().Location = new Point(432, 22);
			this.oo___.OOo_.().Margin = new Padding(4, 3, 4, 3);
			this.oo___.OOo_.().Name = "txtVerticalProportionCaption";
			this.oo___.OOo_.().Size = new Size(92, 23);
			this.oo___.OOo_.().TabIndex = 4;
			this.oo___.OOo_.().Tag = null;
			this.OO_OOo.o.().AutoSize = true;
			this.OO_OOo.o.().Location = new Point(379, 55);
			this.OO_OOo.o.().Margin = new Padding(4, 0, 4, 0);
			this.OO_OOo.o.().Name = "Label7";
			this.OO_OOo.o.().Size = new Size(45, 15);
			this.OO_OOo.o.().TabIndex = 41;
			this.OO_OOo.o.().Text = "标题:";
			this.O0Oo0O.OO.().AutoSize = true;
			this.O0Oo0O.OO.().Location = new Point(379, 27);
			this.O0Oo0O.OO.().Margin = new Padding(4, 0, 4, 0);
			this.O0Oo0O.OO.().Name = "Label6";
			this.O0Oo0O.OO.().Size = new Size(45, 15);
			this.O0Oo0O.OO.().TabIndex = 40;
			this.O0Oo0O.OO.().Text = "标题:";
			this.Oo.o_o.().AutoSize = true;
			this.Oo.o_o.().BorderStyle = BorderStyle.None;
			this.Oo.o_o.().Location = new Point(275, 52);
			this.Oo.o_o.().Margin = new Padding(4, 3, 4, 3);
			this.Oo.o_o.().Name = "chkHorizontalProportion";
			this.Oo.o_o.().Size = new Size(89, 19);
			this.Oo.o_o.().TabIndex = 5;
			this.Oo.o_o.().Text = "水平份额";
			this.Oo.o_o.().UseVisualStyleBackColor = true;
			this.Oo.o_o.().Value = null;
			this.oOooO.o.().AutoSize = true;
			this.oOooO.o.().BorderStyle = BorderStyle.None;
			this.oOooO.o.().Location = new Point(275, 23);
			this.oOooO.o.().Margin = new Padding(4, 3, 4, 3);
			this.oOooO.o.().Name = "chkVerticalProportion";
			this.oOooO.o.().Size = new Size(89, 19);
			this.oOooO.o.().TabIndex = 3;
			this.oOooO.o.().Text = "垂直占比";
			this.oOooO.o.().UseVisualStyleBackColor = true;
			this.oOooO.o.().Value = null;
			base.AutoScaleDimensions = new SizeF(8f, 15f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(786, 647);
			base.Controls.Add(this.oo.OO0Oo__0_O.());
			base.Controls.Add(this.O_oO_O0._.());
			base.Controls.Add(this.oO_0_0_.O.());
			base.Controls.Add(this.oo___.OOo_.());
			base.Controls.Add(this.OOoo___.ooO0.());
			base.Controls.Add(this.Oo.o_o.());
			base.Controls.Add(this.o0__.o_.());
			base.Controls.Add(this.O00_o0Oo___O._.());
			base.Controls.Add(this.oO__0_._0_.());
			base.Controls.Add(this.O0_o.oOOo__.());
			base.Controls.Add(this.O_0.0O000o0ooo.());
			base.Controls.Add(this.oOo.0_o0oOoO.());
			base.Controls.Add(this.o_.0oO0_0__0oO.());
			base.Controls.Add(this.o_000O.0oO_.());
			base.Controls.Add(this.O_00_O.__oo.());
			base.Controls.Add(this.oO._ooO.());
			base.Controls.Add(this.O0OoO._O_.());
			base.Controls.Add(this.oO_0_0_.O.());
			base.Controls.Add(this.O.0oooooo.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(4, 3, 4, 3);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O1.o.I11.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "交叉统计";
			((ISupportInitialize)this.Oo.o_o.()).EndInit();
			((ISupportInitialize)this.oo___.OOo_.()).EndInit();
			this.oo.OO0Oo__0_O.().ResumeLayout(false);
			((ISupportInitialize)this.o0__.o_.()).EndInit();
			((ISupportInitialize)this.oO__0_._0_.()).EndInit();
			((ISupportInitialize)this.O00_o0Oo___O._.()).EndInit();
			((ISupportInitialize)this.oOo.0_o0oOoO.()).EndInit();
			((ISupportInitialize)this.OOoo___.ooO0.()).EndInit();
			((ISupportInitialize)this.O_0.0O000o0ooo.()).EndInit();
			((ISupportInitialize)this.O_00_O.__oo.()).EndInit();
			((ISupportInitialize)this.oO_0_0_.O.()).EndInit();
			((ISupportInitialize)this.O0OoO._O_.()).EndInit();
			((ISupportInitialize)this.oO_0_0_.O.()).EndInit();
			((ISupportInitialize)this.O0OoO._O_.()).EndInit();
			((ISupportInitialize)this.o_o0_00.OO0.()).EndInit();
			((ISupportInitialize)this.o0o_00OO_.ooo.()).EndInit();
			this.oo.OO0Oo__0_O.().ResumeLayout(false);
			this.oo.OO0Oo__0_O.().PerformLayout();
			((ISupportInitialize)this.O_00_O.__oo.()).EndInit();
			((ISupportInitialize)this.O_oO0_.o.()).EndInit();
			((ISupportInitialize)this.o00o00.Oo0_0_o.()).EndInit();
			((ISupportInitialize)this.oO__0_._0_.()).EndInit();
			((ISupportInitialize)this.Oo.o0O.()).EndInit();
			((ISupportInitialize)this.oo.OO0Oo__0_O.()).EndInit();
			((ISupportInitialize)this.oo___.OOo_.()).EndInit();
			((ISupportInitialize)this.Oo.o_o.()).EndInit();
			((ISupportInitialize)this.oOooO.o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600323D RID: 12861 RVA: 0x0014825A File Offset: 0x0014645A
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOoO.0o_0.;
		}

		// Token: 0x0600323E RID: 12862 RVA: 0x00148264 File Offset: 0x00146464
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_oOo_.Ooo000O.);
			C1Button oooO.0o_0. = this.OOoO.0o_0.;
			if (oooO.0o_0. != null)
			{
				oooO.0o_0..Click -= value;
			}
			this.OOoO.0o_0. = A_0;
			oooO.0o_0. = this.OOoO.0o_0.;
			if (oooO.0o_0. != null)
			{
				oooO.0o_0..Click += value;
			}
		}

		// Token: 0x0600323F RID: 12863 RVA: 0x001482A7 File Offset: 0x001464A7
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O00.Oo.;
		}

		// Token: 0x06003240 RID: 12864 RVA: 0x001482B0 File Offset: 0x001464B0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.oOOOo.o.);
			RowColEventHandler value2 = new RowColEventHandler(this.O__O__.00OO.);
			C1FlexGrid o00.Oo. = this.O00.Oo.;
			if (o00.Oo. != null)
			{
				o00.Oo..AfterEdit -= value;
				o00.Oo..BeforeEdit -= value2;
			}
			this.O00.Oo. = A_0;
			o00.Oo. = this.O00.Oo.;
			if (o00.Oo. != null)
			{
				o00.Oo..AfterEdit += value;
				o00.Oo..BeforeEdit += value2;
			}
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x0014830E File Offset: 0x0014650E
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOOOo.o.;
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x00148316 File Offset: 0x00146516
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oOOOo.o. = A_0;
		}

		// Token: 0x06003243 RID: 12867 RVA: 0x0014831F File Offset: 0x0014651F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o._o0O0o00o.;
		}

		// Token: 0x06003244 RID: 12868 RVA: 0x00148328 File Offset: 0x00146528
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0__O00.O00_O0.);
			C1Button c1Button = this.o._o0O0o00o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o._o0O0o00o. = A_0;
			c1Button = this.o._o0O0o00o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x0014836B File Offset: 0x0014656B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0oOO.OO.;
		}

		// Token: 0x06003246 RID: 12870 RVA: 0x00148374 File Offset: 0x00146574
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo0o.Ooo.);
			C1Button c1Button = this.oo0oOO.OO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo0oOO.OO. = A_0;
			c1Button = this.oo0oOO.OO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003247 RID: 12871 RVA: 0x001483B7 File Offset: 0x001465B7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0_.o_0_oOO.;
		}

		// Token: 0x06003248 RID: 12872 RVA: 0x001483C0 File Offset: 0x001465C0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO._O0__Oo0o.);
			C1Button c1Button = this.o0_.o_0_oOO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0_.o_0_oOO. = A_0;
			c1Button = this.o0_.o_0_oOO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003249 RID: 12873 RVA: 0x00148403 File Offset: 0x00146603
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O00.Oo.;
		}

		// Token: 0x0600324A RID: 12874 RVA: 0x0014840B File Offset: 0x0014660B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O00.Oo. = A_0;
		}

		// Token: 0x0600324B RID: 12875 RVA: 0x00148414 File Offset: 0x00146614
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o__0OO0o0.__0o.;
		}

		// Token: 0x0600324C RID: 12876 RVA: 0x0014841C File Offset: 0x0014661C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o__0OO0o0.__0o. = A_0;
		}

		// Token: 0x0600324D RID: 12877 RVA: 0x00148425 File Offset: 0x00146625
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0_Oo__O.OO.;
		}

		// Token: 0x0600324E RID: 12878 RVA: 0x00148430 File Offset: 0x00146630
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			CancelEventHandler value = new CancelEventHandler(this.O__O__.00OO.);
			C1TextBox c1TextBox = this.o0_Oo__O.OO.;
			if (c1TextBox != null)
			{
				c1TextBox.Validating -= value;
			}
			this.o0_Oo__O.OO. = A_0;
			c1TextBox = this.o0_Oo__O.OO.;
			if (c1TextBox != null)
			{
				c1TextBox.Validating += value;
			}
		}

		// Token: 0x0600324F RID: 12879 RVA: 0x00148473 File Offset: 0x00146673
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0_0.OOo_.;
		}

		// Token: 0x06003250 RID: 12880 RVA: 0x0014847B File Offset: 0x0014667B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0_0.OOo_. = A_0;
		}

		// Token: 0x06003251 RID: 12881 RVA: 0x00148484 File Offset: 0x00146684
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_oOO.__.;
		}

		// Token: 0x06003252 RID: 12882 RVA: 0x0014848C File Offset: 0x0014668C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooO_o.0o0_.);
			C1Button c1Button = this.oO_oOO.__.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_oOO.__. = A_0;
			c1Button = this.oO_oOO.__.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003253 RID: 12883 RVA: 0x001484CF File Offset: 0x001466CF
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0oo_.0O__.;
		}

		// Token: 0x06003254 RID: 12884 RVA: 0x001484D7 File Offset: 0x001466D7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O0oo_.0O__. = A_0;
		}

		// Token: 0x06003255 RID: 12885 RVA: 0x001484E0 File Offset: 0x001466E0
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o._OOOo00_.;
		}

		// Token: 0x06003256 RID: 12886 RVA: 0x001484E8 File Offset: 0x001466E8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o._OOOo00_. = A_0;
		}

		// Token: 0x06003257 RID: 12887 RVA: 0x001484F1 File Offset: 0x001466F1
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_O_0O_.O0.;
		}

		// Token: 0x06003258 RID: 12888 RVA: 0x001484F9 File Offset: 0x001466F9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_O_0O_.O0. = A_0;
		}

		// Token: 0x06003259 RID: 12889 RVA: 0x00148502 File Offset: 0x00146702
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_00o_o.Oo.;
		}

		// Token: 0x0600325A RID: 12890 RVA: 0x0014850A File Offset: 0x0014670A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_00o_o.Oo. = A_0;
		}

		// Token: 0x0600325B RID: 12891 RVA: 0x00148513 File Offset: 0x00146713
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O0_oooOo.0.;
		}

		// Token: 0x0600325C RID: 12892 RVA: 0x0014851C File Offset: 0x0014671C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.Oo.o0O.);
			RowColEventHandler value2 = new RowColEventHandler(this.OO_OO0_o.o.);
			C1FlexGrid o0_oooOo.0. = this.O0_oooOo.0.;
			if (o0_oooOo.0. != null)
			{
				o0_oooOo.0..AfterEdit -= value;
				o0_oooOo.0..BeforeEdit -= value2;
			}
			this.O0_oooOo.0. = A_0;
			o0_oooOo.0. = this.O0_oooOo.0.;
			if (o0_oooOo.0. != null)
			{
				o0_oooOo.0..AfterEdit += value;
				o0_oooOo.0..BeforeEdit += value2;
			}
		}

		// Token: 0x0600325D RID: 12893 RVA: 0x0014857A File Offset: 0x0014677A
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_.0O0O00_o.;
		}

		// Token: 0x0600325E RID: 12894 RVA: 0x00148582 File Offset: 0x00146782
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_.0O0O00_o. = A_0;
		}

		// Token: 0x0600325F RID: 12895 RVA: 0x0014858B File Offset: 0x0014678B
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O0oo_.0O__.;
		}

		// Token: 0x06003260 RID: 12896 RVA: 0x00148594 File Offset: 0x00146794
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.Oo.o0O.);
			RowColEventHandler value2 = new RowColEventHandler(this.OO_OO0_o.o.);
			C1FlexGrid o0oo_.0O__. = this.O0oo_.0O__.;
			if (o0oo_.0O__. != null)
			{
				o0oo_.0O__..AfterEdit -= value;
				o0oo_.0O__..BeforeEdit -= value2;
			}
			this.O0oo_.0O__. = A_0;
			o0oo_.0O__. = this.O0oo_.0O__.;
			if (o0oo_.0O__. != null)
			{
				o0oo_.0O__..AfterEdit += value;
				o0oo_.0O__..BeforeEdit += value2;
			}
		}

		// Token: 0x06003261 RID: 12897 RVA: 0x001485F2 File Offset: 0x001467F2
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.O0.O00O.;
		}

		// Token: 0x06003262 RID: 12898 RVA: 0x001485FA File Offset: 0x001467FA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.O0.O00O. = A_0;
		}

		// Token: 0x06003263 RID: 12899 RVA: 0x00148604 File Offset: 0x00146804
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O0.O00O.;
		}

		// Token: 0x06003264 RID: 12900 RVA: 0x00148618 File Offset: 0x00146818
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oOoO_O.O00o.);
				ToolStripMenuItem o0.O00O. = this.O0.O00O.;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						o0.O00O..Click += value;
						num = 5;
						continue;
					case 1:
						o0.O00O..Click -= value;
						num = 3;
						continue;
					case 2:
						if (o0.O00O. != null)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						goto IL_62;
					case 4:
						if (true)
						{
						}
						if (o0.O00O. != null)
						{
							num = 1;
							continue;
						}
						goto IL_62;
					case 5:
						return;
					}
					break;
					IL_62:
					this.O0.O00O. = A_0;
					o0.O00O. = this.O0.O00O.;
					num = 2;
				}
			}
		}

		// Token: 0x06003265 RID: 12901 RVA: 0x001486C4 File Offset: 0x001468C4
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O0_0.OOo_.;
		}

		// Token: 0x06003266 RID: 12902 RVA: 0x001486D8 File Offset: 0x001468D8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O00_.o_O_O_ooO.);
				ToolStripMenuItem o0_0.OOo_. = this.O0_0.OOo_.;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_62;
					case 1:
						o0_0.OOo_..Click -= value;
						num = 0;
						continue;
					case 2:
						return;
					case 3:
						o0_0.OOo_..Click += value;
						num = 2;
						continue;
					case 4:
						if (o0_0.OOo_. != null)
						{
							num = 3;
							continue;
						}
						return;
					case 5:
						if (o0_0.OOo_. != null)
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
					this.O0_0.OOo_. = A_0;
					o0_0.OOo_. = this.O0_0.OOo_.;
					num = 4;
				}
			}
		}

		// Token: 0x06003267 RID: 12903 RVA: 0x00148784 File Offset: 0x00146984
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.o._OOOo00_.;
		}

		// Token: 0x06003268 RID: 12904 RVA: 0x00148798 File Offset: 0x00146998
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oOoo0__Oo0o.0.);
				ToolStripMenuItem toolStripMenuItem = this.o._OOOo00_.;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (toolStripMenuItem != null)
						{
							num = 2;
							continue;
						}
						goto IL_5A;
					case 1:
						if (toolStripMenuItem != null)
						{
							num = 4;
							continue;
						}
						return;
					case 2:
						if (true)
						{
						}
						toolStripMenuItem.Click -= value;
						num = 5;
						continue;
					case 3:
						return;
					case 4:
						toolStripMenuItem.Click += value;
						num = 3;
						continue;
					case 5:
						goto IL_5A;
					}
					break;
					IL_5A:
					this.o._OOOo00_. = A_0;
					toolStripMenuItem = this.o._OOOo00_.;
					num = 1;
				}
			}
		}

		// Token: 0x06003269 RID: 12905 RVA: 0x00148840 File Offset: 0x00146A40
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.OOO.oOo_o00__0.;
		}

		// Token: 0x0600326A RID: 12906 RVA: 0x00148854 File Offset: 0x00146A54
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oo._0ooO_.);
				ToolStripMenuItem ooo.oOo_o00__0. = this.OOO.oOo_o00__0.;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						ooo.oOo_o00__0..Click += value;
						num = 3;
						continue;
					case 1:
						if (true)
						{
						}
						ooo.oOo_o00__0..Click -= value;
						num = 5;
						continue;
					case 2:
						if (ooo.oOo_o00__0. != null)
						{
							num = 1;
							continue;
						}
						goto IL_5A;
					case 3:
						return;
					case 4:
						if (ooo.oOo_o00__0. != null)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						goto IL_5A;
					}
					break;
					IL_5A:
					this.OOO.oOo_o00__0. = A_0;
					ooo.oOo_o00__0. = this.OOO.oOo_o00__0.;
					num = 4;
				}
			}
		}

		// Token: 0x0600326B RID: 12907 RVA: 0x001488FA File Offset: 0x00146AFA
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.OOoO.0o_0.;
		}

		// Token: 0x0600326C RID: 12908 RVA: 0x00148902 File Offset: 0x00146B02
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.OOoO.0o_0. = A_0;
		}

		// Token: 0x0600326D RID: 12909 RVA: 0x0014890B File Offset: 0x00146B0B
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.OoOO_O_0.O0.;
		}

		// Token: 0x0600326E RID: 12910 RVA: 0x00148913 File Offset: 0x00146B13
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.OoOO_O_0.O0. = A_0;
		}

		// Token: 0x0600326F RID: 12911 RVA: 0x0014891C File Offset: 0x00146B1C
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O_.o__OO0__.;
		}

		// Token: 0x06003270 RID: 12912 RVA: 0x00148924 File Offset: 0x00146B24
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O_.o__OO0__. = A_0;
		}

		// Token: 0x06003271 RID: 12913 RVA: 0x0014892D File Offset: 0x00146B2D
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.O0.O00O.;
		}

		// Token: 0x06003272 RID: 12914 RVA: 0x00148935 File Offset: 0x00146B35
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.O0.O00O. = A_0;
		}

		// Token: 0x06003273 RID: 12915 RVA: 0x0014893E File Offset: 0x00146B3E
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oo0oOO.OO.;
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x00148946 File Offset: 0x00146B46
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.oo0oOO.OO. = A_0;
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x0014894F File Offset: 0x00146B4F
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O_00o_o.Oo.;
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x00148957 File Offset: 0x00146B57
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O_00o_o.Oo. = A_0;
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x00148960 File Offset: 0x00146B60
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OoO_00O.0_0_.;
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x00148968 File Offset: 0x00146B68
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OoO_00O.0_0_. = A_0;
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x00148971 File Offset: 0x00146B71
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO.O_00.;
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x00148979 File Offset: 0x00146B79
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO.O_00. = A_0;
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x00148982 File Offset: 0x00146B82
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o.OoOo0_o0.;
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x0014898A File Offset: 0x00146B8A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o.OoOo0_o0. = A_0;
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x00148993 File Offset: 0x00146B93
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_oOOOo0.O.;
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x0014899B File Offset: 0x00146B9B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_oOOOo0.O. = A_0;
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x001489A4 File Offset: 0x00146BA4
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo_O.0ooOO0.;
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x001489AC File Offset: 0x00146BAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo_O.0ooOO0. = A_0;
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x001489B5 File Offset: 0x00146BB5
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.O0.O00O.;
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x001489BD File Offset: 0x00146BBD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.O0.O00O. = A_0;
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x001489C6 File Offset: 0x00146BC6
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O._oOoo.;
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x001489D0 File Offset: 0x00146BD0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.oo0__.O.);
			C1CheckBox o._oOoo. = this.O._oOoo.;
			if (o._oOoo. != null)
			{
				o._oOoo..CheckedChanged -= value;
			}
			this.O._oOoo. = A_0;
			o._oOoo. = this.O._oOoo.;
			if (o._oOoo. != null)
			{
				o._oOoo..CheckedChanged += value;
			}
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x00148A13 File Offset: 0x00146C13
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O__OO00__0.0.;
		}

		// Token: 0x06003286 RID: 12934 RVA: 0x00148A1B File Offset: 0x00146C1B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O__OO00__0.0. = A_0;
		}

		// Token: 0x06003287 RID: 12935 RVA: 0x00148A24 File Offset: 0x00146C24
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.OOO0O_OO.o0.;
		}

		// Token: 0x06003288 RID: 12936 RVA: 0x00148A2C File Offset: 0x00146C2C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.OOO0O_OO.o0. = A_0;
		}

		// Token: 0x06003289 RID: 12937 RVA: 0x00148A35 File Offset: 0x00146C35
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o_O.o00o.;
		}

		// Token: 0x0600328A RID: 12938 RVA: 0x00148A3D File Offset: 0x00146C3D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o_O.o00o. = A_0;
		}

		// Token: 0x0600328B RID: 12939 RVA: 0x00148A48 File Offset: 0x00146C48
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				C1FlexGrid c1FlexGrid = (C1FlexGrid)A_0;
				IL_10:
				num2 = 3;
				if (Operators.CompareString(c1FlexGrid.Cols[A_1.Col].Name, "Name", true) != 0)
				{
					goto IL_186;
				}
				IL_38:
				num2 = 4;
				if (c1FlexGrid.GetData(A_1.Row, "Name") == null)
				{
					goto IL_266;
				}
				IL_50:
				num2 = 6;
				string text = c1FlexGrid.GetData(A_1.Row, "Name").ToString();
				IL_6A:
				num2 = 7;
				if (Operators.CompareString(text, "", true) == 0)
				{
					goto IL_266;
				}
				IL_7E:
				num2 = 9;
				if (this.O00.Oo..DataTable.DataCols[text].IsDate)
				{
					goto IL_F4;
				}
				IL_9F:
				num2 = 10;
				c1FlexGrid[A_1.Row, "DateGroup"] = null;
				IL_B4:
				num2 = 11;
				if (c1FlexGrid != this.oO_0_0_.O.())
				{
					goto IL_DA;
				}
				IL_C0:
				num2 = 12;
				c1FlexGrid[A_1.Row, "Pattern"] = null;
				goto IL_186;
				IL_DA:
				num2 = 14;
				c1FlexGrid[A_1.Row, "NewName"] = null;
				goto IL_186;
				IL_F4:
				num2 = 16;
				if (c1FlexGrid[A_1.Row, "DateGroup"] != null)
				{
					goto IL_186;
				}
				IL_10A:
				num2 = 17;
				c1FlexGrid[A_1.Row, "DateGroup"] = DateGroupEnum.Month;
				IL_124:
				num2 = 18;
				if (c1FlexGrid != this.O0OoO._O_.())
				{
					goto IL_157;
				}
				IL_130:
				num2 = 19;
				c1FlexGrid[A_1.Row, "NewName"] = c1FlexGrid.GetDataDisplay(A_1.Row, "DateGroup");
				goto IL_186;
				IL_157:
				num2 = 21;
				c1FlexGrid[A_1.Row, "Pattern"] = "{0}" + c1FlexGrid.GetDataDisplay(A_1.Row, "DateGroup");
				IL_186:
				num2 = 22;
				if (Operators.CompareString(c1FlexGrid.Cols[A_1.Col].Name, "DateGroup", true) != 0)
				{
					goto IL_266;
				}
				IL_1AF:
				num2 = 23;
				if (Conversions.ToInteger(c1FlexGrid[A_1.Row, "DateGroup"]) == 0)
				{
					goto IL_22E;
				}
				IL_1CA:
				num2 = 24;
				if (c1FlexGrid != this.O0OoO._O_.())
				{
					goto IL_1FD;
				}
				IL_1D6:
				num2 = 25;
				c1FlexGrid[A_1.Row, "NewName"] = c1FlexGrid.GetDataDisplay(A_1.Row, "DateGroup");
				goto IL_266;
				IL_1FD:
				num2 = 27;
				c1FlexGrid[A_1.Row, "Pattern"] = "{0}" + c1FlexGrid.GetDataDisplay(A_1.Row, "DateGroup");
				goto IL_266;
				IL_22E:
				num2 = 29;
				if (c1FlexGrid != this.O0OoO._O_.())
				{
					goto IL_251;
				}
				IL_23A:
				num2 = 30;
				c1FlexGrid[A_1.Row, "NewName"] = null;
				goto IL_266;
				IL_251:
				num2 = 32;
				c1FlexGrid[A_1.Row, "Pattern"] = null;
				IL_266:
				goto IL_33C;
				IL_26B:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_2FD:
				goto IL_331;
				IL_2FF:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_30F:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_2FF;
			}
			IL_331:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_33C:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600328C RID: 12940 RVA: 0x00148DB8 File Offset: 0x00146FB8
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row > 0)
			{
				C1FlexGrid c1FlexGrid = (C1FlexGrid)A_0;
				if (Operators.CompareString(c1FlexGrid.Cols[A_1.Col].Name, "DateGroup", true) == 0)
				{
					if (c1FlexGrid.GetData(A_1.Row, "Name") == null)
					{
						A_1.Cancel = true;
						return;
					}
					string text = c1FlexGrid.GetData(A_1.Row, "Name").ToString();
					if (Operators.CompareString(text, "", true) == 0 || !this.O00.Oo..DataTable.DataCols[text].IsDate)
					{
						A_1.Cancel = true;
					}
				}
			}
		}

		// Token: 0x0600328D RID: 12941 RVA: 0x00148E60 File Offset: 0x00147060
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (Operators.CompareString(this.oo___.OOo_.().Cols[A_1.Col].Name, "Name", true) == 0 && this.oo___.OOo_.().GetData(A_1.Row, "Name") != null)
			{
				string text = this.oo___.OOo_.().GetData(A_1.Row, "Name").ToString();
				if (Operators.CompareString(text, "", true) != 0)
				{
					if (!this.O00.Oo..DataTable.DataCols[text].IsNumeric)
					{
						this.oo___.OOo_.()[A_1.Row, "Aggregate"] = AggregateEnum.Count;
						return;
					}
					if (this.oo___.OOo_.()[A_1.Row, "Aggregate"] == null)
					{
						this.oo___.OOo_.()[A_1.Row, "Aggregate"] = AggregateEnum.Sum;
					}
				}
			}
		}

		// Token: 0x0600328E RID: 12942 RVA: 0x00148F4C File Offset: 0x0014714C
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row > 0 && Operators.CompareString(this.oo___.OOo_.().Cols[A_1.Col].Name, "Aggregate", true) == 0)
			{
				if (this.oo___.OOo_.().GetData(A_1.Row, "Name") == null)
				{
					A_1.Cancel = true;
					return;
				}
				string text = this.oo___.OOo_.().GetData(A_1.Row, "Name").ToString();
				if (Operators.CompareString(text, "", true) == 0 || !this.O00.Oo..DataTable.DataCols[text].IsNumeric)
				{
					A_1.Cancel = true;
				}
			}
		}

		// Token: 0x0600328F RID: 12943 RVA: 0x00148FFC File Offset: 0x001471FC
		private CrossTableBuilder <<EMPTY_NAME>>()
		{
			int num;
			CrossTableBuilder result;
			int num7;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string text = OooOOoOOo.o0oo.0O00_o.(this.O00.Oo., this.oO__0_._0_.().Checked);
				IL_21:
				num2 = 3;
				if (Operators.CompareString(this.O_0.0O000o0ooo.().Text.Trim(), "", true) != 0)
				{
					goto IL_5E;
				}
				IL_40:
				num2 = 4;
				MessageBox.Show("请输入表名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_55:
				num2 = 5;
				result = null;
				goto IL_6C2;
				IL_5E:
				num2 = 6;
				if (Operators.CompareString(this.oO_0_0_.O.().Text.Trim(), "", true) <= 0)
				{
					goto IL_C6;
				}
				IL_7E:
				num2 = 7;
				if (Operators.CompareString(text, "", true) != 0)
				{
					goto IL_A5;
				}
				IL_8F:
				num2 = 8;
				text = this.oO_0_0_.O.().Text.Trim();
				goto IL_C6;
				IL_A5:
				num2 = 10;
				text = text + " And " + this.oO_0_0_.O.().Text.Trim();
				IL_C6:
				num2 = 11;
				CrossTableBuilder crossTableBuilder = new CrossTableBuilder(this.O_0.0O000o0ooo.().Text, this.O00.Oo..DataTable, text);
				IL_E8:
				num2 = 12;
				crossTableBuilder.Caption = this.OOoo___.ooO0.().Text;
				IL_FD:
				num2 = 13;
				int @fixed = this.O0OoO._O_.().Rows.Fixed;
				int num3 = this.O0OoO._O_.().Rows.Count - 2;
				for (int i = @fixed; i <= num3; i++)
				{
					IL_12B:
					num2 = 14;
					if (this.O0OoO._O_.().GetData(i, "Name") != null)
					{
						IL_145:
						num2 = 15;
						GroupOn groupOn = new GroupOn();
						IL_14F:
						num2 = 16;
						groupOn.Name = this.O0OoO._O_.()[i, "Name"].ToString();
						IL_170:
						num2 = 17;
						if (this.O0OoO._O_.()[i, "DateGroup"] != null)
						{
							IL_187:
							num2 = 18;
							groupOn.DateGroup = (DateGroupEnum)Conversions.ToInteger(this.O0OoO._O_.()[i, "DateGroup"]);
						}
						IL_1A8:
						num2 = 19;
						if (this.O0OoO._O_.()[i, "NewName"] != null)
						{
							IL_1BF:
							num2 = 20;
							groupOn.NewName = this.O0OoO._O_.()[i, "NewName"].ToString();
						}
						IL_1E0:
						num2 = 21;
						if (this.O0OoO._O_.()[i, "NewCaption"] != null)
						{
							IL_1F7:
							num2 = 22;
							groupOn.NewCaption = this.O0OoO._O_.()[i, "NewCaption"].ToString();
						}
						IL_218:
						num2 = 23;
						crossTableBuilder.HGroups.Add(groupOn);
					}
					IL_229:
					num2 = 24;
				}
				IL_23B:
				num2 = 25;
				int fixed2 = this.oO_0_0_.O.().Rows.Fixed;
				int num4 = this.oO_0_0_.O.().Rows.Count - 2;
				for (int j = fixed2; j <= num4; j++)
				{
					IL_269:
					num2 = 26;
					if (this.oO_0_0_.O.().GetData(j, "Name") != null)
					{
						IL_283:
						num2 = 27;
						CrossGroupOn crossGroupOn = new CrossGroupOn();
						IL_28D:
						num2 = 28;
						crossGroupOn.Name = this.oO_0_0_.O.()[j, "Name"].ToString();
						IL_2AE:
						num2 = 29;
						if (this.oO_0_0_.O.()[j, "DateGroup"] != null)
						{
							IL_2C5:
							num2 = 30;
							crossGroupOn.DateGroup = (DateGroupEnum)Conversions.ToInteger(this.oO_0_0_.O.()[j, "DateGroup"]);
						}
						IL_2E6:
						num2 = 31;
						if (this.oO_0_0_.O.()[j, "Pattern"] != null)
						{
							IL_2FD:
							num2 = 32;
							crossGroupOn.Pattern = this.oO_0_0_.O.()[j, "Pattern"].ToString();
						}
						IL_31E:
						num2 = 33;
						crossTableBuilder.VGroups.Add(crossGroupOn);
					}
					IL_32F:
					num2 = 34;
				}
				IL_341:
				num2 = 35;
				int fixed3 = this.oo___.OOo_.().Rows.Fixed;
				int num5 = this.oo___.OOo_.().Rows.Count - 2;
				for (int k = fixed3; k <= num5; k++)
				{
					IL_36F:
					num2 = 36;
					if (this.oo___.OOo_.().GetData(k, "Name") != null)
					{
						IL_389:
						num2 = 37;
						CrossTotalOn crossTotalOn = new CrossTotalOn(false);
						IL_394:
						num2 = 38;
						crossTotalOn.Name = this.oo___.OOo_.()[k, "Name"].ToString();
						IL_3B5:
						num2 = 39;
						if (this.oo___.OOo_.()[k, "Aggregate"] != null)
						{
							IL_3CC:
							num2 = 40;
							crossTotalOn.Aggregate = (AggregateEnum)Conversions.ToInteger(this.oo___.OOo_.()[k, "Aggregate"]);
						}
						IL_3ED:
						num2 = 41;
						if (this.oo___.OOo_.()[k, "NewCaption"] != null)
						{
							IL_404:
							num2 = 42;
							crossTotalOn.Caption = this.oo___.OOo_.()[k, "NewCaption"].ToString();
						}
						IL_425:
						num2 = 43;
						crossTotalOn.upto = (this.oo___.OOo_.().GetCellCheck(k, this.oo___.OOo_.().Cols["upto"].Index) == CheckEnum.Checked);
						IL_459:
						num2 = 44;
						crossTableBuilder.Totals.Add(crossTotalOn);
					}
					IL_46A:
					num2 = 45;
				}
				IL_47C:
				num2 = 46;
				crossTableBuilder.OrderByTotal = this.O0OoO._O_.().Checked;
				IL_491:
				num2 = 47;
				crossTableBuilder.HorizontalTotal = this.o_o0_00.OO0.().Checked;
				IL_4A6:
				num2 = 48;
				crossTableBuilder.VerticalTotal = this.o0o_00OO_.ooo.().Checked;
				IL_4BB:
				num2 = 49;
				crossTableBuilder.HorizontalProportionCaption = this.Oo.o0O.().Text;
				IL_4D0:
				num2 = 50;
				crossTableBuilder.HorizontalProportion = this.Oo.o_o.().Checked;
				IL_4E5:
				num2 = 51;
				crossTableBuilder.VerticalProportionCaption = this.oo___.OOo_.().Text;
				IL_4FA:
				num2 = 52;
				crossTableBuilder.VerticalProportion = this.oOooO.o.().Checked;
				IL_50F:
				num2 = 53;
				crossTableBuilder.SamePeriodGrowth = this.O_oO0_.o.().Checked;
				IL_524:
				num2 = 54;
				crossTableBuilder.CircleGrowth = this.O_00_O.__oo.().Checked;
				IL_539:
				num2 = 55;
				crossTableBuilder.Decimals = Conversions.ToInteger(this.oo.OO0Oo__0_O.().Value);
				IL_553:
				num2 = 56;
				crossTableBuilder.FromServer = this.oO__0_._0_.().Checked;
				IL_568:
				num2 = 57;
				if (this.O00.Oo..OO_OoOO.O0o_. == null || this.O00.Oo..OO_OoOO.O0o_..FindForm() != Main.O0.oOO00. || Operators.CompareString(this.O00.Oo..DataTable.LoadTop, "", true) <= 0 || !this.O00.Oo..AllowBackEndFilter)
				{
					goto IL_68D;
				}
				IL_5C6:
				num2 = 58;
				crossTableBuilder.FromServer = true;
				IL_5D1:
				num2 = 59;
				if (!this.oO__0_._0_.().Checked)
				{
					goto IL_5EE;
				}
				IL_5E1:
				num2 = 60;
				crossTableBuilder.FromAll = true;
				goto IL_608;
				IL_5EE:
				num2 = 62;
				crossTableBuilder.Filter = this.O00.Oo..DataTable.LoadFilter;
				IL_608:
				num2 = 63;
				if (Operators.CompareString(this.oO_0_0_.O.().Text.Trim(), "", true) <= 0)
				{
					goto IL_68D;
				}
				IL_629:
				num2 = 64;
				if (Operators.CompareString(crossTableBuilder.Filter, "", true) <= 0)
				{
					goto IL_673;
				}
				IL_641:
				num2 = 65;
				crossTableBuilder.Filter = crossTableBuilder.Filter + " And (" + this.oO_0_0_.O.().Text.Trim() + ")";
				goto IL_68D;
				IL_673:
				num2 = 67;
				crossTableBuilder.Filter = this.oO_0_0_.O.().Text.Trim();
				IL_68D:
				num2 = 68;
				crossTableBuilder.Subtotal = this.o00o00.Oo0_0_o.().Checked;
				IL_6A2:
				num2 = 69;
				crossTableBuilder.ExtendFilter = this.oO_0_0_.O.().Text.Trim();
				IL_6BC:
				num2 = 70;
				result = crossTableBuilder;
				IL_6C2:
				goto IL_830;
				IL_6C7:
				int num6 = num7 + 1;
				num7 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num6);
				IL_7F1:
				goto IL_825;
				IL_7F3:
				num7 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_803:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num7 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_7F3;
			}
			IL_825:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_830:
			if (num7 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06003290 RID: 12944 RVA: 0x00149860 File Offset: 0x00147A60
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			CrossTableBuilder crossTableBuilder = this.O0Oo.___.();
			if (crossTableBuilder != null && crossTableBuilder.HGroups.Count > 0 && crossTableBuilder.VGroups.Count > 0 && crossTableBuilder.Totals.Count > 0)
			{
				crossTableBuilder.Build();
				crossTableBuilder.FromServer = this.oO__0_._0_.().Checked;
				this.O00.Oo..O__oO.00_o. = crossTableBuilder;
				if (OO_00oOO.Tables.get_Contains(crossTableBuilder.TableName))
				{
					OO_00oOO.MainTable = OO_00oOO.Tables[crossTableBuilder.TableName];
				}
				base.DialogResult = DialogResult.OK;
				this.O00.Oo..NeedSaveSetting = true;
				this.O00.Oo..O.O0_00o.(true);
			}
		}

		// Token: 0x06003291 RID: 12945 RVA: 0x00149914 File Offset: 0x00147B14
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

		// Token: 0x06003292 RID: 12946 RVA: 0x00149980 File Offset: 0x00147B80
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

		// Token: 0x06003293 RID: 12947 RVA: 0x001499D8 File Offset: 0x00147BD8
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

		// Token: 0x06003294 RID: 12948 RVA: 0x00149A31 File Offset: 0x00147C31
		private void <<EMPTY_NAME>>(object A_0, CancelEventArgs A_1)
		{
			if (Operators.CompareString(this.O_0.0O000o0ooo.().Text, "", true) > 0 && !O__OO0__O.O0O0.o_.(this.O_0.0O000o0ooo.().Text))
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x06003295 RID: 12949 RVA: 0x00149A68 File Offset: 0x00147C68
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			CrossTableBuilder crossTableBuilder = this.O0Oo.___.();
			if (crossTableBuilder != null && crossTableBuilder.HGroups.Count > 0 && crossTableBuilder.VGroups.Count > 0 && crossTableBuilder.Totals.Count > 0)
			{
				CrossTableProperty a_ = new CrossTableProperty(crossTableBuilder);
				new O\u3002\u3000\u3002\u3002\u3000(this.O00.Oo., O__OO0__O.O.__.(a_, false, '\v', false), ExtendTablePropertyTypeEnum.CrossTable).ShowDialog();
			}
		}

		// Token: 0x06003296 RID: 12950 RVA: 0x00149ACC File Offset: 0x00147CCC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new O\u3002\u3000\u3000\u3000\u30020\u3002\u3000\u3000\u3002\u3000\u3002(this.O00.Oo., ExtendTablePropertyTypeEnum.CrossTable).ShowDialog();
		}

		// Token: 0x06003297 RID: 12951 RVA: 0x00149AE0 File Offset: 0x00147CE0
		public me(bool A_0) : this(A_0, OO_00oOO.CurrentTable)
		{
		}

		// Token: 0x06003298 RID: 12952 RVA: 0x00149AF0 File Offset: 0x00147CF0
		public me(bool A_0, Table A_1)
		{
			base.Activated += this.o_.0Oo_O.;
			base.Load += this.O0Oo.___.;
			base.FormClosed += this.O0Oo.___.;
			int num2;
			int num5;
			object obj;
			try
			{
				IL_3C:
				int num = 1;
				this.Oo_00oO.o00_o0.();
				IL_44:
				num = 2;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_5B:
				num = 3;
				C1FlexGrid[] array = new C1FlexGrid[]
				{
					this.oo___.OOo_.(),
					this.O0OoO._O_.(),
					this.oO_0_0_.O.()
				};
				IL_7F:
				num = 4;
				foreach (C1FlexGrid c1FlexGrid in array)
				{
					IL_90:
					num = 5;
					c1FlexGrid.Styles.SelectedColumnHeader.Clear();
					IL_A3:
					num = 6;
					c1FlexGrid.Styles.Alternate.Clear();
					IL_B6:
					num = 7;
					c1FlexGrid.Styles.Focus.Clear();
					IL_C9:
					num = 8;
					c1FlexGrid.Styles.Focus.MergeWith(c1FlexGrid.Styles.Normal);
					IL_E8:
					num = 9;
					c1FlexGrid.FocusRect = FocusRectEnum.Solid;
					IL_F3:
					num = 10;
					c1FlexGrid.AllowSorting = AllowSortingEnum.None;
					IL_FE:
					num = 11;
				}
				IL_112:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_119:
				num = 13;
				this.O00.Oo. = A_1;
				IL_123:
				num = 14;
				ListDictionary listDictionary = new ListDictionary();
				IL_12D:
				num = 15;
				ListDictionary listDictionary2 = new ListDictionary();
				IL_137:
				num = 16;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				IL_141:
				num = 17;
				IEnumerator<Col> enumerator = A_1.Cols.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Col col = enumerator.Current;
					IL_15C:
					num = 18;
					dictionary.Add(col.Name, col.Caption);
					IL_174:
					num = 19;
				}
				IL_180:
				num = 20;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_18E:
				num = 21;
				this.O0OoO._O_.().Cols["Name"].DataMap = dictionary;
				IL_1AD:
				num = 22;
				this.oO_0_0_.O.().Cols["Name"].DataMap = dictionary;
				IL_1CC:
				num = 23;
				this.oo___.OOo_.().Cols["Name"].DataMap = dictionary;
				IL_1EB:
				num = 24;
				listDictionary.Add(AggregateEnum.Sum, "累计值");
				IL_200:
				num = 25;
				listDictionary.Add(AggregateEnum.Average, "平均值");
				IL_215:
				num = 26;
				listDictionary.Add(AggregateEnum.Count, "记录数");
				IL_22A:
				num = 27;
				listDictionary.Add(AggregateEnum.Max, "最大值");
				IL_23F:
				num = 28;
				listDictionary.Add(AggregateEnum.Min, "最小值");
				IL_254:
				num = 29;
				this.oo___.OOo_.().Cols["Aggregate"].DataMap = listDictionary;
				IL_273:
				num = 30;
				listDictionary2.Add(DateGroupEnum.Month, "月");
				IL_288:
				num = 31;
				listDictionary2.Add(DateGroupEnum.Quarter, "季");
				IL_29D:
				num = 32;
				listDictionary2.Add(DateGroupEnum.Year, "年");
				IL_2B2:
				num = 33;
				listDictionary2.Add(DateGroupEnum.Week, "周");
				IL_2C7:
				num = 34;
				listDictionary2.Add(DateGroupEnum.Day, "日");
				IL_2DC:
				num = 35;
				listDictionary2.Add(DateGroupEnum.Hour, "时");
				IL_2F1:
				num = 36;
				listDictionary2.Add(DateGroupEnum.Minute, "分");
				IL_306:
				num = 37;
				listDictionary2.Add(DateGroupEnum.Second, "秒");
				IL_31B:
				num = 38;
				listDictionary2.Add(DateGroupEnum.DayOfWeek, "周日");
				IL_331:
				num = 39;
				listDictionary2.Add(DateGroupEnum.DayOfYear, "年日");
				IL_347:
				num = 40;
				listDictionary2.Add(DateGroupEnum.None, "无");
				IL_35C:
				num = 41;
				this.O0OoO._O_.().Cols["DateGroup"].DataMap = listDictionary2;
				IL_37B:
				num = 42;
				this.oO_0_0_.O.().Cols["DateGroup"].DataMap = listDictionary2;
				bool flag;
				int num3;
				do
				{
					IL_39A:
					num = 44;
					flag = false;
					IL_3A0:
					num = 45;
					num3++;
					IL_3A9:
					num = 46;
					string right = "统计表" + Conversions.ToString(num3);
					IL_3BF:
					num = 47;
					IEnumerator<DataTable> enumerator2 = OO_00oOO.DataTables.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						DataTable dataTable = enumerator2.Current;
						IL_3D9:
						num = 48;
						if (Operators.CompareString(dataTable.Name, right, true) == 0)
						{
							IL_3ED:
							num = 49;
							flag = true;
							break;
						}
						IL_3F5:
						num = 51;
					}
					IL_401:
					num = 52;
					if (enumerator2 != null)
					{
						enumerator2.Dispose();
					}
					IL_40F:
					num = 53;
				}
				while (flag);
				IL_416:
				num = 54;
				this.O_0.0O000o0ooo.().Value = "统计表" + Conversions.ToString(num3);
				IL_435:
				num = 55;
				if (A_0 || A_1.O__oO.00_o. == null)
				{
					goto IL_9F7;
				}
				IL_449:
				num = 56;
				CrossTableBuilder crossTableBuilder = A_1.O__oO.00_o.;
				IL_454:
				num = 57;
				this.O_0.0O000o0ooo.().Value = crossTableBuilder.TableName;
				IL_469:
				num = 58;
				this.OOoo___.ooO0.().Value = crossTableBuilder.Caption;
				IL_47E:
				num = 59;
				this.oO_0_0_.O.().Value = crossTableBuilder.ExtendFilter;
				IL_493:
				num = 60;
				this.O0OoO._O_.().Checked = A_1.O__oO.00_o..OrderByTotal;
				IL_4AC:
				num = 61;
				this.o_o0_00.OO0.().Checked = A_1.O__oO.00_o..HorizontalTotal;
				IL_4C5:
				num = 62;
				this.o0o_00OO_.ooo.().Checked = A_1.O__oO.00_o..VerticalTotal;
				IL_4DE:
				num = 63;
				this.Oo.o_o.().Checked = A_1.O__oO.00_o..HorizontalProportion;
				IL_4F7:
				num = 64;
				this.oOooO.o.().Checked = A_1.O__oO.00_o..VerticalProportion;
				IL_510:
				num = 65;
				this.Oo.o0O.().Value = A_1.O__oO.00_o..HorizontalProportionCaption;
				IL_529:
				num = 66;
				this.oo___.OOo_.().Value = A_1.O__oO.00_o..VerticalProportionCaption;
				IL_542:
				num = 67;
				this.oO__0_._0_.().Checked = A_1.O__oO.00_o..FromServer;
				IL_55B:
				num = 68;
				this.o00o00.Oo0_0_o.().Checked = A_1.O__oO.00_o..Subtotal;
				IL_574:
				num = 69;
				this.O_oO0_.o.().Checked = A_1.O__oO.00_o..SamePeriodGrowth;
				IL_58D:
				num = 70;
				this.O_00_O.__oo.().Checked = A_1.O__oO.00_o..CircleGrowth;
				IL_5A6:
				num = 71;
				this.oo.OO0Oo__0_O.().Value = A_1.O__oO.00_o..Decimals;
				IL_5C4:
				num = 72;
				IEnumerator<GroupOn> enumerator3 = crossTableBuilder.HGroups.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					GroupOn groupOn = enumerator3.Current;
					IL_5E3:
					num = 73;
					if (A_1.DataTable.DataCols.Contains(groupOn.Name))
					{
						IL_602:
						num = 75;
						this.O0OoO._O_.().AddItem(string.Concat(new string[]
						{
							groupOn.Name + "\t",
							"\t",
							groupOn.NewName,
							"\t",
							groupOn.NewCaption
						}));
						IL_654:
						num = 76;
						if (A_1.DataTable.DataCols[groupOn.Name].IsDate)
						{
							IL_675:
							num = 77;
							this.O0OoO._O_.()[this.O0OoO._O_.().Rows.Count - 1, "DateGroup"] = groupOn.DateGroup;
						}
						else
						{
							IL_6A8:
							num = 79;
							this.O0OoO._O_.()[this.O0OoO._O_.().Rows.Count - 1, "DateGroup"] = null;
						}
						IL_6CE:
						num = 80;
						if (Operators.CompareString(groupOn.Name, groupOn.NewName, true) != 0)
						{
							IL_6E7:
							num = 81;
							this.O0OoO._O_.()[this.O0OoO._O_.().Rows.Count - 1, "NewName"] = groupOn.NewName;
						}
						else
						{
							IL_715:
							num = 83;
							this.O0OoO._O_.()[this.O0OoO._O_.().Rows.Count - 1, "NewName"] = null;
						}
					}
					IL_73B:
					num = 84;
				}
				IL_74A:
				num = 85;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
				IL_758:
				num = 86;
				IEnumerator<CrossGroupOn> enumerator4 = crossTableBuilder.VGroups.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					CrossGroupOn crossGroupOn = enumerator4.Current;
					IL_777:
					num = 87;
					if (A_1.DataTable.DataCols.Contains(crossGroupOn.Name))
					{
						IL_796:
						num = 89;
						this.oO_0_0_.O.().AddItem(crossGroupOn.Name + "\t" + "\t" + crossGroupOn.Pattern);
						IL_7C7:
						num = 90;
						if (A_1.DataTable.DataCols[crossGroupOn.Name].IsDate)
						{
							IL_7E8:
							num = 91;
							this.oO_0_0_.O.()[this.oO_0_0_.O.().Rows.Count - 1, "DateGroup"] = crossGroupOn.DateGroup;
						}
						else
						{
							IL_81B:
							num = 93;
							this.oO_0_0_.O.()[this.oO_0_0_.O.().Rows.Count - 1, "DateGroup"] = null;
						}
					}
					IL_841:
					num = 94;
				}
				IL_850:
				num = 95;
				if (enumerator4 != null)
				{
					enumerator4.Dispose();
				}
				IL_85E:
				num = 96;
				IEnumerator<CrossTotalOn> enumerator5 = crossTableBuilder.Totals.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					CrossTotalOn crossTotalOn = enumerator5.Current;
					IL_87D:
					num = 97;
					if (A_1.DataTable.DataCols.Contains(crossTotalOn.Name))
					{
						IL_89C:
						num = 98;
						bool expression = false;
						IL_8A2:
						num = 99;
						if (Operators.CompareString(crossTotalOn.Caption, OooOOoOOo.o0oo.0O00_o.(crossTotalOn.Aggregate), true) == 0 || Operators.CompareString(crossTotalOn.Caption, crossTotalOn.Name, true) == 0)
						{
							IL_8D6:
							num = 100;
							expression = true;
						}
						else
						{
							IL_8DE:
							num = 102;
							if (Operators.CompareString(crossTotalOn.Caption, crossTotalOn.Name + "_" + OooOOoOOo.o0oo.0O00_o.(crossTotalOn.Aggregate), true) == 0)
							{
								IL_90D:
								num = 103;
								expression = true;
							}
						}
						IL_913:
						num = 104;
						this.oo___.OOo_.().AddItem(crossTotalOn.Name + "\t" + "\t" + "\t" + Interaction.IIf(expression, "", crossTotalOn.Caption).ToString());
						IL_95F:
						num = 105;
						this.oo___.OOo_.()[this.oo___.OOo_.().Rows.Count - 1, "Aggregate"] = crossTotalOn.Aggregate;
						IL_990:
						num = 106;
						if (crossTotalOn.upto)
						{
							IL_99C:
							num = 107;
							this.oo___.OOo_.().SetCellCheck(this.oo___.OOo_.().Rows.Count - 1, this.oo___.OOo_.().Cols["upto"].Index, CheckEnum.Checked);
						}
					}
					IL_9D7:
					num = 108;
				}
				IL_9E6:
				num = 109;
				if (enumerator5 != null)
				{
					enumerator5.Dispose();
				}
				IL_9F4:
				crossTableBuilder = null;
				IL_9F7:
				num = 111;
				this.O0OoO._O_.().AllowAddNew = true;
				IL_A06:
				num = 112;
				this.oO_0_0_.O.().AllowAddNew = true;
				IL_A15:
				num = 113;
				this.oo___.OOo_.().AllowAddNew = true;
				IL_A24:
				num = 114;
				this.oO__0_._0_.().Enabled = A_1.AllowBackgroundStatistics;
				IL_A38:
				num = 115;
				this.oOo.0_o0oOoO.().Visible = (OO_00oOO.User.Type == UserTypeEnum.Developer);
				IL_A53:
				num = 116;
				this.oOo.0_o0oOoO.().Visible = false;
				IL_A62:
				goto IL_C88;
				IL_A67:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_C49:
				goto IL_C7D;
				IL_C4B:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_C5B:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_C4B;
			}
			IL_C7D:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_C88:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003299 RID: 12953 RVA: 0x0014A7AC File Offset: 0x001489AC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO_0_0_.O.().Value = this.O00.Oo..DataTable.ooo_oO0O_.o0O.(this.oO_0_0_.O.().Text, true);
		}

		// Token: 0x0600329A RID: 12954 RVA: 0x0014A7D8 File Offset: 0x001489D8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				CrossTableBuilder crossTableBuilder = this.O0Oo.___.();
				IL_10:
				num2 = 3;
				if (crossTableBuilder == null)
				{
					goto IL_B33;
				}
				IL_18:
				num2 = 5;
				StringBuilder stringBuilder = new StringBuilder();
				IL_21:
				num2 = 6;
				if (Operators.CompareString(this.oO_0_0_.O.().Text, "", true) != 0)
				{
					goto IL_81;
				}
				IL_3B:
				num2 = 7;
				stringBuilder.Append(string.Concat(new string[]
				{
					"Dim g As New CrossTableBuilder(\"",
					crossTableBuilder.TableName,
					"\", DataTables(\"",
					crossTableBuilder.SourceDataTable.Name,
					"\"))"
				}));
				goto IL_DC;
				IL_81:
				num2 = 9;
				stringBuilder.Append(string.Concat(new string[]
				{
					"Dim g As New CrossTableBuilder(\"",
					crossTableBuilder.TableName,
					"\", DataTables(\"",
					crossTableBuilder.SourceDataTable.Name,
					"\"), \"",
					this.oO_0_0_.O.().Text,
					"\")"
				}));
				IL_DC:
				num2 = 10;
				stringBuilder.Append("\r\n");
				IL_EC:
				num2 = 11;
				if (Operators.CompareString(crossTableBuilder.Caption, "", true) <= 0)
				{
					goto IL_133;
				}
				IL_103:
				num2 = 12;
				stringBuilder.Append("g.Caption = \"" + crossTableBuilder.Caption + "\"");
				IL_123:
				num2 = 13;
				stringBuilder.Append("\r\n");
				IL_133:
				num2 = 14;
				IEnumerator<GroupOn> enumerator = crossTableBuilder.HGroups.GetEnumerator();
				while (enumerator.MoveNext())
				{
					GroupOn groupOn = enumerator.Current;
					IL_151:
					num2 = 15;
					string text = "";
					IL_15B:
					num2 = 16;
					if (Operators.CompareString(groupOn.NewName, groupOn.Name, true) != 0)
					{
						IL_174:
						num2 = 17;
						text = groupOn.NewName;
					}
					IL_180:
					num2 = 18;
					if (this.O00.Oo..DataTable.DataCols[groupOn.Name].IsDate && groupOn.DateGroup != DateGroupEnum.Month)
					{
						IL_1B6:
						num2 = 19;
						string text2 = "DateGroupEnum." + Enum.GetName(typeof(DateGroupEnum), groupOn.DateGroup);
						IL_1E0:
						num2 = 20;
						if (Operators.CompareString(groupOn.NewCaption, "", true) > 0)
						{
							IL_1F8:
							num2 = 21;
							stringBuilder.Append(string.Concat(new string[]
							{
								"g.HGroups.AddDef(\"",
								groupOn.Name,
								"\", ",
								text2,
								", \"",
								text,
								"\", \"",
								groupOn.NewCaption,
								"\")"
							}));
						}
						else
						{
							IL_25A:
							num2 = 23;
							if (Operators.CompareString(text, "", true) > 0)
							{
								IL_26D:
								num2 = 24;
								stringBuilder.Append(string.Concat(new string[]
								{
									"g.HGroups.AddDef(\"",
									groupOn.Name,
									"\", ",
									text2,
									", \"",
									text,
									"\")"
								}));
							}
							else
							{
								IL_2BC:
								num2 = 26;
								stringBuilder.Append(string.Concat(new string[]
								{
									"g.HGroups.AddDef(\"",
									groupOn.Name,
									"\", ",
									text2,
									")"
								}));
							}
						}
					}
					else
					{
						IL_2FE:
						num2 = 28;
						if (Operators.CompareString(groupOn.NewCaption, "", true) > 0)
						{
							IL_316:
							num2 = 29;
							stringBuilder.Append(string.Concat(new string[]
							{
								"g.HGroups.AddDef(\"",
								groupOn.Name,
								"\", \"",
								text,
								"\", \"",
								groupOn.NewCaption,
								"\")"
							}));
						}
						else
						{
							IL_367:
							num2 = 31;
							if (Operators.CompareString(text, "", true) > 0)
							{
								IL_37A:
								num2 = 32;
								stringBuilder.Append(string.Concat(new string[]
								{
									"g.HGroups.AddDef(\"",
									groupOn.Name,
									"\", \"",
									text,
									"\")"
								}));
							}
							else
							{
								IL_3B9:
								num2 = 34;
								stringBuilder.Append("g.HGroups.AddDef(\"" + groupOn.Name + "\")");
							}
						}
					}
					IL_3DA:
					num2 = 35;
					stringBuilder.Append("\r\n");
					IL_3EA:
					num2 = 36;
				}
				IL_3F9:
				num2 = 37;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_407:
				num2 = 38;
				IEnumerator<CrossGroupOn> enumerator2 = crossTableBuilder.VGroups.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					CrossGroupOn crossGroupOn = enumerator2.Current;
					IL_425:
					num2 = 39;
					if (this.O00.Oo..DataTable.DataCols[crossGroupOn.Name].IsDate && crossGroupOn.DateGroup != DateGroupEnum.Month)
					{
						IL_45B:
						num2 = 40;
						string text3 = "DateGroupEnum." + Enum.GetName(typeof(DateGroupEnum), crossGroupOn.DateGroup);
						IL_485:
						num2 = 41;
						if (Operators.CompareString(crossGroupOn.Pattern, "", true) > 0)
						{
							IL_49D:
							num2 = 42;
							stringBuilder.Append(string.Concat(new string[]
							{
								"g.VGroups.AddDef(\"",
								crossGroupOn.Name,
								"\", ",
								text3,
								", \"",
								crossGroupOn.Pattern,
								"\")"
							}));
						}
						else
						{
							IL_4F1:
							num2 = 44;
							stringBuilder.Append(string.Concat(new string[]
							{
								"g.VGroups.AddDef(\"",
								crossGroupOn.Name,
								"\", ",
								text3,
								")"
							}));
						}
					}
					else
					{
						IL_530:
						num2 = 46;
						if (Operators.CompareString(crossGroupOn.Pattern, "", true) > 0)
						{
							IL_548:
							num2 = 47;
							stringBuilder.Append(string.Concat(new string[]
							{
								"g.VGroups.AddDef(\"",
								crossGroupOn.Name,
								"\", \"",
								crossGroupOn.Pattern,
								"\")"
							}));
						}
						else
						{
							IL_58C:
							num2 = 49;
							stringBuilder.Append("g.VGroups.AddDef(\"" + crossGroupOn.Name + "\")");
						}
					}
					IL_5AD:
					num2 = 50;
					stringBuilder.Append("\r\n");
					IL_5BD:
					num2 = 51;
				}
				IL_5CC:
				num2 = 52;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_5DA:
				num2 = 53;
				IEnumerator<CrossTotalOn> enumerator3 = crossTableBuilder.Totals.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					CrossTotalOn crossTotalOn = enumerator3.Current;
					IL_5F8:
					num2 = 54;
					if (crossTotalOn.Aggregate == AggregateEnum.Sum)
					{
						IL_608:
						num2 = 55;
						if (Operators.CompareString(crossTotalOn.Caption, "", true) > 0)
						{
							IL_620:
							num2 = 56;
							stringBuilder.Append(string.Concat(new string[]
							{
								"g.Totals.AddDef(\"",
								crossTotalOn.Name,
								"\", \"",
								crossTotalOn.Caption,
								"\""
							}));
						}
						else
						{
							IL_667:
							num2 = 58;
							stringBuilder.Append("g.Totals.AddDef(\"" + crossTotalOn.Name + "\"");
						}
					}
					else
					{
						IL_68D:
						num2 = 60;
						string text4 = "AggregateEnum." + Enum.GetName(typeof(AggregateEnum), crossTotalOn.Aggregate);
						IL_6B7:
						num2 = 61;
						if (Operators.CompareString(crossTotalOn.Caption, "", true) > 0)
						{
							IL_6CF:
							num2 = 62;
							stringBuilder.Append(string.Concat(new string[]
							{
								"g.Totals.AddDef(\"",
								crossTotalOn.Name,
								"\", ",
								text4,
								", \"",
								crossTotalOn.Caption,
								"\""
							}));
						}
						else
						{
							IL_720:
							num2 = 64;
							stringBuilder.Append(("g.Totals.AddDef(\"" + crossTotalOn.Name + "\", " + text4) ?? "");
						}
					}
					IL_74C:
					num2 = 65;
					if (crossTotalOn.upto)
					{
						IL_758:
						num2 = 66;
						stringBuilder.Append(", True");
					}
					IL_768:
					num2 = 67;
					stringBuilder.Append(")\r\n");
					IL_778:
					num2 = 68;
				}
				IL_787:
				num2 = 69;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
				IL_795:
				num2 = 70;
				if (!this.O0OoO._O_.().Checked)
				{
					goto IL_7C5;
				}
				IL_7A5:
				num2 = 71;
				stringBuilder.Append("g.OrderByTotal = True");
				IL_7B5:
				num2 = 72;
				stringBuilder.Append("\r\n");
				IL_7C5:
				num2 = 73;
				if (!this.o_o0_00.OO0.().Checked)
				{
					goto IL_7F5;
				}
				IL_7D5:
				num2 = 74;
				stringBuilder.Append("g.HorizontalTotal = True");
				IL_7E5:
				num2 = 75;
				stringBuilder.Append("\r\n");
				IL_7F5:
				num2 = 76;
				if (!this.o0o_00OO_.ooo.().Checked)
				{
					goto IL_825;
				}
				IL_805:
				num2 = 77;
				stringBuilder.Append("g.VerticalTotal = True");
				IL_815:
				num2 = 78;
				stringBuilder.Append("\r\n");
				IL_825:
				num2 = 79;
				if (!this.Oo.o_o.().Checked)
				{
					goto IL_855;
				}
				IL_835:
				num2 = 80;
				stringBuilder.Append("g.HorizontalProportion = True");
				IL_845:
				num2 = 81;
				stringBuilder.Append("\r\n");
				IL_855:
				num2 = 82;
				if (!this.oOooO.o.().Checked)
				{
					goto IL_885;
				}
				IL_865:
				num2 = 83;
				stringBuilder.Append("g.VerticalProportion = True");
				IL_875:
				num2 = 84;
				stringBuilder.Append("\r\n");
				IL_885:
				num2 = 85;
				if (!this.O_oO0_.o.().Checked)
				{
					goto IL_8B5;
				}
				IL_895:
				num2 = 86;
				stringBuilder.Append("g.SamePeriodGrowth = True");
				IL_8A5:
				num2 = 87;
				stringBuilder.Append("\r\n");
				IL_8B5:
				num2 = 88;
				if (!this.O_00_O.__oo.().Checked)
				{
					goto IL_8E5;
				}
				IL_8C5:
				num2 = 89;
				stringBuilder.Append("g.CircleGrowth = True");
				IL_8D5:
				num2 = 90;
				stringBuilder.Append("\r\n");
				IL_8E5:
				num2 = 91;
				if (Operators.CompareString(this.Oo.o0O.().Text, "", true) <= 0 || Operators.CompareString(this.Oo.o0O.().Text, "份额", true) == 0)
				{
					goto IL_94E;
				}
				IL_919:
				num2 = 92;
				stringBuilder.Append("g.HorizontalProportionCaption = \"" + this.Oo.o0O.().Text + "\"");
				IL_93E:
				num2 = 93;
				stringBuilder.Append("\r\n");
				IL_94E:
				num2 = 94;
				if (Operators.CompareString(this.oo___.OOo_.().Text, "", true) <= 0 || Operators.CompareString(this.oo___.OOo_.().Text, "占比", true) == 0)
				{
					goto IL_9B7;
				}
				IL_982:
				num2 = 95;
				stringBuilder.Append("g.VerticalProportionCaption = \"" + this.oo___.OOo_.().Text + "\"");
				IL_9A7:
				num2 = 96;
				stringBuilder.Append("\r\n");
				IL_9B7:
				num2 = 97;
				if (Conversions.ToInteger(this.oo.OO0Oo__0_O.().Value) == 4)
				{
					goto IL_A07;
				}
				IL_9CD:
				num2 = 98;
				stringBuilder.Append("g.Decimals = " + Conversions.ToString(Conversions.ToInteger(this.oo.OO0Oo__0_O.().Value)));
				IL_9F7:
				num2 = 99;
				stringBuilder.Append("\r\n");
				IL_A07:
				num2 = 100;
				if (Operators.CompareString(this.oO_0_0_.O.().Text, "", true) <= 0)
				{
					goto IL_A58;
				}
				IL_A23:
				num2 = 101;
				stringBuilder.Append("g.Filter = \"" + this.oO_0_0_.O.().Text + "\"");
				IL_A48:
				num2 = 102;
				stringBuilder.Append("\r\n");
				IL_A58:
				num2 = 103;
				if (!this.o00o00.Oo0_0_o.().Checked)
				{
					goto IL_A88;
				}
				IL_A68:
				num2 = 104;
				stringBuilder.Append("g.Subtotal = True");
				IL_A78:
				num2 = 105;
				stringBuilder.Append("\r\n");
				IL_A88:
				num2 = 106;
				if (!this.oO__0_._0_.().Checked)
				{
					goto IL_AB8;
				}
				IL_A98:
				num2 = 107;
				stringBuilder.Append("g.FromServer = True");
				IL_AA8:
				num2 = 108;
				stringBuilder.Append("\r\n");
				IL_AB8:
				num2 = 109;
				stringBuilder.Append("g.Build()");
				IL_AC8:
				num2 = 110;
				stringBuilder.Append("\r\n");
				IL_AD8:
				num2 = 111;
				stringBuilder.Append("MainTable = Tables(\"" + crossTableBuilder.TableName + "\")");
				IL_AF8:
				num2 = 112;
				o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002 o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u = new o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002();
				IL_B02:
				num2 = 113;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.O.0oo0O_.().Text = stringBuilder.ToString();
				IL_B18:
				num2 = 114;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.O.0oo0O_.().SelectionStart = 0;
				IL_B28:
				num2 = 115;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.ShowDialog();
				IL_B33:
				goto IL_D55;
				IL_B38:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_D16:
				goto IL_D4A;
				IL_D18:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_D28:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_D18;
			}
			IL_D4A:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_D55:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600329B RID: 12955 RVA: 0x0014B560 File Offset: 0x00149760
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

		// Token: 0x0600329C RID: 12956 RVA: 0x0014B5B4 File Offset: 0x001497B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oO__0_._0_.().Checked)
			{
				this.O_00_O.__oo.().Enabled = false;
				if (!this.O00.Oo..DataTable.frd_IsInnerTable && !this.O00.Oo..DataTable.frd_IsOuterTable && Operators.CompareString(this.O00.Oo..DataTable.DataServer, "", true) <= 0)
				{
					this.oO__0_._0_.().Checked = false;
					return;
				}
			}
			else
			{
				if (this.O00.Oo..OO_OoOO.O0o_. != null && this.O00.Oo..OO_OoOO.O0o_..FindForm() == Main.O0.oOO00. && Operators.CompareString(this.O00.Oo..DataTable.LoadTop, "", true) > 0 && this.O00.Oo..AllowBackEndFilter)
				{
					this.O_00_O.__oo.().Enabled = false;
					return;
				}
				this.O_00_O.__oo.().Enabled = true;
			}
		}

		// Token: 0x0600329D RID: 12957 RVA: 0x0014B697 File Offset: 0x00149897
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.a == 0)
			{
				this.a = 1;
				this.O00.Oo..ooOoo.0O.();
			}
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x0014B6B4 File Offset: 0x001498B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O00.Oo..Rows.Count < 2)
			{
				this.oO__0_._0_.().Checked = true;
			}
			if (this.O00.Oo..OO_OoOO.O0o_. != null && this.O00.Oo..OO_OoOO.O0o_..FindForm() == Main.O0.oOO00. && Operators.CompareString(this.O00.Oo..DataTable.LoadTop, "", true) > 0 && this.O00.Oo..AllowBackEndFilter)
			{
				this.O_00_O.__oo.().Enabled = false;
			}
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x0014B73B File Offset: 0x0014993B
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001438 RID: 5176
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001439 RID: 5177
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400143A RID: 5178
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400143B RID: 5179
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400143C RID: 5180
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400143D RID: 5181
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400143E RID: 5182
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400143F RID: 5183
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001440 RID: 5184
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001441 RID: 5185
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001442 RID: 5186
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001443 RID: 5187
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001444 RID: 5188
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001445 RID: 5189
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001446 RID: 5190
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001447 RID: 5191
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001448 RID: 5192
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001449 RID: 5193
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400144A RID: 5194
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400144B RID: 5195
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x0400144C RID: 5196
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400144D RID: 5197
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400144E RID: 5198
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400144F RID: 5199
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04001450 RID: 5200
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001451 RID: 5201
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001452 RID: 5202
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001453 RID: 5203
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001454 RID: 5204
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001455 RID: 5205
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001456 RID: 5206
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001457 RID: 5207
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001458 RID: 5208
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001459 RID: 5209
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400145A RID: 5210
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400145B RID: 5211
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x0400145C RID: 5212
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400145D RID: 5213
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400145E RID: 5214
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400145F RID: 5215
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001460 RID: 5216
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001461 RID: 5217
		private int a;
	}
}
