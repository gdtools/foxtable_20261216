using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 分区面板
	/// </summary>
	// Token: 0x02000536 RID: 1334
	[ComVisible(true)]
	public class SplitContainer : Control
	{
		// Token: 0x0600593C RID: 22844 RVA: 0x0026026D File Offset: 0x0025E46D
		public SplitContainer(SplitContainer A_0) : base(A_0, ControlTypeEnum.SplitContainer)
		{
			this.oO.000o_oOO. = FixedPanel.Panel1;
			A_0.Panel1MinSize = 0;
			A_0.Panel2MinSize = 0;
			this.oO.000o_oOO. = A_0;
		}

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x0600593D RID: 22845 RVA: 0x00260294 File Offset: 0x0025E494
		// (set) Token: 0x0600593E RID: 22846 RVA: 0x002602A1 File Offset: 0x0025E4A1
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

		/// <summary>
		/// 返回或设置分区面板的排列方向
		/// </summary>
		// Token: 0x170014E4 RID: 5348
		// (get) Token: 0x0600593F RID: 22847 RVA: 0x002602AF File Offset: 0x0025E4AF
		// (set) Token: 0x06005940 RID: 22848 RVA: 0x002602BC File Offset: 0x0025E4BC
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

		/// <summary>
		/// 设置某个分区为固定分区，使得其大小不随分区面板大小的调整而调整
		/// </summary>
		// Token: 0x170014E5 RID: 5349
		// (get) Token: 0x06005941 RID: 22849 RVA: 0x002602CA File Offset: 0x0025E4CA
		// (set) Token: 0x06005942 RID: 22850 RVA: 0x002602D7 File Offset: 0x0025E4D7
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

		/// <summary>
		/// 分割条宽度
		/// </summary>
		// Token: 0x170014E6 RID: 5350
		// (get) Token: 0x06005943 RID: 22851 RVA: 0x002602E5 File Offset: 0x0025E4E5
		// (set) Token: 0x06005944 RID: 22852 RVA: 0x002602F2 File Offset: 0x0025E4F2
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

		/// <summary>
		/// 是否禁止通过拖动分割条来调整两个分区的大小
		/// </summary>
		// Token: 0x170014E7 RID: 5351
		// (get) Token: 0x06005945 RID: 22853 RVA: 0x00260300 File Offset: 0x0025E500
		// (set) Token: 0x06005946 RID: 22854 RVA: 0x0026030D File Offset: 0x0025E50D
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

		// Token: 0x170014E8 RID: 5352
		// (get) Token: 0x06005947 RID: 22855 RVA: 0x0026031B File Offset: 0x0025E51B
		// (set) Token: 0x06005948 RID: 22856 RVA: 0x00260323 File Offset: 0x0025E523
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

		// Token: 0x170014E9 RID: 5353
		// (get) Token: 0x06005949 RID: 22857 RVA: 0x0026032C File Offset: 0x0025E52C
		// (set) Token: 0x0600594A RID: 22858 RVA: 0x00260334 File Offset: 0x0025E534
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

		/// <summary>
		/// 返回或设置分割条的位置，单位为像素
		/// </summary>
		// Token: 0x170014EA RID: 5354
		// (get) Token: 0x0600594B RID: 22859 RVA: 0x0026033D File Offset: 0x0025E53D
		// (set) Token: 0x0600594C RID: 22860 RVA: 0x0026034A File Offset: 0x0025E54A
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

		// Token: 0x170014EB RID: 5355
		// (get) Token: 0x0600594D RID: 22861 RVA: 0x00260358 File Offset: 0x0025E558
		// (set) Token: 0x0600594E RID: 22862 RVA: 0x0026036A File Offset: 0x0025E56A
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

		// Token: 0x170014EC RID: 5356
		// (get) Token: 0x0600594F RID: 22863 RVA: 0x00260395 File Offset: 0x0025E595
		// (set) Token: 0x06005950 RID: 22864 RVA: 0x002603A7 File Offset: 0x0025E5A7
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

		// Token: 0x170014ED RID: 5357
		// (get) Token: 0x06005951 RID: 22865 RVA: 0x002603BA File Offset: 0x0025E5BA
		// (set) Token: 0x06005952 RID: 22866 RVA: 0x002603CC File Offset: 0x0025E5CC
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

		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x06005953 RID: 22867 RVA: 0x002603F7 File Offset: 0x0025E5F7
		// (set) Token: 0x06005954 RID: 22868 RVA: 0x00260409 File Offset: 0x0025E609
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

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x06005955 RID: 22869 RVA: 0x0026041C File Offset: 0x0025E61C
		// (set) Token: 0x06005956 RID: 22870 RVA: 0x00260429 File Offset: 0x0025E629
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

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x06005957 RID: 22871 RVA: 0x00260437 File Offset: 0x0025E637
		// (set) Token: 0x06005958 RID: 22872 RVA: 0x00260444 File Offset: 0x0025E644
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

		/// <summary>
		/// 返回第一个分区
		/// </summary>
		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x06005959 RID: 22873 RVA: 0x00260452 File Offset: 0x0025E652
		[o_00__("1918")]
		public SplitPanel Panel1
		{
			get
			{
				return new SplitPanel(this.oO.000o_oOO..Panel1);
			}
		}

		/// <summary>
		/// 返回第二个分区
		/// </summary>
		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x0600595A RID: 22874 RVA: 0x00260464 File Offset: 0x0025E664
		[o_00__("1918")]
		public SplitPanel Panel2
		{
			get
			{
				return new SplitPanel(this.oO.000o_oOO..Panel2);
			}
		}

		// Token: 0x0400232B RID: 9003
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x0400232C RID: 9004
		private int <<EMPTY_NAME>>;

		// Token: 0x0400232D RID: 9005
		private FixedPanel <<EMPTY_NAME>>;
	}
}
