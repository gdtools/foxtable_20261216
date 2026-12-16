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
	// Token: 0x02000371 RID: 881
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000 : Form
	{
		// Token: 0x06003854 RID: 14420 RVA: 0x00190EAC File Offset: 0x0018F0AC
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

		// Token: 0x06003855 RID: 14421 RVA: 0x00190EEC File Offset: 0x0018F0EC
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

		// Token: 0x06003856 RID: 14422 RVA: 0x00191383 File Offset: 0x0018F583
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o0o0_o.ooO_O.;
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x0019138C File Offset: 0x0018F58C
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

		// Token: 0x06003858 RID: 14424 RVA: 0x001913CF File Offset: 0x0018F5CF
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O._Oo0O0oOOo.;
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x001913D8 File Offset: 0x0018F5D8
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

		// Token: 0x0600385A RID: 14426 RVA: 0x0019141B File Offset: 0x0018F61B
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0.o_oOO0o0Oo.;
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x00191423 File Offset: 0x0018F623
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O0.o_oOO0o0Oo. = A_0;
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x0019142C File Offset: 0x0018F62C
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0o0_o.ooO_O.;
		}

		// Token: 0x0600385D RID: 14429 RVA: 0x00191434 File Offset: 0x0018F634
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o0o0_o.ooO_O. = A_0;
		}

		// Token: 0x0600385E RID: 14430 RVA: 0x0019143D File Offset: 0x0018F63D
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O._Oo0O0oOOo.;
		}

		// Token: 0x0600385F RID: 14431 RVA: 0x00191445 File Offset: 0x0018F645
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.O._Oo0O0oOOo. = A_0;
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x0019144E File Offset: 0x0018F64E
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0o0_o.ooO_O.;
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x00191456 File Offset: 0x0018F656
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0o0_o.ooO_O. = A_0;
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x0019145F File Offset: 0x0018F65F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0o0_o.ooO_O.;
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x00191468 File Offset: 0x0018F668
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

		// Token: 0x06003864 RID: 14436 RVA: 0x001914AB File Offset: 0x0018F6AB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O._Oo0O0oOOo.;
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x001914B3 File Offset: 0x0018F6B3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O._Oo0O0oOOo. = A_0;
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x001914BC File Offset: 0x0018F6BC
		public o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000()
		{
			base.Load += this.Oo_0__._Oooo.;
			base.FormClosed += this.O0O._O.;
			this.oo__0.O.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x00191510 File Offset: 0x0018F710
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

		// Token: 0x06003868 RID: 14440 RVA: 0x0019163C File Offset: 0x0018F83C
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

		// Token: 0x06003869 RID: 14441 RVA: 0x00191718 File Offset: 0x0018F918
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OoO__0oO_0.oo0.().SelectedIndex >= 0)
			{
				this.Ooo.00o00O0Oo.(this.OoO__0oO_0.oo0.(), new EventArgs());
			}
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x0019173C File Offset: 0x0018F93C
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

		// Token: 0x0600386B RID: 14443 RVA: 0x0019182B File Offset: 0x0018FA2B
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001709 RID: 5897
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400170A RID: 5898
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400170B RID: 5899
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400170C RID: 5900
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400170D RID: 5901
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400170E RID: 5902
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400170F RID: 5903
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001710 RID: 5904
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001711 RID: 5905
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
