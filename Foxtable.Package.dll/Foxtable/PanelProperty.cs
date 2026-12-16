using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200040D RID: 1037
	internal class PanelProperty : ControlPropertyBase
	{
		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x0600441B RID: 17435 RVA: 0x001C37CE File Offset: 0x001C19CE
		// (set) Token: 0x0600441C RID: 17436 RVA: 0x001C37D8 File Offset: 0x001C19D8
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

		// Token: 0x0600441D RID: 17437 RVA: 0x001C381B File Offset: 0x001C1A1B
		public PanelProperty(ControlHolder A_0) : base(A_0)
		{
			this.ChildControl = (Panel)A_0.ChildControl;
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x0600441E RID: 17438 RVA: 0x001C3835 File Offset: 0x001C1A35
		// (set) Token: 0x0600441F RID: 17439 RVA: 0x001C3842 File Offset: 0x001C1A42
		[DisplayName("自动滚动")]
		[o_oo_oOo__(3.2)]
		[Category("基本")]
		[MergableProperty(true)]
		[DefaultValue(false)]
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

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06004420 RID: 17440 RVA: 0x001C3850 File Offset: 0x001C1A50
		// (set) Token: 0x06004421 RID: 17441 RVA: 0x001C385D File Offset: 0x001C1A5D
		[o_oo_oOo__(3.3)]
		[MergableProperty(true)]
		[DisplayName("扩展尺寸")]
		[Category("基本")]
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

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06004422 RID: 17442 RVA: 0x001C386B File Offset: 0x001C1A6B
		// (set) Token: 0x06004423 RID: 17443 RVA: 0x001C3878 File Offset: 0x001C1A78
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[o_oo_oOo__(3.1)]
		[DisplayName("边框")]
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

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06004424 RID: 17444 RVA: 0x001C3886 File Offset: 0x001C1A86
		// (set) Token: 0x06004425 RID: 17445 RVA: 0x001C3898 File Offset: 0x001C1A98
		[o_oo_oOo__(0.0)]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
		[Category("外观")]
		[DefaultValue("(none)")]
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

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06004426 RID: 17446 RVA: 0x001C38B4 File Offset: 0x001C1AB4
		// (set) Token: 0x06004427 RID: 17447 RVA: 0x001C38BC File Offset: 0x001C1ABC
		[o_00__("2397")]
		[Category("事件")]
		[Description("滚动面板后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.0)]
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

		// Token: 0x06004428 RID: 17448 RVA: 0x001C38C5 File Offset: 0x001C1AC5
		private void <<EMPTY_NAME>>(object A_0, ScrollEventArgs A_1)
		{
			this.ChildControl.Refresh();
		}

		// Token: 0x04001BC4 RID: 7108
		[AccessedThroughProperty("ChildControl")]
		[CompilerGenerated]
		private Panel <<EMPTY_NAME>>;

		// Token: 0x04001BC5 RID: 7109
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BC6 RID: 7110
		private string <<EMPTY_NAME>>;
	}
}
