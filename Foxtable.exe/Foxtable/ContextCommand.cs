using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000479 RID: 1145
	[O000o00("ContextCommand")]
	internal class ContextCommand : RibbonBase
	{
		// Token: 0x06004E42 RID: 20034 RVA: 0x002379C8 File Offset: 0x00235BC8
		public ContextCommand(DataRow A_0) : base(A_0)
		{
			this.OO.__o. = true;
			this.O_0OO.oOO000. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x06004E43 RID: 20035 RVA: 0x002379E7 File Offset: 0x00235BE7
		// (set) Token: 0x06004E44 RID: 20036 RVA: 0x002379EF File Offset: 0x00235BEF
		[o_oo_oOo__(2.0)]
		[Category("属性")]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				return this.O0o00.0.;
			}
			set
			{
				this.O0o00.0. = value;
			}
		}

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06004E45 RID: 20037 RVA: 0x002379F8 File Offset: 0x00235BF8
		// (set) Token: 0x06004E46 RID: 20038 RVA: 0x00237A00 File Offset: 0x00235C00
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[Description("一个16*16尺寸的图标，或者对应大小的图片。")]
		[o_oo_oOo__(3.0)]
		[Category("属性")]
		[DisplayName("图标")]
		public string Image
		{
			get
			{
				return this.oO0o_o_00.O.;
			}
			set
			{
				this.oO0o_o_00.O. = value;
			}
		}

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06004E47 RID: 20039 RVA: 0x00237A09 File Offset: 0x00235C09
		// (set) Token: 0x06004E48 RID: 20040 RVA: 0x00237A11 File Offset: 0x00235C11
		[o_oo_oOo__(4.0)]
		[Category("属性")]
		[DisplayName("提示")]
		public string ToolTip
		{
			get
			{
				return this.O_0.oo.;
			}
			set
			{
				this.O_0.oo. = value;
			}
		}

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06004E49 RID: 20041 RVA: 0x00237A1A File Offset: 0x00235C1A
		// (set) Token: 0x06004E4A RID: 20042 RVA: 0x00237A22 File Offset: 0x00235C22
		[o_oo_oOo__(7.0)]
		[DisplayName("可用")]
		[DefaultValue(true)]
		[Category("属性")]
		public bool Enabled
		{
			get
			{
				return this.OO.__o.;
			}
			set
			{
				this.OO.__o. = value;
			}
		}

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06004E4B RID: 20043 RVA: 0x00237A2B File Offset: 0x00235C2B
		// (set) Token: 0x06004E4C RID: 20044 RVA: 0x00237A33 File Offset: 0x00235C33
		[DisplayName("可见")]
		[Category("属性")]
		[DefaultValue(true)]
		[o_oo_oOo__(8.0)]
		public bool Visible
		{
			get
			{
				return this.O_0OO.oOO000.;
			}
			set
			{
				this.O_0OO.oOO000. = value;
			}
		}

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x06004E4D RID: 20045 RVA: 0x00237A3C File Offset: 0x00235C3C
		// (set) Token: 0x06004E4E RID: 20046 RVA: 0x00237A44 File Offset: 0x00235C44
		[o_oo_oOo__(9.0)]
		[DisplayName("选中")]
		[Description("是否在菜单项目左侧显示选中标记。")]
		[DefaultValue(false)]
		[Category("属性")]
		public bool Checked
		{
			get
			{
				return this.oO_O0o0.o000_.;
			}
			set
			{
				this.oO_O0o0.o000_. = value;
			}
		}

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x06004E4F RID: 20047 RVA: 0x00237A4D File Offset: 0x00235C4D
		// (set) Token: 0x06004E50 RID: 20048 RVA: 0x00237A55 File Offset: 0x00235C55
		[o_oo_oOo__(10.0)]
		[Description("单击菜单项目，是否自动切换其选中状态。")]
		[DefaultValue(false)]
		[Category("属性")]
		[DisplayName("自动选中")]
		public bool CheckAutoToggle
		{
			get
			{
				return this.Ooo.0oO.;
			}
			set
			{
				this.Ooo.0oO. = value;
			}
		}

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x06004E51 RID: 20049 RVA: 0x00237A5E File Offset: 0x00235C5E
		// (set) Token: 0x06004E52 RID: 20050 RVA: 0x00237A66 File Offset: 0x00235C66
		[o_oo_oOo__(11.0)]
		[DisplayName("显示分割线")]
		[DefaultValue(false)]
		[Category("属性")]
		public bool Delimiter
		{
			get
			{
				return this.O_O.O.;
			}
			set
			{
				this.O_O.O. = value;
			}
		}

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06004E53 RID: 20051 RVA: 0x00237A6F File Offset: 0x00235C6F
		// (set) Token: 0x06004E54 RID: 20052 RVA: 0x00237A77 File Offset: 0x00235C77
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("单击菜单项目后执行。")]
		[o_00__("1331")]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		public EventString Click
		{
			get
			{
				return this.oO0o_o_00.O.;
			}
			set
			{
				this.oO0o_o_00.O. = value;
			}
		}

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06004E55 RID: 20053 RVA: 0x00237A80 File Offset: 0x00235C80
		// (set) Token: 0x06004E56 RID: 20054 RVA: 0x00237A88 File Offset: 0x00235C88
		[Category("事件")]
		[Description("选中状态改变后执行。")]
		[o_00__("1332")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.2)]
		public EventString CheckedChanged
		{
			get
			{
				return this.OO.__o.;
			}
			set
			{
				this.OO.__o. = value;
			}
		}

		// Token: 0x04001FF4 RID: 8180
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FF5 RID: 8181
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FF6 RID: 8182
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FF7 RID: 8183
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FF8 RID: 8184
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FF9 RID: 8185
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FFA RID: 8186
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FFB RID: 8187
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FFC RID: 8188
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FFD RID: 8189
		private EventString <<EMPTY_NAME>>;
	}
}
