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
	// Token: 0x020000DF RID: 223
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class di : Form
	{
		// Token: 0x06000B7B RID: 2939 RVA: 0x0005F874 File Offset: 0x0005DA74
		public di()
		{
			base.Load += this.o0_.o_Ooooo_oo.;
			base.FormClosed += this.oO00.oO00.;
			this.O0oOoOo.O0_OO. = false;
			this.o._00O.();
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0005F8B0 File Offset: 0x0005DAB0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O0oOoOo.O0_OO. != null)
				{
					this.O0oOoOo.O0_OO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0005F8F0 File Offset: 0x0005DAF0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(di));
			this.O00O.0O00o.(new GroupBox());
			this.o0_OOOoO.000O0.(new C1ComboBox());
			this.O0__O._O0oO.(new Label());
			this.O_o.0.(new C1ComboBox());
			this.oO__o_OOo0.O.(new Label());
			this.OO_o00.o_0OOO.(new C1ComboBox());
			this.O_00.o_0_OO_.(new Label());
			this.O._Oo0.(new GroupBox());
			this.O_o000oOOoo.O.(new C1ComboBox());
			this.OO_O_O_.o0o___.(new Label());
			this.oo__.O.(new C1ComboBox());
			this.OOooo0.o0_.(new C1ComboBox());
			this.Oo_0O._.(new Label());
			this.O._o_o.(new Label());
			this.O.oo000.(new C1ComboBox());
			this.oO_0_OO_OO.o.(new Label());
			this.O.Ooo0o_OoO.(new C1TextBox());
			this.oOo_.0O.(new RadioButton());
			this.OO_.0o.(new RadioButton());
			this.OOO00o0.Oo_O0o.(new C1TextBox());
			this.OOO0_0.0o000_o.(new GroupBox());
			this.OOO.oooo0.(new C1ComboBox());
			this.O.O0___00OO.(new Label());
			this.OO0__.ooooO0o.(new C1ComboBox());
			this.o0O_000o0.0.(new Label());
			this.oO0_OOo_o0.o_.(new C1ComboBox());
			this.O__00___0O.0.(new Label());
			this.OOO00O.o.(new GroupBox());
			this.Oo.OO_O_o_.(new C1ComboBox());
			this.OooO_o0O0_.O_0.(new Label());
			this.oo_0.0.(new C1ComboBox());
			this.O__o._.(new Label());
			this.O0_.00ooooo.(new C1ComboBox());
			this.o_OOO.o0O_OooO.(new Label());
			this.ooOo.O_o_0.(new C1ComboBox());
			this.O0_0__O00O_.0.(new Label());
			this.O.oOooOO_O00.(new C1Button());
			this.o._00O.(new C1Button());
			this.OO_.0o.(new C1TextBox());
			this.O_00._O0O.(new Label());
			this.O.oO_o_OO0o_O0.(new C1TextBox());
			this.oo.o_oO.(new Label());
			this.o._0oO00oO0.(new GroupBox());
			this.o000o___._0.(new C1DockingTab());
			this.O0oO0OoOO_o_._.(new C1DockingTabPage());
			this.OOooo0.o0_.(new C1DockingTabPage());
			this.OOOo_O.O.(new C1ComboBox());
			this.oo_0.O000.(new C1ComboBox());
			this.o_.o_00_.(new C1ComboBox());
			this.o_O.oo0O_.(new Label());
			this.OOO00O.o.(new C1FlexGrid());
			this.OoOO.00.(new Label());
			this.O00O.0O00o.(new C1FlexGrid());
			this.o000o___._0.(new C1DockingTabPage());
			this.OO_o0__0.0.(new GroupBox());
			this.O_o.o0ooO.(new C1ComboBox());
			this.O0oOO0.0__o.(new C1ComboBox());
			this.oOo_O__0.OO_.(new Label());
			this.oo_oooO.o_o0.(new Label());
			this.oO0.OOOO_0OoO.(new C1ComboBox());
			this.oOO.00_O000o.(new Label());
			this.o.00o__.(new GroupBox());
			this.o0_0.O_00o.(new Label());
			this.O_O0.o0Oo0_00O.(new Label());
			this.o_o0Oo.ooo0.(new Label());
			this.OoOoo_o0O.O0.().SuspendLayout();
			((ISupportInitialize)this.Oo__.Oo00_oo_.()).BeginInit();
			((ISupportInitialize)this.ooO0O_o._0_o0.()).BeginInit();
			((ISupportInitialize)this.Oo00Oo.o0o.()).BeginInit();
			this.Ooo_Oo.0_0OO_.().SuspendLayout();
			((ISupportInitialize)this.o0._0OoO.()).BeginInit();
			((ISupportInitialize)this.o.ooOoO.()).BeginInit();
			((ISupportInitialize)this.o00o.__0.()).BeginInit();
			((ISupportInitialize)this.O0_0o0_o_.0_o.()).BeginInit();
			((ISupportInitialize)this.Oooo.o0.()).BeginInit();
			((ISupportInitialize)this.o._00O.()).BeginInit();
			this.Oo_.__0O.().SuspendLayout();
			((ISupportInitialize)this.oo0O__._00o0.()).BeginInit();
			((ISupportInitialize)this.oo_OooO.0_0_.()).BeginInit();
			((ISupportInitialize)this.O.o00o_00oooo.()).BeginInit();
			this.o_.0O__0.().SuspendLayout();
			((ISupportInitialize)this.O0.Oo00Oo.()).BeginInit();
			((ISupportInitialize)this.o_oOO0oo.___0.()).BeginInit();
			((ISupportInitialize)this.O_O.__00o0o0O.()).BeginInit();
			((ISupportInitialize)this.oo0.0O_.()).BeginInit();
			((ISupportInitialize)this.ooo_0.o0_.()).BeginInit();
			((ISupportInitialize)this.oO00.oO00.()).BeginInit();
			((ISupportInitialize)this.Oo0O00_O_.0_Oo.()).BeginInit();
			((ISupportInitialize)this.o__Oooo.0_O.()).BeginInit();
			this.O_o__Oo_0oOo.0.().SuspendLayout();
			((ISupportInitialize)this.oO00.oO00.()).BeginInit();
			this.oO00.oO00.().SuspendLayout();
			this.OOo.__0o0O.().SuspendLayout();
			this.o__.00o_.().SuspendLayout();
			((ISupportInitialize)this.O0_O0OOOO._0.()).BeginInit();
			((ISupportInitialize)this.oOo.O__0o_0__o.()).BeginInit();
			((ISupportInitialize)this.OO_._0_o0_O0o.()).BeginInit();
			((ISupportInitialize)this.o_.0O__0.()).BeginInit();
			((ISupportInitialize)this.Ooo_Oo.0_0OO_.()).BeginInit();
			this.Oooo.0_.().SuspendLayout();
			this.O00o._.().SuspendLayout();
			((ISupportInitialize)this.o_0Oo0Oo.OoooO.()).BeginInit();
			((ISupportInitialize)this.o__.00o_.()).BeginInit();
			((ISupportInitialize)this.O.O00O.()).BeginInit();
			this.o__.o.().SuspendLayout();
			base.SuspendLayout();
			this.OoOoo_o0O.O0.().Controls.Add(this.Oo__.Oo00_oo_.());
			this.OoOoo_o0O.O0.().Controls.Add(this.oO00OoO.oo0oo.());
			this.OoOoo_o0O.O0.().Controls.Add(this.ooO0O_o._0_o0.());
			this.OoOoo_o0O.O0.().Controls.Add(this.OOO0.OO_.());
			this.OoOoo_o0O.O0.().Controls.Add(this.Oo00Oo.o0o.());
			this.OoOoo_o0O.O0.().Controls.Add(this.o__.o.());
			this.OoOoo_o0O.O0.().Location = new Point(20, 15);
			this.OoOoo_o0O.O0.().Name = "GroupBox1";
			this.OoOoo_o0O.O0.().Size = new Size(257, 122);
			this.OoOoo_o0O.O0.().TabIndex = 2;
			this.OoOoo_o0O.O0.().TabStop = false;
			this.OoOoo_o0O.O0.().Text = "生产计划";
			this.Oo__.Oo00_oo_.().AllowSpinLoop = false;
			this.Oo__.Oo00_oo_.().Cursor = Cursors.Arrow;
			this.Oo__.Oo00_oo_.().DropDownStyle = DropDownStyle.DropDownList;
			this.Oo__.Oo00_oo_.().GapHeight = 0;
			this.Oo__.Oo00_oo_.().ImagePadding = new Padding(0);
			this.Oo__.Oo00_oo_.().ItemsDisplayMember = "";
			this.Oo__.Oo00_oo_.().ItemsValueMember = "";
			this.Oo__.Oo00_oo_.().Location = new Point(68, 86);
			this.Oo__.Oo00_oo_.().Name = "cmbPlanQuantity";
			this.Oo__.Oo00_oo_.().Size = new Size(172, 19);
			this.Oo__.Oo00_oo_.().TabIndex = 3;
			this.Oo__.Oo00_oo_.().Tag = "1";
			this.oO00OoO.oo0oo.().AutoSize = true;
			this.oO00OoO.oo0oo.().Location = new Point(15, 89);
			this.oO00OoO.oo0oo.().Name = "Label3";
			this.oO00OoO.oo0oo.().Size = new Size(47, 12);
			this.oO00OoO.oo0oo.().TabIndex = 4;
			this.oO00OoO.oo0oo.().Text = "数量列:";
			this.ooO0O_o._0_o0.().AllowSpinLoop = false;
			this.ooO0O_o._0_o0.().Cursor = Cursors.Arrow;
			this.ooO0O_o._0_o0.().DropDownStyle = DropDownStyle.DropDownList;
			this.ooO0O_o._0_o0.().GapHeight = 0;
			this.ooO0O_o._0_o0.().ImagePadding = new Padding(0);
			this.ooO0O_o._0_o0.().ItemsDisplayMember = "";
			this.ooO0O_o._0_o0.().ItemsValueMember = "";
			this.ooO0O_o._0_o0.().Location = new Point(68, 55);
			this.ooO0O_o._0_o0.().Name = "cmbPlanMaterial";
			this.ooO0O_o._0_o0.().Size = new Size(172, 19);
			this.ooO0O_o._0_o0.().TabIndex = 2;
			this.ooO0O_o._0_o0.().Tag = null;
			this.OOO0.OO_.().AutoSize = true;
			this.OOO0.OO_.().Location = new Point(15, 58);
			this.OOO0.OO_.().Name = "Label2";
			this.OOO0.OO_.().Size = new Size(47, 12);
			this.OOO0.OO_.().TabIndex = 2;
			this.OOO0.OO_.().Text = "产品列:";
			this.Oo00Oo.o0o.().AllowSpinLoop = false;
			this.Oo00Oo.o0o.().Cursor = Cursors.Arrow;
			this.Oo00Oo.o0o.().DropDownStyle = DropDownStyle.DropDownList;
			this.Oo00Oo.o0o.().GapHeight = 0;
			this.Oo00Oo.o0o.().ImagePadding = new Padding(0);
			this.Oo00Oo.o0o.().ItemsDisplayMember = "";
			this.Oo00Oo.o0o.().ItemsValueMember = "";
			this.Oo00Oo.o0o.().Location = new Point(68, 24);
			this.Oo00Oo.o0o.().Name = "cmbPlan";
			this.Oo00Oo.o0o.().Size = new Size(172, 19);
			this.Oo00Oo.o0o.().TabIndex = 1;
			this.Oo00Oo.o0o.().Tag = null;
			this.o__.o.().AutoSize = true;
			this.o__.o.().Location = new Point(15, 27);
			this.o__.o.().Name = "Label1";
			this.o__.o.().Size = new Size(47, 12);
			this.o__.o.().TabIndex = 0;
			this.o__.o.().Text = "数据表:";
			this.Ooo_Oo.0_0OO_.().Controls.Add(this.o0._0OoO.());
			this.Ooo_Oo.0_0OO_.().Controls.Add(this.o0Oooo.__0.());
			this.Ooo_Oo.0_0OO_.().Controls.Add(this.o.ooOoO.());
			this.Ooo_Oo.0_0OO_.().Controls.Add(this.o00o.__0.());
			this.Ooo_Oo.0_0OO_.().Controls.Add(this.O_o.O.());
			this.Ooo_Oo.0_0OO_.().Controls.Add(this.o._0_oo.());
			this.Ooo_Oo.0_0OO_.().Controls.Add(this.O0_0o0_o_.0_o.());
			this.Ooo_Oo.0_0OO_.().Controls.Add(this.O00._O0o0oo.());
			this.Ooo_Oo.0_0OO_.().Location = new Point(20, 154);
			this.Ooo_Oo.0_0OO_.().Name = "GroupBox2";
			this.Ooo_Oo.0_0OO_.().Size = new Size(257, 153);
			this.Ooo_Oo.0_0OO_.().TabIndex = 3;
			this.Ooo_Oo.0_0OO_.().TabStop = false;
			this.Ooo_Oo.0_0OO_.().Text = "物料清单(BOM)";
			this.o0._0OoO.().AllowSpinLoop = false;
			this.o0._0OoO.().Cursor = Cursors.Arrow;
			this.o0._0OoO.().DropDownStyle = DropDownStyle.DropDownList;
			this.o0._0OoO.().GapHeight = 0;
			this.o0._0OoO.().ImagePadding = new Padding(0);
			this.o0._0OoO.().ItemsDisplayMember = "";
			this.o0._0OoO.().ItemsValueMember = "";
			this.o0._0OoO.().Location = new Point(68, 55);
			this.o0._0OoO.().Name = "cmbBOMPath";
			this.o0._0OoO.().Size = new Size(172, 19);
			this.o0._0OoO.().TabIndex = 1;
			this.o0._0OoO.().Tag = null;
			this.o0Oooo.__0.().AutoSize = true;
			this.o0Oooo.__0.().Location = new Point(15, 58);
			this.o0Oooo.__0.().Name = "Label7";
			this.o0Oooo.__0.().Size = new Size(47, 12);
			this.o0Oooo.__0.().TabIndex = 6;
			this.o0Oooo.__0.().Text = "层级列:";
			this.o.ooOoO.().AllowSpinLoop = false;
			this.o.ooOoO.().Cursor = Cursors.Arrow;
			this.o.ooOoO.().DropDownStyle = DropDownStyle.DropDownList;
			this.o.ooOoO.().GapHeight = 0;
			this.o.ooOoO.().ImagePadding = new Padding(0);
			this.o.ooOoO.().ItemsDisplayMember = "";
			this.o.ooOoO.().ItemsValueMember = "";
			this.o.ooOoO.().Location = new Point(68, 117);
			this.o.ooOoO.().Name = "cmbBOMQuantity";
			this.o.ooOoO.().Size = new Size(172, 19);
			this.o.ooOoO.().TabIndex = 3;
			this.o.ooOoO.().Tag = "1";
			this.o00o.__0.().AllowSpinLoop = false;
			this.o00o.__0.().Cursor = Cursors.Arrow;
			this.o00o.__0.().DropDownStyle = DropDownStyle.DropDownList;
			this.o00o.__0.().GapHeight = 0;
			this.o00o.__0.().ImagePadding = new Padding(0);
			this.o00o.__0.().ItemsDisplayMember = "";
			this.o00o.__0.().ItemsValueMember = "";
			this.o00o.__0.().Location = new Point(68, 86);
			this.o00o.__0.().Name = "cmbBomMaterial";
			this.o00o.__0.().Size = new Size(172, 19);
			this.o00o.__0.().TabIndex = 2;
			this.o00o.__0.().Tag = null;
			this.O_o.O.().AutoSize = true;
			this.O_o.O.().Location = new Point(15, 120);
			this.O_o.O.().Name = "Label4";
			this.O_o.O.().Size = new Size(47, 12);
			this.O_o.O.().TabIndex = 4;
			this.O_o.O.().Text = "数量列:";
			this.o._0_oo.().AutoSize = true;
			this.o._0_oo.().Location = new Point(15, 89);
			this.o._0_oo.().Name = "Label5";
			this.o._0_oo.().Size = new Size(47, 12);
			this.o._0_oo.().TabIndex = 2;
			this.o._0_oo.().Text = "物料列:";
			this.O0_0o0_o_.0_o.().AllowSpinLoop = false;
			this.O0_0o0_o_.0_o.().Cursor = Cursors.Arrow;
			this.O0_0o0_o_.0_o.().DropDownStyle = DropDownStyle.DropDownList;
			this.O0_0o0_o_.0_o.().GapHeight = 0;
			this.O0_0o0_o_.0_o.().ImagePadding = new Padding(0);
			this.O0_0o0_o_.0_o.().ItemsDisplayMember = "";
			this.O0_0o0_o_.0_o.().ItemsValueMember = "";
			this.O0_0o0_o_.0_o.().Location = new Point(68, 24);
			this.O0_0o0_o_.0_o.().Name = "cmbBOM";
			this.O0_0o0_o_.0_o.().Size = new Size(172, 19);
			this.O0_0o0_o_.0_o.().TabIndex = 0;
			this.O0_0o0_o_.0_o.().Tag = null;
			this.O00._O0o0oo.().AutoSize = true;
			this.O00._O0o0oo.().Location = new Point(15, 27);
			this.O00._O0o0oo.().Name = "Label6";
			this.O00._O0o0oo.().Size = new Size(47, 12);
			this.O00._O0o0oo.().TabIndex = 0;
			this.O00._O0o0oo.().Text = "数据表:";
			this.Oooo.o0.().Enabled = false;
			this.Oooo.o0.().Location = new Point(296, 23);
			this.Oooo.o0.().Margin = new Padding(2, 1, 2, 1);
			this.Oooo.o0.().Name = "txtLengths";
			this.Oooo.o0.().Size = new Size(109, 19);
			this.Oooo.o0.().TabIndex = 5;
			this.Oooo.o0.().Tag = null;
			this.Oooo.o0.().Value = "";
			this.o0o_OOooo0.OO_.().AutoSize = true;
			this.o0o_OOooo0.OO_.().Location = new Point(217, 24);
			this.o0o_OOooo0.OO_.().Margin = new Padding(2, 1, 2, 1);
			this.o0o_OOooo0.OO_.().Name = "rdoLens";
			this.o0o_OOooo0.OO_.().Size = new Size(77, 16);
			this.o0o_OOooo0.OO_.().TabIndex = 59;
			this.o0o_OOooo0.OO_.().TabStop = true;
			this.o0o_OOooo0.OO_.().Text = "长度分割:";
			this.o0o_OOooo0.OO_.().UseVisualStyleBackColor = true;
			this.Oo0O00_O_.0_Oo.().AutoSize = true;
			this.Oo0O00_O_.0_Oo.().Checked = true;
			this.Oo0O00_O_.0_Oo.().Location = new Point(17, 24);
			this.Oo0O00_O_.0_Oo.().Margin = new Padding(2, 1, 2, 1);
			this.Oo0O00_O_.0_Oo.().Name = "raoSep";
			this.Oo0O00_O_.0_Oo.().Size = new Size(77, 16);
			this.Oo0O00_O_.0_Oo.().TabIndex = 58;
			this.Oo0O00_O_.0_Oo.().TabStop = true;
			this.Oo0O00_O_.0_Oo.().Text = "符号分割:";
			this.Oo0O00_O_.0_Oo.().UseVisualStyleBackColor = true;
			this.o._00O.().Location = new Point(96, 23);
			this.o._00O.().Margin = new Padding(2, 1, 2, 1);
			this.o._00O.().Name = "txtSeparator";
			this.o._00O.().Size = new Size(109, 19);
			this.o._00O.().TabIndex = 4;
			this.o._00O.().Tag = null;
			this.o._00O.().Value = "\\";
			this.Oo_.__0O.().Controls.Add(this.oo0O__._00o0.());
			this.Oo_.__0O.().Controls.Add(this.oOOo.__O.());
			this.Oo_.__0O.().Controls.Add(this.oo_OooO.0_0_.());
			this.Oo_.__0O.().Controls.Add(this.O.0_0_OooO.());
			this.Oo_.__0O.().Controls.Add(this.O.o00o_00oooo.());
			this.Oo_.__0O.().Controls.Add(this.O_.oo0ooo_0.());
			this.Oo_.__0O.().Location = new Point(301, 15);
			this.Oo_.__0O.().Name = "GroupBox4";
			this.Oo_.__0O.().Size = new Size(257, 122);
			this.Oo_.__0O.().TabIndex = 4;
			this.Oo_.__0O.().TabStop = false;
			this.Oo_.__0O.().Text = "成品率:";
			this.oo0O__._00o0.().AllowSpinLoop = false;
			this.oo0O__._00o0.().Cursor = Cursors.Arrow;
			this.oo0O__._00o0.().DropDownStyle = DropDownStyle.DropDownList;
			this.oo0O__._00o0.().GapHeight = 0;
			this.oo0O__._00o0.().ImagePadding = new Padding(0);
			this.oo0O__._00o0.().ItemsDisplayMember = "";
			this.oo0O__._00o0.().ItemsValueMember = "";
			this.oo0O__._00o0.().Location = new Point(68, 86);
			this.oo0O__._00o0.().Name = "cmbYieldPercent";
			this.oo0O__._00o0.().Size = new Size(180, 19);
			this.oo0O__._00o0.().TabIndex = 2;
			this.oo0O__._00o0.().Tag = "1";
			this.oOOo.__O.().AutoSize = true;
			this.oOOo.__O.().Location = new Point(15, 89);
			this.oOOo.__O.().Name = "Label12";
			this.oOOo.__O.().Size = new Size(47, 12);
			this.oOOo.__O.().TabIndex = 4;
			this.oOOo.__O.().Text = "成品率:";
			this.oo_OooO.0_0_.().AllowSpinLoop = false;
			this.oo_OooO.0_0_.().Cursor = Cursors.Arrow;
			this.oo_OooO.0_0_.().DropDownStyle = DropDownStyle.DropDownList;
			this.oo_OooO.0_0_.().GapHeight = 0;
			this.oo_OooO.0_0_.().ImagePadding = new Padding(0);
			this.oo_OooO.0_0_.().ItemsDisplayMember = "";
			this.oo_OooO.0_0_.().ItemsValueMember = "";
			this.oo_OooO.0_0_.().Location = new Point(68, 55);
			this.oo_OooO.0_0_.().Name = "cmbYieldMaterial";
			this.oo_OooO.0_0_.().Size = new Size(180, 19);
			this.oo_OooO.0_0_.().TabIndex = 1;
			this.oo_OooO.0_0_.().Tag = null;
			this.O.0_0_OooO.().AutoSize = true;
			this.O.0_0_OooO.().Location = new Point(15, 58);
			this.O.0_0_OooO.().Name = "Label13";
			this.O.0_0_OooO.().Size = new Size(47, 12);
			this.O.0_0_OooO.().TabIndex = 2;
			this.O.0_0_OooO.().Text = "产品列:";
			this.O.o00o_00oooo.().AllowSpinLoop = false;
			this.O.o00o_00oooo.().Cursor = Cursors.Arrow;
			this.O.o00o_00oooo.().DropDownStyle = DropDownStyle.DropDownList;
			this.O.o00o_00oooo.().GapHeight = 0;
			this.O.o00o_00oooo.().ImagePadding = new Padding(0);
			this.O.o00o_00oooo.().ItemsDisplayMember = "";
			this.O.o00o_00oooo.().ItemsValueMember = "";
			this.O.o00o_00oooo.().Location = new Point(68, 24);
			this.O.o00o_00oooo.().Name = "cmbYield";
			this.O.o00o_00oooo.().Size = new Size(180, 19);
			this.O.o00o_00oooo.().TabIndex = 0;
			this.O.o00o_00oooo.().Tag = null;
			this.O_.oo0ooo_0.().AutoSize = true;
			this.O_.oo0ooo_0.().Location = new Point(15, 27);
			this.O_.oo0ooo_0.().Name = "Label14";
			this.O_.oo0ooo_0.().Size = new Size(47, 12);
			this.O_.oo0ooo_0.().TabIndex = 0;
			this.O_.oo0ooo_0.().Text = "数据表:";
			this.o_.0O__0.().Controls.Add(this.O0.Oo00Oo.());
			this.o_.0O__0.().Controls.Add(this.oooo.0Oo.());
			this.o_.0O__0.().Controls.Add(this.o_oOO0oo.___0.());
			this.o_.0O__0.().Controls.Add(this.o0.o__0oo.());
			this.o_.0O__0.().Controls.Add(this.O_O.__00o0o0O.());
			this.o_.0O__0.().Controls.Add(this.O0OoOoo___O.o_.());
			this.o_.0O__0.().Controls.Add(this.oo0.0O_.());
			this.o_.0O__0.().Controls.Add(this.oO0.0O.());
			this.o_.0O__0.().Location = new Point(301, 154);
			this.o_.0O__0.().Name = "GroupBox3";
			this.o_.0O__0.().Size = new Size(257, 153);
			this.o_.0O__0.().TabIndex = 5;
			this.o_.0O__0.().TabStop = false;
			this.o_.0O__0.().Text = "库存";
			this.O0.Oo00Oo.().AllowSpinLoop = false;
			this.O0.Oo00Oo.().Cursor = Cursors.Arrow;
			this.O0.Oo00Oo.().DropDownStyle = DropDownStyle.DropDownList;
			this.O0.Oo00Oo.().GapHeight = 0;
			this.O0.Oo00Oo.().ImagePadding = new Padding(0);
			this.O0.Oo00Oo.().ItemsDisplayMember = "";
			this.O0.Oo00Oo.().ItemsValueMember = "";
			this.O0.Oo00Oo.().Location = new Point(80, 117);
			this.O0.Oo00Oo.().Name = "cmbStockMinimum";
			this.O0.Oo00Oo.().Size = new Size(168, 19);
			this.O0.Oo00Oo.().TabIndex = 3;
			this.O0.Oo00Oo.().Tag = "1";
			this.oooo.0Oo.().AutoSize = true;
			this.oooo.0Oo.().Location = new Point(15, 120);
			this.oooo.0Oo.().Name = "Label8";
			this.oooo.0Oo.().Size = new Size(59, 12);
			this.oooo.0Oo.().TabIndex = 3;
			this.oooo.0Oo.().Text = "最低库存:";
			this.o_oOO0oo.___0.().AllowSpinLoop = false;
			this.o_oOO0oo.___0.().Cursor = Cursors.Arrow;
			this.o_oOO0oo.___0.().DropDownStyle = DropDownStyle.DropDownList;
			this.o_oOO0oo.___0.().GapHeight = 0;
			this.o_oOO0oo.___0.().ImagePadding = new Padding(0);
			this.o_oOO0oo.___0.().ItemsDisplayMember = "";
			this.o_oOO0oo.___0.().ItemsValueMember = "";
			this.o_oOO0oo.___0.().Location = new Point(80, 86);
			this.o_oOO0oo.___0.().Name = "cmbStockQuantity";
			this.o_oOO0oo.___0.().Size = new Size(168, 19);
			this.o_oOO0oo.___0.().TabIndex = 2;
			this.o_oOO0oo.___0.().Tag = "1";
			this.o0.o__0oo.().AutoSize = true;
			this.o0.o__0oo.().Location = new Point(15, 89);
			this.o0.o__0oo.().Name = "Label9";
			this.o0.o__0oo.().Size = new Size(47, 12);
			this.o0.o__0oo.().TabIndex = 4;
			this.o0.o__0oo.().Text = "数量列:";
			this.O_O.__00o0o0O.().AllowSpinLoop = false;
			this.O_O.__00o0o0O.().Cursor = Cursors.Arrow;
			this.O_O.__00o0o0O.().DropDownStyle = DropDownStyle.DropDownList;
			this.O_O.__00o0o0O.().GapHeight = 0;
			this.O_O.__00o0o0O.().ImagePadding = new Padding(0);
			this.O_O.__00o0o0O.().ItemsDisplayMember = "";
			this.O_O.__00o0o0O.().ItemsValueMember = "";
			this.O_O.__00o0o0O.().Location = new Point(80, 55);
			this.O_O.__00o0o0O.().Name = "cmbStockMaterial";
			this.O_O.__00o0o0O.().Size = new Size(168, 19);
			this.O_O.__00o0o0O.().TabIndex = 1;
			this.O_O.__00o0o0O.().Tag = null;
			this.O0OoOoo___O.o_.().AutoSize = true;
			this.O0OoOoo___O.o_.().Location = new Point(15, 58);
			this.O0OoOoo___O.o_.().Name = "Label10";
			this.O0OoOoo___O.o_.().Size = new Size(47, 12);
			this.O0OoOoo___O.o_.().TabIndex = 2;
			this.O0OoOoo___O.o_.().Text = "物料列:";
			this.oo0.0O_.().AllowSpinLoop = false;
			this.oo0.0O_.().Cursor = Cursors.Arrow;
			this.oo0.0O_.().DropDownStyle = DropDownStyle.DropDownList;
			this.oo0.0O_.().GapHeight = 0;
			this.oo0.0O_.().ImagePadding = new Padding(0);
			this.oo0.0O_.().ItemsDisplayMember = "";
			this.oo0.0O_.().ItemsValueMember = "";
			this.oo0.0O_.().Location = new Point(80, 24);
			this.oo0.0O_.().Name = "cmbStock";
			this.oo0.0O_.().Size = new Size(168, 19);
			this.oo0.0O_.().TabIndex = 0;
			this.oo0.0O_.().Tag = null;
			this.oO0.0O.().AutoSize = true;
			this.oO0.0O.().Location = new Point(15, 27);
			this.oO0.0O.().Name = "Label11";
			this.oO0.0O.().Size = new Size(47, 12);
			this.oO0.0O.().TabIndex = 0;
			this.oO0.0O.().Text = "数据表:";
			this.ooo_0.o0_.().Location = new Point(229, 511);
			this.ooo_0.o0_.().Name = "Button1";
			this.ooo_0.o0_.().Size = new Size(75, 23);
			this.ooo_0.o0_.().TabIndex = 7;
			this.ooo_0.o0_.().Text = "统计";
			this.ooo_0.o0_.().UseVisualStyleBackColor = true;
			this.oO00.oO00.().DialogResult = DialogResult.Cancel;
			this.oO00.oO00.().Location = new Point(323, 511);
			this.oO00.oO00.().Name = "btnCancel";
			this.oO00.oO00.().Size = new Size(75, 23);
			this.oO00.oO00.().TabIndex = 8;
			this.oO00.oO00.().Text = "取消";
			this.oO00.oO00.().UseVisualStyleBackColor = true;
			this.Oo0O00_O_.0_Oo.().Location = new Point(289, 21);
			this.Oo0O00_O_.0_Oo.().Name = "txtCaption";
			this.Oo0O00_O_.0_Oo.().Size = new Size(315, 19);
			this.Oo0O00_O_.0_Oo.().TabIndex = 1;
			this.Oo0O00_O_.0_Oo.().Tag = null;
			this.o_.oo_OoO.().AutoSize = true;
			this.o_.oo_OoO.().Location = new Point(247, 24);
			this.o_.oo_OoO.().Name = "Label15";
			this.o_.oo_OoO.().Size = new Size(35, 12);
			this.o_.oo_OoO.().TabIndex = 13;
			this.o_.oo_OoO.().Text = "标题:";
			this.o__Oooo.0_O.().Location = new Point(64, 21);
			this.o__Oooo.0_O.().Name = "txtName";
			this.o__Oooo.0_O.().Size = new Size(177, 19);
			this.o__Oooo.0_O.().TabIndex = 0;
			this.o__Oooo.0_O.().Tag = null;
			this.O0oO.oo.().AutoSize = true;
			this.O0oO.oo.().Location = new Point(22, 24);
			this.O0oO.oo.().Name = "Label16";
			this.O0oO.oo.().Size = new Size(35, 12);
			this.O0oO.oo.().TabIndex = 12;
			this.O0oO.oo.().Text = "表名:";
			this.O_o__Oo_0oOo.0.().Controls.Add(this.Oo0O00_O_.0_Oo.());
			this.O_o__Oo_0oOo.0.().Controls.Add(this.Oooo.o0.());
			this.O_o__Oo_0oOo.0.().Controls.Add(this.o._00O.());
			this.O_o__Oo_0oOo.0.().Controls.Add(this.o0o_OOooo0.OO_.());
			this.O_o__Oo_0oOo.0.().Location = new Point(20, 322);
			this.O_o__Oo_0oOo.0.().Name = "GroupBox5";
			this.O_o__Oo_0oOo.0.().Size = new Size(538, 59);
			this.O_o__Oo_0oOo.0.().TabIndex = 6;
			this.O_o__Oo_0oOo.0.().TabStop = false;
			this.O_o__Oo_0oOo.0.().Text = "分割层级列";
			this.oO00.oO00.().Controls.Add(this.OOo.__0o0O.());
			this.oO00.oO00.().Controls.Add(this.Oooo.0_.());
			this.oO00.oO00.().Controls.Add(this.o__.00o_.());
			this.oO00.oO00.().Location = new Point(24, 60);
			this.oO00.oO00.().Name = "C1DockingTab1";
			this.oO00.oO00.().Size = new Size(581, 427);
			this.oO00.oO00.().TabIndex = 14;
			this.oO00.oO00.().TabsSpacing = 5;
			this.OOo.__0o0O.().Controls.Add(this.OoOoo_o0O.O0.());
			this.OOo.__0o0O.().Controls.Add(this.O_o__Oo_0oOo.0.());
			this.OOo.__0o0O.().Controls.Add(this.Ooo_Oo.0_0OO_.());
			this.OOo.__0o0O.().Controls.Add(this.Oo_.__0O.());
			this.OOo.__0o0O.().Controls.Add(this.o_.0O__0.());
			this.OOo.__0o0O.().Location = new Point(1, 25);
			this.OOo.__0o0O.().Name = "C1DockingTabPage1";
			this.OOo.__0o0O.().Size = new Size(579, 401);
			this.OOo.__0o0O.().TabIndex = 0;
			this.OOo.__0o0O.().Text = "需求计算";
			this.o__.00o_.().Controls.Add(this.O00__._0_00O_.());
			this.o__.00o_.().Controls.Add(this.o_.0O__0.());
			this.o__.00o_.().Controls.Add(this.O0oo000.oo_.());
			this.o__.00o_.().Controls.Add(this.Ooo_Oo.0_0OO_.());
			this.o__.00o_.().Location = new Point(1, 25);
			this.o__.00o_.().Name = "C1DockingTabPage2";
			this.o__.00o_.().Size = new Size(579, 401);
			this.o__.00o_.().TabIndex = 1;
			this.o__.00o_.().Text = "扩展计算";
			this.O0_O0OOOO._0.().AllowSpinLoop = false;
			this.O0_O0OOOO._0.().Cursor = Cursors.Arrow;
			this.O0_O0OOOO._0.().DropDownStyle = DropDownStyle.DropDownList;
			this.O0_O0OOOO._0.().GapHeight = 0;
			this.O0_O0OOOO._0.().ImagePadding = new Padding(0);
			this.O0_O0OOOO._0.().ItemsDisplayMember = "";
			this.O0_O0OOOO._0.().ItemsValueMember = "";
			this.O0_O0OOOO._0.().Location = new Point(71, 98);
			this.O0_O0OOOO._0.().Name = "cmbPriceCol";
			this.O0_O0OOOO._0.().Size = new Size(168, 19);
			this.O0_O0OOOO._0.().TabIndex = 27;
			this.O0_O0OOOO._0.().Tag = "1";
			this.oOo.O__0o_0__o.().AllowSpinLoop = false;
			this.oOo.O__0o_0__o.().Cursor = Cursors.Arrow;
			this.oOo.O__0o_0__o.().DropDownStyle = DropDownStyle.DropDownList;
			this.oOo.O__0o_0__o.().GapHeight = 0;
			this.oOo.O__0o_0__o.().ImagePadding = new Padding(0);
			this.oOo.O__0o_0__o.().ItemsDisplayMember = "";
			this.oOo.O__0o_0__o.().ItemsValueMember = "";
			this.oOo.O__0o_0__o.().Location = new Point(73, 62);
			this.oOo.O__0o_0__o.().Name = "cmbPriceMaterial";
			this.oOo.O__0o_0__o.().Size = new Size(168, 19);
			this.oOo.O__0o_0__o.().TabIndex = 26;
			this.oOo.O__0o_0__o.().Tag = null;
			this.OO_._0_o0_O0o.().AllowSpinLoop = false;
			this.OO_._0_o0_O0o.().Cursor = Cursors.Arrow;
			this.OO_._0_o0_O0o.().DropDownStyle = DropDownStyle.DropDownList;
			this.OO_._0_o0_O0o.().GapHeight = 0;
			this.OO_._0_o0_O0o.().ImagePadding = new Padding(0);
			this.OO_._0_o0_O0o.().ItemsDisplayMember = "";
			this.OO_._0_o0_O0o.().ItemsValueMember = "";
			this.OO_._0_o0_O0o.().Location = new Point(73, 26);
			this.OO_._0_o0_O0o.().Name = "cmbPrice";
			this.OO_._0_o0_O0o.().Size = new Size(168, 19);
			this.OO_._0_o0_O0o.().TabIndex = 25;
			this.OO_._0_o0_O0o.().Tag = null;
			this.O00__._0_00O_.().AutoSize = true;
			this.O00__._0_00O_.().Location = new Point(15, 194);
			this.O00__._0_00O_.().Name = "Label18";
			this.O00__._0_00O_.().Size = new Size(71, 12);
			this.O00__._0_00O_.().TabIndex = 21;
			this.O00__._0_00O_.().Text = "附加数据列:";
			this.o_.0O__0.().AllowDelete = true;
			this.o_.0O__0.().AllowDragging = AllowDraggingEnum.None;
			this.o_.0O__0.().AllowSorting = AllowSortingEnum.None;
			this.o_.0O__0.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.o_.0O__0.().ColumnInfo = componentResourceManager.GetString("grdAdditions.ColumnInfo");
			this.o_.0O__0.().ExtendLastCol = true;
			this.o_.0O__0.().HighLight = HighLightEnum.WithFocus;
			this.o_.0O__0.().Location = new Point(17, 216);
			this.o_.0O__0.().Name = "grdAdditions";
			this.o_.0O__0.().Rows.Count = 1;
			this.o_.0O__0.().Rows.DefaultSize = 21;
			this.o_.0O__0.().SelectionMode = SelectionModeEnum.Row;
			this.o_.0O__0.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.o_.0O__0.().Size = new Size(541, 129);
			this.o_.0O__0.().TabIndex = 20;
			this.O0oo000.oo_.().AutoSize = true;
			this.O0oo000.oo_.().Location = new Point(15, 23);
			this.O0oo000.oo_.().Name = "Label17";
			this.O0oo000.oo_.().Size = new Size(71, 12);
			this.O0oo000.oo_.().TabIndex = 19;
			this.O0oo000.oo_.().Text = "扩展数据表:";
			this.Ooo_Oo.0_0OO_.().AllowDelete = true;
			this.Ooo_Oo.0_0OO_.().AllowDragging = AllowDraggingEnum.None;
			this.Ooo_Oo.0_0OO_.().AllowSorting = AllowSortingEnum.None;
			this.Ooo_Oo.0_0OO_.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.Ooo_Oo.0_0OO_.().ColumnInfo = componentResourceManager.GetString("grdExtensions.ColumnInfo");
			this.Ooo_Oo.0_0OO_.().ExtendLastCol = true;
			this.Ooo_Oo.0_0OO_.().HighLight = HighLightEnum.WithFocus;
			this.Ooo_Oo.0_0OO_.().Location = new Point(17, 45);
			this.Ooo_Oo.0_0OO_.().Name = "grdExtensions";
			this.Ooo_Oo.0_0OO_.().Rows.Count = 1;
			this.Ooo_Oo.0_0OO_.().Rows.DefaultSize = 21;
			this.Ooo_Oo.0_0OO_.().SelectionMode = SelectionModeEnum.Row;
			this.Ooo_Oo.0_0OO_.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.Ooo_Oo.0_0OO_.().Size = new Size(541, 129);
			this.Ooo_Oo.0_0OO_.().TabIndex = 18;
			this.Oooo.0_.().Controls.Add(this.O00o._.());
			this.Oooo.0_.().Controls.Add(this.o__.o.());
			this.Oooo.0_.().Location = new Point(1, 25);
			this.Oooo.0_.().Name = "C1DockingTabPage3";
			this.Oooo.0_.().Size = new Size(579, 401);
			this.Oooo.0_.().TabIndex = 2;
			this.Oooo.0_.().Text = "成本计算";
			this.O00o._.().Controls.Add(this.o_0Oo0Oo.OoooO.());
			this.O00o._.().Controls.Add(this.o__.00o_.());
			this.O00o._.().Controls.Add(this.oO_0_O0.O__O_0.());
			this.O00o._.().Controls.Add(this.Oo._oO0.());
			this.O00o._.().Controls.Add(this.O.O00O.());
			this.O00o._.().Controls.Add(this.o.oOo0_O_oo_Oo.());
			this.O00o._.().Location = new Point(304, 25);
			this.O00o._.().Name = "GroupBox6";
			this.O00o._.().Size = new Size(260, 133);
			this.O00o._.().TabIndex = 33;
			this.O00o._.().TabStop = false;
			this.O00o._.().Text = "委外加工";
			this.o_0Oo0Oo.OoooO.().AllowSpinLoop = false;
			this.o_0Oo0Oo.OoooO.().Cursor = Cursors.Arrow;
			this.o_0Oo0Oo.OoooO.().DropDownStyle = DropDownStyle.DropDownList;
			this.o_0Oo0Oo.OoooO.().GapHeight = 0;
			this.o_0Oo0Oo.OoooO.().ImagePadding = new Padding(0);
			this.o_0Oo0Oo.OoooO.().ItemsDisplayMember = "";
			this.o_0Oo0Oo.OoooO.().ItemsValueMember = "";
			this.o_0Oo0Oo.OoooO.().Location = new Point(71, 26);
			this.o_0Oo0Oo.OoooO.().Name = "cmbEP";
			this.o_0Oo0Oo.OoooO.().Size = new Size(168, 19);
			this.o_0Oo0Oo.OoooO.().TabIndex = 24;
			this.o_0Oo0Oo.OoooO.().Tag = null;
			this.o__.00o_.().AllowSpinLoop = false;
			this.o__.00o_.().Cursor = Cursors.Arrow;
			this.o__.00o_.().DropDownStyle = DropDownStyle.DropDownList;
			this.o__.00o_.().GapHeight = 0;
			this.o__.00o_.().ImagePadding = new Padding(0);
			this.o__.00o_.().ItemsDisplayMember = "";
			this.o__.00o_.().ItemsValueMember = "";
			this.o__.00o_.().Location = new Point(71, 98);
			this.o__.00o_.().Name = "cmbEPriceCol";
			this.o__.00o_.().Size = new Size(170, 19);
			this.o__.00o_.().TabIndex = 26;
			this.o__.00o_.().Tag = "1";
			this.oO_0_O0.O__O_0.().AutoSize = true;
			this.oO_0_O0.O__O_0.().Location = new Point(14, 101);
			this.oO_0_O0.O__O_0.().Name = "Label22";
			this.oO_0_O0.O__O_0.().Size = new Size(47, 12);
			this.oO_0_O0.O__O_0.().TabIndex = 29;
			this.oO_0_O0.O__O_0.().Text = "单价列:";
			this.Oo._oO0.().AutoSize = true;
			this.Oo._oO0.().Location = new Point(15, 27);
			this.Oo._oO0.().Name = "Label23";
			this.Oo._oO0.().Size = new Size(47, 12);
			this.Oo._oO0.().TabIndex = 27;
			this.Oo._oO0.().Text = "价格表:";
			this.O.O00O.().AllowSpinLoop = false;
			this.O.O00O.().Cursor = Cursors.Arrow;
			this.O.O00O.().DropDownStyle = DropDownStyle.DropDownList;
			this.O.O00O.().GapHeight = 0;
			this.O.O00O.().ImagePadding = new Padding(0);
			this.O.O00O.().ItemsDisplayMember = "";
			this.O.O00O.().ItemsValueMember = "";
			this.O.O00O.().Location = new Point(71, 62);
			this.O.O00O.().Name = "cmbEPMaterial";
			this.O.O00O.().Size = new Size(168, 19);
			this.O.O00O.().TabIndex = 25;
			this.O.O00O.().Tag = null;
			this.o.oOo0_O_oo_Oo.().AutoSize = true;
			this.o.oOo0_O_oo_Oo.().Location = new Point(15, 65);
			this.o.oOo0_O_oo_Oo.().Name = "Label24";
			this.o.oOo0_O_oo_Oo.().Size = new Size(47, 12);
			this.o.oOo0_O_oo_Oo.().TabIndex = 28;
			this.o.oOo0_O_oo_Oo.().Text = "物料列:";
			this.o__.o.().Controls.Add(this.o000.0_.());
			this.o__.o.().Controls.Add(this.O0_O0OOOO._0.());
			this.o__.o.().Controls.Add(this.oo_0._OoO_.());
			this.o__.o.().Controls.Add(this.O0_0.o0__O.());
			this.o__.o.().Controls.Add(this.OO_._0_o0_O0o.());
			this.o__.o.().Controls.Add(this.oOo.O__0o_0__o.());
			this.o__.o.().Location = new Point(17, 25);
			this.o__.o.().Name = "GroupBox7";
			this.o__.o.().Size = new Size(260, 133);
			this.o__.o.().TabIndex = 32;
			this.o__.o.().TabStop = false;
			this.o__.o.().Text = "采购成本";
			this.o000.0_.().AutoSize = true;
			this.o000.0_.().Location = new Point(14, 101);
			this.o000.0_.().Name = "Label25";
			this.o000.0_.().Size = new Size(47, 12);
			this.o000.0_.().TabIndex = 29;
			this.o000.0_.().Text = "单价列:";
			this.oo_0._OoO_.().AutoSize = true;
			this.oo_0._OoO_.().Location = new Point(15, 27);
			this.oo_0._OoO_.().Name = "Label26";
			this.oo_0._OoO_.().Size = new Size(47, 12);
			this.oo_0._OoO_.().TabIndex = 27;
			this.oo_0._OoO_.().Text = "价格表:";
			this.O0_0.o0__O.().AutoSize = true;
			this.O0_0.o0__O.().Location = new Point(15, 65);
			this.O0_0.o0__O.().Name = "Label27";
			this.O0_0.o0__O.().Size = new Size(47, 12);
			this.O0_0.o0__O.().TabIndex = 28;
			this.O0_0.o0__O.().Text = "物料列:";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(627, 549);
			base.Controls.Add(this.oO00.oO00.());
			base.Controls.Add(this.Oo0O00_O_.0_Oo.());
			base.Controls.Add(this.o_.oo_OoO.());
			base.Controls.Add(this.o__Oooo.0_O.());
			base.Controls.Add(this.O0oO.oo.());
			base.Controls.Add(this.oO00.oO00.());
			base.Controls.Add(this.ooo_0.o0_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o..0";
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "层级式物料需求(MRP)计算";
			this.OoOoo_o0O.O0.().ResumeLayout(false);
			this.OoOoo_o0O.O0.().PerformLayout();
			((ISupportInitialize)this.Oo__.Oo00_oo_.()).EndInit();
			((ISupportInitialize)this.ooO0O_o._0_o0.()).EndInit();
			((ISupportInitialize)this.Oo00Oo.o0o.()).EndInit();
			this.Ooo_Oo.0_0OO_.().ResumeLayout(false);
			this.Ooo_Oo.0_0OO_.().PerformLayout();
			((ISupportInitialize)this.o0._0OoO.()).EndInit();
			((ISupportInitialize)this.o.ooOoO.()).EndInit();
			((ISupportInitialize)this.o00o.__0.()).EndInit();
			((ISupportInitialize)this.O0_0o0_o_.0_o.()).EndInit();
			((ISupportInitialize)this.Oooo.o0.()).EndInit();
			((ISupportInitialize)this.o._00O.()).EndInit();
			this.Oo_.__0O.().ResumeLayout(false);
			this.Oo_.__0O.().PerformLayout();
			((ISupportInitialize)this.oo0O__._00o0.()).EndInit();
			((ISupportInitialize)this.oo_OooO.0_0_.()).EndInit();
			((ISupportInitialize)this.O.o00o_00oooo.()).EndInit();
			this.o_.0O__0.().ResumeLayout(false);
			this.o_.0O__0.().PerformLayout();
			((ISupportInitialize)this.O0.Oo00Oo.()).EndInit();
			((ISupportInitialize)this.o_oOO0oo.___0.()).EndInit();
			((ISupportInitialize)this.O_O.__00o0o0O.()).EndInit();
			((ISupportInitialize)this.oo0.0O_.()).EndInit();
			((ISupportInitialize)this.ooo_0.o0_.()).EndInit();
			((ISupportInitialize)this.oO00.oO00.()).EndInit();
			((ISupportInitialize)this.Oo0O00_O_.0_Oo.()).EndInit();
			((ISupportInitialize)this.o__Oooo.0_O.()).EndInit();
			this.O_o__Oo_0oOo.0.().ResumeLayout(false);
			this.O_o__Oo_0oOo.0.().PerformLayout();
			((ISupportInitialize)this.oO00.oO00.()).EndInit();
			this.oO00.oO00.().ResumeLayout(false);
			this.OOo.__0o0O.().ResumeLayout(false);
			this.o__.00o_.().ResumeLayout(false);
			this.o__.00o_.().PerformLayout();
			((ISupportInitialize)this.O0_O0OOOO._0.()).EndInit();
			((ISupportInitialize)this.oOo.O__0o_0__o.()).EndInit();
			((ISupportInitialize)this.OO_._0_o0_O0o.()).EndInit();
			((ISupportInitialize)this.o_.0O__0.()).EndInit();
			((ISupportInitialize)this.Ooo_Oo.0_0OO_.()).EndInit();
			this.Oooo.0_.().ResumeLayout(false);
			this.O00o._.().ResumeLayout(false);
			this.O00o._.().PerformLayout();
			((ISupportInitialize)this.o_0Oo0Oo.OoooO.()).EndInit();
			((ISupportInitialize)this.o__.00o_.()).EndInit();
			((ISupportInitialize)this.O.O00O.()).EndInit();
			this.o__.o.().ResumeLayout(false);
			this.o__.o.().PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x000626C9 File Offset: 0x000608C9
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.O_.OO0.;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x000626D1 File Offset: 0x000608D1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.O_.OO0. = A_0;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x000626DA File Offset: 0x000608DA
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.oOO.Ooo.;
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x000626E2 File Offset: 0x000608E2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.oOO.Ooo. = A_0;
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x000626EB File Offset: 0x000608EB
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.__ooo0oOO0.;
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x000626F3 File Offset: 0x000608F3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.__ooo0oOO0. = A_0;
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x000626FC File Offset: 0x000608FC
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OoO.O0_.;
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x00062704 File Offset: 0x00060904
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.OoO.O0_. = A_0;
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0006270D File Offset: 0x0006090D
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.0O0o_O.;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x00062715 File Offset: 0x00060915
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.0O0o_O. = A_0;
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0006271E File Offset: 0x0006091E
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.ooOO_0O_0.___.;
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00062728 File Offset: 0x00060928
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.ooo_0.o0_.);
			C1ComboBox c1ComboBox = this.ooOO_0O_0.___.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.ooOO_0O_0.___. = A_0;
			c1ComboBox = this.ooOO_0O_0.___.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0006276B File Offset: 0x0006096B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_00o.o0.;
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x00062773 File Offset: 0x00060973
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_00o.o0. = A_0;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0006277C File Offset: 0x0006097C
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.o0Oo.0.;
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x00062784 File Offset: 0x00060984
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.o0Oo.0. = A_0;
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0006278D File Offset: 0x0006098D
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.Oo__o.o.;
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x00062795 File Offset: 0x00060995
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.Oo__o.o. = A_0;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0006279E File Offset: 0x0006099E
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.0Oo00_OOo.;
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x000627A6 File Offset: 0x000609A6
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.0Oo00_OOo. = A_0;
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x000627AF File Offset: 0x000609AF
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O00._o000Ooo.;
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x000627B7 File Offset: 0x000609B7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O00._o000Ooo. = A_0;
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x000627C0 File Offset: 0x000609C0
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o00O0o00O.OO0.;
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x000627C8 File Offset: 0x000609C8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o00O0o00O.OO0. = A_0;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x000627D1 File Offset: 0x000609D1
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o_.o_O_.;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x000627D9 File Offset: 0x000609D9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o_.o_O_. = A_0;
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x000627E2 File Offset: 0x000609E2
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOOo0000OOo.0.;
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x000627EA File Offset: 0x000609EA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOOo0000OOo.0. = A_0;
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x000627F3 File Offset: 0x000609F3
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OoO___oo.0_O00.;
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x000627FC File Offset: 0x000609FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.ooo_0.o0_.);
			C1ComboBox ooO___oo.0_O00. = this.OoO___oo.0_O00.;
			if (ooO___oo.0_O00. != null)
			{
				ooO___oo.0_O00..SelectedIndexChanged -= value;
			}
			this.OoO___oo.0_O00. = A_0;
			ooO___oo.0_O00. = this.OoO___oo.0_O00.;
			if (ooO___oo.0_O00. != null)
			{
				ooO___oo.0_O00..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0006283F File Offset: 0x00060A3F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_._OoO.;
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00062847 File Offset: 0x00060A47
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_._OoO. = A_0;
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00062850 File Offset: 0x00060A50
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.O_00o.o0.;
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00062858 File Offset: 0x00060A58
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.O_00o.o0. = A_0;
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00062861 File Offset: 0x00060A61
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_0O0Oo0o0.0.;
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00062869 File Offset: 0x00060A69
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O_0O0Oo0o0.0. = A_0;
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00062872 File Offset: 0x00060A72
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo00o._.;
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0006287A File Offset: 0x00060A7A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo00o._. = A_0;
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00062883 File Offset: 0x00060A83
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o.o00_o0_0.;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0006288B File Offset: 0x00060A8B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o.o00_o0_0. = A_0;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00062894 File Offset: 0x00060A94
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_.ooo_O000.;
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0006289C File Offset: 0x00060A9C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_.ooo_O000. = A_0;
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000628A5 File Offset: 0x00060AA5
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_OoOO._O0_.;
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x000628B0 File Offset: 0x00060AB0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.ooo_0.o0_.);
			C1ComboBox o_OoOO._O0_. = this.O_OoOO._O0_.;
			if (o_OoOO._O0_. != null)
			{
				o_OoOO._O0_..SelectedIndexChanged -= value;
			}
			this.O_OoOO._O0_. = A_0;
			o_OoOO._O0_. = this.O_OoOO._O0_.;
			if (o_OoOO._O0_. != null)
			{
				o_OoOO._O0_..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x000628F3 File Offset: 0x00060AF3
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0_.0O00OO_0_o.;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x000628FB File Offset: 0x00060AFB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0_.0O00OO_0_o. = A_0;
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00062904 File Offset: 0x00060B04
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.o0oo0.OO_00_.;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0006290C File Offset: 0x00060B0C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.o0oo0.OO_00_. = A_0;
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00062915 File Offset: 0x00060B15
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OO_0oO._ooO__O.;
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0006291D File Offset: 0x00060B1D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.OO_0oO._ooO__O. = A_0;
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00062926 File Offset: 0x00060B26
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.0__o_.;
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0006292E File Offset: 0x00060B2E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.0__o_. = A_0;
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00062937 File Offset: 0x00060B37
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OO.00o0_.;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0006293F File Offset: 0x00060B3F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.OO.00o0_. = A_0;
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00062948 File Offset: 0x00060B48
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0.0o_0_ooo.;
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x00062950 File Offset: 0x00060B50
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0.0o_0_ooo. = A_0;
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00062959 File Offset: 0x00060B59
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0_oo.O.;
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00062964 File Offset: 0x00060B64
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.ooo_0.o0_.);
			C1ComboBox o0_oo.O. = this.O0_oo.O.;
			if (o0_oo.O. != null)
			{
				o0_oo.O..SelectedIndexChanged -= value;
			}
			this.O0_oo.O. = A_0;
			o0_oo.O. = this.O0_oo.O.;
			if (o0_oo.O. != null)
			{
				o0_oo.O..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x000629A7 File Offset: 0x00060BA7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_Oooo.OOOOo.;
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x000629AF File Offset: 0x00060BAF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_Oooo.OOOOo. = A_0;
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x000629B8 File Offset: 0x00060BB8
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.oO_o_OO0o_O0.;
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x000629C0 File Offset: 0x00060BC0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_o0o.oo0O0.);
			C1Button o.oO_o_OO0o_O0. = this.O.oO_o_OO0o_O0.;
			if (o.oO_o_OO0o_O0. != null)
			{
				o.oO_o_OO0o_O0..Click -= value;
			}
			this.O.oO_o_OO0o_O0. = A_0;
			o.oO_o_OO0o_O0. = this.O.oO_o_OO0o_O0.;
			if (o.oO_o_OO0o_O0. != null)
			{
				o.oO_o_OO0o_O0..Click += value;
			}
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00062A03 File Offset: 0x00060C03
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0oo0_0o_O.0.;
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00062A0B File Offset: 0x00060C0B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O0oo0_0o_O.0. = A_0;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00062A14 File Offset: 0x00060C14
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0oOoOo.O0_OO.;
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00062A1C File Offset: 0x00060C1C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O0oOoOo.O0_OO. = A_0;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x00062A25 File Offset: 0x00060C25
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOO0o_.__O_OO_.;
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00062A2D File Offset: 0x00060C2D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOO0o_.__O_OO_. = A_0;
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00062A36 File Offset: 0x00060C36
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0o.o_oOO.;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00062A3E File Offset: 0x00060C3E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o0o.o_oOO. = A_0;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00062A47 File Offset: 0x00060C47
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO.0oo.;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00062A4F File Offset: 0x00060C4F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO.0oo. = A_0;
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00062A58 File Offset: 0x00060C58
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.OO0Oo_______.;
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00062A60 File Offset: 0x00060C60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.OO0Oo_______. = A_0;
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00062A69 File Offset: 0x00060C69
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o00_.00oo00o.;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00062A71 File Offset: 0x00060C71
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o00_.00oo00o. = A_0;
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00062A7A File Offset: 0x00060C7A
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O.O00.;
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00062A82 File Offset: 0x00060C82
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O.O00. = A_0;
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00062A8B File Offset: 0x00060C8B
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O0oOoOo.O0_OO.;
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00062A94 File Offset: 0x00060C94
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.o._00O.);
			RadioButton o0oOoOo.O0_OO. = this.O0oOoOo.O0_OO.;
			if (o0oOoOo.O0_OO. != null)
			{
				o0oOoOo.O0_OO..CheckedChanged -= value;
			}
			this.O0oOoOo.O0_OO. = A_0;
			o0oOoOo.O0_OO. = this.O0oOoOo.O0_OO.;
			if (o0oOoOo.O0_OO. != null)
			{
				o0oOoOo.O0_OO..CheckedChanged += value;
			}
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00062AD7 File Offset: 0x00060CD7
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0o.o_oOO.;
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00062AE0 File Offset: 0x00060CE0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.o._00O.);
			RadioButton radioButton = this.o0o.o_oOO.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.o0o.o_oOO. = A_0;
			radioButton = this.o0o.o_oOO.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00062B23 File Offset: 0x00060D23
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oo_.o0_0_.;
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x00062B2B File Offset: 0x00060D2B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oo_.o0_0_. = A_0;
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00062B34 File Offset: 0x00060D34
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.O__O0O_.o0__.;
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00062B3C File Offset: 0x00060D3C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.O__O0O_.o0__. = A_0;
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00062B45 File Offset: 0x00060D45
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O.oO_o_OO0o_O0.;
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00062B4D File Offset: 0x00060D4D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.O.oO_o_OO0o_O0. = A_0;
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00062B56 File Offset: 0x00060D56
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O.oO_o_OO0o_O0.;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00062B5E File Offset: 0x00060D5E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O.oO_o_OO0o_O0. = A_0;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x00062B67 File Offset: 0x00060D67
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O0oo0_0o_O.0.;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00062B6F File Offset: 0x00060D6F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O0oo0_0o_O.0. = A_0;
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x00062B78 File Offset: 0x00060D78
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_.00oo.;
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00062B80 File Offset: 0x00060D80
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_.00oo. = A_0;
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00062B89 File Offset: 0x00060D89
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.o_0_0_o.Ooo.;
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00062B94 File Offset: 0x00060D94
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.O.oOooOO_O00.);
			RowColEventHandler value2 = new RowColEventHandler(this.o._00O.);
			C1FlexGrid c1FlexGrid = this.o_0_0_o.Ooo.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterEdit -= value;
				c1FlexGrid.BeforeEdit -= value2;
			}
			this.o_0_0_o.Ooo. = A_0;
			c1FlexGrid = this.o_0_0_o.Ooo.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterEdit += value;
				c1FlexGrid.BeforeEdit += value2;
			}
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00062BF2 File Offset: 0x00060DF2
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo._0o0.;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00062BFA File Offset: 0x00060DFA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo._0o0. = A_0;
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00062C03 File Offset: 0x00060E03
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.o0Oo.0.;
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00062C0C File Offset: 0x00060E0C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.oo.O00ooo.);
			RowColEventHandler value2 = new RowColEventHandler(this.o__Oooo.0_O.);
			C1FlexGrid c1FlexGrid = this.o0Oo.0.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterEdit -= value;
				c1FlexGrid.BeforeEdit -= value2;
			}
			this.o0Oo.0. = A_0;
			c1FlexGrid = this.o0Oo.0.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterEdit += value;
				c1FlexGrid.BeforeEdit += value2;
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00062C6A File Offset: 0x00060E6A
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o.00_Oo0_O0o.;
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00062C72 File Offset: 0x00060E72
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o.00_Oo0_O0o. = A_0;
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00062C7B File Offset: 0x00060E7B
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.oOo0OOo.O0oo.;
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00062C83 File Offset: 0x00060E83
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.oOo0OOo.O0oo. = A_0;
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00062C8C File Offset: 0x00060E8C
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O__.OO_0o0Oo_.;
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00062C94 File Offset: 0x00060E94
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.ooo_0.o0_.);
			C1ComboBox o__.OO_0o0Oo_. = this.O__.OO_0o0Oo_.;
			if (o__.OO_0o0Oo_. != null)
			{
				o__.OO_0o0Oo_..SelectedIndexChanged -= value;
			}
			this.O__.OO_0o0Oo_. = A_0;
			o__.OO_0o0Oo_. = this.O__.OO_0o0Oo_.;
			if (o__.OO_0o0Oo_. != null)
			{
				o__.OO_0o0Oo_..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00062CD7 File Offset: 0x00060ED7
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.OOO00o0.Oo_O0o.;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00062CDF File Offset: 0x00060EDF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.OOO00o0.Oo_O0o. = A_0;
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00062CE8 File Offset: 0x00060EE8
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.ooo.0oOO_000.;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00062CF0 File Offset: 0x00060EF0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.ooo.0oOO_000. = A_0;
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00062CF9 File Offset: 0x00060EF9
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o0o.0o00OOOo.;
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00062D04 File Offset: 0x00060F04
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.ooo_0.o0_.);
			C1ComboBox c1ComboBox = this.o0o.0o00OOOo.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o0o.0o00OOOo. = A_0;
			c1ComboBox = this.o0o.0o00OOOo.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00062D47 File Offset: 0x00060F47
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_OOooO00o0.o_.;
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00062D4F File Offset: 0x00060F4F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O_OOooO00o0.o_. = A_0;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00062D58 File Offset: 0x00060F58
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_O_.o00_0_0O_.;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00062D60 File Offset: 0x00060F60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_O_.o00_0_0O_. = A_0;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00062D69 File Offset: 0x00060F69
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O._O_O.;
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00062D71 File Offset: 0x00060F71
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O._O_O. = A_0;
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00062D7A File Offset: 0x00060F7A
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o0Oo___.0__oOO.;
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00062D82 File Offset: 0x00060F82
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o0Oo___.0__oOO. = A_0;
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00062D8B File Offset: 0x00060F8B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO0Oo.0o0_OO.;
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00062D93 File Offset: 0x00060F93
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO0Oo.0o0_OO. = A_0;
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00062D9C File Offset: 0x00060F9C
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.o_0_OO.oO.;
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x00062DA4 File Offset: 0x00060FA4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.o_0_OO.oO. = A_0;
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00062DAD File Offset: 0x00060FAD
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_ooOo.oO0O_0.;
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x00062DB5 File Offset: 0x00060FB5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_ooOo.oO0O_0. = A_0;
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00062DBE File Offset: 0x00060FBE
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO.00_O0.;
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00062DC6 File Offset: 0x00060FC6
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO.00_O0. = A_0;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00062DCF File Offset: 0x00060FCF
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_.0__Ooo.;
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x00062DD7 File Offset: 0x00060FD7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_.0__Ooo. = A_0;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00062DE0 File Offset: 0x00060FE0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			LayersMRPBuilder layersMRPBuilder = new LayersMRPBuilder(this.o__Oooo.0_O.().Text);
			if (Operators.CompareString(this.Oo0O00_O_.0_Oo.().Text, "", true) > 0)
			{
				layersMRPBuilder.O.oOooo0. = this.Oo0O00_O_.0_Oo.().Text;
			}
			if (this.O0_0o0_o_.0_o.().SelectedItem != null)
			{
				layersMRPBuilder.BOM.DataTable = OO_00oOO.DataTables[this.O0_0o0_o_.0_o.().SelectedItem.ToString()];
			}
			if (this.o0._0OoO.().SelectedItem != null)
			{
				layersMRPBuilder.BOM.PathCol = this.o0._0OoO.().SelectedItem.ToString();
			}
			if (this.o00o.__0.().SelectedIndex > 0)
			{
				layersMRPBuilder.BOM.MaterialCol = this.o00o.__0.().SelectedItem.ToString();
			}
			if (this.o.ooOoO.().SelectedItem != null)
			{
				layersMRPBuilder.BOM.QuantityCol = this.o.ooOoO.().SelectedItem.ToString();
			}
			if (this.O.o00o_00oooo.().SelectedIndex > 0)
			{
				layersMRPBuilder.Yield.DataTable = OO_00oOO.DataTables[this.O.o00o_00oooo.().SelectedItem.ToString()];
			}
			if (this.oo_OooO.0_0_.().SelectedItem != null)
			{
				layersMRPBuilder.Yield.MaterialCol = this.oo_OooO.0_0_.().SelectedItem.ToString();
			}
			if (this.oo0O__._00o0.().SelectedItem != null)
			{
				layersMRPBuilder.Yield.YieldCol = this.oo0O__._00o0.().SelectedItem.ToString();
			}
			if (this.OO_._0_o0_O0o.().SelectedIndex > 0)
			{
				layersMRPBuilder.Purchase.DataTable = OO_00oOO.DataTables[this.OO_._0_o0_O0o.().SelectedItem.ToString()];
			}
			if (this.oOo.O__0o_0__o.().SelectedItem != null)
			{
				layersMRPBuilder.Purchase.MaterialCol = this.oOo.O__0o_0__o.().SelectedItem.ToString();
			}
			if (this.O0_O0OOOO._0.().SelectedItem != null)
			{
				layersMRPBuilder.Purchase.PriceCol = this.O0_O0OOOO._0.().SelectedItem.ToString();
			}
			if (this.o_0Oo0Oo.OoooO.().SelectedIndex > 0)
			{
				layersMRPBuilder.Subcontract.DataTable = OO_00oOO.DataTables[this.o_0Oo0Oo.OoooO.().SelectedItem.ToString()];
			}
			if (this.O.O00O.().SelectedItem != null)
			{
				layersMRPBuilder.Subcontract.MaterialCol = this.O.O00O.().SelectedItem.ToString();
			}
			if (this.o__.00o_.().SelectedItem != null)
			{
				layersMRPBuilder.Subcontract.PriceCol = this.o__.00o_.().SelectedItem.ToString();
			}
			if (this.oo0.0O_.().SelectedIndex > 0)
			{
				layersMRPBuilder.Stock.DataTable = OO_00oOO.DataTables[this.oo0.0O_.().SelectedItem.ToString()];
			}
			if (this.O_O.__00o0o0O.().SelectedItem != null)
			{
				layersMRPBuilder.Stock.MaterialCol = this.O_O.__00o0o0O.().SelectedItem.ToString();
			}
			if (this.o_oOO0oo.___0.().SelectedItem != null)
			{
				layersMRPBuilder.Stock.QuantityCol = this.o_oOO0oo.___0.().SelectedItem.ToString();
			}
			if (this.O0.Oo00Oo.().SelectedItem != null)
			{
				layersMRPBuilder.Stock.MinimumCol = this.O0.Oo00Oo.().SelectedItem.ToString();
			}
			C1FlexGrid[] array = new C1FlexGrid[]
			{
				this.o_.0O__0.(),
				this.Ooo_Oo.0_0OO_.()
			};
			MRPExtendTables[] array2 = new MRPExtendTables[]
			{
				layersMRPBuilder.Additions,
				layersMRPBuilder.Extensions
			};
			int num = array.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				int num2 = array[i].Rows.Count - 1;
				for (int j = 1; j <= num2; j++)
				{
					string dataDisplay = array[i].GetDataDisplay(j, 0);
					string dataDisplay2 = array[i].GetDataDisplay(j, 1);
					string dataDisplay3 = array[i].GetDataDisplay(j, 2);
					string dataDisplay4 = array[i].GetDataDisplay(j, 3);
					if (Operators.CompareString(dataDisplay, "", true) > 0 && Operators.CompareString(dataDisplay2, "", true) > 0 && Operators.CompareString(dataDisplay3, "", true) > 0 && (Operators.CompareString(dataDisplay4, "", true) > 0 || array[i] == this.o_.0O__0.()) && OO_00oOO.DataTables.Contains(dataDisplay) && OO_00oOO.DataTables[dataDisplay].DataCols.Contains(dataDisplay2) && OO_00oOO.DataTables[dataDisplay].DataCols.Contains(dataDisplay3))
					{
						array2[i].Add(OO_00oOO.DataTables[dataDisplay], dataDisplay2, dataDisplay3, dataDisplay4);
					}
				}
			}
			if (this.Oo0O00_O_.0_Oo.().Checked)
			{
				if (Operators.CompareString(this.o._00O.().Text, "", true) <= 0)
				{
					return;
				}
				layersMRPBuilder.BOM.Separator2 = this.o._00O.().Text[0];
			}
			else
			{
				if (Operators.CompareString(this.Oooo.o0.().Text, "", true) <= 0)
				{
					return;
				}
				string[] array3 = Regex.Split(this.Oooo.o0.().Text, "[^\\d]+");
				List<int> list = new List<int>();
				if (array3.Length > 0)
				{
					int num3 = array3.Length - 1;
					for (int k = 0; k <= num3; k++)
					{
						int item;
						if (int.TryParse(array3[k], out item))
						{
							list.Add(item);
						}
					}
					if (list.Count != array3.Length)
					{
						MessageBox.Show("请正确输入用逗号分割的长度，例如:1,3,2");
						return;
					}
					layersMRPBuilder.BOM.lengths2 = list.ToArray();
				}
			}
			if (this.Oo00Oo.o0o.().SelectedItem != null && this.ooO0O_o._0_o0.().SelectedItem != null && this.Oo__.Oo00_oo_.().SelectedItem != null && layersMRPBuilder.BOM.DataTable != null && Operators.CompareString(layersMRPBuilder.BOM.PathCol, "", true) > 0 && Operators.CompareString(layersMRPBuilder.BOM.QuantityCol, "", true) > 0 && (this.o00o.__0.().SelectedIndex > 0 || Operators.CompareString(Conversions.ToString(layersMRPBuilder.BOM.Separator2), "", true) > 0))
			{
				DataTable dataTable = OO_00oOO.DataTables[this.Oo00Oo.o0o.().SelectedItem.ToString()];
				string columnName = this.ooO0O_o._0_o0.().SelectedItem.ToString();
				string columnName2 = this.Oo__.Oo00_oo_.().SelectedItem.ToString();
				try
				{
					foreach (DataRow dataRow in dataTable.DataRows)
					{
						if (!dataRow.get_IsNull(columnName) && !dataRow.get_IsNull(columnName2))
						{
							layersMRPBuilder.Plan.Add(dataRow[columnName].ToString(), (double)Conversions.ToInteger(dataRow[columnName2]));
						}
					}
				}
				finally
				{
					IEnumerator<DataRow> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				if (layersMRPBuilder.Plan.Count > 0)
				{
					layersMRPBuilder.Build();
					if (this.o0o_OOooo0.OO_.().Checked)
					{
						if (Operators.CompareString(OO_00oOO.Tables[this.O0_0o0_o_.0_o.().Text].Ooo_.0., this.Oooo.o0.().Text, true) != 0)
						{
							OO_00oOO.Tables[this.O0_0o0_o_.0_o.().Text].Ooo_.0. = this.Oooo.o0.().Text;
							OO_00oOO.Tables[this.O0_0o0_o_.0_o.().Text].NeedSaveSetting = true;
						}
					}
					else if (Operators.CompareString(this.o._00O.().Text, "", true) > 0 && OO_00oOO.Tables[this.O0_0o0_o_.0_o.().Text].o0OO0_O.oo. != this.o._00O.().Text[0])
					{
						OO_00oOO.Tables[this.O0_0o0_o_.0_o.().Text].o0OO0_O.oo. = this.o._00O.().Text[0];
						OO_00oOO.Tables[this.O0_0o0_o_.0_o.().Text].NeedSaveSetting = true;
					}
					O00O0_oo_.OO_0.0o..O_O0Oo_O._o00o.(this.O0_0o0_o_.0_o.().Text);
					O00O0_oo_.OO_0.0o..OO__0O.oO_.(layersMRPBuilder.BOM.MaterialCol);
					O00O0_oo_.OO_0.0o..oO.o0O0___.(layersMRPBuilder.BOM.QuantityCol);
					O00O0_oo_.OO_0.0o..O_o0_oo.ooO_.(layersMRPBuilder.BOM.PathCol);
					O00O0_oo_.OO_0.0o..O000__.o.(this.oo0.0O_.().Text);
					O00O0_oo_.OO_0.0o..O.0oO00oO_.(layersMRPBuilder.Stock.MaterialCol);
					O00O0_oo_.OO_0.0o..o_0oOO._0O_0.(layersMRPBuilder.Stock.QuantityCol);
					O00O0_oo_.OO_0.0o..oO__.0oo.(layersMRPBuilder.Stock.MinimumCol);
					O00O0_oo_.OO_0.0o..o.Oo_OoOO.(this.O.o00o_00oooo.().Text);
					O00O0_oo_.OO_0.0o..oo.o_0oo0.(layersMRPBuilder.Yield.MaterialCol);
					O00O0_oo_.OO_0.0o..oo.000__Oo0.(layersMRPBuilder.Yield.YieldCol);
					O00O0_oo_.OO_0.0o..o.__o_.(this.OO_._0_o0_O0o.().Text);
					O00O0_oo_.OO_0.0o..o_.0__0O0O0_.(layersMRPBuilder.Purchase.MaterialCol);
					O00O0_oo_.OO_0.0o..o00O._0O_000_0.(layersMRPBuilder.Purchase.PriceCol);
					O00O0_oo_.OO_0.0o..OOO.0oO00OOO.(this.o_0Oo0Oo.OoooO.().Text);
					O00O0_oo_.OO_0.0o..OoO__oOo.O0o.(layersMRPBuilder.Subcontract.MaterialCol);
					O00O0_oo_.OO_0.0o..o.__Oo.(layersMRPBuilder.Subcontract.PriceCol);
					O00O0_oo_.OO_0.0o..O__.O_OO_O.(this.Oo00Oo.o0o.().Text);
					O00O0_oo_.OO_0.0o..O_o.o_O.(this.ooO0O_o._0_o0.().Text);
					O00O0_oo_.OO_0.0o..o_0_.O_0o.(this.Oo__.Oo00_oo_.().Text);
					O00O0_oo_.OO_0.0o..O0___.Oo.(this.o__Oooo.0_O.().Text);
					O00O0_oo_.OO_0.0o..O.0oOo_0__O0O.(this.Oo0O00_O_.0_Oo.().Text);
					string text = "";
					try
					{
						foreach (o0_0_0oO o0_0_0oO in layersMRPBuilder.Extensions)
						{
							text = text + "\t" + string.Join(",", new string[]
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
						IEnumerator<o0_0_0oO> enumerator2;
						if (enumerator2 != null)
						{
							enumerator2.Dispose();
						}
					}
					O00O0_oo_.OO_0.0o..O0O.o000oo.(text.Trim(new char[]
					{
						'\t'
					}));
					text = "";
					try
					{
						foreach (o0_0_0oO o0_0_0oO2 in layersMRPBuilder.Additions)
						{
							text = text + "\t" + string.Join(",", new string[]
							{
								o0_0_0oO2.o__O_0.O_OOo.().Name,
								o0_0_0oO2.oo0oO0.__00O.(),
								o0_0_0oO2.oOoo.0O_.(),
								o0_0_0oO2.oOoO_oO.O.()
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
					O00O0_oo_.OO_0.0o..o_0o00o_O0.o.(text.Trim(new char[]
					{
						'\t'
					}));
					O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
					OO_00oOO.Tables[this.O0_0o0_o_.0_o.().Text].O.O0_00o.(true);
					OO_00oOO.MainTable = OO_00oOO.Tables[layersMRPBuilder.O0_O.Oo____.];
					base.DialogResult = DialogResult.OK;
				}
			}
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0006393C File Offset: 0x00061B3C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o__Oooo.0_O.().Value = O00O0_oo_.OO_0.0o..OO0O0_o0.Oo.();
			this.Oo0O00_O_.0_Oo.().Value = O00O0_oo_.OO_0.0o..O0OOoo_o.o.();
			if (this.o__Oooo.0_O.().Text == null || this.o__Oooo.0_O.().Text.Trim() == null || Operators.CompareString(this.o__Oooo.0_O.().Text, "", true) == 0)
			{
				this.o__Oooo.0_O.().Value = OooOOoOOo.O.o__.("MRP统计");
			}
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.oO00.oO00.()
			});
			C1ComboBox[] array = new C1ComboBox[]
			{
				this.Oo00Oo.o0o.(),
				this.O.o00o_00oooo.(),
				this.O0_0o0_o_.0_o.(),
				this.oo0.0O_.(),
				this.OO_._0_o0_O0o.(),
				this.o_0Oo0Oo.OoooO.()
			};
			string[] array2 = new string[]
			{
				O00O0_oo_.OO_0.0o..Ooo00.oo_o_.(),
				O00O0_oo_.OO_0.0o..OooO_0OOo.O_.(),
				O00O0_oo_.OO_0.0o..oo00.o_0O.(),
				O00O0_oo_.OO_0.0o..oO0_.0_o0.(),
				O00O0_oo_.OO_0.0o..Oo0.oO00Oo_.(),
				O00O0_oo_.OO_0.0o..O__O0O0.O0.()
			};
			this.O.o00o_00oooo.().Items.Add("");
			this.oo0.0O_.().Items.Add("");
			this.OO_._0_o0_O0o.().Items.Add("");
			this.o_0Oo0Oo.OoooO.().Items.Add("");
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					int num = array.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						C1ComboBox c1ComboBox = array[i];
						c1ComboBox.Items.Add(dataTable.Name);
						if (Operators.CompareString(dataTable.Name, array2[i], true) == 0)
						{
							c1ComboBox.SelectedIndex = c1ComboBox.Items.Count - 1;
							if (c1ComboBox == this.O0_0o0_o_.0_o.())
							{
								this.o._00O.().Value = OO_00oOO.Tables[dataTable.Name].o0OO0_O.oo.;
								this.Oooo.o0.().Value = OO_00oOO.Tables[dataTable.Name].Ooo_.0.;
								if (Operators.CompareString(OO_00oOO.Tables[dataTable.Name].Ooo_.0., "", true) > 0)
								{
									this.o0o_OOooo0.OO_.().Checked = true;
								}
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator<DataTable> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			string text = "";
			try
			{
				foreach (DataTable dataTable2 in OO_00oOO.DataTables)
				{
					text = text + "|" + dataTable2.Name;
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
			this.Ooo_Oo.0_0OO_.().Cols[0].ComboList = text.Trim(new char[]
			{
				'|'
			});
			this.o_.0O__0.().Cols[0].ComboList = text.Trim(new char[]
			{
				'|'
			});
			if (Operators.CompareString(O00O0_oo_.OO_0.0o..o_o_.0.(), "", true) > 0)
			{
				foreach (string text2 in O00O0_oo_.OO_0.0o..o_o_.0.().Split(new char[]
				{
					'\t'
				}))
				{
					this.Ooo_Oo.0_0OO_.().AddItem(text2.Split(new char[]
					{
						','
					}));
				}
			}
			this.Ooo_Oo.0_0OO_.().AllowAddNew = true;
			if (Operators.CompareString(O00O0_oo_.OO_0.0o..ooO_o___0.00.(), "", true) > 0)
			{
				foreach (string text3 in O00O0_oo_.OO_0.0o..ooO_o___0.00.().Split(new char[]
				{
					'\t'
				}))
				{
					this.o_.0O__0.().AddItem(text3.Split(new char[]
					{
						','
					}));
				}
			}
			this.o_.0O__0.().AllowAddNew = true;
			this.O0oOoOo.O0_OO. = true;
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00063DB0 File Offset: 0x00061FB0
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00063DC4 File Offset: 0x00061FC4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			List<C1ComboBox> list = new List<C1ComboBox>(new C1ComboBox[]
			{
				this.Oo00Oo.o0o.(),
				this.O.o00o_00oooo.(),
				this.O0_0o0_o_.0_o.(),
				this.oo0.0O_.(),
				this.OO_._0_o0_O0o.(),
				this.o_0Oo0Oo.OoooO.()
			});
			C1ComboBox[][] array = new C1ComboBox[6][];
			string[][] array2 = new string[6][];
			array[0] = new C1ComboBox[]
			{
				this.ooO0O_o._0_o0.(),
				this.Oo__.Oo00_oo_.()
			};
			array2[0] = new string[]
			{
				O00O0_oo_.OO_0.0o..OO00.oO_0___O.(),
				O00O0_oo_.OO_0.0o..O.ooO_0o0_.()
			};
			array[1] = new C1ComboBox[]
			{
				this.oo_OooO.0_0_.(),
				this.oo0O__._00o0.()
			};
			array2[1] = new string[]
			{
				O00O0_oo_.OO_0.0o..o_0.o_OOo00.(),
				O00O0_oo_.OO_0.0o..o__Oo__0oOO.O.()
			};
			array[2] = new C1ComboBox[]
			{
				this.o0._0OoO.(),
				this.o00o.__0.(),
				this.o.ooOoO.()
			};
			array2[2] = new string[]
			{
				O00O0_oo_.OO_0.0o..o._0__0_0oOo0.(),
				O00O0_oo_.OO_0.0o..o0o0__O.O0__.(),
				O00O0_oo_.OO_0.0o..O0.00_o___OO.()
			};
			array[3] = new C1ComboBox[]
			{
				this.O_O.__00o0o0O.(),
				this.o_oOO0oo.___0.(),
				this.O0.Oo00Oo.()
			};
			array2[3] = new string[]
			{
				O00O0_oo_.OO_0.0o..o0.ooOOo0_.(),
				O00O0_oo_.OO_0.0o..O0.0Ooo0_o_OO.(),
				O00O0_oo_.OO_0.0o..OO_.00O_0__O0O.()
			};
			array[4] = new C1ComboBox[]
			{
				this.oOo.O__0o_0__o.(),
				this.O0_O0OOOO._0.()
			};
			array2[4] = new string[]
			{
				O00O0_oo_.OO_0.0o..Oo._000__0o.(),
				O00O0_oo_.OO_0.0o..o_Oo__O_.O.()
			};
			array[5] = new C1ComboBox[]
			{
				this.O.O00O.(),
				this.o__.00o_.()
			};
			array2[5] = new string[]
			{
				O00O0_oo_.OO_0.0o..Oo_.OOOO0.(),
				O00O0_oo_.OO_0.0o..oo__o_o.O_0.()
			};
			C1ComboBox c1ComboBox = (C1ComboBox)A_0;
			int num = list.IndexOf(c1ComboBox);
			foreach (C1ComboBox c1ComboBox2 in array[num])
			{
				c1ComboBox2.SelectedIndex = -1;
				c1ComboBox2.Items.Clear();
			}
			if (A_0 == this.O0_0o0_o_.0_o.())
			{
				this.o00o.__0.().Items.Add("");
			}
			if (c1ComboBox.SelectedItem != null && Operators.CompareString(c1ComboBox.SelectedItem.ToString(), "", true) > 0)
			{
				DataTable dataTable = OO_00oOO.DataTables[c1ComboBox.SelectedItem.ToString()];
				try
				{
					foreach (DataCol dataCol in dataTable.DataCols)
					{
						int num2 = array[num].Length - 1;
						for (int j = 0; j <= num2; j++)
						{
							C1ComboBox c1ComboBox3 = array[num][j];
							if ((c1ComboBox3.Tag == null && dataCol.IsString) || (c1ComboBox3.Tag != null && dataCol.IsNumeric))
							{
								c1ComboBox3.Items.Add(dataCol.Name);
								if (Operators.CompareString(dataCol.Name, array2[num][j], true) == 0 && !this.O0oOoOo.O0_OO.)
								{
									c1ComboBox3.SelectedIndex = c1ComboBox3.Items.Count - 1;
								}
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
			}
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00064134 File Offset: 0x00062334
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o._00O.().Enabled = this.Oo0O00_O_.0_Oo.().Checked;
			this.Oooo.o0.().Enabled = this.o0o_OOooo0.OO_.().Checked;
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00064164 File Offset: 0x00062364
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Col == 0)
			{
				int num = this.Ooo_Oo.0_0OO_.().Cols.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					this.Ooo_Oo.0_0OO_.().SetData(A_1.Row, i, null);
				}
				return;
			}
			if ((A_1.Col == 1 || A_1.Col == 2) && Operators.CompareString(this.Ooo_Oo.0_0OO_.().GetDataDisplay(A_1.Row, 1), "", true) > 0 && Operators.CompareString(this.Ooo_Oo.0_0OO_.().GetDataDisplay(A_1.Row, 2), "", true) > 0 && Operators.CompareString(this.Ooo_Oo.0_0OO_.().GetDataDisplay(A_1.Row, 3), "", true) == 0)
			{
				string dataDisplay = this.Ooo_Oo.0_0OO_.().GetDataDisplay(A_1.Row, 0);
				this.Ooo_Oo.0_0OO_.().SetData(A_1.Row, 3, "计划_" + dataDisplay);
			}
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00064254 File Offset: 0x00062454
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row > 0 && (A_1.Col == 1 || A_1.Col == 2))
			{
				string dataDisplay = this.Ooo_Oo.0_0OO_.().GetDataDisplay(A_1.Row, 0);
				string text = "";
				string text2 = "";
				if (OO_00oOO.DataTables.Contains(dataDisplay))
				{
					try
					{
						foreach (DataCol dataCol in OO_00oOO.DataTables[dataDisplay].DataCols)
						{
							if (dataCol.IsString)
							{
								text = text + "|" + dataCol.Name;
							}
							else if (dataCol.IsNumeric)
							{
								text2 = text2 + "|" + dataCol.Name;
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
				}
				this.Ooo_Oo.0_0OO_.().Cols[1].ComboList = text.Trim(new char[]
				{
					'|'
				});
				this.Ooo_Oo.0_0OO_.().Cols[2].ComboList = text2.Trim(new char[]
				{
					'|'
				});
			}
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0006437C File Offset: 0x0006257C
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Col == 0)
			{
				int num = this.o_.0O__0.().Cols.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					this.o_.0O__0.().SetData(A_1.Row, i, null);
				}
				return;
			}
			if (A_1.Col == 1 || A_1.Col == 2)
			{
				string dataDisplay = this.o_.0O__0.().GetDataDisplay(A_1.Row, 2);
				this.o_.0O__0.().SetData(A_1.Row, 3, dataDisplay);
			}
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00064400 File Offset: 0x00062600
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row > 0 && (A_1.Col == 1 || A_1.Col == 2))
			{
				string dataDisplay = this.o_.0O__0.().GetDataDisplay(A_1.Row, 0);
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
				this.o_.0O__0.().Cols[1].ComboList = text.Trim(new char[]
				{
					'|'
				});
				this.o_.0O__0.().Cols[2].ComboList = text.Trim(new char[]
				{
					'|'
				});
			}
		}

		// Token: 0x0400044B RID: 1099
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400044C RID: 1100
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x0400044D RID: 1101
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400044E RID: 1102
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400044F RID: 1103
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000450 RID: 1104
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000451 RID: 1105
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000452 RID: 1106
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000453 RID: 1107
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04000454 RID: 1108
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000455 RID: 1109
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000456 RID: 1110
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000457 RID: 1111
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000458 RID: 1112
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000459 RID: 1113
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400045A RID: 1114
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400045B RID: 1115
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400045C RID: 1116
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x0400045D RID: 1117
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400045E RID: 1118
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400045F RID: 1119
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000460 RID: 1120
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000461 RID: 1121
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000462 RID: 1122
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000463 RID: 1123
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04000464 RID: 1124
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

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
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000469 RID: 1129
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400046A RID: 1130
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400046B RID: 1131
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400046C RID: 1132
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400046D RID: 1133
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400046E RID: 1134
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400046F RID: 1135
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000470 RID: 1136
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000471 RID: 1137
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000472 RID: 1138
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000473 RID: 1139
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000474 RID: 1140
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000475 RID: 1141
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000476 RID: 1142
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04000477 RID: 1143
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04000478 RID: 1144
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04000479 RID: 1145
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400047A RID: 1146
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400047B RID: 1147
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400047C RID: 1148
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400047D RID: 1149
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400047E RID: 1150
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400047F RID: 1151
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000480 RID: 1152
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000481 RID: 1153
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04000482 RID: 1154
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04000483 RID: 1155
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000484 RID: 1156
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000485 RID: 1157
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000486 RID: 1158
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000487 RID: 1159
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000488 RID: 1160
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000489 RID: 1161
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x0400048A RID: 1162
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400048B RID: 1163
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400048C RID: 1164
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400048D RID: 1165
		private bool <<EMPTY_NAME>>;
	}
}
