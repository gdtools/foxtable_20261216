using System;
using System.ComponentModel;
using System.Drawing.Design;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.XLS
{
	// Token: 0x020004F9 RID: 1273
	[TypeConverter(typeof(oOo0OO_oO))]
	[O000o00("ExcelReport")]
	internal class ReportProperty
	{
		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x0600535C RID: 21340 RVA: 0x00256453 File Offset: 0x00254653
		// (set) Token: 0x0600535D RID: 21341 RVA: 0x0025645B File Offset: 0x0025465B
		[Category("属性")]
		[Editor(typeof(O0o_OoO_o), typeof(UITypeEditor))]
		[o_o_o___("Excel文件(*.xls;.xlsx)|*.xls;*.xlsx")]
		[o_oo_oOo__(1.0)]
		[DisplayName("模板文件")]
		public string Template
		{
			get
			{
				return this.O.O_oo0o0_0o.;
			}
			set
			{
				this.O.O_oo0o0_0o. = value;
				if (Operators.CompareString(this.OO._o0__0o_0., "", true) == 0)
				{
					this.OO._o0__0o_0. = value;
				}
			}
		}

		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x0600535E RID: 21342 RVA: 0x0025647E File Offset: 0x0025467E
		// (set) Token: 0x0600535F RID: 21343 RVA: 0x00256486 File Offset: 0x00254686
		[Editor(typeof(oOO0_o), typeof(UITypeEditor))]
		[o_o_o___("Excel文件(*.xls;.xlsx)|*.xls;*.xlsx")]
		[o_oo_oOo__(2.0)]
		[Category("属性")]
		[DisplayName("目标文件")]
		public string FileName
		{
			get
			{
				return this.OO._o0__0o_0.;
			}
			set
			{
				this.OO._o0__0o_0. = value;
			}
		}

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x06005360 RID: 21344 RVA: 0x0025648F File Offset: 0x0025468F
		// (set) Token: 0x06005361 RID: 21345 RVA: 0x00256497 File Offset: 0x00254697
		[DefaultValue(false)]
		[Category("属性")]
		[o_oo_oOo__(4.0)]
		[DisplayName("自由合并")]
		[Description("如果报表模板中设置了合并列，可以用此属性指定合并类型。")]
		public bool MergeFree
		{
			get
			{
				return this.O.O_oo0o0_0o.;
			}
			set
			{
				this.O.O_oo0o0_0o. = value;
			}
		}

		// Token: 0x0400229D RID: 8861
		private string <<EMPTY_NAME>>;

		// Token: 0x0400229E RID: 8862
		private string <<EMPTY_NAME>>;

		// Token: 0x0400229F RID: 8863
		private bool <<EMPTY_NAME>>;
	}
}
