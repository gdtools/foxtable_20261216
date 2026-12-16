using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000467 RID: 1127
	[O000o00("ContextCommand")]
	internal class ContextCommand : RibbonBase
	{
		// Token: 0x06004B89 RID: 19337 RVA: 0x00200A00 File Offset: 0x001FEC00
		public ContextCommand(DataRow A_0) : base(A_0)
		{
			this.OO.__o. = true;
			this.O_0OO.oOO000. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06004B8A RID: 19338 RVA: 0x00200A1F File Offset: 0x001FEC1F
		// (set) Token: 0x06004B8B RID: 19339 RVA: 0x00200A27 File Offset: 0x001FEC27
		[o_oo_oOo__(2.0)]
		[DisplayName("标题")]
		[Category("属性")]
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

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06004B8C RID: 19340 RVA: 0x00200A30 File Offset: 0x001FEC30
		// (set) Token: 0x06004B8D RID: 19341 RVA: 0x00200A38 File Offset: 0x001FEC38
		[DisplayName("图标")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[o_oo_oOo__(3.0)]
		[Category("属性")]
		[Description("一个16*16尺寸的图标，或者对应大小的图片。")]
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

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x06004B8E RID: 19342 RVA: 0x00200A41 File Offset: 0x001FEC41
		// (set) Token: 0x06004B8F RID: 19343 RVA: 0x00200A49 File Offset: 0x001FEC49
		[o_oo_oOo__(4.0)]
		[DisplayName("提示")]
		[Category("属性")]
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

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x06004B90 RID: 19344 RVA: 0x00200A52 File Offset: 0x001FEC52
		// (set) Token: 0x06004B91 RID: 19345 RVA: 0x00200A5A File Offset: 0x001FEC5A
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

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x06004B92 RID: 19346 RVA: 0x00200A63 File Offset: 0x001FEC63
		// (set) Token: 0x06004B93 RID: 19347 RVA: 0x00200A6B File Offset: 0x001FEC6B
		[DisplayName("可见")]
		[o_oo_oOo__(8.0)]
		[Category("属性")]
		[DefaultValue(true)]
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

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x06004B94 RID: 19348 RVA: 0x00200A74 File Offset: 0x001FEC74
		// (set) Token: 0x06004B95 RID: 19349 RVA: 0x00200A7C File Offset: 0x001FEC7C
		[Category("属性")]
		[DisplayName("选中")]
		[o_oo_oOo__(9.0)]
		[Description("是否在菜单项目左侧显示选中标记。")]
		[DefaultValue(false)]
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

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06004B96 RID: 19350 RVA: 0x00200A85 File Offset: 0x001FEC85
		// (set) Token: 0x06004B97 RID: 19351 RVA: 0x00200A8D File Offset: 0x001FEC8D
		[DefaultValue(false)]
		[o_oo_oOo__(10.0)]
		[Category("属性")]
		[DisplayName("自动选中")]
		[Description("单击菜单项目，是否自动切换其选中状态。")]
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

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06004B98 RID: 19352 RVA: 0x00200A96 File Offset: 0x001FEC96
		// (set) Token: 0x06004B99 RID: 19353 RVA: 0x00200A9E File Offset: 0x001FEC9E
		[DisplayName("显示分割线")]
		[o_oo_oOo__(11.0)]
		[Category("属性")]
		[DefaultValue(false)]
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

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06004B9A RID: 19354 RVA: 0x00200AA7 File Offset: 0x001FECA7
		// (set) Token: 0x06004B9B RID: 19355 RVA: 0x00200AAF File Offset: 0x001FECAF
		[Description("单击菜单项目后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06004B9C RID: 19356 RVA: 0x00200AB8 File Offset: 0x001FECB8
		// (set) Token: 0x06004B9D RID: 19357 RVA: 0x00200AC0 File Offset: 0x001FECC0
		[o_oo_oOo__(0.2)]
		[Description("选中状态改变后执行。")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1332")]
		[O0_O0O(true)]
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

		// Token: 0x04001F04 RID: 7940
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F05 RID: 7941
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F06 RID: 7942
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F07 RID: 7943
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F08 RID: 7944
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F09 RID: 7945
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F0A RID: 7946
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F0B RID: 7947
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F0C RID: 7948
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F0D RID: 7949
		private EventString <<EMPTY_NAME>>;
	}
}
