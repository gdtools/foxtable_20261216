using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Foxtable
{
	// Token: 0x02000483 RID: 1155
	[O000o00("RibbonButton")]
	[o_00__("1102")]
	internal class RibbonButton : RibbonItem
	{
		// Token: 0x06004EE0 RID: 20192 RVA: 0x00238934 File Offset: 0x00236B34
		public RibbonButton(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x06004EE1 RID: 20193 RVA: 0x00238945 File Offset: 0x00236B45
		// (set) Token: 0x06004EE2 RID: 20194 RVA: 0x00238960 File Offset: 0x00236B60
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				if (this.O_0O_oOOo.0_o. == null)
				{
					this.O_0O_oOOo.0_o. = "";
				}
				return this.O_0O_oOOo.0_o.;
			}
			set
			{
				this.O_0O_oOOo.0_o. = value;
			}
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x06004EE3 RID: 20195 RVA: 0x00238969 File Offset: 0x00236B69
		// (set) Token: 0x06004EE4 RID: 20196 RVA: 0x00238971 File Offset: 0x00236B71
		[DisplayName("快捷键")]
		[DefaultValue(0)]
		[o_oo_oOo__(1.3)]
		[Category("属性")]
		[Editor(typeof(ShortcutKeysEditor), typeof(UITypeEditor))]
		public Keys ShortcutKeys
		{
			get
			{
				return this.OoO000o0O._O.;
			}
			set
			{
				this.OoO000o0O._O. = value;
			}
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x06004EE5 RID: 20197 RVA: 0x0023897A File Offset: 0x00236B7A
		// (set) Token: 0x06004EE6 RID: 20198 RVA: 0x00238982 File Offset: 0x00236B82
		[o_oo_oOo__(0.1)]
		[Description("单击按钮后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString Click
		{
			get
			{
				return this.OoO000o0O._O.;
			}
			set
			{
				this.OoO000o0O._O. = value;
			}
		}

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x06004EE7 RID: 20199 RVA: 0x0023898B File Offset: 0x00236B8B
		// (set) Token: 0x06004EE8 RID: 20200 RVA: 0x00238993 File Offset: 0x00236B93
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Browsable(false)]
		[Description("双击按钮后执行。")]
		[o_oo_oOo__(0.2)]
		[O0_O0O(true)]
		public EventString DoubleClick
		{
			get
			{
				return this.OOO0o.oOO.;
			}
			set
			{
				this.OOO0o.oOO. = value;
			}
		}

		// Token: 0x0400203F RID: 8255
		private string <<EMPTY_NAME>>;

		// Token: 0x04002040 RID: 8256
		private new Keys <<EMPTY_NAME>>;

		// Token: 0x04002041 RID: 8257
		private new EventString <<EMPTY_NAME>>;

		// Token: 0x04002042 RID: 8258
		private EventString <<EMPTY_NAME>>;
	}
}
