using System;
using System.ComponentModel;
using System.Drawing.Design;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Word
{
	// Token: 0x02000006 RID: 6
	[O000o00("ExcelReport")]
	[TypeConverter(typeof(oOo0OO_oO))]
	internal class ReportProperty
	{
		// Token: 0x06000015 RID: 21 RVA: 0x000024C8 File Offset: 0x000006C8
		public ReportProperty()
		{
			this.o_OO.0O. = 1;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000024D7 File Offset: 0x000006D7
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000024DF File Offset: 0x000006DF
		[o_o_o___("Word文件(*.doc;.docx)|*.doc;*.docx")]
		[o_oo_oOo__(1.0)]
		[Editor(typeof(O0o_OoO_o), typeof(UITypeEditor))]
		[Category("属性")]
		[DisplayName("模板文件")]
		public string Template
		{
			get
			{
				return this.o_OO.0O.;
			}
			set
			{
				this.o_OO.0O. = value;
				if (Operators.CompareString(this.o.OO_O00O., "", true) == 0)
				{
					this.o.OO_O00O. = value;
				}
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002502 File Offset: 0x00000702
		// (set) Token: 0x06000019 RID: 25 RVA: 0x0000250A File Offset: 0x0000070A
		[Editor(typeof(oOO0_o), typeof(UITypeEditor))]
		[Category("属性")]
		[o_oo_oOo__(2.0)]
		[o_o_o___("Word文件(*.doc;.docx)|*.doc;*.docx")]
		[DisplayName("目标文件")]
		public string FileName
		{
			get
			{
				return this.o.OO_O00O.;
			}
			set
			{
				this.o.OO_O00O. = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002513 File Offset: 0x00000713
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000251B File Offset: 0x0000071B
		[Description("指定每页打印多少条记录后换页，如果设为0，则自动换页。")]
		[o_oo_oOo__(2.1)]
		[Category("属性")]
		[DisplayName("每页记录数")]
		public int RecordsOnEachPage
		{
			get
			{
				return this.o_OO.0O.;
			}
			set
			{
				this.o_OO.0O. = value;
			}
		}

		// Token: 0x0400000A RID: 10
		private string <<EMPTY_NAME>>;

		// Token: 0x0400000B RID: 11
		private string <<EMPTY_NAME>>;

		// Token: 0x0400000C RID: 12
		private int <<EMPTY_NAME>>;
	}
}
