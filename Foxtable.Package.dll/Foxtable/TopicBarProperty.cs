using System;
using System.ComponentModel;
using System.Drawing.Design;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000416 RID: 1046
	internal class TopicBarProperty : ControlPropertyBase
	{
		// Token: 0x060045C3 RID: 17859 RVA: 0x001C4DBE File Offset: 0x001C2FBE
		public TopicBarProperty(ControlHolder A_0) : base(A_0)
		{
			this.o00.oo_. = (Oooo0o___)A_0.ChildControl;
		}

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x060045C4 RID: 17860 RVA: 0x001C4DD8 File Offset: 0x001C2FD8
		// (set) Token: 0x060045C5 RID: 17861 RVA: 0x001C4DE6 File Offset: 0x001C2FE6
		[ooOO_0o__oO(false)]
		[Browsable(false)]
		public VisualStyle VisualStyle
		{
			get
			{
				VisualStyle result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x060045C6 RID: 17862 RVA: 0x001C4DE8 File Offset: 0x001C2FE8
		// (set) Token: 0x060045C7 RID: 17863 RVA: 0x001C4DFA File Offset: 0x001C2FFA
		[DefaultValue("(default)")]
		[o_oo_oOo__(0.0)]
		[DisplayName("样式")]
		[Category("外观")]
		[TypeConverter(typeof(oO_O_o))]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.o00.oo_.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.o00.oo_.
				});
			}
		}

		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x060045C8 RID: 17864 RVA: 0x001C4E16 File Offset: 0x001C3016
		// (set) Token: 0x060045C9 RID: 17865 RVA: 0x001C4E1E File Offset: 0x001C301E
		[o_00__("0869")]
		[Description("单击命令连接后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.0)]
		public EventString TopicLinkClick
		{
			get
			{
				return this.o00.oo_.;
			}
			set
			{
				this.o00.oo_. = value;
			}
		}

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x060045CA RID: 17866 RVA: 0x001C4E27 File Offset: 0x001C3027
		// (set) Token: 0x060045CB RID: 17867 RVA: 0x001C4E2F File Offset: 0x001C302F
		[o_00__("2133")]
		[Description("展开页面后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.0)]
		public EventString TopicPageExpanded
		{
			get
			{
				return this.o__.0O.;
			}
			set
			{
				this.o__.0O. = value;
			}
		}

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x060045CC RID: 17868 RVA: 0x001C4E38 File Offset: 0x001C3038
		// (set) Token: 0x060045CD RID: 17869 RVA: 0x001C4E40 File Offset: 0x001C3040
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2134")]
		[Category("事件")]
		[o_oo_oOo__(0.0)]
		[Description("收缩页面后执行")]
		[O0_O0O(true)]
		public EventString TopicPageCollapsed
		{
			get
			{
				return this.O00_0.O__O.;
			}
			set
			{
				this.O00_0.O__O. = value;
			}
		}

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x060045CE RID: 17870 RVA: 0x001C4E49 File Offset: 0x001C3049
		// (set) Token: 0x060045CF RID: 17871 RVA: 0x001C4E51 File Offset: 0x001C3051
		[Browsable(false)]
		public string Setting
		{
			get
			{
				return this.o00.oo_.;
			}
			set
			{
				this.o00.oo_. = value;
				O_0_OoOoO.o0O0Oo_O.oOO0.(this.o00.oo_., value);
			}
		}

		// Token: 0x04001C62 RID: 7266
		internal Oooo0o___ <<EMPTY_NAME>>;

		// Token: 0x04001C63 RID: 7267
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C64 RID: 7268
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C65 RID: 7269
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C66 RID: 7270
		private string <<EMPTY_NAME>>;
	}
}
