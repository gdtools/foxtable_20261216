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
	// Token: 0x02000297 RID: 663
	[ComVisible(true)]
	[o_00__("1356")]
	public class DataCol
	{
		// Token: 0x0600206E RID: 8302 RVA: 0x000D7C14 File Offset: 0x000D5E14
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

		// Token: 0x0600206F RID: 8303 RVA: 0x000D7E70 File Offset: 0x000D6070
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

		// Token: 0x06002070 RID: 8304 RVA: 0x000D8200 File Offset: 0x000D6400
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

		// Token: 0x06002071 RID: 8305 RVA: 0x000D8368 File Offset: 0x000D6568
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

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06002072 RID: 8306 RVA: 0x000D845F File Offset: 0x000D665F
		[o_00__("0409")]
		public string Name
		{
			get
			{
				return this.OO._O_O0_..ColumnName;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06002073 RID: 8307 RVA: 0x000D846C File Offset: 0x000D666C
		// (set) Token: 0x06002074 RID: 8308 RVA: 0x000D847C File Offset: 0x000D667C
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

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06002075 RID: 8309 RVA: 0x000D8530 File Offset: 0x000D6730
		// (set) Token: 0x06002076 RID: 8310 RVA: 0x000D8538 File Offset: 0x000D6738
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

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06002077 RID: 8311 RVA: 0x000D8541 File Offset: 0x000D6741
		// (set) Token: 0x06002078 RID: 8312 RVA: 0x000D854C File Offset: 0x000D674C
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

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06002079 RID: 8313 RVA: 0x000D860C File Offset: 0x000D680C
		// (set) Token: 0x0600207A RID: 8314 RVA: 0x000D8614 File Offset: 0x000D6814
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

		// Token: 0x0600207B RID: 8315 RVA: 0x000D8620 File Offset: 0x000D6820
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

		// Token: 0x0600207C RID: 8316 RVA: 0x000D86B8 File Offset: 0x000D68B8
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

		// Token: 0x0600207D RID: 8317 RVA: 0x000D874C File Offset: 0x000D694C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Recalc()
		{
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x000D874E File Offset: 0x000D694E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Recalc(DataRow dr)
		{
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x0600207F RID: 8319 RVA: 0x000D8750 File Offset: 0x000D6950
		public Type DataType
		{
			get
			{
				return this.OO._O_O0_..DataType;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002080 RID: 8320 RVA: 0x000D875D File Offset: 0x000D695D
		[o_00__("0412")]
		public int MaxLength
		{
			get
			{
				return this.OO._O_O0_..MaxLength;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06002081 RID: 8321 RVA: 0x000D876A File Offset: 0x000D696A
		[o_00__("0413")]
		public bool IsNumeric
		{
			get
			{
				return O__OO0__O.O_0.Oooo.(this.OO._O_O0_..DataType);
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06002082 RID: 8322 RVA: 0x000D877C File Offset: 0x000D697C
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

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06002083 RID: 8323 RVA: 0x000D87A4 File Offset: 0x000D69A4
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

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06002084 RID: 8324 RVA: 0x000D87CC File Offset: 0x000D69CC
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

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06002085 RID: 8325 RVA: 0x000D87F3 File Offset: 0x000D69F3
		// (set) Token: 0x06002086 RID: 8326 RVA: 0x000D87FB File Offset: 0x000D69FB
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

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06002087 RID: 8327 RVA: 0x000D8804 File Offset: 0x000D6A04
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

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06002088 RID: 8328 RVA: 0x000D88D3 File Offset: 0x000D6AD3
		// (set) Token: 0x06002089 RID: 8329 RVA: 0x000D88DB File Offset: 0x000D6ADB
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

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x0600208A RID: 8330 RVA: 0x000D88E4 File Offset: 0x000D6AE4
		// (set) Token: 0x0600208B RID: 8331 RVA: 0x000D88EC File Offset: 0x000D6AEC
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

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x0600208C RID: 8332 RVA: 0x000D88F5 File Offset: 0x000D6AF5
		public DataTable DataTable
		{
			get
			{
				return OO_00oOO.DataTables[this.OO._O_O0_..Table.TableName];
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x0600208D RID: 8333 RVA: 0x000D8911 File Offset: 0x000D6B11
		internal DataColumnProperty Setting
		{
			get
			{
				return this.O_O0O__.O_o0o.;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x0600208E RID: 8334 RVA: 0x000D891C File Offset: 0x000D6B1C
		// (set) Token: 0x0600208F RID: 8335 RVA: 0x000D8992 File Offset: 0x000D6B92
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

		// Token: 0x06002090 RID: 8336 RVA: 0x000D89BC File Offset: 0x000D6BBC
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

		// Token: 0x06002091 RID: 8337 RVA: 0x000D8A6C File Offset: 0x000D6C6C
		internal void <<EMPTY_NAME>>()
		{
			OO_00oOO.DataTables[this.OO._O_O0_..Table.TableName].DataCols.Delete(this.OO._O_O0_..ColumnName);
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06002092 RID: 8338 RVA: 0x000D8A9D File Offset: 0x000D6C9D
		internal DataColumn BaseColumn
		{
			get
			{
				return this.OO._O_O0_.;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06002093 RID: 8339 RVA: 0x000D8AA5 File Offset: 0x000D6CA5
		// (set) Token: 0x06002094 RID: 8340 RVA: 0x000D8AAD File Offset: 0x000D6CAD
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

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06002095 RID: 8341 RVA: 0x000D8AB6 File Offset: 0x000D6CB6
		// (set) Token: 0x06002096 RID: 8342 RVA: 0x000D8ABE File Offset: 0x000D6CBE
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

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06002097 RID: 8343 RVA: 0x000D8AC7 File Offset: 0x000D6CC7
		// (set) Token: 0x06002098 RID: 8344 RVA: 0x000D8ACF File Offset: 0x000D6CCF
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

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x000D8AD8 File Offset: 0x000D6CD8
		// (set) Token: 0x0600209A RID: 8346 RVA: 0x000D8AE0 File Offset: 0x000D6CE0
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

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x000D8AE9 File Offset: 0x000D6CE9
		// (set) Token: 0x0600209C RID: 8348 RVA: 0x000D8AF1 File Offset: 0x000D6CF1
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

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x000D8AFA File Offset: 0x000D6CFA
		// (set) Token: 0x0600209E RID: 8350 RVA: 0x000D8B02 File Offset: 0x000D6D02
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

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x0600209F RID: 8351 RVA: 0x000D8B0B File Offset: 0x000D6D0B
		// (set) Token: 0x060020A0 RID: 8352 RVA: 0x000D8B13 File Offset: 0x000D6D13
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

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060020A1 RID: 8353 RVA: 0x000D8B1C File Offset: 0x000D6D1C
		// (set) Token: 0x060020A2 RID: 8354 RVA: 0x000D8B24 File Offset: 0x000D6D24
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

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060020A3 RID: 8355 RVA: 0x000D8B2D File Offset: 0x000D6D2D
		// (set) Token: 0x060020A4 RID: 8356 RVA: 0x000D8B35 File Offset: 0x000D6D35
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

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060020A5 RID: 8357 RVA: 0x000D8B3E File Offset: 0x000D6D3E
		// (set) Token: 0x060020A6 RID: 8358 RVA: 0x000D8B46 File Offset: 0x000D6D46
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

		// Token: 0x060020A7 RID: 8359 RVA: 0x000D8B4F File Offset: 0x000D6D4F
		[o_00__("1468")]
		public void RaiseDataColChanged()
		{
			this.DataTable.o_o_0__.oO0O_.(this);
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x000D8B5D File Offset: 0x000D6D5D
		[o_00__("1468")]
		public void RaiseDataColChanged(DataRow dataRow)
		{
			this.DataTable.o_o_0__.oO0O_.(this, dataRow);
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x000D8B6C File Offset: 0x000D6D6C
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

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060020AA RID: 8362 RVA: 0x000D8BCC File Offset: 0x000D6DCC
		// (set) Token: 0x060020AB RID: 8363 RVA: 0x000D8BD4 File Offset: 0x000D6DD4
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

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x000D8BDD File Offset: 0x000D6DDD
		// (set) Token: 0x060020AD RID: 8365 RVA: 0x000D8BE5 File Offset: 0x000D6DE5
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

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x060020AE RID: 8366 RVA: 0x000D8BEE File Offset: 0x000D6DEE
		// (set) Token: 0x060020AF RID: 8367 RVA: 0x000D8BF6 File Offset: 0x000D6DF6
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

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x000D8BFF File Offset: 0x000D6DFF
		// (set) Token: 0x060020B1 RID: 8369 RVA: 0x000D8C07 File Offset: 0x000D6E07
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

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x000D8C10 File Offset: 0x000D6E10
		// (set) Token: 0x060020B3 RID: 8371 RVA: 0x000D8C18 File Offset: 0x000D6E18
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

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x000D8C21 File Offset: 0x000D6E21
		// (set) Token: 0x060020B5 RID: 8373 RVA: 0x000D8C29 File Offset: 0x000D6E29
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

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x000D8C32 File Offset: 0x000D6E32
		// (set) Token: 0x060020B7 RID: 8375 RVA: 0x000D8C3A File Offset: 0x000D6E3A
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

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060020B8 RID: 8376 RVA: 0x000D8C43 File Offset: 0x000D6E43
		// (set) Token: 0x060020B9 RID: 8377 RVA: 0x000D8C4B File Offset: 0x000D6E4B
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

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060020BA RID: 8378 RVA: 0x000D8C54 File Offset: 0x000D6E54
		// (set) Token: 0x060020BB RID: 8379 RVA: 0x000D8C5C File Offset: 0x000D6E5C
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

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060020BC RID: 8380 RVA: 0x000D8C65 File Offset: 0x000D6E65
		// (set) Token: 0x060020BD RID: 8381 RVA: 0x000D8C6D File Offset: 0x000D6E6D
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

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x000D8C76 File Offset: 0x000D6E76
		// (set) Token: 0x060020BF RID: 8383 RVA: 0x000D8C7E File Offset: 0x000D6E7E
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

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x000D8C87 File Offset: 0x000D6E87
		// (set) Token: 0x060020C1 RID: 8385 RVA: 0x000D8C8F File Offset: 0x000D6E8F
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

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060020C2 RID: 8386 RVA: 0x000D8CA1 File Offset: 0x000D6EA1
		// (set) Token: 0x060020C3 RID: 8387 RVA: 0x000D8CA9 File Offset: 0x000D6EA9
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

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x000D8CB2 File Offset: 0x000D6EB2
		// (set) Token: 0x060020C5 RID: 8389 RVA: 0x000D8CBA File Offset: 0x000D6EBA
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

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x000D8CC3 File Offset: 0x000D6EC3
		// (set) Token: 0x060020C7 RID: 8391 RVA: 0x000D8CCB File Offset: 0x000D6ECB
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

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x000D8CD4 File Offset: 0x000D6ED4
		// (set) Token: 0x060020C9 RID: 8393 RVA: 0x000D8CDC File Offset: 0x000D6EDC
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

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x000D8CE5 File Offset: 0x000D6EE5
		// (set) Token: 0x060020CB RID: 8395 RVA: 0x000D8CED File Offset: 0x000D6EED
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

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x000D8CF6 File Offset: 0x000D6EF6
		// (set) Token: 0x060020CD RID: 8397 RVA: 0x000D8CFE File Offset: 0x000D6EFE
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

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x000D8D07 File Offset: 0x000D6F07
		// (set) Token: 0x060020CF RID: 8399 RVA: 0x000D8D0F File Offset: 0x000D6F0F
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

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x000D8D18 File Offset: 0x000D6F18
		// (set) Token: 0x060020D1 RID: 8401 RVA: 0x000D8D20 File Offset: 0x000D6F20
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

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x000D8D40 File Offset: 0x000D6F40
		// (set) Token: 0x060020D3 RID: 8403 RVA: 0x000D8D48 File Offset: 0x000D6F48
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

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x000D8D68 File Offset: 0x000D6F68
		// (set) Token: 0x060020D5 RID: 8405 RVA: 0x000D8D70 File Offset: 0x000D6F70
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

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x000D8D79 File Offset: 0x000D6F79
		// (set) Token: 0x060020D7 RID: 8407 RVA: 0x000D8D81 File Offset: 0x000D6F81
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

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x060020D8 RID: 8408 RVA: 0x000D8D8A File Offset: 0x000D6F8A
		// (set) Token: 0x060020D9 RID: 8409 RVA: 0x000D8D92 File Offset: 0x000D6F92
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

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x060020DA RID: 8410 RVA: 0x000D8D9B File Offset: 0x000D6F9B
		// (set) Token: 0x060020DB RID: 8411 RVA: 0x000D8DA3 File Offset: 0x000D6FA3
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

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x000D8DAC File Offset: 0x000D6FAC
		// (set) Token: 0x060020DD RID: 8413 RVA: 0x000D8DB4 File Offset: 0x000D6FB4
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

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x060020DE RID: 8414 RVA: 0x000D8E98 File Offset: 0x000D7098
		// (set) Token: 0x060020DF RID: 8415 RVA: 0x000D8EA0 File Offset: 0x000D70A0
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

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x000D8F3C File Offset: 0x000D713C
		// (set) Token: 0x060020E1 RID: 8417 RVA: 0x000D8F44 File Offset: 0x000D7144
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

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x060020E2 RID: 8418 RVA: 0x000D8FBA File Offset: 0x000D71BA
		// (set) Token: 0x060020E3 RID: 8419 RVA: 0x000D8FC2 File Offset: 0x000D71C2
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

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x060020E4 RID: 8420 RVA: 0x000D8FCB File Offset: 0x000D71CB
		// (set) Token: 0x060020E5 RID: 8421 RVA: 0x000D8FD3 File Offset: 0x000D71D3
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

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x060020E6 RID: 8422 RVA: 0x000D8FDC File Offset: 0x000D71DC
		// (set) Token: 0x060020E7 RID: 8423 RVA: 0x000D8FE4 File Offset: 0x000D71E4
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

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x060020E8 RID: 8424 RVA: 0x000D8FED File Offset: 0x000D71ED
		// (set) Token: 0x060020E9 RID: 8425 RVA: 0x000D8FF5 File Offset: 0x000D71F5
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

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x060020EA RID: 8426 RVA: 0x000D8FFE File Offset: 0x000D71FE
		// (set) Token: 0x060020EB RID: 8427 RVA: 0x000D9006 File Offset: 0x000D7206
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

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x060020EC RID: 8428 RVA: 0x000D900F File Offset: 0x000D720F
		// (set) Token: 0x060020ED RID: 8429 RVA: 0x000D9017 File Offset: 0x000D7217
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

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x060020EE RID: 8430 RVA: 0x000D9020 File Offset: 0x000D7220
		// (set) Token: 0x060020EF RID: 8431 RVA: 0x000D9028 File Offset: 0x000D7228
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

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x060020F0 RID: 8432 RVA: 0x000D9031 File Offset: 0x000D7231
		// (set) Token: 0x060020F1 RID: 8433 RVA: 0x000D9039 File Offset: 0x000D7239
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

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x060020F2 RID: 8434 RVA: 0x000D9042 File Offset: 0x000D7242
		// (set) Token: 0x060020F3 RID: 8435 RVA: 0x000D904A File Offset: 0x000D724A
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

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x060020F4 RID: 8436 RVA: 0x000D9053 File Offset: 0x000D7253
		// (set) Token: 0x060020F5 RID: 8437 RVA: 0x000D905B File Offset: 0x000D725B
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

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x060020F6 RID: 8438 RVA: 0x000D9064 File Offset: 0x000D7264
		// (set) Token: 0x060020F7 RID: 8439 RVA: 0x000D906C File Offset: 0x000D726C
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

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x060020F8 RID: 8440 RVA: 0x000D9075 File Offset: 0x000D7275
		// (set) Token: 0x060020F9 RID: 8441 RVA: 0x000D907D File Offset: 0x000D727D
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

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x060020FA RID: 8442 RVA: 0x000D9086 File Offset: 0x000D7286
		// (set) Token: 0x060020FB RID: 8443 RVA: 0x000D908E File Offset: 0x000D728E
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

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x060020FC RID: 8444 RVA: 0x000D9097 File Offset: 0x000D7297
		// (set) Token: 0x060020FD RID: 8445 RVA: 0x000D909F File Offset: 0x000D729F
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

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x060020FE RID: 8446 RVA: 0x000D90BA File Offset: 0x000D72BA
		internal IDictionary DataDictionary
		{
			get
			{
				return this.OO._O_O0_.;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x060020FF RID: 8447 RVA: 0x000D90C2 File Offset: 0x000D72C2
		internal IDictionary imageDictionary
		{
			get
			{
				return this.Ooo0.0.;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06002100 RID: 8448 RVA: 0x000D90CA File Offset: 0x000D72CA
		internal string imageValues
		{
			get
			{
				return this.Oo0_Oo__o0OO.o.;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06002101 RID: 8449 RVA: 0x000D90D2 File Offset: 0x000D72D2
		// (set) Token: 0x06002102 RID: 8450 RVA: 0x000D90DA File Offset: 0x000D72DA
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

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002103 RID: 8451 RVA: 0x000D90E3 File Offset: 0x000D72E3
		// (set) Token: 0x06002104 RID: 8452 RVA: 0x000D90EB File Offset: 0x000D72EB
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

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002105 RID: 8453 RVA: 0x000D90F4 File Offset: 0x000D72F4
		// (set) Token: 0x06002106 RID: 8454 RVA: 0x000D90FC File Offset: 0x000D72FC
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

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002107 RID: 8455 RVA: 0x000D9105 File Offset: 0x000D7305
		// (set) Token: 0x06002108 RID: 8456 RVA: 0x000D910D File Offset: 0x000D730D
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

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002109 RID: 8457 RVA: 0x000D9116 File Offset: 0x000D7316
		// (set) Token: 0x0600210A RID: 8458 RVA: 0x000D911E File Offset: 0x000D731E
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

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x0600210B RID: 8459 RVA: 0x000D9127 File Offset: 0x000D7327
		// (set) Token: 0x0600210C RID: 8460 RVA: 0x000D912F File Offset: 0x000D732F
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

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x0600210D RID: 8461 RVA: 0x000D9138 File Offset: 0x000D7338
		// (set) Token: 0x0600210E RID: 8462 RVA: 0x000D9140 File Offset: 0x000D7340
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

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x0600210F RID: 8463 RVA: 0x000D9149 File Offset: 0x000D7349
		// (set) Token: 0x06002110 RID: 8464 RVA: 0x000D9151 File Offset: 0x000D7351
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

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06002111 RID: 8465 RVA: 0x000D915A File Offset: 0x000D735A
		// (set) Token: 0x06002112 RID: 8466 RVA: 0x000D9162 File Offset: 0x000D7362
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

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06002113 RID: 8467 RVA: 0x000D916B File Offset: 0x000D736B
		// (set) Token: 0x06002114 RID: 8468 RVA: 0x000D9173 File Offset: 0x000D7373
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

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06002115 RID: 8469 RVA: 0x000D917C File Offset: 0x000D737C
		// (set) Token: 0x06002116 RID: 8470 RVA: 0x000D9184 File Offset: 0x000D7384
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

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06002117 RID: 8471 RVA: 0x000D918D File Offset: 0x000D738D
		// (set) Token: 0x06002118 RID: 8472 RVA: 0x000D9195 File Offset: 0x000D7395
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

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06002119 RID: 8473 RVA: 0x000D919E File Offset: 0x000D739E
		// (set) Token: 0x0600211A RID: 8474 RVA: 0x000D91A6 File Offset: 0x000D73A6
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

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x0600211B RID: 8475 RVA: 0x000D91AF File Offset: 0x000D73AF
		// (set) Token: 0x0600211C RID: 8476 RVA: 0x000D91B7 File Offset: 0x000D73B7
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

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x0600211D RID: 8477 RVA: 0x000D91C0 File Offset: 0x000D73C0
		// (set) Token: 0x0600211E RID: 8478 RVA: 0x000D91C8 File Offset: 0x000D73C8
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

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x0600211F RID: 8479 RVA: 0x000D91D1 File Offset: 0x000D73D1
		// (set) Token: 0x06002120 RID: 8480 RVA: 0x000D91D9 File Offset: 0x000D73D9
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

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06002121 RID: 8481 RVA: 0x000D91E2 File Offset: 0x000D73E2
		// (set) Token: 0x06002122 RID: 8482 RVA: 0x000D91EA File Offset: 0x000D73EA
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

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06002123 RID: 8483 RVA: 0x000D91F3 File Offset: 0x000D73F3
		// (set) Token: 0x06002124 RID: 8484 RVA: 0x000D91FB File Offset: 0x000D73FB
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

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06002125 RID: 8485 RVA: 0x000D9204 File Offset: 0x000D7404
		// (set) Token: 0x06002126 RID: 8486 RVA: 0x000D920C File Offset: 0x000D740C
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

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06002127 RID: 8487 RVA: 0x000D9215 File Offset: 0x000D7415
		// (set) Token: 0x06002128 RID: 8488 RVA: 0x000D921D File Offset: 0x000D741D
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

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06002129 RID: 8489 RVA: 0x000D9226 File Offset: 0x000D7426
		// (set) Token: 0x0600212A RID: 8490 RVA: 0x000D922E File Offset: 0x000D742E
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

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x0600212B RID: 8491 RVA: 0x000D9237 File Offset: 0x000D7437
		// (set) Token: 0x0600212C RID: 8492 RVA: 0x000D923F File Offset: 0x000D743F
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

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x0600212D RID: 8493 RVA: 0x000D9248 File Offset: 0x000D7448
		// (set) Token: 0x0600212E RID: 8494 RVA: 0x000D9250 File Offset: 0x000D7450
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

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x0600212F RID: 8495 RVA: 0x000D9259 File Offset: 0x000D7459
		// (set) Token: 0x06002130 RID: 8496 RVA: 0x000D9261 File Offset: 0x000D7461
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

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06002131 RID: 8497 RVA: 0x000D926A File Offset: 0x000D746A
		// (set) Token: 0x06002132 RID: 8498 RVA: 0x000D9272 File Offset: 0x000D7472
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

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06002133 RID: 8499 RVA: 0x000D927B File Offset: 0x000D747B
		// (set) Token: 0x06002134 RID: 8500 RVA: 0x000D9283 File Offset: 0x000D7483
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

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06002135 RID: 8501 RVA: 0x000D928C File Offset: 0x000D748C
		// (set) Token: 0x06002136 RID: 8502 RVA: 0x000D9294 File Offset: 0x000D7494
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

		// Token: 0x06002137 RID: 8503 RVA: 0x000D92A0 File Offset: 0x000D74A0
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

		// Token: 0x04000D6F RID: 3439
		private DataColumn <<EMPTY_NAME>>;

		// Token: 0x04000D70 RID: 3440
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D71 RID: 3441
		private DataColumnProperty <<EMPTY_NAME>>;

		// Token: 0x04000D72 RID: 3442
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D73 RID: 3443
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D74 RID: 3444
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000D75 RID: 3445
		private int <<EMPTY_NAME>>;

		// Token: 0x04000D76 RID: 3446
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D77 RID: 3447
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D78 RID: 3448
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D79 RID: 3449
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D7A RID: 3450
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000D7B RID: 3451
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000D7C RID: 3452
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000D7D RID: 3453
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D7E RID: 3454
		private DateTimeFormatEnum <<EMPTY_NAME>>;

		// Token: 0x04000D7F RID: 3455
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D80 RID: 3456
		private int <<EMPTY_NAME>>;

		// Token: 0x04000D81 RID: 3457
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D82 RID: 3458
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D83 RID: 3459
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D84 RID: 3460
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D85 RID: 3461
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D86 RID: 3462
		private int <<EMPTY_NAME>>;

		// Token: 0x04000D87 RID: 3463
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D88 RID: 3464
		private DataMapTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000D89 RID: 3465
		private ImageMapTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000D8A RID: 3466
		private TextAlignEnum <<EMPTY_NAME>>;

		// Token: 0x04000D8B RID: 3467
		private TextAlignEnum <<EMPTY_NAME>>;

		// Token: 0x04000D8C RID: 3468
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D8D RID: 3469
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D8E RID: 3470
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D8F RID: 3471
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D90 RID: 3472
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D91 RID: 3473
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D92 RID: 3474
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D93 RID: 3475
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D94 RID: 3476
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D95 RID: 3477
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D96 RID: 3478
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D97 RID: 3479
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D98 RID: 3480
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D99 RID: 3481
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D9A RID: 3482
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D9B RID: 3483
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D9C RID: 3484
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D9D RID: 3485
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D9E RID: 3486
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D9F RID: 3487
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DA0 RID: 3488
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DA1 RID: 3489
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DA2 RID: 3490
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DA3 RID: 3491
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DA4 RID: 3492
		private char <<EMPTY_NAME>>;

		// Token: 0x04000DA5 RID: 3493
		private char <<EMPTY_NAME>>;

		// Token: 0x04000DA6 RID: 3494
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DA7 RID: 3495
		private int <<EMPTY_NAME>>;

		// Token: 0x04000DA8 RID: 3496
		private int <<EMPTY_NAME>>;

		// Token: 0x04000DA9 RID: 3497
		private int <<EMPTY_NAME>>;

		// Token: 0x04000DAA RID: 3498
		private int <<EMPTY_NAME>>;

		// Token: 0x04000DAB RID: 3499
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DAC RID: 3500
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DAD RID: 3501
		private int <<EMPTY_NAME>>;

		// Token: 0x04000DAE RID: 3502
		private int <<EMPTY_NAME>>;

		// Token: 0x04000DAF RID: 3503
		private ExtendColumnTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000DB0 RID: 3504
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DB1 RID: 3505
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DB2 RID: 3506
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DB3 RID: 3507
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DB4 RID: 3508
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DB5 RID: 3509
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04000DB6 RID: 3510
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DB7 RID: 3511
		private int <<EMPTY_NAME>>;

		// Token: 0x04000DB8 RID: 3512
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DB9 RID: 3513
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DBA RID: 3514
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DBB RID: 3515
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DBC RID: 3516
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DBD RID: 3517
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DBE RID: 3518
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DBF RID: 3519
		private DockAreaEnum <<EMPTY_NAME>>;

		// Token: 0x04000DC0 RID: 3520
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DC1 RID: 3521
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DC2 RID: 3522
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DC3 RID: 3523
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DC4 RID: 3524
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DC5 RID: 3525
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DC6 RID: 3526
		private IDictionary <<EMPTY_NAME>>;

		// Token: 0x04000DC7 RID: 3527
		private IDictionary <<EMPTY_NAME>>;

		// Token: 0x04000DC8 RID: 3528
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DC9 RID: 3529
		internal Control <<EMPTY_NAME>>;

		// Token: 0x04000DCA RID: 3530
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000DCB RID: 3531
		internal Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04000DCC RID: 3532
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DCD RID: 3533
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DCE RID: 3534
		private int <<EMPTY_NAME>>;
	}
}
