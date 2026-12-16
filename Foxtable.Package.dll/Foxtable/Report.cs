using System;
using System.ComponentModel;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200045F RID: 1119
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Report
	{
		// Token: 0x06004ACD RID: 19149 RVA: 0x001F7F75 File Offset: 0x001F6175
		public Report(DataRow A_0)
		{
			this.Oo00_0Oo.O0_o. = A_0;
		}

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x06004ACE RID: 19150 RVA: 0x001F7F84 File Offset: 0x001F6184
		public string Name
		{
			get
			{
				return Conversions.ToString(this.Oo00_0Oo.O0_o.["Name"]);
			}
		}

		// Token: 0x06004ACF RID: 19151 RVA: 0x001F7F9C File Offset: 0x001F619C
		public void Execute()
		{
			ReportProperty reportProperty = new ReportProperty();
			if (!this.Oo00_0Oo.O0_o..IsNull("Property"))
			{
				O__OO0__O.oO_OO0.OOoOO.(reportProperty, Conversions.ToString(this.Oo00_0Oo.O0_o.["Property"]), '\v');
				if (reportProperty.Code != null && Operators.CompareString(reportProperty.Code[0], "", true) > 0)
				{
					string text = reportProperty.Code[0];
					if (Operators.CompareString(text, "", true) > 0)
					{
						text = text.Trim(new char[]
						{
							' ',
							'\n',
							'\r',
							'\t',
							'\u3000'
						});
					}
					string text2;
					if (text.StartsWith("'''async", StringComparison.OrdinalIgnoreCase))
					{
						text2 = "Public Async Sub Build()";
					}
					else
					{
						text2 = "Public Sub Build()";
					}
					text2 += "\r\n";
					text2 += text;
					text2 += "\r\n";
					text2 += "End Sub";
					O00O0_oo_.OOoo0_00.O0o_O.(Ooo_.O._00o.(text2, "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", true), "Build", new object[0], false, "", false);
				}
			}
		}

		// Token: 0x04001EB7 RID: 7863
		private DataRow <<EMPTY_NAME>>;
	}
}
