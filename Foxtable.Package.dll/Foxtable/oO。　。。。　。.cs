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
	// Token: 0x0200038A RID: 906
	[DesignerGenerated]
	internal partial class oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000 : Form
	{
		// Token: 0x06003A39 RID: 14905 RVA: 0x00193378 File Offset: 0x00191578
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

		// Token: 0x06003A3A RID: 14906 RVA: 0x001933B8 File Offset: 0x001915B8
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

		// Token: 0x06003A3B RID: 14907 RVA: 0x001937AE File Offset: 0x001919AE
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_O0Oo0Oo0o.oo.;
		}

		// Token: 0x06003A3C RID: 14908 RVA: 0x001937B6 File Offset: 0x001919B6
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_O0Oo0Oo0o.oo. = A_0;
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x001937BF File Offset: 0x001919BF
		[CompilerGenerated]
		internal virtual TextBox <<EMPTY_NAME>>()
		{
			return this.O_O0Oo0Oo0o.oo.;
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x001937C7 File Offset: 0x001919C7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TextBox A_0)
		{
			this.O_O0Oo0Oo0o.oo. = A_0;
		}

		// Token: 0x06003A3F RID: 14911 RVA: 0x001937D0 File Offset: 0x001919D0
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.O_O0Oo0Oo0o.oo.;
		}

		// Token: 0x06003A40 RID: 14912 RVA: 0x001937D8 File Offset: 0x001919D8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			this.O_O0Oo0Oo0o.oo. = A_0;
		}

		// Token: 0x06003A41 RID: 14913 RVA: 0x001937E1 File Offset: 0x001919E1
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_.O0oOoO0.;
		}

		// Token: 0x06003A42 RID: 14914 RVA: 0x001937EC File Offset: 0x001919EC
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

		// Token: 0x06003A43 RID: 14915 RVA: 0x0019382F File Offset: 0x00191A2F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooO.0O.;
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x00193837 File Offset: 0x00191A37
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooO.0O. = A_0;
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x00193840 File Offset: 0x00191A40
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0oO0O0oOo.0.;
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x00193848 File Offset: 0x00191A48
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

		// Token: 0x06003A47 RID: 14919 RVA: 0x0019388B File Offset: 0x00191A8B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0O_.__O_.;
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x00193893 File Offset: 0x00191A93
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o0O_.__O_. = A_0;
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x0019389C File Offset: 0x00191A9C
		public oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000()
		{
			base.Load += this.OO0O0OOO0o.O_O.;
			base.FormClosed += this.OOo._0_0ooOOO0.;
			this.o_.O0oOoO0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003A4A RID: 14922 RVA: 0x001938F0 File Offset: 0x00191AF0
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

		// Token: 0x06003A4B RID: 14923 RVA: 0x00193930 File Offset: 0x00191B30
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

		// Token: 0x06003A4C RID: 14924 RVA: 0x00193998 File Offset: 0x00191B98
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

		// Token: 0x06003A4D RID: 14925 RVA: 0x00193D70 File Offset: 0x00191F70
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001819 RID: 6169
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400181A RID: 6170
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400181B RID: 6171
		[CompilerGenerated]
		private TextBox <<EMPTY_NAME>>;

		// Token: 0x0400181C RID: 6172
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x0400181D RID: 6173
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400181E RID: 6174
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400181F RID: 6175
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001820 RID: 6176
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
