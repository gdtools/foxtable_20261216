using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using ADODB;
using ADOX;

namespace Foxtable
{
	// Token: 0x02000245 RID: 581
	[o_00__("2122")]
	public class ADOXBuilder
	{
		/// <param name="ConnectionName">数据源名称</param>
		// Token: 0x06001BD5 RID: 7125 RVA: 0x000C320C File Offset: 0x000C140C
		public ADOXBuilder(string A_0)
		{
			this.O_.o0. = new ConnectionClass();
			this.O_.o0. = "";
			this.O_.o0..ConnectionString = OO_00oOO.Connections[A_0].ConnectionString;
			this.O_.o0. = (this.O_.o0..Provider.IndexOf("SQLOLEDB", StringComparison.CurrentCultureIgnoreCase) >= 0 | this.O_.o0..Provider.IndexOf("SQLNCLI", StringComparison.CurrentCultureIgnoreCase) >= 0);
			this.o_o.00. = A_0;
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x000C3298 File Offset: 0x000C1498
		public ADOXBuilder()
		{
			this.O_.o0. = new ConnectionClass();
			this.O_.o0. = "";
			this.O_.o0..ConnectionString = O00O0_oo_.O_._0o_Oo0.().ConnectionString;
			this.O_.o0. = "~TMPCLP";
			this.o_o.00. = true;
		}

		/// <summary>
		/// 打开
		/// </summary>
		// Token: 0x06001BD7 RID: 7127 RVA: 0x000C32E8 File Offset: 0x000C14E8
		public void Open()
		{
			this.O_.o0. = new CatalogClass();
			this.O_.o0..Open("", "", "", -1);
			this.O_.o0..ActiveConnection = this.O_.o0.;
		}

		/// <summary>
		/// 关闭
		/// </summary>
		// Token: 0x06001BD8 RID: 7128 RVA: 0x000C3321 File Offset: 0x000C1521
		public void Close()
		{
			this.O_.o0..Close();
			this.O_.o0. = null;
		}

		/// <summary>
		/// 创建数据表
		/// </summary>
		/// <param name="Name">表名</param>
		// Token: 0x06001BD9 RID: 7129 RVA: 0x000C3338 File Offset: 0x000C1538
		public ADOXTable NewTable(string Name)
		{
			ADOXTable result;
			if (!O__OO0__O.O0O0.o_.(Name))
			{
				result = null;
			}
			else
			{
				result = new ADOXTable(new TableClass
				{
					Name = this.O_.o0. + Name,
					ParentCatalog = this.O_.o0.
				}, this.O_.o0., this.o_o.00., this.o_o.00.);
			}
			return result;
		}

		/// <summary>
		/// 增加数据表
		/// </summary>
		/// <param name="ADOXTable">要增加的表</param>
		/// <param name="AddLockColumn">是否增加_Locked列</param>
		/// <param name="AddSortColumn">是否增加_SortKey列</param>
		// Token: 0x06001BDA RID: 7130 RVA: 0x000C3390 File Offset: 0x000C1590
		public void AddTable(ADOXTable ADOXTable, bool AddLockColumn = false, bool AddSortColumn = false)
		{
			Table o.Ooo0_. = ADOXTable.o.Ooo0_.;
			if (AddLockColumn | this.o_o.00.)
			{
				o.Ooo0_..Columns.Append("_Locked", ADOX.DataTypeEnum.adBoolean, 0);
				if (this.O_.o0.)
				{
					o.Ooo0_..Columns["_Locked"].Attributes = ColumnAttributesEnum.adColNullable;
				}
			}
			if (AddSortColumn | this.o_o.00.)
			{
				o.Ooo0_..Columns.Append("_SortKey", ADOX.DataTypeEnum.adNumeric, 0);
				Column column = o.Ooo0_..Columns["_SortKey"];
				column.Precision = 28;
				column.NumericScale = 14;
				column.Attributes = ColumnAttributesEnum.adColNullable;
			}
			o.Ooo0_..Columns.Append("_Identify", ADOX.DataTypeEnum.adInteger, 0);
			if (!this.o_o.00.)
			{
				o.Ooo0_..Columns["_Identify"].Properties["AutoIncrement"].Value = true;
			}
			Index index = new IndexClass();
			index.Name = o.Ooo0_..Name + "_PrimaryKey";
			index.Columns.Append("_Identify", ADOX.DataTypeEnum.adVarWChar, 0);
			index.PrimaryKey = true;
			index.Unique = true;
			o.Ooo0_..Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
			this.O_.o0..Tables.Append(ADOXTable.o.Ooo0_.);
		}

		/// <summary>
		/// 删除指定名称的表
		/// </summary>
		/// <param name="Name">表名</param>
		// Token: 0x06001BDB RID: 7131 RVA: 0x000C34D9 File Offset: 0x000C16D9
		public void DeleteTable(string Name)
		{
			this.O_.o0..Tables.Delete(this.O_.o0. + Name);
		}

		/// <summary>
		/// 获取指定名称的表
		/// </summary>
		/// <param name="Name">表名</param>
		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001BDC RID: 7132 RVA: 0x000C34F7 File Offset: 0x000C16F7
		public ADOXTable Tables
		{
			get
			{
				return new ADOXTable(this.O_.o0..Tables[this.O_.o0. + Name], this.O_.o0., this.o_o.00., this.o_o.00.);
			}
		}

		// Token: 0x04000BB3 RID: 2995
		private Catalog <<EMPTY_NAME>>;

		// Token: 0x04000BB4 RID: 2996
		private Connection <<EMPTY_NAME>>;

		// Token: 0x04000BB5 RID: 2997
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BB6 RID: 2998
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BB7 RID: 2999
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BB8 RID: 3000
		private string <<EMPTY_NAME>>;
	}
}
