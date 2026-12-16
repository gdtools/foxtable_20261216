using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000472 RID: 1138
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ReportCollection : IEnumerable<Report>
	{
		// Token: 0x06004D89 RID: 19849 RVA: 0x0022F08B File Offset: 0x0022D28B
		public ReportCollection()
		{
			this.O___.O0o_OO0. = new Dictionary<string, Report>();
		}

		// Token: 0x06004D8A RID: 19850 RVA: 0x0022F0A0 File Offset: 0x0022D2A0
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

		// Token: 0x170010A6 RID: 4262
		public Report this[string Name]
		{
			get
			{
				return this.O___.O0o_OO0.[Name];
			}
		}

		// Token: 0x06004D8C RID: 19852 RVA: 0x0022F120 File Offset: 0x0022D320
		public IEnumerator<Report> GetEnumerator()
		{
			return (IEnumerator<Report>)this.O___.O0o_OO0..Values.GetEnumerator();
		}

		// Token: 0x06004D8D RID: 19853 RVA: 0x0022F13C File Offset: 0x0022D33C
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.O___.O0o_OO0..Values.GetEnumerator();
		}

		// Token: 0x04001FA8 RID: 8104
		private Dictionary<string, Report> <<EMPTY_NAME>>;
	}
}
