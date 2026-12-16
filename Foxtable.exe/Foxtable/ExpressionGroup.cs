using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000295 RID: 661
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ExpressionGroup
	{
		// Token: 0x0600214A RID: 8522 RVA: 0x000EA06C File Offset: 0x000E826C
		public ExpressionGroup(string A_0, string A_1, string A_2)
		{
			this.O.00oo_0O0. = A_0;
			this.Oo00__.O. = A_1;
			this.o0.0O00OoOo. = A_2;
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x000EA089 File Offset: 0x000E8289
		// (set) Token: 0x0600214C RID: 8524 RVA: 0x000EA091 File Offset: 0x000E8291
		public string Name
		{
			get
			{
				return this.O.00oo_0O0.;
			}
			set
			{
				this.O.00oo_0O0. = value;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x0600214D RID: 8525 RVA: 0x000EA09A File Offset: 0x000E829A
		// (set) Token: 0x0600214E RID: 8526 RVA: 0x000EA0A2 File Offset: 0x000E82A2
		public string Caption
		{
			get
			{
				return this.o0.0O00OoOo.;
			}
			set
			{
				this.o0.0O00OoOo. = value;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x000EA0AB File Offset: 0x000E82AB
		// (set) Token: 0x06002150 RID: 8528 RVA: 0x000EA0B3 File Offset: 0x000E82B3
		public string Expression
		{
			get
			{
				return this.Oo00__.O.;
			}
			set
			{
				this.Oo00__.O. = value;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x000EA0BC File Offset: 0x000E82BC
		// (set) Token: 0x06002152 RID: 8530 RVA: 0x000EA0C4 File Offset: 0x000E82C4
		internal string Pattern
		{
			get
			{
				return this.o00_o.o.;
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0 && value.IndexOf("{0}") >= 0)
				{
					this.o00_o.o. = value;
				}
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06002153 RID: 8531 RVA: 0x000EA0EA File Offset: 0x000E82EA
		// (set) Token: 0x06002154 RID: 8532 RVA: 0x000EA0F2 File Offset: 0x000E82F2
		internal bool Vertical
		{
			get
			{
				return this.oooOOOO.o.;
			}
			set
			{
				this.oooOOOO.o. = value;
			}
		}

		// Token: 0x04000DE9 RID: 3561
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DEA RID: 3562
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DEB RID: 3563
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DEC RID: 3564
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DED RID: 3565
		private bool <<EMPTY_NAME>>;
	}
}
