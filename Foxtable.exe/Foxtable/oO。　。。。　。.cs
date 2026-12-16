using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ADODB;
using ADOX;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200039A RID: 922
	[DesignerGenerated]
	internal partial class oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000 : Form
	{
		// Token: 0x06003CA7 RID: 15527 RVA: 0x001B8AB4 File Offset: 0x001B6CB4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O_O0Oo0Oo0o.oo. != null)
				{
					this.O_O0Oo0Oo0o.oo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003CA8 RID: 15528 RVA: 0x001B8AF4 File Offset: 0x001B6CF4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0oO0O0oOo.0.(new Label());
			this.o_.O0oOoO0.(new TextBox());
			this.o_.O0oOoO0.(new CheckedListBox());
			this.O.O0o_oOo__O0.(new C1Button());
			this.o_.O0oOoO0.(new Label());
			this.o_.O0oOoO0.(new C1Button());
			this.O0oO0O0oOo.0.(new C1Button());
			base.SuspendLayout();
			this.OOo._0_0ooOOO0.().AutoSize = true;
			this.OOo._0_0ooOOO0.().Location = new Point(14, 15);
			this.OOo._0_0ooOOO0.().Name = "Label1";
			this.OOo._0_0ooOOO0.().Size = new Size(47, 12);
			this.OOo._0_0ooOOO0.().TabIndex = 0;
			this.OOo._0_0ooOOO0.().Text = "输出到:";
			this.OOo._0_0ooOOO0.().Location = new Point(14, 35);
			this.OOo._0_0ooOOO0.().Name = "TextBox1";
			this.OOo._0_0ooOOO0.().ReadOnly = true;
			this.OOo._0_0ooOOO0.().Size = new Size(270, 21);
			this.OOo._0_0ooOOO0.().TabIndex = 1;
			this.OOo._0_0ooOOO0.().FormattingEnabled = true;
			this.OOo._0_0ooOOO0.().Location = new Point(14, 84);
			this.OOo._0_0ooOOO0.().Name = "CheckedListBox1";
			this.OOo._0_0ooOOO0.().Size = new Size(302, 180);
			this.OOo._0_0ooOOO0.().TabIndex = 2;
			this.o00_.O__O.().Location = new Point(284, 35);
			this.o00_.O__O.().Name = "Button1";
			this.o00_.O__O.().Size = new Size(32, 21);
			this.o00_.O__O.().TabIndex = 3;
			this.o00_.O__O.().Text = "...";
			this.o00_.O__O.().UseVisualStyleBackColor = true;
			this.OO0O0OOO0o.O_O.().AutoSize = true;
			this.OO0O0OOO0o.O_O.().Location = new Point(14, 64);
			this.OO0O0OOO0o.O_O.().Name = "Label2";
			this.OO0O0OOO0o.O_O.().Size = new Size(47, 12);
			this.OO0O0OOO0o.O_O.().TabIndex = 4;
			this.OO0O0OOO0o.O_O.().Text = "选择表:";
			this.OOo._0_0ooOOO0.().Location = new Point(87, 280);
			this.OOo._0_0ooOOO0.().Name = "btnOK";
			this.OOo._0_0ooOOO0.().Size = new Size(75, 23);
			this.OOo._0_0ooOOO0.().TabIndex = 5;
			this.OOo._0_0ooOOO0.().Text = "确定";
			this.OOo._0_0ooOOO0.().UseVisualStyleBackColor = true;
			this.OO0O0OOO0o.O_O.().DialogResult = DialogResult.Cancel;
			this.OO0O0OOO0o.O_O.().Location = new Point(168, 280);
			this.OO0O0OOO0o.O_O.().Name = "Button3";
			this.OO0O0OOO0o.O_O.().Size = new Size(75, 23);
			this.OO0O0OOO0o.O_O.().TabIndex = 6;
			this.OO0O0OOO0o.O_O.().Text = "取消";
			this.OO0O0OOO0o.O_O.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(330, 314);
			base.Controls.Add(this.OO0O0OOO0o.O_O.());
			base.Controls.Add(this.OOo._0_0ooOOO0.());
			base.Controls.Add(this.OO0O0OOO0o.O_O.());
			base.Controls.Add(this.o00_.O__O.());
			base.Controls.Add(this.OOo._0_0ooOOO0.());
			base.Controls.Add(this.OOo._0_0ooOOO0.());
			base.Controls.Add(this.OOo._0_0ooOOO0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O00.0.0.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "生成Access文件";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003CA9 RID: 15529 RVA: 0x001B8EEA File Offset: 0x001B70EA
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_O0Oo0Oo0o.oo.;
		}

		// Token: 0x06003CAA RID: 15530 RVA: 0x001B8EF2 File Offset: 0x001B70F2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_O0Oo0Oo0o.oo. = A_0;
		}

		// Token: 0x06003CAB RID: 15531 RVA: 0x001B8EFB File Offset: 0x001B70FB
		[CompilerGenerated]
		internal virtual TextBox <<EMPTY_NAME>>()
		{
			return this.O_O0Oo0Oo0o.oo.;
		}

		// Token: 0x06003CAC RID: 15532 RVA: 0x001B8F03 File Offset: 0x001B7103
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TextBox A_0)
		{
			this.O_O0Oo0Oo0o.oo. = A_0;
		}

		// Token: 0x06003CAD RID: 15533 RVA: 0x001B8F0C File Offset: 0x001B710C
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.O_O0Oo0Oo0o.oo.;
		}

		// Token: 0x06003CAE RID: 15534 RVA: 0x001B8F14 File Offset: 0x001B7114
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			this.O_O0Oo0Oo0o.oo. = A_0;
		}

		// Token: 0x06003CAF RID: 15535 RVA: 0x001B8F1D File Offset: 0x001B711D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_.O0oOoO0.;
		}

		// Token: 0x06003CB0 RID: 15536 RVA: 0x001B8F28 File Offset: 0x001B7128
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO0.0Oo_oOo.);
			C1Button c1Button = this.o_.O0oOoO0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_.O0oOoO0. = A_0;
			c1Button = this.o_.O0oOoO0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003CB1 RID: 15537 RVA: 0x001B8F6B File Offset: 0x001B716B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooO.0O.;
		}

		// Token: 0x06003CB2 RID: 15538 RVA: 0x001B8F73 File Offset: 0x001B7173
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooO.0O. = A_0;
		}

		// Token: 0x06003CB3 RID: 15539 RVA: 0x001B8F7C File Offset: 0x001B717C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0oO0O0oOo.0.;
		}

		// Token: 0x06003CB4 RID: 15540 RVA: 0x001B8F84 File Offset: 0x001B7184
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_.ooo__.);
			C1Button o0oO0O0oOo.0. = this.O0oO0O0oOo.0.;
			if (o0oO0O0oOo.0. != null)
			{
				o0oO0O0oOo.0..Click -= value;
			}
			this.O0oO0O0oOo.0. = A_0;
			o0oO0O0oOo.0. = this.O0oO0O0oOo.0.;
			if (o0oO0O0oOo.0. != null)
			{
				o0oO0O0oOo.0..Click += value;
			}
		}

		// Token: 0x06003CB5 RID: 15541 RVA: 0x001B8FC7 File Offset: 0x001B71C7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0O_.__O_.;
		}

		// Token: 0x06003CB6 RID: 15542 RVA: 0x001B8FCF File Offset: 0x001B71CF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o0O_.__O_. = A_0;
		}

		// Token: 0x06003CB7 RID: 15543 RVA: 0x001B8FD8 File Offset: 0x001B71D8
		public oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000()
		{
			base.Load += this.OO0O0OOO0o.O_O.;
			base.FormClosed += this.OOo._0_0ooOOO0.;
			this.o_.O0oOoO0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003CB8 RID: 15544 RVA: 0x001B902C File Offset: 0x001B722C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.OverwritePrompt = false;
			saveFileDialog.Filter = "Access文件(*.mdb)|*.mdb";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				this.OOo._0_0ooOOO0.().Text = saveFileDialog.FileName;
			}
		}

		// Token: 0x06003CB9 RID: 15545 RVA: 0x001B906C File Offset: 0x001B726C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					if (dataTable.frd_IsInnerTable)
					{
						this.OOo._0_0ooOOO0.().Items.Add(dataTable.Name, true);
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

		// Token: 0x06003CBA RID: 15546 RVA: 0x001B90D4 File Offset: 0x001B72D4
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
				if (Operators.CompareString(this.OOo._0_0ooOOO0.().Text, "", true) == 0)
				{
					goto IL_2AA;
				}
				IL_24:
				num2 = 4;
				List<string> list = new List<string>();
				IL_2C:
				num2 = 5;
				int num3 = this.OOo._0_0ooOOO0.().Items.Count - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_47:
					num2 = 6;
					if (this.OOo._0_0ooOOO0.().GetItemChecked(i))
					{
						IL_58:
						num2 = 7;
						list.Add(this.OOo._0_0ooOOO0.().Items[i].ToString());
					}
					IL_77:
					num2 = 8;
				}
				IL_85:
				num2 = 9;
				OO_00oOO.CompactToAccess(this.OOo._0_0ooOOO0.().Text, "");
				IL_9E:
				num2 = 10;
				Catalog catalog = new CatalogClass();
				IL_A8:
				num2 = 11;
				Connection connection = new ConnectionClass();
				IL_B2:
				num2 = 12;
				connection.ConnectionString = OooOOoOOo.o00OOO0.o_.(this.OOo._0_0ooOOO0.().Text);
				IL_CC:
				num2 = 13;
				connection.Open("", "", "", -1);
				IL_E6:
				num2 = 14;
				catalog.ActiveConnection = connection;
				IL_F2:
				num2 = 15;
				IEnumerator<DataTable> enumerator = OO_00oOO.DataTables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataTable dataTable = enumerator.Current;
					IL_10F:
					num2 = 16;
					if (dataTable.frd_IsInnerTable)
					{
						IL_11E:
						num2 = 17;
						if (!list.Contains(dataTable.Name))
						{
							IL_130:
							num2 = 18;
							catalog.Tables.Delete(dataTable.Name);
						}
						else
						{
							IL_14B:
							num2 = 20;
							Table table = catalog.Tables[dataTable.Name];
							IL_163:
							num2 = 21;
							table.Indexes.Delete(0);
							IL_178:
							num2 = 22;
							table.Columns.Delete("_Identify");
							IL_18C:
							num2 = 23;
							Column column = new ColumnClass();
							IL_196:
							num2 = 24;
							column.ParentCatalog = catalog;
							IL_1A2:
							num2 = 25;
							column.Name = "_Identify";
							IL_1B1:
							num2 = 26;
							column.Type = ADOX.DataTypeEnum.adInteger;
							IL_1BC:
							num2 = 27;
							column.Properties["AutoIncrement"].Value = true;
							IL_1DB:
							num2 = 28;
							table.Columns.Append(column, ADOX.DataTypeEnum.adVarWChar, 0);
							IL_1F2:
							num2 = 29;
							Index index = new IndexClass();
							IL_1FC:
							num2 = 30;
							index.Name = "PrimaryKey";
							IL_20B:
							num2 = 31;
							index.Columns.Append("_Identify", ADOX.DataTypeEnum.adVarWChar, 0);
							IL_225:
							num2 = 32;
							index.PrimaryKey = true;
							IL_230:
							num2 = 33;
							index.Unique = true;
							IL_23B:
							num2 = 34;
							table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
							IL_256:
							table = null;
						}
					}
					IL_259:
					num2 = 36;
				}
				IL_268:
				num2 = 37;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_276:
				num2 = 38;
				connection.Close();
				IL_280:
				num2 = 39;
				catalog = null;
				IL_286:
				num2 = 40;
				OO_00oOO.CompactAccessFile(this.OOo._0_0ooOOO0.().Text, "", false);
				IL_2A0:
				num2 = 41;
				base.DialogResult = DialogResult.OK;
				IL_2AA:
				goto IL_3A4;
				IL_2AF:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_365:
				goto IL_399;
				IL_367:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_377:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_367;
			}
			IL_399:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_3A4:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003CBB RID: 15547 RVA: 0x001B94AC File Offset: 0x001B76AC
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040018F2 RID: 6386
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040018F3 RID: 6387
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040018F4 RID: 6388
		[CompilerGenerated]
		private TextBox <<EMPTY_NAME>>;

		// Token: 0x040018F5 RID: 6389
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x040018F6 RID: 6390
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018F7 RID: 6391
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040018F8 RID: 6392
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018F9 RID: 6393
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
