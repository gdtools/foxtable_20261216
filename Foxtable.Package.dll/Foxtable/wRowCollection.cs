using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000224 RID: 548
	public class wRowCollection : IEnumerable<wTableRow>
	{
		// Token: 0x06001984 RID: 6532 RVA: 0x000A59ED File Offset: 0x000A3BED
		public wRowCollection()
		{
			this.o.O00OO_. = new List<wTableRow>();
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x000A5A00 File Offset: 0x000A3C00
		[o_00__("A0063")]
		public wTableRow AddRow(params string[] values)
		{
			wTableRow wTableRow = new wTableRow();
			wTableRow.AddCells(values);
			this.o.O00OO_..Add(wTableRow);
			return wTableRow;
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x000A5A27 File Offset: 0x000A3C27
		[o_00__("A0063")]
		public wTableRow AddRow(List<string> values)
		{
			return this.AddRow(values.ToArray());
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x000A5A35 File Offset: 0x000A3C35
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<wTableRow> <<EMPTY_NAME>>()
		{
			return (IEnumerator<wTableRow>)this.o.O00OO_..GetEnumerator();
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x000A5A4C File Offset: 0x000A3C4C
		[EditorBrowsable(EditorBrowsableState.Never)]
		IEnumerator IEnumerable.<<EMPTY_NAME>>()
		{
			return (IEnumerator)this.o.O00OO_..GetEnumerator();
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x000A5A63 File Offset: 0x000A3C63
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Count
		{
			get
			{
				return this.o.O00OO_..Count;
			}
		}

		// Token: 0x170005AD RID: 1453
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

		// Token: 0x04000AC5 RID: 2757
		private List<wTableRow> <<EMPTY_NAME>>;
	}
}
