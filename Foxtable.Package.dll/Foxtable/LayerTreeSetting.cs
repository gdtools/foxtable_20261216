using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000A7 RID: 167
	[ComVisible(true)]
	public class LayerTreeSetting
	{
		// Token: 0x060006AA RID: 1706 RVA: 0x00026AF2 File Offset: 0x00024CF2
		public LayerTreeSetting()
		{
			this.IncludeSub = true;
			this.ExpandTo = 0;
			this.Unique = true;
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x00026B0F File Offset: 0x00024D0F
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x00026B17 File Offset: 0x00024D17
		public string PathCol { get; set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x00026B20 File Offset: 0x00024D20
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x00026B28 File Offset: 0x00024D28
		public string TextCol { get; set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x00026B31 File Offset: 0x00024D31
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00026B39 File Offset: 0x00024D39
		public string TreeCol { get; set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00026B42 File Offset: 0x00024D42
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x00026B4A File Offset: 0x00024D4A
		public string ValueCol { get; set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00026B53 File Offset: 0x00024D53
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x00026B5B File Offset: 0x00024D5B
		public bool IncludeSub { get; set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x00026B64 File Offset: 0x00024D64
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x00026B6C File Offset: 0x00024D6C
		public bool Subtotal { get; set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00026B75 File Offset: 0x00024D75
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x00026B82 File Offset: 0x00024D82
		public string Separator
		{
			get
			{
				return Conversions.ToString(this.Separator2);
			}
			set
			{
				if (value.Length > 0)
				{
					this.Separator2 = value[0];
				}
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x00026B9A File Offset: 0x00024D9A
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x00026BA2 File Offset: 0x00024DA2
		internal char Separator2 { get; set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00026BAC File Offset: 0x00024DAC
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x00026C00 File Offset: 0x00024E00
		public object[] Lengths
		{
			get
			{
				List<object> list = new List<object>();
				if (this.Lengths2 != null && this.Lengths2.Length > 0)
				{
					foreach (int num in this.Lengths2)
					{
						list.Add(num);
					}
				}
				return list.ToArray();
			}
			set
			{
				List<int> list = new List<int>();
				checked
				{
					for (int i = 0; i < value.Length; i++)
					{
						object objectValue = RuntimeHelpers.GetObjectValue(value[i]);
						if (objectValue is int)
						{
							list.Add(Conversions.ToInteger(objectValue));
						}
					}
					this.Lengths2 = list.ToArray();
				}
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00026C4C File Offset: 0x00024E4C
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x00026C54 File Offset: 0x00024E54
		internal int[] Lengths2 { get; set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00026C5D File Offset: 0x00024E5D
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00026C65 File Offset: 0x00024E65
		public bool GridTree { get; set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00026C6E File Offset: 0x00024E6E
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00026C76 File Offset: 0x00024E76
		public int ExpandTo { get; set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00026C7F File Offset: 0x00024E7F
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x00026C87 File Offset: 0x00024E87
		public object[] AggregateCols { get; set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00026C90 File Offset: 0x00024E90
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x00026C98 File Offset: 0x00024E98
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ValueCols { get; set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00026CA1 File Offset: 0x00024EA1
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x00026CA9 File Offset: 0x00024EA9
		public bool Unique { get; set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00026CB2 File Offset: 0x00024EB2
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x00026CBA File Offset: 0x00024EBA
		public string SortCol { get; set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00026CC3 File Offset: 0x00024EC3
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x00026CCB File Offset: 0x00024ECB
		public bool SortDesc { get; set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00026CD4 File Offset: 0x00024ED4
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x00026CDC File Offset: 0x00024EDC
		public bool UseStyle { get; set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x00026CE5 File Offset: 0x00024EE5
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x00026CED File Offset: 0x00024EED
		public bool MergeTotal { get; set; }

		// Token: 0x040001CB RID: 459
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040001CC RID: 460
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040001CD RID: 461
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040001CE RID: 462
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040001CF RID: 463
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001D0 RID: 464
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001D1 RID: 465
		[CompilerGenerated]
		private char <<EMPTY_NAME>>;

		// Token: 0x040001D2 RID: 466
		[CompilerGenerated]
		private int[] <<EMPTY_NAME>>;

		// Token: 0x040001D3 RID: 467
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001D4 RID: 468
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x040001D5 RID: 469
		[CompilerGenerated]
		private object[] <<EMPTY_NAME>>;

		// Token: 0x040001D6 RID: 470
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040001D7 RID: 471
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001D8 RID: 472
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040001D9 RID: 473
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001DA RID: 474
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001DB RID: 475
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;
	}
}
