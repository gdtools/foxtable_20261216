using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020000A3 RID: 163
	[ComVisible(true)]
	public class InlineTreeSetting
	{
		// Token: 0x06000624 RID: 1572 RVA: 0x000208BF File Offset: 0x0001EABF
		public InlineTreeSetting()
		{
			this.TreeType = OO_OOo_00.O.O_oO__00_OO.;
			this.IncludeSub = true;
			this.ExpandTo = 0;
			this.Unique = true;
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x000208E3 File Offset: 0x0001EAE3
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x000208EB File Offset: 0x0001EAEB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public OO_OOo_00 TreeType { get; set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x000208F4 File Offset: 0x0001EAF4
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x000208FC File Offset: 0x0001EAFC
		public string ParentCol { get; set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x00020905 File Offset: 0x0001EB05
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0002090D File Offset: 0x0001EB0D
		public string ChildCol { get; set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x00020916 File Offset: 0x0001EB16
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x0002091E File Offset: 0x0001EB1E
		public string ValueCol { get; set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x00020927 File Offset: 0x0001EB27
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x0002092F File Offset: 0x0001EB2F
		public string TextCol { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00020938 File Offset: 0x0001EB38
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x00020940 File Offset: 0x0001EB40
		public bool IncludeSub { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00020949 File Offset: 0x0001EB49
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x00020951 File Offset: 0x0001EB51
		public bool Subtotal { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0002095A File Offset: 0x0001EB5A
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x00020962 File Offset: 0x0001EB62
		public bool GridTree { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0002096B File Offset: 0x0001EB6B
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x00020973 File Offset: 0x0001EB73
		public string TreeCol { get; set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0002097C File Offset: 0x0001EB7C
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x00020984 File Offset: 0x0001EB84
		public int ExpandTo { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0002098D File Offset: 0x0001EB8D
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x00020995 File Offset: 0x0001EB95
		public object[] AggregateCols { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0002099E File Offset: 0x0001EB9E
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x000209A6 File Offset: 0x0001EBA6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ValueCols { get; set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x000209AF File Offset: 0x0001EBAF
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x000209B7 File Offset: 0x0001EBB7
		public bool Unique { get; set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x000209C0 File Offset: 0x0001EBC0
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x000209C8 File Offset: 0x0001EBC8
		public string SortCol { get; set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x000209D1 File Offset: 0x0001EBD1
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x000209D9 File Offset: 0x0001EBD9
		public bool SortDesc { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x000209E2 File Offset: 0x0001EBE2
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x000209EA File Offset: 0x0001EBEA
		public bool UseStyle { get; set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x000209F3 File Offset: 0x0001EBF3
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x000209FB File Offset: 0x0001EBFB
		public bool MergeTotal { get; set; }

		// Token: 0x04000191 RID: 401
		[CompilerGenerated]
		private OO_OOo_00 <<EMPTY_NAME>>;

		// Token: 0x04000192 RID: 402
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000193 RID: 403
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000194 RID: 404
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000195 RID: 405
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000196 RID: 406
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000197 RID: 407
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000198 RID: 408
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000199 RID: 409
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400019A RID: 410
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x0400019B RID: 411
		[CompilerGenerated]
		private object[] <<EMPTY_NAME>>;

		// Token: 0x0400019C RID: 412
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400019D RID: 413
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400019E RID: 414
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400019F RID: 415
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001A0 RID: 416
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001A1 RID: 417
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;
	}
}
