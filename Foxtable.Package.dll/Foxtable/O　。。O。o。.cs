using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ADODB;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Foxtable.My;
using Foxtable.RibbonMenu;
using Microsoft.VisualBasic.CompilerServices;
using MSDASC;

namespace Foxtable
{
	// Token: 0x02000336 RID: 822
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3002O\u3002o\u3002 : Form
	{
		// Token: 0x0600310A RID: 12554 RVA: 0x0013DE1C File Offset: 0x0013C01C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o.0O_oO0_O0o_. != null)
				{
					this.o.0O_oO0_O0o_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x0013DE5C File Offset: 0x0013C05C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO._000O___0_.(new C1FlexGrid());
			this.oO._000O___0_.(new C1ComboBox());
			this.Oo__0oO.OOO0.(new C1Button());
			this.OoO0.0O00__.(new C1Button());
			this.oO.Oooooo.(new RadioButton());
			this.oO._000O___0_.(new RadioButton());
			this.Oo0O_o.Oo0_0.(new RadioButton());
			((ISupportInitialize)this.O0_ooO0.o.()).BeginInit();
			base.SuspendLayout();
			this.O0_ooO0.o.().AllowEditing = false;
			this.O0_ooO0.o.().ColumnInfo = "10,1,0,0,0,0,Columns:";
			this.O0_ooO0.o.().Location = new Point(12, 49);
			this.O0_ooO0.o.().Name = "Grid";
			this.O0_ooO0.o.().Rows.Count = 1;
			this.O0_ooO0.o.().Rows.DefaultSize = 20;
			this.O0_ooO0.o.().SelectionMode = SelectionModeEnum.Column;
			this.O0_ooO0.o.().Size = new Size(596, 272);
			this.O0_ooO0.o.().TabIndex = 1;
			this.Oo__0oO.OOO0.().DropDownStyle = DropDownStyle.DropDownList;
			this.Oo__0oO.OOO0.().Location = new Point(12, 13);
			this.Oo__0oO.OOO0.().Name = "lstTables";
			this.Oo__0oO.OOO0.().Size = new Size(374, 20);
			this.Oo__0oO.OOO0.().TabIndex = 0;
			this.o_0.ooOOo0.().DialogResult = DialogResult.Cancel;
			this.o_0.ooOOo0.().Location = new Point(313, 370);
			this.o_0.ooOOo0.().Name = "Button3";
			this.o_0.ooOOo0.().Size = new Size(75, 23);
			this.o_0.ooOOo0.().TabIndex = 6;
			this.o_0.ooOOo0.().Text = "取消";
			this.o_0.ooOOo0.().UseVisualStyleBackColor = true;
			this.O0_ooO0.o.().Location = new Point(232, 370);
			this.O0_ooO0.o.().Name = "Button2";
			this.O0_ooO0.o.().Size = new Size(75, 23);
			this.O0_ooO0.o.().TabIndex = 5;
			this.O0_ooO0.o.().Text = "确定";
			this.O0_ooO0.o.().UseVisualStyleBackColor = true;
			this.OoO0.0O00__.().AutoSize = true;
			this.OoO0.0O00__.().Location = new Point(12, 338);
			this.OoO0.0O00__.().Name = "UpdateExistRow";
			this.OoO0.0O00__.().Size = new Size(107, 16);
			this.OoO0.0O00__.().TabIndex = 2;
			this.OoO0.0O00__.().Text = "更新同主键记录";
			this.OoO0.0O00__.().UseVisualStyleBackColor = true;
			this.O_o.OO0_OOOO.().AutoSize = true;
			this.O_o.OO0_OOOO.().Location = new Point(142, 338);
			this.O_o.OO0_OOOO.().Name = "SkipExistRow";
			this.O_o.OO0_OOOO.().Size = new Size(107, 16);
			this.O_o.OO0_OOOO.().TabIndex = 3;
			this.O_o.OO0_OOOO.().Text = "跳过同主键记录";
			this.O_o.OO0_OOOO.().UseVisualStyleBackColor = true;
			this.O0_ooO0.o.().AutoSize = true;
			this.O0_ooO0.o.().Checked = true;
			this.O0_ooO0.o.().Location = new Point(272, 338);
			this.O0_ooO0.o.().Name = "IgnorePrimaryKey";
			this.O0_ooO0.o.().Size = new Size(203, 16);
			this.O0_ooO0.o.().TabIndex = 4;
			this.O0_ooO0.o.().TabStop = true;
			this.O0_ooO0.o.().Text = "合并过程不比较主键(无条件合并)";
			this.O0_ooO0.o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(620, 407);
			base.Controls.Add(this.O0_ooO0.o.());
			base.Controls.Add(this.O_o.OO0_OOOO.());
			base.Controls.Add(this.OoO0.0O00__.());
			base.Controls.Add(this.O0_ooO0.o.());
			base.Controls.Add(this.Oo__0oO.OOO0.());
			base.Controls.Add(this.o_0.ooOOo0.());
			base.Controls.Add(this.O0_ooO0.o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.0o..O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "合并";
			((ISupportInitialize)this.O0_ooO0.o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x0013E2EE File Offset: 0x0013C4EE
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.oO._000O___0_.;
		}

		// Token: 0x0600310D RID: 12557 RVA: 0x0013E2F6 File Offset: 0x0013C4F6
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.oO._000O___0_. = A_0;
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x0013E2FF File Offset: 0x0013C4FF
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.oO._000O___0_.;
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x0013E308 File Offset: 0x0013C508
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.OoO0.0O00__.);
			C1ComboBox c1ComboBox = this.oO._000O___0_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.oO._000O___0_. = A_0;
			c1ComboBox = this.oO._000O___0_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x0013E34B File Offset: 0x0013C54B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO._000O___0_.;
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x0013E353 File Offset: 0x0013C553
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oO._000O___0_. = A_0;
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x0013E35C File Offset: 0x0013C55C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0O_o.Oo0_0.;
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x0013E364 File Offset: 0x0013C564
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0_ooO0.o.);
			C1Button oo0O_o.Oo0_0. = this.Oo0O_o.Oo0_0.;
			if (oo0O_o.Oo0_0. != null)
			{
				oo0O_o.Oo0_0..Click -= value;
			}
			this.Oo0O_o.Oo0_0. = A_0;
			oo0O_o.Oo0_0. = this.Oo0O_o.Oo0_0.;
			if (oo0O_o.Oo0_0. != null)
			{
				oo0O_o.Oo0_0..Click += value;
			}
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x0013E3A7 File Offset: 0x0013C5A7
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o.0O_oO0_O0o_.;
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x0013E3AF File Offset: 0x0013C5AF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o.0O_oO0_O0o_. = A_0;
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x0013E3B8 File Offset: 0x0013C5B8
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o_0.oO_.;
		}

