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
	// Token: 0x02000284 RID: 644
	[ComVisible(true)]
	public class DataTableBuilder
	{
		// Token: 0x06001F12 RID: 7954 RVA: 0x000C9DE3 File Offset: 0x000C7FE3
		public DataTableBuilder(string A_0)
		{
			this.oO._Oo. = new List<DataColBuilder>();
			this.oO._Oo. = true;
			this.oO._Oo. = A_0;
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x000C9E04 File Offset: 0x000C8004
		public DataTableBuilder(string A_0, string A_1)
		{
			this.oO._Oo. = new List<DataColBuilder>();
			this.oO._Oo. = true;
			this.oO._Oo. = A_0;
			this.o_o0O_00_O.o0. = A_1;
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001F14 RID: 7956 RVA: 0x000C9E2C File Offset: 0x000C802C
		// (set) Token: 0x06001F15 RID: 7957 RVA: 0x000C9E34 File Offset: 0x000C8034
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

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001F16 RID: 7958 RVA: 0x000C9E3D File Offset: 0x000C803D
		// (set) Token: 0x06001F17 RID: 7959 RVA: 0x000C9E45 File Offset: 0x000C8045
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

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001F18 RID: 7960 RVA: 0x000C9E4E File Offset: 0x000C804E
		// (set) Token: 0x06001F19 RID: 7961 RVA: 0x000C9E56 File Offset: 0x000C8056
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

		// Token: 0x06001F1A RID: 7962 RVA: 0x000C9E60 File Offset: 0x000C8060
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

		// Token: 0x06001F1B RID: 7963 RVA: 0x000C9F87 File Offset: 0x000C8187
		public void AddDef(string Name, Type Type)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type));
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x000C9F9B File Offset: 0x000C819B
		public void AddDef(string Name, Type Type, string Expression)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type, Expression));
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x000C9FB0 File Offset: 0x000C81B0
		public void AddDef(string Name, Type Type, string Expression, string Caption)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type, Expression, Caption));
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x000C9FC7 File Offset: 0x000C81C7
		public void AddDef(string Name, Type Type, int Maxlength)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type, Maxlength));
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x000C9FDC File Offset: 0x000C81DC
		public void AddDef(string Name, Type Type, int Maxlength, string Expression)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type, Maxlength, Expression));
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x000C9FF3 File Offset: 0x000C81F3
		public void AddDef(string Name, Type Type, int Maxlength, string Expression, string Caption)
		{
			this.oO._Oo..Add(new DataColBuilder(Name, Type, Maxlength, Expression, Caption));
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x000CA00C File Offset: 0x000C820C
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

		// Token: 0x06001F22 RID: 7970 RVA: 0x000CA06C File Offset: 0x000C826C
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

		// Token: 0x06001F23 RID: 7971 RVA: 0x000CA2AC File Offset: 0x000C84AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public fxDataSource2 BuildDataSource2()
		{
			fxDataSource a_ = this.BuildDataSource();
			return new fxDataSource2(a_);
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x000CA2C8 File Offset: 0x000C84C8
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

		// Token: 0x04000CFF RID: 3327
		private List<DataColBuilder> <<EMPTY_NAME>>;

		// Token: 0x04000D00 RID: 3328
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D01 RID: 3329
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D02 RID: 3330
		private bool <<EMPTY_NAME>>;
	}
}
