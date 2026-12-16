using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002C3 RID: 707
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SimpleNodeProperty
	{
		// Token: 0x060026C2 RID: 9922 RVA: 0x0011B56C File Offset: 0x0011976C
		internal SimpleNodeProperty(oOOoO_ A_0)
		{
			this.Oo0o.0o_O. = A_0;
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x060026C3 RID: 9923 RVA: 0x0011B57B File Offset: 0x0011977B
		// (set) Token: 0x060026C4 RID: 9924 RVA: 0x0011B588 File Offset: 0x00119788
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

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x0011B598 File Offset: 0x00119798
		// (set) Token: 0x060026C6 RID: 9926 RVA: 0x0011B5BE File Offset: 0x001197BE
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

		// Token: 0x04000FF7 RID: 4087
		internal oOOoO_ <<EMPTY_NAME>>;
	}
}
