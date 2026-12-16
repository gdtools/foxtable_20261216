using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x02000523 RID: 1315
	[ComVisible(true)]
	public class SplitContainer : Control
	{
		// Token: 0x06005652 RID: 22098 RVA: 0x002233B5 File Offset: 0x002215B5
		public SplitContainer(SplitContainer A_0) : base(A_0, ControlTypeEnum.SplitContainer)
		{
			this.oO.000o_oOO. = FixedPanel.Panel1;
			A_0.Panel1MinSize = 0;
			A_0.Panel2MinSize = 0;
			this.oO.000o_oOO. = A_0;
		}

		// Token: 0x170014DE RID: 5342
		// (get) Token: 0x06005653 RID: 22099 RVA: 0x002233DC File Offset: 0x002215DC
		// (set) Token: 0x06005654 RID: 22100 RVA: 0x002233E9 File Offset: 0x002215E9
		public BorderStyle BorderStyle
		{
			get
			{
				return this.oO.000o_oOO..BorderStyle;
			}
			set
			{
				this.oO.000o_oOO..BorderStyle = value;
			}
		}

		// Token: 0x170014DF RID: 5343
		// (get) Token: 0x06005655 RID: 22101 RVA: 0x002233F7 File Offset: 0x002215F7
		// (set) Token: 0x06005656 RID: 22102 RVA: 0x00223404 File Offset: 0x00221604
		public Orientation Orientation
		{
			get
			{
				return this.oO.000o_oOO..Orientation;
			}
			set
			{
				this.oO.000o_oOO..Orientation = value;
			}
		}

		// Token: 0x170014E0 RID: 5344
		// (get) Token: 0x06005657 RID: 22103 RVA: 0x00223412 File Offset: 0x00221612
		// (set) Token: 0x06005658 RID: 22104 RVA: 0x0022341F File Offset: 0x0022161F
		[o_00__("0821")]
		public FixedPanel FixedPanel
		{
			get
			{
				return this.oO.000o_oOO..FixedPanel;
			}
			set
			{
				this.oO.000o_oOO..FixedPanel = value;
			}
		}

		// Token: 0x170014E1 RID: 5345
		// (get) Token: 0x06005659 RID: 22105 RVA: 0x0022342D File Offset: 0x0022162D
		// (set) Token: 0x0600565A RID: 22106 RVA: 0x0022343A File Offset: 0x0022163A
		public int SplitterWidth
		{
			get
			{
				return this.oO.000o_oOO..SplitterWidth;
			}
			set
			{
				this.oO.000o_oOO..SplitterWidth = value;
			}
		}

		// Token: 0x170014E2 RID: 5346
		// (get) Token: 0x0600565B RID: 22107 RVA: 0x00223448 File Offset: 0x00221648
		// (set) Token: 0x0600565C RID: 22108 RVA: 0x00223455 File Offset: 0x00221655
		public bool IsSplitterFixed
		{
			get
			{
				return this.oO.000o_oOO..IsSplitterFixed;
			}
			set
			{
				this.oO.000o_oOO..IsSplitterFixed = value;
			}
		}

		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x0600565D RID: 22109 RVA: 0x00223463 File Offset: 0x00221663
		// (set) Token: 0x0600565E RID: 22110 RVA: 0x0022346B File Offset: 0x0022166B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int SplitterDistance2
		{
			get
			{
				return this.oO.000o_oOO.;
			}
			set
			{
				this.oO.000o_oOO. = value;
			}
		}

		// Token: 0x170014E4 RID: 5348
		// (get) Token: 0x0600565F RID: 22111 RVA: 0x00223474 File Offset: 0x00221674
		// (set) Token: 0x06005660 RID: 22112 RVA: 0x0022347C File Offset: 0x0022167C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public FixedPanel FixedPanel2
		{
			get
			{
				return this.oO.000o_oOO.;
			}
			set
			{
				this.oO.000o_oOO. = value;
			}
		}

		// Token: 0x170014E5 RID: 5349
		// (get) Token: 0x06005661 RID: 22113 RVA: 0x00223485 File Offset: 0x00221685
		// (set) Token: 0x06005662 RID: 22114 RVA: 0x00223492 File Offset: 0x00221692
		public int SplitterDistance
		{
			get
			{
				return this.oO.000o_oOO..SplitterDistance;
			}
			set
			{
				this.oO.000o_oOO..SplitterDistance = value;
			}
		}

		// Token: 0x170014E6 RID: 5350
		// (get) Token: 0x06005663 RID: 22115 RVA: 0x002234A0 File Offset: 0x002216A0
		// (set) Token: 0x06005664 RID: 22116 RVA: 0x002234B2 File Offset: 0x002216B2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Color BackColorOfPanel1
		{
			get
			{
				return this.oO.000o_oOO..Panel1.BackColor;
			}
			set
			{
				if (this.oO.000o_oOO..Panel1.BackColor != value)
				{
					this.oO.000o_oOO..Panel1.BackColor = value;
				}
			}
		}

		// Token: 0x170014E7 RID: 5351
		// (get) Token: 0x06005665 RID: 22117 RVA: 0x002234DD File Offset: 0x002216DD
		// (set) Token: 0x06005666 RID: 22118 RVA: 0x002234EF File Offset: 0x002216EF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Panel1IsAutoScroll
		{
			get
			{
				return this.oO.000o_oOO..Panel1.AutoScroll;
			}
			set
			{
				this.oO.000o_oOO..Panel1.AutoScroll = value;
			}
		}

		// Token: 0x170014E8 RID: 5352
		// (get) Token: 0x06005667 RID: 22119 RVA: 0x00223502 File Offset: 0x00221702
		// (set) Token: 0x06005668 RID: 22120 RVA: 0x00223514 File Offset: 0x00221714
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Color BackColorOfPanel2
		{
			get
			{
				return this.oO.000o_oOO..Panel2.BackColor;
			}
			set
			{
				if (this.oO.000o_oOO..Panel2.BackColor != value)
				{
					this.oO.000o_oOO..Panel2.BackColor = value;
				}
			}
		}

		// Token: 0x170014E9 RID: 5353
		// (get) Token: 0x06005669 RID: 22121 RVA: 0x0022353F File Offset: 0x0022173F
		// (set) Token: 0x0600566A RID: 22122 RVA: 0x00223551 File Offset: 0x00221751
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Panel2IsAutoScroll
		{
			get
			{
				return this.oO.000o_oOO..Panel2.AutoScroll;
			}
			set
			{
				this.oO.000o_oOO..Panel2.AutoScroll = value;
			}
		}

		// Token: 0x170014EA RID: 5354
		// (get) Token: 0x0600566B RID: 22123 RVA: 0x00223564 File Offset: 0x00221764
		// (set) Token: 0x0600566C RID: 22124 RVA: 0x00223571 File Offset: 0x00221771
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Panel1Collapsed
		{
			get
			{
				return this.oO.000o_oOO..Panel1Collapsed;
			}
			set
			{
				this.oO.000o_oOO..Panel1Collapsed = value;
			}
		}

		// Token: 0x170014EB RID: 5355
		// (get) Token: 0x0600566D RID: 22125 RVA: 0x0022357F File Offset: 0x0022177F
		// (set) Token: 0x0600566E RID: 22126 RVA: 0x0022358C File Offset: 0x0022178C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Panel2Collapsed
		{
			get
			{
				return this.oO.000o_oOO..Panel2Collapsed;
			}
			set
			{
				this.oO.000o_oOO..Panel2Collapsed = value;
			}
		}

		// Token: 0x170014EC RID: 5356
		// (get) Token: 0x0600566F RID: 22127 RVA: 0x0022359A File Offset: 0x0022179A
		[o_00__("1918")]
		public SplitPanel Panel1
		{
			get
			{
				return new SplitPanel(this.oO.000o_oOO..Panel1);
			}
		}

		// Token: 0x170014ED RID: 5357
		// (get) Token: 0x06005670 RID: 22128 RVA: 0x002235AC File Offset: 0x002217AC
		[o_00__("1918")]
		public SplitPanel Panel2
		{
			get
			{
				return new SplitPanel(this.oO.000o_oOO..Panel2);
			}
		}

		// Token: 0x04002239 RID: 8761
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x0400223A RID: 8762
		private int <<EMPTY_NAME>>;

		// Token: 0x0400223B RID: 8763
		private FixedPanel <<EMPTY_NAME>>;
	}
}
