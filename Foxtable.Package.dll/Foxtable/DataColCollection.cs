using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000298 RID: 664
	[ComVisible(true)]
	[o_00__("1428")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataColCollection : IEnumerable<DataCol>
	{
		// Token: 0x06002138 RID: 8504 RVA: 0x000D940C File Offset: 0x000D760C
		public DataColCollection(DataTable A_0)
		{
			this.ooo0ooOOOo_.O. = new Dictionary<string, DataCol>();
			this.ooo0ooOOOo_.O. = A_0;
			try
			{
				foreach (object obj in this.ooo0ooOOOo_.O..Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (!O__OO0__O.oO0.o0O..Contains(dataColumn.ColumnName))
					{
						this.ooo0ooOOOo_.O..Add(dataColumn.ColumnName, new DataCol(dataColumn));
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

		// Token: 0x06002139 RID: 8505 RVA: 0x000D94A8 File Offset: 0x000D76A8
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.ooo0ooOOOo_.O..Remove(A_0);
			this.ooo0ooOOOo_.O..Add(A_0, new DataCol(this.ooo0ooOOOo_.O..Columns[A_0]));
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x0600213A RID: 8506 RVA: 0x000D94D9 File Offset: 0x000D76D9
		public int Count
		{
			get
			{
				return this.ooo0ooOOOo_.O..Count;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x0600213B RID: 8507 RVA: 0x000D94E8 File Offset: 0x000D76E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataCol Item
		{
			get
			{
				if (!this.ooo0ooOOOo_.O..ContainsKey(ColumnName))
				{
					try
					{
						foreach (string text in this.ooo0ooOOOo_.O..Keys)
						{
							if (Operators.CompareString(text, ColumnName, true) == 0)
							{
								return this.ooo0ooOOOo_.O.[text];
							}
						}
					}
					finally
					{
						Dictionary<string, DataCol>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					throw new Exception(this.ooo0ooOOOo_.O..TableName + "不存在名为 \"" + ColumnName + "\"的列！");
				}
				return this.ooo0ooOOOo_.O.[ColumnName];
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x000D9594 File Offset: 0x000D7794
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataCol Item
		{
			get
			{
				int num = 0;
				try
				{
					foreach (string key in this.ooo0ooOOOo_.O..Keys)
					{
						if (num == idx)
						{
							return this.ooo0ooOOOo_.O.[key];
						}
						num++;
					}
				}
				finally
				{
					Dictionary<string, DataCol>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				throw new Exception("列索引超出范围！");
			}
		}

		// Token: 0x170007C7 RID: 1991
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataCol this[object A_0]
		{
			get
			{
				DataCol result;
				if (A_0 is string)
				{
					result = this.get_Item(A_0.ToString());
				}
				else
				{
					int idx = -1;
					if (int.TryParse(A_0.ToString(), out idx))
					{
						result = this.get_Item(idx);
					}
					else
					{
						result = this.get_Item(A_0.ToString());
					}
				}
				return result;
			}
		}

		// Token: 0x0600213E RID: 8510 RVA: 0x000D965C File Offset: 0x000D785C
		internal bool <<EMPTY_NAME>>(string A_0, string A_1)
		{
			try
			{
				this.ooo0ooOOOo_.O..Columns[A_0].ColumnName = A_1;
				DataCol value = this.ooo0ooOOOo_.O.[A_0];
				this.ooo0ooOOOo_.O..Remove(A_0);
				this.ooo0ooOOOo_.O..Add(A_1, value);
			}
			catch (Exception ex)
			{
				MessageBox.Show("无法重命名列\"" + A_0 + "\"，原因：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			return true;
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x000D96EC File Offset: 0x000D78EC
		internal bool <<EMPTY_NAME>>(string A_0)
		{
			try
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.View.oo_Oo_Oo._oo.() == this.ooo0ooOOOo_.O.)
						{
							table.CloseRecordGrid();
							if (table.Cols.Contains(A_0))
							{
								table.Cols[A_0].CloseWindow();
							}
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				try
				{
					foreach (Table table2 in OO_00oOO.Tables)
					{
						if (table2.foxGrid.FindForm() != null && Operators.CompareString(table2.DataTable.Name, this.ooo0ooOOOo_.O..TableName, true) == 0)
						{
							table2._frdTableLayout.O0oO_.o___0_o.();
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator2;
					if (enumerator2 != null)
					{
						enumerator2.Dispose();
					}
				}
				OO_00oOO.SystemReady = false;
				this.ooo0ooOOOo_.O..Columns.Remove(A_0);
				OO_00oOO.SystemReady = true;
				try
				{
					foreach (Table table3 in OO_00oOO.Tables)
					{
						if (table3.View.oo_Oo_Oo._oo.() == this.ooo0ooOOOo_.O. && table3.Cols.Contains(A_0))
						{
							table3.Cols.Remove(A_0);
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator3;
					if (enumerator3 != null)
					{
						enumerator3.Dispose();
					}
				}
				this.ooo0ooOOOo_.O..Remove(A_0);
				if (!O00O0_oo_.OO_0.0o.)
				{
					this.ooo0ooOOOo_.O.();
				}
				try
				{
					foreach (Table table4 in OO_00oOO.Tables)
					{
						if (table4.foxGrid.FindForm() != null)
						{
							table4.o.____O_.(true, true);
							if (Operators.CompareString(table4.DataTable.Name, this.ooo0ooOOOo_.O..TableName, true) == 0)
							{
								table4._frdTableLayout.ooO._O.();
							}
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator4;
					if (enumerator4 != null)
					{
						enumerator4.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("无法删除列\"" + A_0 + "\"，原因：" + ex.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			return true;
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x000D997C File Offset: 0x000D7B7C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataCol Add(params object[] args)
		{
			string columnName = Conversions.ToString(args[0]);
			Type dataType = O0_0_O__.oO.oO_o__.(Conversions.ToString(args[1]));
			DataCol result;
			switch (args.Length)
			{
			case 2:
				result = this.Add(columnName, dataType);
				break;
			case 3:
				if (args[2] is string)
				{
					string expression = Conversions.ToString(args[2]);
					result = this.Add(columnName, dataType, expression);
				}
				else if (args[2] is int)
				{
					int maxLength = Conversions.ToInteger(args[2]);
					result = this.Add(columnName, dataType, maxLength);
				}
				break;
			case 4:
				if (args[2] is string && args[3] is string)
				{
					string expression2 = Conversions.ToString(args[2]);
					string caption = Conversions.ToString(args[3]);
					result = this.Add(columnName, dataType, expression2, caption);
				}
				else if (args[2] is int && args[3] is string)
				{
					int maxLength2 = Conversions.ToInteger(args[2]);
					string expression3 = Conversions.ToString(args[3]);
					result = this.Add(columnName, dataType, maxLength2, expression3);
				}
				break;
			case 5:
			{
				int maxLength3 = Conversions.ToInteger(args[2]);
				string expression4 = Conversions.ToString(args[3]);
				string caption2 = Conversions.ToString(args[4]);
				result = this.Add(columnName, dataType, maxLength3, expression4, caption2);
				break;
			}
			}
			return result;
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x000D9AB6 File Offset: 0x000D7CB6
		public DataCol Add(string ColumnName, Type DataType)
		{
			return this.Add(ColumnName, DataType, 32, "", "");
		}

		// Token: 0x06002142 RID: 8514 RVA: 0x000D9ACC File Offset: 0x000D7CCC
		public DataCol Add(string ColumnName, Type DataType, string Expression)
		{
			return this.Add(ColumnName, DataType, 32, Expression, "");
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x000D9ADE File Offset: 0x000D7CDE
		public DataCol Add(string ColumnName, Type DataType, string Expression, string Caption)
		{
			return this.Add(ColumnName, DataType, 32, Expression, Caption);
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x000D9AED File Offset: 0x000D7CED
		public DataCol Add(string ColumnName, Type DataType, int MaxLength)
		{
			return this.Add(ColumnName, DataType, MaxLength, "", "");
		}

		// Token: 0x06002145 RID: 8517 RVA: 0x000D9B02 File Offset: 0x000D7D02
		public DataCol Add(string ColumnName, Type DataType, int MaxLength, string Expression)
		{
			return this.Add(ColumnName, DataType, MaxLength, Expression, "");
		}

		// Token: 0x06002146 RID: 8518 RVA: 0x000D9B14 File Offset: 0x000D7D14
		public DataCol Add(string ColumnName, Type DataType, int MaxLength, string Expression, string Caption)
		{
			DataCol result;
			if (Operators.CompareString(ColumnName, "", true) == 0 || this.Contains(ColumnName))
			{
				MessageBox.Show("列" + ColumnName + "已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = null;
			}
			else
			{
				if (DataType != null)
				{
					try
					{
						DataColumn dataColumn = new DataColumn(ColumnName, DataType);
						if (DataType == typeof(bool))
						{
							dataColumn.DefaultValue = false;
						}
						this.ooo0ooOOOo_.O..Columns.Add(dataColumn);
						if (DataType == typeof(bool))
						{
							dataColumn.DefaultValue = null;
						}
						if (DataType == typeof(string))
						{
							dataColumn.MaxLength = MaxLength;
						}
						try
						{
							OO_00oOO.SystemReady = false;
							if (Operators.CompareString(Expression, "", true) > 0)
							{
								dataColumn.Expression = Expression;
							}
						}
						catch (Exception ex)
						{
							MessageBox.Show("无法设置列\"" + ColumnName + "\"的表达式，原因:" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							dataColumn.Expression = "";
						}
						finally
						{
							OO_00oOO.SystemReady = true;
						}
						this.ooo0ooOOOo_.O..Add(ColumnName, new DataCol(dataColumn));
						if (Operators.CompareString(Caption, "", true) > 0)
						{
							this.ooo0ooOOOo_.O.[ColumnName].Caption = Caption;
						}
						this.ooo0ooOOOo_.O.[ColumnName].IsTemporary = true;
						if (!O00O0_oo_.OO_0.0o.)
						{
							this.ooo0ooOOOo_.O.();
						}
						try
						{
							foreach (Table table in OO_00oOO.Tables)
							{
								if (table.DataTable.BaseTable == this.ooo0ooOOOo_.O. && (DataType == typeof(double) || DataType == typeof(decimal) || DataType == typeof(float)) && table.foxGrid.Cols.Contains(ColumnName))
								{
									table.foxGrid.Cols[ColumnName].Format = "#0.####";
								}
							}
						}
						finally
						{
							IEnumerator<Table> enumerator;
							if (enumerator != null)
							{
								enumerator.Dispose();
							}
						}
						if (this.ooo0ooOOOo_.O..ChildRelations.Count > 0 || this.ooo0ooOOOo_.O..Rows.Count == 0)
						{
							try
							{
								foreach (Table table2 in OO_00oOO.Tables)
								{
									if (table2.DataTable.BaseTable == this.ooo0ooOOOo_.O. && !table2.foxGrid.Cols.Contains(ColumnName))
									{
										table2._frdTableLayout.O0oO_.o___0_o.();
										object objectValue = RuntimeHelpers.GetObjectValue(table2.foxGrid.DataSource);
										table2.foxGrid.SuspendLayout();
										table2.foxGrid.BeginUpdate();
										table2.foxGrid.DataSource = null;
										table2.foxGrid.DataSource = RuntimeHelpers.GetObjectValue(objectValue);
										table2._frdTableLayout.ooO._O.();
										table2.foxGrid.ResumeLayout();
										table2.foxGrid.EndUpdate();
									}
								}
							}
							finally
							{
								IEnumerator<Table> enumerator2;
								if (enumerator2 != null)
								{
									enumerator2.Dispose();
								}
							}
						}
						try
						{
							foreach (Table table3 in OO_00oOO.Tables)
							{
								if (table3.foxGrid.FindForm() != null)
								{
									table3.o.____O_.(true, true);
								}
							}
						}
						finally
						{
							IEnumerator<Table> enumerator3;
							if (enumerator3 != null)
							{
								enumerator3.Dispose();
							}
						}
						return this.ooo0ooOOOo_.O.[ColumnName];
					}
					catch (Exception ex2)
					{
						MessageBox.Show("无法增加列\"" + ColumnName + "\",原因:" + ex2.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x06002147 RID: 8519 RVA: 0x000D9F34 File Offset: 0x000D8134
		private void <<EMPTY_NAME>>()
		{
			if (OO_00oOO.Tables != null && O00O0_oo_.o0._OO.().Tables.Contains(this.ooo0ooOOOo_.O..TableName))
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						table.o.____O_.(true, false);
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x000D9FA4 File Offset: 0x000D81A4
		public void Delete(string ColumnName)
		{
			string text = "只能删除用代码增加的列，其余列请通过菜单删除！";
			if (!this.Contains(ColumnName))
			{
				MessageBox.Show("没有找到要删除的列\"" + ColumnName + "\"！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (this.ooo0ooOOOo_.O..DataSet != null && !this.ooo0ooOOOo_.O.[ColumnName].IsTemporary)
			{
				MessageBox.Show(text, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows.Find(new object[]
			{
				this.ooo0ooOOOo_.O..TableName,
				ColumnName
			}) != null)
			{
				MessageBox.Show(text, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			this.ooo0ooOOOo_.O.(ColumnName);
		}

		// Token: 0x06002149 RID: 8521 RVA: 0x000DA064 File Offset: 0x000D8264
		public bool Contains(string ColumnName)
		{
			bool result;
			if (this.ooo0ooOOOo_.O..ContainsKey(ColumnName))
			{
				result = true;
			}
			else
			{
				try
				{
					Dictionary<string, DataCol>.KeyCollection.Enumerator enumerator = this.ooo0ooOOOo_.O..Keys.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (Operators.CompareString(enumerator.Current, ColumnName, true) == 0)
						{
							return true;
						}
					}
				}
				finally
				{
					Dictionary<string, DataCol>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				result = false;
			}
			return result;
		}

		// Token: 0x0600214A RID: 8522 RVA: 0x000DA0D8 File Offset: 0x000D82D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<DataCol> GetEnumerator()
		{
			return (IEnumerator<DataCol>)this.ooo0ooOOOo_.O..Values.GetEnumerator();
		}

		// Token: 0x0600214B RID: 8523 RVA: 0x000DA0F4 File Offset: 0x000D82F4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.ooo0ooOOOo_.O..Values.GetEnumerator();
		}

		// Token: 0x04000DCF RID: 3535
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000DD0 RID: 3536
		internal Dictionary<string, DataCol> <<EMPTY_NAME>>;
	}
}