		// Token: 0x06003117 RID: 12567 RVA: 0x0013E3C0 File Offset: 0x0013C5C0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o_0.oO_. = A_0;
		}

		// Token: 0x06003118 RID: 12568 RVA: 0x0013E3C9 File Offset: 0x0013C5C9
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO.Oooooo.;
		}

		// Token: 0x06003119 RID: 12569 RVA: 0x0013E3D1 File Offset: 0x0013C5D1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oO.Oooooo. = A_0;
		}

		// Token: 0x0600311A RID: 12570 RVA: 0x0013E3DA File Offset: 0x0013C5DA
		internal string <<EMPTY_NAME>>()
		{
			return this.o.0O_oO0_O0o_..ConnectionString;
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x0013E3E7 File Offset: 0x0013C5E7
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o.0O_oO0_O0o_..ConnectionString = A_0;
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x0013E3F8 File Offset: 0x0013C5F8
		internal bool <<EMPTY_NAME>>()
		{
			checked
			{
				try
				{
					this.o.0O_oO0_O0o_..Open();
					DataTable dataTable = this.o.0O_oO0_O0o_..GetSchema("Tables");
					this.Oo__0oO.OOO0.().Items.Add("请选择要合并的表...");
					string filterExpression = "[TABLE_TYPE]='TABLE'";
					if (O__OO0__O.OO_.0oo00Oo0O_.(this.o.0O_oO0_O0o_.))
					{
						O__OO0__O.OO_.0oo00Oo0O_.(this.o.0O_oO0_O0o_..ConnectionString);
						DbDataAdapter dbDataAdapter = new OleDbDataAdapter("select owner,table_name from all_tables where owner not LIKE '%SYS%'", this.o.0O_oO0_O0o_.);
						dataTable = new DataTable();
						dbDataAdapter.Fill(dataTable);
						try
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								this.Oo__0oO.OOO0.().Items.Add(string.Concat(new string[]
								{
									"\"",
									dataRow["OWNER"].ToString(),
									"\".\"",
									dataRow["TABLE_NAME"].ToString(),
									"\""
								}));
							}
							goto IL_15E;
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
					DataRow[] array = dataTable.Select(filterExpression);
					for (int i = 0; i < array.Length; i++)
					{
						string text = Conversions.ToString(array[i]["TABLE_NAME"]);
						if (!O__OO0__O.O0O0.o_..Contains(text))
						{
							this.Oo__0oO.OOO0.().Items.Add(text);
						}
					}
					IL_15E:
					if (this.Oo__0oO.OOO0.().Items.Count > 0)
					{
						this.Oo__0oO.OOO0.().SelectedIndex = 0;
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
					return false;
				}
				finally
				{
					if (this.o.0O_oO0_O0o_..State == ConnectionState.Open)
					{
						this.o.0O_oO0_O0o_..Close();
					}
				}
				return true;
			}
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x0013E60C File Offset: 0x0013C80C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Oo__0oO.OOO0.().SelectedIndex == 0)
			{
				this.O0_ooO0.o.().DataSource = null;
				return;
			}
			string selectCommandText;
			if (O__OO0__O.OO_.0oo00Oo0O_.(this.o.0O_oO0_O0o_.))
			{
				selectCommandText = "Select * From " + this.Oo__0oO.OOO0.().SelectedItem.ToString();
			}
			else
			{
				selectCommandText = "Select * From [" + this.Oo__0oO.OOO0.().SelectedItem.ToString() + "]";
			}
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, this.o.0O_oO0_O0o_.);
			DataTable dataTable = new DataTable();
			oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
			oleDbDataAdapter.Fill(dataTable);
			this.O0_ooO0.o.().AutoResize = true;
			this.O0_ooO0.o.().DataSource = dataTable;
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x0013E6B8 File Offset: 0x0013C8B8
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
					this.Oo__0oO.OOO0.(connection.ConnectionString);
					return true;
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			return false;
		}

		// Token: 0x0600311F RID: 12575 RVA: 0x0013E73C File Offset: 0x0013C93C
		public O\u3000\u3002\u3002O\u3002o\u3002(string A_0)
		{
			base.FormClosed += this.O0_ooO0.o.;
			this.o.0O_oO0_O0o_. = new OleDbConnection();
			this.Oo__0oO.OOO0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.Oo__0oO.OOO0.(A_0);
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x0013E790 File Offset: 0x0013C990
		public O\u3000\u3002\u3002O\u3002o\u3002(string A_0, bool A_1)
		{
			base.FormClosed += this.O0_ooO0.o.;
			this.o.0O_oO0_O0o_. = new OleDbConnection();
			this.Oo__0oO.OOO0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			string extension = Path.GetExtension(A_0);
			if (Operators.CompareString(extension, ".mdb", true) == 0)
			{
				this.o.0O_oO0_O0o_..ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + A_0 + ";Jet OLEDB:Database Password=";
				this.Oo__0oO.OOO0.();
				return;
			}
			if (Operators.CompareString(extension, ".accdb", true) == 0)
			{
				this.o.0O_oO0_O0o_..ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + A_0 + ";Jet OLEDB:Database Password=";
				this.Oo__0oO.OOO0.();
				return;
			}
			if (Operators.CompareString(extension, ".xls", true) == 0)
			{
				this.o.0O_oO0_O0o_..ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + A_0 + ";Extended Properties=\"Excel 8.0;HDR=YES\"";
				this.Oo__0oO.OOO0.();
				return;
			}
			if (Operators.CompareString(extension, ".xlsx", true) == 0)
			{
				this.o.0O_oO0_O0o_..ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + A_0 + ";Extended Properties=\"Excel 12.0;HDR=YES\"";
				this.Oo__0oO.OOO0.();
				return;
			}
			if (Operators.CompareString(extension, ".dbf", true) == 0)
			{
				this.o.0O_oO0_O0o_..ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + c.oo0o__o00O._.().FileSystem.GetParentPath(A_0) + ";Extended Properties=dBASE IV";
				this.Oo__0oO.OOO0.().Items.Add("请选择要合并的表...");
				this.Oo__0oO.OOO0.().Items.Add(Path.GetFileNameWithoutExtension(A_0));
				this.Oo__0oO.OOO0.().SelectedIndex = 1;
				return;
			}
			if (Operators.CompareString(extension, ".txt", true) == 0)
			{
				this.o.0O_oO0_O0o_..ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + c.oo0o__o00O._.().FileSystem.GetParentPath(A_0) + ";Extended Properties=\"text;HDR=Yes;FMT=Delimited\"";
				this.Oo__0oO.OOO0.().Items.Add("请选择要合并的表...");
				this.Oo__0oO.OOO0.().Items.Add(Path.GetFileNameWithoutExtension(A_0) + "#TXT");
				this.Oo__0oO.OOO0.().SelectedIndex = 1;
			}
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x0013E994 File Offset: 0x0013CB94
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Oo__0oO.OOO0.().SelectedIndex >= 1)
			{
				DataTable dataTable = (DataTable)this.O0_ooO0.o.().DataSource;
				DataTable dataTable2 = OO_00oOO.CurrentTable.DataTable.BaseTable;
				bool flag = true;
				bool flag2 = true;
				bool flag3;
				if (OO_00oOO.CurrentTable.DataTable.frd_IsInnerTable && dataTable.PrimaryKey.Length == 1 && Operators.CompareString(dataTable.PrimaryKey[0].ColumnName, "_Identiify", true) == 0 && (dataTable.PrimaryKey[0].DataType == typeof(int) || dataTable.PrimaryKey[0].DataType == typeof(long)))
				{
					flag3 = true;
				}
				List<string> list;
				checked
				{
					if (!flag3)
					{
						DataColumn[] primaryKey = dataTable2.PrimaryKey;
						int i = 0;
						while (i < primaryKey.Length)
						{
							DataColumn dataColumn = primaryKey[i];
							if (!dataTable.Columns.Contains(dataColumn.ColumnName) || dataTable.Columns[dataColumn.ColumnName].DataType != dataColumn.DataType)
							{
								flag = false;
								if (dataTable2.PrimaryKey.Length != 1 || !dataTable2.PrimaryKey[0].AutoIncrement)
								{
									MessageBox.Show("对于非兼容外部表，如果主键列不是自动增量型，则所有主键列必须在要合并的表中，有同名、同类型的对应列，否则无法合并。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
									return;
								}
								break;
							}
							else
							{
								i++;
							}
						}
					}
					if (dataTable2.PrimaryKey.Length == 1 && dataTable2.PrimaryKey[0].AutoIncrement)
					{
						flag2 = true;
					}
					this.O0_ooO0.o.().BeginUpdate();
					list = new List<string>();
				}
				for (int j = dataTable.Columns.Count - 1; j >= 0; j += -1)
				{
					if (dataTable2.Columns.Contains(dataTable.Columns[j].ColumnName))
					{
						string columnName = dataTable.Columns[j].ColumnName;
						if (!flag2 || Operators.CompareString(dataTable2.PrimaryKey[0].ColumnName, columnName, true) != 0)
						{
							list.Add(dataTable.Columns[j].ColumnName);
						}
					}
				}
				try
				{
					this.Cursor = Cursors.WaitCursor;
					Foxtable.RibbonMenu.StatusBar.Message1 = "正在合并...";
					Application.DoEvents();
					OO_00oOO.CurrentTable.StopRedraw();
					try
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							DataRow dataRow2 = null;
							if (flag & !this.O0_ooO0.o.().Checked)
							{
								object[] array = new object[dataTable2.PrimaryKey.Length - 1 + 1];
								int num = dataTable2.PrimaryKey.Length - 1;
								for (int k = 0; k <= num; k++)
								{
									array[k] = RuntimeHelpers.GetObjectValue(dataRow[dataTable2.PrimaryKey[k].ColumnName]);
								}
								dataRow2 = dataTable2.Rows.Find(array);
							}
							if (this.OoO0.0O00__.().Checked || dataRow2 == null)
							{
								if (dataRow2 == null)
								{
									dataRow2 = dataTable2.NewRow();
								}
								try
								{
									foreach (string columnName2 in list)
									{
										dataRow2[columnName2] = RuntimeHelpers.GetObjectValue(dataRow[columnName2]);
									}
								}
								finally
								{
									List<string>.Enumerator enumerator2;
									((IDisposable)enumerator2).Dispose();
								}
								if (dataRow2.RowState == DataRowState.Detached)
								{
									dataTable2.Rows.Add(dataRow2);
								}
								int num2;
								num2++;
								if (num2 % 100 == 0)
								{
									Foxtable.RibbonMenu.StatusBar.Message1 = "正在合并，已经合并" + Conversions.ToString(num2) + "条记录";
									Application.DoEvents();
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
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
					return;
				}
				finally
				{
					this.Cursor = Cursors.Default;
					Foxtable.RibbonMenu.StatusBar.Message1 = "";
					OO_00oOO.CurrentTable.ResumeRedraw();
				}
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x06003122 RID: 12578 RVA: 0x0013EDAC File Offset: 0x0013CFAC
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040013B2 RID: 5042
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040013B3 RID: 5043
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040013B4 RID: 5044
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040013B5 RID: 5045
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013B6 RID: 5046
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013B7 RID: 5047
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013B8 RID: 5048
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013B9 RID: 5049
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013BA RID: 5050
		private OleDbConnection <<EMPTY_NAME>>;
	}
}
