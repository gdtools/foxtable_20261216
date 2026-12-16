using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
	// Token: 0x020000C6 RID: 198
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class O\u3000\u3000\u3002\u3000\u3002\u3000\u3000\u3000 : Form
	{
		// Token: 0x06000888 RID: 2184 RVA: 0x0003AD3C File Offset: 0x00038F3C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o.oooo. != null)
				{
					this.o.oooo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0003AD7C File Offset: 0x00038F7C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OO0o.Ooo0o_0.(new C1FlexGrid());
			this.O__O__Oo.oOo.(new C1ComboBox());
			this.O0O_.__0_OO.(new C1ComboBox());
			this.oo0_oo._00ooO.(new Label());
			this.O000O.O0oo_O_o.(new Label());
			this.O__O__Oo.oOo.(new C1FlexGrid());
			this.oO0._O.(new Label());
			this.oO.0_.(new Label());
			this.o0oOOO.0oOO_O.(new Label());
			this.OO0o.Ooo0o_0.(new Label());
			this.O0O_.__0_OO.(new C1Button());
			this.O__O__Oo.oOo.(new C1Button());
			this.O__O__Oo.oOo.(new C1CheckBox());
			this.O0O_.__0_OO.(new C1CheckBox());
			((ISupportInitialize)this.OO0_OO.0o.()).BeginInit();
			((ISupportInitialize)this.o0_0_0O.0OO0.()).BeginInit();
			((ISupportInitialize)this.OO0_OO.0o.()).BeginInit();
			((ISupportInitialize)this.o0_0_0O.0OO0.()).BeginInit();
			((ISupportInitialize)this.OO0o.___.()).BeginInit();
			((ISupportInitialize)this.o.__O_ooo00O.()).BeginInit();
			((ISupportInitialize)this.o.__O_ooo00O.()).BeginInit();
			((ISupportInitialize)this.OO0o.___.()).BeginInit();
			base.SuspendLayout();
			this.OO0_OO.0o.().AllowAddNew = true;
			this.OO0_OO.0o.().AllowDelete = true;
			this.OO0_OO.0o.().AutoClipboard = true;
			this.OO0_OO.0o.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.Light3D;
			this.OO0_OO.0o.().ColumnInfo = "2,0,0,20,0,0,Columns:0{Width:261;}\t";
			this.OO0_OO.0o.().ExtendLastCol = true;
			this.OO0_OO.0o.().HighLight = HighLightEnum.WithFocus;
			this.OO0_OO.0o.().Location = new Point(22, 88);
			this.OO0_OO.0o.().Name = "grdRelationCols";
			this.OO0_OO.0o.().Rows.Count = 0;
			this.OO0_OO.0o.().Rows.DefaultSize = 21;
			this.OO0_OO.0o.().Rows.Fixed = 0;
			this.OO0_OO.0o.().Size = new Size(526, 65);
			this.OO0_OO.0o.().TabIndex = 2;
			this.o0_0_0O.0OO0.().AllowSpinLoop = false;
			this.o0_0_0O.0OO0.().Cursor = Cursors.Arrow;
			this.o0_0_0O.0OO0.().DropDownStyle = DropDownStyle.DropDownList;
			this.o0_0_0O.0OO0.().GapHeight = 0;
			this.o0_0_0O.0OO0.().ImagePadding = new Padding(0);
			this.o0_0_0O.0OO0.().ItemsDisplayMember = "";
			this.o0_0_0O.0OO0.().ItemsValueMember = "";
			this.o0_0_0O.0OO0.().Location = new Point(285, 39);
			this.o0_0_0O.0OO0.().Name = "cmbDestinationTable";
			this.o0_0_0O.0OO0.().Size = new Size(263, 19);
			this.o0_0_0O.0OO0.().TabIndex = 1;
			this.o0_0_0O.0OO0.().Tag = null;
			this.OO0_OO.0o.().AllowSpinLoop = false;
			this.OO0_OO.0o.().Cursor = Cursors.Arrow;
			this.OO0_OO.0o.().DropDownStyle = DropDownStyle.DropDownList;
			this.OO0_OO.0o.().GapHeight = 0;
			this.OO0_OO.0o.().ImagePadding = new Padding(0);
			this.OO0_OO.0o.().ItemsDisplayMember = "";
			this.OO0_OO.0o.().ItemsValueMember = "";
			this.OO0_OO.0o.().Location = new Point(22, 39);
			this.OO0_OO.0o.().Name = "cmbSourceTable";
			this.OO0_OO.0o.().Size = new Size(263, 19);
			this.OO0_OO.0o.().TabIndex = 0;
			this.OO0_OO.0o.().Tag = null;
			this.o_O_OO._oO_o_.().AutoSize = true;
			this.o_O_OO._oO_o_.().Location = new Point(283, 18);
			this.o_O_OO._oO_o_.().Name = "Label2";
			this.o_O_OO._oO_o_.().Size = new Size(47, 12);
			this.o_O_OO._oO_o_.().TabIndex = 6;
			this.o_O_OO._oO_o_.().Tag = "子表";
			this.o_O_OO._oO_o_.().Text = "目标表:";
			this.o0_0_0O.0OO0.().AutoSize = true;
			this.o0_0_0O.0OO0.().Location = new Point(22, 18);
			this.o0_0_0O.0OO0.().Name = "Label1";
			this.o0_0_0O.0OO0.().Size = new Size(47, 12);
			this.o0_0_0O.0OO0.().TabIndex = 4;
			this.o0_0_0O.0OO0.().Text = "来源表:";
			this.o0_0_0O.0OO0.().AllowAddNew = true;
			this.o0_0_0O.0OO0.().AllowDelete = true;
			this.o0_0_0O.0OO0.().AutoClipboard = true;
			this.o0_0_0O.0OO0.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.Light3D;
			this.o0_0_0O.0OO0.().ColumnInfo = "2,0,0,20,0,0,Columns:0{Width:261;}\t";
			this.o0_0_0O.0OO0.().ExtendLastCol = true;
			this.o0_0_0O.0OO0.().HighLight = HighLightEnum.WithFocus;
			this.o0_0_0O.0OO0.().Location = new Point(22, 183);
			this.o0_0_0O.0OO0.().Name = "grdDataCols";
			this.o0_0_0O.0OO0.().Rows.Count = 0;
			this.o0_0_0O.0OO0.().Rows.DefaultSize = 21;
			this.o0_0_0O.0OO0.().Rows.Fixed = 0;
			this.o0_0_0O.0OO0.().Size = new Size(526, 149);
			this.o0_0_0O.0OO0.().TabIndex = 3;
			this.O_0oo.0O_0.().AutoSize = true;
			this.O_0oo.0O_0.().Location = new Point(283, 69);
			this.O_0oo.0O_0.().Name = "lblre2";
			this.O_0oo.0O_0.().Size = new Size(47, 12);
			this.O_0oo.0O_0.().TabIndex = 10;
			this.O_0oo.0O_0.().Tag = "子表";
			this.O_0oo.0O_0.().Text = "关联列:";
			this.oO_0.O.().AutoSize = true;
			this.oO_0.O.().Location = new Point(22, 69);
			this.oO_0.O.().Name = "lbre1";
			this.oO_0.O.().Size = new Size(47, 12);
			this.oO_0.O.().TabIndex = 9;
			this.oO_0.O.().Text = "关联列:";
			this.OO0_OO.0o.().AutoSize = true;
			this.OO0_OO.0o.().Location = new Point(283, 164);
			this.OO0_OO.0o.().Name = "Label5";
			this.OO0_OO.0o.().Size = new Size(47, 12);
			this.OO0_OO.0o.().TabIndex = 12;
			this.OO0_OO.0o.().Tag = "子表";
			this.OO0_OO.0o.().Text = "目标列:";
			this.o0o0o__oo.0_.().AutoSize = true;
			this.o0o0o__oo.0_.().Location = new Point(22, 164);
			this.o0o0o__oo.0_.().Name = "Label6";
			this.o0o0o__oo.0_.().Size = new Size(47, 12);
			this.o0o0o__oo.0_.().TabIndex = 11;
			this.o0o0o__oo.0_.().Text = "来源列:";
			this.OO0o.___.().Location = new Point(204, 382);
			this.OO0o.___.().Name = "btnOK";
			this.OO0o.___.().Size = new Size(75, 23);
			this.OO0o.___.().TabIndex = 6;
			this.OO0o.___.().Text = "确定";
			this.OO0o.___.().UseVisualStyleBackColor = true;
			this.o.__O_ooo00O.().DialogResult = DialogResult.Cancel;
			this.o.__O_ooo00O.().Location = new Point(291, 382);
			this.o.__O_ooo00O.().Name = "btnCancel";
			this.o.__O_ooo00O.().Size = new Size(75, 23);
			this.o.__O_ooo00O.().TabIndex = 7;
			this.o.__O_ooo00O.().Text = "取消";
			this.o.__O_ooo00O.().UseVisualStyleBackColor = true;
			this.o.__O_ooo00O.().BorderStyle = BorderStyle.None;
			this.o.__O_ooo00O.().Checked = true;
			this.o.__O_ooo00O.().CheckState = CheckState.Checked;
			this.o.__O_ooo00O.().Location = new Point(164, 338);
			this.o.__O_ooo00O.().Name = "chkAutoAddNew";
			this.o.__O_ooo00O.().Size = new Size(115, 24);
			this.o.__O_ooo00O.().TabIndex = 5;
			this.o.__O_ooo00O.().Text = "自动追加新行";
			this.o.__O_ooo00O.().UseVisualStyleBackColor = true;
			this.o.__O_ooo00O.().Value = true;
			this.OO0o.___.().BorderStyle = BorderStyle.None;
			this.OO0o.___.().Checked = true;
			this.OO0o.___.().CheckState = CheckState.Checked;
			this.OO0o.___.().Location = new Point(24, 338);
			this.OO0o.___.().Name = "chkAutoUpdate";
			this.OO0o.___.().Size = new Size(117, 24);
			this.OO0o.___.().TabIndex = 4;
			this.OO0o.___.().Text = "自动更新数据";
			this.OO0o.___.().UseVisualStyleBackColor = true;
			this.OO0o.___.().Value = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(571, 421);
			base.Controls.Add(this.OO0o.___.());
			base.Controls.Add(this.o.__O_ooo00O.());
			base.Controls.Add(this.o.__O_ooo00O.());
			base.Controls.Add(this.OO0o.___.());
			base.Controls.Add(this.OO0_OO.0o.());
			base.Controls.Add(this.o0o0o__oo.0_.());
			base.Controls.Add(this.O_0oo.0O_0.());
			base.Controls.Add(this.oO_0.O.());
			base.Controls.Add(this.o0_0_0O.0OO0.());
			base.Controls.Add(this.OO0_OO.0o.());
			base.Controls.Add(this.o0_0_0O.0OO0.());
			base.Controls.Add(this.OO0_OO.0o.());
			base.Controls.Add(this.o_O_OO._oO_o_.());
			base.Controls.Add(this.o0_0_0O.0OO0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o_0.0...o";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "批量更新数据";
			((ISupportInitialize)this.OO0_OO.0o.()).EndInit();
			((ISupportInitialize)this.o0_0_0O.0OO0.()).EndInit();
			((ISupportInitialize)this.OO0_OO.0o.()).EndInit();
			((ISupportInitialize)this.o0_0_0O.0OO0.()).EndInit();
			((ISupportInitialize)this.OO0o.___.()).EndInit();
			((ISupportInitialize)this.o.__O_ooo00O.()).EndInit();
			((ISupportInitialize)this.o.__O_ooo00O.()).EndInit();
			((ISupportInitialize)this.OO0o.___.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0003B7F2 File Offset: 0x000399F2
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.o_OO._O0O.;
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0003B7FC File Offset: 0x000399FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.O0O_.__0_OO.);
			C1FlexGrid c1FlexGrid = this.o_OO._O0O.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterEdit -= value;
			}
			this.o_OO._O0O. = A_0;
			c1FlexGrid = this.o_OO._O0O.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterEdit += value;
			}
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0003B83F File Offset: 0x00039A3F
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o_OO._O0O.;
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0003B848 File Offset: 0x00039A48
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.o.__O_ooo00O.);
			C1ComboBox c1ComboBox = this.o_OO._O0O.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o_OO._O0O. = A_0;
			c1ComboBox = this.o_OO._O0O.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0003B88B File Offset: 0x00039A8B
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.oo0O0OO.0.;
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0003B894 File Offset: 0x00039A94
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.oO.O_o00_0_.);
			C1ComboBox c1ComboBox = this.oo0O0OO.0.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.oo0O0OO.0. = A_0;
			c1ComboBox = this.oo0O0OO.0.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0003B8D7 File Offset: 0x00039AD7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_OO._O0O.;
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0003B8DF File Offset: 0x00039ADF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_OO._O0O. = A_0;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0003B8E8 File Offset: 0x00039AE8
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo0O0OO.0.;
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0003B8F0 File Offset: 0x00039AF0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo0O0OO.0. = A_0;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0003B8F9 File Offset: 0x00039AF9
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.oo0O0OO.0.;
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0003B904 File Offset: 0x00039B04
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.O0O_.__0_OO.);
			C1FlexGrid c1FlexGrid = this.oo0O0OO.0.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterEdit -= value;
			}
			this.oo0O0OO.0. = A_0;
			c1FlexGrid = this.oo0O0OO.0.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterEdit += value;
			}
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0003B947 File Offset: 0x00039B47
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OoO0o0.O__.;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0003B94F File Offset: 0x00039B4F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OoO0o0.O__. = A_0;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0003B958 File Offset: 0x00039B58
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0O.0O_O_0.;
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0003B960 File Offset: 0x00039B60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0O.0O_O_0. = A_0;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0003B969 File Offset: 0x00039B69
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo0.O0.;
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0003B971 File Offset: 0x00039B71
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo0.O0. = A_0;
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0003B97A File Offset: 0x00039B7A
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO_o._0.;
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0003B982 File Offset: 0x00039B82
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO_o._0. = A_0;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0003B98B File Offset: 0x00039B8B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO0o.Ooo0o_0.;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0003B994 File Offset: 0x00039B94
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO0o.___.);
			C1Button oo0o.Ooo0o_0. = this.OO0o.Ooo0o_0.;
			if (oo0o.Ooo0o_0. != null)
			{
				oo0o.Ooo0o_0..Click -= value;
			}
			this.OO0o.Ooo0o_0. = A_0;
			oo0o.Ooo0o_0. = this.OO0o.Ooo0o_0.;
			if (oo0o.Ooo0o_0. != null)
			{
				oo0o.Ooo0o_0..Click += value;
			}
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0003B9D7 File Offset: 0x00039BD7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0_oo._00ooO.;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0003B9DF File Offset: 0x00039BDF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oo0_oo._00ooO. = A_0;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0003B9E8 File Offset: 0x00039BE8
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.OO0o.Ooo0o_0.;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0003B9F0 File Offset: 0x00039BF0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.OO0o.Ooo0o_0. = A_0;
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0003B9F9 File Offset: 0x00039BF9
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oo0O0OO.0.;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0003BA01 File Offset: 0x00039C01
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.oo0O0OO.0. = A_0;
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0003BA0C File Offset: 0x00039C0C
		public O\u3000\u3000\u3002\u3000\u3002\u3000\u3000\u3000(bool A_0 = false)
		{
			base.Load += this.o00Oo.OOO__.;
			base.FormClosed += this.OO0o.___.;
			this.O0O_.__0_OO.();
			this.o.oooo. = A_0;
			if (A_0)
			{
				Control[] array = new Control[]
				{
					this.oO_0.O.(),
					this.O_0oo.0O_0.(),
					this.OO0_OO.0o.()
				};
				checked
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i].Visible = false;
					}
				}
				try
				{
					foreach (object obj in base.Controls)
					{
						Control control = (Control)obj;
						if (control.Top > this.OO0_OO.0o.().Top)
						{
							if (control is C1Button)
							{
								control.Top -= 110;
							}
							else
							{
								control.Top -= 95;
							}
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
				base.Height -= 110;
				this.o.__O_ooo00O.().Visible = false;
				this.OO0o.___.().Visible = false;
				this.Text = "批量复制数据";
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0003BB48 File Offset: 0x00039D48
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					if (!dataTable.frd_IsTemporary)
					{
						this.OO0_OO.0o.().Items.Add(dataTable.Name);
						this.o0_0_0O.0OO0.().Items.Add(dataTable.Name);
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
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0003BBD8 File Offset: 0x00039DD8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO0_OO.0o.().SelectedItem != null)
			{
				string a_ = Conversions.ToString(this.OO0_OO.0o.().SelectedItem);
				this.OO0_OO.0o.().Cols[0].ComboList = this.O0O_.__0_OO.(OO_00oOO.DataTables[a_]);
				this.o0_0_0O.0OO0.().Cols[0].ComboList = this.OO0_OO.0o.().Cols[0].ComboList;
				foreach (C1FlexGrid c1FlexGrid in new C1FlexGrid[]
				{
					this.OO0_OO.0o.(),
					this.o0_0_0O.0OO0.()
				})
				{
					int num = c1FlexGrid.Rows.Count - 1;
					for (int j = 0; j <= num; j++)
					{
						if (Operators.CompareString(Conversions.ToString(c1FlexGrid[j, 0]), "", true) > 0 && !OO_00oOO.DataTables[Conversions.ToString(this.OO0_OO.0o.().SelectedItem)].DataCols.Contains(Conversions.ToString(c1FlexGrid[j, 0])))
						{
							c1FlexGrid[j, 0] = "";
						}
					}
				}
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0003BD08 File Offset: 0x00039F08
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0_0_0O.0OO0.().SelectedItem != null)
			{
				this.OO0_OO.0o.().Cols[1].ComboList = this.O0O_.__0_OO.(OO_00oOO.DataTables[Conversions.ToString(this.o0_0_0O.0OO0.().SelectedItem)]);
				this.o0_0_0O.0OO0.().Cols[1].ComboList = this.OO0_OO.0o.().Cols[1].ComboList;
				foreach (C1FlexGrid c1FlexGrid in new C1FlexGrid[]
				{
					this.OO0_OO.0o.(),
					this.o0_0_0O.0OO0.()
				})
				{
					int num = c1FlexGrid.Rows.Count - 1;
					for (int j = 0; j <= num; j++)
					{
						if (Operators.CompareString(Conversions.ToString(c1FlexGrid[j, 1]), "", true) > 0 && !OO_00oOO.DataTables[Conversions.ToString(this.o0_0_0O.0OO0.().SelectedItem)].DataCols.Contains(Conversions.ToString(c1FlexGrid[j, 1])))
						{
							c1FlexGrid[j, 1] = "";
						}
					}
				}
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0003BE34 File Offset: 0x0003A034
		private string <<EMPTY_NAME>>(DataTable A_0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				foreach (DataCol dataCol in A_0.DataCols)
				{
					if (!dataCol.IsTemporary)
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append("|");
						}
						stringBuilder.Append(dataCol.Name);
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
			return stringBuilder.ToString();
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0003BEB0 File Offset: 0x0003A0B0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO0_OO.0o.().SelectedItem != null && this.o0_0_0O.0OO0.().SelectedItem != null)
			{
				string a_ = this.OO0_OO.0o.().SelectedItem.ToString();
				string a_2 = this.o0_0_0O.0OO0.().SelectedItem.ToString();
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				List<string> list3 = new List<string>();
				List<string> list4 = new List<string>();
				int num = this.OO0_OO.0o.().Rows.Count - 2;
				for (int i = 0; i <= num; i++)
				{
					if (this.OO0_OO.0o.().GetData(i, 0) != null && this.OO0_OO.0o.().GetData(i, 1) != null)
					{
						list.Add(this.OO0_OO.0o.().GetData(i, 0).ToString());
						list2.Add(this.OO0_OO.0o.().GetData(i, 1).ToString());
					}
				}
				int num2 = this.o0_0_0O.0OO0.().Rows.Count - 2;
				for (int j = 0; j <= num2; j++)
				{
					if (this.o0_0_0O.0OO0.().GetData(j, 0) != null && this.o0_0_0O.0OO0.().GetData(j, 1) != null)
					{
						string item = this.o0_0_0O.0OO0.().GetData(j, 0).ToString();
						string item2 = this.o0_0_0O.0OO0.().GetData(j, 1).ToString();
						if (!list.Contains(item) && !list2.Contains(item2))
						{
							list3.Add(item);
							list4.Add(item2);
						}
					}
				}
				if ((list.Count != 0 || this.o.oooo.) && list3.Count != 0)
				{
					if (this.o.oooo.)
					{
						DataView dataView = new DataView(OO_00oOO.DataTables[a_].BaseTable, OO_00oOO.Tables[a_].Filter, "", DataViewRowState.CurrentRows);
						DataTable dataTable = OO_00oOO.DataTables[a_2].BaseTable;
						int num3 = dataView.Count - 1;
						for (int k = 0; k <= num3; k++)
						{
							DataRow dataRow = dataTable.NewRow();
							int num4 = list4.Count - 1;
							for (int l = 0; l <= num4; l++)
							{
								dataRow[list4[l]] = RuntimeHelpers.GetObjectValue(dataView[k][list3[l]]);
							}
							dataTable.Rows.Add(dataRow);
						}
					}
					else
					{
						DataView dataView2 = new DataView(OO_00oOO.DataTables[a_].BaseTable, OO_00oOO.Tables[a_].Filter, string.Join(",", list), DataViewRowState.CurrentRows);
						DataView dataView3 = new DataView(OO_00oOO.DataTables[a_2].BaseTable, "", string.Join(",", list2), DataViewRowState.CurrentRows);
						object[] array = new object[list.Count - 1 + 1];
						object[] array2 = new object[list.Count - 1 + 1];
						int num5 = dataView2.Count - 1;
						int m = 0;
						while (m <= num5)
						{
							int num6 = array.Length - 1;
							for (int n = 0; n <= num6; n++)
							{
								array[n] = RuntimeHelpers.GetObjectValue(dataView2[m][list[n]]);
							}
							if (m <= 0)
							{
								goto IL_366;
							}
							bool flag = true;
							int num7 = array.Length - 1;
							for (int num8 = 0; num8 <= num7; num8++)
							{
								if (Operators.CompareString(array[num8].ToString(), array2[num8].ToString(), true) != 0)
								{
									flag = false;
									break;
								}
							}
							if (!flag)
							{
								goto IL_366;
							}
							IL_46D:
							m++;
							continue;
							IL_366:
							DataRowView[] array3 = dataView3.FindRows(array);
							if (!this.OO0o.___.().Checked && array3.Length > 0)
							{
								array3 = new DataRowView[0];
							}
							else if (array3.Length == 0 && this.o.__O_ooo00O.().Checked)
							{
								DataRowView dataRowView = dataView3.AddNew();
								int num9 = list2.Count - 1;
								for (int num10 = 0; num10 <= num9; num10++)
								{
									dataRowView[list2[num10]] = RuntimeHelpers.GetObjectValue(array[num10]);
								}
								dataRowView.EndEdit();
								array3 = new DataRowView[]
								{
									dataRowView
								};
							}
							foreach (DataRowView dataRowView2 in array3)
							{
								int num12 = list4.Count - 1;
								for (int num13 = 0; num13 <= num12; num13++)
								{
									dataRowView2[list4[num13]] = RuntimeHelpers.GetObjectValue(dataView2[m][list3[num13]]);
								}
								dataRowView2.EndEdit();
							}
							Array.Copy(array, array2, array.Length);
							goto IL_46D;
						}
					}
					base.DialogResult = DialogResult.OK;
				}
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0003C340 File Offset: 0x0003A540
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (this.OO0_OO.0o.().SelectedItem != null && this.o0_0_0O.0OO0.().SelectedItem != null)
			{
				this.OO0_OO.0o.().SelectedItem.ToString();
				string a_ = this.o0_0_0O.0OO0.().SelectedItem.ToString();
				if (A_1.Col == 0)
				{
					C1FlexGrid c1FlexGrid = (C1FlexGrid)A_0;
					string text = c1FlexGrid.GetData(A_1.Row, 0).ToString();
					if (OO_00oOO.DataTables[a_].BaseTable.Columns.Contains(text))
					{
						c1FlexGrid[A_1.Row, 1] = text;
					}
				}
			}
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0003C3D6 File Offset: 0x0003A5D6
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040002F4 RID: 756
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040002F5 RID: 757
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040002F6 RID: 758
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040002F7 RID: 759
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040002F8 RID: 760
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040002F9 RID: 761
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040002FA RID: 762
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040002FB RID: 763
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040002FC RID: 764
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040002FD RID: 765
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040002FE RID: 766
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040002FF RID: 767
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000300 RID: 768
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000301 RID: 769
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000302 RID: 770
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000303 RID: 771
		private bool <<EMPTY_NAME>>;
	}
}
