using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	/// <summary>
	/// 临时表生成器
	/// </summary>
	// Token: 0x02000294 RID: 660
	[ComVisible(true)]
	public class DataTableBuilder
	{
		/// <param name="TableName">表名</param>
		// Token: 0x06002137 RID: 8503 RVA: 0x000E997F File Offset: 0x000E7B7F
		public DataTableBuilder(string A_0)
		{
			this.oO._Oo. = new List<DataColBuilder>();
			this.oO._Oo. = true;
			this.oO._Oo. = A_0;
		}

		/// <param name="TableName">表名</param>
		/// <param name="Caption">表标题</param>
		// Token: 0x06002138 RID: 8504 RVA: 0x000E99A0 File Offset: 0x000E7BA0
		public DataTableBuilder(string A_0, string A_1)
		{
			this.oO._Oo. = new List<DataColBuilder>();
			this.oO._Oo. = true;
			this.oO._Oo. = A_0;
			this.o_o0O_00_O.o0. = A_1;
		}

		/// <summary>
		/// 表名
		/// </summary>
		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06002139 RID: 8505 RVA: 0x000E99C8 File Offset: 0x000E7BC8
		// (set) Token: 0x0600213A RID: 8506 RVA: 0x000E99D0 File Offset: 0x000E7BD0
		public string TableName
		{
			get
			{
				return this.oO._Oo.;
			}
			set
			{
				this.oO._Oo. = value;
			}
		}

		/// <summary>
		/// 设置生成的Table的Visible属性
		/// </summary>
		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x0600213B RID: 8507 RVA: 0x000E99D9 File Offset: 0x000E7BD9
		// (set) Token: 0x0600213C RID: 8508 RVA: 0x000E99E1 File Offset: 0x000E7BE1
		public bool TableVisible
		{
			get
			{
				return this.oO._Oo.;
			}
			set
			{
				this.oO._Oo. = value;
			}
		}

		/// <summary>
		/// 表标题
		/// </summary>
		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x0600213D RID: 8509 RVA: 0x000E99EA File Offset: 0x000E7BEA
		// (set) Token: 0x0600213E RID: 8510 RVA: 0x000E99F2 File Offset: 0x000E7BF2
		public string Caption
		{
			get
			{
				return this.o_o0O_00_O.o0.;
			}
			set
			{
				this.o_o0O_00_O.o0. = value;
			}
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x000E99FC File Offset: 0x000E7BFC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddDef(params object[] args)
		{
			switch (args.Length)
			{
			case 2:
			{
				string name = Conversions.ToString(args[0]);
				Type type = O0_0_O__.oO.oO_o__.(Conversions.ToString(args[1]));
				this.AddDef(name, type);
				return;
			}
			case 3:
			{
				string name2 = Conversions.ToString(args[0]);
				Type type2 = O0_0_O__.oO.oO_o__.(Conversions.ToString(args[1]));
				if (args[2] is string)
				{
					string expression = Conversions.ToString(args[2]);
					this.AddDef(name2, type2, expression);
					return;
				}
				if (args[2] is int)
				{
					int maxlength = Conversions.ToInteger(args[2]);
					this.AddDef(name2, type2, maxlength);
					return;
				}
				break;
			}
			case 4:
			{
				string name3 = Conversions.ToString(args[0]);
				Type type3 = O0_0_O__.oO.oO_o__.(Conversions.ToString(args[1]));
				if (args[2] is string && args[3] is string)
				{
					string expression2 = Conversions.ToString(args[2]);
					string caption = Conversions.ToString(args[3]);
					this.AddDef(name3, type3, expression2, caption);
					return;
				}
				if (args[2] is int && args[3] is string)
				{
					int maxlength2 = Conversions.ToInteger(args[2]);
					string expression3 = Conversions.ToString(args[3]);
					this.AddDef(name3, type3, maxlength2, expression3);
				}
				break;
			}
			default:
				return;
			}
		}

		/// <summary>
		/// 增加列
		/// </summary>
		/// <param name="Name">列名</param>
		/// <param name="Type">数据类型</param>
		// Token: 0x06002140 RID: 8512 RVA: 0x000E9B23 File Offset: 0x000E7D23
		public void AddDef(string Name, Type Type)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type));
		}

		/// <summary>
		/// 增加列
		/// </summary>
		/// <param name="Name">列名</param>
		/// <param name="Type">数据类型</param>
		/// <param name="Expression">表达式</param>
		// Token: 0x06002141 RID: 8513 RVA: 0x000E9B37 File Offset: 0x000E7D37
		public void AddDef(string Name, Type Type, string Expression)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type, Expression));
		}

		/// <summary>
		/// 增加列
		/// </summary>
		/// <param name="Name">列名</param>
		/// <param name="Type">数据类型</param>
		/// <param name="Expression">表达式</param>
		/// <param name="Caption">标题</param>
		// Token: 0x06002142 RID: 8514 RVA: 0x000E9B4C File Offset: 0x000E7D4C
		public void AddDef(string Name, Type Type, string Expression, string Caption)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type, Expression, Caption));
		}

		/// <summary>
		/// 增加列
		/// </summary>
		/// <param name="Name">列名</param>
		/// <param name="Type">数据类型</param>
		/// <param name="Maxlength">如果是字符串列，用此属性之列最大长度</param>
		// Token: 0x06002143 RID: 8515 RVA: 0x000E9B63 File Offset: 0x000E7D63
		public void AddDef(string Name, Type Type, int Maxlength)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type, Maxlength));
		}

		/// <summary>
		/// 增加列
		/// </summary>
		/// <param name="Name">列名</param>
		/// <param name="Type">数据类型</param>
		/// <param name="Maxlength">如果是字符串列，用此属性之列最大长度</param>
		/// <param name="Expression">表达式</param>
		// Token: 0x06002144 RID: 8516 RVA: 0x000E9B78 File Offset: 0x000E7D78
		public void AddDef(string Name, Type Type, int Maxlength, string Expression)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type, Maxlength, Expression));
		}

		/// <summary>
		/// 增加列
		/// </summary>
		/// <param name="Name">列名</param>
		/// <param name="Type">数据类型</param>
		/// <param name="Maxlength">最大长度</param>
		/// <param name="Expression">表达式</param>
		/// <param name="Caption">标题</param>
		// Token: 0x06002145 RID: 8517 RVA: 0x000E9B8F File Offset: 0x000E7D8F
		public void AddDef(string Name, Type Type, int Maxlength, string Expression, string Caption)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type, Maxlength, Expression, Caption));
		}

		// Token: 0x06002146 RID: 8518 RVA: 0x000E9BA8 File Offset: 0x000E7DA8
		internal bool Contains(string Name)
		{
			try
			{
				List<DataColBuilder>.Enumerator enumerator = this.oO._Oo..GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (Operators.CompareString(enumerator.Current.Name, Name, true) == 0)
					{
						return true;
					}
				}
			}
			finally
			{
				List<DataColBuilder>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return false;
		}

		/// <summary>
		/// 生成表
		/// </summary>
		/// <param name="OnlyDataTable">是否只生成DataTable，不生成Table</param>
		// Token: 0x06002147 RID: 8519 RVA: 0x000E9C08 File Offset: 0x000E7E08
		public DataTable Build(bool OnlyDataTable = false)
		{
			if (OO_00oOO.DataTables.Contains(this.TableName) && !OnlyDataTable)
			{
				if (OO_00oOO.DataTables[this.TableName].AddByCode)
				{
					OO_00oOO.DataTables.Delete(this.TableName);
				}
				if (OO_00oOO.DataTables.Contains(this.TableName))
				{
					MessageBox.Show("表" + this.TableName + "已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return null;
				}
			}
			DataTable dataTable = this.BuildDataSource();
			dataTable.TableName = this.TableName;
			DataTable result;
			if (OnlyDataTable)
			{
				DataTable dataTable2 = new DataTable(dataTable, null, null, "", O00O0_oo_.O_._0o_Oo0.());
				dataTable2.Oo0O._.();
				result = dataTable2;
			}
			else
			{
				O00O0_oo_.o0._OO.().Tables.Add(dataTable);
				OO_00oOO.DataTables.oO._Oo.(new DataTable(dataTable, null, null, this.TableName, O00O0_oo_.O_._0o_Oo0.()));
				OO_00oOO.DataTables[this.TableName].Oo0O._.();
				OO_00oOO.DataTables[this.TableName].Caption = this.Caption;
				OO_00oOO.DataTables[this.TableName].AddByCode = true;
				try
				{
					foreach (DataCol dataCol in OO_00oOO.DataTables[this.TableName].DataCols)
					{
						dataCol.Caption = dataCol.BaseColumn.Caption;
						dataCol.BaseColumn.Caption = "";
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
				new OOOoO__0_o0(O00O0_oo_.o.0_o0.(), OO_00oOO.DataTables[this.TableName].BaseTable);
				OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[this.TableName]);
				Main.O0.oOO00..O.0o_Oo0__.(this.TableName, this.TableVisible, false);
				try
				{
					foreach (Col col in OO_00oOO.Tables[this.TableName].Cols)
					{
						col.o0._.();
					}
				}
				finally
				{
					IEnumerator<Col> enumerator2;
					if (enumerator2 != null)
					{
						enumerator2.Dispose();
					}
				}
				result = OO_00oOO.DataTables[this.TableName];
			}
			return result;
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x000E9E48 File Offset: 0x000E8048
		[EditorBrowsable(EditorBrowsableState.Never)]
		public fxDataSource2 BuildDataSource2()
		{
			fxDataSource a_ = this.BuildDataSource();
			return new fxDataSource2(a_);
		}

		/// <summary>
		/// 生成一个可以直接绑定到Table的DataSource属性的对象
		/// </summary>
		// Token: 0x06002149 RID: 8521 RVA: 0x000E9E64 File Offset: 0x000E8064
		public fxDataSource BuildDataSource()
		{
			fxDataSource fxDataSource = new fxDataSource();
			List<string> list = new List<string>();
			List<Type> list2 = new List<Type>();
			List<int> list3 = new List<int>();
			List<string> list4 = new List<string>();
			List<string> list5 = new List<string>();
			try
			{
				foreach (DataColBuilder dataColBuilder in this.oO._Oo.)
				{
					list.Add(dataColBuilder.Name);
					list2.Add(dataColBuilder.Type);
					list3.Add(dataColBuilder.Maxlength);
					list4.Add(dataColBuilder.Caption);
					list5.Add(dataColBuilder.Expression);
				}
			}
			finally
			{
				List<DataColBuilder>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			int num = list.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				fxDataSource.Columns.Add(list[i], list2[i]);
				if (list2[i] == typeof(string))
				{
					fxDataSource.Columns[list[i]].MaxLength = list3[i];
				}
			}
			int num2 = list.Count - 1;
			for (int j = 0; j <= num2; j++)
			{
				if (Operators.CompareString(list5[j], "", true) > 0)
				{
					try
					{
						fxDataSource.Columns[list[j]].Expression = list5[j];
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
						break;
					}
				}
			}
			try
			{
				foreach (object obj in fxDataSource.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					dataColumn.Caption = list4[list.IndexOf(dataColumn.ColumnName)];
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
			return fxDataSource;
		}

		// Token: 0x04000DE5 RID: 3557
		private List<DataColBuilder> <<EMPTY_NAME>>;

		// Token: 0x04000DE6 RID: 3558
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DE7 RID: 3559
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DE8 RID: 3560
		private bool <<EMPTY_NAME>>;
	}
}
