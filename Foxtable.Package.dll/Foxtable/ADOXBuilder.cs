using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using ADODB;
using ADOX;

namespace Foxtable
{
	// Token: 0x02000238 RID: 568
	[o_00__("2122")]
	public class ADOXBuilder
	{
		// Token: 0x06001A86 RID: 6790 RVA: 0x000AADE4 File Offset: 0x000A8FE4
		public ADOXBuilder(string A_0)
		{
			this.O_.o0. = new ConnectionClass();
			this.O_.o0. = "";
			this.O_.o0..ConnectionString = OO_00oOO.Connections[A_0].ConnectionString;
			this.O_.o0. = (this.O_.o0..Provider.IndexOf("SQLOLEDB", StringComparison.CurrentCultureIgnoreCase) >= 0 | this.O_.o0..Provider.IndexOf("SQLNCLI", StringComparison.CurrentCultureIgnoreCase) >= 0);
			this.o_o.00. = A_0;
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x000AAE70 File Offset: 0x000A9070
		public ADOXBuilder()
		{
			this.O_.o0. = new ConnectionClass();
			this.O_.o0. = "";
			this.O_.o0..ConnectionString = O00O0_oo_.O_._0o_Oo0.().ConnectionString;
			this.O_.o0. = "~TMPCLP";
			this.o_o.00. = true;
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x000AAEC0 File Offset: 0x000A90C0
		public void Open()
		{
			this.O_.o0. = new CatalogClass();
			this.O_.o0..Open("", "", "", -1);
			this.O_.o0..ActiveConnection = this.O_.o0.;
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x000AAEF9 File Offset: 0x000A90F9
		public void Close()
		{
			this.O_.o0..Close();
			this.O_.o0. = null;
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x000AAF10 File Offset: 0x000A9110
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

		// Token: 0x06001A8B RID: 6795 RVA: 0x000AAF68 File Offset: 0x000A9168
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

		// Token: 0x06001A8C RID: 6796 RVA: 0x000AB0B1 File Offset: 0x000A92B1
		public void DeleteTable(string Name)
		{
			this.O_.o0..Tables.Delete(this.O_.o0. + Name);
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001A8D RID: 6797 RVA: 0x000AB0CF File Offset: 0x000A92CF
		public ADOXTable Tables
		{
			get
			{
				return new ADOXTable(this.O_.o0..Tables[this.O_.o0. + Name], this.O_.o0., this.o_o.00., this.o_o.00.);
			}
		}

		// Token: 0x04000B26 RID: 2854
		private Catalog <<EMPTY_NAME>>;

		// Token: 0x04000B27 RID: 2855
		private Connection <<EMPTY_NAME>>;

		// Token: 0x04000B28 RID: 2856
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B29 RID: 2857
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B2A RID: 2858
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B2B RID: 2859
		private string <<EMPTY_NAME>>;
	}
}
