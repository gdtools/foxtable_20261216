using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using ADOX;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000246 RID: 582
	[o_00__("2122")]
	public class ADOXTable
	{
		// Token: 0x06001BDD RID: 7133 RVA: 0x000C352C File Offset: 0x000C172C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ADOXTable(Table A_0, bool A_1, bool A_2, string A_3)
		{
			this.o.Ooo0_. = A_0;
			this.o.Ooo0_. = A_1;
			this.oo0.o0o. = A_2;
			try
			{
				foreach (string left in O00O0_oo_.O.o0o_.().Keys)
				{
					if (Operators.CompareString(left, A_3, true) == 0)
					{
						this.o.Ooo0_. = left;
					}
				}
			}
			finally
			{
				Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		/// <summary>
		/// 重命名表
		/// </summary>
		/// <param name="newName">新的表名</param>
		// Token: 0x06001BDE RID: 7134 RVA: 0x000C35AC File Offset: 0x000C17AC
		public void Rename(string newName)
		{
			if (this.oo0.o0o.)
			{
				this.o.Ooo0_..Name = "~TMPCLP" + newName;
				return;
			}
			if (!this.o.Ooo0_.)
			{
				this.o.Ooo0_..Name = newName;
				return;
			}
			new SQLCommand
			{
				ConnectionName = this.o.Ooo0_.,
				CommandText = string.Concat(new string[]
				{
					"exec sp_rename '",
					this.o.Ooo0_..Name,
					"','",
					newName,
					"'"
				})
			}.ExecuteNonQuery();
		}

		/// <summary>
		/// 增加列
		/// </summary>
		/// <param name="Name">列名</param>
		/// <param name="DataType">列类型</param>
		/// <param name="Length">用于设置字符列的最大长度</param>
		// Token: 0x06001BDF RID: 7135 RVA: 0x000C3644 File Offset: 0x000C1844
		public void AddColumn(string Name, ADOXType DataType, int Length = 16)
		{
			if (O__OO0__O.O_0.Oooo.(Name))
			{
				DataTypeEnum type = this.ConertType(DataType);
				Column column = new ColumnClass();
				column.Name = Name;
				column.Type = type;
				if (DataType == ADOXType.String)
				{
					column.DefinedSize = Length;
				}
				if (DataType != ADOXType.Boolean || this.o.Ooo0_.)
				{
					column.Attributes = ColumnAttributesEnum.adColNullable;
				}
				if (column.Type == DataTypeEnum.adNumeric)
				{
					column.Precision = 28;
					column.NumericScale = 14;
				}
				this.o.Ooo0_..Columns.Append(column, DataTypeEnum.adVarWChar, 0);
			}
		}

		/// <summary>
		/// 重命名列
		/// </summary>
		/// <param name="OldName">原列名</param>
		/// <param name="NewName">新列名</param>
		// Token: 0x06001BE0 RID: 7136 RVA: 0x000C36C8 File Offset: 0x000C18C8
		public void RenameColumn(string OldName, string NewName)
		{
			if (!this.o.Ooo0_.)
			{
				this.o.Ooo0_..Columns[OldName].Name = NewName;
				return;
			}
			new SQLCommand
			{
				ConnectionName = this.o.Ooo0_.,
				CommandText = string.Concat(new string[]
				{
					"exec sp_rename '",
					this.o.Ooo0_..Name,
					".",
					OldName,
					"','",
					NewName,
					"','column'"
				})
			}.ExecuteNonQuery();
		}

		/// <summary>
		/// 删除列
		/// </summary>
		/// <param name="Name">列名</param>
		// Token: 0x06001BE1 RID: 7137 RVA: 0x000C3755 File Offset: 0x000C1955
		public void DeleteColumn(string Name)
		{
			this.o.Ooo0_..Columns.Delete(Name);
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x000C3768 File Offset: 0x000C1968
		private DataTypeEnum ConertType(ADOXType DataType)
		{
			DataTypeEnum result;
			switch (DataType)
			{
			case ADOXType.String:
				result = DataTypeEnum.adVarWChar;
				break;
			case ADOXType.DateTime:
				if (this.o.Ooo0_.)
				{
					result = DataTypeEnum.adDBTimeStamp;
				}
				else
				{
					result = DataTypeEnum.adDate;
				}
				break;
			case ADOXType.Boolean:
				result = DataTypeEnum.adBoolean;
				break;
			case ADOXType.Text:
				result = DataTypeEnum.adLongVarWChar;
				break;
			case ADOXType.Integer:
				result = DataTypeEnum.adInteger;
				break;
			case ADOXType.Long:
				result = DataTypeEnum.adBigInt;
				break;
			case ADOXType.Short:
				result = DataTypeEnum.adSmallInt;
				break;
			case ADOXType.Byte:
				result = DataTypeEnum.adUnsignedTinyInt;
				break;
			case ADOXType.Double:
				result = DataTypeEnum.adDouble;
				break;
			case ADOXType.Single:
				result = DataTypeEnum.adSingle;
				break;
			case ADOXType.Decimal:
				result = DataTypeEnum.adNumeric;
				break;
			}
			return result;
		}

		// Token: 0x04000BB9 RID: 3001
		internal Table <<EMPTY_NAME>>;

		// Token: 0x04000BBA RID: 3002
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BBB RID: 3003
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BBC RID: 3004
		private string <<EMPTY_NAME>>;
	}
}
