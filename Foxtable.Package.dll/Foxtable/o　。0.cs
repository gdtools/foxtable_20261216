using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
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
	// Token: 0x02000380 RID: 896
	[DesignerGenerated]
	internal partial class o\u3000\u30020 : Form
	{
		// Token: 0x06003920 RID: 14624 RVA: 0x00189D3B File Offset: 0x00187F3B
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.o_0_.O__. != null)
			{
				this.o_0_.O__..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06003921 RID: 14625 RVA: 0x00189D5C File Offset: 0x00187F5C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0000_O.o.(new SplitContainer());
			this.O0000_O.o.(new ListBox());
			this.O0000_O.o.(new C1FlexGrid());
			this.O000.o_o_O.(new C1Button());
			this.O0000_O.o.(new C1Button());
			this.O0000_O.o.(new Label());
			this.O_O.Oo.().Panel1.SuspendLayout();
			this.O_O.Oo.().Panel2.SuspendLayout();
			this.O_O.Oo.().SuspendLayout();
			((ISupportInitialize)this.O_O.Oo.()).BeginInit();
			base.SuspendLayout();
			this.O_O.Oo.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.O_O.Oo.().FixedPanel = FixedPanel.Panel1;
			this.O_O.Oo.().Location = new Point(0, 0);
			this.O_O.Oo.().Name = "SplitContainer1";
			this.O_O.Oo.().Panel1.Controls.Add(this.O_O.Oo.());
			this.O_O.Oo.().Panel2.Controls.Add(this.O_O.Oo.());
			this.O_O.Oo.().Size = new Size(860, 523);
			this.O_O.Oo.().SplitterDistance = 216;
			this.O_O.Oo.().TabIndex = 0;
			this.O_O.Oo.().Dock = DockStyle.Fill;
			this.O_O.Oo.().FormattingEnabled = true;
			this.O_O.Oo.().IntegralHeight = false;
			this.O_O.Oo.().ItemHeight = 12;
			this.O_O.Oo.().Location = new Point(0, 0);
			this.O_O.Oo.().Name = "TableList";
			this.O_O.Oo.().Size = new Size(216, 523);
			this.O_O.Oo.().TabIndex = 0;
			this.O_O.Oo.().ColumnInfo = "10,1,0,0,0,0,Columns:";
			this.O_O.Oo.().Dock = DockStyle.Fill;
			this.O_O.Oo.().Location = new Point(0, 0);
			this.O_O.Oo.().Name = "C1FlexGrid1";
			this.O_O.Oo.().Rows.DefaultSize = 19;
			this.O_O.Oo.().Size = new Size(640, 523);
			this.O_O.Oo.().TabIndex = 0;
			this.O_O.Oo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.O_O.Oo.().Location = new Point(86, 537);
			this.O_O.Oo.().Name = "btnDelete";
			this.O_O.Oo.().Size = new Size(75, 23);
			this.O_O.Oo.().TabIndex = 3;
			this.O_O.Oo.().Text = "删除";
			this.O_O.Oo.().UseVisualStyleBackColor = true;
			this.oO__.o__Oo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oO__.o__Oo.().Location = new Point(5, 537);
			this.oO__.o__Oo.().Name = "btnRename";
			this.oO__.o__Oo.().Size = new Size(75, 23);
			this.oO__.o__Oo.().TabIndex = 2;
			this.oO__.o__Oo.().Text = "重命名";
			this.oO__.o__Oo.().UseVisualStyleBackColor = true;
			this.O_O.Oo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.O_O.Oo.().AutoSize = true;
			this.O_O.Oo.().ForeColor = Color.Red;
			this.O_O.Oo.().Location = new Point(681, 542);
			this.O_O.Oo.().Name = "Label1";
			this.O_O.Oo.().Size = new Size(167, 12);
			this.O_O.Oo.().TabIndex = 1;
			this.O_O.Oo.().Text = "提示：这里只显示100行的数据";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(860, 566);
			base.Controls.Add(this.O_O.Oo.());
			base.Controls.Add(this.O_O.Oo.());
			base.Controls.Add(this.oO__.o__Oo.());
			base.Controls.Add(this.O_O.Oo.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O0..0...";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "数据源预览";
			this.O_O.Oo.().Panel1.ResumeLayout(false);
			this.O_O.Oo.().Panel2.ResumeLayout(false);
			this.O_O.Oo.().ResumeLayout(false);
			((ISupportInitialize)this.O_O.Oo.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003922 RID: 14626 RVA: 0x0018A1CD File Offset: 0x001883CD
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.o_0_.O__.;
		}

		// Token: 0x06003923 RID: 14627 RVA: 0x0018A1D5 File Offset: 0x001883D5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.o_0_.O__. = A_0;
		}

		// Token: 0x06003924 RID: 14628 RVA: 0x0018A1DE File Offset: 0x001883DE
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o_0_.O__.;
		}

		// Token: 0x06003925 RID: 14629 RVA: 0x0018A1E8 File Offset: 0x001883E8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			EventHandler value = new EventHandler(this.oo__o.__o0.);
			ListBox listBox = this.o_0_.O__.;
			if (listBox != null)
			{
				listBox.SelectedIndexChanged -= value;
			}
			this.o_0_.O__. = A_0;
			listBox = this.o_0_.O__.;
			if (listBox != null)
			{
				listBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06003926 RID: 14630 RVA: 0x0018A22B File Offset: 0x0018842B
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.o_0_.O__.;
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x0018A233 File Offset: 0x00188433
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.o_0_.O__. = A_0;
		}

		// Token: 0x06003928 RID: 14632 RVA: 0x0018A23C File Offset: 0x0018843C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_0_.O__.;
		}

		// Token: 0x06003929 RID: 14633 RVA: 0x0018A244 File Offset: 0x00188444
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_0_.O__. = A_0;
		}

		// Token: 0x0600392A RID: 14634 RVA: 0x0018A24D File Offset: 0x0018844D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0000_O.o.;
		}

		// Token: 0x0600392B RID: 14635 RVA: 0x0018A258 File Offset: 0x00188458
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO__.o__Oo.);
			C1Button o0000_O.o. = this.O0000_O.o.;
			if (o0000_O.o. != null)
			{
				o0000_O.o..Click -= value;
			}
			this.O0000_O.o. = A_0;
			o0000_O.o. = this.O0000_O.o.;
			if (o0000_O.o. != null)
			{
				o0000_O.o..Click += value;
			}
		}

		// Token: 0x0600392C RID: 14636 RVA: 0x0018A29B File Offset: 0x0018849B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O000.o_o_O.;
		}

		// Token: 0x0600392D RID: 14637 RVA: 0x0018A2A4 File Offset: 0x001884A4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO0_._0oo_.);
			C1Button o000.o_o_O. = this.O000.o_o_O.;
			if (o000.o_o_O. != null)
			{
				o000.o_o_O..Click -= value;
			}
			this.O000.o_o_O. = A_0;
			o000.o_o_O. = this.O000.o_o_O.;
			if (o000.o_o_O. != null)
			{
				o000.o_o_O..Click += value;
			}
		}

		// Token: 0x0600392E RID: 14638 RVA: 0x0018A2E8 File Offset: 0x001884E8
		internal o\u3000\u30020(string A_0)
		{
			base.FormClosed += this.O_O.Oo.;
			this.O._0Oo0oO. = 10;
			this.O_O.Oo.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o_0_.O__. = A_0.Trim();
			this.O_O.Oo.().Visible = false;
			this.oO__.o__Oo.().Visible = false;
		}

		// Token: 0x0600392F RID: 14639 RVA: 0x0018A354 File Offset: 0x00188554
		internal o\u3000\u30020(OleDbConnection A_0, OO00OOO A_1, string A_2)
		{
			base.FormClosed += this.O_O.Oo.;
			this.O._0Oo0oO. = 10;
			this.O_O.Oo.();
			this.o_0_.O__. = A_0;
			this.O._0Oo0oO. = A_1;
			this.O.__0_. = A_2;
			if (this.o_0_.O__. == null)
			{
				this.O_O.Oo.().Visible = false;
				this.oO__.o__Oo.().Visible = false;
			}
		}

		// Token: 0x06003930 RID: 14640 RVA: 0x0018A3BC File Offset: 0x001885BC
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				if (this.o_0_.O__. == null && this.O._0Oo0oO. == null)
				{
					if (this.o_0_.O__..StartsWith("http://", StringComparison.OrdinalIgnoreCase) || this.o_0_.O__..StartsWith("https://", StringComparison.OrdinalIgnoreCase))
					{
						this.O._0Oo0oO. = new OO00OOO(this.o_0_.O__.);
					}
					else
					{
						this.o_0_.O__. = new OleDbConnection(this.o_0_.O__.);
					}
				}
				if (this.o_0_.O__. != null)
				{
					this.o_0_.O__..Open();
					DataTable dataTable;
					if (O__OO0__O.OO_.0oo00Oo0O_.(this.o_0_.O__.))
					{
						O__OO0__O.OO_.0oo00Oo0O_.(this.o_0_.O__..ConnectionString);
						DbDataAdapter dbDataAdapter = new OleDbDataAdapter("select owner,table_name from all_tables where owner not LIKE '%SYS%'", this.o_0_.O__.);
						dataTable = new DataTable();
						dbDataAdapter.Fill(dataTable);
						try
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								this.O_O.Oo.().Items.Add(string.Concat(new string[]
								{
									"\"",
									dataRow["OWNER"].ToString(),
									"\".\"",
									dataRow["TABLE_NAME"].ToString(),
									"\""
								}));
							}
							goto IL_23F;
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
					dataTable = this.o_0_.O__..GetSchema("Tables");
					string filterExpression;
					if (this.o_0_.O__. == null)
					{
						filterExpression = "[TABLE_TYPE]='TABLE' Or [TABLE_TYPE]='VIEW'";
					}
					else
					{
						filterExpression = "[TABLE_TYPE]='TABLE'";
					}
					foreach (DataRow dataRow2 in dataTable.Select(filterExpression))
					{
						string text = Conversions.ToString(dataRow2["TABLE_NAME"]);
						if (!dataRow2.IsNull("TABLE_SCHEMA") && Operators.CompareString(dataRow2["TABLE_SCHEMA"].ToString(), "dbo", true) != 0)
						{
							text = string.Concat(new string[]
							{
								"[",
								dataRow2["TABLE_SCHEMA"].ToString(),
								"].[",
								text,
								"]"
							});
						}
						if (!O__OO0__O.O0O0.o_..Contains(text) && !text.StartsWith("~"))
						{
							this.O_O.Oo.().Items.Add(text);
						}
					}
					IL_23F:
					this.o_0_.O__..Close();
				}
				else
				{
					List<string> list = this.O._0Oo0oO..o_oo0O.0.();
					try
					{
						foreach (string text2 in list)
						{
							if (!O__OO0__O.O0O0.o_..Contains(text2) && !text2.StartsWith("~"))
							{
								this.O_O.Oo.().Items.Add(text2);
							}
						}
					}
					finally
					{
						List<string>.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
				}
				if (this.O_O.Oo.().Items.Count > 0)
				{
					this.O_O.Oo.().SelectedIndex = 0;
				}
				base.ShowDialog();
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				base.Close();
			}
		}

		// Token: 0x06003931 RID: 14641 RVA: 0x0018A714 File Offset: 0x00188914
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			DataTable dataTable = new DataTable();
			if (this.O_O.Oo.().SelectedItem != null)
			{
				string text = Conversions.ToString(this.O_O.Oo.().SelectedItem);
				if (this.o_0_.O__. != null)
				{
					if (!O__OO0__O.OO_.0oo00Oo0O_.(this.o_0_.O__.) && !text.StartsWith("["))
					{
						text = "[" + text + "]";
					}
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
					if (O__OO0__O.OO_.0oo00Oo0O_.(this.o_0_.O__.))
					{
						oleDbDataAdapter = new OleDbDataAdapter("Select * From " + text + " WHERE ROWNUM <= 100", this.o_0_.O__.);
					}
					else
					{
						oleDbDataAdapter = new OleDbDataAdapter("Select Top 10 * From " + text, this.o_0_.O__.);
					}
					oleDbDataAdapter.Fill(dataTable);
				}
				else
				{
					HttpClient httpClient = this.O._0Oo0oO..o_.O0O_O0o0.();
					httpClient.FormData["Datatable"] = text;
					httpClient.FormData["Top"] = "100";
					httpClient.FormData["Action"] = 2.ToString();
					httpClient.FormData["IgnoreSchema"] = "True";
					dataTable = httpClient.GetBaseDataTable();
					httpClient.Reset();
				}
				this.O_O.Oo.().BeginUpdate();
				this.O_O.Oo.().AutoResize = true;
				this.O_O.Oo.().DataSource = dataTable;
				int num = this.O_O.Oo.().Cols.Count - 1;
				int @fixed = this.O_O.Oo.().Cols.Fixed;
				for (int i = num; i >= @fixed; i += -1)
				{
					if (O__OO0__O.oO0.o0O..Contains(this.O_O.Oo.().Cols[i].Name))
					{
						this.O_O.Oo.().Cols.Remove(i);
					}
				}
				this.O_O.Oo.().EndUpdate();
				return;
			}
			this.O_O.Oo.().DataSource = null;
		}

		// Token: 0x06003932 RID: 14642 RVA: 0x0018A8DC File Offset: 0x00188ADC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O_O.Oo.().SelectedItem != null)
			{
				int selectedIndex = this.O_O.Oo.().SelectedIndex;
				string text = this.O_O.Oo.().SelectedItem.ToString();
				object obj = text;
				if (text.StartsWith("[") && text.EndsWith("]") && text.IndexOf("].[") > 0)
				{
					obj = text.Substring(text.LastIndexOf("].[") + 3).Trim(new char[]
					{
						']'
					});
				}
				if (OO_00oOO.InputValue(ref obj, "重命名", "请输入新的表名:"))
				{
					string text2 = obj.ToString();
					if (Operators.CompareString(text2, "", true) != 0 && Operators.CompareString(text2, text, true) != 0)
					{
						if (O__OO0__O.oO_OO0.OOoOO.(this.o_0_.O__.))
						{
							OleDbCommand oleDbCommand = new OleDbCommand(string.Concat(new string[]
							{
								"exec sp_rename '",
								text,
								"','",
								text2,
								"'"
							}), this.o_0_.O__.);
							try
							{
								this.o_0_.O__..Open();
								oleDbCommand.ExecuteNonQuery();
								goto IL_165;
							}
							catch (Exception a_)
							{
								O0_0_O__.o0OOo__._o.(a_, "");
								return;
							}
							finally
							{
								this.o_0_.O__..Close();
							}
						}
						OOoOO__0_O_0O oooOO__0_O_0O = new OOoOO__0_O_0O(this.o_0_.O__., false, false);
						oooOO__0_O_0O.O0._OO_0.().o.o00o_.(text).Name = text2;
						if (oooOO__0_O_0O.O_.oO0_0oOOOOO.(true, false) == 0)
						{
							return;
						}
						IL_165:
						if (text.StartsWith("[") && text.EndsWith("]") && text.IndexOf("].[") > 0)
						{
							text2 = text.Substring(0, text.LastIndexOf("].[")) + "].[" + text2 + "]";
						}
						this.O_O.Oo.().Items.Insert(selectedIndex, text2);
						this.O_O.Oo.().SelectedIndex = selectedIndex;
						this.O_O.Oo.().Items.RemoveAt(selectedIndex + 1);
						try
						{
							foreach (object obj2 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								if (Conversions.ToInteger(dataRow["Type"]) == 0 && Operators.CompareString(dataRow["DataSource"].ToString(), this.O.__0_., true) == 0)
								{
									OuterTableSetting outerTableSetting = new OuterTableSetting();
									O__OO0__O.oO_OO0.OOoOO.(outerTableSetting, dataRow["Property"].ToString(), '\v');
									if (Operators.CompareString(outerTableSetting.SourceTable, text, true) == 0)
									{
										outerTableSetting.SourceTable = text2;
										dataRow["Property"] = O__OO0__O.O.__.(outerTableSetting, false, '\v', false);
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
						try
						{
							foreach (object obj3 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Rows)
							{
								DataRow dataRow2 = (DataRow)obj3;
								if (Conversions.ToInteger(dataRow2["Type"]) == 1 && Operators.CompareString(dataRow2["DataSource"].ToString(), this.O.__0_., true) == 0)
								{
									string text3 = dataRow2["Property"].ToString();
									if (text3.StartsWith("{") && text3.EndsWith("}"))
									{
										JoinTableProperty joinTableProperty = new JoinTableProperty();
										text3 = text3.Trim(new char[]
										{
											'{',
											'}'
										});
										O__OO0__O.oO_OO0.OOoOO.(joinTableProperty, text3, '\v');
										if (Operators.CompareString(joinTableProperty.BaseTable, text, true) == 0)
										{
											joinTableProperty.BaseTable = text2;
										}
										if (Operators.CompareString(joinTableProperty.Columns, "", true) > 0)
										{
											joinTableProperty.Columns = joinTableProperty.Columns.Replace("{" + text + "}", "{" + text2 + "}");
										}
										if (Operators.CompareString(joinTableProperty.LinkTables, "", true) > 0)
										{
											string[] array = joinTableProperty.LinkTables.Split(new char[]
											{
												'\n'
											});
											int num = array.Length - 1;
											for (int i = 0; i <= num; i++)
											{
												string[] array2 = array[i].Split(new char[]
												{
													'\t'
												});
												if (Operators.CompareString(array2[0], text, true) == 0)
												{
													array2[0] = text2;
												}
												if (Operators.CompareString(array2[2], text, true) == 0)
												{
													array2[2] = text2;
												}
												array[i] = string.Join("\t", array2);
											}
											joinTableProperty.LinkTables = string.Join("\n", array);
										}
										dataRow2["Property"] = "{" + O__OO0__O.O.__.(joinTableProperty, false, '\v', false) + "}";
									}
								}
							}
						}
						finally
						{
							IEnumerator enumerator2;
							if (enumerator2 is IDisposable)
							{
								(enumerator2 as IDisposable).Dispose();
							}
						}
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
						this.o_0_.O__. = true;
					}
				}
			}
		}

		// Token: 0x06003933 RID: 14643 RVA: 0x0018AE48 File Offset: 0x00189048
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O_O.Oo.().SelectedItem != null)
			{
				string text = this.O_O.Oo.().SelectedItem.ToString();
				bool flag = true;
				try
				{
					foreach (object obj in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (Conversions.ToInteger(dataRow["Type"]) == 0)
						{
							string key = dataRow["DataSource"].ToString();
							if (O00O0_oo_.O.o0o_.().ContainsKey(key) && Operators.CompareString(O00O0_oo_.O.o0o_.()[key].ConnectionString, this.o_0_.O__..ConnectionString, true) == 0)
							{
								OuterTableSetting outerTableSetting = new OuterTableSetting();
								O__OO0__O.oO_OO0.OOoOO.(outerTableSetting, dataRow["Property"].ToString(), '\v');
								if (Operators.CompareString(outerTableSetting.SourceTable, text, true) == 0)
								{
									flag = false;
									break;
								}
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
				if (flag)
				{
					try
					{
						foreach (object obj2 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							if (Conversions.ToInteger(dataRow2["Type"]) == 1)
							{
								string key2 = dataRow2["DataSource"].ToString();
								if (O00O0_oo_.O.o0o_.().ContainsKey(key2) && Operators.CompareString(O00O0_oo_.O.o0o_.()[key2].ConnectionString, this.o_0_.O__..ConnectionString, true) == 0)
								{
									string text2 = dataRow2["Property"].ToString();
									if (text2.StartsWith("{") && text2.EndsWith("}"))
									{
										JoinTableProperty joinTableProperty = new JoinTableProperty();
										text2 = text2.Trim(new char[]
										{
											'{',
											'}'
										});
										O__OO0__O.oO_OO0.OOoOO.(joinTableProperty, text2, '\v');
										if (Operators.CompareString(joinTableProperty.BaseTable, text, true) == 0)
										{
											flag = false;
											break;
										}
										if (Operators.CompareString(joinTableProperty.LinkTables, "", true) > 0)
										{
											string[] array = joinTableProperty.LinkTables.Split(new char[]
											{
												'\n'
											});
											int num = array.Length - 1;
											for (int i = 0; i <= num; i++)
											{
												string[] array2 = array[i].Split(new char[]
												{
													'\t'
												});
												if (Operators.CompareString(array2[0], text, true) == 0)
												{
													flag = false;
													break;
												}
												if (Operators.CompareString(array2[2], text, true) == 0)
												{
													flag = false;
													break;
												}
											}
											if (!flag)
											{
												break;
											}
										}
									}
								}
							}
						}
					}
					finally
					{
						IEnumerator enumerator2;
						if (enumerator2 is IDisposable)
						{
							(enumerator2 as IDisposable).Dispose();
						}
					}
				}
				if (flag)
				{
					if (MessageBox.Show("删除表是不可撤销的，确定要删除表" + text + "吗?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
					{
						return;
					}
					try
					{
						this.o_0_.O__..Open();
						new OleDbCommand("Drop Table [" + text + "]", this.o_0_.O__.).ExecuteScalar();
						this.O_O.Oo.().Items.RemoveAt(this.O_O.Oo.().SelectedIndex);
						return;
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
						return;
					}
					finally
					{
						this.o_0_.O__..Close();
					}
				}
				MessageBox.Show(text + "表已经被当前项目使用，不能删除!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x06003934 RID: 14644 RVA: 0x0018B220 File Offset: 0x00189420
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040017A2 RID: 6050
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040017A3 RID: 6051
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x040017A4 RID: 6052
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x040017A5 RID: 6053
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040017A6 RID: 6054
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017A7 RID: 6055
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017A8 RID: 6056
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017A9 RID: 6057
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x040017AA RID: 6058
		private OO00OOO <<EMPTY_NAME>>;

		// Token: 0x040017AB RID: 6059
		private string <<EMPTY_NAME>>;

		// Token: 0x040017AC RID: 6060
		private int <<EMPTY_NAME>>;

		// Token: 0x040017AD RID: 6061
		private string <<EMPTY_NAME>>;

		// Token: 0x040017AE RID: 6062
		private HttpClient <<EMPTY_NAME>>;

		// Token: 0x040017AF RID: 6063
		internal bool <<EMPTY_NAME>>;
	}
}
