using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x02000424 RID: 1060
	internal class TabControlProperty : ControlPropertyBase
	{
		// Token: 0x0600478C RID: 18316 RVA: 0x001F3FAD File Offset: 0x001F21AD
		public TabControlProperty(ControlHolder A_0) : base(A_0)
		{
			this.O00_0OO.O0. = (C1DockingTab)A_0.ChildControl;
			this.O00_0OO.O0..TabsCanFocus = false;
			this.O00_0OO.O0..TabLook = ButtonLookFlags.TextAndImage;
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x0600478D RID: 18317 RVA: 0x001F3FE0 File Offset: 0x001F21E0
		// (set) Token: 0x0600478E RID: 18318 RVA: 0x001F3FEE File Offset: 0x001F21EE
		[Browsable(false)]
		[ooOO_0o__oO(true)]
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

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x0600478F RID: 18319 RVA: 0x001F3FF0 File Offset: 0x001F21F0
		// (set) Token: 0x06004790 RID: 18320 RVA: 0x001F3FFE File Offset: 0x001F21FE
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

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06004791 RID: 18321 RVA: 0x001F4000 File Offset: 0x001F2200
		// (set) Token: 0x06004792 RID: 18322 RVA: 0x001F4012 File Offset: 0x001F2212
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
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

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06004793 RID: 18323 RVA: 0x001F403A File Offset: 0x001F223A
		// (set) Token: 0x06004794 RID: 18324 RVA: 0x001F4047 File Offset: 0x001F2247
		[DisplayName("显示页签")]
		[o_oo_oOo__(0.1)]
		[Category("页签外观")]
		[DefaultValue(true)]
		[MergableProperty(true)]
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

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06004795 RID: 18325 RVA: 0x001F4055 File Offset: 0x001F2255
		// (set) Token: 0x06004796 RID: 18326 RVA: 0x001F4062 File Offset: 0x001F2262
		[o_oo_oOo__(1.0)]
		[Category("页签外观")]
		[DefaultValue(0)]
		[DisplayName("页签位置")]
		[MergableProperty(true)]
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

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x06004797 RID: 18327 RVA: 0x001F4070 File Offset: 0x001F2270
		// (set) Token: 0x06004798 RID: 18328 RVA: 0x001F407D File Offset: 0x001F227D
		[DisplayName("页签对齐")]
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[Category("页签外观")]
		[DefaultValue(0)]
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

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06004799 RID: 18329 RVA: 0x001F408B File Offset: 0x001F228B
		// (set) Token: 0x0600479A RID: 18330 RVA: 0x001F4098 File Offset: 0x001F2298
		[o_oo_oOo__(3.0)]
		[DefaultValue(false)]
		[DisplayName("多行页签")]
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

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x0600479B RID: 18331 RVA: 0x001F40A6 File Offset: 0x001F22A6
		// (set) Token: 0x0600479C RID: 18332 RVA: 0x001F40B3 File Offset: 0x001F22B3
		[o_oo_oOo__(4.0)]
		[DisplayName("页签文本方向")]
		[Category("页签外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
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

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x0600479D RID: 18333 RVA: 0x001F40C1 File Offset: 0x001F22C1
		// (set) Token: 0x0600479E RID: 18334 RVA: 0x001F40CE File Offset: 0x001F22CE
		[DisplayName("页签文本位置")]
		[o_oo_oOo__(5.0)]
		[Category("页签外观")]
		[DefaultValue(0)]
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

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x0600479F RID: 18335 RVA: 0x001F40DC File Offset: 0x001F22DC
		// (set) Token: 0x060047A0 RID: 18336 RVA: 0x001F40E9 File Offset: 0x001F22E9
		[o_oo_oOo__(7.0)]
		[Description("活动页签的字体是否加粗。")]
		[Category("页签外观")]
		[DefaultValue(false)]
		[DisplayName("粗体显示")]
		[MergableProperty(true)]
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

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x060047A1 RID: 18337 RVA: 0x001F40F7 File Offset: 0x001F22F7
		// (set) Token: 0x060047A2 RID: 18338 RVA: 0x001F4104 File Offset: 0x001F2304
		[DefaultValue(0)]
		[o_oo_oOo__(8.0)]
		[Category("页签外观")]
		[MergableProperty(true)]
		[DisplayName("页签间距")]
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

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x060047A3 RID: 18339 RVA: 0x001F4112 File Offset: 0x001F2312
		// (set) Token: 0x060047A4 RID: 18340 RVA: 0x001F411F File Offset: 0x001F231F
		[MergableProperty(true)]
		[o_oo_oOo__(9.0)]
		[DefaultValue(5)]
		[Category("页签外观")]
		[Description("第一个页签的缩进距离。")]
		[DisplayName("页签缩进")]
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

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x060047A5 RID: 18341 RVA: 0x001F412D File Offset: 0x001F232D
		// (set) Token: 0x060047A6 RID: 18342 RVA: 0x001F413F File Offset: 0x001F233F
		[MergableProperty(false)]
		[DisplayName("页面标题")]
		[Category("选定页面")]
		[o_oo_oOo__(1.0)]
		[ooOO_0o__oO(true)]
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

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x060047A7 RID: 18343 RVA: 0x001F4152 File Offset: 0x001F2352
		// (set) Token: 0x060047A8 RID: 18344 RVA: 0x001F4164 File Offset: 0x001F2364
		[Category("选定页面")]
		[ooOO_0o__oO(true)]
		[DisplayName("页面名称")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(false)]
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

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x060047A9 RID: 18345 RVA: 0x001F4177 File Offset: 0x001F2377
		// (set) Token: 0x060047AA RID: 18346 RVA: 0x001F418E File Offset: 0x001F238E
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(3.0)]
		[DisplayName("页面图标")]
		[MergableProperty(false)]
		[Category("选定页面")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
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

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x060047AB RID: 18347 RVA: 0x001F41A6 File Offset: 0x001F23A6
		// (set) Token: 0x060047AC RID: 18348 RVA: 0x001F41AE File Offset: 0x001F23AE
		[o_00__("2415")]
		[Category("事件")]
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

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x060047AD RID: 18349 RVA: 0x001F41B7 File Offset: 0x001F23B7
		// (set) Token: 0x060047AE RID: 18350 RVA: 0x001F41BF File Offset: 0x001F23BF
		[o_00__("0833")]
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选定不同页面后执行。")]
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

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x060047AF RID: 18351 RVA: 0x001F41C8 File Offset: 0x001F23C8
		// (set) Token: 0x060047B0 RID: 18352 RVA: 0x001F4244 File Offset: 0x001F2444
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

		// Token: 0x04001CD9 RID: 7385
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001CDA RID: 7386
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CDB RID: 7387
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CDC RID: 7388
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CDD RID: 7389
		private C1.Win.C1Input.VisualStyle <<EMPTY_NAME>>;
	}
}
