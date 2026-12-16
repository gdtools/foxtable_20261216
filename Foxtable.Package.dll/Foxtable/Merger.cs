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
	// Token: 0x0200033D RID: 829
	[ComVisible(true)]
	[o_00__("0685")]
	public class Merger
	{
		// Token: 0x060031B3 RID: 12723 RVA: 0x00142ED8 File Offset: 0x001410D8
		public Merger()
		{
			this.Oooooo0ooOo0.o. = true;
			this.Oooooo0ooOo0.o. = new Dictionary<string, string>();
			this.oo00OOOooo_.o. = new DataTable();
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x060031B4 RID: 12724 RVA: 0x00142EFD File Offset: 0x001410FD
		// (set) Token: 0x060031B5 RID: 12725 RVA: 0x00142F05 File Offset: 0x00141105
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

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x060031B6 RID: 12726 RVA: 0x00142F0E File Offset: 0x0014110E
		// (set) Token: 0x060031B7 RID: 12727 RVA: 0x00142F16 File Offset: 0x00141116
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

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x060031B8 RID: 12728 RVA: 0x00142F1F File Offset: 0x0014111F
		// (set) Token: 0x060031B9 RID: 12729 RVA: 0x00142F27 File Offset: 0x00141127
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

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x060031BA RID: 12730 RVA: 0x00142F30 File Offset: 0x00141130
		// (set) Token: 0x060031BB RID: 12731 RVA: 0x00142F38 File Offset: 0x00141138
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

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x060031BC RID: 12732 RVA: 0x00142F41 File Offset: 0x00141141
		// (set) Token: 0x060031BD RID: 12733 RVA: 0x00142F49 File Offset: 0x00141149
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

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x060031BE RID: 12734 RVA: 0x00142F52 File Offset: 0x00141152
		// (set) Token: 0x060031BF RID: 12735 RVA: 0x00142F5A File Offset: 0x0014115A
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

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x060031C0 RID: 12736 RVA: 0x00142F63 File Offset: 0x00141163
		// (set) Token: 0x060031C1 RID: 12737 RVA: 0x00142F6B File Offset: 0x0014116B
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

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x060031C2 RID: 12738 RVA: 0x00142F74 File Offset: 0x00141174
		// (set) Token: 0x060031C3 RID: 12739 RVA: 0x00142F7C File Offset: 0x0014117C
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

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x060031C4 RID: 12740 RVA: 0x00142F85 File Offset: 0x00141185
		// (set) Token: 0x060031C5 RID: 12741 RVA: 0x00142F8D File Offset: 0x0014118D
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

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x060031C6 RID: 12742 RVA: 0x00142F96 File Offset: 0x00141196
		public Dictionary<string, string> FieldMaps
		{
			get
			{
				return this.Oooooo0ooOo0.o.;
			}
		}

		// Token: 0x060031C7 RID: 12743 RVA: 0x00142FA0 File Offset: 0x001411A0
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

		// Token: 0x040013FB RID: 5115
		private string <<EMPTY_NAME>>;

		// Token: 0x040013FC RID: 5116
		private string <<EMPTY_NAME>>;

		// Token: 0x040013FD RID: 5117
		private string <<EMPTY_NAME>>;

		// Token: 0x040013FE RID: 5118
		private string <<EMPTY_NAME>>;

		// Token: 0x040013FF RID: 5119
		private string <<EMPTY_NAME>>;

		// Token: 0x04001400 RID: 5120
		private string <<EMPTY_NAME>>;

		// Token: 0x04001401 RID: 5121
		private string <<EMPTY_NAME>>;

		// Token: 0x04001402 RID: 5122
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001403 RID: 5123
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04001404 RID: 5124
		private string <<EMPTY_NAME>>;

		// Token: 0x04001405 RID: 5125
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04001406 RID: 5126
		private OleDbDataAdapter <<EMPTY_NAME>>;
	}
}
