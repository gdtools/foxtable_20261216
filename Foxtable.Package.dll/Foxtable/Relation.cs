using System;
using System.Data;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000302 RID: 770
	[ComVisible(true)]
	[o_00__("1941")]
	public class Relation
	{
		// Token: 0x06002845 RID: 10309 RVA: 0x0010E298 File Offset: 0x0010C498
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

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x0010E37A File Offset: 0x0010C57A
		public DataTable ParentTable
		{
			get
			{
				return OO_00oOO.DataTables[this.Oo00_0Oo.O0_o..ParentTable.TableName];
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06002847 RID: 10311 RVA: 0x0010E396 File Offset: 0x0010C596
		public DataTable ChildTable
		{
			get
			{
				return OO_00oOO.DataTables[this.Oo00_0Oo.O0_o..ChildTable.TableName];
			}
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06002848 RID: 10312 RVA: 0x0010E3B2 File Offset: 0x0010C5B2
		public DataCol[] ParentColumns
		{
			get
			{
				return this.Oo00_0Oo.O0_o.;
			}
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06002849 RID: 10313 RVA: 0x0010E3BA File Offset: 0x0010C5BA
		public DataCol ParentColumn
		{
			get
			{
				return this.Oo00_0Oo.O0_o.[0];
			}
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x0600284A RID: 10314 RVA: 0x0010E3C4 File Offset: 0x0010C5C4
		public DataCol[] ChildColumns
		{
			get
			{
				return this.O_o_oO__.O.;
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x0600284B RID: 10315 RVA: 0x0010E3CC File Offset: 0x0010C5CC
		public DataCol ChildColumn
		{
			get
			{
				return this.O_o_oO__.O.[0];
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x0010E3D6 File Offset: 0x0010C5D6
		public string Name
		{
			get
			{
				return this.Oo00_0Oo.O0_o..RelationName;
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x0600284D RID: 10317 RVA: 0x0010E3E3 File Offset: 0x0010C5E3
		// (set) Token: 0x0600284E RID: 10318 RVA: 0x0010E3F0 File Offset: 0x0010C5F0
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

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x0600284F RID: 10319 RVA: 0x0010E3FE File Offset: 0x0010C5FE
		// (set) Token: 0x06002850 RID: 10320 RVA: 0x0010E40B File Offset: 0x0010C60B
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

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06002851 RID: 10321 RVA: 0x0010E419 File Offset: 0x0010C619
		// (set) Token: 0x06002852 RID: 10322 RVA: 0x0010E426 File Offset: 0x0010C626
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

		// Token: 0x040010BC RID: 4284
		private DataCol[] <<EMPTY_NAME>>;

		// Token: 0x040010BD RID: 4285
		private DataCol[] <<EMPTY_NAME>>;

		// Token: 0x040010BE RID: 4286
		private Oo0_0_OOO <<EMPTY_NAME>>;
	}
}
