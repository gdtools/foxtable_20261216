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
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000358 RID: 856
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class j6 : Form
	{
		// Token: 0x06003453 RID: 13395 RVA: 0x001593FC File Offset: 0x001575FC
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oo.o_o_o00. != null)
				{
					this.oo.o_o_o00..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003454 RID: 13396 RVA: 0x0015943C File Offset: 0x0015763C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oo.o_o_o00. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(j6));
			this.o._ooOo_0.(new C1FlexGrid());
			this.O.0OOo0_oo.(new ContextMenuStrip(this.oo.o_o_o00.));
			this.ooOoO_o.o_.(new ToolStripMenuItem());
			this.o_.000.(new ToolStripMenuItem());
			this.oO0.oO.(new ToolStripMenuItem());
			this.O0.O_0_Oo0o.(new ToolStripMenuItem());
			this.oOO0O00.o.(new Label());
			this.o_.000.(new Label());
			this.O_.o_____0.(new Label());
			this.O0.O_0_Oo0o.(new C1TextBox());
			this.O_OOOO.0O00_o.(new C1Button());
			this.ooOoO_o.o_.(new Label());
			this.OoO.OooOooO.(new C1TextBox());
			this.O._OooooO.(new Label());
			this.oO0.oO.(new C1TextBox());
			this.O0.Oo0.(new C1Button());
			this.O.O0__o0O00.(new C1Button());
			this.oO_o0_o0.oo_O_.(new C1Button());
			this.OoOo.O_0o.(new C1Button());
			this.OoO.OooOooO.(new C1FlexGrid());
			this.OoOo_o000oo_.0.(new C1Button());
			this.oO.oOO.(new C1CheckBox());
			this.O0oOOO_o_00.0.(new C1CheckBox());
			this.oOo00.0_O__0.(new C1CheckBox());
			this.O_O_O.0.(new C1CheckBox());
			this.oO_o0o.00.(new C1CheckBox());
			this.o._ooOo_0.(new GroupBox());
			this.O.0OOo0_oo.(new C1CheckBox());
			this.O0.Oo0.(new C1CheckBox());
			this.o._ooOo_0.(new Label());
			this.O.0OOo0_oo.(new NumericUpDown());
			((ISupportInitialize)this.o0.OOOOOo0o.()).BeginInit();
			this.O0o0O0.0O.().SuspendLayout();
			((ISupportInitialize)this.O0O_oo00o.O0.()).BeginInit();
			this.O0o0O0.0O.().SuspendLayout();
			((ISupportInitialize)this.O0o0O0.0O.()).BeginInit();
			base.SuspendLayout();
			this.o0.OOOOOo0o.().AllowDelete = true;
			this.o0.OOOOOo0o.().AllowDragging = AllowDraggingEnum.None;
			this.o0.OOOOOo0o.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.o0.OOOOOo0o.().ColumnInfo = componentResourceManager.GetString("GroupGrid.ColumnInfo");
			this.o0.OOOOOo0o.().ContextMenuStrip = this.O0o0O0.0O.();
			this.o0.OOOOOo0o.().ExtendLastCol = true;
			this.o0.OOOOOo0o.().HighLight = HighLightEnum.WithFocus;
			this.o0.OOOOOo0o.().Location = new Point(15, 73);
			this.o0.OOOOOo0o.().Name = "GroupGrid";
			this.o0.OOOOOo0o.().Rows.Count = 1;
			this.o0.OOOOOo0o.().Rows.DefaultSize = 21;
			this.o0.OOOOOo0o.().SelectionMode = SelectionModeEnum.Row;
			this.o0.OOOOOo0o.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.o0.OOOOOo0o.().Size = new Size(558, 92);
			this.o0.OOOOOo0o.().TabIndex = 2;
			this.O0o0O0.0O.().Items.AddRange(new ToolStripItem[]
			{
				this.o._O_0oO.(),
				this.oO_.Oo__0OOO.(),
				this.Ooo.OOO.(),
				this.O0O_oo00o.O0.()
			});
			this.O0o0O0.0O.().Name = "ContextMenuStrip1";
			this.O0o0O0.0O.().Size = new Size(101, 92);
			this.o._O_0oO.().Name = "InsertMenuItem";
			this.o._O_0oO.().Size = new Size(100, 22);
			this.o._O_0oO.().Text = "插入";
			this.oO_.Oo__0OOO.().Name = "DeleteMenuItem";
			this.oO_.Oo__0OOO.().Size = new Size(100, 22);
			this.oO_.Oo__0OOO.().Text = "删除";
			this.Ooo.OOO.().Name = "MoveUpMenuItem";
			this.Ooo.OOO.().Size = new Size(100, 22);
			this.Ooo.OOO.().Text = "上移";
			this.O0O_oo00o.O0.().Name = "MoveDownMenuItem";
			this.O0O_oo00o.O0.().Size = new Size(100, 22);
			this.O0O_oo00o.O0.().Text = "下移";
			this.o0.OOOOOo0o.().AutoSize = true;
			this.o0.OOOOOo0o.().Location = new Point(15, 53);
			this.o0.OOOOOo0o.().Name = "Label1";
			this.o0.OOOOOo0o.().Size = new Size(71, 12);
			this.o0.OOOOOo0o.().TabIndex = 1;
			this.o0.OOOOOo0o.().Text = "选择分组列:";
			this.O0_.o00_.().AutoSize = true;
			this.O0_.o00_.().Location = new Point(13, 172);
			this.O0_.o00_.().Name = "Label2";
			this.O0_.o00_.().Size = new Size(71, 12);
			this.O0_.o00_.().TabIndex = 3;
			this.O0_.o00_.().Text = "选择统计列:";
			this.O0oO_.O_.().AutoSize = true;
			this.O0oO_.O_.().Location = new Point(15, 381);
			this.O0oO_.O_.().Name = "Label3";
			this.O0oO_.O_.().Size = new Size(35, 12);
			this.O0oO_.O_.().TabIndex = 4;
			this.O0oO_.O_.().Text = "条件:";
			this.O0O_oo00o.O0.().Location = new Point(15, 401);
			this.O0O_oo00o.O0.().Name = "txtFilter";
			this.O0O_oo00o.O0.().Size = new Size(521, 21);
			this.O0O_oo00o.O0.().TabIndex = 5;
			this.O.00o_Oo_OOO_.().Location = new Point(537, 400);
			this.O.00o_Oo_OOO_.().Name = "btnEditExpression";
			this.O.00o_Oo_OOO_.().Size = new Size(36, 23);
			this.O.00o_Oo_OOO_.().TabIndex = 6;
			this.O.00o_Oo_OOO_.().Text = "...";
			this.O.00o_Oo_OOO_.().UseVisualStyleBackColor = true;
			this.O0O_oo00o.O0.().AutoSize = true;
			this.O0O_oo00o.O0.().Location = new Point(15, 18);
			this.O0O_oo00o.O0.().Name = "Label4";
			this.O0O_oo00o.O0.().Size = new Size(35, 12);
			this.O0O_oo00o.O0.().TabIndex = 7;
			this.O0O_oo00o.O0.().Text = "表名:";
			this.O_0O.oo_O.().Location = new Point(57, 14);
			this.O_0O.oo_O.().Name = "txtName";
			this.O_0O.oo_O.().Size = new Size(100, 21);
			this.O_0O.oo_O.().TabIndex = 0;
			this.O_0O.oo_O.().AutoSize = true;
			this.O_0O.oo_O.().Location = new Point(186, 18);
			this.O_0O.oo_O.().Name = "Label5";
			this.O_0O.oo_O.().Size = new Size(35, 12);
			this.O_0O.oo_O.().TabIndex = 9;
			this.O_0O.oo_O.().Text = "标题:";
			this.Ooo.OOO.().Location = new Point(227, 14);
			this.Ooo.OOO.().Name = "txtCaption";
			this.Ooo.OOO.().Size = new Size(346, 21);
			this.Ooo.OOO.().TabIndex = 1;
			this.oOo____0.O0__o.().Location = new Point(176, 443);
			this.oOo____0.O0__o.().Name = "btnViewCode";
			this.oOo____0.O0__o.().Size = new Size(75, 23);
			this.oOo____0.O0__o.().TabIndex = 7;
			this.oOo____0.O0__o.().Text = "查看代码";
			this.oOo____0.O0__o.().UseVisualStyleBackColor = true;
			this.o0.o__.().Location = new Point(418, 443);
			this.o0.o__.().Name = "btnOk";
			this.o0.o__.().Size = new Size(75, 23);
			this.o0.o__.().TabIndex = 10;
			this.o0.o__.().Text = "确定";
			this.o0.o__.().UseVisualStyleBackColor = true;
			this.O_O.o0O.().CausesValidation = false;
			this.O_O.o0O.().DialogResult = DialogResult.Cancel;
			this.O_O.o0O.().Location = new Point(499, 443);
			this.O_O.o0O.().Name = "btnCancel";
			this.O_O.o0O.().Size = new Size(75, 23);
			this.O_O.o0O.().TabIndex = 11;
			this.O_O.o0O.().Text = "取消";
			this.O_O.o0O.().UseVisualStyleBackColor = true;
			this.oo_oO___0.00o0.().Location = new Point(95, 443);
			this.oo_oO___0.00o0.().Name = "btnList";
			this.oo_oO___0.00o0.().Size = new Size(75, 23);
			this.oo_oO___0.00o0.().TabIndex = 9;
			this.oo_oO___0.00o0.().Text = "设置管理";
			this.oo_oO___0.00o0.().UseVisualStyleBackColor = true;
			this.O0O_oo00o.O0.().AllowDelete = true;
			this.O0O_oo00o.O0.().AllowDragging = AllowDraggingEnum.None;
			this.O0O_oo00o.O0.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.O0O_oo00o.O0.().ColumnInfo = componentResourceManager.GetString("TotalGrid.ColumnInfo");
			this.O0O_oo00o.O0.().ContextMenuStrip = this.O0o0O0.0O.();
			this.O0O_oo00o.O0.().ExtendLastCol = true;
			this.O0O_oo00o.O0.().HighLight = HighLightEnum.WithFocus;
			this.O0O_oo00o.O0.().Location = new Point(13, 192);
			this.O0O_oo00o.O0.().Name = "TotalGrid";
			this.O0O_oo00o.O0.().Rows.Count = 1;
			this.O0O_oo00o.O0.().Rows.DefaultSize = 21;
			this.O0O_oo00o.O0.().SelectionMode = SelectionModeEnum.Row;
			this.O0O_oo00o.O0.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.O0O_oo00o.O0.().Size = new Size(558, 92);
			this.O0O_oo00o.O0.().TabIndex = 3;
			this.OO0.0_O.().Location = new Point(14, 443);
			this.OO0.0_O.().Name = "btnSave";
			this.OO0.0_O.().Size = new Size(75, 23);
			this.OO0.0_O.().TabIndex = 8;
			this.OO0.0_O.().Text = "保存设置";
			this.OO0.0_O.().UseVisualStyleBackColor = true;
			this.o._O_0oO.().AutoSize = true;
			this.o._O_0oO.().Location = new Point(220, 47);
			this.o._O_0oO.().Name = "chkVerticalTotal";
			this.o._O_0oO.().Size = new Size(120, 16);
			this.o._O_0oO.().TabIndex = 0;
			this.o._O_0oO.().Text = "垂直方向自动汇总";
			this.o._O_0oO.().UseVisualStyleBackColor = true;
			this.O_0.o0_o.().AutoSize = true;
			this.O_0.o0_o.().Location = new Point(15, 47);
			this.O_0.o0_o.().Name = "chkGroupProportion";
			this.O_0.o0_o.().Size = new Size(84, 16);
			this.O_0.o0_o.().TabIndex = 1;
			this.O_0.o0_o.().Text = "生成分占比";
			this.O_0.o0_o.().UseVisualStyleBackColor = true;
			this.o0.o__.().AutoSize = true;
			this.o0.o__.().Location = new Point(15, 22);
			this.o0.o__.().Name = "ChkGrandProportion";
			this.o0.o__.().Size = new Size(84, 16);
			this.o0.o__.().TabIndex = 2;
			this.o0.o__.().Text = "生成总占比";
			this.o0.o__.().UseVisualStyleBackColor = true;
			this.o0O.o_.().AutoSize = true;
			this.o0O.o_.().Location = new Point(125, 22);
			this.o0O.o_.().Name = "chkCircleGrowth";
			this.o0O.o_.().Size = new Size(72, 16);
			this.o0O.o_.().TabIndex = 3;
			this.o0O.o_.().Text = "生成环比";
			this.o0O.o_.().UseVisualStyleBackColor = true;
			this.oo_oO___0.00o0.().AutoSize = true;
			this.oo_oO___0.00o0.().Location = new Point(125, 47);
			this.oo_oO___0.00o0.().Name = "chkSamePeriodGrowth";
			this.oo_oO___0.00o0.().Size = new Size(72, 16);
			this.oo_oO___0.00o0.().TabIndex = 4;
			this.oo_oO___0.00o0.().Text = "生成同比";
			this.oo_oO___0.00o0.().UseVisualStyleBackColor = true;
			this.O0o0O0.0O.().Controls.Add(this.oOo____0.O0__o.());
			this.O0o0O0.0O.().Controls.Add(this.OO0.0_O.());
			this.O0o0O0.0O.().Controls.Add(this.O.ooo0OOO0oo0o.());
			this.O0o0O0.0O.().Controls.Add(this.O0o0O0.0O.());
			this.O0o0O0.0O.().Controls.Add(this.o._O_0oO.());
			this.O0o0O0.0O.().Controls.Add(this.oo_oO___0.00o0.());
			this.O0o0O0.0O.().Controls.Add(this.O_0.o0_o.());
			this.O0o0O0.0O.().Controls.Add(this.o0O.o_.());
			this.O0o0O0.0O.().Controls.Add(this.o0.o__.());
			this.O0o0O0.0O.().Location = new Point(14, 290);
			this.O0o0O0.0O.().Name = "GroupBox1";
			this.O0o0O0.0O.().Size = new Size(556, 74);
			this.O0o0O0.0O.().TabIndex = 4;
			this.O0o0O0.0O.().TabStop = false;
			this.O0o0O0.0O.().Text = "统计选项";
			this.oOo____0.O0__o.().AutoSize = true;
			this.oOo____0.O0__o.().Location = new Point(220, 22);
			this.oOo____0.O0__o.().Name = "chkSubtotal";
			this.oOo____0.O0__o.().Size = new Size(120, 16);
			this.oOo____0.O0__o.().TabIndex = 8;
			this.oOo____0.O0__o.().Text = "自动生成汇总模式";
			this.oOo____0.O0__o.().UseVisualStyleBackColor = true;
			this.OO0.0_O.().AutoSize = true;
			this.OO0.0_O.().Location = new Point(414, 20);
			this.OO0.0_O.().Name = "chkFromServer";
			this.OO0.0_O.().Size = new Size(120, 16);
			this.OO0.0_O.().TabIndex = 7;
			this.OO0.0_O.().Text = "直接统计后台数据";
			this.OO0.0_O.().UseVisualStyleBackColor = true;
			this.O.ooo0OOO0oo0o.().AutoSize = true;
			this.O.ooo0OOO0oo0o.().Location = new Point(400, 49);
			this.O.ooo0OOO0oo0o.().Name = "Label6";
			this.O.ooo0OOO0oo0o.().Size = new Size(59, 12);
			this.O.ooo0OOO0oo0o.().TabIndex = 6;
			this.O.ooo0OOO0oo0o.().Text = "小数位数:";
			this.O0o0O0.0O.().Location = new Point(471, 45);
			this.O0o0O0.0O.().Name = "Decimals";
			this.O0o0O0.0O.().Size = new Size(63, 21);
			this.O0o0O0.0O.().TabIndex = 5;
			NumericUpDown numericUpDown = this.O0o0O0.0O.();
			int[] array = new int[4];
			array[0] = 4;
			numericUpDown.Value = new decimal(array);
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(588, 476);
			base.Controls.Add(this.O0o0O0.0O.());
			base.Controls.Add(this.O0O_oo00o.O0.());
			base.Controls.Add(this.OO0.0_O.());
			base.Controls.Add(this.Ooo.OOO.());
			base.Controls.Add(this.O_O.o0O.());
			base.Controls.Add(this.o0.o__.());
			base.Controls.Add(this.O_0O.oo_O.());
			base.Controls.Add(this.oo_oO___0.00o0.());
			base.Controls.Add(this.O_0O.oo_O.());
			base.Controls.Add(this.O0O_oo00o.O0.());
			base.Controls.Add(this.oOo____0.O0__o.());
			base.Controls.Add(this.O.00o_Oo_OOO_.());
			base.Controls.Add(this.O0O_oo00o.O0.());
			base.Controls.Add(this.O0oO_.O_.());
			base.Controls.Add(this.o0.OOOOOo0o.());
			base.Controls.Add(this.O0_.o00_.());
			base.Controls.Add(this.o0.OOOOOo0o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "ooO.o00.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "分组统计";
			((ISupportInitialize)this.o0.OOOOOo0o.()).EndInit();
			this.O0o0O0.0O.().ResumeLayout(false);
			((ISupportInitialize)this.O0O_oo00o.O0.()).EndInit();
			this.O0o0O0.0O.().ResumeLayout(false);
			this.O0o0O0.0O.().PerformLayout();
			((ISupportInitialize)this.O0o0O0.0O.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003455 RID: 13397 RVA: 0x0015A502 File Offset: 0x00158702
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.Oo00Oo.0o0.;
		}

		// Token: 0x06003456 RID: 13398 RVA: 0x0015A50C File Offset: 0x0015870C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.O.ooo0OOO0oo0o.);
			RowColEventHandler value2 = new RowColEventHandler(this.oO_o0_o0.oo_O_.);
			C1FlexGrid oo00Oo.0o0. = this.Oo00Oo.0o0.;
			if (oo00Oo.0o0. != null)
			{
				oo00Oo.0o0..AfterEdit -= value;
				oo00Oo.0o0..BeforeEdit -= value2;
			}
			this.Oo00Oo.0o0. = A_0;
			oo00Oo.0o0. = this.Oo00Oo.0o0.;
			if (oo00Oo.0o0. != null)
			{
				oo00Oo.0o0..AfterEdit += value;
				oo00Oo.0o0..BeforeEdit += value2;
			}
		}

		// Token: 0x06003457 RID: 13399 RVA: 0x0015A56A File Offset: 0x0015876A
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo00Oo.0o0.;
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x0015A572 File Offset: 0x00158772
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo00Oo.0o0. = A_0;
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x0015A57B File Offset: 0x0015877B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0o_.__0.;
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x0015A583 File Offset: 0x00158783
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0o_.__0. = A_0;
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x0015A58C File Offset: 0x0015878C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_OO_00O_.Oo.;
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x0015A594 File Offset: 0x00158794
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_OO_00O_.Oo. = A_0;
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x0015A59D File Offset: 0x0015879D
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OoOO0.O.;
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x0015A5A5 File Offset: 0x001587A5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OoOO0.O. = A_0;
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x0015A5AE File Offset: 0x001587AE
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0oO._0o00o.;
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x0015A5B8 File Offset: 0x001587B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__oo.0oO_0.);
			C1Button c1Button = this.o0oO._0o00o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0oO._0o00o. = A_0;
			c1Button = this.o0oO._0o00o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x0015A5FB File Offset: 0x001587FB
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_OO0oo.0O00_o.;
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x0015A603 File Offset: 0x00158803
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_OO0oo.0O00_o. = A_0;
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x0015A60C File Offset: 0x0015880C
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o.__oo00_OOOoo.;
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x0015A614 File Offset: 0x00158814
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			CancelEventHandler value = new CancelEventHandler(this.O0.O_0_Oo0o.);
			C1TextBox c1TextBox = this.o.__oo00_OOOoo.;
			if (c1TextBox != null)
			{
				c1TextBox.Validating -= value;
			}
			this.o.__oo00_OOOoo. = A_0;
			c1TextBox = this.o.__oo00_OOOoo.;
			if (c1TextBox != null)
			{
				c1TextBox.Validating += value;
			}
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x0015A657 File Offset: 0x00158857
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.OO0oo_0_0oO_.;
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x0015A65F File Offset: 0x0015885F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.OO0oo_0_0oO_. = A_0;
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x0015A668 File Offset: 0x00158868
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_OO_00O_.Oo.;
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x0015A670 File Offset: 0x00158870
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_OO_00O_.Oo. = A_0;
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x0015A679 File Offset: 0x00158879
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o._oOoOoO_o.;
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x0015A684 File Offset: 0x00158884
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_O.o0O.);
			C1Button c1Button = this.o._oOoOoO_o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o._oOoOoO_o. = A_0;
			c1Button = this.o._oOoOoO_o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x0015A6C7 File Offset: 0x001588C7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0_O.o0_0_.;
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x0015A6D0 File Offset: 0x001588D0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.OO_0oOo_.);
			C1Button c1Button = this.o0_O.o0_0_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0_O.o0_0_. = A_0;
			c1Button = this.o0_O.o0_0_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x0015A713 File Offset: 0x00158913
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o000.oO0__0O.;
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x0015A71B File Offset: 0x0015891B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o000.oO0__0O. = A_0;
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x0015A724 File Offset: 0x00158924
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo_._00oo___o.;
		}

		// Token: 0x06003470 RID: 13424 RVA: 0x0015A72C File Offset: 0x0015892C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO.0O_0.);
			C1Button c1Button = this.oo_._00oo___o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo_._00oo___o. = A_0;
			c1Button = this.oo_._00oo___o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x0015A76F File Offset: 0x0015896F
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O_0o_.__0.;
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x0015A778 File Offset: 0x00158978
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.OoO.OooOooO.);
			RowColEventHandler value2 = new RowColEventHandler(this.O0.O_0_Oo0o.);
			C1FlexGrid o_0o_.__0. = this.O_0o_.__0.;
			if (o_0o_.__0. != null)
			{
				o_0o_.__0..AfterEdit -= value;
				o_0o_.__0..BeforeEdit -= value2;
			}
			this.O_0o_.__0. = A_0;
			o_0o_.__0. = this.O_0o_.__0.;
			if (o_0o_.__0. != null)
			{
				o_0o_.__0..AfterEdit += value;
				o_0o_.__0..BeforeEdit += value2;
			}
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x0015A7D6 File Offset: 0x001589D6
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.Oo00Oo.0o0.;
		}

		// Token: 0x06003474 RID: 13428 RVA: 0x0015A7DE File Offset: 0x001589DE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.Oo00Oo.0o0. = A_0;
		}

		// Token: 0x06003475 RID: 13429 RVA: 0x0015A7E8 File Offset: 0x001589E8
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.Oo00Oo.0o0.;
		}

		// Token: 0x06003476 RID: 13430 RVA: 0x0015A7FC File Offset: 0x001589FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O._00__.);
				ToolStripMenuItem oo00Oo.0o0. = this.Oo00Oo.0o0.;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						oo00Oo.0o0..Click += value;
						num = 1;
						continue;
					case 1:
						return;
					case 2:
						oo00Oo.0o0..Click -= value;
						num = 3;
						continue;
					case 3:
						goto IL_62;
					case 4:
						if (oo00Oo.0o0. != null)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						if (true)
						{
						}
						if (oo00Oo.0o0. != null)
						{
							num = 2;
							continue;
						}
						goto IL_62;
					}
					break;
					IL_62:
					this.Oo00Oo.0o0. = A_0;
					oo00Oo.0o0. = this.Oo00Oo.0o0.;
					num = 4;
				}
			}
		}

		// Token: 0x06003477 RID: 13431 RVA: 0x0015A8A8 File Offset: 0x00158AA8
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O_0o_.__0.;
		}

		// Token: 0x06003478 RID: 13432 RVA: 0x0015A8BC File Offset: 0x00158ABC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o_oO_._.);
				ToolStripMenuItem o_0o_.__0. = this.O_0o_.__0.;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						o_0o_.__0..Click += value;
						num = 0;
						continue;
					case 2:
						if (o_0o_.__0. != null)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						if (o_0o_.__0. != null)
						{
							if (true)
							{
							}
							num = 4;
							continue;
						}
						goto IL_62;
					case 4:
						o_0o_.__0..Click -= value;
						num = 5;
						continue;
					case 5:
						goto IL_62;
					}
					break;
					IL_62:
					this.O_0o_.__0. = A_0;
					o_0o_.__0. = this.O_0o_.__0.;
					num = 2;
				}
			}
		}

		// Token: 0x06003479 RID: 13433 RVA: 0x0015A968 File Offset: 0x00158B68
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.o_OO_00O_.Oo.;
		}

		// Token: 0x0600347A RID: 13434 RVA: 0x0015A97C File Offset: 0x00158B7C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.Oo000._0O.);
				ToolStripMenuItem toolStripMenuItem = this.o_OO_00O_.Oo.;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_5A;
					case 1:
						toolStripMenuItem.Click += value;
						num = 2;
						continue;
					case 2:
						return;
					case 3:
						if (toolStripMenuItem != null)
						{
							num = 4;
							continue;
						}
						goto IL_5A;
					case 4:
						if (true)
						{
						}
						toolStripMenuItem.Click -= value;
						num = 0;
						continue;
					case 5:
						if (toolStripMenuItem != null)
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
					IL_5A:
					this.o_OO_00O_.Oo. = A_0;
					toolStripMenuItem = this.o_OO_00O_.Oo.;
					num = 5;
				}
			}
		}

		// Token: 0x0600347B RID: 13435 RVA: 0x0015AA22 File Offset: 0x00158C22
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_._.;
		}

		// Token: 0x0600347C RID: 13436 RVA: 0x0015AA2C File Offset: 0x00158C2C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO__o0o.oOO_o.);
			C1Button oo_._. = this.OO_._.;
			if (oo_._. != null)
			{
				oo_._..Click -= value;
			}
			this.OO_._. = A_0;
			oo_._. = this.OO_._.;
			if (oo_._. != null)
			{
				oo_._..Click += value;
			}
		}

		// Token: 0x0600347D RID: 13437 RVA: 0x0015AA70 File Offset: 0x00158C70
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O_o0oo.O0.;
		}

		// Token: 0x0600347E RID: 13438 RVA: 0x0015AA84 File Offset: 0x00158C84
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O_OOOO.0O00_o.);
				ToolStripMenuItem o_o0oo.O0. = this.O_o0oo.O0.;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_5A;
					case 2:
						if (o_o0oo.O0. != null)
						{
							num = 3;
							continue;
						}
						return;
					case 3:
						o_o0oo.O0..Click += value;
						num = 0;
						continue;
					case 4:
						if (o_o0oo.O0. != null)
						{
							num = 5;
							continue;
						}
						goto IL_5A;
					case 5:
						if (true)
						{
						}
						o_o0oo.O0..Click -= value;
						num = 1;
						continue;
					}
					break;
					IL_5A:
					this.O_o0oo.O0. = A_0;
					o_o0oo.O0. = this.O_o0oo.O0.;
					num = 2;
				}
			}
		}

		// Token: 0x0600347F RID: 13439 RVA: 0x0015AB2A File Offset: 0x00158D2A
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo00Oo.0o0.;
		}

		// Token: 0x06003480 RID: 13440 RVA: 0x0015AB32 File Offset: 0x00158D32
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.Oo00Oo.0o0. = A_0;
		}

		// Token: 0x06003481 RID: 13441 RVA: 0x0015AB3B File Offset: 0x00158D3B
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o._oOoOoO_o.;
		}

		// Token: 0x06003482 RID: 13442 RVA: 0x0015AB43 File Offset: 0x00158D43
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o._oOoOoO_o. = A_0;
		}

		// Token: 0x06003483 RID: 13443 RVA: 0x0015AB4C File Offset: 0x00158D4C
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o0_O.o0_0_.;
		}

		// Token: 0x06003484 RID: 13444 RVA: 0x0015AB54 File Offset: 0x00158D54
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o0_O.o0_0_. = A_0;
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x0015AB5D File Offset: 0x00158D5D
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o000.oO0__0O.;
		}

		// Token: 0x06003486 RID: 13446 RVA: 0x0015AB65 File Offset: 0x00158D65
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o000.oO0__0O. = A_0;
		}

		// Token: 0x06003487 RID: 13447 RVA: 0x0015AB6E File Offset: 0x00158D6E
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O_O_.0.;
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x0015AB76 File Offset: 0x00158D76
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O_O_.0. = A_0;
		}

		// Token: 0x06003489 RID: 13449 RVA: 0x0015AB7F File Offset: 0x00158D7F
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.Oo00Oo.0o0.;
		}

		// Token: 0x0600348A RID: 13450 RVA: 0x0015AB87 File Offset: 0x00158D87
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.Oo00Oo.0o0. = A_0;
		}

		// Token: 0x0600348B RID: 13451 RVA: 0x0015AB90 File Offset: 0x00158D90
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0O0.o_oOo.;
		}

		// Token: 0x0600348C RID: 13452 RVA: 0x0015AB98 File Offset: 0x00158D98
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0O0.o_oOo. = A_0;
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x0015ABA1 File Offset: 0x00158DA1
		[CompilerGenerated]
		internal virtual NumericUpDown <<EMPTY_NAME>>()
		{
			return this.Oo00Oo.0o0.;
		}

		// Token: 0x0600348E RID: 13454 RVA: 0x0015ABA9 File Offset: 0x00158DA9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(NumericUpDown A_0)
		{
			this.Oo00Oo.0o0. = A_0;
		}

		// Token: 0x0600348F RID: 13455 RVA: 0x0015ABB2 File Offset: 0x00158DB2
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.OO_._.;
		}

		// Token: 0x06003490 RID: 13456 RVA: 0x0015ABBC File Offset: 0x00158DBC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.OO.OO0O0__o0O0.);
			C1CheckBox oo_._. = this.OO_._.;
			if (oo_._. != null)
			{
				oo_._..CheckedChanged -= value;
			}
			this.OO_._. = A_0;
			oo_._. = this.OO_._.;
			if (oo_._. != null)
			{
				oo_._..CheckedChanged += value;
			}
		}

		// Token: 0x06003491 RID: 13457 RVA: 0x0015ABFF File Offset: 0x00158DFF
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O_oO0.O0OO0o_.;
		}

		// Token: 0x06003492 RID: 13458 RVA: 0x0015AC07 File Offset: 0x00158E07
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O_oO0.O0OO0o_. = A_0;
		}

		// Token: 0x06003493 RID: 13459 RVA: 0x0015AC10 File Offset: 0x00158E10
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
				if (Operators.CompareString(this.o0.OOOOOo0o.().Cols[A_1.Col].Name, "Name", true) != 0)
				{
					goto IL_14B;
				}
				IL_34:
				num2 = 3;
				if (this.o0.OOOOOo0o.().GetData(A_1.Row, "Name") == null)
				{
					goto IL_1E1;
				}
				IL_51:
				num2 = 5;
				string text = this.o0.OOOOOo0o.().GetData(A_1.Row, "Name").ToString();
				IL_6F:
				num2 = 6;
				if (Operators.CompareString(text, "", true) == 0)
				{
					goto IL_1E1;
				}
				IL_82:
				num2 = 8;
				if (this.oo.o_o_o00..DataTable.DataCols[text].IsDate)
				{
					goto IL_DA;
				}
				IL_A1:
				num2 = 9;
				this.o0.OOOOOo0o.()[A_1.Row, "DateGroup"] = null;
				IL_BB:
				num2 = 10;
				this.o0.OOOOOo0o.()[A_1.Row, "NewName"] = null;
				goto IL_1E1;
				IL_DA:
				num2 = 12;
				if (this.o0.OOOOOo0o.()[A_1.Row, "DateGroup"] != null)
				{
					goto IL_1E1;
				}
				IL_F8:
				num2 = 13;
				this.o0.OOOOOo0o.()[A_1.Row, "DateGroup"] = DateGroupEnum.Month;
				IL_117:
				num2 = 14;
				this.o0.OOOOOo0o.()[A_1.Row, "NewName"] = this.o0.OOOOOo0o.().GetDataDisplay(A_1.Row, "DateGroup");
				goto IL_1E1;
				IL_14B:
				num2 = 16;
				if (Operators.CompareString(this.o0.OOOOOo0o.().Cols[A_1.Col].Name, "DateGroup", true) != 0)
				{
					goto IL_1E1;
				}
				IL_176:
				num2 = 17;
				if (Conversions.ToInteger(this.o0.OOOOOo0o.()[A_1.Row, "DateGroup"]) != 0)
				{
					goto IL_1B2;
				}
				IL_196:
				num2 = 18;
				this.o0.OOOOOo0o.()[A_1.Row, "NewName"] = null;
				goto IL_1E1;
				IL_1B2:
				num2 = 20;
				this.o0.OOOOOo0o.()[A_1.Row, "NewName"] = this.o0.OOOOOo0o.().GetDataDisplay(A_1.Row, "DateGroup");
				IL_1E1:
				goto IL_287;
				IL_1E6:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_248:
				goto IL_27C;
				IL_24A:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_25A:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_24A;
			}
			IL_27C:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_287:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003494 RID: 13460 RVA: 0x0015AEC8 File Offset: 0x001590C8
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row > 0 && Operators.CompareString(this.o0.OOOOOo0o.().Cols[A_1.Col].Name, "DateGroup", true) == 0)
			{
				if (this.o0.OOOOOo0o.().GetData(A_1.Row, "Name") == null)
				{
					A_1.Cancel = true;
					return;
				}
				string text = this.o0.OOOOOo0o.().GetData(A_1.Row, "Name").ToString();
				if (Operators.CompareString(text, "", true) == 0 || !this.oo.o_o_o00..DataTable.DataCols[text].IsDate)
				{
					A_1.Cancel = true;
				}
			}
		}

		// Token: 0x06003495 RID: 13461 RVA: 0x0015AF78 File Offset: 0x00159178
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (Operators.CompareString(this.O0O_oo00o.O0.().Cols[A_1.Col].Name, "Name", true) == 0 && this.O0O_oo00o.O0.().GetData(A_1.Row, "Name") != null)
			{
				string text = this.O0O_oo00o.O0.().GetData(A_1.Row, "Name").ToString();
				if (Operators.CompareString(text, "", true) != 0)
				{
					if (!this.oo.o_o_o00..DataTable.DataCols[text].IsNumeric)
					{
						this.O0O_oo00o.O0.()[A_1.Row, "Aggregate"] = AggregateEnum.Count;
						return;
					}
					if (this.O0O_oo00o.O0.()[A_1.Row, "Aggregate"] == null)
					{
						this.O0O_oo00o.O0.()[A_1.Row, "Aggregate"] = AggregateEnum.Sum;
					}
				}
			}
		}

		// Token: 0x06003496 RID: 13462 RVA: 0x0015B064 File Offset: 0x00159264
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row > 0 && Operators.CompareString(this.O0O_oo00o.O0.().Cols[A_1.Col].Name, "Aggregate", true) == 0)
			{
				if (this.O0O_oo00o.O0.().GetData(A_1.Row, "Name") == null)
				{
					A_1.Cancel = true;
					return;
				}
				string text = this.O0O_oo00o.O0.().GetData(A_1.Row, "Name").ToString();
				if (Operators.CompareString(text, "", true) == 0 || !this.oo.o_o_o00..DataTable.DataCols[text].IsNumeric)
				{
					A_1.Cancel = true;
				}
			}
		}

		// Token: 0x06003497 RID: 13463 RVA: 0x0015B114 File Offset: 0x00159314
		private GroupTableBuilder <<EMPTY_NAME>>()
		{
			int num;
			GroupTableBuilder result;
			int num6;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string text = OooOOoOOo.o0oo.0O00_o.(this.oo.o_o_o00., this.OO0.0_O.().Checked);
				IL_21:
				num2 = 3;
				if (Operators.CompareString(this.O_0O.oo_O.().Text.Trim(), "", true) != 0)
				{
					goto IL_5E;
				}
				IL_40:
				num2 = 4;
				MessageBox.Show("请输入表名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_55:
				num2 = 5;
				result = null;
				goto IL_5DC;
				IL_5E:
				num2 = 6;
				int index = this.O0O_oo00o.O0.().Cols["upto"].Index;
				IL_7C:
				num2 = 7;
				if (Operators.CompareString(this.O0O_oo00o.O0.().Text.Trim(), "", true) <= 0)
				{
					goto IL_E5;
				}
				IL_9C:
				num2 = 8;
				if (Operators.CompareString(text, "", true) != 0)
				{
					goto IL_C4;
				}
				IL_AD:
				num2 = 9;
				text = this.O0O_oo00o.O0.().Text.Trim();
				goto IL_E5;
				IL_C4:
				num2 = 11;
				text = text + " And " + this.O0O_oo00o.O0.().Text.Trim();
				IL_E5:
				num2 = 12;
				GroupTableBuilder groupTableBuilder = new GroupTableBuilder(this.O_0O.oo_O.().Text, this.oo.o_o_o00..DataTable, text);
				IL_107:
				num2 = 13;
				groupTableBuilder.Caption = this.Ooo.OOO.().Text;
				IL_11C:
				num2 = 14;
				int @fixed = this.o0.OOOOOo0o.().Rows.Fixed;
				int num3 = this.o0.OOOOOo0o.().Rows.Count - 2;
				for (int i = @fixed; i <= num3; i++)
				{
					IL_14A:
					num2 = 15;
					if (Operators.CompareString(this.o0.OOOOOo0o.().GetDataDisplay(i, "Name"), "", true) > 0)
					{
						IL_170:
						num2 = 16;
						GroupOn groupOn = new GroupOn();
						IL_17A:
						num2 = 17;
						groupOn.Name = this.o0.OOOOOo0o.()[i, "Name"].ToString();
						IL_19B:
						num2 = 18;
						if (this.o0.OOOOOo0o.()[i, "DateGroup"] != null)
						{
							IL_1B2:
							num2 = 19;
							groupOn.DateGroup = (DateGroupEnum)Conversions.ToInteger(this.o0.OOOOOo0o.()[i, "DateGroup"]);
						}
						IL_1D3:
						num2 = 20;
						if (this.o0.OOOOOo0o.()[i, "NewName"] != null)
						{
							IL_1EA:
							num2 = 21;
							groupOn.NewName = this.o0.OOOOOo0o.()[i, "NewName"].ToString();
						}
						IL_20B:
						num2 = 22;
						if (this.o0.OOOOOo0o.()[i, "NewCaption"] != null)
						{
							IL_222:
							num2 = 23;
							groupOn.NewCaption = this.o0.OOOOOo0o.()[i, "NewCaption"].ToString();
						}
						IL_243:
						num2 = 24;
						groupTableBuilder.Groups.Add(groupOn);
					}
					IL_254:
					num2 = 25;
				}
				IL_266:
				num2 = 26;
				int fixed2 = this.O0O_oo00o.O0.().Rows.Fixed;
				int num4 = this.O0O_oo00o.O0.().Rows.Count - 2;
				for (int j = fixed2; j <= num4; j++)
				{
					IL_294:
					num2 = 27;
					if (Operators.CompareString(this.O0O_oo00o.O0.().GetDataDisplay(j, "Name"), "", true) > 0)
					{
						IL_2BA:
						num2 = 28;
						TotalOn totalOn = new TotalOn();
						IL_2C4:
						num2 = 29;
						totalOn.Name = this.O0O_oo00o.O0.()[j, "Name"].ToString();
						IL_2E5:
						num2 = 30;
						if (this.O0O_oo00o.O0.()[j, "Aggregate"] != null)
						{
							IL_2FC:
							num2 = 31;
							totalOn.Aggregate = (AggregateEnum)Conversions.ToInteger(this.O0O_oo00o.O0.()[j, "Aggregate"]);
						}
						IL_31D:
						num2 = 32;
						if (this.O0O_oo00o.O0.()[j, "NewName"] != null)
						{
							IL_334:
							num2 = 33;
							totalOn.NewName = this.O0O_oo00o.O0.()[j, "NewName"].ToString();
						}
						IL_355:
						num2 = 34;
						if (this.O0O_oo00o.O0.()[j, "NewCaption"] != null)
						{
							IL_36C:
							num2 = 35;
							totalOn.NewCaption = this.O0O_oo00o.O0.()[j, "NewCaption"].ToString();
						}
						IL_38D:
						num2 = 36;
						if (this.O0O_oo00o.O0.().GetCellCheck(j, index) == CheckEnum.Checked)
						{
							IL_3A2:
							num2 = 37;
							totalOn.upto = true;
						}
						IL_3AD:
						num2 = 38;
						groupTableBuilder.Totals.Add(totalOn);
					}
					IL_3BE:
					num2 = 39;
				}
				IL_3D0:
				num2 = 40;
				groupTableBuilder.VerticalTotal = this.o._O_0oO.().Checked;
				IL_3E5:
				num2 = 41;
				groupTableBuilder.GrandProportion = this.o0.o__.().Checked;
				IL_3FA:
				num2 = 42;
				groupTableBuilder.GroupProportion = this.O_0.o0_o.().Checked;
				IL_40F:
				num2 = 43;
				groupTableBuilder.CircleGrowth = this.o0O.o_.().Checked;
				IL_424:
				num2 = 44;
				groupTableBuilder.SamePeriodGrowth = this.oo_oO___0.00o0.().Checked;
				IL_439:
				num2 = 45;
				groupTableBuilder.Decimals = Convert.ToInt32(this.O0o0O0.0O.().Value);
				IL_453:
				num2 = 46;
				groupTableBuilder.FromServer = this.OO0.0_O.().Checked;
				IL_468:
				num2 = 47;
				if (this.oo.o_o_o00..OO_OoOO.O0o_. == null || this.oo.o_o_o00..OO_OoOO.O0o_..FindForm() != Main.O0.oOO00. || Operators.CompareString(this.oo.o_o_o00..DataTable.LoadTop, "", true) <= 0 || !this.oo.o_o_o00..AllowBackEndFilter)
				{
					goto IL_5A7;
				}
				IL_4C6:
				num2 = 48;
				groupTableBuilder.FromServer = true;
				IL_4D1:
				num2 = 49;
				if (!this.OO0.0_O.().Checked)
				{
					goto IL_4EE;
				}
				IL_4E1:
				num2 = 50;
				groupTableBuilder.FromAll = true;
				goto IL_508;
				IL_4EE:
				num2 = 52;
				groupTableBuilder.Filter = this.oo.o_o_o00..DataTable.LoadFilter;
				IL_508:
				num2 = 53;
				if (Operators.CompareString(this.O0O_oo00o.O0.().Text.Trim(), "", true) <= 0)
				{
					goto IL_5A7;
				}
				IL_529:
				num2 = 54;
				if (Operators.CompareString(groupTableBuilder.Filter, "", true) <= 0)
				{
					goto IL_58D;
				}
				IL_541:
				num2 = 55;
				groupTableBuilder.Filter = string.Concat(new string[]
				{
					"(",
					groupTableBuilder.Filter,
					") And (",
					this.O0O_oo00o.O0.().Text.Trim(),
					")"
				});
				goto IL_5A7;
				IL_58D:
				num2 = 57;
				groupTableBuilder.Filter = this.O0O_oo00o.O0.().Text.Trim();
				IL_5A7:
				num2 = 58;
				groupTableBuilder.ExtendFilter = this.O0O_oo00o.O0.().Text.Trim();
				IL_5C1:
				num2 = 59;
				groupTableBuilder.Subtotal = this.oOo____0.O0__o.().Checked;
				IL_5D6:
				num2 = 60;
				result = groupTableBuilder;
				IL_5DC:
				goto IL_722;
				IL_5E1:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_6E3:
				goto IL_717;
				IL_6E5:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_6F5:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_6E5;
			}
			IL_717:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_722:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06003498 RID: 13464 RVA: 0x0015B868 File Offset: 0x00159A68
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			GroupTableBuilder groupTableBuilder = this.O.OoooO_O.();
			if (groupTableBuilder != null && groupTableBuilder.Groups.Count > 0 && groupTableBuilder.Totals.Count > 0)
			{
				groupTableBuilder.Build();
				groupTableBuilder.FromServer = this.OO0.0_O.().Checked;
				this.oo.o_o_o00..O__oO.00_o. = groupTableBuilder;
				if (OO_00oOO.Tables.get_Contains(groupTableBuilder.TableName))
				{
					OO_00oOO.MainTable = OO_00oOO.Tables[groupTableBuilder.TableName];
				}
				base.DialogResult = DialogResult.OK;
				this.oo.o_o_o00..NeedSaveSetting = true;
				this.oo.o_o_o00..O.O0_00o.(true);
			}
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x0015B908 File Offset: 0x00159B08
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

		// Token: 0x0600349A RID: 13466 RVA: 0x0015B974 File Offset: 0x00159B74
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

		// Token: 0x0600349B RID: 13467 RVA: 0x0015B9CC File Offset: 0x00159BCC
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

		// Token: 0x0600349C RID: 13468 RVA: 0x0015BA25 File Offset: 0x00159C25
		private void <<EMPTY_NAME>>(object A_0, CancelEventArgs A_1)
		{
			if (Operators.CompareString(this.O_0O.oo_O.().Text, "", true) > 0 && !O__OO0__O.O0O0.o_.(this.O_0O.oo_O.().Text))
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x0600349D RID: 13469 RVA: 0x0015BA5C File Offset: 0x00159C5C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			GroupTableBuilder groupTableBuilder = this.O.OoooO_O.();
			if (groupTableBuilder != null && groupTableBuilder.Groups.Count > 0 && groupTableBuilder.Totals.Count > 0)
			{
				GroupTableProperty a_ = new GroupTableProperty(groupTableBuilder);
				new O\u3002\u3000\u3002\u3002\u3000(this.oo.o_o_o00., O__OO0__O.O.__.(a_, false, '\v', false), ExtendTablePropertyTypeEnum.GroupTable).ShowDialog();
			}
		}

		// Token: 0x0600349E RID: 13470 RVA: 0x0015BAB2 File Offset: 0x00159CB2
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new O\u3002\u3000\u3000\u3000\u30020\u3002\u3000\u3000\u3002\u3000\u3002(this.oo.o_o_o00., ExtendTablePropertyTypeEnum.GroupTable).ShowDialog();
		}

		// Token: 0x0600349F RID: 13471 RVA: 0x0015BAC6 File Offset: 0x00159CC6
		public j6(bool A_0) : this(A_0, OO_00oOO.CurrentTable)
		{
		}

		// Token: 0x060034A0 RID: 13472 RVA: 0x0015BAD4 File Offset: 0x00159CD4
		public j6(bool A_0, Table A_1)
		{
			base.Activated += this.O0o0o.oOo.;
			base.Load += this.O.OoooO_O.;
			base.FormClosed += this.O.OoooO_O.;
			int num2;
			int num5;
			object obj;
			try
			{
				IL_3C:
				int num = 1;
				this.OoOo_o000oo_.0.();
				IL_44:
				num = 2;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_5B:
				num = 3;
				C1FlexGrid[] array = new C1FlexGrid[]
				{
					this.o0.OOOOOo0o.(),
					this.O0O_oo00o.O0.()
				};
				IL_76:
				num = 4;
				foreach (C1FlexGrid c1FlexGrid in array)
				{
					IL_87:
					num = 5;
					c1FlexGrid.Styles.SelectedColumnHeader.Clear();
					IL_9A:
					num = 6;
					c1FlexGrid.Styles.Alternate.Clear();
					IL_AD:
					num = 7;
					c1FlexGrid.Styles.Focus.Clear();
					IL_C0:
					num = 8;
					c1FlexGrid.Styles.Focus.MergeWith(c1FlexGrid.Styles.Normal);
					IL_DF:
					num = 9;
					c1FlexGrid.FocusRect = FocusRectEnum.Solid;
					IL_EA:
					num = 10;
					c1FlexGrid.AllowSorting = AllowSortingEnum.None;
					IL_F5:
					num = 11;
				}
				IL_109:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_110:
				num = 13;
				this.oo.o_o_o00. = A_1;
				IL_11A:
				num = 14;
				ListDictionary listDictionary = new ListDictionary();
				IL_124:
				num = 15;
				ListDictionary listDictionary2 = new ListDictionary();
				IL_12E:
				num = 16;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				IL_138:
				num = 17;
				IEnumerator<Col> enumerator = A_1.Cols.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Col col = enumerator.Current;
					IL_153:
					num = 18;
					dictionary.Add(col.Name, col.Caption);
					IL_16B:
					num = 19;
				}
				IL_177:
				num = 20;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_185:
				num = 21;
				this.o0.OOOOOo0o.().Cols["Name"].DataMap = dictionary;
				IL_1A4:
				num = 22;
				this.O0O_oo00o.O0.().Cols["Name"].DataMap = dictionary;
				IL_1C3:
				num = 23;
				listDictionary.Add(AggregateEnum.Sum, "累计值");
				IL_1D8:
				num = 24;
				listDictionary.Add(AggregateEnum.Average, "平均值");
				IL_1ED:
				num = 25;
				listDictionary.Add(AggregateEnum.Count, "记录数");
				IL_202:
				num = 26;
				listDictionary.Add(AggregateEnum.Max, "最大值");
				IL_217:
				num = 27;
				listDictionary.Add(AggregateEnum.Min, "最小值");
				IL_22C:
				num = 28;
				this.O0O_oo00o.O0.().Cols["Aggregate"].DataMap = listDictionary;
				IL_24B:
				num = 29;
				listDictionary2.Add(DateGroupEnum.Month, "月");
				IL_260:
				num = 30;
				listDictionary2.Add(DateGroupEnum.Quarter, "季");
				IL_275:
				num = 31;
				listDictionary2.Add(DateGroupEnum.Year, "年");
				IL_28A:
				num = 32;
				listDictionary2.Add(DateGroupEnum.Week, "周");
				IL_29F:
				num = 33;
				listDictionary2.Add(DateGroupEnum.Day, "日");
				IL_2B4:
				num = 34;
				listDictionary2.Add(DateGroupEnum.Hour, "时");
				IL_2C9:
				num = 35;
				listDictionary2.Add(DateGroupEnum.Minute, "分");
				IL_2DE:
				num = 36;
				listDictionary2.Add(DateGroupEnum.Second, "秒");
				IL_2F3:
				num = 37;
				listDictionary2.Add(DateGroupEnum.DayOfWeek, "周日");
				IL_309:
				num = 38;
				listDictionary2.Add(DateGroupEnum.DayOfYear, "年日");
				IL_31F:
				num = 39;
				listDictionary2.Add(DateGroupEnum.None, "无");
				IL_334:
				num = 40;
				this.o0.OOOOOo0o.().Cols["DateGroup"].DataMap = listDictionary2;
				bool flag;
				int num3;
				do
				{
					IL_353:
					num = 42;
					flag = false;
					IL_359:
					num = 43;
					num3++;
					IL_362:
					num = 44;
					string right = "统计表" + Conversions.ToString(num3);
					IL_378:
					num = 45;
					IEnumerator<DataTable> enumerator2 = OO_00oOO.DataTables.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						DataTable dataTable = enumerator2.Current;
						IL_392:
						num = 46;
						if (Operators.CompareString(dataTable.Name, right, true) == 0)
						{
							IL_3A6:
							num = 47;
							flag = true;
							break;
						}
						IL_3AE:
						num = 49;
					}
					IL_3BA:
					num = 50;
					if (enumerator2 != null)
					{
						enumerator2.Dispose();
					}
					IL_3C8:
					num = 51;
				}
				while (flag);
				IL_3CF:
				num = 52;
				this.O_0O.oo_O.().Value = "统计表" + Conversions.ToString(num3);
				IL_3EE:
				num = 53;
				if (A_0 || A_1.O__oO.00_o. == null)
				{
					goto IL_8F2;
				}
				IL_402:
				num = 54;
				GroupTableBuilder groupTableBuilder = A_1.O__oO.00_o.;
				IL_40D:
				num = 55;
				this.O_0O.oo_O.().Value = groupTableBuilder.TableName;
				IL_422:
				num = 56;
				this.Ooo.OOO.().Value = groupTableBuilder.Caption;
				IL_437:
				num = 57;
				this.O0O_oo00o.O0.().Value = groupTableBuilder.ExtendFilter;
				IL_44C:
				num = 58;
				this.o._O_0oO.().Checked = A_1.O__oO.00_o..VerticalTotal;
				IL_465:
				num = 59;
				this.oOo____0.O0__o.().Checked = A_1.O__oO.00_o..Subtotal;
				IL_47E:
				num = 60;
				this.o0.o__.().Checked = A_1.O__oO.00_o..GrandProportion;
				IL_497:
				num = 61;
				this.O_0.o0_o.().Checked = A_1.O__oO.00_o..GroupProportion;
				IL_4B0:
				num = 62;
				this.oo_oO___0.00o0.().Checked = A_1.O__oO.00_o..SamePeriodGrowth;
				IL_4C9:
				num = 63;
				this.o0O.o_.().Checked = A_1.O__oO.00_o..CircleGrowth;
				IL_4E2:
				num = 64;
				this.O0o0O0.0O.().Value = new decimal(A_1.O__oO.00_o..Decimals);
				IL_500:
				num = 65;
				this.OO0.0_O.().Checked = A_1.O__oO.00_o..FromServer;
				IL_519:
				num = 66;
				IEnumerator<GroupOn> enumerator3 = groupTableBuilder.Groups.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					GroupOn groupOn = enumerator3.Current;
					IL_538:
					num = 67;
					if (A_1.DataTable.DataCols.Contains(groupOn.Name))
					{
						IL_557:
						num = 69;
						this.o0.OOOOOo0o.().AddItem(string.Concat(new string[]
						{
							groupOn.Name + "\t",
							"\t",
							groupOn.NewName,
							"\t",
							groupOn.NewCaption
						}));
						IL_5A9:
						num = 70;
						if (A_1.DataTable.DataCols[groupOn.Name].IsDate)
						{
							IL_5CA:
							num = 71;
							this.o0.OOOOOo0o.()[this.o0.OOOOOo0o.().Rows.Count - 1, "DateGroup"] = groupOn.DateGroup;
						}
						else
						{
							IL_5FD:
							num = 73;
							this.o0.OOOOOo0o.()[this.o0.OOOOOo0o.().Rows.Count - 1, "DateGroup"] = null;
						}
						IL_623:
						num = 74;
						if (Operators.CompareString(groupOn.Name, groupOn.NewName, true) != 0)
						{
							IL_63C:
							num = 75;
							this.o0.OOOOOo0o.()[this.o0.OOOOOo0o.().Rows.Count - 1, "NewName"] = groupOn.NewName;
						}
						else
						{
							IL_66A:
							num = 77;
							this.o0.OOOOOo0o.()[this.o0.OOOOOo0o.().Rows.Count - 1, "NewName"] = null;
						}
						IL_690:
						num = 78;
						if (Operators.CompareString(groupOn.NewCaption, "", true) > 0)
						{
							IL_6A8:
							num = 79;
							this.o0.OOOOOo0o.()[this.o0.OOOOOo0o.().Rows.Count - 1, "NewCaption"] = groupOn.NewCaption;
						}
					}
					IL_6D4:
					num = 80;
				}
				IL_6E3:
				num = 81;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
				IL_6F1:
				num = 82;
				IEnumerator<TotalOn> enumerator4 = groupTableBuilder.Totals.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					TotalOn totalOn = enumerator4.Current;
					IL_710:
					num = 83;
					if (Operators.CompareString(totalOn.NewName, totalOn.Name + "_" + OooOOoOOo.o0oo.0O00_o.(totalOn.Aggregate), true) == 0)
					{
						IL_73F:
						num = 84;
						totalOn.NewName = "";
					}
					IL_74E:
					num = 85;
					if (A_1.DataTable.DataCols.Contains(totalOn.Name))
					{
						IL_76D:
						num = 86;
						this.O0O_oo00o.O0.().AddItem(string.Concat(new string[]
						{
							totalOn.Name + "\t",
							"\t",
							totalOn.NewName,
							"\t",
							totalOn.NewCaption
						}));
						IL_7BF:
						num = 87;
						this.O0O_oo00o.O0.()[this.O0O_oo00o.O0.().Rows.Count - 1, "Aggregate"] = totalOn.Aggregate;
						IL_7F0:
						num = 88;
						if (Operators.CompareString(totalOn.Name, totalOn.NewName, true) != 0)
						{
							IL_809:
							num = 89;
							this.O0O_oo00o.O0.()[this.O0O_oo00o.O0.().Rows.Count - 1, "NewName"] = totalOn.NewName;
						}
						else
						{
							IL_837:
							num = 91;
							this.O0O_oo00o.O0.()[this.O0O_oo00o.O0.().Rows.Count - 1, "NewName"] = null;
						}
						IL_85D:
						num = 92;
						if (Operators.CompareString(totalOn.NewCaption, "", true) > 0)
						{
							IL_875:
							num = 93;
							this.O0O_oo00o.O0.()[this.O0O_oo00o.O0.().Rows.Count - 1, "NewCaption"] = totalOn.NewCaption;
						}
						IL_8A1:
						num = 94;
						this.O0O_oo00o.O0.()[this.O0O_oo00o.O0.().Rows.Count - 1, "upto"] = totalOn.upto;
					}
					IL_8D2:
					num = 95;
				}
				IL_8E1:
				num = 96;
				if (enumerator4 != null)
				{
					enumerator4.Dispose();
				}
				IL_8EF:
				groupTableBuilder = null;
				IL_8F2:
				num = 98;
				this.o0.OOOOOo0o.().AllowAddNew = true;
				IL_901:
				num = 99;
				this.O0O_oo00o.O0.().AllowAddNew = true;
				IL_910:
				num = 100;
				this.oOo____0.O0__o.().Visible = (OO_00oOO.User.Type == UserTypeEnum.Developer);
				IL_92B:
				num = 101;
				this.OO0.0_O.().Enabled = A_1.AllowBackgroundStatistics;
				IL_93F:
				num = 102;
				this.oOo____0.O0__o.().Visible = false;
				IL_94E:
				goto IL_B3C;
				IL_953:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_AFD:
				goto IL_B31;
				IL_AFF:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_B0F:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_AFF;
			}
			IL_B31:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_B3C:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060034A1 RID: 13473 RVA: 0x0015C644 File Offset: 0x0015A844
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0O_oo00o.O0.().Value = this.oo.o_o_o00..DataTable.ooo_oO0O_.o0O.(this.O0O_oo00o.O0.().Text, true);
		}

		// Token: 0x060034A2 RID: 13474 RVA: 0x0015C670 File Offset: 0x0015A870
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
				GroupTableBuilder groupTableBuilder = this.O.OoooO_O.();
				IL_10:
				num2 = 3;
				if (groupTableBuilder == null)
				{
					goto IL_8EB;
				}
				IL_18:
				num2 = 5;
				StringBuilder stringBuilder = new StringBuilder();
				IL_21:
				num2 = 6;
				stringBuilder.Append(string.Concat(new string[]
				{
					"Dim g As New GroupTableBuilder(\"",
					groupTableBuilder.TableName,
					"\", DataTables(\"",
					groupTableBuilder.SourceDataTable.Name,
					"\"))"
				}));
				IL_65:
				num2 = 7;
				stringBuilder.Append("\r\n");
				IL_74:
				num2 = 8;
				if (Operators.CompareString(groupTableBuilder.Caption, "", true) <= 0)
				{
					goto IL_BA;
				}
				IL_8A:
				num2 = 9;
				stringBuilder.Append("g.Caption = \"" + groupTableBuilder.Caption + "\"");
				IL_AA:
				num2 = 10;
				stringBuilder.Append("\r\n");
				IL_BA:
				num2 = 11;
				IEnumerator<GroupOn> enumerator = groupTableBuilder.Groups.GetEnumerator();
				while (enumerator.MoveNext())
				{
					GroupOn groupOn = enumerator.Current;
					IL_D8:
					num2 = 12;
					string text = "";
					IL_E2:
					num2 = 13;
					if (Operators.CompareString(groupOn.NewName, groupOn.Name, true) != 0)
					{
						IL_FB:
						num2 = 14;
						text = groupOn.NewName;
					}
					IL_107:
					num2 = 15;
					if (this.oo.o_o_o00..DataTable.DataCols[groupOn.Name].IsDate && groupOn.DateGroup != DateGroupEnum.Month)
					{
						IL_13D:
						num2 = 16;
						string text2 = "DateGroupEnum." + Enum.GetName(typeof(DateGroupEnum), groupOn.DateGroup);
						IL_167:
						num2 = 17;
						if (Operators.CompareString(groupOn.NewCaption, "", true) > 0)
						{
							IL_17F:
							num2 = 18;
							stringBuilder.Append(string.Concat(new string[]
							{
								"g.Groups.AddDef(\"",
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
							IL_1E1:
							num2 = 20;
							if (Operators.CompareString(text, "", true) > 0)
							{
								IL_1F4:
								num2 = 21;
								stringBuilder.Append(string.Concat(new string[]
								{
									"g.Groups.AddDef(\"",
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
								IL_243:
								num2 = 23;
								stringBuilder.Append(string.Concat(new string[]
								{
									"g.Groups.AddDef(\"",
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
						IL_285:
						num2 = 25;
						if (Operators.CompareString(groupOn.NewCaption, "", true) > 0)
						{
							IL_29D:
							num2 = 26;
							stringBuilder.Append(string.Concat(new string[]
							{
								"g.Groups.AddDef(\"",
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
							IL_2EE:
							num2 = 28;
							if (Operators.CompareString(text, "", true) > 0)
							{
								IL_301:
								num2 = 29;
								stringBuilder.Append(string.Concat(new string[]
								{
									"g.Groups.AddDef(\"",
									groupOn.Name,
									"\", \"",
									text,
									"\")"
								}));
							}
							else
							{
								IL_340:
								num2 = 31;
								stringBuilder.Append("g.Groups.AddDef(\"" + groupOn.Name + "\")");
							}
						}
					}
					IL_361:
					num2 = 32;
					stringBuilder.Append("\r\n");
					IL_371:
					num2 = 33;
				}
				IL_380:
				num2 = 34;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_38E:
				num2 = 35;
				IEnumerator<TotalOn> enumerator2 = groupTableBuilder.Totals.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					TotalOn totalOn = enumerator2.Current;
					IL_3AC:
					num2 = 36;
					string text3 = "";
					IL_3B6:
					num2 = 37;
					if (Operators.CompareString(totalOn.NewName, totalOn.Name, true) != 0)
					{
						IL_3CF:
						num2 = 38;
						text3 = totalOn.NewName;
					}
					IL_3DB:
					num2 = 39;
					if (totalOn.Aggregate == AggregateEnum.Sum)
					{
						IL_3EB:
						num2 = 40;
						if (Operators.CompareString(totalOn.NewCaption, "", true) > 0)
						{
							IL_403:
							num2 = 41;
							stringBuilder.Append(string.Concat(new string[]
							{
								"g.Totals.AddDef(\"",
								totalOn.Name,
								"\", \"",
								text3,
								"\", \"",
								totalOn.NewCaption,
								"\""
							}));
						}
						else
						{
							IL_457:
							num2 = 43;
							if (Operators.CompareString(text3, "", true) > 0)
							{
								IL_46A:
								num2 = 44;
								stringBuilder.Append(string.Concat(new string[]
								{
									"g.Totals.AddDef(\"",
									totalOn.Name,
									"\", \"",
									text3,
									"\""
								}));
							}
							else
							{
								IL_4AC:
								num2 = 46;
								stringBuilder.Append("g.Totals.AddDef(\"" + totalOn.Name + "\"");
							}
						}
					}
					else
					{
						IL_4D2:
						num2 = 48;
						string text4 = "AggregateEnum." + Enum.GetName(typeof(AggregateEnum), totalOn.Aggregate);
						IL_4FC:
						num2 = 49;
						if (Operators.CompareString(totalOn.NewCaption, "", true) > 0)
						{
							IL_514:
							num2 = 50;
							stringBuilder.Append(string.Concat(new string[]
							{
								"g.Totals.AddDef(\"",
								totalOn.Name,
								"\", ",
								text4,
								", \"",
								text3,
								"\", \"",
								totalOn.NewCaption,
								"\""
							}));
						}
						else
						{
							IL_576:
							num2 = 52;
							if (Operators.CompareString(text3, "", true) > 0)
							{
								IL_589:
								num2 = 53;
								stringBuilder.Append(string.Concat(new string[]
								{
									"g.Totals.AddDef(\"",
									totalOn.Name,
									"\", ",
									text4,
									", \"",
									text3,
									"\""
								}));
							}
							else
							{
								IL_5D5:
								num2 = 55;
								stringBuilder.Append("g.Totals.AddDef(\"" + totalOn.Name + "\", " + text4);
							}
						}
					}
					IL_5F8:
					num2 = 56;
					if (totalOn.upto)
					{
						IL_604:
						num2 = 57;
						stringBuilder.Append(",True");
					}
					IL_614:
					num2 = 58;
					stringBuilder = stringBuilder.Append(")");
					IL_625:
					num2 = 59;
					stringBuilder.Append("\r\n");
					IL_635:
					num2 = 60;
				}
				IL_644:
				num2 = 61;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_652:
				num2 = 62;
				if (!this.o._O_0oO.().Checked)
				{
					goto IL_682;
				}
				IL_662:
				num2 = 63;
				stringBuilder.Append("g.VerticalTotal = True");
				IL_672:
				num2 = 64;
				stringBuilder.Append("\r\n");
				IL_682:
				num2 = 65;
				if (!this.oOo____0.O0__o.().Checked)
				{
					goto IL_6B2;
				}
				IL_692:
				num2 = 66;
				stringBuilder.Append("g.SubTotal = True");
				IL_6A2:
				num2 = 67;
				stringBuilder.Append("\r\n");
				IL_6B2:
				num2 = 68;
				if (!this.O_0.o0_o.().Checked)
				{
					goto IL_6E2;
				}
				IL_6C2:
				num2 = 69;
				stringBuilder.Append("g.GroupProportion = True");
				IL_6D2:
				num2 = 70;
				stringBuilder.Append("\r\n");
				IL_6E2:
				num2 = 71;
				if (!this.o0.o__.().Checked)
				{
					goto IL_712;
				}
				IL_6F2:
				num2 = 72;
				stringBuilder.Append("g.GrandProportion = True");
				IL_702:
				num2 = 73;
				stringBuilder.Append("\r\n");
				IL_712:
				num2 = 74;
				if (!this.oo_oO___0.00o0.().Checked)
				{
					goto IL_742;
				}
				IL_722:
				num2 = 75;
				stringBuilder.Append("g.SamePeriodGrowth = True");
				IL_732:
				num2 = 76;
				stringBuilder.Append("\r\n");
				IL_742:
				num2 = 77;
				if (!this.o0O.o_.().Checked)
				{
					goto IL_772;
				}
				IL_752:
				num2 = 78;
				stringBuilder.Append("g.CircleGrowth = True");
				IL_762:
				num2 = 79;
				stringBuilder.Append("\r\n");
				IL_772:
				num2 = 80;
				if (decimal.Compare(this.O0o0O0.0O.().Value, 4m) == 0)
				{
					goto IL_7C8;
				}
				IL_78E:
				num2 = 81;
				stringBuilder.Append("g.Decimals = " + Conversions.ToString(Convert.ToInt32(this.O0o0O0.0O.().Value)));
				IL_7B8:
				num2 = 82;
				stringBuilder.Append("\r\n");
				IL_7C8:
				num2 = 83;
				if (!this.OO0.0_O.().Checked)
				{
					goto IL_81F;
				}
				IL_7D8:
				num2 = 84;
				if (!this.oo.o_o_o00..DataTable.frd_IsInnerTable && !this.oo.o_o_o00..DataTable.frd_IsOuterTable)
				{
					goto IL_81F;
				}
				IL_7FF:
				num2 = 85;
				stringBuilder.Append("g.FromServer = True");
				IL_80F:
				num2 = 86;
				stringBuilder.Append("\r\n");
				IL_81F:
				num2 = 87;
				if (Operators.CompareString(this.O0O_oo00o.O0.().Text, "", true) <= 0)
				{
					goto IL_870;
				}
				IL_83B:
				num2 = 88;
				stringBuilder.Append("g.Filter = \"" + this.O0O_oo00o.O0.().Text + "\"");
				IL_860:
				num2 = 89;
				stringBuilder.Append("\r\n");
				IL_870:
				num2 = 90;
				stringBuilder.Append("g.Build()");
				IL_880:
				num2 = 91;
				stringBuilder.Append("\r\n");
				IL_890:
				num2 = 92;
				stringBuilder.Append("MainTable = Tables(\"" + groupTableBuilder.TableName + "\")");
				IL_8B0:
				num2 = 93;
				o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002 o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u = new o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002();
				IL_8BA:
				num2 = 94;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.O.0oo0O_.().Text = stringBuilder.ToString();
				IL_8D0:
				num2 = 95;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.O.0oo0O_.().SelectionStart = 0;
				IL_8E0:
				num2 = 96;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.ShowDialog();
				IL_8EB:
				goto IL_AC1;
				IL_8F0:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_A82:
				goto IL_AB6;
				IL_A84:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_A94:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_A84;
			}
			IL_AB6:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_AC1:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060034A3 RID: 13475 RVA: 0x0015D164 File Offset: 0x0015B364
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

		// Token: 0x060034A4 RID: 13476 RVA: 0x0015D1B8 File Offset: 0x0015B3B8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO0.0_O.().Checked)
			{
				this.O.00o_Oo_OOO_.().Enabled = false;
				if (!this.oo.o_o_o00..DataTable.frd_IsInnerTable)
				{
					this.oo.o_o_o00..DataTable.frd_IsOuterTable;
					return;
				}
			}
			else
			{
				if (this.oo.o_o_o00..OO_OoOO.O0o_. != null && this.oo.o_o_o00..OO_OoOO.O0o_..FindForm() == Main.O0.oOO00. && Operators.CompareString(this.oo.o_o_o00..DataTable.LoadTop, "", true) > 0 && this.oo.o_o_o00..AllowBackEndFilter)
				{
					this.O.00o_Oo_OOO_.().Enabled = false;
					return;
				}
				this.O.00o_Oo_OOO_.().Enabled = true;
			}
		}

		// Token: 0x060034A5 RID: 13477 RVA: 0x0015D26A File Offset: 0x0015B46A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.a == 0)
			{
				this.a = 1;
				this.oo.o_o_o00..ooOoo.0O.();
			}
		}

		// Token: 0x060034A6 RID: 13478 RVA: 0x0015D288 File Offset: 0x0015B488
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo.o_o_o00..Rows.Count < 2)
			{
				this.OO0.0_O.().Checked = true;
			}
			if (this.oo.o_o_o00..OO_OoOO.O0o_. != null && this.oo.o_o_o00..OO_OoOO.O0o_..FindForm() == Main.O0.oOO00. && Operators.CompareString(this.oo.o_o_o00..DataTable.LoadTop, "", true) > 0 && this.oo.o_o_o00..AllowBackEndFilter)
			{
				this.O.00o_Oo_OOO_.().Enabled = false;
			}
		}

		// Token: 0x060034A7 RID: 13479 RVA: 0x0015D30F File Offset: 0x0015B50F
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400155A RID: 5466
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400155B RID: 5467
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400155C RID: 5468
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400155D RID: 5469
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400155E RID: 5470
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400155F RID: 5471
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001560 RID: 5472
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001561 RID: 5473
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001562 RID: 5474
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001563 RID: 5475
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001564 RID: 5476
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001565 RID: 5477
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001566 RID: 5478
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001567 RID: 5479
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001568 RID: 5480
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001569 RID: 5481
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400156A RID: 5482
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x0400156B RID: 5483
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400156C RID: 5484
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400156D RID: 5485
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400156E RID: 5486
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400156F RID: 5487
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04001570 RID: 5488
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001571 RID: 5489
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001572 RID: 5490
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001573 RID: 5491
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001574 RID: 5492
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001575 RID: 5493
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001576 RID: 5494
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001577 RID: 5495
		[CompilerGenerated]
		private NumericUpDown <<EMPTY_NAME>>;

		// Token: 0x04001578 RID: 5496
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001579 RID: 5497
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400157A RID: 5498
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400157B RID: 5499
		private int a;
	}
}
