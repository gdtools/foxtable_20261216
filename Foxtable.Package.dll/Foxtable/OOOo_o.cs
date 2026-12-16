using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020001C3 RID: 451
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class OOOo_o : Dictionary<string, UDPClient>, IEnumerable<UDPClient>
	{
		// Token: 0x060014F7 RID: 5367 RVA: 0x00082978 File Offset: 0x00080B78
		public OOOo_o()
		{
			this.oooo0__.o. = "jsn3DUSsXEPyI0w1RKCIV/+CtcaS959KLMVZa/cPJ8fr5Y8WV8v+ZA==";
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x0008298C File Offset: 0x00080B8C
		public void Add(string Name)
		{
			if (!o_0_oOO__.o0.0oO0.())
			{
				MessageBox.Show(o__Oo__OOO0_.DecryptText(this.oooo0__.o., "my", "fox"), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			UDPClient value = new UDPClient(Name);
			base.Add(Name, value);
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x000829D3 File Offset: 0x00080BD3
		public new void Remove(string Name)
		{
			if (base.ContainsKey(Name))
			{
				base.Remove(Name);
			}
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x000829E6 File Offset: 0x00080BE6
		public bool Contains(string Name)
		{
			return base.ContainsKey(Name);
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x000829EF File Offset: 0x00080BEF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<UDPClient> GetEnumerator1()
		{
			return (IEnumerator<UDPClient>)base.Values.GetEnumerator();
		}

		// Token: 0x04000863 RID: 2147
		private string <<EMPTY_NAME>>;
	}
}
