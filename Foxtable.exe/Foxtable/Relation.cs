using System;
using System.Data;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	/// <summary>
	/// 表关联
	/// </summary>
	// Token: 0x02000311 RID: 785
	[o_00__("1941")]
	[ComVisible(true)]
	public class Relation
	{
		// Token: 0x06002A64 RID: 10852 RVA: 0x0012D73C File Offset: 0x0012B93C
		public Relation(DataRelation A_0)
		{
			this.Oo00_0Oo.O0_o. = (Oo0_0_OOO)A_0;
			this.Oo00_0Oo.O0_o. = new DataCol[A_0.ParentColumns.Length - 1 + 1];
			this.O_o_oO__.O. = new DataCol[A_0.ChildColumns.Length - 1 + 1];
			int num = this.Oo00_0Oo.O0_o..Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (Operators.CompareString(A_0.ParentColumns[i].ColumnName, "_Identify", true) == 0)
				{
					this.Oo00_0Oo.O0_o.[i] = new DataCol(A_0.ParentColumns[i]);
				}
				else
				{
					this.Oo00_0Oo.O0_o.[i] = this.ParentTable.DataCols[A_0.ParentColumns[i].ColumnName];
				}
				this.O_o_oO__.O.[i] = this.ChildTable.DataCols[A_0.ChildColumns[i].ColumnName];
			}
		}

		/// <summary>
		/// 父表
		/// </summary>
		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06002A65 RID: 10853 RVA: 0x0012D81E File Offset: 0x0012BA1E
		public DataTable ParentTable
		{
			get
			{
				return OO_00oOO.DataTables[this.Oo00_0Oo.O0_o..ParentTable.TableName];
			}
		}

		/// <summary>
		/// 子表
		/// </summary>
		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06002A66 RID: 10854 RVA: 0x0012D83A File Offset: 0x0012BA3A
		public DataTable ChildTable
		{
			get
			{
				return OO_00oOO.DataTables[this.Oo00_0Oo.O0_o..ChildTable.TableName];
			}
		}

		/// <summary>
		/// 一个数组，包括所有父表关联列，一般通过多列建立关联时才使用
		/// </summary>
		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06002A67 RID: 10855 RVA: 0x0012D856 File Offset: 0x0012BA56
		public DataCol[] ParentColumns
		{
			get
			{
				return this.Oo00_0Oo.O0_o.;
			}
		}

		/// <summary>
		/// 父表关联列
		/// </summary>
		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06002A68 RID: 10856 RVA: 0x0012D85E File Offset: 0x0012BA5E
		public DataCol ParentColumn
		{
			get
			{
				return this.Oo00_0Oo.O0_o.[0];
			}
		}

		/// <summary>
		/// 一个数组，包括所有子表关联列，一般通过多列建立关联时才使用
		/// </summary>
		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06002A69 RID: 10857 RVA: 0x0012D868 File Offset: 0x0012BA68
		public DataCol[] ChildColumns
		{
			get
			{
				return this.O_o_oO__.O.;
			}
		}

		/// <summary>
		/// 子表关联列
		/// </summary>
		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06002A6A RID: 10858 RVA: 0x0012D870 File Offset: 0x0012BA70
		public DataCol ChildColumn
		{
			get
			{
				return this.O_o_oO__.O.[0];
			}
		}

		/// <summary>
		/// 关联名
		/// </summary>
		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06002A6B RID: 10859 RVA: 0x0012D87A File Offset: 0x0012BA7A
		public string Name
		{
			get
			{
				return this.Oo00_0Oo.O0_o..RelationName;
			}
		}

		/// <summary>
		/// 是否同步删除关联行
		/// </summary>
		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06002A6C RID: 10860 RVA: 0x0012D887 File Offset: 0x0012BA87
		// (set) Token: 0x06002A6D RID: 10861 RVA: 0x0012D894 File Offset: 0x0012BA94
		public bool CascadeDelete
		{
			get
			{
				return this.Oo00_0Oo.O0_o..O.0O0O0_OOOo.();
			}
			set
			{
				this.Oo00_0Oo.O0_o..o_oO000___O.o0.(value);
			}
		}

		/// <summary>
		/// 是否同步更新关联列内容
		/// </summary>
		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06002A6E RID: 10862 RVA: 0x0012D8A2 File Offset: 0x0012BAA2
		// (set) Token: 0x06002A6F RID: 10863 RVA: 0x0012D8AF File Offset: 0x0012BAAF
		public bool CascadeUpdate
		{
			get
			{
				return this.Oo00_0Oo.O0_o..Oo_O0O0_._.();
			}
			set
			{
				this.Oo00_0Oo.O0_o..O0o___0O.O.(value);
			}
		}

		/// <summary>
		/// 返回关联表生成模式
		/// </summary>
		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06002A70 RID: 10864 RVA: 0x0012D8BD File Offset: 0x0012BABD
		// (set) Token: 0x06002A71 RID: 10865 RVA: 0x0012D8CA File Offset: 0x0012BACA
		public RelationPathEnum RelationPath
		{
			get
			{
				return this.Oo00_0Oo.O0_o..O0o___0O.O.();
			}
			set
			{
				this.Oo00_0Oo.O0_o..O0o___0O.O.(value);
			}
		}

		// Token: 0x0400118C RID: 4492
		private DataCol[] <<EMPTY_NAME>>;

		// Token: 0x0400118D RID: 4493
		private DataCol[] <<EMPTY_NAME>>;

		// Token: 0x0400118E RID: 4494
		private Oo0_0_OOO <<EMPTY_NAME>>;
	}
}
