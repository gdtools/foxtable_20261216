using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ADODB;
using ADOX;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Foxtable.RibbonMenu;
using Microsoft.VisualBasic.CompilerServices;
using MSDASC;

namespace Foxtable
{
	// Token: 0x02000342 RID: 834
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3000O\u3000 : Form
	{
		// Token: 0x060032D9 RID: 13017 RVA: 0x0015A80C File Offset: 0x00158A0C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oO.oooo0. != null)
				{
					this.oO.oooo0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060032DA RID: 13018 RVA: 0x0015A84C File Offset: 0x00158A4C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.Oo__oO.0.(new C1Button());
			this.o0o_0.O_oO00_o.(new C1ComboBox());
			this.o0o_0.O_oO00_o.(new C1Button());
			this.o_oO.0.(new C1Button());
			this.o0o_0.O_oO00_o.(new System.Windows.Forms.Label());
			this.O_O00.o____00.(new C1TextBox());
			this.o0o_0.O_oO00_o.(new C1CheckBox());
			this.o0o_0.O_oO00_o.(new C1FlexGrid());
			((ISupportInitialize)this.o0_O._O_O__.()).BeginInit();
			((ISupportInitialize)this.o_o_.o.()).BeginInit();
			((ISupportInitialize)this.O.O_Oo_00_o.()).BeginInit();
			((ISupportInitialize)this.oo.o_o_o00.()).BeginInit();
			((ISupportInitialize)this.o_o_.o.()).BeginInit();
			((ISupportInitialize)this.o_o_.o.()).BeginInit();
			((ISupportInitialize)this.o_o_.o.()).BeginInit();
			base.SuspendLayout();
			this.o0_O._O_O__.().Location = new Point(18, 548);
			this.o0_O._O_O__.().Margin = new Padding(4);
			this.o0_O._O_O__.().Name = "Button1";
			this.o0_O._O_O__.().Size = new Size(112, 34);
			this.o0_O._O_O__.().TabIndex = 4;
			this.o0_O._O_O__.().Text = "删除列";
			this.o0_O._O_O__.().UseVisualStyleBackColor = true;
			this.o_o_.o.().AllowSpinLoop = false;
			this.o_o_.o.().Cursor = Cursors.Arrow;
			this.o_o_.o.().DropDownStyle = DropDownStyle.DropDownList;
			this.o_o_.o.().GapHeight = 0;
			this.o_o_.o.().ImagePadding = new Padding(0);
			this.o_o_.o.().ItemsDisplayMember = "";
			this.o_o_.o.().ItemsValueMember = "";
			this.o_o_.o.().Location = new Point(22, 19);
			this.o_o_.o.().Margin = new Padding(4);
			this.o_o_.o.().Name = "lstTables";
			this.o_o_.o.().Size = new Size(561, 26);
			this.o_o_.o.().TabIndex = 0;
			this.o_o_.o.().Tag = null;
			this.O.O_Oo_00_o.().DialogResult = DialogResult.Cancel;
			this.O.O_Oo_00_o.().Location = new Point(806, 548);
			this.O.O_Oo_00_o.().Margin = new Padding(4);
			this.O.O_Oo_00_o.().Name = "Button3";
			this.O.O_Oo_00_o.().Size = new Size(112, 34);
			this.O.O_Oo_00_o.().TabIndex = 6;
			this.O.O_Oo_00_o.().Text = "取消";
			this.O.O_Oo_00_o.().UseVisualStyleBackColor = true;
			this.oo.o_o_o00.().Location = new Point(684, 548);
			this.oo.o_o_o00.().Margin = new Padding(4);
			this.oo.o_o_o00.().Name = "Button2";
			this.oo.o_o_o00.().Size = new Size(112, 34);
			this.oo.o_o_o00.().TabIndex = 5;
			this.oo.o_o_o00.().Text = "确定";
			this.oo.o_o_o00.().UseVisualStyleBackColor = true;
			this.o_o_.o.().AutoSize = true;
			this.o_o_.o.().Location = new Point(608, 23);
			this.o_o_.o.().Margin = new Padding(4, 0, 4, 0);
			this.o_o_.o.().Name = "Label2";
			this.o_o_.o.().Size = new Size(53, 18);
			this.o_o_.o.().TabIndex = 43;
			this.o_o_.o.().Text = "行数:";
			this.o_o_.o.().Location = new Point(669, 19);
			this.o_o_.o.().Margin = new Padding(4);
			this.o_o_.o.().Name = "TextBox1";
			this.o_o_.o.().Size = new Size(102, 26);
			this.o_o_.o.().TabIndex = 1;
			this.o_o_.o.().Tag = null;
			this.o_o_.o.().Value = "10";
			this.o_o_.o.().AutoSize = true;
			this.o_o_.o.().BorderStyle = BorderStyle.None;
			this.o_o_.o.().Location = new Point(806, 21);
			this.o_o_.o.().Margin = new Padding(4);
			this.o_o_.o.().Name = "chkAll";
			this.o_o_.o.().Size = new Size(106, 22);
			this.o_o_.o.().TabIndex = 2;
			this.o_o_.o.().Text = "全部导入";
			this.o_o_.o.().UseVisualStyleBackColor = true;
			this.o_o_.o.().Value = null;
			this.o_o_.o.().AllowDragging = AllowDraggingEnum.None;
			this.o_o_.o.().AllowEditing = false;
			this.o_o_.o.().AllowSorting = AllowSortingEnum.None;
			this.o_o_.o.().ColumnInfo = "0,0,0,0,0,135,Columns:";
			this.o_o_.o.().Location = new Point(18, 64);
			this.o_o_.o.().Name = "grid";
			this.o_o_.o.().Rows.Count = 2;
			this.o_o_.o.().Rows.DefaultSize = 19;
			this.o_o_.o.().SelectionMode = SelectionModeEnum.Column;
			this.o_o_.o.().Size = new Size(894, 450);
			this.o_o_.o.().TabIndex = 44;
			base.AutoScaleDimensions = new SizeF(9f, 18f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(940, 600);
			base.Controls.Add(this.o_o_.o.());
			base.Controls.Add(this.o_o_.o.());
			base.Controls.Add(this.o_o_.o.());
			base.Controls.Add(this.o_o_.o.());
			base.Controls.Add(this.o0_O._O_O__.());
			base.Controls.Add(this.o_o_.o.());
			base.Controls.Add(this.O.O_Oo_00_o.());
			base.Controls.Add(this.oo.o_o_o00.());
			base.Margin = new Padding(4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "_o......o";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "导入";
			((ISupportInitialize)this.o0_O._O_O__.()).EndInit();
			((ISupportInitialize)this.o_o_.o.()).EndInit();
			((ISupportInitialize)this.O.O_Oo_00_o.()).EndInit();
			((ISupportInitialize)this.oo.o_o_o00.()).EndInit();
			((ISupportInitialize)this.o_o_.o.()).EndInit();
			((ISupportInitialize)this.o_o_.o.()).EndInit();
			((ISupportInitialize)this.o_o_.o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060032DB RID: 13019 RVA: 0x0015AEBE File Offset: 0x001590BE
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_O00.o____00.;
		}

		// Token: 0x060032DC RID: 13020 RVA: 0x0015AEC8 File Offset: 0x001590C8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0_O._O_O__.);
			C1Button o_O00.o____00. = this.O_O00.o____00.;
			if (o_O00.o____00. != null)
			{
				o_O00.o____00..Click -= value;
			}
			this.O_O00.o____00. = A_0;
			o_O00.o____00. = this.O_O00.o____00.;
			if (o_O00.o____00. != null)
			{
				o_O00.o____00..Click += value;
			}
		}

		// Token: 0x060032DD RID: 13021 RVA: 0x0015AF0B File Offset: 0x0015910B
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_O00.o____00.;
		}

		// Token: 0x060032DE RID: 13022 RVA: 0x0015AF14 File Offset: 0x00159114
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O00OO_o.OoOO.);
			C1ComboBox o_O00.o____00. = this.O_O00.o____00.;
			if (o_O00.o____00. != null)
			{
				o_O00.o____00..SelectedIndexChanged -= value;
			}
			this.O_O00.o____00. = A_0;
			o_O00.o____00. = this.O_O00.o____00.;
			if (o_O00.o____00. != null)
			{
				o_O00.o____00..SelectedIndexChanged += value;
			}
		}

