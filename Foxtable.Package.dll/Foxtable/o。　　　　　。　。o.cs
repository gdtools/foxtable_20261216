using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000377 RID: 887
	[DesignerGenerated]
	internal partial class o\u3002\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002o : Form
	{
		// Token: 0x0600381F RID: 14367 RVA: 0x0017ED8C File Offset: 0x0017CF8C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oo.O_0__. != null)
				{
					this.oo.O_0__..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003820 RID: 14368 RVA: 0x0017EDCC File Offset: 0x0017CFCC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.Oo0._.(new Label());
			this.O_0OO.00OOO.(new C1TextBox());
			this.Oooo__oO.00O.(new RadioButton());
			this.O_0OO.00OOO.(new RadioButton());
			this.Oooo_0__._.(new Label());
			this.Oooo__oO.00O.(new C1TextBox());
			this.Oo0._.(new C1Button());
			this.Oooo_0__._.(new C1Button());
			this.oOoooO.OO.(new C1Button());
			this.oO._o0.(new C1TextBox());
			this.O_0OO.00OOO.(new Label());
			((ISupportInitialize)this.Oo0._.()).BeginInit();
			((ISupportInitialize)this.oOoooO.OO.()).BeginInit();
			((ISupportInitialize)this.o.O00_0ooo.()).BeginInit();
			((ISupportInitialize)this.o.0o_oOoO.()).BeginInit();
			((ISupportInitialize)this.O0o_0Oo0oOo.0O.()).BeginInit();
			((ISupportInitialize)this.Oooo_0__._.()).BeginInit();
			base.SuspendLayout();
			this.o.0o_oOoO.().AutoSize = true;
			this.o.0o_oOoO.().Location = new Point(16, 30);
			this.o.0o_oOoO.().Margin = new Padding(4, 0, 4, 0);
			this.o.0o_oOoO.().Name = "Label1";
			this.o.0o_oOoO.().Size = new Size(62, 18);
			this.o.0o_oOoO.().TabIndex = 0;
			this.o.0o_oOoO.().Text = "表名：";
			this.Oo0._.().Location = new Point(16, 56);
			this.Oo0._.().Margin = new Padding(4, 4, 4, 4);
			this.Oo0._.().Name = "txtName";
			this.Oo0._.().Size = new Size(346, 26);
			this.Oo0._.().TabIndex = 0;
			this.Oo0._.().Tag = null;
			this.O0o_0Oo0oOo.0O.().AutoSize = true;
			this.O0o_0Oo0oOo.0O.().Location = new Point(16, 216);
			this.O0o_0Oo0oOo.0O.().Margin = new Padding(4, 4, 4, 4);
			this.O0o_0Oo0oOo.0O.().Name = "RadioButton1";
			this.O0o_0Oo0oOo.0O.().Size = new Size(105, 22);
			this.O0o_0Oo0oOo.0O.().TabIndex = 4;
			this.O0o_0Oo0oOo.0O.().Text = "包括数据";
			this.O0o_0Oo0oOo.0O.().UseVisualStyleBackColor = true;
			this.Oooo_0__._.().AutoSize = true;
			this.Oooo_0__._.().Checked = true;
			this.Oooo_0__._.().Location = new Point(16, 183);
			this.Oooo_0__._.().Margin = new Padding(4, 4, 4, 4);
			this.Oooo_0__._.().Name = "rdoOnlyStructure";
			this.Oooo_0__._.().Size = new Size(123, 22);
			this.Oooo_0__._.().TabIndex = 3;
			this.Oooo_0__._.().TabStop = true;
			this.Oooo_0__._.().Text = "仅复制结构";
			this.Oooo_0__._.().UseVisualStyleBackColor = true;
			this.O0o_0Oo0oOo.0O.().AutoSize = true;
			this.O0o_0Oo0oOo.0O.().Location = new Point(16, 262);
			this.O0o_0Oo0oOo.0O.().Margin = new Padding(4, 0, 4, 0);
			this.O0o_0Oo0oOo.0O.().Name = "Label2";
			this.O0o_0Oo0oOo.0O.().Size = new Size(98, 18);
			this.O0o_0Oo0oOo.0O.().TabIndex = 5;
			this.O0o_0Oo0oOo.0O.().Text = "复制条件：";
			this.oOoooO.OO.().BackColor = Color.White;
			this.oOoooO.OO.().Location = new Point(16, 288);
			this.oOoooO.OO.().Margin = new Padding(4, 4, 4, 4);
			this.oOoooO.OO.().Name = "txtExpression";
			this.oOoooO.OO.().ReadOnly = true;
			this.oOoooO.OO.().Size = new Size(506, 26);
			this.oOoooO.OO.().TabIndex = 6;
			this.oOoooO.OO.().Tag = null;
			this.o.O00_0ooo.().Location = new Point(526, 288);
			this.o.O00_0ooo.().Margin = new Padding(4, 4, 4, 4);
			this.o.O00_0ooo.().Name = "Button1";
			this.o.O00_0ooo.().Size = new Size(66, 28);
			this.o.O00_0ooo.().TabIndex = 7;
			this.o.O00_0ooo.().Text = "...";
			this.o.O00_0ooo.().UseVisualStyleBackColor = true;
			this.o.0o_oOoO.().Location = new Point(183, 351);
			this.o.0o_oOoO.().Margin = new Padding(4, 4, 4, 4);
			this.o.0o_oOoO.().Name = "btnOK";
			this.o.0o_oOoO.().Size = new Size(112, 34);
			this.o.0o_oOoO.().TabIndex = 8;
			this.o.0o_oOoO.().Text = "确定";
			this.o.0o_oOoO.().UseVisualStyleBackColor = true;
			this.O0o_0Oo0oOo.0O.().DialogResult = DialogResult.Cancel;
			this.O0o_0Oo0oOo.0O.().Location = new Point(320, 351);
			this.O0o_0Oo0oOo.0O.().Margin = new Padding(4, 4, 4, 4);
			this.O0o_0Oo0oOo.0O.().Name = "btnCancel";
			this.O0o_0Oo0oOo.0O.().Size = new Size(112, 34);
			this.O0o_0Oo0oOo.0O.().TabIndex = 9;
			this.O0o_0Oo0oOo.0O.().Text = "取消";
			this.O0o_0Oo0oOo.0O.().UseVisualStyleBackColor = true;
			this.Oooo_0__._.().Location = new Point(16, 128);
			this.Oooo_0__._.().Margin = new Padding(4, 4, 4, 4);
			this.Oooo_0__._.().Name = "txtCaption";
			this.Oooo_0__._.().Size = new Size(346, 26);
			this.Oooo_0__._.().TabIndex = 2;
			this.Oooo_0__._.().Tag = null;
			this.o.O00_0ooo.().AutoSize = true;
			this.o.O00_0ooo.().Location = new Point(16, 102);
			this.o.O00_0ooo.().Margin = new Padding(4, 0, 4, 0);
			this.o.O00_0ooo.().Name = "Label3";
			this.o.O00_0ooo.().Size = new Size(62, 18);
			this.o.O00_0ooo.().TabIndex = 1;
			this.o.O00_0ooo.().Text = "标题：";
			base.AutoScaleDimensions = new SizeF(9f, 18f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(610, 393);
			base.Controls.Add(this.Oooo_0__._.());
			base.Controls.Add(this.o.O00_0ooo.());
			base.Controls.Add(this.O0o_0Oo0oOo.0O.());
			base.Controls.Add(this.o.0o_oOoO.());
			base.Controls.Add(this.o.O00_0ooo.());
			base.Controls.Add(this.oOoooO.OO.());
			base.Controls.Add(this.O0o_0Oo0oOo.0O.());
			base.Controls.Add(this.Oooo_0__._.());
			base.Controls.Add(this.O0o_0Oo0oOo.0O.());
			base.Controls.Add(this.Oo0._.());
			base.Controls.Add(this.o.0o_oOoO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(4, 4, 4, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o000._.1.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "复制表";
			((ISupportInitialize)this.Oo0._.()).EndInit();
			((ISupportInitialize)this.oOoooO.OO.()).EndInit();
			((ISupportInitialize)this.o.O00_0ooo.()).EndInit();
			((ISupportInitialize)this.o.0o_oOoO.()).EndInit();
			((ISupportInitialize)this.O0o_0Oo0oOo.0O.()).EndInit();
			((ISupportInitialize)this.Oooo_0__._.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x0017F56C File Offset: 0x0017D76C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oooo__oO.00O.;
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x0017F574 File Offset: 0x0017D774
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oooo__oO.00O. = A_0;
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x0017F57D File Offset: 0x0017D77D
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oo.O_0__.;
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x0017F585 File Offset: 0x0017D785
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oo.O_0__. = A_0;
		}

		// Token: 0x06003825 RID: 14373 RVA: 0x0017F58E File Offset: 0x0017D78E
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oo.O_0__.;
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x0017F596 File Offset: 0x0017D796
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oo.O_0__. = A_0;
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x0017F59F File Offset: 0x0017D79F
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oOO.___.;
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x0017F5A7 File Offset: 0x0017D7A7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oOO.___. = A_0;
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x0017F5B0 File Offset: 0x0017D7B0
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oOO.___.;
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x0017F5B8 File Offset: 0x0017D7B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oOO.___. = A_0;
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x0017F5C1 File Offset: 0x0017D7C1
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oOO.___.;
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x0017F5C9 File Offset: 0x0017D7C9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oOO.___. = A_0;
		}

		// Token: 0x0600382D RID: 14381 RVA: 0x0017F5D2 File Offset: 0x0017D7D2
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oooo__oO.00O.;
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x0017F5DC File Offset: 0x0017D7DC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0o_0Oo0oOo.0O.);
			C1Button oooo__oO.00O. = this.Oooo__oO.00O.;
			if (oooo__oO.00O. != null)
			{
				oooo__oO.00O..Click -= value;
			}
			this.Oooo__oO.00O. = A_0;
			oooo__oO.00O. = this.Oooo__oO.00O.;
			if (oooo__oO.00O. != null)
			{
				oooo__oO.00O..Click += value;
			}
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x0017F61F File Offset: 0x0017D81F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0OO.00OOO.;
		}

		// Token: 0x06003830 RID: 14384 RVA: 0x0017F628 File Offset: 0x0017D828
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO000Oo.O0.);
			C1Button o_0OO.00OOO. = this.O_0OO.00OOO.;
			if (o_0OO.00OOO. != null)
			{
				o_0OO.00OOO..Click -= value;
			}
			this.O_0OO.00OOO. = A_0;
			o_0OO.00OOO. = this.O_0OO.00OOO.;
			if (o_0OO.00OOO. != null)
			{
				o_0OO.00OOO..Click += value;
			}
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x0017F66B File Offset: 0x0017D86B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO._o0.;
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x0017F673 File Offset: 0x0017D873
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oO._o0. = A_0;
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x0017F67C File Offset: 0x0017D87C
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0o0o0oo_.Oo.;
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x0017F684 File Offset: 0x0017D884
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O0o0o0oo_.Oo. = A_0;
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x0017F68D File Offset: 0x0017D88D
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0o0o0oo_.Oo.;
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x0017F695 File Offset: 0x0017D895
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0o0o0oo_.Oo. = A_0;
		}

		// Token: 0x06003837 RID: 14391 RVA: 0x0017F69E File Offset: 0x0017D89E
		public o\u3002\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002o()
		{
			base.FormClosed += this.o.0o_oOoO.;
			this.Oooo_0__._.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003838 RID: 14392 RVA: 0x0017F6D3 File Offset: 0x0017D8D3
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOoooO.OO.().Value = OO_00oOO.MainTable.DataTable.ooo_oO0O_.o0O.(this.oOoooO.OO.().Text, false);
		}

		// Token: 0x06003839 RID: 14393 RVA: 0x0017F6FC File Offset: 0x0017D8FC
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
				Information.Err().Clear();
				IL_13:
				num2 = 3;
				OleDbConnection oleDbConnection = OO_00oOO.MainTable.DataTable.frd_Connection;
				IL_25:
				num2 = 4;
				string text = this.Oo0._.().Text.Trim();
				IL_39:
				num2 = 5;
				string text2 = "";
				IL_42:
				num2 = 6;
				if (!OooOOoOOo.oOoo0.0_O_.(text))
				{
					goto IL_585;
				}
				IL_50:
				num2 = 8;
				if (oleDbConnection != O00O0_oo_.O_._0o_Oo0.())
				{
					goto IL_86;
				}
				IL_5A:
				num2 = 9;
				string text3 = "~TMPCLP" + OO_00oOO.MainTable.Name;
				IL_73:
				num2 = 10;
				string text4 = "~TMPCLP" + text;
				goto IL_9C;
				IL_86:
				num2 = 12;
				text3 = OO_00oOO.MainTable.Name;
				IL_95:
				num2 = 13;
				text4 = text;
				IL_9C:
				num2 = 14;
				foreach (DataColumn dataColumn in OO_00oOO.MainTable.DataTable.BaseTable.PrimaryKey)
				{
					IL_C1:
					num2 = 15;
					text2 = text2 + ",[" + dataColumn.ColumnName + "]";
					IL_DE:
					num2 = 16;
				}
				IL_EF:
				num2 = 17;
				text2 = text2.Trim(new char[]
				{
					','
				});
				IL_106:
				num2 = 18;
				OleDbCommand oleDbCommand = new OleDbCommand("", oleDbConnection);
				IL_116:
				num2 = 19;
				oleDbCommand.CommandText = string.Concat(new string[]
				{
					"Select * Into [",
					text4,
					"] From [",
					text3,
					"]"
				});
				IL_14D:
				num2 = 20;
				if (!this.Oooo_0__._.().Checked)
				{
					goto IL_17A;
				}
				IL_15D:
				num2 = 21;
				oleDbCommand.CommandText += " Where 1 is Null";
				goto IL_1BC;
				IL_17A:
				num2 = 23;
				if (Operators.CompareString(this.oOoooO.OO.().Text, "", true) <= 0)
				{
					goto IL_1BC;
				}
				IL_196:
				num2 = 24;
				oleDbCommand.CommandText = oleDbCommand.CommandText + " Where " + this.oOoooO.OO.().Text;
				IL_1BC:
				num2 = 25;
				OO_00oOO.MainTable.DataTable.Save();
				IL_1CE:
				num2 = 26;
				oleDbConnection.Open();
				IL_1D7:
				num2 = 27;
				oleDbCommand.ExecuteNonQuery();
				IL_1E2:
				num2 = 28;
				oleDbCommand.CommandText = string.Concat(new string[]
				{
					"Alter Table [",
					text4,
					"] ADD PRIMARY KEY (",
					text2,
					")"
				});
				IL_219:
				num2 = 29;
				oleDbCommand.ExecuteNonQuery();
				IL_224:
				num2 = 30;
				oleDbConnection.Close();
				IL_22D:
				num2 = 31;
				if (Information.Err().Number != 0)
				{
					goto IL_585;
				}
				IL_23F:
				num2 = 33;
				if (oleDbConnection != O00O0_oo_.O_._0o_Oo0.())
				{
					goto IL_2A1;
				}
				IL_24A:
				num2 = 34;
				OooOOo.o_o_.O_.(O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.DataTables, O00O0_oo_.o0._OO.(), text4, true, OO_00oOO.User, O00O0_oo_.O___.O_0OoO., O00O0_oo_.O_._0o_Oo0.(), false);
				IL_274:
				num2 = 35;
				OO_00oOO.DataTables[text].Oo0O._.();
				IL_288:
				num2 = 36;
				OO_00oOO.DataTables[text].O_O._O0OoOo.();
				goto IL_418;
				IL_2A1:
				num2 = 38;
				string value = "";
				IL_2AB:
				num2 = 39;
				Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator = O00O0_oo_.O.o0o_.().Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text5 = enumerator.Current;
					IL_2CA:
					num2 = 40;
					if (O00O0_oo_.O.o0o_.()[text5] == oleDbConnection)
					{
						IL_2DC:
						num2 = 41;
						value = text5;
						break;
					}
					IL_2E5:
					num2 = 43;
				}
				IL_2F1:
				num2 = 44;
				((IDisposable)enumerator).Dispose();
				IL_301:
				num2 = 45;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].NewRow();
				IL_31F:
				num2 = 46;
				dataRow["Type"] = OtherTableTypeEnum.Table;
				IL_334:
				num2 = 47;
				dataRow["Name"] = text;
				IL_345:
				num2 = 48;
				OuterTableSetting outerTableSetting = new OuterTableSetting();
				IL_34F:
				num2 = 49;
				outerTableSetting.SourceTable = text;
				IL_35B:
				num2 = 50;
				outerTableSetting.AllRows = false;
				IL_366:
				num2 = 51;
				outerTableSetting.Top = 10;
				IL_372:
				num2 = 52;
				dataRow["DataSource"] = value;
				IL_383:
				num2 = 53;
				dataRow["Property"] = O__OO0__O.O.__.(outerTableSetting, false, '\v', false);
				IL_39D:
				num2 = 54;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Rows.Add(dataRow);
				IL_3C0:
				num2 = 55;
				OooOOoOOo.oO.Oo_OO.(dataRow);
				IL_3CA:
				num2 = 56;
				OooOOo.O0o_ooo.o.(dataRow, O00O0_oo_.O.o0o_.(), O00O0_oo_.oo___O0OO.0.(), O00O0_oo_.Oooo.0_o_O.(), O00O0_oo_.O_._0o_Oo0.(), O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, OO_00oOO.User, O00O0_oo_.O___.O_0OoO., O00O0_oo_.O_._0o_Oo0.(), true, false, null);
				IL_404:
				num2 = 57;
				OO_00oOO.DataTables[text].Oo0O._.();
				IL_418:
				num2 = 58;
				OO_00oOO.DataTables[text].Caption = this.Oooo_0__._.().Text;
				IL_437:
				num2 = 59;
				IEnumerator<DataCol> enumerator2 = OO_00oOO.DataTables[text].DataCols.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					DataCol dataCol = enumerator2.Current;
					IL_45D:
					num2 = 60;
					if (OO_00oOO.MainTable.DataTable.DataCols.Contains(dataCol.Name))
					{
						IL_47D:
						num2 = 61;
						dataCol.Caption = OO_00oOO.MainTable.DataTable.DataCols[dataCol.Name].Caption;
						IL_4A7:
						num2 = 62;
						dataCol.ooO.O.(false);
					}
					IL_4B2:
					num2 = 63;
				}
				IL_4BE:
				num2 = 64;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_4CC:
				num2 = 65;
				OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[text]);
				IL_4E5:
				num2 = 66;
				Main.O0.oOO00..O.0o_Oo0__.(text, true, false);
				IL_4F6:
				num2 = 67;
				Main.O0.oOO00..oO00_.O.().SelectedIndex = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
				IL_51E:
				num2 = 68;
				if (Operators.CompareString(this.Oooo_0__._.().Text, "", true) <= 0)
				{
					goto IL_54F;
				}
				IL_53A:
				num2 = 69;
				OO_00oOO.DataTables[text].o0O_oO0._.(false);
				IL_54F:
				num2 = 70;
				O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
				IL_55E:
				num2 = 71;
				base.DialogResult = DialogResult.OK;
				IL_568:
				num2 = 72;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
				IL_585:
				goto IL_6FB;
				IL_58A:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_6BC:
				goto IL_6F0;
				IL_6BE:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_6CE:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_6BE;
			}
			IL_6F0:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_6FB:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600383A RID: 14394 RVA: 0x0017FE28 File Offset: 0x0017E028
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400172B RID: 5931
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400172C RID: 5932
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400172D RID: 5933
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400172E RID: 5934
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400172F RID: 5935
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001730 RID: 5936
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001731 RID: 5937
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001732 RID: 5938
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001733 RID: 5939
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001734 RID: 5940
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001735 RID: 5941
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001736 RID: 5942
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;
	}
}
