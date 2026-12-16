using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000231 RID: 561
	public class wRowCollection : IEnumerable<wTableRow>
	{
		// Token: 0x06001AD3 RID: 6867 RVA: 0x000BDE15 File Offset: 0x000BC015
		public wRowCollection()
		{
			this.o.O00OO_. = new List<wTableRow>();
		}

		/// <summary>
		/// 增加行
		/// </summary>
		/// <param name="values">新增行中各列的值</param>
		// Token: 0x06001AD4 RID: 6868 RVA: 0x000BDE28 File Offset: 0x000BC028
		[o_00__("A0063")]
		public wTableRow AddRow(params string[] values)
		{
			wTableRow wTableRow = new wTableRow();
			wTableRow.AddCells(values);
			this.o.O00OO_..Add(wTableRow);
			return wTableRow;
		}

		/// <summary>
		/// 增加行
		/// </summary>
		/// <param name="values">一个集合，用于设置新增行中每列的值</param>
		// Token: 0x06001AD5 RID: 6869 RVA: 0x000BDE4F File Offset: 0x000BC04F
		[o_00__("A0063")]
		public wTableRow AddRow(List<string> values)
		{
			return this.AddRow(values.ToArray());
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x000BDE5D File Offset: 0x000BC05D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<wTableRow> <<EMPTY_NAME>>()
		{
			return (IEnumerator<wTableRow>)this.o.O00OO_..GetEnumerator();
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x000BDE74 File Offset: 0x000BC074
		[EditorBrowsable(EditorBrowsableState.Never)]
		IEnumerator IEnumerable.<<EMPTY_NAME>>()
		{
			return (IEnumerator)this.o.O00OO_..GetEnumerator();
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06001AD8 RID: 6872 RVA: 0x000BDE8B File Offset: 0x000BC08B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Count
		{
			get
			{
				return this.o.O00OO_..Count;
			}
		}

		// Token: 0x170005AE RID: 1454
		[EditorBrowsable(EditorBrowsableState.Never)]
		public wTableRow this[int A_0]
		{
			get
			{
				return this.o.O00OO_.[A_0];
			}
			set
			{
				this.o.O00OO_.[A_0] = value;
			}
		}

		// Token: 0x04000B52 RID: 2898
		private List<wTableRow> <<EMPTY_NAME>>;
	}
}
