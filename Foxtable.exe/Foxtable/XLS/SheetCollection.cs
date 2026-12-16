using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004FE RID: 1278
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SheetCollection : IEnumerable<Sheet>
	{
		// Token: 0x06005396 RID: 21398 RVA: 0x00256852 File Offset: 0x00254A52
		public SheetCollection(XLSheetCollection A_0)
		{
			this.o.o0__O_0oO. = A_0;
		}

		// Token: 0x17001249 RID: 4681
		public Sheet this[int Index]
		{
			get
			{
				return new Sheet(this.o.o0__O_0oO.[Index]);
			}
		}

		// Token: 0x1700124A RID: 4682
		public Sheet this[string Name]
		{
			get
			{
				return new Sheet(this.o.o0__O_0oO.[Name]);
			}
		}

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x06005399 RID: 21401 RVA: 0x00256887 File Offset: 0x00254A87
		public int Count
		{
			get
			{
				return this.o.o0__O_0oO..Count;
			}
		}

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x0600539A RID: 21402 RVA: 0x00256894 File Offset: 0x00254A94
		// (set) Token: 0x0600539B RID: 21403 RVA: 0x002568A1 File Offset: 0x00254AA1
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

		// Token: 0x0600539C RID: 21404 RVA: 0x002568AF File Offset: 0x00254AAF
		public Sheet Add()
		{
			return new Sheet(this.o.o0__O_0oO..Add());
		}

		// Token: 0x0600539D RID: 21405 RVA: 0x002568C1 File Offset: 0x00254AC1
		public Sheet Add(string Name)
		{
			return new Sheet(this.o.o0__O_0oO..Add(Name));
		}

		// Token: 0x0600539E RID: 21406 RVA: 0x002568D4 File Offset: 0x00254AD4
		public void Add(Sheet Sheet)
		{
			this.o.o0__O_0oO..Add(Sheet.o.o0__O_0oO.);
		}

		// Token: 0x0600539F RID: 21407 RVA: 0x002568E8 File Offset: 0x00254AE8
		public Sheet Insert(int Index)
		{
			return new Sheet(this.o.o0__O_0oO..Insert(Index));
		}

		// Token: 0x060053A0 RID: 21408 RVA: 0x002568FC File Offset: 0x00254AFC
		public Sheet Insert(int Index, string Name)
		{
			XLSheet xlsheet = this.o.o0__O_0oO..Add(Name);
			this.o.o0__O_0oO..Remove(xlsheet);
			this.o.o0__O_0oO..Insert(Index, xlsheet);
			return new Sheet(xlsheet);
		}

		// Token: 0x060053A1 RID: 21409 RVA: 0x00256936 File Offset: 0x00254B36
		public void Insert(int Index, Sheet Sheet)
		{
			this.o.o0__O_0oO..Insert(Index, Sheet.o.o0__O_0oO.);
		}

		// Token: 0x060053A2 RID: 21410 RVA: 0x0025694B File Offset: 0x00254B4B
		public void Clear()
		{
			this.o.o0__O_0oO..Clear();
		}

		// Token: 0x060053A3 RID: 21411 RVA: 0x00256958 File Offset: 0x00254B58
		public void Remove(Sheet Sheet)
		{
			this.o.o0__O_0oO..Remove(Sheet.o.o0__O_0oO.);
		}

		// Token: 0x060053A4 RID: 21412 RVA: 0x0025696B File Offset: 0x00254B6B
		public void RemoveAt(int Index)
		{
			this.o.o0__O_0oO..RemoveAt(Index);
		}

		// Token: 0x060053A5 RID: 21413 RVA: 0x00256979 File Offset: 0x00254B79
		public void Remove(string Name)
		{
			this.o.o0__O_0oO..Remove(Name);
		}

		// Token: 0x060053A6 RID: 21414 RVA: 0x00256987 File Offset: 0x00254B87
		public IEnumerator<Sheet> GetEnumerator()
		{
			return new b(this.o.o0__O_0oO.);
		}

		// Token: 0x060053A7 RID: 21415 RVA: 0x00256994 File Offset: 0x00254B94
		public IEnumerator GetEnumerator1()
		{
			return new b(this.o.o0__O_0oO.);
		}

		// Token: 0x040022A9 RID: 8873
		private XLSheetCollection <<EMPTY_NAME>>;
	}
}
