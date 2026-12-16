using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002B3 RID: 691
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SimpleNodeProperty
	{
		// Token: 0x0600249E RID: 9374 RVA: 0x000FB9DC File Offset: 0x000F9BDC
		internal SimpleNodeProperty(oOOoO_ A_0)
		{
			this.Oo0o.0o_O. = A_0;
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x0600249F RID: 9375 RVA: 0x000FB9EB File Offset: 0x000F9BEB
		// (set) Token: 0x060024A0 RID: 9376 RVA: 0x000FB9F8 File Offset: 0x000F9BF8
		[DefaultValue("")]
		public string Name
		{
			get
			{
				return this.Oo0o.0o_O..Name;
			}
			set
			{
				this.Oo0o.0o_O..Name = value;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x060024A1 RID: 9377 RVA: 0x000FBA08 File Offset: 0x000F9C08
		// (set) Token: 0x060024A2 RID: 9378 RVA: 0x000FBA2E File Offset: 0x000F9C2E
		[DefaultValue("")]
		public string Text
		{
			get
			{
				string result;
				if (this.Oo0o.0o_O. == null)
				{
					result = null;
				}
				else
				{
					result = this.Oo0o.0o_O..Text;
				}
				return result;
			}
			set
			{
				if (this.Oo0o.0o_O. != null)
				{
					this.Oo0o.0o_O..Text = value;
				}
			}
		}

		// Token: 0x04000F12 RID: 3858
		internal oOOoO_ <<EMPTY_NAME>>;
	}
}
