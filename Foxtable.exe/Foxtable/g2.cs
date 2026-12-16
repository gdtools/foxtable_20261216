using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000355 RID: 853
	[DesignerGenerated]
	internal partial class g2 : Form
	{
		// Token: 0x060034D2 RID: 13522 RVA: 0x0016BD14 File Offset: 0x00169F14
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_.0o0oO_0. != null)
				{
					this.o_.0o0oO_0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060034D3 RID: 13523 RVA: 0x0016BD54 File Offset: 0x00169F54
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(g2));
			this.OOo_0o._Oo.(new C1Button());
			this.O0o_0oOo_oO.o0.(new C1DockingTabPage());
			this.O.Ooo0OO0.(new C1TextBox());
			this.oo_0OO_0._o_.(new Label());
			this.oo_O._.(new RadioButton());
			this.O0oOO_.O0ooo_0.(new RadioButton());
			this.oo.O_o.(new C1Button());
			this.ooOO.0_0O_o_OO.(new C1TextBox());
			this.oo.Oo.(new Label());
			this.oo_O._.(new C1ComboBox());
			this.Oo000Oo_.0o.(new Label());
			this.ooOO.0_0O_o_OO.(new C1ComboBox());
			this.o._O_oOOo0.(new Label());
			this.oo_O._.(new CheckedListBox());
			this.OO__o0_0_.OO0_.(new Label());
			this.oOOoOo.o_000O_.(new C1ComboBox());
			this.oo.O_o.(new C1DockingTab());
			this.ooOO.0_0O_o_OO.(new C1DockingTabPage());
			this.O.Ooo0OO0.(new PropertyGrid());
			this.o__0._Oo000.(new C1DockingTabPage());
			this.o00_.0ooO_.(new C1Button());
			this.oO0_o.O0.(new C1Button());
			this.o00_.0ooO_.(new C1FlexGrid());
			this.o0_O.O_00.(new C1DockingTabPage());
			this.o0_0.00_.(new C1NumericEdit());
			this.o0_O.O_00.(new Label());
			this.o.o00__.(new C1Button());
			this.o_0OOo_0.Oo.(new C1NumericEdit());
			this.o_0OOo_0.Oo.(new Label());
			this.OO0O_OO.O.(new C1Button());
			this.OO__o0_0_.OO0_.(new C1NumericEdit());
			this.Oo.O0.(new Label());
			this.OO__o0_0_.OO0_.(new C1FlexGrid());
			this.oo_O._.(new C1DockingTabPage());
			this.oOOoOo.o_000O_.(new C1FlexGrid());
			this.O.oO0000O0.(new C1Button());
			this.O.Ooo0OO0.(new C1CheckBox());
			this.o00o.O0o.(new C1Button());
			this.o0o_.O0_.(new C1Button());
			((ISupportInitialize)this.oo0_O0_0O.0_.()).BeginInit();
			this.O_Oo.Oo.().SuspendLayout();
			((ISupportInitialize)this.O.ooOO_o___.()).BeginInit();
			((ISupportInitialize)this.o.Oo0.()).BeginInit();
			((ISupportInitialize)this.O_Oo.Oo.()).BeginInit();
			((ISupportInitialize)this.o.Oo0.()).BeginInit();
			((ISupportInitialize)this.Oo.0OOo.()).BeginInit();
			((ISupportInitialize)this.O_0._o.()).BeginInit();
			((ISupportInitialize)this.oO_oO._.()).BeginInit();
			this.oO_oO._.().SuspendLayout();
			this.o0OoOOo.OOO0.().SuspendLayout();
			this.o.Oo0.().SuspendLayout();
			((ISupportInitialize)this.O_O0__.00000.()).BeginInit();
			((ISupportInitialize)this.o0o_O_O.__0o.()).BeginInit();
			((ISupportInitialize)this.o.Oo0.()).BeginInit();
			this.OOoO._.().SuspendLayout();
			((ISupportInitialize)this.O_Oo.Oo.()).BeginInit();
			((ISupportInitialize)this.Oo_o0.O0.()).BeginInit();
			((ISupportInitialize)this.oO_O_0._o00.()).BeginInit();
			((ISupportInitialize)this.O.0__00_OO.()).BeginInit();
			((ISupportInitialize)this.OOoO._.()).BeginInit();
			((ISupportInitialize)this.OOoO._.()).BeginInit();
			this.o0O.oo0O___.().SuspendLayout();
			((ISupportInitialize)this.oO_oO._.()).BeginInit();
			((ISupportInitialize)this.OO.0o_.()).BeginInit();
			((ISupportInitialize)this.O_Oo.Oo.()).BeginInit();
			((ISupportInitialize)this.ooOo.___O.()).BeginInit();
			((ISupportInitialize)this.o_oo____0_o._o.()).BeginInit();
			base.SuspendLayout();
			this.oo0_O0_0O.0_.().DialogResult = DialogResult.OK;
			this.oo0_O0_0O.0_.().Location = new Point(213, 513);
			this.oo0_O0_0O.0_.().Name = "btnAccept";
			this.oo0_O0_0O.0_.().Size = new Size(75, 23);
			this.oo0_O0_0O.0_.().TabIndex = 1;
			this.oo0_O0_0O.0_.().Text = "确定";
			this.oo0_O0_0O.0_.().UseVisualStyleBackColor = true;
			this.O_Oo.Oo.().Controls.Add(this.O.ooOO_o___.());
			this.O_Oo.Oo.().Controls.Add(this.oO.___o00oO0O.());
			this.O_Oo.Oo.().Controls.Add(this.O_Oo_._.());
			this.O_Oo.Oo.().Controls.Add(this.o.Oo0.());
			this.O_Oo.Oo.().Controls.Add(this.o.Oo0.());
			this.O_Oo.Oo.().Controls.Add(this.O_Oo.Oo.());
			this.O_Oo.Oo.().Controls.Add(this.o0oO.00_.());
			this.O_Oo.Oo.().Controls.Add(this.o.Oo0.());
			this.O_Oo.Oo.().Controls.Add(this.oo0O_.O0O0o.());
			this.O_Oo.Oo.().Controls.Add(this.Oo.0OOo.());
			this.O_Oo.Oo.().Controls.Add(this.oO_O_0._o00.());
			this.O_Oo.Oo.().Controls.Add(this.oO_oO._.());
			this.O_Oo.Oo.().Controls.Add(this.ooo_O_._o___.());
			this.O_Oo.Oo.().Controls.Add(this.O_0._o.());
			this.O_Oo.Oo.().Location = new Point(1, 25);
			this.O_Oo.Oo.().Name = "TableDataMapPage";
			this.O_Oo.Oo.().Size = new Size(556, 457);
			this.O_Oo.Oo.().TabIndex = 0;
			this.O_Oo.Oo.().TabVisible = false;
			this.O_Oo.Oo.().Text = "数据字典";
			this.O.ooOO_o___.().BackColor = Color.FromArgb(232, 234, 236);
			this.O.ooOO_o___.().BorderColor = Color.FromArgb(169, 177, 184);
			this.O.ooOO_o___.().BorderStyle = BorderStyle.FixedSingle;
			this.O.ooOO_o___.().Location = new Point(69, 307);
			this.O.ooOO_o___.().Name = "txtDropSort";
			this.O.ooOO_o___.().Size = new Size(430, 19);
			this.O.ooOO_o___.().TabIndex = 13;
			this.O.ooOO_o___.().Tag = null;
			this.oO.___o00oO0O.().AutoSize = true;
			this.oO.___o00oO0O.().Location = new Point(12, 311);
			this.oO.___o00oO0O.().Name = "Label1";
			this.oO.___o00oO0O.().Size = new Size(35, 12);
			this.oO.___o00oO0O.().TabIndex = 14;
			this.oO.___o00oO0O.().Text = "排序:";
			this.O_Oo_._.().AutoSize = true;
			this.O_Oo_._.().Location = new Point(69, 120);
			this.O_Oo_._.().Name = "IncludeSomeColumns";
			this.O_Oo_._.().Size = new Size(89, 16);
			this.O_Oo_._.().TabIndex = 4;
			this.O_Oo_._.().TabStop = true;
			this.O_Oo_._.().Text = "包括以下列:";
			this.O_Oo_._.().UseVisualStyleBackColor = true;
			this.o.Oo0.().AutoSize = true;
			this.o.Oo0.().Location = new Point(69, 97);
			this.o.Oo0.().Name = "IncludeAllColumns";
			this.o.Oo0.().Size = new Size(83, 16);
			this.o.Oo0.().TabIndex = 3;
			this.o.Oo0.().TabStop = true;
			this.o.Oo0.().Text = "包括所有列";
			this.o.Oo0.().UseVisualStyleBackColor = true;
			this.o.Oo0.().Location = new Point(501, 278);
			this.o.Oo0.().Name = "Button1";
			this.o.Oo0.().Size = new Size(37, 23);
			this.o.Oo0.().TabIndex = 7;
			this.o.Oo0.().Text = "...";
			this.o.Oo0.().UseVisualStyleBackColor = true;
			this.O_Oo.Oo.().BackColor = Color.FromArgb(232, 234, 236);
			this.O_Oo.Oo.().BorderColor = Color.FromArgb(169, 177, 184);
			this.O_Oo.Oo.().BorderStyle = BorderStyle.FixedSingle;
			this.O_Oo.Oo.().Location = new Point(69, 279);
			this.O_Oo.Oo.().Name = "txtDropFilter";
			this.O_Oo.Oo.().Size = new Size(430, 19);
			this.O_Oo.Oo.().TabIndex = 6;
			this.O_Oo.Oo.().Tag = null;
			this.o0oO.00_.().AutoSize = true;
			this.o0oO.00_.().Location = new Point(12, 283);
			this.o0oO.00_.().Name = "Label10";
			this.o0oO.00_.().Size = new Size(35, 12);
			this.o0oO.00_.().TabIndex = 12;
			this.o0oO.00_.().Text = "条件:";
			this.o.Oo0.().AllowSpinLoop = false;
			this.o.Oo0.().BackColor = Color.FromArgb(239, 239, 239);
			this.o.Oo0.().BorderColor = Color.FromArgb(179, 199, 225);
			this.o.Oo0.().BorderStyle = BorderStyle.FixedSingle;
			this.o.Oo0.().Cursor = Cursors.Arrow;
			this.o.Oo0.().DropDownStyle = DropDownStyle.DropDownList;
			this.o.Oo0.().GapHeight = 0;
			this.o.Oo0.().ImagePadding = new Padding(0);
			this.o.Oo0.().ItemsDisplayMember = "";
			this.o.Oo0.().ItemsValueMember = "";
			this.o.Oo0.().Location = new Point(69, 70);
			this.o.Oo0.().Name = "DisplayColumn";
			this.o.Oo0.().Size = new Size(283, 19);
			this.o.Oo0.().TabIndex = 2;
			this.o.Oo0.().Tag = null;
			this.oo0O_.O0O0o.().AutoSize = true;
			this.oo0O_.O0O0o.().Location = new Point(12, 74);
			this.oo0O_.O0O0o.().Name = "Label7";
			this.oo0O_.O0O0o.().Size = new Size(47, 12);
			this.oo0O_.O0O0o.().TabIndex = 7;
			this.oo0O_.O0O0o.().Text = "显示列:";
			this.Oo.0OOo.().AllowSpinLoop = false;
			this.Oo.0OOo.().BackColor = Color.FromArgb(239, 239, 239);
			this.Oo.0OOo.().BorderColor = Color.FromArgb(179, 199, 225);
			this.Oo.0OOo.().BorderStyle = BorderStyle.FixedSingle;
			this.Oo.0OOo.().Cursor = Cursors.Arrow;
			this.Oo.0OOo.().DropDownStyle = DropDownStyle.DropDownList;
			this.Oo.0OOo.().GapHeight = 0;
			this.Oo.0OOo.().ImagePadding = new Padding(0);
			this.Oo.0OOo.().ItemsDisplayMember = "";
			this.Oo.0OOo.().ItemsValueMember = "";
			this.Oo.0OOo.().Location = new Point(69, 43);
			this.Oo.0OOo.().Name = "ValueColumn";
			this.Oo.0OOo.().Size = new Size(283, 19);
			this.Oo.0OOo.().TabIndex = 1;
			this.Oo.0OOo.().Tag = null;
			this.oO_O_0._o00.().AutoSize = true;
			this.oO_O_0._o00.().Location = new Point(12, 47);
			this.oO_O_0._o00.().Name = "Label6";
			this.oO_O_0._o00.().Size = new Size(47, 12);
			this.oO_O_0._o00.().TabIndex = 5;
			this.oO_O_0._o00.().Text = "取值列:";
			this.oO_oO._.().CheckOnClick = true;
			this.oO_oO._.().FormattingEnabled = true;
			this.oO_oO._.().IntegralHeight = false;
			this.oO_oO._.().Location = new Point(69, 143);
			this.oO_oO._.().Name = "DropColumns";
			this.oO_oO._.().Size = new Size(283, 129);
			this.oO_oO._.().TabIndex = 5;
			this.ooo_O_._o___.().AutoSize = true;
			this.ooo_O_._o___.().Location = new Point(12, 20);
			this.ooo_O_._o___.().Name = "Label5";
			this.ooo_O_._o___.().Size = new Size(47, 12);
			this.ooo_O_._o___.().TabIndex = 8;
			this.ooo_O_._o___.().Text = "数据表:";
			this.O_0._o.().AllowSpinLoop = false;
			this.O_0._o.().BackColor = Color.FromArgb(239, 239, 239);
			this.O_0._o.().BorderColor = Color.FromArgb(179, 199, 225);
			this.O_0._o.().BorderStyle = BorderStyle.FixedSingle;
			this.O_0._o.().Cursor = Cursors.Arrow;
			this.O_0._o.().DropDownStyle = DropDownStyle.DropDownList;
			this.O_0._o.().GapHeight = 0;
			this.O_0._o.().ImagePadding = new Padding(0);
			this.O_0._o.().ItemsDisplayMember = "";
			this.O_0._o.().ItemsValueMember = "";
			this.O_0._o.().Location = new Point(69, 16);
			this.O_0._o.().Name = "DropTable";
			this.O_0._o.().Size = new Size(283, 19);
			this.O_0._o.().TabIndex = 0;
			this.O_0._o.().Tag = null;
			this.oO_oO._.().Controls.Add(this.o0OoOOo.OOO0.());
			this.oO_oO._.().Controls.Add(this.O_Oo.Oo.());
			this.oO_oO._.().Controls.Add(this.o.Oo0.());
			this.oO_oO._.().Controls.Add(this.OOoO._.());
			this.oO_oO._.().Controls.Add(this.o0O.oo0O___.());
			this.oO_oO._.().Location = new Point(12, 12);
			this.oO_oO._.().Name = "C1DockingTab1";
			this.oO_oO._.().Size = new Size(558, 483);
			this.oO_oO._.().TabIndex = 0;
			this.oO_oO._.().TabsCanFocus = false;
			this.oO_oO._.().TabsSpacing = 0;
			this.oO_oO._.().TabStyle = TabStyleEnum.Sloping;
			this.oO_oO._.().VisualStyle = C1.Win.C1Command.VisualStyle.Custom;
			this.oO_oO._.().VisualStyleBase = C1.Win.C1Command.VisualStyle.Classic;
			this.o0OoOOo.OOO0.().Controls.Add(this.O_Oo.Oo.());
			this.o0OoOOo.OOO0.().Location = new Point(1, 25);
			this.o0OoOOo.OOO0.().Name = "PropertyPage";
			this.o0OoOOo.OOO0.().Size = new Size(556, 457);
			this.o0OoOOo.OOO0.().TabIndex = 6;
			this.o0OoOOo.OOO0.().Text = "基本属性";
			this.O_Oo.Oo.().Dock = DockStyle.Fill;
			this.O_Oo.Oo.().Location = new Point(0, 0);
			this.O_Oo.Oo.().Name = "PropertyGrid1";
			this.O_Oo.Oo.().Size = new Size(556, 457);
			this.O_Oo.Oo.().TabIndex = 0;
			this.O_Oo.Oo.().ToolbarVisible = false;
			this.o.Oo0.().Controls.Add(this.O_O0__.00000.());
			this.o.Oo0.().Controls.Add(this.o0o_O_O.__0o.());
			this.o.Oo0.().Controls.Add(this.o.Oo0.());
			this.o.Oo0.().Location = new Point(1, 25);
			this.o.Oo0.().Name = "DataMapPage";
			this.o.Oo0.().Size = new Size(556, 457);
			this.o.Oo0.().TabIndex = 0;
			this.o.Oo0.().TabVisible = false;
			this.o.Oo0.().Text = "数据字典";
			this.O_O0__.00000.().Location = new Point(380, 307);
			this.O_O0__.00000.().Name = "btnAddRows";
			this.O_O0__.00000.().Size = new Size(75, 23);
			this.O_O0__.00000.().TabIndex = 1;
			this.O_O0__.00000.().Text = "插入行";
			this.O_O0__.00000.().UseVisualStyleBackColor = true;
			this.o0o_O_O.__0o.().Location = new Point(461, 307);
			this.o0o_O_O.__0o.().Name = "btnDeleteRows";
			this.o0o_O_O.__0o.().Size = new Size(75, 23);
			this.o0o_O_O.__0o.().TabIndex = 2;
			this.o0o_O_O.__0o.().Text = "删除行";
			this.o0o_O_O.__0o.().UseVisualStyleBackColor = true;
			this.o.Oo0.().AutoClipboard = true;
			this.o.Oo0.().ColumnInfo = componentResourceManager.GetString("DataMapGrid.ColumnInfo");
			this.o.Oo0.().ExtendLastCol = true;
			this.o.Oo0.().Location = new Point(17, 16);
			this.o.Oo0.().Name = "DataMapGrid";
			this.o.Oo0.().Rows.Count = 1;
			this.o.Oo0.().Rows.DefaultSize = 20;
			this.o.Oo0.().Size = new Size(519, 273);
			this.o.Oo0.().TabIndex = 0;
			this.OOoO._.().Controls.Add(this.O_Oo.Oo.());
			this.OOoO._.().Controls.Add(this.O_Oo_._.());
			this.OOoO._.().Controls.Add(this.Oo_o0.O0.());
			this.OOoO._.().Controls.Add(this.oO_O_0._o00.());
			this.OOoO._.().Controls.Add(this.O.O__O__ooO.());
			this.OOoO._.().Controls.Add(this.O.0__00_OO.());
			this.OOoO._.().Controls.Add(this.OOoO._.());
			this.OOoO._.().Controls.Add(this.OOoOoOooo.OOo0.());
			this.OOoO._.().Controls.Add(this.OOoO._.());
			this.OOoO._.().Location = new Point(1, 25);
			this.OOoO._.().Name = "MultiDataMapPage";
			this.OOoO._.().Size = new Size(556, 457);
			this.OOoO._.().TabIndex = 7;
			this.OOoO._.().TabVisible = false;
			this.OOoO._.().Text = "数据字典";
			this.O_Oo.Oo.().BackColor = Color.FromArgb(232, 234, 236);
			this.O_Oo.Oo.().BorderColor = Color.FromArgb(169, 177, 184);
			this.O_Oo.Oo.().BorderStyle = BorderStyle.FixedSingle;
			this.O_Oo.Oo.().Calculator.BackColor = Color.FromArgb(240, 241, 242);
			this.O_Oo.Oo.().Calculator.VisualStyle = C1.Win.C1Input.VisualStyle.Office2007Silver;
			this.O_Oo.Oo.().Calculator.VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2007Silver;
			this.O_Oo.Oo.().DataType = typeof(int);
			this.O_Oo.Oo.().ImagePadding = new Padding(0);
			this.O_Oo.Oo.().Location = new Point(314, 306);
			this.O_Oo.Oo.().Name = "MultiDataMapValueCol";
			this.O_Oo.Oo.().PostValidation.Intervals.AddRange(new ValueInterval[]
			{
				new ValueInterval(0, 24, true, true)
			});
			this.O_Oo.Oo.().Size = new Size(40, 19);
			this.O_Oo.Oo.().TabIndex = 9;
			this.O_Oo.Oo.().Tag = null;
			this.O_Oo.Oo.().VisibleButtons = DropDownControlButtonFlags.UpDown;
			this.O_Oo_._.().AutoSize = true;
			this.O_Oo_._.().Location = new Point(237, 310);
			this.O_Oo_._.().Name = "Label4";
			this.O_Oo_._.().Size = new Size(71, 12);
			this.O_Oo_._.().TabIndex = 8;
			this.O_Oo_._.().Text = "取值列位置:";
			this.Oo_o0.O0.().Location = new Point(393, 305);
			this.Oo_o0.O0.().Name = "btnAdd";
			this.Oo_o0.O0.().Size = new Size(68, 23);
			this.Oo_o0.O0.().TabIndex = 6;
			this.Oo_o0.O0.().Text = "插入行";
			this.Oo_o0.O0.().UseVisualStyleBackColor = true;
			this.oO_O_0._o00.().BackColor = Color.FromArgb(232, 234, 236);
			this.oO_O_0._o00.().BorderColor = Color.FromArgb(169, 177, 184);
			this.oO_O_0._o00.().BorderStyle = BorderStyle.FixedSingle;
			this.oO_O_0._o00.().Calculator.BackColor = Color.FromArgb(240, 241, 242);
			this.oO_O_0._o00.().Calculator.VisualStyle = C1.Win.C1Input.VisualStyle.Office2007Silver;
			this.oO_O_0._o00.().Calculator.VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2007Silver;
			this.oO_O_0._o00.().DataType = typeof(int);
			this.oO_O_0._o00.().ImagePadding = new Padding(0);
			this.oO_O_0._o00.().Location = new Point(68, 306);
			this.oO_O_0._o00.().Name = "MultiDataMapCols";
			this.oO_O_0._o00.().PostValidation.Intervals.AddRange(new ValueInterval[]
			{
				new ValueInterval(1, 25, true, true)
			});
			this.oO_O_0._o00.().Size = new Size(40, 19);
			this.oO_O_0._o00.().TabIndex = 2;
			this.oO_O_0._o00.().Tag = null;
			this.oO_O_0._o00.().Value = 3;
			this.oO_O_0._o00.().VisibleButtons = DropDownControlButtonFlags.UpDown;
			this.O.O__O__ooO.().AutoSize = true;
			this.O.O__O__ooO.().Location = new Point(15, 310);
			this.O.O__O__ooO.().Name = "Label3";
			this.O.O__O__ooO.().Size = new Size(47, 12);
			this.O.O__O__ooO.().TabIndex = 1;
			this.O.O__O__ooO.().Text = "总列数:";
			this.O.0__00_OO.().Location = new Point(467, 305);
			this.O.0__00_OO.().Name = "btnDelete";
			this.O.0__00_OO.().Size = new Size(68, 23);
			this.O.0__00_OO.().TabIndex = 7;
			this.O.0__00_OO.().Text = "删除行";
			this.O.0__00_OO.().UseVisualStyleBackColor = true;
			this.OOoO._.().BackColor = Color.FromArgb(232, 234, 236);
			this.OOoO._.().BorderColor = Color.FromArgb(169, 177, 184);
			this.OOoO._.().BorderStyle = BorderStyle.FixedSingle;
			this.OOoO._.().Calculator.BackColor = Color.FromArgb(240, 241, 242);
			this.OOoO._.().Calculator.VisualStyle = C1.Win.C1Input.VisualStyle.Office2007Silver;
			this.OOoO._.().Calculator.VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2007Silver;
			this.OOoO._.().DataType = typeof(int);
			this.OOoO._.().ImagePadding = new Padding(0);
			this.OOoO._.().Location = new Point(191, 306);
			this.OOoO._.().Name = "MultiDataMapDisplayCol";
			this.OOoO._.().PostValidation.Intervals.AddRange(new ValueInterval[]
			{
				new ValueInterval(0, 24, true, true)
			});
			this.OOoO._.().Size = new Size(40, 19);
			this.OOoO._.().TabIndex = 4;
			this.OOoO._.().Tag = null;
			this.OOoO._.().VisibleButtons = DropDownControlButtonFlags.UpDown;
			this.OOoOoOooo.OOo0.().AutoSize = true;
			this.OOoOoOooo.OOo0.().Location = new Point(114, 310);
			this.OOoOoOooo.OOo0.().Name = "Label2";
			this.OOoOoOooo.OOo0.().Size = new Size(71, 12);
			this.OOoOoOooo.OOo0.().TabIndex = 3;
			this.OOoOoOooo.OOo0.().Text = "显示列位置:";
			this.OOoO._.().ColumnInfo = "3,0,0,0,0,0,Columns:0{Width:100;}\t1{Width:100;}\t2{Width:100;}\t";
			this.OOoO._.().DrawMode = DrawModeEnum.OwnerDraw;
			this.OOoO._.().Location = new Point(17, 16);
			this.OOoO._.().Name = "MultiDataMapGrid";
			this.OOoO._.().Rows.Count = 1;
			this.OOoO._.().Rows.DefaultSize = 20;
			this.OOoO._.().Size = new Size(518, 272);
			this.OOoO._.().TabIndex = 0;
			this.o0O.oo0O___.().Controls.Add(this.oO_oO._.());
			this.o0O.oo0O___.().Controls.Add(this.OO.0o_.());
			this.o0O.oo0O___.().Controls.Add(this.O_Oo.Oo.());
			this.o0O.oo0O___.().Controls.Add(this.ooOo.___O.());
			this.o0O.oo0O___.().Location = new Point(1, 25);
			this.o0O.oo0O___.().Name = "ImageMapPage";
			this.o0O.oo0O___.().Size = new Size(556, 457);
			this.o0O.oo0O___.().TabIndex = 5;
			this.o0O.oo0O___.().TabVisible = false;
			this.o0O.oo0O___.().Text = "图片字典";
			this.oO_oO._.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
			this.oO_oO._.().ColumnInfo = "2,0,0,40,0,0,Columns:0{Width:152;Caption:\"值\";}\t1{Caption:\"图片\";Style:\"ComboList:\"\"...\"\";\";}\t";
			this.oO_oO._.().DrawMode = DrawModeEnum.OwnerDraw;
			this.oO_oO._.().ExtendLastCol = true;
			this.oO_oO._.().Location = new Point(18, 18);
			this.oO_oO._.().Name = "ImageMapGrid";
			this.oO_oO._.().Rows.Count = 1;
			this.oO_oO._.().Rows.DefaultSize = 20;
			this.oO_oO._.().Size = new Size(516, 277);
			this.oO_oO._.().TabIndex = 0;
			this.OO.0o_.().Location = new Point(376, 311);
			this.OO.0o_.().Name = "btnAddRows2";
			this.OO.0o_.().Size = new Size(75, 23);
			this.OO.0o_.().TabIndex = 2;
			this.OO.0o_.().Text = "插入行";
			this.OO.0o_.().UseVisualStyleBackColor = true;
			this.O_Oo.Oo.().AutoSize = true;
			this.O_Oo.Oo.().BackColor = Color.Transparent;
			this.O_Oo.Oo.().BorderColor = Color.Transparent;
			this.O_Oo.Oo.().BorderStyle = BorderStyle.None;
			this.O_Oo.Oo.().ForeColor = Color.Black;
			this.O_Oo.Oo.().Location = new Point(18, 311);
			this.O_Oo.Oo.().Name = "OnlyShowImage";
			this.O_Oo.Oo.().Padding = new Padding(1, 1, 1, 1);
			this.O_Oo.Oo.().Size = new Size(86, 18);
			this.O_Oo.Oo.().TabIndex = 1;
			this.O_Oo.Oo.().Text = "仅显示图片";
			this.O_Oo.Oo.().UseVisualStyleBackColor = true;
			this.O_Oo.Oo.().Value = null;
			this.ooOo.___O.().Location = new Point(457, 311);
			this.ooOo.___O.().Name = "btnDeleteRows2";
			this.ooOo.___O.().Size = new Size(77, 23);
			this.ooOo.___O.().TabIndex = 3;
			this.ooOo.___O.().Text = "删除行";
			this.ooOo.___O.().UseVisualStyleBackColor = true;
			this.o_oo____0_o._o.().DialogResult = DialogResult.Cancel;
			this.o_oo____0_o._o.().Location = new Point(294, 513);
			this.o_oo____0_o._o.().Name = "btnCancel";
			this.o_oo____0_o._o.().Size = new Size(75, 23);
			this.o_oo____0_o._o.().TabIndex = 2;
			this.o_oo____0_o._o.().Text = "取消";
			this.o_oo____0_o._o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(583, 548);
			base.Controls.Add(this.o_oo____0_o._o.());
			base.Controls.Add(this.oo0_O0_0O.0_.());
			base.Controls.Add(this.oO_oO._.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.o_oo.l.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "列属性";
			((ISupportInitialize)this.oo0_O0_0O.0_.()).EndInit();
			this.O_Oo.Oo.().ResumeLayout(false);
			this.O_Oo.Oo.().PerformLayout();
			((ISupportInitialize)this.O.ooOO_o___.()).EndInit();
			((ISupportInitialize)this.o.Oo0.()).EndInit();
			((ISupportInitialize)this.O_Oo.Oo.()).EndInit();
			((ISupportInitialize)this.o.Oo0.()).EndInit();
			((ISupportInitialize)this.Oo.0OOo.()).EndInit();
			((ISupportInitialize)this.O_0._o.()).EndInit();
			((ISupportInitialize)this.oO_oO._.()).EndInit();
			this.oO_oO._.().ResumeLayout(false);
			this.o0OoOOo.OOO0.().ResumeLayout(false);
			this.o.Oo0.().ResumeLayout(false);
			((ISupportInitialize)this.O_O0__.00000.()).EndInit();
			((ISupportInitialize)this.o0o_O_O.__0o.()).EndInit();
			((ISupportInitialize)this.o.Oo0.()).EndInit();
			this.OOoO._.().ResumeLayout(false);
			this.OOoO._.().PerformLayout();
			((ISupportInitialize)this.O_Oo.Oo.()).EndInit();
			((ISupportInitialize)this.Oo_o0.O0.()).EndInit();
			((ISupportInitialize)this.oO_O_0._o00.()).EndInit();
			((ISupportInitialize)this.O.0__00_OO.()).EndInit();
			((ISupportInitialize)this.OOoO._.()).EndInit();
			((ISupportInitialize)this.OOoO._.()).EndInit();
			this.o0O.oo0O___.().ResumeLayout(false);
			this.o0O.oo0O___.().PerformLayout();
			((ISupportInitialize)this.oO_oO._.()).EndInit();
			((ISupportInitialize)this.OO.0o_.()).EndInit();
			((ISupportInitialize)this.O_Oo.Oo.()).EndInit();
			((ISupportInitialize)this.ooOo.___O.()).EndInit();
			((ISupportInitialize)this.o_oo____0_o._o.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x0016DB31 File Offset: 0x0016BD31
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.Ooo0OO0.;
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x0016DB3C File Offset: 0x0016BD3C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.0o_0_O_o.);
			C1Button o.Ooo0OO0. = this.O.Ooo0OO0.;
			if (o.Ooo0OO0. != null)
			{
				o.Ooo0OO0..Click -= value;
			}
			this.O.Ooo0OO0. = A_0;
			o.Ooo0OO0. = this.O.Ooo0OO0.;
			if (o.Ooo0OO0. != null)
			{
				o.Ooo0OO0..Click += value;
			}
		}

		// Token: 0x060034D6 RID: 13526 RVA: 0x0016DB7F File Offset: 0x0016BD7F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.0_oO0_o.;
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x0016DB88 File Offset: 0x0016BD88
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_0_o._O_.);
			C1Button o.0_oO0_o. = this.O.0_oO0_o.;
			if (o.0_oO0_o. != null)
			{
				o.0_oO0_o..Click -= value;
			}
			this.O.0_oO0_o. = A_0;
			o.0_oO0_o. = this.O.0_oO0_o.;
			if (o.0_oO0_o. != null)
			{
				o.0_oO0_o..Click += value;
			}
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x0016DBCB File Offset: 0x0016BDCB
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o_.0o0oO_0.;
		}

		// Token: 0x060034D9 RID: 13529 RVA: 0x0016DBD3 File Offset: 0x0016BDD3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o_.0o0oO_0. = A_0;
		}

		// Token: 0x060034DA RID: 13530 RVA: 0x0016DBDC File Offset: 0x0016BDDC
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.ooOo_oo_0._.;
		}

		// Token: 0x060034DB RID: 13531 RVA: 0x0016DBE4 File Offset: 0x0016BDE4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.ooOo_oo_0._. = A_0;
		}

		// Token: 0x060034DC RID: 13532 RVA: 0x0016DBED File Offset: 0x0016BDED
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_.o_.;
		}

		// Token: 0x060034DD RID: 13533 RVA: 0x0016DBF5 File Offset: 0x0016BDF5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_.o_. = A_0;
		}

		// Token: 0x060034DE RID: 13534 RVA: 0x0016DBFE File Offset: 0x0016BDFE
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o_.000Oo.;
		}

		// Token: 0x060034DF RID: 13535 RVA: 0x0016DC06 File Offset: 0x0016BE06
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o_.000Oo. = A_0;
		}

		// Token: 0x060034E0 RID: 13536 RVA: 0x0016DC0F File Offset: 0x0016BE0F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0Oo.0oo00_oo.;
		}

		// Token: 0x060034E1 RID: 13537 RVA: 0x0016DC17 File Offset: 0x0016BE17
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0Oo.0oo00_oo. = A_0;
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x0016DC20 File Offset: 0x0016BE20
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.ooOo_oo_0._.;
		}

		// Token: 0x060034E3 RID: 13539 RVA: 0x0016DC28 File Offset: 0x0016BE28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			this.ooOo_oo_0._. = A_0;
		}

		// Token: 0x060034E4 RID: 13540 RVA: 0x0016DC31 File Offset: 0x0016BE31
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooo0_0O00.oO.;
		}

		// Token: 0x060034E5 RID: 13541 RVA: 0x0016DC39 File Offset: 0x0016BE39
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooo0_0O00.oO. = A_0;
		}

		// Token: 0x060034E6 RID: 13542 RVA: 0x0016DC42 File Offset: 0x0016BE42
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o.000Oo.;
		}

		// Token: 0x060034E7 RID: 13543 RVA: 0x0016DC4C File Offset: 0x0016BE4C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.o0_ooO.O0O.);
			C1ComboBox c1ComboBox = this.o.000Oo.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o.000Oo. = A_0;
			c1ComboBox = this.o.000Oo.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x060034E8 RID: 13544 RVA: 0x0016DC8F File Offset: 0x0016BE8F
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O__0o_.O_.;
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x0016DC97 File Offset: 0x0016BE97
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.O__0o_.O_. = A_0;
		}

		// Token: 0x060034EA RID: 13546 RVA: 0x0016DCA0 File Offset: 0x0016BEA0
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O0o.OOo0.;
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x0016DCA8 File Offset: 0x0016BEA8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O0o.OOo0. = A_0;
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x0016DCB1 File Offset: 0x0016BEB1
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O__0o_.O_.;
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x0016DCB9 File Offset: 0x0016BEB9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.O__0o_.O_. = A_0;
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x0016DCC2 File Offset: 0x0016BEC2
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OoO0.0_OO0O.;
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x0016DCCC File Offset: 0x0016BECC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_.0oO0_OoOOo.);
			C1Button ooO0.0_OO0O. = this.OoO0.0_OO0O.;
			if (ooO0.0_OO0O. != null)
			{
				ooO0.0_OO0O..Click -= value;
			}
			this.OoO0.0_OO0O. = A_0;
			ooO0.0_OO0O. = this.OoO0.0_OO0O.;
			if (ooO0.0_OO0O. != null)
			{
				ooO0.0_OO0O..Click += value;
			}
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x0016DD0F File Offset: 0x0016BF0F
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o.000Oo.;
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x0016DD17 File Offset: 0x0016BF17
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o.000Oo. = A_0;
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x0016DD20 File Offset: 0x0016BF20
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOooo__o.0o.;
		}

		// Token: 0x060034F3 RID: 13555 RVA: 0x0016DD28 File Offset: 0x0016BF28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_.O_.);
			C1Button ooooo__o.0o. = this.OOooo__o.0o.;
			if (ooooo__o.0o. != null)
			{
				ooooo__o.0o..Click -= value;
			}
			this.OOooo__o.0o. = A_0;
			ooooo__o.0o. = this.OOooo__o.0o.;
			if (ooooo__o.0o. != null)
			{
				ooooo__o.0o..Click += value;
			}
		}

		// Token: 0x060034F4 RID: 13556 RVA: 0x0016DD6B File Offset: 0x0016BF6B
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O0o.OOo0.;
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x0016DD74 File Offset: 0x0016BF74
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.Oo.0OOo.);
			OwnerDrawCellEventHandler value2 = new OwnerDrawCellEventHandler(this.o0.__oOOO0.);
			C1FlexGrid o0o.OOo0. = this.O0o.OOo0.;
			if (o0o.OOo0. != null)
			{
				o0o.OOo0..CellButtonClick -= value;
				o0o.OOo0..OwnerDrawCell -= value2;
			}
			this.O0o.OOo0. = A_0;
			o0o.OOo0. = this.O0o.OOo0.;
			if (o0o.OOo0. != null)
			{
				o0o.OOo0..CellButtonClick += value;
				o0o.OOo0..OwnerDrawCell += value2;
			}
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x0016DDD2 File Offset: 0x0016BFD2
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_O_0.0000o.;
		}

		// Token: 0x060034F7 RID: 13559 RVA: 0x0016DDDC File Offset: 0x0016BFDC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoO0O.o.);
			C1Button o_O_0.0000o. = this.O_O_0.0000o.;
			if (o_O_0.0000o. != null)
			{
				o_O_0.0000o..Click -= value;
			}
			this.O_O_0.0000o. = A_0;
			o_O_0.0000o. = this.O_O_0.0000o.;
			if (o_O_0.0000o. != null)
			{
				o_O_0.0000o..Click += value;
			}
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x0016DE1F File Offset: 0x0016C01F
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_.0o0oO_0.;
		}

		// Token: 0x060034F9 RID: 13561 RVA: 0x0016DE27 File Offset: 0x0016C027
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_.0o0oO_0. = A_0;
		}

		// Token: 0x060034FA RID: 13562 RVA: 0x0016DE30 File Offset: 0x0016C030
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.oo0.;
		}

		// Token: 0x060034FB RID: 13563 RVA: 0x0016DE38 File Offset: 0x0016C038
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.oo0. = A_0;
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x0016DE41 File Offset: 0x0016C041
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o_.0o0oO_0.;
		}

		// Token: 0x060034FD RID: 13565 RVA: 0x0016DE4C File Offset: 0x0016C04C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.OOo_0o._Oo.);
			C1CheckBox c1CheckBox = this.o_.0o0oO_0.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged -= value;
			}
			this.o_.0o0oO_0. = A_0;
			c1CheckBox = this.o_.0o0oO_0.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged += value;
			}
		}

		// Token: 0x060034FE RID: 13566 RVA: 0x0016DE8F File Offset: 0x0016C08F
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.ooOo_oo_0._.;
		}

		// Token: 0x060034FF RID: 13567 RVA: 0x0016DE97 File Offset: 0x0016C097
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.ooOo_oo_0._. = A_0;
		}

		// Token: 0x06003500 RID: 13568 RVA: 0x0016DEA0 File Offset: 0x0016C0A0
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O0o.OOo0.;
		}

		// Token: 0x06003501 RID: 13569 RVA: 0x0016DEA8 File Offset: 0x0016C0A8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.O0o.OOo0. = A_0;
		}

		// Token: 0x06003502 RID: 13570 RVA: 0x0016DEB1 File Offset: 0x0016C0B1
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o_.00_00.;
		}

		// Token: 0x06003503 RID: 13571 RVA: 0x0016DEB9 File Offset: 0x0016C0B9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o_.00_00. = A_0;
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x0016DEC2 File Offset: 0x0016C0C2
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.o_.0o0oO_0.;
		}

		// Token: 0x06003505 RID: 13573 RVA: 0x0016DECC File Offset: 0x0016C0CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.Oo.0OOo.);
			PropertyGrid propertyGrid = this.o_.0o0oO_0.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged -= value;
			}
			this.o_.0o0oO_0. = A_0;
			propertyGrid = this.o_.0o0oO_0.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged += value;
			}
		}

		// Token: 0x06003506 RID: 13574 RVA: 0x0016DF0F File Offset: 0x0016C10F
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_.000Oo.;
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x0016DF17 File Offset: 0x0016C117
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_.000Oo. = A_0;
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x0016DF20 File Offset: 0x0016C120
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO_0._OO_o_o_.;
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x0016DF28 File Offset: 0x0016C128
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO_0._OO_o_o_. = A_0;
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x0016DF31 File Offset: 0x0016C131
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O0_oO0_0O.O.;
		}

		// Token: 0x0600350B RID: 13579 RVA: 0x0016DF39 File Offset: 0x0016C139
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O0_oO0_0O.O. = A_0;
		}

		// Token: 0x0600350C RID: 13580 RVA: 0x0016DF42 File Offset: 0x0016C142
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.ooo0_0O00.oO.;
		}

		// Token: 0x0600350D RID: 13581 RVA: 0x0016DF4C File Offset: 0x0016C14C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			OwnerDrawCellEventHandler value = new OwnerDrawCellEventHandler(this.Oo.0OOo.);
			C1FlexGrid c1FlexGrid = this.ooo0_0O00.oO.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.OwnerDrawCell -= value;
			}
			this.ooo0_0O00.oO. = A_0;
			c1FlexGrid = this.ooo0_0O00.oO.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.OwnerDrawCell += value;
			}
		}

		// Token: 0x0600350E RID: 13582 RVA: 0x0016DF8F File Offset: 0x0016C18F
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.o_.o_.;
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x0016DF98 File Offset: 0x0016C198
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			EventHandler value = new EventHandler(this.O0_O00.O_OOO0_.);
			C1NumericEdit c1NumericEdit = this.o_.o_.;
			if (c1NumericEdit != null)
			{
				c1NumericEdit.ValueChanged -= value;
			}
			this.o_.o_. = A_0;
			c1NumericEdit = this.o_.o_.;
			if (c1NumericEdit != null)
			{
				c1NumericEdit.ValueChanged += value;
			}
		}

		// Token: 0x06003510 RID: 13584 RVA: 0x0016DFDB File Offset: 0x0016C1DB
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO.oOoOO0_O_o.;
		}

		// Token: 0x06003511 RID: 13585 RVA: 0x0016DFE3 File Offset: 0x0016C1E3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO.oOoOO0_O_o. = A_0;
		}

		// Token: 0x06003512 RID: 13586 RVA: 0x0016DFEC File Offset: 0x0016C1EC
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.O0Oo.0oo00_oo.;
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x0016DFF4 File Offset: 0x0016C1F4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			EventHandler value = new EventHandler(this.oo.o0o.);
			C1NumericEdit o0Oo.0oo00_oo. = this.O0Oo.0oo00_oo.;
			if (o0Oo.0oo00_oo. != null)
			{
				o0Oo.0oo00_oo..ValueChanged -= value;
			}
			this.O0Oo.0oo00_oo. = A_0;
			o0Oo.0oo00_oo. = this.O0Oo.0oo00_oo.;
			if (o0Oo.0oo00_oo. != null)
			{
				o0Oo.0oo00_oo..ValueChanged += value;
			}
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x0016E037 File Offset: 0x0016C237
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO00OoO0_.0___.;
		}

		// Token: 0x06003515 RID: 13589 RVA: 0x0016E03F File Offset: 0x0016C23F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO00OoO0_.0___. = A_0;
		}

		// Token: 0x06003516 RID: 13590 RVA: 0x0016E048 File Offset: 0x0016C248
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0._OO_0_.;
		}

		// Token: 0x06003517 RID: 13591 RVA: 0x0016E050 File Offset: 0x0016C250
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.0OO_.);
			C1Button oo0._OO_0_. = this.Oo0._OO_0_.;
			if (oo0._OO_0_. != null)
			{
				oo0._OO_0_..Click -= value;
			}
			this.Oo0._OO_0_. = A_0;
			oo0._OO_0_. = this.Oo0._OO_0_.;
			if (oo0._OO_0_. != null)
			{
				oo0._OO_0_..Click += value;
			}
		}

		// Token: 0x06003518 RID: 13592 RVA: 0x0016E093 File Offset: 0x0016C293
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0.o0_.;
		}

		// Token: 0x06003519 RID: 13593 RVA: 0x0016E09C File Offset: 0x0016C29C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_.__ooOo.);
			C1Button c1Button = this.o0.o0_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0.o0_. = A_0;
			c1Button = this.o0.o0_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600351A RID: 13594 RVA: 0x0016E0DF File Offset: 0x0016C2DF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O00__0o0.O.;
		}

		// Token: 0x0600351B RID: 13595 RVA: 0x0016E0E8 File Offset: 0x0016C2E8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOO0__o.o.);
			C1Button o00__0o0.O. = this.O00__0o0.O.;
			if (o00__0o0.O. != null)
			{
				o00__0o0.O..Click -= value;
			}
			this.O00__0o0.O. = A_0;
			o00__0o0.O. = this.O00__0o0.O.;
			if (o00__0o0.O. != null)
			{
				o00__0o0.O..Click += value;
			}
		}

		// Token: 0x0600351C RID: 13596 RVA: 0x0016E12B File Offset: 0x0016C32B
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.O_0O.O_.;
		}

		// Token: 0x0600351D RID: 13597 RVA: 0x0016E133 File Offset: 0x0016C333
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.O_0O.O_. = A_0;
		}

		// Token: 0x0600351E RID: 13598 RVA: 0x0016E13C File Offset: 0x0016C33C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.O__Oooo.;
		}

		// Token: 0x0600351F RID: 13599 RVA: 0x0016E144 File Offset: 0x0016C344
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.O__Oooo. = A_0;
		}

		// Token: 0x06003520 RID: 13600 RVA: 0x0016E14D File Offset: 0x0016C34D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo_.__O0__O0.;
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x0016E158 File Offset: 0x0016C358
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo00O_o_o.__.);
			C1Button c1Button = this.oo_.__O0__O0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo_.__O0__O0. = A_0;
			c1Button = this.oo_.__O0__O0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003522 RID: 13602 RVA: 0x0016E19C File Offset: 0x0016C39C
		public g2(DataCol A_0)
		{
			base.Load += this.o0O.Oo0Oo.;
			base.FormClosed += this.O_O0__.00000.;
			this.Oo.0OOo.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.oO_oO._.()
			});
			foreach (C1FlexGrid c1FlexGrid in new C1FlexGrid[]
			{
				this.o.Oo0.(),
				this.oO_oO._.(),
				this.OOoO._.()
			})
			{
				c1FlexGrid.Styles.SelectedColumnHeader.Clear();
				c1FlexGrid.Styles.Alternate.Clear();
				c1FlexGrid.Styles.Focus.Clear();
				c1FlexGrid.Styles.Focus.MergeWith(c1FlexGrid.Styles.Normal);
				c1FlexGrid.FocusRect = FocusRectEnum.Solid;
				c1FlexGrid.AllowSorting = AllowSortingEnum.None;
			}
			this.O.0oOO_oooO_O. = A_0.Setting;
			this.o_.0o0oO_0. = A_0;
			this.O.0oOO_oooO_O. = O__OO0__O.O.__.(this.O.0oOO_oooO_O., false, '\v', false);
			this.O.0oOO_oooO_O. = this.O.0oOO_oooO_O..Decimals;
			this.oO_oO._.().CellButtonImage = a.oO0.oOO_O_.().ToBitmap();
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable == A_0.DataTable)
					{
						table.CloseRecordGrid();
						if (table.Cols.Contains(A_0.Name))
						{
							table.Cols[A_0.Name].CloseWindow();
						}
					}
				}
			}
			finally
			{
				IEnumerator<Table> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
		}

		// Token: 0x06003523 RID: 13603 RVA: 0x0016E364 File Offset: 0x0016C564
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num13;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.O_Oo.Oo.().Value = this.O.0oOO_oooO_O..DataMapFilter;
				IL_1F:
				num2 = 3;
				this.O.ooOO_o___.().Value = this.O.0oOO_oooO_O..DataMapSort;
				IL_37:
				num2 = 4;
				this.O_Oo.Oo.().Checked = !this.O.0oOO_oooO_O..ImageAndText;
				IL_52:
				num2 = 5;
				if (Operators.CompareString(this.O.0oOO_oooO_O..DataMap, "", true) <= 0)
				{
					goto IL_C9;
				}
				IL_6D:
				num2 = 6;
				string[] array = this.O.0oOO_oooO_O..DataMap.Split(new char[]
				{
					this.o.Oo0.().ClipSeparators[1]
				});
				IL_9A:
				num2 = 7;
				int num3 = array.Length - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_A8:
					num2 = 8;
					this.o.Oo0.().AddItem(array[i]);
					IL_BA:
					num2 = 9;
				}
				IL_C9:
				num2 = 10;
				this.o.Oo0.().AllowAddNew = true;
				IL_D8:
				num2 = 11;
				if (Operators.CompareString(this.O.0oOO_oooO_O..MultiDataMap, "", true) <= 0)
				{
					goto IL_218;
				}
				IL_F7:
				num2 = 12;
				string[] array2 = this.O.0oOO_oooO_O..MultiDataMap.Split(new char[]
				{
					this.OOoO._.().ClipSeparators[1]
				});
				IL_126:
				num2 = 13;
				this.OOoO._.().Cols.Count = array2[0].Split(new char[]
				{
					this.OOoO._.().ClipSeparators[0]
				}).Length;
				IL_15E:
				num2 = 14;
				int num4 = array2.Length - 1;
				for (int j = 0; j <= num4; j++)
				{
					IL_16E:
					num2 = 15;
					this.OOoO._.().AddItem(array2[j]);
					IL_182:
					num2 = 16;
				}
				IL_191:
				num2 = 17;
				int num5 = this.OOoO._.().Cols.Count - 1;
				for (int k = 0; k <= num5; k++)
				{
					IL_1AD:
					num2 = 18;
					if (this.OOoO._.().Cols[k].Width <= 0)
					{
						IL_1CA:
						num2 = 19;
						this.OOoO._.().Cols[k].Width = 100;
					}
					IL_1E6:
					num2 = 20;
				}
				IL_1F5:
				num2 = 21;
				this.oO_O_0._o00.().Value = this.OOoO._.().Cols.Count;
				IL_218:
				num2 = 22;
				this.OOoO._.().AllowAddNew = true;
				IL_227:
				num2 = 23;
				this.OOoO._.().Value = this.O.0oOO_oooO_O..MultiDataMapDisplayCol;
				IL_245:
				num2 = 24;
				this.O_Oo.Oo.().Value = this.O.0oOO_oooO_O..MultiDataMapValueCol;
				IL_263:
				num2 = 25;
				if (Operators.CompareString(this.O.0oOO_oooO_O..ImageMap, "", true) <= 0)
				{
					goto IL_2E1;
				}
				IL_27F:
				num2 = 26;
				string[] array3 = this.O.0oOO_oooO_O..ImageMap.Split(new char[]
				{
					this.oO_oO._.().ClipSeparators[1]
				});
				IL_2AE:
				num2 = 27;
				int num6 = array3.Length - 1;
				for (int l = 0; l <= num6; l++)
				{
					IL_2BE:
					num2 = 28;
					this.oO_oO._.().AddItem(array3[l]);
					IL_2D2:
					num2 = 29;
				}
				IL_2E1:
				num2 = 30;
				this.oO_oO._.().AllowAddNew = true;
				IL_2F0:
				num2 = 31;
				IEnumerator enumerator = O00O0_oo_.o0._OO.().Tables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataTable dataTable = (DataTable)obj;
					IL_314:
					num2 = 32;
					this.O_0._o.().Items.Add(dataTable.TableName);
					IL_32F:
					num2 = 33;
					if (Operators.CompareString(dataTable.TableName, this.O.0oOO_oooO_O..DataMapTable, true) == 0)
					{
						IL_34C:
						num2 = 34;
						this.O_0._o.().SelectedIndex = this.O_0._o.().Items.Count - 1;
					}
					IL_36C:
					num2 = 35;
				}
				IL_378:
				num2 = 36;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_390:
				num2 = 37;
				if (Operators.CompareString(this.O.0oOO_oooO_O..DataMapListColumns, "", true) != 0)
				{
					goto IL_3BF;
				}
				IL_3AB:
				num2 = 38;
				this.o.Oo0.().Checked = true;
				goto IL_47F;
				IL_3BF:
				num2 = 40;
				string[] array4 = this.O.0oOO_oooO_O..DataMapListColumns.Split(new char[]
				{
					','
				});
				IL_3DF:
				num2 = 41;
				foreach (string text in array4)
				{
					IL_3F2:
					num2 = 42;
					int num7 = this.oO_oO._.().Items.Count - 1;
					for (int n = 0; n <= num7; n++)
					{
						IL_40E:
						num2 = 43;
						if (Operators.CompareString(text.ToLower(), this.oO_oO._.().Items[n].ToString().ToLower(), true) == 0)
						{
							IL_43C:
							num2 = 44;
							this.oO_oO._.().SetItemChecked(n, true);
						}
						IL_44D:
						num2 = 45;
					}
					IL_45C:
					num2 = 46;
				}
				IL_470:
				num2 = 47;
				this.O_Oo_._.().Checked = true;
				IL_47F:
				num2 = 48;
				if (Operators.CompareString(this.O.0oOO_oooO_O..DataMapValueColumn, "", true) <= 0)
				{
					goto IL_50F;
				}
				IL_49B:
				num2 = 49;
				int num8 = this.Oo.0OOo.().Items.Count - 1;
				for (int num9 = 0; num9 <= num8; num9++)
				{
					IL_4B7:
					num2 = 50;
					if (Operators.CompareString(this.O.0oOO_oooO_O..DataMapValueColumn.ToLower(), this.Oo.0OOo.().Items[num9].ToString().ToLower(), true) == 0)
					{
						IL_4EE:
						num2 = 51;
						this.Oo.0OOo.().SelectedIndex = num9;
						break;
					}
					IL_500:
					num2 = 53;
				}
				IL_50F:
				num2 = 54;
				if (Operators.CompareString(this.O.0oOO_oooO_O..DataMapListColumn, "", true) <= 0)
				{
					goto IL_59F;
				}
				IL_52B:
				num2 = 55;
				int num10 = this.o.Oo0.().Items.Count - 1;
				for (int num11 = 0; num11 <= num10; num11++)
				{
					IL_547:
					num2 = 56;
					if (Operators.CompareString(this.O.0oOO_oooO_O..DataMapListColumn.ToLower(), this.o.Oo0.().Items[num11].ToString().ToLower(), true) == 0)
					{
						IL_57E:
						num2 = 57;
						this.o.Oo0.().SelectedIndex = num11;
						break;
					}
					IL_590:
					num2 = 59;
				}
				IL_59F:
				num2 = 60;
				if (this.O.0oOO_oooO_O..ImageMapType != ImageMapTypeEnum.有)
				{
					goto IL_5BF;
				}
				IL_5B0:
				num2 = 61;
				this.o0O.oo0O___.().TabVisible = true;
				IL_5BF:
				num2 = 62;
				if (this.O.0oOO_oooO_O..DataMapType != DataMapTypeEnum.数据表)
				{
					goto IL_5E4;
				}
				IL_5D0:
				num2 = 63;
				this.O_Oo.Oo.().TabVisible = true;
				goto IL_694;
				IL_5E4:
				num2 = 65;
				if (this.O.0oOO_oooO_O..DataMapType != DataMapTypeEnum.标准 && this.O.0oOO_oooO_O..DataMapType != DataMapTypeEnum.代码项目)
				{
					goto IL_674;
				}
				IL_603:
				num2 = 66;
				this.o.Oo0.().TabVisible = true;
				IL_612:
				num2 = 67;
				if (this.O.0oOO_oooO_O..DataMapType != DataMapTypeEnum.代码项目)
				{
					goto IL_694;
				}
				IL_623:
				num2 = 68;
				this.o.Oo0.().Cols[0].Caption = "代码";
				IL_641:
				num2 = 69;
				this.o.Oo0.().Cols[1].Caption = "对应值";
				IL_65F:
				num2 = 70;
				this.o.Oo0.().Text = "代码项目";
				goto IL_694;
				IL_674:
				num2 = 72;
				if (this.O.0oOO_oooO_O..DataMapType != DataMapTypeEnum.多列)
				{
					goto IL_694;
				}
				IL_685:
				num2 = 73;
				this.OOoO._.().TabVisible = true;
				IL_694:
				num2 = 74;
				this.O_Oo.Oo.().SelectedObject = new Oo0000O_oO0(this.O.0oOO_oooO_O., new string[0], false, false);
				IL_6B5:
				num2 = 75;
				this.oO_oO._.().SelectedTab = this.oO_oO._.().TabPages[0];
				IL_6D4:
				goto IL_856;
				IL_6D9:
				int num12 = num13 + 1;
				num13 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num12);
				IL_817:
				goto IL_84B;
				IL_819:
				num13 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_829:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num13 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_819;
			}
			IL_84B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_856:
			if (num13 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003524 RID: 13604 RVA: 0x0016EBEC File Offset: 0x0016CDEC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable == this.o_.0o0oO_0..DataTable && table.Grid.Cols.Contains(this.o_.0o0oO_0..Name))
					{
						table.Grid.Cols[this.o_.0o0oO_0..Name].ComboList = null;
					}
				}
			}
			finally
			{
				IEnumerator<Table> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			C1FlexGrid c1FlexGrid = this.o.Oo0.();
			c1FlexGrid.AllowAddNew = false;
			int num = c1FlexGrid.Rows.Count - 1;
			int @fixed = c1FlexGrid.Rows.Fixed;
			for (int i = num; i >= @fixed; i += -1)
			{
				if (Operators.CompareString(c1FlexGrid.GetDataDisplay(i, 0), "", true) == 0)
				{
					c1FlexGrid.RemoveItem(i);
				}
			}
			if (c1FlexGrid.Rows.Count > c1FlexGrid.Rows.Fixed)
			{
				this.O.0oOO_oooO_O..DataMap = c1FlexGrid.GetCellRange(c1FlexGrid.Rows.Fixed, c1FlexGrid.Cols.Fixed, c1FlexGrid.Rows.Count - 1, c1FlexGrid.Cols.Count - 1).Clip;
			}
			else
			{
				this.O.0oOO_oooO_O..DataMap = "";
			}
			this.O.0oOO_oooO_O..MultiDataMapDisplayCol = Math.Min(Conversions.ToInteger(this.OOoO._.().Value), this.OOoO._.().Cols.Count - 1);
			this.O.0oOO_oooO_O..MultiDataMapValueCol = Math.Min(Conversions.ToInteger(this.O_Oo.Oo.().Value), this.OOoO._.().Cols.Count - 1);
			C1FlexGrid c1FlexGrid2 = this.OOoO._.();
			c1FlexGrid2.AllowAddNew = false;
			int num2 = c1FlexGrid2.Rows.Count - 1;
			int fixed2 = c1FlexGrid2.Rows.Fixed;
			for (int j = num2; j >= fixed2; j += -1)
			{
				if (Operators.CompareString(c1FlexGrid2.GetDataDisplay(j, this.O.0oOO_oooO_O..MultiDataMapValueCol), "", true) == 0)
				{
					c1FlexGrid2.RemoveItem(j);
				}
			}
			if (c1FlexGrid2.Rows.Count > c1FlexGrid2.Rows.Fixed)
			{
				this.O.0oOO_oooO_O..MultiDataMap = c1FlexGrid2.GetCellRange(c1FlexGrid2.Rows.Fixed, c1FlexGrid2.Cols.Fixed, c1FlexGrid2.Rows.Count - 1, c1FlexGrid2.Cols.Count - 1).Clip;
			}
			else
			{
				this.O.0oOO_oooO_O..MultiDataMap = "";
			}
			C1FlexGrid c1FlexGrid3 = this.oO_oO._.();
			c1FlexGrid3.AllowAddNew = false;
			int num3 = c1FlexGrid3.Rows.Count - 1;
			int fixed3 = c1FlexGrid3.Rows.Fixed;
			for (int k = num3; k >= fixed3; k += -1)
			{
				if (Operators.CompareString(c1FlexGrid3.GetDataDisplay(k, 0), "", true) == 0)
				{
					c1FlexGrid3.RemoveItem(k);
				}
			}
			if (c1FlexGrid3.Rows.Count > c1FlexGrid3.Rows.Fixed)
			{
				this.O.0oOO_oooO_O..ImageMap = c1FlexGrid3.GetCellRange(c1FlexGrid3.Rows.Fixed, c1FlexGrid3.Cols.Fixed, c1FlexGrid3.Rows.Count - 1, c1FlexGrid3.Cols.Count - 1).Clip;
			}
			else
			{
				this.O.0oOO_oooO_O..ImageMap = "";
			}
			this.O.0oOO_oooO_O..DataMapTable = this.O_0._o.().Text;
			this.O.0oOO_oooO_O..DataMapValueColumn = this.Oo.0OOo.().Text;
			this.O.0oOO_oooO_O..DataMapListColumn = this.o.Oo0.().Text;
			this.O.0oOO_oooO_O..DataMapListColumns = "";
			this.O.0oOO_oooO_O..DataMapFilter = this.O_Oo.Oo.().Text;
			this.O.0oOO_oooO_O..DataMapSort = this.O.ooOO_o___.().Text;
			if (this.O_Oo_._.().Checked)
			{
				int num4 = this.oO_oO._.().Items.Count - 1;
				for (int l = 0; l <= num4; l++)
				{
					if (this.oO_oO._.().GetItemChecked(l))
					{
						if (Operators.CompareString(this.O.0oOO_oooO_O..DataMapListColumns, "", true) > 0)
						{
							this.O.0oOO_oooO_O..DataMapListColumns = this.O.0oOO_oooO_O..DataMapListColumns + ",";
						}
						this.O.0oOO_oooO_O..DataMapListColumns = this.O.0oOO_oooO_O..DataMapListColumns + this.oO_oO._.().Items[l].ToString();
					}
				}
			}
			this.O.0oOO_oooO_O..Apply();
			if (this.O.0oOO_oooO_O. != this.O.0oOO_oooO_O..Decimals && Operators.CompareString(this.o_.0o0oO_0..DataTable.DataServer, "", true) == 0 && !this.o_.0o0oO_0..IsTemporary && (this.o_.0o0oO_0..DataTable.frd_IsInnerTable || (this.o_.0o0oO_0..DataTable.frd_IsOuterTable && !O__OO0__O.OO_.0oo00Oo0O_.(this.o_.0o0oO_0..DataTable.frd_Connection))) && this.o_.0o0oO_0..BaseColumn.DataType == typeof(decimal))
			{
				OleDbCommand oleDbCommand = new OleDbCommand();
				oleDbCommand.Connection = this.o_.0o0oO_0..DataTable.frd_Connection;
				if (this.o_.0o0oO_0..DataTable.frd_Connection == O00O0_oo_.O_._0o_Oo0.())
				{
					oleDbCommand.CommandText = string.Concat(new string[]
					{
						"ALTER TABLE [~TMPCLP",
						this.o_.0o0oO_0..DataTable.Name,
						"] ALTER COLUMN [",
						this.o_.0o0oO_0..Name,
						"] DECIMAl(28,",
						Conversions.ToString(this.O.0oOO_oooO_O..Decimals),
						")"
					});
				}
				else if (O__OO0__O.oO_OO0.OOoOO.(this.o_.0o0oO_0..DataTable.frd_Connection))
				{
					oleDbCommand.CommandText = string.Concat(new string[]
					{
						"ALTER TABLE [",
						this.o_.0o0oO_0..DataTable.o_oO._..Trim(new char[]
						{
							'[',
							']'
						}),
						"] ALTER COLUMN [",
						this.o_.0o0oO_0..Name,
						"] numeric(28,",
						Conversions.ToString(this.O.0oOO_oooO_O..Decimals),
						")"
					});
				}
				else
				{
					oleDbCommand.CommandText = string.Concat(new string[]
					{
						"ALTER TABLE [",
						this.o_.0o0oO_0..DataTable.o_oO._..Trim(new char[]
						{
							'[',
							']'
						}),
						"] ALTER COLUMN [",
						this.o_.0o0oO_0..Name,
						"] DECIMAl(28,",
						Conversions.ToString(this.O.0oOO_oooO_O..Decimals),
						")"
					});
				}
				try
				{
					this.o_.0o0oO_0..DataTable.frd_Connection.Open();
					oleDbCommand.ExecuteNonQuery();
					this.o_.0o0oO_0..DataTable.oO0._o.();
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
				finally
				{
					this.o_.0o0oO_0..DataTable.frd_Connection.Close();
				}
			}
			if (!this.o_.0o0oO_0..DataTable.AddByCode)
			{
				this.o_.0o0oO_0..ooO.O.(true);
			}
			if (this.o_.0o0oO_0..AutoOpen)
			{
				OO_00oOO.Tables[this.o_.0o0oO_0..BaseColumn.Table.TableName].Cols[this.o_.0o0oO_0..Name].OpenWindow(0);
			}
		}

		// Token: 0x06003525 RID: 13605 RVA: 0x0016F3E0 File Offset: 0x0016D5E0
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (A_1.KeyChar == '|')
			{
				A_1.Handled = true;
			}
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x0016F3F4 File Offset: 0x0016D5F4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.Oo0.().Selection.TopRow >= 1)
			{
				int topRow = this.o.Oo0.().Selection.TopRow;
				int bottomRow = this.o.Oo0.().Selection.BottomRow;
				int num = topRow;
				int num2 = bottomRow;
				for (int i = num; i <= num2; i++)
				{
					this.o.Oo0.().RemoveItem(topRow);
				}
				this.o.Oo0.().Focus();
			}
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x0016F46C File Offset: 0x0016D66C
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = O00O0_oo_.oo0Oo.0___oOoO.();
			openFileDialog.FilterIndex = 0;
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string text = O0_0_O__.o_0O_0oo.oo0.(openFileDialog.FileName);
				if (Operators.CompareString(text, "", true) > 0)
				{
					this.oO_oO._.().SetData(A_1.Row, A_1.Col, text);
				}
			}
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x0016F4D4 File Offset: 0x0016D6D4
		private void <<EMPTY_NAME>>(object A_0, OwnerDrawCellEventArgs A_1)
		{
			if (A_1.Col == 1 && Operators.CompareString(A_1.Text, "", true) > 0)
			{
				A_1.Image = OO_00oOO.GetImage(A_1.Text);
			}
		}

		// Token: 0x06003529 RID: 13609 RVA: 0x0016F504 File Offset: 0x0016D704
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO_oO._.().Items.Clear();
			this.Oo.0OOo.().Items.Clear();
			this.o.Oo0.().Items.Clear();
			this.o.Oo0.().Checked = true;
			DataTable dataTable = O00O0_oo_.o0._OO.().Tables[this.O_0._o.().Text];
			try
			{
				foreach (object obj in dataTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (!O__OO0__O.oO0.o0O..Contains(dataColumn.ColumnName))
					{
						this.oO_oO._.().Items.Add(dataColumn.ColumnName);
						this.o.Oo0.().Items.Add(dataColumn.ColumnName);
						this.Oo.0OOo.().Items.Add(dataColumn.ColumnName);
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
			this.Oo.0OOo.().SelectedIndex = 0;
			this.o.Oo0.().SelectedIndex = 0;
		}

		// Token: 0x0600352A RID: 13610 RVA: 0x0016F624 File Offset: 0x0016D824
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.O_0._o.().Text, "", true) != 0 && OO_00oOO.DataTables.Contains(this.O_0._o.().Text))
			{
				this.O_Oo.Oo.().Value = OO_00oOO.DataTables[this.O_0._o.().Text].ooo_oO0O_.o0O.(this.O_Oo.Oo.().Text, true);
			}
		}

		// Token: 0x0600352B RID: 13611 RVA: 0x0016F691 File Offset: 0x0016D891
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O__OO0__O.oO_OO0.OOoOO.(this.O.0oOO_oooO_O., this.O.0oOO_oooO_O., '\v');
		}

		// Token: 0x0600352C RID: 13612 RVA: 0x0016F6A8 File Offset: 0x0016D8A8
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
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
				if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "DataMapType", true) != 0)
				{
					goto IL_154;
				}
				IL_29:
				num2 = 3;
				this.o.Oo0.().TabVisible = (this.O.0oOO_oooO_O..DataMapType == DataMapTypeEnum.标准 || this.O.0oOO_oooO_O..DataMapType == DataMapTypeEnum.代码项目);
				IL_55:
				num2 = 4;
				this.O_Oo.Oo.().TabVisible = (this.O.0oOO_oooO_O..DataMapType == DataMapTypeEnum.数据表);
				IL_70:
				num2 = 5;
				this.OOoO._.().TabVisible = (this.O.0oOO_oooO_O..DataMapType == DataMapTypeEnum.多列);
				IL_8B:
				num2 = 6;
				if (!this.o.Oo0.().TabVisible)
				{
					goto IL_28D;
				}
				IL_9D:
				num2 = 7;
				if (this.O.0oOO_oooO_O..DataMapType != DataMapTypeEnum.标准)
				{
					goto IL_100;
				}
				IL_AD:
				num2 = 8;
				this.o.Oo0.().Cols[0].Caption = "数据";
				IL_CA:
				num2 = 9;
				this.o.Oo0.().Cols[1].Caption = "显示值";
				IL_E8:
				num2 = 10;
				this.o.Oo0.().Text = "数据字典";
				goto IL_28D;
				IL_100:
				num2 = 12;
				this.o.Oo0.().Cols[0].Caption = "代码";
				IL_11E:
				num2 = 13;
				this.o.Oo0.().Cols[1].Caption = "对应值";
				IL_13C:
				num2 = 14;
				this.o.Oo0.().Text = "代码项目";
				goto IL_28D;
				IL_154:
				num2 = 16;
				if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "ImageMapType", true) != 0)
				{
					goto IL_195;
				}
				IL_174:
				num2 = 17;
				this.o0O.oo0O___.().TabVisible = (this.O.0oOO_oooO_O..ImageMapType == ImageMapTypeEnum.有);
				goto IL_28D;
				IL_195:
				num2 = 19;
				if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "ExtendColumnType", true) != 0 && Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "Remote", true) != 0)
				{
					goto IL_1F8;
				}
				IL_1D2:
				num2 = 20;
				this.O_Oo.Oo.().SelectedObject = new Oo0000O_oO0(this.O.0oOO_oooO_O., new string[0], false, false);
				goto IL_28D;
				IL_1F8:
				num2 = 22;
				if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "DefaultValue", true) != 0)
				{
					goto IL_28D;
				}
				IL_218:
				num2 = 23;
				if (Operators.CompareString(this.O.0oOO_oooO_O..DefaultValue, "", true) <= 0)
				{
					goto IL_28D;
				}
				IL_234:
				num2 = 24;
				if (Conversions.ToBoolean(OO_00oOO.TryEval(this.O.0oOO_oooO_O..DefaultValue, this.o_.0o0oO_0..DataTable.DataRows[0])))
				{
					goto IL_28D;
				}
				IL_264:
				num2 = 25;
				this.O.0oOO_oooO_O..DefaultValue = "";
				IL_277:
				num2 = 26;
				MessageBox.Show("默认值表达式无效！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_28D:
				goto IL_34B;
				IL_292:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_30C:
				goto IL_340;
				IL_30E:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_31E:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_30E;
			}
			IL_340:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_34B:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600352D RID: 13613 RVA: 0x0016FA24 File Offset: 0x0016DC24
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num = this.o.Oo0.().Row;
			if (num < 1)
			{
				num = 1;
			}
			this.o.Oo0.().AddItem("", num);
			this.o.Oo0.().Row = num;
			this.o.Oo0.().Focus();
		}

		// Token: 0x0600352E RID: 13614 RVA: 0x0016FA70 File Offset: 0x0016DC70
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OOoO._.().Cols.Count = Conversions.ToInteger(this.oO_O_0._o00.().Value);
			int num = this.OOoO._.().Cols.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (this.OOoO._.().Cols[i].Width <= 0)
				{
					this.OOoO._.().Cols[i].Width = 100;
				}
			}
		}

		// Token: 0x0600352F RID: 13615 RVA: 0x0016FAF0 File Offset: 0x0016DCF0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Conversions.ToInteger(this.OOoO._.().Value) > this.OOoO._.().Cols.Count - 1)
			{
				this.OOoO._.().Value = this.OOoO._.().Cols.Count - 1;
			}
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x0016FB44 File Offset: 0x0016DD44
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num = this.OOoO._.().Row;
			if (num < 1)
			{
				num = 1;
			}
			this.OOoO._.().AddItem("", num);
			this.OOoO._.().Row = num;
			this.OOoO._.().Focus();
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x0016FB90 File Offset: 0x0016DD90
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OOoO._.().Selection.TopRow >= 1)
			{
				int topRow = this.OOoO._.().Selection.TopRow;
				int bottomRow = this.OOoO._.().Selection.BottomRow;
				int num = topRow;
				int num2 = bottomRow;
				for (int i = num; i <= num2; i++)
				{
					this.OOoO._.().RemoveItem(topRow);
				}
				this.OOoO._.().Focus();
			}
		}

		// Token: 0x06003532 RID: 13618 RVA: 0x0016FC05 File Offset: 0x0016DE05
		private void <<EMPTY_NAME>>(object A_0, OwnerDrawCellEventArgs A_1)
		{
			if (A_1.Row == 0)
			{
				A_1.Text = "第" + Conversions.ToString(A_1.Col) + "列";
			}
		}

		// Token: 0x06003533 RID: 13619 RVA: 0x0016FC2F File Offset: 0x0016DE2F
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0oOO_oooO_O..ImageAndText = !this.O_Oo.Oo.().Checked;
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x0016FC4C File Offset: 0x0016DE4C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oO_oO._.().Selection.TopRow >= 1)
			{
				int topRow = this.oO_oO._.().Selection.TopRow;
				int bottomRow = this.oO_oO._.().Selection.BottomRow;
				int num = topRow;
				int num2 = bottomRow;
				for (int i = num; i <= num2; i++)
				{
					this.oO_oO._.().RemoveItem(topRow);
				}
				this.oO_oO._.().Focus();
			}
		}

		// Token: 0x06003535 RID: 13621 RVA: 0x0016FCC4 File Offset: 0x0016DEC4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num = this.oO_oO._.().Row;
			if (num < 1)
			{
				num = 1;
			}
			this.oO_oO._.().AddItem("", num);
			this.oO_oO._.().Row = num;
			this.oO_oO._.().Focus();
		}

		// Token: 0x06003536 RID: 13622 RVA: 0x0016FD0D File Offset: 0x0016DF0D
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400153A RID: 5434
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400153B RID: 5435
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400153C RID: 5436
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400153D RID: 5437
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400153E RID: 5438
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400153F RID: 5439
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001540 RID: 5440
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001541 RID: 5441
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001542 RID: 5442
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001543 RID: 5443
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001544 RID: 5444
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001545 RID: 5445
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001546 RID: 5446
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04001547 RID: 5447
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001548 RID: 5448
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001549 RID: 5449
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400154A RID: 5450
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400154B RID: 5451
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400154C RID: 5452
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400154D RID: 5453
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400154E RID: 5454
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400154F RID: 5455
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001550 RID: 5456
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001551 RID: 5457
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001552 RID: 5458
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04001553 RID: 5459
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x04001554 RID: 5460
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001555 RID: 5461
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001556 RID: 5462
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04001557 RID: 5463
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001558 RID: 5464
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001559 RID: 5465
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400155A RID: 5466
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x0400155B RID: 5467
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400155C RID: 5468
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400155D RID: 5469
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400155E RID: 5470
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400155F RID: 5471
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001560 RID: 5472
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001561 RID: 5473
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001562 RID: 5474
		private DataColumnProperty <<EMPTY_NAME>>;

		// Token: 0x04001563 RID: 5475
		private DataCol <<EMPTY_NAME>>;

		// Token: 0x04001564 RID: 5476
		private string <<EMPTY_NAME>>;

		// Token: 0x04001565 RID: 5477
		private int <<EMPTY_NAME>>;

		// Token: 0x04001566 RID: 5478
		private static Assembly <<EMPTY_NAME>>;
	}
}
