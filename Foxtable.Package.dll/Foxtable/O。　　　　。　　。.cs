using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000D3 RID: 211
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002 : Form
	{
		// Token: 0x06000B03 RID: 2819 RVA: 0x0004F0C4 File Offset: 0x0004D2C4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OoO.O_o0_ooOO0. != null)
				{
					this.OoO.O_o0_ooOO0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0004F104 File Offset: 0x0004D304
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O_o0O0oo__o_.0.(new PropertyGrid());
			this.oo.00_O0o.(new C1Button());
			this.O__O.O.(new C1Button());
			this.O_o0O0oo__o_.0.(new C1Button());
			((ISupportInitialize)this.o0O___o_.o.()).BeginInit();
			((ISupportInitialize)this.oo_.OOo_O_oOoO.()).BeginInit();
			((ISupportInitialize)this.o_._oO0.()).BeginInit();
			base.SuspendLayout();
			this.O_o0O0oo__o_.0.().Location = new Point(12, 13);
			this.O_o0O0oo__o_.0.().Name = "PropertyGrid1";
			this.O_o0O0oo__o_.0.().Size = new Size(388, 388);
			this.O_o0O0oo__o_.0.().TabIndex = 0;
			this.O_o0O0oo__o_.0.().ToolbarVisible = false;
			this.o0O___o_.o.().Location = new Point(224, 420);
			this.o0O___o_.o.().Name = "C1Button1";
			this.o0O___o_.o.().Size = new Size(85, 25);
			this.o0O___o_.o.().TabIndex = 1;
			this.o0O___o_.o.().Text = "确定";
			this.o0O___o_.o.().UseVisualStyleBackColor = true;
			this.oo_.OOo_O_oOoO.().Location = new Point(315, 420);
			this.oo_.OOo_O_oOoO.().Name = "btnCancel";
			this.oo_.OOo_O_oOoO.().Size = new Size(85, 25);
			this.oo_.OOo_O_oOoO.().TabIndex = 2;
			this.oo_.OOo_O_oOoO.().Text = "取消";
			this.oo_.OOo_O_oOoO.().UseVisualStyleBackColor = true;
			this.o_._oO0.().Location = new Point(12, 420);
			this.o_._oO0.().Name = "btnRestore";
			this.o_._oO0.().Size = new Size(113, 25);
			this.o_._oO0.().TabIndex = 3;
			this.o_._oO0.().Text = "还原初始值";
			this.o_._oO0.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(412, 457);
			base.Controls.Add(this.o_._oO0.());
			base.Controls.Add(this.oo_.OOo_O_oOoO.());
			base.Controls.Add(this.o0O___o_.o.());
			base.Controls.Add(this.O_o0O0oo__o_.0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oO...o..";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "环境选项";
			((ISupportInitialize)this.o0O___o_.o.()).EndInit();
			((ISupportInitialize)this.oo_.OOo_O_oOoO.()).EndInit();
			((ISupportInitialize)this.o_._oO0.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0004F3BF File Offset: 0x0004D5BF
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.OoO.O_o0_ooOO0.;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0004F3C8 File Offset: 0x0004D5C8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.O_o0O0oo__o_.0.);
			PropertyGrid ooO.O_o0_ooOO0. = this.OoO.O_o0_ooOO0.;
			if (ooO.O_o0_ooOO0. != null)
			{
				ooO.O_o0_ooOO0..PropertyValueChanged -= value;
			}
			this.OoO.O_o0_ooOO0. = A_0;
			ooO.O_o0_ooOO0. = this.OoO.O_o0_ooOO0.;
			if (ooO.O_o0_ooOO0. != null)
			{
				ooO.O_o0_ooOO0..PropertyValueChanged += value;
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0004F40B File Offset: 0x0004D60B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_o0O0oo__o_.0.;
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0004F414 File Offset: 0x0004D614
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_._oO0.);
			C1Button o_o0O0oo__o_.0. = this.O_o0O0oo__o_.0.;
			if (o_o0O0oo__o_.0. != null)
			{
				o_o0O0oo__o_.0..Click -= value;
			}
			this.O_o0O0oo__o_.0. = A_0;
			o_o0O0oo__o_.0. = this.O_o0O0oo__o_.0.;
			if (o_o0O0oo__o_.0. != null)
			{
				o_o0O0oo__o_.0..Click += value;
			}
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0004F457 File Offset: 0x0004D657
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__O.O.;
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0004F460 File Offset: 0x0004D660
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo_.OOo_O_oOoO.);
			C1Button o__O.O. = this.O__O.O.;
			if (o__O.O. != null)
			{
				o__O.O..Click -= value;
			}
			this.O__O.O. = A_0;
			o__O.O. = this.O__O.O.;
			if (o__O.O. != null)
			{
				o__O.O..Click += value;
			}
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0004F4A3 File Offset: 0x0004D6A3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo.00_O0o.;
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0004F4AC File Offset: 0x0004D6AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0O___o_.o.);
			C1Button c1Button = this.oo.00_O0o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo.00_O0o. = A_0;
			c1Button = this.oo.00_O0o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0004F4F0 File Offset: 0x0004D6F0
		public O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002()
		{
			base.FormClosed += this.o0O___o_.o.;
			this.Ooo.OOOOoo. = new o_o0OOOOo00oO();
			this.OoO.O_o0_ooOO0. = O00O0_oo_.OoOO.o_0O.;
			this.Oo___0._o0. = O00O0_oo_.O00._.;
			this.ooOoO0o._. = O00O0_oo_.o0__.OO0_0.;
			this.o0.OO. = O00O0_oo_.O0o.oo_OO0.;
			this.OoO.O_o0_ooOO0. = O00O0_oo_.o0_0.0.;
			this.Oo___0._o0. = O00O0_oo_.O00._.;
			this.OoO.O_o0_ooOO0. = O00O0_oo_.O__o00o0.Ooo.;
			this.Oo___0._o0. = O00O0_oo_.o0_0.0.;
			this.O_o0O0oo__o_.0.();
			this.O_o0O0oo__o_.0.().SelectedObject = new Oo0000O_oO0(this.Ooo.OOOOoo., new string[0], false, false);
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0004F5B4 File Offset: 0x0004D7B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(O00O0_oo_.o0__.OO0_0., this.ooOoO0o._., true) != 0)
			{
				O00O0_oo_.o0__.OO0_0. = this.ooOoO0o._.;
				Main.O0.oOO00..o0O._0OoOoOo.(O00O0_oo_.O__o00o0.Ooo..RibbonTheme);
			}
			if (Operators.CompareString(O00O0_oo_.OoOO.o_0O., this.OoO.O_o0_ooOO0., true) != 0 || O00O0_oo_.O00._. != this.Oo___0._o0. || O00O0_oo_.O__o00o0.Ooo. != this.OoO.O_o0_ooOO0. || O00O0_oo_.o0_0.0. != this.Oo___0._o0.)
			{
				O00O0_oo_.OoOO.o_0O. = this.OoO.O_o0_ooOO0.;
				O00O0_oo_.O00._. = this.Oo___0._o0.;
				O00O0_oo_.O__o00o0.Ooo. = this.OoO.O_o0_ooOO0.;
				O00O0_oo_.o0_0.0. = this.Oo___0._o0.;
				try
				{
					foreach (DataTable dataTable in OO_00oOO.DataTables)
					{
						dataTable.oo.0_0.();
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
			if (Operators.CompareString(O00O0_oo_.O00._., this.Oo___0._o0., true) != 0)
			{
				O00O0_oo_.O00._. = this.Oo___0._o0.;
				Main.O0.oOO00..OOOo_O.o_.(O00O0_oo_.O__o00o0.Ooo..ControlTheme);
			}
			if (Operators.CompareString(O00O0_oo_.O0o.oo_OO0., this.o0.OO., true) != 0 || O00O0_oo_.o0_0.0. != this.OoO.O_o0_ooOO0.)
			{
				O00O0_oo_.O0o.oo_OO0. = this.o0.OO.;
				O00O0_oo_.o0_0.0. = this.OoO.O_o0_ooOO0.;
				Main.O0.oOO00..oOo_Oo.0Oooo.().Font = new Font(O00O0_oo_.O0o.oo_OO0., (float)O00O0_oo_.o0_0.0., Main.O0.oOO00..oOo_Oo.0Oooo.().Font.Style);
			}
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0004F748 File Offset: 0x0004D948
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
		{
			if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "ControlTheme", true) == 0)
			{
				O00O0_oo_.O00._. = this.Ooo.OOOOoo..ControlTheme;
				Main.O0.oOO00..OOOo_O.o_.(O00O0_oo_.O__o00o0.Ooo..ControlTheme);
			}
			else if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "RibbonTheme", true) == 0)
			{
				O00O0_oo_.o0__.OO0_0. = this.Ooo.OOOOoo..RibbonTheme;
				Main.O0.oOO00..o0O._0OoOoOo.(O00O0_oo_.O__o00o0.Ooo..RibbonTheme);
				base.TopMost = true;
			}
			else if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "RibbonFontName", true) == 0 || Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "RibbonFontSize", true) == 0)
			{
				O00O0_oo_.O0o.oo_OO0. = this.Ooo.OOOOoo..RibbonFontName;
				O00O0_oo_.o0_0.0. = this.Ooo.OOOOoo..RibbonFontSize;
				Main.O0.oOO00..oOo_Oo.0Oooo.().Font = new Font(O00O0_oo_.O__o00o0.Ooo..GetRibbonFontName, (float)O00O0_oo_.O__o00o0.Ooo..GetRibbonFontSize, Main.O0.oOO00..oOo_Oo.0Oooo.().Font.Style);
			}
			else if ((Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "GridTheme", true) == 0 | Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "DisableAlterRowMode", true) == 0) || Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "AlterRowBackColor", true) == 0 || Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "AlterRowForeColor", true) == 0)
			{
				O00O0_oo_.OoOO.o_0O. = this.Ooo.OOOOoo..GridTheme;
				O00O0_oo_.O00._. = this.Ooo.OOOOoo..DisableAlterRowMode;
				O00O0_oo_.O__o00o0.Ooo. = this.Ooo.OOOOoo..AlterRowBackColor;
				O00O0_oo_.o0_0.0. = this.Ooo.OOOOoo..AlterRowForeColor;
				try
				{
					foreach (DataTable dataTable in OO_00oOO.DataTables)
					{
						dataTable.oo.0_0.();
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
			this.OoO.O_o0_ooOO0. = true;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0004F980 File Offset: 0x0004DB80
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OoO.O_o0_ooOO0. && this.OoO.O_o0_ooOO0.)
			{
				ColorConverter colorConverter = new ColorConverter();
				DataRow dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find("ThemeOptions");
				if (dataRow == null)
				{
					dataRow = O00O0_oo_.O__o00o0.Ooo..NewRow();
					dataRow["Name"] = "ThemeOptions";
				}
				dataRow["Config"] = string.Concat(new string[]
				{
					O00O0_oo_.o0__.OO0_0.,
					"\v",
					O00O0_oo_.OoOO.o_0O.,
					"\v",
					O00O0_oo_.O00._.,
					"\v",
					O00O0_oo_.O0o.oo_OO0.,
					"\v",
					Conversions.ToString(O00O0_oo_.o0_0.0.),
					"\v",
					Conversions.ToString(O00O0_oo_.O00._.),
					"\v",
					colorConverter.ConvertTo(O00O0_oo_.O__o00o0.Ooo., typeof(string)).ToString(),
					"\v",
					colorConverter.ConvertTo(O00O0_oo_.o0_0.0., typeof(string)).ToString()
				});
				if (dataRow.RowState == DataRowState.Detached)
				{
					O00O0_oo_.O__o00o0.Ooo..Rows.Add(dataRow);
				}
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O__o00o0.Ooo., true);
			}
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0004FAE0 File Offset: 0x0004DCE0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O00O0_oo_.o0__.OO0_0. = "Office2013Green";
			O00O0_oo_.OoOO.o_0O. = "Office2013Green";
			O00O0_oo_.O00._. = "VS2013Green";
			O00O0_oo_.O0o.oo_OO0. = "宋体";
			O00O0_oo_.o0_0.0. = 9;
			O00O0_oo_.O__o00o0.Ooo. = Color.Transparent;
			O00O0_oo_.o0_0.0. = Color.Transparent;
			O00O0_oo_.O00._. = false;
			this.Ooo.OOOOoo. = new o_o0OOOOo00oO();
			this.O_o0O0oo__o_.0.().SelectedObject = new Oo0000O_oO0(this.Ooo.OOOOoo., new string[0], false, false);
			Main.O0.oOO00..OOOo_O.o_.(O00O0_oo_.O__o00o0.Ooo..ControlTheme);
			Main.O0.oOO00..o0O._0OoOoOo.(O00O0_oo_.O__o00o0.Ooo..RibbonTheme);
			Main.O0.oOO00..oOo_Oo.0Oooo.().Font = new Font(O00O0_oo_.O__o00o0.Ooo..GetRibbonFontName, (float)O00O0_oo_.O__o00o0.Ooo..GetRibbonFontSize, Main.O0.oOO00..oOo_Oo.0Oooo.().Font.Style);
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					dataTable.oo.0_0.();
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
			this.OoO.O_o0_ooOO0. = true;
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0004FC08 File Offset: 0x0004DE08
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400041A RID: 1050
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400041B RID: 1051
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x0400041C RID: 1052
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400041D RID: 1053
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400041E RID: 1054
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400041F RID: 1055
		private o_o0OOOOo00oO <<EMPTY_NAME>>;

		// Token: 0x04000420 RID: 1056
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000421 RID: 1057
		private string <<EMPTY_NAME>>;

		// Token: 0x04000422 RID: 1058
		private string <<EMPTY_NAME>>;

		// Token: 0x04000423 RID: 1059
		private string <<EMPTY_NAME>>;

		// Token: 0x04000424 RID: 1060
		private string <<EMPTY_NAME>>;

		// Token: 0x04000425 RID: 1061
		private int <<EMPTY_NAME>>;

		// Token: 0x04000426 RID: 1062
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000427 RID: 1063
		private Color <<EMPTY_NAME>>;

		// Token: 0x04000428 RID: 1064
		private Color <<EMPTY_NAME>>;
	}
}
