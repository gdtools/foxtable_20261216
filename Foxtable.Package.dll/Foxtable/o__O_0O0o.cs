using System;
using C1.Win.Interop;

namespace Foxtable
{
	// Token: 0x02000133 RID: 307
	internal class o__O_0O0o : oo_0oOO00O
	{
		// Token: 0x06000EB3 RID: 3763 RVA: 0x00063378 File Offset: 0x00061578
		protected virtual Point <<EMPTY_NAME>>(double A_0, double A_1)
		{
			double y = Math.Sin(A_1) * 3.1415926535897931;
			return new Point(A_0, y);
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x000633A0 File Offset: 0x000615A0
		protected virtual Point <<EMPTY_NAME>>(double A_0, double A_1)
		{
			double num = A_1 / 3.1415926535897931;
			num = Math.Max(-1.0, Math.Min(1.0, num));
			double y = Math.Asin(num);
			return new Point(A_0, y);
		}
	}
}
