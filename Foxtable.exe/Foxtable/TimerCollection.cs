using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x0200032B RID: 811
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0658")]
	[ComVisible(true)]
	public class TimerCollection : IEnumerable<Timer>
	{
		// Token: 0x06002D5B RID: 11611 RVA: 0x0014DE90 File Offset: 0x0014C090
		public TimerCollection()
		{
			this.o._Oo_0O0_ooO0. = new Dictionary<string, Timer>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06002D5C RID: 11612 RVA: 0x0014DEA8 File Offset: 0x0014C0A8
		// (set) Token: 0x06002D5D RID: 11613 RVA: 0x0014DEB0 File Offset: 0x0014C0B0
		public bool Pause
		{
			get
			{
				return this.o._Oo_0O0_ooO0.;
			}
			set
			{
				this.o._Oo_0O0_ooO0. = value;
			}
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x0014DEBC File Offset: 0x0014C0BC
		public void Clear()
		{
			try
			{
				foreach (Timer timer in this.o._Oo_0O0_ooO0..Values)
				{
					timer.Enabled = false;
					timer.Dispose();
				}
			}
			finally
			{
				Dictionary<string, Timer>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			this.o._Oo_0O0_ooO0..Clear();
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x0014DF24 File Offset: 0x0014C124
		public void Add(string key, Timer timer)
		{
			this.o._Oo_0O0_ooO0..Add(key, timer);
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x0014DF33 File Offset: 0x0014C133
		public void Remove(string key)
		{
			this.o._Oo_0O0_ooO0..Remove(key);
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x0014DF42 File Offset: 0x0014C142
		public IEnumerator<Timer> GetEnumerator()
		{
			return this.Values.GetEnumerator();
		}

		// Token: 0x06002D62 RID: 11618 RVA: 0x0014DF4F File Offset: 0x0014C14F
		IEnumerator IEnumerable.<<EMPTY_NAME>>()
		{
			return this.Values.GetEnumerator();
		}

		// Token: 0x17000A42 RID: 2626
		public Timer this[string A_0]
		{
			get
			{
				return this.o._Oo_0O0_ooO0.[A_0];
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x0014DF6A File Offset: 0x0014C16A
		public int Count
		{
			get
			{
				return this.o._Oo_0O0_ooO0..Count;
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06002D65 RID: 11621 RVA: 0x0014DF77 File Offset: 0x0014C177
		public IEnumerable<string> Keys
		{
			get
			{
				return this.o._Oo_0O0_ooO0..Keys;
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x0014DF84 File Offset: 0x0014C184
		public IEnumerable<Timer> Values
		{
			get
			{
				return this.o._Oo_0O0_ooO0..Values;
			}
		}

		// Token: 0x04001260 RID: 4704
		private Dictionary<string, Timer> <<EMPTY_NAME>>;

		// Token: 0x04001261 RID: 4705
		private bool <<EMPTY_NAME>>;
	}
}
