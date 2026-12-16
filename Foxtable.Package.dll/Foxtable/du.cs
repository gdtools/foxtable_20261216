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
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000368 RID: 872
	[DesignerGenerated]
	internal partial class du : Form
	{
		// Token: 0x060036A0 RID: 13984 RVA: 0x00171B78 File Offset: 0x0016FD78
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.ooOO.00o__. != null)
				{
					this.ooOO.00o__..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x00171BB8 File Offset: 0x0016FDB8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(du));
			this.o0oo0.0oo_.(new C1FlexGrid());
			this.O0O_o___.0oO0.(new C1Button());
			this.O0.oo__0.(new C1Button());
			this.O_o._0o.(new C1CheckBox());
			this.O_0o.OO_0.(new C1CheckBox());
			this.oOOo.0o.(new C1Button());
			this.Oo.o_oo0_o_O0.(new C1Button());
			this.OOo.0o_O.(new C1Button());
			this.oo0O.oO0Oo___.(new C1Button());
			this.O0O_0o_.o.(new C1Button());
			this.O_o._0o.(new C1Button());
			this.Oo0___O.o.(new C1Button());
			this.o_0.OO0O.(new C1Button());
			this.Oo.ooO___o_O.(new C1Button());
			this.o0oo0.0oo_.(new C1CheckBox());
			((ISupportInitialize)this.Oo0___O.o.()).BeginInit();
			base.SuspendLayout();
			this.Oo0___O.o.().AllowDragging = AllowDraggingEnum.None;
			this.Oo0___O.o.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
			this.Oo0___O.o.().ColumnInfo = componentResourceManager.GetString("SubtotalGrid.ColumnInfo");
			this.Oo0___O.o.().ExtendLastCol = true;
			this.Oo0___O.o.().Location = new Point(12, 12);
			this.Oo0___O.o.().Name = "SubtotalGrid";
			this.Oo0___O.o.().Rows.Count = 1;
			this.Oo0___O.o.().Rows.DefaultSize = 21;
			this.Oo0___O.o.().SelectionMode = SelectionModeEnum.Cell;
			this.Oo0___O.o.().Size = new Size(712, 286);
			this.Oo0___O.o.().StyleInfo = componentResourceManager.GetString("SubtotalGrid.StyleInfo");
			this.Oo0___O.o.().TabIndex = 0;
			this.oo_.0Oo.().Location = new Point(568, 388);
			this.oo_.0Oo.().Name = "btnOk";
			this.oo_.0Oo.().Size = new Size(75, 23);
			this.oo_.0Oo.().TabIndex = 10;
			this.oo_.0Oo.().Text = "确定";
			this.oo_.0Oo.().UseVisualStyleBackColor = true;
			this.OoooOoO.Oo00o0.().Location = new Point(649, 388);
			this.OoooOoO.Oo00o0.().Name = "btnCancel";
			this.OoooOoO.Oo00o0.().Size = new Size(75, 23);
			this.OoooOoO.Oo00o0.().TabIndex = 11;
			this.OoooOoO.Oo00o0.().Text = "取消";
			this.OoooOoO.Oo00o0.().UseVisualStyleBackColor = true;
			this.O0.oo__0.().AutoSize = true;
			this.O0.oo__0.().CheckAlign = ContentAlignment.MiddleRight;
			this.O0.oo__0.().Location = new Point(639, 333);
			this.O0.oo__0.().Name = "TreeVisible";
			this.O0.oo__0.().Size = new Size(84, 16);
			this.O0.oo__0.().TabIndex = 7;
			this.O0.oo__0.().Text = "显示目录树";
			this.O0.oo__0.().UseVisualStyleBackColor = true;
			this.O_O.0o_o0.().AutoSize = true;
			this.O_O.0o_o0.().CheckAlign = ContentAlignment.MiddleRight;
			this.O_O.0o_o0.().Location = new Point(579, 311);
			this.O_O.0o_o0.().Name = "GroupAbove";
			this.O_O.0o_o0.().Size = new Size(144, 16);
			this.O_O.0o_o0.().TabIndex = 6;
			this.O_O.0o_o0.().Text = "分组行位于数据行之上";
			this.O_O.0o_o0.().UseVisualStyleBackColor = true;
			this.OoO._o.().Location = new Point(174, 388);
			this.OoO._o.().Name = "btnViewCode";
			this.OoO._o.().Size = new Size(75, 23);
			this.OoO._o.().TabIndex = 8;
			this.OoO._o.().Text = "查看代码";
			this.OoO._o.().UseVisualStyleBackColor = true;
			this.O_O.0o_o0.().Location = new Point(174, 311);
			this.O_O.0o_o0.().Name = "Button4";
			this.O_O.0o_o0.().Size = new Size(75, 23);
			this.O_O.0o_o0.().TabIndex = 3;
			this.O_O.0o_o0.().Text = "删除分组";
			this.O_O.0o_o0.().UseVisualStyleBackColor = true;
			this.ooo__0O._o_0.().Location = new Point(12, 311);
			this.ooo__0O._o_0.().Name = "Button5";
			this.ooo__0O._o_0.().Size = new Size(75, 23);
			this.ooo__0O._o_0.().TabIndex = 1;
			this.ooo__0O._o_0.().Text = "增加分组";
			this.ooo__0O._o_0.().UseVisualStyleBackColor = true;
			this.oO__.0Oo__.().Location = new Point(93, 311);
			this.oO__.0Oo__.().Name = "Button6";
			this.oO__.0Oo__.().Size = new Size(75, 23);
			this.oO__.0Oo__.().TabIndex = 2;
			this.oO__.0Oo__.().Text = "插入分组";
			this.oO__.0Oo__.().UseVisualStyleBackColor = true;
			this.O_0_0.0Oo.().Location = new Point(256, 311);
			this.O_0_0.0Oo.().Name = "Button7";
			this.O_0_0.0Oo.().Size = new Size(75, 23);
			this.O_0_0.0Oo.().TabIndex = 4;
			this.O_0_0.0Oo.().Text = "上移";
			this.O_0_0.0Oo.().UseVisualStyleBackColor = true;
			this.OO00o_.00___O.().Location = new Point(337, 311);
			this.OO00o_.00___O.().Name = "Button8";
			this.OO00o_.00___O.().Size = new Size(75, 23);
			this.OO00o_.00___O.().TabIndex = 5;
			this.OO00o_.00___O.().Text = "下移";
			this.OO00o_.00___O.().UseVisualStyleBackColor = true;
			this.o_Oo0_.oO00.().Location = new Point(487, 388);
			this.o_Oo0_.oO00.().Name = "btnApply";
			this.o_Oo0_.oO00.().Size = new Size(75, 23);
			this.o_Oo0_.oO00.().TabIndex = 9;
			this.o_Oo0_.oO00.().Text = "应用";
			this.o_Oo0_.oO00.().UseVisualStyleBackColor = true;
			this.ooooo.oO00OO.().Location = new Point(12, 388);
			this.ooooo.oO00OO.().Name = "btnSave";
			this.ooooo.oO00OO.().Size = new Size(75, 23);
			this.ooooo.oO00OO.().TabIndex = 12;
			this.ooooo.oO00OO.().Text = "保存设置";
			this.ooooo.oO00OO.().UseVisualStyleBackColor = true;
			this.oo0.OO00.().Location = new Point(93, 388);
			this.oo0.OO00.().Name = "btnList";
			this.oo0.OO00.().Size = new Size(75, 23);
			this.oo0.OO00.().TabIndex = 13;
			this.oo0.OO00.().Text = "设置管理";
			this.oo0.OO00.().UseVisualStyleBackColor = true;
			this.ooooo.oO00OO.().AutoSize = true;
			this.ooooo.oO00OO.().CheckAlign = ContentAlignment.MiddleRight;
			this.ooooo.oO00OO.().Location = new Point(639, 356);
			this.ooooo.oO00OO.().Name = "chkSpill";
			this.ooooo.oO00OO.().Size = new Size(84, 16);
			this.ooooo.oO00OO.().TabIndex = 14;
			this.ooooo.oO00OO.().Text = "合并单元格";
			this.ooooo.oO00OO.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(735, 423);
			base.Controls.Add(this.ooooo.oO00OO.());
			base.Controls.Add(this.ooooo.oO00OO.());
			base.Controls.Add(this.oo0.OO00.());
			base.Controls.Add(this.o_Oo0_.oO00.());
			base.Controls.Add(this.OO00o_.00___O.());
			base.Controls.Add(this.O_0_0.0Oo.());
			base.Controls.Add(this.oO__.0Oo__.());
			base.Controls.Add(this.ooo__0O._o_0.());
			base.Controls.Add(this.O_O.0o_o0.());
			base.Controls.Add(this.OoO._o.());
			base.Controls.Add(this.Oo0___O.o.());
			base.Controls.Add(this.O_O.0o_o0.());
			base.Controls.Add(this.O0.oo__0.());
			base.Controls.Add(this.OoooOoO.Oo00o0.());
			base.Controls.Add(this.oo_.0Oo.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.00.O..";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "设置汇总模式";
			((ISupportInitialize)this.Oo0___O.o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060036A2 RID: 13986 RVA: 0x001724B1 File Offset: 0x001706B1
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.ooOO.00o__.;
		}

		// Token: 0x060036A3 RID: 13987 RVA: 0x001724BC File Offset: 0x001706BC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.OO.0__0.);
			RowColEventHandler value2 = new RowColEventHandler(this.o_o__0_0_._0.);
			RowColEventHandler value3 = new RowColEventHandler(this.o_.__.);
			C1FlexGrid c1FlexGrid = this.ooOO.00o__.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterEdit -= value;
				c1FlexGrid.BeforeEdit -= value2;
				c1FlexGrid.CellButtonClick -= value3;
			}
			this.ooOO.00o__. = A_0;
			c1FlexGrid = this.ooOO.00o__.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterEdit += value;
				c1FlexGrid.BeforeEdit += value2;
				c1FlexGrid.CellButtonClick += value3;
			}
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x00172535 File Offset: 0x00170735
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_.__.;
		}

		// Token: 0x060036A5 RID: 13989 RVA: 0x00172540 File Offset: 0x00170740
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOO0__o.O.);
			C1Button c1Button = this.o_.__.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_.__. = A_0;
			c1Button = this.o_.__.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060036A6 RID: 13990 RVA: 0x00172583 File Offset: 0x00170783
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_o__0_0_._0.;
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x0017258C File Offset: 0x0017078C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Ooo_._.);
			C1Button c1Button = this.o_o__0_0_._0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_o__0_0_._0. = A_0;
			c1Button = this.o_o__0_0_._0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x001725CF File Offset: 0x001707CF
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.ooOO.00o__.;
		}

		// Token: 0x060036A9 RID: 13993 RVA: 0x001725D7 File Offset: 0x001707D7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.ooOO.00o__. = A_0;
		}

		// Token: 0x060036AA RID: 13994 RVA: 0x001725E0 File Offset: 0x001707E0
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oO0.0__oo.;
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x001725E8 File Offset: 0x001707E8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.oO0.0__oo. = A_0;
		}

		// Token: 0x060036AC RID: 13996 RVA: 0x001725F1 File Offset: 0x001707F1
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.0__0.;
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x001725FC File Offset: 0x001707FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_.OooOO__.);
			C1Button oo.0__0. = this.OO.0__0.;
			if (oo.0__0. != null)
			{
				oo.0__0..Click -= value;
			}
			this.OO.0__0. = A_0;
			oo.0__0. = this.OO.0__0.;
			if (oo.0__0. != null)
			{
				oo.0__0..Click += value;
			}
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x0017263F File Offset: 0x0017083F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0oo._o0Oo.;
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x00172648 File Offset: 0x00170848
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0o0__0O_.O.);
			C1Button c1Button = this.o0oo._o0Oo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0oo._o0Oo. = A_0;
			c1Button = this.o0oo._o0Oo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x0017268B File Offset: 0x0017088B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_O_.Oooo0OO.;
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x00172694 File Offset: 0x00170894
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoooOoO.Oo00o0.);
			C1Button oo_O_.Oooo0OO. = this.Oo_O_.Oooo0OO.;
			if (oo_O_.Oooo0OO. != null)
			{
				oo_O_.Oooo0OO..Click -= value;
			}
			this.Oo_O_.Oooo0OO. = A_0;
			oo_O_.Oooo0OO. = this.Oo_O_.Oooo0OO.;
			if (oo_O_.Oooo0OO. != null)
			{
				oo_O_.Oooo0OO..Click += value;
			}
		}

		// Token: 0x060036B2 RID: 14002 RVA: 0x001726D7 File Offset: 0x001708D7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0.o.;
		}

		// Token: 0x060036B3 RID: 14003 RVA: 0x001726E0 File Offset: 0x001708E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO.oooO0000.);
			C1Button c1Button = this.oO0.o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO0.o. = A_0;
			c1Button = this.oO0.o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060036B4 RID: 14004 RVA: 0x00172723 File Offset: 0x00170923
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0o._0o0oO.;
		}

		// Token: 0x060036B5 RID: 14005 RVA: 0x0017272C File Offset: 0x0017092C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__OoO.0o0OOo0.);
			C1Button oo0o._0o0oO. = this.Oo0o._0o0oO.;
			if (oo0o._0o0oO. != null)
			{
				oo0o._0o0oO..Click -= value;
			}
			this.Oo0o._0o0oO. = A_0;
			oo0o._0o0oO. = this.Oo0o._0o0oO.;
			if (oo0o._0o0oO. != null)
			{
				oo0o._0o0oO..Click += value;
			}
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x0017276F File Offset: 0x0017096F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.ooo0OOo.;
		}

		// Token: 0x060036B7 RID: 14007 RVA: 0x00172778 File Offset: 0x00170978
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0_O00.0OoO.);
			C1Button o.ooo0OOo. = this.O.ooo0OOo.;
			if (o.ooo0OOo. != null)
			{
				o.ooo0OOo..Click -= value;
			}
			this.O.ooo0OOo. = A_0;
			o.ooo0OOo. = this.O.ooo0OOo.;
			if (o.ooo0OOo. != null)
			{
				o.ooo0OOo..Click += value;
			}
		}

		// Token: 0x060036B8 RID: 14008 RVA: 0x001727BB File Offset: 0x001709BB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_.oo0.;
		}

		// Token: 0x060036B9 RID: 14009 RVA: 0x001727C4 File Offset: 0x001709C4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.0_OO0_OO__.);
			C1Button c1Button = this.o_.oo0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_.oo0. = A_0;
			c1Button = this.o_.oo0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x00172807 File Offset: 0x00170A07
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0Oo00_._0_o.;
		}

		// Token: 0x060036BB RID: 14011 RVA: 0x00172810 File Offset: 0x00170A10
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo.O_O_0O0__.);
			C1Button oo0Oo00_._0_o. = this.Oo0Oo00_._0_o.;
			if (oo0Oo00_._0_o. != null)
			{
				oo0Oo00_._0_o..Click -= value;
			}
			this.Oo0Oo00_._0_o. = A_0;
			oo0Oo00_._0_o. = this.Oo0Oo00_._0_o.;
			if (oo0Oo00_._0_o. != null)
			{
				oo0Oo00_._0_o..Click += value;
			}
		}

		// Token: 0x060036BC RID: 14012 RVA: 0x00172853 File Offset: 0x00170A53
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo.O0_0_.;
		}

		// Token: 0x060036BD RID: 14013 RVA: 0x0017285C File Offset: 0x00170A5C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooO_O__oOo.o.);
			C1Button oo.O0_0_. = this.Oo.O0_0_.;
			if (oo.O0_0_. != null)
			{
				oo.O0_0_..Click -= value;
			}
			this.Oo.O0_0_. = A_0;
			oo.O0_0_. = this.Oo.O0_0_.;
			if (oo.O0_0_. != null)
			{
				oo.O0_0_..Click += value;
			}
		}

		// Token: 0x060036BE RID: 14014 RVA: 0x0017289F File Offset: 0x00170A9F
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o.oo0oO0O0o.;
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x001728A7 File Offset: 0x00170AA7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o.oo0oO0O0o. = A_0;
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x001728B0 File Offset: 0x00170AB0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x001728B8 File Offset: 0x00170AB8
		public du(Table A_0, bool A_1)
		{
			base.FormClosed += this.o.oo0oo.;
			int num2;
			int num5;
			object obj;
			try
			{
				IL_18:
				int num = 1;
				this.o_00O0_._0_.();
				IL_20:
				num = 2;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_37:
				num = 3;
				this.Oo0___O.o.().Styles.SelectedColumnHeader.Clear();
				IL_4E:
				num = 4;
				this.Oo0___O.o.().SelectionMode = SelectionModeEnum.Row;
				IL_5C:
				num = 5;
				this.Oo0___O.o.().Styles.Focus.Clear();
				IL_73:
				num = 6;
				this.Oo0___O.o.().Styles.Focus.MergeWith(this.Oo0___O.o.().Styles.Normal);
				IL_9A:
				num = 7;
				this.Oo0___O.o.().FocusRect = FocusRectEnum.Solid;
				IL_A8:
				num = 8;
				this.Oo0___O.o.().AllowDelete = true;
				IL_B6:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_BD:
				num = 10;
				this.O._0o_0. = A_0;
				IL_C7:
				num = 11;
				ListDictionary listDictionary = new ListDictionary();
				IL_D0:
				num = 12;
				ListDictionary listDictionary2 = new ListDictionary();
				IL_DA:
				num = 13;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				IL_E4:
				num = 14;
				listDictionary.Add(AggregateEnum.Sum, "累计值");
				IL_F8:
				num = 15;
				listDictionary.Add(AggregateEnum.Average, "平均值");
				IL_10C:
				num = 16;
				listDictionary.Add(AggregateEnum.Count, "记录数");
				IL_120:
				num = 17;
				listDictionary.Add(AggregateEnum.Max, "最大值");
				IL_134:
				num = 18;
				listDictionary.Add(AggregateEnum.Min, "最小值");
				IL_148:
				num = 19;
				listDictionary.Add(AggregateEnum.Percent, "百分比");
				IL_15C:
				num = 20;
				listDictionary.Add(AggregateEnum.Std, "标准偏差");
				IL_171:
				num = 21;
				listDictionary.Add(AggregateEnum.StdPop, "总体标准差");
				IL_186:
				num = 22;
				listDictionary.Add(AggregateEnum.Var, "采样方差");
				IL_19B:
				num = 23;
				listDictionary.Add(AggregateEnum.VarPop, "总体方差");
				IL_1B0:
				num = 24;
				listDictionary2.Add(DateGroupEnum.Month, "月");
				IL_1C5:
				num = 25;
				listDictionary2.Add(DateGroupEnum.Quarter, "季");
				IL_1DA:
				num = 26;
				listDictionary2.Add(DateGroupEnum.Year, "年");
				IL_1EF:
				num = 27;
				listDictionary2.Add(DateGroupEnum.Week, "周");
				IL_204:
				num = 28;
				listDictionary2.Add(DateGroupEnum.Day, "日");
				IL_219:
				num = 29;
				listDictionary2.Add(DateGroupEnum.Hour, "时");
				IL_22E:
				num = 30;
				listDictionary2.Add(DateGroupEnum.Minute, "分");
				IL_243:
				num = 31;
				listDictionary2.Add(DateGroupEnum.Second, "秒");
				IL_258:
				num = 32;
				listDictionary2.Add(DateGroupEnum.None, "无");
				IL_26D:
				num = 33;
				IEnumerator<Col> enumerator = A_0.Cols.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Col col = enumerator.Current;
					IL_288:
					num = 34;
					dictionary.Add(col.Name, col.Caption);
					IL_2A0:
					num = 35;
				}
				IL_2AC:
				num = 36;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_2BA:
				num = 37;
				dictionary.Add("*", "-总计-");
				IL_2CE:
				num = 38;
				this.Oo0___O.o.().Cols["Aggregate"].DataMap = listDictionary;
				IL_2EC:
				num = 39;
				this.Oo0___O.o.().Cols["DateGroup"].DataMap = listDictionary2;
				IL_30B:
				num = 40;
				this.Oo0___O.o.().Cols["GroupOn"].DataMap = dictionary;
				IL_32A:
				num = 41;
				this.Oo0___O.o.().Cols["TotalOn"].ComboList = "...";
				IL_34C:
				num = 42;
				this.Oo0___O.o.().CellButtonImage = a.oO0.oOO_O_.().ToBitmap();
				IL_364:
				num = 43;
				if (A_0.SubtotalGroups.Count != 0 && !A_1)
				{
					goto IL_385;
				}
				IL_377:
				num = 44;
				this.ooO_O__oOo.o.();
				goto IL_5A6;
				IL_385:
				num = 46;
				int num3 = A_0.SubtotalGroups.Count - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_39F:
					num = 47;
					this.Oo0___O.o.().AddItem("");
					IL_3B3:
					num = 48;
					this.Oo0___O.o.()[this.Oo0___O.o.().Rows.Fixed + i, "GroupOn"] = A_0.SubtotalGroups[i].GroupOn;
					IL_3EB:
					num = 49;
					this.Oo0___O.o.()[this.Oo0___O.o.().Rows.Fixed + i, "TotalOn"] = A_0.SubtotalGroups[i].TotalOn;
					IL_423:
					num = 50;
					this.Oo0___O.o.()[this.Oo0___O.o.().Rows.Fixed + i, "Aggregate"] = A_0.SubtotalGroups[i].Aggregate;
					IL_460:
					num = 51;
					this.Oo0___O.o.()[this.Oo0___O.o.().Rows.Fixed + i, "Caption"] = A_0.SubtotalGroups[i].Caption;
					IL_498:
					num = 52;
					this.Oo0___O.o.()[this.Oo0___O.o.().Rows.Fixed + i, "upto"] = A_0.SubtotalGroups[i].upto;
					IL_4D5:
					num = 53;
					if (Operators.CompareString(A_0.SubtotalGroups[i].GroupOn, "", true) > 0 && A_0.foxGrid.Cols.Contains(A_0.SubtotalGroups[i].GroupOn) && A_0.View.oo_Oo_Oo._oo.().Columns[A_0.SubtotalGroups[i].GroupOn].DataType == typeof(DateTime))
					{
						IL_557:
						num = 54;
						this.Oo0___O.o.()[this.Oo0___O.o.().Rows.Fixed + i, "DateGroup"] = A_0.SubtotalGroups[i].DateGroup;
					}
					IL_594:
					num = 55;
				}
				IL_5A6:
				num = 56;
				this.Oo0___O.o.().Col = 0;
				IL_5B5:
				num = 57;
				this.O0.oo__0.().Checked = A_0.TreeVisible;
				IL_5C9:
				num = 58;
				this.O_O.0o_o0.().Checked = A_0.GroupAboveData;
				IL_5DD:
				num = 59;
				this.ooooo.oO00OO.().Checked = A_0.SpillNode;
				IL_5F1:
				num = 60;
				this.OoO._o.().Visible = (OO_00oOO.User.Type == UserTypeEnum.Developer);
				IL_60C:
				num = 61;
				this.OoO._o.().Visible = false;
				IL_61B:
				goto IL_765;
				IL_620:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_726:
				goto IL_75A;
				IL_728:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_738:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_728;
			}
			IL_75A:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_765:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x00173050 File Offset: 0x00171250
		private void <<EMPTY_NAME>>()
		{
			this.O._0o_0..ClearEditInfos();
			this.O._0o_0..SubtotalGroups.Clear();
			this.O._0o_0..SubtotalGroups.AddRange(this.o.oo0oo.());
			this.O._0o_0..GroupAboveData = this.O_O.0o_o0.().Checked;
			if (this.O._0o_0..O.oOO0o0. != this.O0.oo__0.().Checked)
			{
				this.O._0o_0..O.oOO0o0. = this.O0.oo__0.().Checked;
			}
			this.O._0o_0..SpillNode = this.ooooo.oO00OO.().Checked;
			this.O._0o_0..Subtotal(false);
			this.O._0o_0..NeedSaveSetting = true;
			this.O._0o_0..O.O0_00o.(true);
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x0017310C File Offset: 0x0017130C
		private SubtotalGroupCollection <<EMPTY_NAME>>()
		{
			int num;
			SubtotalGroupCollection result;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				SubtotalGroupCollection subtotalGroupCollection = new SubtotalGroupCollection();
				IL_10:
				num2 = 3;
				int index = this.Oo0___O.o.().Cols["upto"].Index;
				IL_2E:
				num2 = 4;
				int num3 = this.Oo0___O.o.().Rows.Count - 1;
				for (int i = 1; i <= num3; i++)
				{
					IL_4C:
					num2 = 5;
					SubtotalGroup subtotalGroup = new SubtotalGroup();
					IL_55:
					num2 = 6;
					subtotalGroup.Aggregate = (AggregateEnum)Conversions.ToInteger(this.Oo0___O.o.()[i, "Aggregate"]);
					IL_75:
					num2 = 7;
					subtotalGroup.GroupOn = this.Oo0___O.o.()[i, "GroupOn"].ToString();
					IL_95:
					num2 = 8;
					if (this.Oo0___O.o.()[i, "TotalOn"] != null)
					{
						IL_AB:
						num2 = 9;
						subtotalGroup.TotalOn = this.Oo0___O.o.()[i, "TotalOn"].ToString();
					}
					IL_CC:
					num2 = 10;
					if (this.Oo0___O.o.()[i, "Caption"] != null)
					{
						IL_E3:
						num2 = 11;
						subtotalGroup.Caption = this.Oo0___O.o.()[i, "Caption"].ToString();
					}
					IL_104:
					num2 = 12;
					if (this.Oo0___O.o.()[i, "DateGroup"] != null)
					{
						IL_11B:
						num2 = 13;
						subtotalGroup.DateGroup = (DateGroupEnum)Conversions.ToInteger(this.Oo0___O.o.()[i, "DateGroup"]);
					}
					IL_13C:
					num2 = 14;
					subtotalGroup.upto = (this.Oo0___O.o.().GetCellCheck(i, index) == CheckEnum.Checked);
					IL_158:
					num2 = 15;
					subtotalGroupCollection.Add(subtotalGroup);
					IL_164:
					num2 = 16;
				}
				IL_176:
				num2 = 17;
				result = subtotalGroupCollection;
				IL_17C:
				goto IL_216;
				IL_181:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_1D7:
				goto IL_20B;
				IL_1D9:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1E9:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1D9;
			}
			IL_20B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_216:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060036C4 RID: 14020 RVA: 0x00173354 File Offset: 0x00171554
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo.O_O_0O0__.();
			base.Close();
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x00173364 File Offset: 0x00171564
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (Operators.CompareString(this.Oo0___O.o.().Cols[A_1.Col].Name, "GroupOn", true) == 0)
			{
				if (this.Oo0___O.o.(A_1.Row))
				{
					this.Oo0___O.o.()[A_1.Row, "DateGroup"] = DateGroupEnum.Month;
				}
				else
				{
					this.Oo0___O.o.()[A_1.Row, "DateGroup"] = null;
				}
			}
			if (Operators.CompareString(this.Oo0___O.o.().Cols[A_1.Col].Name, "Aggregate", true) == 0 || Operators.CompareString(this.Oo0___O.o.().Cols[A_1.Col].Name, "GroupOn", true) == 0 || Operators.CompareString(this.Oo0___O.o.().Cols[A_1.Col].Name, "DateGroup", true) == 0 || Operators.CompareString(this.Oo0___O.o.().Cols[A_1.Col].Name, "upto", true) == 0)
			{
				this.Oo0___O.o.(A_1.Row);
			}
			Operators.CompareString(this.Oo0___O.o.().Cols[A_1.Col].Name, "TotalOn", true);
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x001734B0 File Offset: 0x001716B0
		private bool <<EMPTY_NAME>>(int A_0)
		{
			string text = Conversions.ToString(this.Oo0___O.o.()[A_0, "GroupOn"]);
			return Operators.CompareString(text, "*", true) != 0 && this.O._0o_0..foxGrid.Cols[text].DataType == typeof(DateTime);
		}

		// Token: 0x060036C7 RID: 14023 RVA: 0x00173510 File Offset: 0x00171710
		private void <<EMPTY_NAME>>(int A_0)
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
				string text = "";
				IL_0F:
				num2 = 3;
				string value = "";
				IL_18:
				num2 = 4;
				AggregateEnum aggregateEnum = (AggregateEnum)Conversions.ToInteger(this.Oo0___O.o.()[A_0, "Aggregate"]);
				IL_32:
				num2 = 5;
				int index = this.Oo0___O.o.().Cols["upto"].Index;
				IL_50:
				num2 = 6;
				if (this.Oo0___O.o.().GetCellCheck(A_0, index) != CheckEnum.Checked)
				{
					goto IL_68;
				}
				IL_63:
				num2 = 7;
				bool flag = true;
				IL_68:
				num2 = 8;
				switch (aggregateEnum)
				{
				case AggregateEnum.Sum:
				case AggregateEnum.Percent:
				case AggregateEnum.Count:
					IL_A4:
					num2 = 10;
					if (!flag)
					{
						goto IL_B6;
					}
					IL_AB:
					num2 = 11;
					text = "累计";
					goto IL_BF;
					IL_B6:
					num2 = 13;
					text = "小计";
					IL_BF:
					num2 = 14;
					value = "总计";
					break;
				case AggregateEnum.Average:
					IL_122:
					num2 = 28;
					text = "平均";
					IL_12B:
					num2 = 29;
					value = "平均";
					break;
				case AggregateEnum.Max:
					IL_137:
					num2 = 31;
					text = "最大";
					IL_140:
					num2 = 32;
					value = "最大";
					break;
				case AggregateEnum.Min:
					IL_14C:
					num2 = 34;
					text = "最小";
					IL_155:
					num2 = 35;
					value = "最小";
					break;
				case AggregateEnum.Std:
					IL_CE:
					num2 = 16;
					text = "标准偏差";
					IL_D7:
					num2 = 17;
					value = "标准偏差";
					break;
				case AggregateEnum.Var:
					IL_E3:
					num2 = 19;
					text = "采样方差";
					IL_EC:
					num2 = 20;
					value = "采样方差";
					break;
				case AggregateEnum.StdPop:
					IL_F8:
					num2 = 22;
					text = "总体标准差";
					IL_101:
					num2 = 23;
					value = "总体标准差";
					break;
				case AggregateEnum.VarPop:
					IL_10D:
					num2 = 25;
					text = "总体方差";
					IL_116:
					num2 = 26;
					value = "总体方差";
					break;
				}
				IL_15F:
				num2 = 37;
				if (this.Oo0___O.o.()[A_0, "DateGroup"] == null || Conversions.ToInteger(this.Oo0___O.o.()[A_0, "DateGroup"]) == 0)
				{
					goto IL_1B4;
				}
				IL_18D:
				num2 = 38;
				text = "{0}" + this.Oo0___O.o.().GetDataDisplay(A_0, "DateGroup") + " " + text;
				goto IL_1C3;
				IL_1B4:
				num2 = 40;
				text = "{0} " + text;
				IL_1C3:
				num2 = 41;
				if (Operators.CompareString(this.Oo0___O.o.()[A_0, "GroupOn"].ToString(), "*", true) != 0)
				{
					goto IL_201;
				}
				IL_1E9:
				num2 = 42;
				this.Oo0___O.o.()[A_0, "Caption"] = value;
				goto IL_216;
				IL_201:
				num2 = 44;
				this.Oo0___O.o.()[A_0, "Caption"] = text;
				IL_216:
				goto IL_31C;
				IL_21B:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_2DD:
				goto IL_311;
				IL_2DF:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2EF:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_2DF;
			}
			IL_311:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_31C:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x00173860 File Offset: 0x00171A60
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row > 0 && Operators.CompareString(this.Oo0___O.o.().Cols[A_1.Col].Name, "DateGroup", true) == 0 && !this.Oo0___O.o.(A_1.Row))
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x001738B4 File Offset: 0x00171AB4
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			string a_ = Conversions.ToString(this.Oo0___O.o.()[A_1.Row, "TotalOn"]);
			AggregateEnum a_2 = (AggregateEnum)Conversions.ToInteger(this.Oo0___O.o.()[A_1.Row, "Aggregate"]);
			O\u3002\u3000\u3002_\u3000 o_u3002_u3000_u3002__u = new O\u3002\u3000\u3002_\u3000(this.O._0o_0., a_, a_2);
			if (o_u3002_u3000_u3002__u.ShowDialog() == DialogResult.OK)
			{
				this.Oo0___O.o.()[A_1.Row, "TotalOn"] = o_u3002_u3000_u3002__u.oo00o__.0_0.;
				if (this.Oo0___O.o.()[A_1.Row, A_1.Col] != null)
				{
					string value = this.Oo0___O.o.()[A_1.Row, A_1.Col].ToString();
					int @fixed = this.Oo0___O.o.().Rows.Fixed;
					int num = this.Oo0___O.o.().Rows.Count - 1;
					for (int i = @fixed; i <= num; i++)
					{
						if (this.Oo0___O.o.()[i, "TotalOn"] == null)
						{
							this.Oo0___O.o.()[i, "TotalOn"] = value;
						}
					}
				}
			}
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x001739C0 File Offset: 0x00171BC0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooO_O__oOo.o.();
			this.Oo0___O.o.().Row = this.Oo0___O.o.().Rows.Count - 1;
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x001739E8 File Offset: 0x00171BE8
		private void <<EMPTY_NAME>>()
		{
			this.Oo0___O.o.();
			this.Oo0___O.o.().Rows.Count = this.Oo0___O.o.().Rows.Count + 1;
			int num = this.Oo0___O.o.().Rows.Count - 1;
			this.Oo0___O.o.()[num, "GroupOn"] = "*";
			if (num == 1)
			{
				this.Oo0___O.o.()[num, "Aggregate"] = AggregateEnum.Sum;
			}
			else
			{
				this.Oo0___O.o.()[num, "Aggregate"] = RuntimeHelpers.GetObjectValue(this.Oo0___O.o.()[num - 1, "Aggregate"]);
				this.Oo0___O.o.()[num, "TotalOn"] = RuntimeHelpers.GetObjectValue(this.Oo0___O.o.()[num - 1, "TotalOn"]);
			}
			this.Oo0___O.o.(num);
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x00173ABF File Offset: 0x00171CBF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Oo0___O.o.().Row > 0)
			{
				this.Oo0___O.o.().RemoveItem(this.Oo0___O.o.().Row);
			}
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x00173AE8 File Offset: 0x00171CE8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooO_O__oOo.o.();
			this.Oo0___O.o.().Rows[this.Oo0___O.o.().Rows.Count - 1].Move(this.Oo0___O.o.().Row);
			this.Oo0___O.o.().Row = this.Oo0___O.o.().Row - 1;
		}

		// Token: 0x060036CE RID: 14030 RVA: 0x00173B45 File Offset: 0x00171D45
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Oo0___O.o.().Row > 1)
			{
				this.Oo0___O.o.().Rows[this.Oo0___O.o.().Row].Move(this.Oo0___O.o.().Row - 1);
			}
		}

		// Token: 0x060036CF RID: 14031 RVA: 0x00173B84 File Offset: 0x00171D84
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Oo0___O.o.().Row < this.Oo0___O.o.().Rows.Count - 1 && this.Oo0___O.o.().Row > 0)
			{
				this.Oo0___O.o.().Rows[this.Oo0___O.o.().Row].Move(this.Oo0___O.o.().Row + 1);
			}
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x00173BEC File Offset: 0x00171DEC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				int index = this.Oo0___O.o.().Cols["upto"].Index;
				IL_24:
				num2 = 3;
				StringBuilder stringBuilder = new StringBuilder();
				IL_2D:
				num2 = 4;
				string str = "Tables(\"" + this.O._0o_0..Name + "\")";
				IL_4B:
				num2 = 5;
				stringBuilder.Append("Dim t As Table = " + str);
				IL_61:
				num2 = 6;
				stringBuilder.Append("\r\n");
				IL_70:
				num2 = 7;
				stringBuilder.Append("Dim g As SubtotalGroup");
				IL_7F:
				num2 = 8;
				stringBuilder.Append("\r\n");
				IL_8E:
				num2 = 9;
				stringBuilder.Append("t.SubtotalGroups.Clear()");
				IL_9E:
				num2 = 10;
				stringBuilder.Append("\r\n");
				IL_AE:
				num2 = 11;
				stringBuilder.Append("t.GroupAboveData = " + this.O_O.0o_o0.().Checked.ToString());
				IL_D7:
				num2 = 12;
				stringBuilder.Append("\r\n");
				IL_E7:
				num2 = 13;
				stringBuilder.Append("t.TreeVisible = " + this.O0.oo__0.().Checked.ToString());
				IL_110:
				num2 = 14;
				stringBuilder.Append("\r\n");
				IL_120:
				num2 = 15;
				stringBuilder.Append("t.SpillNode = " + this.ooooo.oO00OO.().Checked.ToString());
				IL_149:
				num2 = 16;
				stringBuilder.Append("\r\n");
				IL_159:
				num2 = 17;
				stringBuilder.Append("\r\n");
				IL_169:
				num2 = 18;
				int num3 = this.Oo0___O.o.().Rows.Count - 1;
				for (int i = 1; i <= num3; i++)
				{
					IL_188:
					num2 = 19;
					stringBuilder.Append("g = New SubtotalGroup");
					IL_198:
					num2 = 20;
					stringBuilder.Append("\r\n");
					IL_1A8:
					num2 = 21;
					stringBuilder.Append("g.Aggregate = AggregateEnum." + Enum.GetName(typeof(AggregateEnum), (AggregateEnum)Conversions.ToInteger(this.Oo0___O.o.()[i, "Aggregate"])));
					IL_1E8:
					num2 = 22;
					stringBuilder.Append("\r\n");
					IL_1F8:
					num2 = 23;
					stringBuilder.Append("g.GroupOn = \"" + this.Oo0___O.o.()[i, "GroupOn"].ToString() + "\"");
					IL_229:
					num2 = 24;
					stringBuilder.Append("\r\n");
					IL_239:
					num2 = 25;
					if (this.Oo0___O.o.()[i, "TotalOn"] != null)
					{
						IL_250:
						num2 = 26;
						stringBuilder.Append("g.TotalOn = \"" + this.Oo0___O.o.()[i, "TotalOn"].ToString() + "\"");
						IL_281:
						num2 = 27;
						stringBuilder.Append("\r\n");
					}
					IL_291:
					num2 = 28;
					if (this.Oo0___O.o.()[i, "Caption"] != null)
					{
						IL_2A8:
						num2 = 29;
						stringBuilder.Append("g.Caption = \"" + this.Oo0___O.o.()[i, "Caption"].ToString() + "\"");
						IL_2D9:
						num2 = 30;
						stringBuilder.Append("\r\n");
					}
					IL_2E9:
					num2 = 31;
					if (this.Oo0___O.o.()[i, "DateGroup"] != null)
					{
						IL_300:
						num2 = 32;
						stringBuilder.Append("g.DateGroup = DateGroupEnum." + Enum.GetName(typeof(DateGroupEnum), (DateGroupEnum)Conversions.ToInteger(this.Oo0___O.o.()[i, "DateGroup"])));
						IL_340:
						num2 = 33;
						stringBuilder.Append("\r\n");
					}
					IL_350:
					num2 = 34;
					if (this.Oo0___O.o.().GetCellCheck(i, index) == CheckEnum.Checked)
					{
						IL_364:
						num2 = 35;
						stringBuilder.Append("g.upto = True");
						IL_374:
						num2 = 36;
						stringBuilder.Append("\r\n");
					}
					IL_384:
					num2 = 37;
					stringBuilder.Append("t.SubtotalGroups.Add(g)");
					IL_394:
					num2 = 38;
					stringBuilder.Append("\r\n");
					IL_3A4:
					num2 = 39;
					stringBuilder.Append("\r\n");
					IL_3B4:
					num2 = 40;
				}
				IL_3C6:
				num2 = 41;
				stringBuilder.Append("t.Subtotal()");
				IL_3D6:
				num2 = 42;
				o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002 o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u = new o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002();
				IL_3E0:
				num2 = 43;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.O.0oo0O_.().Text = stringBuilder.ToString();
				IL_3F6:
				num2 = 44;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.O.0oo0O_.().SelectionStart = 0;
				IL_406:
				num2 = 45;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.ShowDialog();
				IL_411:
				goto IL_51B;
				IL_416:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_4DC:
				goto IL_510;
				IL_4DE:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_4EE:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_4DE;
			}
			IL_510:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_51B:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060036D1 RID: 14033 RVA: 0x00174138 File Offset: 0x00172338
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo.O_O_0O0__.();
		}

		// Token: 0x060036D2 RID: 14034 RVA: 0x00174140 File Offset: 0x00172340
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			SubtotalModeProperty a_ = new SubtotalModeProperty(this.o.oo0oo.(), this.O_O.0o_o0.().Checked, this.O0.oo__0.().Checked, this.ooooo.oO00OO.().Checked);
			new O\u3002\u3000\u3002\u3002\u3000(this.O._0o_0., O__OO0__O.O.__.(a_, false, '\v', false), ExtendTablePropertyTypeEnum.SubtotalMode).ShowDialog();
		}

		// Token: 0x060036D3 RID: 14035 RVA: 0x00174196 File Offset: 0x00172396
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new O\u3002\u3000\u3000\u3000\u30020\u3002\u3000\u3000\u3002\u3000\u3002(this.O._0o_0., ExtendTablePropertyTypeEnum.SubtotalMode).ShowDialog();
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x001741AA File Offset: 0x001723AA
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001683 RID: 5763
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001684 RID: 5764
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001685 RID: 5765
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001686 RID: 5766
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001687 RID: 5767
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001688 RID: 5768
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001689 RID: 5769
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400168A RID: 5770
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400168B RID: 5771
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400168C RID: 5772
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400168D RID: 5773
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400168E RID: 5774
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400168F RID: 5775
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001690 RID: 5776
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001691 RID: 5777
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001692 RID: 5778
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001693 RID: 5779
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001694 RID: 5780
		private int <<EMPTY_NAME>>;
	}
}
