using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	/// <summary>
	/// 数据合并工具
	/// </summary>
	// Token: 0x0200034C RID: 844
	[ComVisible(true)]
	[o_00__("0685")]
	public class Merger
	{
		// Token: 0x060033D2 RID: 13266 RVA: 0x001624D0 File Offset: 0x001606D0
		public Merger()
		{
			this.Oooooo0ooOo0.o. = true;
			this.Oooooo0ooOo0.o. = new Dictionary<string, string>();
			this.oo00OOOooo_.o. = new DataTable();
		}

		/// <summary>
		/// 指定要要合并的数据库文件，含路径
		/// </summary>
		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x060033D3 RID: 13267 RVA: 0x001624F5 File Offset: 0x001606F5
		// (set) Token: 0x060033D4 RID: 13268 RVA: 0x001624FD File Offset: 0x001606FD
		public string SourcePath
		{
			get
			{
				return this.Oooooo0ooOo0.o.;
			}
			set
			{
				this.Oooooo0ooOo0.o. = value;
			}
		}

		/// <summary>
		/// 指定数据源名称，从此数据源中合并数据。
		/// </summary>
		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x060033D5 RID: 13269 RVA: 0x00162506 File Offset: 0x00160706
		// (set) Token: 0x060033D6 RID: 13270 RVA: 0x0016250E File Offset: 0x0016070E
		public string ConnectionName
		{
			get
			{
				return this.Oo0O00oO.OO0_O.;
			}
			set
			{
				this.Oo0O00oO.OO0_O. = value;
			}
		}

		/// <summary>
		/// 指定要合并的表的名称
		/// </summary>
		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x060033D7 RID: 13271 RVA: 0x00162517 File Offset: 0x00160717
		// (set) Token: 0x060033D8 RID: 13272 RVA: 0x0016251F File Offset: 0x0016071F
		public string SourceTableName
		{
			get
			{
				return this.oo00oo_0o.0O.;
			}
			set
			{
				this.oo00oo_0o.0O. = value;
			}
		}

		/// <summary>
		/// 指定要合并的文件的格式
		/// </summary>
		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x060033D9 RID: 13273 RVA: 0x00162528 File Offset: 0x00160728
		// (set) Token: 0x060033DA RID: 13274 RVA: 0x00162530 File Offset: 0x00160730
		public string Format
		{
			get
			{
				return this.o0_o_0.00o_O.;
			}
			set
			{
				this.o0_o_0.00o_O. = value;
			}
		}

		/// <summary>
		/// 指定要合并的字段(列)，不同的字段用逗号隔开，如果不指定，则合并所有字段
		/// </summary>
		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x060033DB RID: 13275 RVA: 0x00162539 File Offset: 0x00160739
		// (set) Token: 0x060033DC RID: 13276 RVA: 0x00162541 File Offset: 0x00160741
		public string Fields
		{
			get
			{
				return this.o_0O.o___.;
			}
			set
			{
				this.o_0O.o___. = value;
			}
		}

		/// <summary>
		///  如果要合并有密码的Access文件，可以通过此属性指定密码。
		/// </summary>
		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x060033DD RID: 13277 RVA: 0x0016254A File Offset: 0x0016074A
		// (set) Token: 0x060033DE RID: 13278 RVA: 0x00162552 File Offset: 0x00160752
		public string PassWord
		{
			get
			{
				return this.Oo0____0.0OOO.;
			}
			set
			{
				this.Oo0____0.0OOO. = value;
			}
		}

		/// <summary>
		/// 指定合并条件
		/// </summary>
		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x060033DF RID: 13279 RVA: 0x0016255B File Offset: 0x0016075B
		// (set) Token: 0x060033E0 RID: 13280 RVA: 0x00162563 File Offset: 0x00160763
		public string Filter
		{
			get
			{
				return this.O__O.o00.;
			}
			set
			{
				this.O__O.o00. = value;
			}
		}

		/// <summary>
		/// 指定接收合并数据的数据表的名称，这个表必须是当前项目中已经存在的表
		/// </summary>
		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x060033E1 RID: 13281 RVA: 0x0016256C File Offset: 0x0016076C
		// (set) Token: 0x060033E2 RID: 13282 RVA: 0x00162574 File Offset: 0x00160774
		public string DataTableName
		{
			get
			{
				return this.o.OO_0oO0_O_.;
			}
			set
			{
				this.o.OO_0oO0_O_. = value;
			}
		}

		/// <summary>
		/// 如果合并的是文本文件，用此属性指定第一行是否是列名称
		/// </summary>
		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x060033E3 RID: 13283 RVA: 0x0016257D File Offset: 0x0016077D
		// (set) Token: 0x060033E4 RID: 13284 RVA: 0x00162585 File Offset: 0x00160785
		public bool Header
		{
			get
			{
				return this.Oooooo0ooOo0.o.;
			}
			set
			{
				this.Oooooo0ooOo0.o. = value;
			}
		}

		/// <summary>
		/// 用于指定两个表之间字段的对应关系
		/// </summary>
		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x060033E5 RID: 13285 RVA: 0x0016258E File Offset: 0x0016078E
		public Dictionary<string, string> FieldMaps
		{
			get
			{
				return this.Oooooo0ooOo0.o.;
			}
		}

		/// <summary>
		/// 合并数据
		/// </summary>
		// Token: 0x060033E6 RID: 13286 RVA: 0x00162598 File Offset: 0x00160798
		public void Merge()
		{
			if (Operators.CompareString(this.Fields, "", true) == 0)
			{
				this.Fields = "*";
			}
			if (Operators.CompareString(this.ConnectionName, "", true) == 0)
			{
				string format = this.Format;
				string text;
				if (Operators.CompareString(format, "", true) == 0 || Operators.CompareString(format, "access", true) == 0 || Operators.CompareString(format, "access2007", true) == 0 || Operators.CompareString(format, "access 2007", true) == 0)
				{
					if (Operators.CompareString(this.PassWord, "", true) == 0)
					{
						text = string.Concat(new string[]
						{
							"[;DATABASE=",
							this.SourcePath,
							"].[",
							this.SourceTableName,
							"]"
						});
					}
					else
					{
						text = string.Concat(new string[]
						{
							"[;DATABASE=",
							this.SourcePath,
							";PWD=",
							this.PassWord,
							"].[",
							this.SourceTableName,
							"]"
						});
					}
				}
				else if (Operators.CompareString(format, "excel", true) == 0)
				{
					text = string.Concat(new string[]
					{
						"[EXCEL 8.0;DATABASE=",
						this.SourcePath,
						"].[",
						this.SourceTableName,
						"]"
					});
				}
				else if (Operators.CompareString(format, "excel2007", true) == 0 || Operators.CompareString(format, "excel 2007", true) == 0)
				{
					text = string.Concat(new string[]
					{
						"[EXCEL 12.0;DATABASE=",
						this.SourcePath,
						"].[",
						this.SourceTableName,
						"]"
					});
				}
				else if (Operators.CompareString(format, "dbase", true) == 0)
				{
					text = string.Concat(new string[]
					{
						"[dBASE IV;DATABASE=",
						this.SourcePath,
						"].[",
						this.SourceTableName,
						"]"
					});
				}
				else if (Operators.CompareString(format, "Delimited", true) == 0)
				{
					if (this.Header)
					{
						text = string.Concat(new string[]
						{
							"[text;HDR=Yes;FMT=Delimited;DATABASE=",
							this.SourcePath,
							"].[",
							this.SourceTableName,
							"#txt]"
						});
					}
					else
					{
						text = string.Concat(new string[]
						{
							"[text;HDR=No;FMT=Delimited;DATABASE=",
							this.SourcePath,
							"].[",
							this.SourceTableName,
							"#txt]"
						});
					}
				}
				else
				{
					if (Operators.CompareString(format, "Fixed", true) != 0)
					{
						return;
					}
					if (this.Header)
					{
						text = string.Concat(new string[]
						{
							"[text;HDR=Yes;FMT=Fixed;DATABASE=",
							this.SourcePath,
							"].[",
							this.SourceTableName,
							"#txt]"
						});
					}
					else
					{
						text = string.Concat(new string[]
						{
							"[text;HDR=No;FMT=Fixed;DATABASE=",
							this.SourcePath,
							"].[",
							this.SourceTableName,
							"#txt]"
						});
					}
				}
				text = "Select " + this.Fields + " From " + text;
				if (Operators.CompareString(this.Filter, "", true) > 0)
				{
					text = text + " Where " + this.Filter;
				}
				if (this.SourcePath.ToLower().EndsWith(".accdb") || this.SourcePath.ToLower().EndsWith(".xlsx"))
				{
					this.oo00OOOooo_.o. = new OleDbDataAdapter("", OooOOoOOo.o_0_._Oo_0_.(OO_00oOO.ProjectFile));
				}
				else
				{
					this.oo00OOOooo_.o. = new OleDbDataAdapter("", O00O0_oo_.O_._0o_Oo0.());
				}
				this.oo00OOOooo_.o..SelectCommand.CommandText = text;
			}
			else
			{
				string text = "Select " + this.Fields + " From " + this.SourceTableName;
				if (Operators.CompareString(this.Filter, "", true) > 0)
				{
					text = text + " Where " + this.Filter;
				}
				this.oo00OOOooo_.o. = new OleDbDataAdapter(text, O00O0_oo_.O.o0o_.()[this.ConnectionName]);
			}
			try
			{
				List<string> list = new List<string>();
				new Dictionary<string, string>();
				this.oo00OOOooo_.o..Fill(this.oo00OOOooo_.o.);
				try
				{
					foreach (object obj in this.oo00OOOooo_.o..Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						if (O__OO0__O.oO0.o0O..Contains(dataColumn.ColumnName) && Operators.CompareString(dataColumn.ColumnName, "_SortKey", true) != 0)
						{
							list.Add(dataColumn.ColumnName);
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
					foreach (string name in list)
					{
						this.oo00OOOooo_.o..Columns.Remove(name);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator2;
					((IDisposable)enumerator2).Dispose();
				}
				list.Clear();
				try
				{
					foreach (object obj2 in this.oo00OOOooo_.o..Columns)
					{
						DataColumn dataColumn2 = (DataColumn)obj2;
						if (this.FieldMaps.ContainsKey(dataColumn2.ColumnName))
						{
							dataColumn2.Caption = this.FieldMaps[dataColumn2.ColumnName];
						}
						else if (O00O0_oo_.o0._OO.().Tables[this.DataTableName].Columns.Contains(dataColumn2.ColumnName))
						{
							if (!this.FieldMaps.ContainsValue(dataColumn2.ColumnName))
							{
								dataColumn2.Caption = dataColumn2.ColumnName;
							}
							else
							{
								list.Add(dataColumn2.ColumnName);
							}
						}
						else
						{
							list.Add(dataColumn2.ColumnName);
						}
					}
				}
				finally
				{
					IEnumerator enumerator3;
					if (enumerator3 is IDisposable)
					{
						(enumerator3 as IDisposable).Dispose();
					}
				}
				try
				{
					foreach (string name2 in list)
					{
						this.oo00OOOooo_.o..Columns.Remove(name2);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator4;
					((IDisposable)enumerator4).Dispose();
				}
				OO_00oOO.DataTables[this.DataTableName].StopRedraw();
				DataTable dataTable = O00O0_oo_.o0._OO.().Tables[this.DataTableName];
				List<DataRow> list2 = new List<DataRow>();
				DataRow[] array;
				if (this.oo00OOOooo_.o..Columns.Contains("_SortKey"))
				{
					array = this.oo00OOOooo_.o..Select("", "[_SortKey]");
				}
				else
				{
					array = this.oo00OOOooo_.o..Select();
				}
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					list2.Add(dataTable.NewRow());
				}
				try
				{
					foreach (object obj3 in this.oo00OOOooo_.o..Columns)
					{
						DataColumn dataColumn3 = (DataColumn)obj3;
						string caption = dataColumn3.Caption;
						if (Operators.CompareString(caption, "_SortKey", true) != 0)
						{
							int num2 = list2.Count - 1;
							for (int j = 0; j <= num2; j++)
							{
								list2[j][caption] = RuntimeHelpers.GetObjectValue(array[j][dataColumn3]);
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator5;
					if (enumerator5 is IDisposable)
					{
						(enumerator5 as IDisposable).Dispose();
					}
				}
				try
				{
					foreach (DataRow row in list2)
					{
						dataTable.Rows.Add(row);
					}
				}
				finally
				{
					List<DataRow>.Enumerator enumerator6;
					((IDisposable)enumerator6).Dispose();
				}
				dataTable = null;
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				OO_00oOO.DataTables[this.DataTableName].ResumeRedraw();
			}
		}

		// Token: 0x040014CB RID: 5323
		private string <<EMPTY_NAME>>;

		// Token: 0x040014CC RID: 5324
		private string <<EMPTY_NAME>>;

		// Token: 0x040014CD RID: 5325
		private string <<EMPTY_NAME>>;

		// Token: 0x040014CE RID: 5326
		private string <<EMPTY_NAME>>;

		// Token: 0x040014CF RID: 5327
		private string <<EMPTY_NAME>>;

		// Token: 0x040014D0 RID: 5328
		private string <<EMPTY_NAME>>;

		// Token: 0x040014D1 RID: 5329
		private string <<EMPTY_NAME>>;

		// Token: 0x040014D2 RID: 5330
		private bool <<EMPTY_NAME>>;

		// Token: 0x040014D3 RID: 5331
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x040014D4 RID: 5332
		private string <<EMPTY_NAME>>;

		// Token: 0x040014D5 RID: 5333
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x040014D6 RID: 5334
		private OleDbDataAdapter <<EMPTY_NAME>>;
	}
}