		// Token: 0x060032DF RID: 13023 RVA: 0x0015AF57 File Offset: 0x00159157
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0O0o.0OO_.;
		}

		// Token: 0x060032E0 RID: 13024 RVA: 0x0015AF5F File Offset: 0x0015915F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o0O0o.0OO_. = A_0;
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x0015AF68 File Offset: 0x00159168
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0_.o_OoO_.;
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x0015AF70 File Offset: 0x00159170
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooOO.o_0.);
			C1Button c1Button = this.o0_.o_OoO_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0_.o_OoO_. = A_0;
			c1Button = this.o0_.o_OoO_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060032E3 RID: 13027 RVA: 0x0015AFB3 File Offset: 0x001591B3
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Label <<EMPTY_NAME>>()
		{
			return this.O_O00.o____00.;
		}

		// Token: 0x060032E4 RID: 13028 RVA: 0x0015AFBB File Offset: 0x001591BB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.Label A_0)
		{
			this.O_O00.o____00. = A_0;
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x0015AFC4 File Offset: 0x001591C4
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O_O00.o____00.;
		}

		// Token: 0x060032E6 RID: 13030 RVA: 0x0015AFCC File Offset: 0x001591CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			EventHandler value = new EventHandler(this.O_O00.o____00.);
			C1TextBox o_O00.o____00. = this.O_O00.o____00.;
			if (o_O00.o____00. != null)
			{
				o_O00.o____00..Validated -= value;
			}
			this.O_O00.o____00. = A_0;
			o_O00.o____00. = this.O_O00.o____00.;
			if (o_O00.o____00. != null)
			{
				o_O00.o____00..Validated += value;
			}
		}

		// Token: 0x060032E7 RID: 13031 RVA: 0x0015B00F File Offset: 0x0015920F
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O_O00.o____00.;
		}

		// Token: 0x060032E8 RID: 13032 RVA: 0x0015B018 File Offset: 0x00159218
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.o.__oo00_OOOoo.);
			C1CheckBox o_O00.o____00. = this.O_O00.o____00.;
			if (o_O00.o____00. != null)
			{
				o_O00.o____00..CheckedChanged -= value;
			}
			this.O_O00.o____00. = A_0;
			o_O00.o____00. = this.O_O00.o____00.;
			if (o_O00.o____00. != null)
			{
				o_O00.o____00..CheckedChanged += value;
			}
		}

		// Token: 0x060032E9 RID: 13033 RVA: 0x0015B05B File Offset: 0x0015925B
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O_O00.o____00.;
		}

		// Token: 0x060032EA RID: 13034 RVA: 0x0015B063 File Offset: 0x00159263
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.O_O00.o____00. = A_0;
		}

		// Token: 0x060032EB RID: 13035 RVA: 0x0015B06C File Offset: 0x0015926C
		internal string <<EMPTY_NAME>>()
		{
			return this.oO.oooo0..ConnectionString;
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x0015B079 File Offset: 0x00159279
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.oO.oooo0..ConnectionString = A_0;
		}

		// Token: 0x060032ED RID: 13037 RVA: 0x0015B088 File Offset: 0x00159288
		internal bool <<EMPTY_NAME>>()
		{
			checked
			{
				try
				{
					this.oO.oooo0..Open();
					this.o_o_.o.().Items.Add("请选择要导入的表...");
					string filterExpression = "[TABLE_TYPE]='TABLE' Or [TABLE_TYPE]='VIEW'";
					DataTable dataTable;
					if (O__OO0__O.OO_.0oo00Oo0O_.(this.oO.oooo0.))
					{
						O__OO0__O.OO_.0oo00Oo0O_.(this.oO.oooo0..ConnectionString);
						DbDataAdapter dbDataAdapter = new OleDbDataAdapter("select owner,table_name from all_tables where owner not LIKE '%SYS%'", this.oO.oooo0.);
						dataTable = new DataTable();
						dbDataAdapter.Fill(dataTable);
						try
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								this.o_o_.o.().Items.Add(string.Concat(new string[]
								{
									"\"",
									dataRow["OWNER"].ToString(),
									"\".\"",
									dataRow["TABLE_NAME"].ToString(),
									"\""
								}));
							}
							goto IL_16F;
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
					dataTable = this.oO.oooo0..GetSchema("Tables");
					DataRow[] array = dataTable.Select(filterExpression);
					for (int i = 0; i < array.Length; i++)
					{
						string text = Conversions.ToString(array[i]["TABLE_NAME"]);
						if (!O__OO0__O.O0O0.o_..Contains(text) && !text.StartsWith("~"))
						{
							this.o_o_.o.().Items.Add(text);
						}
					}
					IL_16F:
					if (this.o_o_.o.().Items.Count > 0)
					{
						this.o_o_.o.().SelectedIndex = 0;
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
					return false;
				}
				finally
				{
					if (this.oO.oooo0..State == ConnectionState.Open)
					{
						this.oO.oooo0..Close();
					}
				}
				return true;
			}
		}

		// Token: 0x060032EE RID: 13038 RVA: 0x0015B2AC File Offset: 0x001594AC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o_o_.o.().SelectedIndex == 0)
			{
				this.o_o_.o.().DataSource = null;
				return;
			}
			int value;
			if (!int.TryParse(this.o_o_.o.().Text, out value))
			{
				value = 10;
			}
			OleDbDataAdapter oleDbDataAdapter;
			if (!this.o_o_.o.().Checked)
			{
				string selectCommandText;
				if (O__OO0__O.OO_.0oo00Oo0O_.(this.oO.oooo0.))
				{
					selectCommandText = "Select * From " + this.o_o_.o.().SelectedItem.ToString() + " Where ROWNUM <= " + Conversions.ToString(value);
				}
				else
				{
					selectCommandText = string.Concat(new string[]
					{
						"Select Top ",
						Conversions.ToString(value),
						" * From [",
						this.o_o_.o.().SelectedItem.ToString(),
						"]"
					});
				}
				oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, this.oO.oooo0.);
			}
			else
			{
				string selectCommandText2;
				if (O__OO0__O.OO_.0oo00Oo0O_.(this.oO.oooo0.))
				{
					selectCommandText2 = "Select * From " + this.o_o_.o.().SelectedItem.ToString();
				}
				else
				{
					selectCommandText2 = "Select * From [" + this.o_o_.o.().SelectedItem.ToString() + "]";
				}
				oleDbDataAdapter = new OleDbDataAdapter(selectCommandText2, this.oO.oooo0.);
			}
			DataTable dataTable = new DataTable();
			oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
			oleDbDataAdapter.Fill(dataTable);
			this.o_o_.o.().DataSource = dataTable;
			this.o_o_.o.().AutoSizeCols(15);
		}

		// Token: 0x060032EF RID: 13039 RVA: 0x0015B408 File Offset: 0x00159608
		internal bool <<EMPTY_NAME>>()
		{
			Connection connection = new ConnectionClass();
			DataLinks dataLinks = new DataLinksClass();
			connection.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;";
			try
			{
				IDataSourceLocator dataSourceLocator = dataLinks;
				object obj = connection;
				if (dataSourceLocator.PromptEdit(ref obj) && Operators.CompareString(connection.ConnectionString, "Provider=Microsoft.Jet.OLEDB.4.0;", true) != 0)
				{
					this.o0o_0.O_oO00_o.(connection.ConnectionString);
					return true;
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			return false;
		}

		// Token: 0x060032F0 RID: 13040 RVA: 0x0015B48C File Offset: 0x0015968C
		public o\u3000\u3002\u3000O\u3000(string A_0)
		{
			base.FormClosed += this.oo.o_o_o00.;
			this.oO.oooo0. = new OleDbConnection();
			this.o_o_.o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o0o_0.O_oO00_o.(A_0);
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x0015B4E0 File Offset: 0x001596E0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o_o_.o.().SelectedIndex >= 1)
			{
				if (this.o_o_.o.().Cols.Fixed == this.o_o_.o.().Cols.Count)
				{
					MessageBox.Show("没有数据可导入！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002(this.o_o_.o.().SelectedItem.ToString(), "");
				o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.oo0OO000OO._.(true);
				string str = "_Identify";
				List<string> list = new List<string>();
				if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK)
				{
					string text = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
					string text2 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
					OOoOO__0_O_0O oooOO__0_O_0O = new OOoOO__0_O_0O(O00O0_oo_.O_._0o_Oo0.(), false, true);
					try
					{
						this.Cursor = Cursors.WaitCursor;
						Foxtable.RibbonMenu.StatusBar.Message1 = "正在导入...";
						Application.DoEvents();
						oooOO__0_O_0O.O0._OO_0.().Open("", "", "", -1);
						oooOO__0_O_0O.O0._OO_0.().ActiveConnection = oooOO__0_O_0O.O0._OO_0.();
						Table table = new TableClass();
						Index index = new IndexClass();
						table.Name = "~TMPCLP" + text;
						table.Columns.Append("_Identify", ADOX.DataTypeEnum.adInteger, 0);
						table.Columns.Append("_Locked", ADOX.DataTypeEnum.adBoolean, 0);
						index.Name = "PrimaryKey";
						index.Columns.Append("_Identify", ADOX.DataTypeEnum.adVarWChar, 0);
						index.PrimaryKey = true;
						index.Unique = true;
						table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
						int @fixed = this.o_o_.o.().Cols.Fixed;
						int num = this.o_o_.o.().Cols.Count - 1;
						for (int i = @fixed; i <= num; i++)
						{
							DataColumn dataColumn = ((DataTable)this.o_o_.o.().DataSource).Columns[this.o_o_.o.().Cols[i].Name];
							if (!O__OO0__O.oO0.o0O..Contains(dataColumn.ColumnName))
							{
								string left = dataColumn.DataType.Name.ToLower();
								if (Operators.CompareString(left, "string", true) == 0)
								{
									if (dataColumn.MaxLength == -1 | dataColumn.MaxLength > 255)
									{
										table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adLongVarWChar, 0);
									}
									else
									{
										table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adVarWChar, dataColumn.MaxLength);
									}
								}
								else if (Operators.CompareString(left, "datetime", true) == 0)
								{
									table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adDate, 0);
								}
								else if (Operators.CompareString(left, "boolean", true) == 0)
								{
									table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adBoolean, 0);
								}
								else if (Operators.CompareString(left, "byte", true) == 0)
								{
									table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
								}
								else if (Operators.CompareString(left, "int16", true) == 0)
								{
									table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adSmallInt, 0);
								}
								else if (Operators.CompareString(left, "int32", true) == 0)
								{
									table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adInteger, 0);
								}
								else if (Operators.CompareString(left, "int64", true) == 0)
								{
									if (this.o_o_.o.().IndexOf("Microsoft.Jet.OLEDB.4.0", StringComparison.CurrentCultureIgnoreCase) >= 0 || this.o_o_.o.().IndexOf("Microsoft.ACE.OLEDB.12.0", StringComparison.CurrentCultureIgnoreCase) >= 0)
									{
										table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adDouble, 0);
									}
									else
									{
										table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adBigInt, 0);
									}
								}
								else if (Operators.CompareString(left, "single", true) == 0)
								{
									table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adSingle, 0);
								}
								else if (Operators.CompareString(left, "double", true) == 0)
								{
									table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adDouble, 0);
								}
								else
								{
									if (Operators.CompareString(left, "decimal", true) != 0)
									{
										goto IL_4B0;
									}
									table.Columns.Append(dataColumn.ColumnName, ADOX.DataTypeEnum.adNumeric, 0);
									table.Columns[dataColumn.ColumnName].Precision = 28;
									table.Columns[dataColumn.ColumnName].NumericScale = this.o_o_.o.(dataColumn.ColumnName);
								}
								if (dataColumn.DataType != typeof(bool))
								{
									table.Columns[dataColumn.ColumnName].Attributes = ColumnAttributesEnum.adColNullable;
								}
								str = str + "," + dataColumn.ColumnName;
								list.Add(dataColumn.ColumnName);
							}
							IL_4B0:;
						}
						_Connection connection = oooOO__0_O_0O.O0._OO_0.();
						string commandText = string.Concat(new string[]
						{
							"Delete * From [",
							o0oO0O0_0__.Oo_.O.(),
							"] Where [Table]  = '",
							table.Name,
							"'"
						});
						object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
						connection.Execute(commandText, out objectValue, -1);
						_Connection connection2 = oooOO__0_O_0O.O0._OO_0.();
						string commandText2 = string.Concat(new string[]
						{
							"Insert into [",
							o0oO0O0_0__.Oo_.O.(),
							"] ([Table],[Identify]) values ('",
							table.Name,
							"', 1)"
						});
						objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
						connection2.Execute(commandText2, out objectValue, -1);
						oooOO__0_O_0O.O0._OO_0.().Tables.Append(table);
						oooOO__0_O_0O.O0._OO_0.().Close();
						O00O0_oo_.O_._0o_Oo0.().Open();
						OooOOo.o_o_.O_.(O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.DataTables, O00O0_oo_.o0._OO.(), "~TMPCLP" + text, true, OO_00oOO.User, O00O0_oo_.O___.O_0OoO., O00O0_oo_.O_._0o_Oo0.(), false);
						O00O0_oo_.O_._0o_Oo0.().Close();
						OO_00oOO.DataTables[text].Oo0O._.();
						try
						{
							foreach (object obj in ((DataTable)this.o_o_.o.().DataSource).Rows)
							{
								DataRow dataRow = (DataRow)obj;
								DataTable dataTable = O00O0_oo_.o0._OO.().Tables[text];
								DataRow dataRow2 = dataTable.NewRow();
								int num2;
								num2++;
								try
								{
									foreach (string columnName in list)
									{
										dataRow2[columnName] = RuntimeHelpers.GetObjectValue(dataRow[columnName]);
									}
								}
								finally
								{
									List<string>.Enumerator enumerator2;
									((IDisposable)enumerator2).Dispose();
								}
								dataTable.Rows.Add(dataRow2);
								dataTable = null;
								if (num2 % 100 == 0)
								{
									Foxtable.RibbonMenu.StatusBar.Message1 = "正在导入，已经完成" + Conversions.ToString(num2) + "条记录...";
									Application.DoEvents();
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
						Foxtable.RibbonMenu.StatusBar.Message1 = "导入完成，正在保存数据...";
						Application.DoEvents();
						OO_00oOO.DataTables[text].o_o_0__.oO0O_.(false, true);
						OO_00oOO.DataTables[text].Caption = text2;
						OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[text]);
						Main.O0.oOO00..O.0o_Oo0__.(text, true, false);
						Main.O0.oOO00..oO00_.O.().SelectedIndex = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
						if (Operators.CompareString(text2, "", true) > 0)
						{
							OO_00oOO.DataTables[text].o0O_oO0._.(false);
						}
						O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
						oooOO__0_O_0O.O_.0O0ooo_o.();
						if (MessageBox.Show("已经成功导入，是否继续导入其它表？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
						{
							base.DialogResult = DialogResult.OK;
						}
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
					}
					finally
					{
						if (oooOO__0_O_0O.O0._OO_0.().State == 1)
						{
							oooOO__0_O_0O.O0._OO_0.().Close();
						}
						if (O00O0_oo_.O_._0o_Oo0.().State == ConnectionState.Open)
						{
							O00O0_oo_.O_._0o_Oo0.().Close();
						}
						Foxtable.RibbonMenu.StatusBar.Message1 = "";
						this.Cursor = Cursors.Default;
					}
				}
			}
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x0015BD40 File Offset: 0x00159F40
		private byte <<EMPTY_NAME>>(string A_0)
		{
			Catalog catalog = new CatalogClass();
			Connection connection = new ConnectionClass();
			try
			{
				connection.ConnectionString = this.oO.oooo0..ConnectionString;
				connection.Open("", "", "", -1);
				catalog.ActiveConnection = connection;
				string text = this.o_o_.o.().SelectedItem.ToString();
				string provider = connection.Provider;
				if (provider.StartsWith("OraOLEDB", StringComparison.CurrentCultureIgnoreCase) || provider.StartsWith("MSDAORA", StringComparison.CurrentCultureIgnoreCase))
				{
					text = text.Replace("\"", "");
					text = text.Substring(text.IndexOf(".") + 1);
				}
				return catalog.Tables[text].Columns[A_0].NumericScale;
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				if (connection.State == 1)
				{
					connection.Close();
				}
			}
			return 4;
		}

		// Token: 0x060032F3 RID: 13043 RVA: 0x0015BE50 File Offset: 0x0015A050
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o_o_.o.().Col >= this.o_o_.o.().Cols.Fixed)
			{
				int leftCol = this.o_o_.o.().Selection.LeftCol;
				int rightCol = this.o_o_.o.().Selection.RightCol;
				int num = leftCol;
				int num2 = rightCol;
				for (int i = num; i <= num2; i++)
				{
					this.o_o_.o.().Cols.Remove(leftCol);
				}
			}
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x0015BEC6 File Offset: 0x0015A0C6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O00OO_o.OoOO.(null, null);
		}

		// Token: 0x060032F5 RID: 13045 RVA: 0x0015BED0 File Offset: 0x0015A0D0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o_o_.o.().Modified)
			{
				this.O00OO_o.OoOO.(null, null);
				this.o_o_.o.().Modified = false;
			}
		}

		// Token: 0x060032F6 RID: 13046 RVA: 0x0015BEF3 File Offset: 0x0015A0F3
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001463 RID: 5219
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001464 RID: 5220
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001465 RID: 5221
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001466 RID: 5222
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001467 RID: 5223
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001468 RID: 5224
		[CompilerGenerated]
		private System.Windows.Forms.Label <<EMPTY_NAME>>;

		// Token: 0x04001469 RID: 5225
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400146A RID: 5226
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400146B RID: 5227
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400146C RID: 5228
		private OleDbConnection <<EMPTY_NAME>>;
	}
}
