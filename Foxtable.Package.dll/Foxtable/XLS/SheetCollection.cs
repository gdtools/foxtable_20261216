using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004EB RID: 1259
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SheetCollection : IEnumerable<Sheet>
	{
		// Token: 0x060050AC RID: 20652 RVA: 0x0021999A File Offset: 0x00217B9A
		public SheetCollection(XLSheetCollection A_0)
		{
			this.o.o0__O_0oO. = A_0;
		}

		// Token: 0x17001244 RID: 4676
		public Sheet this[int Index]
		{
			get
			{
				return new Sheet(this.o.o0__O_0oO.[Index]);
			}
		}

		// Token: 0x17001245 RID: 4677
		public Sheet this[string Name]
		{
			get
			{
				return new Sheet(this.o.o0__O_0oO.[Name]);
			}
		}

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x060050AF RID: 20655 RVA: 0x002199CF File Offset: 0x00217BCF
		public int Count
		{
			get
			{
				return this.o.o0__O_0oO..Count;
			}
		}

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x060050B0 RID: 20656 RVA: 0x002199DC File Offset: 0x00217BDC
		// (set) Token: 0x060050B1 RID: 20657 RVA: 0x002199E9 File Offset: 0x00217BE9
		public int SelectedIndex
		{
			get
			{
				return this.o.o0__O_0oO..SelectedIndex;
			}
			set
			{
				this.o.o0__O_0oO..SelectedIndex = value;
			}
		}

		// Token: 0x060050B2 RID: 20658 RVA: 0x002199F7 File Offset: 0x00217BF7
		public Sheet Add()
		{
			return new Sheet(this.o.o0__O_0oO..Add());
		}

		// Token: 0x060050B3 RID: 20659 RVA: 0x00219A09 File Offset: 0x00217C09
		public Sheet Add(string Name)
		{
			return new Sheet(this.o.o0__O_0oO..Add(Name));
		}

		// Token: 0x060050B4 RID: 20660 RVA: 0x00219A1C File Offset: 0x00217C1C
		public void Add(Sheet Sheet)
		{
			this.o.o0__O_0oO..Add(Sheet.o.o0__O_0oO.);
		}

		// Token: 0x060050B5 RID: 20661 RVA: 0x00219A30 File Offset: 0x00217C30
		public Sheet Insert(int Index)
		{
			return new Sheet(this.o.o0__O_0oO..Insert(Index));
		}

		// Token: 0x060050B6 RID: 20662 RVA: 0x00219A44 File Offset: 0x00217C44
		public Sheet Insert(int Index, string Name)
		{
			XLSheet xlsheet = this.o.o0__O_0oO..Add(Name);
			this.o.o0__O_0oO..Remove(xlsheet);
			this.o.o0__O_0oO..Insert(Index, xlsheet);
			return new Sheet(xlsheet);
		}

		// Token: 0x060050B7 RID: 20663 RVA: 0x00219A7E File Offset: 0x00217C7E
		public void Insert(int Index, Sheet Sheet)
		{
			this.o.o0__O_0oO..Insert(Index, Sheet.o.o0__O_0oO.);
		}

		// Token: 0x060050B8 RID: 20664 RVA: 0x00219A93 File Offset: 0x00217C93
		public void Clear()
		{
			this.o.o0__O_0oO..Clear();
		}

		// Token: 0x060050B9 RID: 20665 RVA: 0x00219AA0 File Offset: 0x00217CA0
		public void Remove(Sheet Sheet)
		{
			this.o.o0__O_0oO..Remove(Sheet.o.o0__O_0oO.);
		}

		// Token: 0x060050BA RID: 20666 RVA: 0x00219AB3 File Offset: 0x00217CB3
		public void RemoveAt(int Index)
		{
			this.o.o0__O_0oO..RemoveAt(Index);
		}

		// Token: 0x060050BB RID: 20667 RVA: 0x00219AC1 File Offset: 0x00217CC1
		public void Remove(string Name)
		{
			this.o.o0__O_0oO..Remove(Name);
		}

		// Token: 0x060050BC RID: 20668 RVA: 0x00219ACF File Offset: 0x00217CCF
		public IEnumerator<Sheet> GetEnumerator()
		{
			return new b(this.o.o0__O_0oO.);
		}

		// Token: 0x060050BD RID: 20669 RVA: 0x00219ADC File Offset: 0x00217CDC
		public IEnumerator GetEnumerator1()
		{
			return new b(this.o.o0__O_0oO.);
		}

		// Token: 0x040021B7 RID: 8631
		private XLSheetCollection <<EMPTY_NAME>>;
	}
}
