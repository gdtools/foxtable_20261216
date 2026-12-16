using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200025F RID: 607
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class af : Form
	{
		// Token: 0x06001C73 RID: 7283 RVA: 0x000B42B8 File Offset: 0x000B24B8
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_.oo_o. != null)
				{
					this.o_.oo_o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x000B42F8 File Offset: 0x000B24F8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(af));
			this.o._o00o_.(new C1ComboBox());
			this.O0O.__00.(new Label());
			this.o._o00o_.(new C1Button());
			this.oo0__.0.(new C1Button());
			this.o._o00o_.(new C1FlexGrid());
			this.oO.ooo.(new Label());
			this.O0O.__00.(new C1TextBox());
			this.O0oOo00._o0O.(new C1Button());
			this.O0oOo00._o0O.(new C1FlexGrid());
			this.oo.__O.(new Label());
			this.oo.000OOO_oo.(new C1TextBox());
			this.O0oOo00._o0O.(new C1CheckBox());
			this.oo.000OOO_oo.(new Label());
			this.oo.__O.(new C1TextBox());
			this.o._o00o_.(new C1CheckBox());
			this.OO0O0OoO_o.Oo.(new Label());
			((ISupportInitialize)this.oO00o_0O__.0_0.()).BeginInit();
			((ISupportInitialize)this.O._OOooO0ooo_O.()).BeginInit();
			base.SuspendLayout();
			this.O._OOooO0ooo_O.().DropDownStyle = DropDownStyle.DropDownList;
			this.O._OOooO0ooo_O.().Location = new Point(68, 12);
			this.O._OOooO0ooo_O.().Name = "cmbDataSource";
			this.O._OOooO0ooo_O.().Size = new Size(149, 20);
			this.O._OOooO0ooo_O.().TabIndex = 6;
			this.oo.o__OoooooOO.().AutoSize = true;
			this.oo.o__OoooooOO.().Location = new Point(15, 16);
			this.oo.o__OoooooOO.().Name = "Label2";
			this.oo.o__OoooooOO.().Size = new Size(47, 12);
			this.oo.o__OoooooOO.().TabIndex = 5;
			this.oo.o__OoooooOO.().Text = "数据源:";
			this.oOO._O__0.().Location = new Point(621, 531);
			this.oOO._O__0.().Name = "btnOK";
			this.oOO._O__0.().Size = new Size(75, 23);
			this.oOO._O__0.().TabIndex = 9;
			this.oOO._O__0.().Text = "确定";
			this.oOO._O__0.().UseVisualStyleBackColor = true;
			this.Ooo_0.oO_.().Location = new Point(702, 531);
			this.Ooo_0.oO_.().Name = "btnCancel";
			this.Ooo_0.oO_.().Size = new Size(75, 23);
			this.Ooo_0.oO_.().TabIndex = 10;
			this.Ooo_0.oO_.().Text = "取消";
			this.Ooo_0.oO_.().UseVisualStyleBackColor = true;
			this.oO00o_0O__.0_0.().AllowDelete = true;
			this.oO00o_0O__.0_0.().AutoClipboard = true;
			this.oO00o_0O__.0_0.().ColumnInfo = componentResourceManager.GetString("grdColumns.ColumnInfo");
			this.oO00o_0O__.0_0.().ExtendLastCol = true;
			this.oO00o_0O__.0_0.().HighLight = HighLightEnum.Never;
			this.oO00o_0O__.0_0.().Location = new Point(14, 163);
			this.oO00o_0O__.0_0.().Name = "grdColumns";
			this.oO00o_0O__.0_0.().Rows.Count = 1;
			this.oO00o_0O__.0_0.().Rows.DefaultSize = 20;
			this.oO00o_0O__.0_0.().SelectionMode = SelectionModeEnum.Row;
			this.oO00o_0O__.0_0.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.oO00o_0O__.0_0.().Size = new Size(765, 233);
			this.oO00o_0O__.0_0.().TabIndex = 7;
			this.oO00o_0O__.0_0.().AutoSize = true;
			this.oO00o_0O__.0_0.().Location = new Point(12, 437);
			this.oO00o_0O__.0_0.().Name = "Label1";
			this.oO00o_0O__.0_0.().Size = new Size(35, 12);
			this.oO00o_0O__.0_0.().TabIndex = 11;
			this.oO00o_0O__.0_0.().Text = "条件:";
			this.o00o0_O0__.0.().Location = new Point(47, 433);
			this.o00o0_O0__.0.().Name = "txtFilter";
			this.o00o0_O0__.0.().Size = new Size(730, 21);
			this.o00o0_O0__.0.().TabIndex = 12;
			this.o0o_.0o0O00_0.().Location = new Point(540, 531);
			this.o0o_.0o0O00_0.().Name = "btnPreview";
			this.o0o_.0o0O00_0.().Size = new Size(75, 23);
			this.o0o_.0o0O00_0.().TabIndex = 8;
			this.o0o_.0o0O00_0.().Text = "预览";
			this.o0o_.0o0O00_0.().UseVisualStyleBackColor = true;
			this.O._OOooO0ooo_O.().AllowDelete = true;
			this.O._OOooO0ooo_O.().AllowDragging = AllowDraggingEnum.None;
			this.O._OOooO0ooo_O.().AllowSorting = AllowSortingEnum.None;
			this.O._OOooO0ooo_O.().AutoClipboard = true;
			this.O._OOooO0ooo_O.().ColumnInfo = componentResourceManager.GetString("grdTables.ColumnInfo");
			this.O._OOooO0ooo_O.().ExtendLastCol = true;
			this.O._OOooO0ooo_O.().HighLight = HighLightEnum.Never;
			this.O._OOooO0ooo_O.().Location = new Point(14, 40);
			this.O._OOooO0ooo_O.().Name = "grdTables";
			this.O._OOooO0ooo_O.().Rows.Count = 1;
			this.O._OOooO0ooo_O.().Rows.DefaultSize = 20;
			this.O._OOooO0ooo_O.().SelectionMode = SelectionModeEnum.Row;
			this.O._OOooO0ooo_O.().ShowThemedHeaders = ShowThemedHeadersEnum.None;
			this.O._OOooO0ooo_O.().Size = new Size(765, 106);
			this.O._OOooO0ooo_O.().TabIndex = 0;
			this.Oo.0Oo0O__oo.().AutoSize = true;
			this.Oo.0Oo0O__oo.().Location = new Point(12, 468);
			this.Oo.0Oo0O__oo.().Name = "Label3";
			this.Oo.0Oo0O__oo.().Size = new Size(35, 12);
			this.Oo.0Oo0O__oo.().TabIndex = 13;
			this.Oo.0Oo0O__oo.().Text = "排序:";
			this.Oo.Oo_0.().Location = new Point(47, 464);
			this.Oo.Oo_0.().Name = "txtOrder";
			this.Oo.Oo_0.().Size = new Size(247, 21);
			this.Oo.Oo_0.().TabIndex = 14;
			this.oO00o_0O__.0_0.().AutoSize = true;
			this.oO00o_0O__.0_0.().Location = new Point(693, 479);
			this.oO00o_0O__.0_0.().Name = "chkDistinct";
			this.oO00o_0O__.0_0.().Size = new Size(84, 16);
			this.oO00o_0O__.0_0.().TabIndex = 15;
			this.oO00o_0O__.0_0.().Text = "排除重复值";
			this.oO00o_0O__.0_0.().UseVisualStyleBackColor = true;
			this.O._OOooO0ooo_O.().AutoSize = true;
			this.O._OOooO0ooo_O.().Location = new Point(12, 499);
			this.O._OOooO0ooo_O.().Name = "Label4";
			this.O._OOooO0ooo_O.().Size = new Size(35, 12);
			this.O._OOooO0ooo_O.().TabIndex = 17;
			this.O._OOooO0ooo_O.().Text = "行数:";
			this.oOO0Oo.__.().Location = new Point(47, 495);
			this.oOO0Oo.__.().Name = "txtTop";
			this.oOO0Oo.__.().Size = new Size(247, 21);
			this.oOO0Oo.__.().TabIndex = 18;
			this.O._OOooO0ooo_O.().AutoSize = true;
			this.O._OOooO0ooo_O.().Checked = true;
			this.O._OOooO0ooo_O.().CheckState = CheckState.Checked;
			this.O._OOooO0ooo_O.().Location = new Point(693, 12);
			this.O._OOooO0ooo_O.().Name = "chkSysColumns";
			this.O._OOooO0ooo_O.().Size = new Size(84, 16);
			this.O._OOooO0ooo_O.().TabIndex = 19;
			this.O._OOooO0ooo_O.().Text = "列出系统列";
			this.O._OOooO0ooo_O.().UseVisualStyleBackColor = true;
			this.o.O0o_.().AutoSize = true;
			this.o.O0o_.().Location = new Point(12, 408);
			this.o.O0o_.().Name = "Label5";
			this.o.O0o_.().Size = new Size(329, 12);
			this.o.O0o_.().TabIndex = 20;
			this.o.O0o_.().Text = "提示: 按Delete删除行，按Ctrl+D下移行，按Ctrl+U上移行。";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(789, 565);
			base.Controls.Add(this.o.O0o_.());
			base.Controls.Add(this.O._OOooO0ooo_O.());
			base.Controls.Add(this.oOO0Oo.__.());
			base.Controls.Add(this.O._OOooO0ooo_O.());
			base.Controls.Add(this.oO00o_0O__.0_0.());
			base.Controls.Add(this.Oo.Oo_0.());
			base.Controls.Add(this.Oo.0Oo0O__oo.());
			base.Controls.Add(this.o00o0_O0__.0.());
			base.Controls.Add(this.oO00o_0O__.0_0.());
			base.Controls.Add(this.Ooo_0.oO_.());
			base.Controls.Add(this.oOO._O__0.());
			base.Controls.Add(this.o0o_.0o0O00_0.());
			base.Controls.Add(this.oO00o_0O__.0_0.());
			base.Controls.Add(this.O._OOooO0ooo_O.());
			base.Controls.Add(this.oo.o__OoooooOO.());
			base.Controls.Add(this.O._OOooO0ooo_O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O0..o0O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "查询表生成器";
			((ISupportInitialize)this.oO00o_0O__.0_0.()).EndInit();
			((ISupportInitialize)this.O._OOooO0ooo_O.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x000B4C82 File Offset: 0x000B2E82
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OOOoO_o_.OO.;
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x000B4C8C File Offset: 0x000B2E8C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O0oOOO0.0.);
			C1ComboBox ooooO_o_.OO. = this.OOOoO_o_.OO.;
			if (ooooO_o_.OO. != null)
			{
				ooooO_o_.OO..SelectedIndexChanged -= value;
			}
			this.OOOoO_o_.OO. = A_0;
			ooooO_o_.OO. = this.OOOoO_o_.OO.;
			if (ooooO_o_.OO. != null)
			{
				ooooO_o_.OO..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x000B4CCF File Offset: 0x000B2ECF
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOOoO_o_.OO.;
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x000B4CD7 File Offset: 0x000B2ED7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOOoO_o_.OO. = A_0;
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x000B4CE0 File Offset: 0x000B2EE0
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.OOOoO_o_.OO.;
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x000B4CE8 File Offset: 0x000B2EE8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			EventHandler value = new EventHandler(this.O_._O.);
			RowColEventHandler value2 = new RowColEventHandler(this.o00o0_O0__.0.);
			KeyEventHandler value3 = new KeyEventHandler(this.o00o0_O0__.0.);
			C1FlexGrid ooooO_o_.OO. = this.OOOoO_o_.OO.;
			if (ooooO_o_.OO. != null)
			{
				ooooO_o_.OO..Enter -= value;
				ooooO_o_.OO..StartEdit -= value2;
				ooooO_o_.OO..KeyDown -= value3;
			}
			this.OOOoO_o_.OO. = A_0;
			ooooO_o_.OO. = this.OOOoO_o_.OO.;
			if (ooooO_o_.OO. != null)
			{
				ooooO_o_.OO..Enter += value;
				ooooO_o_.OO..StartEdit += value2;
				ooooO_o_.OO..KeyDown += value3;
			}
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x000B4D61 File Offset: 0x000B2F61
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0O.__00.;
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x000B4D6C File Offset: 0x000B2F6C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Ooo_0.oO_.);
			C1Button o0O.__00. = this.O0O.__00.;
			if (o0O.__00. != null)
			{
				o0O.__00..Click -= value;
			}
			this.O0O.__00. = A_0;
			o0O.__00. = this.O0O.__00.;
			if (o0O.__00. != null)
			{
				o0O.__00..Click += value;
			}
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x000B4DAF File Offset: 0x000B2FAF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo.__O.;
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x000B4DB8 File Offset: 0x000B2FB8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O00.o_OO_o0.);
			C1Button c1Button = this.oo.__O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo.__O. = A_0;
			c1Button = this.oo.__O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x000B4DFB File Offset: 0x000B2FFB
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.OOO_Oo0OO.;
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x000B4E03 File Offset: 0x000B3003
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.OOO_Oo0OO. = A_0;
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x000B4E0C File Offset: 0x000B300C
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_.oo_o.;
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x000B4E14 File Offset: 0x000B3014
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_.oo_o. = A_0;
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x000B4E1D File Offset: 0x000B301D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo.000OOO_oo.;
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x000B4E28 File Offset: 0x000B3028
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0o_.0o0O00_0.);
			C1Button c1Button = this.oo.000OOO_oo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo.000OOO_oo. = A_0;
			c1Button = this.oo.000OOO_oo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x000B4E6B File Offset: 0x000B306B
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O.OOO_Oo0OO.;
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x000B4E74 File Offset: 0x000B3074
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.O_._O.);
			RowColEventHandler value2 = new RowColEventHandler(this.Oo.Oo_0.);
			RowColEventHandler value3 = new RowColEventHandler(this.oOO0Oo.__.);
			KeyEventHandler value4 = new KeyEventHandler(this.o00o0_O0__.0.);
			C1FlexGrid o.OOO_Oo0OO. = this.O.OOO_Oo0OO.;
			if (o.OOO_Oo0OO. != null)
			{
				o.OOO_Oo0OO..AfterEdit -= value;
				o.OOO_Oo0OO..BeforeEdit -= value2;
				o.OOO_Oo0OO..StartEdit -= value3;
				o.OOO_Oo0OO..KeyDown -= value4;
			}
			this.O.OOO_Oo0OO. = A_0;
			o.OOO_Oo0OO. = this.O.OOO_Oo0OO.;
			if (o.OOO_Oo0OO. != null)
			{
				o.OOO_Oo0OO..AfterEdit += value;
				o.OOO_Oo0OO..BeforeEdit += value2;
				o.OOO_Oo0OO..StartEdit += value3;
				o.OOO_Oo0OO..KeyDown += value4;
			}
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x000B4F14 File Offset: 0x000B3114
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O__o_Oo._.;
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x000B4F1C File Offset: 0x000B311C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O__o_Oo._. = A_0;
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x000B4F25 File Offset: 0x000B3125
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_0Oo.0OooOOO_.;
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x000B4F2D File Offset: 0x000B312D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_0Oo.0OooOOO_. = A_0;
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x000B4F36 File Offset: 0x000B3136
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.OOOoO_o_.OO.;
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x000B4F3E File Offset: 0x000B313E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.OOOoO_o_.OO. = A_0;
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x000B4F47 File Offset: 0x000B3147
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Ooo0000O.oO.;
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x000B4F4F File Offset: 0x000B314F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Ooo0000O.oO. = A_0;
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x000B4F58 File Offset: 0x000B3158
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OO__0._.;
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x000B4F60 File Offset: 0x000B3160
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OO__0._. = A_0;
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x000B4F69 File Offset: 0x000B3169
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O.OOO_Oo0OO.;
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x000B4F71 File Offset: 0x000B3171
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O.OOO_Oo0OO. = A_0;
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x000B4F7A File Offset: 0x000B317A
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0O0.O_O.;
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x000B4F82 File Offset: 0x000B3182
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0O0.O_O. = A_0;
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x000B4F8C File Offset: 0x000B318C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num5;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.O._OOooO0ooo_O.().Items.Add("内部数据源");
				IL_1F:
				num2 = 3;
				IEnumerator enumerator = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()].Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow = (DataRow)obj;
					IL_51:
					num2 = 4;
					this.O._OOooO0ooo_O.().Items.Add(Conversions.ToString(dataRow["Name"]));
					IL_75:
					num2 = 5;
				}
				IL_80:
				num2 = 6;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_97:
				num2 = 7;
				this.O._OOooO0ooo_O.().SelectedIndex = 0;
				IL_A5:
				num2 = 8;
				if (this.o_.oo_o..RowState == DataRowState.Detached)
				{
					goto IL_4C1;
				}
				IL_B8:
				num2 = 9;
				if (this.o_.oo_o..IsNull("DataSource") || Operators.CompareString(Conversions.ToString(this.o_.oo_o.["DataSource"]), "", true) <= 0)
				{
					goto IL_165;
				}
				IL_F3:
				num2 = 10;
				int num3 = this.O._OOooO0ooo_O.().Items.Count - 1;
				for (int i = 1; i <= num3; i++)
				{
					IL_10F:
					num2 = 11;
					if (Operators.CompareString(Conversions.ToString(this.O._OOooO0ooo_O.().Items[i]), Conversions.ToString(this.o_.oo_o.["DataSource"]), true) == 0)
					{
						IL_146:
						num2 = 12;
						this.O._OOooO0ooo_O.().SelectedIndex = i;
					}
					IL_156:
					num2 = 13;
				}
				IL_165:
				num2 = 14;
				if (this.o_.oo_o..IsNull("Property") || Operators.CompareString(Conversions.ToString(this.o_.oo_o.["Property"]), "", true) <= 0)
				{
					goto IL_491;
				}
				IL_1A3:
				num2 = 15;
				string text = Conversions.ToString(this.o_.oo_o.["Property"]);
				IL_1BD:
				num2 = 16;
				text = text.Trim(new char[]
				{
					'{',
					'}'
				});
				IL_1D9:
				num2 = 17;
				JoinTableProperty joinTableProperty = new JoinTableProperty();
				IL_1E3:
				num2 = 18;
				O__OO0__O.oO_OO0.OOoOO.(joinTableProperty, text, '\v');
				IL_1F1:
				num2 = 19;
				this.o00o0_O0__.0.().Value = joinTableProperty.Filter;
				IL_206:
				num2 = 20;
				this.Oo.Oo_0.().Value = joinTableProperty.Order;
				IL_21B:
				num2 = 21;
				this.oOO0Oo.__.().Value = joinTableProperty.Top;
				IL_230:
				num2 = 22;
				this.oO00o_0O__.0_0.().Checked = joinTableProperty.Distinct;
				IL_245:
				num2 = 23;
				if (Operators.CompareString(joinTableProperty.LinkTables, "", true) <= 0)
				{
					goto IL_3AA;
				}
				IL_260:
				num2 = 24;
				string[] array = joinTableProperty.LinkTables.Split(new char[]
				{
					'\n'
				});
				IL_27C:
				num2 = 25;
				foreach (string text2 in array)
				{
					IL_292:
					num2 = 26;
					string[] array3 = text2.Split(new char[]
					{
						'\t'
					});
					IL_2A9:
					num2 = 27;
					C1FlexGrid c1FlexGrid = this.O._OOooO0ooo_O.();
					IL_2B4:
					num2 = 28;
					c1FlexGrid.AddItem(string.Concat(new string[]
					{
						array3[0],
						"\t",
						array3[1],
						"\t",
						array3[2],
						"\t",
						array3[3]
					}));
					IL_2FE:
					num2 = 29;
					switch (Conversions.ToInteger(Enum.Parse(typeof(JoinModeEnum), array3[4])))
					{
					case 0:
						IL_330:
						num2 = 31;
						c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 4, "内连接");
						break;
					case 1:
						IL_351:
						num2 = 33;
						c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 4, "左连接");
						break;
					case 2:
						IL_372:
						num2 = 35;
						c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 4, "右连接");
						break;
					}
					IL_391:
					c1FlexGrid = null;
					IL_394:
					num2 = 38;
				}
				goto IL_3C0;
				IL_3AA:
				num2 = 40;
				this.O._OOooO0ooo_O.().AddItem(joinTableProperty.BaseTable);
				IL_3C0:
				num2 = 41;
				if (Operators.CompareString(joinTableProperty.Columns, "", true) <= 0)
				{
					goto IL_491;
				}
				IL_3DB:
				num2 = 42;
				string[] array4 = joinTableProperty.Columns.Split(new char[]
				{
					'\n'
				});
				IL_3F7:
				num2 = 43;
				foreach (string text3 in array4)
				{
					IL_40D:
					num2 = 44;
					string[] array6 = text3.Split(new char[]
					{
						'\t'
					});
					IL_424:
					num2 = 45;
					C1FlexGrid c1FlexGrid2 = this.oO00o_0O__.0_0.();
					IL_42F:
					num2 = 46;
					c1FlexGrid2.AddItem(array6[0] + "\t" + array6[1]);
					IL_44C:
					num2 = 47;
					if (Operators.CompareString(array6[2], "1", true) == 0)
					{
						IL_460:
						num2 = 48;
						c1FlexGrid2.SetCellCheck(c1FlexGrid2.Rows.Count - 1, 2, CheckEnum.Checked);
					}
					IL_47A:
					c1FlexGrid2 = null;
					IL_47D:
					num2 = 50;
				}
				IL_491:
				num2 = 51;
				this.Text = this.Text + " - " + Conversions.ToString(this.o_.oo_o.["Name"]);
				goto IL_4DA;
				IL_4C1:
				num2 = 53;
				this.Text += " - 新建";
				IL_4DA:
				num2 = 54;
				this.O._OOooO0ooo_O.().Cols[1].Editor = new OoO0OO();
				IL_4F8:
				num2 = 55;
				this.O._OOooO0ooo_O.().Cols[3].Editor = new OoO0OO();
				IL_516:
				num2 = 56;
				C1DropDownControl c1DropDownControl = new C1DropDownControl();
				IL_51F:
				num2 = 57;
				c1DropDownControl.ShowUpDownButtons = false;
				IL_529:
				num2 = 58;
				c1DropDownControl.DropDownForm = this.o_.oo_o.;
				IL_538:
				num2 = 59;
				this.oO00o_0O__.0_0.().Cols[0].Editor = c1DropDownControl;
				IL_552:
				num2 = 60;
				this.O._OOooO0ooo_O.().AllowAddNew = true;
				IL_561:
				num2 = 61;
				this.oO00o_0O__.0_0.().AllowAddNew = true;
				IL_570:
				num2 = 62;
				this.oO00o_0O__.0_0.().Rows.DefaultSize = 22;
				IL_585:
				num2 = 63;
				this.O._OOooO0ooo_O.().Rows.DefaultSize = 22;
				IL_59A:
				num2 = 64;
				this.oO00o_0O__.0_0.().Styles.Fixed.TextAlign = TextAlignEnum.CenterCenter;
				IL_5B3:
				num2 = 65;
				this.O._OOooO0ooo_O.().Styles.Fixed.TextAlign = TextAlignEnum.CenterCenter;
				IL_5CC:
				goto IL_726;
				IL_5D1:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_6E7:
				goto IL_71B;
				IL_6E9:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_6F9:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_6E9;
			}
			IL_71B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_726:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x000B56E4 File Offset: 0x000B38E4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.o_.oo_o. = null;
				IL_10:
				num2 = 3;
				this.o_.oo_o. = null;
				IL_19:
				num2 = 4;
				if (this.O._OOooO0ooo_O.().SelectedIndex != 0)
				{
					goto IL_37;
				}
				IL_28:
				num2 = 5;
				this.o_.oo_o. = O00O0_oo_.O_._0o_Oo0.();
				goto IL_8D;
				IL_37:
				num2 = 7;
				if (!O00O0_oo_.oo___O0OO.0.().ContainsKey(this.O._OOooO0ooo_O.().Text))
				{
					goto IL_6F;
				}
				IL_50:
				num2 = 8;
				this.o_.oo_o. = O00O0_oo_.oo___O0OO.0.()[this.O._OOooO0ooo_O.().Text];
				goto IL_8D;
				IL_6F:
				num2 = 10;
				this.o_.oo_o. = O00O0_oo_.O.o0o_.()[this.O._OOooO0ooo_O.().Text];
				IL_8D:
				num2 = 11;
				string text = "";
				IL_96:
				num2 = 12;
				if (this.o_.oo_o. == null)
				{
					goto IL_2C8;
				}
				IL_A4:
				num2 = 13;
				this.o_.oo_o..Open();
				IL_B2:
				num2 = 14;
				if (!O__OO0__O.OO_.0oo00Oo0O_.(this.o_.oo_o.))
				{
					goto IL_191;
				}
				IL_C5:
				num2 = 15;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("select owner,table_name from all_tables where owner not LIKE '%SYS%'", this.o_.oo_o.);
				IL_DA:
				num2 = 16;
				DataTable dataTable = new DataTable();
				IL_E4:
				num2 = 17;
				oleDbDataAdapter.Fill(dataTable);
				IL_F1:
				num2 = 18;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow = (DataRow)obj;
					IL_112:
					num2 = 19;
					text = string.Concat(new string[]
					{
						text,
						"|\"",
						dataRow["OWNER"].ToString(),
						"\".\"",
						dataRow["TABLE_NAME"].ToString(),
						"\""
					});
					IL_165:
					num2 = 20;
				}
				IL_171:
				num2 = 21;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
					goto IL_2B8;
				}
				goto IL_2B8;
				IL_191:
				num2 = 23;
				dataTable = this.o_.oo_o..GetSchema("Tables");
				IL_1A6:
				num2 = 24;
				string filterExpression = "[TABLE_TYPE]='TABLE'";
				IL_1B0:
				num2 = 25;
				foreach (DataRow dataRow2 in dataTable.Select(filterExpression))
				{
					IL_1CD:
					num2 = 26;
					string text2 = Conversions.ToString(dataRow2["TABLE_NAME"]);
					IL_1E3:
					num2 = 27;
					if (!dataRow2.IsNull("TABLE_SCHEMA") && Operators.CompareString(dataRow2["TABLE_SCHEMA"].ToString(), "dbo", true) != 0)
					{
						IL_212:
						num2 = 29;
						text2 = string.Concat(new string[]
						{
							"[",
							dataRow2["TABLE_SCHEMA"].ToString(),
							"].[",
							text2,
							"]"
						});
					}
					IL_253:
					num2 = 30;
					if (!O__OO0__O.O0O0.o_..Contains(text2))
					{
						IL_264:
						num2 = 32;
						if (this.o_.oo_o. == O00O0_oo_.O_._0o_Oo0.())
						{
							IL_274:
							num2 = 33;
							if (text2.StartsWith("~TMPCLP", StringComparison.CurrentCultureIgnoreCase))
							{
								IL_286:
								num2 = 34;
								text2 = text2.Substring(7);
							}
						}
						IL_293:
						num2 = 35;
						text = text + "|" + text2;
					}
					IL_2A4:
					num2 = 36;
				}
				IL_2B8:
				num2 = 37;
				this.o_.oo_o..Close();
				goto IL_2ED;
				IL_2C8:
				num2 = 39;
				List<string> list = this.o_.oo_o..o_oo0O.0.();
				IL_2D8:
				num2 = 40;
				text = string.Join("|", list.ToArray());
				IL_2ED:
				num2 = 41;
				text = text.Trim(new char[]
				{
					'|'
				});
				IL_302:
				num2 = 42;
				this.O._OOooO0ooo_O.().Cols[0].ComboList = text;
				IL_31C:
				num2 = 43;
				this.O._OOooO0ooo_O.().Cols[2].ComboList = text;
				IL_336:
				goto IL_438;
				IL_33B:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_3F9:
				goto IL_42D;
				IL_3FB:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_40B:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_3FB;
			}
			IL_42D:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_438:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x000B5B50 File Offset: 0x000B3D50
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.O._OOooO0ooo_O.();
			if (c1FlexGrid.Col == 2 && Operators.CompareString(c1FlexGrid.GetDataDisplay(A_1.Row, 4), "", true) == 0)
			{
				c1FlexGrid.SetData(c1FlexGrid.Row, 4, "内连接");
			}
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x000B5B9C File Offset: 0x000B3D9C
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			string dataDisplay;
			if (A_1.Col == 1)
			{
				dataDisplay = this.O._OOooO0ooo_O.().GetDataDisplay(A_1.Row, 0);
			}
			else
			{
				if (A_1.Col != 3)
				{
					return;
				}
				dataDisplay = this.O._OOooO0ooo_O.().GetDataDisplay(A_1.Row, 2);
			}
			if (Operators.CompareString(dataDisplay, "", true) != 0)
			{
				List<string> list = this.o00o0_O0__.0.(dataDisplay);
				OoO0OO ooO0OO = (OoO0OO)this.O._OOooO0ooo_O.().Cols[A_1.Col].Editor;
				ooO0OO.o_o.0OO___oo.().Clear();
				ooO0OO.o_o.0OO___oo.().AddRange(list.ToArray());
				ooO0OO.o_o.0OO___oo.(false);
			}
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x000B5C3C File Offset: 0x000B3E3C
		private List<string> <<EMPTY_NAME>>(string A_0)
		{
			int num;
			List<string> result;
			int num4;
			object obj3;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (!this.o_.oo_o..ContainsKey(this.O._OOooO0ooo_O.().Text + "," + A_0))
				{
					goto IL_55;
				}
				IL_2C:
				num2 = 3;
				result = this.o_.oo_o.[this.O._OOooO0ooo_O.().Text + "," + A_0];
				goto IL_28D;
				IL_55:
				num2 = 4;
				if ((this.o_.oo_o. == null || !O__OO0__O.OO_.0oo00Oo0O_.(this.o_.oo_o.)) && (this.o_.oo_o. == null || this.o_.oo_o..Oo.o00. != DataServerTypeEnum.Oracle))
				{
					goto IL_D4;
				}
				IL_82:
				num2 = 5;
				string[] array = A_0.Split(new char[]
				{
					'"',
					'.'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_9D:
				num2 = 6;
				string text = string.Concat(new string[]
				{
					"select column_name from all_tab_columns Where table_name = '",
					array[1],
					"' And owner = '",
					array[0],
					"'"
				});
				goto IL_120;
				IL_D4:
				num2 = 8;
				text = "Select * from " + OooOOoOOo.OoO.0OO00_o.(A_0);
				IL_E8:
				num2 = 9;
				if (this.o_.oo_o. == null)
				{
					goto IL_108;
				}
				IL_F3:
				num2 = 10;
				text = OooOOoOOo.OoO_0_OoO_._.(this.o_.oo_o., text, false);
				goto IL_120;
				IL_108:
				num2 = 12;
				text = OooOOoOOo.OoO_0_OoO_._.(this.o_.oo_o..Oo.o00., text, false);
				IL_120:
				num2 = 13;
				DataTable dataTable = new DataTable();
				IL_12A:
				num2 = 14;
				List<string> list = new List<string>();
				IL_134:
				num2 = 15;
				if (this.o_.oo_o. == null)
				{
					goto IL_17E;
				}
				IL_13F:
				num2 = 16;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text, this.o_.oo_o.);
				IL_151:
				num2 = 17;
				oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
				IL_15F:
				num2 = 18;
				if (!O__OO0__O.OO_.0oo00Oo0O_.(this.o_.oo_o.))
				{
					goto IL_191;
				}
				IL_16F:
				num2 = 19;
				oleDbDataAdapter.Fill(dataTable);
				goto IL_191;
				IL_17E:
				num2 = 21;
				dataTable = this.o_.oo_o..o.00_0o.(text, true);
				IL_191:
				num2 = 22;
				if (this.o_.oo_o. == null || !O__OO0__O.OO_.0oo00Oo0O_.(this.o_.oo_o.))
				{
					goto IL_20B;
				}
				IL_1A9:
				num2 = 23;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow = (DataRow)obj;
					IL_1CA:
					num2 = 24;
					list.Add(dataRow["COLUMN_NAME"].ToString());
					IL_1E5:
					num2 = 25;
				}
				IL_1F1:
				num2 = 26;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
					goto IL_261;
				}
				goto IL_261;
				IL_20B:
				num2 = 28;
				IEnumerator enumerator2 = dataTable.Columns.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					DataColumn dataColumn = (DataColumn)obj2;
					IL_22C:
					num2 = 29;
					list.Add(dataColumn.ColumnName);
					IL_23D:
					num2 = 30;
				}
				IL_249:
				num2 = 31;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
				IL_261:
				num2 = 32;
				this.o_.oo_o.[this.O._OOooO0ooo_O.().Text + "," + A_0] = list;
				IL_287:
				num2 = 33;
				result = list;
				IL_28D:
				goto IL_367;
				IL_292:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_328:
				goto IL_35C;
				IL_32A:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_33A:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_32A;
			}
			IL_35C:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_367:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x000B5FD8 File Offset: 0x000B41D8
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (this.O._OOooO0ooo_O.().Editor is OoO0OO)
			{
				OoO0OO ooO0OO = (OoO0OO)this.O._OOooO0ooo_O.().Editor;
				if (ooO0OO.O.0oO0_o_o_.() == 0)
				{
					ooO0OO.o._O.(15);
				}
				ooO0OO.Value = RuntimeHelpers.GetObjectValue(this.O._OOooO0ooo_O.().GetData(A_1.Row, A_1.Col));
			}
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x000B603C File Offset: 0x000B423C
		public af(DataRow A_0)
		{
			base.Load += this.OoO0.O.;
			base.FormClosed += this.oOO._O__0.;
			this.o_.oo_o. = null;
			this.o_.oo_o. = null;
			this.o_.oo_o. = new o\u3002\u3000\u3002\u3002\u30020_\u3002();
			this.o_.oo_o. = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			this.o._o00o_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			foreach (C1FlexGrid c1FlexGrid in new C1FlexGrid[]
			{
				this.O._OOooO0ooo_O.(),
				this.oO00o_0O__.0_0.()
			})
			{
				c1FlexGrid.Styles.SelectedColumnHeader.Clear();
				c1FlexGrid.Styles.Alternate.Clear();
				c1FlexGrid.Styles.Focus.Clear();
				c1FlexGrid.Styles.Focus.MergeWith(c1FlexGrid.Styles.Normal);
				c1FlexGrid.FocusRect = FocusRectEnum.Solid;
				c1FlexGrid.AllowSorting = AllowSortingEnum.None;
			}
			this.o_.oo_o. = A_0;
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x000B6144 File Offset: 0x000B4344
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
				this.o_.oo_o..O00.o_OO_o0.().Nodes.Clear();
				IL_1E:
				num2 = 3;
				List<string> list = new List<string>();
				IL_26:
				num2 = 4;
				int num3 = this.O._OOooO0ooo_O.().Rows.Count - 1;
				for (int i = 1; i <= num3; i++)
				{
					IL_44:
					num2 = 5;
					string dataDisplay = this.O._OOooO0ooo_O.().GetDataDisplay(i, 0);
					IL_56:
					num2 = 6;
					if (Operators.CompareString(dataDisplay, "", true) > 0 && !list.Contains(dataDisplay))
					{
						IL_72:
						num2 = 7;
						list.Add(dataDisplay);
					}
					IL_7C:
					num2 = 8;
					dataDisplay = this.O._OOooO0ooo_O.().GetDataDisplay(i, 2);
					IL_8E:
					num2 = 9;
					if (Operators.CompareString(dataDisplay, "", true) > 0 && !list.Contains(dataDisplay))
					{
						IL_AB:
						num2 = 10;
						list.Add(dataDisplay);
					}
					IL_B6:
					num2 = 11;
					this.oO00o_0O__.0_0.().Cols[0].ComboList = string.Join("|", list.ToArray());
					IL_DF:
					num2 = 12;
				}
				IL_F1:
				num2 = 13;
				List<string>.Enumerator enumerator = list.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text = enumerator.Current;
					IL_107:
					num2 = 14;
					TreeNode treeNode = this.o_.oo_o..O00.o_OO_o0.().Nodes.Add(text, text);
					IL_125:
					num2 = 15;
					List<string> list2 = this.o00o0_O0__.0.(text);
					IL_132:
					num2 = 16;
					List<string>.Enumerator enumerator2 = list2.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						string text2 = enumerator2.Current;
						IL_149:
						num2 = 17;
						treeNode.Nodes.Add(text2, text2);
						IL_15D:
						num2 = 18;
					}
					IL_169:
					num2 = 19;
					((IDisposable)enumerator2).Dispose();
					IL_179:
					num2 = 20;
				}
				IL_188:
				num2 = 21;
				((IDisposable)enumerator).Dispose();
				IL_198:
				goto IL_242;
				IL_19D:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_203:
				goto IL_237;
				IL_205:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_215:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_205;
			}
			IL_237:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_242:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x000B63B8 File Offset: 0x000B45B8
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			int num;
			int num5;
			object obj8;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (A_1.Col != 0)
				{
					goto IL_43D;
				}
				IL_14:
				num2 = 3;
				string dataDisplay = this.oO00o_0O__.0_0.().GetDataDisplay(A_1.Row, A_1.Col);
				IL_2E:
				num2 = 4;
				string[] array = dataDisplay.Split(new char[]
				{
					','
				});
				IL_43:
				num2 = 5;
				TreeView treeView = this.o_.oo_o..O00.o_OO_o0.();
				IL_52:
				num2 = 6;
				this.o_.oo_o..O00.o_OO_o0. = false;
				IL_60:
				num2 = 7;
				IEnumerator enumerator = treeView.Nodes.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					TreeNode treeNode = (TreeNode)obj;
					IL_80:
					num2 = 8;
					treeNode.Checked = false;
					IL_8A:
					num2 = 9;
					IEnumerator enumerator2 = treeNode.Nodes.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						TreeNode treeNode2 = (TreeNode)obj2;
						IL_AB:
						num2 = 10;
						treeNode2.Checked = false;
						IL_B6:
						num2 = 11;
					}
					IL_C2:
					num2 = 12;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
					IL_DA:
					num2 = 13;
				}
				IL_E6:
				num2 = 14;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_FE:
				num2 = 15;
				foreach (string text in array)
				{
					IL_114:
					num2 = 16;
					if (text.IndexOf("].[") < 0)
					{
						IL_126:
						num2 = 17;
						text = text.Trim(new char[]
						{
							'[',
							']',
							' '
						});
					}
					IL_143:
					num2 = 18;
					if (text.EndsWith(".*"))
					{
						IL_157:
						num2 = 19;
						text = text.Substring(0, text.Length - 2).Trim(new char[]
						{
							'{',
							'}'
						}).Trim();
						IL_187:
						num2 = 20;
						IEnumerator enumerator3 = treeView.Nodes.GetEnumerator();
						while (enumerator3.MoveNext())
						{
							object obj3 = enumerator3.Current;
							TreeNode treeNode3 = (TreeNode)obj3;
							IL_1A8:
							num2 = 21;
							if (Operators.CompareString(treeNode3.Name, text, true) == 0)
							{
								IL_1BC:
								num2 = 22;
								treeNode3.Checked = true;
								break;
							}
							IL_1C9:
							num2 = 24;
						}
						IL_1D5:
						num2 = 25;
						if (enumerator3 is IDisposable)
						{
							(enumerator3 as IDisposable).Dispose();
						}
					}
					else
					{
						IL_1F5:
						num2 = 27;
						if (text.IndexOf('.') > 0)
						{
							IL_207:
							num2 = 28;
							int num3 = text.LastIndexOf(".");
							IL_218:
							num2 = 29;
							string[] array3 = new string[2];
							IL_223:
							num2 = 30;
							array3[0] = text.Substring(0, num3).Trim(new char[]
							{
								'{',
								'}'
							});
							IL_249:
							num2 = 31;
							array3[1] = text.Substring(num3 + 1).Trim(new char[]
							{
								'[',
								']'
							});
							IL_270:
							num2 = 32;
							TreeNode treeNode4 = null;
							IL_276:
							num2 = 33;
							IEnumerator enumerator4 = treeView.Nodes.GetEnumerator();
							while (enumerator4.MoveNext())
							{
								object obj4 = enumerator4.Current;
								TreeNode treeNode5 = (TreeNode)obj4;
								IL_29A:
								num2 = 34;
								if (Operators.CompareString(treeNode5.Name, array3[0], true) == 0)
								{
									IL_2B0:
									num2 = 35;
									IEnumerator enumerator5 = treeNode5.Nodes.GetEnumerator();
									while (enumerator5.MoveNext())
									{
										object obj5 = enumerator5.Current;
										TreeNode treeNode6 = (TreeNode)obj5;
										IL_2D1:
										num2 = 36;
										if (Operators.CompareString(treeNode6.Name, array3[1], true) == 0)
										{
											IL_2E7:
											num2 = 37;
											treeNode4 = treeNode6;
											IL_2EE:
											num2 = 38;
											treeNode6.Checked = true;
											break;
										}
										IL_2FB:
										num2 = 40;
									}
									IL_307:
									num2 = 41;
									if (enumerator5 is IDisposable)
									{
										(enumerator5 as IDisposable).Dispose();
									}
								}
								IL_31F:
								num2 = 42;
								if (treeNode4 != null)
								{
									break;
								}
								IL_326:
								num2 = 44;
							}
							IL_335:
							num2 = 45;
							if (enumerator4 is IDisposable)
							{
								(enumerator4 as IDisposable).Dispose();
							}
						}
						else
						{
							IL_355:
							num2 = 47;
							TreeNode treeNode7 = null;
							IL_35B:
							num2 = 48;
							IEnumerator enumerator6 = treeView.Nodes.GetEnumerator();
							while (enumerator6.MoveNext())
							{
								object obj6 = enumerator6.Current;
								TreeNode treeNode8 = (TreeNode)obj6;
								IL_37F:
								num2 = 49;
								IEnumerator enumerator7 = treeNode8.Nodes.GetEnumerator();
								while (enumerator7.MoveNext())
								{
									object obj7 = enumerator7.Current;
									TreeNode treeNode9 = (TreeNode)obj7;
									IL_3A0:
									num2 = 50;
									if (Operators.CompareString(treeNode9.Name, text, true) == 0)
									{
										IL_3B4:
										num2 = 51;
										treeNode7 = treeNode9;
										IL_3BB:
										num2 = 52;
										treeNode9.Checked = true;
										break;
									}
									IL_3C8:
									num2 = 54;
								}
								IL_3D4:
								num2 = 55;
								if (enumerator7 is IDisposable)
								{
									(enumerator7 as IDisposable).Dispose();
								}
								IL_3EC:
								num2 = 56;
								if (treeNode7 != null)
								{
									break;
								}
								IL_3F3:
								num2 = 58;
							}
							IL_402:
							num2 = 59;
							if (enumerator6 is IDisposable)
							{
								(enumerator6 as IDisposable).Dispose();
							}
						}
					}
					IL_41A:
					num2 = 60;
				}
				IL_42E:
				num2 = 61;
				this.o_.oo_o..O00.o_OO_o0. = true;
				IL_43D:
				goto IL_587;
				IL_442:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_548:
				goto IL_57C;
				IL_54A:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_55A:;
			}
			catch when (endfilter(obj8 is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj9;
				goto IL_54A;
			}
			IL_57C:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_587:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x000B6970 File Offset: 0x000B4B70
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			JoinTableProperty a_ = new JoinTableProperty();
			if (this.oOO._O__0.(a_))
			{
				string value = "{" + O__OO0__O.O.__.(a_, false, '\v', false) + "}";
				DataTable dataTable = new DataTable();
				string text = OooOOoOOo.oooOoo.Oo.(a_);
				HttpClient httpClient = null;
				if (this.o_.oo_o. != null)
				{
					text = OooOOoOOo.OoO_0_OoO_._.(this.o_.oo_o., text, false);
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text, this.o_.oo_o.);
					try
					{
						oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
						if (dataTable.Columns.Count == 0)
						{
							MessageBox.Show("语句执行后没有返回数据！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							return;
						}
						goto IL_100;
					}
					catch (Exception a_2)
					{
						O0_0_O__.o0OOo__._o.(a_2, "");
						return;
					}
				}
				text = OooOOoOOo.OoO_0_OoO_._.(this.o_.oo_o..Oo.o00., text, false);
				dataTable = this.o_.oo_o..o.00_0o.(text, true);
				httpClient = this.o_.oo_o..o_.O0O_O0o0.();
				httpClient.Select = text;
				httpClient.FormData["Action"] = 2.ToString();
				IL_100:
				if (this.o_.oo_o..RowState == DataRowState.Detached)
				{
					o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002("", "");
					o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.oo0OO000OO._.(true);
					if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK)
					{
						string text2 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
						string text3 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
						this.o_.oo_o.["Name"] = text2;
						if (this.O._OOooO0ooo_O.().SelectedIndex > 0)
						{
							this.o_.oo_o.["DataSource"] = this.O._OOooO0ooo_O.().Text;
						}
						this.o_.oo_o.["Property"] = value;
						O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Rows.Add(this.o_.oo_o.);
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
						OooOOo.O0o_ooo.o.(this.o_.oo_o., text, text2, O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, "", true, O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.User, O00O0_oo_.O_._0o_Oo0.(), 30, null, this.O._OOooO0ooo_O.().Text, httpClient);
						OO_00oOO.DataTables[text2].Oo0O._.();
						OO_00oOO.DataTables[text2].Caption = text3;
						OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[text2]);
						Main.O0.oOO00..O.0o_Oo0__.(Conversions.ToString(this.o_.oo_o.["Name"]), true, false);
						Main.O0.oOO00..oO00_.O.().SelectedIndex = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
						if (Operators.CompareString(text3, "", true) > 0 || O00O0_oo_.O__o00o0.Ooo..DevelopByCreater)
						{
							OO_00oOO.DataTables[text2].Developer = OO_00oOO.User.Name;
							OO_00oOO.DataTables[text2].o0O_oO0._.(false);
						}
						O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
					}
				}
				else
				{
					string text4 = Conversions.ToString(this.o_.oo_o.["Name"]);
					if (this.O._OOooO0ooo_O.().SelectedIndex == 0)
					{
						this.o_.oo_o.["DataSource"] = DBNull.Value;
					}
					else
					{
						this.o_.oo_o.["DataSource"] = this.O._OOooO0ooo_O.().Text;
					}
					this.o_.oo_o.["Property"] = value;
					OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
					if (OO_00oOO.DataTables.Contains(text4))
					{
						OooOOoOOo.o__o0__O_0O.0_.(this.o_.oo_o., OO_00oOO.Tables[text4]);
					}
					else
					{
						OooOOo.O0o_ooo.o.(this.o_.oo_o., text, text4, O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, "", true, O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.User, O00O0_oo_.O_._0o_Oo0.(), 30, null, this.O._OOooO0ooo_O.().Text, httpClient);
						OO_00oOO.DataTables[text4].Oo0O._.();
						OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[text4]);
						Main.O0.oOO00..O.0o_Oo0__.(Conversions.ToString(this.o_.oo_o.["Name"]), true, true);
						Main.O0.oOO00..oO00_.O.().SelectedIndex = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
					}
				}
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x000B6DD4 File Offset: 0x000B4FD4
		private bool <<EMPTY_NAME>>(JoinTableProperty A_0)
		{
			int num;
			bool result;
			int num6;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				C1FlexGrid c1FlexGrid = this.O._OOooO0ooo_O.();
				IL_11:
				num2 = 3;
				if (Operators.CompareString(c1FlexGrid.GetDataDisplay(1, 0), "", true) <= 0)
				{
					goto IL_3D;
				}
				IL_2A:
				num2 = 4;
				A_0.BaseTable = c1FlexGrid.GetDataDisplay(1, 0);
				IL_53:
				num2 = 8;
				string text = "";
				IL_5C:
				num2 = 9;
				int @fixed = c1FlexGrid.Rows.Fixed;
				int num3 = c1FlexGrid.Rows.Count - 1;
				for (int i = @fixed; i <= num3; i++)
				{
					IL_82:
					num2 = 10;
					if (Operators.CompareString(c1FlexGrid.GetDataDisplay(i, 0), "", true) > 0 && Operators.CompareString(c1FlexGrid.GetDataDisplay(i, 1), "", true) > 0 && Operators.CompareString(c1FlexGrid.GetDataDisplay(i, 2), "", true) > 0 && Operators.CompareString(c1FlexGrid.GetDataDisplay(i, 3), "", true) > 0)
					{
						IL_F1:
						num2 = 11;
						JoinModeEnum joinModeEnum = JoinModeEnum.Inner;
						IL_F7:
						num2 = 12;
						text = string.Concat(new string[]
						{
							text,
							c1FlexGrid.GetDataDisplay(i, 0),
							"\t",
							c1FlexGrid.GetDataDisplay(i, 1),
							"\t",
							c1FlexGrid.GetDataDisplay(i, 2),
							"\t",
							c1FlexGrid.GetDataDisplay(i, 3),
							"\t"
						});
						IL_161:
						num2 = 13;
						string dataDisplay = c1FlexGrid.GetDataDisplay(i, 4);
						IL_170:
						num2 = 15;
						if (Operators.CompareString(dataDisplay, "左连接", true) == 0)
						{
							IL_182:
							num2 = 16;
							joinModeEnum = JoinModeEnum.Left;
						}
						else
						{
							IL_18A:
							num2 = 18;
							if (Operators.CompareString(dataDisplay, "右连接", true) == 0)
							{
								IL_19C:
								num2 = 19;
								joinModeEnum = JoinModeEnum.Right;
							}
						}
						IL_1A2:
						num2 = 20;
						text = text + Enum.GetName(typeof(JoinModeEnum), joinModeEnum) + "\n";
					}
					IL_1C9:
					num2 = 21;
				}
				IL_1DB:
				num2 = 22;
				A_0.LinkTables = text.Trim(new char[]
				{
					'\n'
				});
				IL_1F6:
				c1FlexGrid = null;
				IL_1F9:
				num2 = 24;
				C1FlexGrid c1FlexGrid2 = this.oO00o_0O__.0_0.();
				IL_204:
				num2 = 25;
				string text2 = "";
				IL_20E:
				num2 = 26;
				if (Operators.CompareString(c1FlexGrid2.GetDataDisplay(1, 0), "", true) != 0)
				{
					goto IL_23F;
				}
				IL_227:
				num2 = 27;
				MessageBox.Show("至少要指定一列！");
				IL_235:
				num2 = 28;
				result = false;
				goto IL_39C;
				IL_23F:
				num2 = 29;
				int fixed2 = c1FlexGrid2.Rows.Fixed;
				int num4 = c1FlexGrid2.Rows.Count - 1;
				for (int j = fixed2; j <= num4; j++)
				{
					IL_265:
					num2 = 30;
					if (Operators.CompareString(c1FlexGrid2.GetDataDisplay(j, 0), "", true) > 0)
					{
						IL_283:
						num2 = 31;
						Operators.CompareString(c1FlexGrid2.GetDataDisplay(j, 1), "", true);
						IL_29E:
						num2 = 32;
						text2 = text2 + c1FlexGrid2.GetDataDisplay(j, 0) + "\t" + c1FlexGrid2.GetDataDisplay(j, 1);
						IL_2C3:
						num2 = 33;
						if (c1FlexGrid2.GetCellCheck(j, 2) == CheckEnum.Checked)
						{
							IL_2D3:
							num2 = 34;
							text2 += "\t1";
						}
						else
						{
							IL_2E6:
							num2 = 36;
							text2 += "\t0";
						}
						IL_2F7:
						num2 = 37;
						text2 += "\n";
					}
					IL_308:
					num2 = 38;
				}
				IL_31A:
				num2 = 39;
				A_0.Columns = text2.Trim(new char[]
				{
					'\n'
				});
				IL_335:
				c1FlexGrid2 = null;
				IL_338:
				num2 = 41;
				A_0.Filter = this.o00o0_O0__.0.().Text.Trim();
				IL_351:
				num2 = 42;
				A_0.Order = this.Oo.Oo_0.().Text.Trim();
				IL_36A:
				num2 = 43;
				A_0.Top = this.oOO0Oo.__.().Text.Trim();
				IL_383:
				num2 = 44;
				A_0.Distinct = this.oO00o_0O__.0_0.().Checked;
				IL_397:
				num2 = 45;
				result = true;
				goto IL_39C;
				IL_3D:
				num2 = 6;
				MessageBox.Show("至少要指定一个表！");
				IL_4A:
				num2 = 7;
				result = false;
				IL_39C:
				goto IL_4A6;
				IL_3A1:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_467:
				goto IL_49B;
				IL_469:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_479:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_469;
			}
			IL_49B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_4A6:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x000B72AC File Offset: 0x000B54AC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			JoinTableProperty a_ = new JoinTableProperty();
			if (this.oOO._O__0.(a_))
			{
				string a_2 = OooOOoOOo.oooOoo.Oo.(a_);
				new O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000(this.o_.oo_o., a_2, this.o_.oo_o.).ShowDialog();
			}
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x000B72E8 File Offset: 0x000B54E8
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = (C1FlexGrid)A_0;
			if (A_1.Control)
			{
				if (A_1.KeyCode == Keys.D)
				{
					if (c1FlexGrid.Row < c1FlexGrid.Rows.Count - 2)
					{
						c1FlexGrid.Rows[c1FlexGrid.Row].Move(c1FlexGrid.Row + 1);
						return;
					}
				}
				else if (A_1.KeyCode == Keys.U && c1FlexGrid.Row < c1FlexGrid.Rows.Count - 1 && c1FlexGrid.Row > 1)
				{
					c1FlexGrid.Rows[c1FlexGrid.Row].Move(c1FlexGrid.Row - 1);
				}
			}
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x000B738B File Offset: 0x000B558B
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x000B7393 File Offset: 0x000B5593
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000C1B RID: 3099
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000C1C RID: 3100
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000C1D RID: 3101
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C1E RID: 3102
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04000C1F RID: 3103
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000C20 RID: 3104
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000C21 RID: 3105
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C22 RID: 3106
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000C23 RID: 3107
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000C24 RID: 3108
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04000C25 RID: 3109
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C26 RID: 3110
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000C27 RID: 3111
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000C28 RID: 3112
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C29 RID: 3113
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000C2A RID: 3114
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000C2B RID: 3115
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C2C RID: 3116
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x04000C2D RID: 3117
		private OO00OOO <<EMPTY_NAME>>;

		// Token: 0x04000C2E RID: 3118
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04000C2F RID: 3119
		private o\u3002\u3000\u3002\u3002\u30020_\u3002 <<EMPTY_NAME>>;

		// Token: 0x04000C30 RID: 3120
		private Dictionary<string, List<string>> <<EMPTY_NAME>>;
	}
}
