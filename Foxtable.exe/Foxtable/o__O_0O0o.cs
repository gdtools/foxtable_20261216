using System;
using C1.Win.Interop;

namespace Foxtable
{
	// Token: 0x02000140 RID: 320
	internal class o__O_0O0o : oo_0oOO00O
	{
		// Token: 0x06000FB9 RID: 4025 RVA: 0x000787AC File Offset: 0x000769AC
		protected virtual Point <<EMPTY_NAME>>(double A_0, double A_1)
		{
			double y = Math.Sin(A_1) * 3.1415926535897931;
			return new Point(A_0, y);
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x000787D4 File Offset: 0x000769D4
		protected virtual Point <<EMPTY_NAME>>(double A_0, double A_1)
		{
			double num = A_1 / 3.1415926535897931;
			num = Math.Max(-1.0, Math.Min(1.0, num));
			double y = Math.Asin(num);
			return new Point(A_0, y);
		}
	}
}
