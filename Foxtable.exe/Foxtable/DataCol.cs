using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002A7 RID: 679
	[ComVisible(true)]
	[o_00__("1356")]
	public class DataCol
	{
		// Token: 0x06002293 RID: 8851 RVA: 0x000F77B0 File Offset: 0x000F59B0
		internal DataCol(DataColumn A_0)
		{
			this.O_O0O__.O_o0o. = new DataColumnProperty(this);
			this.O_O0O__.O_o0o. = 1;
			this.O0O00Oo_._. = true;
			this.o.0o0. = false;
			this.OOo.oooooO0o. = false;
			this.O0O00Oo_._. = BooleanEnum.False;
			this.oO_O.0O0O. = BooleanEnum.True;
			this.OO_0__.0o000o0. = BooleanEnum.Default;
			this.oO__OO__.0OOO_. = DateTimeFormatEnum.Date;
			this.O___oOO0o_._oo. = 4;
			this.oo__.0_OO. = false;
			this.OoO0ooo_.o. = 0;
			this.oO__OO__.0OOO_. = DataMapTypeEnum.无;
			this.oo00Oo0._. = ImageMapTypeEnum.无;
			this.O0__.0o0_oO0. = TextAlignEnum.Default;
			this.Oo_O_.00. = TextAlignEnum.Default;
			this.O_.Oo0_. = true;
			this.oO0o.o. = ",";
			this.Ooo_.oo. = true;
			this.o0oOO.__o. = '\\';
			this.Oo_O_.00. = '|';
			this.o.o0. = 11;
			this.o0O.0. = ExtendColumnTypeEnum.无;
			this.o._oOO0OoO0_o. = 21;
			this.o0O.0. = DockAreaEnum.右;
			this.oo.o_o0O0_0o0_. = false;
			this.Oo.o_00O00. = false;
			this.oO._0OO. = true;
			this.O_0O_.Ooo__O. = true;
			this.oOOO_Oo_Oo.0. = true;
			this.O0oo0O._. = true;
			this.O.O__. = true;
			this.O0oOoO.o__00o. = 6;
			this.OO._O_O0_. = A_0;
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
			{
				this.OO._O_O0_..Table.TableName,
				this.OO._O_O0_..ColumnName
			});
			if (dataRow != null && !dataRow.IsNull("Config"))
			{
				O__OO0__O.oO_OO0.OOoOO.(this.O_O0O__.O_o0o., Conversions.ToString(dataRow["Config"]), '\v');
			}
			if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows.Find(new object[]
			{
				this.OO._O_O0_..Table.TableName,
				this.OO._O_O0_..ColumnName
			}) != null)
			{
				this.O0__.0o0_oO0. = true;
			}
			Type dataType = A_0.DataType;
			typeof(bool);
			if (A_0.ReadOnly && Operators.CompareString(A_0.Expression, "", true) == 0)
			{
				A_0.ReadOnly = false;
			}
			if (A_0.Unique)
			{
				int num = A_0.Table.PrimaryKey.Length - 1;
				bool flag;
				for (int i = 0; i <= num; i++)
				{
					if (A_0 == A_0.Table.PrimaryKey[i])
					{
						flag = true;
						break;
					}
				}
				if (!flag && A_0.Unique)
				{
					A_0.Unique = false;
				}
			}
			if (!A_0.AllowDBNull)
			{
				A_0.AllowDBNull = true;
			}
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x000F7A0C File Offset: 0x000F5C0C
		internal void <<EMPTY_NAME>>()
		{
			this.OO._O_O0_. = null;
			this.Ooo0.0. = null;
			this.Oo0_Oo__o0OO.o. = "";
			this.O0.o_0O. = null;
			this.OO._oOO0_OO. = null;
			if ((this.DataMapType == DataMapTypeEnum.标准 || this.DataMapType == DataMapTypeEnum.代码项目) && this.DataMap != null)
			{
				ListDictionary listDictionary = new ListDictionary();
				foreach (string text in this.DataMap.Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					object obj = null;
					if (this.O0_o.0__o0O_.(text.Substring(0, text.IndexOf('\t')), ref obj))
					{
						listDictionary[RuntimeHelpers.GetObjectValue(obj)] = text.Substring(text.IndexOf('\t') + 1);
					}
				}
				if (listDictionary.Count <= 0)
				{
					goto IL_22D;
				}
				if (this.DataMapType == DataMapTypeEnum.标准)
				{
					this.OO._O_O0_. = listDictionary;
					goto IL_22D;
				}
				this.OO._oOO0_OO. = new Dictionary<string, string>();
				try
				{
					foreach (object obj2 in listDictionary.Keys)
					{
						object objectValue = RuntimeHelpers.GetObjectValue(obj2);
						if (listDictionary[RuntimeHelpers.GetObjectValue(objectValue)] != null)
						{
							this.OO._oOO0_OO..Add(objectValue.ToString(), listDictionary[RuntimeHelpers.GetObjectValue(objectValue)].ToString());
						}
					}
					goto IL_22D;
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
			if (this.DataMapType == DataMapTypeEnum.多列 && this.MultiDataMap != null)
			{
				MultiDataMap multiDataMap = new MultiDataMap();
				string[] array2 = this.MultiDataMap.Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				multiDataMap.DisplayCol = this.MultiDataMapDisplayCol;
				multiDataMap.ValueCol = this.MultiDataMapValueCol;
				foreach (string text2 in array2)
				{
					multiDataMap.Add(text2.Replace("\t", "|"));
				}
				if (array2.Length > 0)
				{
					this.OO._O_O0_. = multiDataMap.CreateDataMap();
				}
			}
			else if (this.DataMapType == DataMapTypeEnum.数据表 && this.DataMapTable != null)
			{
				this.OO._O_O0_. = OooOOoOOo.oooOoo.Oo.(this.DataMapTable, this.DataMapListColumns, this.DataMapValueColumn, this.DataMapListColumn, this.DataMapFilter, this.DataMapSort);
			}
			IL_22D:
			if (this.ImageMapType == ImageMapTypeEnum.有 && this.ImageMap != null)
			{
				ListDictionary listDictionary2 = new ListDictionary();
				string text3 = "";
				foreach (string text4 in this.ImageMap.Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					string text5 = text4.Substring(0, text4.IndexOf('\t'));
					string imageFile = text4.Substring(text4.IndexOf('\t') + 1);
					listDictionary2[text5] = OO_00oOO.GetImage(imageFile);
					if (Operators.CompareString(text3, "", true) > 0)
					{
						text3 += "|";
					}
					text3 += text5;
				}
				this.Ooo0.0. = listDictionary2;
				this.Oo0_Oo__o0OO.o. = text3;
			}
			if ((this.ExtendColumnType == ExtendColumnTypeEnum.多文件 || this.ExtendColumnType == ExtendColumnTypeEnum.文件 || this.ExtendColumnType == ExtendColumnTypeEnum.图片) && this.Remote)
			{
				this.FTPClient = new FTPClient();
				FTPClient ftpclient = this.FTPClient;
				ftpclient.Host = this.Host;
				ftpclient.Account = this.Account;
				ftpclient.RootDir = this.RootDir;
				ftpclient.Password = this.Password;
				ftpclient.UTF8 = this.UTF8;
				ftpclient.Port = this.Port;
			}
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x000F7D9C File Offset: 0x000F5F9C
		private bool <<EMPTY_NAME>>(string A_0, ref object A_1)
		{
			bool result;
			if (this.BaseColumn.DataType == typeof(string))
			{
				A_1 = A_0;
				result = true;
			}
			else if (this.BaseColumn.DataType == typeof(int))
			{
				int num;
				if (int.TryParse(A_0, out num))
				{
					A_1 = num;
					result = true;
				}
				else
				{
					result = false;
				}
			}
			else if (this.BaseColumn.DataType == typeof(long))
			{
				long num2;
				if (long.TryParse(A_0, out num2))
				{
					A_1 = num2;
					result = true;
				}
				else
				{
					result = false;
				}
			}
			else if (this.BaseColumn.DataType == typeof(double))
			{
				double num3;
				if (double.TryParse(A_0, out num3))
				{
					A_1 = num3;
					result = true;
				}
				else
				{
					result = false;
				}
			}
			else if (this.BaseColumn.DataType == typeof(float))
			{
				float num4;
				if (float.TryParse(A_0, out num4))
				{
					A_1 = num4;
					result = true;
				}
				else
				{
					result = false;
				}
			}
			else if (this.BaseColumn.DataType == typeof(short))
			{
				short num5;
				if (short.TryParse(A_0, out num5))
				{
					A_1 = num5;
					result = true;
				}
				else
				{
					result = false;
				}
			}
			else if (this.BaseColumn.DataType == typeof(byte))
			{
				byte b;
				if (byte.TryParse(A_0, out b))
				{
					A_1 = b;
					result = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x000F7F04 File Offset: 0x000F6104
		internal void <<EMPTY_NAME>>(bool A_0 = true)
		{
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
			{
				this.OO._O_O0_..Table.TableName,
				this.OO._O_O0_..ColumnName
			});
			if (dataRow == null)
			{
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].NewRow();
				dataRow["Table"] = this.OO._O_O0_..Table.TableName;
				dataRow["Column"] = this.OO._O_O0_..ColumnName;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Add(dataRow);
			}
			dataRow["Config"] = O__OO0__O.O.__.(this.O_O0O__.O_o0o., false, '\v', false);
			if (A_0)
			{
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
			}
		}

		/// <summary>
		/// 列名
		/// </summary>
		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06002297 RID: 8855 RVA: 0x000F7FFB File Offset: 0x000F61FB
		[o_00__("0409")]
		public string Name
		{
			get
			{
				return this.OO._O_O0_..ColumnName;
			}
		}

		/// <summary>
		/// 返回或设置列的计算表达式
		/// </summary>
		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002298 RID: 8856 RVA: 0x000F8008 File Offset: 0x000F6208
		// (set) Token: 0x06002299 RID: 8857 RVA: 0x000F8018 File Offset: 0x000F6218
		[o_00__("0417")]
		public string Expression
		{
			get
			{
				return this.OO._O_O0_..Expression;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					value = string.Empty;
				}
				if (this.IsTemporary)
				{
					this.OO._O_O0_..Expression = value;
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this.OO._O_O0_..Table)
							{
								table.foxGrid.Invalidate();
							}
						}
						return;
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
				MessageBox.Show("[" + this.Name + "]非表达式列，不能设置计算表达式！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		/// <summary>
		/// 返回或设置列的默认值
		/// </summary>
		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x0600229A RID: 8858 RVA: 0x000F80CC File Offset: 0x000F62CC
		// (set) Token: 0x0600229B RID: 8859 RVA: 0x000F80D4 File Offset: 0x000F62D4
		[o_00__("1281")]
		public string DefaultValue
		{
			get
			{
				return this.Oo_O_o.oo.;
			}
			set
			{
				this.Oo_O_o.oo. = value;
			}
		}

		/// <summary>
		/// 是否允许编辑该列
		/// </summary>
		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x0600229C RID: 8860 RVA: 0x000F80DD File Offset: 0x000F62DD
		// (set) Token: 0x0600229D RID: 8861 RVA: 0x000F80E8 File Offset: 0x000F62E8
		[o_00__("0410")]
		public bool AllowEdit
		{
			get
			{
				return this.O0O00Oo_._.;
			}
			set
			{
				this.O0O00Oo_._. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this.OO._O_O0_..Table && table.Cols.Contains(this.Name) && table.foxGrid.Cols.Contains(this.Name))
							{
								table.foxGrid.Cols[this.Name].Invalidate();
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
					Main.O0.oOO00..o00.oOOo0oOo_. = true;
				}
			}
		}

		/// <summary>
		/// 是否禁止该列输入重复值
		/// </summary>
		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x0600229E RID: 8862 RVA: 0x000F81A8 File Offset: 0x000F63A8
		// (set) Token: 0x0600229F RID: 8863 RVA: 0x000F81B0 File Offset: 0x000F63B0
		[o_00__("0411")]
		public bool Unique
		{
			get
			{
				return this.o.0o0.;
			}
			set
			{
				this.o.0o0. = value;
			}
		}

		/// <summary>
		/// 设置列的日期时间格式
		/// </summary>
		// Token: 0x060022A0 RID: 8864 RVA: 0x000F81BC File Offset: 0x000F63BC
		[o_00__("1611")]
		public void SetDateTimeFormat(DateTimeFormatEnum format)
		{
			this.DateTimeFormat = format;
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable.BaseTable == this.OO._O_O0_..Table && table.Loaded && table.Cols.Contains(this.Name))
					{
						table.Cols[this.Name].SetDateTimeFormat(format);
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
		}

		/// <summary>
		/// 设置列的显示格式。
		/// </summary>
		/// <param name="fmt"></param>
		// Token: 0x060022A1 RID: 8865 RVA: 0x000F8254 File Offset: 0x000F6454
		[o_00__("1659")]
		public void SetFormat(string fmt)
		{
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable.BaseTable == this.OO._O_O0_..Table && table.Loaded && table.Cols.Contains(this.Name))
					{
						table.foxGrid.Cols[this.Name].Format = fmt;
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
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x000F82E8 File Offset: 0x000F64E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Recalc()
		{
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x000F82EA File Offset: 0x000F64EA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Recalc(DataRow dr)
		{
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060022A4 RID: 8868 RVA: 0x000F82EC File Offset: 0x000F64EC
		public Type DataType
		{
			get
			{
				return this.OO._O_O0_..DataType;
			}
		}

		/// <summary>
		/// 如果是字符列，返回该列允许输入的最大长度，否则返回-1
		/// </summary>
		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060022A5 RID: 8869 RVA: 0x000F82F9 File Offset: 0x000F64F9
		[o_00__("0412")]
		public int MaxLength
		{
			get
			{
				return this.OO._O_O0_..MaxLength;
			}
		}

		/// <summary>
		/// 判断该列是否是数值型
		/// </summary>
		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060022A6 RID: 8870 RVA: 0x000F8306 File Offset: 0x000F6506
		[o_00__("0413")]
		public bool IsNumeric
		{
			get
			{
				return O__OO0__O.O_0.Oooo.(this.OO._O_O0_..DataType);
			}
		}

		/// <summary>
		/// 判断该列是否是日期型
		/// </summary>
		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x060022A7 RID: 8871 RVA: 0x000F8318 File Offset: 0x000F6518
		[o_00__("0415")]
		public bool IsDate
		{
			get
			{
				bool result;
				if (this.OO._O_O0_..DataType == typeof(DateTime))
				{
					result = true;
				}
				return result;
			}
		}

		/// <summary>
		/// 判断该列是否是逻辑型
		/// </summary>
		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x060022A8 RID: 8872 RVA: 0x000F8340 File Offset: 0x000F6540
		[o_00__("0416")]
		public bool IsBoolean
		{
			get
			{
				bool result;
				if (this.OO._O_O0_..DataType == typeof(bool))
				{
					result = true;
				}
				return result;
			}
		}

		/// <summary>
		/// 判断该列是否是字符型
		/// </summary>
		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060022A9 RID: 8873 RVA: 0x000F8368 File Offset: 0x000F6568
		[o_00__("0414")]
		public bool IsString
		{
			get
			{
				bool result;
				if (this.OO._O_O0_..DataType == typeof(string))
				{
					result = true;
				}
				return result;
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060022AA RID: 8874 RVA: 0x000F838F File Offset: 0x000F658F
		// (set) Token: 0x060022AB RID: 8875 RVA: 0x000F8397 File Offset: 0x000F6597
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DateTimeFormatEnum DateTimeFormat
		{
			get
			{
				return this.oO__OO__.0OOO_.;
			}
			set
			{
				this.oO__OO__.0OOO_. = value;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x060022AC RID: 8876 RVA: 0x000F83A0 File Offset: 0x000F65A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public O_oO00Oo0o NumericType
		{
			get
			{
				O_oO00Oo0o result;
				if (this.OO._O_O0_..DataType == typeof(decimal))
				{
					result = O_oO00Oo0o.oO.O_o_0.;
				}
				else if (this.OO._O_O0_..DataType == typeof(double))
				{
					result = O_oO00Oo0o.o.0oO_o0.;
				}
				else if (this.OO._O_O0_..DataType == typeof(float))
				{
					result = O_oO00Oo0o.oOOO0O.o.;
				}
				else if (this.OO._O_O0_..DataType == typeof(long))
				{
					result = O_oO00Oo0o.OO.0_O_Oooo0.;
				}
				else if (this.OO._O_O0_..DataType == typeof(int))
				{
					result = O_oO00Oo0o.oO_OOOo__O.0.;
				}
				else if (this.OO._O_O0_..DataType == typeof(short))
				{
					result = O_oO00Oo0o.oOOo00_O_O.00.;
				}
				else if (this.OO._O_O0_..DataType == typeof(byte))
				{
					result = O_oO00Oo0o.OOO0___o0.oOOO.;
				}
				return result;
			}
		}

		/// <summary>
		/// 如果某列被扩展为多文件型，并用于远程文件管理，那么可以用此属性返回一个FTPClient
		/// </summary>
		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x060022AD RID: 8877 RVA: 0x000F846F File Offset: 0x000F666F
		// (set) Token: 0x060022AE RID: 8878 RVA: 0x000F8477 File Offset: 0x000F6677
		[o_00__("1477")]
		public FTPClient FTPClient
		{
			get
			{
				return this.O0.o_0O.;
			}
			internal set
			{
				this.O0.o_0O. = value;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x060022AF RID: 8879 RVA: 0x000F8480 File Offset: 0x000F6680
		// (set) Token: 0x060022B0 RID: 8880 RVA: 0x000F8488 File Offset: 0x000F6688
		internal string Separator
		{
			get
			{
				return this.oO0o.o.;
			}
			set
			{
				this.oO0o.o. = value;
			}
		}

		/// <summary>
		/// 返回所属的DataTable
		/// </summary>
		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x060022B1 RID: 8881 RVA: 0x000F8491 File Offset: 0x000F6691
		public DataTable DataTable
		{
			get
			{
				return OO_00oOO.DataTables[this.OO._O_O0_..Table.TableName];
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060022B2 RID: 8882 RVA: 0x000F84AD File Offset: 0x000F66AD
		internal DataColumnProperty Setting
		{
			get
			{
				return this.O_O0O__.O_o0o.;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060022B3 RID: 8883 RVA: 0x000F84B8 File Offset: 0x000F66B8
		// (set) Token: 0x060022B4 RID: 8884 RVA: 0x000F852E File Offset: 0x000F672E
		internal bool IsTemporary
		{
			get
			{
				bool result;
				if (Operators.CompareString(this.DataTable.UpdateServer, "", true) > 0)
				{
					result = !this.DataTable.UpdateColumns.Contains(this.Name.ToLower());
				}
				else
				{
					result = (this.OO._O_O0_..Table.DataSet == null || this.DataTable.frd_IsTemporary || this.O0__.0o0_oO0.);
				}
				return result;
			}
			set
			{
				if (this.OO._O_O0_..Table.DataSet != null && !this.DataTable.frd_IsTemporary)
				{
					this.O0__.0o0_oO0. = value;
				}
			}
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x000F8558 File Offset: 0x000F6758
		internal bool <<EMPTY_NAME>>()
		{
			checked
			{
				try
				{
					foreach (object obj in O00O0_oo_.o0._OO.().Relations)
					{
						DataRelation dataRelation = (DataRelation)obj;
						DataColumn[] parentColumns = dataRelation.ParentColumns;
						for (int i = 0; i < parentColumns.Length; i++)
						{
							if (parentColumns[i] == this.OO._O_O0_.)
							{
								return true;
							}
						}
						DataColumn[] childColumns = dataRelation.ChildColumns;
						for (int j = 0; j < childColumns.Length; j++)
						{
							if (childColumns[j] == this.OO._O_O0_.)
							{
								return true;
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
				bool result;
				return result;
			}
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x000F8608 File Offset: 0x000F6808
		internal void <<EMPTY_NAME>>()
		{
			OO_00oOO.DataTables[this.OO._O_O0_..Table.TableName].DataCols.Delete(this.OO._O_O0_..ColumnName);
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060022B7 RID: 8887 RVA: 0x000F8639 File Offset: 0x000F6839
		internal DataColumn BaseColumn
		{
			get
			{
				return this.OO._O_O0_.;
			}
		}

		/// <summary>
		/// 返回或设置列标题
		/// </summary>
		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060022B8 RID: 8888 RVA: 0x000F8641 File Offset: 0x000F6841
		// (set) Token: 0x060022B9 RID: 8889 RVA: 0x000F8649 File Offset: 0x000F6849
		[o_00__("1447")]
		public string Caption
		{
			get
			{
				return this.OO._O_O0_.;
			}
			set
			{
				this.OO._O_O0_. = value;
			}
		}

		/// <summary>
		/// 字符型，设置在记录窗口显示的缩写标题
		/// </summary>
		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060022BA RID: 8890 RVA: 0x000F8652 File Offset: 0x000F6852
		// (set) Token: 0x060022BB RID: 8891 RVA: 0x000F865A File Offset: 0x000F685A
		[o_00__("2201")]
		public string ShortCaption
		{
			get
			{
				return this.Oooo._o.;
			}
			set
			{
				this.Oooo._o. = value;
			}
		}

		/// <summary>
		/// 是否在记录窗口显示此列
		/// </summary>
		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060022BC RID: 8892 RVA: 0x000F8663 File Offset: 0x000F6863
		// (set) Token: 0x060022BD RID: 8893 RVA: 0x000F866B File Offset: 0x000F686B
		[o_00__("2201")]
		public BooleanEnum ShowInRecordGrid
		{
			get
			{
				return this.O0__.0o0_oO0.;
			}
			set
			{
				this.O0__.0o0_oO0. = value;
			}
		}

		/// <summary>
		/// 设置此列在记录窗口显示时，行高是默认行高的多少倍。
		/// </summary>
		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060022BE RID: 8894 RVA: 0x000F8674 File Offset: 0x000F6874
		// (set) Token: 0x060022BF RID: 8895 RVA: 0x000F867C File Offset: 0x000F687C
		[o_00__("2201")]
		public int RecordRowHeight
		{
			get
			{
				return this.O_O0O__.O_o0o.;
			}
			set
			{
				this.O_O0O__.O_o0o. = value;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060022C0 RID: 8896 RVA: 0x000F8685 File Offset: 0x000F6885
		// (set) Token: 0x060022C1 RID: 8897 RVA: 0x000F868D File Offset: 0x000F688D
		internal string EditMask
		{
			get
			{
				return this.o.oo_OoO_0.;
			}
			set
			{
				this.o.oo_OoO_0. = value;
			}
		}

		/// <summary>
		/// ImeMode
		/// </summary>
		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060022C2 RID: 8898 RVA: 0x000F8696 File Offset: 0x000F6896
		// (set) Token: 0x060022C3 RID: 8899 RVA: 0x000F869E File Offset: 0x000F689E
		[o_00__("1660")]
		public BooleanEnum ImeMode
		{
			get
			{
				return this.OO_0__.0o000o0.;
			}
			set
			{
				this.OO_0__.0o000o0. = value;
			}
		}

		/// <summary>
		/// 返回或设置逻辑格式
		/// </summary>
		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x060022C4 RID: 8900 RVA: 0x000F86A7 File Offset: 0x000F68A7
		// (set) Token: 0x060022C5 RID: 8901 RVA: 0x000F86AF File Offset: 0x000F68AF
		[o_00__("1306")]
		internal string BooleanFormat
		{
			get
			{
				return this.O00o__._o0_.;
			}
			set
			{
				this.O00o__._o0_. = value;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x060022C6 RID: 8902 RVA: 0x000F86B8 File Offset: 0x000F68B8
		// (set) Token: 0x060022C7 RID: 8903 RVA: 0x000F86C0 File Offset: 0x000F68C0
		internal TextAlignEnum TextAlign
		{
			get
			{
				return this.O0__.0o0_oO0.;
			}
			set
			{
				this.O0__.0o0_oO0. = value;
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x060022C8 RID: 8904 RVA: 0x000F86C9 File Offset: 0x000F68C9
		// (set) Token: 0x060022C9 RID: 8905 RVA: 0x000F86D1 File Offset: 0x000F68D1
		internal TextAlignEnum TextAlignFixed
		{
			get
			{
				return this.Oo_O_.00.;
			}
			set
			{
				this.Oo_O_.00. = value;
			}
		}

		/// <summary>
		/// 是否启用输入助手
		/// </summary>
		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060022CA RID: 8906 RVA: 0x000F86DA File Offset: 0x000F68DA
		// (set) Token: 0x060022CB RID: 8907 RVA: 0x000F86E2 File Offset: 0x000F68E2
		public bool AutoComplete
		{
			get
			{
				return this.o.OO00oO.;
			}
			set
			{
				this.o.OO00oO. = value;
			}
		}

		/// <summary>
		/// 手工针对该列触发DataColChanged事件
		/// </summary>
		// Token: 0x060022CC RID: 8908 RVA: 0x000F86EB File Offset: 0x000F68EB
		[o_00__("1468")]
		public void RaiseDataColChanged()
		{
			this.DataTable.o_o_0__.oO0O_.(this);
		}

		/// <summary>
		/// 手工针对该列触发DataColChanged事件
		/// </summary>
		/// <param name="dataRow">指定触发事件的行</param>
		// Token: 0x060022CD RID: 8909 RVA: 0x000F86F9 File Offset: 0x000F68F9
		[o_00__("1468")]
		public void RaiseDataColChanged(DataRow dataRow)
		{
			this.DataTable.o_o_0__.oO0O_.(this, dataRow);
		}

		/// <summary>
		/// 手工针对该列触发DataColChanged事件
		/// </summary>
		/// <param name="Filter">指定触发条件</param>
		// Token: 0x060022CE RID: 8910 RVA: 0x000F8708 File Offset: 0x000F6908
		[o_00__("1468")]
		public void RaiseDataColChanged(string Filter)
		{
			try
			{
				foreach (DataRow a_ in this.DataTable.Select(Filter))
				{
					this.DataTable.o_o_0__.oO0O_.(this, a_);
				}
			}
			finally
			{
				List<DataRow>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060022CF RID: 8911 RVA: 0x000F8768 File Offset: 0x000F6968
		// (set) Token: 0x060022D0 RID: 8912 RVA: 0x000F8770 File Offset: 0x000F6970
		internal string ComboList
		{
			get
			{
				return this.o0.Ooo0O_.;
			}
			set
			{
				this.o0.Ooo0O_. = value;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060022D1 RID: 8913 RVA: 0x000F8779 File Offset: 0x000F6979
		// (set) Token: 0x060022D2 RID: 8914 RVA: 0x000F8781 File Offset: 0x000F6981
		internal string DisplayMember
		{
			get
			{
				return this.oo__.O0O.;
			}
			set
			{
				this.oo__.O0O. = value;
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060022D3 RID: 8915 RVA: 0x000F878A File Offset: 0x000F698A
		// (set) Token: 0x060022D4 RID: 8916 RVA: 0x000F8792 File Offset: 0x000F6992
		internal string ValueMember
		{
			get
			{
				return this.oO.0OOo.;
			}
			set
			{
				this.oO.0OOo. = value;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060022D5 RID: 8917 RVA: 0x000F879B File Offset: 0x000F699B
		// (set) Token: 0x060022D6 RID: 8918 RVA: 0x000F87A3 File Offset: 0x000F69A3
		internal string DataSource
		{
			get
			{
				return this.O.__oo0oo00O.;
			}
			set
			{
				this.O.__oo0oo00O. = value;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060022D7 RID: 8919 RVA: 0x000F87AC File Offset: 0x000F69AC
		// (set) Token: 0x060022D8 RID: 8920 RVA: 0x000F87B4 File Offset: 0x000F69B4
		internal string DataFilter
		{
			get
			{
				return this.O._00O.;
			}
			set
			{
				this.O._00O. = value;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060022D9 RID: 8921 RVA: 0x000F87BD File Offset: 0x000F69BD
		// (set) Token: 0x060022DA RID: 8922 RVA: 0x000F87C5 File Offset: 0x000F69C5
		internal string DataSort
		{
			get
			{
				return this.oo0_oo00._O.;
			}
			set
			{
				this.oo0_oo00._O. = value;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060022DB RID: 8923 RVA: 0x000F87CE File Offset: 0x000F69CE
		// (set) Token: 0x060022DC RID: 8924 RVA: 0x000F87D6 File Offset: 0x000F69D6
		internal bool AllowEditValue
		{
			get
			{
				return this.Ooo_.oo.;
			}
			set
			{
				this.Ooo_.oo. = value;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060022DD RID: 8925 RVA: 0x000F87DF File Offset: 0x000F69DF
		// (set) Token: 0x060022DE RID: 8926 RVA: 0x000F87E7 File Offset: 0x000F69E7
		internal bool MultiColumn
		{
			get
			{
				return this.Oo0_0o._0__0_O.;
			}
			set
			{
				this.Oo0_0o._0__0_O. = value;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060022DF RID: 8927 RVA: 0x000F87F0 File Offset: 0x000F69F0
		// (set) Token: 0x060022E0 RID: 8928 RVA: 0x000F87F8 File Offset: 0x000F69F8
		internal int ColumnWidth
		{
			get
			{
				return this.o.O0O.;
			}
			set
			{
				this.o.O0O. = value;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x060022E1 RID: 8929 RVA: 0x000F8801 File Offset: 0x000F6A01
		// (set) Token: 0x060022E2 RID: 8930 RVA: 0x000F8809 File Offset: 0x000F6A09
		internal int DropDownWidth
		{
			get
			{
				return this.Oo_O__0.0o.;
			}
			set
			{
				this.Oo_O__0.0o. = value;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x060022E3 RID: 8931 RVA: 0x000F8812 File Offset: 0x000F6A12
		// (set) Token: 0x060022E4 RID: 8932 RVA: 0x000F881A File Offset: 0x000F6A1A
		internal int DropDownHeight
		{
			get
			{
				return this.O0_Ooo._.;
			}
			set
			{
				this.O0_Ooo._. = value;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x060022E5 RID: 8933 RVA: 0x000F8823 File Offset: 0x000F6A23
		// (set) Token: 0x060022E6 RID: 8934 RVA: 0x000F882B File Offset: 0x000F6A2B
		internal int MaxDropDownItems
		{
			get
			{
				return this.o.o0.;
			}
			set
			{
				value = Math.Max(1, value);
				this.o.o0. = value;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x060022E7 RID: 8935 RVA: 0x000F883D File Offset: 0x000F6A3D
		// (set) Token: 0x060022E8 RID: 8936 RVA: 0x000F8845 File Offset: 0x000F6A45
		internal int ItemSpacing
		{
			get
			{
				return this.O0oOoO.o__00o.;
			}
			set
			{
				this.O0oOoO.o__00o. = value;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x060022E9 RID: 8937 RVA: 0x000F884E File Offset: 0x000F6A4E
		// (set) Token: 0x060022EA RID: 8938 RVA: 0x000F8856 File Offset: 0x000F6A56
		internal string TreeFile
		{
			get
			{
				return this.O_OO._O00o__o.;
			}
			set
			{
				this.O_OO._O00o__o. = value;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x060022EB RID: 8939 RVA: 0x000F885F File Offset: 0x000F6A5F
		// (set) Token: 0x060022EC RID: 8940 RVA: 0x000F8867 File Offset: 0x000F6A67
		internal string TreeReceiveCols
		{
			get
			{
				return this.O.O00oOOO__O0_.;
			}
			set
			{
				this.O.O00oOOO__O0_. = value;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x060022ED RID: 8941 RVA: 0x000F8870 File Offset: 0x000F6A70
		// (set) Token: 0x060022EE RID: 8942 RVA: 0x000F8878 File Offset: 0x000F6A78
		internal string TreeSourceTable
		{
			get
			{
				return this.o__o_0O.OoO.;
			}
			set
			{
				this.o__o_0O.OoO. = value;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x060022EF RID: 8943 RVA: 0x000F8881 File Offset: 0x000F6A81
		// (set) Token: 0x060022F0 RID: 8944 RVA: 0x000F8889 File Offset: 0x000F6A89
		internal string TreeBuildCols
		{
			get
			{
				return this.O._O0o_OO.;
			}
			set
			{
				this.O._O0o_OO. = value;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x060022F1 RID: 8945 RVA: 0x000F8892 File Offset: 0x000F6A92
		// (set) Token: 0x060022F2 RID: 8946 RVA: 0x000F889A File Offset: 0x000F6A9A
		internal string TreeFilter
		{
			get
			{
				return this.o0._O__.;
			}
			set
			{
				this.o0._O__. = value;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x060022F3 RID: 8947 RVA: 0x000F88A3 File Offset: 0x000F6AA3
		// (set) Token: 0x060022F4 RID: 8948 RVA: 0x000F88AB File Offset: 0x000F6AAB
		internal string TreeSourceCols
		{
			get
			{
				return this.o.O00__OOO.;
			}
			set
			{
				this.o.O00__OOO. = value;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x060022F5 RID: 8949 RVA: 0x000F88B4 File Offset: 0x000F6AB4
		// (set) Token: 0x060022F6 RID: 8950 RVA: 0x000F88BC File Offset: 0x000F6ABC
		internal char TreePathSeparator
		{
			get
			{
				return this.o0oOO.__o.;
			}
			set
			{
				if (Operators.CompareString(Conversions.ToString(value), "", true) == 0)
				{
					value = '\\';
				}
				this.o0oOO.__o. = value;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x060022F7 RID: 8951 RVA: 0x000F88DC File Offset: 0x000F6ADC
		// (set) Token: 0x060022F8 RID: 8952 RVA: 0x000F88E4 File Offset: 0x000F6AE4
		internal char TreeContentSeparator
		{
			get
			{
				return this.Oo_O_.00.;
			}
			set
			{
				if (Operators.CompareString(Conversions.ToString(value), "", true) == 0)
				{
					value = '|';
				}
				this.Oo_O_.00. = value;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x060022F9 RID: 8953 RVA: 0x000F8904 File Offset: 0x000F6B04
		// (set) Token: 0x060022FA RID: 8954 RVA: 0x000F890C File Offset: 0x000F6B0C
		internal bool TreeSeparateContent
		{
			get
			{
				return this.O0oo0_oo0.0.;
			}
			set
			{
				this.O0oo0_oo0.0. = value;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x060022FB RID: 8955 RVA: 0x000F8915 File Offset: 0x000F6B15
		// (set) Token: 0x060022FC RID: 8956 RVA: 0x000F891D File Offset: 0x000F6B1D
		internal DataMapTypeEnum DataMapType
		{
			get
			{
				return this.oO__OO__.0OOO_.;
			}
			set
			{
				this.oO__OO__.0OOO_. = value;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x060022FD RID: 8957 RVA: 0x000F8926 File Offset: 0x000F6B26
		// (set) Token: 0x060022FE RID: 8958 RVA: 0x000F892E File Offset: 0x000F6B2E
		internal ImageMapTypeEnum ImageMapType
		{
			get
			{
				return this.oo00Oo0._.;
			}
			set
			{
				this.oo00Oo0._. = value;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x060022FF RID: 8959 RVA: 0x000F8937 File Offset: 0x000F6B37
		// (set) Token: 0x06002300 RID: 8960 RVA: 0x000F893F File Offset: 0x000F6B3F
		internal bool ImageAndText
		{
			get
			{
				return this.O_.Oo0_.;
			}
			set
			{
				this.O_.Oo0_. = value;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06002301 RID: 8961 RVA: 0x000F8948 File Offset: 0x000F6B48
		// (set) Token: 0x06002302 RID: 8962 RVA: 0x000F8950 File Offset: 0x000F6B50
		internal ExtendColumnTypeEnum ExtendColumnType
		{
			get
			{
				return this.o0O.0.;
			}
			set
			{
				if (this.OO._O_O0_. != null)
				{
					ExtendColumnTypeEnum extendColumnTypeEnum = value;
					if (extendColumnTypeEnum != ExtendColumnTypeEnum.无)
					{
						if (extendColumnTypeEnum != ExtendColumnTypeEnum.色彩)
						{
							if (extendColumnTypeEnum != ExtendColumnTypeEnum.时段)
							{
								if (this.OO._O_O0_..DataType != typeof(string))
								{
									if (OO_00oOO.SystemReady)
									{
										MessageBox.Show("只有字符列或者备注列才能扩展为" + value.ToString() + "列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
										return;
									}
									return;
								}
							}
							else if (this.OO._O_O0_..DataType != typeof(double))
							{
								if (OO_00oOO.SystemReady)
								{
									MessageBox.Show("只有双精度小数列才能扩展为时段列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
									return;
								}
								return;
							}
						}
						else if (this.OO._O_O0_..DataType != typeof(int))
						{
							if (OO_00oOO.SystemReady)
							{
								MessageBox.Show("只有整数列才能扩展为色彩列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							return;
						}
					}
				}
				this.o0O.0. = value;
			}
		}

		/// <summary>
		/// 返回或设置设置列的扩展类型。
		/// </summary>
		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06002303 RID: 8963 RVA: 0x000F8A34 File Offset: 0x000F6C34
		// (set) Token: 0x06002304 RID: 8964 RVA: 0x000F8A3C File Offset: 0x000F6C3C
		[o_00__("1656")]
		public ExtendTypeEnum ExtendType
		{
			get
			{
				return (ExtendTypeEnum)this.o0O.0.;
			}
			set
			{
				this.o0O.0. = (ExtendColumnTypeEnum)value;
				if (this.OO._O_O0_..Table.DataSet == O00O0_oo_.o0._OO.())
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.DataTable == this.DataTable && table.Cols.Contains(this.Name))
							{
								table.Cols[this.Name].o0._.();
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
				}
			}
		}

		/// <summary>
		/// 是否采用远程FTP管理文件
		/// </summary>
		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06002305 RID: 8965 RVA: 0x000F8AD8 File Offset: 0x000F6CD8
		// (set) Token: 0x06002306 RID: 8966 RVA: 0x000F8AE0 File Offset: 0x000F6CE0
		[o_00__("2040")]
		public bool Remote
		{
			get
			{
				return this.O0.o_oo0O.;
			}
			set
			{
				this.O0.o_oo0O. = value;
				if ((this.OO._O_O0_..Table.DataSet != O00O0_oo_.o0._OO.() || (O00O0_oo_.o0._OO.() == this.DataTable.BaseTable.DataSet && OO_00oOO.SystemReady)) && ((this.ExtendType == ExtendTypeEnum.File || this.ExtendType == ExtendTypeEnum.Files || this.ExtendType == ExtendTypeEnum.Images) & this.Remote))
				{
					this.O0_o.0__o0O_.();
				}
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06002307 RID: 8967 RVA: 0x000F8B56 File Offset: 0x000F6D56
		// (set) Token: 0x06002308 RID: 8968 RVA: 0x000F8B5E File Offset: 0x000F6D5E
		internal string Host
		{
			get
			{
				return this.o._0OOo0o0O_O_.;
			}
			set
			{
				this.o._0OOo0o0O_O_. = value;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06002309 RID: 8969 RVA: 0x000F8B67 File Offset: 0x000F6D67
		// (set) Token: 0x0600230A RID: 8970 RVA: 0x000F8B6F File Offset: 0x000F6D6F
		internal string Account
		{
			get
			{
				return this.Oo0._0.;
			}
			set
			{
				this.Oo0._0. = value;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x0600230B RID: 8971 RVA: 0x000F8B78 File Offset: 0x000F6D78
		// (set) Token: 0x0600230C RID: 8972 RVA: 0x000F8B80 File Offset: 0x000F6D80
		internal string Password
		{
			get
			{
				return this.OO0O.Oo0oo_.;
			}
			set
			{
				this.OO0O.Oo0oo_. = value;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x0600230D RID: 8973 RVA: 0x000F8B89 File Offset: 0x000F6D89
		// (set) Token: 0x0600230E RID: 8974 RVA: 0x000F8B91 File Offset: 0x000F6D91
		internal bool UTF8
		{
			get
			{
				return this.O_O.OOoO_.;
			}
			set
			{
				this.O_O.OOoO_. = value;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x0600230F RID: 8975 RVA: 0x000F8B9A File Offset: 0x000F6D9A
		// (set) Token: 0x06002310 RID: 8976 RVA: 0x000F8BA2 File Offset: 0x000F6DA2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Port
		{
			get
			{
				return this.o._oOO0OoO0_o.;
			}
			set
			{
				this.o._oOO0OoO0_o. = value;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06002311 RID: 8977 RVA: 0x000F8BAB File Offset: 0x000F6DAB
		// (set) Token: 0x06002312 RID: 8978 RVA: 0x000F8BB3 File Offset: 0x000F6DB3
		internal string RootDir
		{
			get
			{
				return this.o_o__.0ooo_0.;
			}
			set
			{
				this.o_o__.0ooo_0. = value;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06002313 RID: 8979 RVA: 0x000F8BBC File Offset: 0x000F6DBC
		// (set) Token: 0x06002314 RID: 8980 RVA: 0x000F8BC4 File Offset: 0x000F6DC4
		internal bool AutoDownload
		{
			get
			{
				return this.O0oo0O._.;
			}
			set
			{
				this.O0oo0O._. = value;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06002315 RID: 8981 RVA: 0x000F8BCD File Offset: 0x000F6DCD
		// (set) Token: 0x06002316 RID: 8982 RVA: 0x000F8BD5 File Offset: 0x000F6DD5
		internal bool AutoUpdate
		{
			get
			{
				return this.O.O__.;
			}
			set
			{
				this.O.O__. = value;
			}
		}

		/// <summary>
		/// 对于扩展类型为图片、文件或者多文件的列，可以用此属性设置文件类型
		/// </summary>
		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06002317 RID: 8983 RVA: 0x000F8BDE File Offset: 0x000F6DDE
		// (set) Token: 0x06002318 RID: 8984 RVA: 0x000F8BE6 File Offset: 0x000F6DE6
		[o_00__("2047")]
		public string FileFilter
		{
			get
			{
				return this.o__Oo._oOoO_0.;
			}
			set
			{
				this.o__Oo._oOoO_0. = value;
			}
		}

		/// <summary>
		/// 如果列的扩展类型为图片、文件、或者多文件，可以用此属性指定文件的存储位置
		/// </summary>
		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06002319 RID: 8985 RVA: 0x000F8BEF File Offset: 0x000F6DEF
		// (set) Token: 0x0600231A RID: 8986 RVA: 0x000F8BF7 File Offset: 0x000F6DF7
		[o_00__("2043")]
		public string DefaultFolder
		{
			get
			{
				return this.OoO_.o.;
			}
			set
			{
				this.OoO_.o. = value;
			}
		}

		/// <summary>
		///
		/// </summary>
		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x0600231B RID: 8987 RVA: 0x000F8C00 File Offset: 0x000F6E00
		// (set) Token: 0x0600231C RID: 8988 RVA: 0x000F8C08 File Offset: 0x000F6E08
		[o_00__("2499")]
		public string SourceFolder
		{
			get
			{
				return this.o0O0._Oo_O_.;
			}
			set
			{
				this.o0O0._Oo_O_. = value;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x0600231D RID: 8989 RVA: 0x000F8C11 File Offset: 0x000F6E11
		// (set) Token: 0x0600231E RID: 8990 RVA: 0x000F8C19 File Offset: 0x000F6E19
		internal string LastFolder
		{
			get
			{
				return this.O.0_Ooo.;
			}
			set
			{
				this.O.0_Ooo. = value;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x0600231F RID: 8991 RVA: 0x000F8C22 File Offset: 0x000F6E22
		// (set) Token: 0x06002320 RID: 8992 RVA: 0x000F8C2A File Offset: 0x000F6E2A
		internal bool UsetBuildInEditor
		{
			get
			{
				return this.OOo.oooooO0o.;
			}
			set
			{
				this.OOo.oooooO0o. = value;
			}
		}

		/// <summary>
		/// 返回或设置数值列允许输入的最大小数位数
		/// </summary>
		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002321 RID: 8993 RVA: 0x000F8C33 File Offset: 0x000F6E33
		// (set) Token: 0x06002322 RID: 8994 RVA: 0x000F8C3B File Offset: 0x000F6E3B
		[o_00__("2046")]
		public int Decimals
		{
			get
			{
				return this.O___oOO0o_._oo.;
			}
			set
			{
				if (value > 28)
				{
					value = 28;
				}
				else if (value < 0)
				{
					value = 0;
				}
				this.O___oOO0o_._oo. = value;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002323 RID: 8995 RVA: 0x000F8C56 File Offset: 0x000F6E56
		internal IDictionary DataDictionary
		{
			get
			{
				return this.OO._O_O0_.;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002324 RID: 8996 RVA: 0x000F8C5E File Offset: 0x000F6E5E
		internal IDictionary imageDictionary
		{
			get
			{
				return this.Ooo0.0.;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002325 RID: 8997 RVA: 0x000F8C66 File Offset: 0x000F6E66
		internal string imageValues
		{
			get
			{
				return this.Oo0_Oo__o0OO.o.;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002326 RID: 8998 RVA: 0x000F8C6E File Offset: 0x000F6E6E
		// (set) Token: 0x06002327 RID: 8999 RVA: 0x000F8C76 File Offset: 0x000F6E76
		internal bool FixedDecimals
		{
			get
			{
				return this.oo__.0_OO.;
			}
			set
			{
				this.oo__.0_OO. = value;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06002328 RID: 9000 RVA: 0x000F8C7F File Offset: 0x000F6E7F
		// (set) Token: 0x06002329 RID: 9001 RVA: 0x000F8C87 File Offset: 0x000F6E87
		internal int FixedDigits
		{
			get
			{
				return this.OoO0ooo_.o.;
			}
			set
			{
				this.OoO0ooo_.o. = value;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x0600232A RID: 9002 RVA: 0x000F8C90 File Offset: 0x000F6E90
		// (set) Token: 0x0600232B RID: 9003 RVA: 0x000F8C98 File Offset: 0x000F6E98
		internal bool ThousandSeparator
		{
			get
			{
				return this.o.0O0o__00oO0O.;
			}
			set
			{
				this.o.0O0o__00oO0O. = value;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x0600232C RID: 9004 RVA: 0x000F8CA1 File Offset: 0x000F6EA1
		// (set) Token: 0x0600232D RID: 9005 RVA: 0x000F8CA9 File Offset: 0x000F6EA9
		internal bool PercentStyle
		{
			get
			{
				return this.o_oO._o00.;
			}
			set
			{
				this.o_oO._o00. = value;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x0600232E RID: 9006 RVA: 0x000F8CB2 File Offset: 0x000F6EB2
		// (set) Token: 0x0600232F RID: 9007 RVA: 0x000F8CBA File Offset: 0x000F6EBA
		internal bool ShowCurrencySymbol
		{
			get
			{
				return this.o.o0_.;
			}
			set
			{
				this.o.o0_. = value;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06002330 RID: 9008 RVA: 0x000F8CC3 File Offset: 0x000F6EC3
		// (set) Token: 0x06002331 RID: 9009 RVA: 0x000F8CCB File Offset: 0x000F6ECB
		internal string CurrencySymbol
		{
			get
			{
				return this.O___.00.;
			}
			set
			{
				this.O___.00. = value;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06002332 RID: 9010 RVA: 0x000F8CD4 File Offset: 0x000F6ED4
		// (set) Token: 0x06002333 RID: 9011 RVA: 0x000F8CDC File Offset: 0x000F6EDC
		internal string DataMap
		{
			get
			{
				return this.O.000O0_o00o.;
			}
			set
			{
				this.O.000O0_o00o. = value;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06002334 RID: 9012 RVA: 0x000F8CE5 File Offset: 0x000F6EE5
		// (set) Token: 0x06002335 RID: 9013 RVA: 0x000F8CED File Offset: 0x000F6EED
		internal string ImageMap
		{
			get
			{
				return this.O_.Oo0_.;
			}
			set
			{
				this.O_.Oo0_. = value;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06002336 RID: 9014 RVA: 0x000F8CF6 File Offset: 0x000F6EF6
		// (set) Token: 0x06002337 RID: 9015 RVA: 0x000F8CFE File Offset: 0x000F6EFE
		internal string DataMapTable
		{
			get
			{
				return this.O._OO0O0o_O0.;
			}
			set
			{
				this.O._OO0O0o_O0. = value;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06002338 RID: 9016 RVA: 0x000F8D07 File Offset: 0x000F6F07
		// (set) Token: 0x06002339 RID: 9017 RVA: 0x000F8D0F File Offset: 0x000F6F0F
		internal string DataMapListColumns
		{
			get
			{
				return this.O00_._0_O.;
			}
			set
			{
				this.O00_._0_O. = value;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x0600233A RID: 9018 RVA: 0x000F8D18 File Offset: 0x000F6F18
		// (set) Token: 0x0600233B RID: 9019 RVA: 0x000F8D20 File Offset: 0x000F6F20
		internal string DataMapValueColumn
		{
			get
			{
				return this.OoooO0_.oo__.;
			}
			set
			{
				this.OoooO0_.oo__. = value;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x0600233C RID: 9020 RVA: 0x000F8D29 File Offset: 0x000F6F29
		// (set) Token: 0x0600233D RID: 9021 RVA: 0x000F8D31 File Offset: 0x000F6F31
		internal string DataMapListColumn
		{
			get
			{
				return this.o.o0OO.;
			}
			set
			{
				this.o.o0OO. = value;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x0600233E RID: 9022 RVA: 0x000F8D3A File Offset: 0x000F6F3A
		// (set) Token: 0x0600233F RID: 9023 RVA: 0x000F8D42 File Offset: 0x000F6F42
		internal string DataMapFilter
		{
			get
			{
				return this.OOo.O0o0O_.;
			}
			set
			{
				this.OOo.O0o0O_. = value;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06002340 RID: 9024 RVA: 0x000F8D4B File Offset: 0x000F6F4B
		// (set) Token: 0x06002341 RID: 9025 RVA: 0x000F8D53 File Offset: 0x000F6F53
		internal string DataMapSort
		{
			get
			{
				return this.oo0oO.0.;
			}
			set
			{
				this.oo0oO.0. = value;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06002342 RID: 9026 RVA: 0x000F8D5C File Offset: 0x000F6F5C
		// (set) Token: 0x06002343 RID: 9027 RVA: 0x000F8D64 File Offset: 0x000F6F64
		internal string MultiDataMap
		{
			get
			{
				return this.Oo_o0oO.oo0_.;
			}
			set
			{
				this.Oo_o0oO.oo0_. = value;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06002344 RID: 9028 RVA: 0x000F8D6D File Offset: 0x000F6F6D
		// (set) Token: 0x06002345 RID: 9029 RVA: 0x000F8D75 File Offset: 0x000F6F75
		internal bool MultiDataMapAutoKeys
		{
			get
			{
				return this.Oo0o0oO__.o_o_.;
			}
			set
			{
				this.Oo0o0oO__.o_o_. = value;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06002346 RID: 9030 RVA: 0x000F8D7E File Offset: 0x000F6F7E
		// (set) Token: 0x06002347 RID: 9031 RVA: 0x000F8D86 File Offset: 0x000F6F86
		internal int MultiDataMapDisplayCol
		{
			get
			{
				return this.oO00.OOO_o0o.;
			}
			set
			{
				this.oO00.OOO_o0o. = value;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06002348 RID: 9032 RVA: 0x000F8D8F File Offset: 0x000F6F8F
		// (set) Token: 0x06002349 RID: 9033 RVA: 0x000F8D97 File Offset: 0x000F6F97
		internal int MultiDataMapValueCol
		{
			get
			{
				return this.O_oO0.Oo0o_O.;
			}
			set
			{
				this.O_oO0.Oo0o_O. = value;
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x0600234A RID: 9034 RVA: 0x000F8DA0 File Offset: 0x000F6FA0
		// (set) Token: 0x0600234B RID: 9035 RVA: 0x000F8DA8 File Offset: 0x000F6FA8
		internal DockAreaEnum DockArea
		{
			get
			{
				return this.o0O.0.;
			}
			set
			{
				this.o0O.0. = value;
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x0600234C RID: 9036 RVA: 0x000F8DB1 File Offset: 0x000F6FB1
		// (set) Token: 0x0600234D RID: 9037 RVA: 0x000F8DB9 File Offset: 0x000F6FB9
		internal bool DockTitle
		{
			get
			{
				return this.oo.o_o0O0_0o0_.;
			}
			set
			{
				this.oo.o_o0O0_0o0_. = value;
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x0600234E RID: 9038 RVA: 0x000F8DC2 File Offset: 0x000F6FC2
		// (set) Token: 0x0600234F RID: 9039 RVA: 0x000F8DCA File Offset: 0x000F6FCA
		internal bool AutoHide
		{
			get
			{
				return this.Oo.o_00O00.;
			}
			set
			{
				this.Oo.o_00O00. = value;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06002350 RID: 9040 RVA: 0x000F8DD3 File Offset: 0x000F6FD3
		// (set) Token: 0x06002351 RID: 9041 RVA: 0x000F8DDB File Offset: 0x000F6FDB
		internal bool ShowCaption
		{
			get
			{
				return this.oO._0OO.;
			}
			set
			{
				this.oO._0OO. = value;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06002352 RID: 9042 RVA: 0x000F8DE4 File Offset: 0x000F6FE4
		// (set) Token: 0x06002353 RID: 9043 RVA: 0x000F8DEC File Offset: 0x000F6FEC
		internal bool AllowClose
		{
			get
			{
				return this.O_0O_.Ooo__O.;
			}
			set
			{
				this.O_0O_.Ooo__O. = value;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06002354 RID: 9044 RVA: 0x000F8DF5 File Offset: 0x000F6FF5
		// (set) Token: 0x06002355 RID: 9045 RVA: 0x000F8DFD File Offset: 0x000F6FFD
		internal string CustomImage
		{
			get
			{
				return this.ooO0_00O_OO.O.;
			}
			set
			{
				this.ooO0_00O_OO.O. = value;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06002356 RID: 9046 RVA: 0x000F8E06 File Offset: 0x000F7006
		// (set) Token: 0x06002357 RID: 9047 RVA: 0x000F8E0E File Offset: 0x000F700E
		internal bool AutoOpen
		{
			get
			{
				return this.oOOO_Oo_Oo.0.;
			}
			set
			{
				this.oOOO_Oo_Oo.0. = value;
			}
		}

		/// <summary>
		/// 是否自动删除附件
		/// </summary>
		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06002358 RID: 9048 RVA: 0x000F8E17 File Offset: 0x000F7017
		// (set) Token: 0x06002359 RID: 9049 RVA: 0x000F8E1F File Offset: 0x000F701F
		[o_00__("0088")]
		public BooleanEnum AutoDeleteAttachFile
		{
			get
			{
				return this.O0O00Oo_._.;
			}
			set
			{
				this.O0O00Oo_._. = value;
			}
		}

		/// <summary>
		/// 是否自动复制附件
		/// </summary>
		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x000F8E28 File Offset: 0x000F7028
		// (set) Token: 0x0600235B RID: 9051 RVA: 0x000F8E30 File Offset: 0x000F7030
		[o_00__("0088")]
		public BooleanEnum AutoCopyAttachFile
		{
			get
			{
				return this.oO_O.0O0O.;
			}
			set
			{
				this.oO_O.0O0O. = value;
			}
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x000F8E3C File Offset: 0x000F703C
		internal void <<EMPTY_NAME>>(string A_0)
		{
			if (Operators.CompareString(A_0.Substring(1, 1), ":", true) != 0 && !A_0.StartsWith("\\\\"))
			{
				if (this.Remote)
				{
					A_0 = OO_00oOO.ProjectPath + "RemoteFiles\\" + A_0.Replace("/", "\\").Trim(new char[]
					{
						'\\'
					});
				}
				else
				{
					if (Operators.CompareString(this.DefaultFolder, "", true) > 0)
					{
						A_0 = this.DefaultFolder.TrimEnd(new char[]
						{
							'\\'
						}) + "\\" + A_0;
						if (Operators.CompareString(A_0.Substring(1, 1), ":", true) != 0 && !A_0.StartsWith("\\\\"))
						{
							A_0 = OO_00oOO.ProjectPath + "Attachments\\" + A_0.Trim(new char[]
							{
								'\\'
							});
						}
					}
					else
					{
						A_0 = O0_0_O__.oo_0._0.(A_0);
					}
					if (!A_0.StartsWith(OO_00oOO.ProjectPath, StringComparison.CurrentCultureIgnoreCase) && (Operators.CompareString(this.DefaultFolder, "", true) <= 0 || !A_0.StartsWith(this.DefaultFolder, StringComparison.CurrentCultureIgnoreCase)))
					{
						return;
					}
				}
			}
			if (c.oo0o__o00O._.().FileSystem.FileExists(A_0))
			{
				try
				{
					c.oo0o__o00O._.().FileSystem.DeleteFile(A_0);
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x04000E55 RID: 3669
		private DataColumn <<EMPTY_NAME>>;

		// Token: 0x04000E56 RID: 3670
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E57 RID: 3671
		private DataColumnProperty <<EMPTY_NAME>>;

		// Token: 0x04000E58 RID: 3672
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E59 RID: 3673
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E5A RID: 3674
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000E5B RID: 3675
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E5C RID: 3676
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E5D RID: 3677
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E5E RID: 3678
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E5F RID: 3679
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E60 RID: 3680
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000E61 RID: 3681
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000E62 RID: 3682
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000E63 RID: 3683
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E64 RID: 3684
		private DateTimeFormatEnum <<EMPTY_NAME>>;

		// Token: 0x04000E65 RID: 3685
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E66 RID: 3686
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E67 RID: 3687
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E68 RID: 3688
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E69 RID: 3689
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E6A RID: 3690
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E6B RID: 3691
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E6C RID: 3692
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E6D RID: 3693
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E6E RID: 3694
		private DataMapTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000E6F RID: 3695
		private ImageMapTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000E70 RID: 3696
		private TextAlignEnum <<EMPTY_NAME>>;

		// Token: 0x04000E71 RID: 3697
		private TextAlignEnum <<EMPTY_NAME>>;

		// Token: 0x04000E72 RID: 3698
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E73 RID: 3699
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E74 RID: 3700
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E75 RID: 3701
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E76 RID: 3702
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E77 RID: 3703
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E78 RID: 3704
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E79 RID: 3705
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E7A RID: 3706
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E7B RID: 3707
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E7C RID: 3708
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E7D RID: 3709
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E7E RID: 3710
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E7F RID: 3711
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E80 RID: 3712
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E81 RID: 3713
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E82 RID: 3714
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E83 RID: 3715
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E84 RID: 3716
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E85 RID: 3717
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E86 RID: 3718
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E87 RID: 3719
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E88 RID: 3720
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E89 RID: 3721
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E8A RID: 3722
		private char <<EMPTY_NAME>>;

		// Token: 0x04000E8B RID: 3723
		private char <<EMPTY_NAME>>;

		// Token: 0x04000E8C RID: 3724
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E8D RID: 3725
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E8E RID: 3726
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E8F RID: 3727
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E90 RID: 3728
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E91 RID: 3729
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E92 RID: 3730
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E93 RID: 3731
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E94 RID: 3732
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E95 RID: 3733
		private ExtendColumnTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000E96 RID: 3734
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E97 RID: 3735
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E98 RID: 3736
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E99 RID: 3737
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E9A RID: 3738
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E9B RID: 3739
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04000E9C RID: 3740
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E9D RID: 3741
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E9E RID: 3742
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E9F RID: 3743
		private string <<EMPTY_NAME>>;

		// Token: 0x04000EA0 RID: 3744
		private string <<EMPTY_NAME>>;

		// Token: 0x04000EA1 RID: 3745
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000EA2 RID: 3746
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000EA3 RID: 3747
		private string <<EMPTY_NAME>>;

		// Token: 0x04000EA4 RID: 3748
		private string <<EMPTY_NAME>>;

		// Token: 0x04000EA5 RID: 3749
		private DockAreaEnum <<EMPTY_NAME>>;

		// Token: 0x04000EA6 RID: 3750
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000EA7 RID: 3751
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000EA8 RID: 3752
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000EA9 RID: 3753
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000EAA RID: 3754
		private string <<EMPTY_NAME>>;

		// Token: 0x04000EAB RID: 3755
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000EAC RID: 3756
		private IDictionary <<EMPTY_NAME>>;

		// Token: 0x04000EAD RID: 3757
		private IDictionary <<EMPTY_NAME>>;

		// Token: 0x04000EAE RID: 3758
		private string <<EMPTY_NAME>>;

		// Token: 0x04000EAF RID: 3759
		internal Control <<EMPTY_NAME>>;

		// Token: 0x04000EB0 RID: 3760
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000EB1 RID: 3761
		internal Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04000EB2 RID: 3762
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000EB3 RID: 3763
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000EB4 RID: 3764
		private int <<EMPTY_NAME>>;
	}
}
