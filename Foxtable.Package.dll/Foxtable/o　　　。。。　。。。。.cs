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
	// Token: 0x02000361 RID: 865
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000 : Form
	{
		// Token: 0x060035EF RID: 13807 RVA: 0x0016C2C8 File Offset: 0x0016A4C8
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0o0_o.ooO_O. != null)
				{
					this.o0o0_o.ooO_O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x0016C308 File Offset: 0x0016A508
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.ooO_.0_.(new C1ComboBox());
			this.O0.OOOO.(new C1ComboBox());
			this.oo__0.O.(new C1ComboBox());
			this.O0.OOOO.(new RadioButton());
			this.oo__0.O.(new RadioButton());
			this.oo__0.O.(new Label());
			this.oo__0.O.(new C1Button());
			this.O0.OOOO.(new C1Button());
			base.SuspendLayout();
			this.Oo.OO000o0_O0.().DropDownStyle = DropDownStyle.DropDownList;
			this.Oo.OO000o0_O0.().Location = new Point(19, 17);
			this.Oo.OO000o0_O0.().Name = "ComboBox1";
			this.Oo.OO000o0_O0.().Size = new Size(157, 20);
			this.Oo.OO000o0_O0.().TabIndex = 0;
			this.OoO__0oO_0.oo0.().DropDownStyle = DropDownStyle.DropDownList;
			this.OoO__0oO_0.oo0.().Location = new Point(19, 74);
			this.OoO__0oO_0.oo0.().Name = "ComboBox2";
			this.OoO__0oO_0.oo0.().Size = new Size(157, 20);
			this.OoO__0oO_0.oo0.().TabIndex = 1;
			this.O0O._O.().DropDownStyle = DropDownStyle.DropDownList;
			this.O0O._O.().Location = new Point(187, 74);
			this.O0O._O.().Name = "ComboBox3";
			this.O0O._O.().Size = new Size(154, 20);
			this.O0O._O.().TabIndex = 2;
			this.O0O._O.().AutoSize = true;
			this.O0O._O.().Checked = true;
			this.O0O._O.().Location = new Point(19, 112);
			this.O0O._O.().Name = "RadioButton1";
			this.O0O._O.().Size = new Size(71, 16);
			this.O0O._O.().TabIndex = 3;
			this.O0O._O.().TabStop = true;
			this.O0O._O.().Text = "有对应值";
			this.O0O._O.().UseVisualStyleBackColor = true;
			this.O0.OOOO.().AutoSize = true;
			this.O0.OOOO.().Location = new Point(105, 112);
			this.O0.OOOO.().Name = "RadioButton2";
			this.O0.OOOO.().Size = new Size(71, 16);
			this.O0.OOOO.().TabIndex = 4;
			this.O0.OOOO.().TabStop = true;
			this.O0.OOOO.().Text = "无对应值";
			this.O0.OOOO.().UseVisualStyleBackColor = true;
			this.O0O._O.().AutoSize = true;
			this.O0O._O.().Location = new Point(17, 50);
			this.O0O._O.().Name = "Label1";
			this.O0O._O.().Size = new Size(113, 12);
			this.O0O._O.().TabIndex = 5;
			this.O0O._O.().Text = "在指定的表和列中：";
			this.OoO__0oO_0.oo0.().Location = new Point(95, 160);
			this.OoO__0oO_0.oo0.().Name = "Button1";
			this.OoO__0oO_0.oo0.().Size = new Size(75, 23);
			this.OoO__0oO_0.oo0.().TabIndex = 6;
			this.OoO__0oO_0.oo0.().Text = "筛选";
			this.OoO__0oO_0.oo0.().UseVisualStyleBackColor = true;
			this.O0O._O.().DialogResult = DialogResult.Cancel;
			this.O0O._O.().Location = new Point(189, 160);
			this.O0O._O.().Name = "Button2";
			this.O0O._O.().Size = new Size(75, 23);
			this.O0O._O.().TabIndex = 7;
			this.O0O._O.().Text = "关闭";
			this.O0O._O.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(358, 195);
			base.Controls.Add(this.O0O._O.());
			base.Controls.Add(this.OoO__0oO_0.oo0.());
			base.Controls.Add(this.O0O._O.());
			base.Controls.Add(this.O0.OOOO.());
			base.Controls.Add(this.O0O._O.());
			base.Controls.Add(this.O0O._O.());
			base.Controls.Add(this.OoO__0oO_0.oo0.());
			base.Controls.Add(this.Oo.OO000o0_O0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O..o....";
			base.ShowIcon = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "关联筛选";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x0016C79F File Offset: 0x0016A99F
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o0o0_o.ooO_O.;
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x0016C7A8 File Offset: 0x0016A9A8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O_0.O.);
			C1ComboBox c1ComboBox = this.o0o0_o.ooO_O.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o0o0_o.ooO_O. = A_0;
			c1ComboBox = this.o0o0_o.ooO_O.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x060035F3 RID: 13811 RVA: 0x0016C7EB File Offset: 0x0016A9EB
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O._Oo0O0oOOo.;
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x0016C7F4 File Offset: 0x0016A9F4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.Ooo.00o00O0Oo.);
			C1ComboBox o._Oo0O0oOOo. = this.O._Oo0O0oOOo.;
			if (o._Oo0O0oOOo. != null)
			{
				o._Oo0O0oOOo..SelectedIndexChanged -= value;
			}
			this.O._Oo0O0oOOo. = A_0;
			o._Oo0O0oOOo. = this.O._Oo0O0oOOo.;
			if (o._Oo0O0oOOo. != null)
			{
				o._Oo0O0oOOo..SelectedIndexChanged += value;
			}
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x0016C837 File Offset: 0x0016AA37
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0.o_oOO0o0Oo.;
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x0016C83F File Offset: 0x0016AA3F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O0.o_oOO0o0Oo. = A_0;
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x0016C848 File Offset: 0x0016AA48
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0o0_o.ooO_O.;
		}

		// Token: 0x060035F8 RID: 13816 RVA: 0x0016C850 File Offset: 0x0016AA50
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o0o0_o.ooO_O. = A_0;
		}

		// Token: 0x060035F9 RID: 13817 RVA: 0x0016C859 File Offset: 0x0016AA59
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O._Oo0O0oOOo.;
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x0016C861 File Offset: 0x0016AA61
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.O._Oo0O0oOOo. = A_0;
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x0016C86A File Offset: 0x0016AA6A
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0o0_o.ooO_O.;
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x0016C872 File Offset: 0x0016AA72
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0o0_o.ooO_O. = A_0;
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x0016C87B File Offset: 0x0016AA7B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0o0_o.ooO_O.;
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x0016C884 File Offset: 0x0016AA84
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0o00o_0.oo_00.);
			C1Button c1Button = this.o0o0_o.ooO_O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0o0_o.ooO_O. = A_0;
			c1Button = this.o0o0_o.ooO_O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x0016C8C7 File Offset: 0x0016AAC7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O._Oo0O0oOOo.;
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x0016C8CF File Offset: 0x0016AACF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O._Oo0O0oOOo. = A_0;
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x0016C8D8 File Offset: 0x0016AAD8
		public o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000()
		{
			base.Load += this.Oo_0__._Oooo.;
			base.FormClosed += this.O0O._O.;
			this.oo__0.O.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003602 RID: 13826 RVA: 0x0016C92C File Offset: 0x0016AB2C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string name = OO_00oOO.CurrentTable.Cols[OO_00oOO.CurrentTable.ColSel].Name;
			try
			{
				foreach (DataCol dataCol in OO_00oOO.CurrentTable.DataTable.DataCols)
				{
					this.Oo.OO000o0_O0.().Items.Add(dataCol.Name);
					if (Operators.CompareString(dataCol.Name, name, true) == 0)
					{
						this.Oo.OO000o0_O0.().SelectedIndex = this.Oo.OO000o0_O0.().Items.Count - 1;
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
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					if (Operators.CompareString(dataTable.Name, OO_00oOO.CurrentTable.Name, true) != 0)
					{
						this.OoO__0oO_0.oo0.().Items.Add(dataTable.Name);
					}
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
			this.OoO__0oO_0.oo0.().SelectedIndex = 0;
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x0016CA58 File Offset: 0x0016AC58
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			DataTable dataTable = OO_00oOO.DataTables[this.OoO__0oO_0.oo0.().Text];
			Type dataType = OO_00oOO.CurrentTable.DataTable.DataCols[this.Oo.OO000o0_O0.().Text].BaseColumn.DataType;
			this.O0O._O.().Items.Clear();
			try
			{
				foreach (DataCol dataCol in dataTable.DataCols)
				{
					if (dataCol.BaseColumn.DataType == dataType)
					{
						this.O0O._O.().Items.Add(dataCol.Name);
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
			if (this.O0O._O.().Items.Count > 0)
			{
				this.O0O._O.().SelectedIndex = 0;
			}
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x0016CB34 File Offset: 0x0016AD34
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OoO__0oO_0.oo0.().SelectedIndex >= 0)
			{
				this.Ooo.00o00O0Oo.(this.OoO__0oO_0.oo0.(), new EventArgs());
			}
		}

		// Token: 0x06003605 RID: 13829 RVA: 0x0016CB58 File Offset: 0x0016AD58
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Oo.OO000o0_O0.().SelectedIndex >= 0 && this.OoO__0oO_0.oo0.().SelectedIndex >= 0 && this.O0O._O.().SelectedIndex >= 0)
			{
				Table table = OO_00oOO.CurrentTable;
				table.ClearEditInfos();
				string text = this.Oo.OO000o0_O0.().Text;
				DataTable dataTable = table.DataTable.BaseTable;
				string text2 = this.O0O._O.().Text;
				DataTable dataTable2 = OO_00oOO.DataTables[this.OoO__0oO_0.oo0.().Text].BaseTable;
				new List<oooo_>();
				if (dataTable2.Columns[text2].DataType != dataTable.Columns[text].DataType)
				{
					MessageBox.Show("数据类型不匹配！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				bool backFilter = OooOOoOOo.Oo._oOo0Oo__oo.(table);
				table.RelationFilter(text, dataTable2.TableName, text2, this.O0O._O.().Checked, backFilter);
			}
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x0016CC47 File Offset: 0x0016AE47
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001630 RID: 5680
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001631 RID: 5681
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001632 RID: 5682
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001633 RID: 5683
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001634 RID: 5684
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001635 RID: 5685
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001636 RID: 5686
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001637 RID: 5687
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001638 RID: 5688
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
