using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000008 RID: 8
	[o_00__("1100")]
	[ComVisible(true)]
	public class RibbonItem
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002537 File Offset: 0x00000737
		internal RibbonItem(RibbonItem A_0)
		{
			this.o_0O.O_ooo_O0. = A_0;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002546 File Offset: 0x00000746
		public RibbonItem()
		{
			this.o_0O.O_ooo_O0. = null;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002555 File Offset: 0x00000755
		public string Name
		{
			get
			{
				return this.o_0O.O_ooo_O0..ID;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002562 File Offset: 0x00000762
		// (set) Token: 0x06000022 RID: 34 RVA: 0x0000256F File Offset: 0x0000076F
		public string UserData
		{
			get
			{
				return this.o_0O.O_ooo_O0..Description;
			}
			set
			{
				this.o_0O.O_ooo_O0..Description = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000257D File Offset: 0x0000077D
		// (set) Token: 0x06000024 RID: 36 RVA: 0x0000258A File Offset: 0x0000078A
		public virtual bool Enabled
		{
			get
			{
				return this.o_0O.O_ooo_O0..Enabled;
			}
			set
			{
				this.o_0O.O_ooo_O0..Enabled = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002598 File Offset: 0x00000798
		// (set) Token: 0x06000026 RID: 38 RVA: 0x000025A5 File Offset: 0x000007A5
		public Image LargeImage
		{
			get
			{
				return this.o_0O.O_ooo_O0..LargeImage;
			}
			set
			{
				this.o_0O.O_ooo_O0..LargeImage = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000025B3 File Offset: 0x000007B3
		// (set) Token: 0x06000028 RID: 40 RVA: 0x000025C0 File Offset: 0x000007C0
		public Image SmallImage
		{
			get
			{
				return this.o_0O.O_ooo_O0..SmallImage;
			}
			set
			{
				this.o_0O.O_ooo_O0..SmallImage = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000025CE File Offset: 0x000007CE
		// (set) Token: 0x0600002A RID: 42 RVA: 0x000025DB File Offset: 0x000007DB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Color ForeColor
		{
			get
			{
				return this.o_0O.O_ooo_O0..ForeColorInner;
			}
			set
			{
				this.o_0O.O_ooo_O0..ForeColorInner = value;
				this.o_0O.O_ooo_O0..ForeColorOuter = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000025F8 File Offset: 0x000007F8
		// (set) Token: 0x0600002C RID: 44 RVA: 0x0000262B File Offset: 0x0000082B
		public TextImageRelationEnum TextImageRelation
		{
			get
			{
				TextImageRelationEnum result;
				if (this.o_0O.O_ooo_O0..TextImageRelation == C1.Win.C1Ribbon.TextImageRelation.Automatic)
				{
					result = TextImageRelationEnum.Automatic;
				}
				else if (this.o_0O.O_ooo_O0..TextImageRelation == C1.Win.C1Ribbon.TextImageRelation.ImageAboveText)
				{
					result = TextImageRelationEnum.ImageAboveText;
				}
				else
				{
					result = TextImageRelationEnum.ImageBeforeText;
				}
				return result;
			}
			set
			{
				if (value == TextImageRelationEnum.Automatic)
				{
					this.o_0O.O_ooo_O0..TextImageRelation = C1.Win.C1Ribbon.TextImageRelation.Automatic;
					return;
				}
				if (value == TextImageRelationEnum.ImageAboveText)
				{
					this.o_0O.O_ooo_O0..TextImageRelation = C1.Win.C1Ribbon.TextImageRelation.ImageAboveText;
					return;
				}
				this.o_0O.O_ooo_O0..TextImageRelation = C1.Win.C1Ribbon.TextImageRelation.ImageBeforeText;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002D RID: 45 RVA: 0x0000265A File Offset: 0x0000085A
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002667 File Offset: 0x00000867
		public string ToolTip
		{
			get
			{
				return this.o_0O.O_ooo_O0..ToolTip;
			}
			set
			{
				this.o_0O.O_ooo_O0..ToolTip = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002675 File Offset: 0x00000875
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002682 File Offset: 0x00000882
		public virtual bool Visible
		{
			get
			{
				return this.o_0O.O_ooo_O0..Visible;
			}
			set
			{
				this.o_0O.O_ooo_O0..Visible = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002690 File Offset: 0x00000890
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000026A0 File Offset: 0x000008A0
		public bool AutoHideText
		{
			get
			{
				return this.o_0O.O_ooo_O0..SupportedGroupSizing == SupportedGroupSizing.Any;
			}
			set
			{
				if (value)
				{
					this.o_0O.O_ooo_O0..SupportedGroupSizing = SupportedGroupSizing.Any;
					return;
				}
				this.o_0O.O_ooo_O0..SupportedGroupSizing = SupportedGroupSizing.TextAlwaysVisible;
			}
		}

		// Token: 0x0400000E RID: 14
		internal RibbonItem <<EMPTY_NAME>>;
	}
}
