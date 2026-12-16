using System;
using System.ComponentModel;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000471 RID: 1137
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Report
	{
		// Token: 0x06004D86 RID: 19846 RVA: 0x0022EF3D File Offset: 0x0022D13D
		public Report(DataRow A_0)
		{
			this.Oo00_0Oo.O0_o. = A_0;
		}

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06004D87 RID: 19847 RVA: 0x0022EF4C File Offset: 0x0022D14C
		public string Name
		{
			get
			{
				return Conversions.ToString(this.Oo00_0Oo.O0_o.["Name"]);
			}
		}

		// Token: 0x06004D88 RID: 19848 RVA: 0x0022EF64 File Offset: 0x0022D164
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

		// Token: 0x04001FA7 RID: 8103
		private DataRow <<EMPTY_NAME>>;
	}
}
