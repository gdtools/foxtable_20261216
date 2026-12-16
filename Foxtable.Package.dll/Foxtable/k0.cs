using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000446 RID: 1094
	[DesignerGenerated]
	internal partial class k0 : Form
	{
		// Token: 0x0600481A RID: 18458 RVA: 0x001E4CB0 File Offset: 0x001E2EB0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OOo_o.o. != null)
				{
					this.OOo_o.o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600481B RID: 18459 RVA: 0x001E4CF0 File Offset: 0x001E2EF0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OOo_o.o. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(k0));
			this.O0._O0_Oo_ooo.(new C1FlexGrid());
			this.OO.OoooO_oo.(new C1Button());
			this.O_oo0_0_.O_OO.(new C1Button());
			this.oo0.oO00_.(new C1Button());
			this.o_o.0oO__O_O0.(new C1Button());
			this.OOo.0O0.(new C1Button());
			this.o_000_o.O00_.(new C1TextBox());
			this.oO.O0O.(new C1Button());
			this.OO0.o_.(new C1FlexGrid());
			this.o_000_o.O00_.(new Timer(this.OOo_o.o.));
			this.OooOoO.0O.(new C1TextBox());
			this.O0._O0_Oo_ooo.(new Label());
			this.OO0.o_.(new C1Button());
			this.o.oo_0_o_.(new C1Button());
			this.o_000_o.O00_.(new Label());
			this.OO0.o_.(new C1ComboBox());
			((ISupportInitialize)this.o0_O_O._OO.()).BeginInit();
			((ISupportInitialize)this.Ooo_0Oo0O___.o.()).BeginInit();
			base.SuspendLayout();
			this.o0_O_O._OO.().AllowDragging = AllowDraggingEnum.None;
			this.o0_O_O._OO.().AllowEditing = false;
			this.o0_O_O._OO.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.o0_O_O._OO.().ColumnInfo = componentResourceManager.GetString("C1FlexGrid1.ColumnInfo");
			this.o0_O_O._OO.().ExtendLastCol = true;
			this.o0_O_O._OO.().FocusRect = FocusRectEnum.None;
			this.o0_O_O._OO.().Location = new Point(13, 41);
			this.o0_O_O._OO.().Name = "C1FlexGrid1";
			this.o0_O_O._OO.().Rows.Count = 2;
			this.o0_O_O._OO.().Rows.DefaultSize = 19;
			this.o0_O_O._OO.().SelectionMode = SelectionModeEnum.ListBox;
			this.o0_O_O._OO.().Size = new Size(661, 280);
			this.o0_O_O._OO.().StyleInfo = componentResourceManager.GetString("C1FlexGrid1.StyleInfo");
			this.o0_O_O._OO.().TabIndex = 0;
			this.o0_O_O._OO.().VisualStyle = C1.Win.C1FlexGrid.VisualStyle.System;
			this.o_.o0O0_o.().Image = (Image)componentResourceManager.GetObject("btnUpload.Image");
			this.o_.o0O0_o.().ImageAlign = ContentAlignment.MiddleLeft;
			this.o_.o0O0_o.().Location = new Point(12, 327);
			this.o_.o0O0_o.().Name = "btnUpload";
			this.o_.o0O0_o.().Size = new Size(75, 23);
			this.o_.o0O0_o.().TabIndex = 1;
			this.o_.o0O0_o.().Text = "上传";
			this.o_.o0O0_o.().UseVisualStyleBackColor = true;
			this.o__ooooo.0.().Image = (Image)componentResourceManager.GetObject("btnDownload.Image");
			this.o__ooooo.0.().ImageAlign = ContentAlignment.MiddleLeft;
			this.o__ooooo.0.().Location = new Point(93, 327);
			this.o__ooooo.0.().Name = "btnDownload";
			this.o__ooooo.0.().Size = new Size(75, 23);
			this.o__ooooo.0.().TabIndex = 2;
			this.o__ooooo.0.().Text = "下载";
			this.o__ooooo.0.().UseVisualStyleBackColor = true;
			this.O_0oO0__O._0Oo.().Location = new Point(336, 327);
			this.O_0oO0__O._0Oo.().Name = "btnRename";
			this.O_0oO0__O._0Oo.().Size = new Size(75, 23);
			this.O_0oO0__O._0Oo.().TabIndex = 3;
			this.O_0oO0__O._0Oo.().Text = "重命名";
			this.O_0oO0__O._0Oo.().UseVisualStyleBackColor = true;
			this.oO.oo00.().Location = new Point(255, 327);
			this.oO.oo00.().Name = "btnDelete";
			this.oO.oo00.().Size = new Size(75, 23);
			this.oO.oo00.().TabIndex = 4;
			this.oO.oo00.().Text = "删除";
			this.oO.oo00.().UseVisualStyleBackColor = true;
			this.o0oOo.O.().Location = new Point(417, 327);
			this.o0oOo.O.().Name = "btnMakeDir";
			this.o0oOo.O.().Size = new Size(75, 23);
			this.o0oOo.O.().TabIndex = 6;
			this.o0oOo.O.().Text = "新建目录";
			this.o0oOo.O.().UseVisualStyleBackColor = true;
			this.o0_O_O._OO.().BackColor = SystemColors.Window;
			this.o0_O_O._OO.().ForeColor = Color.Blue;
			this.o0_O_O._OO.().Location = new Point(13, 356);
			this.o0_O_O._OO.().Multiline = true;
			this.o0_O_O._OO.().Name = "TextBox1";
			this.o0_O_O._OO.().ReadOnly = true;
			this.o0_O_O._OO.().ScrollBars = ScrollBars.Vertical;
			this.o0_O_O._OO.().Size = new Size(661, 84);
			this.o0_O_O._OO.().TabIndex = 7;
			this.oo_.00_.().Image = (Image)componentResourceManager.GetObject("btnRefresh.Image");
			this.oo_.00_.().ImageAlign = ContentAlignment.MiddleLeft;
			this.oo_.00_.().Location = new Point(599, 327);
			this.oo_.00_.().Name = "btnRefresh";
			this.oo_.00_.().Size = new Size(75, 23);
			this.oo_.00_.().TabIndex = 10;
			this.oo_.00_.().Text = "刷新";
			this.oo_.00_.().UseVisualStyleBackColor = true;
			this.Ooo_0Oo0O___.o.().AllowDragging = AllowDraggingEnum.None;
			this.Ooo_0Oo0O___.o.().AllowEditing = false;
			this.Ooo_0Oo0O___.o.().AllowResizing = AllowResizingEnum.None;
			this.Ooo_0Oo0O___.o.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.Ooo_0Oo0O___.o.().ColumnInfo = componentResourceManager.GetString("C1FlexGrid2.ColumnInfo");
			this.Ooo_0Oo0O___.o.().ExtendLastCol = true;
			this.Ooo_0Oo0O___.o.().HighLight = HighLightEnum.WithFocus;
			this.Ooo_0Oo0O___.o.().Location = new Point(13, 446);
			this.Ooo_0Oo0O___.o.().Name = "C1FlexGrid2";
			this.Ooo_0Oo0O___.o.().Rows.Count = 1;
			this.Ooo_0Oo0O___.o.().Rows.DefaultSize = 19;
			this.Ooo_0Oo0O___.o.().SelectionMode = SelectionModeEnum.Cell;
			this.Ooo_0Oo0O___.o.().Size = new Size(662, 105);
			this.Ooo_0Oo0O___.o.().StyleInfo = componentResourceManager.GetString("C1FlexGrid2.StyleInfo");
			this.Ooo_0Oo0O___.o.().TabIndex = 11;
			this.Ooo_0Oo0O___.o.().VisualStyle = C1.Win.C1FlexGrid.VisualStyle.System;
			this.oO_ooo.O.().Enabled = true;
			this.oO_ooo.O.().Interval = 300;
			this.oO_ooo.O.().Location = new Point(77, 559);
			this.oO_ooo.O.().Name = "txtLocFolder";
			this.oO_ooo.O.().ReadOnly = true;
			this.oO_ooo.O.().Size = new Size(555, 21);
			this.oO_ooo.O.().TabIndex = 13;
			this.Ooo_0Oo0O___.o.().AutoSize = true;
			this.Ooo_0Oo0O___.o.().Location = new Point(12, 562);
			this.Ooo_0Oo0O___.o.().Name = "Label1";
			this.Ooo_0Oo0O___.o.().Size = new Size(59, 12);
			this.Ooo_0Oo0O___.o.().TabIndex = 15;
			this.Ooo_0Oo0O___.o.().Text = "本地路径:";
			this.OO_0o_.ooOO_O.().Location = new Point(638, 557);
			this.OO_0o_.ooOO_O.().Name = "btnOpenLocFolder";
			this.OO_0o_.ooOO_O.().Size = new Size(37, 23);
			this.OO_0o_.ooOO_O.().TabIndex = 16;
			this.OO_0o_.ooOO_O.().UseVisualStyleBackColor = true;
			this.Oo0o.o__0.().ImageAlign = ContentAlignment.MiddleLeft;
			this.Oo0o.o__0.().Location = new Point(174, 327);
			this.Oo0o.o__0.().Name = "btnOpen";
			this.Oo0o.o__0.().Size = new Size(75, 23);
			this.Oo0o.o__0.().TabIndex = 17;
			this.Oo0o.o__0.().Text = "打开";
			this.Oo0o.o__0.().UseVisualStyleBackColor = true;
			this.o0_O_O._OO.().AutoSize = true;
			this.o0_O_O._OO.().Location = new Point(11, 15);
			this.o0_O_O._OO.().Name = "Label2";
			this.o0_O_O._OO.().Size = new Size(53, 12);
			this.o0_O_O._OO.().TabIndex = 18;
			this.o0_O_O._OO.().Text = "FTP路径:";
			this.Ooo_0Oo0O___.o.().Location = new Point(70, 12);
			this.Ooo_0Oo0O___.o.().Name = "cmbFTPPath";
			this.Ooo_0Oo0O___.o.().Size = new Size(604, 20);
			this.Ooo_0Oo0O___.o.().TabIndex = 19;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(687, 590);
			base.Controls.Add(this.Ooo_0Oo0O___.o.());
			base.Controls.Add(this.o0_O_O._OO.());
			base.Controls.Add(this.Oo0o.o__0.());
			base.Controls.Add(this.OO_0o_.ooOO_O.());
			base.Controls.Add(this.Ooo_0Oo0O___.o.());
			base.Controls.Add(this.oO_ooo.O.());
			base.Controls.Add(this.Ooo_0Oo0O___.o.());
			base.Controls.Add(this.oo_.00_.());
			base.Controls.Add(this.o0_O_O._OO.());
			base.Controls.Add(this.o_.o0O0_o.());
			base.Controls.Add(this.o0oOo.O.());
			base.Controls.Add(this.o__ooooo.0.());
			base.Controls.Add(this.o0_O_O._OO.());
			base.Controls.Add(this.O_0oO0__O._0Oo.());
			base.Controls.Add(this.oO.oo00.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.O.....";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "远程文件管理器";
			((ISupportInitialize)this.o0_O_O._OO.()).EndInit();
			((ISupportInitialize)this.Ooo_0Oo0O___.o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600481C RID: 18460 RVA: 0x001E5714 File Offset: 0x001E3914
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.Oo0o0.o0_.;
		}

		// Token: 0x0600481D RID: 18461 RVA: 0x001E571C File Offset: 0x001E391C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			SortColEventHandler value = new SortColEventHandler(this.o_.0O___.);
			EventHandler value2 = new EventHandler(this.O_.0_.);
			KeyEventHandler value3 = new KeyEventHandler(this.o_.oooo.);
			OwnerDrawCellEventHandler value4 = new OwnerDrawCellEventHandler(this.ooO.O0o_o0_.);
			C1FlexGrid oo0o0.o0_. = this.Oo0o0.o0_.;
			if (oo0o0.o0_. != null)
			{
				oo0o0.o0_..AfterSort -= value;
				oo0o0.o0_..DoubleClick -= value2;
				oo0o0.o0_..KeyDown -= value3;
				oo0o0.o0_..OwnerDrawCell -= value4;
			}
			this.Oo0o0.o0_. = A_0;
			oo0o0.o0_. = this.Oo0o0.o0_.;
			if (oo0o0.o0_. != null)
			{
				oo0o0.o0_..AfterSort += value;
				oo0o0.o0_..DoubleClick += value2;
				oo0o0.o0_..KeyDown += value3;
				oo0o0.o0_..OwnerDrawCell += value4;
			}
		}

		// Token: 0x0600481E RID: 18462 RVA: 0x001E57BC File Offset: 0x001E39BC
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0o0.o0_.;
		}

		// Token: 0x0600481F RID: 18463 RVA: 0x001E57C4 File Offset: 0x001E39C4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.__00.);
			C1Button oo0o0.o0_. = this.Oo0o0.o0_.;
			if (oo0o0.o0_. != null)
			{
				oo0o0.o0_..Click -= value;
			}
			this.Oo0o0.o0_. = A_0;
			oo0o0.o0_. = this.Oo0o0.o0_.;
			if (oo0o0.o0_. != null)
			{
				oo0o0.o0_..Click += value;
			}
		}

		// Token: 0x06004820 RID: 18464 RVA: 0x001E5807 File Offset: 0x001E3A07
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OooOoO.0O.;
		}

		// Token: 0x06004821 RID: 18465 RVA: 0x001E5810 File Offset: 0x001E3A10
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOO00oO.O0Oo.);
			C1Button oooOoO.0O. = this.OooOoO.0O.;
			if (oooOoO.0O. != null)
			{
				oooOoO.0O..Click -= value;
			}
			this.OooOoO.0O. = A_0;
			oooOoO.0O. = this.OooOoO.0O.;
			if (oooOoO.0O. != null)
			{
				oooOoO.0O..Click += value;
			}
		}

		// Token: 0x06004822 RID: 18466 RVA: 0x001E5853 File Offset: 0x001E3A53
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0o0._O_o.;
		}

		// Token: 0x06004823 RID: 18467 RVA: 0x001E585C File Offset: 0x001E3A5C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_.00oO_O0oo.);
			C1Button c1Button = this.o0o0._O_o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0o0._O_o. = A_0;
			c1Button = this.o0o0._O_o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004824 RID: 18468 RVA: 0x001E589F File Offset: 0x001E3A9F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.0_OoO0o0o.;
		}

		// Token: 0x06004825 RID: 18469 RVA: 0x001E58A8 File Offset: 0x001E3AA8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO.o0o0Oo__00o.);
			C1Button oo.0_OoO0o0o. = this.OO.0_OoO0o0o.;
			if (oo.0_OoO0o0o. != null)
			{
				oo.0_OoO0o0o..Click -= value;
			}
			this.OO.0_OoO0o0o. = A_0;
			oo.0_OoO0o0o. = this.OO.0_OoO0o0o.;
			if (oo.0_OoO0o0o. != null)
			{
				oo.0_OoO0o0o..Click += value;
			}
		}

		// Token: 0x06004826 RID: 18470 RVA: 0x001E58EB File Offset: 0x001E3AEB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OoO.0ooOoO.;
		}

		// Token: 0x06004827 RID: 18471 RVA: 0x001E58F4 File Offset: 0x001E3AF4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0OO0Oo.00O.);
			C1Button ooO.0ooOoO. = this.OoO.0ooOoO.;
			if (ooO.0ooOoO. != null)
			{
				ooO.0ooOoO..Click -= value;
			}
			this.OoO.0ooOoO. = A_0;
			ooO.0ooOoO. = this.OoO.0ooOoO.;
			if (ooO.0ooOoO. != null)
			{
				ooO.0ooOoO..Click += value;
			}
		}

		// Token: 0x06004828 RID: 18472 RVA: 0x001E5937 File Offset: 0x001E3B37
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OOo_o.o.;
		}

		// Token: 0x06004829 RID: 18473 RVA: 0x001E593F File Offset: 0x001E3B3F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OOo_o.o. = A_0;
		}

		// Token: 0x0600482A RID: 18474 RVA: 0x001E5948 File Offset: 0x001E3B48
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.O_oOoO__o.;
		}

		// Token: 0x0600482B RID: 18475 RVA: 0x001E5950 File Offset: 0x001E3B50
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOO_oo.0O.);
			C1Button o.O_oOoO__o. = this.O.O_oOoO__o.;
			if (o.O_oOoO__o. != null)
			{
				o.O_oOoO__o..Click -= value;
			}
			this.O.O_oOoO__o. = A_0;
			o.O_oOoO__o. = this.O.O_oOoO__o.;
			if (o.O_oOoO__o. != null)
			{
				o.O_oOoO__o..Click += value;
			}
		}

		// Token: 0x0600482C RID: 18476 RVA: 0x001E5993 File Offset: 0x001E3B93
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.OOoO__o0.OOo_.;
		}

		// Token: 0x0600482D RID: 18477 RVA: 0x001E599C File Offset: 0x001E3B9C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			KeyEventHandler value = new KeyEventHandler(this.ooO.O0o_o0_.);
			OwnerDrawCellEventHandler value2 = new OwnerDrawCellEventHandler(this.o_.0O___.);
			C1FlexGrid oooO__o0.OOo_. = this.OOoO__o0.OOo_.;
			if (oooO__o0.OOo_. != null)
			{
				oooO__o0.OOo_..KeyDown -= value;
				oooO__o0.OOo_..OwnerDrawCell -= value2;
			}
			this.OOoO__o0.OOo_. = A_0;
			oooO__o0.OOo_. = this.OOoO__o0.OOo_.;
			if (oooO__o0.OOo_. != null)
			{
				oooO__o0.OOo_..KeyDown += value;
				oooO__o0.OOo_..OwnerDrawCell += value2;
			}
		}

		// Token: 0x0600482E RID: 18478 RVA: 0x001E59FA File Offset: 0x001E3BFA
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.OOo_o.o.;
		}

		// Token: 0x0600482F RID: 18479 RVA: 0x001E5A04 File Offset: 0x001E3C04
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Timer A_0)
		{
			EventHandler value = new EventHandler(this.oO.OOo.);
			Timer ooo_o.o. = this.OOo_o.o.;
			if (ooo_o.o. != null)
			{
				ooo_o.o..Tick -= value;
			}
			this.OOo_o.o. = A_0;
			ooo_o.o. = this.OOo_o.o.;
			if (ooo_o.o. != null)
			{
				ooo_o.o..Tick += value;
			}
		}

		// Token: 0x06004830 RID: 18480 RVA: 0x001E5A47 File Offset: 0x001E3C47
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0OOO.o.;
		}

		// Token: 0x06004831 RID: 18481 RVA: 0x001E5A4F File Offset: 0x001E3C4F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O0OOO.o. = A_0;
		}

		// Token: 0x06004832 RID: 18482 RVA: 0x001E5A58 File Offset: 0x001E3C58
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOo_o.o.;
		}

		// Token: 0x06004833 RID: 18483 RVA: 0x001E5A60 File Offset: 0x001E3C60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOo_o.o. = A_0;
		}

		// Token: 0x06004834 RID: 18484 RVA: 0x001E5A69 File Offset: 0x001E3C69
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.oO.;
		}

		// Token: 0x06004835 RID: 18485 RVA: 0x001E5A74 File Offset: 0x001E3C74
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO0_0.OoO_oo0.);
			C1Button oo.oO. = this.OO.oO.;
			if (oo.oO. != null)
			{
				oo.oO..Click -= value;
			}
			this.OO.oO. = A_0;
			oo.oO. = this.OO.oO.;
			if (oo.oO. != null)
			{
				oo.oO..Click += value;
			}
		}

		// Token: 0x06004836 RID: 18486 RVA: 0x001E5AB7 File Offset: 0x001E3CB7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOO.O.;
		}

		// Token: 0x06004837 RID: 18487 RVA: 0x001E5AC0 File Offset: 0x001E3CC0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOO_.O_oO0OO.);
			C1Button ooo.O. = this.OOO.O.;
			if (ooo.O. != null)
			{
				ooo.O..Click -= value;
			}
			this.OOO.O. = A_0;
			ooo.O. = this.OOO.O.;
			if (ooo.O. != null)
			{
				ooo.O..Click += value;
			}
		}

		// Token: 0x06004838 RID: 18488 RVA: 0x001E5B03 File Offset: 0x001E3D03
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0OOO.o.;
		}

		// Token: 0x06004839 RID: 18489 RVA: 0x001E5B0B File Offset: 0x001E3D0B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0OOO.o. = A_0;
		}

		// Token: 0x0600483A RID: 18490 RVA: 0x001E5B14 File Offset: 0x001E3D14
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.Oo0o0.o0_.;
		}

		// Token: 0x0600483B RID: 18491 RVA: 0x001E5B1C File Offset: 0x001E3D1C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.ooO.O0o_o0_.);
			KeyEventHandler value2 = new KeyEventHandler(this.o_.0O___.);
			KeyPressEventHandler value3 = new KeyPressEventHandler(this.o_.0O___.);
			EventHandler value4 = new EventHandler(this.o_.0O___.);
			C1ComboBox oo0o0.o0_. = this.Oo0o0.o0_.;
			if (oo0o0.o0_. != null)
			{
				oo0o0.o0_..Enter -= value;
				oo0o0.o0_..KeyDown -= value2;
				oo0o0.o0_..KeyPress -= value3;
				oo0o0.o0_..SelectedIndexChanged -= value4;
			}
			this.Oo0o0.o0_. = A_0;
			oo0o0.o0_. = this.Oo0o0.o0_.;
			if (oo0o0.o0_. != null)
			{
				oo0o0.o0_..Enter += value;
				oo0o0.o0_..KeyDown += value2;
				oo0o0.o0_..KeyPress += value3;
				oo0o0.o0_..SelectedIndexChanged += value4;
			}
		}

		// Token: 0x0600483C RID: 18492 RVA: 0x001E5BBC File Offset: 0x001E3DBC
		[CompilerGenerated]
		private virtual FTPClient <<EMPTY_NAME>>()
		{
			return this.Oo0o0.o0_.;
		}

		// Token: 0x0600483D RID: 18493 RVA: 0x001E5BC4 File Offset: 0x001E3DC4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(FTPClient A_0)
		{
			FTPClient.oo00_0Oo0o0 a_ = new FTPClient.oo00_0Oo0o0(this.OOOOo0_o0ooo.0.);
			FTPClient.OO_ a_2 = new FTPClient.OO_(this.ooo_oOO.o_O.);
			FTPClient.Oooo_000O a_3 = new FTPClient.Oooo_000O(this.ooo_oOO.o_O.);
			FTPClient oo0o0.o0_. = this.Oo0o0.o0_.;
			if (oo0o0.o0_. != null)
			{
				oo0o0.o0_..ServerConnected -= a_;
				oo0o0.o0_..ShowError -= a_2;
				oo0o0.o0_..ShowMessage -= a_3;
			}
			this.Oo0o0.o0_. = A_0;
			oo0o0.o0_. = this.Oo0o0.o0_.;
			if (oo0o0.o0_. != null)
			{
				oo0o0.o0_..ServerConnected += a_;
				oo0o0.o0_..ShowError += a_2;
				oo0o0.o0_..ShowMessage += a_3;
			}
		}

		// Token: 0x0600483E RID: 18494 RVA: 0x001E5C3D File Offset: 0x001E3E3D
		[CompilerGenerated]
		private virtual FTPClient <<EMPTY_NAME>>()
		{
			return this.OOoO__o0.OOo_.;
		}

		// Token: 0x0600483F RID: 18495 RVA: 0x001E5C48 File Offset: 0x001E3E48
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(FTPClient A_0)
		{
			FTPClient.o_O000O_0oo0 a_ = new FTPClient.o_O000O_0oo0(this.o__ooooo.0.);
			FTPClient.o00o_O a_2 = new FTPClient.o00o_O(this.o_OOO.o.);
			FTPClient.O0__00OO0_O a_3 = new FTPClient.O0__00OO0_O(this.o__ooooo.0.);
			FTPClient.O_00O_OOo00 a_4 = new FTPClient.O_00O_OOo00(this.o__ooooo.0.);
			FTPClient.OO_ a_5 = new FTPClient.OO_(this.ooo_oOO.o_O.);
			FTPClient.Oooo_000O a_6 = new FTPClient.Oooo_000O(this.ooo_oOO.o_O.);
			FTPClient.oo00Oo_ a_7 = new FTPClient.oo00Oo_(this.o__ooooo.0.);
			FTPClient.Oo_O0_0 a_8 = new FTPClient.Oo_O0_0(this.o__ooooo.0.);
			FTPClient oooO__o0.OOo_. = this.OOoO__o0.OOo_.;
			if (oooO__o0.OOo_. != null)
			{
				oooO__o0.OOo_..DownloadError -= a_;
				oooO__o0.OOo_..DownloadCompleted -= a_2;
				oooO__o0.OOo_..DownloadProgressChanged -= a_3;
				oooO__o0.OOo_..UploadProgressChanged -= a_4;
				oooO__o0.OOo_..ShowError -= a_5;
				oooO__o0.OOo_..ShowMessage -= a_6;
				oooO__o0.OOo_..UploadError -= a_7;
				oooO__o0.OOo_..UploadCompleted -= a_8;
			}
			this.OOoO__o0.OOo_. = A_0;
			oooO__o0.OOo_. = this.OOoO__o0.OOo_.;
			if (oooO__o0.OOo_. != null)
			{
				oooO__o0.OOo_..DownloadError += a_;
				oooO__o0.OOo_..DownloadCompleted += a_2;
				oooO__o0.OOo_..DownloadProgressChanged += a_3;
				oooO__o0.OOo_..UploadProgressChanged += a_4;
				oooO__o0.OOo_..ShowError += a_5;
				oooO__o0.OOo_..ShowMessage += a_6;
				oooO__o0.OOo_..UploadError += a_7;
				oooO__o0.OOo_..UploadCompleted += a_8;
			}
		}

		// Token: 0x06004840 RID: 18496 RVA: 0x001E5D68 File Offset: 0x001E3F68
		public k0(FTPClient A_0, string A_1)
		{
			base.Activated += this.oO_O._o.;
			base.FormClosed += this.OOOOo0_o0ooo.0.;
			base.FormClosing += this.OOOOo0_o0ooo.0.;
			this.o_o.0oO__O_O0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o0_O_O._OO.().BackColor = Color.White;
			this.o0_O_O._OO.().ForeColor = SystemColors.WindowText;
			this.o0_O_O._OO.().Styles.SelectedColumnHeader.Clear();
			this.OO0.o_.(A_0);
			this.OOo_o.o. = A_1;
			this.o0_O_O._OO.().Styles.Focus.MergeWith(this.o0_O_O._OO.().Styles.Highlight);
			this.o0_O_O._OO.().DrawMode = DrawModeEnum.OwnerDraw;
			this.Ooo_0Oo0O___.o.().DrawMode = DrawModeEnum.OwnerDraw;
			this.o0_O_O._OO.().Cols[1].Format = "yyyy-MM-dd HH:mm";
			this.o_.o0O0_o.().Enabled = A_0.UploadEnabled;
			this.o__ooooo.0.().Enabled = A_0.DownloadEnabled;
			this.O_0oO0__O._0Oo.().Enabled = A_0.RenameEnabled;
			this.oO.oo00.().Enabled = A_0.DeleteEnabled;
			this.o0oOo.O.().Enabled = A_0.MakerDirEnabled;
			this.Oo0o.o__0.().Enabled = A_0.OpenFileEnabled;
			this.O0._O0_Oo_ooo.(new FTPClient());
			this.Ooo_0Oo0O___.o.().Host = this.o0_O_O._OO.().Host;
			this.Ooo_0Oo0O___.o.().Account = this.o0_O_O._OO.().Account;
			this.Ooo_0Oo0O___.o.().Password = this.o0_O_O._OO.().Password;
			this.Ooo_0Oo0O___.o.().Port = this.o0_O_O._OO.().Port;
			this.Ooo_0Oo0O___.o.().UTF8 = this.o0_O_O._OO.().UTF8;
			this.Ooo_0Oo0O___.o.().FTPName = this.o0_O_O._OO.().FTPName;
			this.Ooo_0Oo0O___.o.().oo_OO_.o00__. = false;
			this.Ooo_0Oo0O___.o.().Styles.Add("error", this.Ooo_0Oo0O___.o.().Styles.Normal).ForeColor = Color.Red;
			NetworkChange.NetworkAvailabilityChanged += this.oO_ooo.O.;
			NetworkChange.NetworkAddressChanged += this.O_oo0_0_.O_OO.;
			this.OO_0o_.ooOO_O.().Image = Foxtable.My.Resources.a.oo.0_o00___.();
			this.oO_ooo.O.().Value = OO_00oOO.ProjectPath + "RemoteFiles";
			if (!OO_00oOO.FileSys.DirectoryExists(this.oO_ooo.O.().Text))
			{
				OO_00oOO.FileSys.CreateDirectory(this.oO_ooo.O.().Text);
			}
		}

		// Token: 0x06004841 RID: 18497 RVA: 0x001E6010 File Offset: 0x001E4210
		private void <<EMPTY_NAME>>(string A_0)
		{
			if (this.o0_O_O._OO.().FindForm() != null && !this.o0_O_O._OO.().FindForm().IsDisposed)
			{
				if (Operators.CompareString(this.o0_O_O._OO.().Text, "", true) > 0)
				{
					this.o0_O_O._OO.().AppendText("\r\n");
					this.o0_O_O._OO.().AppendText(A_0.Trim());
					return;
				}
				this.o0_O_O._OO.().AppendText(A_0.Trim());
			}
		}

		// Token: 0x06004842 RID: 18498 RVA: 0x001E6088 File Offset: 0x001E4288
		private void <<EMPTY_NAME>>(string A_0)
		{
			int num = this.Ooo_0Oo0O___.o.().FindRow(A_0, 1, 0, false, true, false);
			if (num > 0)
			{
				string left = "";
				if (this.Ooo_0Oo0O___.o.().GetData(num, 5) != null)
				{
					left = this.Ooo_0Oo0O___.o.().GetData(num, 5).ToString();
				}
				A_0 = this.Ooo_0Oo0O___.o.().GetData(num, 4).ToString();
				this.Ooo_0Oo0O___.o.().RemoveItem(num);
				if (Operators.CompareString(left, "1", true) == 0)
				{
					Process.Start(A_0);
				}
			}
		}

		// Token: 0x06004843 RID: 18499 RVA: 0x001E6108 File Offset: 0x001E4308
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Application.DoEvents();
			if (this.a == 0 && this.o0_O_O._OO.().Connect())
			{
				this.a = 1;
				if (Operators.CompareString(this.OOo_o.o., "", true) > 0)
				{
					this.o0_O_O._OO.().ChangeDir(this.OOo_o.o.);
					this.OOo_o.o. = "";
				}
				this.o_o.0oO__O_O0.(false);
				this.Ooo_0Oo0O___.o.().Value = this.o0_O_O._OO.().CurrentDir;
			}
		}

		// Token: 0x06004844 RID: 18500 RVA: 0x001E6184 File Offset: 0x001E4384
		private void <<EMPTY_NAME>>(bool A_0)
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
				if (!this.o0_O_O._OO.().OO.oo_O_OO..ContainsKey(this.o0_O_O._OO.().CurrentDir) || A_0)
				{
					goto IL_49;
				}
				IL_29:
				num2 = 3;
				List<string> a_ = this.o0_O_O._OO.().OO.oo_O_OO.[this.o0_O_O._OO.().CurrentDir];
				goto IL_5C;
				IL_49:
				num2 = 5;
				a_ = this.o0_O_O._OO.().GetDetailList("");
				IL_5C:
				num2 = 6;
				FTPBeforeListDetailsEventArgs ftpbeforeListDetailsEventArgs = new FTPBeforeListDetailsEventArgs(this.o0_O_O._OO.().CurrentDir, a_, this.o0_O_O._OO.().FTPName);
				IL_7C:
				num2 = 7;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeListDetails", new object[]
				{
					ftpbeforeListDetailsEventArgs
				}, true, "FTP", false);
				IL_A0:
				num2 = 8;
				string[] array = ftpbeforeListDetailsEventArgs.RemovedItems;
				IL_AB:
				num2 = 9;
				this.o0_O_O._OO.().Rows.Count = 1;
				IL_BF:
				num2 = 10;
				this.o0_O_O._OO.().BeginUpdate();
				IL_CD:
				num2 = 11;
				List<string[]>.Enumerator enumerator = ftpbeforeListDetailsEventArgs.Infos.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string[] array2 = enumerator.Current;
					IL_EC:
					num2 = 12;
					if (Operators.CompareString(array2[2], "D", true) == 0)
					{
						IL_100:
						num2 = 14;
						if (Array.BinarySearch<string>(array, array2[0]) < 0)
						{
							IL_111:
							num2 = 16;
							this.o0_O_O._OO.().AddItem(string.Concat(new string[]
							{
								array2[0],
								"\t",
								array2[1],
								"\t \t",
								Conversions.ToString(1)
							}));
							IL_152:
							num2 = 17;
							this.o0_O_O._OO.().SetCellImage(this.o0_O_O._OO.().Rows.Count - 1, 0, Foxtable.My.Resources.a.ooO_O_._.().ToBitmap());
						}
					}
					IL_17D:
					num2 = 18;
				}
				IL_18C:
				num2 = 19;
				((IDisposable)enumerator).Dispose();
				IL_19C:
				num2 = 20;
				List<string[]>.Enumerator enumerator2 = ftpbeforeListDetailsEventArgs.Infos.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string[] array3 = enumerator2.Current;
					IL_1BB:
					num2 = 21;
					if (Operators.CompareString(array3[2], "D", true) != 0)
					{
						IL_1D2:
						num2 = 23;
						if (Array.BinarySearch<string>(array, array3[0]) < 0)
						{
							IL_1E6:
							num2 = 25;
							this.o0_O_O._OO.().AddItem(string.Concat(new string[]
							{
								array3[0],
								"\t",
								array3[1],
								"\t",
								array3[2],
								"\t",
								Conversions.ToString(2)
							}));
							IL_236:
							num2 = 26;
							string text = array3[0];
							IL_23F:
							num2 = 27;
							Bitmap bitmap = O00O0_oo_.o_Oo00o.o_O.;
							IL_249:
							num2 = 28;
							if (text.LastIndexOf(".") > 0)
							{
								IL_25B:
								num2 = 29;
								text = text.Substring(text.LastIndexOf(".")).ToLower();
								IL_278:
								num2 = 30;
								if (O00O0_oo_.O__o00o0.Ooo..ContainsKey(text))
								{
									IL_289:
									num2 = 31;
									bitmap = O00O0_oo_.O__o00o0.Ooo.[text];
								}
								else
								{
									IL_29C:
									num2 = 33;
									bitmap = O0_0_O__.o0OOo__._o.(text);
									IL_2A8:
									num2 = 34;
									if (bitmap == null)
									{
										IL_2AF:
										num2 = 35;
										bitmap = O00O0_oo_.o_Oo00o.o_O.;
									}
									IL_2B9:
									num2 = 36;
									O00O0_oo_.O__o00o0.Ooo..Add(text, bitmap);
								}
							}
							IL_2CA:
							num2 = 37;
							this.o0_O_O._OO.().SetCellImage(this.o0_O_O._OO.().Rows.Count - 1, 0, bitmap);
						}
					}
					IL_2ED:
					num2 = 38;
				}
				IL_2FC:
				num2 = 39;
				((IDisposable)enumerator2).Dispose();
				IL_30C:
				num2 = 40;
				if (Operators.CompareString(this.o0_O_O._OO.().CurrentDir, "/", true) == 0)
				{
					goto IL_39F;
				}
				IL_327:
				num2 = 41;
				this.o0_O_O._OO.().AddItem("..", 1);
				IL_33C:
				num2 = 42;
				this.o0_O_O._OO.().SetData(1, 3, 0);
				IL_353:
				num2 = 43;
				this.o0_O_O._OO.().SetCellImage(1, 0, Foxtable.My.Resources.a.o_O_O.O.().ToBitmap());
				IL_36D:
				num2 = 44;
				if (this.o0_O_O._OO.().Rows.Count <= 2)
				{
					goto IL_3CF;
				}
				IL_383:
				num2 = 45;
				this.o0_O_O._OO.().Rows[2].Selected = true;
				goto IL_3CF;
				IL_39F:
				num2 = 47;
				if (this.o0_O_O._OO.().Rows.Count <= 1)
				{
					goto IL_3CF;
				}
				IL_3B5:
				num2 = 48;
				this.o0_O_O._OO.().Rows[1].Selected = true;
				IL_3CF:
				num2 = 49;
				this.o0_O_O._OO.().EndUpdate();
				IL_3DD:
				goto IL_4F7;
				IL_3E2:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_4B8:
				goto IL_4EC;
				IL_4BA:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_4CA:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_4BA;
			}
			IL_4EC:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_4F7:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004845 RID: 18501 RVA: 0x001E66AC File Offset: 0x001E48AC
		private void <<EMPTY_NAME>>(object A_0, SortColEventArgs A_1)
		{
			if (this.o0_O_O._OO.().Row > 0)
			{
				this.o0_O_O._OO.().Sort(SortFlags.Ascending, 3);
				this.o0_O_O._OO.().ShowCell(this.o0_O_O._OO.().Row, this.o0_O_O._OO.().Col);
			}
		}

		// Token: 0x06004846 RID: 18502 RVA: 0x001E66EC File Offset: 0x001E48EC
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
				if (!this.o0_O_O._OO.().Connect())
				{
					goto IL_43C;
				}
				IL_19:
				num2 = 4;
				if (this.o0_O_O._OO.().Row <= 0)
				{
					goto IL_43C;
				}
				IL_2C:
				num2 = 5;
				if (Operators.CompareString(this.o0_O_O._OO.()[this.o0_O_O._OO.().Row, 3].ToString(), "1", true) != 0)
				{
					goto IL_E3;
				}
				IL_5A:
				num2 = 6;
				string text = this.o0_O_O._OO.()[this.o0_O_O._OO.().Row, 0].ToString();
				IL_79:
				num2 = 7;
				if (!this.oo00o0oO00_._O.(this.o0_O_O._OO.().CurrentDir.TrimEnd(new char[]
				{
					'/'
				}) + "/" + text))
				{
					goto IL_43C;
				}
				IL_AC:
				num2 = 9;
				this.o0_O_O._OO.().ChangeDir(text);
				IL_BB:
				num2 = 10;
				this.o_o.0oO__O_O0.(false);
				IL_C5:
				num2 = 11;
				this.Ooo_0Oo0O___.o.().Value = this.o0_O_O._OO.().CurrentDir;
				goto IL_43C;
				IL_E3:
				num2 = 13;
				if (Operators.CompareString(this.o0_O_O._OO.()[this.o0_O_O._OO.().Row, 3].ToString(), "0", true) != 0)
				{
					goto IL_21D;
				}
				IL_112:
				num2 = 14;
				string text2 = this.o0_O_O._OO.().CurrentDir;
				IL_122:
				num2 = 15;
				string[] array = text2.Split(new char[]
				{
					'/'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_13A:
				num2 = 16;
				if (array.Length <= 0)
				{
					goto IL_1F5;
				}
				IL_147:
				num2 = 17;
				text2 = text2.Substring(0, text2.LastIndexOf("/") + 1);
				IL_162:
				num2 = 18;
				if (Operators.CompareString(this.o0_O_O._OO.().RootDir, "", true) <= 0)
				{
					goto IL_1C9;
				}
				IL_17E:
				num2 = 19;
				if (text2.Length >= this.o0_O_O._OO.().RootDir.Length || !this.o0_O_O._OO.().RootDir.StartsWith(text2))
				{
					goto IL_1C9;
				}
				IL_1AE:
				num2 = 20;
				MessageBox.Show("您无权访问上级目录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_43C;
				IL_1C9:
				num2 = 22;
				if (!this.oo00o0oO00_._O.(text2))
				{
					goto IL_43C;
				}
				IL_1D9:
				num2 = 24;
				this.o0_O_O._OO.().ChangeDir(text2);
				IL_1E9:
				num2 = 25;
				this.o_o.0oO__O_O0.(false);
				goto IL_1FF;
				IL_1F5:
				num2 = 27;
				this.o_o.0oO__O_O0.(false);
				IL_1FF:
				num2 = 28;
				this.Ooo_0Oo0O___.o.().Value = this.o0_O_O._OO.().CurrentDir;
				goto IL_43C;
				IL_21D:
				num2 = 30;
				if (Operators.CompareString(this.o0_O_O._OO.()[this.o0_O_O._OO.().Row, 3].ToString(), "2", true) != 0)
				{
					goto IL_43C;
				}
				IL_24C:
				num2 = 31;
				if (!this.o__ooooo.0.().Enabled)
				{
					goto IL_43C;
				}
				IL_25F:
				num2 = 32;
				C1FlexGrid c1FlexGrid = this.o0_O_O._OO.();
				IL_26A:
				num2 = 33;
				string text3 = this.o0_O_O._OO.().CurrentDir.TrimEnd(new char[]
				{
					'/'
				}) + "/" + c1FlexGrid[c1FlexGrid.Row, 0].ToString();
				IL_2A8:
				num2 = 34;
				FTPDownloadEventArgs ftpdownloadEventArgs = new FTPDownloadEventArgs(text3, Conversions.ToDate(c1FlexGrid[c1FlexGrid.Row, 1].ToString()), this.o0_O_O._OO.().FTPName);
				IL_2D8:
				num2 = 35;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeDownload", new object[]
				{
					ftpdownloadEventArgs
				}, true, "FTP", false);
				IL_2FD:
				num2 = 36;
				if (ftpdownloadEventArgs.Cancel)
				{
					goto IL_43C;
				}
				IL_30C:
				num2 = 38;
				if (this.Ooo_0Oo0O___.o.().FindRow(text3, 1, 0, false, true, false) <= 0)
				{
					goto IL_33F;
				}
				IL_324:
				num2 = 39;
				MessageBox.Show("此文件已经在下载队列中！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_43C;
				IL_33F:
				num2 = 41;
				string text4 = this.oO_ooo.O.().Text.Trim(new char[]
				{
					'\\'
				}) + "\\" + text3.Replace("/", "\\").Trim(new char[]
				{
					'\\'
				});
				IL_38A:
				num2 = 42;
				string parentPath = OO_00oOO.FileSys.GetParentPath(text4);
				IL_39B:
				num2 = 43;
				if (OO_00oOO.FileSys.FileExists(parentPath))
				{
					goto IL_3BB;
				}
				IL_3AC:
				num2 = 44;
				OO_00oOO.FileSys.CreateDirectory(parentPath);
				IL_3BB:
				num2 = 45;
				if (this.Ooo_0Oo0O___.o.().FindRow(text4, 1, 4, false, true, false) >= 0)
				{
					goto IL_423;
				}
				IL_3D3:
				num2 = 46;
				this.Ooo_0Oo0O___.o.().AddItem(text3 + "\t" + c1FlexGrid[c1FlexGrid.Row, 2].ToString() + "\t等待中\t" + "\t" + text4 + "\t0").UserData = "down";
				goto IL_439;
				IL_423:
				num2 = 48;
				MessageBox.Show("此文件已经在下载队列中！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_439:
				c1FlexGrid = null;
				IL_43C:
				goto IL_556;
				IL_441:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_517:
				goto IL_54B;
				IL_519:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_529:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_519;
			}
			IL_54B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_556:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004847 RID: 18503 RVA: 0x001E6C74 File Offset: 0x001E4E74
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OOOOo0_o0ooo.0.(false);
		}

		// Token: 0x06004848 RID: 18504 RVA: 0x001E6C80 File Offset: 0x001E4E80
		private void <<EMPTY_NAME>>(bool A_0)
		{
			if (this.o0_O_O._OO.().Connect())
			{
				string text = this.oO_ooo.O.().Text;
				C1FlexGrid c1FlexGrid = this.o0_O_O._OO.();
				int num = c1FlexGrid.Rows.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					if (c1FlexGrid.Rows[i].Selected && Operators.CompareString(c1FlexGrid.GetData(i, 3).ToString(), "2", true) == 0)
					{
						string text2 = this.o0_O_O._OO.().CurrentDir.TrimEnd(new char[]
						{
							'/'
						}) + "/" + c1FlexGrid.GetData(i, 0).ToString();
						FTPDownloadEventArgs ftpdownloadEventArgs = new FTPDownloadEventArgs(text2, Conversions.ToDate(c1FlexGrid.GetData(i, 1).ToString()), this.o0_O_O._OO.().FTPName);
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeDownload", new object[]
						{
							ftpdownloadEventArgs
						}, true, "FTP", false);
						if (ftpdownloadEventArgs.CancelAll)
						{
							break;
						}
						if (!ftpdownloadEventArgs.Cancel)
						{
							string text3 = c1FlexGrid.GetData(i, 0).ToString();
							if (this.Ooo_0Oo0O___.o.().FindRow(text2, 1, 0, false, true, false) > 0)
							{
								MessageBox.Show("文件[" + text3 + "]已经在下载队列中！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
							else
							{
								text3 = text.Trim(new char[]
								{
									'\\'
								}) + "\\" + text2.Replace("/", "\\").Trim(new char[]
								{
									'\\'
								});
								string parentPath = OO_00oOO.FileSys.GetParentPath(text3);
								if (!OO_00oOO.FileSys.FileExists(parentPath))
								{
									OO_00oOO.FileSys.CreateDirectory(parentPath);
								}
								if (this.Ooo_0Oo0O___.o.().FindRow(text3, 1, 4, false, true, false) < 0)
								{
									this.Ooo_0Oo0O___.o.().AddItem(string.Concat(new string[]
									{
										text2 + "\t" + c1FlexGrid[i, 2].ToString() + "\t等待中\t",
										"\t",
										text3,
										"\t",
										Interaction.IIf(A_0, 1, 0).ToString()
									})).UserData = "down";
								}
								else
								{
									MessageBox.Show("文件[" + OO_00oOO.FileSys.GetName(text3) + "]已经在下载队列中！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06004849 RID: 18505 RVA: 0x001E6EF8 File Offset: 0x001E50F8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0_O_O._OO.().Connect())
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Multiselect = true;
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					foreach (string text in openFileDialog.FileNames)
					{
						FTPUploadEventArgs ftpuploadEventArgs = new FTPUploadEventArgs(text, this.o0_O_O._OO.().CurrentDir, this.o0_O_O._OO.().FTPName);
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeUpload", new object[]
						{
							ftpuploadEventArgs
						}, true, "FTP", false);
						if (ftpuploadEventArgs.CancelAll)
						{
							break;
						}
						if (!ftpuploadEventArgs.Cancel)
						{
							string text2 = "/" + this.o0_O_O._OO.().CurrentDir.Trim(new char[]
							{
								'/'
							}) + "/" + OO_00oOO.FileSys.GetName(text);
							FileInfo fileInfo = new FileInfo(text);
							if (text2.StartsWith("//"))
							{
								text2 = text2.Substring(1);
							}
							if (this.Ooo_0Oo0O___.o.().FindRow(text, 1, 0, false, true, false) < 0 && this.Ooo_0Oo0O___.o.().FindRow(text2, 1, 4, false, true, false) < 0)
							{
								this.Ooo_0Oo0O___.o.().AddItem(text + "\t" + Conversions.ToString(fileInfo.Length) + "\t等待中\t" + "\t" + text2).UserData = "up";
							}
							else
							{
								MessageBox.Show("此文件已经在上传队列中！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600484A RID: 18506 RVA: 0x001E7078 File Offset: 0x001E5278
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0_O_O._OO.().Connect())
			{
				C1FlexGrid c1FlexGrid = this.o0_O_O._OO.();
				if (Operators.CompareString(c1FlexGrid.GetData(c1FlexGrid.Row, 3).ToString(), "0", true) != 0 && MessageBox.Show("确定要删除选定项目吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
				{
					int num = c1FlexGrid.Rows.Count - 1;
					int num2;
					for (int i = 1; i <= num; i++)
					{
						if (c1FlexGrid.Rows[i].Selected && (Operators.CompareString(c1FlexGrid.GetData(i, 3).ToString(), "1", true) == 0 || Operators.CompareString(c1FlexGrid.GetData(i, 3).ToString(), "2", true) == 0))
						{
							string str = c1FlexGrid.GetData(i, 0).ToString();
							bool a_ = Operators.CompareString(this.o0_O_O._OO.()[i, 3].ToString(), "1", true) == 0;
							FTPDeleteEventargs ftpdeleteEventargs = new FTPDeleteEventargs(this.o0_O_O._OO.().CurrentDir.TrimEnd(new char[]
							{
								'/'
							}) + "/" + str, a_, Conversions.ToDate(c1FlexGrid.GetData(i, 1).ToString()), this.o0_O_O._OO.().FTPName);
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeDelete", new object[]
							{
								ftpdeleteEventargs
							}, true, "FTP", false);
							if (ftpdeleteEventargs.CancelAll)
							{
								break;
							}
							if (!ftpdeleteEventargs.Cancel)
							{
								if (Operators.CompareString(c1FlexGrid.GetData(i, 3).ToString(), "1", true) == 0)
								{
									string dirName = c1FlexGrid.GetData(i, 0).ToString();
									this.o0_O_O._OO.().DeleteDir(dirName, true);
								}
								else if (Operators.CompareString(c1FlexGrid.GetData(i, 3).ToString(), "2", true) == 0)
								{
									string fileName = c1FlexGrid.GetData(i, 0).ToString();
									this.o0_O_O._OO.().DeleteFile(fileName);
								}
								O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterDelete", new object[]
								{
									ftpdeleteEventargs
								}, true, "FTP", false);
								num2++;
							}
						}
					}
					if (num2 > 0)
					{
						this.o_o.0oO__O_O0.(true);
					}
				}
			}
		}

		// Token: 0x0600484B RID: 18507 RVA: 0x001E72A0 File Offset: 0x001E54A0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0_O_O._OO.().Connect())
			{
				C1FlexGrid c1FlexGrid = this.o0_O_O._OO.();
				if (c1FlexGrid.Row > 0 && (Operators.CompareString(c1FlexGrid.GetData(c1FlexGrid.Row, 3).ToString(), "1", true) == 0 || Operators.CompareString(c1FlexGrid.GetData(c1FlexGrid.Row, 3).ToString(), "2", true) == 0))
				{
					string text = this.o0_O_O._OO.().CurrentDir.TrimEnd(new char[]
					{
						'/'
					}) + "/" + c1FlexGrid.GetData(c1FlexGrid.Row, 0).ToString();
					DateTime a_ = Conversions.ToDate(c1FlexGrid.GetData(c1FlexGrid.Row, 1).ToString());
					bool a_2 = Operators.CompareString(this.o0_O_O._OO.()[this.o0_O_O._OO.().Row, 3].ToString(), "1", true) == 0;
					FTPRenameEventArgs ftprenameEventArgs = new FTPRenameEventArgs(text, "", a_2, a_, this.o0_O_O._OO.().FTPName);
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeRename", new object[]
					{
						ftprenameEventArgs
					}, true, "FTP", false);
					if (!ftprenameEventArgs.Cancel)
					{
						O\u3000\u3000\u3000\u3002\u3000\u3002 o_u3000_u3000_u3000_u3002_u3000_u = new O\u3000\u3000\u3000\u3002\u3000\u3002("重命名", "输入新名称:", c1FlexGrid.GetData(c1FlexGrid.Row, 0).ToString());
						if (o_u3000_u3000_u3000_u3002_u3000_u.ShowDialog() == DialogResult.OK && Operators.CompareString(text, o_u3000_u3000_u3000_u3002_u3000_u.Value, true) != 0 && Operators.CompareString(o_u3000_u3000_u3000_u3002_u3000_u.Value, "", true) > 0)
						{
							string text2 = o_u3000_u3000_u3000_u3002_u3000_u.Value;
							if (this.o0_O_O._OO.().Rename(text, text2))
							{
								string currentDir = this.o0_O_O._OO.().CurrentDir;
								if (this.o0_O_O._OO.().OO.oo_O_OO..ContainsKey(currentDir))
								{
									this.o_o.0oO__O_O0.(true);
								}
								int @fixed = c1FlexGrid.Rows.Fixed;
								int num = c1FlexGrid.Rows.Count - 1;
								for (int i = @fixed; i <= num; i++)
								{
									if (Operators.CompareString(c1FlexGrid.GetData(i, 0).ToString(), text2, true) == 0)
									{
										c1FlexGrid.Row = i;
										break;
									}
								}
							}
							ftprenameEventArgs = new FTPRenameEventArgs(text, text2, a_2, a_, this.o0_O_O._OO.().FTPName);
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterRename", new object[]
							{
								ftprenameEventArgs
							}, true, "FTP", false);
						}
					}
				}
			}
		}

		// Token: 0x0600484C RID: 18508 RVA: 0x001E74F7 File Offset: 0x001E56F7
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x0600484D RID: 18509 RVA: 0x001E7500 File Offset: 0x001E5700
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0_O_O._OO.().Connect())
			{
				this.o0_O_O._OO.();
				O\u3000\u3000\u3000\u3002\u3000\u3002 o_u3000_u3000_u3000_u3002_u3000_u = new O\u3000\u3000\u3000\u3002\u3000\u3002("新建目录", "输入目录名称:", "");
				if (o_u3000_u3000_u3000_u3002_u3000_u.ShowDialog() == DialogResult.OK && Operators.CompareString(o_u3000_u3000_u3000_u3002_u3000_u.Value, "", true) > 0)
				{
					string a_ = this.o0_O_O._OO.().CurrentDir.TrimEnd(new char[]
					{
						'/'
					}) + "/" + o_u3000_u3000_u3000_u3002_u3000_u.Value;
					FTPFolderEventArgs ftpfolderEventArgs = new FTPFolderEventArgs(a_, this.o0_O_O._OO.().FTPName);
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeCreateFolder", new object[]
					{
						ftpfolderEventArgs
					}, true, "FTP", false);
					if (!ftpfolderEventArgs.Cancel)
					{
						if (this.o0_O_O._OO.().MakeDir(o_u3000_u3000_u3000_u3002_u3000_u.Value))
						{
							this.o_o.0oO__O_O0.(true);
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterCreateFolder", new object[]
							{
								ftpfolderEventArgs
							}, true, "FTP", false);
						}
					}
				}
			}
		}

		// Token: 0x0600484E RID: 18510 RVA: 0x001E7600 File Offset: 0x001E5800
		private void <<EMPTY_NAME>>(string A_0, bool A_1)
		{
			int num = this.Ooo_0Oo0O___.o.().Rows.Count - 1;
			for (int i = 1; i <= num; i++)
			{
				if (Operators.CompareString(this.Ooo_0Oo0O___.o.().GetData(i, 0).ToString(), A_0, true) == 0)
				{
					if (A_1)
					{
						this.Ooo_0Oo0O___.o.()[i, 2] = "下载中断";
					}
					else
					{
						this.Ooo_0Oo0O___.o.()[i, 2] = "下载失败";
					}
					this.Ooo_0Oo0O___.o.()[i, 3] = "";
					this.Ooo_0Oo0O___.o.().Rows[i].UserData = "down";
				}
			}
		}

		// Token: 0x0600484F RID: 18511 RVA: 0x001E76A0 File Offset: 0x001E58A0
		private void <<EMPTY_NAME>>(string A_0)
		{
			if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				OO_00oOO.BaseMainForm.Invoke(new k0.o0o_OO_0(this.O__00OoO.__.), new object[]
				{
					A_0
				});
			}
			FTPDownloadEventArgs ftpdownloadEventArgs = new FTPDownloadEventArgs(A_0, DateTime.MinValue, this.o0_O_O._OO.().FTPName);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterDownload", new object[]
			{
				ftpdownloadEventArgs
			}, true, "FTP", false);
		}

		// Token: 0x06004850 RID: 18512 RVA: 0x001E771C File Offset: 0x001E591C
		private void <<EMPTY_NAME>>(string A_0, long A_1, long A_2, long A_3, TimeSpan A_4)
		{
			C1FlexGrid c1FlexGrid = this.Ooo_0Oo0O___.o.();
			int num = c1FlexGrid.FindRow(A_0, 1, 0, false, true, false);
			if (num > 0)
			{
				c1FlexGrid[num, 2] = Math.Round((double)(A_2 + A_3) / (double)A_1, 4);
				c1FlexGrid[num, 3] = (int)Math.Round((double)A_3 / A_4.TotalSeconds / 1024.0);
			}
		}

		// Token: 0x06004851 RID: 18513 RVA: 0x001E7784 File Offset: 0x001E5984
		private void <<EMPTY_NAME>>()
		{
			this.o_o.0oO__O_O0.(false);
		}

		// Token: 0x06004852 RID: 18514 RVA: 0x001E7790 File Offset: 0x001E5990
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				OO_00oOO.BaseMainForm.Invoke(new k0.o_0_0oO0(this.OoO.0ooOoO.), new object[]
				{
					string.Concat(new string[]
					{
						"[",
						Strings.Format(DateTime.Now, "HH:mm:ss"),
						"] ",
						A_0,
						",",
						A_1,
						"\r\n"
					})
				});
			}
		}

		// Token: 0x06004853 RID: 18515 RVA: 0x001E781C File Offset: 0x001E5A1C
		private void <<EMPTY_NAME>>(string A_0)
		{
			if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				OO_00oOO.BaseMainForm.Invoke(new k0.o_0_0oO0(this.OoO.0ooOoO.), new object[]
				{
					string.Concat(new string[]
					{
						"[",
						Strings.Format(DateTime.Now, "HH:mm:ss"),
						"] ",
						A_0,
						"\r\n"
					})
				});
			}
		}

		// Token: 0x06004854 RID: 18516 RVA: 0x001E789A File Offset: 0x001E5A9A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_o.0oO__O_O0.(true);
		}

		// Token: 0x06004855 RID: 18517 RVA: 0x001E78A3 File Offset: 0x001E5AA3
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Delete)
			{
				this.oO.oo00.().PerformClick();
			}
		}

		// Token: 0x06004856 RID: 18518 RVA: 0x001E78BC File Offset: 0x001E5ABC
		private void <<EMPTY_NAME>>(object A_0, OwnerDrawCellEventArgs A_1)
		{
			if (A_1.Row > 0 && A_1.Col == 2)
			{
				string text = A_1.Text;
				if (Operators.CompareString(text, "", true) > 0 && Versioned.IsNumeric(text))
				{
					long num = Conversions.ToLong(text);
					if (num == 0L)
					{
						A_1.Text = "0 KB";
						return;
					}
					if (num <= 1024L)
					{
						A_1.Text = "1 KB";
						return;
					}
					A_1.Text = Strings.Format((int)Math.Round((double)num / 1024.0), "#,##0") + " KB";
				}
			}
		}

		// Token: 0x06004857 RID: 18519 RVA: 0x001E7958 File Offset: 0x001E5B58
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.Ooo_0Oo0O___.o.();
			if (c1FlexGrid.Row > 0)
			{
				if (Operators.CompareString(c1FlexGrid.Rows[c1FlexGrid.Row].UserData.ToString(), "{down}", true) == 0)
				{
					if (MessageBox.Show("文件正在下载中，确定要终止下载并从队列中移除吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						this.Ooo_0Oo0O___.o.().oO_o_ooo.__0O.();
						c1FlexGrid.Rows.Remove(c1FlexGrid.Row);
					}
				}
				else if (Operators.CompareString(c1FlexGrid.Rows[c1FlexGrid.Row].UserData.ToString(), "{up}", true) == 0)
				{
					if (MessageBox.Show("文件正在上传中，确定要终止上传并从队列中移除吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						this.Ooo_0Oo0O___.o.().oO_o_ooo.__0O.();
						c1FlexGrid.Rows.Remove(c1FlexGrid.Row);
					}
				}
				else
				{
					c1FlexGrid.Rows.Remove(c1FlexGrid.Row);
				}
			}
		}

		// Token: 0x06004858 RID: 18520 RVA: 0x001E7A48 File Offset: 0x001E5C48
		private void <<EMPTY_NAME>>(object A_0, OwnerDrawCellEventArgs A_1)
		{
			if (A_1.Row > 0 && A_1.Col == 1)
			{
				string text = A_1.Text;
				if (Operators.CompareString(text, "", true) > 0 && Versioned.IsNumeric(text))
				{
					long num = Conversions.ToLong(text);
					if (num == 0L)
					{
						A_1.Text = "0 KB";
						return;
					}
					if (num <= 1024L)
					{
						A_1.Text = "1 KB";
						return;
					}
					A_1.Text = Strings.Format((int)Math.Round((double)num / 1024.0), "#,##0") + " KB";
					return;
				}
			}
			else if (A_1.Row > 0 && A_1.Col == 0)
			{
				if (Operators.CompareString(A_1.Text, "", true) > 0)
				{
					A_1.Text = OO_00oOO.FileSys.GetName(A_1.Text);
				}
				if (this.Ooo_0Oo0O___.o.().Rows[A_1.Row].UserData.ToString().IndexOf("down") >= 0)
				{
					A_1.Image = Foxtable.My.Resources.a.o_0.oO.();
					return;
				}
				if (this.Ooo_0Oo0O___.o.().Rows[A_1.Row].UserData.ToString().IndexOf("up") >= 0)
				{
					A_1.Image = Foxtable.My.Resources.a.OOOo00.0_O___.();
					return;
				}
			}
			else if (A_1.Row > 0 && A_1.Col == 3)
			{
				if (Operators.CompareString(A_1.Text, "", true) > 0)
				{
					A_1.Text += " KB/S";
					return;
				}
			}
			else if (A_1.Row > 0 && A_1.Col == 2)
			{
				if (Versioned.IsNumeric(A_1.Text))
				{
					double num2 = Conversions.ToDouble(A_1.Text);
					A_1.Text = Conversions.ToString(Math.Round(num2 * 100.0, 2)) + "%";
					A_1.DrawCell(DrawCellFlags.Background | DrawCellFlags.Border);
					int width = (int)Math.Round((double)(A_1.Bounds.Width - 2) * num2);
					A_1.Graphics.FillRectangle(Brushes.Lavender, A_1.Bounds.X + 1, A_1.Bounds.Y + 1, width, A_1.Bounds.Height - 2);
					A_1.DrawCell(DrawCellFlags.Content);
					A_1.Handled = true;
					return;
				}
				if (A_1.Text.EndsWith("失败") || A_1.Text.EndsWith("中断"))
				{
					A_1.Style = this.Ooo_0Oo0O___.o.().Styles["error"];
				}
			}
		}

		// Token: 0x06004859 RID: 18521 RVA: 0x001E7CF4 File Offset: 0x001E5EF4
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
			this.oO_ooo.O.().Enabled = false;
			NetworkChange.NetworkAvailabilityChanged -= this.oO_ooo.O.;
			NetworkChange.NetworkAddressChanged -= this.O_oo0_0_.O_OO.;
			if (this.Ooo_0Oo0O___.o.().Connected)
			{
				this.Ooo_0Oo0O___.o.().Connected = false;
				this.Ooo_0Oo0O___.o.().Close();
			}
		}

		// Token: 0x0600485A RID: 18522 RVA: 0x001E7D64 File Offset: 0x001E5F64
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			if (this.Ooo_0Oo0O___.o.().AsyncState != o__o0_O0.O0oo.0.)
			{
				if (MessageBox.Show("有文件未下载完成，是否退出?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					this.oO_ooo.O.().Enabled = false;
					this.Ooo_0Oo0O___.o.().oO_o_ooo.__0O.();
					return;
				}
				A_1.Cancel = true;
			}
		}

		// Token: 0x0600485B RID: 18523 RVA: 0x001E7DB4 File Offset: 0x001E5FB4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num7;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (this.o0_O_O._OO.().Connected || !this.OOo_o.o. || (DateTime.Now - this.OOo_o.o.).TotalSeconds <= 3.0)
				{
					goto IL_8E;
				}
				IL_41:
				num2 = 3;
				if (!NetworkInterface.GetIsNetworkAvailable())
				{
					goto IL_534;
				}
				IL_4D:
				num2 = 4;
				if (!this.o0_O_O._OO.().Connect())
				{
					goto IL_6A;
				}
				IL_5C:
				num2 = 5;
				this.OOo_o.o. = false;
				goto IL_534;
				IL_6A:
				num2 = 7;
				this.OOo_o.o. = DateTime.Now.AddSeconds(8.0);
				goto IL_534;
				IL_8E:
				num2 = 9;
				if (!this.o0_O_O._OO.().Connected)
				{
					goto IL_534;
				}
				IL_A1:
				num2 = 11;
				if (this.Ooo_0Oo0O___.o.().AsyncState != o__o0_O0.O0oo.0.)
				{
					goto IL_534;
				}
				IL_B4:
				num2 = 12;
				int num3 = -1;
				IL_BA:
				num2 = 13;
				int num4 = this.Ooo_0Oo0O___.o.().Rows.Count - 1;
				for (int i = 1; i <= num4; i++)
				{
					IL_D6:
					num2 = 14;
					if (!this.Ooo_0Oo0O___.o.().GetData(i, 2).ToString().EndsWith("中断") && !this.Ooo_0Oo0O___.o.().GetData(i, 2).ToString().EndsWith("失败"))
					{
						IL_117:
						num2 = 15;
						num3 = i;
						break;
					}
					IL_120:
					num2 = 17;
				}
				IL_12F:
				num2 = 18;
				if (num3 != -1)
				{
					goto IL_18D;
				}
				IL_137:
				num2 = 19;
				int num5 = this.Ooo_0Oo0O___.o.().Rows.Count - 1;
				for (int j = 1; j <= num5; j++)
				{
					IL_153:
					num2 = 20;
					if (this.Ooo_0Oo0O___.o.().GetData(j, 2).ToString().EndsWith("中断"))
					{
						IL_175:
						num2 = 21;
						num3 = j;
						break;
					}
					IL_17E:
					num2 = 23;
				}
				IL_18D:
				num2 = 24;
				if (num3 <= 0)
				{
					goto IL_500;
				}
				IL_198:
				num2 = 25;
				if (this.Ooo_0Oo0O___.o.().Connected)
				{
					goto IL_1BC;
				}
				IL_1A8:
				num2 = 26;
				this.Ooo_0Oo0O___.o.().Connect();
				goto IL_534;
				IL_1BC:
				num2 = 28;
				string a_ = this.Ooo_0Oo0O___.o.().GetData(num3, 0).ToString();
				IL_1D4:
				num2 = 29;
				string text = this.Ooo_0Oo0O___.o.().GetData(num3, 4).ToString();
				IL_1EC:
				num2 = 30;
				if (Operators.CompareString(this.Ooo_0Oo0O___.o.().Rows[num3].UserData.ToString(), "down", true) != 0)
				{
					goto IL_24F;
				}
				IL_218:
				num2 = 31;
				this.Ooo_0Oo0O___.o.().Rows[num3].UserData = "{down}";
				IL_237:
				num2 = 32;
				this.Ooo_0Oo0O___.o.().O0o._0.(a_, text, false);
				goto IL_534;
				IL_24F:
				num2 = 34;
				if (Operators.CompareString(this.Ooo_0Oo0O___.o.().Rows[num3].UserData.ToString(), "up", true) != 0)
				{
					goto IL_45C;
				}
				IL_27E:
				num2 = 35;
				this.Ooo_0Oo0O___.o.().Rows[num3].UserData = "{up}";
				IL_29D:
				num2 = 36;
				if (this.OOo_o.o. == k0.o0O0OOO.O_O0o.o___. || !this.Ooo_0Oo0O___.o.().FileExists(text))
				{
					goto IL_3E3;
				}
				IL_2BE:
				num2 = 37;
				if (this.OOo_o.o. != k0.o0O0OOO.ooooOo00.000.)
				{
					goto IL_2E5;
				}
				IL_2CA:
				num2 = 38;
				this.Ooo_0Oo0O___.o.().Rows.Remove(num3);
				goto IL_534;
				IL_2E5:
				num2 = 40;
				if (this.Ooo_0Oo0O___.o.().Rows.Count != 2)
				{
					goto IL_347;
				}
				IL_2FB:
				num2 = 41;
				if (MessageBox.Show("文件\"" + OO_00oOO.FileSys.GetName(text) + "\"已经存在，是否覆盖?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
				{
					goto IL_3E3;
				}
				IL_32C:
				num2 = 42;
				this.Ooo_0Oo0O___.o.().Rows.Remove(num3);
				goto IL_534;
				IL_347:
				num2 = 45;
				O\u30000O\u3002\u3000\u3000 o_u30000O_u3002_u3000_u = new O\u30000O\u3002\u3000\u3000(this);
				IL_352:
				num2 = 46;
				o_u30000O_u3002_u3000_u.O0.0Oo__0O_.().Text = "文件" + OO_00oOO.FileSys.GetName(text) + o_u30000O_u3002_u3000_u.O0.0Oo__0O_.().Text;
				IL_383:
				num2 = 47;
				o_u30000O_u3002_u3000_u.ShowDialog();
				IL_38E:
				num2 = 48;
				if (this.OOo_o.o. != k0.o0O0OOO.Oo_.oO. && this.OOo_o.o. != k0.o0O0OOO.ooooOo00.000.)
				{
					goto IL_3BE;
				}
				IL_3A3:
				num2 = 49;
				this.Ooo_0Oo0O___.o.().Rows.Remove(num3);
				goto IL_534;
				IL_3BE:
				num2 = 51;
				if (this.OOo_o.o. != k0.o0O0OOO.O_o_OO0O.o0oO.)
				{
					goto IL_3E3;
				}
				IL_3CA:
				num2 = 52;
				this.Ooo_0Oo0O___.o.().Rows.Count = 1;
				goto IL_534;
				IL_3E3:
				num2 = 54;
				this.Ooo_0Oo0O___.o.().ooo0000.OOO0.(a_, text, false);
				IL_3F6:
				num2 = 55;
				if (Operators.CompareString(this.o0_O_O._OO.().CurrentDir, OO_00oOO.FileSys.GetParentPath(text).Replace("\\", "/"), true) == 0)
				{
					goto IL_534;
				}
				IL_42A:
				num2 = 56;
				if (this.o0_O_O._OO.().OO.oo_O_OO..ContainsKey(this.o0_O_O._OO.().CurrentDir))
				{
					goto IL_534;
				}
				IL_44D:
				num2 = 57;
				this.o_o.0oO__O_O0.(true);
				goto IL_534;
				IL_45C:
				num2 = 59;
				if (!this.Ooo_0Oo0O___.o.().Rows[num3].UserData.ToString().StartsWith("up "))
				{
					goto IL_534;
				}
				IL_48A:
				num2 = 60;
				string value = this.Ooo_0Oo0O___.o.().Rows[num3].UserData.ToString().Substring(3);
				IL_4B1:
				num2 = 61;
				DateTime d = Conversions.ToDate(value);
				IL_4BD:
				num2 = 62;
				if ((DateTime.Now - d).TotalSeconds <= 30.0)
				{
					goto IL_534;
				}
				IL_4DF:
				num2 = 63;
				this.Ooo_0Oo0O___.o.().Rows[num3].UserData = "up";
				goto IL_534;
				IL_500:
				num2 = 65;
				if (this.o0_O_O._OO.().OO.oo_O_OO..ContainsKey(this.o0_O_O._OO.().CurrentDir))
				{
					goto IL_52A;
				}
				IL_520:
				num2 = 66;
				this.o_o.0oO__O_O0.(true);
				IL_52A:
				num2 = 67;
				this.OOo_o.o. = k0.o0O0OOO.O00Oo._.;
				IL_534:
				goto IL_696;
				IL_539:
				int num6 = num7 + 1;
				num7 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num6);
				IL_657:
				goto IL_68B;
				IL_659:
				num7 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_669:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num7 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_659;
			}
			IL_68B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_696:
			if (num7 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600485C RID: 18524 RVA: 0x001E847C File Offset: 0x001E667C
		private void <<EMPTY_NAME>>(object A_0, NetworkAvailabilityEventArgs A_1)
		{
			this.OOo_o.o. = true;
			this.o0_O_O._OO.().Connected = false;
			this.Ooo_0Oo0O___.o.().Connected = false;
			this.OOo_o.o. = DateTime.Now;
		}

		// Token: 0x0600485D RID: 18525 RVA: 0x001E84A8 File Offset: 0x001E66A8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OOo_o.o. = true;
			this.o0_O_O._OO.().Connected = false;
			this.Ooo_0Oo0O___.o.().Connected = false;
			this.OOo_o.o. = DateTime.Now;
		}

		// Token: 0x0600485E RID: 18526 RVA: 0x001E84D4 File Offset: 0x001E66D4
		private void <<EMPTY_NAME>>(string A_0)
		{
			int num = this.Ooo_0Oo0O___.o.().Rows.Count - 1;
			for (int i = 1; i <= num; i++)
			{
				if (Operators.CompareString(this.Ooo_0Oo0O___.o.().GetData(i, 0).ToString(), A_0, true) == 0)
				{
					this.Ooo_0Oo0O___.o.()[i, 2] = "上传中断";
					this.Ooo_0Oo0O___.o.()[i, 3] = "";
					this.Ooo_0Oo0O___.o.().Rows[i].UserData = "up " + Conversions.ToString(DateTime.Now);
				}
			}
		}

		// Token: 0x0600485F RID: 18527 RVA: 0x001E856C File Offset: 0x001E676C
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				OO_00oOO.BaseMainForm.Invoke(new k0.o0o_OO_0(this.O__00OoO.__.), new object[]
				{
					A_0
				});
			}
			string key = OO_00oOO.FileSys.GetParentPath(A_1).Replace("\\", "/");
			if (this.o0_O_O._OO.().OO.oo_O_OO..ContainsKey(key))
			{
				this.o0_O_O._OO.().OO.oo_O_OO..Remove(key);
			}
			FTPUploadEventArgs ftpuploadEventArgs = new FTPUploadEventArgs(A_0, OO_00oOO.FileSys.GetParentPath(A_1), this.o0_O_O._OO.().FTPName);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterUpload", new object[]
			{
				ftpuploadEventArgs
			}, true, "FTP", false);
		}

		// Token: 0x06004860 RID: 18528 RVA: 0x001E862B File Offset: 0x001E682B
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Process.Start(this.oO_ooo.O.().Text + "\\");
		}

		// Token: 0x06004861 RID: 18529 RVA: 0x001E8648 File Offset: 0x001E6848
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OOOOo0_o0ooo.0.(true);
		}

		// Token: 0x06004862 RID: 18530 RVA: 0x001E8654 File Offset: 0x001E6854
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string[] array = this.Ooo_0Oo0O___.o.().Text.Split(new char[]
			{
				'/'
			}, StringSplitOptions.RemoveEmptyEntries);
			this.Ooo_0Oo0O___.o.().Items.Clear();
			this.Ooo_0Oo0O___.o.().Items.Add("/");
			string text = "/";
			foreach (string str in array)
			{
				text = text + str + "/";
				this.Ooo_0Oo0O___.o.().Items.Add(text);
			}
		}

		// Token: 0x06004863 RID: 18531 RVA: 0x001E86DB File Offset: 0x001E68DB
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			A_1.Handled = true;
		}

		// Token: 0x06004864 RID: 18532 RVA: 0x001E86E4 File Offset: 0x001E68E4
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			A_1.Handled = true;
		}

		// Token: 0x06004865 RID: 18533 RVA: 0x001E86F0 File Offset: 0x001E68F0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0_O_O._OO.().Focus();
			string text = this.Ooo_0Oo0O___.o.().SelectedItem.ToString();
			if (Operators.CompareString(this.o0_O_O._OO.().CurrentDir.Trim(new char[]
			{
				'/'
			}), text.Trim(new char[]
			{
				'/'
			}), true) != 0)
			{
				if (Operators.CompareString(this.o0_O_O._OO.().RootDir, "", true) > 0 && text.Length < this.o0_O_O._OO.().RootDir.Length && this.o0_O_O._OO.().RootDir.StartsWith(text))
				{
					this.Ooo_0Oo0O___.o.().SelectedItem = this.o0_O_O._OO.().CurrentDir + "/";
					MessageBox.Show("您无权访问此目录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (this.oo00o0oO00_._O.(text))
				{
					this.o0_O_O._OO.().ChangeDir(text);
					this.o_o.0oO__O_O0.(false);
				}
			}
		}

		// Token: 0x06004866 RID: 18534 RVA: 0x001E87E8 File Offset: 0x001E69E8
		private bool <<EMPTY_NAME>>(string A_0)
		{
			FTPFolderEventArgs ftpfolderEventArgs = new FTPFolderEventArgs(A_0, this.o0_O_O._OO.().FTPName);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeEnterFolder", new object[]
			{
				ftpfolderEventArgs
			}, true, "FTP", false);
			return !ftpfolderEventArgs.Cancel;
		}

		// Token: 0x04001D76 RID: 7542
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001D77 RID: 7543
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001D78 RID: 7544
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001D79 RID: 7545
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001D7A RID: 7546
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001D7B RID: 7547
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001D7C RID: 7548
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001D7D RID: 7549
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001D7E RID: 7550
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001D7F RID: 7551
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001D80 RID: 7552
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x04001D81 RID: 7553
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001D82 RID: 7554
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001D83 RID: 7555
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001D84 RID: 7556
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001D85 RID: 7557
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001D86 RID: 7558
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001D87 RID: 7559
		[CompilerGenerated]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04001D88 RID: 7560
		[CompilerGenerated]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04001D89 RID: 7561
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D8A RID: 7562
		internal k0.o0O0OOO <<EMPTY_NAME>>;

		// Token: 0x04001D8B RID: 7563
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001D8C RID: 7564
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04001D8D RID: 7565
		private int a;

		// Token: 0x02000447 RID: 1095
		// (Invoke) Token: 0x0600486A RID: 18538
		public delegate void o_0_0oO0(string A_0);

		// Token: 0x02000448 RID: 1096
		// (Invoke) Token: 0x0600486E RID: 18542
		public delegate void o0o_OO_0(string A_0);

		// Token: 0x02000449 RID: 1097
		public enum o0O0OOO
		{
			// Token: 0x04001D8F RID: 7567
			<<EMPTY_NAME>>,
			// Token: 0x04001D90 RID: 7568
			<<EMPTY_NAME>>,
			// Token: 0x04001D91 RID: 7569
			<<EMPTY_NAME>>,
			// Token: 0x04001D92 RID: 7570
			<<EMPTY_NAME>>,
			// Token: 0x04001D93 RID: 7571
			<<EMPTY_NAME>>,
			// Token: 0x04001D94 RID: 7572
			<<EMPTY_NAME>>
		}
	}
}
