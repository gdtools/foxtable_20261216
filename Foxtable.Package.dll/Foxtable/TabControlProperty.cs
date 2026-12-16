using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x02000414 RID: 1044
	internal class TabControlProperty : ControlPropertyBase
	{
		// Token: 0x060044DD RID: 17629 RVA: 0x001C42C1 File Offset: 0x001C24C1
		public TabControlProperty(ControlHolder A_0) : base(A_0)
		{
			this.O00_0OO.O0. = (C1DockingTab)A_0.ChildControl;
			this.O00_0OO.O0..TabsCanFocus = false;
			this.O00_0OO.O0..TabLook = ButtonLookFlags.TextAndImage;
		}

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x060044DE RID: 17630 RVA: 0x001C42F4 File Offset: 0x001C24F4
		// (set) Token: 0x060044DF RID: 17631 RVA: 0x001C4302 File Offset: 0x001C2502
		[ooOO_0o__oO(true)]
		[Browsable(false)]
		public override Color BackColor
		{
			get
			{
				Color result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x060044E0 RID: 17632 RVA: 0x001C4304 File Offset: 0x001C2504
		// (set) Token: 0x060044E1 RID: 17633 RVA: 0x001C4312 File Offset: 0x001C2512
		[ooOO_0o__oO(false)]
		[Browsable(false)]
		public C1.Win.C1Command.VisualStyle VisualStyle
		{
			get
			{
				C1.Win.C1Command.VisualStyle result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x060044E2 RID: 17634 RVA: 0x001C4314 File Offset: 0x001C2514
		// (set) Token: 0x060044E3 RID: 17635 RVA: 0x001C4326 File Offset: 0x001C2526
		[o_oo_oOo__(0.0)]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
		[Category("外观")]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.O00_0OO.O0.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.O00_0OO.O0.
				});
				this.O00_0OO.O0..TabSizeMode = TabSizeModeEnum.Normal;
			}
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x060044E4 RID: 17636 RVA: 0x001C434E File Offset: 0x001C254E
		// (set) Token: 0x060044E5 RID: 17637 RVA: 0x001C435B File Offset: 0x001C255B
		[o_oo_oOo__(0.1)]
		[MergableProperty(true)]
		[DisplayName("显示页签")]
		[Category("页签外观")]
		[DefaultValue(true)]
		public bool ShowTabs
		{
			get
			{
				return this.O00_0OO.O0..ShowTabs;
			}
			set
			{
				this.O00_0OO.O0..ShowTabs = value;
			}
		}

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x060044E6 RID: 17638 RVA: 0x001C4369 File Offset: 0x001C2569
		// (set) Token: 0x060044E7 RID: 17639 RVA: 0x001C4376 File Offset: 0x001C2576
		[DisplayName("页签位置")]
		[o_oo_oOo__(1.0)]
		[DefaultValue(0)]
		[MergableProperty(true)]
		[Category("页签外观")]
		public TabAlignment TabPosition
		{
			get
			{
				return this.O00_0OO.O0..Alignment;
			}
			set
			{
				this.O00_0OO.O0..Alignment = value;
			}
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x060044E8 RID: 17640 RVA: 0x001C4384 File Offset: 0x001C2584
		// (set) Token: 0x060044E9 RID: 17641 RVA: 0x001C4391 File Offset: 0x001C2591
		[o_oo_oOo__(2.0)]
		[DisplayName("页签对齐")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[Category("页签外观")]
		public StringAlignment TabAlign
		{
			get
			{
				return this.O00_0OO.O0..AlignTabs;
			}
			set
			{
				this.O00_0OO.O0..AlignTabs = value;
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x060044EA RID: 17642 RVA: 0x001C439F File Offset: 0x001C259F
		// (set) Token: 0x060044EB RID: 17643 RVA: 0x001C43AC File Offset: 0x001C25AC
		[DisplayName("多行页签")]
		[o_oo_oOo__(3.0)]
		[DefaultValue(false)]
		[MergableProperty(true)]
		[Category("页签外观")]
		public bool MultiLine
		{
			get
			{
				return this.O00_0OO.O0..MultiLine;
			}
			set
			{
				this.O00_0OO.O0..MultiLine = value;
			}
		}

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x060044EC RID: 17644 RVA: 0x001C43BA File Offset: 0x001C25BA
		// (set) Token: 0x060044ED RID: 17645 RVA: 0x001C43C7 File Offset: 0x001C25C7
		[o_oo_oOo__(4.0)]
		[Category("页签外观")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		[DisplayName("页签文本方向")]
		public TabTextDirectionEnum TextDirection
		{
			get
			{
				return this.O00_0OO.O0..TextDirection;
			}
			set
			{
				this.O00_0OO.O0..TextDirection = value;
			}
		}

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x060044EE RID: 17646 RVA: 0x001C43D5 File Offset: 0x001C25D5
		// (set) Token: 0x060044EF RID: 17647 RVA: 0x001C43E2 File Offset: 0x001C25E2
		[DefaultValue(0)]
		[Category("页签外观")]
		[DisplayName("页签文本位置")]
		[o_oo_oOo__(5.0)]
		[MergableProperty(true)]
		public ButtonLayoutEnum TabLayout
		{
			get
			{
				return this.O00_0OO.O0..TabLayout;
			}
			set
			{
				this.O00_0OO.O0..TabLayout = value;
			}
		}

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x060044F0 RID: 17648 RVA: 0x001C43F0 File Offset: 0x001C25F0
		// (set) Token: 0x060044F1 RID: 17649 RVA: 0x001C43FD File Offset: 0x001C25FD
		[DisplayName("粗体显示")]
		[MergableProperty(true)]
		[o_oo_oOo__(7.0)]
		[Category("页签外观")]
		[DefaultValue(false)]
		[Description("活动页签的字体是否加粗。")]
		public bool SelectedTabBold
		{
			get
			{
				return this.O00_0OO.O0..SelectedTabBold;
			}
			set
			{
				this.O00_0OO.O0..SelectedTabBold = value;
			}
		}

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x060044F2 RID: 17650 RVA: 0x001C440B File Offset: 0x001C260B
		// (set) Token: 0x060044F3 RID: 17651 RVA: 0x001C4418 File Offset: 0x001C2618
		[DisplayName("页签间距")]
		[Category("页签外观")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		[o_oo_oOo__(8.0)]
		public int TabsSpacing
		{
			get
			{
				return this.O00_0OO.O0..TabsSpacing;
			}
			set
			{
				this.O00_0OO.O0..TabsSpacing = value;
			}
		}

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x060044F4 RID: 17652 RVA: 0x001C4426 File Offset: 0x001C2626
		// (set) Token: 0x060044F5 RID: 17653 RVA: 0x001C4433 File Offset: 0x001C2633
		[DefaultValue(5)]
		[o_oo_oOo__(9.0)]
		[MergableProperty(true)]
		[Category("页签外观")]
		[DisplayName("页签缩进")]
		[Description("第一个页签的缩进距离。")]
		public int Indent
		{
			get
			{
				return this.O00_0OO.O0..Indent;
			}
			set
			{
				this.O00_0OO.O0..Indent = value;
			}
		}

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x060044F6 RID: 17654 RVA: 0x001C4441 File Offset: 0x001C2641
		// (set) Token: 0x060044F7 RID: 17655 RVA: 0x001C4453 File Offset: 0x001C2653
		[ooOO_0o__oO(true)]
		[Category("选定页面")]
		[MergableProperty(false)]
		[DisplayName("页面标题")]
		[o_oo_oOo__(1.0)]
		public string TextOfSelectedTab
		{
			get
			{
				return this.O00_0OO.O0..SelectedTab.Text;
			}
			set
			{
				this.O00_0OO.O0..SelectedTab.Text = value;
			}
		}

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x060044F8 RID: 17656 RVA: 0x001C4466 File Offset: 0x001C2666
		// (set) Token: 0x060044F9 RID: 17657 RVA: 0x001C4478 File Offset: 0x001C2678
		[Category("选定页面")]
		[MergableProperty(false)]
		[DisplayName("页面名称")]
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(1.0)]
		public string NameOfSelectedTab
		{
			get
			{
				return this.O00_0OO.O0..SelectedTab.Name;
			}
			set
			{
				this.O00_0OO.O0..SelectedTab.Name = value;
			}
		}

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x060044FA RID: 17658 RVA: 0x001C448B File Offset: 0x001C268B
		// (set) Token: 0x060044FB RID: 17659 RVA: 0x001C44A2 File Offset: 0x001C26A2
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[ooOO_0o__oO(true)]
		[DisplayName("页面图标")]
		[Category("选定页面")]
		[MergableProperty(false)]
		[o_oo_oOo__(3.0)]
		public string ImageFileOfSelectedTab
		{
			get
			{
				return ((O000O00Oo__oO)this.O00_0OO.O0..SelectedTab).ImageFile;
			}
			set
			{
				((O000O00Oo__oO)this.O00_0OO.O0..SelectedTab).ImageFile = value;
			}
		}

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x060044FC RID: 17660 RVA: 0x001C44BA File Offset: 0x001C26BA
		// (set) Token: 0x060044FD RID: 17661 RVA: 0x001C44C2 File Offset: 0x001C26C2
		[Category("事件")]
		[o_00__("2415")]
		[Description("选定不同页面前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		public EventString SelectedIndexChanging
		{
			get
			{
				return this.ooOo_0._oO0OO.;
			}
			set
			{
				this.ooOo_0._oO0OO. = value;
			}
		}

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x060044FE RID: 17662 RVA: 0x001C44CB File Offset: 0x001C26CB
		// (set) Token: 0x060044FF RID: 17663 RVA: 0x001C44D3 File Offset: 0x001C26D3
		[o_00__("0833")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选定不同页面后执行。")]
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString SelectedIndexChanged
		{
			get
			{
				return this.O00_0OO.O0.;
			}
			set
			{
				this.O00_0OO.O0. = value;
			}
		}

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x06004500 RID: 17664 RVA: 0x001C44DC File Offset: 0x001C26DC
		// (set) Token: 0x06004501 RID: 17665 RVA: 0x001C4558 File Offset: 0x001C2758
		[Browsable(false)]
		public string Pages
		{
			get
			{
				string text = null;
				int num = this.O00_0OO.O0..TabPages.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					CustomDockingTabPageProperty a_ = new CustomDockingTabPageProperty((O000O00Oo__oO)this.O00_0OO.O0..TabPages[i]);
					if (i > 0)
					{
						text += "\f";
					}
					text += O__OO0__O.O.__.(a_, false, '\t', false).Replace("\f", "");
				}
				return text;
			}
			set
			{
				string[] array = value.Split(new char[]
				{
					'\f'
				});
				this.O00_0OO.O0..TabPages.Clear();
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					O000O00Oo__oO o000O00Oo__oO = base.Holder.O.0_oo.();
					object a_ = new CustomDockingTabPageProperty(o000O00Oo__oO);
					this.O00_0OO.O0..TabPages.Add(o000O00Oo__oO);
					O__OO0__O.oO_OO0.OOoOO.(a_, array[i], '\t');
				}
			}
		}

		// Token: 0x04001C04 RID: 7172
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001C05 RID: 7173
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C06 RID: 7174
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C07 RID: 7175
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C08 RID: 7176
		private C1.Win.C1Input.VisualStyle <<EMPTY_NAME>>;
	}
}
