using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020002DE RID: 734
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class IMServerCollections : Dictionary<string, IMServer>, IEnumerable<IMServer>
	{
		// Token: 0x060026F5 RID: 9973 RVA: 0x00108A59 File Offset: 0x00106C59
		public IMServerCollections()
		{
			this.o0OO.oo. = "jsn3DUSsXEPZuuflGGv9gzvJFXsmNjC4BjTrGYJ6t6bwNwcz2W9Mpg==";
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x00108A6C File Offset: 0x00106C6C
		public void Add(string Name)
		{
			if (base.Count > 0 && !o_0_oOO__.o0.0oO0.())
			{
				MessageBox.Show(o__Oo__OOO0_.DecryptText(this.o0OO.oo., "my", "fox"), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			IMServer value = new IMServer(Name);
			base.Add(Name, value);
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x00108ABC File Offset: 0x00106CBC
		public new void Remove(string Name)
		{
			if (base.ContainsKey(Name))
			{
				base.Remove(Name);
			}
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x00108ACF File Offset: 0x00106CCF
		public bool Contains(string ServerName)
		{
			return base.ContainsKey(ServerName);
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x00108AD8 File Offset: 0x00106CD8
		public IEnumerator<IMServer> GetEnumerator1()
		{
			return (IEnumerator<IMServer>)base.Values.GetEnumerator();
		}

		// Token: 0x04001027 RID: 4135
		private string <<EMPTY_NAME>>;
	}
}
