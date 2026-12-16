using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using ADOX;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000239 RID: 569
	[o_00__("2122")]
	public class ADOXTable
	{
		// Token: 0x06001A8E RID: 6798 RVA: 0x000AB104 File Offset: 0x000A9304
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

		// Token: 0x06001A8F RID: 6799 RVA: 0x000AB184 File Offset: 0x000A9384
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

		// Token: 0x06001A90 RID: 6800 RVA: 0x000AB21C File Offset: 0x000A941C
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

		// Token: 0x06001A91 RID: 6801 RVA: 0x000AB2A0 File Offset: 0x000A94A0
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

		// Token: 0x06001A92 RID: 6802 RVA: 0x000AB32D File Offset: 0x000A952D
		public void DeleteColumn(string Name)
		{
			this.o.Ooo0_..Columns.Delete(Name);
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x000AB340 File Offset: 0x000A9540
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

		// Token: 0x04000B2C RID: 2860
		internal Table <<EMPTY_NAME>>;

		// Token: 0x04000B2D RID: 2861
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B2E RID: 2862
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B2F RID: 2863
		private string <<EMPTY_NAME>>;
	}
}
