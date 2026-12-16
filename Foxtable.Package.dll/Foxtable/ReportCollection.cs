using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000460 RID: 1120
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ReportCollection : IEnumerable<Report>
	{
		// Token: 0x06004AD0 RID: 19152 RVA: 0x001F80C3 File Offset: 0x001F62C3
		public ReportCollection()
		{
			this.O___.O0o_OO0. = new Dictionary<string, Report>();
		}

		// Token: 0x06004AD1 RID: 19153 RVA: 0x001F80D8 File Offset: 0x001F62D8
		internal void <<EMPTY_NAME>>()
		{
			this.O___.O0o_OO0..Clear();
			foreach (DataRow a_ in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].Select("[Type] = " + Conversions.ToString(6)))
			{
				Report report = new Report(a_);
				this.O___.O0o_OO0..Add(report.Name, report);
			}
			OooOOoOOo.oO0_o._.();
		}

		// Token: 0x170010A1 RID: 4257
		public Report this[string Name]
		{
			get
			{
				return this.O___.O0o_OO0.[Name];
			}
		}

		// Token: 0x06004AD3 RID: 19155 RVA: 0x001F8158 File Offset: 0x001F6358
		public IEnumerator<Report> GetEnumerator()
		{
			return (IEnumerator<Report>)this.O___.O0o_OO0..Values.GetEnumerator();
		}

		// Token: 0x06004AD4 RID: 19156 RVA: 0x001F8174 File Offset: 0x001F6374
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.O___.O0o_OO0..Values.GetEnumerator();
		}

		// Token: 0x04001EB8 RID: 7864
		private Dictionary<string, Report> <<EMPTY_NAME>>;
	}
}
