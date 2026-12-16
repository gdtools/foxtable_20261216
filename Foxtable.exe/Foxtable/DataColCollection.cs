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
	// Token: 0x020002A8 RID: 680
	[ComVisible(true)]
	[o_00__("1428")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataColCollection : IEnumerable<DataCol>
	{
		// Token: 0x0600235D RID: 9053 RVA: 0x000F8FA8 File Offset: 0x000F71A8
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

		// Token: 0x0600235E RID: 9054 RVA: 0x000F9044 File Offset: 0x000F7244
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.ooo0ooOOOo_.O..Remove(A_0);
			this.ooo0ooOOOo_.O..Add(A_0, new DataCol(this.ooo0ooOOOo_.O..Columns[A_0]));
		}

		/// <summary>
		/// 返回列数
		/// </summary>
		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x0600235F RID: 9055 RVA: 0x000F9075 File Offset: 0x000F7275
		public int Count
		{
			get
			{
				return this.ooo0ooOOOo_.O..Count;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06002360 RID: 9056 RVA: 0x000F9084 File Offset: 0x000F7284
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

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06002361 RID: 9057 RVA: 0x000F9130 File Offset: 0x000F7330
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

		// Token: 0x170007CC RID: 1996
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

		// Token: 0x06002363 RID: 9059 RVA: 0x000F91F8 File Offset: 0x000F73F8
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

		// Token: 0x06002364 RID: 9060 RVA: 0x000F9288 File Offset: 0x000F7488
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

		// Token: 0x06002365 RID: 9061 RVA: 0x000F9518 File Offset: 0x000F7718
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

		/// <summary>
		/// 增加临时列
		/// </summary>
		/// <param name="ColumnName">列名</param>
		/// <param name="DataType">列类型</param>
		// Token: 0x06002366 RID: 9062 RVA: 0x000F9652 File Offset: 0x000F7852
		public DataCol Add(string ColumnName, Type DataType)
		{
			return this.Add(ColumnName, DataType, 32, "", "");
		}

		/// <summary>
		/// 增加临时列
		/// </summary>
		/// <param name="ColumnName">列名</param>
		/// <param name="DataType">列类型</param>
		/// <param name="Expression">表达式</param>
		// Token: 0x06002367 RID: 9063 RVA: 0x000F9668 File Offset: 0x000F7868
		public DataCol Add(string ColumnName, Type DataType, string Expression)
		{
			return this.Add(ColumnName, DataType, 32, Expression, "");
		}

		/// <summary>
		/// 增加临时列
		/// </summary>
		/// <param name="ColumnName">列名</param>
		/// <param name="DataType">类类型</param>
		/// <param name="Expression">表达式</param>
		/// <param name="Caption">列标题</param>
		// Token: 0x06002368 RID: 9064 RVA: 0x000F967A File Offset: 0x000F787A
		public DataCol Add(string ColumnName, Type DataType, string Expression, string Caption)
		{
			return this.Add(ColumnName, DataType, 32, Expression, Caption);
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x000F9689 File Offset: 0x000F7889
		public DataCol Add(string ColumnName, Type DataType, int MaxLength)
		{
			return this.Add(ColumnName, DataType, MaxLength, "", "");
		}

		/// <summary>
		/// 增加临时列
		/// </summary>
		/// <param name="ColumnName">列名</param>
		/// <param name="DataType">列类型</param>
		/// <param name="MaxLength">字符列的最大长度</param>
		/// <param name="Expression">表达式</param>
		/// <returns></returns>
		// Token: 0x0600236A RID: 9066 RVA: 0x000F969E File Offset: 0x000F789E
		public DataCol Add(string ColumnName, Type DataType, int MaxLength, string Expression)
		{
			return this.Add(ColumnName, DataType, MaxLength, Expression, "");
		}

		/// <summary>
		/// 增加临时列
		/// </summary>
		/// <param name="ColumnName">列名</param>
		/// <param name="DataType">数据类型</param>
		/// <param name="MaxLength">字符列的最大长度</param>
		/// <param name="Expression">表达式</param>
		/// <param name="Caption">列标题</param>
		/// <returns></returns>
		// Token: 0x0600236B RID: 9067 RVA: 0x000F96B0 File Offset: 0x000F78B0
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

		// Token: 0x0600236C RID: 9068 RVA: 0x000F9AD0 File Offset: 0x000F7CD0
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

		/// <summary>
		/// 删除临时列
		/// </summary>
		/// <param name="ColumnName">列名</param>
		// Token: 0x0600236D RID: 9069 RVA: 0x000F9B40 File Offset: 0x000F7D40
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

		/// <summary>
		/// 判断是否存在指定名称的列
		/// </summary>
		/// <param name="ColumnName">列名</param>
		// Token: 0x0600236E RID: 9070 RVA: 0x000F9C00 File Offset: 0x000F7E00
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

		// Token: 0x0600236F RID: 9071 RVA: 0x000F9C74 File Offset: 0x000F7E74
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<DataCol> GetEnumerator()
		{
			return (IEnumerator<DataCol>)this.ooo0ooOOOo_.O..Values.GetEnumerator();
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x000F9C90 File Offset: 0x000F7E90
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.ooo0ooOOOo_.O..Values.GetEnumerator();
		}

		// Token: 0x04000EB5 RID: 3765
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000EB6 RID: 3766
		internal Dictionary<string, DataCol> <<EMPTY_NAME>>;
	}
}
