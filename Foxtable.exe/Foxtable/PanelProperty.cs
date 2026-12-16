using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200041D RID: 1053
	internal class PanelProperty : ControlPropertyBase
	{
		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x060046CA RID: 18122 RVA: 0x001F34BA File Offset: 0x001F16BA
		// (set) Token: 0x060046CB RID: 18123 RVA: 0x001F34C4 File Offset: 0x001F16C4
		private virtual Panel ChildControl
		{
			[CompilerGenerated]
			get
			{
				return this.o_.__O__.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ScrollEventHandler value2 = new ScrollEventHandler(this.o_.__O__.);
				Panel panel = this.o_.__O__.;
				if (panel != null)
				{
					panel.Scroll -= value2;
				}
				this.o_.__O__. = value;
				panel = this.o_.__O__.;
				if (panel != null)
				{
					panel.Scroll += value2;
				}
			}
		}

		// Token: 0x060046CC RID: 18124 RVA: 0x001F3507 File Offset: 0x001F1707
		public PanelProperty(ControlHolder A_0) : base(A_0)
		{
			this.ChildControl = (Panel)A_0.ChildControl;
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x060046CD RID: 18125 RVA: 0x001F3521 File Offset: 0x001F1721
		// (set) Token: 0x060046CE RID: 18126 RVA: 0x001F352E File Offset: 0x001F172E
		[DisplayName("自动滚动")]
		[DefaultValue(false)]
		[o_oo_oOo__(3.2)]
		[Category("基本")]
		[MergableProperty(true)]
		public bool AutoScroll
		{
			get
			{
				return this.ChildControl.AutoScroll;
			}
			set
			{
				this.ChildControl.AutoScroll = value;
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x060046CF RID: 18127 RVA: 0x001F353C File Offset: 0x001F173C
		// (set) Token: 0x060046D0 RID: 18128 RVA: 0x001F3549 File Offset: 0x001F1749
		[o_oo_oOo__(3.3)]
		[DisplayName("扩展尺寸")]
		[Category("基本")]
		[MergableProperty(true)]
		public Size ExtendSize
		{
			get
			{
				return this.ChildControl.AutoScrollMinSize;
			}
			set
			{
				this.ChildControl.AutoScrollMinSize = value;
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x060046D1 RID: 18129 RVA: 0x001F3557 File Offset: 0x001F1757
		// (set) Token: 0x060046D2 RID: 18130 RVA: 0x001F3564 File Offset: 0x001F1764
		[MergableProperty(true)]
		[o_oo_oOo__(3.1)]
		[DefaultValue(0)]
		[DisplayName("边框")]
		[Category("外观")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.ChildControl.BorderStyle;
			}
			set
			{
				this.ChildControl.BorderStyle = value;
			}
		}

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x060046D3 RID: 18131 RVA: 0x001F3572 File Offset: 0x001F1772
		// (set) Token: 0x060046D4 RID: 18132 RVA: 0x001F3584 File Offset: 0x001F1784
		[DefaultValue("(none)")]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
		[Category("外观")]
		[o_oo_oOo__(0.0)]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.ChildControl);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.ChildControl
				});
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x060046D5 RID: 18133 RVA: 0x001F35A0 File Offset: 0x001F17A0
		// (set) Token: 0x060046D6 RID: 18134 RVA: 0x001F35A8 File Offset: 0x001F17A8
		[Description("滚动面板后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.0)]
		[o_00__("2397")]
		[O0_O0O(true)]
		[Category("事件")]
		public EventString AfterScroll
		{
			get
			{
				return this.o_.__O__.;
			}
			set
			{
				this.o_.__O__. = value;
			}
		}

		// Token: 0x060046D7 RID: 18135 RVA: 0x001F35B1 File Offset: 0x001F17B1
		private void <<EMPTY_NAME>>(object A_0, ScrollEventArgs A_1)
		{
			this.ChildControl.Refresh();
		}

		// Token: 0x04001C99 RID: 7321
		[AccessedThroughProperty("ChildControl")]
		[CompilerGenerated]
		private Panel <<EMPTY_NAME>>;

		// Token: 0x04001C9A RID: 7322
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C9B RID: 7323
		private string <<EMPTY_NAME>>;
	}
}
