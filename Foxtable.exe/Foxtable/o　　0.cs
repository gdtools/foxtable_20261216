using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ADODB;
using ADOX;
using C1.Win.C1Input;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000349 RID: 841
	[DesignerGenerated]
	internal partial class o\u3000\u30000\u3000 : Form
	{
		// Token: 0x0600338E RID: 13198 RVA: 0x001602D4 File Offset: 0x0015E4D4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oO_0.O0OOO_OoO. != null)
				{
					this.oO_0.O0OOO_OoO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x00160314 File Offset: 0x0015E514
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OO_0o0.o0__OO.(new CheckedListBox());
			this.ooo.Oo_O0_.(new Label());
			this.ooo.Oo_O0_.(new C1Button());
			this.OO_0o0.o0__OO.(new C1Button());
			this.OO_0o0.o0__OO.(new Label());
			this.oO_0.O0OOO_OoO.(new C1ComboBox());
			this.OO_0o0.o0__OO.(new C1CheckBox());
			((ISupportInitialize)this.Oo__._0Oo.()).BeginInit();
			((ISupportInitialize)this.o_00OOO.o__.()).BeginInit();
			((ISupportInitialize)this.OO_0o0.o0__OO.()).BeginInit();
			((ISupportInitialize)this.o_00OOO.o__.()).BeginInit();
			base.SuspendLayout();
			this.o_00OOO.o__.().CheckOnClick = true;
			this.o_00OOO.o__.().FormattingEnabled = true;
			this.o_00OOO.o__.().Location = new Point(14, 85);
			this.o_00OOO.o__.().Name = "lstCols";
			this.o_00OOO.o__.().Size = new Size(378, 180);
			this.o_00OOO.o__.().TabIndex = 3;
			this.o_00OOO.o__.().AutoSize = true;
			this.o_00OOO.o__.().Location = new Point(14, 66);
			this.o_00OOO.o__.().Name = "Label1";
			this.o_00OOO.o__.().Size = new Size(47, 12);
			this.o_00OOO.o__.().TabIndex = 2;
			this.o_00OOO.o__.().Text = "选择列:";
			this.Oo__._0Oo.().Location = new Point(125, 279);
			this.Oo__._0Oo.().Name = "btnImport";
			this.Oo__._0Oo.().Size = new Size(75, 23);
			this.Oo__._0Oo.().TabIndex = 6;
			this.Oo__._0Oo.().Text = "确定";
			this.Oo__._0Oo.().UseVisualStyleBackColor = true;
			this.o_00OOO.o__.().DialogResult = DialogResult.Cancel;
			this.o_00OOO.o__.().Location = new Point(207, 279);
			this.o_00OOO.o__.().Name = "btnCancel";
			this.o_00OOO.o__.().Size = new Size(75, 23);
			this.o_00OOO.o__.().TabIndex = 7;
			this.o_00OOO.o__.().Text = "取消";
			this.o_00OOO.o__.().UseVisualStyleBackColor = true;
			this.Oo__._0Oo.().AutoSize = true;
			this.Oo__._0Oo.().Location = new Point(14, 11);
			this.Oo__._0Oo.().Name = "Label2";
			this.Oo__._0Oo.().Size = new Size(47, 12);
			this.Oo__._0Oo.().TabIndex = 0;
			this.Oo__._0Oo.().Text = "选择表:";
			this.OO_0o0.o0__OO.().AllowSpinLoop = false;
			this.OO_0o0.o0__OO.().Cursor = Cursors.Arrow;
			this.OO_0o0.o0__OO.().DropDownStyle = DropDownStyle.DropDownList;
			this.OO_0o0.o0__OO.().GapHeight = 0;
			this.OO_0o0.o0__OO.().ImagePadding = new Padding(0, 0, 0, 0);
			this.OO_0o0.o0__OO.().ItemsDisplayMember = "";
			this.OO_0o0.o0__OO.().ItemsValueMember = "";
			this.OO_0o0.o0__OO.().Location = new Point(14, 30);
			this.OO_0o0.o0__OO.().Name = "lstTable";
			this.OO_0o0.o0__OO.().Size = new Size(378, 19);
			this.OO_0o0.o0__OO.().TabIndex = 1;
			this.OO_0o0.o0__OO.().Tag = null;
			this.o_00OOO.o__.().AutoSize = true;
			this.o_00OOO.o__.().BorderStyle = BorderStyle.None;
			this.o_00OOO.o__.().Checked = true;
			this.o_00OOO.o__.().CheckState = CheckState.Checked;
			this.o_00OOO.o__.().Location = new Point(308, 63);
			this.o_00OOO.o__.().Name = "CheckBox1";
			this.o_00OOO.o__.().Size = new Size(84, 16);
			this.o_00OOO.o__.().TabIndex = 8;
			this.o_00OOO.o__.().Text = "选择所有列";
			this.o_00OOO.o__.().UseVisualStyleBackColor = true;
			this.o_00OOO.o__.().Value = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(406, 314);
			base.Controls.Add(this.o_00OOO.o__.());
			base.Controls.Add(this.OO_0o0.o0__OO.());
			base.Controls.Add(this.Oo__._0Oo.());
			base.Controls.Add(this.o_00OOO.o__.());
			base.Controls.Add(this.Oo__._0Oo.());
			base.Controls.Add(this.o_00OOO.o__.());
			base.Controls.Add(this.o_00OOO.o__.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o_o......o";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "高速导入";
			((ISupportInitialize)this.Oo__._0Oo.()).EndInit();
			((ISupportInitialize)this.o_00OOO.o__.()).EndInit();
			((ISupportInitialize)this.OO_0o0.o0__OO.()).EndInit();
			((ISupportInitialize)this.o_00OOO.o__.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x00160817 File Offset: 0x0015EA17
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.oO_0.O0OOO_OoO.;
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x0016081F File Offset: 0x0015EA1F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			this.oO_0.O0OOO_OoO. = A_0;
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x00160828 File Offset: 0x0015EA28
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO_0.O0OOO_OoO.;
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x00160830 File Offset: 0x0015EA30
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO_0.O0OOO_OoO. = A_0;
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x00160839 File Offset: 0x0015EA39
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_0.O0OOO_OoO.;
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x00160844 File Offset: 0x0015EA44
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo__._0Oo.);
			C1Button c1Button = this.oO_0.O0OOO_OoO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_0.O0OOO_OoO. = A_0;
			c1Button = this.oO_0.O0OOO_OoO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003396 RID: 13206 RVA: 0x00160887 File Offset: 0x0015EA87
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0OOo0oo.O0.;
		}

		// Token: 0x06003397 RID: 13207 RVA: 0x0016088F File Offset: 0x0015EA8F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O_0OOo0oo.O0. = A_0;
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x00160898 File Offset: 0x0015EA98
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0OOo0oo.O0.;
		}

		// Token: 0x06003399 RID: 13209 RVA: 0x001608A0 File Offset: 0x0015EAA0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0OOo0oo.O0. = A_0;
		}

		// Token: 0x0600339A RID: 13210 RVA: 0x001608A9 File Offset: 0x0015EAA9
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.oO_0.O0OOO_OoO.;
		}

		// Token: 0x0600339B RID: 13211 RVA: 0x001608B4 File Offset: 0x0015EAB4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O0_O_0.__.);
			C1ComboBox c1ComboBox = this.oO_0.O0OOO_OoO.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.oO_0.O0OOO_OoO. = A_0;
			c1ComboBox = this.oO_0.O0OOO_OoO.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x001608F7 File Offset: 0x0015EAF7
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oO_0.O0OOO_OoO.;
		}

		// Token: 0x0600339D RID: 13213 RVA: 0x00160900 File Offset: 0x0015EB00
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.o_00OOO.o__.);
			C1CheckBox c1CheckBox = this.oO_0.O0OOO_OoO.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged -= value;
			}
			this.oO_0.O0OOO_OoO. = A_0;
			c1CheckBox = this.oO_0.O0OOO_OoO.;
			if (c1CheckBox != null)
			{
				c1CheckBox.CheckedChanged += value;
			}
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x00160944 File Offset: 0x0015EB44
		public o\u3000\u30000\u3000(string A_0)
		{
			base.FormClosed += this.o_00OOO.o__.;
			this.O0O_.O__0o. = new Importer();
			this.oO_0.O0OOO_OoO. = new OleDbConnection();
			this.OO_0o0.o0__OO.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			string extension = Path.GetExtension(A_0);
			string left = extension;
			if (Operators.CompareString(left, ".mdb", true) == 0 || Operators.CompareString(left, ".accdb", true) == 0)
			{
				this.O0O_.O__0o..Format = "access";
				this.O0O_.O__0o..SourcePath = A_0;
				if (Operators.CompareString(extension, ".accdb", true) == 0)
				{
					this.oO_0.O0OOO_OoO..ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + A_0;
				}
				else
				{
					this.oO_0.O0OOO_OoO..ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + A_0;
				}
				this.ooo.Oo_O0_.();
			}
			else if (Operators.CompareString(left, ".xls", true) == 0 || Operators.CompareString(left, ".xlsx", true) == 0)
			{
				this.O0O_.O__0o..Format = "excel";
				this.O0O_.O__0o..SourcePath = A_0;
				if (Operators.CompareString(extension, ".xlsx", true) == 0)
				{
					this.oO_0.O0OOO_OoO..ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + A_0 + ";Extended Properties=\"Excel 12.0;HDR=YES\"";
				}
				else
				{
					this.oO_0.O0OOO_OoO..ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + A_0 + ";Extended Properties=\"Excel 8.0;HDR=YES\"";
				}
				this.ooo.Oo_O0_.();
			}
			else if (Operators.CompareString(left, ".dbf", true) == 0)
			{
				this.O0O_.O__0o..Format = "dbase";
				this.O0O_.O__0o..SourcePath = c.oo0o__o00O._.().FileSystem.GetParentPath(A_0);
				this.oO_0.O0OOO_OoO..ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + c.oo0o__o00O._.().FileSystem.GetParentPath(A_0) + ";Extended Properties=dBASE IV";
				this.OO_0o0.o0__OO.().Items.Add(Path.GetFileNameWithoutExtension(A_0));
			}
			else if (Operators.CompareString(left, ".txt", true) == 0)
			{
				this.O0O_.O__0o..Format = "Delimited";
				this.O0O_.O__0o..SourcePath = c.oo0o__o00O._.().FileSystem.GetParentPath(A_0);
				this.oO_0.O0OOO_OoO..ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + c.oo0o__o00O._.().FileSystem.GetParentPath(A_0) + ";Extended Properties=\"text;HDR=Yes;FMT=Delimited\"";
				this.OO_0o0.o0__OO.().Items.Add(Path.GetFileNameWithoutExtension(A_0) + "#TXT");
			}
			this.OO_0o0.o0__OO.().SelectedIndex = 0;
		}

		// Token: 0x0600339F RID: 13215 RVA: 0x00160BBC File Offset: 0x0015EDBC
		public void <<EMPTY_NAME>>()
		{
			Catalog catalog = new CatalogClass();
			Connection connection = new ConnectionClass();
			connection.ConnectionString = this.oO_0.O0OOO_OoO..ConnectionString;
			connection.Open("", "", "", -1);
			catalog.ActiveConnection = connection;
			try
			{
				foreach (object obj in catalog.Tables)
				{
					Table table = (Table)obj;
					if ((Operators.CompareString(table.Type, "View", true) == 0 || Operators.CompareString(table.Type, "Table", true) == 0) && !table.Name.StartsWith("~TMPCLP", StringComparison.CurrentCultureIgnoreCase))
					{
						this.OO_0o0.o0__OO.().Items.Add(table.Name);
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
			connection.Close();
		}

		// Token: 0x060033A0 RID: 13216 RVA: 0x00160CA4 File Offset: 0x0015EEA4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0O_.O__0o..SourceTableName = this.OO_0o0.o0__OO.().SelectedItem.ToString().Trim(new char[]
			{
				'\''
			});
			DataTable dataTable = new DataTable();
			new OleDbDataAdapter("", this.oO_0.O0OOO_OoO.)
			{
				SelectCommand = 
				{
					CommandText = "Select * From [" + this.O0O_.O__0o..SourceTableName + "]"
				}
			}.FillSchema(dataTable, SchemaType.Source);
			this.o_00OOO.o__.().Items.Clear();
			try
			{
				foreach (object obj in dataTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (!O__OO0__O.oO0.o0O..Contains(dataColumn.ColumnName) && !dataColumn.AutoIncrement)
					{
						this.o_00OOO.o__.().Items.Add(dataColumn.ColumnName, true);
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
		}

		// Token: 0x060033A1 RID: 13217 RVA: 0x00160DAC File Offset: 0x0015EFAC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = "";
			o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002(this.OO_0o0.o0__OO.().Text, "");
			o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.oo0OO000OO._.(true);
			int num = this.o_00OOO.o__.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (this.o_00OOO.o__.().GetItemChecked(i))
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += ",";
					}
					text = text + "[" + this.o_00OOO.o__.().Items[i].ToString() + "]";
				}
			}
			this.O0O_.O__0o..Fields = text;
			if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK)
			{
				this.O0O_.O__0o..NewTableName = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
				this.O0O_.O__0o..NewTableCaption = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
				if (this.O0O_.O__0o..Import() && MessageBox.Show("已经成功导入，是否继续导入其它表？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				{
					base.DialogResult = DialogResult.OK;
				}
			}
		}

		// Token: 0x060033A2 RID: 13218 RVA: 0x00160EAC File Offset: 0x0015F0AC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			bool @checked = this.o_00OOO.o__.().Checked;
			int num = this.o_00OOO.o__.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				this.o_00OOO.o__.().SetItemChecked(i, @checked);
			}
		}

		// Token: 0x060033A3 RID: 13219 RVA: 0x00160EF1 File Offset: 0x0015F0F1
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040014AD RID: 5293
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040014AE RID: 5294
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x040014AF RID: 5295
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040014B0 RID: 5296
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014B1 RID: 5297
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014B2 RID: 5298
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040014B3 RID: 5299
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040014B4 RID: 5300
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040014B5 RID: 5301
		internal Importer <<EMPTY_NAME>>;

		// Token: 0x040014B6 RID: 5302
		private OleDbConnection <<EMPTY_NAME>>;
	}
}
