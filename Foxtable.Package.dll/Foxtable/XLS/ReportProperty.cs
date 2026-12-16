using System;
using System.ComponentModel;
using System.Drawing.Design;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.XLS
{
	// Token: 0x020004E6 RID: 1254
	[TypeConverter(typeof(oOo0OO_oO))]
	[O000o00("ExcelReport")]
	internal class ReportProperty
	{
		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x06005072 RID: 20594 RVA: 0x0021959B File Offset: 0x0021779B
		// (set) Token: 0x06005073 RID: 20595 RVA: 0x002195A3 File Offset: 0x002177A3
		[Editor(typeof(O0o_OoO_o), typeof(UITypeEditor))]
		[Category("属性")]
		[o_o_o___("Excel文件(*.xls;.xlsx)|*.xls;*.xlsx")]
		[DisplayName("模板文件")]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06005074 RID: 20596 RVA: 0x002195C6 File Offset: 0x002177C6
		// (set) Token: 0x06005075 RID: 20597 RVA: 0x002195CE File Offset: 0x002177CE
		[Category("属性")]
		[o_o_o___("Excel文件(*.xls;.xlsx)|*.xls;*.xlsx")]
		[Editor(typeof(oOO0_o), typeof(UITypeEditor))]
		[DisplayName("目标文件")]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x06005076 RID: 20598 RVA: 0x002195D7 File Offset: 0x002177D7
		// (set) Token: 0x06005077 RID: 20599 RVA: 0x002195DF File Offset: 0x002177DF
		[DefaultValue(false)]
		[DisplayName("自由合并")]
		[o_oo_oOo__(4.0)]
		[Description("如果报表模板中设置了合并列，可以用此属性指定合并类型。")]
		[Category("属性")]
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

		// Token: 0x040021AB RID: 8619
		private string <<EMPTY_NAME>>;

		// Token: 0x040021AC RID: 8620
		private string <<EMPTY_NAME>>;

		// Token: 0x040021AD RID: 8621
		private bool <<EMPTY_NAME>>;
	}
}
