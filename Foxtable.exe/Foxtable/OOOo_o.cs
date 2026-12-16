using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020001D0 RID: 464
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OOOo_o : Dictionary<string, UDPClient>, IEnumerable<UDPClient>
	{
		// Token: 0x06001646 RID: 5702 RVA: 0x0009ADA0 File Offset: 0x00098FA0
		public OOOo_o()
		{
			this.oooo0__.o. = "jsn3DUSsXEPyI0w1RKCIV/+CtcaS959KLMVZa/cPJ8fr5Y8WV8v+ZA==";
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x0009ADB4 File Offset: 0x00098FB4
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

		// Token: 0x06001648 RID: 5704 RVA: 0x0009ADFB File Offset: 0x00098FFB
		public new void Remove(string Name)
		{
			if (base.ContainsKey(Name))
			{
				base.Remove(Name);
			}
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x0009AE0E File Offset: 0x0009900E
		public bool Contains(string Name)
		{
			return base.ContainsKey(Name);
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x0009AE17 File Offset: 0x00099017
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<UDPClient> GetEnumerator1()
		{
			return (IEnumerator<UDPClient>)base.Values.GetEnumerator();
		}

		// Token: 0x040008F0 RID: 2288
		private string <<EMPTY_NAME>>;
	}
}
