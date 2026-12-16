using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020002ED RID: 749
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class IMServerCollections : Dictionary<string, IMServer>, IEnumerable<IMServer>
	{
		// Token: 0x06002914 RID: 10516 RVA: 0x00127EFD File Offset: 0x001260FD
		public IMServerCollections()
		{
			this.o0OO.oo. = "jsn3DUSsXEPZuuflGGv9gzvJFXsmNjC4BjTrGYJ6t6bwNwcz2W9Mpg==";
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x00127F10 File Offset: 0x00126110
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

		// Token: 0x06002916 RID: 10518 RVA: 0x00127F60 File Offset: 0x00126160
		public new void Remove(string Name)
		{
			if (base.ContainsKey(Name))
			{
				base.Remove(Name);
			}
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x00127F73 File Offset: 0x00126173
		public bool Contains(string ServerName)
		{
			return base.ContainsKey(ServerName);
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x00127F7C File Offset: 0x0012617C
		public IEnumerator<IMServer> GetEnumerator1()
		{
			return (IEnumerator<IMServer>)base.Values.GetEnumerator();
		}

		// Token: 0x040010F7 RID: 4343
		private string <<EMPTY_NAME>>;
	}
}
